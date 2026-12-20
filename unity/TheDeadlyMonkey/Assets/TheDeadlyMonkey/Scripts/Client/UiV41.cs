// Bản 41: màn Chơi online và bảng Hồ sơ người chơi làm lại theo bộ Online-Ho-So bạn gửi (bố cục tham chiếu 1680 × 750).
// Cùng kiểu với Phòng chờ (UiV40): nút thép / vàng / đỏ, chip tối viền nâu vàng, biểu tượng vàng, chữ hẹp BarlowCondensed.
// Giữ nguyên các trường lob* của bản 17 để RenderLobby17 (tên, cấp, chuối, hạng, tin, bạn bè, quà ngày) vẫn tô như cũ.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TDM.Core;
using static TDM.Client.UiKit;

namespace TDM.Client
{
    public partial class Ui
    {
        static bool lob41; RectTransform lobNewsBar;
        static readonly Color RRed = Cv.Hex(0xFF7A62), RTeal = Cv.Hex(0x67D9BE);

        static Text RLabel(Transform p, string s, int size, Color c, bool bold = true, TextAnchor a = TextAnchor.MiddleLeft)
        {
            var t = Txt(p, s, size, c, a, bold, "t", false); t.horizontalOverflow = HorizontalWrapMode.Overflow; return t;
        }
        // nút lớn có biểu tượng trái, chữ hẹp, mũi tên phải (Vào phòng công khai / Tạo phòng riêng)
        static Button RBig(Transform p, string label, string icon, string kind, Action onClick, float w, float h, int size)
        {
            var bg = RImg(p, kind, "big:" + label, true); LE(bg, w, h);
            var b = bg.gameObject.AddComponent<Button>(); b.targetGraphic = bg; bg.gameObject.AddComponent<PressPop>();
            var cb = ColorBlock.defaultColorBlock; cb.highlightedColor = new Color(1.1f, 1.06f, 1f); cb.pressedColor = new Color(0.75f, 0.72f, 0.66f); cb.colorMultiplier = 1.1f; cb.fadeDuration = 0.06f; b.colors = cb;
            Color tc = kind == "btn_gold" ? RDark : RInk;
            var row = Fill(New("in", bg.transform), 30, 0, 26, 0); var hl = HList(row, 22, 0, TextAnchor.MiddleLeft); hl.childForceExpandWidth = false;
            RIcon(row, icon, h * 0.42f, tc);
            var t = RHead(row, label, size, tc); LE(t, -1, h, 1);
            RIcon(row, "go", h * 0.32f, tc);
            if (onClick != null) b.onClick.AddListener(() => { OnClickSfx?.Invoke(); onClick(); });
            return b;
        }
        // ô dưới: biểu tượng vàng + chữ
        Button RTile(Transform p, string icon, string label, Action onClick, out Text lab)
        {
            var bg = RImg(p, "tile", "tile:" + label, true); LE(bg, 112, 122);
            var b = bg.gameObject.AddComponent<Button>(); b.targetGraphic = bg; bg.gameObject.AddComponent<PressPop>();
            var cb = ColorBlock.defaultColorBlock; cb.highlightedColor = new Color(1.2f, 1.15f, 1.05f); cb.pressedColor = new Color(0.75f, 0.72f, 0.66f); cb.colorMultiplier = 1.2f; cb.fadeDuration = 0.06f; b.colors = cb;
            var ic = Img(bg.transform, RY, RS("ic_" + icon), "ic"); ic.preserveAspect = true; At(ic.rectTransform, 0.5f, 1, 42, 42, 0, -22, 0.5f, 1); if (!ic.sprite) ic.color = Color.clear;
            lab = Txt(bg.transform, label, 17, RInk, TextAnchor.MiddleCenter, true, "t", false); At(lab.rectTransform, 0.5f, 0, 108, 40, 0, 14, 0.5f, 0);
            lab.resizeTextForBestFit = true; lab.resizeTextMinSize = 12; lab.resizeTextMaxSize = 17;
            if (onClick != null) b.onClick.AddListener(() => { OnClickSfx?.Invoke(); onClick(); });
            return b;
        }
        static RectTransform TL(RectTransform p, float x, float y, float w, float h) => At(New("tl", p), 0, 1, w, h, x, -y, 0, 1);
        static RectTransform TR(RectTransform p, float right, float y, float w, float h) => At(New("tr", p), 1, 1, w, h, -right, -y, 1, 1);

