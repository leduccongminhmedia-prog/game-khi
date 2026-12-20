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
        void PaintRole() { PaintRole17(); foreach (var (b, id) in hubRoleB) if (b) SetOn(b, id == role); foreach (var (b, id) in roomRoleB) if (b) SetOn(b, id == role); PaintRole40(); }
        string RoleNote() => role == "mon" ? L("Bạn sẽ làm quái (nếu nhiều người cùng chọn quái thì bốc thăm).", "You will be the monster (a draw if several pick it).")
            : role == "cub" ? L("Bạn sẽ làm khỉ con.", "You will be a monkey cub.") : L("Vai ngẫu nhiên.", "Random role.");
        // phòng chờ: một hàng chọn vai cho mọi người trong phòng
        void RoleRowRoom(Transform parent)
        {
            var row = Row(parent, 52, 8); roomRoleB.Clear();
            var lb = Txt(row, L("Vai", "Role"), 20, Theme.Mut, TextAnchor.MiddleLeft, true, "l", false); LE(lb, 90, 48);
            foreach (var (id, vi, en) in RoleOpts) { var rid = id; roomRoleB.Add((Btn(row, L(vi, en), () => SetRole(rid), "opt", 19, 180, 48, false), rid)); }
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
    }
}
