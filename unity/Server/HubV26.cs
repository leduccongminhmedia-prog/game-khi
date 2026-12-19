// Bản 26: phát lại ván (tải qua HTTP), số đo FPS từ bản chơi thử, bản chơi thử kín bằng mã mời, lưu map tự làm trên máy chủ.
using System.Security.Cryptography;
using TDM.Core;

namespace TDM.Server;

public static class JExt { public static JObj Also(this JObj o, Action<JObj> f) { f(o); return o; } }

public partial class Hub
{
    // ---------------- phát lại: giữ 40 ván gần nhất trong bộ nhớ, mỗi ván 30 phút
    readonly Dictionary<string, (byte[] gz, long at)> replays = new();
    public string StoreReplay(ReplayRec rec)
    {
        var id = Convert.ToHexString(RandomNumberGenerator.GetBytes(8)).ToLowerInvariant();
        var text = rec.Text(); // chép chuỗi xong mới nén ở luồng khác (không giữ luồng phòng chơi)
        Task.Run(() =>
        {
            byte[] gz; try { gz = ReplayRec.Gzip(text); } catch (Exception e) { Log("replay gzip", e.Message); return; }
            lock (L)
            {
                replays[id] = (gz, Now);
                if (replays.Count > 40) foreach (var k in replays.OrderBy(kv => kv.Value.at).Take(replays.Count - 40).Select(kv => kv.Key).ToList()) replays.Remove(k);
            }
        });
        return id;
    }
    public byte[] GetReplay(string id) { lock (L) return replays.TryGetValue(id ?? "", out var r) && Now - r.at < 30 * 60_000 ? r.gz : null; }
    void Housekeep26()
    {
        foreach (var k in replays.Where(kv => Now - kv.Value.at > 30 * 60_000).Select(kv => kv.Key).ToList()) replays.Remove(k);
        db.PruneTele();
    }

