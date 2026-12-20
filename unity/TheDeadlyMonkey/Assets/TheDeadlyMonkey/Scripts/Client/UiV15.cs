// Bản 15: luồng mở game (đăng nhập / đăng ký / khách → đồng ý điều khoản → menu), Chính sách riêng tư và Điều khoản,
// tài khoản khách và nâng cấp, quên mật khẩu, email, xoá tài khoản, nhãn tuổi luôn hiện, giờ chơi còn lại (dưới 18),
// quảng cáo có thưởng mở skin (chỉ bản điện thoại).
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TDM.Core;
using static TDM.Client.UiKit;

namespace TDM.Client
{
    public partial class Ui
    {
        public bool gateToHub; // true: vào từ nút Chơi online (xong thì tới sảnh); false: lúc mở game (xong thì về menu)
        Toggle oCrash; Button oUpg; RectTransform oPwRow; Text ageTag;

        void BuildV15()
        {
            BuildTerms(); BuildMeta();
            // nhãn tuổi: luôn hiện ở góc trên, mọi màn (theo vùng phát hành, máy chủ gửi; mặc định 18+)
            // bản 23: dùng ảnh nhãn 18+ của bạn (gói menu chính); vùng có nhãn khác thì vẽ chữ trên nền tối
            var box = Img(root, new Color(0.08f, 0.08f, 0.08f, 0.9f), Round, "age", false); At(box.rectTransform, 1, 1, 44, 41, -330, -18, 1, 1); box.raycastTarget = false; box.preserveAspect = true;
            ageTag = Txt(box.transform, Net.AgeLabel, 18, Theme.Ink, TextAnchor.MiddleCenter, true, "t", false); Fill(ageTag.rectTransform); ageTag.raycastTarget = false;
        }
        public void TickV15()
        {
            TickMeta();
            if (ageTag)
            {
                var l = Net.AgeLabel; var bxI = ageTag.transform.parent.GetComponent<Image>(); var a18 = l == "18+" ? UiArt.Get("lobby/m_18.png") : null;
                if (bxI.sprite != (a18 ?? Round)) { bxI.sprite = a18 ?? Round; bxI.color = a18 ? Color.white : new Color(0.08f, 0.08f, 0.08f, 0.9f); }
                var lt = a18 ? "" : l; if (ageTag.text != lt) ageTag.text = lt; ageTag.transform.parent.SetAsLastSibling(); TickAge();
                // bản 18: menu chính có nhãn 18+ của bạn ở góc trái; sảnh và màn đăng nhập có thanh trên riêng nên ẩn nhãn nhỏ này
                // bản 24: lệnh ẩn / hiện trước nằm sau dấu // nên nhãn nhỏ này luôn hiện (trùng với nhãn của menu, đè lên nhãn trong ván)
                bool show = cur != "menu" && cur != "onl" && cur != "room" && !(cur == "hud" && tAge); // bản 42: phòng chờ có nhãn 18+ ở chân trang // menu và sảnh có nhãn 18+ to riêng; trong ván điện thoại có nhãn riêng dời được
                var bx = ageTag.transform.parent.gameObject; if (bx.activeSelf != show) bx.SetActive(show);
                // bản 38: trên điện thoại, các màn có khung lớn (Nạp chuối, Cách chơi, Cửa hàng, Cài đặt) thì nhãn dời ra sát góc màn hình, ngoài khung
                if (show) { bool edge = (Platform.Mobile && (cur == "topup" || cur == "help" || cur == "shop" || cur == "settings")) || cur == "offline"; var brt = (RectTransform)bx.transform; var want = edge ? new Vector2(-10, -10) : cur == "hud" ? new Vector2(-388, -18) : new Vector2(-330, -18); if (brt.anchoredPosition != want) { brt.anchoredPosition = want; brt.sizeDelta = edge ? new Vector2(38, 35) : new Vector2(44, 41); } }
                if (mAge && mAge.text != l) mAge.text = l;
            }
        }

