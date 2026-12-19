// Bản 26: chữ tiếng Anh cho thùng gỗ, thang máy, nắp cống, khỉ phản bội, khói, bản đồ tự xếp, xem lại ván.
using System.Text.RegularExpressions;

namespace TDM.Client
{
    public static partial class I18n
    {
        static void Add26()
        {
            D["BẠN LÀ KẺ PHẢN BỘI: GIÚP QUÁI, ĐỪNG ĐỂ LỘ"] = "YOU ARE THE TRAITOR: HELP THE MONSTER, DON'T GET CAUGHT";
            D["ĐANG BÊ THÙNG: DÙNG ĐỂ ĐẶT, ĐÁNH ĐỂ NÉM"] = "CARRYING A CRATE: USE TO PUT IT DOWN, ATTACK TO THROW";
            D["THANG MÁY ĐÃ MỞ: CHỞ 2 KHỈ"] = "ELEVATOR OPEN: ROOM FOR 2 CUBS";
            D["CÓ THẺ THANG MÁY! TỚI THANG MÁY VÀ BẤM DÙNG"] = "GOT THE ELEVATOR CARD! GO TO THE ELEVATOR AND PRESS USE";
            D["NẮP CỐNG ĐÃ MỞ!"] = "SEWER HATCH OPEN!";
            D["ĐÃ KHOÁ LỐI THOÁT 15 GIÂY"] = "EXIT LOCKED FOR 15 SECONDS";
            D["ĐÃ PHÁ TƯỜNG MỞ ĐƯỜNG CHO QUÁI"] = "WALL BROKEN: A PATH FOR THE MONSTER";
            D["BẠN BỊ KẸT: ĐÃ ĐƯA RA CHỖ TRỐNG"] = "YOU WERE STUCK: MOVED TO AN OPEN SPOT";
            D["Có kẻ đã khoá lối thoát! Mở lại sau 15 giây."] = "Someone locked an exit! It reopens in 15 seconds.";
            D["Thang máy đã đi."] = "The elevator has left.";
            D["Khói tràn vào vài nơi trong toà nhà: trốn vào khói thì quái khó thấy."] = "Smoke is spreading through parts of the building: hide in it and the monster can barely see you.";
            D["Khỉ phản bội"] = "Traitor cub";
            D["THANG MÁY CHƯA CÓ ĐIỆN: BẬT THÊM CẦU DAO"] = "THE ELEVATOR HAS NO POWER: TURN ON MORE BREAKERS";
            D["Mã bản đồ không đúng."] = "That map code isn't valid.";
            R.Add((new Regex("^KẺ PHẢN BỘI LÀ (.+)$"), "THE TRAITOR IS {1}"));
            R.Add((new Regex("^(.+) gọi thang máy! Chở được 2 khỉ, đóng sau 15 giây\\.$"), "{1} called the elevator! It takes 2 cubs and closes in 15 seconds."));
            R.Add((new Regex("^(.+) đã thoát bằng thang máy!$"), "{1} escaped by elevator!"));
            R.Add((new Regex("^(.+) đã chui xuống cống thoát ra ngoài!$"), "{1} escaped through the sewer!"));
            R.Add((new Regex("^(.+) nhặt được thẻ thang máy!$"), "{1} picked up the elevator card!"));
            R.Add((new Regex("^(.+) đánh rơi thẻ thang máy!$"), "{1} dropped the elevator card!"));
            R.Add((new Regex("^(.+) ném thùng trúng quái! Quái choáng\\.$"), "{1} hit the monster with a crate! It's stunned."));
            R.Add((new Regex("^(.+) húc sập một bức tường mỏng!$"), "{1} smashed through a thin wall!"));
            R.Add((new Regex("^(.+) cạy được nắp cống! Nhảy xuống để thoát\\.$"), "{1} pried the sewer hatch open! Drop in to escape."));
            R.Add((new Regex("^Bản đồ chưa chơi được: (.+)$"), "This map isn't playable yet: {1}"));
            // bản 27
            R.Add((new Regex("^(.+) chuyền (.+) cho (.+)\\.$"), "{1} handed {2} over to {3}."));
            D["NHẶT BỘ ĐÀM: NÓI ĐƯỢC VỚI ĐỒNG ĐỘI Ở XA CÓ BỘ ĐÀM"] = "GOT A WALKIE-TALKIE: TALK TO FAR TEAMMATES WHO HAVE ONE";
            D["ĐANG BÒ TRÊN TRẦN: ĐÁNH HOẶC NHẢY ĐỂ RƠI XUỐNG TÓM KHỈ"] = "ON THE CEILING: ATTACK OR JUMP TO DROP ON A CUB";
            D["DÍNH BẪY DÁN! ĐỨNG IM 2 GIÂY"] = "GLUE TRAP! STUCK FOR 2 SECONDS";
            R.Add((new Regex("^ĐANG CÕNG (.+): DÙNG ĐỂ ĐẶT XUỐNG$"), "CARRYING {1}: USE TO PUT DOWN"));
            R.Add((new Regex("^ĐƯỢC (.+) CÕNG: NHẢY ĐỂ XUỐNG$"), "{1} IS CARRYING YOU: JUMP TO GET DOWN"));
            R.Add((new Regex("^NHẶT TRANG SỔ TAY: (.+)$"), "NOTEBOOK PAGE: {1}"));
            R.Add((new Regex("^ĐÃ GIẢ GIỌNG (.+) KÊU CỨU$"), "FAKED {1} CALLING FOR HELP"));
            R.Add((new Regex("^(.+) cõng (.+) chạy!$"), "{1} is carrying {2} to safety!"));
            R.Add((new Regex("^(.+): Cứu tôi!$"), "{1}: Help me!"));
            R.Add((new Regex("^(.+) từ trên trần rơi xuống tóm gọn (.+)!$"), "{1} dropped from the ceiling and grabbed {2}!"));
            R.Add((new Regex("^(.+) dính bẫy dán, hét toáng lên!$"), "{1} is stuck in a glue trap and screaming!"));
            R.Add((new Regex("^Sổ tay: nhặt được trang \"(.+)\"$"), "Notebook: found the page \"{1}\""));
            R.Add((new Regex("^Hoàn thành thử thách tuần \"(.+)\": nhận lông riêng!$"), "Weekly challenge \"{1}\" done: exclusive fur unlocked!"));
        }
    }
}
