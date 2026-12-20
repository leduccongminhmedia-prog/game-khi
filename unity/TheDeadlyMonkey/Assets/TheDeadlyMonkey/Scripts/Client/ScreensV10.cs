// Bản 10: màn thất bại / thắng và màn giới thiệu vai làm từ ảnh của bạn, cửa hàng có ví chuối, màn Nạp (chưa thu tiền thật),
// bảng quản trị cho tài khoản admin, thanh trên cùng ở menu (cấp + ví + nút Nạp).
// Số trên thẻ thống kê: phông Anton (giấy phép OFL, Resources/fonts/Anton-OFL.txt), màu theo thẻ, đổ dần sáng trên tối dưới,
// viền nâu đen #1A1512, bóng đổ, đếm từ 0 lên trong 0,6 giây theo giờ thật (không bị dừng khi game tạm dừng).
// Dự án dùng chữ uGUI thường (không dùng TextMeshPro) nên các hiệu ứng trên làm bằng BaseMeshEffect + Outline + Shadow.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TDM.Core;
using static TDM.Client.UiKit;
using Char = TDM.Core.Char;

namespace TDM.Client
{
    // đổ màu dọc: trên sáng, dưới tối (như ánh đèn trần hắt xuống)
    public class VGrad : BaseMeshEffect
    {
        public Color top = Color.white, bottom = new Color(0.62f, 0.6f, 0.58f);
        public override void ModifyMesh(VertexHelper vh)
        {
            if (!IsActive() || vh.currentVertCount == 0) return;
            var v = new UIVertex(); float lo = float.MaxValue, hi = float.MinValue;
            for (int i = 0; i < vh.currentVertCount; i++) { vh.PopulateUIVertex(ref v, i); lo = Mathf.Min(lo, v.position.y); hi = Mathf.Max(hi, v.position.y); }
            float h = Mathf.Max(1, hi - lo);
            for (int i = 0; i < vh.currentVertCount; i++)
            {
                vh.PopulateUIVertex(ref v, i);
                var k = Color.Lerp(bottom, top, (v.position.y - lo) / h);
                v.color = (Color32)((Color)v.color * k); vh.SetUIVertex(v, i);
            }
        }
    }
    // giãn chữ (như Character Spacing của TextMeshPro): em = phần của cỡ chữ, 0,06 ≈ 6 trong TMP
    public class LetterSpace : BaseMeshEffect
    {
        public float em = 0.06f;
        public override void ModifyMesh(VertexHelper vh)
        {
            if (!IsActive() || vh.currentVertCount < 4) return;
            var t = GetComponent<Text>(); float sp = em * (t ? t.fontSize : 40);
            var vs = new List<UIVertex>(); vh.GetUIVertexStream(vs); // 6 đỉnh mỗi chữ
            int n = vs.Count / 6; if (n == 0) return;
            var a = t ? t.alignment : TextAnchor.MiddleCenter;
            float k = a == TextAnchor.UpperLeft || a == TextAnchor.MiddleLeft || a == TextAnchor.LowerLeft ? 0 : a == TextAnchor.UpperRight || a == TextAnchor.MiddleRight || a == TextAnchor.LowerRight ? 1 : 0.5f;
            int start = 0; float lastX = float.MinValue;
            void Line(int from, int to) { int c = to - from; for (int q = from; q < to; q++) { float dx = (q - from) * sp - (c - 1) * sp * k; for (int j = 0; j < 6; j++) { var v = vs[q * 6 + j]; v.position.x += dx; vs[q * 6 + j] = v; } } }
            for (int q = 0; q < n; q++) { float x = vs[q * 6].position.x; if (x < lastX - 1) { Line(start, q); start = q; } lastX = x; }
            Line(start, n);
            vh.Clear(); vh.AddUIVertexTriangleStream(vs);
        }
    }
    // số chạy từ 0 lên giá trị thật, dùng giờ thật (unscaledDeltaTime)
    public class CountUp : MonoBehaviour
    {
        public Text text; public int target; public float dur = 0.6f, delay; public string prefix = "", suffix = ""; float t;
        public void Play(int v, float d = 0) { target = v; delay = d; t = 0; if (text) text.text = prefix + "0" + suffix; enabled = true; }
        void Update()
        {
            if (!text) return;
            if (delay > 0) { delay -= Time.unscaledDeltaTime; return; }
            t += Time.unscaledDeltaTime; float k = Mathf.Clamp01(t / dur); k = 1 - (1 - k) * (1 - k);
            text.text = prefix + Mathf.RoundToInt(Mathf.Lerp(0, target, k)) + suffix;
            if (t >= dur) { text.text = prefix + target + suffix; enabled = false; }
        }
    }

    public partial class Ui
    {
        static Font fNum, fHead;
        public static Font FNum => fNum ? fNum : (fNum = Resources.Load<Font>("fonts/Anton-Regular") ?? FB);
        public static Font FHead => fHead ? fHead : (fHead = Resources.Load<Font>("fonts/BarlowCondensed-Bold") ?? FB);
        static readonly Color Ink2 = Cv.Hex(0x1a1512);
        // chữ số kiểu công nghiệp
        public static Text StatNum(Transform p, Color c, int size)
        {
            var t = Txt(p, "0", size, Color.white, TextAnchor.MiddleCenter, true, "num", false); t.font = FNum;
            t.horizontalOverflow = HorizontalWrapMode.Overflow; t.verticalOverflow = VerticalWrapMode.Overflow;
            var g = t.gameObject.AddComponent<VGrad>(); g.top = Color.Lerp(c, Color.white, 0.35f); g.bottom = c * 0.72f; g.bottom.a = 1;
            var o = t.gameObject.AddComponent<UnityEngine.UI.Outline>(); o.effectColor = Ink2; o.effectDistance = new Vector2(size * 0.04f, -size * 0.04f);
            var o2 = t.gameObject.AddComponent<UnityEngine.UI.Outline>(); o2.effectColor = Ink2; o2.effectDistance = new Vector2(-size * 0.04f, size * 0.04f);
            var sh = t.gameObject.AddComponent<Shadow>(); sh.effectColor = new Color(0, 0, 0, 0.75f); sh.effectDistance = new Vector2(size * 0.06f, -size * 0.07f);
            t.gameObject.AddComponent<CountUp>().text = t;
            return t;
        }
        // chữ tiêu đề (Barlow Condensed đậm, đủ dấu tiếng Việt)
        public static Text HeadTxt(Transform p, string s, int size, Color c, TextAnchor a = TextAnchor.MiddleCenter)
        {
            var t = Txt(p, s, size, c, a, true, "head", false); t.font = FHead; Outline(t, Mathf.Max(1.5f, size * 0.05f), 0.9f); return t;
        }
        // kiểu chữ theo ghi chú của bạn (làm bằng chữ uGUI: đổ màu dọc + viền + bóng + giãn chữ thay cho vật liệu TextMeshPro)
        public static Text StyleTitle(Text t, Color top, Color bottom, float spacing = 0.06f)
        {
            t.font = FNum;
            foreach (var e in t.GetComponents<BaseMeshEffect>()) Object.DestroyImmediate(e);
            t.gameObject.AddComponent<LetterSpace>().em = spacing;
            var g = t.gameObject.AddComponent<VGrad>(); g.top = top; g.bottom = bottom; t.color = Color.white;
            float o = Mathf.Max(2f, t.fontSize * 0.045f);
            foreach (var d in new[] { new Vector2(o, -o), new Vector2(-o, o), new Vector2(o, o), new Vector2(-o, -o) }) { var ol = t.gameObject.AddComponent<Shadow>(); ol.effectColor = Cv.Hex(0x24170b); ol.effectDistance = d; }
            var sh = t.gameObject.AddComponent<Shadow>(); sh.effectColor = new Color(0, 0, 0, 0.78f); sh.effectDistance = new Vector2(t.fontSize * 0.06f, -t.fontSize * 0.09f);
            return t;
        }
        public static Text StyleBody(Text t)
        {
            t.font = FHead; t.color = Cv.Hex(0xe6e1d3);
            foreach (var e in t.GetComponents<BaseMeshEffect>()) Object.DestroyImmediate(e);
            var sh = t.gameObject.AddComponent<Shadow>(); sh.effectColor = new Color(0, 0, 0, 0.85f); sh.effectDistance = new Vector2(1.5f, -Mathf.Max(2, t.fontSize * 0.08f));
            return t;
        }
        public static Text StyleTag(Text t)
        {
            t.font = FHead; t.color = Cv.Hex(0xd8d2c5); t.text = t.text.ToUpperInvariant();
            foreach (var e in t.GetComponents<BaseMeshEffect>()) Object.DestroyImmediate(e);
            t.gameObject.AddComponent<LetterSpace>().em = 0.11f;
            var o = t.gameObject.AddComponent<UnityEngine.UI.Outline>(); o.effectColor = Color.black; o.effectDistance = new Vector2(1.5f, -1.5f);
            return t;
        }
        static Sprite EndArt(string n) => UiArt.Get("end/" + n + ".png");
        static Sprite EndArtL(string n) => I18n.En ? (UiArt.Get("end/" + n + "_blank.png") ?? EndArt(n)) : (EndArt(n) ?? UiArt.Get("end/" + n + "_blank.png"));
        // bản 37: khung thẻ kiểu mới (tối viền vàng) thay các ảnh màn kết thúc / giới thiệu vai cũ
        static Image KCard(Transform p, string name, float w, float h, bool on = false)
        {
            var sp = UiArt.Get(on ? "kit2/card_on.png" : "kit2/card.png");
            var im = Img(p, sp ? Color.white : Theme.Card2, sp ? sp : Round, name, false); im.type = Image.Type.Sliced; if (w > 0 || h > 0) LE(im, w, h, -1, -1, w, h); return im;
        }
        static Image ArtImg(Transform p, Sprite s, string name, float w, float h, bool ray = false)
        {
            var im = Img(p, Color.white, s, name, ray); im.preserveAspect = true; if (w > 0 || h > 0) LE(im, w, h, -1, -1, w, h); return im;
        }
        // chữ đặt trong một ô theo tỉ lệ của ảnh (x0, y0 trên-trái … x1, y1 dưới-phải như trong tệp ảnh)
        static Text BoxTxt(Transform p, string s, Font f, int size, Color c, float x0, float y0, float x1, float y1, TextAnchor a = TextAnchor.MiddleCenter)
        {
            var t = Txt(p, s, size, c, a, true, "lab", false); t.font = f; t.resizeTextForBestFit = true; t.resizeTextMinSize = 10; t.resizeTextMaxSize = size;
            var r = t.rectTransform; r.anchorMin = new Vector2(x0, 1 - y1); r.anchorMax = new Vector2(x1, 1 - y0); r.offsetMin = r.offsetMax = Vector2.zero;
            t.gameObject.AddComponent<LayoutElement>().ignoreLayout = true; return t;
        }

