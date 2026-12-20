// Cửa hàng và ví chuối (bản 10). Máy chủ giữ ví và danh sách đồ đã mua; máy người chơi chỉ hiển thị.
// Chuối kiếm được mỗi ván cộng vào cả tổng (để lên cấp) lẫn ví (để tiêu). Mua đồ trừ ví, không trừ cấp.
// Chơi offline không lưu gì xuống máy (luật của Thắng) nên offline mở sẵn tất cả để thử.
// Nạp chuối bằng tiền thật CHƯA mở: các gói dưới đây chỉ để hiển thị, cần Google Play Billing / App Store / cổng thanh toán mới bật được.
using System;
using System.Collections.Generic;

namespace TDM.Core
{
    public class Pack { public string id, name, nameEn, tag, tagEn; public int amount, bonus; public string price; }

    public static class Shop
    {
        public static readonly string[] Kinds = { "fur", "skin", "weap", "glove", "fx", "emo", "acc", "sling" };
        public static Item[] List(string kind) => kind == "fur" ? Catalog.Fur : kind == "skin" ? Catalog.Skin : kind == "weap" ? Catalog.Weap : kind == "glove" ? Catalog.Glove : kind == "fx" ? Catalog.Fx : kind == "emo" ? Catalog.Emote : kind == "acc" ? Catalog.Acc : kind == "sling" ? Catalog.Sling : null;
        public static Item Get(string kind, string id) { var l = List(kind); if (l == null) return null; foreach (var i in l) if (i.id == id) return i; return null; }
        public static string Key(string kind, string id) => kind + ":" + id;
        // bản 32: mọi món của mọi loại (tài khoản admin có sẵn tất cả để thử)
        public static HashSet<string> All() { var s = new HashSet<string>(); foreach (var k in Kinds) foreach (var it in List(k)) s.Add(Key(k, it.id)); return s; }
        // owned: "fur:black,skin:hollow,..."
        public static HashSet<string> Parse(string owned)
        {
            var s = new HashSet<string>();
            foreach (var p in (owned ?? "").Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)) s.Add(p.Trim());
            return s;
        }
        public static string Join(HashSet<string> s) => string.Join(",", s);
        public static bool Owns(HashSet<string> owned, string kind, Item it) => it != null && ((it.price <= 0 && it.award == null && it.ads <= 0 && it.gift == null) || (owned != null && owned.Contains(Key(kind, it.id))));
        // đồ mặc được: có sẵn hoặc đã mua. Cấp chỉ là điều kiện để MUA (đã mua thì luôn mặc được).
        public static bool CanWear(HashSet<string> owned, string kind, Item it) => Owns(owned, kind, it);
        public static string Default(string kind) => kind == "fur" ? "cocoa" : kind == "skin" ? "maw" : kind == "weap" ? "saw" : kind == "glove" ? "talons" : kind == "acc" ? "none" : "base";
        // đồ chưa có thì về đồ mặc định (máy chủ gọi khi đăng nhập và khi lưu)
        public static void Lock(ref string fur, ref string skin, ref string weap, ref string fx, HashSet<string> owned) { string a = "none", s = "base"; Lock(ref fur, ref skin, ref weap, ref fx, ref a, ref s, owned); }
        public static void Lock(ref string fur, ref string skin, ref string weap, ref string fx, ref string acc, ref string sling, HashSet<string> owned)
        {
            { var l = AccSlots.List(acc); l.RemoveAll(x => !CanWear(owned, "acc", Get("acc", x))); acc = AccSlots.Join(l); } // bản 33: nhiều phụ kiện, mỗi nhóm một món
            if (!CanWear(owned, "sling", Get("sling", sling))) sling = "base";
            if (!CanWear(owned, "fur", Get("fur", fur))) fur = "cocoa";
            if (!CanWear(owned, "skin", Get("skin", skin))) skin = "maw";
            { string wm = Catalog.WMain(weap), wg = Catalog.WGlove(weap); if (!CanWear(owned, "weap", Get("weap", wm))) wm = "saw"; if (!CanWear(owned, "glove", Get("glove", wg))) wg = "talons"; weap = Catalog.WJoin(wm, wg); }
            if (!CanWear(owned, "fx", Get("fx", fx))) fx = "base";
        }
        // lý do không mua được (null = mua được)
        public static string Why(string kind, string id, HashSet<string> owned, int lv, long bal, bool en = false)
        {
            var it = Get(kind, id);
            if (it == null) return en ? "No such item." : "Không có món này.";
            if (Owns(owned, kind, it)) return en ? "You already own it." : "Bạn đã có món này rồi.";
            // bản 14: không khoá đồ theo cấp nữa, chỉ cần đủ chuối (cấp để khoe và xếp hạng)
            if (it.award != null) return en ? "Season reward only: reach " + Ranks.Name(it.award, true) + " this season." : "Chỉ là quà cuối mùa: đạt hạng " + Ranks.Name(it.award, false) + " trong mùa này.";
            if (it.gift != null) return it.gift == "login7" ? (en ? "Gift for logging in 7 days in a row." : "Quà khi vào game 7 ngày liền.") : it.gift == "starter" ? (en ? "Comes with the Starter pack." : "Có trong Gói khởi đầu.") : it.gift == "challenge" ? (en ? "Win a weekly challenge match with this rule to get it." : "Thắng một ván thử thách tuần có luật này để nhận.") : (en ? "Gift for inviting a friend." : "Quà khi mời được bạn chơi.");
            if (it.price <= 0 && it.ads > 0) return en ? "Unlock it by watching " + it.ads + " ads." : "Mở món này bằng cách xem " + it.ads + " quảng cáo.";
            if (bal < it.price) return en ? "Not enough bananas." : "Không đủ chuối.";
            return null;
        }
        // bản 15: quảng cáo có thưởng. Mỗi người xem tối đa AD_DAY quảng cáo một ngày, mỗi quảng cáo phải xem ít nhất AD_MIN_SEC giây.
        public const int AD_DAY = 10, AD_MIN_SEC = 12;
        // gói nạp (chỉ hiển thị; giá là ví dụ, chưa thu tiền)
        public static readonly Pack[] Packs =
        {
            new Pack { id = "p1", name = "Nải nhỏ", nameEn = "Small bunch", amount = 500, bonus = 0, price = "22.000đ" },
            new Pack { id = "p2", name = "Nải to", nameEn = "Big bunch", amount = 1200, bonus = 100, price = "49.000đ", tag = "Phổ biến", tagEn = "Popular" },
            new Pack { id = "p3", name = "Buồng chuối", nameEn = "Banana stem", amount = 2600, bonus = 400, price = "99.000đ" },
            new Pack { id = "p4", name = "Thùng chuối", nameEn = "Banana crate", amount = 6500, bonus = 1500, price = "229.000đ", tag = "Lời nhất", tagEn = "Best value" },
        };
    }
}
