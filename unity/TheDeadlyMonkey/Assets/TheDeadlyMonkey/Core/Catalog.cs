using System.Collections.Generic;
// Chế độ chơi, tên bot, lông khỉ, thân quái, vũ khí, hiệu ứng lướt. Bản 10: đồ có giá bằng chuối (ví trên máy chủ, xem Shop.cs) và cấp tối thiểu (Progress.cs).
namespace TDM.Core
{
    public class ModeDef { public string id, name, nameEn, desc, descEn; public float time, door; }
    public class Item { public string id, name, nameEn; public uint c; public string[] parts; public int lv = 1, price, ads; public string award, gift; } // gift: quà (login7 quà đăng nhập ngày 7, starter gói khởi đầu, ref giới thiệu bạn), không bán // ads: số quảng cáo có thưởng cần xem để mở (0 = không mở bằng quảng cáo) // lv: cấp tối thiểu để mua; price: giá bằng chuối (0 = có sẵn)

    public static partial class Catalog
    {
        public const string MonsterName = "Quái Khỉ";
        public static ModeDef[] Modes =
        {
            new ModeDef { id = "song", name = "Sống sót", nameEn = "Survival", time = 300, door = 100, desc = "Mang quà về cây thông để mở cửa thoát rồi chạy ra. Bị bắt thì vào lồng chờ bạn cứu, bị bắt lần hai là hoá quái.", descEn = "Bring gifts to the tree to open the exit, then run out. Get caught and you are caged until a friend frees you; caught twice, you turn into a monster." },
            new ModeDef { id = "thoat", name = "Trốn thoát", nameEn = "Escape", time = 330, desc = "Sửa đủ trạm điện để cổng có điện và mở ra, rồi chạy ra ngoài. Bị bắt thì vào lồng chờ bạn cứu, bị bắt lần hai là hoá quái.", descEn = "Repair enough power stations to power the gates open, then run out. Get caught and you are caged until a friend frees you; caught twice, you turn." },
            new ModeDef { id = "vuot", name = "Vượt nước", nameEn = "Undertow", time = 240, desc = "Nhảy qua đá về đích. Hai quái dưới hồ chỉ nghe tiếng nước: rơi xuống là bị vồ, ném sỏi xuống nước để dụ chúng đi chỗ khác.", descEn = "Hop the stones to the finish. The two lake monsters only hear the water: fall in and they strike, throw stones into the water to lure them away." },
        };
        public static ModeDef Mode(string id) { foreach (var m in Modes) if (m.id == id) return m; return Modes[0]; }