        // ================= màn kết thúc
        RectTransform eTitle, eSum, eRewardBody, eTableRows; Text eWhy, eLvT, eLvUp, eGain, eWallet; Image eLvBar; Button eMenu, eAgain; RectTransform eLv;
        Text eMenuL, eAgainL;
        public int lvBefore = 1; // cấp trước khi máy chủ cộng chuối của ván vừa xong
        static readonly string[] CARD = { "card_escaped", "card_alive", "card_caught", "card_mkills", "card_rescues" };
        static readonly string[] CARD_VI = { "Đã thoát", "Còn sống", "Bị bắt", "Quái bắt được", "Lần cứu bạn" }, CARD_EN = { "Escaped", "Alive", "Caught", "Monster catches", "Rescues" };
        static readonly int[] CARD_COL = { 0x5ce06e, 0x7fb3d5, 0xe04f4f, 0xe6b84c, 0xf2e2a0 };
        // ô nhãn chữ trên ảnh thẻ (đo từ ảnh của bạn)
        static readonly float[][] CARD_LAB = { new[] { 0.309f, 0.698f, 0.689f, 0.858f }, new[] { 0.281f, 0.667f, 0.7f, 0.897f }, new[] { 0.389f, 0.701f, 0.615f, 0.892f }, new[] { 0.19f, 0.68f, 0.809f, 0.91f }, new[] { 0.238f, 0.696f, 0.764f, 0.898f } };
        void BuildEnd()
        {
            var s = Scr("end", true, 1560, 1040);
            var bgs = EndArt("frame_bg");
            Graphic bg = bgs != null ? ArtImg(s, bgs, "bg", -1, -1) : (Graphic)Panel(s, "bg");
            if (bgs != null) ((Image)bg).preserveAspect = false;
            At(bg.rectTransform, 0.5f, 0.5f, 1540, 1010);
            var p = New("col", bg.transform); Fill(p, 60, 40, 60, 34); VList(p, 8, 0, TextAnchor.UpperCenter);
            eTitle = New("title", p); HList(eTitle, 0, 0, TextAnchor.MiddleCenter); LE(eTitle, -1, 150);
            eWhy = HeadTxt(p, "", 30, Theme.Ink); LE(eWhy, -1, 40);
            eSum = New("sum", p); HList(eSum, 14, 0, TextAnchor.MiddleCenter); LE(eSum, -1, 158);
            var cols = New("cols", p); HList(cols, 18, 0, TextAnchor.UpperCenter); LE(cols, -1, -1, -1, 1);
            // trái: khung phần thưởng chuối
            var rwS = EndArtL("reward"); var rw = rwS ? ArtImg(cols, rwS, "reward", 560, 410) : KCard(cols, "reward", 560, 410); rw.preserveAspect = false;
            if (I18n.En || !rwS) { var rh = BoxTxt(rw.transform, L("<color=#FFCB43>|</color>  PHẦN THƯỞNG CHUỐI", "<color=#FFCB43>|</color>  BANANA REWARD"), FHead, 30, Cv.Hex(0xFFCB43), 0.07f, 0.06f, 0.93f, 0.2f, TextAnchor.MiddleLeft); rh.supportRichText = true; }
            eRewardBody = New("body", rw.transform); var rb = eRewardBody; rb.anchorMin = new Vector2(0.08f, 0.08f); rb.anchorMax = new Vector2(0.92f, 0.74f); rb.offsetMin = rb.offsetMax = Vector2.zero;
            VList(rb, 6, 6, TextAnchor.UpperLeft);
            var gr = New("gain", rb); HList(gr, 12, 0, TextAnchor.MiddleLeft); LE(gr, -1, 76);
            { var es = UiArt.Get("nap/ic_medium.png") ?? UiArt.Get("hud/banana.png"); if (es) ArtImg(gr, es, "banana", 76, 68); } // bản 24: hình chuối của bộ Nạp chuối
            eGain = StatNum(gr, Theme.Gold, 64); LE(eGain, 200, 72); eGain.alignment = TextAnchor.MiddleLeft;
            eWallet = HeadTxt(gr, "", 24, Theme.Mut, TextAnchor.MiddleLeft); LE(eWallet, 0, 60, 1);
            eLv = New("lv", rb); VList(eLv, 4); LE(eLv, -1, 58);
            var lr = New("lr", eLv); HList(lr, 10, 0, TextAnchor.MiddleLeft); LE(lr, -1, 28);
            eLvT = HeadTxt(lr, "", 22, Theme.Ink, TextAnchor.MiddleLeft); LE(eLvT, 0, 28, 1);
            eLvUp = HeadTxt(lr, "", 22, Theme.Gold, TextAnchor.MiddleRight); LE(eLvUp, 0, 28, 1);
            var lb = Img(eLv, new Color(0, 0, 0, 0.5f), Round, "bar"); LE(lb, -1, 14);
            eLvBar = Img(lb.transform, Theme.Gold, Round, "fill"); Fill(eLvBar.rectTransform);
            eStats = New("lines", rb); VList(eStats, 2); LE(eStats, -1, -1, -1, 1);
            // phải: bảng kết quả
            var tbS = EndArtL("table"); var tb = tbS ? ArtImg(cols, tbS, "table", 760, 410) : KCard(cols, "table", 760, 410); tb.preserveAspect = false; LE(tb, 0, 410, 1, -1, 520, 410);
            if (!tbS) { var hy0 = 0.08f; var hy1 = 0.2f; var hc = Cv.Hex(0xFFCB43); BoxTxt(tb.transform, L("Tên", "Name"), FHead, 24, hc, 0.08f, hy0, 0.4f, hy1, TextAnchor.MiddleLeft); BoxTxt(tb.transform, L("Vai", "Role"), FHead, 24, hc, 0.42f, hy0, 0.53f, hy1); BoxTxt(tb.transform, L("Kết quả", "Result"), FHead, 24, hc, 0.55f, hy0, 0.7f, hy1); BoxTxt(tb.transform, L("Thời gian sống", "Time alive"), FHead, 24, hc, 0.72f, hy0, 0.93f, hy1); var ln = Img(tb.transform, new Color(0.55f, 0.45f, 0.26f, 0.6f), null, "rule"); var lr0 = ln.rectTransform; lr0.anchorMin = new Vector2(0.06f, 0.79f); lr0.anchorMax = new Vector2(0.94f, 0.79f); lr0.sizeDelta = new Vector2(0, 2); ln.gameObject.AddComponent<LayoutElement>().ignoreLayout = true; }
            else if (I18n.En) { var hy0 = 0.13f; var hy1 = 0.25f; BoxTxt(tb.transform, "Name", FHead, 24, Theme.Ink, 0.12f, hy0, 0.4f, hy1, TextAnchor.MiddleLeft); BoxTxt(tb.transform, "Role", FHead, 24, Theme.Ink, 0.42f, hy0, 0.53f, hy1); BoxTxt(tb.transform, "Result", FHead, 24, Theme.Ink, 0.55f, hy0, 0.7f, hy1); BoxTxt(tb.transform, "Time alive", FHead, 24, Theme.Ink, 0.72f, hy0, 0.9f, hy1); }
            var tv = New("rows", tb.transform); tv.anchorMin = new Vector2(0.065f, 0.075f); tv.anchorMax = new Vector2(0.935f, tbS ? 0.745f : 0.77f); tv.offsetMin = tv.offsetMax = Vector2.zero;
            eTableRows = Scroll(tv, out _); Fill((RectTransform)eTableRows.parent); VList(eTableRows, 0); Fit(eTableRows); eTable = eTableRows;
            // nút
            var row = New("btns", p); HList(row, 30, 0, TextAnchor.MiddleCenter); LE(row, -1, 104);
            eMenu = ArtBtn(row, "btn_menu", "Về menu", "Main menu", () => { if (endOnline) LeaveRoomFromEnd(); else R.ToMenu(); }, 300, 100, out eMenuL, Theme.Ink);
            eAgain = ArtBtn(row, "btn_again", "Chơi lại", "Play again", () => R.PlayAgain(), 520, 100, out eAgainL, Ink2);
            // bản 26: xem lại cả ván từ góc nhìn của quái
            eReplay = ArtBtn(row, "btn_menu", "Xem lại", "Replay", () => R.StartReplay(), 300, 100, out eReplayL, Theme.Ink); SetArtBtn(eReplay, eReplayL, "btn_menu", L("Xem lại góc quái", "Monster-view replay")); eReplay.gameObject.SetActive(false);
        }
        Button eReplay; Text eReplayL;
        RectTransform eStats, eTable;
        void LeaveRoomFromEnd() => R.ToMenu();
        // nút ảnh của bạn: tiếng Việt dùng ảnh có chữ, tiếng Anh / chữ khác dùng bản trơn + chữ vẽ bằng code
        Button ArtBtn(Transform p, string art, string vi, string en, UnityEngine.Events.UnityAction click, float w, float h, out Text lab, Color txt)
        {
            var plain = EndArt(art + "_blank"); var full = EndArt(art);
            lab = null;
            if (plain == null && full == null) { var b0 = Btn(p, vi, click, art == "btn_again" ? "main" : "sec", 28, w, h - 20); lab = Label(b0); return b0; }
            var im = ArtImg(p, I18n.En || full == null ? plain : full, "abtn:" + art, w, h, true);
            var b = im.gameObject.AddComponent<Button>(); b.targetGraphic = im;
            var cb = ColorBlock.defaultColorBlock; cb.highlightedColor = new Color(1, 0.96f, 0.86f); cb.pressedColor = new Color(0.72f, 0.66f, 0.6f); cb.fadeDuration = 0.06f; b.colors = cb;
            im.gameObject.AddComponent<PressPop>();
            b.onClick.AddListener(() => { OnClickSfx?.Invoke(); click(); });
            lab = BoxTxt(im.transform, I18n.En ? en : vi, FHead, (int)(h * 0.42f), txt, 0.12f, 0.18f, 0.88f, 0.82f);
            if (txt == Ink2) { var sh = lab.GetComponent<Shadow>(); if (!sh) sh = lab.gameObject.AddComponent<Shadow>(); sh.effectColor = new Color(1, 0.9f, 0.6f, 0.35f); sh.effectDistance = new Vector2(2, -2); }
            lab.enabled = I18n.En || full == null; // ảnh tiếng Việt đã có chữ
            im.name = art; return b;
        }
        // đổi chữ nút (online: "Rời phòng" / "Về phòng chờ"): dùng bản trơn + chữ vẽ bằng code
        void SetArtBtn(Button b, Text lab, string art, string text)
        {
            var im = b.targetGraphic as Image; var plain = EndArt(art + "_blank"); var full = EndArt(art);
            if (lab == null) return;
            bool std = text == null; if (std) text = art == "btn_menu" ? L("Về menu", "Main menu") : L("Chơi lại", "Play again");
            if (plain != null && im != null) im.sprite = std && !I18n.En && full != null ? full : plain;
            lab.text = text; lab.enabled = !(std && !I18n.En && full != null) || plain == null;
        }
        // bản 14: một dòng giới thiệu tính năng vừa mở
        static string UnlockLine(int a, int b)
        {
            var o = "";
            if (a < Tuning.UnlockItems && b >= Tuning.UnlockItems) o += L(" Mở: nhặt vật phẩm và ná (giữ E).", " New: pick up items and slingshots (hold E).");
            if (a < Tuning.UnlockRescue && b >= Tuning.UnlockRescue) o += L(" Mở: đấm quái 3 phát để cứu bạn.", " New: punch the monster 3 times to save a friend.");

            return o;
        }
        void EndTitle(bool won)
        {
            Clear(eTitle);
            if (!won)
            {
                var vi = EndArt("title_defeat");
                if (!I18n.En && vi != null) { ArtImg(eTitle, vi, "t", 150 * vi.rect.width / vi.rect.height, 150); return; }
                var pl = EndArt("btn_menu_blank");
                if (pl != null) { var im = ArtImg(eTitle, pl, "t", 150 * pl.rect.width / pl.rect.height, 150); var t = BoxTxt(im.transform, I18n.En ? "DEFEAT" : "THẤT BẠI", FNum, 96, Cv.Hex(0xd8282c), 0.08f, 0.14f, 0.92f, 0.86f); t.gameObject.AddComponent<VGrad>().bottom = new Color(0.6f, 0.35f, 0.35f); var o = t.gameObject.AddComponent<UnityEngine.UI.Outline>(); o.effectColor = Ink2; o.effectDistance = new Vector2(3, -3); return; }
            }
            else
            {
                var art = !I18n.En ? UiArt.Get("art/chien_thang.png") : null;
                if (art) { ArtImg(eTitle, art, "t", 150 * art.rect.width / art.rect.height, 150); return; }
                var pl = EndArt("btn_again_blank");
                if (pl != null) { var im = ArtImg(eTitle, pl, "t", 150 * pl.rect.width / pl.rect.height, 150); var t = BoxTxt(im.transform, I18n.En ? "VICTORY" : "CHIẾN THẮNG", FNum, 90, Cv.Hex(0x2a1a0c), 0.16f, 0.12f, 0.84f, 0.88f); var o = t.gameObject.AddComponent<Shadow>(); o.effectColor = new Color(1, 0.85f, 0.5f, 0.5f); o.effectDistance = new Vector2(2, -2); return; }
            }
            var tx = Txt(eTitle, won ? L("CHIẾN THẮNG", "VICTORY") : L("THẤT BẠI", "DEFEAT"), 110, won ? Cv.Hex(0xFFCB43) : Cv.Hex(0xE5533D), TextAnchor.MiddleCenter, true, "t", false); tx.font = FHead; Outline(tx, 4); LE(tx, 900, 150);
        }
        void EndSum(int[] v)
        {
            Clear(eSum); if (v == null || v.Length < 5) return;
            for (int i = 0; i < 5; i++)
            {
                var sp = EndArtL(CARD[i]); var col = Cv.Hex(CARD_COL[i]);
                Graphic g = sp != null ? ArtImg(eSum, sp, "card", 262, 154) : (Graphic)KCard(eSum, "card", 262, 154);
                var lab = CARD_LAB[i];
                if (sp == null || I18n.En || EndArt(CARD[i]) == null) BoxTxt(g.transform, I18n.En ? CARD_EN[i] : CARD_VI[i], FHead, 30, col, lab[0] - 0.08f, lab[1], lab[2] + 0.08f, lab[3]);
                // số: giữa thẻ, ngay trên nhãn
                var n = StatNum(g.transform, col, 64); var r = n.rectTransform; r.anchorMin = new Vector2(0.1f, 1 - lab[1] + 0.02f); r.anchorMax = new Vector2(0.9f, 0.9f); r.offsetMin = r.offsetMax = Vector2.zero;
                n.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
                n.GetComponent<CountUp>().Play(v[i], 0.15f + i * 0.08f);
            }
        }
        // phần thưởng: số chuối vừa nhận (đếm lên), ví, cấp
        void EndReward(int gain, long wallet, bool counted)
        {
            eGain.GetComponent<CountUp>().prefix = "+"; eGain.GetComponent<CountUp>().suffix = ""; eGain.GetComponent<CountUp>().Play(gain, 0.5f);
            eWallet.text = counted ? L("chuối · ví " + wallet, "bananas · wallet " + wallet) : L("chuối (offline, không cộng)", "bananas (offline, not added)");
        }
        // thanh cấp sau ván online: cấp mới, chuối tới cấp sau
        public void EndLevel(int lv0, int coins)
        {
            Show(eLv, true);
            int lv = Progress.Level(coins);
            eLvT.text = lv >= Progress.MaxLevel ? L("Cấp " + lv + " (tối đa)", "Level " + lv + " (max)") : L("Cấp " + lv + " · " + coins + "/" + Progress.Need(lv + 1), "Level " + lv + " · " + coins + "/" + Progress.Need(lv + 1));
            var r = eLvBar.rectTransform; r.anchorMin = Vector2.zero; r.anchorMax = new Vector2(Mathf.Clamp01(Progress.Frac(coins)), 1); r.offsetMin = r.offsetMax = Vector2.zero;
            if (lv > lv0) { eLvUp.text = L("LÊN CẤP " + lv + "!", "LEVEL " + lv + "!"); var ul = UnlockLine(lv0, lv); if (ul.Length > 0) Toast(ul.Trim(), 12); Sfx.Play("win"); }
            else eLvUp.text = "";
        }
        void EndLines(List<string> lines)
        {
            Clear(eStats);
            foreach (var l in lines) { var t = Txt(eStats, StripEmoji(T(l)), 18, Theme.Ink, TextAnchor.UpperLeft, false, "l", false); LE(t, -1, -1); Outline(t, 1.5f); }
        }
        int tRowN;
        void TRow(string[] cells, Color? rc, bool head, bool me)
        {
            if (head) { tRowN = 0; return; } // ảnh bảng đã có hàng tiêu đề
            var r = Img(eTable, me ? new Color(0.7f, 0.08f, 0.1f, 0.38f) : (tRowN++ % 2 == 0 ? new Color(0, 0, 0, 0.0f) : new Color(1, 1, 1, 0.03f)), null, "tr"); HList(r, 6, 4); LE(r, -1, 40);
            float[] w = { 0.37f, 0.14f, 0.18f, 0.2f };
            for (int i = 0; i < cells.Length; i++)
            {
                var t = Txt(r.transform, i == 0 ? Short(cells[i], 18) : cells[i], 20, i == 2 && rc.HasValue ? rc.Value : me ? Theme.Gold : Theme.Ink, i == 0 ? TextAnchor.MiddleLeft : TextAnchor.MiddleCenter, me, "c", false);
                t.font = FHead; t.verticalOverflow = VerticalWrapMode.Truncate; LE(t, 0, 32, w[i]);
            }
        }
        public void ShowEnd(Game G, string role0)
        {
            endOnline = false; SetArtBtn(eMenu, eMenuL, "btn_menu", null); SetArtBtn(eAgain, eAgainL, "btn_again", null);
            var p = G.player; var r = Rewards.Compute(G, p, role0, I18n.En);
            EndTitle(r.won);
            eWhy.text = T(G.overWhy + ".");
            EndSum(Rewards.Summary(G)); Show(eLv, false);
            EndReward(r.earn, Prefs.bal, false);
            var lines = new List<string>(r.lines);
            EndLines(lines);
            Clear(eTable); TRow(null, null, true, false);
            var order = new List<Char>(G.chars);
            int Rank(Char c) => c.escaped ? 0 : (!c.monster && c.alive) ? 1 : (c.monster && !c.infected) ? 3 : 2;
            order.Sort((a, b) => Rank(a) != Rank(b) ? Rank(a) - Rank(b) : b.st.alive.CompareTo(a.st.alive));
            foreach (var c in order)
            {
                bool big = c.monster && !c.infected;
                string res; Color rc;
                if (c.escaped) { res = "Đã thoát"; rc = Theme.Green; } else if (big) { res = "Bắt " + c.st.catches + " con"; rc = Theme.Gold; }
                else if (c.infected) { res = "Bị nhiễm"; rc = Theme.Red; } else if (!c.alive) { res = "Bị bắt"; rc = Theme.Red; } else { res = "Còn sống"; rc = Theme.Green; }
                TRow(new[] { c.name, T(big ? Catalog.MonsterName : c.traitor ? "Khỉ phản bội" : c.infected ? "Khỉ nhiễm" : "Khỉ"), T(res), big ? "" : Mmss(c.st.alive) }, rc, false, c.isPlayer);
            }
            Show("end");
        }