        // ---------------- sau khi đăng nhập / đăng ký / vào bằng khách
        void AfterAuth()
        {
            if (Net.NeedTerms) { ShowTerms(false); return; }
            if (gateToHub) OpenHub(); else R.ToMenu();
            if (Net.Guest) Toast(L("Bạn đang chơi bằng tài khoản khách. Thoát game là mất tài khoản, hãy nâng cấp trong mục Chơi online để giữ tiến trình.", "You are playing as a guest. Quitting loses the account; upgrade it in Play online to keep your progress."), 10);
        }

        // ---------------- Điều khoản và Chính sách riêng tư
        RectTransform tmBody; Text tmHint; Toggle tmCheck; Button tmGo, tmNo, tmClose, tmTabT, tmTabP; RectTransform tmAgree; bool tmRead; string tmTab = "terms";
        void BuildTerms()
        {
            var s = Scr("terms", true, 1300, 980);
            var p = Panel(s, "panel"); At(p.rectTransform, 0.5f, 0.5f, 1180, 960); VList(p, 8, 22);
            H2(p.transform, L("Điều khoản và quyền riêng tư", "Terms and privacy"), 34);
            var tabs = Row(p.transform, 52);
            tmTabT = Btn(tabs, L("Điều khoản sử dụng", "Terms of Use"), () => { tmTab = "terms"; RenderTerms(); }, "opt", 20, 300, 50, false);
            tmTabP = Btn(tabs, L("Chính sách quyền riêng tư", "Privacy Policy"), () => { tmTab = "privacy"; RenderTerms(); }, "opt", 20, 360, 50, false);
            var v = New("v", p.transform); LE(v, -1, -1, -1, 1);
            var bg = Img(v, new Color(0, 0, 0, 0.35f), Round, "bg"); Fill(bg.rectTransform);
            tmBody = Scroll(v, out _); Fill((RectTransform)tmBody.parent, 14, 10, 14, 10); VList(tmBody, 6, 6); Fit(tmBody);
            tmHint = Note(p.transform, "", 17, Theme.Gold, 28);
            tmAgree = Row(p.transform, 52);
            tmCheck = Check(tmAgree, false, on => { if (tmGo) tmGo.interactable = on; });
            var ct = Txt(tmAgree, L("Tôi đã đọc và đồng ý với Điều khoản sử dụng và Chính sách quyền riêng tư", "I have read and agree to the Terms of Use and the Privacy Policy"), 19, Theme.Ink, TextAnchor.MiddleLeft, false, "c", false); LE(ct, -1, 48, 1);
            var br = Row(p.transform, 60);
            tmNo = Btn(br, L("Không đồng ý", "Decline"), () => { Net.Logout(() => { OpenAcct(); Toast(L("Cần đồng ý điều khoản để chơi online.", "You need to accept the terms to play online.")); }); }, "red", 20, 240, 56, false);
            var sp = New("sp", br); LE(sp, -1, -1, 1);
            tmClose = Btn(br, L("Đóng", "Close"), () => Show(from == "pause" ? "pause" : "settings"), "sec", 20, 200, 56, false);
            tmGo = Btn(br, L("Đồng ý và tiếp tục", "Agree and continue"), () =>
            {
                if (!tmCheck.isOn) return; tmGo.interactable = false;
                Net.AcceptTerms(_ => { tmGo.interactable = true; if (gateToHub) OpenHub(); else R.ToMenu(); }, e => { tmGo.interactable = true; Toast(T(e)); });
            }, "main", 22, 320, 56, false);
        }
        public void ShowTerms(bool readOnly)
        {
            tmRead = readOnly; tmTab = "terms";
            if (tmCheck) tmCheck.SetIsOnWithoutNotify(false); if (tmGo) tmGo.interactable = false;
            Show(tmAgree, !readOnly); Show(tmGo, !readOnly); Show(tmNo, !readOnly); Show(tmClose, readOnly);
            tmHint.text = readOnly ? "" : (Net.Adult ? L("Hãy đọc hết hai phần trước khi chơi online.", "Please read both parts before playing online.")
                : L("Bạn dưới 18 tuổi: hãy đọc cùng cha mẹ hoặc người giám hộ, và cần họ cho phép.", "You are under 18: read this with a parent or guardian, and you need their permission."));
            Show("terms"); RenderTerms();
        }
        void RenderTerms()
        {
            SetOn(tmTabT, tmTab == "terms"); SetOn(tmTabP, tmTab == "privacy");
            Clear(tmBody);
            var ta = Resources.Load<TextAsset>("legal/" + tmTab + (I18n.En ? "_en" : "_vi"));
            var text = ta != null ? ta.text : L("Không tìm thấy nội dung.", "Text not found.");
            foreach (var raw in text.Replace("\r", "").Split('\n'))
            {
                var line = raw.Trim(); if (line.Length == 0) continue;
                if (line.StartsWith("# ")) { var h = Txt(tmBody, line.Substring(2), 23, Theme.Gold, TextAnchor.UpperLeft, true, "h", false); LE(h, -1, -1); }
                else { var t = Txt(tmBody, line, 18, Theme.Ink, TextAnchor.UpperLeft, false, "p", false); LE(t, -1, -1); }
            }
        }

