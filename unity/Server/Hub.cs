// Người chơi đang online, kết nối và các yêu cầu. Mọi việc đổi trạng thái chạy trong một khoá chung (Hub.L),
// giống máy chủ Node chạy một luồng; chỉ việc băm mật khẩu chạy ngoài khoá.
using System.Net.WebSockets;
using System.Text;
using System.Threading.Channels;
using TDM.Core;

namespace TDM.Server;

public class User
{
    public long id, coins, games, wins, bal, rescues, catches, escapes, monGames, rp = 1000, rpPeak = 1000; public string username, display, agegrp, role = ""; public int avatarVer; public Proto.SaveData save;
    public HashSet<string> owned = new(); public bool IsAdmin => role == "admin"; public int terms; public bool guest; public string email, title;
    // bản 32: tài khoản admin có sẵn mọi món (không ghi vào CSDL, chỉ tính khi kiểm tra / gửi về game) để thử mọi thứ
    public HashSet<string> Owned => IsAdmin ? Shop.All() : owned;
    public void Lock() => Shop.Lock(ref save.fur, ref save.skin, ref save.weap, ref save.fx, ref save.acc, ref save.sling, Owned); // đồ chưa mua thì không cho mặc
    public static User From(UserRow r) => new() { id = r.id, username = r.username, display = r.display, agegrp = r.agegrp, coins = r.coins, avatarVer = r.avatarVer, games = r.games, wins = r.wins, bal = r.bal, rescues = r.rescues, catches = r.catches, escapes = r.escapes, monGames = r.monGames, rp = r.rp, rpPeak = r.rpPeak, role = r.role ?? "", terms = r.terms, guest = r.guest, email = r.email, owned = Shop.Parse(r.owned), save = Proto.CleanSave(Json.TryParse(r.save, out var o) ? o : null) };
    // thông tin gửi cho chính chủ (không có ngày sinh)
    public JObj MeInfo() => new() { ["id"] = id, ["username"] = username, ["display"] = display, ["group"] = agegrp, ["coins"] = IsAdmin ? Math.Max(coins, Progress.Need(Progress.MaxLevel)) : coins, ["lv"] = IsAdmin ? Progress.MaxLevel : Progress.Level(coins), ["av"] = avatarVer, ["games"] = games, ["wins"] = wins, ["bal"] = bal, ["resc"] = rescues, ["catch"] = catches, ["esc"] = escapes, ["mg"] = monGames, ["owned"] = Shop.Join(Owned), ["admin"] = IsAdmin, ["rp"] = rp, ["tier"] = Ranks.Id(rp), ["peak"] = Ranks.Id(rpPeak), ["terms"] = terms, ["termsVer"] = Proto.TERMS_VER, ["guest"] = guest, ["mail"] = Hub.MaskEmail(email), ["title"] = title };
}
public record ChatRec(long from, long to, string text, long at);
public class UserErr : Exception { public UserErr(string m) : base(m) { } }

public class Conn
{
    static int nextId = 1;
    public readonly int id = Interlocked.Increment(ref nextId);
    public readonly WebSocket ws; public readonly string ip;
    public User user; public Room room; public bool replaced, web; public int strikes; public string dev; public string role = ""; // bản 16: vai muốn chơi ("", "mon", "cub") để chơi thử
    public long muteUntil, muteLen; public readonly Queue<long> overs = new(); public readonly Queue<(string key, long at)> recent = new();
    public readonly List<ChatRec> dms = new();
    public readonly Bucket limMsg = new(80, 60), limInput = new(45, 40), limChat = new(5, 1 / 1.2), limSocial = new(15, 15 / 60.0), limVoice = new(40, 30), limReport = new(5, 5 / 3600.0);
    record struct Out(byte[] data, WebSocketMessageType type, int closeCode, string reason);
    readonly Channel<Out> q = Channel.CreateUnbounded<Out>(new UnboundedChannelOptions { SingleReader = true });
    long pending; volatile bool closing;
    public Conn(WebSocket ws, string ip) { this.ws = ws; this.ip = ip; }

    public void SendRaw(string s) => Enqueue(Encoding.UTF8.GetBytes(s), WebSocketMessageType.Text);
    public void Send(JObj o) => SendRaw(Json.Write(o));
    public void SendBin(byte[] b) => Enqueue(b, WebSocketMessageType.Binary);
    void Enqueue(byte[] b, WebSocketMessageType t)
    {
        if (closing || ws.State != WebSocketState.Open || Interlocked.Read(ref pending) > 2_000_000) return;
        Interlocked.Add(ref pending, b.Length); q.Writer.TryWrite(new Out(b, t, 0, null));
    }
    public void Close(int code, string reason) { if (closing) return; closing = true; q.Writer.TryWrite(new Out(null, 0, code, reason)); q.Writer.TryComplete(); }
    public void Strike(int n = 1)
    {
        strikes += n;
        if (strikes > 200) { Send(new JObj("kicked") { ["reason"] = "Gửi quá nhiều dữ liệu." }); Close(4008, "spam"); }
    }
    public async Task SendLoop(CancellationToken ct)
    {
        try
        {
            await foreach (var o in q.Reader.ReadAllAsync(ct))
            {
                if (o.data == null) { try { await ws.CloseAsync((WebSocketCloseStatus)o.closeCode, o.reason, CancellationToken.None).WaitAsync(TimeSpan.FromSeconds(3)); } catch { } try { ws.Abort(); } catch { } break; }
                try { await ws.SendAsync(o.data, o.type, true, ct); }
                finally { Interlocked.Add(ref pending, -o.data.Length); }
            }
        }
        catch { }
    }
}

