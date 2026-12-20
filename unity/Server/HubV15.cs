// Bản 15: đồng ý điều khoản, tài khoản khách (nâng cấp giữ tiến trình), xoá tài khoản, quên mật khẩu qua email,
// trang quản trị, báo lỗi tự động, sao lưu mỗi ngày, chống đăng ký hàng loạt và spam chat,
// cấu hình theo vùng phát hành (nhãn tuổi, giới hạn giờ chơi cho người dưới 18, chế độ ít máu).
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using TDM.Core;

namespace TDM.Server;

// cấu hình vùng phát hành: data/region.json (chưa có thì máy chủ ghi bản mẫu theo biến môi trường REGION=vn hoặc global)
public class RegionCfg
{
    public string id = "global", label = "18+"; public bool teenLimit, lowGore; public int teenMin = 180, tz = 7;
    public JObj ToJ() => new() { ["id"] = id, ["label"] = label, ["teenLimit"] = teenLimit, ["teenMin"] = teenMin, ["lowGore"] = lowGore, ["tz"] = tz };
    public static RegionCfg Preset(string id) => id == "vn" ? new RegionCfg { id = "vn", label = "18+", teenLimit = true, lowGore = true, teenMin = 180, tz = 7 } : new RegionCfg();
    public static RegionCfg From(object o, RegionCfg b)
    {
        var r = new RegionCfg { id = Json.Get(o, "id") as string ?? b.id, label = Json.Get(o, "label") as string ?? b.label, teenLimit = Json.Get(o, "teenLimit") is bool t ? t : b.teenLimit, lowGore = Json.Get(o, "lowGore") is bool g ? g : b.lowGore, teenMin = Json.I(Json.Get(o, "teenMin"), b.teenMin), tz = Json.I(Json.Get(o, "tz"), b.tz) };
        if (!new[] { "18+", "16+", "12+", "00+" }.Contains(r.label)) r.label = "18+";
        r.teenMin = Math.Clamp(r.teenMin, 30, 1440); r.tz = Math.Clamp(r.tz, -12, 14); return r;
    }
}

// gửi email lấy lại mật khẩu qua SMTP. Không có cấu hình thì tắt (không gửi gì, báo rõ cho người chơi).
public static class Mailer
{
    static string host, user, pass, from; static int port = 587; static bool ssl = true;
    public static bool On => host != null && from != null;
    public static void Load()
    {
        string E(string k) => Environment.GetEnvironmentVariable(k) is string v && v.Trim().Length > 0 ? v.Trim() : null;
        host = E("SMTP_HOST"); user = E("SMTP_USER"); pass = E("SMTP_PASS"); from = E("SMTP_FROM") ?? user;
        if (int.TryParse(E("SMTP_PORT"), out var p)) port = p; ssl = E("SMTP_SSL") != "0";
    }
    public static async Task<bool> Send(string to, string subject, string body)
    {
        if (!On) return false;
        try
        {
#pragma warning disable SYSLIB0014
            using var cl = new System.Net.Mail.SmtpClient(host, port) { EnableSsl = ssl, Timeout = 15000 };
            if (user != null) cl.Credentials = new System.Net.NetworkCredential(user, pass);
            using var msg = new System.Net.Mail.MailMessage(from, to, subject, body) { BodyEncoding = Encoding.UTF8, SubjectEncoding = Encoding.UTF8 };
            await cl.SendMailAsync(msg);
#pragma warning restore SYSLIB0014
            return true;
        }
        catch (Exception e) { Console.WriteLine(DateTime.UtcNow.ToString("o") + " mail lỗi: " + e.Message); return false; }
    }
}

public partial class Hub
{
    readonly Limiter limRegAll = new(60, 60 / 3600.0), limGuest = new(10, 10 / 3600.0), limGuestAll = new(120, 120 / 3600.0), limForgot = new(5, 5 / 3600.0), limForgotUser = new(3, 3 / 3600.0);
    public readonly Limiter limCrash = new(30, 30 / 3600.0);
    static readonly HashSet<string> Async15 = new() { "register", "login", "password", "guest.upgrade", "pw.reset", "account.delete", "email.set" };
    static string Fail2(string s) => throw new UserErr(s);
    public static RegionCfg Region = new();
    public static string DataDir = "data";