        void BuildLobby41(RectTransform s)
        {
            lob41 = true;
            // dải tối bên trái cho chữ dễ đọc, bên phải để lộ hành lang và nhân vật của màn menu
            var shade = Img(s, new Color(0, 0, 0, 0.82f), FadeR, "shade"); shade.raycastTarget = false; var sr = shade.rectTransform; sr.anchorMin = Vector2.zero; sr.anchorMax = new Vector2(0.6f, 1); sr.offsetMin = new Vector2(-400, -400); sr.offsetMax = new Vector2(0, 400);
            var bot = Img(s, new Color(0, 0, 0, 0.45f), FadeUp, "bot"); bot.raycastTarget = false; var br = bot.rectTransform; br.anchorMin = Vector2.zero; br.anchorMax = new Vector2(1, 0); br.pivot = new Vector2(0.5f, 0); br.sizeDelta = new Vector2(800, 330); br.anchoredPosition = new Vector2(0, -100);
            RectTransform st = s;
            if (!Platform.Mobile) { st = Fill(New("fit", s)); var sf = st.gameObject.AddComponent<ScaleFit>(); sf.need = new Vector2(1680, 750); sf.max = 1.4f; }

            // ---- trên trái: Menu, 18+
            var mb = RBtn(TL(st, 60, 30, 150, 58), L("Menu", "Menu"), "back", () => { LeaveRoomNow(); R.ToMenu(); }, "btn", 22, -1, 58);
            Fill((RectTransform)mb.transform);
            var ag = RImg(TL(st, 226, 36, 66, 46), "chip", "age"); Fill(ag.rectTransform);
            lobAge = RHead(ag.transform, Net.AgeLabel, 24, RInk, TextAnchor.MiddleCenter); Fill(lobAge.rectTransform);

            // ---- cột trái: tiêu đề, hai nút lớn, mã phòng, vai, 1 đấu 1, đăng xuất
            var brand = TL(st, 60, 130, 560, 30); var bh = HList(brand, 12, 0, TextAnchor.MiddleLeft); bh.childForceExpandWidth = false;
            var tb = RS("titlebar"); if (tb) { var ti = Img(brand, RY, tb, "bar"); ti.preserveAspect = true; LE(ti, 52, 20); }
            RLabel(brand, "THE DEADLY MONKEY", 19, RY);
            var title = RHead(TL(st, 56, 156, 700, 100), L("CHƠI ONLINE", "PLAY ONLINE"), 92, Cv.Hex(0xF5EFE1)); Fill(title.rectTransform);
            var tsh = title.gameObject.AddComponent<Shadow>(); tsh.effectColor = new Color(0, 0, 0, 0.7f); tsh.effectDistance = new Vector2(0, -4);
            Fill((RectTransform)RBig(TL(st, 60, 265, 550, 86), L("VÀO PHÒNG CÔNG KHAI", "JOIN PUBLIC ROOM"), "users", "btn_bigred", () => JoinRoom("room.quick", null), 550, 86, 34).transform);
            Fill((RectTransform)RBig(TL(st, 60, 366, 550, 76), L("TẠO PHÒNG RIÊNG", "CREATE PRIVATE ROOM"), "lock", "btn_gold", CreateModal, 550, 76, 32).transform);
            var cr = TL(st, 60, 461, 550, 63); var ch = HList(cr, 15, 0, TextAnchor.MiddleLeft); ch.childForceExpandHeight = true;
            oCode = Field(cr, L("Nhập mã phòng", "Enter room code"), -1, 63, false, 5); LE(oCode, -1, 63, 1); oCode.characterValidation = InputField.CharacterValidation.Alphanumeric;
            { var fim = oCode.GetComponent<Image>(); var ins = RS("input"); if (fim && ins) { fim.sprite = ins; fim.type = Image.Type.Sliced; fim.color = Color.white; }
              oCode.textComponent.fontSize = 24; ((Text)oCode.placeholder).fontSize = 24; ((Text)oCode.placeholder).fontStyle = FontStyle.Normal;
              oCode.textComponent.rectTransform.offsetMin = new Vector2(58, 4); ((Text)oCode.placeholder).rectTransform.offsetMin = new Vector2(58, 4);
              var hi = Img(oCode.transform, RSoft, RS("ic_code"), "hash"); hi.preserveAspect = true; At(hi.rectTransform, 0, 0.5f, 26, 26, 20, 0, 0, 0.5f); }
            RBtn(cr, L("Vào", "Join"), "go", () => { var c = oCode.text.Trim(); if (c.Length > 0) JoinRoom("room.join", c); else Msg(oMsg, L("Nhập mã phòng trước đã.", "Enter a room code first."), true); }, "btn", 24, 157, 63);
            var rr = TL(st, 60, 545, 550, 60); var rh = HList(rr, 15, 0, TextAnchor.MiddleLeft); rh.childForceExpandHeight = true;
            {
                var rb = RImg(rr, "btn", "role", true); LE(rb, 345, 60); var b = rb.gameObject.AddComponent<Button>(); b.targetGraphic = rb; rb.gameObject.AddComponent<PressPop>();
                b.onClick.AddListener(() => { OnClickSfx?.Invoke(); int i = Array.FindIndex(RoleOpts, o => o.id == role); SetRole(RoleOpts[(i + 1) % RoleOpts.Length].id); });
                var row = Fill(New("in", rb.transform), 22, 0, 18, 0); var hl = HList(row, 14, 0, TextAnchor.MiddleLeft); hl.childForceExpandWidth = false;
                RIcon(row, "claw", 28, RY); RLabel(row, L("Vai trò", "Role"), 20, RSoft, false);
                lobRoleT = RLabel(row, "", 23, RY); LE(lobRoleT, -1, 56, 1);
                RIcon(row, "refresh", 26, RSoft);
            }
            RBtn(rr, L("1 đấu 1", "1 vs 1"), "duel", () => JoinRoom("room.duel", null), "btn", 22, -1, 60);
            {
                var lo = TL(st, 60, 650, 260, 44); var lb = Img(lo, new Color(0, 0, 0, 0.001f), null, "logout", true); Fill(lb.rectTransform);
                var b = lb.gameObject.AddComponent<Button>(); b.transition = Selectable.Transition.None; b.onClick.AddListener(() => { OnClickSfx?.Invoke(); LogoutAsk17(); });
                var hl = HList(lo, 14, 0, TextAnchor.MiddleLeft); hl.childForceExpandWidth = false; RIcon(lo, "leave", 28, RSoft); RLabel(lo, L("Đăng xuất", "Log out"), 22, RSoft);
            }

            // ---- trên phải: hồ sơ (ảnh, tên, cấp), ví chuối + hạng + Nạp
            {
                var pc = RImg(TR(st, 515, 27, 287, 70), "chip", "profile", true); Fill(pc.rectTransform);
                var b = pc.gameObject.AddComponent<Button>(); b.targetGraphic = pc; b.onClick.AddListener(() => { OnClickSfx?.Invoke(); ProfileModal(); });
                var hl = HList(pc, 12, 0, TextAnchor.MiddleLeft); hl.padding = new RectOffset(10, 14, 6, 6); hl.childForceExpandWidth = false;
                lobAv = AvatarCircle(pc.transform, 56, 3);
                var col = New("col", pc.transform); VList(col, 0, 0, TextAnchor.MiddleLeft); LE(col, -1, 58, 1);
                lobName = RLabel(col, "", 23, RInk); LE(lobName, -1, 32);
                lobLv = RLabel(col, "", 17, RY); LE(lobLv, -1, 24);
                RIcon(pc.transform, "go", 22, RSoft);
            }
            {
                var wc = RImg(TR(st, 74, 27, 423, 70), "chip", "wallet", false); Fill(wc.rectTransform);
                var hl = HList(wc, 10, 0, TextAnchor.MiddleLeft); hl.padding = new RectOffset(16, 8, 6, 6); hl.childForceExpandWidth = false;
                var col = New("col", wc.transform); VList(col, 0, 0, TextAnchor.MiddleLeft); LE(col, 132, 58);
                lobBan = RHead(col, "0", 30, RY); LE(lobBan, -1, 34); lobBan.resizeTextForBestFit = true; lobBan.resizeTextMinSize = 20; lobBan.resizeTextMaxSize = 30; lobBan.horizontalOverflow = HorizontalWrapMode.Wrap;
                RLabel(col, L("CHUỐI", "BANANAS"), 14, RSoft);
                var dv = Img(wc.transform, RLine, null, "div"); LE(dv, 1, 40);
                lobRankDot = Img(wc.transform, RY, RS("ic_rank"), "rk"); lobRankDot.preserveAspect = true; LE(lobRankDot, 28, 28);
                lobRank = RLabel(wc.transform, "", 19, RInk); LE(lobRank, -1, 50, 1); lobRank.supportRichText = true; lobRank.horizontalOverflow = HorizontalWrapMode.Wrap; lobRank.verticalOverflow = VerticalWrapMode.Overflow; lobRank.lineSpacing = 0.9f;
                lobUpg = RBtn(wc.transform, L("Nạp", "Top up"), null, () => { if (Net.Guest) UpgradeModal(); else { from = "onl"; Show("topup"); } }, "btn_gold", 20, 84, 50);
                lobUpgT = Label(lobUpg);
            }

            // ---- tin / sự kiện ngay trên thanh ô dưới
            {
                lobNewsBar = TR(st, 74, 500, 443, 56); var nb = RImg(lobNewsBar, "chip", "news", true); Fill(nb.rectTransform);
                var b = nb.gameObject.AddComponent<Button>(); b.targetGraphic = nb; b.onClick.AddListener(() => { OnClickSfx?.Invoke(); ChallengeModal(); });
                var hl = HList(nb, 14, 0, TextAnchor.MiddleLeft); hl.padding = new RectOffset(20, 16, 4, 4); hl.childForceExpandWidth = false;
                RIcon(nb.transform, "event", 26, RY); RHead(nb.transform, L("SỰ KIỆN", "EVENT"), 22, RY);
                lobNews = Txt(nb.transform, "", 18, RInk, TextAnchor.MiddleLeft, true, "news", false); LE(lobNews, -1, 48, 1);
                lobNews.horizontalOverflow = HorizontalWrapMode.Wrap; lobNews.verticalOverflow = VerticalWrapMode.Truncate; lobNews.resizeTextForBestFit = true; lobNews.resizeTextMinSize = 13; lobNews.resizeTextMaxSize = 18;
                RIcon(nb.transform, "go", 20, RSoft);
            }
            // ---- 8 ô dưới cùng
            var dock = At(New("dock", st), 1, 0, 8 * 112 + 7 * 8, 122, -74, 50, 1, 0); HList(dock, 8, 0, TextAnchor.MiddleRight);
            RTile(dock, "calendar", L("Thử thách tuần", "Weekly challenge"), ChallengeModal, out _);
            RTile(dock, "book", L("Sổ tay", "Notebook"), LoreModal, out _);
            oQuestB = RTile(dock, "task", L("Nhiệm vụ", "Quests"), QuestModal, out _);
            oDailyB = RTile(dock, "gift", L("Quà ngày", "Daily gift"), () => { DailyModal(); lobDailyReady = false; PaintDaily17(); }, out _);
            lobDailyDot = Img(oDailyB.transform, RY, Circle, "dot"); At(lobDailyDot.rectTransform, 1, 1, 18, 18, -8, -8, 0.5f, 0.5f); lobDailyDot.raycastTarget = false;
            RTile(dock, "medal", L("Danh hiệu", "Titles"), TitleModal, out _);
            RTile(dock, "box", L("Hộp mù", "Mystery box"), BoxModal17, out _);
            RTile(dock, "cup", L("Xếp hạng", "Rankings"), LeaderModal, out _);
            var fb = RTile(dock, "users", L("Bạn bè (0)", "Friends (0)"), () => { bool on = !lobFriends.gameObject.activeSelf; Show(lobFriends, on); if (on) Net.Req("friends", null, TakeFriends); }, out lobFriendT);
            var bd = Img(fb.transform, Cv.Hex(0xB91C1C), RoundS, "badge"); lobFriendBadge = bd.rectTransform; At(lobFriendBadge, 1, 1, 34, 30, -2, -2, 0.5f, 0.5f); bd.raycastTarget = false;
            lobFriendN = Txt(bd.transform, "0", 18, RInk, TextAnchor.MiddleCenter, true, "n", false); Fill(lobFriendN.rectTransform);
            PaintDaily17(); Show(lobFriendBadge, false);
            hubRoleB.Clear();
            // thông báo ngắn (lỗi, đã đổi tên...) ngay trên thanh dưới
            oMsg = Txt(st, "", 21, Theme.Green, TextAnchor.MiddleRight, true, "msg", false); At(oMsg.rectTransform, 1, 0, 900, 34, -74, 260, 1, 0); Outline(oMsg, 2);
        }