public partial class Hub
{
    public readonly object L = new();
    public readonly Db db;
    public readonly Dictionary<string, Room> rooms = new();
    public readonly Dictionary<long, Conn> online = new();
    readonly Dictionary<string, int> ipCount = new();
    public static long Now => DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
    static void Log(params object[] a) => Console.WriteLine(DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ") + " " + string.Join(" ", a));

    // giới hạn tần suất theo IP và tên
    readonly Limiter limRegister = new(5, 5 / 3600.0), limRegTry = new(30, 30 / 3600.0), limLoginIp = new(20, 20 / 600.0), limLoginUser = new(10, 10 / 900.0), limConn = new(20, 1);
    public readonly Limiter limAvatar = new(10, 10 / 3600.0);

    public Hub(Db db) { this.db = db; }
    public void Housekeep() { lock (L) { foreach (var l in new[] { limRegister, limRegTry, limLoginIp, limLoginUser, limConn, limAvatar }) l.Sweep(); db.CleanSessions(Now); Housekeep15(); Housekeep26(); } }
    public void TickSecond() { lock (L) TickMaint(); }
    static string CleanDev(object o) => o is string s && s.Length >= 8 && s.Length <= 64 && s.All(char.IsLetterOrDigit) ? s : null;

    public UserRow AddCoins(long uid, int n, bool won, int rescues = 0, int catches = 0, bool escaped = false, bool mon = false, int rpd = 0)
    {
        db.AddCoins(uid, Math.Max(0, n), won);
        if (rpd != 0) db.AddRp(uid, rpd);
        db.AddStats(uid, Math.Max(0, rescues), Math.Max(0, catches), escaped, mon);
        var row = db.UserById(uid);
        if (online.TryGetValue(uid, out var c) && c.user != null && row != null) { c.user.coins = row.coins; c.user.bal = row.bal; c.user.games = row.games; c.user.wins = row.wins; c.user.rescues = row.rescues; c.user.catches = row.catches; c.user.escapes = row.escapes; c.user.monGames = row.monGames; c.user.rp = row.rp; c.user.rpPeak = row.rpPeak; }
        return row;
    }
    bool Blocked(long a, long b) => db.BlockedEither(a, b);
    bool IsFriend(long a, long b) { var r = db.FriendRowOf(a, b); return r != null && r.Value.ok; }
    static void Fail(string s) => throw new UserErr(s);
    static User Need(Conn c) { if (c.user == null) Fail("Bạn chưa đăng nhập."); return c.user; }
    static User NeedAdmin(Conn c) { var u = Need(c); if (!u.IsAdmin) Fail("Chỉ quản trị viên mới làm được."); return u; }

    User Attach(Conn conn, UserRow row)
    {
        var u = User.From(row);
        if (u.IsAdmin && u.bal < 99999) { db.AddBal(u.id, 99999 - u.bal); u.bal = 99999; } // bản 32: admin luôn đủ chuối để thử mua
        u.Lock(); u.title = db.UStr(u.id, "title"); if (conn.dev != null) db.USet(u.id, "dev", conn.dev);
        if (online.TryGetValue(u.id, out var old) && old != conn)
        {
            old.Send(new JObj("kicked") { ["reason"] = "Tài khoản vừa đăng nhập ở nơi khác." }); old.replaced = true; old.Close(4001, "replaced");
        }
        conn.user = u; online[u.id] = conn;
        db.Seen(u.id, Now);
        // đang dở ván trong phòng nào thì vào lại phòng đó
        foreach (var r in rooms.Values) if (r.members.ContainsKey(u.id)) { r.Join(u, conn); break; }
        NotifyFriends(u.id);
        AfterAttach15(conn);
        return u;
    }
    // bản 15: trang quản trị trên trình duyệt đăng nhập riêng, không đá phiên chơi game của admin
    User WebAttach(Conn conn, UserRow row) { var u = User.From(row); conn.user = u; conn.web = true; return u; }
    void Detach(Conn conn)
    {
        var u = conn.user; if (u == null) return;
        if (conn.web) { conn.user = null; return; }
        if (online.TryGetValue(u.id, out var cur) && cur == conn)
        {
            online.Remove(u.id);
            conn.room?.Disconnect(u.id);
            NotifyFriends(u.id);
        }
        conn.user = null;
    }
    string NewSession(long uid, double hours = Auth.SESSION_DAYS * 24) { var t = Auth.NewToken(); db.AddSession(Auth.TokenHash(t), uid, Now + (long)(hours * 3_600_000L)); return t; }

    // ---------------- bạn bè
    List<object> FriendList(long uid) => db.FriendsOf(uid).Select(r =>
    {
        online.TryGetValue(r.id, out var oc);
        return (object)new JObj { ["id"] = r.id, ["name"] = r.display, ["av"] = r.avatarVer, ["state"] = r.ok ? "ok" : r.a == uid ? "out" : "in", ["online"] = r.ok && oc != null, ["room"] = r.ok && oc?.room != null };
    }).ToList();
    void PushFriends(long uid) { if (online.TryGetValue(uid, out var c)) c.Send(new JObj("friends") { ["list"] = FriendList(uid) }); }
    void NotifyFriends(long uid) { foreach (var f in db.FriendsOf(uid)) if (f.ok) PushFriends(f.id); }
    List<object> BlockList(long uid) => db.BlocksOf(uid).Select(b => (object)new JObj { ["id"] = b.id, ["display"] = b.display }).ToList();

    // ---------------- các yêu cầu (chạy trong khoá L)
    delegate JObj H(Conn c, JObj m);
    Dictionary<string, H> handlers;
    static long Id(object v) => Json.IsInt(v) ? (long)Json.Num(v) : v is string s && long.TryParse(s, out long x) ? x : -1;

    void BuildHandlers()
    {
        handlers = new()
        {
            ["hello"] = (c, m) =>
            {
                // bản 14: số phiên bản giao thức theo số bản game. Lệch bên nào thì báo đúng bên đó cần cập nhật.
                int cp = Json.I(m.GetValueOrDefault("proto"), -1);
                if (cp < Proto.PROTO) Fail("Bản game cũ (" + cp + "), máy chủ cần bản " + Proto.PROTO + ". Hãy tải bản mới.");
                if (cp > Proto.PROTO) Fail("Máy chủ đang chạy bản cũ (" + Proto.PROTO + "), game là bản " + cp + ". Hãy cập nhật máy chủ (MayChu_Windows).");
                c.dev = CleanDev(m.GetValueOrDefault("dev"));
                if (m.GetValueOrDefault("token") is string tok && tok.Length > 0)
                {
                    var s = db.Session(Auth.TokenHash(tok));
                    if (s != null && s.Value.expires > Now)
                    {
                        var row = db.UserById(s.Value.uid);
                        if (row != null && !db.StillBanned(row, Now)) { CheckMaint(c, row.IsAdmin); var u = Attach(c, row); return new JObj { ["user"] = u.MeInfo(), ["save"] = u.save.ToJ(), ["news"] = News(), ["content"] = ContentObj(), ["region"] = Region.ToJ() }; }
                        if (row != null && row.banned) return new JObj { ["banned"] = BanText(row) };
                    }
                }
                return new JObj { ["user"] = null, ["content"] = ContentObj(), ["region"] = Region.ToJ(), ["mail"] = Mailer.On, ["maint"] = MaintObj() };
            },
            ["logout"] = (c, m) =>
            {
                if (m.GetValueOrDefault("token") is string tok) db.DelSession(Auth.TokenHash(tok));
                if (c.room != null && c.user != null) c.room.Leave(c.user.id);
                Detach(c); return new JObj();
            },
            ["save"] = (c, m) =>
            {
                var u = Need(c); u.save = Proto.CleanSave(m.GetValueOrDefault("save"), u.save); u.Lock();
                db.SetSave(u.id, Json.Write(u.save.ToJ())); return new JObj { ["save"] = u.save.ToJ() };
            },
            ["profile"] = (c, m) =>
            {
                var u = Need(c); var d = Proto.CleanName(m.GetValueOrDefault("display")); if (d == null) Fail("Tên hiển thị 2-20 ký tự.");
                db.SetDisplay(u.id, d); u.display = d; NotifyFriends(u.id); c.room?.Sync();
                return new JObj { ["user"] = u.MeInfo() };
            },
            ["me"] = (c, m) => { var u = Need(c); var row = db.UserById(u.id); u.coins = row.coins; u.bal = row.bal; u.games = row.games; u.wins = row.wins; u.rescues = row.rescues; u.catches = row.catches; u.escapes = row.escapes; u.monGames = row.monGames; u.rp = row.rp; u.rpPeak = row.rpPeak; u.owned = Shop.Parse(row.owned); u.role = row.role; u.avatarVer = row.avatarVer; u.terms = row.terms; u.guest = row.guest; u.email = row.email; return new JObj { ["user"] = u.MeInfo(), ["save"] = u.save.ToJ(), ["news"] = News() }; },
            ["friends"] = (c, m) => new JObj { ["list"] = FriendList(Need(c).id) },
            // ---- cửa hàng: máy chủ kiểm tra cấp + ví rồi mới trừ chuối
            ["shop.buy"] = (c, m) =>
            {
                var u = Need(c); if (!c.limSocial.Take()) Fail("Chậm lại một chút.");
                string kind = m.GetValueOrDefault("kind") as string ?? "", id = m.GetValueOrDefault("id") as string ?? "";
                var row = db.UserById(u.id); u.bal = row.bal; u.owned = Shop.Parse(row.owned);
                var why = Shop.Why(kind, id, u.owned, Progress.Level(row.coins), row.bal, m.GetValueOrDefault("en") is true); if (why != null) Fail(why);
                var it = Shop.Get(kind, id); var nw = new HashSet<string>(u.owned) { Shop.Key(kind, id) };
                if (!db.Buy(u.id, it.price, Shop.Join(nw))) Fail("Không đủ chuối.");
                u.owned = nw; u.bal -= it.price;
                // mua xong mặc luôn
                if (kind == "fur") u.save.fur = id; else if (kind == "skin") u.save.skin = id; else if (kind == "weap") u.save.weap = Catalog.WJoin(id, Catalog.WGlove(u.save.weap)); else if (kind == "glove") u.save.weap = Catalog.WJoin(Catalog.WMain(u.save.weap), id); else if (kind == "fx") u.save.fx = id; else if (kind == "acc") u.save.acc = AccSlots.With(u.save.acc, id); else if (kind == "sling") u.save.sling = id;
                u.Lock(); db.SetSave(u.id, Json.Write(u.save.ToJ()));
                Log("shop", u.username, kind, id, it.price);
                return new JObj { ["user"] = u.MeInfo(), ["save"] = u.save.ToJ() };
            },
            // nạp bằng tiền thật chưa mở: trả lời rõ ràng, không cộng gì
            ["shop.topup"] = (c, m) => { Need(c); Fail("Nạp chuối bằng tiền thật chưa mở trong bản thử nghiệm."); return null; },
            // ---- quản trị (chỉ tài khoản admin)
            ["admin.stats"] = (c, m) => { NeedAdmin(c); return new JObj { ["users"] = db.CountUsers(), ["online"] = online.Count, ["rooms"] = rooms.Count, ["reports"] = db.CountOpenReports(), ["anomalies"] = Room.Anomalies, ["news"] = News() }; },
            ["admin.give"] = (c, m) =>
            {
                var a = NeedAdmin(c); var row = db.UserByName((m.GetValueOrDefault("username") as string ?? "").Trim().ToLowerInvariant());
                if (row == null) Fail("Không có tài khoản này."); long n = (long)Math.Clamp(Json.Num(m.GetValueOrDefault("amount")), -1_000_000, 1_000_000);
                db.AddBal(row.id, n); Log("admin.give", a.username, row.username, n);
                if (online.TryGetValue(row.id, out var oc) && oc.user != null) { oc.user.bal = db.UserById(row.id).bal; oc.Send(new JObj("me") { ["user"] = oc.user.MeInfo() }); }
                return new JObj { ["ok"] = $"{row.username}: {(n >= 0 ? "+" : "")}{n} chuối (ví {db.UserById(row.id).bal})." };
            },
            ["admin.kick"] = (c, m) =>
            {
                var a = NeedAdmin(c); var row = db.UserByName((m.GetValueOrDefault("username") as string ?? "").Trim().ToLowerInvariant());
                if (row == null) Fail("Không có tài khoản này."); if (!online.TryGetValue(row.id, out var oc)) Fail("Người này không online.");
                oc.Send(new JObj("kicked") { ["reason"] = "Bạn bị quản trị viên mời ra." }); oc.Close(4003, "kick"); Log("admin.kick", a.username, row.username);
                return new JObj { ["ok"] = "Đã mời " + row.username + " ra." };
            },
            ["admin.ban"] = (c, m) =>
            {
                var a = NeedAdmin(c); var row = db.UserByName((m.GetValueOrDefault("username") as string ?? "").Trim().ToLowerInvariant());
                if (row == null) Fail("Không có tài khoản này."); if (row.IsAdmin) Fail("Không khoá được tài khoản admin.");
                bool on = m.GetValueOrDefault("on") is not false;
                if (on)
                {
                    double days = Math.Clamp(Json.Num(m.GetValueOrDefault("days") ?? 0.0), 0, 3650);
                    db.Ban(row.id, Proto.CleanChat((m.GetValueOrDefault("reason") as string ?? "").Trim()) ?? "vi phạm luật chơi", days > 0 ? Now + (long)(days * 86_400_000) : 0); db.DelSessionsOf(row.id);
                    if (m.GetValueOrDefault("handle") is true) db.HandleReportsOf(row.id);
                    if (online.TryGetValue(row.id, out var oc)) { oc.Send(new JObj("kicked") { ["reason"] = BanText(db.UserById(row.id)) }); oc.Close(4003, "ban"); }
                }
                else db.Unban(row.id);
                Log("admin.ban", a.username, row.username, on, m.GetValueOrDefault("days"));
                return new JObj { ["ok"] = (on ? "Đã khoá " : "Đã mở khoá ") + row.username + (on && Json.Num(m.GetValueOrDefault("days") ?? 0.0) > 0 ? $" trong {Json.Num(m["days"]):0.#} ngày." : ".") };
            },
            ["admin.reports"] = (c, m) => { NeedAdmin(c); return new JObj { ["list"] = db.ReportsOpen().Cast<object>().ToList() }; },
            ["admin.done"] = (c, m) => { var a = NeedAdmin(c); db.HandleReport(Id(m.GetValueOrDefault("id"))); return new JObj { ["ok"] = "Đã đánh dấu xong." }; },
            ["friend.add"] = (c, m) =>
            {
                var u = Need(c); if (!c.limSocial.Take()) Fail("Chậm lại một chút.");
                var name = (m.GetValueOrDefault("username") as string ?? "").ToLowerInvariant();
                // theo tên đăng nhập, hoặc theo id khi bấm vào người cùng phòng
                var row = Json.IsInt(m.GetValueOrDefault("id")) ? db.UserById(Id(m["id"])) : Proto.OkUsername(name) ? db.UserByName(name) : null;
                if (row == null || row.banned) Fail("Không tìm thấy người chơi này.");
                if (row.id == u.id) Fail("Đây là tài khoản của bạn.");
                if (u.guest) Fail("Tài khoản khách chưa kết bạn được. Hãy nâng cấp tài khoản trong mục Tài khoản.");
                if (row.guest) Fail("Người này đang chơi bằng tài khoản khách nên chưa kết bạn được.");
                if (Blocked(u.id, row.id)) Fail("Không gửi được lời mời.");
                if (db.CountFriends(u.id) >= 200) Fail("Danh sách bạn bè đã đầy.");
                var ex = db.FriendRowOf(u.id, row.id);
                if (ex != null && ex.Value.ok) Fail("Hai bạn đã là bạn bè.");
                if (ex != null && ex.Value.a == row.id) { db.AcceptFriend(row.id, u.id); PushFriends(row.id); return new JObj { ["list"] = FriendList(u.id), ["note"] = "Đã kết bạn." }; }
                db.AddFriendReq(u.id, row.id, Now);
                if (online.TryGetValue(row.id, out var o)) o.Send(new JObj("friendReq") { ["from"] = u.id, ["name"] = u.display });
                PushFriends(row.id);
                return new JObj { ["list"] = FriendList(u.id), ["note"] = "Đã gửi lời mời kết bạn." };
            },
            ["friend.accept"] = (c, m) =>
            {
                var u = Need(c); long id = Id(m.GetValueOrDefault("id")); var ex = db.FriendRowOf(u.id, id);
                if (ex == null || ex.Value.ok || ex.Value.b != u.id) Fail("Không có lời mời này.");
                db.AcceptFriend(id, u.id); PushFriends(id); return new JObj { ["list"] = FriendList(u.id) };
            },
            ["friend.remove"] = (c, m) => { var u = Need(c); long id = Id(m.GetValueOrDefault("id")); db.DelFriend(u.id, id); PushFriends(id); return new JObj { ["list"] = FriendList(u.id) }; },
            ["block"] = (c, m) =>
            {
                var u = Need(c); long id = Id(m.GetValueOrDefault("id")); if (id <= 0 || id == u.id || db.UserById(id) == null) Fail("Không tìm thấy người chơi này.");
                db.AddBlock(u.id, id, Now); db.DelFriend(u.id, id); PushFriends(id);
                return new JObj { ["blocks"] = BlockList(u.id), ["list"] = FriendList(u.id) };
            },
            ["unblock"] = (c, m) => { var u = Need(c); db.DelBlock(u.id, Id(m.GetValueOrDefault("id"))); return new JObj { ["blocks"] = BlockList(u.id) }; },
            ["blocks"] = (c, m) => new JObj { ["blocks"] = BlockList(Need(c).id) },
            ["report"] = (c, m) =>
            {
                var u = Need(c); long id = Id(m.GetValueOrDefault("id")); var t = id > 0 ? db.UserById(id) : null;
                if (t == null || id == u.id) Fail("Không tìm thấy người chơi này.");
                var reason = m.GetValueOrDefault("reason") as string;
                if (!new[] { "chat", "voice", "name", "avatar", "cheat", "other" }.Contains(reason)) Fail("Hãy chọn lý do.");
                if (!c.limReport.Take()) Fail("Bạn đã báo cáo nhiều lần, hãy thử lại sau.");
                // lưu kèm vài tin nhắn gần đây để người quản lý xem
                var ctx = new List<ChatRec>();
                if (c.room != null) ctx.AddRange(c.room.chat.Where(x => x.from == id || x.from == u.id));
                ctx.AddRange(c.dms.Where(x => x.from == id || x.to == id));
                var cj = Json.Write(ctx.TakeLast(40).Select(x => new JObj { ["from"] = x.from, ["to"] = x.to, ["text"] = x.text, ["at"] = x.at }).ToList());
                db.AddReport(u.id, id, reason, Proto.CleanChat(m.GetValueOrDefault("note") as string ?? ""), cj, Now);
                Log("report", u.id, "->", id, reason);
                return new JObj { ["note"] = "Đã gửi báo cáo. Cảm ơn bạn." };
            },
            // nhắn riêng: chỉ giữa hai người đã là bạn bè và không chặn nhau
            ["dm"] = (c, m) =>
            {
                var u = Need(c); if (c.muteUntil > Now) Fail(MuteText(c)); if (!c.limChat.Take()) { ChatOver(c); Fail("Bạn nhắn nhanh quá."); }
                long to = Id(m.GetValueOrDefault("to")); var text = Proto.CleanChat(m.GetValueOrDefault("text")); if (text == null) Fail("Tin nhắn trống.");
                SpamCheck(c, text, false);
                if (!IsFriend(u.id, to) || Blocked(u.id, to)) Fail("Chỉ nhắn được cho bạn bè.");
                long at = Now; var rec = new ChatRec(u.id, to, text, at);
                c.dms.Add(rec); if (c.dms.Count > 60) c.dms.RemoveAt(0);
                if (!online.TryGetValue(to, out var o)) Fail("Bạn ấy đang offline.");
                o.dms.Add(rec); if (o.dms.Count > 60) o.dms.RemoveAt(0);
                o.Send(new JObj("dm") { ["from"] = u.id, ["to"] = to, ["name"] = u.display, ["text"] = text, ["at"] = at });
                return new JObj { ["at"] = at };
            },
            // chat trong phòng. Tài khoản dưới 18 tuổi chỉ dùng và chỉ thấy câu chat nhanh (trừ tin của bạn bè).
            ["chat"] = (c, m) =>
            {
                var u = Need(c); var r = c.room; if (r == null) Fail("Bạn chưa ở trong phòng nào.");
                if (c.muteUntil > Now) Fail(MuteText(c));
                if (!c.limChat.Take()) { ChatOver(c); Fail("Bạn nhắn nhanh quá."); }
                string text; bool quick = false; var qv = m.GetValueOrDefault("quick");
                if (Json.IsInt(qv) && Json.I(qv, -1) >= 0 && Json.I(qv, -1) < Proto.QUICK.Length) { text = Proto.QUICK[Json.I(qv)]; quick = true; }
                else { if (u.agegrp != "adult") Fail("Tài khoản dưới 18 tuổi chỉ dùng được câu chat nhanh trong phòng."); text = Proto.CleanChat(m.GetValueOrDefault("text")); if (text == null) Fail("Tin nhắn trống."); }
                SpamCheck(c, text, quick);
                r.chat.Add(new ChatRec(u.id, 0, text, Now)); if (r.chat.Count > 80) r.chat.RemoveAt(0);
                var msg = Json.Write(new JObj("chat") { ["from"] = u.id, ["name"] = u.display, ["text"] = text, ["quick"] = quick, ["qi"] = quick ? Json.I(qv) : (object)null, ["ghost"] = r.Side(u.id) == "ghost" });
                foreach (var x in r.members.Values)
                {
                    if (x.Dead) continue; long to = x.user.id;
                    if (to != u.id)
                    {
                        if (Blocked(u.id, to) || !r.CanHear(u.id, to) || !r.InRange(u.id, to, Room.CHAT_RANGE)) continue;
                        if (!quick && x.user.agegrp != "adult" && !IsFriend(u.id, to)) continue;
                    }
                    x.conn.SendRaw(msg);
                }
                return new JObj();
            },
            // ---------------- phòng
            ["room.quick"] = (c, m) =>
            {
                var u = Need(c); LeaveRoom(c);
                Room best = null;
                // bản 14: ghép trận theo điểm hạng. Ưu tiên phòng có điểm trung bình gần mình, rồi tới phòng đông người (đỡ chờ).
                double bestScore = double.MaxValue;
                foreach (var r in rooms.Values)
                {
                    if (r.priv || r.chal != null || r.state != "lobby" || r.Size >= r.Cap || r.members.Keys.Any(id => Blocked(id, u.id))) continue;
                    double gap = Math.Abs(r.AvgRp() - u.rp), score = Math.Max(0, gap - 150) / 50.0 - r.Size;
                    if (gap > 600) continue; // lệch quá xa thì mở phòng mới
                    if (score < bestScore) { bestScore = score; best = r; }
                }
                if (best == null) { best = new Room(this, false); rooms[best.code] = best; }
                var e = best.Join(u, c); if (e != null) Fail(e);
                return new JObj { ["code"] = best.code };
            },
            ["room.create"] = (c, m) =>
            {
                var u = Need(c); LeaveRoom(c); var r = new Room(this, true);
                var pw = (m.GetValueOrDefault("pass") as string ?? "").Trim(); if (pw.Length > 12) Fail("Mật khẩu phòng tối đa 12 ký tự.");
                r.pass = pw.Length > 0 ? pw : null;
                rooms[r.code] = r; r.Join(u, c); return new JObj { ["code"] = r.code };
            },
            ["role.set"] = (c, m) =>
            {
                Need(c); var ro = m.GetValueOrDefault("role") as string ?? "";
                c.role = ro == "mon" || ro == "cub" ? ro : "";
                return new JObj { ["role"] = c.role };
            },
            ["room.rules"] = (c, m) =>
            {
                var u = Need(c); var r = c.room; if (r == null) Fail("Bạn chưa ở trong phòng.");
                if (!r.priv || r.host != u.id) Fail("Chỉ chủ phòng riêng mới đổi luật được."); if (r.state != "lobby") Fail("Ván đang chơi.");
                if (m.GetValueOrDefault("pass") is string npw0 && npw0.Trim().Length > 12) Fail("Mật khẩu phòng tối đa 12 ký tự.");
                int t = Json.I(m.GetValueOrDefault("time"), 0); r.rTime = t == 0 ? 0 : Math.Clamp(t / 30 * 30, 120, 420);
                if (m.ContainsKey("traitor")) r.rTraitor = Json.B(m["traitor"]);
                if (m.GetValueOrDefault("map") is string mp) r.rMap = MapData.Has(mp) ? mp : ""; // bản 36
                r.rMons = Math.Clamp(Json.I(m.GetValueOrDefault("monsters"), 1), 1, 2);
                if (m.GetValueOrDefault("pass") is string npw) { npw = npw.Trim(); if (npw.Length > 12) Fail("Mật khẩu phòng tối đa 12 ký tự."); r.pass = npw.Length > 0 ? npw : null; }
                r.Sync(); return new JObj();
            },
            ["room.join"] = (c, m) =>
            {
                var u = Need(c); var code = (m.GetValueOrDefault("code") as string ?? "").Trim().ToUpperInvariant();
                if (!rooms.TryGetValue(code, out var r)) Fail("Không có phòng với mã này.");
                if (r.members.Keys.Any(id => Blocked(id, u.id))) Fail("Không vào được phòng này.");
                // bản 14: phòng có mật khẩu. Bạn được mời và người đang có chỗ trong phòng thì vào thẳng.
                if (r.pass != null && !r.members.ContainsKey(u.id) && !r.invited.Contains(u.id) && (m.GetValueOrDefault("pass") as string ?? "").Trim() != r.pass)
                    Fail(m.GetValueOrDefault("pass") == null ? "Phòng này có mật khẩu." : "Sai mật khẩu phòng.");
                if (c.room != r) LeaveRoom(c);
                var e = r.Join(u, c); if (e != null) Fail(e);
                return new JObj { ["code"] = r.code };
            },
            ["room.leave"] = (c, m) => { Need(c); LeaveRoom(c); return new JObj(); },
            ["room.vote"] = (c, m) =>
            {
                var u = Need(c); if (c.room == null) Fail("Bạn chưa ở trong phòng."); var mode = m.GetValueOrDefault("mode") as string;
                if (!Proto.MODE_IDS.Contains(mode)) Fail("Chế độ không có."); var ve = c.room.Vote(u.id, mode); if (ve != null) Fail(ve); return new JObj();
            },
            ["room.start"] = (c, m) => { var u = Need(c); if (c.room == null) Fail("Bạn chưa ở trong phòng."); var e = c.room.Start(u.id); if (e != null) Fail(e); return new JObj(); },
            ["room.invite"] = (c, m) =>
            {
                var u = Need(c); if (c.room == null) Fail("Bạn chưa ở trong phòng.");
                if (!c.limSocial.Take()) Fail("Chậm lại một chút.");
                long to = Id(m.GetValueOrDefault("to")); if (!IsFriend(u.id, to)) Fail("Chỉ mời được bạn bè.");
                if (!online.TryGetValue(to, out var o)) Fail("Bạn ấy đang offline.");
                c.room.invited.Add(to);
                o.Send(new JObj("invite") { ["from"] = u.id, ["name"] = u.display, ["code"] = c.room.code }); return new JObj();
            },
            // ---- bản 14: bảng xếp hạng tuần và điểm hạng
            ["lb.week"] = (c, m) =>
            {
                var u = Need(c); var wk = Week();
                static List<object> L(List<(string name, long n)> x) => x.Select(e => (object)new JObj { ["name"] = e.name, ["n"] = e.n }).ToList();
                return new JObj { ["week"] = wk, ["catches"] = L(db.TopWeekly(wk, "catches", 10)), ["rescues"] = L(db.TopWeekly(wk, "rescues", 10)), ["rp"] = L(db.TopRp(10)), ["season"] = Season(), ["me"] = u.MeInfo() };
            },
            ["admin.announce"] = (c, m) =>
            {
                var a = NeedAdmin(c); var t = Proto.CleanChat(m.GetValueOrDefault("text") as string ?? "") ?? "";
                db.SetMeta("announce", t.Length > 0 ? t : null); Log("admin.announce", a.username, t); PushNews();
                return new JObj { ["ok"] = t.Length > 0 ? "Đã đăng thông báo." : "Đã gỡ thông báo." };
            },
            ["admin.event"] = (c, m) =>
            {
                var a = NeedAdmin(c); double mult = Math.Clamp(Json.Num(m.GetValueOrDefault("mult") ?? 1.0), 1, 3); double hours = Math.Clamp(Json.Num(m.GetValueOrDefault("hours") ?? 0.0), 0, 168);
                SetEvent(mult, hours); Log("admin.event", a.username, mult, hours);
                return new JObj { ["ok"] = hours <= 0 || mult <= 1 ? "Đã tắt sự kiện." : $"Sự kiện chuối x{mult:0.#} trong {hours:0.#} giờ." };
            },
            ["admin.season"] = (c, m) =>
            {
                var a = NeedAdmin(c); if (m.GetValueOrDefault("confirm") is not true) Fail("Cần xác nhận kết thúc mùa.");
                int n = EndSeason(); Log("admin.season", a.username, n);
                return new JObj { ["ok"] = $"Đã kết thúc mùa {Season() - 1}. {n} người nhận quà, điểm hạng đã hạ về gần 1000." };
            },
        };
        AddHandlers15(); AddHandlersMeta(); AddHandlers26(); AddHandlers27();
    }
    // ---------------- bản 14: mùa giải, thông báo, sự kiện (giữ trong bảng meta của cơ sở dữ liệu)
    static object contentObj; static object ContentObj() => contentObj ??= (Content.Raw != null && Json.TryParse(Content.Raw, out var o) ? o : null);
    public static string Week() { var d = DateTime.UtcNow; return $"{System.Globalization.ISOWeek.GetYear(d)}-W{System.Globalization.ISOWeek.GetWeekOfYear(d):00}"; }
    public int Season() => int.TryParse(db.GetMeta("season"), out var s) ? s : 1;
    public double EventMult()
    {
        if (!double.TryParse(db.GetMeta("event_mult"), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var mu) || !long.TryParse(db.GetMeta("event_until"), out var until)) return 1;
        return Now < until ? Math.Clamp(mu, 1, 3) : 1;
    }
    public void SetEvent(double mult, double hours)
    {
        if (hours <= 0 || mult <= 1) { db.SetMeta("event_mult", null); db.SetMeta("event_until", null); }
        else { db.SetMeta("event_mult", mult.ToString(System.Globalization.CultureInfo.InvariantCulture)); db.SetMeta("event_until", (Now + (long)(hours * 3_600_000)).ToString()); }
        PushNews();
    }
    public JObj News()
    {
        double mu = EventMult(); long.TryParse(db.GetMeta("event_until"), out var until);
        return new JObj { ["text"] = db.GetMeta("announce"), ["mult"] = mu, ["until"] = mu > 1 ? until : 0, ["season"] = Season() };
    }
    public void PushNews() { var s = Json.Write(new JObj("news") { ["news"] = News() }); foreach (var c in online.Values) c.SendRaw(s); }
    public int EndSeason()
    {
        var list = db.EndSeason(); int n = 0;
        foreach (var (id, peak) in list)
        {
            int ti = Ranks.Index(peak); bool any = false;
            foreach (var it in Catalog.Fur) if (it.award != null && Ranks.IndexOf(it.award) <= ti) { db.AddOwned(id, Shop.Key("fur", it.id)); any = true; }
            if (any) n++;
        }
        db.SetMeta("season", (Season() + 1).ToString());
        foreach (var c in online.Values) if (c.user != null) { var row = db.UserById(c.user.id); c.user.rp = row.rp; c.user.rpPeak = row.rpPeak; c.user.owned = Shop.Parse(row.owned); c.Send(new JObj("me") { ["user"] = c.user.MeInfo() }); }
        PushNews();
        return n;
    }
    void LeaveRoom(Conn c) { if (c.room != null && c.user != null) c.room.Leave(c.user.id); c.room = null; }

    // ---------------- các yêu cầu có băm mật khẩu (băm ngoài khoá)
    async Task<JObj> Register(Conn c, JObj m)
    {
        string username, pw, display, dob, grp, email; Proto.SaveData save;
        lock (L)
        {
            if (c.user != null) Fail("Bạn đã đăng nhập.");
            CheckMaint(c, false); BetaGate(m); // bản 26: bản chơi thử kín
            if (!limRegTry.Take(c.ip) || !limRegister.Can(c.ip) || !limRegAll.Can("all")) Fail("Tạo tài khoản quá nhiều lần, hãy thử lại sau.");
            username = (m.GetValueOrDefault("username") as string ?? "").ToLowerInvariant();
            if (!Proto.OkUsername(username)) Fail("Tên đăng nhập 3-16 ký tự: chữ thường không dấu, số, dấu _.");
            if (Proto.IsGuestName(username)) Fail("Tên bắt đầu bằng khach_ dành cho tài khoản khách.");
            if (!Proto.OkPassword(m.GetValueOrDefault("password"))) Fail("Mật khẩu cần ít nhất 8 ký tự.");
            pw = (string)m["password"];
            email = m.GetValueOrDefault("email") is string es && es.Trim().Length > 0 ? Proto.CleanEmail(es) ?? Fail2("Email không hợp lệ.") : null;
            if (pw.ToLowerInvariant().Contains(username)) Fail("Mật khẩu không được chứa tên đăng nhập.");
            display = Proto.CleanName(m.GetValueOrDefault("display")); if (display == null) Fail("Tên hiển thị 2-20 ký tự.");
            dob = m.GetValueOrDefault("dob") as string; var age = Proto.AgeOf(dob); if (age == null || age > 120) Fail("Ngày sinh không hợp lệ.");
            grp = Proto.AgeGroup(age);
            if (grp == "child") Fail("Bạn cần từ 13 tuổi trở lên để chơi online.");
            if (db.UserByName(username) != null) Fail("Tên đăng nhập này đã có người dùng.");
            save = Proto.CleanSave(m.GetValueOrDefault("save"));
        }
        var pass = await Task.Run(() => Auth.HashPassword(pw));
        lock (L)
        {
            if (db.UserByName(username) != null) Fail("Tên đăng nhập này đã có người dùng.");
            if (c.user != null) Fail("Bạn đã đăng nhập.");
            limRegister.Take(c.ip); limRegAll.Take("all");
            long id = db.AddUser(username, pass, display, dob, grp, Json.Write(save.ToJ()), Now);
            if (email != null) db.SetEmail(id, email);
            if (c.dev != null) db.USet(id, "dev", c.dev);
            var refErr = SetRef(id, m.GetValueOrDefault("ref"), c.dev);
            var row = db.UserById(id);
            Log("register", id, username, grp);
            var u = Attach(c, row);
            return new JObj { ["token"] = NewSession(id), ["user"] = u.MeInfo(), ["save"] = u.save.ToJ(), ["news"] = News(), ["note"] = refErr };
        }
    }
    async Task<JObj> Login(Conn c, JObj m)
    {
        string username, pw; UserRow row;
        lock (L)
        {
            if (c.user != null) Fail("Bạn đã đăng nhập.");
            username = (m.GetValueOrDefault("username") as string ?? "").ToLowerInvariant();
            if (!limLoginIp.Take(c.ip)) Fail("Đăng nhập quá nhiều lần, hãy đợi vài phút.");
            if (!Proto.OkUsername(username) || Proto.IsGuestName(username) || !(m.GetValueOrDefault("password") is string p)) { Fail("Sai tên đăng nhập hoặc mật khẩu."); return null; }
            pw = p;
            if (!limLoginUser.Can(username)) Fail("Sai quá nhiều lần, hãy đợi 15 phút.");
            row = db.UserByName(username);
        }
        bool ok = await Task.Run(() => row != null ? Auth.CheckPassword(pw, row.pass) : Auth.DummyCheck(pw));
        lock (L)
        {
            if (!ok) { limLoginUser.Take(username); Fail("Sai tên đăng nhập hoặc mật khẩu."); }
            row = db.UserById(row.id);
            if (db.StillBanned(row, Now)) Fail(BanText(row));
            CheckMaint(c, row.IsAdmin);
            if (c.user != null) Fail("Bạn đã đăng nhập.");
            if (m.GetValueOrDefault("web") is true)
            {
                if (!row.IsAdmin) Fail("Trang này chỉ dành cho tài khoản quản trị.");
                var wu = WebAttach(c, row); Log("admin.web", row.username);
                return new JObj { ["token"] = NewSession(row.id, 12), ["user"] = wu.MeInfo() };
            }
            var u = Attach(c, row);
            return new JObj { ["token"] = NewSession(row.id), ["user"] = u.MeInfo(), ["save"] = u.save.ToJ(), ["news"] = News() };
        }
    }
    async Task<JObj> Password(Conn c, JObj m)
    {
        long uid; string stored, oldPw, newPw;
        lock (L)
        {
            var u = Need(c); if (u.guest) Fail("Tài khoản khách chưa có mật khẩu. Hãy nâng cấp tài khoản."); uid = u.id; stored = db.UserById(u.id).pass;
            if (!Proto.OkPassword(m.GetValueOrDefault("newPassword"))) Fail("Mật khẩu mới cần ít nhất 8 ký tự.");
            oldPw = m.GetValueOrDefault("oldPassword") as string ?? ""; newPw = (string)m["newPassword"];
        }
        if (!await Task.Run(() => Auth.CheckPassword(oldPw, stored))) throw new UserErr("Mật khẩu cũ không đúng.");
        var hash = await Task.Run(() => Auth.HashPassword(newPw));
        lock (L) { db.SetPass(uid, hash); db.DelSessionsOf(uid); return new JObj { ["token"] = NewSession(uid) }; }
    }

    // ---------------- một kết nối
    public async Task Run(WebSocket ws, string ip, CancellationToken stop)
    {
        lock (L)
        {
            if (!limConn.Take(ip) || ipCount.GetValueOrDefault(ip) >= 8) { _ = ws.CloseAsync((WebSocketCloseStatus)4029, "too many", CancellationToken.None); return; }
            ipCount[ip] = ipCount.GetValueOrDefault(ip) + 1;
            if (handlers == null) BuildHandlers();
        }
        var c = new Conn(ws, ip);
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(stop);
        var sender = c.SendLoop(cts.Token);
        var buf = new byte[64 * 1024 + 1]; int len = 0;
        try
        {
            while (ws.State == WebSocketState.Open)
            {
                var r = await ws.ReceiveAsync(new ArraySegment<byte>(buf, len, buf.Length - len), cts.Token);
                if (r.MessageType == WebSocketMessageType.Close) break;
                len += r.Count;
                if (len > 64 * 1024) { c.Close(1009, "too big"); break; }
                if (!r.EndOfMessage) continue;
                int n = len; len = 0;
                if (r.MessageType == WebSocketMessageType.Binary) { var b = buf.AsSpan(0, n).ToArray(); lock (L) { if (c.limMsg.Take()) OnVoice(c, b); else c.Strike(); } continue; }
                await OnText(c, Encoding.UTF8.GetString(buf, 0, n));
            }
        }
        catch (Exception) { }
        finally
        {
            lock (L)
            {
                int k = ipCount.GetValueOrDefault(ip) - 1; if (k <= 0) ipCount.Remove(ip); else ipCount[ip] = k;
                if (!c.replaced) Detach(c); else c.user = null;
            }
            c.Close(1000, "bye");
            cts.CancelAfter(TimeSpan.FromSeconds(3));
            try { await sender; } catch { }
        }
    }
    async Task OnText(Conn c, string text)
    {
        JObj m; string t; object rid;
        lock (L)
        {
            if (!c.limMsg.Take()) { c.Strike(); return; }
            if (!Json.TryParse(text, out var o) || !(o is JObj mo) || !(mo.GetValueOrDefault("t") is string tt)) { c.Strike(5); return; }
            m = mo; t = tt; rid = m.GetValueOrDefault("rid");
            if (t == "in")
            {
                if (c.user == null || c.room == null) return;
                if (!c.limInput.Take()) { c.Strike(); return; }
                c.room.Input(c.user.id, m); return;
            }
            if (t == "ping") { c.Send(new JObj("pong") { ["c"] = m.GetValueOrDefault("c") }); return; }
            if (!Async15.Contains(t))
            {
                if (!handlers.TryGetValue(t, out var h)) { c.Strike(5); return; }
                try { var res = h(c, m); Reply(c, rid, res); }
                catch (UserErr e) { ReplyErr(c, rid, e.Message); }
                catch (Exception e) { ReplyErr(c, rid, "Lỗi máy chủ."); Log("error", t, e); }
                return;
            }
        }
        try
        {
            var res = t == "register" ? await Register(c, m) : t == "login" ? await Login(c, m) : t == "password" ? await Password(c, m) : await Run15(t, c, m);
            lock (L) Reply(c, rid, res);
        }
        catch (UserErr e) { lock (L) ReplyErr(c, rid, e.Message); }
        catch (Exception e) { lock (L) ReplyErr(c, rid, "Lỗi máy chủ."); Log("error", t, e); }
    }
    static void Reply(Conn c, object rid, JObj r)
    {
        if (rid == null) return;
        var o = new JObj("res") { ["rid"] = rid, ["ok"] = true };
        if (r != null) foreach (var kv in r) o[kv.Key] = kv.Value;
        c.Send(o);
    }
    static void ReplyErr(Conn c, object rid, string err) { if (rid != null) c.Send(new JObj("res") { ["rid"] = rid, ["ok"] = false, ["err"] = err }); }

    // ---------------- voice: chỉ người từ 18 tuổi, bấm giữ để nói. Gói μ-law 8 kHz, máy chủ chuyển cho người ở gần.
    void OnVoice(Conn c, byte[] buf)
    {
        var u = c.user; if (u == null || c.room == null || u.agegrp != "adult") return;
        if (buf.Length < 2 || buf.Length > 700 || buf[0] != 1) { c.Strike(); return; }
        if (!c.limVoice.Take()) return;
        var o = new byte[buf.Length + 4]; o[0] = 1; BitConverter.TryWriteBytes(o.AsSpan(1, 4), (uint)u.id); buf.AsSpan(1).CopyTo(o.AsSpan(5));
        foreach (var m in c.room.VoiceTargets(u.id))
        {
            if (m.user.save.mutes.Contains((int)u.id)) continue;
            if (Blocked(u.id, m.user.id)) continue;
            m.conn.SendBin(o);
        }
    }

    // ---------------- vòng lặp các phòng: 60 lần mỗi giây
    public void TickRooms(float dt)
    {
        lock (L)
        {
            foreach (var r in rooms.Values.ToList())
            {
                try { r.Tick(dt); } catch (Exception e) { Log("room error", r.code, e); r.Close(); }
            }
        }
    }
    public void AfterAvatar(long uid)
    {
        var row = db.UserById(uid);
        if (online.TryGetValue(uid, out var c) && c.user != null) { c.user.avatarVer = row.avatarVer; c.Send(new JObj("me") { ["user"] = c.user.MeInfo() }); c.room?.Sync(); }
        NotifyFriends(uid);
    }
    public int OnlineCount { get { lock (L) return online.Count; } }
    public int RoomCount { get { lock (L) return rooms.Count; } }
}
