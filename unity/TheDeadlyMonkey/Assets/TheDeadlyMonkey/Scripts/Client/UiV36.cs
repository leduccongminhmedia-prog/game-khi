// Bản 36: màn Chơi offline theo bộ Offline UI Kit của bạn (một màn riêng thay cho bảng nhỏ cũ).
// Trái: tiêu đề, thẻ bản đồ có ảnh, vai, chế độ, thanh "Tuỳ chọn thêm". Phải: ảnh vai đang chọn, mô tả và nút BẮT ĐẦU.
// Ảnh ở Assets/StreamingAssets/ui/offline và ui/maps (Tools/giao_dien_moi/tao_giao_dien.py tạo ra). Chưa có ảnh thì vẫn dùng được, chỉ trơn hơn.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TDM.Core;
using static TDM.Client.UiKit;

namespace TDM.Client
{
    // vòng quay của màn chờ
    public class Spin : MonoBehaviour { public float speed = -300; void Update() { transform.Rotate(0, 0, speed * Time.unscaledDeltaTime); } }
    // bản 39: ảnh nền phóng to chậm (màn chờ, màn Chơi offline)
    public class SlowZoom : MonoBehaviour { public float t; void OnEnable() { t = 0; } void Update() { t += Time.unscaledDeltaTime; float k = 1.01f + 0.01f * Mathf.Sin(t * 0.12f); /* bản 39b: phóng nhẹ hơn cho ảnh nét */ transform.localScale = new Vector3(k, k, 1); } }
    // bản 39: thanh chờ chạy qua lại (không biết trước bao lâu)
    public class LoadBar : MonoBehaviour
    {
        public RectTransform seg; float t;
        void OnEnable() { t = 0; if (seg) { seg.anchorMin = new Vector2(0, 0); seg.anchorMax = new Vector2(0, 1); seg.offsetMin = seg.offsetMax = Vector2.zero; } }
        void Update() { t += Time.unscaledDeltaTime; if (!seg) return; float x = Mathf.Repeat(t * 0.55f, 1.35f) - 0.35f; seg.anchorMin = new Vector2(Mathf.Clamp01(x), 0); seg.anchorMax = new Vector2(Mathf.Clamp01(x + 0.35f), 1); seg.offsetMin = seg.offsetMax = Vector2.zero; }
    }

    public partial class Ui
    {
        static readonly Color KGold = Cv.Hex(0xFFCB43), KInk = Cv.Hex(0xF5EFE1), KBg = Cv.Hex(0x0B0A08);
        string offBack = "menu";
        readonly List<(string id, Image pic, Outline ring, GameObject tick)> offCards = new List<(string, Image, Outline, GameObject)>();
        readonly List<(string v, bool role, Image bg, Image ic, Text t)> offOpts = new List<(string, bool, Image, Image, Text)>();
        RawImage offHero3d; public static string OffRoleNow => offMode == "vuot" ? "cub" : offRole; RectTransform offGrid, offUw, offRoleRow, offRoleInfo; Image offMapPic; Text offMapName, offMapDesc; string offMapPicId; public static void ShotOffRole(string r) => offRole = r; public static void ShotOffMode(string m) => offMode = m;
        public void SetOffPortrait(Texture t) { if (!offHero3d || offHero3d.texture == t) return; offHero3d.texture = t; offHero3d.color = t ? Color.white : new Color(1, 1, 1, 0); }
        Image offHero; Text offHeroName, offHeroDesc, offSum; Image offMuteIc; Image offMapBg; string offMapBgId;

        // mở màn Chơi offline (từ menu chính hoặc màn đăng nhập)
        public void OfflineModal()
        {
            if (!scr.ContainsKey("offline")) return;
            if (cur != "offline") offBack = cur ?? "menu";
            Show("offline"); PaintOff();
        }
        public void CloseOffline() { CloseModal(); Show(offBack == "offline" ? "menu" : offBack); }