        public static string[] Names = { "Mít", "Ổi", "Na", "Sấu", "Bưởi", "Chôm", "Vải", "Nhãn", "Dừa", "Khế", "Mận", "Xoài", "Cóc", "Lựu" };
        public static Item[] Fur =
        {
            new Item { id = "cocoa", name = "Nâu ca cao", nameEn = "Cocoa", c = 0x6b4a2e }, new Item { id = "black", name = "Đen than", nameEn = "Charcoal", c = 0x2b2725, lv = 2, price = 150 },
            new Item { id = "honey", name = "Vàng mật ong", nameEn = "Honey", c = 0xd9a23a, lv = 3, price = 300 }, new Item { id = "ivory", name = "Trắng ngà", nameEn = "Ivory", c = 0xe9e0cc, lv = 5, price = 500 },
            new Item { id = "lagoon", name = "Xanh đầm", nameEn = "Lagoon", c = 0x3f8f8a, lv = 7, price = 800, ads = 5 },
            // bản 30: hai mô hình khỉ Thắng gửi (Sketchfab, CC BY 4.0, ghi công trong Cài đặt > Ghi công)
            new Item { id = "lost", name = "Tím Lạc Lối", nameEn = "Lost Purple", c = 0x9a2ee0, lv = 6, price = 700 },
            new Item { id = "deadape", name = "Xác Trắng", nameEn = "Pale Corpse", c = 0xd8d0cc, lv = 8, price = 1000 },
            // bản 31: khỉ xám kiểu Gorilla từ gói playermodel Thắng gửi (Sketchfab, CC BY 4.0), thêm hai bản đổi màu
            new Item { id = "gtag", name = "Khỉ Xám Gorilla", nameEn = "Grey Gorilla", c = 0x8c8c8c, lv = 4, price = 600 },
            new Item { id = "gtag_lava", name = "Gorilla Dung Nham", nameEn = "Lava Gorilla", c = 0xd0602a, lv = 6, price = 900 },
            new Item { id = "gtag_sky", name = "Gorilla Bầu Trời", nameEn = "Sky Gorilla", c = 0x5aa8e8, lv = 6, price = 900 },
            // bản 14: lông thưởng cuối mùa xếp hạng (không bán, award = hạng thấp nhất được nhận)
            // bản 15: lông quà (không bán)
            new Item { id = "ngay7", name = "Huyền thoại", nameEn = "Legend", c = 0xb0302a, gift = "login7" },
            new Item { id = "khoidau", name = "Tân binh", nameEn = "Rookie", c = 0x4a7a3a, gift = "starter" },
            new Item { id = "banbe", name = "Bạn thân", nameEn = "Best buddy", c = 0xd77fb0, gift = "ref" },
            // bản 27: lông thưởng thử thách tuần (thắng một ván thử thách của luật đó)
            new Item { id = "tt_toi", name = "Bóng đêm", nameEn = "Pitch black", c = 0x1a1d2e, gift = "challenge" },
            new Item { id = "tt_nhanh", name = "Tia chớp", nameEn = "Lightning", c = 0x3aa0e8, gift = "challenge" },
            new Item { id = "tt_suong", name = "Sương mù", nameEn = "Mist", c = 0xa8b4bc, gift = "challenge" },
            new Item { id = "tt_tay", name = "Tay không", nameEn = "Bare hands", c = 0xc0603a, gift = "challenge" },
            new Item { id = "s_bac", name = "Bạc mùa giải", nameEn = "Season Silver", c = 0xb8bcc4, award = "bac" },
            new Item { id = "s_vang", name = "Vàng mùa giải", nameEn = "Season Gold", c = 0xe2b23c, award = "vang" },
            new Item { id = "s_kc", name = "Kim cương mùa giải", nameEn = "Season Diamond", c = 0x6fe3ff, award = "kc" },
        };
        public static Item[] Skin =
        {
            new Item { id = "maw", name = "Mõm Quỷ", nameEn = "Maw", c = 0x5a2a20 },
            new Item { id = "hollow", name = "Quỷ Rỗng", nameEn = "Hollow", c = 0x1c1a1e, lv = 3, price = 400 },
            new Item { id = "black", name = "Thợ Mỏ đen", nameEn = "Black Miner", c = 0x2b2725, lv = 2, price = 200 }, new Item { id = "umber", name = "Thợ Mỏ nâu", nameEn = "Umber Miner", c = 0x6b3f22, lv = 4, price = 400 },
            new Item { id = "sulfur", name = "Thợ Mỏ lưu huỳnh", nameEn = "Sulfur Miner", c = 0xc9b03a, lv = 6, price = 700 }, new Item { id = "ivory", name = "Thợ Mỏ bạc", nameEn = "Silver Miner", c = 0xddd4c0, lv = 8, price = 1000 },
            new Item { id = "gaunt", name = "Ma Đói", nameEn = "Hungry Ghost", c = 0x4a3f2c, lv = 7, price = 900 }, // bản 22: dựng từ Mõm Quỷ, tay dài, thân gầy, kinh dị hơn
            // bản 30: hai mô hình khỉ đột Thắng gửi (Sketchfab, CC BY 4.0), có chân: chân đứng trên sàn, thân khom, tay chống
            new Item { id = "ogdus", name = "Khổng Lồ Máu", nameEn = "Blood Giant", c = 0x8a1c1c, lv = 9, price = 1200 },
            new Item { id = "olddus", name = "Lão Tay Đen", nameEn = "Old Blackhands", c = 0x1a1a1a, lv = 10, price = 1400 },
            // bản 31: năm quái từ gói Gilla Thắng gửi (Sketchfab, CC BY 4.0). Búa Nghiền, Thợ Cuốc, Khỉ Máy Cưa cầm sẵn vũ khí riêng.
            new Item { id = "grinner", name = "Kẻ Nhe Răng", nameEn = "The Grinner", c = 0x3a2a24, lv = 7, price = 1000 },
            new Item { id = "crush", name = "Búa Nghiền", nameEn = "Crusher", c = 0x5a4a3a, lv = 8, price = 1100 },
            new Item { id = "pickaxe", name = "Thợ Cuốc", nameEn = "Pickaxe Ape", c = 0x6a5030, lv = 8, price = 1100 },
            new Item { id = "robot", name = "Khỉ Máy Cưa", nameEn = "Chainsaw Bot", c = 0x707880, lv = 9, price = 1300 },
            new Item { id = "mako", name = "Cá Mập Khỉ", nameEn = "Mako", c = 0x4a6a8a, lv = 10, price = 1500 },
        };
        public static Item[] Weap =
        {
            // bản 35: vũ khí và găng tách thành hai ô (trước đây cưa / dao luôn kèm găng). Mã cũ "talons" (chỉ găng) = tay không + găng.
            new Item { id = "saw", name = "Cưa đĩa", nameEn = "Buzzsaw", parts = new[] { "saw" }, c = 0x9a9a9a },
            new Item { id = "cleaver", name = "Dao phay", nameEn = "Cleaver", parts = new[] { "cleaver" }, c = 0x7d6a5a, lv = 2, price = 250 },
            // bản 36: 10 vũ khí mới (gói Level-0 Horror 06–10 và Relay Tools 11–15), mỗi món có tiếng cầm, vung, trúng riêng
            new Item { id = "axe", name = "Rìu cứu hoả", nameEn = "Fire Axe", parts = new[] { "axe" }, c = 0xb3352b, lv = 3, price = 400 },
            new Item { id = "hammer", name = "Búa ống thép", nameEn = "Pile Hammer", parts = new[] { "hammer" }, c = 0x6d6f73, lv = 4, price = 450 },
            new Item { id = "crescent", name = "Lưỡi hái", nameEn = "Crescent", parts = new[] { "crescent" }, c = 0x8a8f96, lv = 6, price = 650 },
            new Item { id = "thornbat", name = "Chùy gai", nameEn = "Thorn Bat", parts = new[] { "thornbat" }, c = 0x7a5536, lv = 5, price = 550 },
            new Item { id = "auger", name = "Khoan xoắn", nameEn = "Auger", parts = new[] { "auger" }, c = 0xc29a2e, lv = 8, price = 900 },
            new Item { id = "wrench", name = "Mỏ lết ống", nameEn = "Pipe Wrench", parts = new[] { "wrench" }, c = 0xa1362e, lv = 2, price = 300 },
            new Item { id = "valve", name = "Van đường ống", nameEn = "Valve", parts = new[] { "valve" }, c = 0x9d2f2a, lv = 3, price = 350 },
            new Item { id = "spade", name = "Xẻng kho", nameEn = "Spade", parts = new[] { "spade" }, c = 0x5f6b52, lv = 4, price = 400 },
            new Item { id = "cutters", name = "Kìm cộng lực", nameEn = "Bolt Cutters", parts = new[] { "cutters" }, c = 0xc13a2a, lv = 5, price = 500 },
            new Item { id = "tripbox", name = "Hộp cầu dao", nameEn = "Trip Box", parts = new[] { "tripbox" }, c = 0xd2a12b, lv = 7, price = 750 },
            new Item { id = "none", name = "Tay không", nameEn = "Bare hands", parts = new string[0], c = 0x6b4a2e },
        };
        // bản 36: vũ khí có bộ tiếng riêng (Resources/snd/weap/<mã>_atk|hit|equip)
        static readonly HashSet<string> WSND = new HashSet<string> { "axe", "hammer", "crescent", "thornbat", "auger", "wrench", "valve", "spade", "cutters", "tripbox" };
        public static string WSound(string w) { var m = WMain(w); return WSND.Contains(m) ? m : null; }
        // bản 35: găng tay đeo ở tay còn lại (hoặc cả hai tay khi tay không). Lưu chung trong chuỗi weap: "vũ khí+găng", ví dụ "cleaver+none".
        public static Item[] Glove =
        {
            new Item { id = "talons", name = "Găng ba móng", nameEn = "Talons", parts = new[] { "talons" }, c = 0x5d4b3a },
            new Item { id = "none", name = "Không găng", nameEn = "No gloves", parts = new string[0], c = 0x6b4a2e },
        };
        // chuỗi weap cũ không có "+" thì găng mặc định là ba móng (giống hình trước bản 35)
        public static string WMain(string w) { var m = string.IsNullOrEmpty(w) ? "saw" : w.Split('+')[0]; return m == "talons" ? "none" : m; }
        public static string WGlove(string w) { if (string.IsNullOrEmpty(w)) return "talons"; int i = w.IndexOf('+'); return i < 0 ? "talons" : w.Substring(i + 1); }
        public static string WJoin(string main, string glove) => (main ?? "saw") + "+" + (glove ?? "talons");
        public static bool Blade(string w) { var m = WMain(w); return m == "saw" || m == "cleaver" || m == "axe" || m == "crescent" || m == "auger" || m == "cutters" || m == "spade"; }
        // hiệu ứng: màu vệt lướt / vồ và bóng mờ phía sau (khỉ và quái đều thấy của nhau)
        public static Item[] Fx =
        {
            new Item { id = "base", name = "Mặc định", nameEn = "Default", c = 0xc01410 },
            new Item { id = "ember", name = "Than hồng", nameEn = "Ember", c = 0xff7a1a, lv = 2, price = 300 },
            new Item { id = "frost", name = "Băng giá", nameEn = "Frost", c = 0x6fd8ff, lv = 3, price = 450, ads = 3 },
            new Item { id = "toxic", name = "Độc xanh", nameEn = "Toxic", c = 0x7dff3a, lv = 4, price = 550 },
            new Item { id = "void", name = "Hư không", nameEn = "Void", c = 0x9a4dff, lv = 5, price = 700 },
            new Item { id = "gold", name = "Vàng ròng", nameEn = "Pure gold", c = 0xffd23a, lv = 8, price = 1200 },
        };
        // bản 15: biểu cảm (phím 1-5 trong ván, Q = vẫy tay). id theo thứ tự = số biểu cảm gửi lên máy chủ.
        public static Item[] Emote =
        {
            new Item { id = "wave", name = "Vẫy tay", nameEn = "Wave", c = 0xe0c080 },
            new Item { id = "dance", name = "Nhảy múa", nameEn = "Dance", c = 0xff7ac0, price = 300 },
            new Item { id = "taunt", name = "Trêu quái", nameEn = "Taunt", c = 0xffb020, price = 400 },
            new Item { id = "laugh", name = "Cười lăn", nameEn = "Laugh", c = 0x7ad0ff, price = 250 },
            new Item { id = "point", name = "Chỉ mặt", nameEn = "Point", c = 0xa0ff70, price = 350 },
        };
        public static int EmoteIndex(string id) { for (int i = 0; i < Emote.Length; i++) if (Emote[i].id == id) return i; return -1; }
        // bản 12: kỹ năng riêng của từng thân quái (hiện ở cửa hàng và tủ đồ)
        // bản 14: chữ mô tả kỹ năng có thể đổi trong content.json (hiệu ứng thật vẫn nằm trong mã theo id thân quái)
        public static readonly System.Collections.Generic.Dictionary<string, string[]> PerkText = new System.Collections.Generic.Dictionary<string, string[]>();
        public static string Perk(string skin, bool en)
        {
            if (skin != null && PerkText.TryGetValue(skin, out var pt) && pt.Length >= 2) return en ? pt[1] : pt[0];
            switch (skin)
            {
                case "maw": return en ? "Lunge goes further" : "Cú vồ xa hơn";
                case "hollow": return en ? "Invisible 1.6 s after a lunge" : "Tàng hình 1,6 s sau cú vồ";
                case "black": return en ? "Roar cools down faster (9 s)" : "Gầm hồi nhanh hơn (9 giây)";
                case "umber": return en ? "Climbs walls 15% faster" : "Leo tường nhanh hơn 15%";
                case "sulfur": return en ? "Slingshot stun 35% shorter" : "Bị ná choáng ngắn hơn 35%";
                case "ivory": return en ? "Grabs from a little further" : "Tóm xa hơn một chút";
                case "gaunt": return en ? "Looks only: long arms, starved body" : "Chỉ khác ngoại hình: tay dài, thân đói khát";
                case "ogdus": return en ? "Looks only: tall blood-spattered giant on two legs" : "Chỉ khác ngoại hình: khổng lồ đứng hai chân, lông dính máu";
                case "grinner": return en ? "Looks only: huge grin, long arms" : "Chỉ khác ngoại hình: miệng nhe răng rộng, tay dài";
                case "crush": return en ? "Looks only: carries its own hammer" : "Chỉ khác ngoại hình: cầm sẵn búa riêng";
                case "pickaxe": return en ? "Looks only: carries its own pickaxe" : "Chỉ khác ngoại hình: cầm sẵn cuốc riêng";
                case "robot": return en ? "Looks only: metal body, chainsaw arm" : "Chỉ khác ngoại hình: thân sắt, tay máy cưa";
                case "mako": return en ? "Looks only: shark-headed ape" : "Chỉ khác ngoại hình: khỉ đầu cá mập";
                case "olddus": return en ? "Looks only: hunched old ape with long black arms" : "Chỉ khác ngoại hình: khỉ đột già khom lưng, tay đen dài";
            }
            return "";
        }
        public static Item Find(Item[] list, string id) { foreach (var i in list) if (i.id == id) return i; return list[0]; }
        public static bool Has(Item[] list, string id) { foreach (var i in list) if (i.id == id) return true; return false; }
        // bản 33: bot khỉ con mặc cả lông xịn (để người chơi thấy đồ đẹp trong ván)
        public static readonly string[] BotFur = { "cocoa", "black", "honey", "ivory", "lagoon", "lost", "deadape", "gtag", "gtag_lava", "gtag_sky", "honey", "lagoon" };
        public static readonly string[] BotSkins = { "maw", "maw", "hollow", "hollow", "black", "umber", "sulfur", "ivory", "gaunt", "grinner", "crush", "mako" };
        // bản 31: thân quái tự cầm vũ khí của mô hình, không gắn cưa / dao vào tay
        public static bool OwnWeapon(string skin) => skin == "crush" || skin == "pickaxe" || skin == "robot" || skin == "underhollow"; // bản 43: Underhollow (quái Vượt nước) có sẵn nanh vuốt
        // bản 31: bot đeo phụ kiện theo số thứ tự (không dùng Rng để ván chạy lại vẫn giống)
        // bản 33: bot đeo phụ kiện kết hợp nhiều nhánh (đầu, mặt, cổ, lưng): mỗi nhánh khoảng một nửa số bot có đeo
        public static string BotAcc(int i)
        {
            uint h = (uint)(i * 2654435761u + 977u + (uint)Rng.I(1 << 20)); string acc = "none";
            for (int g = 0; g < 4; g++)
            {
                h = h * 1664525u + 1013904223u; if ((h >> 16) % 100 >= (g == 0 ? 60u : g == 1 ? 45u : 35u)) continue;
                var pool = new System.Collections.Generic.List<string>(); foreach (var it in Acc) if (AccSlots.Group(it.id) == g) pool.Add(it.id);
                if (pool.Count > 0) { h = h * 1664525u + 1013904223u; acc = AccSlots.With(acc, pool[(int)((h >> 8) % (uint)pool.Count)]); }
            }
            return acc;
        }
        public static readonly string[] BotWeaps = { "saw+talons", "saw+none", "cleaver+talons", "cleaver+none", "none+talons", "axe+talons", "hammer+none", "crescent+talons", "thornbat+none", "wrench+talons", "spade+none", "cutters+talons" };
    }
}