        // ---------------- tài khoản khách
        void GuestModal()
        {
            if (!Net.ready) { Msg(aMsg, "Chưa kết nối được máy chủ.", true); return; }
            InputField d = null, m = null, y = null; Text msg = null;
            Modal(p =>
            {
                var h = HeadTxt(p, L("Chơi bằng tài khoản khách", "Play as a guest"), 28, Theme.Gold, TextAnchor.MiddleLeft); LE(h, -1, 40);
                Note(p, L("Không cần mật khẩu. Tài khoản khách mất khi bạn thoát game (hoặc sau 7 ngày không chơi). Nâng cấp lên tài khoản thường lúc nào cũng được, giữ nguyên tiến trình.", "No password needed. A guest account is lost when you quit (or after 7 days unused). Upgrade any time to keep your progress."), 16, null, -1);
                var r = Row(p, 50);
                var dl = Txt(r, "Ngày sinh", 18, Theme.Mut, TextAnchor.MiddleLeft, true); LE(dl, 130, 46);
                d = Field(r, I18n.En ? "Day" : "Ngày", 90, 46, false, 2); m = Field(r, I18n.En ? "Month" : "Tháng", 90, 46, false, 2); y = Field(r, I18n.En ? "Year" : "Năm", 120, 46, false, 4);
                foreach (var f in new[] { d, m, y }) f.contentType = InputField.ContentType.IntegerNumber;
                Note(p, L("Ngày sinh chỉ dùng để áp luật tuổi, không ai khác thấy. Dưới 13 tuổi không chơi online được.", "Your date of birth only sets the age rules and nobody else sees it. Under 13 cannot play online."), 15, null, -1);
                msg = Note(p, "", 17, null, 26);
                var br = Row(p, 56);
                Btn(br, "Huỷ", CloseModal, "sec", 20, 150, 52);
                var sp = New("sp", br); LE(sp, -1, -1, 1);
                Btn(br, "Vào chơi", () =>
                {
                    if (!int.TryParse(d.text, out int dd) || !int.TryParse(m.text, out int mm) || !int.TryParse(y.text, out int yy) || dd < 1 || dd > 31 || mm < 1 || mm > 12 || yy < 1900) { Msg(msg, "Hãy nhập ngày sinh.", true); return; }
                    Net.Guest_(yy.ToString("0000") + "-" + mm.ToString("00") + "-" + dd.ToString("00"), R.SaveJ(), _ => { CloseModal(); AfterAuth(); }, e => Msg(msg, e, true));
                }, "main", 20, 220, 52);
            });
        }
        void UpgradeModal()
        {
            InputField un = null, dn = null, p1 = null, p2 = null, em = null; Text msg = null;
            Modal(p =>
            {
                var h = HeadTxt(p, L("Nâng cấp tài khoản khách", "Upgrade guest account"), 28, Theme.Gold, TextAnchor.MiddleLeft); LE(h, -1, 40);
                Note(p, L("Giữ nguyên chuối, đồ, hạng và thống kê. Sau khi nâng cấp bạn đăng nhập bằng tên và mật khẩu này.", "Keeps your bananas, items, rank and stats. Afterwards you log in with this name and password."), 16, null, -1);
                un = Field(p, "Tên đăng nhập (3-16 ký tự: chữ thường không dấu, số, dấu _)", -1, 48, false, 16);
                dn = Field(p, "Tên hiển thị trong game", -1, 48, false, 20); dn.text = Net.user != null ? Json.S(Net.user.GetValueOrDefault("display")) : "";
                p1 = Field(p, "Mật khẩu (ít nhất 8 ký tự)", -1, 48, true, 128); p2 = Field(p, "Nhập lại mật khẩu", -1, 48, true, 128);
                em = Field(p, "Email (không bắt buộc, chỉ để lấy lại mật khẩu)", -1, 48, false, 254); em.contentType = InputField.ContentType.EmailAddress;
                msg = Note(p, "", 17, null, 26);
                var br = Row(p, 56);
                Btn(br, "Huỷ", CloseModal, "sec", 20, 150, 52);
                var sp = New("sp", br); LE(sp, -1, -1, 1);
                Btn(br, "Nâng cấp", () =>
                {
                    if (p1.text != p2.text) { Msg(msg, "Hai lần nhập mật khẩu không khớp.", true); return; }
                    Net.Upgrade(new JObj { ["username"] = un.text.Trim().ToLowerInvariant(), ["display"] = dn.text.Trim(), ["password"] = p1.text, ["email"] = em.text.Trim() },
                        r => { CloseModal(); RenderHub(); Toast(T(Json.S(r.GetValueOrDefault("note")) ?? "Đã nâng cấp.")); }, e => Msg(msg, e, true));
                }, "main", 20, 220, 52);
            });
        }
        void RenderHub15()
        {
            bool g = Net.Guest;
            if (oUpg) Show(oUpg, g); if (oPwRow) Show(oPwRow, !g);
            if (g && oCoins) oCoins.text += L(" · tài khoản khách: nâng cấp để giữ tiến trình", " · guest: upgrade to keep progress");
        }
        string PlayLine()
        {
            if (!Net.PlayLimited) return "";
            int left = Net.PlayLeft; return (NewsLine().Length > 0 ? "  ·  " : "") + (left <= 0 ? L("Hôm nay đã chơi đủ giờ", "No play time left today") : L("Hôm nay còn " + left + " phút chơi", left + " min of play left today"));
        }