    public static void LoadRegion(string dataDir)
    {
        DataDir = dataDir;
        var f = Path.Combine(dataDir, "region.json"); var pre = RegionCfg.Preset((Environment.GetEnvironmentVariable("REGION") ?? "global").Trim().ToLowerInvariant());
        if (!File.Exists(f)) { File.WriteAllText(f, Json.Write(pre.ToJ())); Region = pre; return; }
        Region = Json.TryParse(File.ReadAllText(f), out var o) ? RegionCfg.From(o, pre) : pre;
    }
    public static string MaskEmail(string e)
    {
        if (string.IsNullOrEmpty(e)) return null; int at = e.IndexOf('@'); if (at < 1) return null;
        return e[0] + new string('*', Math.Max(1, Math.Min(5, at - 1))) + e.Substring(at);
    }
    static string BanText(UserRow r)
    {
        var why = r.banReason ?? "vi phạm luật chơi";
        if (r.banUntil > 0) return $"Tài khoản bị khoá tới {DateTimeOffset.FromUnixTimeMilliseconds(r.banUntil).ToOffset(TimeSpan.FromHours(Region.tz)):dd/MM/yyyy HH:mm}: {why}.";
        return "Tài khoản đã bị khoá: " + why + ".";
    }
    static User NeedTerms(Conn c) { var u = Need(c); if (u.terms < Proto.TERMS_VER) Fail("Bạn cần đồng ý Điều khoản sử dụng trước khi chơi."); return u; }

    // ---------------- giờ chơi của người dưới 18 (khi vùng phát hành bật giới hạn). Đếm khi ở trong phòng, lưu theo ngày.
    long playTickAt = Now;
    string Today() => DateTimeOffset.UtcNow.ToOffset(TimeSpan.FromHours(Region.tz)).ToString("yyyy-MM-dd");
    bool Limited(User u) => Region.teenLimit && u != null && u.agegrp != "adult" && !u.IsAdmin;
    int PlayLeftMin(User u) => Math.Max(0, Region.teenMin - (int)(db.PlaySecs(u.id, Today()) / 60));
    void PushPlay(Conn c)
    {
        if (c.user == null || c.web) return;
        c.Send(new JObj("play") { ["limited"] = Limited(c.user), ["left"] = Limited(c.user) ? PlayLeftMin(c.user) : -1, ["limit"] = Region.teenMin, ["region"] = Region.ToJ() });
    }
    void CheckPlay(User u) { if (Limited(u) && PlayLeftMin(u) <= 0) Fail($"Hôm nay bạn đã chơi đủ {Region.teenMin} phút. Chơi quá {Region.teenMin} phút một ngày sẽ ảnh hưởng xấu đến sức khoẻ. Hẹn gặp lại ngày mai!"); }
    void TickPlay()
    {
        long now = Now; double dt = Math.Clamp((now - playTickAt) / 1000.0, 0, 300); playTickAt = now;
        if (!Region.teenLimit) return; string day = Today();
        foreach (var c in online.Values.ToList())
        {
            var u = c.user; if (!Limited(u) || c.room == null) continue;
            int before = PlayLeftMin(u); db.AddPlay(u.id, day, dt); int left = PlayLeftMin(u);
            if (left != before) PushPlay(c);
            if (before > 15 && left <= 15) c.Send(new JObj("notice") { ["text"] = $"Còn {left} phút chơi hôm nay. Nhớ nghỉ mắt và vận động nhé." });
            else if (before > 5 && left <= 5) c.Send(new JObj("notice") { ["text"] = $"Còn {left} phút chơi hôm nay." });
            if (left <= 0 && before > 0)
            {
                c.Send(new JObj("notice") { ["text"] = $"Bạn đã chơi đủ {Region.teenMin} phút hôm nay. Chơi quá {Region.teenMin} phút một ngày sẽ ảnh hưởng xấu đến sức khoẻ." });
                if (c.room != null && c.room.state == "lobby") LeaveRoom(c); // đang dở ván thì cho chơi nốt ván, không vào ván mới
            }
        }
    }

