// Bản 49: chữ, mũi tên, gợi ý cho lối chơi mới (gom quà, nhốt lồng, cứu bạn, hoá quái) và bản tiếng Anh của các câu do luật chơi gửi ra.
using System.Text.RegularExpressions;
using TDM.Core;
using UnityEngine;
using static TDM.Client.UiKit;
using V3 = TDM.Core.V3;
using Char = TDM.Core.Char;

namespace TDM.Client
{
    public partial class Ui
    {
        // dòng nhiệm vụ trên cùng; false = dùng câu chung cũ
        static bool Obj49(Game G, Char p, bool meMon, int live, out string obj)
        {
            obj = ""; int inside = G.InCage(), need = Mathf.Max(0, G.NeedEscape() - G.escaped);
            if (p.turnT > 0) { obj = L("Bạn đang hoá thành khỉ quái...", "You are turning into a monster..."); return true; }
            if (p.jail) { int s = Mathf.CeilToInt(p.jailT); obj = L("Bạn bị nhốt! Chờ bạn tới mở lồng. Còn " + s + " giây là hoá quái.", "You are caged! Wait for a friend to open it. " + s + " s until you turn."); return true; }
            if (G.exitsOpen)
            {
                obj = meMon ? L("Cửa đã mở! Chặn khỉ ở lối ra. Còn " + live + " khỉ.", "The exit is open! Block it. " + live + " cubs left.")
                    : need > 0 ? L("Cửa đã mở! Chạy ra lối thoát. Cần thêm " + need + " khỉ thoát để thắng.", "The exit is open! Run. " + need + " more must escape to win.") : L("Cửa đã mở! Chạy ra lối thoát.", "The exit is open! Run for it.");
                return true;
            }
            string cage = inside > 0 ? L(" Lồng đang nhốt " + inside + " khỉ.", " " + inside + " in the cage.") : "";
            if (G.mode == "song")
            {
                string n = G.gaveGifts + "/" + G.needGifts;
                obj = meMon ? L("Bắt khỉ, đừng cho chúng gom đủ quà (" + n + ").", "Catch the cubs before they gather all gifts (" + n + ").") + cage
                    : p.gift >= 0 ? L("Đang mang quà: đem về cây thông ở sảnh giữa (" + n + ").", "Carrying a gift: take it to the tree in the hall (" + n + ").") + cage
                    : L("Nhặt quà mang về cây thông: " + n + ".", "Bring gifts to the tree: " + n + ".") + cage;
                return true;
            }
            int done = 0; foreach (var t in G.tasks) if (t.done) done++; string k = done + "/" + G.NeedStations();
            obj = (meMon ? L("Canh trạm điện, bắt khỉ trước khi cổng mở. Khỉ đã sửa " + k + ".", "Guard the stations, catch cubs before the gates open. Repaired " + k + ".") : L("Sửa trạm điện để mở hai cổng: " + k + ".", "Repair stations to open both gates: " + k + ".")) + cage;
            return true;
        }
        // mũi tên chỉ đường khi cửa chưa mở
        static void Arrow49(Game G, Char p, ref V3? key, ref string what, ref Color col)
        {
            if (p.jail || p.turnT > 0) return;
            if (p.monster) { if (G.mode == "song") { key = G.treeP; what = L("Cây thông ", "Tree "); col = Cv.Hex(0xff5a3c); } return; }
            if (p.gift >= 0) { key = G.treeP; what = L("Cây thông ", "Tree "); col = Theme.Gold; return; }
            if (G.InCage() > 0) { key = G.cageP; what = L("Cứu bạn ", "Rescue "); col = Cv.Hex(0xffa040); return; }
            if (G.mode != "song") return;
            float bd = 1e9f; foreach (var g in G.gifts) { if (g.st != 0) continue; float d = MathX.Hyp2(g.p.x - p.pos.x, g.p.z - p.pos.z); if (d < bd) { bd = d; key = g.p; } }
            if (key.HasValue) { what = L("Quà ", "Gift "); col = Cv.Hex(0xff8fc0); }
        }
        // gợi ý thao tác cạnh lồng; true = đã dùng
        bool Prompt49(Game G, Char p, ref string pr, ref bool use)
        {
            if (!G.rules49 || !G.CanFree(p)) return false;
            use26 = "freecage"; use = true;
            pr = (p.inp.use && G.cageProg > 0 ? L("Đang mở lồng… ", "Opening the cage… ") : Platform.Touch ? L("Giữ nút Mở lồng để cứu bạn ", "Hold Open cage to free your friends ") : L("Giữ phím E để mở lồng cứu bạn ", "Hold the E key to free your friends ")) + Mathf.FloorToInt(G.cageProg * 100) + "%";
            return true;
        }
    }

    public static partial class I18n
    {
        static void Add49()
        {
            D["BỊ NHỐT VÀO LỒNG! CHỜ BẠN TỚI CỨU"] = "CAGED! WAIT FOR A FRIEND TO FREE YOU";
            D["LỒNG BỊ MỞ! KHỈ ĐANG CHẠY"] = "THE CAGE IS OPEN! CUBS ARE RUNNING";
            D["BẠN ĐANG HOÁ QUÁI..."] = "YOU ARE TURNING...";
            D["BẠN ĐÃ THÀNH KHỈ QUÁI! ĐI BẮT KHỈ CON"] = "YOU ARE A MONSTER NOW! CATCH THE CUBS";
            D["ĐANG MANG QUÀ: ĐEM VỀ CÂY THÔNG Ở SẢNH GIỮA"] = "CARRYING A GIFT: TAKE IT TO THE TREE IN THE HALL";
            D["Hoá quái"] = "Turned"; D["Khỉ quái"] = "Turned monkey"; D["Tất cả khỉ đã bị bắt"] = "Every cub was caught";
            void A(string re, string tpl) => R.Insert(0, (new Regex(re), tpl));
            A("^(.+) nhốt (.+) vào lồng! Tới lồng cứu bạn\\.$", "{1} caged {2}! Go to the cage and free them.");
            A("^(.+) BỊ NHỐT! TỚI LỒNG CỨU BẠN$", "{1} IS CAGED! GO FREE THEM");
            A("^ĐƯỢC (.+) CỨU! BỊ BẮT LẦN NỮA LÀ HOÁ QUÁI$", "{1} FREED YOU! CAUGHT AGAIN, YOU TURN");
            A("^(.+) mở lồng, cứu được (\\d+) khỉ!$", "{1} opened the cage and freed {2}!");
            A("^BẠN ĐÃ CỨU (\\d+) KHỈ! CHẠY NGAY$", "YOU FREED {1}! RUN");
            A("^(.+) đang hoá thành khỉ quái!$", "{1} is turning into a monster!");
            A("^CÒN (\\d+) GIÂY LÀ HOÁ QUÁI$", "{1} SECONDS UNTIL YOU TURN");
            A("^(.+) đặt một món quà dưới cây thông\\. Còn (\\d+) món\\.$", "{1} put a gift under the tree. {2} to go.");
            A("^(.+) đặt một món quà dưới cây thông\\. Đủ quà rồi!$", "{1} put the last gift under the tree!");
            A("^ĐÃ ĐẶT QUÀ! CÒN (\\d+) MÓN$", "GIFT DELIVERED! {1} TO GO");
            A("^mới có (\\d+) khỉ thoát, cần (\\d+)$", "only {1} escaped, {2} needed");
            A("^Hết giờ, mới có (\\d+) khỉ thoát, cần (\\d+)$", "Time’s up, only {1} escaped, {2} needed");
        }
    }
}
