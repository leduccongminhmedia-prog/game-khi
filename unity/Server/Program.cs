// Máy chủ online của The Deadly Monkey (C# .NET 8). Máy chủ quyết định mọi thứ: chạy luật chơi, tính chuối, giữ tài khoản.
// Chạy:  dotnet TdmServer.dll           (hoặc TdmServer.exe trên Windows)
// Cấu hình bằng biến môi trường, không có mật khẩu hay khoá bí mật nào trong mã:
//   PORT (mặc định 8787), HOST (mặc định 0.0.0.0), DATA_DIR (mặc định ./data),
//   TRUST_PROXY=1 khi chạy sau Caddy/nginx (lấy IP thật từ X-Forwarded-For).
// Công cụ quản trị (chạy trên chính máy chủ, cùng DATA_DIR):  TdmServer admin reports | done <mã> | user <tên> | ban <tên> [lý do] | unban <tên> | clear-avatar <tên> | stats
using System.Diagnostics;
using TDM.Core;
using TDM.Server;

var env = (string k, string d) => Environment.GetEnvironmentVariable(k) is string v && v.Length > 0 ? v : d;
int port = int.Parse(env("PORT", "8787")); string host = env("HOST", "0.0.0.0");
string dataDir = Path.GetFullPath(env("DATA_DIR", Path.Combine(Directory.GetCurrentDirectory(), "data")));
bool trustProxy = env("TRUST_PROXY", "") == "1";
void Log(params object[] a) => Console.WriteLine(DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ") + " " + string.Join(" ", a));

if (args.Length > 0 && args[0] == "admin") { Admin.Run(new Db(dataDir), args.Skip(1).ToArray()); return; }

var db = new Db(dataDir);
var hub = new Hub(db);
Room.WarmWorlds();

var builder = WebApplication.CreateSlimBuilder(args);
builder.WebHost.UseUrls($"http://{(host == "0.0.0.0" ? "*" : host)}:{port}");
builder.WebHost.ConfigureKestrel(o => { o.Limits.MaxRequestBodySize = 1024 * 1024; o.AddServerHeader = false; });
builder.Logging.ClearProviders();
var app = builder.Build();
using var stop = new CancellationTokenSource();
app.Lifetime.ApplicationStopping.Register(() => stop.Cancel());

app.UseWebSockets(new WebSocketOptions { KeepAliveInterval = TimeSpan.FromSeconds(15) });
app.Use(async (ctx, next) =>
{
    var h = ctx.Response.Headers;
    h["Access-Control-Allow-Origin"] = "*"; h["Access-Control-Allow-Headers"] = "Authorization, Content-Type"; h["Access-Control-Allow-Methods"] = "GET, POST, DELETE, OPTIONS"; h["X-Content-Type-Options"] = "nosniff";
    if (ctx.Request.Method == "OPTIONS") { ctx.Response.StatusCode = 204; return; }
    await next();
});
string IpOf(HttpContext ctx) => (trustProxy ? ctx.Request.Headers["X-Forwarded-For"].ToString().Split(',')[0].Trim() : "") is string s && s.Length > 0 ? s : ctx.Connection.RemoteIpAddress?.ToString() ?? "?";
UserRow UserFromAuth(HttpContext ctx)
{
    var a = ctx.Request.Headers.Authorization.ToString();
    if (!a.StartsWith("Bearer ")) return null;
    lock (hub.L)
    {
        var s = db.Session(Auth.TokenHash(a.Substring(7))); if (s == null || s.Value.expires < Hub.Now) return null;
        var row = db.UserById(s.Value.uid); return row != null && !row.banned ? row : null;
    }
}
static string Sniff(byte[] b)
{
    if (b.Length > 8 && b[0] == 0x89 && b[1] == 0x50 && b[2] == 0x4e && b[3] == 0x47) return "image/png";
    if (b.Length > 3 && b[0] == 0xff && b[1] == 0xd8 && b[2] == 0xff) return "image/jpeg";
    if (b.Length > 12 && b[0] == 'R' && b[1] == 'I' && b[2] == 'F' && b[3] == 'F' && b[8] == 'W' && b[9] == 'E' && b[10] == 'B' && b[11] == 'P') return "image/webp";
    return null;
}

app.MapGet("/health", () => Results.Text(Json.Write(new JObj { ["ok"] = true, ["proto"] = Proto.PROTO, ["online"] = hub.OnlineCount, ["rooms"] = hub.RoomCount }), "application/json"));
app.MapGet("/avatar/{id:long}", (long id, HttpContext ctx) =>
{
    (byte[] data, string type, int ver) a; lock (hub.L) a = db.GetAvatar(id);
    if (a.data == null) return Results.NotFound();
    ctx.Response.Headers.CacheControl = "public, max-age=86400"; ctx.Response.Headers["Content-Security-Policy"] = "default-src 'none'";
    return Results.Bytes(a.data, a.type);
});
const int AV_MAX = 256 * 1024;
app.MapMethods("/avatar", new[] { "POST", "DELETE" }, async (HttpContext ctx) =>
{
    var row = UserFromAuth(ctx); if (row == null) return Results.StatusCode(401);
    if (ctx.Request.Method == "DELETE") { lock (hub.L) { db.ClearAvatar(row.id); hub.AfterAvatar(row.id); } return Results.Text("{\"ok\":true}", "application/json"); }
    if (!hub.limAvatar.Take(row.id.ToString())) return Results.StatusCode(429);
    var ms = new MemoryStream(); var buf = new byte[16384]; int n;
    while ((n = await ctx.Request.Body.ReadAsync(buf)) > 0) { ms.Write(buf, 0, n); if (ms.Length > AV_MAX) return Results.StatusCode(413); }
    var b = ms.ToArray(); var type = Sniff(b);
    if (type == null) return Results.StatusCode(415);
    int ver; lock (hub.L) { db.SetAvatar(row.id, b, type); hub.AfterAvatar(row.id); ver = db.GetAvatar(row.id).ver; }
    return Results.Text(Json.Write(new JObj { ["ok"] = true, ["av"] = ver }), "application/json");
});
app.Map("/ws", async (HttpContext ctx) =>
{
    if (!ctx.WebSockets.IsWebSocketRequest) { ctx.Response.StatusCode = 400; return; }
    var ws = await ctx.WebSockets.AcceptWebSocketAsync();
    await hub.Run(ws, IpOf(ctx), stop.Token);
});

// vòng lặp các phòng: 60 lần mỗi giây, một luồng riêng
var loop = new Thread(() =>
{
    var sw = Stopwatch.StartNew(); double lastT = 0, next = 0, houseT = 60;
    while (!stop.IsCancellationRequested)
    {
        double t = sw.Elapsed.TotalSeconds; float dt = (float)Math.Min(0.1, t - lastT); lastT = t;
        hub.TickRooms(dt);
        houseT -= dt; if (houseT <= 0) { houseT = 60; hub.Housekeep(); }
        next += 1.0 / 60; double wait = next - sw.Elapsed.TotalSeconds;
        if (wait > 0) Thread.Sleep(TimeSpan.FromSeconds(wait)); else if (wait < -0.25) next = sw.Elapsed.TotalSeconds;
    }
}) { IsBackground = true, Name = "rooms" };
loop.Start();

Log($"The Deadly Monkey server (C#): http://{host}:{port}  ws path /ws  data {dataDir}");
app.Run();
