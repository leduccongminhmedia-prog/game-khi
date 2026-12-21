// Bản 42: màn Nhận vai (Nhan-Vai: khỉ, Quai-Khi: quái) và bảng Người chơi trong ván (Nguoi-Choi) theo 3 bộ bạn gửi.
// Ảnh không chữ cắt từ SVG bằng Tools/giao_dien_moi/tao_nhan_vai.js vào ui/r42 (2x); chữ do game vẽ theo chế độ, vai, phím và ngôn ngữ.
// Màn Nhận vai: khung tham chiếu 1600 × 800 như bản vẽ, dải tiêu đề + khung 3 bước hiện lần lượt (mờ dần lên, trồi 18 điểm).
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TDM.Core;
using static TDM.Client.UiKit;
using Char = TDM.Core.Char;

namespace TDM.Client
{
    public partial class Ui
    {
        static Font fInter, fInterR;
        public static Font FInter => fInter ? fInter : (fInter = Resources.Load<Font>("fonts/Inter-Bold") ?? FB);
        public static Font FInterR => fInterR ? fInterR : (fInterR = Resources.Load<Font>("fonts/Inter-Regular") ?? F);
        static readonly Color VCream = Cv.Hex(0xfff1d9), VGold = Cv.Hex(0xffcc55), VRed = Cv.Hex(0xff6250), VSoft = Cv.Hex(0xd1c3ab), VSalmon = Cv.Hex(0xff8071),
            VTeal = Cv.Hex(0x7de3b2), VBlue = Cv.Hex(0x93d6ff), VPeach = Cv.Hex(0xff997a), VLine = Cv.Hex(0x79674a), VRow = Cv.Hex(0x312d24), VInf = Cv.Hex(0x8fd05a);
        static Sprite V(string n) => UiArt.Get("r42/" + n + ".png");
        static RectTransform VAt(RectTransform r, float x, float y, float w, float h) => At(r, 0, 1, w, h, x, -y, 0, 1);
        static Text VTxt(Transform p, Font f, int size, Color c, TextAnchor a = TextAnchor.MiddleLeft, int min = 0)
        {
            var t = Txt(p, "", size, c, a, false, "t", false); t.font = f; t.fontStyle = FontStyle.Normal; t.raycastTarget = false;
            if (min > 0) { t.resizeTextForBestFit = true; t.resizeTextMinSize = min; t.resizeTextMaxSize = t.fontSize; t.horizontalOverflow = HorizontalWrapMode.Wrap; t.verticalOverflow = VerticalWrapMode.Truncate; }
            else t.horizontalOverflow = HorizontalWrapMode.Overflow;
            return t;
        }
        static Image VImg(Transform p, Sprite s, Color c, string name = "img")
        {
            var im = Img(p, s ? c : Color.clear, s, name); im.raycastTarget = false;
            if (s && s.border != Vector4.zero) { im.type = Image.Type.Sliced; im.pixelsPerUnitMultiplier = 2; } else im.preserveAspect = true;
            return im;
        }
        // biểu tượng bước: "r42:tram" lấy ảnh cắt từ bộ Nhận vai; "room:box" lấy biểu tượng bộ Phòng chờ
        static Sprite VIc(string k) => k.StartsWith("room:") ? RS("ic_" + k.Substring(5)) : k.StartsWith("off:") ? UiArt.Get("offline/ic_" + k.Substring(4) + ".png") : V("ic_" + k.Substring(4));

        static Texture2D vShadeTex;
        static Sprite VShade()
        {
            if (!vShadeTex)
            {
                int n = 64; vShadeTex = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
                var px = new Color[n * n];
                for (int y = 0; y < n; y++) for (int x = 0; x < n; x++)
                    {
                        float dx = (x + 0.5f) / n * 2 - 1, dy = (y + 0.5f) / n * 2 - 1, d = Mathf.Clamp01(Mathf.Sqrt(dx * dx + dy * dy) / 1.2f);
                        px[y * n + x] = new Color(1, 1, 1, Mathf.Lerp(0.42f, 0.88f, d * d * (3 - 2 * d))); // giữa sáng hơn bản vẽ một chút để còn thấy nhân vật
                    }
                vShadeTex.SetPixels(px); vShadeTex.Apply();
            }
            return Sprite.Create(vShadeTex, new Rect(0, 0, 64, 64), new Vector2(0.5f, 0.5f));
        }

