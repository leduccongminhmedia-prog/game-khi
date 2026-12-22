// Chuối cuối ván. Dùng chung cho chơi một mình và máy chủ (online chỉ máy chủ tính rồi gửi về).
using System;
using System.Collections.Generic;
using System.Linq;

namespace TDM.Core
{
    public class Reward { public int earn; public List<string> lines = new List<string>(); public bool won; }

    public static class Rewards
    {
        // tóm tắt cả ván cho màn kết thúc: [thoát, còn sống (chưa thoát), bị bắt, quái bắt được, lần cứu bạn]
        public static int[] Summary(Game g)
        {
            int esc = 0, live = 0, dead = 0, kills = 0, resc = 0;
            foreach (var c in g.chars)
            {
                resc += c.st.rescues;
                if (c.monster && !c.infected) { kills += c.st.catches; continue; }
                if (c.escaped) esc++; else if (c.alive && !c.monster && !c.jail) live++; else dead++;
            }
            return new[] { esc, live, dead, kills, resc };
        }
        public static bool SideWon(Game g, Char p) => p != null && g.over && g.overWin == (p.monster || p.traitor ? "monster" : "monkey"); // bản 26: kẻ phản bội thắng cùng quái

        // role0: vai lúc đầu ván ("monkey" hoặc "monster"). Cộng chuối đang mang vào p.st.coins.
        public static Reward Compute(Game g, Char p, string role0, bool en = false)
        {
            var r = new Reward { won = SideWon(g, p) }; var st = p.st; var L = r.lines;
            string mon = en ? "the Monster" : Catalog.MonsterName;
            int kept = p.alive && !p.monster && !p.jail && p.carry > 0 ? p.carry : 0;
            st.coins += kept; p.carry = 0;
            int earn = st.coins;
            if (role0 == "monkey")
            {
                L.Add((en ? "Survived: " : "Sống được: ") + MathX.MMSS(st.alive));
                if (p.escaped) { earn += 15; L.Add(en ? "Escaped outside: +15 🍌" : "Chạy thoát ra ngoài: +15 🍌"); }
                else if (p.alive && !p.monster && !p.jail) { earn += 10; L.Add(en ? "Alive at the end: +10 🍌" : "Sống sót đến cuối: +10 🍌"); }
                if (st.freed > 0) { earn += st.freed * 2; L.Add(en ? $"Wriggled free from {mon}: {st.freed}x, +{st.freed * 2} 🍌" : $"Giãy thoát khỏi {mon}: {st.freed} lần, +{st.freed * 2} 🍌"); }
                if (st.rescues > 0) { earn += st.rescues * 4; L.Add(en ? $"Saved a teammate: {st.rescues}x, +{st.rescues * 4} 🍌" : $"Cứu bạn khỏi tay quái: {st.rescues} lần, +{st.rescues * 4} 🍌"); }
                if (st.hits > 0) { earn += st.hits; L.Add(en ? $"Hit {mon}: {st.hits}x, +{st.hits} 🍌" : $"Bắn trúng {mon}: {st.hits} lần, +{st.hits} 🍌"); }
                var mk = g.chars.Where(c => !c.monster || c.infected).ToList();
                if (g.chars.Any(c => !c.alive || c.infected) && mk.All(c => c == p || c.st.alive <= st.alive + 0.01f)) { earn += 3; L.Add(en ? "LONGEST ALIVE! +3 🍌" : "SỐNG LÂU NHẤT! +3 🍌"); }
                if (st.tasks > 1) L.Add((en ? "Time spent fixing stations: " : "Thời gian sửa trạm: ") + MathF.Round(st.tasks) + (en ? " s" : " giây"));
            }
            if (st.catches > 0) { earn += st.catches * 3; L.Add(en ? $"Cubs caught: {st.catches}, +{st.catches * 3} 🍌" : $"Bắt được khỉ: {st.catches} con, +{st.catches * 3} 🍌"); }
            if (p.traitor) L.Add(en ? "You were the traitor" : "Bạn là kẻ phản bội");
            if (r.won) { earn += 5; L.Add(en ? "Your side won: +5 🍌" : "Phe bạn thắng: +5 🍌"); }
            L.Insert(0, (en ? "Bananas kept this match: " : "Chuối giữ được trong ván: ") + st.coins + " 🍌");
            L.Add((en ? "Total bananas: " : "Tổng chuối nhận: ") + earn + " 🍌");
            r.earn = earn;
            return r;
        }
    }
}
