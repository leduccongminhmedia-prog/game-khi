// Cài đặt và đồ đang mặc. Theo luật của Thắng: không lưu tiến trình hay cài đặt xuống máy
// (không PlayerPrefs, không tệp). Chơi offline thì chỉ giữ trong lúc mở game; khi có tài khoản online,
// máy chủ giữ và gửi lại sau khi đăng nhập (xem Net/NetClient.cs).
using TDM.Core;

namespace TDM.Client
{
    public static class Prefs
    {
        public static int coins;
        public static string fur = "cocoa", skin = "maw", weap = "saw";
        public static bool hat = true, scarf = true, fp, inv, full = true;
        public static float vol = 0.8f, mus = 0.5f, sens = 1f;
        public static int qual = 1;
        // rung trên điện thoại, đã xem hướng dẫn, độ nhạy nhìn bằng cảm ứng, vị trí/cỡ nút cảm ứng ("tên:x:y:cỡ;")
        public static bool vib = true, tut; public static float tsens = 1f; public static string lay = "";
        // có tài khoản thì cấp tính từ tổng chuối máy chủ giữ; offline mở sẵn tất cả (không lưu gì xuống máy)
        public static bool Ranked => Net.LoggedIn;
        public static int Lv => Ranked ? Progress.Level(coins) : Progress.MaxLevel;
        public static bool Open(Item it) => it == null || Progress.Open(it, Lv);
        public static string lang = "vi";
        // lựa chọn lần trước ở sảnh chờ
        public static string mode = "song", role = "random", diff = "vua", map = "tam"; public static int players = 10;

        public static void Fix()
        {
            if (!Catalog.Has(Catalog.Fur, fur)) fur = "cocoa";
            if (!Catalog.Has(Catalog.Skin, skin)) skin = "maw";
            if (!Catalog.Has(Catalog.Weap, weap)) weap = "saw";
            if (!Open(Catalog.Find(Catalog.Fur, fur))) fur = "cocoa";
            if (!Open(Catalog.Find(Catalog.Skin, skin))) skin = "maw";
            if (!Open(Catalog.Find(Catalog.Weap, weap))) weap = "saw";
            if (players != 6 && players != 8 && players != 10) players = 10;
        }
        public static string GearPic => hat && scarf ? "gear" : hat ? "hat" : scarf ? "scarf" : "plain";
    }
}