        static Image KPanelImg(Transform p, string name, float w, float h)
        {
            var sp = UiArt.Get("lobby/panel.png");
            var im = Img(p, sp ? Color.white : new Color(0, 0, 0, 0.6f), sp ? sp : Round, name, false); im.type = Image.Type.Sliced; LE(im, w, h); return im;
        }
        // ================= màn giới thiệu vai
        Image rvIc, rvArrow, rvBanner, rvTagIm; Text rvRole, rvSub, rvTag; Image rvTitleIm; float rvT; RectTransform rvCol;
        void BuildReveal()
        {
            var s = Scr("reveal", false, 1500, 900); // bản 23: chừa rộng hơn để tiêu đề không chạm mép phải trên điện thoại
            rvCol = New("col", s); At(rvCol, 0.5f, 0.5f, 1100, 760); VList(rvCol, 12, 0, TextAnchor.MiddleCenter, false, true);
            rvArrow = ArtImg(rvCol, UiArt.Get("role/arrow.png"), "arrow", 150, 104); rvArrow.color = rvArrow.sprite ? Color.white : Color.clear; rvArrow.enabled = rvArrow.sprite != null; // bản 39: không có ảnh mũi tên thì tắt hẳn (trước hiện thành ô đen góc trái khi bắt đầu ván)
            var bs = UiArt.Get("role/banner.png");
            rvBanner = bs != null ? ArtImg(rvCol, bs, "banner", 880, 880 * bs.rect.height / bs.rect.width) : KPanelImg(rvCol, "banner", 880, 176);
            rvTitleIm = Img(rvBanner.transform, Color.white, UiArt.Get("role/title_monster.png"), "tim"); rvTitleIm.preserveAspect = true;
            var tr = rvTitleIm.rectTransform; tr.anchorMin = new Vector2(0.07f, 0.2f); tr.anchorMax = new Vector2(0.93f, 0.8f); tr.offsetMin = tr.offsetMax = Vector2.zero;
            rvRole = BoxTxt(rvBanner.transform, "", FNum, 96, Theme.Gold, 0.06f, 0.16f, 0.94f, 0.84f);
            rvRole.resizeTextMaxSize = 96; StyleTitle(rvRole, Cv.Hex(0xf2d27a), Cv.Hex(0x9e6b24));
            var tg = UiArt.Get("role/banner.png");
            var tgS = UiArt.Get("role/tag_survival.png") ?? tg; rvTagIm = tgS ? ArtImg(rvCol, tgS, "tag", 560, 88) : KCard(rvCol, "tag", 560, 88, true);
            rvTag = BoxTxt(rvTagIm.transform, "", FHead, 44, Cv.Hex(0xd8d2c5), 0.06f, 0.14f, 0.94f, 0.86f); StyleTag(rvTag);
            var srow = New("srow", rvCol); HList(srow, 18, 0, TextAnchor.MiddleCenter); LE(srow, 1050, 150);
            rvIc = ArtImg(srow, null, "ic", 140, 140);
            rvSub = HeadTxt(srow, "", 32, Theme.Ink, TextAnchor.MiddleLeft); LE(rvSub, 0, 140, 1); StyleBody(rvSub);
        }
        public void ShowReveal(Game G, string monName)
        {
            var p = G.player; bool mon = p.monster; string m = G.mode;
            // tiêu đề: ảnh "BẠN LÀ QUÁI KHỈ" / "BẠN LÀ KHỈ" của bạn (tiếng Việt); tiếng Anh vẽ bằng chữ cùng kiểu (vàng đồng / đỏ)
            var tArt = I18n.En ? null : UiArt.Get(mon ? "role/title_monster.png" : "role/title_cub.png");
            rvTitleIm.sprite = tArt; bool art = tArt != null;
            rvTitleIm.enabled = art; rvRole.enabled = !art;
            rvRole.text = mon ? L("BẠN LÀ " + Catalog.MonsterName.ToUpperInvariant(), "YOU ARE THE MONSTER") : L("BẠN LÀ KHỈ", "YOU ARE THE MONKEY");
            var gr = rvRole.GetComponent<VGrad>(); gr.top = mon ? Cv.Hex(0xff6a5a) : Cv.Hex(0xf2d27a); gr.bottom = mon ? Cv.Hex(0x7a1012) : Cv.Hex(0x9e6b24); rvRole.SetVerticesDirty();
            // nhãn chế độ: ảnh "CHẾ ĐỘ SỐNG SÓT" của bạn; chế độ khác / tiếng Anh dùng tấm trơn + chữ
            var tagArt = UiArt.Get("role/tag_survival.png"); bool tagIsArt = m == "song" && !I18n.En && tagArt != null;
            var tagS = tagIsArt ? tagArt : UiArt.Get("role/banner.png") ?? tagArt; if (tagS) rvTagIm.sprite = tagS; rvTag.enabled = !tagIsArt;
            rvTag.text = Up(L("CHẾ ĐỘ " + Catalog.Mode(m).name.ToUpperInvariant(), (m == "song" ? "SURVIVAL" : m == "nhiem" ? "INFECTION" : "ESCAPE") + " MODE"));
            // biểu tượng: khỉ con thấy cửa thoát hiểm của bạn (mục tiêu); quái thấy biểu tượng chế độ
            var door = UiArt.Get("role/door.png");
            rvIc.sprite = !mon && m != "nhiem" && door != null ? door : ModeIcon(m); rvIc.color = rvIc.sprite ? (door != null && !mon && m != "nhiem" ? Color.white : Cv.Hex(0xFFCB43)) : Color.clear; rvIc.enabled = rvIc.sprite != null;
            string sub = mon
                ? (m == "song" ? "Bắt hết khỉ trước khi chúng chạy ra. Canh cửa thoát và cầu dao." : m == "nhiem" ? "Bắt khỉ để biến chúng thành quái đi săn cùng bạn." : "Canh trạm điện và chìa khoá. Đừng để khỉ mang chìa tới cổng.")
                : (m == "song" ? "Trốn đi, chui vào tủ khi bị đuổi. Bật cầu dao (giữ E) để cửa thoát mở sớm hơn; khỉ càng ít cửa càng mở sớm." : m == "nhiem" ? "Đừng để bị bắt, khỉ bị bắt sẽ hoá quái." : "Sửa trạm điện (giữ E; còn ít khỉ thì cần ít trạm hơn), rồi mang chìa khoá tới cổng.");
            string sb = T(sub); if (Platform.Touch) sb = sb.Replace("(giữ E)", "(giữ nút Sửa)").Replace("(hold E)", "(hold Repair)");
            if (mon && !p.infected) { var pk = Catalog.Perk(p.skin, I18n.En); if (pk != "") sb += " " + L("Kỹ năng mặt quái: ", "Skin perk: ") + pk + "."; }
            rvSub.text = (monName != null ? T(monName + " được chọn làm " + Catalog.MonsterName + ". ") : "") + sb;
            hModeIc.sprite = ModeIcon(m);
            rvT = 0; Show("reveal");
        }
        public void TickReveal(float dt)
        {
            if (cur != "reveal") return;
            rvT += dt;
            float a(float t0) => Mathf.Clamp01((rvT - t0) / 0.35f);
            float k = a(0.15f);
            rvBanner.transform.localScale = new Vector3(Mathf.Lerp(0.2f, 1, k), 1, 1); SetA(rvBanner, k);
            var big = a(0.45f); var tt = rvTitleIm.enabled ? (Graphic)rvTitleIm : rvRole;
            tt.transform.localScale = Vector3.one * Mathf.Lerp(1.25f, 1, big); SetA(tt, big); // bản 23: phóng nhỏ hơn lúc hiện (trước 1,6 lần tràn mép)
            SetA(rvArrow, a(0.7f)); rvArrow.rectTransform.anchoredPosition = new Vector2(0, Mathf.Sin(rvT * 5) * 8);
            SetA(rvTagIm, a(0.8f)); SetA(rvTag, a(0.8f)); SetA(rvIc, a(1.05f)); SetA(rvSub, a(1.1f));
            rvIc.transform.localScale = Vector3.one * Mathf.Lerp(0.6f, 1, a(1.05f));
        }
        static string Up(string x) => x.ToUpperInvariant();
        static void SetA(Graphic g, float a) { if (!g) return; var c = g.color; c.a = a; g.color = c; }

