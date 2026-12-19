// Bản 27: thử thách tuần (mỗi tuần một luật lạ, thắng được lông riêng) và sổ tay khám phá (trang nhặt trong map, lưu theo tài khoản).
using System.Globalization;
using TDM.Core;

namespace TDM.Server;

public partial class Hub
{
    // luật của tuần này: xoay vòng theo số tuần ISO (giờ UTC)
    public static string ChallengeNow() { var d = DateTime.UtcNow; int w = ISOWeek.GetWeekOfYear(d) + ISOWeek.GetYear(d) * 53; return Game.CHALLENGES[w % Game.CHALLENGES.Length]; }
    public List<int> LorePages(long uid) { var s = db.GetMeta("lore:" + uid) ?? ""; var o = new List<int>(); foreach (var p in s.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)) if (int.TryParse(p, out var i) && i >= 0 && i < Lore.Count && !o.Contains(i)) o.Add(i); return o; }
    // thêm trang mới nhặt; trả về các trang lần đầu có (null nếu không có trang mới)
    public List<int> AddLore(long uid, IEnumerable<int> pages)
    {
        if (pages == null) return null; var have = LorePages(uid); var nw = new List<int>();
        foreach (var p in pages) if (p >= 0 && p < Lore.Count && !have.Contains(p)) { have.Add(p); nw.Add(p); }
        if (nw.Count == 0) return null;
        db.SetMeta("lore:" + uid, string.Join(",", have)); return nw;
    }
    // thắng ván thử thách: nhận lông riêng của luật đó (một lần)
    public bool GrantChallenge(long uid, string rule)
    {
        var key = Shop.Key("fur", Game.ChallengeFur(rule)); var row = db.UserById(uid); if (row == null) return false;
        if (Shop.Parse(row.owned).Contains(key)) return false;
        db.AddOwned(uid, key); if (online.TryGetValue(uid, out var oc) && oc.user != null) oc.user.owned = Shop.Parse(db.UserById(uid).owned);
        Log("challenge.win", uid, rule); return true;
    }
    void AddHandlers27()
    {
        handlers["challenge.info"] = (c, m) =>
        {
            var u = Need(c); var k = ChallengeNow(); var fur = Game.ChallengeFur(k);
            return new JObj { ["rule"] = k, ["fur"] = fur, ["owned"] = u.Owned.Contains(Shop.Key("fur", fur)) };
        };
        handlers["room.challenge"] = (c, m) =>
        {
            var u = NeedTerms(c); LeaveRoom(c); var k = ChallengeNow();
            Room best = null;
            foreach (var r in rooms.Values)
            {
                if (r.priv || r.chal != k || r.state != "lobby" || r.Size >= Proto.ROOM_MAX || r.members.Keys.Any(id => Blocked(id, u.id))) continue;
                if (best == null || r.Size > best.Size) best = r;
            }
            if (best == null) { best = new Room(this, false) { chal = k }; rooms[best.code] = best; }
            var e = best.Join(u, c); if (e != null) Fail(e);
            return new JObj { ["code"] = best.code };
        };
        handlers["lore.list"] = (c, m) => { var u = Need(c); return new JObj { ["pages"] = LorePages(u.id).Select(x => (object)(double)x).ToList() }; };
    }
}