    // ---------------- chống spam chat: lặp lại một câu, gửi link, nhắn dồn dập thì bị tắt chat ngắn hạn (tăng dần)
    static readonly Regex LinkRe = new(@"(https?://|www\.|\b[a-z0-9-]{2,}\.(com|net|org|vn|io|gg|xyz|me|ly|ru|info|co|app|link|top)\b)", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
    static string MuteText(Conn c) => $"Bạn bị tạm tắt chat {Math.Max(1, (int)Math.Ceiling((c.muteUntil - Now) / 1000.0))} giây vì gửi quá nhiều tin.";
    void ChatOver(Conn c)
    {
        long now = Now; c.overs.Enqueue(now); while (c.overs.Count > 0 && now - c.overs.Peek() > 60_000) c.overs.Dequeue();
        if (c.overs.Count >= 4)
        {
            c.muteLen = c.muteLen <= 0 ? 30_000 : Math.Min(600_000, c.muteLen * 2); c.muteUntil = now + c.muteLen; c.overs.Clear();
            c.Send(new JObj("notice") { ["text"] = MuteText(c) });
            if (c.user != null) Log("chat.mute", c.user.id, c.muteLen / 1000);
        }
    }
    void SpamCheck(Conn c, string text, bool quick)
    {
        long now = Now; string key = Regex.Replace(text.ToLowerInvariant(), @"[\s\p{P}]+", "");
        c.recent.Enqueue((key, now)); while (c.recent.Count > 0 && now - c.recent.Peek().at > 30_000) c.recent.Dequeue();
        if (!quick && c.recent.Count(x => x.key == key) >= 3) { ChatOver(c); Fail("Đừng gửi lặp lại một tin nhắn."); }
        if (quick && c.recent.Count(x => x.key == key) >= 5) { ChatOver(c); Fail("Đừng gửi lặp lại một tin nhắn."); }
        if (!quick && LinkRe.IsMatch(text)) { ChatOver(c); Fail("Không gửi đường link trong game."); }
    }

    // ---------------- việc định kỳ (mỗi phút, trong khoá L)
    long lastGuestSweep;
    void Housekeep15()
    {
        long now = Now;
        db.CleanResets(now); db.CleanQuests(DateTime.UtcNow.AddDays(-3).ToString("yyyy-MM-dd")); db.CleanPlay(DateTime.UtcNow.AddDays(-3).ToString("yyyy-MM-dd")); db.CleanAdDays(DateTime.UtcNow.AddDays(-3).ToString("yyyy-MM-dd"));
        foreach (var k in adTickets.Where(kv => now - kv.Value.at > 600_000).Select(kv => kv.Key).ToList()) adTickets.Remove(k);
        TickPlay();
        if (now - lastGuestSweep > 3_600_000)
        {
            lastGuestSweep = now; int n = 0;
            foreach (var id in db.StaleGuests(now - 7 * 86_400_000L)) { if (online.ContainsKey(id) || rooms.Values.Any(r => r.members.ContainsKey(id))) continue; db.DeleteUser(id); n++; }
            if (n > 0) Log("guest.cleanup", n);
        }
        // sao lưu mỗi ngày (theo giờ UTC), giữ BACKUP_KEEP bản gần nhất (mặc định 14)
        var day = DateTime.UtcNow.ToString("yyyy-MM-dd");
        if (db.GetMeta("backup_day") != day) { try { Backup(); } catch (Exception e) { Log("backup lỗi", e.Message); db.SetMeta("backup_day", day); } }
    }
    public string Backup()
    {
        var dir = Path.Combine(DataDir, "backup"); Directory.CreateDirectory(dir);
        var day = DateTime.UtcNow.ToString("yyyy-MM-dd"); var f = Path.Combine(dir, "tdm-" + day + ".sqlite");
        db.BackupTo(f);
        var cf = Path.Combine(DataDir, "content.json"); if (File.Exists(cf)) File.Copy(cf, Path.Combine(dir, "content-" + day + ".json"), true);
        var rf = Path.Combine(DataDir, "region.json"); if (File.Exists(rf)) File.Copy(rf, Path.Combine(dir, "region-" + day + ".json"), true);
        int keep = int.TryParse(Environment.GetEnvironmentVariable("BACKUP_KEEP"), out var k) ? Math.Clamp(k, 1, 365) : 14;
        foreach (var pat in new[] { "tdm-*.sqlite", "content-*.json", "region-*.json" })
            foreach (var old in Directory.GetFiles(dir, pat).OrderByDescending(x => x).Skip(keep)) File.Delete(old);
        db.SetMeta("backup_day", day); Log("backup", f);
        return f;
    }

    // ---------------- báo lỗi tự động từ game (HTTP POST /crash, không cần đăng nhập)
    readonly HashSet<string> crashSeen = new();
    public void Crash(string ip, long uid, object o)
    {
        string S(string k, int max) { var v = Json.Get(o, k) as string ?? ""; v = Regex.Replace(v, "[\u0000-\u0008\u000b\u000c\u000e-\u001f]", ""); return v.Length > max ? v.Substring(0, max) : v; }
        string msg = S("msg", 400).Trim(), stack = S("stack", 3000), ver = S("ver", 20), plat = S("plat", 60) + " " + S("dev", 80);
        if (msg.Length == 0) return;
        // chữ ký: câu lỗi bỏ số + 3 dòng đầu của ngăn xếp gọi hàm
        var head = Regex.Replace(msg, @"\d+", "#") + "|" + string.Join("|", stack.Split('\n').Take(3).Select(x => Regex.Replace(x.Trim(), @"\d+", "#")));
        var sig = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(head))).Substring(0, 24);
        bool fresh = crashSeen.Add(sig + "|" + (uid > 0 ? uid.ToString() : ip)); if (crashSeen.Count > 20000) crashSeen.Clear();
        db.AddCrash(sig, ver, plat.Trim(), msg, stack, fresh, Now);
    }

    void AfterAttach15(Conn c) => PushPlay(c);

    // ---------------- quảng cáo có thưởng: máy chủ phát vé trước khi chiếu, chỉ nhận vé sau ít nhất AD_MIN_SEC giây,
    // mỗi vé dùng một lần, tối đa AD_DAY quảng cáo một ngày. (Khi gắn AdMob thật nên bật thêm xác minh phía máy chủ SSV.)
    readonly Dictionary<string, (long uid, string key, long at)> adTickets = new();
    JObj AdInfo(User u)
    {
        var counts = db.AdCounts(u.id); var items = new List<object>();
        foreach (var kind in Shop.Kinds) foreach (var it in Shop.List(kind)) if (it.ads > 0) items.Add(new JObj { ["kind"] = kind, ["id"] = it.id, ["need"] = it.ads, ["seen"] = counts.GetValueOrDefault(Shop.Key(kind, it.id)), ["owned"] = u.Owned.Contains(Shop.Key(kind, it.id)) });
        return new JObj { ["items"] = items, ["today"] = db.AdCount(u.id, "day:" + Today()), ["max"] = Shop.AD_DAY, ["childSafe"] = u.agegrp != "adult" };
    }

    async Task<JObj> Run15(string t, Conn c, JObj m)
    {
        switch (t)
        {
            case "guest.upgrade": return await GuestUpgrade(c, m);
            case "pw.reset": return await PwReset(c, m);
            case "account.delete": return await AccountDelete(c, m);
            case "email.set": return await EmailSet(c, m);
        }
        throw new UserErr("Yêu cầu không có.");
    }

    void AddHandlers15()
    {
        // các việc cần đồng ý điều khoản trước
        foreach (var k in new[] { "room.quick", "room.create", "room.join", "room.invite", "chat", "dm", "shop.buy", "friend.add", "friend.accept" })
        {
            var h0 = handlers[k]; bool room = k == "room.quick" || k == "room.create" || k == "room.join";
            handlers[k] = (c, m) => { var u = NeedTerms(c); if (room) CheckPlay(u); return h0(c, m); };
        }
        handlers["terms.accept"] = (c, m) =>
        {
            var u = Need(c); if (Json.I(m.GetValueOrDefault("ver"), 0) != Proto.TERMS_VER) Fail("Điều khoản vừa được cập nhật, hãy đọc lại bản mới.");
            db.SetTerms(u.id, Proto.TERMS_VER); u.terms = Proto.TERMS_VER; Log("terms", u.id, Proto.TERMS_VER);
            return new JObj { ["user"] = u.MeInfo() };
        };
        handlers["ad.info"] = (c, m) => AdInfo(Need(c));
        handlers["ad.start"] = (c, m) =>
        {
            var u = NeedTerms(c); if (!c.limSocial.Take()) Fail("Chậm lại một chút.");
            string kind = m.GetValueOrDefault("kind") as string ?? "", id = m.GetValueOrDefault("id") as string ?? ""; var it = Shop.Get(kind, id);
            if (it == null || it.ads <= 0) Fail("Món này không mở bằng quảng cáo.");
            if (u.Owned.Contains(Shop.Key(kind, id))) Fail("Bạn đã có món này rồi.");
            if (db.AdCount(u.id, "day:" + Today()) >= Shop.AD_DAY) Fail($"Hôm nay bạn đã xem đủ {Shop.AD_DAY} quảng cáo. Mai quay lại nhé.");
            foreach (var k in adTickets.Where(kv => kv.Value.uid == u.id).Select(kv => kv.Key).ToList()) adTickets.Remove(k);
            var t = Auth.NewToken(); adTickets[t] = (u.id, Shop.Key(kind, id), Now);
            return new JObj { ["ticket"] = t, ["minSec"] = Shop.AD_MIN_SEC, ["childSafe"] = u.agegrp != "adult" };
        };
        handlers["ad.done"] = (c, m) =>
        {
            var u = Need(c); var t = m.GetValueOrDefault("ticket") as string ?? "";
            if (!adTickets.TryGetValue(t, out var tk) || tk.uid != u.id) Fail("Lượt xem không hợp lệ, hãy thử lại.");
            adTickets.Remove(t);
            if (Now - tk.at < Shop.AD_MIN_SEC * 1000L) { c.Strike(5); Fail("Quảng cáo chưa xem xong."); }
            if (Now - tk.at > 600_000) Fail("Lượt xem đã quá hạn, hãy thử lại.");
            if (db.AdCount(u.id, "day:" + Today()) >= Shop.AD_DAY) Fail($"Hôm nay bạn đã xem đủ {Shop.AD_DAY} quảng cáo.");
            db.AdAdd(u.id, "day:" + Today()); db.AdAdd(u.id, tk.key);
            var parts = tk.key.Split(':'); var it = Shop.Get(parts[0], parts[1]); int seen = db.AdCount(u.id, tk.key); string note;
            if (it != null && seen >= it.ads && !u.owned.Contains(tk.key))
            {
                db.AddOwned(u.id, tk.key); u.owned = Shop.Parse(db.UserById(u.id).owned);
                if (parts[0] == "fur") u.save.fur = parts[1]; else if (parts[0] == "skin") u.save.skin = parts[1]; else if (parts[0] == "weap") u.save.weap = Catalog.WJoin(parts[1], Catalog.WGlove(u.save.weap)); else if (parts[0] == "glove") u.save.weap = Catalog.WJoin(Catalog.WMain(u.save.weap), parts[1]); else if (parts[0] == "acc") u.save.acc = AccSlots.With(u.save.acc, parts[1]); else if (parts[0] == "sling") u.save.sling = parts[1]; else if (parts[0] == "fx") u.save.fx = parts[1];
                u.Lock(); db.SetSave(u.id, Json.Write(u.save.ToJ())); note = "Đã mở " + it.name + "!"; Log("ad.unlock", u.id, tk.key);
            }
            else note = $"Đã xem {seen}/{it?.ads ?? 0} quảng cáo.";
            var r = AdInfo(u); r["note"] = note; r["user"] = u.MeInfo(); r["save"] = u.save.ToJ(); return r;
        };
        handlers["play"] = (c, m) => { var u = Need(c); return new JObj { ["limited"] = Limited(u), ["left"] = Limited(u) ? PlayLeftMin(u) : -1, ["limit"] = Region.teenMin, ["region"] = Region.ToJ() }; };
        // chơi bằng tài khoản khách: không mật khẩu, vẫn hỏi ngày sinh để áp luật tuổi
        handlers["guest"] = (c, m) =>
        {
            if (c.user != null) Fail("Bạn đã đăng nhập."); CheckMaint(c, false);
            if (!limGuest.Can(c.ip) || !limGuestAll.Can("all")) Fail("Tạo tài khoản khách quá nhiều lần, hãy thử lại sau.");
            var dob = m.GetValueOrDefault("dob") as string; var age = Proto.AgeOf(dob); if (age == null || age > 120) Fail("Ngày sinh không hợp lệ.");
            var grp = Proto.AgeGroup(age); if (grp == "child") Fail("Bạn cần từ 13 tuổi trở lên để chơi online.");
            limGuest.Take(c.ip); limGuestAll.Take("all");
            string name = null; for (int i = 0; i < 20 && name == null; i++) { var n = "khach_" + RandomNumberGenerator.GetInt32(100000, 1000000); if (db.UserByName(n) == null) name = n; }
            if (name == null) Fail("Máy chủ bận, hãy thử lại.");
            long id = db.AddGuest(name, "Khách " + name.Substring(name.Length - 4), dob, grp, Json.Write(Proto.CleanSave(m.GetValueOrDefault("save")).ToJ()), Now);
            Log("guest", id, grp);
            var u = Attach(c, db.UserById(id));
            return new JObj { ["token"] = NewSession(id), ["user"] = u.MeInfo(), ["save"] = u.save.ToJ(), ["news"] = News() };
        };
        // quên mật khẩu: gửi mã 6 số tới email của tài khoản. Luôn trả cùng một câu để không lộ tài khoản nào có email.
        handlers["pw.forgot"] = (c, m) =>
        {
            if (!Mailer.On) Fail("Máy chủ chưa bật gửi email nên chưa lấy lại mật khẩu bằng email được. Hãy liên hệ quản trị viên.");
            if (!limForgot.Take(c.ip)) Fail("Bạn đã yêu cầu nhiều lần, hãy thử lại sau.");
            var name = (m.GetValueOrDefault("username") as string ?? "").Trim().ToLowerInvariant();
            var row = Proto.OkUsername(name) ? db.UserByName(name) : null;
            if (row != null && !row.guest && row.email != null && limForgotUser.Take(name))
            {
                var code = RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("000000");
                db.SetReset(row.id, Auth.TokenHash(code), Now + 15 * 60_000);
                string to = row.email, who = row.username;
                _ = Task.Run(() => Mailer.Send(to, "The Deadly Monkey: mã lấy lại mật khẩu",
                    $"Mã lấy lại mật khẩu cho tài khoản {who}: {code}\n\nMã dùng được 15 phút. Nếu bạn không yêu cầu, hãy bỏ qua email này.\n\nYour The Deadly Monkey password reset code for {who}: {code} (valid 15 minutes). If you did not ask for it, ignore this email."));
                Log("pw.forgot", row.id);
            }
            return new JObj { ["note"] = "Nếu tài khoản này có email, mã gồm 6 số đã được gửi tới email đó. Mã dùng được 15 phút." };
        };
        // ---- quản trị (trang web /admin và màn quản trị trong game)
        handlers["admin.reports2"] = (c, m) =>
        {
            NeedAdmin(c); bool handled = m.GetValueOrDefault("handled") is true;
            return new JObj { ["list"] = db.Reports(!handled, 100).Select(r => (object)new JObj { ["id"] = r.id, ["at"] = r.at, ["from"] = r.reporterName, ["target"] = r.target, ["name"] = r.targetName, ["display"] = r.targetDisplay, ["reason"] = r.reason, ["note"] = r.note, ["chat"] = Json.TryParse(r.context, out var cx) ? cx : null, ["banned"] = r.banned, ["total"] = r.total }).ToList() };
        };
        handlers["admin.user"] = (c, m) =>
        {
            NeedAdmin(c); var q = (m.GetValueOrDefault("q") as string ?? "").Trim(); if (q.Length < 2) Fail("Nhập ít nhất 2 ký tự.");
            return new JObj { ["list"] = db.FindUsers(q, 30).Select(r => (object)new JObj { ["id"] = r.id, ["username"] = r.username, ["display"] = r.display, ["group"] = r.agegrp, ["guest"] = r.guest, ["banned"] = r.banned, ["reason"] = r.banReason, ["until"] = r.banUntil, ["games"] = r.games, ["created"] = r.created, ["seen"] = r.lastSeen, ["online"] = online.ContainsKey(r.id), ["admin"] = r.IsAdmin, ["reports"] = db.Scalar("SELECT COUNT(*) FROM reports WHERE target = $1", r.id) }).ToList() };
        };
        handlers["admin.crashes"] = (c, m) =>
        {
            NeedAdmin(c);
            return new JObj { ["list"] = db.Crashes(60).Select(x => (object)new JObj { ["id"] = x.id, ["ver"] = x.ver, ["plat"] = x.platform, ["msg"] = x.msg, ["stack"] = x.stack, ["first"] = x.first, ["last"] = x.last, ["n"] = x.n, ["users"] = x.users }).ToList() };
        };
        handlers["admin.crashclear"] = (c, m) => { var a = NeedAdmin(c); db.ClearCrashes(); Log("admin.crashclear", a.username); return new JObj { ["ok"] = "Đã xoá danh sách lỗi." }; };
        handlers["admin.backup"] = (c, m) => { var a = NeedAdmin(c); var f = Backup(); Log("admin.backup", a.username); return new JObj { ["ok"] = "Đã sao lưu: " + Path.GetFileName(f) }; };
        handlers["admin.server"] = (c, m) =>
        {
            NeedAdmin(c);
            return new JObj { ["users"] = db.CountUsers(), ["guests"] = db.CountGuests(), ["online"] = online.Count, ["rooms"] = rooms.Count, ["reports"] = db.CountOpenReports(), ["anomalies"] = Room.Anomalies, ["mail"] = Mailer.On, ["backup"] = db.GetMeta("backup_day"), ["region"] = Region.ToJ(), ["proto"] = Proto.PROTO };
        };
    }

    async Task<JObj> GuestUpgrade(Conn c, JObj m)
    {
        string username, pw, display, email; long uid;
        lock (L)
        {
            var u = Need(c); if (!u.guest) Fail("Tài khoản này đã là tài khoản thường."); uid = u.id;
            if (!limRegTry.Take(c.ip)) Fail("Thử quá nhiều lần, hãy đợi một lúc.");
            username = (m.GetValueOrDefault("username") as string ?? "").Trim().ToLowerInvariant();
            if (!Proto.OkUsername(username)) Fail("Tên đăng nhập 3-16 ký tự: chữ thường không dấu, số, dấu _.");
            if (Proto.IsGuestName(username)) Fail("Tên bắt đầu bằng khach_ dành cho tài khoản khách.");
            if (!Proto.OkPassword(m.GetValueOrDefault("password"))) Fail("Mật khẩu cần ít nhất 8 ký tự.");
            pw = (string)m["password"]; if (pw.ToLowerInvariant().Contains(username)) Fail("Mật khẩu không được chứa tên đăng nhập.");
            display = Proto.CleanName(m.GetValueOrDefault("display") ?? u.display); if (display == null) Fail("Tên hiển thị 2-20 ký tự.");
            email = m.GetValueOrDefault("email") is string es && es.Trim().Length > 0 ? Proto.CleanEmail(es) ?? Fail2("Email không hợp lệ.") : null;
            if (db.UserByName(username) != null) Fail("Tên đăng nhập này đã có người dùng.");
        }
        var hash = await Task.Run(() => Auth.HashPassword(pw));
        lock (L)
        {
            var u = Need(c); if (u.id != uid || !u.guest) Fail("Tài khoản đã thay đổi, hãy thử lại.");
            if (db.UserByName(username) != null) Fail("Tên đăng nhập này đã có người dùng.");
            db.Upgrade(uid, username, hash, display, email); db.DelSessionsOf(uid);
            var refErr = db.UInt(uid, "ref_by") == 0 ? SetRef(uid, m.GetValueOrDefault("ref"), c.dev) : null;
            u.username = username; u.display = display; u.guest = false; u.email = email;
            NotifyFriends(uid); c.room?.Sync(); Log("guest.upgrade", uid, username);
            return new JObj { ["token"] = NewSession(uid), ["user"] = u.MeInfo(), ["note"] = "Đã nâng cấp. Tiến trình và đồ của bạn được giữ nguyên." };
        }
    }
    async Task<JObj> PwReset(Conn c, JObj m)
    {
        long uid; string pw;
        lock (L)
        {
            if (!limLoginIp.Take(c.ip)) Fail("Thử quá nhiều lần, hãy đợi vài phút.");
            var name = (m.GetValueOrDefault("username") as string ?? "").Trim().ToLowerInvariant(); var code = (m.GetValueOrDefault("code") as string ?? "").Trim();
            var row = Proto.OkUsername(name) ? db.UserByName(name) : null; var rs = row != null ? db.GetReset(row.id) : null;
            if (row == null || rs == null || rs.Value.expires < Now || rs.Value.tries >= 5) Fail("Mã không đúng hoặc đã hết hạn.");
            if (!CryptographicOperations.FixedTimeEquals(Encoding.ASCII.GetBytes(Auth.TokenHash(code)), Encoding.ASCII.GetBytes(rs.Value.code))) { db.ResetTry(row.id); Fail("Mã không đúng hoặc đã hết hạn."); }
            if (!Proto.OkPassword(m.GetValueOrDefault("newPassword"))) Fail("Mật khẩu mới cần ít nhất 8 ký tự.");
            pw = (string)m["newPassword"]; if (pw.ToLowerInvariant().Contains(name)) Fail("Mật khẩu không được chứa tên đăng nhập.");
            uid = row.id; db.ResetTry(row.id);
        }
        var hash = await Task.Run(() => Auth.HashPassword(pw));
        lock (L)
        {
            db.SetPass(uid, hash); db.DelSessionsOf(uid); db.DelReset(uid); Log("pw.reset", uid);
            if (online.TryGetValue(uid, out var oc) && oc != c) { oc.Send(new JObj("kicked") { ["reason"] = "Mật khẩu vừa được đổi." }); oc.Close(4001, "pw"); }
            return new JObj { ["note"] = "Đã đổi mật khẩu. Hãy đăng nhập bằng mật khẩu mới." };
        }
    }
    async Task<JObj> EmailSet(Conn c, JObj m)
    {
        long uid; string stored, pw, email;
        lock (L)
        {
            var u = Need(c); if (u.guest) Fail("Hãy nâng cấp tài khoản khách trước."); uid = u.id; stored = db.UserById(uid).pass;
            pw = m.GetValueOrDefault("password") as string ?? "";
            email = m.GetValueOrDefault("email") is string es && es.Trim().Length > 0 ? Proto.CleanEmail(es) ?? Fail2("Email không hợp lệ.") : null;
            if (!limLoginUser.Can(u.username)) Fail("Sai quá nhiều lần, hãy đợi 15 phút.");
        }
        if (!await Task.Run(() => Auth.CheckPassword(pw, stored))) { lock (L) { var u = Need(c); limLoginUser.Take(u.username); } throw new UserErr("Mật khẩu không đúng."); }
        lock (L) { var u = Need(c); db.SetEmail(uid, email); u.email = email; return new JObj { ["user"] = u.MeInfo(), ["note"] = email == null ? "Đã gỡ email." : "Đã lưu email để lấy lại mật khẩu." }; }
    }
    async Task<JObj> AccountDelete(Conn c, JObj m)
    {
        long uid; string stored = null, pw = null; bool guest;
        lock (L)
        {
            var u = Need(c); uid = u.id; guest = u.guest;
            if (u.IsAdmin) Fail("Không xoá được tài khoản quản trị trong game. Hãy bỏ quyền admin trước.");
            if (m.GetValueOrDefault("confirm") is not true) Fail("Cần xác nhận xoá tài khoản.");
            if (!guest) { stored = db.UserById(uid).pass; pw = m.GetValueOrDefault("password") as string ?? ""; if (!limLoginUser.Can(u.username)) Fail("Sai quá nhiều lần, hãy đợi 15 phút."); }
        }
        if (!guest && !await Task.Run(() => Auth.CheckPassword(pw, stored))) { lock (L) { var u = Need(c); limLoginUser.Take(u.username); } throw new UserErr("Mật khẩu không đúng."); }
        lock (L)
        {
            var u = Need(c); if (u.id != uid) Fail("Tài khoản đã thay đổi.");
            var friends = db.FriendsOf(uid).Where(f => f.ok).Select(f => f.id).ToList();
            LeaveRoom(c); Detach(c); db.DeleteUser(uid);
            foreach (var f in friends) PushFriends(f);
            Log("account.delete", uid, guest ? "guest" : "");
            return new JObj { ["note"] = "Đã xoá tài khoản và toàn bộ dữ liệu chơi." };
        }
    }
}