        // ================= màn Nhận vai
        class VStep { public RectTransform r; public CanvasGroup g; public Image ic; public Text n, t, s; }
        Image vShade, vBand, vFrame, vFade; Text vMode, vTitle, vHint; CanvasGroup vRoleG, vMisG, vHintG; RectTransform vRoleR, vMisR, vHintR;
        readonly VStep[] vSteps = new VStep[3]; float rvT;
        static CanvasGroup VGroup(RectTransform stage, string name, out RectTransform r)
        {
            r = New(name, stage); Fill(r); var g = r.gameObject.AddComponent<CanvasGroup>(); g.blocksRaycasts = false; g.interactable = false; return g;
        }
        void BuildReveal()
        {
            var s = Scr("reveal", false, 1600, 800);
            var outer = scr["reveal"];
            vShade = Img(outer, new Color(0.05f, 0.04f, 0.02f, 1), VShade(), "shade"); vShade.raycastTarget = false; vShade.transform.SetAsFirstSibling();
            vShade.gameObject.AddComponent<FullBleed>().aspect = 0;
            RectTransform st = s;
            if (!Platform.Mobile) { st = Fill(New("fit", s)); var sf = st.gameObject.AddComponent<ScaleFit>(); sf.need = new Vector2(1600, 800); sf.max = 1.4f; }
            var stage = At(New("stage", st), 0.5f, 0.5f, 1600, 800);
            // dải tiêu đề: chế độ (chữ vàng giữa hai vạch ///), BẠN LÀ KHỈ / BẠN LÀ QUÁI KHỈ (bóng đổ tối 6 điểm)
            vRoleG = VGroup(stage, "role", out vRoleR);
            vBand = VImg(vRoleR, V("band_cub"), Color.white, "band");
            vMode = VTxt(vRoleR, FHead, 36, VGold, TextAnchor.MiddleCenter); VAt(vMode.rectTransform, 600, 126, 400, 46);
            vTitle = VTxt(vRoleR, FHead, 136, VCream, TextAnchor.MiddleCenter, 60); VAt(vTitle.rectTransform, 80, 196, 1440, 160); vTitle.supportRichText = true;
            var sh = vTitle.gameObject.AddComponent<Shadow>(); sh.effectColor = Cv.Hex(0x120d07); sh.effectDistance = new Vector2(0, -6);
            // khung 3 bước (khung có sẵn vạch ngăn, mũi tên)
            vMisG = VGroup(stage, "mis", out vMisR);
            vFrame = VImg(vMisR, V("frame_cub"), Color.white, "frame");
            for (int i = 0; i < 3; i++)
            {
                var v = vSteps[i] = new VStep(); v.g = VGroup(stage, "step" + i, out v.r);
                v.ic = VImg(v.r, null, VGold, "ic");
                v.n = VTxt(v.r, FInter, 17, VGold); v.t = VTxt(v.r, FHead, 34, VCream, TextAnchor.MiddleLeft, 22); v.s = VTxt(v.r, FInter, 21, VSoft, TextAnchor.MiddleLeft, 15);
            }
            // dòng gợi ý dưới khung (nền tối mờ hai đầu)
            vHintG = VGroup(stage, "hint", out vHintR);
            vFade = VImg(vHintR, V("fade"), Color.white, "fade"); vFade.preserveAspect = false; VAt(vFade.rectTransform, 380, 667, 840, 55);
            vHint = VTxt(vHintR, FInter, 22, VCream, TextAnchor.MiddleCenter, 15); VAt(vHint.rectTransform, 390, 667, 820, 55);
        }

        struct VStepDef { public string ic, n, t, s; public Color icC, nC; }
        static VStepDef SD(string ic, string n, string t, string s, Color? icC = null, Color? nC = null) => new VStepDef { ic = ic, n = n, t = t, s = s, icC = icC ?? VGold, nC = nC ?? VGold };

