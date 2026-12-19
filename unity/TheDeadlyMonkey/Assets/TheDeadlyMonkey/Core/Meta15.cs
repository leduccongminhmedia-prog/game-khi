// Bản 15: danh hiệu (mở theo thành tích, hiện cạnh tên), nhiệm vụ hằng ngày, quà đăng nhập 7 ngày, giới thiệu bạn bè.
// Định nghĩa dùng chung cho máy chủ (tính, cộng thưởng) và game (hiện chữ).
using System;
using System.Collections.Generic;

namespace TDM.Core
{
    public class TitleDef { public string id, name, nameEn, need, needEn; public Func<long[], bool> ok; }
    public class QuestDef { public string id, name, nameEn; public int target, reward; public bool off; }

    public static class Meta
    {
        // s: [ván, thắng, cứu, bắt, thoát, làm quái, rp cao nhất]
        public static readonly TitleDef[] Titles =
        {
            new TitleDef { id = "chay10", name = "Kẻ đào tẩu", nameEn = "Escapee", need = "Thoát 10 lần", needEn = "Escape 10 times", ok = s => s[4] >= 10 },
            new TitleDef { id = "chay100", name = "Bậc thầy thoát hiểm", nameEn = "Escape master", need = "Thoát 100 lần", needEn = "Escape 100 times", ok = s => s[4] >= 100 },
            new TitleDef { id = "cuu10", name = "Người hùng", nameEn = "Hero", need = "Cứu bạn 10 lần", needEn = "Rescue 10 times", ok = s => s[2] >= 10 },
            new TitleDef { id = "cuu50", name = "Thiên thần hộ mệnh", nameEn = "Guardian angel", need = "Cứu bạn 50 lần", needEn = "Rescue 50 times", ok = s => s[2] >= 50 },
            new TitleDef { id = "bat10", name = "Thợ săn", nameEn = "Hunter", need = "Bắt 10 khỉ", needEn = "Catch 10 cubs", ok = s => s[3] >= 10 },
            new TitleDef { id = "bat100", name = "Quái không tha", nameEn = "No mercy", need = "Bắt 100 khỉ", needEn = "Catch 100 cubs", ok = s => s[3] >= 100 },
            new TitleDef { id = "quai50", name = "Quái lâu năm", nameEn = "Old monster", need = "Làm quái 50 ván", needEn = "Play monster 50 times", ok = s => s[5] >= 50 },
            new TitleDef { id = "thang50", name = "Chiến thần", nameEn = "War god", need = "Thắng 50 ván", needEn = "Win 50 rounds", ok = s => s[1] >= 50 },
            new TitleDef { id = "van100", name = "Lão làng", nameEn = "Veteran", need = "Chơi 100 ván", needEn = "Play 100 rounds", ok = s => s[0] >= 100 },
            new TitleDef { id = "kc", name = "Kim cương", nameEn = "Diamond", need = "Đạt hạng Kim cương trong một mùa", needEn = "Reach Diamond in a season", ok = s => s[6] >= 2000 },
        };
        public static TitleDef Title(string id) { foreach (var t in Titles) if (t.id == id) return t; return null; }
        public static string TitleName(string id, bool en) { var t = Title(id); return t == null ? null : en ? t.nameEn : t.name; }

        public static readonly QuestDef[] Quests =
        {
            new QuestDef { id = "play3", name = "Chơi 3 ván", nameEn = "Play 3 rounds", target = 3, reward = 60 },
            new QuestDef { id = "win2", name = "Thắng 2 ván", nameEn = "Win 2 rounds", target = 2, reward = 90 },
            new QuestDef { id = "rescue2", name = "Cứu bạn 2 lần", nameEn = "Rescue 2 cubs", target = 2, reward = 80 },
            new QuestDef { id = "fix3", name = "Sửa xong 3 cầu dao", nameEn = "Finish 3 breakers", target = 3, reward = 80 },
            new QuestDef { id = "escape1", name = "Thoát ra ngoài 1 lần", nameEn = "Escape once", target = 1, reward = 100 },
            new QuestDef { id = "catch3", name = "Bắt 3 khỉ khi làm quái", nameEn = "Catch 3 cubs as monster", target = 3, reward = 100 },
            new QuestDef { id = "swing5", name = "Đu xà 5 lần", nameEn = "Swing on bars 5 times", target = 5, reward = 50, off = true }, // bản 33: bỏ giàn xà, không giao nhiệm vụ này nữa
            new QuestDef { id = "hide2", name = "Trốn vào tủ 2 lần", nameEn = "Hide in lockers twice", target = 2, reward = 50 },
            new QuestDef { id = "nocatch", name = "Thoát mà không bị tóm", nameEn = "Escape without being grabbed", target = 1, reward = 120 },
        };
        public static QuestDef Quest(string id) { foreach (var q in Quests) if (q.id == id) return q; return null; }
        // 3 nhiệm vụ mỗi ngày, cố định theo người chơi và ngày (ai cũng đổi mỗi ngày, không ai giống ai hẳn)
        public static List<QuestDef> DailyQuests(long uid, string day)
        {
            int h = 17; foreach (var ch in day) h = h * 31 + ch; h ^= (int)(uid * 2654435761L);
            var rnd = new Random(h); var pool = new List<QuestDef>(Quests); pool.RemoveAll(q => q.off); var o = new List<QuestDef>();
            for (int i = 0; i < 3 && pool.Count > 0; i++) { int k = rnd.Next(pool.Count); o.Add(pool[k]); pool.RemoveAt(k); }
            return o;
        }
        // quà đăng nhập: ngày 1-6 là chuối, ngày 7 là lông Huyền thoại (đã có thì 500 chuối)
        public static readonly int[] Login = { 50, 80, 120, 150, 200, 300, 300 };
        public const int REF_REWARD = 300, REF_GAMES = 3, REF_MAX = 20;
    }
}
