// Cấp độ: tính từ tổng số chuối đã nhận (máy chủ giữ). Đồ trong tủ mở khoá theo cấp, không mất tiền.
// Chơi offline không lưu gì xuống máy (luật của Thắng), nên offline mở sẵn tất cả; cấp và khoá chỉ áp dụng với tài khoản online.
using System;

namespace TDM.Core
{
    public static class Progress
    {
        public const int MaxLevel = 30;
        // tổng chuối cần để đạt cấp L (cấp 2: 60, cấp 3: 180, cấp 5: 600, cấp 8: 1680)
        public static long Need(int L) => L <= 1 ? 0 : 30L * L * (L - 1);
        public static int Level(long total) { int L = 1; while (L < MaxLevel && total >= Need(L + 1)) L++; return L; }
        // 0..1: đã đi được bao nhiêu phần đường tới cấp sau
        public static float Frac(long total) { int L = Level(total); if (L >= MaxLevel) return 1; return (float)(total - Need(L)) / Math.Max(1, Need(L + 1) - Need(L)); }
        public static bool Open(Item it, int lv) => true; // bản 14: đồ không khoá theo cấp nữa (chỉ cần mua bằng chuối)
        // đồ chưa mở khoá thì về đồ mặc định
        public static void Lock(ref string fur, ref string skin, ref string weap, int lv)
        {
            if (!Open(Catalog.Find(Catalog.Fur, fur), lv)) fur = "cocoa";
            if (!Open(Catalog.Find(Catalog.Skin, skin), lv)) skin = "maw";
            if (!Open(Catalog.Find(Catalog.Weap, weap), lv)) weap = "saw";
        }
        // đồ vừa mở khoá khi lên từ cấp a tới cấp b
        public static System.Collections.Generic.List<Item> Unlocked(int a, int b)
        {
            var o = new System.Collections.Generic.List<Item>();
            foreach (var list in new[] { Catalog.Fur, Catalog.Skin, Catalog.Weap }) foreach (var it in list) if (it.lv > a && it.lv <= b) o.Add(it);
            return o;
        }
    }
    // bản 14: hạng theo mùa từ điểm hạng (rp). Mỗi ván: thắng +20, thua -12, thêm tối đa +8 cho cứu bạn / bắt khỉ.
    public static class Ranks
    {
        public static readonly (string id, string vi, string en, int min, uint c)[] Tiers =
        {
            ("dong", "Đồng", "Bronze", 0, 0xb87333), ("bac", "Bạc", "Silver", 1100, 0xc0c4cc), ("vang", "Vàng", "Gold", 1300, 0xe2b23c),
            ("bk", "Bạch kim", "Platinum", 1600, 0x9fe0d8), ("kc", "Kim cương", "Diamond", 2000, 0x6fe3ff),
        };
        public static int Index(long rp) { int i = 0; for (int k = 0; k < Tiers.Length; k++) if (rp >= Tiers[k].min) i = k; return i; }
        public static string Id(long rp) => Tiers[Index(rp)].id;
        public static string Name(string id, bool en) { foreach (var t in Tiers) if (t.id == id) return en ? t.en : t.vi; return id; }
        public static int IndexOf(string id) { for (int k = 0; k < Tiers.Length; k++) if (Tiers[k].id == id) return k; return 0; }
        public static int Delta(bool won, int rescues, int catches) => (won ? 20 : -12) + Math.Min(8, 2 * (rescues + catches));
    }
}
