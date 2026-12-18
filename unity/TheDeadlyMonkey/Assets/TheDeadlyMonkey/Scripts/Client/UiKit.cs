// Bộ dựng giao diện bằng code (uGUI, chữ Text thường + phông DejaVu có đủ dấu tiếng Việt).
// Không cần prefab hay cảnh dựng sẵn: mở dự án là chạy.
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace TDM.Client
{
    // ảnh giao diện (StreamingAssets/ui/*.png) nạp một lần lúc mở game
    public static class UiArt
    {
        static readonly Dictionary<string, Sprite> S = new Dictionary<string, Sprite>();
        public static string Dir => Path.Combine(Application.streamingAssetsPath, "ui");
        public static Sprite Get(string rel) => rel != null && S.TryGetValue(rel, out var s) ? s : null;
        static readonly string[] BTN = { "Choi_icon", "Tu_do", "Cach_choi", "Cai_dat", "Thoat", "Xong", "Thap", "Vua", "Cao", "blank", "en_Play", "en_Wardrobe", "en_Help", "en_Settings", "en_Quit", "en_Done", "en_Low", "en_Medium", "en_High" };
        static readonly string[] TOUCH = { "attack", "jump", "pause", "roar", "run", "dash", "lunge", "grab", "fire", "peel", "use", "rip", "wave", "view", "spec", "chat", "voice", "hand2", "hand1", "release" };
        static readonly string[] PLANK = { "menu_choi", "menu_choi_online", "menu_tu_do", "menu_cach_choi", "menu_cai_dat", "menu_thoat", "pause_choi_tiep", "pause_cai_dat", "pause_cach_choi", "pause_ve_menu" };
        static IEnumerable<string> All()
        {
            yield return "logo.png"; yield return "cover.png";
            foreach (var b in BTN) foreach (var st in new[] { "normal", "hover", "pressed" }) yield return "btn/" + b + "_" + st + ".png";
            foreach (var b in new[] { "check_0", "check_1", "knob", "slider_0", "slider_100" }) yield return "btn/" + b + ".png";
            foreach (var a in new[] { "chien_thang", "defeat", "icon_chay_tron", "icon_lay_nhiem", "icon_song_sot", "lobby", "paused", "sanh_cho", "tam_dung" }) yield return "art/" + a + ".png";
            foreach (var b in PLANK) { yield return "plank/" + b + ".png"; yield return "plank/en_" + b + ".png"; }
            yield return "plank/panel_tam_dung.png";
            foreach (var f in TDM.Core.Catalog.Fur) foreach (var g in new[] { "gear", "hat", "plain", "scarf" }) yield return "shop/fur_" + f.id + "_" + g + ".png";
            foreach (var k in TDM.Core.Catalog.Skin) yield return "shop/skin_" + k.id + ".png";
            foreach (var w in new[] { "saw", "cleaver", "talons" }) yield return "shop/weap_" + w + ".png";
            if (Platform.Touch) // nút cảm ứng: chỉ bản điện thoại mới tải
            {
                yield return "touch/stick_base.png"; yield return "touch/stick_knob.png";
                foreach (var b in TOUCH) { yield return "touch/" + b + ".png"; if (b != "pause") yield return "touch/en_" + b + ".png"; }
            }
        }
        public static IEnumerator LoadAll()
        {
            foreach (var rel in All())
            {
                byte[] b = null; yield return ModelLib.Read(Path.Combine(Dir, rel), x => b = x);
                if (b == null) continue;
                var t = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                if (!t.LoadImage(b)) continue;
                t.wrapMode = TextureWrapMode.Clamp; t.filterMode = FilterMode.Bilinear; t.name = rel;
                S[rel] = Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(0.5f, 0.5f), 100);
            }
        }
        // nút ảnh theo ngôn ngữ (ảnh tiếng Anh có tên riêng)
        static readonly Dictionary<string, string> EN = new Dictionary<string, string>
        {
            ["Choi_icon"] = "en_Play", ["Tu_do"] = "en_Wardrobe", ["Cach_choi"] = "en_Help", ["Cai_dat"] = "en_Settings", ["Thoat"] = "en_Quit",
            ["Xong"] = "en_Done", ["Thap"] = "en_Low", ["Vua"] = "en_Medium", ["Cao"] = "en_High",
        };
        public static string Btn(string vi) => I18n.En && EN.TryGetValue(vi, out var e) ? e : vi;
        public static string Art(string vi, string en) => "art/" + (I18n.En ? en : vi) + ".png";
    }

    public static class Theme
    {
        public static readonly Color Ink = Cv.Hex(0xefe6d2), Mut = Cv.Hex(0xa59a86), Blood = Cv.Hex(0xb3141c), Blood2 = Cv.Hex(0xe2343c), Gold = Cv.Hex(0xffd23a),
            Card = new Color(0.10f, 0.085f, 0.085f, 0.96f), Card2 = new Color(1, 1, 1, 0.045f), Line = new Color(1, 1, 1, 0.08f), Glass = new Color(0.07f, 0.06f, 0.05f, 0.78f),
            Dim = new Color(0.015f, 0.015f, 0.025f, 0.86f), Green = Cv.Hex(0x5ad06e), Red = Cv.Hex(0xe5533d), Sec = new Color(1, 1, 1, 0.07f);
    }

    public static class UiKit
    {
        static Font f, fb; static Sprite round, roundS, circle;
        public static Font F => f ? f : (f = Resources.Load<Font>("fonts/DejaVuSans") ?? Font.CreateDynamicFontFromOSFont("Arial", 16));
        public static Font FB => fb ? fb : (fb = Resources.Load<Font>("fonts/DejaVuSans-Bold") ?? F);
        public static string T(string s) => I18n.T(s);
        public static string L(string vi, string en) => I18n.En ? en : vi; // chữ có số ghép vào, không qua từ điển

        // dải tối mờ dần sang phải (để chữ dễ đọc mà không có mép cứng)
        static Sprite fadeR;
        public static Sprite FadeR
        {
            get
            {
                if (fadeR) return fadeR;
                const int n = 256; var t = new Texture2D(n, 1, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
                var px = new Color[n];
                for (int x = 0; x < n; x++) { float u = x / (n - 1f); float a = u < 0.45f ? 1f : Mathf.SmoothStep(1f, 0f, (u - 0.45f) / 0.55f); px[x] = new Color(1, 1, 1, a); }
                t.SetPixels(px); t.Apply();
                return fadeR = Sprite.Create(t, new Rect(0, 0, n, 1), new Vector2(0.5f, 0.5f), 100);
            }
        }
        // ô bo góc (9 mảnh) vẽ bằng code
        static Sprite MakeRound(int r)
        {
            int n = r * 2 + 4; var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            var px = new Color[n * n];
            for (int y = 0; y < n; y++) for (int x = 0; x < n; x++)
                {
                    float cx = Mathf.Clamp(x + 0.5f, r, n - r), cy = Mathf.Clamp(y + 0.5f, r, n - r);
                    float d = Mathf.Sqrt((x + 0.5f - cx) * (x + 0.5f - cx) + (y + 0.5f - cy) * (y + 0.5f - cy));
                    px[y * n + x] = new Color(1, 1, 1, Mathf.Clamp01(r - d + 0.5f));
                }
            t.SetPixels(px); t.Apply();
            return Sprite.Create(t, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), 100, 0, SpriteMeshType.FullRect, new Vector4(r + 1, r + 1, r + 1, r + 1));
        }
        public static Sprite Round => round ? round : (round = MakeRound(14));
        public static Sprite RoundS => roundS ? roundS : (roundS = MakeRound(7));
        public static Sprite Circle => circle ? circle : (circle = MakeRound(32));

        public static RectTransform New(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform)); go.layer = 5;
            var rt = (RectTransform)go.transform; rt.SetParent(parent, false); return rt;
        }
        public static RectTransform Fill(RectTransform rt, float l = 0, float b = 0, float r = 0, float t = 0)
        {
            rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one; rt.offsetMin = new Vector2(l, b); rt.offsetMax = new Vector2(-r, -t); return rt;
        }
        // đặt theo điểm neo (ax, ay trong 0..1), kích thước w×h, lệch (x, y)
        public static RectTransform At(RectTransform rt, float ax, float ay, float w, float h, float x = 0, float y = 0, float px = -1, float py = -1)
        {
            rt.anchorMin = rt.anchorMax = new Vector2(ax, ay); rt.pivot = new Vector2(px < 0 ? ax : px, py < 0 ? ay : py);
            rt.sizeDelta = new Vector2(w, h); rt.anchoredPosition = new Vector2(x, y); return rt;
        }
        public static Image Img(Transform parent, Color c, Sprite s = null, string name = "img", bool ray = false)
        {
            var rt = New(name, parent); var im = rt.gameObject.AddComponent<Image>(); im.color = c; im.sprite = s; im.raycastTarget = ray;
            if (s == Round || s == RoundS || s == Circle) im.type = Image.Type.Sliced;
            return im;
        }
        public static Image Panel(Transform parent, string name = "panel", Color? c = null, bool redTop = true)
        {
            var im = Img(parent, c ?? Theme.Card, Round, name, true);
            var sh = im.gameObject.AddComponent<Shadow>(); sh.effectColor = new Color(0, 0, 0, 0.6f); sh.effectDistance = new Vector2(0, -8);
            if (redTop) { var top = Img(im.transform, Theme.Blood, RoundS, "top"); var r = top.rectTransform; r.anchorMin = new Vector2(0, 1); r.anchorMax = new Vector2(1, 1); r.pivot = new Vector2(0.5f, 1); r.sizeDelta = new Vector2(-16, 4); r.anchoredPosition = Vector2.zero; }
            return im;
        }
        public static Text Txt(Transform parent, string s, int size = 20, Color? c = null, TextAnchor a = TextAnchor.MiddleLeft, bool bold = false, string name = "text", bool translate = true)
        {
            var rt = New(name, parent); var t = rt.gameObject.AddComponent<Text>();
            t.font = bold ? FB : F; t.fontSize = size; t.color = c ?? Theme.Ink; t.alignment = a; t.text = translate ? T(s) : s; t.raycastTarget = false;
            t.horizontalOverflow = HorizontalWrapMode.Wrap; t.verticalOverflow = VerticalWrapMode.Overflow; t.supportRichText = true;
            return t;
        }
        public static Text Outline(Text t, float k = 1.5f, float a = 0.85f)
        {
            var o = t.gameObject.AddComponent<Shadow>(); o.effectColor = new Color(0, 0, 0, a); o.effectDistance = new Vector2(k, -k); return t;
        }
        public static LayoutElement LE(Component c, float pw = -1, float ph = -1, float fw = -1, float fh = -1, float mw = -1, float mh = -1)
        {
            if (!c.TryGetComponent<LayoutElement>(out var le)) le = c.gameObject.AddComponent<LayoutElement>();
            le.preferredWidth = pw; le.preferredHeight = ph; le.flexibleWidth = fw; le.flexibleHeight = fh; le.minWidth = mw; le.minHeight = mh; return le;
        }
        public static VerticalLayoutGroup VList(Component c, float space = 8, int pad = 0, TextAnchor a = TextAnchor.UpperLeft, bool ctrlW = true, bool ctrlH = true)
        {
            var g = c.gameObject.AddComponent<VerticalLayoutGroup>(); g.spacing = space; g.padding = new RectOffset(pad, pad, pad, pad); g.childAlignment = a;
            // luôn để nhóm điều khiển bề rộng: con dùng bề rộng LayoutElement, không giữ 100 px mặc định
            g.childControlWidth = true; g.childControlHeight = ctrlH; g.childForceExpandWidth = ctrlW; g.childForceExpandHeight = false; return g;
        }
        public static HorizontalLayoutGroup HList(Component c, float space = 8, int pad = 0, TextAnchor a = TextAnchor.MiddleLeft, bool expandW = false)
        {
            var g = c.gameObject.AddComponent<HorizontalLayoutGroup>(); g.spacing = space; g.padding = new RectOffset(pad, pad, pad, pad); g.childAlignment = a;
            g.childControlWidth = true; g.childControlHeight = true; g.childForceExpandWidth = expandW; g.childForceExpandHeight = false; return g;
        }
        public static ContentSizeFitter Fit(Component c, bool w = false, bool h = true)
        {
            var f = c.gameObject.AddComponent<ContentSizeFitter>();
            f.horizontalFit = w ? ContentSizeFitter.FitMode.PreferredSize : ContentSizeFitter.FitMode.Unconstrained;
            f.verticalFit = h ? ContentSizeFitter.FitMode.PreferredSize : ContentSizeFitter.FitMode.Unconstrained; return f;
        }

        public static Action OnClickSfx = () => Sfx.Play("click");
        // nút chữ: kind "main" (đỏ máu), "sec" (tối), "opt" (ô chọn), "red"
        public static Button Btn(Transform parent, string label, UnityAction onClick, string kind = "main", int size = 22, float w = -1, float h = 56, bool translate = true)
        {
            var bg = Img(parent, kind == "main" || kind == "red" ? Theme.Blood : kind == "opt" ? Theme.Card2 : Theme.Sec, RoundS, "btn:" + label, true);
            var b = bg.gameObject.AddComponent<Button>(); b.targetGraphic = bg;
            var cs = b.colors; cs.normalColor = Color.white; cs.highlightedColor = new Color(1.25f, 1.2f, 1.2f, 1); cs.pressedColor = new Color(0.75f, 0.7f, 0.7f, 1); cs.selectedColor = Color.white; cs.colorMultiplier = 1.2f; b.colors = cs;
            var t = Txt(bg.transform, label, size, Theme.Ink, TextAnchor.MiddleCenter, true, "label", translate); Fill(t.rectTransform, 14, 4, 14, 4);
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            if (onClick != null) b.onClick.AddListener(() => { OnClickSfx?.Invoke(); onClick(); });
            LE(bg, w, h);
            return b;
        }
        public static Text Label(Button b) => b.GetComponentInChildren<Text>();
        // nút bằng ảnh của bạn (ui/btn/<tên>_normal/hover/pressed.png); chưa có ảnh thì về nút chữ
        public static Button ImgBtn(Transform parent, string art, string fallback, UnityAction onClick, float w = 360, float h = 60)
        {
            string a = UiArt.Btn(art);
            var n = UiArt.Get("btn/" + a + "_normal.png");
            if (n == null) return Btn(parent, fallback, onClick, "main", 24, w, h);
            var im = Img(parent, Color.white, n, "ibtn:" + art, true); im.preserveAspect = true;
            var b = im.gameObject.AddComponent<Button>(); b.targetGraphic = im; b.transition = Selectable.Transition.SpriteSwap;
            b.spriteState = new SpriteState { highlightedSprite = UiArt.Get("btn/" + a + "_hover.png") ?? n, pressedSprite = UiArt.Get("btn/" + a + "_pressed.png") ?? n, selectedSprite = n };
            if (onClick != null) b.onClick.AddListener(() => { OnClickSfx?.Invoke(); onClick(); });
            LE(im, w, h); return b;
        }
        // nút tấm kim loại theo ảnh của bạn (ui/plank/<tên>.png, bản tiếng Anh en_<tên>.png). Chưa có ảnh thì về nút cũ.
        public static Button PlankBtn(Transform parent, string plank, string oldArt, string fallback, UnityAction onClick, float w = 470, float h = 82, string style = "main")
        {
            var sp = UiArt.Get("plank/" + (I18n.En ? "en_" : "") + plank + ".png") ?? UiArt.Get("plank/" + plank + ".png");
            if (sp == null) return oldArt != null ? ImgBtn(parent, oldArt, fallback, onClick, w, h) : Btn(parent, fallback, onClick, style, 24, w, h);
            var im = Img(parent, Color.white, sp, "plank:" + plank, true); im.preserveAspect = true;
            var b = im.gameObject.AddComponent<Button>(); b.targetGraphic = im; b.transition = Selectable.Transition.ColorTint;
            var cb = ColorBlock.defaultColorBlock; cb.normalColor = Color.white; cb.highlightedColor = new Color(1, 0.96f, 0.86f); cb.selectedColor = Color.white;
            cb.pressedColor = new Color(0.72f, 0.66f, 0.6f); cb.fadeDuration = 0.06f; b.colors = cb;
            im.gameObject.AddComponent<PressPop>();
            if (onClick != null) b.onClick.AddListener(() => { OnClickSfx?.Invoke(); onClick(); });
            LE(im, w, h); return b;
        }
        public static void SetOn(Button b, bool on)
        {
            var im = b.targetGraphic as Image; if (!im) return;
            if (im.sprite == RoundS) im.color = on ? Theme.Blood : Theme.Card2;
            if (!b.TryGetComponent<Outline>(out var ol)) ol = b.gameObject.AddComponent<Outline>(); ol.effectColor = on ? Theme.Gold : new Color(0, 0, 0, 0); ol.effectDistance = new Vector2(2, -2);
        }
        public static Slider Slider(Transform parent, float min, float max, float v, Action<float> on)
        {
            var rt = New("slider", parent); LE(rt, 330, 30);
            var bg = Img(rt, Color.white, UiArt.Get("btn/slider_0.png") ?? RoundS, "bg"); Fill(bg.rectTransform); if (bg.sprite == RoundS) bg.color = Theme.Sec;
            var fa = New("fill area", rt); Fill(fa, 0, 0, 0, 0);
            var fill = Img(fa, Color.white, UiArt.Get("btn/slider_100.png") ?? RoundS, "fill"); if (fill.sprite == RoundS) fill.color = Theme.Gold;
            fill.type = Image.Type.Filled; fill.fillMethod = Image.FillMethod.Horizontal; fill.fillOrigin = 0;
            Fill(fill.rectTransform);
            var ha = New("handle area", rt); Fill(ha, 12, 0, 12, 0);
            var kn = Img(ha, Color.white, UiArt.Get("btn/knob.png") ?? Circle, "knob", true); kn.rectTransform.sizeDelta = new Vector2(30, 30);
            var s = rt.gameObject.AddComponent<Slider>(); s.minValue = min; s.maxValue = max; s.handleRect = kn.rectTransform; s.targetGraphic = kn; s.direction = UnityEngine.UI.Slider.Direction.LeftToRight;
            s.value = v; fill.fillAmount = Mathf.InverseLerp(min, max, v);
            s.onValueChanged.AddListener(x => { fill.fillAmount = Mathf.InverseLerp(min, max, x); on?.Invoke(x); });
            return s;
        }
        public static Toggle Check(Transform parent, bool v, Action<bool> on)
        {
            var off = UiArt.Get("btn/check_0.png"); var onS = UiArt.Get("btn/check_1.png");
            var bg = Img(parent, off ? Color.white : Theme.Sec, off ?? RoundS, "check", true); LE(bg, 40, 40);
            var mk = Img(bg.transform, onS ? Color.white : Theme.Gold, onS ?? RoundS, "on"); Fill(mk.rectTransform, onS ? 0 : 8, onS ? 0 : 8, onS ? 0 : 8, onS ? 0 : 8);
            var tg = bg.gameObject.AddComponent<Toggle>(); tg.targetGraphic = bg; tg.graphic = mk; tg.isOn = v;
            tg.onValueChanged.AddListener(x => { OnClickSfx?.Invoke(); on?.Invoke(x); });
            return tg;
        }
        // khung cuộn dọc
        public static RectTransform Scroll(Transform parent, out ScrollRect sr)
        {
            var vp = Img(parent, new Color(0, 0, 0, 0.001f), null, "viewport", true); vp.gameObject.AddComponent<RectMask2D>();
            var content = New("content", vp.transform); content.anchorMin = new Vector2(0, 1); content.anchorMax = new Vector2(1, 1); content.pivot = new Vector2(0.5f, 1); content.sizeDelta = Vector2.zero;
            sr = vp.gameObject.AddComponent<ScrollRect>(); sr.content = content; sr.viewport = vp.rectTransform; sr.horizontal = false; sr.scrollSensitivity = 40; sr.movementType = ScrollRect.MovementType.Clamped;
            return content;
        }
        public static void Clear(Transform t) { for (int i = t.childCount - 1; i >= 0; i--) UnityEngine.Object.Destroy(t.GetChild(i).gameObject); }
        public static void Set(Text t, string s) { if (t && t.text != s) t.text = s; }
        public static void Show(Component c, bool on) { if (c && c.gameObject.activeSelf != on) c.gameObject.SetActive(on); }
        // chữ trong [ngoặc vuông] (phím) tô vàng
        public static string Keys(string s) => System.Text.RegularExpressions.Regex.Replace(s, @"\[([^\]]+)\]", "<color=#ffd23a><b>[$1]</b></color>");
        public static string Hex(Color c) => "#" + ColorUtility.ToHtmlStringRGB(c);

        public static void EnsureEventSystem()
        {
            if (EventSystem.current) return;
            var es = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule)); // StandaloneInputModule nhận cả chạm
            // ngưỡng kéo theo mật độ điểm ảnh: ngón tay chạm hơi xê dịch vẫn tính là bấm, không biến thành cuộn
            float dpi = Screen.dpi > 0 ? Screen.dpi : 96;
            es.GetComponent<EventSystem>().pixelDragThreshold = Mathf.Max(5, Mathf.RoundToInt(dpi / 160f * 10));
            UnityEngine.Object.DontDestroyOnLoad(es);
        }
    }
    // nút phóng to nhẹ khi rê chuột, nhún xuống khi bấm
    public class PressPop : MonoBehaviour, UnityEngine.EventSystems.IPointerEnterHandler, UnityEngine.EventSystems.IPointerExitHandler, UnityEngine.EventSystems.IPointerDownHandler, UnityEngine.EventSystems.IPointerUpHandler
    {
        float want = 1, cur = 1; bool over;
        public void OnPointerEnter(UnityEngine.EventSystems.PointerEventData e) { over = true; want = 1.04f; }
        public void OnPointerExit(UnityEngine.EventSystems.PointerEventData e) { over = false; want = 1; }
        public void OnPointerDown(UnityEngine.EventSystems.PointerEventData e) { want = 0.95f; }
        public void OnPointerUp(UnityEngine.EventSystems.PointerEventData e) { want = over ? 1.04f : 1; }
        void OnDisable() { want = cur = 1; over = false; transform.localScale = Vector3.one; }
        void Update() { if (Mathf.Abs(cur - want) < 0.001f) return; cur = Mathf.MoveTowards(cur, want, Time.unscaledDeltaTime * 1.2f); transform.localScale = new Vector3(cur, cur, 1); }
    }
}
