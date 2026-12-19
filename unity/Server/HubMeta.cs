// Bản 15 (phần 2): nhiệm vụ hằng ngày, quà đăng nhập 7 ngày, danh hiệu, biểu cảm, mã quà tặng, giới thiệu bạn bè,
// khởi động 1 chọi 1, bảo trì có đếm ngược, số liệu cho bảng quản trị. Máy chủ quyết định mọi phần thưởng.
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using TDM.Core;

namespace TDM.Server;

public partial class Hub
{
    readonly Limiter limCode = new(6, 6 / 3600.0);
    static string Yesterday(string day) => DateTime.ParseExact(day, "yyyy-MM-dd", null).AddDays(-1).ToString("yyyy-MM-dd");
    static long[] StatArr(User u) => new long[] { u.games, u.wins, u.rescues, u.catches, u.escapes, u.monGames, u.rpPeak };

    // ---------------- danh hiệu
    public string TitleOf(User u) { var id = u.title; var t = id != null ? Meta.Title(id) : null; return t != null && t.ok(StatArr(u)) ? t.name : null; }
    List<object> TitleList(User u) { var s = StatArr(u); return Meta.Titles.Select(t => (object)new JObj { ["id"] = t.id, ["name"] = t.name, ["nameEn"] = t.nameEn, ["need"] = t.need, ["needEn"] = t.needEn, ["open"] = t.ok(s), ["on"] = u.title == t.id }).ToList(); }

    // biểu cảm: số 0 (vẫy tay) ai cũng có; số khác phải mua
    public int EmoteOk(long uid, int k)
    {
        if (k <= 0 || k >= Catalog.Emote.Length) return 0;
        return online.TryGetValue(uid, out var c) && c.user != null && Shop.Owns(c.user.owned, "emo", Catalog.Emote[k]) ? k : 0;
    }