        static VStepDef[] CubSteps(string m, bool touch, out string hint)
        {
            string useK = touch ? L("Giữ nút Sửa", "Hold Use") : L("Giữ phím E", "Hold E");
            string jumpK = touch ? L("Bấm nút Nhảy", "Tap Jump") : L("Phím Cách", "Space bar");
            switch (m)
            {
                case "song":
                    hint = L("Bị bắt lần đầu thì vào lồng, bạn tới mở được. Bị bắt lần hai hoặc ngồi quá lâu là hoá quái.", "First catch: you are caged and friends can free you. Second catch, or too long inside: you turn.");
                    return new[] { SD("r42:tram", "01", L("Nhặt quà", "Grab gifts"), L("Chạm vào là nhặt", "Touch to pick up")),
                                   SD("room:up", "02", L("Mang về cây thông", "Bring to the tree"), L("Đủ quà là cửa mở", "Enough gifts open the exit")),
                                   SD("r42:gate", "03", L("Cứu bạn, chạy ra", "Free friends, run"), touch ? L("Cạnh lồng: giữ nút Dùng", "By the cage: hold Use") : L("Cạnh lồng: giữ phím E", "By the cage: hold E")) };
                case "duel":
                    hint = L("Không có lối thoát: chỉ cần còn sống khi hết giờ.", "There is no way out: just be alive when the clock runs out.");
                    return new[] { SD("room:box", "01", L("Trốn thật kỹ", "Stay hidden"), L("Chui tủ khi bị đuổi", "Hide in a locker")),
                                   SD("room:up", "02", L("Chạy và leo", "Run and climb"), L("Cắt đuôi Quái Khỉ", "Shake off the monster")),
                                   SD("room:clock", "03", L("Sống tới cuối", "Survive"), L("Hết giờ là thắng", "Last until time is up")) };
                case "vuot":
                    hint = L("Hai quái dưới hồ không nhìn thấy, chỉ nghe tiếng nước. Ném sỏi xuống nước để kéo chúng đi chỗ khác.", "The two lake monsters cannot see, they only hear the water. Throw stones into the water to pull them away.");
                    return new[] { SD("room:up", "01", L("Nhảy qua đá", "Hop the stones"), jumpK),
                                   SD("off:water", "02", L("Ném sỏi dụ quái", "Throw stones to lure"), touch ? L("Nút Ném sỏi, có 5 viên", "Throw stone button, 5 stones") : L("Chuột phải, có 5 viên", "Right-click, 5 stones")),
                                   SD("r42:gate", "03", L("Về đích", "Reach the finish"), L("Bờ cuối hồ", "The far shore")) };
                default:
                    hint = L("Bạn bị nhốt trong lồng giữa sảnh: tới cửa lồng giữ nút Dùng để cứu. Bị bắt lần hai là hoá quái.", "Friends get caged in the hall: hold Use at the cage door to free them. Caught twice, you turn.");
                    return new[] { SD("r42:tram", "01", L("Sửa trạm điện", "Fix power stations"), useK),
                                   SD("room:box", "02", L("Cứu bạn trong lồng", "Free caged friends"), touch ? L("Giữ nút Dùng 3 giây", "Hold Use for 3 seconds") : L("Giữ phím E 3 giây", "Hold E for 3 seconds")),
                                   SD("r42:gate", "03", L("Chạy ra cổng", "Run for a gate"), L("Đủ điện là cổng mở", "Power opens both gates")) };
            }
        }
        static VStepDef[] MonSteps(Char p, string m, bool touch)
        {
            string goal = L("MỤC TIÊU", "GOAL"), guard = L("CANH GIỮ", "GUARD"), skill = L("KỸ NĂNG", "SKILL");
            VStepDef a, b;
            switch (m)
            {
                case "thoat":
                    a = SD("r42:hunt", goal, L("Bắt hết khỉ", "Catch every monkey"), L("Trước khi chúng thoát", "Before they escape"), VRed, VPeach);
                    b = SD("r42:guard", guard, L("Trạm điện", "Power stations"), L("Ô đỏ đưa bạn lên sàn trên", "Red tiles lift you upstairs")); break;
                case "vuot":
                    a = SD("off:water", goal, L("Bắt khỉ rơi nước", "Catch them in the water"), L("Chạm nước là lao tới", "Water means you strike"), VRed, VPeach);
                    b = SD("r42:guard", guard, L("Rình dưới hồ", "Lurk in the lake"), L("Trên đá thì không tóm được", "Cubs on stones are safe")); break;
                default:
                    a = SD("r42:hunt", goal, L("Bắt hết khỉ", "Catch every monkey"), L("Trước khi chúng thoát", "Before they escape"), VRed, VPeach);
                    b = m == "duel" ? SD("r42:guard", guard, L("Lùng khắp map", "Sweep the map"), L("Mở tủ, lật chỗ trốn", "Check lockers and hideouts"))
                                    : SD("r42:guard", guard, L("Cây thông, quà, lồng", "Tree, gifts, cage"), L("Khỉ phải ghé những chỗ này", "Cubs must come here")); break;
            }
            string pk = p.infected ? "" : Catalog.Perk(p.skin, I18n.En), t3, s3;
            if (pk == "") { t3 = L("Lao vồ", "Lunge"); s3 = touch ? L("Bấm nút Lao", "Tap Lunge") : L("Phím C", "C key"); }
            else if (pk.Length > 24) { t3 = L("Mặt quái riêng", "Skin perk"); s3 = pk; }
            else { t3 = pk; s3 = PerkSub(p.skin); }
            return new[] { a, b, SD("r42:pounce", skill, t3, s3, VRed, VPeach) };
        }
        static string PerkSub(string skin)
        {
            switch (skin)
            {
                case "maw": return L("Thu hẹp khoảng cách", "Close the gap");
                case "hollow": return L("Biến mất khỏi tầm mắt", "Vanish from sight");
                case "black": return L("Làm khỉ hoảng thường hơn", "Scare them more often");
                case "umber": return L("Đuổi lên chỗ cao", "Chase them up high");
                case "sulfur": return L("Ná khó làm bạn chậm", "Shrug off slingshots");
                case "ivory": return L("Tầm tay dài hơn", "Longer reach");
                default: return L("Riêng mặt quái này", "This skin only");
            }
        }
        static string ModeLabel(string m) => m == "vuot" ? L("VƯỢT NƯỚC", "UNDERTOW") : Up(I18n.En ? Catalog.Mode(m).nameEn : Catalog.Mode(m).name);