        // ================= ví + cửa hàng
        public static void TakeWallet(JObj u)
        {
            if (u == null) { Prefs.bal = 0; Prefs.owned.Clear(); Prefs.admin = false; return; }
            Prefs.bal = (long)Json.Num(u.GetValueOrDefault("bal")); Prefs.owned = Shop.Parse(Json.S(u.GetValueOrDefault("owned"))); Prefs.admin = Json.B(u.GetValueOrDefault("admin"));
        }
        // thanh trên cùng: cấp, ví chuối, nút Nạp (dùng ở menu và cửa hàng)
        readonly List<Text> walletTexts = new List<Text>();
        RectTransform TopBar(Transform p, bool shopBtn)
        {
            var bar = Img(p, new Color(0, 0, 0, HasKit2 ? 0 : 0.62f), RoundS, "topbar"); HList(bar, 14, 8, TextAnchor.MiddleRight); // bản 38: kiểu mới không có khung đen
            var lv = HeadTxt(bar.transform, "", 26, Theme.Ink, TextAnchor.MiddleRight); LE(lv, 0, 52, 1); walletTexts.Add(lv);
            if (UiArt.Get("nap/bar.png")) BananaBar(bar.transform, 200); // bản 24: thanh đếm chuối của bạn, "+" mở Nạp chuối
            else
            {
                var ic = Img(bar.transform, Theme.Gold, Circle, "coin"); LE(ic, 30, 30, -1, -1, 30, 30);
                var w = StatNum(bar.transform, Theme.Gold, 38); w.GetComponent<CountUp>().enabled = false; w.alignment = TextAnchor.MiddleLeft; LE(w, 150, 52, -1, -1, 120); w.name = "wallet"; walletTexts.Add(w);
                Btn(bar.transform, "+ Nạp", () => Show("topup"), "main", 22, 130, 52);
            }
            if (shopBtn) Btn(bar.transform, "Tủ đồ", () => { shTab = "khi"; Show("shop"); }, "sec", 22, 170, 52);
            return bar.rectTransform;
        }
        void RefreshWallet()
        {
            walletTexts.RemoveAll(t => !t);
            foreach (var t in walletTexts)
            {
                if (t.name == "wallet") t.text = Prefs.Ranked ? Prefs.bal.ToString() : "—";
                else t.text = Prefs.Ranked ? L("Cấp " + Prefs.Lv, "Level " + Prefs.Lv) : L("Offline · đăng nhập để có ví chuối", "Offline · log in for a banana wallet");
            }
        }