        // ---------------- Hồ sơ người chơi
        void ProfileModal() { if (Net.LoggedIn) ProfileModalFor(Net.user); }
        // ảnh kiểm tra (-tdmshots): sảnh và hồ sơ với tài khoản giả
        static JObj FakeUser() => new JObj { ["id"] = 1.0, ["display"] = "Admin", ["username"] = "admin", ["coins"] = 10980157.0, ["bal"] = 10980157.0, ["tier"] = "dong", ["rp"] = 970.0, ["games"] = 4.0, ["wins"] = 0.0, ["resc"] = 0.0, ["esc"] = 0.0, ["mg"] = 4.0, ["catch"] = 3.0 };
        public void ShotLobby() { var keep = Net.user; Net.user = FakeUser(); Show("onl"); RenderLobby17(); Net.user = keep; }
        public void ShotProfile() { ProfileModalFor(FakeUser()); }
        void ProfileModalFor(JObj u)
        {
            if (u == null) return;
            RModal(L("HỒ SƠ NGƯỜI CHƠI", "PLAYER PROFILE"), null, p =>
            {
                var body = New("body", p); LE(body, -1, 560); var bh = HList(body, 24, 0, TextAnchor.UpperLeft); bh.childForceExpandHeight = true;
                // ---- trái: ảnh, tên, cấp, hạng, danh hiệu
                var card = RImg(body, "panel", "card", true); LE(card, 370, 560); var cv = VList(card, 10, 0, TextAnchor.UpperCenter); cv.padding = new RectOffset(26, 26, 22, 22);
                var avBox = New("avb", card.transform); LE(avBox, -1, 148);
                var big = AvatarCircle(avBox, 140, 4); var br = (RectTransform)big.transform.parent.parent; At(br, 0.5f, 0.5f, 140, 140); PaintAvatar(big, u);
                var cam = Img(avBox, RY, Circle, "cam", true); At(cam.rectTransform, 0.5f, 0.5f, 48, 48, 52, -46); var cb = cam.gameObject.AddComponent<Button>(); cb.targetGraphic = cam; cb.onClick.AddListener(() => { OnClickSfx?.Invoke(); AvatarPicker(); });
                var ci = Img(cam.transform, RDark, RS("ic_camera"), "i"); ci.preserveAspect = true; Fill(ci.rectTransform, 11, 11, 11, 11);
                var nr = New("nr", card.transform); LE(nr, -1, 50); var nh = HList(nr, 10, 0, TextAnchor.MiddleCenter); nh.childForceExpandWidth = false;
                var nm = RLabel(nr, Esc(Json.S(u.GetValueOrDefault("display"))), 34, RInk);
                var pen = RBtn(nr, null, "pen", RenameModal, "btn", 18, 40, 40); pen.GetComponent<Image>().color = new Color(1, 1, 1, 0); foreach (var im in pen.GetComponentsInChildren<Image>()) if (im.name.StartsWith("ic:")) im.color = RY;
                var un = Txt(card.transform, "@" + Json.S(u.GetValueOrDefault("username")) + (Net.Guest ? L(" · tài khoản khách", " · guest account") : ""), 18, RSoft, TextAnchor.MiddleCenter, false, "un", false); LE(un, -1, 26);
                var g0 = New("g", card.transform); LE(g0, -1, 14);
                long coins = (long)Json.Num(u.GetValueOrDefault("coins")); int lv = Progress.Level(coins); float fr = Progress.Frac(coins); bool max = lv >= Progress.MaxLevel;
                var lr = New("lv", card.transform); LE(lr, -1, 32); var lh = HList(lr, 8, 0, TextAnchor.MiddleLeft); lh.childForceExpandWidth = false;
                var lt = RLabel(lr, L("Cấp ", "Level ") + lv, 24, RY); LE(lt, -1, 32, 1);
                RLabel(lr, max ? L("TỐI ĐA", "MAX") : Mathf.RoundToInt(fr * 100) + "%", 16, RSoft);
                var bar = Img(card.transform, new Color(0, 0, 0, 0.5f), RoundS, "xp"); LE(bar, -1, 10);
                var fill = Img(bar.transform, RY, RoundS, "f"); fill.rectTransform.anchorMin = Vector2.zero; fill.rectTransform.anchorMax = new Vector2(max ? 1 : Mathf.Clamp01(fr), 1); fill.rectTransform.offsetMin = fill.rectTransform.offsetMax = Vector2.zero;
                var g1 = New("g", card.transform); LE(g1, -1, 12);
                string tier = Json.S(u.GetValueOrDefault("tier"));
                var rkr = New("rk", card.transform); LE(rkr, -1, 40); var rh = HList(rkr, 12, 0, TextAnchor.MiddleLeft); rh.childForceExpandWidth = false;
                var rki = RIcon(rkr, "rank", 28, RY); if (ColorUtility.TryParseHtmlString(TierColor(tier), out var tc)) rki.color = tc;
                var rkn = RLabel(rkr, TierName(tier), 22, RInk); LE(rkn, -1, 40, 1);
                RLabel(rkr, (long)Json.Num(u.GetValueOrDefault("rp")) + L(" điểm", " pts"), 19, RSoft, false);
                var sp = New("sp", card.transform); LE(sp, -1, -1, -1, 1);
                string ttl = Meta.TitleName(Json.S(u.GetValueOrDefault("title")), I18n.En);
                RBtn(card.transform, ttl != null ? "« " + ttl + " »" : L("Chọn danh hiệu", "Choose a title"), "medal", () => { CloseModal(); TitleModal(); }, "btn", 20, -1, 56);

                // ---- phải: thống kê, đồ đang mặc, tài khoản
                var right = New("right", body); LE(right, -1, 560, 1); VList(right, 12, 0);
                SubHead(right, L("THỐNG KÊ TRẬN ĐẤU", "MATCH STATS"));
                int g = Json.I(u.GetValueOrDefault("games")), w = Json.I(u.GetValueOrDefault("wins"));
                (string ic, Color c, string v, string vi, string en)[] stt = {
                    ("play", RInk, g.ToString(), "Ván đã chơi", "Matches"), ("cup", RY, (g > 0 ? Mathf.RoundToInt(100f * w / g) : 0) + "%", "Tỉ lệ thắng", "Win rate"),
                    ("heart", RTeal, Json.I(u.GetValueOrDefault("resc")).ToString(), "Cứu bạn", "Rescues"), ("door", RTeal, Json.I(u.GetValueOrDefault("esc")).ToString(), "Thoát ra", "Escapes"),
                    ("claw", RRed, Json.I(u.GetValueOrDefault("mg")).ToString(), "Ván làm quái", "As monster"), ("duel", RRed, Json.I(u.GetValueOrDefault("catch")).ToString(), "Khỉ đã bắt", "Cubs caught") };
                for (int r = 0; r < 2; r++)
                {
                    var row = New("row", right); LE(row, -1, 92); HList(row, 14, 0, TextAnchor.MiddleLeft, true).childForceExpandHeight = true;
                    for (int i = r * 3; i < r * 3 + 3; i++)
                    {
                        var cell = RImg(row, "btn", "st", false); LE(cell, -1, 92, 1); var chl = HList(cell, 10, 0, TextAnchor.MiddleLeft); chl.padding = new RectOffset(12, 8, 8, 8); chl.childForceExpandWidth = false; // bản 42: hẹp hơn để chữ tiếng Anh không bị cắt
                        var icb = Img(cell.transform, new Color(0, 0, 0, 0.42f), Circle, "icb"); LE(icb, 48, 48);
                        var ic = Img(icb.transform, stt[i].c, RS("ic_" + stt[i].ic), "i"); ic.preserveAspect = true; Fill(ic.rectTransform, 13, 13, 13, 13);
                        var col = New("col", cell.transform); VList(col, 0, 0, TextAnchor.MiddleLeft); LE(col, -1, 70, 1);
                        var n = RHead(col, stt[i].v, 36, stt[i].c); LE(n, -1, 40);
                        var lb = Txt(col, L(stt[i].vi, stt[i].en), 17, RSoft, TextAnchor.MiddleLeft, false, "l", false); LE(lb, -1, 24); lb.resizeTextForBestFit = true; lb.resizeTextMinSize = 13; lb.resizeTextMaxSize = 17;
                    }
                }
                var g2 = New("g", right); LE(g2, -1, 4);
                SubHead(right, L("TRANG BỊ ĐANG DÙNG", "EQUIPPED"));
                var eq = New("eq", right); LE(eq, -1, 112); HList(eq, 16, 0, TextAnchor.MiddleLeft, true).childForceExpandHeight = true;
                void Wear(Texture2D t, string head, Color hc, string line, string line2)
                {
                    var box = RImg(eq, "btn", "eq", false); LE(box, -1, 112, 1); var hl = HList(box, 16, 0, TextAnchor.MiddleLeft); hl.padding = new RectOffset(18, 12, 10, 10); hl.childForceExpandWidth = false;
                    var pic = AvatarCircle(box.transform, 84, 2); pic.texture = t; pic.color = t ? Color.white : new Color(1, 1, 1, 0);
                    var col = New("col", box.transform); VList(col, 0, 0, TextAnchor.MiddleLeft); LE(col, -1, 92, 1);
                    var h1 = RHead(col, head, 24, hc); LE(h1, -1, 30);
                    var h2 = Txt(col, line, 20, RInk, TextAnchor.MiddleLeft, true, "l", false); LE(h2, -1, 28); h2.horizontalOverflow = HorizontalWrapMode.Wrap; h2.verticalOverflow = VerticalWrapMode.Truncate;
                    var h3 = Txt(col, line2, 17, RSoft, TextAnchor.MiddleLeft, false, "l2", false); LE(h3, -1, 26); h3.verticalOverflow = VerticalWrapMode.Truncate;
                }
                var fi = Catalog.Find(Catalog.Fur, Prefs.fur); var sk = Catalog.Find(Catalog.Skin, Prefs.skin); var wp = Catalog.Find(Catalog.Weap, Catalog.WMain(Prefs.weap));
                string Nm(Item it) => it == null ? "" : I18n.En ? it.nameEn ?? it.name : it.name;
                var acc = new List<string>(); if (Prefs.hat) acc.Add(L("mũ", "hat")); if (Prefs.scarf) acc.Add(L("khăn", "scarf"));
                if (Prefs.acc != "none") foreach (var a in AccSlots.List(Prefs.acc)) { var ai = Catalog.Find(Catalog.Acc, a); if (ai != null) acc.Add(Nm(ai)); }
                Wear(Avatars.Shot(false, Prefs.fur, Prefs.hat, Prefs.scarf, null, 128, Prefs.acc), L("KHỈ CON", "MONKEY CUB"), RY, Nm(fi), acc.Count > 0 ? string.Join(" · ", acc) : L("Không phụ kiện", "No accessories"));
                Wear(Avatars.Shot(true, Prefs.skin, false, false, Prefs.weap, 128), L("QUÁI", "MONSTER"), RRed, Nm(sk), Nm(wp));
                var sp2 = New("sp", right); LE(sp2, -1, -1, -1, 1);
                {
                    var ab = RImg(right, "btn", "acct", true); LE(ab, -1, 68); var b = ab.gameObject.AddComponent<Button>(); b.targetGraphic = ab; ab.gameObject.AddComponent<PressPop>();
                    b.onClick.AddListener(() => { OnClickSfx?.Invoke(); AccountModal41(); });
                    var hl = HList(ab, 18, 0, TextAnchor.MiddleLeft); hl.padding = new RectOffset(24, 20, 6, 6); hl.childForceExpandWidth = false;
                    RIcon(ab.transform, "lock", 30, RY); RHead(ab.transform, L("TÀI KHOẢN", "ACCOUNT"), 27, RInk);
                    var at = Txt(ab.transform, Net.Guest ? L("Nâng cấp để giữ chuối và đồ, mã quà, mời bạn", "Upgrade to keep bananas and items, gift codes, invites") : L("Mật khẩu, email, mã quà và quyền truy cập", "Password, email, gift codes and access"), 19, RSoft, TextAnchor.MiddleLeft, false, "t", false); LE(at, -1, 56, 1);
                    RIcon(ab.transform, "go", 24, RSoft);
                }
            }, 1400, true);
        }
        static void SubHead(Transform p, string s)
        {
            var r = New("sub", p); LE(r, -1, 40); var hl = HList(r, 12, 0, TextAnchor.MiddleLeft); hl.childForceExpandWidth = false;
            var bar = Img(r, RY, null, "bar"); LE(bar, 6, 30); var t = RHead(r, s, 28, RInk); LE(t, -1, 40, 1);
        }
        // tài khoản: mật khẩu, email, mã quà, mời bạn, đăng xuất, xoá tài khoản
        void AccountModal41()
        {
            RModal(L("TÀI KHOẢN", "ACCOUNT"), "lock", p =>
            {
                if (Net.Guest) Row2(p, (L("Nâng cấp tài khoản", "Upgrade account"), "check", () => { CloseModal(); UpgradeModal(); }, "btn_gold"), null);
                else Row2(p, (L("Đổi mật khẩu", "Change password"), "key", () => PasswordModal(), "btn"), (L("Email", "Email"), "chat", () => { CloseModal(); EmailModal(); }, "btn"));
                Row2(p, (L("Nhập mã quà tặng", "Redeem a gift code"), "gift", () => { CloseModal(); CodeModal(); }, "btn"), (L("Mời bạn chơi", "Invite friends"), "add", () => { CloseModal(); RefModal(); }, "btn"));
                Row2(p, (L("Đăng xuất", "Log out"), "leave", () => { CloseModal(); LogoutAsk17(); }, "btn_red"), (L("Xoá tài khoản", "Delete account"), "cross", () => { CloseModal(); DeleteModal(); }, "btn_red"));
                var br = Row(p, 62, 12); var sp = New("sp", br); LE(sp, -1, -1, 1);
                RBtn(br, L("Quay lại hồ sơ", "Back to profile"), "back", () => { CloseModal(); ProfileModal(); }, "btn", 20, 260, 58);
            }, 820);
        }
        static void Row2(RectTransform p, (string l, string ic, Action a, string k)? x, (string l, string ic, Action a, string k)? y)
        {
            var r = New("row", p); LE(r, -1, 58); HList(r, 12, 0, TextAnchor.MiddleLeft, true).childForceExpandHeight = true;
            if (x != null) RBtn(r, x.Value.l, x.Value.ic, x.Value.a, x.Value.k, 20, -1, 58);
            if (y != null) RBtn(r, y.Value.l, y.Value.ic, y.Value.a, y.Value.k, 20, -1, 58);
        }
    }
}