        void BuildOffline36()
        {
            var s = Scr("offline", false, 1860, 1000);
            // nền phủ cả vùng tai thỏ / thanh vuốt (tràn ra ngoài vùng an toàn), hạt nhiễu rất nhẹ như mẫu
            var bg = Img(s, KBg, null, "bg", true); Fill(bg.rectTransform, -700, -700, -700, -700);
            // bản 39: nền là ảnh map đang chọn (đổi ngay khi bấm thẻ map), phủ tối cho chữ dễ đọc
            var mh = New("mapBgHold", s); Fill(mh, -160, -160, -160, -160); // bản 39b: trước tràn 700 mỗi bên nên ảnh bị phóng ~1,8 lần (vỡ hạt); giờ chỉ tràn qua vùng tai thỏ mh.gameObject.AddComponent<RectMask2D>();
            offMapBg = Img(mh, Color.white, null, "mapBg"); offMapBg.color = new Color(1, 1, 1, 0); offMapBgId = null; // bản 43b: dựng lại màn thì vẽ lại nền (lần đầu mở bị nền đen)
            var mf = offMapBg.gameObject.AddComponent<AspectRatioFitter>(); mf.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent; mf.aspectRatio = 16f / 9f; offMapBg.gameObject.AddComponent<SlowZoom>();
            var md = Img(s, new Color(KBg.r, KBg.g, KBg.b, 0.42f), null, "mapDim"); Fill(md.rectTransform, -700, -700, -700, -700); md.raycastTarget = false;
            var ml = Img(s, new Color(KBg.r, KBg.g, KBg.b, 0.45f), FadeR, "mapDimL"); var mlr = ml.rectTransform; mlr.anchorMin = Vector2.zero; mlr.anchorMax = new Vector2(0.55f, 1); mlr.offsetMin = new Vector2(-700, -700); mlr.offsetMax = new Vector2(0, 700); ml.raycastTarget = false;
            // bản 39b: bỏ lớp hạt nhiễu (bạn muốn thay nền đen hạt bằng ảnh map; lớp hạt phủ lên ảnh trông như ảnh vỡ ô vuông)

            // ---- phải: ảnh vai (cao hết màn, rộng theo tỉ lệ 4:5), tên vai, mô tả, nút BẮT ĐẦU
            // bản 40: bỏ ảnh poster, thay bằng mô hình 3D con bạn đang mặc (GameRunner40 chụp vào ảnh trong suốt), không còn dải tối hai bên
            offHero = Img(s, new Color(0, 0, 0, 0), null, "hero"); offHero.raycastTarget = false; var hr = offHero.rectTransform;
            hr.anchorMin = new Vector2(1, 0); hr.anchorMax = new Vector2(1, 1); hr.pivot = new Vector2(1, 0.5f); hr.sizeDelta = new Vector2(860, 0);
            var asp = offHero.gameObject.AddComponent<AspectRatioFitter>(); asp.aspectMode = AspectRatioFitter.AspectMode.HeightControlsWidth; asp.aspectRatio = 0.8f;
            // mô hình đứng phía trên khối chữ (tên vai, mô tả, BẮT ĐẦU) ở chân màn; giữ đúng tỉ lệ 4:5 của ảnh chụp
            var hb = New("hero3dBox", offHero.transform); Fill(hb); hb.offsetMin = new Vector2(0, 425); /* bản 40b: mô hình đứng trên khối chữ, không bị tên vai / mô tả đè */ hb.offsetMax = new Vector2(0, -30);
            var h3 = New("hero3d", hb); offHero3d = h3.gameObject.AddComponent<RawImage>(); offHero3d.raycastTarget = false; offHero3d.color = new Color(1, 1, 1, 0);
            var h3f = h3.gameObject.AddComponent<AspectRatioFitter>(); h3f.aspectMode = AspectRatioFitter.AspectMode.FitInParent; h3f.aspectRatio = 0.8f;
            // vũng sáng mờ dưới chân cho mô hình không lơ lửng
            var pool = Img(offHero.transform, new Color(0, 0, 0, 0.5f), Circle, "shadow"); var pr = pool.rectTransform; pr.anchorMin = pr.anchorMax = new Vector2(0.5f, 0); pr.sizeDelta = new Vector2(380, 56); pr.anchoredPosition = new Vector2(0, 450); pool.raycastTarget = false; pool.transform.SetSiblingIndex(0);
            var foot = Img(offHero.transform, new Color(KBg.r, KBg.g, KBg.b, 0.6f), FadeUp, "foot"); var ftr = foot.rectTransform; ftr.anchorMin = Vector2.zero; ftr.anchorMax = new Vector2(1, 0.3f); ftr.offsetMin = ftr.offsetMax = Vector2.zero; foot.raycastTarget = false;
            var side = New("side", s); At(side, 1, 0, 640, 360, -70, 56, 1, 0); VList(side, 6, 0, TextAnchor.LowerCenter);
            var nameBox = New("nameBox", side); LE(nameBox, 640, 110);
            // ba vết cào đỏ chéo sau tên vai (như mẫu)
            for (int i = 0; i < 3; i++) { var sc = Img(nameBox, new Color(0.78f, 0.1f, 0.08f, 0.85f), null, "scratch"); var r = sc.rectTransform; r.anchorMin = r.anchorMax = new Vector2(0.5f, 0.5f); r.sizeDelta = new Vector2(420 - i * 60, 5); r.anchoredPosition = new Vector2(30 + i * 14, -6 + i * 13); r.localRotation = Quaternion.Euler(0, 0, 14); }
            offHeroName = Txt(nameBox, "", 92, KInk, TextAnchor.MiddleCenter, true, "name", false); offHeroName.font = FHead; Fill(offHeroName.rectTransform);
            var ns = offHeroName.gameObject.AddComponent<Shadow>(); ns.effectColor = new Color(0, 0, 0, 0.85f); ns.effectDistance = new Vector2(3, -4);
            offHeroDesc = Txt(side, "", 24, KInk, TextAnchor.UpperCenter, false, "desc", false); LE(offHeroDesc, 600, 96); offHeroDesc.resizeTextForBestFit = true; offHeroDesc.resizeTextMinSize = 17; offHeroDesc.resizeTextMaxSize = 24; offHeroDesc.verticalOverflow = VerticalWrapMode.Truncate; Outline(offHeroDesc, 2, 0.9f);
            var gap = New("gap", side); LE(gap, 10, 18);
            var act = UiArt.Get("offline/action.png");
            var go = Img(side, act ? Color.white : Theme.Gold, act ? act : RoundS, "start", true); if (act) { go.type = Image.Type.Sliced; go.pixelsPerUnitMultiplier = act.rect.height / 104f; } LE(go, 600, 104);
            var gb = go.gameObject.AddComponent<Button>(); gb.targetGraphic = go; go.gameObject.AddComponent<PressPop>();
            var gcb = ColorBlock.defaultColorBlock; gcb.normalColor = Color.white; gcb.highlightedColor = new Color(1, 0.95f, 0.85f); gcb.pressedColor = new Color(0.78f, 0.72f, 0.6f); gcb.selectedColor = Color.white; gb.colors = gcb;
            gb.onClick.AddListener(() => { OnClickSfx?.Invoke(); CloseModal(); R.StartTest(offMode, Prefs.map, offRole == "mon" ? "monster" : offRole == "cub" ? "monkey" : "random"); });
            var gt = Txt(go.transform, L("BẮT ĐẦU  »", "START  »"), 50, GoldInk, TextAnchor.MiddleCenter, true, "t", false); gt.font = FHead; Fill(gt.rectTransform);

            // góc trên phải: nút tắt / bật nhạc (nhãn tuổi chung của game nằm cạnh)
            var tr = New("tr", s); At(tr, 1, 1, 300, 64, -40, -34, 1, 1); HList(tr, 12, 0, TextAnchor.MiddleRight);
            var mb = SquareBtn(tr, null, 64, () => { Prefs.mus = Prefs.mus > 0.01f ? 0 : 0.6f; R.ApplyAudio(); R.PushSaveSoon(); PaintOff(); });
            offMuteIc = mb;

            // ---- trái: tiêu đề + các lựa chọn
            var col = New("col", s); At(col, 0, 1, 1060, 960, 80, -46, 0, 1); VList(col, 12, 0, TextAnchor.UpperLeft);
            var head = New("head", col); HList(head, 22, 0, TextAnchor.MiddleLeft); LE(head, 1060, 84);
            SquareBtn(head, "offline/back.png", 72, CloseOffline);
            var title = Txt(head, L("CHƠI <color=#FFCB43>OFFLINE</color>", "PLAY <color=#FFCB43>OFFLINE</color>"), 76, KInk, TextAnchor.MiddleLeft, true, "title", false); title.font = FHead; LE(title, -1, 84, 1);
            var sub = Txt(col, L("Chơi với bot · Không cần mạng · Không nhận chuối hay điểm", "Play with bots · No network needed · No bananas or points"), 22, Cv.Hex(0xB9B09E), TextAnchor.MiddleLeft, false, "sub", false); LE(sub, 1060, 32);

            SecHead(col, L("BẢN ĐỒ", "MAP"));
            // bản 43: mỗi chế độ một map (Sống sót: Noel, Trốn thoát: Mất Điện, Vượt nước: Undertow): một ảnh lớn đổi theo chế độ đang chọn
            offCards.Clear(); offOpts.Clear();
            offUw = UwCard(col); offGrid = offUw;

            SecHead(col, L("VAI CỦA BẠN", "YOUR ROLE"));
            var rr = New("roles", col); HList(rr, 14, 0, TextAnchor.MiddleLeft); LE(rr, 1060, 78); offRoleRow = rr;
            // bản 42: Vượt nước không chọn vai: ai cũng là khỉ con, quái do máy điều khiển
            {
                var ri = Img(col, new Color(0.11f, 0.1f, 0.08f, 0.92f), RoundS, "roleInfo"); ri.type = Image.Type.Sliced; LE(ri, 1060, 78); offRoleInfo = ri.rectTransform;
                var rol = ri.gameObject.AddComponent<Outline>(); rol.effectColor = new Color(1, 0.8f, 0.26f, 0.55f); rol.effectDistance = new Vector2(2, -2);
                var row = New("in", ri.transform); Fill(row, 22, 0, 22, 0); var hl = HList(row, 14, 0, TextAnchor.MiddleLeft); hl.childForceExpandWidth = false;
                var mk = UiArt.Get("offline/ic_monkey.png"); if (mk) { var mi = Img(row, KGold, mk, "ic"); mi.preserveAspect = true; LE(mi, 36, 36); }
                var t1 = Txt(row, L("Khỉ con", "Monkey cub"), 26, KGold, TextAnchor.MiddleLeft, true, "t", false); t1.font = FB; t1.horizontalOverflow = HorizontalWrapMode.Overflow; LE(t1, -1, 60);
                var t2 = Txt(row, L("Ai cũng là khỉ con. Hai quái dưới hồ do máy điều khiển.", "Everyone is a cub. The two lake monsters are bots."), 21, KInk, TextAnchor.MiddleLeft, false, "s", false); t2.horizontalOverflow = HorizontalWrapMode.Overflow; LE(t2, -1, 60, 1);
                ri.gameObject.SetActive(false);
            }
            OffOpt(rr, "", true, "random", L("Ngẫu nhiên", "Random"));
            OffOpt(rr, "mon", true, "hunter", L("Quái", "Monster"));
            OffOpt(rr, "cub", true, "monkey", L("Khỉ con", "Monkey cub"));

            SecHead(col, L("CHẾ ĐỘ", "MODE"));
            var mr = New("modes", col); HList(mr, 14, 0, TextAnchor.MiddleLeft); LE(mr, 1060, 78);
            foreach (var m in Catalog.Modes) OffOpt(mr, m.id, false, m.id == "thoat" ? "escape" : m.id == "vuot" ? "water" : "survive", L(m.name, m.nameEn));

            var g2 = New("gap", col); LE(g2, 10, 6);
            var ms = UiArt.Get("offline/more.png");
            var more = Img(col, ms ? Color.white : new Color(1, 1, 1, 0.05f), ms ? ms : RoundS, "more", true); if (ms) { more.type = Image.Type.Sliced; more.pixelsPerUnitMultiplier = ms.rect.height / 76f; } LE(more, 1060, 76);
            var mbt = more.gameObject.AddComponent<Button>(); mbt.targetGraphic = more;
            var mcb = ColorBlock.defaultColorBlock; mcb.normalColor = Color.white; mcb.highlightedColor = new Color(1.1f, 1.05f, 0.95f); mcb.pressedColor = new Color(0.8f, 0.76f, 0.7f); mcb.selectedColor = Color.white; mbt.colors = mcb;
            mbt.onClick.AddListener(() => { OnClickSfx?.Invoke(); OffMoreModal(); });
            var mrow = New("in", more.transform); Fill(mrow, 26, 0, 22, 0); HList(mrow, 16, 0, TextAnchor.MiddleLeft);
            var adj = UiArt.Get("offline/ic_adjust.png"); if (adj) { var ai2 = Img(mrow, KInk, adj, "ic"); ai2.preserveAspect = true; LE(ai2, 34, 34); }
            var mt = Txt(mrow, L("Tuỳ chọn thêm", "More options"), 24, KInk, TextAnchor.MiddleLeft, true, "t", false); mt.font = FB; LE(mt, -1, 50); mt.horizontalOverflow = HorizontalWrapMode.Overflow;
            var sep = Img(mrow, new Color(1, 1, 1, 0.2f), null, "sep"); LE(sep, 2, 30);
            offSum = Txt(mrow, "", 20, Cv.Hex(0xB9B09E), TextAnchor.MiddleLeft, false, "sum", false); LE(offSum, -1, 50, 1);
            var nx = UiArt.Get("offline/ic_next.png"); if (nx) { var ni = Img(mrow, KGold, nx, "next"); ni.preserveAspect = true; LE(ni, 30, 30); }
            PaintOff();
        }