        // ---------------- cửa hàng (mua bằng chuối trong game, máy chủ trừ ví) + mặc đồ
        string shSub = "dau"; RectTransform shSubRow; readonly List<Button> shSubs = new List<Button>();
        static readonly string[] SUBS = { "dau", "Đầu", "mat", "Mặt", "co", "Cổ", "lung", "Lưng & ngực", "na", "Ná", "vkw", "Vũ khí", "gang", "Găng tay" }; // bản 35: tab Vũ khí chia hai ô Vũ khí / Găng tay
        static bool SubOf(string tab, string sub) => tab == "vk" ? sub == "vkw" || sub == "gang" : sub != "vkw" && sub != "gang";
        static int SubGroup(string sub) => sub == "dau" ? 0 : sub == "mat" ? 1 : sub == "co" ? 2 : sub == "lung" ? 3 : -1;
        string shTab = "khi"; RectTransform shList; Text shLv; Image shBar; readonly List<Button> shTabs = new List<Button>();
        static readonly string[] TABS = { "khi", "Khỉ", "tp", "Phụ kiện", "quai", "Quái Khỉ", "vk", "Vũ khí", "fx", "Vệt lướt", "emo", "Biểu cảm" };
        void BuildShop()
        {
            var s = Scr("shop", false, 1300, 1000);
            // bản 13: bảng chiếm hơn nửa trái màn hình, nửa phải để nhìn khỉ / quái đang mặc thử
            var p = Panel(s, "panel"); var rt = p.rectTransform; rt.anchorMin = new Vector2(0, 0); rt.anchorMax = new Vector2(0.57f, 1); rt.pivot = new Vector2(0, 0.5f); rt.offsetMin = new Vector2(40, 40); rt.offsetMax = new Vector2(0, -40);
            VList(p, 12, 22);
            var hr = New("head", p.transform); HList(hr, 10, 0, TextAnchor.MiddleLeft); LE(hr, -1, 70);
            var h = HeadTxt(hr, L("TỦ ĐỒ", "WARDROBE"), 52, Theme.Gold, TextAnchor.MiddleLeft); LE(h, 260, 66);
            var tb = TopBar(hr, false); LE(tb, 0, 66, 1);
            shLv = Txt(p.transform, "", 18, Theme.Mut, TextAnchor.MiddleLeft, false, "lv", false); LE(shLv, -1, 26);
            var bar = Img(p.transform, new Color(0, 0, 0, 0.45f), Round, "lvbar"); LE(bar, -1, 10);
            shBar = Img(bar.transform, Theme.Gold, Round, "fill"); Fill(shBar.rectTransform);
            var tabs = New("tabs", p.transform); HList(tabs, 8, 0); LE(tabs, -1, 64); shTabs.Clear();
            for (int i = 0; i < TABS.Length; i += 2)
            {
                string id = TABS[i]; var tb2 = Btn(tabs, TABS[i + 1], () => { shTab = id; if (!SubOf(id, shSub)) shSub = id == "vk" ? "vkw" : "dau"; shSelK = null; shMsg = null; R.TryOn(null, null); R.SpinShow(0, true); RenderShop(); }, "opt", 22, 128, 60);
                // bản 33: ô tab giãn đều theo bề ngang bảng, chữ một dòng (trước đây "Phụ kiện", "Biểu cảm" bị xuống dòng)
                LE(tb2, -1, 60, 1, -1, 96); var lt2 = Label(tb2); if (lt2) { lt2.horizontalOverflow = HorizontalWrapMode.Overflow; lt2.resizeTextForBestFit = false; }
                shTabs.Add(tb2);
            }
            // bản 33: nhánh con của tab Phụ kiện (Đầu, Mặt, Cổ, Lưng & ngực, Ná): mỗi nhánh đeo một món, các nhánh đeo cùng lúc
            shSubRow = New("subtabs", p.transform); HList(shSubRow, 8, 0); LE(shSubRow, -1, 56); shSubs.Clear();
            for (int i = 0; i < SUBS.Length; i += 2)
            {
                string sid = SUBS[i]; var sb = Btn(shSubRow, SUBS[i + 1], () => { shSub = sid; shSelK = null; shMsg = null; R.TryOn(null, null); RenderShop(); }, "opt", 21, 120, 54);
                LE(sb, -1, 54, 1, -1, 80); var lt3 = Label(sb); if (lt3) { lt3.horizontalOverflow = HorizontalWrapMode.Overflow; lt3.resizeTextForBestFit = false; }
                shSubs.Add(sb);
            }
            var sv = New("scroll", p.transform); LE(sv, -1, -1, -1, 1);
            shList = Scroll(sv, out _); Fill((RectTransform)shList.parent);
            var g = shList.gameObject.AddComponent<GridLayoutGroup>(); g.cellSize = new Vector2(196, 214); g.spacing = new Vector2(12, 12); g.padding = new RectOffset(4, 4, 4, 4); g.childAlignment = TextAnchor.UpperCenter; // bản 38: ô thấp hơn; lưới căn giữa, không để trống một bên
            Fit(shList);
            // bản 33: thanh chi tiết món đang chọn ở dưới bảng: ảnh, tên, giá hoặc trạng thái và nút Mua ngay tại chỗ (không bật hộp thông báo)
            var row = New("btns", p.transform); HList(row, 12, 0, TextAnchor.MiddleLeft); LE(row, -1, 116);
            var det = Img(row, new Color(0.06f, 0.04f, 0.025f, 0.92f), Round, "detail", true); LE(det, -1, 108, 1);
            var dol = det.gameObject.AddComponent<UnityEngine.UI.Outline>(); dol.effectColor = new Color(1f, 0.78f, 0.3f, 0.45f); dol.effectDistance = new Vector2(2, -2);
            var dl = det.gameObject.AddComponent<HorizontalLayoutGroup>(); dl.padding = new RectOffset(12, 12, 10, 10); dl.spacing = 14; dl.childAlignment = TextAnchor.MiddleLeft;
            dl.childControlWidth = true; dl.childControlHeight = true; dl.childForceExpandWidth = false; dl.childForceExpandHeight = false;
            var pbg = Img(det.transform, new Color(1, 0.9f, 0.6f, 0.08f), Round, "picbg"); LE(pbg, 88, 88);
            shDetPic = Img(pbg.transform, Color.white, null, "pic"); shDetPic.preserveAspect = true; Fill(shDetPic.rectTransform, 4, 4, 4, 4);
            var col = New("txt", det.transform); var cl = col.gameObject.AddComponent<VerticalLayoutGroup>(); cl.spacing = 2; cl.childAlignment = TextAnchor.MiddleLeft;
            cl.childControlWidth = true; cl.childControlHeight = true; cl.childForceExpandWidth = true; cl.childForceExpandHeight = false; LE(col, -1, 88, 1);
            shDetName = HeadTxt(col, "", 28, Theme.Gold, TextAnchor.MiddleLeft); LE(shDetName, -1, 38); shDetName.horizontalOverflow = HorizontalWrapMode.Overflow;
            shDetSub = Txt(col, "", 18, Theme.Ink, TextAnchor.UpperLeft, false, "sub", false); LE(shDetSub, -1, 46);
            shDetB2 = Btn(det.transform, "", null, "sec", 24, 190, 84, false);
            shDetB1 = Btn(det.transform, "", null, "main", 28, 270, 84, false);
            ImgBtn(row, "Xong", "Xong", () => { R.TryOn(null, null); R.SetFocus("menu"); Show("menu"); }, 190, 84);
            // bản 33: nửa phải: kéo ngang để xoay mô hình 360 độ, hai nút xoay cho người không quen kéo
            var spin = Img(s, new Color(0.05f, 0.035f, 0.02f, 0.72f), Round, "spin", true); At(spin.rectTransform, 0.785f, 0, 420, 64, 0, 36, 0.5f, 0);
            shSpin = spin.rectTransform; var sl = spin.gameObject.AddComponent<HorizontalLayoutGroup>(); sl.padding = new RectOffset(8, 8, 6, 6); sl.spacing = 10; sl.childAlignment = TextAnchor.MiddleCenter;
            sl.childControlWidth = true; sl.childControlHeight = true; sl.childForceExpandWidth = false; sl.childForceExpandHeight = false;
            SpinBtn(spin.transform, "offline/ic_back.png", "<", () => R.SpinShow(1));
            var st = Txt(spin.transform, L("Kéo ngang để xoay", "Drag to rotate"), 19, Theme.Ink, TextAnchor.MiddleCenter, false, "hint", false); LE(st, 240, 52);
            SpinBtn(spin.transform, "offline/ic_next.png", ">", () => R.SpinShow(-1));
            shPanel = rt;
        }
        // bản 38: nút xoay mô hình: biểu tượng mũi tên nằm giữa nút (chữ "<" ">" bị lệch xuống đáy nút)
        void SpinBtn(Transform p, string icon, string fallback, System.Action a)
        {
            var sp = UiArt.Get(icon); var b = Btn(p, sp ? "" : fallback, () => a(), "sec", 30, 70, 58, false);
            if (!sp) return;
            var ic = Img(b.transform, Cv.Hex(0xF5EFE1), sp, "ic"); ic.preserveAspect = true; ic.raycastTarget = false; At(ic.rectTransform, 0.5f, 0.5f, 30, 30);
        }
        // bản 33: chỗ bấm trên màn tủ đồ có phải vùng trống để kéo xoay mô hình không (ngoài bảng đồ và thanh nút xoay)
        RectTransform shPanel, shSpin;
        public bool ShopDragOk(Vector2 sp)
        {
            if (cur != "shop" || !shPanel) return false;
            if (RectTransformUtility.RectangleContainsScreenPoint(shPanel, sp, null)) return false;
            if (shSpin && RectTransformUtility.RectangleContainsScreenPoint(shSpin, sp, null)) return false;
            return sp.x > Screen.width * 0.5f && sp.y < Screen.height * 0.9f;
        }
        string shSelK, shSelId, shMsg; bool shMsgBad; Image shDetPic; Text shDetName, shDetSub; Button shDetB1, shDetB2;
        static Sprite noneIcon;
        // bản 33: biểu tượng "không dùng gì": vòng tròn có dấu X bên trong (tay không, không đeo)
        static Sprite NoneIcon()
        {
            if (noneIcon) return noneIcon;
            const int N = 160; var t = new Texture2D(N, N, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, name = "none-icon" }; var px = new Color32[N * N];
            float c = N / 2f, R0 = 62, W = 9, XL = 36;
            for (int j = 0; j < N; j++) for (int i = 0; i < N; i++)
                {
                    float x = i + 0.5f - c, y = j + 0.5f - c, r = Mathf.Sqrt(x * x + y * y);
                    float ring = Mathf.Abs(r - R0) - W / 2;
                    float d1 = Mathf.Abs(x - y) / 1.41421f, d2 = Mathf.Abs(x + y) / 1.41421f;
                    float cross = (Mathf.Max(Mathf.Abs(x), Mathf.Abs(y)) < XL ? Mathf.Min(d1, d2) : 99) - W / 2;
                    float d = Mathf.Min(ring, cross), a = Mathf.Clamp01(0.5f - d), sh = Mathf.Clamp01(0.5f - (d - 3));
                    var col = Color.Lerp(new Color(0, 0, 0, sh * 0.55f), new Color(0.96f, 0.88f, 0.66f, 1), a);
                    px[j * N + i] = col;
                }
            t.SetPixels32(px); t.Apply(false, true);
            return noneIcon = Sprite.Create(t, new Rect(0, 0, N, N), new Vector2(0.5f, 0.5f));
        }
        void RenderShop()
        {
            if (!shList) return;
            RefreshWallet();
            for (int i = 0; i < shTabs.Count; i++) SetOn(shTabs[i], TABS[i * 2] == shTab);
            if (shSubRow) shSubRow.gameObject.SetActive(shTab == "tp" || shTab == "vk");
            for (int i = 0; i < shSubs.Count; i++) { shSubs[i].gameObject.SetActive(SubOf(shTab, SUBS[i * 2])); SetOn(shSubs[i], SUBS[i * 2] == shSub); }
            int subG = shTab == "tp" ? SubGroup(shSub) : -1;
            R.SetFocus(shTab == "vk" || shTab == "quai" || shTab == "fx" ? "quai" : "khi"); R.RefreshShow();
            Clear(shList);
            int lv = Prefs.Lv;
            // bản 14: tủ đồ và cửa hàng là một: đồ đã có thì bấm để mặc, chưa có thì hiện giá. Không khoá theo cấp.
            if (!Net.LoggedIn) shLv.text = L("Đăng nhập để mua đồ bằng chuối kiếm được khi chơi.", "Log in to buy items with bananas you earn by playing.");
            else if (lv >= Progress.MaxLevel) shLv.text = L("Cấp " + lv + " (tối đa). Mua đồ bằng chuối trong ví.", "Level " + lv + " (max). Buy items with bananas from your wallet.");
            else shLv.text = L("Cấp " + lv + " · " + Prefs.coins + "/" + Progress.Need(lv + 1) + " tới cấp " + (lv + 1) + ". Mua đồ bằng chuối trong ví.", "Level " + lv + " · " + Prefs.coins + "/" + Progress.Need(lv + 1) + " to level " + (lv + 1) + ". Buy items with bananas from your wallet.");
            float k = Prefs.Ranked ? Progress.Frac(Prefs.coins) : 1;
            var r = shBar.rectTransform; r.anchorMin = Vector2.zero; r.anchorMax = new Vector2(Mathf.Clamp01(k), 1); r.offsetMin = r.offsetMax = Vector2.zero;
            shGen++; shPend.Clear();
            // bản 31: mũ thợ mỏ và khăn sao chỉ có trên các bộ lông gốc (có ảnh trong gói giao diện); phụ kiện và ná mới đứng sau
            bool gearFur = Pic("shop/fur_" + Prefs.fur + "_hat.png") != null;
            var kinds = shTab == "tp" ? new[] { shSub == "na" ? "sling" : "acc" } : new[] { shTab == "khi" ? "fur" : shTab == "vk" ? (shSub == "gang" ? "glove" : "weap") : shTab == "fx" ? "fx" : shTab == "emo" ? "emo" : "skin" };
            // mũ thợ mỏ ở nhánh Đầu, khăn sao ở nhánh Cổ (đội / quàng thì tháo phụ kiện cùng nhánh)
            bool hatOn = Prefs.hat && AccSlots.InGroup(Prefs.acc, 0) == "none", scarfOn = Prefs.scarf && AccSlots.InGroup(Prefs.acc, 2) == "none";
            if (shTab == "tp" && gearFur && subG == 0)
                ShopCard(Pic("shop/fur_" + Prefs.fur + "_hat.png"), T("Mũ thợ mỏ"), hatOn ? T("Đang đội · bấm để tháo") : T("Không đội · bấm để đội"), hatOn, Color.gray, () => { Prefs.hat = !hatOn; if (Prefs.hat) Prefs.acc = AccSlots.With(Prefs.acc, "none", 0); R.PushSaveSoon(); R.TryOn(null, null); RenderShop(); });
            if (shTab == "tp" && gearFur && subG == 2)
                ShopCard(Pic("shop/fur_" + Prefs.fur + "_scarf.png"), T("Khăn quàng sao"), scarfOn ? T("Đang quàng · bấm để tháo") : T("Không quàng · bấm để quàng"), scarfOn, Color.gray, () => { Prefs.scarf = !scarfOn; if (Prefs.scarf) Prefs.acc = AccSlots.With(Prefs.acc, "none", 2); R.PushSaveSoon(); R.TryOn(null, null); RenderShop(); });
            // bản 33: món đang chọn (để hiện ở thanh chi tiết dưới bảng); chưa chọn thì là món đang mặc của loại đầu tiên
            if (shSelK == null || System.Array.IndexOf(kinds, shSelK) < 0) { shSelK = kinds[0]; shSelId = CurOf(kinds[0]) ?? Shop.List(kinds[0])[0].id; }
            System.Action detail = null;
            foreach (var kind in kinds)
            foreach (var f in NoneFirst(Shop.List(kind)))
            {
                if (f.id == "none" && kind != "acc" && kind != "weap" && kind != "glove") continue;
                if (kind == "acc" && f.id != "none" && AccSlots.Group(f.id) != subG) continue;
                string id = f.id; string curId = kind == "fur" ? Prefs.fur : kind == "weap" ? Catalog.WMain(Prefs.weap) : kind == "glove" ? Catalog.WGlove(Prefs.weap) : kind == "fx" ? Prefs.fx : kind == "emo" ? null : kind == "acc" ? AccSlots.InGroup(Prefs.acc, subG) : kind == "sling" ? Prefs.sling : Prefs.skin; bool on = curId == id;
                string pic = kind == "fur" ? "shop/fur_" + id + "_" + Prefs.GearPic + ".png" : kind == "weap" || kind == "glove" ? "shop/weap_" + id + ".png" : kind == "skin" ? "shop/skin_" + id + ".png" : null;
                bool have = Prefs.Wear(kind, f); bool lvOk = true;
                string nm = I18n.En && f.nameEn != null ? f.nameEn : f.name;
                // bản 15: món mở bằng quảng cáo có thưởng (bản điện thoại): hiện số lượt đã xem
                bool adIt = f.ads > 0 && !have && f.award == null; int adSeen = adIt ? AdSeen(kind, id) : 0;
                string adSub = L("Xem QC " + adSeen + "/" + f.ads, "Ads " + adSeen + "/" + f.ads) + (f.price > 0 ? L(" hoặc " + f.price + " chuối", " or " + f.price + " bananas") : "");
                string sub = on ? (kind == "acc" && id == "none" ? L("Đang chọn", "Selected") : kind == "acc" ? L("Đang đeo", "Wearing") : kind == "sling" ? L("Đang dùng", "Using") : L("Đang mặc", "Wearing")) : have ? (kind == "emo" ? (Platform.Touch ? L("Đã có", "Owned") : L("Đã có · phím " + (Catalog.EmoteIndex(id) + 1), "Owned · key " + (Catalog.EmoteIndex(id) + 1))) : L("Mặc", "Wear")) : f.gift != null ? L("Quà tặng", "Gift") : f.award != null ? L("Quà mùa: hạng " + TierName(f.award), "Season reward: " + TierName(f.award)) : adIt && AdsHere ? adSub : L(f.price + " chuối", f.price + " bananas");
                if (id == "none") { nm = kind == "weap" ? L("Tay không", "Bare hands") : kind == "glove" ? L("Không găng", "No gloves") : L("Không đeo", "Nothing"); if (!on) sub = kind == "weap" ? L("Bỏ vũ khí", "No weapon") : kind == "glove" ? L("Tháo găng", "Take off") : L("Tháo phụ kiện", "Take off"); }
                bool sel = shSelK == kind && shSelId == id;
                // bản 33: bấm một ô: đồ đã có thì mặc luôn; đồ chưa có thì mặc thử lên mô hình bên phải và hiện nút Mua ở thanh dưới (không bật thông báo)
                var card = ShopCard(id == "none" ? NoneIcon() : Pic(pic), nm, sub, on, Cv.Hex((int)f.c), () =>
                {
                    shSelK = kind; shSelId = id; shMsg = null;
                    if (kind == "weap" && Catalog.WSound(id) != null) Sfx.Play("w_" + Catalog.WSound(id) + "_equip"); // bản 36: tiếng cầm vũ khí
                    if (have && kind != "emo") { SetWear(kind, id); R.PushSaveSoon(); R.TryOn(null, null); }
                    else if (!have && kind != "emo" && kind != "fx") R.TryOn(kind, id);
                    else R.TryOn(null, null);
                    RenderShop();
                }, !have && (!lvOk || f.award != null || f.gift != null), f.price > 0 && !have ? f.price : 0, kind == "skin" ? SkinPerk(id) : null, sel);
                if (id == "none" && card) { card.rectTransform.sizeDelta = new Vector2(120, 120); card.rectTransform.anchoredPosition = new Vector2(0, -36); }
                if (sel)
                {
                    string k3 = kind; var f3 = f; string nm3 = nm; bool have3 = have, on3 = on, ad3 = adIt; int seen3 = adSeen; var card3 = card;
                    detail = () => FillDetail(k3, f3, nm3, have3, on3, ad3, seen3, card3);
                }
                // bản 31: món chưa có ảnh trong gói giao diện (lông, da mới, phụ kiện) thì chụp chân dung bằng mô hình thật, từng món một để không giật
                // bản 33: phụ kiện và ná chụp riêng món đó (trước đây chụp khỉ đội món nên mũ nằm ngoài khung, ô nào cũng giống nhau)
                bool itemPic = (kind == "acc" && id != "none") || (kind == "sling" && id != "base");
                if (Pic(pic) == null && card && (kind == "fur" || kind == "skin" || kind == "acc" || itemPic))
                {
                    string k2 = kind; bool lockedPic = !have && (f.award != null || f.gift != null);
                    // bản 34: ảnh đã chụp thì gắn ngay lúc dựng ô (bấm món không còn làm cả bảng nháy về ô trống rồi hiện lại)
                    string pk = itemPic ? "i:" + k2 + ":" + id : k2 == "skin" ? "s:" + id + ":" + Prefs.weap : k2 == "fur" ? "f:" + id + ":" + Prefs.hat + Prefs.scarf + Prefs.acc : "a:" + Prefs.fur + (Prefs.hat && gearFur) + (Prefs.scarf && gearFur);
                    if (shopTex.TryGetValue(pk, out var ready) && ready) PutShot(card, ready, lockedPic);
                    else shPend.Add((card, pk, () => itemPic ? Avatars.ItemShot((k2 == "acc" ? "acc-" : "sling-") + id, 160)
                        : k2 == "skin" ? Avatars.Shot(true, id, false, false, Prefs.weap, 128)
                        : k2 == "fur" ? Avatars.Shot(false, id, Prefs.hat, Prefs.scarf, null, 128, Prefs.acc)
                        : Avatars.Shot(false, Prefs.fur, Prefs.hat && gearFur, Prefs.scarf && gearFur, null, 128, "none"), lockedPic));
                }
            }
            if (shPend.Count > 0) R.StartCoroutine(ShopPics(shGen));
            detail?.Invoke();
        }
        static IEnumerable<Item> NoneFirst(Item[] l) { foreach (var i in l) if (i.id == "none") yield return i; foreach (var i in l) if (i.id != "none") yield return i; }
        string CurOf(string kind) => kind == "fur" ? Prefs.fur : kind == "weap" ? Catalog.WMain(Prefs.weap) : kind == "glove" ? Catalog.WGlove(Prefs.weap) : kind == "fx" ? Prefs.fx : kind == "emo" ? null : kind == "acc" ? AccSlots.InGroup(Prefs.acc, SubGroup(shSub)) : kind == "sling" ? Prefs.sling : Prefs.skin;
        static void SetBtn(Button b, string label, System.Action act)
        {
            if (!b) return; b.gameObject.SetActive(label != null); if (label == null) return;
            var t = Label(b); if (t) t.text = label;
            b.onClick.RemoveAllListeners(); b.interactable = act != null;
            if (act != null) b.onClick.AddListener(() => { OnClickSfx?.Invoke(); act(); });
        }
        // bản 33: thanh chi tiết dưới bảng tủ đồ
        void FillDetail(string kind, Item f, string nm, bool have, bool on, bool adIt, int adSeen, Image card)
        {
            if (!shDetName) return;
            shDetCard = card; string id = f.id; int lv = Prefs.Lv;
            shDetName.text = nm;
            shDetPic.sprite = card ? card.sprite : null; shDetPic.color = shDetPic.sprite ? Color.white : new Color(1, 1, 1, 0);
            if (card && !card.sprite) shDetPic.color = new Color(1, 1, 1, 0);
            string sub; Color sc = Theme.Ink; string b1 = null, b2 = null; System.Action a1 = null, a2 = null;
            string perk = kind == "skin" ? SkinPerk(id) : null;
            if (on) { sub = (kind == "acc" && id == "none" ? L("Đang không đeo gì.", "Wearing nothing.") : kind == "weap" && id == "none" ? L("Quái đánh bằng tay không.", "Monster fights bare-handed.") : kind == "acc" ? L("Đang đeo.", "Wearing.") : kind == "sling" ? L("Đang dùng.", "In use.") : L("Đang mặc.", "Wearing.")); sc = Theme.Gold; }
            else if (have && kind == "emo") { int ei = Catalog.EmoteIndex(id); sub = Platform.Touch ? L("Đã có. Trong ván bấm nút Vẫy tay để mở vòng chọn hành động.", "Owned. In a round tap Wave to open the action wheel.") : L("Đã có. Trong ván bấm phím " + (ei + 1) + ", hoặc Q để mở vòng chọn hành động.", "Owned. In a round press " + (ei + 1) + ", or Q for the action wheel."); }
            else if (have) { sub = L("Đã có.", "Owned."); b1 = L("Mặc", "Wear"); a1 = () => { SetWear(kind, id); R.PushSaveSoon(); R.TryOn(null, null); RenderShop(); }; }
            else if (!Net.LoggedIn) { sub = L("Đang mặc thử. Đăng nhập để mua bằng chuối kiếm được khi chơi.", "Trying on. Log in to buy with bananas you earn."); sc = Theme.Mut; }
            else if (f.gift != null || f.award != null) { sub = Shop.Why(kind, id, Prefs.owned, lv, Prefs.bal, I18n.En); sc = Theme.Mut; }
            else
            {
                bool afford = Prefs.bal >= f.price && f.price > 0;
                sub = (kind == "fx" ? "" : L("Đang mặc thử. ", "Trying on. ")) + (f.price > 0 ? L("Giá " + f.price + " chuối, ví có " + Prefs.bal + ".", "Price " + f.price + " bananas, wallet " + Prefs.bal + ".") : "");
                if (adIt && AdsHere) { b2 = L("Xem QC " + adSeen + "/" + f.ads, "Ad " + adSeen + "/" + f.ads); a2 = () => WatchAd(kind, id, nm); }
                if (f.price > 0 && afford)
                {
                    b1 = L("Mua · " + f.price, "Buy · " + f.price);
                    a1 = () =>
                    {
                        SetBtn(shDetB1, L("Đang mua…", "Buying…"), null);
                        Net.Req("shop.buy", new JObj { ["kind"] = kind, ["id"] = id, ["en"] = I18n.En },
                            res => { Net.TakeMe(res); Sfx.Play("win"); shMsg = L("Đã mua và mặc " + nm + ".", "Bought and equipped " + nm + "."); shMsgBad = false; R.TryOn(null, null); RenderShop(); },
                            e => { shMsg = T(e); shMsgBad = true; RenderShop(); });
                    };
                }
                else if (f.price > 0) { sub += L(" Còn thiếu " + (f.price - Prefs.bal) + " chuối.", " Need " + (f.price - Prefs.bal) + " more."); b1 = L("Nạp chuối", "Top up"); a1 = () => { from = "shop"; Show("topup"); }; }
            }
            if (!string.IsNullOrEmpty(perk)) sub += "  " + perk;
            if (shMsg != null) { sub = shMsg; sc = shMsgBad ? Theme.Blood2 : Theme.Gold; }
            shDetSub.text = sub; shDetSub.color = sc;
            SetBtn(shDetB1, b1, a1); SetBtn(shDetB2, b2, a2);
        }
        int shGen; readonly List<(Image im, string key, System.Func<Texture2D> make, bool dim)> shPend = new List<(Image, string, System.Func<Texture2D>, bool)>();
        static readonly Dictionary<Texture2D, Sprite> shotSprites = new Dictionary<Texture2D, Sprite>();
        static readonly Dictionary<string, Texture2D> shopTex = new Dictionary<string, Texture2D>(); // bản 34: ảnh ô tủ đồ đã chụp, theo món
        void PutShot(Image card, Texture2D t, bool dim)
        {
            if (!card || !t) return;
            var im = card.transform.Find("pic") ? card.transform.Find("pic").GetComponent<Image>() : card; if (!im) return;
            if (!shotSprites.TryGetValue(t, out var sp) || !sp) shotSprites[t] = sp = Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(0.5f, 0.5f));
            im.sprite = sp; im.preserveAspect = true; im.color = dim ? new Color(0.25f, 0.22f, 0.22f, 1) : Color.white;
            var sh = im.GetComponent<Shadow>(); if (sh) sh.enabled = false;
            var rt = im.rectTransform; rt.sizeDelta = new Vector2(170, 170); rt.anchoredPosition = new Vector2(0, -16);
            if (shDetPic && shDetCard == card) { shDetPic.sprite = sp; shDetPic.color = dim ? im.color : Color.white; }
        }
        // bản 34: chụp từng món chưa có ảnh, mỗi khung một món; dựng lại bảng giữa chừng thì lượt mới nối tiếp (món đã chụp lấy ngay từ bộ nhớ)
        System.Collections.IEnumerator ShopPics(int gen)
        {
            yield return null;
            for (int i = 0; i < shPend.Count && gen == shGen; i++)
            {
                var (card, key, make, dim) = shPend[i]; if (!card) continue;
                if (!shopTex.TryGetValue(key, out var t) || !t)
                {
                    try { t = make(); } catch (System.Exception e) { Debug.LogException(e); t = null; }
                    if (t) { if (shopTex.Count > 300) shopTex.Clear(); shopTex[key] = t; }
                    PutShot(card, t, dim);
                    yield return null;
                }
                else PutShot(card, t, dim);
            }
        }
        // bản 15: dải dưới ảnh mặt quái: kỹ năng bị động + kỹ năng bấm K
        static string SkinPerk(string id) { var c = new Char { monster = true, skin = id }; var k = Game.SkillOf(c); return Catalog.Perk(id, I18n.En) + (k != null ? " · K: " + Game.SkillName(k, I18n.En) : ""); }
        void SetWear(string kind, string id)
        {
            if (kind == "fur") Prefs.fur = id; else if (kind == "weap") Prefs.weap = Catalog.WJoin(id, Catalog.WGlove(Prefs.weap)); else if (kind == "glove") Prefs.weap = Catalog.WJoin(Catalog.WMain(Prefs.weap), id); else if (kind == "fx") Prefs.fx = id; else if (kind == "sling") Prefs.sling = id;
            else if (kind == "acc") Prefs.acc = AccSlots.With(Prefs.acc, id, SubGroup(shSub)); // bản 33: thay món cùng nhánh, giữ món nhánh khác
            else Prefs.skin = id;
        }
        static Sprite Pic(string rel) => rel == null ? null : UiArt.Get(rel);
        Image shDetCard;
        Image ShopCard(Sprite pic, string name, string sub, bool on, Color c, System.Action click, bool locked = false, int price = 0, string perk = null, bool sel = false)
        {
            // bản 37: ô vừa bấm (đang xem / đang mặc thử) luôn vàng; ô đang mặc mà không chọn chỉ có viền vàng mờ và chữ "Đang mặc"
            bool gold = HasKit2 ? sel : on;
            var d = HasKit || HasKit2 ? ArtPanel(shList, "item", gold ? new Color(0.62f, 0.22f, 0.2f, 1) : (Color?)null) : Img(shList, on ? new Color(0.35f, 0.06f, 0.07f, 0.95f) : Theme.Card2, Round, "item", true);
            var b = d.gameObject.AddComponent<Button>(); b.targetGraphic = d; b.onClick.AddListener(() => { OnClickSfx(); click(); });
            d.gameObject.AddComponent<PressPop>();
            if (HasKit2) { if (sel) { var o = d.gameObject.AddComponent<UnityEngine.UI.Outline>(); o.effectColor = Cv.Hex(0xFFCB43); o.effectDistance = new Vector2(2, -2); } else if (on) { var o = d.gameObject.AddComponent<UnityEngine.UI.Outline>(); o.effectColor = new Color(1f, 0.8f, 0.26f, 0.45f); o.effectDistance = new Vector2(1.5f, -1.5f); } }
            else if (on) { var o = d.gameObject.AddComponent<UnityEngine.UI.Outline>(); o.effectColor = Theme.Gold; o.effectDistance = new Vector2(3, -3); }
            // bản 33: ô đang chọn để xem / mặc thử: viền sáng trắng ngà, dày hơn
            else if (sel) { var o = d.gameObject.AddComponent<UnityEngine.UI.Outline>(); o.effectColor = new Color(1f, 0.95f, 0.8f, 0.95f); o.effectDistance = new Vector2(4, -4); d.color = Color.Lerp(d.color, Color.white, 0.12f); }
            var im = Img(d.transform, pic ? Color.white : c, pic ? pic : Circle, "pic"); im.preserveAspect = pic; At(im.rectTransform, 0.5f, 1, pic ? 118 : 90, pic ? 118 : 90, 0, pic ? -8 : -30); // bản 38: ảnh nhỏ lại, không chạm dòng tên
            if (!pic) { var gl = im.gameObject.AddComponent<Shadow>(); gl.effectColor = new Color(c.r, c.g, c.b, 0.5f); gl.effectDistance = new Vector2(0, -6); }
            var t = HeadTxt(d.transform, name, 22, Theme.Ink); At(t.rectTransform, 0.5f, 0, 186, 30, 0, 44); var tbg = Img(d.transform, new Color(0.05f, 0.03f, 0.02f, 0.7f), RoundS, "namebg"); tbg.raycastTarget = false; At(tbg.rectTransform, 0.5f, 0, 186, 70, 0, 6); tbg.transform.SetSiblingIndex(t.transform.GetSiblingIndex()); // bản 38: nền tối sau tên và giá cho dễ đọc
            var s = HeadTxt(d.transform, sub, 16, on ? Theme.Gold : price > 0 ? Theme.Gold : Theme.Mut); At(s.rectTransform, 0.5f, 0, 186, 36, 0, 6);
            // bản 12: kỹ năng riêng của mặt quái (dải nhỏ đè lên chân ảnh)
            if (!string.IsNullOrEmpty(perk))
            {
                var pb = Img(d.transform, new Color(0.05f, 0.03f, 0.02f, 0.82f), Round, "perk"); At(pb.rectTransform, 0.5f, 0, 192, 28, 0, 74); pb.raycastTarget = false;
                var pt = HeadTxt(pb.transform, "• " + perk, 15, Cv.Hex(0xffb35a)); Fill(pt.rectTransform, 4, 0, 4, 0);
            }
            if (locked)
            {
                im.color = new Color(0.25f, 0.22f, 0.22f, 1);
                var lk = Img(d.transform, new Color(0, 0, 0, 0.6f), Round, "lock"); At(lk.rectTransform, 0.5f, 1, 120, 40, 0, -54);
                var lt = HeadTxt(lk.transform, L("KHOÁ", "LOCKED"), 24, Theme.Gold); Fill(lt.rectTransform);
            }
            return im;
        }