    // ---------------- nhiệm vụ hằng ngày: cộng tiến độ khi hết ván (gọi từ Room.Finish, trong khoá L)
    public void QuestProgress(long uid, Char c, bool won, bool mon, List<string> lines)
    {
        var day = Today(); db.Bump("games:" + day);
        foreach (var q in Meta.DailyQuests(uid, day))
        {
            int add = q.id switch
            {
                "play3" => 1, "win2" => won ? 1 : 0, "rescue2" => c.st.rescues, "fix3" => c.st.fixes, "escape1" => c.escaped ? 1 : 0,
                "catch3" => mon ? c.st.catches : 0, "swing5" => c.st.swings, "hide2" => c.st.hides, "nocatch" => c.escaped && c.arms == 2 && c.st.freed == 0 ? 1 : 0, _ => 0
            };
            if (add <= 0) continue;
            int before = db.QuestProg(uid, day, q.id, out bool cl); if (before >= q.target) continue;
            db.QuestAdd(uid, day, q.id, add);
            if (before + add >= q.target) lines.Add($"Xong nhiệm vụ: {q.name}. Nhận {q.reward} chuối ở mục Nhiệm vụ.");
        }
        RefCheck(uid);
    }
    JObj QuestInfo(User u)
    {
        var day = Today();
        return new JObj { ["day"] = day, ["list"] = Meta.DailyQuests(u.id, day).Select(q => { int p = db.QuestProg(u.id, day, q.id, out bool cl); return (object)new JObj { ["id"] = q.id, ["name"] = q.name, ["nameEn"] = q.nameEn, ["target"] = q.target, ["prog"] = Math.Min(p, q.target), ["reward"] = q.reward, ["claimed"] = cl }; }).ToList() };
    }
    // ---------------- quà đăng nhập 7 ngày liền
    JObj DailyInfo(User u)
    {
        var day = Today(); var last = db.UStr(u.id, "login_day"); int streak = (int)db.UInt(u.id, "login_streak");
        bool today = last == day; int next = today ? streak : last == Yesterday(day) ? streak % 7 + 1 : 1;
        return new JObj { ["streak"] = (double)streak, ["claimed"] = today, ["next"] = (double)next, ["rewards"] = Meta.Login.Select(x => (object)(double)x).ToList() };
    }
    // ---------------- giới thiệu bạn: người được mời chơi đủ 3 ván thì cả hai nhận chuối (mỗi người mời tối đa 20 lần, khác thiết bị)
    void RefCheck(long uid)
    {
        long by = db.UInt(uid, "ref_by"); if (by <= 0 || db.UInt(uid, "ref_paid") != 0) return;
        var row = db.UserById(uid); if (row == null || row.guest || row.games < Meta.REF_GAMES) return;
        var dev = db.UStr(uid, "dev"); var bdev = db.UStr(by, "dev");
        db.USet(uid, "ref_paid", 1);
        if (dev != null && dev == bdev) { Log("ref.same_device", uid, by); return; } // cùng một máy: không thưởng
        if (db.CountRefPaid(by) > Meta.REF_MAX) { Log("ref.max", by); return; }
        db.AddBal(uid, Meta.REF_REWARD); db.AddBal(by, Meta.REF_REWARD); db.AddOwned(by, Shop.Key("fur", "banbe")); db.AddOwned(uid, Shop.Key("fur", "banbe"));
        Log("ref.paid", uid, by);
        foreach (var id in new[] { uid, by })
            if (online.TryGetValue(id, out var oc) && oc.user != null)
            {
                var r = db.UserById(id); oc.user.bal = r.bal; oc.user.owned = Shop.Parse(r.owned);
                oc.Send(new JObj("me") { ["user"] = oc.user.MeInfo() });
                oc.Send(new JObj("notice") { ["text"] = $"Giới thiệu bạn thành công: +{Meta.REF_REWARD} chuối và lông Bạn thân!" });
            }
    }
    // khi tạo tài khoản / nâng cấp khách: ghi người giới thiệu (theo tên đăng nhập)
    string SetRef(long uid, object refName, string dev)
    {
        var n = (refName as string ?? "").Trim().ToLowerInvariant(); if (n.Length == 0) return null;
        var r = Proto.OkUsername(n) ? db.UserByName(n) : null;
        if (r == null || r.guest || r.banned || r.id == uid) return "Không tìm thấy người giới thiệu này (bỏ qua).";
        if (dev != null && dev == db.UStr(r.id, "dev")) return "Người giới thiệu dùng cùng máy này nên không tính.";
        db.USet(uid, "ref_by", r.id); return null;
    }

    // ---------------- bảo trì có đếm ngược (chỉ trong bộ nhớ: khởi động lại máy chủ là hết bảo trì)
    long maintAt; string maintText; bool maintOn;
    JObj MaintObj() => maintAt > 0 || maintOn ? new JObj { ["at"] = maintAt, ["on"] = maintOn, ["text"] = maintText } : null;
    void PushMaint() { var s = Json.Write(new JObj("maint") { ["maint"] = MaintObj() }); foreach (var c in online.Values) c.SendRaw(s); }
    void CheckMaint(Conn c, bool admin) { if (maintOn && !admin) Fail("Máy chủ đang bảo trì" + (maintText != null ? ": " + maintText : "") + ". Hãy quay lại sau ít phút."); }
    void TickMaint()
    {
        if (maintAt <= 0 || maintOn || Now < maintAt) return;
        maintOn = true; maintAt = 0; Log("maint.on");
        foreach (var c in online.Values.ToList())
        {
            if (c.user == null || c.user.IsAdmin) continue;
            c.Send(new JObj("kicked") { ["reason"] = "Máy chủ bắt đầu bảo trì" + (maintText != null ? ": " + maintText : "") + ". Cảm ơn bạn đã chơi, hẹn gặp lại sau ít phút!" }); c.Close(4005, "maint");
        }
        PushMaint();
    }
    bool SoonMaint => maintOn || (maintAt > 0 && maintAt - Now < 150_000);