        public void ShowReveal(Game G, string monName)
        {
            var p = G.player; bool mon = p.monster; string m = G.mode; bool touch = Platform.Touch;
            vShade.color = mon ? new Color(0.12f, 0.02f, 0.015f, 1) : new Color(0.05f, 0.04f, 0.02f, 1);
            vBand.sprite = V(mon ? "band_mon" : "band_cub"); vBand.color = vBand.sprite ? Color.white : Color.clear;
            if (mon) VAt(vBand.rectTransform, 96, 102, 1408, 326); else VAt(vBand.rectTransform, 156, 111, 1288, 318);
            vMode.text = ModeLabel(m);
            string acc = mon ? "#ff6250" : "#ffcc55";
            string who = mon ? (p.infected ? L("QUÁI NHIỄM", "INFECTED") : I18n.En ? "THE MONSTER" : Catalog.MonsterName.ToUpperInvariant()) : p.traitor ? L("KẺ PHẢN BỘI", "THE TRAITOR") : L("KHỈ", "A MONKEY CUB");
            vTitle.text = L("BẠN LÀ ", "YOU ARE ") + "<color=" + (p.traitor && !mon ? "#ff6250" : acc) + ">" + who + "</color>";
            vFrame.sprite = V(mon ? "frame_mon" : "frame_cub"); vFrame.color = vFrame.sprite ? Color.white : Color.clear;
            if (mon) VAt(vFrame.rectTransform, 206, 488, 1188, 168); else VAt(vFrame.rectTransform, 212, 492, 1176, 164);
            string hint = "";
            string sm = m == "song" && !G.rules49 ? "duel" : m; // bản 49: đấu tay đôi vẫn luật cũ
            var defs = mon ? MonSteps(p, sm, touch) : CubSteps(sm, touch, out hint);
            if (!mon && p.traitor) hint = L("Giúp quái bắt khỉ, đừng để lộ mặt.", "Help the monster, don't get found out.");
            float[] icX = mon ? new[] { 274f, 680, 1080 } : new[] { 282f, 675, 1058 };
            float[] tx = mon ? new[] { 324f, 730, 1130 } : new[] { 335f, 728, 1111 };
            float[] tw = mon ? new[] { 276f, 276, 250 } : new[] { 252f, 242, 262 };
            float icY = mon ? 572 : 576, ty = mon ? 550 : 548, sy = mon ? 596 : 594;
            for (int i = 0; i < 3; i++)
            {
                var v = vSteps[i]; var d = defs[i];
                v.ic.sprite = VIc(d.ic); v.ic.color = v.ic.sprite ? d.icC : Color.clear;
                float iw = d.ic == "r42:pounce" ? 74 : 62, ih = d.ic == "r42:pounce" ? 52 : 62;
                At(v.ic.rectTransform, 0, 1, iw, ih, icX[i], -icY, 0.5f, 0.5f);
                v.n.text = d.n; v.n.color = d.nC; VAt(v.n.rectTransform, tx[i], 520, tw[i], 24);
                v.t.text = d.t; VAt(v.t.rectTransform, tx[i], ty, tw[i], 42);
                v.s.text = d.s; v.s.font = mon ? FInterR : FInter; v.s.resizeTextMaxSize = v.s.fontSize = mon ? 20 : 21; VAt(v.s.rectTransform, tx[i], sy, tw[i], 30);
            }
            if (monName != null) hint = T(monName + " được chọn làm " + Catalog.MonsterName + ".") + (hint != "" ? " " + hint : "");
            vHint.text = hint; Show(vHintR, hint != "");
            hModeIc.sprite = ModeIcon(m);
            rvT = 0; TickReveal(0); Show("reveal");
        }
        public void TickReveal(float dt)
        {
            if (cur != "reveal" && dt > 0) return;
            rvT += dt;
            void Enter(CanvasGroup g, RectTransform r, float t0)
            {
                float k = Mathf.Clamp01((rvT - t0) / 0.4f); k = 1 - (1 - k) * (1 - k);
                g.alpha = k; r.anchoredPosition = new Vector2(0, -18 * (1 - k));
            }
            Enter(vRoleG, vRoleR, 0); Enter(vMisG, vMisR, 0.35f);
            for (int i = 0; i < 3; i++) Enter(vSteps[i].g, vSteps[i].r, 0.5f + 0.18f * i);
            Enter(vHintG, vHintR, 1.1f);
        }
        static string Up(string x) => x.ToUpperInvariant();
        static void SetA(Graphic g, float a) { if (!g) return; var c = g.color; c.a = a; g.color = c; }