        // ---------------- bản 24: thanh đếm chuối của bạn (chuối + số + nút "+") dùng ở menu, sảnh, cửa hàng, màn Nạp
        // trả về khung; số chuối tự cập nhật theo ví (walletTexts); bấm "+" mở màn Nạp chuối (plus = false thì "+" chỉ để nhìn)
        RectTransform BananaBar(Transform p, float w, bool plus = true)
        {
            var sp = UiArt.Get("nap/bar.png"); float h = sp ? w * sp.rect.height / sp.rect.width : w * 0.3f;
            var im = Img(p, sp ? Color.white : new Color(0, 0, 0, 0.6f), sp ? sp : RoundS, "bananabar", false); im.preserveAspect = true; LE(im, w, h, -1, -1, w, h);
            var r = im.rectTransform;
            // ảnh 478x150: ô số nằm khoảng 31%..78% bề ngang, nút "+" 80%..95%
            var t = Txt(r, "0", Mathf.RoundToInt(h * 0.42f), Theme.Gold, TextAnchor.MiddleCenter, true, "wallet", false); t.font = FNum; t.raycastTarget = false;
            var tr = t.rectTransform; tr.anchorMin = new Vector2(0.31f, 0.18f); tr.anchorMax = new Vector2(0.79f, 0.84f); tr.offsetMin = tr.offsetMax = Vector2.zero;
            t.resizeTextForBestFit = true; t.resizeTextMinSize = 12; t.resizeTextMaxSize = t.fontSize; Outline(t, 2, 0.9f);
            walletTexts.Add(t); t.text = Prefs.Ranked ? Prefs.bal.ToString() : "—";
            if (plus)
            {
                var hit = Img(r, new Color(0, 0, 0, 0), null, "plus", true); var hr = hit.rectTransform;
                hr.anchorMin = new Vector2(0.76f, 0); hr.anchorMax = new Vector2(1, 1); hr.offsetMin = hr.offsetMax = Vector2.zero;
                var bt = hit.gameObject.AddComponent<Button>(); bt.targetGraphic = hit; bt.onClick.AddListener(() => { OnClickSfx?.Invoke(); if (cur != "topup") { if (cur == "shop" || cur == "onl" || cur == "menu") from = cur; Show("topup"); } });
            }
            return r;
        }

