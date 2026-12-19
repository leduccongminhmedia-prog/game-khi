// Bản 16: sảnh gọn hơn. Chọn vai trước khi vào ván (Ngẫu nhiên / Làm quái / Làm khỉ con) để dễ chơi thử,
// bảng Hồ sơ (thống kê, đổi tên, đổi mật khẩu, đăng xuất) và bảng Thêm (danh hiệu, nhập mã, mời bạn).
// Vai chỉ giữ trong bộ nhớ (không lưu trên máy), gửi lên máy chủ mỗi khi đổi và mỗi lần mở sảnh.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TDM.Core;
using static TDM.Client.UiKit;

namespace TDM.Client
{
    public partial class Ui
    {
        public static string role = "";
        static readonly (string id, string vi, string en)[] RoleOpts = { ("", "Ngẫu nhiên", "Random"), ("mon", "Làm quái", "Monster"), ("cub", "Làm khỉ con", "Monkey cub") };
        readonly List<(Button b, string id)> hubRoleB = new List<(Button, string)>(), roomRoleB = new List<(Button, string)>();

        void SetRole(string id)
        {
            role = id ?? ""; PaintRole();
            if (Net.LoggedIn) Net.Req("role.set", new JObj { ["role"] = role }, r => { if (room != null) Msg(rMsg, RoleNote()); }, e => Msg(oMsg, e, true));
        }
        void SyncRole() { PaintRole(); if (Net.LoggedIn) Net.Req("role.set", new JObj { ["role"] = role }, null, null); }
        void PaintRole() { PaintRole17(); foreach (var (b, id) in hubRoleB) if (b) SetOn(b, id == role); foreach (var (b, id) in roomRoleB) if (b) SetOn(b, id == role); }
        string RoleNote() => role == "mon" ? L("Bạn sẽ làm quái (nếu nhiều người cùng chọn quái thì bốc thăm).", "You will be the monster (a draw if several pick it).")
            : role == "cub" ? L("Bạn sẽ làm khỉ con.", "You will be a monkey cub.") : L("Vai ngẫu nhiên.", "Random role.");
        // phòng chờ: một hàng chọn vai cho mọi người trong phòng
        void RoleRowRoom(Transform parent)
        {
            var row = Row(parent, 52, 8); roomRoleB.Clear();
            var lb = Txt(row, L("Vai", "Role"), 20, Theme.Mut, TextAnchor.MiddleLeft, true, "l", false); LE(lb, 90, 48);
            foreach (var (id, vi, en) in RoleOpts) { var rid = id; roomRoleB.Add((Btn(row, L(vi, en), () => SetRole(rid), "opt", 19, 180, 48, false), rid)); }
        }

