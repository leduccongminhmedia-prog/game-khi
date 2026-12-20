// Cài đặt và đồ đang mặc. Theo luật của Thắng: không lưu tiến trình hay cài đặt xuống máy
// (không PlayerPrefs, không tệp). Chơi offline thì chỉ giữ trong lúc mở game; khi có tài khoản online,
// máy chủ giữ và gửi lại sau khi đăng nhập (xem Net/NetClient.cs).
using TDM.Core;

namespace TDM.Client
{
    public static class Prefs
    {
        public static int coins;
        public static string fur = "cocoa", skin = "maw", weap = "saw", fx = "base", acc = "none", sling = "base"; // bản 31: phụ kiện, ná
        // ví chuối (tiêu được) và đồ đã mua: máy chủ giữ, gửi về sau khi đăng nhập. Offline: mở sẵn tất cả, không lưu.
        public static long bal; public static System.Collections.Generic.HashSet<string> owned = new System.Collections.Generic.HashSet<string>(); public static bool admin;
        public static bool hat = true, scarf = true, fp, inv, full = true;
        public static float vol = 0.8f, mus = 0.5f, sens = 1f;
        public static int qual = -1, fps = 0; // bản 13: qual 0 Thấp … 3 Rất cao (-1 = tự chọn theo máy); fps 0 = tự động, -1 = không giới hạn
        // rung trên điện thoại, đã xem hướng dẫn, độ nhạy nhìn bằng cảm ứng, vị trí/cỡ nút cảm ứng ("tên:x:y:cỡ;")
        // bản 12: giảm máu me. Tài khoản dưới 18 tuổi (máy chủ báo nhóm khác "adult") luôn bật, không tắt được.
        public static bool lowGore = true; // bản 35: mặc định máu trắng; tắt trong Cài đặt mới thấy máu đỏ
        public static bool GoreForced => (Net.LoggedIn && !Net.Adult) || Net.RegionLowGore; // bản 15: vùng phát hành bật chế độ ít máu thì ai cũng bật
        public static bool crash = true; // bản 15: gửi báo lỗi tự động khi game gặp lỗi (tắt được trong Cài đặt)
        public static bool LowGore => lowGore || GoreForced;
        public static bool showFps; // bản 24: bảng FPS + thời gian khung hình (Cài đặt)
        public static bool vib = true, tut, aim = true; public static float tsens = 1f, hud = 1f; public static string lay = ""; // bản 23: hud = cỡ nút và chữ trong ván (70–130%)
        // có tài khoản thì cấp tính từ tổng chuối máy chủ giữ; offline mở sẵn tất cả (không lưu gì xuống máy)
        public static bool Ranked => true; // bản 13: chỉ chơi online, tủ đồ luôn theo cấp và đồ đã mua trên máy chủ
        public static int Lv => Ranked ? Progress.Level(coins) : Progress.MaxLevel;
        public static bool Open(Item it) => it == null || Progress.Open(it, Lv);
        // mặc được chưa: offline mở hết; online phải có sẵn (giá 0) hoặc đã mua
        public static bool Wear(string kind, Item it) => it == null || !Ranked || Shop.CanWear(owned, kind, it);
        public static string lang = "vi";
        // lựa chọn lần trước ở sảnh chờ
        public static string mode = "song", role = "random", diff = "vua", map = "tam"; public static int players = 10;
        public static int PlayersEff => players; // bản 28: bỏ map nhỏ

        public static void Fix()
        {
            if (!Catalog.Has(Catalog.Fur, fur)) fur = "cocoa";
            if (!Catalog.Has(Catalog.Skin, skin)) skin = "maw";
            if (!Catalog.Has(Catalog.Weap, weap)) weap = "saw";
            if (!Catalog.Has(Catalog.Fx, fx)) fx = "base";
            if (!Wear("fur", Catalog.Find(Catalog.Fur, fur))) fur = "cocoa";
            if (!Wear("skin", Catalog.Find(Catalog.Skin, skin))) skin = "maw";
            if (!Wear("weap", Catalog.Find(Catalog.Weap, weap))) weap = "saw";
            if (!Wear("fx", Catalog.Find(Catalog.Fx, fx))) fx = "base";
            if (players != 6 && players != 8 && players != 10) players = 10;
        }
        public static string GearPic => hat && scarf ? "gear" : hat ? "hat" : scarf ? "scarf" : "plain";
    }
}