    // ---------------- bản chơi thử kín: bật thì tài khoản mới (đăng ký hoặc khách) cần mã mời
    public bool BetaOn => db.GetMeta("beta_on") == "1";
    void BetaGate(JObj m)
    {
        if (!BetaOn) return;
        var code = (m.GetValueOrDefault("beta") as string ?? "").Trim().ToUpperInvariant();
        if (code.Length == 0) Fail("BETA: Bản chơi thử kín: cần mã mời để tạo tài khoản. Hỏi người làm game để lấy mã.");
        if (code.Length > 24 || !db.UseBeta(code)) Fail("BETA: Mã mời không đúng hoặc đã hết lượt.");
        Log("beta.use", code);
    }
    static string NewBetaCode() { const string ch = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789"; return "TDM-" + new string(Enumerable.Range(0, 6).Select(_ => ch[RandomNumberGenerator.GetInt32(ch.Length)]).ToArray()); }
    static string Clip(object o, int n) => o is string s ? new string(s.Where(ch => !char.IsControl(ch)).Take(n).ToArray()) : null;

    void AddHandlers26()
    {
        // tài khoản khách cũng qua cổng mã mời
        var g0 = handlers["guest"]; handlers["guest"] = (c, m) => { if (c.user == null) BetaGate(m); return g0(c, m); };
        handlers["beta.info"] = (c, m) => new JObj { ["on"] = BetaOn };
        // số đo khung hình: 1 lần mỗi 50 giây mỗi người
        handlers["tele"] = (c, m) =>
        {
            var u = Need(c); long now = Now;
            if (teleAt.TryGetValue(u.id, out var last) && now - last < 50_000) return new JObj();
            teleAt[u.id] = now;
            double Num(string k, double a, double b) => Math.Clamp(Json.Num(m.GetValueOrDefault(k)), a, b);
            db.AddTele(now, u.id, Clip(m.GetValueOrDefault("dev"), 60), Clip(m.GetValueOrDefault("os"), 60), Clip(m.GetValueOrDefault("gpu"), 60), (int)Num("q", -1, 3), Num("fps", 0, 300), Num("fmin", 0, 300), Num("ping", 0, 5000), (long)Num("mem", 0, 65536), Clip(m.GetValueOrDefault("ver"), 24), Clip(m.GetValueOrDefault("map"), 8));
            return new JObj();
        };
        handlers["admin.tele"] = (c, m) => { NeedAdmin(c); int days = Math.Clamp(Json.I(m.GetValueOrDefault("days"), 7), 1, 60); return new JObj { ["list"] = db.TeleByDevice(Now - days * 86_400_000L), ["days"] = days }; };
        handlers["admin.beta"] = (c, m) => { NeedAdmin(c); return new JObj { ["on"] = BetaOn, ["list"] = db.BetaCodes() }; };
        handlers["admin.betaset"] = (c, m) => { var a = NeedAdmin(c); bool on = Json.B(m.GetValueOrDefault("on")); db.SetMeta("beta_on", on ? "1" : null); Log("admin.beta", a.username, on); return new JObj { ["ok"] = on ? "Đã bật chơi thử kín: tài khoản mới cần mã mời." : "Đã tắt chơi thử kín: ai cũng tạo tài khoản được." }; };
        handlers["admin.betaadd"] = (c, m) =>
        {
            var a = NeedAdmin(c); int n = Math.Clamp(Json.I(m.GetValueOrDefault("n"), 1), 1, 50), uses = Math.Clamp(Json.I(m.GetValueOrDefault("uses"), 1), 1, 100);
            var note = Clip(m.GetValueOrDefault("note"), 60) ?? "";
            for (int i = 0; i < n; i++) db.AddBeta(NewBetaCode(), uses, note, Now);
            Log("admin.betaadd", a.username, n, uses); return new JObj { ["ok"] = $"Đã tạo {n} mã mời." };
        };
        handlers["admin.betadel"] = (c, m) => { var a = NeedAdmin(c); db.DelBeta(Clip(m.GetValueOrDefault("code"), 24) ?? ""); return new JObj { ["ok"] = "Đã xoá mã." }; };
        // ---------------- map tự làm: mỗi tài khoản lưu tối đa 8 mã trên máy chủ
        handlers["maps.list"] = (c, m) => { var u = Need(c); return new JObj { ["list"] = MapsOf(u.id) }; };
        handlers["maps.save"] = (c, m) =>
        {
            var u = NeedTerms(c); var code = m.GetValueOrDefault("code") as string ?? "";
            if (!Level2.Decode(code, out var cells, out var sd)) Fail("Mã bản đồ không đúng.");
            var pr = Level2.Problem(cells, false); if (pr != null) Fail(pr);
            var name = Proto.CleanName(m.GetValueOrDefault("name")) ?? "Bản đồ của tôi";
            var list = MapsOf(u.id).Cast<JObj>().ToList(); var norm = Level2.Encode(cells, sd);
            list.RemoveAll(x => x["code"] as string == norm); list.Insert(0, new JObj { ["code"] = norm, ["name"] = name });
            if (list.Count > 8) list.RemoveRange(8, list.Count - 8);
            db.SetMeta("maps:" + u.id, Json.Write(list)); return new JObj { ["list"] = list.Cast<object>().ToList(), ["code"] = norm };
        };
        handlers["maps.del"] = (c, m) =>
        {
            var u = Need(c); var code = m.GetValueOrDefault("code") as string ?? "";
            var list = MapsOf(u.id).Cast<JObj>().Where(x => x["code"] as string != code).ToList();
            db.SetMeta("maps:" + u.id, list.Count > 0 ? Json.Write(list) : null); return new JObj { ["list"] = list.Cast<object>().ToList() };
        };
    }
    readonly Dictionary<long, long> teleAt = new();
    List<object> MapsOf(long uid) { var s = db.GetMeta("maps:" + uid); return s != null && Json.TryParse(s, out var o) && o is List<object> l ? l.Where(x => x is JObj).ToList() : new List<object>(); }
}
