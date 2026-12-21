// Máy chủ online của The Deadly Monkey (C# .NET 8). Máy chủ quyết định mọi thứ: chạy luật chơi, tính chuối, giữ tài khoản.
// Chạy:  dotnet TdmServer.dll           (hoặc TdmServer.exe trên Windows)
// Cấu hình bằng biến môi trường, không có mật khẩu hay khoá bí mật nào trong mã:
//   PORT (mặc định 8787), HOST (mặc định 0.0.0.0), DATA_DIR (mặc định ./data),
//   TRUST_PROXY=1 khi chạy sau Caddy/nginx (lấy IP thật từ X-Forwarded-For).
//   ADMIN_USER / ADMIN_PASS: tài khoản admin tạo ở lần chạy đầu (không đặt ADMIN_PASS thì mật khẩu tự sinh, in ra một lần).
// Công cụ quản trị (chạy trên chính máy chủ, cùng DATA_DIR):  TdmServer admin reports | done <mã> | user <tên> | ban <tên> [lý do] | unban <tên> | clear-avatar <tên> | stats | give <tên> <chuối> | set-pass <tên> <mk> | make-admin <tên> | remove-admin <tên> | announce [nội dung] | event <hệ số> <giờ> | season | offline-hash <tên> <mk>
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
// bản 15: vùng phát hành (nhãn tuổi, giới hạn giờ chơi dưới 18, chế độ ít máu) và gửi email lấy lại mật khẩu
Hub.LoadRegion(dataDir); Mailer.Load();
Log("Vùng phát hành:", Hub.Region.id, "nhãn", Hub.Region.label, Hub.Region.teenLimit ? $"giới hạn {Hub.Region.teenMin} phút/ngày cho dưới 18" : "không giới hạn giờ", Hub.Region.lowGore ? "ít máu" : "máu đầy đủ", "(sửa data/region.json)");
Log(Mailer.On ? "Gửi email: bật" : "Gửi email: tắt (chưa đặt SMTP_HOST / SMTP_FROM), quên mật khẩu bằng email chưa dùng được");
// bản 14: nội dung chỉnh bằng tệp (giá, đồ mới, thời gian chế độ...): data/content.json, chưa có thì ghi bản mẫu
{
    var cf = Path.Combine(dataDir, "content.json");
    if (!File.Exists(cf)) { File.WriteAllText(cf, TDM.Core.Content.Export()); Log("Đã ghi bản mẫu", cf, "(sửa rồi khởi động lại máy chủ)"); }
    var cerr = TDM.Core.Content.Apply(File.ReadAllText(cf));
    // bản 44g: tệp cũ (bản 1): cất sang content_cu_v<n>.json, ghi lại tệp mới giữ nguyên đồ / giá đã sửa, phần chế độ lấy theo mã
    if (cerr == null && TDM.Core.Json.TryParse(File.ReadAllText(cf), out var cro) && TDM.Core.Content.FileVersion(cro) < TDM.Core.Content.VERSION)
    {
        var old = Path.Combine(dataDir, "content_cu_v" + TDM.Core.Content.FileVersion(cro) + ".json"); File.Copy(cf, old, true);
        File.WriteAllText(cf, TDM.Core.Content.Export()); cerr = TDM.Core.Content.Apply(File.ReadAllText(cf));
        Log("Nâng content.json lên bản", TDM.Core.Content.VERSION.ToString(), "(tệp cũ cất ở", old + ")");
    }
    if (cerr != null) { Log("LỖI:", cerr, "Dùng nội dung mặc định."); TDM.Core.Content.Apply(TDM.Core.Content.Export()); }
    else Log("Nội dung:", cf);
}
// Tài khoản admin cho bản thử nghiệm online: tạo khi máy chủ chạy lần đầu (chưa có admin nào).
// Mật khẩu KHÔNG nằm trong mã hay trên GitHub: lấy từ biến môi trường ADMIN_PASS, nếu không có thì máy chủ tự sinh ngẫu nhiên,
// in ra màn hình MỘT lần và ghi vào data/admin_lan_dau.txt (đọc xong nên xoá tệp này). Tên đăng nhập: ADMIN_USER, mặc định "admin".
if (db.CountAdmins() == 0)
{
    string au = env("ADMIN_USER", "admin").Trim().ToLowerInvariant(), ap = env("ADMIN_PASS", "");
    bool made = ap.Length < 8;
    if (made) ap = Convert.ToBase64String(System.Security.Cryptography.RandomNumberGenerator.GetBytes(12)).Replace('+', 'x').Replace('/', 'y').TrimEnd('=');
    var ex = db.UserByName(au);
    if (ex != null) { db.SetRole(ex.id, "admin"); Log("Tài khoản", au, "đã có sẵn: đã cấp quyền admin, mật khẩu giữ nguyên."); }
    else if (!Proto.OkUsername(au)) Log("ADMIN_USER không hợp lệ (3-16 ký tự chữ thường không dấu, số, _): chưa tạo admin.");
    else
    {
        long id = db.AddUser(au, Auth.HashPassword(ap), "Admin", "1990-01-01", "adult", Json.Write(new Proto.SaveData().ToJ()), Hub.Now);
        db.SetRole(id, "admin");
        Console.WriteLine();
        Console.WriteLine("=== TÀI KHOẢN ADMIN ĐÃ TẠO (chỉ hiện lần này) ===");
        Console.WriteLine("  Tên đăng nhập: " + au);
        if (made)
        {
            Console.WriteLine("  Mật khẩu:      " + ap);
            var f = Path.Combine(dataDir, "admin_lan_dau.txt");
            File.WriteAllText(f, "Tên đăng nhập: " + au + "\nMật khẩu: " + ap + "\n\nĐăng nhập trong game rồi XOÁ tệp này. Đổi mật khẩu: TdmServer admin set-pass " + au + " <mật khẩu mới>\n");
            Console.WriteLine("  (đã ghi vào " + f + ", đọc xong hãy xoá tệp đó)");
        }
        else Console.WriteLine("  Mật khẩu:      lấy từ biến môi trường ADMIN_PASS");
        Console.WriteLine("=================================================");
        Console.WriteLine();
    }
}
// bản 32: ADMIN_PASS là mật khẩu admin ở MỌI lần chạy (trước chỉ dùng ở lần chạy đầu, đặt sau thì không có tác dụng nên không đăng nhập được)
{
    string au = env("ADMIN_USER", "admin").Trim().ToLowerInvariant(), ap = env("ADMIN_PASS", "");
    var ad = db.UserByName(au);
    if (ad != null && ap.Length >= 8)
    {
        if (!Auth.CheckPassword(ap, ad.pass)) { db.SetPass(ad.id, Auth.HashPassword(ap)); Log("Mật khẩu admin", au, "đã đặt theo ADMIN_PASS."); }
        var lf0 = Path.Combine(dataDir, "admin_lan_dau.txt"); if (File.Exists(lf0)) File.Delete(lf0); // mật khẩu tự sinh cũ không còn đúng
        if (!ad.IsAdmin) db.SetRole(ad.id, "admin");
    }
    else if (ap.Length > 0 && ap.Length < 8) Log("ADMIN_PASS quá ngắn (ít nhất 8 ký tự): bỏ qua.");
    // bản 43e: mỗi lần chạy ghi lại DATA_DIR/admin_offline.txt (mã băm admin) để game cho admin đăng nhập được khi máy chủ tắt
    try { var al = db.AdminOfflineLines(); if (al.Count > 0) File.WriteAllText(Path.Combine(dataDir, "admin_offline.txt"), "# admin đăng nhập khi máy chủ tắt (chỉ mã băm, không có mật khẩu)\n" + string.Join("\n", al) + "\n"); } catch (Exception e) { Log("Không ghi được admin_offline.txt:", e.Message); }
    var lf = Path.Combine(dataDir, "admin_lan_dau.txt");
    Log("Trang quản trị: http://127.0.0.1:" + port + "/admin  (tài khoản " + au + (ad != null && ap.Length >= 8 ? ", mật khẩu = ADMIN_PASS" : File.Exists(lf) ? ", mật khẩu trong " + lf : "") + "). Quên mật khẩu: tắt máy chủ, chạy Doi_mat_khau_admin.bat");
}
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
// bản 15: báo lỗi tự động từ game (không cần đăng nhập, giới hạn 30 lần/giờ mỗi IP)
app.MapPost("/crash", async (HttpContext ctx) =>
{
    if (!hub.limCrash.Take(IpOf(ctx))) return Results.StatusCode(429);
    var ms = new MemoryStream(); var buf = new byte[8192]; int n;
    while ((n = await ctx.Request.Body.ReadAsync(buf)) > 0) { ms.Write(buf, 0, n); if (ms.Length > 16384) return Results.StatusCode(413); }
    if (!Json.TryParse(System.Text.Encoding.UTF8.GetString(ms.ToArray()), out var o)) return Results.StatusCode(400);
    var row = UserFromAuth(ctx);
    lock (hub.L) hub.Crash(IpOf(ctx), row?.id ?? 0, o);
    return Results.Text("{\"ok\":true}", "application/json");
});
// bản 26: tải bản ghi phát lại một ván (mã ngẫu nhiên gửi cho người trong ván lúc hết ván, giữ 30 phút)
app.MapGet("/replay/{id}", (string id, HttpContext ctx) =>
{
    if (id.Length != 16 || !id.All(char.IsAsciiHexDigitLower) && !id.All(char.IsAsciiHexDigit)) return Results.NotFound();
    var gz = hub.GetReplay(id); if (gz == null) return Results.NotFound();
    ctx.Response.Headers.CacheControl = "private, max-age=1800";
    return Results.Bytes(gz, "application/gzip");
});
// bản 15: trang quản trị trên trình duyệt (đăng nhập bằng tài khoản admin). Trang chỉ là HTML tĩnh, mọi lệnh đi qua /ws như trong game.
app.MapGet("/admin", (HttpContext ctx) =>
{
    var h = ctx.Response.Headers; h["Content-Security-Policy"] = "default-src 'none'; script-src 'unsafe-inline'; style-src 'unsafe-inline'; connect-src 'self' ws: wss:; img-src 'self' data:"; h["X-Frame-Options"] = "DENY"; h["Referrer-Policy"] = "no-referrer"; h.CacheControl = "no-store";
    return Results.Content(AdminPage.Html, "text/html; charset=utf-8");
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
    var sw = Stopwatch.StartNew(); double lastT = 0, next = 0, houseT = 60, secT = 1;
    while (!stop.IsCancellationRequested)
    {
        double t = sw.Elapsed.TotalSeconds; float dt = (float)Math.Min(0.1, t - lastT); lastT = t;
        hub.TickRooms(dt);
        houseT -= dt; if (houseT <= 0) { houseT = 60; hub.Housekeep(); }
        secT -= dt; if (secT <= 0) { secT = 1; hub.TickSecond(); }
        next += 1.0 / 60; double wait = next - sw.Elapsed.TotalSeconds;
        if (wait > 0) Thread.Sleep(TimeSpan.FromSeconds(wait)); else if (wait < -0.25) next = sw.Elapsed.TotalSeconds;
    }
}) { IsBackground = true, Name = "rooms" };
loop.Start();

Log($"The Deadly Monkey server (C#): http://{host}:{port}  ws path /ws  data {dataDir}");
app.Run();