    void AddHandlersMeta()
    {
        // chặn vào ván mới khi sắp bảo trì (2 phút 30 giây cuối) và khi đang bảo trì
        foreach (var k in new[] { "room.quick", "room.create", "room.join" })
        {
            var h0 = handlers[k];
            handlers[k] = (c, m) => { if (SoonMaint && !(c.user?.IsAdmin ?? false)) Fail("Máy chủ sắp bảo trì, chưa vào ván mới được. Hãy đợi ít phút."); return h0(c, m); };
        }
        handlers["quest.list"] = (c, m) => QuestInfo(Need(c));
        handlers["quest.claim"] = (c, m) =>
        {
            var u = Need(c); var qid = m.GetValueOrDefault("id") as string ?? ""; var day = Today();
            var q = Meta.DailyQuests(u.id, day).Find(x => x.id == qid); if (q == null) Fail("Không có nhiệm vụ này hôm nay.");
            if (db.QuestProg(u.id, day, qid, out bool cl) < q.target) Fail("Nhiệm vụ chưa xong.");
            if (cl || !db.QuestClaim(u.id, day, qid)) Fail("Bạn đã nhận thưởng nhiệm vụ này rồi.");
            db.AddBal(u.id, q.reward); u.bal = db.UserById(u.id).bal; Log("quest", u.id, qid);
            var r = QuestInfo(u); r["user"] = u.MeInfo(); r["note"] = $"+{q.reward} chuối"; return r;
        };
        handlers["daily.info"] = (c, m) => DailyInfo(Need(c));
        handlers["daily.claim"] = (c, m) =>
        {
            var u = Need(c); var day = Today(); var info = DailyInfo(u); if (Json.B(info["claimed"])) Fail("Hôm nay bạn đã nhận quà rồi.");
            if (u.guest) Fail("Tài khoản khách chưa nhận quà đăng nhập được. Hãy nâng cấp tài khoản.");
            int d = Json.I(info["next"]); db.USet(u.id, "login_day", day); db.USet(u.id, "login_streak", d);
            string note; int bal = Meta.Login[d - 1];
            if (d == 7 && !u.owned.Contains(Shop.Key("fur", "ngay7"))) { db.AddOwned(u.id, Shop.Key("fur", "ngay7")); note = $"Ngày 7: nhận lông Huyền thoại và {bal} chuối!"; }
            else { if (d == 7) bal = 500; note = $"Ngày {d}: +{bal} chuối"; }
            db.AddBal(u.id, bal); var row = db.UserById(u.id); u.bal = row.bal; u.owned = Shop.Parse(row.owned); Log("daily", u.id, d);
            var r = DailyInfo(u); r["user"] = u.MeInfo(); r["note"] = note; return r;
        };
        handlers["title.list"] = (c, m) => new JObj { ["list"] = TitleList(Need(c)) };
        handlers["title.set"] = (c, m) =>
        {
            var u = Need(c); var id = m.GetValueOrDefault("id") as string;
            if (!string.IsNullOrEmpty(id)) { var t = Meta.Title(id); if (t == null || !t.ok(StatArr(u))) Fail("Bạn chưa mở danh hiệu này."); } else id = null;
            db.USet(u.id, "title", id); u.title = id; c.room?.Sync();
            return new JObj { ["list"] = TitleList(u), ["user"] = u.MeInfo() };
        };
        // mã quà tặng: mỗi tài khoản một lần, mỗi máy một lần, tài khoản khách không dùng được
        handlers["code.redeem"] = (c, m) =>
        {
            var u = Need(c); if (u.guest) Fail("Hãy nâng cấp tài khoản khách trước khi nhập mã.");
            if (!limCode.Take(u.id.ToString())) Fail("Bạn nhập mã quá nhiều lần, hãy thử lại sau.");
            var code = Regex.Replace((m.GetValueOrDefault("code") as string ?? "").ToUpperInvariant(), "[^A-Z0-9]", "");
            var cd = code.Length >= 4 ? db.Code(code) : null;
            if (cd == null) Fail("Mã không đúng.");
            if (cd.Value.until > 0 && cd.Value.until < Now) Fail("Mã đã hết hạn.");
            if (cd.Value.used >= cd.Value.max) Fail("Mã đã hết lượt.");
            if (db.CodeUsedBy(code, u.id, c.dev)) Fail("Tài khoản hoặc máy này đã dùng mã này rồi.");
            if (!db.UseCode(code, u.id, c.dev, Now)) Fail("Mã đã hết lượt.");
            var parts = new List<string>();
            if (cd.Value.bal > 0) { db.AddBal(u.id, cd.Value.bal); parts.Add("+" + cd.Value.bal + " chuối"); }
            if (cd.Value.item != null && cd.Value.item.Contains(':')) { var ip = cd.Value.item.Split(':'); var it = Shop.Get(ip[0], ip[1]); if (it != null) { db.AddOwned(u.id, cd.Value.item); parts.Add(it.name); } }
            var row = db.UserById(u.id); u.bal = row.bal; u.owned = Shop.Parse(row.owned); Log("code", u.id, code);
            return new JObj { ["user"] = u.MeInfo(), ["note"] = "Đã nhận: " + (parts.Count > 0 ? string.Join(", ", parts) : "quà") + "." };
        };
        handlers["ref.info"] = (c, m) => { var u = Need(c); return new JObj { ["code"] = u.username, ["guest"] = u.guest, ["count"] = db.CountRefs(u.id), ["paid"] = db.CountRefPaid(u.id), ["reward"] = Meta.REF_REWARD, ["games"] = Meta.REF_GAMES, ["max"] = Meta.REF_MAX }; };
        handlers["ref.set"] = (c, m) =>
        {
            var u = Need(c); if (db.UInt(u.id, "ref_by") > 0) Fail("Bạn đã nhập người giới thiệu rồi.");
            if (u.games >= Meta.REF_GAMES) Fail($"Chỉ nhập được trước khi chơi đủ {Meta.REF_GAMES} ván.");
            var e = SetRef(u.id, m.GetValueOrDefault("ref"), c.dev); if (e != null) Fail(e.Replace(" (bỏ qua)", ""));
            return new JObj { ["note"] = $"Đã ghi người giới thiệu. Chơi đủ {Meta.REF_GAMES} ván là cả hai cùng nhận quà." };
        };
        // gói khởi đầu: chỉ hiển thị (thanh toán thật chưa mở)
        handlers["shop.starter"] = (c, m) => { Need(c); Fail("Gói khởi đầu cần thanh toán thật, chưa mở trong bản thử nghiệm."); return null; };
        // khởi động 1 chọi 1: phòng riêng 2 chỗ (bạn + một bot), 3 phút, map Tầng 0, không tính chuối hay điểm hạng
        handlers["room.duel"] = (c, m) =>
        {
            var u = NeedTerms(c); CheckPlay(u); if (SoonMaint) Fail("Máy chủ sắp bảo trì, chưa vào ván mới được.");
            LeaveRoom(c); var r = new Room(this, true) { duel = true }; rooms[r.code] = r; var e = r.Join(u, c); if (e != null) Fail(e);
            r.Start(u.id); return new JObj { ["code"] = r.code };
        };
        // ---- quản trị: mã quà, bảo trì, số liệu
        handlers["admin.code.create"] = (c, m) =>
        {
            var a = NeedAdmin(c); var code = Regex.Replace((m.GetValueOrDefault("code") as string ?? "").ToUpperInvariant(), "[^A-Z0-9]", "");
            if (code.Length == 0) code = string.Concat(Enumerable.Range(0, 8).Select(_ => "ABCDEFGHJKLMNPQRSTUVWXYZ23456789"[RandomNumberGenerator.GetInt32(32)]));
            if (code.Length < 4 || code.Length > 20) Fail("Mã 4-20 ký tự chữ và số.");
            long bal = (long)Math.Clamp(Json.Num(m.GetValueOrDefault("bal") ?? 0.0), 0, 100000); var item = (m.GetValueOrDefault("item") as string ?? "").Trim();
            if (item.Length > 0) { var ip = item.Split(':'); if (ip.Length != 2 || Shop.Get(ip[0], ip[1]) == null) Fail("Món quà không đúng (ví dụ fur:khoidau)."); } else item = null;
            if (bal <= 0 && item == null) Fail("Mã cần có chuối hoặc một món.");
            int max = Math.Clamp(Json.I(m.GetValueOrDefault("max"), 100), 1, 100000); double days = Math.Clamp(Json.Num(m.GetValueOrDefault("days") ?? 0.0), 0, 3650);
            if (!db.AddCode(code, bal, item, max, days > 0 ? Now + (long)(days * 86_400_000) : 0, Proto.CleanChat(m.GetValueOrDefault("note") as string ?? ""), Now)) Fail("Mã này đã có.");
            Log("admin.code", a.username, code, bal, item, max); return new JObj { ["ok"] = "Đã tạo mã " + code, ["code"] = code, ["list"] = db.Codes() };
        };
        handlers["admin.code.list"] = (c, m) => { NeedAdmin(c); return new JObj { ["list"] = db.Codes() }; };
        handlers["admin.code.del"] = (c, m) => { var a = NeedAdmin(c); db.DelCode(m.GetValueOrDefault("code") as string ?? ""); Log("admin.code.del", a.username); return new JObj { ["ok"] = "Đã xoá mã.", ["list"] = db.Codes() }; };
        handlers["admin.maint"] = (c, m) =>
        {
            var a = NeedAdmin(c); double min = Math.Clamp(Json.Num(m.GetValueOrDefault("minutes") ?? 0.0), 0, 240);
            if (min <= 0) { maintAt = 0; maintOn = false; maintText = null; PushMaint(); Log("admin.maint.off", a.username); return new JObj { ["ok"] = "Đã tắt bảo trì, người chơi vào lại được." }; }
            maintAt = Now + (long)(min * 60_000); maintOn = false; maintText = Proto.CleanChat(m.GetValueOrDefault("text") as string ?? "") is string t && t.Length > 0 ? t : null;
            PushMaint(); Log("admin.maint", a.username, min);
            return new JObj { ["ok"] = $"Bảo trì sau {min:0.#} phút. Người chơi thấy đếm ngược trong sảnh." };
        };
        handlers["admin.dash"] = (c, m) =>
        {
            NeedAdmin(c); var day = Today(); long d0 = DateTimeOffset.UtcNow.ToOffset(TimeSpan.FromHours(Region.tz)).Date.Subtract(TimeSpan.FromHours(Region.tz)).ToUniversalTime().Ticks;
            long since = new DateTimeOffset(DateTime.SpecifyKind(DateTime.ParseExact(day, "yyyy-MM-dd", null), DateTimeKind.Unspecified), TimeSpan.FromHours(Region.tz)).ToUnixTimeMilliseconds();
            return new JObj
            {
                ["online"] = online.Count, ["rooms"] = rooms.Count, ["playing"] = rooms.Values.Count(r => r.state == "play"), ["users"] = db.CountUsers(), ["guests"] = db.CountGuests(),
                ["newToday"] = db.CountNewUsers(since), ["activeToday"] = db.CountActive(since), ["active7"] = db.CountActive(Now - 7 * 86_400_000L), ["gamesToday"] = db.Scalar("SELECT COALESCE(CAST(value AS INTEGER), 0) FROM meta WHERE key = $1", "games:" + day),
                ["adsToday"] = db.AdsOn(day), ["revenue"] = 0, ["reports"] = db.CountOpenReports(), ["maint"] = MaintObj(), ["news"] = News()
            };
        };
    }
}