        // ================= bảng Người chơi trong ván
        // Thu gọn: chip "Khỉ 9 | Quái 1 ▾". Mở rộng: KHỈ CON (n đang sống) + QUÁI KHỈ, mỗi dòng chấm màu lông, tên, trạng thái
        // (nhịp tim xanh = đang sống, Đã bị bắt + ổ khoá, Đã thoát + cửa). Máy tính mở sẵn, điện thoại thu gọn sẵn; chạm để đổi.
        RectTransform l42, lChip, lPanel, lRows; Text lChipK, lChipQ, l42N; Image lPanelBg;
        void BuildList42(RectTransform hc, bool touch)
        {
            l42 = New("list42", hc);
            if (touch) At(l42, 0, 1, 352, 66, 18, -236); else At(l42, 1, 1, 352, 66, -18, -18);
            float ax = touch ? 0 : 1;
            // chip thu gọn
            var chip = Img(l42, Color.white, V("list_chip"), "chip", true); lChip = chip.rectTransform; At(lChip, ax, 1, 278, 66, 0, 0, ax, 1);
            if (!chip.sprite) { chip.sprite = RoundS; chip.type = Image.Type.Sliced; chip.color = new Color(0.1f, 0.09f, 0.07f, 0.92f); }
            var cu = VImg(lChip, V("ic_users"), VTeal); VAt(cu.rectTransform, 18, 18, 28, 28);
            lChipK = VTxt(lChip, FInter, 21, VCream); VAt(lChipK.rectTransform, 54, 17, 66, 32);
            var dv = Img(lChip, VLine, null, "div"); dv.raycastTarget = false; VAt(dv.rectTransform, 122, 17, 1, 32);
            var cc = VImg(lChip, V("ic_claw"), VSalmon); VAt(cc.rectTransform, 139, 19, 26, 26);
            lChipQ = VTxt(lChip, FInter, 20, VCream); VAt(lChipQ.rectTransform, 172, 17, 70, 32);
            var cv = VImg(lChip, V("ic_chev"), VCream); VAt(cv.rectTransform, 241, 27, 20, 13);
            var cb = chip.gameObject.AddComponent<Button>(); cb.transition = Selectable.Transition.None; cb.onClick.AddListener(() => ListOpen(true));
            if (!touch) { var kb = Img(chip.transform, new Color(0, 0, 0, 0.55f), RoundS, "tabKey"); kb.raycastTarget = false; At(kb.rectTransform, 0, 0.5f, 52, 30, -10, 0, 1, 0.5f); var kt = VTxt(kb.transform, FInter, 15, VSoft, TextAnchor.MiddleCenter); Fill(kt.rectTransform); kt.text = "Tab"; } // máy tính: gợi ý phím mở bảng
            // bảng mở rộng
            lPanelBg = Img(l42, Color.white, V("list_panel"), "panel", true); lPanel = lPanelBg.rectTransform; At(lPanel, ax, 1, 352, 558, 0, 0, ax, 1);
            if (lPanelBg.sprite) { lPanelBg.type = Image.Type.Sliced; lPanelBg.pixelsPerUnitMultiplier = 2; } else { lPanelBg.sprite = RoundS; lPanelBg.type = Image.Type.Sliced; lPanelBg.color = new Color(0.1f, 0.09f, 0.07f, 0.92f); }
            var hu = VImg(lPanel, V("ic_users"), VGold); VAt(hu.rectTransform, 22, 17, 28, 28);
            var ht = VTxt(lPanel, FHead, 27, VCream); VAt(ht.rectTransform, 60, 14, 200, 36); ht.text = L("NGƯỜI CHƠI", "PLAYERS");
            l42N = VTxt(lPanel, FInter, 21, VSoft, TextAnchor.MiddleRight); VAt(l42N.rectTransform, 200, 15, 70, 32);
            var hv = VImg(lPanel, V("ic_chev"), VCream); VAt(hv.rectTransform, 299, 25, 20, 13); hv.rectTransform.localEulerAngles = new Vector3(0, 0, 180);
            var ln = Img(lPanel, VLine, null, "line"); ln.raycastTarget = false; VAt(ln.rectTransform, 17, 59, 318, 1);
            lRows = New("rows", lPanel); Fill(lRows);
            var pb = lPanelBg.gameObject.AddComponent<Button>(); pb.transition = Selectable.Transition.None; pb.onClick.AddListener(() => ListOpen(false));
            if (touch) l42.localScale = new Vector3(0.86f, 0.86f, 1);
            listOpen = !touch; ListOpen(listOpen);
        }
        public bool ListIsOpen => listOpen;
        public void ListOpen(bool on)
        {
            listOpen = on; Show(lChip, !on); Show(lPanel, on);
            l42.sizeDelta = new Vector2(352, on ? lPanel.sizeDelta.y : 66);
            // điện thoại: bảng mở nằm bên trái, đẩy dòng thông báo sang phải bảng cho khỏi bị che
            if (hFeed && Platform.Touch) hFeed.anchoredPosition = new Vector2(on ? 18 + 352 * 0.86f + 14 : 18, hFeed.anchoredPosition.y);
        }
        void Row42(float y, float h, Char c, bool alt)
        {
            bool meMon = c.isPlayer && c.monster;
            if (meMon) { var bg = VImg(lRows, V("row_me"), Color.white, "me"); if (!bg.sprite) { bg.sprite = null; bg.color = Cv.Hex(0x45201a); } VAt(bg.rectTransform, 12, y, 328, h + 1); }
            else if (alt) { var bg = Img(lRows, VRow, null, "bg"); bg.raycastTarget = false; VAt(bg.rectTransform, 13, y, 326, h); }
            float my = y + h * 0.5f;
            Color dc = c.monster ? (c.infected ? VInf : Cv.Hex(0xee5247)) : FurCol(c.fur);
            var d = VImg(lRows, V("oct"), dc, "dot"); At(d.rectTransform, 0, 1, 20, 21, 35.5f, -my, 0.5f, 0.5f);
            var dr = VImg(lRows, V("oct_ring"), Color.white, "ring"); At(dr.rectTransform, 0, 1, 20, 21, 35.5f, -my, 0.5f, 0.5f);
            bool gone = !c.alive && !c.escaped && !c.monster;
            var n = VTxt(lRows, FInter, 20, c.isPlayer ? VGold : gone ? VSoft : VCream); At(n.rectTransform, 0, 1, 200, 30, 60, -my, 0, 0.5f);
            n.text = c.isPlayer ? L("Bạn", "You") : I18n.En && c.name == Catalog.MonsterName ? "The Monster" : c.name;
            string st = null; Color sc = VSalmon; string ic = null;
            if (c.monster) { st = c.infected ? L("Nhiễm", "Infected") : L("Quái", "Monster"); sc = c.infected ? VInf : VSalmon; ic = "ic_claw"; if (!c.alive) { st = L("Bị hạ", "Down"); } }
            else if (c.escaped) { st = L("Đã thoát", "Escaped"); sc = VBlue; ic = "ic_door"; }
            else if (!c.alive) { st = L("Đã bị bắt", "Caught"); ic = "ic_lock"; }
            else if (c.turnT > 0) { st = L("Hoá quái!", "Turning!"); sc = VInf; ic = "ic_claw"; }
            else if (c.jail) { st = L("Bị nhốt", "Caged"); sc = VGold; ic = "ic_lock"; }
            else if (c.grabbedBy != null) { st = L("Bị tóm!", "Grabbed!"); ic = "ic_claw"; }
            if (st == null) { var pu = VImg(lRows, V("ic_pulse"), VTeal, "pulse"); At(pu.rectTransform, 0, 1, 37, 21, 304, -my, 0.5f, 0.5f); return; }
            var t = VTxt(lRows, FInter, 17, sc, TextAnchor.MiddleRight); At(t.rectTransform, 0, 1, 150, 26, 286, -my, 1, 0.5f); t.text = st;
            var im = VImg(lRows, V(ic), sc, "st"); At(im.rectTransform, 0, 1, 23, 23, 308, -my, 0.5f, 0.5f);
        }
        readonly List<Char> l42Cubs = new List<Char>(), l42Mons = new List<Char>();
        void RenderList42(Game G)
        {
            Clear(lRows); l42Cubs.Clear(); l42Mons.Clear();
            foreach (var c in order) (c.monster ? l42Mons : l42Cubs).Add(c);
            int live = 0, hunters = 0; foreach (var c in G.chars) { if (c.alive && !c.escaped && !c.monster) live++; if (c.alive && c.monster) hunters++; }
            lChipK.text = L("Khỉ ", "Cubs ") + live; lChipQ.text = L("Quái ", "Mon ") + hunters; l42N.text = G.chars.Count.ToString();
            float rh = l42Cubs.Count + l42Mons.Count > 11 ? 31 : 39, y = 66;
            var h1 = VTxt(lRows, FHead, 22, VGold); VAt(h1.rectTransform, 25, y, 190, 34); h1.text = L("KHỈ CON", "CUBS");
            var c1 = VTxt(lRows, FInter, 17, VTeal, TextAnchor.MiddleRight); VAt(c1.rectTransform, 162, y, 160, 34); c1.text = live + L(" đang sống", " alive");
            y = 102;
            for (int i = 0; i < l42Cubs.Count; i++) { Row42(y, rh, l42Cubs[i], i % 2 == 0); y += rh; }
            y += 8;
            var h2 = VTxt(lRows, FHead, 22, VSalmon); VAt(h2.rectTransform, 25, y, 190, 34); h2.text = Up(L(Catalog.MonsterName, "Monsters"));
            var c2 = VTxt(lRows, FInter, 18, VSalmon, TextAnchor.MiddleRight); VAt(c2.rectTransform, 162, y, 160, 34); c2.text = hunters.ToString();
            y += 38;
            for (int i = 0; i < l42Mons.Count; i++) { Row42(y, rh + 1, l42Mons[i], false); y += rh + 2; }
            lPanel.sizeDelta = new Vector2(352, y + 16);
            if (listOpen) l42.sizeDelta = new Vector2(352, lPanel.sizeDelta.y);
        }