        // ---------------- quên mật khẩu (mã 6 số gửi tới email của tài khoản)
        void ForgotModal()
        {
            if (!Net.ready) { Msg(aMsg, "Chưa kết nối được máy chủ.", true); return; }
            InputField un = null, code = null, np = null; Text msg = null; RectTransform step2 = null;
            Modal(p =>
            {
                var h = HeadTxt(p, L("Lấy lại mật khẩu", "Reset password"), 28, Theme.Gold, TextAnchor.MiddleLeft); LE(h, -1, 40);
                Note(p, L("Chỉ dùng được khi tài khoản đã lưu email. Mã gồm 6 số, dùng được 15 phút.", "Works only if the account has an email saved. The 6-digit code lasts 15 minutes."), 16, null, -1);
                var r = Row(p, 50); un = Field(r, "Tên đăng nhập", 300, 48, false, 16); un.text = lUser ? lUser.text : "";
                Btn(r, "Gửi mã", () => Net.Req("pw.forgot", new JObj { ["username"] = un.text.Trim().ToLowerInvariant() }, res => { Msg(msg, Json.S(res.GetValueOrDefault("note"))); Show(step2, true); }, e => Msg(msg, e, true)), "sec", 18, 160, 48);
                step2 = New("s2", p); VList(step2, 8); LE(step2, -1, -1);
                code = Field(step2, I18n.En ? "6-digit code" : "Mã 6 số", -1, 48, false, 6); code.contentType = InputField.ContentType.IntegerNumber;
                np = Field(step2, I18n.En ? "New password" : "Mật khẩu mới", -1, 48, true, 128);
                Btn(step2, "Đổi mật khẩu", () => Net.Req("pw.reset", new JObj { ["username"] = un.text.Trim().ToLowerInvariant(), ["code"] = code.text.Trim(), ["newPassword"] = np.text },
                    res => { CloseModal(); Msg(aMsg, Json.S(res.GetValueOrDefault("note"))); if (lUser) lUser.text = un.text.Trim().ToLowerInvariant(); }, e => Msg(msg, e, true)), "main", 20, -1, 52);
                Show(step2, false);
                msg = Note(p, "", 17, null, -1);
                var br = Row(p, 56); var sp = New("sp", br); LE(sp, -1, -1, 1); Btn(br, "Đóng", CloseModal, "sec", 20, 160, 52);
            });
        }
        // ---------------- email để lấy lại mật khẩu
        void EmailModal()
        {
            if (!Net.LoggedIn) { Toast(T("Hãy đăng nhập trước.")); return; }
            if (Net.Guest) { Toast(L("Hãy nâng cấp tài khoản khách trước.", "Upgrade your guest account first.")); return; }
            InputField em = null, pw = null; Text msg = null;
            Modal(p =>
            {
                var h = HeadTxt(p, L("Email lấy lại mật khẩu", "Recovery email"), 28, Theme.Gold, TextAnchor.MiddleLeft); LE(h, -1, 40);
                var cur = Net.user != null ? Json.S(Net.user.GetValueOrDefault("mail")) : null;
                Note(p, (cur != null ? L("Email hiện tại: ", "Current email: ") + cur + ". " : L("Chưa có email. ", "No email yet. ")) + L("Để trống rồi lưu là gỡ email.", "Leave it empty and save to remove it."), 16, null, -1);
                em = Field(p, "Email", -1, 48, false, 254); em.contentType = InputField.ContentType.EmailAddress;
                pw = Field(p, I18n.En ? "Your password" : "Mật khẩu của bạn", -1, 48, true, 128);
                msg = Note(p, "", 17, null, 26);
                var br = Row(p, 56); Btn(br, "Huỷ", CloseModal, "sec", 20, 150, 52); var sp = New("sp", br); LE(sp, -1, -1, 1);
                Btn(br, "Lưu", () => Net.Req("email.set", new JObj { ["email"] = em.text.Trim(), ["password"] = pw.text }, r => { Net.TakeMe(r); CloseModal(); Toast(T(Json.S(r.GetValueOrDefault("note")) ?? "Đã lưu.")); }, e => Msg(msg, e, true)), "main", 20, 180, 52);
            });
        }
        // ---------------- xoá tài khoản (vĩnh viễn)
        void DeleteModal()
        {
            if (!Net.LoggedIn) { Toast(T("Hãy đăng nhập trước.")); return; }
            InputField pw = null; Text msg = null; Toggle sure = null;
            Modal(p =>
            {
                var h = HeadTxt(p, L("Xoá tài khoản", "Delete account"), 28, Theme.Red, TextAnchor.MiddleLeft); LE(h, -1, 40);
                Note(p, L("Xoá vĩnh viễn tài khoản, chuối, đồ, hạng, bạn bè và lịch sử chơi. Không khôi phục được.", "Permanently deletes your account, bananas, items, rank, friends and history. This cannot be undone."), 17, Theme.Ink, -1);
                if (!Net.Guest) pw = Field(p, I18n.En ? "Your password" : "Mật khẩu của bạn", -1, 48, true, 128);
                var r = Row(p, 50); sure = Check(r, false, null); var st = Txt(r, L("Tôi hiểu và muốn xoá", "I understand and want to delete it"), 18, Theme.Ink, TextAnchor.MiddleLeft, false, "s", false); LE(st, -1, 46, 1);
                msg = Note(p, "", 17, null, 26);
                var br = Row(p, 56); Btn(br, "Huỷ", CloseModal, "sec", 20, 150, 52); var sp = New("sp", br); LE(sp, -1, -1, 1);
                Btn(br, L("Xoá vĩnh viễn", "Delete forever"), () =>
                {
                    if (!sure.isOn) { Msg(msg, L("Hãy đánh dấu ô xác nhận.", "Tick the box to confirm."), true); return; }
                    Net.Req("account.delete", new JObj { ["confirm"] = true, ["password"] = pw ? pw.text : "" }, res => { CloseModal(); LeaveRoomNow(); Net.Forget(); OpenAcct(); Toast(T(Json.S(res.GetValueOrDefault("note")) ?? "Đã xoá tài khoản.")); }, e => Msg(msg, e, true));
                }, "red", 20, 240, 52, false);
            });
        }

