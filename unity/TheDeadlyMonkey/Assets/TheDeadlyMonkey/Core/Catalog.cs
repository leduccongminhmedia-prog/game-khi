// Chế độ chơi, tên bot, lông khỉ, thân quái, vũ khí, hiệu ứng lướt. Bản 10: đồ có giá bằng chuối (ví trên máy chủ, xem Shop.cs) và cấp tối thiểu (Progress.cs).
namespace TDM.Core
{
    public class ModeDef { public string id, name, nameEn, desc, descEn; public float time, door; }
    public class Item { public string id, name, nameEn; public uint c; public string[] parts; public int lv = 1, price; } // lv: cấp tối thiểu để mua; price: giá bằng chuối (0 = có sẵn)

    public static class Catalog
    {
        public const string MonsterName = "Quái Khỉ";
        public static readonly ModeDef[] Modes =
        {
            new ModeDef { id = "song", name = "Sống sót", nameEn = "Survival", time = 210, door = 75, desc = "Trốn Quái Khỉ cho tới khi cửa thoát mở, rồi chạy ra cửa. Bật cầu dao để cửa mở sớm hơn.", descEn = "Hide from the Monkey Monster until the exit opens, then run for it. Flip breakers to open it sooner." },
            new ModeDef { id = "nhiem", name = "Lây nhiễm", nameEn = "Infection", time = 180, desc = "Khỉ bị bắt hoá thành quái và đi săn cùng. Còn một con sống đến hết giờ là thắng.", descEn = "Caught cubs turn into monsters and hunt too. One cub alive at the end wins." },
            new ModeDef { id = "thoat", name = "Chạy trốn", nameEn = "Escape", time = 270, desc = "Sửa 4 trạm điện, tìm chìa khoá mang tới cổng, rồi chạy ra ngoài.", descEn = "Fix 4 power stations, bring the key to a gate, then run out." },
        };
        public static ModeDef Mode(string id) { foreach (var m in Modes) if (m.id == id) return m; return Modes[0]; }

        public static readonly string[] Names = { "Mít", "Ổi", "Na", "Sấu", "Bưởi", "Chôm", "Vải", "Nhãn", "Dừa", "Khế", "Mận", "Xoài", "Cóc", "Lựu" };
        public static readonly Item[] Fur =
        {
            new Item { id = "cocoa", name = "Nâu ca cao", nameEn = "Cocoa", c = 0x6b4a2e }, new Item { id = "black", name = "Đen than", nameEn = "Charcoal", c = 0x2b2725, lv = 2, price = 150 },
            new Item { id = "honey", name = "Vàng mật ong", nameEn = "Honey", c = 0xd9a23a, lv = 3, price = 300 }, new Item { id = "ivory", name = "Trắng ngà", nameEn = "Ivory", c = 0xe9e0cc, lv = 5, price = 500 },
            new Item { id = "lagoon", name = "Xanh đầm", nameEn = "Lagoon", c = 0x3f8f8a, lv = 7, price = 800 },
        };
        public static readonly Item[] Skin =
        {
            new Item { id = "maw", name = "Mõm Quỷ", nameEn = "Maw", c = 0x5a2a20 },
            new Item { id = "hollow", name = "Quỷ Rỗng", nameEn = "Hollow", c = 0x1c1a1e, lv = 3, price = 400 },
            new Item { id = "black", name = "Thợ Mỏ đen", nameEn = "Black Miner", c = 0x2b2725, lv = 2, price = 200 }, new Item { id = "umber", name = "Thợ Mỏ nâu", nameEn = "Umber Miner", c = 0x6b3f22, lv = 4, price = 400 },
            new Item { id = "sulfur", name = "Thợ Mỏ lưu huỳnh", nameEn = "Sulfur Miner", c = 0xc9b03a, lv = 6, price = 700 }, new Item { id = "ivory", name = "Thợ Mỏ bạc", nameEn = "Silver Miner", c = 0xddd4c0, lv = 8, price = 1000 },
        };
        public static readonly Item[] Weap =
        {
            new Item { id = "saw", name = "Cưa đĩa", nameEn = "Buzzsaw", parts = new[] { "saw", "talons" }, c = 0x9a9a9a },
            new Item { id = "cleaver", name = "Dao phay", nameEn = "Cleaver", parts = new[] { "cleaver", "talons" }, c = 0x7d6a5a, lv = 2, price = 250 },
            new Item { id = "talons", name = "Găng ba móng", nameEn = "Talons", parts = new[] { "talons" }, c = 0x5d4b3a, lv = 4, price = 600 },
            new Item { id = "none", name = "Tay không", nameEn = "Bare hands", parts = new string[0], c = 0x6b4a2e },
        };
        // hiệu ứng: màu vệt lướt / vồ và bóng mờ phía sau (khỉ và quái đều thấy của nhau)
        public static readonly Item[] Fx =
        {
            new Item { id = "base", name = "Mặc định", nameEn = "Default", c = 0xc01410 },
            new Item { id = "ember", name = "Than hồng", nameEn = "Ember", c = 0xff7a1a, lv = 2, price = 300 },
            new Item { id = "frost", name = "Băng giá", nameEn = "Frost", c = 0x6fd8ff, lv = 3, price = 450 },
            new Item { id = "toxic", name = "Độc xanh", nameEn = "Toxic", c = 0x7dff3a, lv = 4, price = 550 },
            new Item { id = "void", name = "Hư không", nameEn = "Void", c = 0x9a4dff, lv = 5, price = 700 },
            new Item { id = "gold", name = "Vàng ròng", nameEn = "Pure gold", c = 0xffd23a, lv = 8, price = 1200 },
        };
        // bản 12: kỹ năng riêng của từng thân quái (hiện ở cửa hàng và tủ đồ)
        public static string Perk(string skin, bool en)
        {
            switch (skin)
            {
                case "maw": return en ? "Lunge goes further" : "Cú vồ xa hơn";
                case "hollow": return en ? "Invisible 1.6 s after a lunge" : "Tàng hình 1,6 s sau cú vồ";
                case "black": return en ? "Roar cools down faster (9 s)" : "Gầm hồi nhanh hơn (9 giây)";
                case "umber": return en ? "Climbs walls 15% faster" : "Leo tường nhanh hơn 15%";
                case "sulfur": return en ? "Slingshot stun 35% shorter" : "Bị ná choáng ngắn hơn 35%";
                case "ivory": return en ? "Grabs from a little further" : "Tóm xa hơn một chút";
            }
            return "";
        }
        public static Item Find(Item[] list, string id) { foreach (var i in list) if (i.id == id) return i; return list[0]; }
        public static bool Has(Item[] list, string id) { foreach (var i in list) if (i.id == id) return true; return false; }
        public static readonly string[] BotFur = { "cocoa", "black", "honey", "ivory", "lagoon", "cocoa", "honey", "black", "lagoon", "ivory", "cocoa" };
        public static readonly string[] BotSkins = { "maw", "maw", "hollow", "hollow", "black", "umber", "sulfur", "ivory" };
        public static readonly string[] BotWeaps = { "saw", "saw", "cleaver", "cleaver", "talons" };
    }
}