        // ---------------- bản 42: cảnh báo dưới nước (Vượt nước): chữ đỏ lớn + vạch thời gian còn lại để leo lên đá
        Text w42T; Image w42Bar, w42Fill; float w42Wet, w42A;
        void BuildWater42(Transform hc, bool touch)
        {
            w42T = VTxt(hc, FHead, touch ? 40 : 48, VRed, TextAnchor.MiddleCenter); w42T.name = "water42";
            At(w42T.rectTransform, 0.5f, 0.5f, touch ? 700 : 1000, 64, 0, touch ? 150 : 120); Outline(w42T, 3); // máy tính: dưới khung Hướng dẫn
            w42Bar = Img(hc, new Color(0, 0, 0, 0.55f), RoundS, "w42bar"); At(w42Bar.rectTransform, 0.5f, 0.5f, 360, 12, 0, touch ? 108 : 78);
            w42Fill = Img(w42Bar.transform, VRed, RoundS, "fill"); var fr = w42Fill.rectTransform; fr.anchorMin = Vector2.zero; fr.anchorMax = Vector2.one; fr.pivot = new Vector2(0, 0.5f); fr.offsetMin = fr.offsetMax = Vector2.zero;
            w42T.raycastTarget = w42Bar.raycastTarget = w42Fill.raycastTarget = false;
            SetA(w42T, 0); w42Bar.gameObject.SetActive(false);
            // bản 44: số sỏi còn lại + cách ném (Vượt nước)
            st44T = VTxt(hc, FHead, touch ? 30 : 28, VGold, TextAnchor.MiddleCenter); st44T.name = "stones44";
            At(st44T.rectTransform, 0.5f, 0f, 900, 44, 0, touch ? 112 : 150); Outline(st44T, 2); st44T.raycastTarget = false; // bản 46b: điện thoại: đặt trên thanh Sức / chuối (trước bị đè)
            st44Touch = touch; st44T.gameObject.SetActive(false);
        }
        Text st44T; bool st44Touch; int st44N = -1;
        void TickWater42(Game G, Char p, float dt, bool alive)
        {
            // bản 42: máy tính đang khoá chuột khi chơi nên không bấm được vào bảng: phím Tab mở / thu gọn bảng Người chơi
            if (!Platform.Touch && l42 && Input.GetKeyDown(KeyCode.Tab) && tutTabFrame != Time.frameCount && !(EventSystem.current && EventSystem.current.currentSelectedGameObject && EventSystem.current.currentSelectedGameObject.GetComponent<InputField>())) ListOpen(!listOpen);
            if (st44T)
            {
                bool on = G.Vuot && alive && p != null && !p.monster && !p.escaped;
                if (st44T.gameObject.activeSelf != on) st44T.gameObject.SetActive(on);
                if (on && p.stones != st44N)
                {
                    st44N = p.stones;
                    st44T.text = st44N > 0 ? (st44Touch ? L("Sỏi: " + st44N + " · bấm Ném sỏi để dụ quái", "Stones: " + st44N + " · tap Throw stone to lure") : L("Sỏi: " + st44N + " · chuột phải ném xuống nước để dụ quái", "Stones: " + st44N + " · right-click into the water to lure"))
                                           : L("Hết sỏi", "No stones left");
                }
            }
            // bản 43: bỏ hẳn thông báo đếm giây khi chạm nước (bạn thấy không cần): chỉ giữ ẩn
            if (!w42T) return;
            if (w42Bar.gameObject.activeSelf) { SetA(w42T, 0); w42Bar.gameObject.SetActive(false); }
        }
    }
}