        static void SecHead(Transform p, string s)
        {
            var t = Txt(p, "<color=#FFCB43>//</color>  " + s, 26, KInk, TextAnchor.LowerLeft, true, "sec", false); t.font = FHead; LE(t, 1060, 40);
        }
        // nút vuông tối (quay lại, tắt nhạc). icon = null: trả về ảnh biểu tượng để đổi sau
        Image SquareBtn(Transform p, string art, float size, Action click)
        {
            var sp = art != null ? UiArt.Get(art) : null;
            var im = Img(p, Color.white, sp ? sp : null, "sq", true); LE(im, size, size);
            Image icon = null;
            if (!sp)
            {
                im.color = Cv.Hex(0x23211C); im.sprite = RoundS; im.type = Image.Type.Sliced;
                var ol = im.gameObject.AddComponent<Outline>(); ol.effectColor = new Color(0.55f, 0.46f, 0.28f, 0.9f); ol.effectDistance = new Vector2(1.5f, -1.5f);
                icon = Img(im.transform, KInk, UiArt.Get("offline/ic_sound.png"), "ic"); icon.preserveAspect = true; Fill(icon.rectTransform, size * 0.24f, size * 0.24f, size * 0.24f, size * 0.24f);
                if (art != null) { icon.sprite = UiArt.Get("offline/ic_back.png"); if (!icon.sprite) { icon.enabled = false; var t = Txt(im.transform, "‹", 44, KInk, TextAnchor.MiddleCenter, true, "t", false); Fill(t.rectTransform); } }
            }
            var b = im.gameObject.AddComponent<Button>(); b.targetGraphic = im; im.gameObject.AddComponent<PressPop>();
            b.onClick.AddListener(() => { OnClickSfx?.Invoke(); click(); });
            return icon ?? im;
        }
        RectTransform UwCard(Transform col)
        {
            var frame = Img(col, Cv.Hex(0x1A1813), RoundS, "map:mode", false); LE(frame, 1060, 2 * 150 + 14); offMapPicId = null; // bản 43b: dựng lại màn thì vẽ lại ảnh map (lần đầu mở đang hiện nhầm Undertow)
            var ring = frame.gameObject.AddComponent<Outline>(); ring.effectDistance = new Vector2(3, -3); ring.effectColor = KGold;
            var mask = New("mask", frame.transform); Fill(mask, 3, 3, 3, 3); mask.gameObject.AddComponent<RectMask2D>();
            var pic = Img(mask, Color.white, UiArt.Get("maps/undertow_big.jpg") ?? UiArt.Get("maps/undertow.jpg"), "pic"); offMapPic = pic; var af = pic.gameObject.AddComponent<AspectRatioFitter>(); af.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent; af.aspectRatio = 16f / 9f;
            if (!pic.sprite) pic.color = new Color(0.08f, 0.16f, 0.17f, 1);
            var shade = Img(frame.transform, new Color(0, 0, 0, 0.75f), FadeUp, "shade"); var sr = shade.rectTransform; sr.anchorMin = new Vector2(0, 0); sr.anchorMax = new Vector2(1, 0.5f); sr.offsetMin = new Vector2(3, 3); sr.offsetMax = new Vector2(-3, 0);
            var t = Txt(frame.transform, "Undertow", 40, KInk, TextAnchor.LowerLeft, true, "t", false); t.font = FHead; offMapName = t; At(t.rectTransform, 0, 0, 900, 54, 22, 46, 0, 0); Outline(t, 2, 0.9f);
            var s = Txt(frame.transform, L("Bản đồ riêng của chế độ Vượt nước: hồ ngập dài 240 m, nhảy qua đá về đích.", "The Undertow map: a 240 m flooded lake, hop the stones to the finish."), 21, Cv.Hex(0xD9D0BC), TextAnchor.LowerLeft, false, "s", false); offMapDesc = s; At(s.rectTransform, 0, 0, 1000, 30, 22, 16, 0, 0);
            var tick = Img(frame.transform, KGold, RoundS, "tick"); At(tick.rectTransform, 1, 1, 38, 38, -6, -6, 1, 1);
            var ck = UiArt.Get("offline/ic_check.png"); if (ck) { var ci = Img(tick.transform, GoldInk, ck, "c"); ci.preserveAspect = true; Fill(ci.rectTransform, 6, 6, 6, 6); }
            return frame.rectTransform;
        }
        void MapCard(Transform p, string id, string name)
        {
            var frame = Img(p, Cv.Hex(0x1A1813), RoundS, "map:" + id, true);
            var b = frame.gameObject.AddComponent<Button>(); b.targetGraphic = frame; b.transition = Selectable.Transition.None; frame.gameObject.AddComponent<PressPop>();
            var ring = frame.gameObject.AddComponent<Outline>(); ring.effectDistance = new Vector2(3, -3);
            var pic = Img(frame.transform, Color.white, UiArt.Get("maps/" + id + ".jpg"), "pic"); Fill(pic.rectTransform, 3, 3, 3, 3);
            if (!pic.sprite) pic.color = new Color(0.2f, 0.19f, 0.16f, 1);
            var shade = Img(frame.transform, new Color(0, 0, 0, 0.75f), FadeUp, "shade"); var sr = shade.rectTransform; sr.anchorMin = new Vector2(0, 0); sr.anchorMax = new Vector2(1, 0.6f); sr.offsetMin = new Vector2(3, 3); sr.offsetMax = new Vector2(-3, 0);
            var row = New("lab", frame.transform); At(row, 0, 0, 330, 50, 16, 8, 0, 0); HList(row, 10, 0, TextAnchor.MiddleLeft);
            if (id == "rnd" && UiArt.Get("offline/ic_random.png")) { var ri = Img(row, KInk, UiArt.Get("offline/ic_random.png"), "ic"); ri.preserveAspect = true; LE(ri, 30, 30); }
            var t = Txt(row, name, 28, KInk, TextAnchor.MiddleLeft, true, "t", false); t.font = FHead; LE(t, -1, 50, 1); Outline(t, 2, 0.9f);
            // dấu ✓ vàng ở góc trên phải khi đang chọn
            var tick = Img(frame.transform, KGold, RoundS, "tick"); At(tick.rectTransform, 1, 1, 38, 38, -6, -6, 1, 1);
            var ck = UiArt.Get("offline/ic_check.png");
            if (ck) { var ci = Img(tick.transform, GoldInk, ck, "c"); ci.preserveAspect = true; Fill(ci.rectTransform, 6, 6, 6, 6); }
            else { var ct = Txt(tick.transform, "✓", 26, GoldInk, TextAnchor.MiddleCenter, true, "c", false); ct.font = FSym; Fill(ct.rectTransform); }
            b.onClick.AddListener(() => { OnClickSfx?.Invoke(); Prefs.map = id; R.PushSaveSoon(); PaintOff(); });
            offCards.Add((id, pic, ring, tick.gameObject));
        }
        void OffOpt(Transform p, string v, bool role, string icon, string label)
        {
            var off = UiArt.Get("lobby/opt_off.png");
            var bg = Img(p, off ? Color.white : Theme.Card2, off ? off : RoundS, "opt:" + v, true); bg.type = Image.Type.Sliced; if (off) bg.pixelsPerUnitMultiplier = off.rect.height / 78f; LE(bg, 344, 78);
            var b = bg.gameObject.AddComponent<Button>(); b.targetGraphic = bg; bg.gameObject.AddComponent<PressPop>();
            var cb = ColorBlock.defaultColorBlock; cb.normalColor = Color.white; cb.highlightedColor = new Color(1.1f, 1.05f, 0.95f); cb.pressedColor = new Color(0.8f, 0.76f, 0.7f); cb.selectedColor = Color.white; b.colors = cb;
            var row = New("in", bg.transform); Fill(row); HList(row, 14, 0, TextAnchor.MiddleCenter);
            Image ic = null; var isp = UiArt.Get("offline/ic_" + icon + ".png");
            if (isp) { ic = Img(row, KInk, isp, "ic"); ic.preserveAspect = true; LE(ic, 36, 36); }
            var t = Txt(row, label, 26, KInk, TextAnchor.MiddleCenter, true, "t", false); t.font = FB; t.horizontalOverflow = HorizontalWrapMode.Overflow; LE(t, -1, 60);
            b.onClick.AddListener(() => { OnClickSfx?.Invoke(); if (role) offRole = v; else offMode = v; PaintOff(); });
            offOpts.Add((v, role, bg, ic, t));
        }
        // dải tối từ dưới lên (chữ tên map dễ đọc trên ảnh)
        static Sprite fadeUp;
        static Sprite FadeUp
        {
            get
            {
                if (fadeUp) return fadeUp;
                const int n = 64; var t = new Texture2D(1, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
                for (int y = 0; y < n; y++) { float u = y / (n - 1f); t.SetPixel(0, y, new Color(1, 1, 1, (1 - u) * (1 - u))); }
                t.Apply(); return fadeUp = Sprite.Create(t, new Rect(0, 0, 1, n), new Vector2(0.5f, 0.5f), 100);
            }
        }

        string OffSum() => (GameRunner.offTraitor == 1 ? L("Có phản bội", "Traitor") : L("Không phản bội", "No traitor"))
            + (offMode == "song" ? " · " + (GameRunner.offMons == 2 ? L("2 quái", "2 monsters") : L("1 quái", "1 monster")) : "")
            + " · " + (string.IsNullOrEmpty(GameRunner.offChal) ? L("Thường", "Normal") : Game.ChallengeName(GameRunner.offChal, I18n.En));

        void PaintOff()
        {
            bool vu = offMode == "vuot"; string er = vu ? "cub" : offRole;
            if (offGrid) { offRoleRow.gameObject.SetActive(!vu); offRoleInfo.gameObject.SetActive(vu); }
            string map = MapData.ForMode(offMode);
            if (offMapPic && offMapPicId != map)
            {
                offMapPicId = map; var sp = UiArt.Get("maps/" + map + "_big.jpg") ?? UiArt.Get("maps/" + map + ".jpg"); offMapPic.sprite = sp; offMapPic.color = sp ? Color.white : new Color(0.08f, 0.16f, 0.17f, 1);
                offMapName.text = MapData.Name(map, I18n.En);
                offMapDesc.text = map == "undertow" ? L("Hồ ngập dài 240 m, nhảy qua đá về đích. Hai quái rình dưới nước.", "A 240 m flooded lake: hop the stones to the finish. Two monsters lurk in the water.")
                    : map == "blackout" ? L("Toà nhà mất điện: sửa trạm điện ở sàn trên để hai cổng mở. Quái bị nhốt trong lồng giữa sảnh.", "A building without power: repair the stations upstairs to open both gates. The monster starts caged in the hall.")
                    : L("Hội trường Giáng Sinh nhiều tầng. Không có lối thoát: trốn tới hết giờ.", "A multi-level Christmas hall. No way out: hide until time runs out.");
            }
            if (offMapBg && offMapBgId != map) { offMapBgId = map; var bs = UiArt.Get("maps/" + map + "_big.jpg") ?? UiArt.Get("maps/" + map + ".jpg"); offMapBg.sprite = bs; offMapBg.color = bs ? Color.white : new Color(1, 1, 1, 0); }
            foreach (var (id, pic, ring, tick) in offCards)
            {
                bool on = id == map;
                if (pic.sprite) pic.color = on ? Color.white : new Color(0.62f, 0.6f, 0.56f, 1);
                if (ring) ring.effectColor = on ? KGold : new Color(0.3f, 0.26f, 0.18f, 1);
                if (tick) tick.SetActive(on);
            }
            var a = UiArt.Get("lobby/opt_on.png"); var b = UiArt.Get("lobby/opt_off.png");
            foreach (var (v, role, bg, ic, t) in offOpts)
            {
                bool on = role ? v == offRole : v == offMode;
                if (a && b) bg.sprite = on ? a : b; else bg.color = on ? new Color(0.3f, 0.24f, 0.1f, 1) : Theme.Card2;
                t.color = on ? KGold : KInk; if (ic) ic.color = on ? KGold : KInk;
            }
            if (offHeroName) offHeroName.text = er == "mon" ? L("QUÁI KHỈ", "THE MONSTER") : er == "cub" ? L("KHỈ CON", "MONKEY CUB") : L("NGẪU NHIÊN", "RANDOM");
            if (offHeroDesc)
            {
                var md = Catalog.Mode(offMode);
                offHeroDesc.text = er == "mon"
                    ? (offMode == "thoat" ? L("Canh trạm điện và cổng, đừng để khỉ con chạy thoát.", "Guard the stations and gates, don't let the cubs escape.")
                        : offMode == "vuot" ? L("Đuổi theo khỉ con qua hồ. Khỉ nào rơi xuống nước quá lâu, bạn lao tới giết ngay.", "Chase the cubs across the lake. Any cub that stays in the water too long, you rush in for the kill.")
                        : L("Truy tìm và bắt hết khỉ con.", "Hunt down and catch every cub."))
                    : er == "cub" ? L(md.desc, md.descEn)
                    : L("Game chọn vai cho bạn khi vào trận.", "The game picks your role when the match starts.");
            }
            if (offSum) offSum.text = OffSum();
            if (offMuteIc) { var ms = UiArt.Get(Prefs.mus > 0.01f ? "offline/ic_sound.png" : "offline/ic_mute.png"); if (ms) offMuteIc.sprite = ms; }
        }

        // bản 40: bảng Tuỳ chọn thêm chuyển sang UiV40.cs (kiểu mới)

        // ---------------- bản 37: màn chờ: nền tối, ảnh map sắp vào, tên map, vòng quay, dòng trạng thái
        // bản 39: màn chờ làm lại: ảnh map lớn rõ nét phủ kín màn (phóng to chậm), tối dần xuống chân; tên map to ở góc trái dưới,
        // mẹo chơi, dòng trạng thái và thanh chờ chạy ngang (bỏ vòng quay có khấc đen và ảnh nhỏ bị kéo nhoè)
        Image loadPic; Text loadMap, loadTip; RectTransform loadSpin;
        static readonly string[] TIPS =
        {
            "Mẹo: quay mặt vào tường rồi bấm Nhảy để trèo.", "Mẹo: chui vào tủ khi bị đuổi, quái đi ngang sẽ không thấy.",
            "Mẹo: ném ghế, thùng trúng quái làm nó choáng một lúc.", "Mẹo: bạn bị tóm thì đồng đội đấm quái 3 phát để cứu.",
            "Mẹo: lên cầu thang có cửa dẫn vào cả một khu phía trên.", "Mẹo: tim đập nhanh và viền đỏ là quái đang ở gần.",
        };
        static readonly string[] TIPS_EN =
        {
            "Tip: face a wall and press Jump to climb.", "Tip: hide in a locker when chased, the monster walks right past.",
            "Tip: throw a chair or crate at the monster to stun it.", "Tip: if a friend is grabbed, punch the monster 3 times.",
            "Tip: the stairs lead through a door into a whole area upstairs.", "Tip: a fast heartbeat and red edges mean the monster is close.",
        };
        void BuildLoad37()
        {
            var s = Scr("load", false);
            var bg = Img(s, KBg, null, "bg", true); Fill(bg.rectTransform, -700, -700, -700, -700);
            var hold = New("picHold", s); Fill(hold, -700, -700, -700, -700); hold.gameObject.AddComponent<RectMask2D>();
            loadPic = Img(hold, Color.white, null, "pic"); loadPic.color = new Color(1, 1, 1, 0);
            var env = loadPic.gameObject.AddComponent<AspectRatioFitter>(); env.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent; env.aspectRatio = 16f / 9f; loadPic.gameObject.AddComponent<SlowZoom>();
            var dim = Img(s, new Color(KBg.r, KBg.g, KBg.b, 0.28f), null, "dim"); Fill(dim.rectTransform, -700, -700, -700, -700);
            var foot = Img(s, new Color(KBg.r, KBg.g, KBg.b, 0.94f), FadeUp, "foot"); var fr = foot.rectTransform; fr.anchorMin = Vector2.zero; fr.anchorMax = new Vector2(1, 0.62f); fr.offsetMin = new Vector2(-700, -700); fr.offsetMax = new Vector2(700, 0);
            var col = New("col", s); At(col, 0, 0, 1400, 300, 90, 150, 0, 0); VList(col, 4, 0, TextAnchor.LowerLeft);
            var kick = Txt(col, L("ĐANG VÀO TRẬN", "JOINING THE MATCH"), 24, KGold, TextAnchor.LowerLeft, true, "k", false); kick.font = FB; LE(kick, 1400, 34);
            loadMap = Txt(col, "", 120, KInk, TextAnchor.LowerLeft, true, "map", false); loadMap.font = FHead; LE(loadMap, 1400, 132); Outline(loadMap, 3, 0.9f);
            loadMap.horizontalOverflow = HorizontalWrapMode.Overflow;
            loadTip = Txt(col, "", 26, new Color(KInk.r, KInk.g, KInk.b, 0.8f), TextAnchor.UpperLeft, false, "tip", false); LE(loadTip, 1400, 40);
            // thanh chờ + trạng thái
            var barBg = Img(s, new Color(1, 1, 1, 0.12f), null, "bar"); var br = barBg.rectTransform; br.anchorMin = new Vector2(0, 0); br.anchorMax = new Vector2(1, 0); br.pivot = new Vector2(0.5f, 0); br.offsetMin = new Vector2(90, 84); br.offsetMax = new Vector2(-90, 90);
            var seg = Img(barBg.transform, KGold, null, "seg"); { var sr0 = seg.rectTransform; sr0.anchorMin = Vector2.zero; sr0.anchorMax = new Vector2(0.001f, 1); sr0.offsetMin = sr0.offsetMax = Vector2.zero; } // bản 43b: trước khung đầu là ô vuông vàng to
            barBg.gameObject.AddComponent<LoadBar>().seg = seg.rectTransform; loadSpin = barBg.rectTransform;
            loadT = Txt(s, "Đang tải…", 24, KInk, TextAnchor.MiddleRight, true, "t"); At(loadT.rectTransform, 1, 0, 900, 40, -90, 98, 1, 0);
        }
        // hiện màn chờ ngay (trước khi dựng map) để bấm Bắt đầu không bị khựng mà không thấy gì
        public void ShowLoading(string mapId)
        {
            if (loadPic) { var sp = UiArt.Get("maps/" + mapId + "_big.jpg") ?? UiArt.Get("maps/" + mapId + ".jpg"); loadPic.sprite = sp; loadPic.color = sp ? Color.white : new Color(1, 1, 1, 0); }
            if (loadMap) loadMap.text = MapData.Has(mapId) ? MapData.Name(mapId, I18n.En).ToUpperInvariant() : "";
            if (loadTip) { int k = UnityEngine.Random.Range(0, TIPS.Length); loadTip.text = I18n.En ? TIPS_EN[k] : TIPS[k]; }
            if (loadT) loadT.text = L("Đang vào trận…", "Joining the match…");
            Show("load");
        }

        // bản 37: dùng khi tự chụp màn hình kiểm tra (GameRunnerShots.cs)
        public void ShotShopTab(string tab) { shTab = tab; shSub = tab == "vk" ? "vkw" : "dau"; shSelK = null; RenderShop(); }
        public void ShotOffMore() => OffMoreModal();
    }
}