        // ---------------- Nạp chuối (chưa mở thanh toán thật: không thu tiền, chỉ hiện "Sắp có")
        // bản 24: dựng lại theo bộ hình UI_Nap_Chuoi của bạn: khung chính, 5 thẻ gói, thanh đếm chuối, nút X, nút Xong
        RectTransform tpList; Text tpNote;
        void BuildTopup()
        {
            var s = Scr("topup", true, 1560, 880);
            var psp = UiArt.Get("nap/panel.png");
            Image p;
            if (psp) { p = Img(s, Color.white, psp, "panel", true); At(p.rectTransform, 0.5f, 0.5f, 1500, 826); }
            else { p = Panel(s, "panel"); At(p.rectTransform, 0.5f, 0.5f, 1500, 826); }
            var pr = p.rectTransform;
            // tiêu đề trên tấm biển giữa mép trên (tấm biển chiếm khoảng 30%..70% bề ngang, 0..12% bề cao của ảnh)
            var tt = Txt(pr, L("NẠP CHUỐI", "TOP UP"), 62, Color.white, TextAnchor.MiddleCenter, true, "title", false); tt.raycastTarget = false; tt.font = FHead;
            var ttr = tt.rectTransform; ttr.anchorMin = new Vector2(0.3f, 0.875f); ttr.anchorMax = new Vector2(0.7f, 1.0f); ttr.offsetMin = new Vector2(0, -6); ttr.offsetMax = new Vector2(0, 6);
            StyleTitle(tt, Cv.Hex(0xffe68a), Cv.Hex(0xd99a1e), 0.04f);
            // nút X góc phải trên (đè lên góc khung như ảnh mẫu)
            var xsp = UiArt.Get("nap/close.png") ?? UiArt.Get("lobby/close.png");
            var xb = Img(pr, xsp ? Color.white : Theme.Red, xsp ? xsp : Circle, "close", true); xb.preserveAspect = true; At(xb.rectTransform, 1, 1, 84, 84, -16, -16, 1, 1); // bản 38: nút X nằm trong khung, không lòi ra ngoài
            var xbt = xb.gameObject.AddComponent<Button>(); xbt.targetGraphic = xb; xbt.onClick.AddListener(() => { OnClickSfx?.Invoke(); TopupBack(); }); xb.gameObject.AddComponent<PressPop>();
            // thanh đếm chuối dưới nút X
            var bar = BananaBar(pr, 230, false); var lb = bar.gameObject.AddComponent<LayoutElement>(); lb.ignoreLayout = true; At(bar, 1, 1, 230, 72, -110, -112, 1, 1);
            // hàng 5 thẻ gói
            tpList = New("packs", pr); At(tpList, 0.5f, 0.5f, 1360, 470, 0, -14); HList(tpList, 22, 0, TextAnchor.MiddleCenter);
            tpNote = Txt(pr, "", 18, Theme.Mut, TextAnchor.MiddleCenter, false, "note", false); tpNote.raycastTarget = false;
            At(tpNote.rectTransform, 0.5f, 0, 1300, 30, 0, 138, 0.5f, 0.5f);
            // nút Xong giữa mép dưới (ảnh "Xong" có chữ sẵn; tiếng Anh dùng nút Done cũ)
            var xg = UiArt.Get("nap/xong.png");
            if (xg && !I18n.En)
            {
                var xi = Img(pr, Color.white, xg, "done", true); xi.preserveAspect = true; At(xi.rectTransform, 0.5f, 0, 290, 104, 0, 64, 0.5f, 0.5f);
                var xbb = xi.gameObject.AddComponent<Button>(); xbb.targetGraphic = xi; xbb.onClick.AddListener(() => { OnClickSfx?.Invoke(); TopupBack(); }); xi.gameObject.AddComponent<PressPop>();
            }
            else { var db = ImgBtn(pr, "Xong", "Xong", TopupBack, 240, 84); var dle = db.gameObject.GetComponent<LayoutElement>() ?? db.gameObject.AddComponent<LayoutElement>(); dle.ignoreLayout = true; At((RectTransform)db.transform, 0.5f, 0, 240, 84, 0, 64, 0.5f, 0.5f); }
        }
        void TopupBack() => Show(from == "shop" ? "shop" : from == "onl" ? "onl" : "menu");
        // một thẻ gói: khung (xám / cam / vàng), tên, hình chuối, số chuối, quà tặng thêm, giá (bấm chỉ báo "Sắp có")
        void TopupCard(string frame, string name, string icon, string amount, string sub, Color subC, bool subPill, string price, string tag, Color tagC, bool ribbon, UnityEngine.Events.UnityAction buy)
        {
            var fsp = UiArt.Get("nap/" + frame + ".png") ?? UiArt.Get(frame == "card_gold" ? "kit2/card_on.png" : "kit2/card.png"); // bản 37: khung thẻ kiểu mới
            var c = Img(tpList, fsp ? Color.white : Theme.Card, fsp ? fsp : RoundS, "card", false); LE(c, 254, 448, -1, -1, 254, 448);
            if (fsp) { c.type = Image.Type.Sliced; } // viền 9 mảnh: góc đinh tán giữ nguyên khi giãn
            var cr = c.rectTransform;
            Text T2(string t, int size, Color col, float y0, float y1, Font f) { var x = Txt(cr, t, size, col, TextAnchor.MiddleCenter, true, "t", false); x.font = f; x.raycastTarget = false; var r = x.rectTransform; r.anchorMin = new Vector2(0.06f, y0); r.anchorMax = new Vector2(0.94f, y1); r.offsetMin = r.offsetMax = Vector2.zero; x.resizeTextForBestFit = true; x.resizeTextMinSize = 12; x.resizeTextMaxSize = size; return x; }
            var nm = T2(name, 32, Cv.Hex(0xf3ead6), 0.80f, 0.91f, FHead); Outline(nm, 2, 0.9f);
            var isp = UiArt.Get("nap/" + icon + ".png");
            if (isp) { var ic = Img(cr, Color.white, isp, "ic", false); ic.preserveAspect = true; var ir = ic.rectTransform; ir.anchorMin = new Vector2(0.12f, 0.50f); ir.anchorMax = new Vector2(0.88f, 0.79f); ir.offsetMin = ir.offsetMax = Vector2.zero; }
            var am = T2(amount, 52, Theme.Gold, 0.36f, 0.50f, FNum); Outline(am, 2.5f, 0.95f);
            if (!string.IsNullOrEmpty(sub))
            {
                if (subPill)
                {
                    var pill = Img(cr, Cv.Hex(0x2f6b22), RoundS, "pill", false); var pr2 = pill.rectTransform; pr2.anchorMin = new Vector2(0.12f, 0.28f); pr2.anchorMax = new Vector2(0.88f, 0.35f); pr2.offsetMin = pr2.offsetMax = Vector2.zero;
                    var po = pill.gameObject.AddComponent<UnityEngine.UI.Outline>(); po.effectColor = Cv.Hex(0x8ee06b); po.effectDistance = new Vector2(1.5f, -1.5f);
                    var st = Txt(pill.transform, sub, 20, Cv.Hex(0xeaffd9), TextAnchor.MiddleCenter, true, "t", false); st.font = FHead; Fill(st.rectTransform); st.raycastTarget = false;
                }
                else { var st = T2(sub, 26, subC, 0.28f, 0.36f, FHead); Outline(st, 1.5f, 0.9f); }
            }
            // giá: tấm tối viền vàng, bấm được
            var pb = Img(cr, Cv.Hex(0x1d1710), RoundS, "price", true); var pbr = pb.rectTransform; pbr.anchorMin = new Vector2(0.12f, 0.07f); pbr.anchorMax = new Vector2(0.88f, 0.19f); pbr.offsetMin = pbr.offsetMax = Vector2.zero;
            var pbo = pb.gameObject.AddComponent<UnityEngine.UI.Outline>(); pbo.effectColor = Cv.Hex(0xc8962e); pbo.effectDistance = new Vector2(2, -2);
            var pt = Txt(pb.transform, price, 28, Cv.Hex(0xf5e7c4), TextAnchor.MiddleCenter, true, "t", false); pt.font = FHead; Fill(pt.rectTransform); pt.raycastTarget = false;
            var bt = pb.gameObject.AddComponent<Button>(); bt.targetGraphic = pb; bt.onClick.AddListener(() => { OnClickSfx?.Invoke(); buy(); }); pb.gameObject.AddComponent<PressPop>();
            if (!string.IsNullOrEmpty(tag))
            {
                if (ribbon) // dải ruy băng đỏ chéo góc trái trên (gói khởi đầu)
                {
                    var rb = Img(cr, tagC, null, "ribbon", false); var rr = rb.rectTransform; rr.anchorMin = rr.anchorMax = new Vector2(0, 1); rr.pivot = new Vector2(0.5f, 0.5f); rr.sizeDelta = new Vector2(230, 34); rr.anchoredPosition = new Vector2(52, -8); rr.localRotation = Quaternion.Euler(0, 0, 14);
                    var ro = rb.gameObject.AddComponent<Shadow>(); ro.effectColor = new Color(0, 0, 0, 0.6f); ro.effectDistance = new Vector2(2, -3);
                    var rt = Txt(rb.transform, tag, 18, Color.white, TextAnchor.MiddleCenter, true, "t", false); rt.font = FHead; Fill(rt.rectTransform); rt.raycastTarget = false;
                }
                else // tấm nhãn giữa mép trên (Phổ biến / Lời nhất)
                {
                    var tg = Img(cr, tagC, RoundS, "tag", false); var tr = tg.rectTransform; tr.anchorMin = tr.anchorMax = new Vector2(0.5f, 1); tr.pivot = new Vector2(0.5f, 0.5f); tr.sizeDelta = new Vector2(150, 34); tr.anchoredPosition = new Vector2(0, -4);
                    var to = tg.gameObject.AddComponent<UnityEngine.UI.Outline>(); to.effectColor = new Color(0, 0, 0, 0.55f); to.effectDistance = new Vector2(1.5f, -1.5f);
                    var t2 = Txt(tg.transform, tag, 19, Color.white, TextAnchor.MiddleCenter, true, "t", false); t2.font = FHead; Fill(t2.rectTransform); t2.raycastTarget = false;
                }
            }
        }
        static string Dots(int n) => I18n.En ? n.ToString("#,0", System.Globalization.CultureInfo.InvariantCulture) : n.ToString("#,0", System.Globalization.CultureInfo.InvariantCulture).Replace(",", ".");
        void RenderTopup()
        {
            if (!tpList) return; RefreshWallet(); Clear(tpList);
            UnityEngine.Events.UnityAction soon = () => Toast(L("Sắp có: nạp bằng tiền thật chưa mở trong bản thử nghiệm. Không có khoản nào bị trừ.", "Coming soon: real-money top-up isn't open in this test build. Nothing was charged."));
            // bản 15: gói khởi đầu (một lần cho mỗi tài khoản): lông Tân binh + 1.000 chuối. Thanh toán thật chưa mở.
            TopupCard("card_grey", L("Gói khởi đầu", "Starter pack"), "ic_starter", "+" + Dots(1000), L("chuối · lông Tân binh", "bananas · Rookie fur"), Theme.Green, false, "19.000đ",
                L("MỘT LẦN DUY NHẤT", "ONE TIME ONLY"), Cv.Hex(0xb3141c), true, () => Net.Req("shop.starter", null, null, e => soon()));
            string[] icons = { "ic_small", "ic_medium", "ic_bunch", "ic_crate" };
            for (int i = 0; i < Shop.Packs.Length; i++)
            {
                var pk = Shop.Packs[i]; bool pop = pk.id == "p2", best = pk.id == "p4";
                TopupCard(best ? "card_gold" : pop ? "card_orange" : "card_grey", I18n.En ? pk.nameEn : pk.name, icons[Mathf.Min(i, icons.Length - 1)], Dots(pk.amount),
                    pk.bonus > 0 ? L("+" + Dots(pk.bonus) + " tặng thêm", "+" + Dots(pk.bonus) + " bonus") : null, Theme.Green, true, pk.price,
                    pk.tag == null ? null : (I18n.En ? pk.tagEn : pk.tag).ToUpperInvariant(), best ? Cv.Hex(0xb3141c) : Cv.Hex(0xd2691e), false, soon);
            }
            tpNote.text = L("Bản thử nghiệm: thanh toán thật chưa mở, bấm vào gói không trừ tiền. Chuối kiếm được bằng cách chơi online.", "Test build: real payment isn't open, tapping a pack charges nothing. Earn bananas by playing online.");
        }