        void ProfileModal()
        {
            if (!Net.LoggedIn) return;
            var u = Net.user;
            Modal(p =>
            {
                var h = HeadTxt(p, Json.S(u.GetValueOrDefault("display")), 32, Theme.Gold, TextAnchor.MiddleLeft); LE(h, -1, 46);
                Note(p, "@" + Json.S(u.GetValueOrDefault("username")), 18, null, 26);
                int g = Json.I(u.GetValueOrDefault("games")), w = Json.I(u.GetValueOrDefault("wins"));
                (string vi, string en, string v, Color c)[] st = {
                    ("Ván", "Games", g.ToString(), Theme.Ink), ("Tỉ lệ thắng", "Win rate", (g > 0 ? Mathf.RoundToInt(100f * w / g) : 0) + "%", Theme.Gold), ("Cứu bạn", "Rescues", Json.I(u.GetValueOrDefault("resc")).ToString(), Theme.Green),
                    ("Thoát", "Escapes", Json.I(u.GetValueOrDefault("esc")).ToString(), Theme.Green), ("Làm quái", "As monster", Json.I(u.GetValueOrDefault("mg")).ToString(), Theme.Blood2), ("Bắt khỉ", "Catches", Json.I(u.GetValueOrDefault("catch")).ToString(), Theme.Blood2) };
                for (int r = 0; r < 2; r++)
                {
                    var row = Row(p, 86, 10);
                    for (int i = r * 3; i < r * 3 + 3; i++)
                    {
                        var cell = Img(row, Theme.Card2, RoundS, "st"); LE(cell, 186, 84); VList(cell, 0, 4, TextAnchor.MiddleCenter);
                        var n = Txt(cell.transform, st[i].v, 34, st[i].c, TextAnchor.MiddleCenter, true, "n", false); n.font = FDisp; LE(n, -1, 46);
                        var lb = Txt(cell.transform, L(st[i].vi, st[i].en), 17, Theme.Mut, TextAnchor.MiddleCenter, false, "l", false); LE(lb, -1, 24);
                    }
                }
                Text msg = null;
                var nr = Row(p, 58, 10);
                mName = Field(nr, "Tên hiển thị", 400, 56, false, 20); mName.text = Json.S(u.GetValueOrDefault("display"));
                Btn(nr, "Lưu tên", () => Net.Req("profile", new JObj { ["display"] = mName.text }, r => { Net.user = r.GetValueOrDefault("user") as JObj ?? Net.user; RenderHub(); Msg(msg, "Đã đổi tên."); }, e => Msg(msg, e, true)), "sec", 20, 170, 56);
                if (!Net.Guest)
                {
                    var pr = Row(p, 58, 10); oPwRow = pr;
                    mOld = Field(pr, I18n.En ? "Old password" : "Mật khẩu cũ", 200, 56, true, 128); mNew = Field(pr, I18n.En ? "New password" : "Mật khẩu mới", 200, 56, true, 128);
                    Btn(pr, L("Đổi mật khẩu", "Change"), () => Net.Req("password", new JObj { ["oldPassword"] = mOld.text, ["newPassword"] = mNew.text }, r => { Net.token = r.GetValueOrDefault("token") as string ?? Net.token; mOld.text = mNew.text = ""; Msg(msg, "Đã đổi mật khẩu. Các máy khác đã bị đăng xuất."); }, e => Msg(msg, e, true)), "sec", 18, 160, 56, false);
                }
                var xr = Row(p, 58, 10); // bản 17: nhập mã quà và mời bạn chuyển vào Hồ sơ
                Btn(xr, L("Nhập mã quà tặng", "Redeem a code"), () => { CloseModal(); CodeModal(); }, "sec", 19, 290, 54, false);
                Btn(xr, L("Mời bạn chơi", "Invite friends"), () => { CloseModal(); RefModal(); }, "sec", 19, 290, 54, false);
                msg = Note(p, "", 18, null, 28);
                var br = Row(p, 60, 10);
                Btn(br, "Đăng xuất", () => { CloseModal(); LeaveRoomNow(); Net.Logout(() => OpenAcct()); }, "red", 20, 200, 56);
                var sp = New("sp", br); LE(sp, -1, -1, 1);
                Btn(br, "Đóng", CloseModal, "sec", 20, 160, 56);
            }, 660);
        }

        void MoreModal()
        {
            Modal(p =>
            {
                var h = HeadTxt(p, L("Thêm", "More"), 32, Theme.Gold, TextAnchor.MiddleLeft); LE(h, -1, 46);
                Btn(p, L("Danh hiệu", "Titles"), () => { CloseModal(); TitleModal(); }, "sec", 24, -1, 64, false);
                Btn(p, L("Nhập mã quà tặng", "Redeem a gift code"), () => { CloseModal(); CodeModal(); }, "sec", 24, -1, 64, false);
                Btn(p, L("Mời bạn chơi (mã giới thiệu)", "Invite friends (referral)"), () => { CloseModal(); RefModal(); }, "sec", 24, -1, 64, false);
                Btn(p, "Đóng", CloseModal, "sec", 20, -1, 56);
            }, 560);
        }

