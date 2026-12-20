// Bản 17: sảnh Chơi online theo ảnh mẫu của bạn (bộ hình the_deadly_monkey_online_ui_pack).
// Thanh trên: MENU, Đăng xuất | tên (bấm để mở Hồ sơ), chuối, hạng, Nâng cấp / Nạp.
// Cột trái: tiêu đề CHƠI ONLINE, một dòng thống kê, nút đỏ VÀO PHÒNG CÔNG KHAI, nút thép TẠO PHÒNG RIÊNG, mã phòng + VÀO,
// hàng nhỏ chọn vai + 1 chọi 1. Dưới cùng: 6 ô (Nhiệm vụ, Quà ngày có chấm, Danh hiệu, Hộp mù, Xếp hạng, Bạn bè có số).
// Biểu tượng là hình trắng xương: đổi màu bằng Image.color (vàng hổ phách #EAB308 khi rê chuột / có tin mới).
// Nền là cảnh hành lang 3D của menu (không phủ đen), chỉ có dải tối bên trái cho chữ dễ đọc. PC và điện thoại dùng chung.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TDM.Core;
using static TDM.Client.UiKit;

namespace TDM.Client
{
    // biểu tượng đổi sang vàng hổ phách khi rê chuột hoặc chạm giữ
    public class HoverTint : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        public Graphic[] g; public Color normal, hot;
        public void OnPointerEnter(PointerEventData e) { foreach (var x in g) if (x) x.color = hot; }
        public void OnPointerExit(PointerEventData e) { foreach (var x in g) if (x) x.color = normal; }
        void OnDisable() { foreach (var x in g) if (x) x.color = normal; }
    }

    public partial class Ui
    {
        static readonly Color Bone = Cv.Hex(0xECE8DF), Ash = Cv.Hex(0xA1A1AA), Amber = Cv.Hex(0xEAB308), ChipBg = new Color(0.043f, 0.051f, 0.059f, 0.78f);
        RectTransform lobFriends; Text lobName, lobLv, lobBan, lobRank, lobNews, lobRoleT, lobFriendT, lobFriendN; Image lobRankDot, lobDailyDot; RectTransform lobFriendBadge; Button lobUpg; Text lobUpgT;
        bool lobDailyReady;

        static Image LChip(Transform p, float w, float h)
        {
            var c = Img(p, ChipBg, RoundS, "chip", true); LE(c, w, h);
            var ol = c.gameObject.AddComponent<Outline>(); ol.effectColor = new Color(1, 1, 1, 0.14f); ol.effectDistance = new Vector2(1.5f, -1.5f);
            return c;
        }
        // nút ảnh của bạn (đỏ / thép), cắt 9 mảnh nên dài ngắn đều giữ viền
        static Button LBtn(Transform p, string art, string label, int size, float w, float h, UnityEngine.Events.UnityAction onClick, string icon = null)
        {
            var sp = UiArt.Get("lobby/" + art + ".png");
            var im = Img(p, sp ? Color.white : (art == "btn_red" ? Cv.Hex(0x991B1B) : Cv.Hex(0x2b3036)), sp ? sp : RoundS, "lb-" + art, true);
            if (sp) { im.type = Image.Type.Sliced; im.pixelsPerUnitMultiplier = sp.rect.height / Mathf.Max(40, h); } // bản 36: viền ảnh co theo chiều cao nút
            bool dark = art == "btn_gold" || art == "btn_amber"; // nền vàng: chữ tối, không bóng (theo bộ giao diện mới)
            LE(im, w, h);
            var b = im.gameObject.AddComponent<Button>(); b.targetGraphic = im;
            var cb = ColorBlock.defaultColorBlock; cb.normalColor = Color.white; cb.highlightedColor = new Color(1, 0.95f, 0.85f); cb.pressedColor = new Color(0.75f, 0.7f, 0.65f); cb.selectedColor = Color.white; cb.fadeDuration = 0.06f; b.colors = cb;
            im.gameObject.AddComponent<PressPop>();
            if (onClick != null) b.onClick.AddListener(() => { OnClickSfx?.Invoke(); onClick(); });
            var row = New("in", im.transform); Fill(row); HList(row, 18, 0, TextAnchor.MiddleCenter);
            var gs = new List<Graphic>();
            if (icon != null && UiArt.Get("lobby/" + icon + ".png"))
            {
                var ic = Img(row, dark ? Ink2 : Bone, UiArt.Get("lobby/" + icon + ".png"), "ic"); ic.preserveAspect = true; LE(ic, h * 0.46f, h * 0.46f); gs.Add(ic);
            }
            var t = Txt(row, label, size, dark ? Ink2 : Bone, TextAnchor.MiddleCenter, true, "t", false); t.font = FHead; t.horizontalOverflow = HorizontalWrapMode.Overflow; LE(t, -1, h);
            if (!dark) { var sh = t.gameObject.AddComponent<Shadow>(); sh.effectColor = new Color(0, 0, 0, 0.75f); sh.effectDistance = new Vector2(2, -3); }
            gs.Add(t);
            var ht = im.gameObject.AddComponent<HoverTint>(); ht.g = gs.ToArray(); ht.normal = dark ? Ink2 : Bone; ht.hot = dark ? Cv.Hex(0x5a3a08) : Amber;
            return b;
        }
        // ô vuông thanh dưới: biểu tượng + chữ
        Button LTile(Transform p, string icon, string label, UnityEngine.Events.UnityAction onClick, out Text lab)
        {
            var sp = UiArt.Get("lobby/tile.png");
            var im = Img(p, sp ? Color.white : ChipBg, sp ? sp : RoundS, "tile", true); if (sp) im.type = Image.Type.Sliced; LE(im, 150, 150);
            var b = im.gameObject.AddComponent<Button>(); b.targetGraphic = im;
            var cb = ColorBlock.defaultColorBlock; cb.normalColor = Color.white; cb.highlightedColor = new Color(1, 0.95f, 0.85f); cb.pressedColor = new Color(0.75f, 0.7f, 0.65f); cb.selectedColor = Color.white; b.colors = cb;
            im.gameObject.AddComponent<PressPop>();
            b.onClick.AddListener(() => { OnClickSfx?.Invoke(); onClick(); });
            var ic = Img(im.transform, Bone, UiArt.Get("lobby/" + icon + ".png"), "ic"); ic.preserveAspect = true; ic.raycastTarget = false; At(ic.rectTransform, 0.5f, 1, 68, 68, 0, -22, 0.5f, 1);
            lab = Txt(im.transform, label, 21, Bone, TextAnchor.MiddleCenter, true, "l", false); lab.font = FB; lab.raycastTarget = false; At(lab.rectTransform, 0.5f, 0, 146, 34, 0, 14, 0.5f, 0);
            var ht = im.gameObject.AddComponent<HoverTint>(); ht.g = new Graphic[] { ic, lab }; ht.normal = Bone; ht.hot = Amber;
            return b;
        }

        void BuildLobby17(RectTransform s)
        {
            // dải tối bên trái cho chữ dễ đọc, bên phải để lộ hành lang và Quái Khỉ của màn menu
            var shade = Img(s, new Color(0, 0, 0, 0.78f), FadeR, "shade"); shade.raycastTarget = false; var sr = shade.rectTransform; sr.anchorMin = Vector2.zero; sr.anchorMax = new Vector2(0.62f, 1); sr.offsetMin = sr.offsetMax = Vector2.zero;
            var bot = Img(s, new Color(0, 0, 0, 0.55f), null, "bot"); bot.raycastTarget = false; var br = bot.rectTransform; br.anchorMin = Vector2.zero; br.anchorMax = new Vector2(1, 0); br.pivot = new Vector2(0.5f, 0); br.sizeDelta = new Vector2(0, 230); br.anchoredPosition = Vector2.zero;
            bot.color = new Color(0, 0, 0, 0.35f);

            // ---- thanh trên trái: MENU, Đăng xuất
            var tl = New("tl", s); At(tl, 0, 1, 640, 74, 40, -28, 0, 1); HList(tl, 16, 0, TextAnchor.MiddleLeft);
            // bản 24: nhãn tuổi của sảnh (ảnh 18+ của bạn; vùng có nhãn khác thì chữ trên nền tối), cùng hàng với nút MENU
            { var ab = UiArt.Get("lobby/m_18.png"); var ai = Img(tl, ab ? Color.white : new Color(0.08f, 0.09f, 0.1f, 0.9f), ab ? ab : RoundS, "age"); ai.preserveAspect = true; ai.raycastTarget = false; LE(ai, 66, 62);
              lobAge = Txt(ai.transform, ab ? "" : Net.AgeLabel, 24, Bone, TextAnchor.MiddleCenter, true, "t", false); Fill(lobAge.rectTransform); lobAge.font = FHead; lobAge.raycastTarget = false; if (ab) lobAge = null; }
            var mb = LBtn(tl, "btn_steel", L("‹  MENU", "‹  MENU"), 30, 200, 74, () => { LeaveRoomNow(); R.ToMenu(); });
            mb.GetComponentInChildren<Text>().color = Amber; mb.GetComponent<HoverTint>().normal = Amber;
            LBtn(tl, "btn_steel", L("Đăng xuất", "Log out"), 24, 230, 74, LogoutAsk17);

            // ---- thanh trên phải: tên (bấm = Hồ sơ), ví chuối, hạng, Nâng cấp
            var tr = New("tr", s); At(tr, 1, 1, 1100, 74, -40, -28, 1, 1); HList(tr, 16, 0, TextAnchor.MiddleRight);
            // bản 28: ảnh đại diện + tên + cấp, bấm vào mở Hồ sơ
            var nc = LChip(tr, 360, 74); HList(nc, 10, 8, TextAnchor.MiddleLeft);
            var nb = nc.gameObject.AddComponent<Button>(); nb.targetGraphic = nc; nb.onClick.AddListener(() => { OnClickSfx?.Invoke(); ProfileModal(); });
            lobAv = AvatarCircle(nc.transform, 58, 3);
            var ncol = New("ncol", nc.transform); VList(ncol, 0, 0, TextAnchor.MiddleLeft); LE(ncol, -1, 64, 1);
            lobName = Txt(ncol, "", 24, Bone, TextAnchor.MiddleLeft, true, "n", false); lobName.font = FHead; LE(lobName, -1, 34); lobName.horizontalOverflow = HorizontalWrapMode.Overflow;
            lobLv = Txt(ncol, "", 17, Amber, TextAnchor.MiddleLeft, true, "lv", false); LE(lobLv, -1, 24); lobLv.raycastTarget = false;
            var wc = LChip(tr, 560, 74); HList(wc, 12, 18, TextAnchor.MiddleLeft);
            if (UiArt.Get("nap/bar.png")) { var bb = BananaBar(wc.transform, 196); lobBan = bb.GetComponentInChildren<Text>(); } // bản 24: thanh đếm chuối của bạn, "+" mở Nạp chuối
            else
            {
                var bn = UiArt.Get("hud/banana.png");
                if (bn) { var bi = Img(wc.transform, Color.white, bn, "banana"); bi.preserveAspect = true; LE(bi, 42, 42); }
                lobBan = Txt(wc.transform, "0", 28, Amber, TextAnchor.MiddleLeft, true, "b", false); lobBan.font = FHead; LE(lobBan, 90, 64);
            }
            lobRankDot = Img(wc.transform, Cv.Hex(0xB87333), Circle, "rd"); LE(lobRankDot, 30, 30);
            lobRank = Txt(wc.transform, "", 26, Amber, TextAnchor.MiddleLeft, true, "r", false); lobRank.font = FHead; LE(lobRank, -1, 64, 1); lobRank.horizontalOverflow = HorizontalWrapMode.Overflow;
            var ub = Img(wc.transform, new Color(0.35f, 0.22f, 0.05f, 0.85f), RoundS, "upg", true); LE(ub, 150, 54);
            var uo = ub.gameObject.AddComponent<Outline>(); uo.effectColor = Amber; uo.effectDistance = new Vector2(2, -2);
            lobUpg = ub.gameObject.AddComponent<Button>(); lobUpg.targetGraphic = ub; lobUpg.onClick.AddListener(() => { OnClickSfx?.Invoke(); if (Net.Guest) UpgradeModal(); else { from = "onl"; Show("topup"); } });
            lobUpgT = Txt(ub.transform, "", 22, Bone, TextAnchor.MiddleCenter, true, "t", false); lobUpgT.font = FHead; Fill(lobUpgT.rectTransform);
            oUpg = null;

            // ---- cột trái
            var col = New("col", s); At(col, 0, 1, 600, 10, 64, -128, 0, 1); VList(col, 14, 0, TextAnchor.UpperLeft); Fit(col);
            var ttl = UiArt.Get("lobby/title_choi_online.png");
            if (ttl && !I18n.En) { var ti = Img(col, Color.white, ttl, "title"); ti.preserveAspect = true; LE(ti, 560, 560f * ttl.rect.height / ttl.rect.width); }
            else { var tt = Txt(col, L("CHƠI ONLINE", "PLAY ONLINE"), 80, Bone, TextAnchor.MiddleLeft, true, "title", false); tt.font = FHead; LE(tt, 600, 104); var ts = tt.gameObject.AddComponent<Shadow>(); ts.effectColor = new Color(0, 0, 0, 0.8f); ts.effectDistance = new Vector2(3, -4); }
            // bản 28: bỏ dải thống kê ở sảnh (đã có trong Hồ sơ)
            var g1 = New("g1", col); LE(g1, -1, 2);
            LBtn(col, "btn_red", L("VÀO PHÒNG CÔNG KHAI", "JOIN PUBLIC ROOM"), 38, 600, 104, () => JoinRoom("room.quick", null), "ic_phong_cong_khai");
            LBtn(col, "btn_steel", L("TẠO PHÒNG RIÊNG", "CREATE PRIVATE ROOM"), 36, 600, 92, CreateModal);
            var cr = New("cr", col); HList(cr, 18, 0, TextAnchor.MiddleLeft); LE(cr, 600, 80);
            oCode = Field(cr, I18n.En ? "Room code..." : "Mã phòng...", 400, 80, false, 5); oCode.characterValidation = InputField.CharacterValidation.Alphanumeric;
            oCode.textComponent.fontSize = 28; ((Text)oCode.placeholder).fontSize = 28;
            LBtn(cr, "btn_steel", L("VÀO", "JOIN"), 34, 182, 80, () => { var c = oCode.text.Trim(); if (c.Length > 0) JoinRoom("room.join", c); else Msg(oMsg, L("Nhập mã phòng trước đã.", "Type a room code first."), true); });
            // hàng nhỏ: vai khi vào ván (để thử) + 1 chọi 1
            var rr = New("rr", col); HList(rr, 18, 0, TextAnchor.MiddleLeft); LE(rr, 600, 60);
            var rb = LBtn(rr, "btn_steel", "", 22, 400, 60, () => { int i = System.Array.FindIndex(RoleOpts, o => o.id == role); SetRole(RoleOpts[(i + 1) % RoleOpts.Length].id); });
            lobRoleT = rb.GetComponentInChildren<Text>();
            LBtn(rr, "btn_steel", L("1 CHỌI 1", "1 VS 1"), 22, 182, 60, () => JoinRoom("room.duel", null));
            // bản 27: thử thách tuần, sổ tay khám phá
            var rr2 = New("rr2", col); HList(rr2, 18, 0, TextAnchor.MiddleLeft); LE(rr2, 600, 56);
            LBtn(rr2, "btn_steel", L("THỬ THÁCH TUẦN", "WEEKLY CHALLENGE"), 20, 340, 56, ChallengeModal);
            LBtn(rr2, "btn_steel", L("SỔ TAY", "NOTEBOOK"), 20, 242, 56, LoreModal);
            lobNews = Txt(col, "", 21, Amber, TextAnchor.MiddleLeft, true, "news", false); LE(lobNews, 600, 30);
            hubRoleB.Clear();

            // ---- thanh 6 ô dưới cùng
            var dock = New("dock", s); At(dock, 1, 0, 6 * 150 + 5 * 18, 150, -40, 26, 1, 0); HList(dock, 18, 0, TextAnchor.MiddleCenter); // bản 19: neo góc phải dưới, không đè cột trái khi chữ to
            oQuestB = LTile(dock, "ic_nhiem_vu", L("Nhiệm vụ", "Quests"), QuestModal, out _);
            oDailyB = LTile(dock, "ic_qua_ngay", L("Quà ngày", "Daily gift"), () => { DailyModal(); lobDailyReady = false; PaintDaily17(); }, out _);
            lobDailyDot = Img(oDailyB.transform, Amber, Circle, "dot"); At(lobDailyDot.rectTransform, 1, 1, 22, 22, -6, -6, 0.5f, 0.5f); lobDailyDot.raycastTarget = false;
            LTile(dock, "ic_danh_hieu", L("Danh hiệu", "Titles"), TitleModal, out _);
            LTile(dock, "ic_hop_mu", L("Hộp mù", "Mystery box"), BoxModal17, out _);
            LTile(dock, "ic_xep_hang", L("Xếp hạng", "Ranks"), LeaderModal, out _);
            var fb = LTile(dock, "ic_ban_be", L("Bạn bè (0)", "Friends (0)"), () => { bool on = !lobFriends.gameObject.activeSelf; Show(lobFriends, on); if (on) Net.Req("friends", null, TakeFriends); }, out lobFriendT);
            var bd = Img(fb.transform, Cv.Hex(0xB91C1C), RoundS, "badge"); lobFriendBadge = bd.rectTransform; At(lobFriendBadge, 1, 1, 40, 36, 4, 8, 0.5f, 0.5f); bd.raycastTarget = false;
            var bo = bd.gameObject.AddComponent<Outline>(); bo.effectColor = new Color(0, 0, 0, 0.6f);
            lobFriendN = Txt(bd.transform, "0", 20, Bone, TextAnchor.MiddleCenter, true, "n", false); Fill(lobFriendN.rectTransform);
            PaintDaily17(); Show(lobFriendBadge, false);

            // bản 40: trên PC sảnh nhìn nhỏ so với màn to: phóng cột trái, hai thanh trên và thanh ô dưới (neo theo góc nên không đè nhau)
            if (!Platform.Mobile) { col.localScale = new Vector3(1.22f, 1.22f, 1); tl.localScale = tr.localScale = new Vector3(1.1f, 1.1f, 1); dock.localScale = new Vector3(1.05f, 1.05f, 1); }
            // thông báo ngắn (lỗi, đã đổi tên...) ngay trên thanh dưới
            oMsg = Txt(s, "", 24, Theme.Green, TextAnchor.MiddleCenter, true, "msg", false); At(oMsg.rectTransform, 1, 0, 1008, 36, -40, 190, 1, 0); Outline(oMsg, 2);
        }

        Text lobAge; RawImage lobAv; string lobAvKey;
        void RenderLobby17()
        {
            if (lobAge && lobAge.text != Net.AgeLabel) lobAge.text = Net.AgeLabel;
            var u = Net.user; if (u == null || !lobName) return;
            lobName.text = Json.S(u.GetValueOrDefault("display"));
            if (lobLv) lobLv.text = L("Cấp ", "Level ") + Progress.Level((long)Json.Num(u.GetValueOrDefault("coins"))) + L("  ·  Hồ sơ", "  ·  Profile");
            string avKey = Json.Num(u.GetValueOrDefault("id")) + ":" + Json.I(u.GetValueOrDefault("av")) + ":" + Prefs.fur + Prefs.hat + Prefs.scarf + Prefs.acc;
            if (avKey != lobAvKey) { lobAvKey = avKey; PaintAvatar(lobAv, u); }
            lobBan.text = DotsL(u.ContainsKey("bal") ? (long)Json.Num(u["bal"]) : Prefs.bal); // bản 24: thanh chuối hiện ví tiêu được (giống màn Nạp, cửa hàng)
            string tier = Json.S(u.GetValueOrDefault("tier"));
            bool hasRp = u.ContainsKey("rp");
            lobRank.text = hasRp ? TierName(tier) + "\n<size=15><color=#c9b98f>" + DotsL((long)Json.Num(u["rp"])) + L(" điểm", " pts") + "</color></size>" : ""; // bản 42: tên hạng + điểm hai dòng, không bị nút Nạp che
            Show(lobRankDot, hasRp); if (hasRp && ColorUtility.TryParseHtmlString(TierColor(tier), out var tc)) lobRankDot.color = tc;
            lobUpgT.text = Net.Guest ? L("Nâng cấp", "Upgrade") : L("Nạp", "Top up");
            string grp = Net.Group;
            string news = NewsLine() + PlayLine();
            if (Net.Guest) news += (news.Length > 0 ? "  ·  " : "") + L("Tài khoản khách: bấm Nâng cấp để giữ tiến trình", "Guest account: tap Upgrade to keep progress");
            else if (grp != null && grp != "adult") news += (news.Length > 0 ? "  ·  " : "") + L("Dưới 18 tuổi: không voice, chỉ chat nhanh trong phòng", "Under 18: no voice, quick chat only in rooms");
            lobNews.text = news; if (lobNewsBar) Show(lobNewsBar, news.Length > 0);
            PaintRole(); FriendBadge17(); PaintDaily17();
        }
        void PaintRole17()
        {
            if (!lobRoleT) return;
            int i = System.Array.FindIndex(RoleOpts, o => o.id == role); if (i < 0) i = 0;
            if (lob41) { lobRoleT.text = I18n.En ? RoleOpts[i].en : RoleOpts[i].vi; lobRoleT.color = role == "" ? RInk : RY; return; }
            lobRoleT.text = L("VAI: ", "ROLE: ") + (I18n.En ? RoleOpts[i].en : RoleOpts[i].vi).ToUpperInvariant() + "  ›";
            lobRoleT.color = role == "" ? Bone : Amber; var ht = lobRoleT.GetComponentInParent<HoverTint>(); if (ht) ht.normal = lobRoleT.color;
        }
        void FriendBadge17()
        {
            if (!lobFriendT) return;
            int ok = 0, inReq = 0; foreach (var f in friends) { var st = Json.S(f.GetValueOrDefault("state")); if (st == "ok") ok++; else if (st == "in") inReq++; }
            lobFriendT.text = L("Bạn bè (" + ok + ")", "Friends (" + ok + ")");
            int n = inReq + dmUnread.Count; Show(lobFriendBadge, n > 0); lobFriendN.text = n > 9 ? "9+" : n.ToString();
        }
        void PaintDaily17() { if (lobDailyDot) Show(lobDailyDot, lobDailyReady); }
        void CheckDaily17()
        {
            if (!Net.LoggedIn || Net.Guest) { lobDailyReady = false; PaintDaily17(); return; }
            Net.Req("daily.info", null, r => { lobDailyReady = !Json.B(r.GetValueOrDefault("claimed")); PaintDaily17(); }, null);
        }
        void LogoutAsk17()
        {
            if (!Net.Guest) { LeaveRoomNow(); Net.Logout(() => OpenAcct()); return; }
            // tài khoản khách: đăng xuất là mất tài khoản, hỏi lại một lần
            Modal(p =>
            {
                var h = HeadTxt(p, L("Đăng xuất tài khoản khách?", "Log out of the guest account?"), 30, Theme.Gold, TextAnchor.MiddleLeft); LE(h, -1, 46);
                Note(p, L("Tài khoản khách không có mật khẩu, đăng xuất là mất chuối và đồ đã có. Nâng cấp trước để giữ lại.", "Guest accounts have no password, so logging out loses your bananas and items. Upgrade first to keep them."), 20, null, 60);
                var r = Row(p, 62, 10);
                Btn(r, "Nâng cấp tài khoản", () => { CloseModal(); UpgradeModal(); }, "main", 20, 280, 58);
                Btn(r, "Vẫn đăng xuất", () => { CloseModal(); LeaveRoomNow(); Net.Logout(() => OpenAcct()); }, "red", 20, 240, 58);
            });
        }
        // Hộp mù: chưa có trong game. Chỉ báo trước, không có mua bán gì.
        void BoxModal17()
        {
            Modal(p =>
            {
                var h = HeadTxt(p, L("Hộp mù", "Mystery box"), 32, Theme.Gold, TextAnchor.MiddleLeft); LE(h, -1, 46);
                Note(p, L("Sắp có. Hộp mù chưa có trong game.", "Coming soon. Mystery boxes are not in the game yet."), 22, null, 40);
                Btn(p, "Đóng", CloseModal, "sec", 20, -1, 56);
            });
        }
    }
}