        // ---------------- quản trị (chỉ tài khoản admin; máy chủ kiểm tra lại quyền ở mọi yêu cầu)
        InputField adUser, adAmt, adWhy; Text adOut; RectTransform adList;
        void BuildAdmin()
        {
            var s = Scr("admin", true, 1300, 940);
            var p = Panel(s, "panel"); At(p.rectTransform, 0.5f, 0.5f, 1240, 900); VList(p, 10, 26);
            var h = HeadTxt(p.transform, L("QUẢN TRỊ", "ADMIN"), 50, Theme.Gold, TextAnchor.MiddleLeft); LE(h, -1, 64);
            var r1 = New("r1", p.transform); HList(r1, 10, 0, TextAnchor.MiddleLeft); LE(r1, -1, 56);
            adUser = Field(r1, I18n.En ? "username" : "tên đăng nhập", 320, 52); adAmt = Field(r1, I18n.En ? "bananas (e.g. 500 or -100)" : "số chuối (vd. 500 hoặc -100)", 300, 52); adWhy = Field(r1, I18n.En ? "reason (ban)" : "lý do (khoá)", 300, 52);
            var r2 = New("r2", p.transform); HList(r2, 10, 0, TextAnchor.MiddleLeft); LE(r2, -1, 56);
            JObj U() => new JObj { ["username"] = adUser.text.Trim() };
            void Do(string t, JObj o) => Net.Req(t, o, res => { adOut.text = Json.S(res.GetValueOrDefault("ok")) ?? "OK"; adOut.color = Theme.Green; }, e => { adOut.text = T(e); adOut.color = Theme.Red; });
            Btn(r2, "Cộng chuối", () => { int.TryParse(adAmt.text.Trim(), out int n); var o = U(); o["amount"] = n; Do("admin.give", o); }, "main", 20, 190, 52);
            Btn(r2, "Mời ra", () => Do("admin.kick", U()), "sec", 20, 150, 52);
            Btn(r2, "Khoá", () => { var o = U(); o["on"] = true; o["reason"] = adWhy.text.Trim(); Do("admin.ban", o); }, "red", 20, 140, 52);
            Btn(r2, "Mở khoá", () => { var o = U(); o["on"] = false; Do("admin.ban", o); }, "sec", 20, 160, 52);
            Btn(r2, "Thống kê", () => Net.Req("admin.stats", new JObj(), res => { adOut.color = Theme.Ink; adOut.text = L("Tài khoản: " + Json.I(res["users"]) + " · online: " + Json.I(res["online"]) + " · phòng: " + Json.I(res["rooms"]) + " · báo cáo chưa xử lý: " + Json.I(res["reports"]) + " · bất thường: " + Json.I(res.GetValueOrDefault("anomalies")), "Accounts: " + Json.I(res["users"]) + " · online: " + Json.I(res["online"]) + " · rooms: " + Json.I(res["rooms"]) + " · open reports: " + Json.I(res["reports"])); }, e => adOut.text = T(e)), "sec", 20, 170, 52);
            Btn(r2, "Báo cáo", () => LoadReports(), "sec", 20, 160, 52);
            // bản 14: thông báo ở sảnh, sự kiện chuối, kết thúc mùa xếp hạng
            var r3 = New("r3", p.transform); HList(r3, 10, 0, TextAnchor.MiddleLeft); LE(r3, -1, 56);
            var adNews = Field(r3, L("thông báo ở sảnh (vd. Cuối tuần chuối x2!)", "lobby announcement"), 620, 52, false, 200);
            Btn(r3, L("Đăng thông báo", "Post"), () => Do("admin.announce", new JObj { ["text"] = adNews.text.Trim() }), "main", 20, 220, 52);
            Btn(r3, L("Gỡ", "Remove"), () => Do("admin.announce", new JObj { ["text"] = "" }), "sec", 20, 120, 52);
            var r4 = New("r4", p.transform); HList(r4, 10, 0, TextAnchor.MiddleLeft); LE(r4, -1, 56);
            Btn(r4, L("Chuối x2 · 48 giờ", "Bananas x2 · 48 h"), () => Do("admin.event", new JObj { ["mult"] = 2.0, ["hours"] = 48.0 }), "main", 18, 230, 52);
            Btn(r4, L("Chuối x1,5 · 24 giờ", "Bananas x1.5 · 24 h"), () => Do("admin.event", new JObj { ["mult"] = 1.5, ["hours"] = 24.0 }), "sec", 18, 240, 52);
            Btn(r4, L("Tắt sự kiện", "End event"), () => Do("admin.event", new JObj { ["mult"] = 1.0, ["hours"] = 0.0 }), "sec", 18, 180, 52);
            float seasonAsk = -100; Button seasonBtn = null;
            seasonBtn = Btn(r4, L("Kết thúc mùa", "End season"), () =>
            {
                // bấm hai lần trong 5 giây mới chạy: trao quà theo hạng cao nhất và hạ điểm mọi người về gần 1000
                if (Time.unscaledTime - seasonAsk > 5) { seasonAsk = Time.unscaledTime; adOut.color = Theme.Gold; adOut.text = L("Bấm Kết thúc mùa lần nữa trong 5 giây để xác nhận: trao quà theo hạng, hạ điểm mọi người về gần 1000.", "Press End season again within 5 s to confirm."); return; }
                seasonAsk = -100; Do("admin.season", new JObj { ["confirm"] = true });
            }, "red", 18, 200, 52);
            adOut = HeadTxt(p.transform, "", 22, Theme.Ink, TextAnchor.MiddleLeft); LE(adOut, -1, 34);
            var sv = New("scroll", p.transform); LE(sv, -1, -1, -1, 1);
            adList = Scroll(sv, out _); Fill((RectTransform)adList.parent); VList(adList, 6, 4); Fit(adList);
            var row = New("btns", p.transform); HList(row, 10, 0, TextAnchor.MiddleRight); LE(row, -1, 70);
            var sp = New("sp", row); LE(sp, -1, -1, 1);
            ImgBtn(row, "Xong", "Xong", () => Show("menu"), 186, 70);
        }
        void LoadReports()
        {
            Net.Req("admin.reports", new JObj(), res =>
            {
                Clear(adList); var l = Json.A(res.GetValueOrDefault("list"));
                if (l == null || l.Count == 0) { var t = Txt(adList, "Không có báo cáo nào chưa xử lý.", 18, Theme.Mut); LE(t, -1, 30); return; }
                foreach (var x in l)
                {
                    string line = x as string ?? ""; long id = 0; if (line.StartsWith("#")) long.TryParse(line.Substring(1).Split(' ')[0], out id);
                    var r = Img(adList, Theme.Card2, RoundS, "rep"); HList(r, 8, 8, TextAnchor.MiddleLeft); LE(r, -1, -1); Fit(r);
                    var t = Txt(r.transform, Esc(line), 16, Theme.Ink, TextAnchor.UpperLeft, false, "t", false); LE(t, 0, -1, 1);
                    Btn(r.transform, "Xong", () => Net.Req("admin.done", new JObj { ["id"] = id }, _ => LoadReports()), "sec", 16, 100, 40);
                }
            }, e => adOut.text = T(e));
        }
    }
}