        // bản 16: bảng Chơi thử offline (tạm thời, xem GameRunner.OFFLINE_TEST)
        static string offRole = "", offMap = "tam", offMode = "song";
        void OfflineModal()
        {
            Modal(p =>
            {
                var h = HeadTxt(p, L("Chơi thử offline", "Offline test"), 32, Theme.Gold, TextAnchor.MiddleLeft); LE(h, -1, 46);
                Note(p, L("Chế độ thử: không cần máy chủ, chơi với bot, không cộng chuối hay điểm.", "Test mode: no server, bots only, no bananas or points."), 18, null, 50);
                var groups = new List<(Button b, string key, string v)>();
                void Paint() { foreach (var (b, k, v) in groups) SetOn(b, (k == "role" ? offRole : k == "map" ? offMap : offMode) == v); }
                void Line(string vi, string en, string key, (string v, string vi, string en)[] opts)
                {
                    var lb = Txt(p, L(vi, en), 20, Theme.Mut, TextAnchor.MiddleLeft, true, "l", false); LE(lb, -1, 28);
                    var row = Row(p, 60, 8);
                    float w = (680 - 8 * (opts.Length - 1)) / opts.Length;
                    foreach (var o in opts) { var v = o.v; var b = Btn(row, L(o.vi, o.en), () => { if (key == "role") offRole = v; else if (key == "map") offMap = v; else offMode = v; Paint(); }, "opt", 21, w, 58, false); groups.Add((b, key, v)); }
                }
                Line("Vai", "Role", "role", new[] { ("", "Ngẫu nhiên", "Random"), ("mon", "Làm quái", "Monster"), ("cub", "Làm khỉ con", "Monkey cub") });
                Line("Bản đồ", "Map", "map", new[] { ("tam", "Tầng 0", "Level 0"), ("nho", "Tầng 0 nhỏ", "Small"), ("ngau", "Mê cung", "Maze"), ("my", "Map tự xếp", "My map") }); // bản 18: Kho tối tạm tắt; bản 26: Mê cung ghép ngẫu nhiên, map tự xếp
                // bản 26: khỉ phản bội và số quái (để thử chế độ 2 quái)
                var xr = Row(p, 60, 8); var tb = new List<Button>(); var mb = new List<Button>();
                void PaintX() { SetOn(tb[0], GameRunner.offTraitor == 0); SetOn(tb[1], GameRunner.offTraitor == 1); SetOn(mb[0], GameRunner.offMons == 1); SetOn(mb[1], GameRunner.offMons == 2); }
                tb.Add(Btn(xr, L("Không phản bội", "No traitor"), () => { GameRunner.offTraitor = 0; PaintX(); }, "opt", 18, 165, 56, false));
                tb.Add(Btn(xr, L("Có phản bội", "Traitor"), () => { GameRunner.offTraitor = 1; PaintX(); }, "opt", 18, 165, 56, false));
                mb.Add(Btn(xr, L("1 quái", "1 monster"), () => { GameRunner.offMons = 1; PaintX(); }, "opt", 18, 165, 56, false));
                mb.Add(Btn(xr, L("2 quái", "2 monsters"), () => { GameRunner.offMons = 2; PaintX(); }, "opt", 18, 165, 56, false));
                PaintX();
                // bản 27: thử luật thử thách tuần
                var cr2 = Row(p, 56, 6); var cb = new List<(Button, string)>();
                void PaintC() { foreach (var (b, k) in cb) SetOn(b, GameRunner.offChal == k); }
                foreach (var k in new[] { "", "toi", "nhanh", "suong", "tay" }) { var kk = k; cb.Add((Btn(cr2, k == "" ? L("Ván thường", "Normal") : Game.ChallengeName(k, I18n.En), () => { GameRunner.offChal = kk; PaintC(); }, "opt", 16, 130, 52, false), k)); }
                PaintC();
                var modes = new List<(string, string, string)>(); foreach (var m in Catalog.Modes) modes.Add((m.id, m.name, m.nameEn));
                Line("Chế độ", "Mode", "mode", modes.ToArray());
                Paint();
                var br = Row(p, 66, 10);
                Btn(br, "Đóng", CloseModal, "sec", 20, 160, 60);
                Btn(br, L("Tự xếp bản đồ", "Map maker"), () => OpenMapMaker("off"), "sec", 18, 200, 60, false);
                var sp = New("sp", br); LE(sp, -1, -1, 1);
                Btn(br, L("Bắt đầu", "Start"), () =>
                {
                    string map = offMap;
                    if (map == "my") { if (string.IsNullOrEmpty(myMapCode)) { OpenMapMaker("off"); Toast(L("Xếp bản đồ trước rồi bấm Chơi thử.", "Make a map first, then tap Test play.")); return; } map = "ma:" + myMapCode; }
                    R.StartTest(offMode, map, offRole == "mon" ? "monster" : offRole == "cub" ? "monkey" : "random");
                }, "main", 26, 240, 62, false);
            }, 760);
        }
    }
}