        // ---------------- tin bản 15 từ máy chủ
        void WireNet15()
        {
            WireMeta();
            Net.On("play", _ => { RenderHub(); if (Net.PlayLimited && Net.PlayLeft <= 0 && cur == "room") { } });
            Net.On("notice", m => { var t = Json.S(m.GetValueOrDefault("text")); if (string.IsNullOrEmpty(t)) return; Toast(T(t), 10); if (R.online) Banner(t, 5); });
            Net.On("me", _ => { if (Net.LoggedIn && adInfo == null) Net.Req("ad.info", null, TakeAds, null); });
        }

        // ---------------- quảng cáo có thưởng (mở skin). Chỉ bản điện thoại; trong Unity Editor có quảng cáo thử để kiểm tra.
        JObj adInfo;
        void TakeAds(JObj r) { adInfo = r; if (cur == "shop") RenderShop(); }
        public static bool AdsHere => Ads.Available;
        public int AdSeen(string kind, string id)
        {
            foreach (var o in Json.A(adInfo?.GetValueOrDefault("items")) ?? new List<object>()) if (o is JObj j && Json.S(j.GetValueOrDefault("kind")) == kind && Json.S(j.GetValueOrDefault("id")) == id) return Json.I(j.GetValueOrDefault("seen"));
            return 0;
        }
        public void WatchAd(string kind, string id, string nm)
        {
            if (!Net.LoggedIn) { Toast(T("Hãy đăng nhập trước.")); return; }
            if (!Ads.Available) { Toast(L("Quảng cáo chưa có trên bản này.", "Ads are not available in this build.")); return; }
            Net.Req("ad.start", new JObj { ["kind"] = kind, ["id"] = id }, st =>
            {
                string ticket = Json.S(st.GetValueOrDefault("ticket")); bool child = Json.B(st.GetValueOrDefault("childSafe"));
                Ads.Show(child, ok =>
                {
                    if (!ok) { Toast(L("Quảng cáo chưa xem hết nên chưa được tính.", "The ad was not finished, so it did not count.")); return; }
                    Net.Req("ad.done", new JObj { ["ticket"] = ticket }, r => { Net.TakeMe(r); TakeAds(r); Toast(T(Json.S(r.GetValueOrDefault("note")) ?? "")); }, e => Toast(T(e)));
                });
            }, e => Toast(T(e)));
        }
    }
}
