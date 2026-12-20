// Bản 18: màn Đăng nhập và màn Cài đặt theo ảnh mẫu của bạn (bộ hình the_deadly_monkey_login_ui_pack và _settings_ui_pack).
// Hình đã thu nhỏ, bỏ dấu lấp lánh ở góc, gộp các tệp trùng: panel_login_frame = panel_settings_frame,
// btn_tab_active = btn_quality_selected, btn_tab_inactive = btn_quality_normal. Ảnh ở Assets/StreamingAssets/ui/lobby.
// PC và điện thoại dùng chung bố cục; chưa có ảnh thì tự rơi về kiểu cũ.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TDM.Core;
using static TDM.Client.UiKit;

namespace TDM.Client
{
    // công tắc bằng ảnh: tự đổi hình bật/tắt theo isOn (kể cả khi đặt bằng SetIsOnWithoutNotify)
    public class TogArt : MonoBehaviour
    {
        public Toggle t; public Image im; public Sprite on, off; bool last; bool init;
        void LateUpdate() { if (!t || !im) return; if (init && t.isOn == last) return; init = true; last = t.isOn; im.sprite = last ? on : off; }
    }
    // dải báo lỗi đỏ: hiện khi có lời nhắn, tự ẩn khi không có; chấm trạng thái máy chủ xanh / đỏ
    public class AcctWatch : MonoBehaviour
    {
        public Text msg, st, show; public RectTransform banner; public Image dot, bannerImg; public Image warn;
        void Update()
        {
            string m = msg ? msg.text : "", s = st ? st.text : "";
            bool good = msg && m.Length > 0 && msg.color == Theme.Green;
            string t = m.Length > 0 ? m : s;
            if (show && show.text != t) show.text = t;
            bool on = t.Length > 0;
            if (banner && banner.gameObject.activeSelf != on) banner.gameObject.SetActive(on);
            if (bannerImg) bannerImg.color = good ? new Color(0.55f, 0.8f, 0.6f, 1) : Color.white;
            if (warn) warn.enabled = !good;
            if (dot) dot.color = Net.ready ? Cv.Hex(0x22C55E) : Net.connecting ? Cv.Hex(0xEAB308) : Cv.Hex(0xEF4444);
        }
    }

    public partial class Ui
    {
        static bool Art18 => UiArt.Get("lobby/panel.png") != null;

        // ô chọn bằng ảnh (đỏ = đang chọn)
        static Button OptArt(Transform p, string label, int size, float w, float h, UnityEngine.Events.UnityAction onClick)
        {
            var sp = UiArt.Get("lobby/opt_off.png");
            if (!sp) return Btn(p, label, onClick, "opt", size, w, h, false);
            var im = Img(p, Color.white, sp, "opt", true); im.type = Image.Type.Sliced; im.pixelsPerUnitMultiplier = sp.rect.height / Mathf.Max(40, h); LE(im, w, h);
            var b = im.gameObject.AddComponent<Button>(); b.targetGraphic = im;
            var cb = ColorBlock.defaultColorBlock; cb.normalColor = Color.white; cb.highlightedColor = new Color(1, 0.92f, 0.85f); cb.pressedColor = new Color(0.75f, 0.7f, 0.65f); cb.selectedColor = Color.white; b.colors = cb;
            if (onClick != null) b.onClick.AddListener(() => { OnClickSfx?.Invoke(); onClick(); });
            var t = Txt(im.transform, label, size, Ash, TextAnchor.MiddleCenter, true, "t", false); Fill(t.rectTransform, 6, 2, 6, 2); t.font = FB; t.horizontalOverflow = HorizontalWrapMode.Overflow;
            return b;
        }
        // thanh trượt: rãnh tối, phần kéo đỏ, núm kim loại, số % bên phải
        static UnityEngine.UI.Slider ASlider(Transform p, float w, float min, float max, float v, System.Action<float> on, System.Func<float, string> label)
        {
            var row = New("asl", p); HList(row, 14, 0, TextAnchor.MiddleLeft); LE(row, w, 52);
            var rt = New("slider", row); LE(rt, w - 110, 44);
            var tr = UiArt.Get("lobby/sl_track.png"); var fl = UiArt.Get("lobby/sl_fill.png"); var kn = UiArt.Get("lobby/sl_knob.png");
            var bg = Img(rt, tr ? Color.white : new Color(0.08f, 0.09f, 0.1f, 1), tr ? tr : RoundS, "bg"); if (tr) bg.type = Image.Type.Sliced; At(bg.rectTransform, 0, 0.5f, 0, 22, 0, 0, 0, 0.5f); bg.rectTransform.anchorMax = new Vector2(1, 0.5f); bg.rectTransform.offsetMin = new Vector2(0, -11); bg.rectTransform.offsetMax = new Vector2(0, 11);
            var fa = New("fa", rt); fa.anchorMin = new Vector2(0, 0.5f); fa.anchorMax = new Vector2(1, 0.5f); fa.offsetMin = new Vector2(4, -9); fa.offsetMax = new Vector2(-4, 9);
            var fi = Img(fa, fl ? Color.white : Cv.Hex(0xB91C1C), fl ? fl : RoundS, "fill"); if (fl) fi.type = Image.Type.Sliced; fi.rectTransform.offsetMin = fi.rectTransform.offsetMax = Vector2.zero;
            // bản 20: Slider kéo núm theo chiều cao vùng núm → để vùng núm cao 0 (giữa thanh) thì núm giữ đúng 38x38, không bị kéo dài thành hình bầu dục
            var kb = Knob(rt, kn ? kn : Circle, 18, 38); if (!kn) kb.color = Cv.Hex(0x7A7F85);
            var sl = rt.gameObject.AddComponent<UnityEngine.UI.Slider>(); sl.fillRect = fi.rectTransform; sl.handleRect = kb.rectTransform; sl.targetGraphic = kb; sl.direction = UnityEngine.UI.Slider.Direction.LeftToRight;
            sl.minValue = min; sl.maxValue = max; sl.SetValueWithoutNotify(v);
            var pt = Txt(row, label(v), 24, Bone, TextAnchor.MiddleRight, false, "pct", false); LE(pt, 90, 44);
            sl.onValueChanged.AddListener(x => { pt.text = label(x); on(x); });
            return sl;
        }
        static Toggle AToggle(Transform p, bool v, System.Action<bool> on)
        {
            var a = UiArt.Get("lobby/tog_on.png"); var b = UiArt.Get("lobby/tog_off.png");
            if (!a || !b) return Check(p, v, on);
            var im = Img(p, Color.white, v ? a : b, "tog", true); im.preserveAspect = true; LE(im, 96, 48);
            var t = im.gameObject.AddComponent<Toggle>(); t.targetGraphic = im; t.transition = Selectable.Transition.None; t.SetIsOnWithoutNotify(v);
            t.onValueChanged.AddListener(x => { Sfx.Play("toggle"); on(x); });
            var ta = im.gameObject.AddComponent<TogArt>(); ta.t = t; ta.im = im; ta.on = a; ta.off = b;
            return t;
        }
        // một dòng: chữ bên trái, điều khiển bên phải
        static RectTransform SRow(Transform p, string label, float w, float h = 58)
        {
            var r = New("row", p); HList(r, 10, 0, TextAnchor.MiddleLeft); LE(r, w, h);
            var t = Txt(r, label, 24, Bone, TextAnchor.MiddleLeft, false, "l"); LE(t, -1, h, 1); t.font = F;
            return r;
        }
        static Text SLabel(Transform p, string s, float w) { var t = Txt(p, s, 24, Bone, TextAnchor.MiddleLeft, false, "l"); LE(t, w, 34); return t; }
        static Text SHead(Transform p, string s, float w) { var t = Txt(p, "<color=#FFCB43>|</color>  " + T(s).ToUpperInvariant(), 24, Cv.Hex(0xFFCB43), TextAnchor.MiddleLeft, true, "h", false); t.font = FHead; LE(t, w, 40); return t; }

        // ---------------- Cài đặt
        void BuildSettings18()
        {
            var s = Scr("settings", true, 1320, 900);
            var pan = UiArt.Get("lobby/panel.png");
            var p = Img(s, pan ? Color.white : Theme.Card, pan ? pan : Round, "panel", true); if (pan) p.type = Image.Type.Sliced; At(p.rectTransform, 0.5f, 0.5f, 1260, 860);
            // đầu bảng: CÀI ĐẶT + nút X
            var head = New("head", p.transform); head.anchorMin = new Vector2(0, 1); head.anchorMax = new Vector2(1, 1); head.pivot = new Vector2(0.5f, 1); head.offsetMin = new Vector2(44, -120); head.offsetMax = new Vector2(-40, -30);
            var ht = Txt(head, T("Cài đặt").ToUpperInvariant(), 60, Bone, TextAnchor.MiddleLeft, true, "title", false); ht.font = FHead; Fill(ht.rectTransform, 0, 0, 120, 0);
            var hs = ht.gameObject.AddComponent<Shadow>(); hs.effectColor = new Color(0, 0, 0, 0.8f); hs.effectDistance = new Vector2(3, -4);
            var xs = UiArt.Get("lobby/close.png");
            var xb = Img(head, xs ? Color.white : Theme.Card2, xs ? xs : RoundS, "x", true); At(xb.rectTransform, 1, 0.5f, 80, 80, 0, 0, 1, 0.5f);
            var xbb = xb.gameObject.AddComponent<Button>(); xbb.targetGraphic = xb; xbb.onClick.AddListener(() => { OnClickSfx?.Invoke(); CloseSettings18(); }); xb.gameObject.AddComponent<PressPop>();
            if (!xs) { var xt = Txt(xb.transform, "×", 50, Bone, TextAnchor.MiddleCenter, true, "x", false); Fill(xt.rectTransform); }
            var rule = Img(p.transform, new Color(0.55f, 0.45f, 0.26f, 0.7f), FadeC, "rule"); var rr = rule.rectTransform; rr.anchorMin = new Vector2(0, 1); rr.anchorMax = new Vector2(1, 1); rr.pivot = new Vector2(0.5f, 1); rr.offsetMin = new Vector2(30, -126); rr.offsetMax = new Vector2(-30, -123);
            // thân: cuộn được (phần Khác ở dưới cùng)
            var body = New("body", p.transform); body.anchorMin = Vector2.zero; body.anchorMax = Vector2.one; body.offsetMin = new Vector2(44, 40); body.offsetMax = new Vector2(-40, -140); // bản 38: nút XONG lên đầu bảng, thân dài tới đáy
            var c = Scroll(body, out _); Fill((RectTransform)c.parent); VList(c, 16, 0).padding = new RectOffset(0, 0, 0, 40); Fit(c); // bản 38: chừa dưới cùng để cuộn hết mục cuối lên trên nút XONG
            bool tch = Platform.Touch; const float CW = 540;
            var cols = New("cols", c); HList(cols, 60, 0, TextAnchor.UpperLeft); LE(cols, -1, -1);
            var L1 = New("l", cols); VList(L1, 10, 0, TextAnchor.UpperLeft); LE(L1, CW, -1); Fit(L1);
            var sep = Img(cols, new Color(1, 1, 1, 0.12f), null, "sep"); LE(sep, 2, 520);
            var R1 = New("r", cols); VList(R1, 10, 0, TextAnchor.UpperLeft); LE(R1, CW, -1); Fit(R1);
            System.Func<float, string> pct = x => Mathf.RoundToInt(x * 100) + "%";
            // cột trái: âm thanh & hình ảnh
            SHead(L1, "Âm thanh & hình ảnh", CW);
            SLabel(L1, T("Âm lượng"), CW); oVol = ASlider(L1, CW, 0, 1, Prefs.vol, v => { Prefs.vol = v; R.ApplyAudio(); }, pct);
            SLabel(L1, tch ? T("Nhạc nền") : T("Nhạc nền (M)"), CW); oMus = ASlider(L1, CW, 0, 1, Prefs.mus, v => { Prefs.mus = v; R.ApplyAudio(); }, pct);
            SLabel(L1, T("Chất lượng hình"), CW);
            var q = New("q", L1); HList(q, 6, 0, TextAnchor.MiddleLeft); LE(q, CW, 62); oQual.Clear();
            string[] qn = { "Thấp", "Vừa", "Cao", "Rất cao" };
            for (int i = 0; i < 4; i++) { int v = i; oQual.Add(OptArt(q, T(qn[i]), 23, (CW - 18) / 4, 60, () => { Prefs.qual = v; R.ApplyQuality(); RefreshSettings(); })); }
            oFp = AToggle(SRow(L1, tch ? T("Góc nhìn thứ nhất") : T("Góc nhìn thứ nhất (V)"), CW), Prefs.fp, v => Prefs.fp = v);
            SLabel(L1, T("Khung hình (FPS)"), CW);
            var fr = New("fps", L1); HList(fr, 6, 0, TextAnchor.MiddleLeft); LE(fr, CW, 54); oFps.Clear();
            foreach (var fv in FPSV) { int v = fv; oFps.Add(OptArt(fr, v == 0 ? T("Tự động") : v < 0 ? T("Tối đa") : v.ToString(), 19, v == 0 ? 118 : v < 0 ? 100 : 70, 52, () => { Prefs.fps = v; R.ApplyQuality(); RefreshSettings(); })); }
            oQualNote = Txt(L1, "", 17, Ash, TextAnchor.UpperLeft); LE(oQualNote, CW, 96); oQualNote.resizeTextForBestFit = true; oQualNote.resizeTextMinSize = 13; oQualNote.resizeTextMaxSize = 17; // bản 38: mô tả dài không bị cắt
            oShowFps = AToggle(SRow(L1, Platform.Mobile ? L("Hiện FPS và thời gian khung hình", "Show FPS and frame time") : L("Hiện FPS và thời gian khung hình (F3)", "Show FPS and frame time (F3)"), CW), Prefs.showFps, v => Prefs.showFps = v); // bản 24
            if (!Platform.Mobile) oFull = AToggle(SRow(L1, T("Toàn màn hình (F11)"), CW), Prefs.full, v => { Prefs.full = v; R.ApplyFull(); });
            // cột phải: điều khiển
            SHead(R1, "Điều khiển", CW);
            if (tch)
            {
                SLabel(R1, T("Độ nhạy vuốt nhìn"), CW); oTs = ASlider(R1, CW, 0.3f, 3, Prefs.tsens, v => Prefs.tsens = Mathf.Round(v * 10) / 10, x => Mathf.RoundToInt((x - 0.3f) / 2.7f * 100) + "%");
                SLabel(R1, L("Cỡ nút và chữ trong ván", "In-match button and text size"), CW); ASlider(R1, CW, 0.7f, 1.3f, Prefs.hud, v => { Prefs.hud = Mathf.Round(v * 20) / 20; ApplyLayout(); }, x => Mathf.RoundToInt(Mathf.Round(x * 20) / 20 * 100) + "%"); // bản 23
                oVib = AToggle(SRow(R1, T("Rung khi quái ở gần"), CW), Prefs.vib, v => Prefs.vib = v);
                oAim = AToggle(SRow(R1, T("Hỗ trợ nhắm khi tóm, chém"), CW), Prefs.aim, v => Prefs.aim = v);
            }
            else { SLabel(R1, T("Độ nhạy chuột"), CW); oSens = ASlider(R1, CW, 0.2f, 3, Prefs.sens, v => Prefs.sens = Mathf.Round(v * 10) / 10, x => (Mathf.Round(x * 10) / 10).ToString("0.0")); }
            oInv = AToggle(SRow(R1, T("Đảo chiều nhìn lên xuống"), CW), Prefs.inv, v => Prefs.inv = v);
            if (tch)
            {
                var g = New("gap", R1); LE(g, CW, 6);
                LBtn(R1, "btn_steel", L("Chỉnh vị trí, cỡ nút", "Move and resize buttons"), 26, CW, 68, () => OpenLayoutEditor(), "ic_gear");
            }
            oGore = AToggle(SRow(R1, T("Giảm máu me"), CW), Prefs.LowGore, v => { if (Prefs.GoreForced) { oGore.SetIsOnWithoutNotify(true); return; } Prefs.lowGore = v; Gore.I?.SetLow(Prefs.LowGore); });
            oGoreNote = Txt(R1, "", 17, Ash, TextAnchor.MiddleLeft); LE(oGoreNote, CW, 44);
            // phần Khác: ngôn ngữ, hướng dẫn, giấy phép, điều khoản, tài khoản, báo lỗi
            var k = New("khac", c); VList(k, 10, 0, TextAnchor.UpperLeft); LE(k, -1, -1);
            var kr = Img(k, new Color(1, 1, 1, 0.12f), null, "sep"); LE(kr, -1, 2);
            SHead(k, "Khác", 1100);
            var ln = SRow(k, T("Ngôn ngữ"), 1100); oLang.Clear();
            oLang.Add(OptArt(ln, "Tiếng Việt", 21, 190, 54, () => R.SetLang("vi")));
            oLang.Add(OptArt(ln, "English", 21, 190, 54, () => R.SetLang("en")));
            var r2 = New("r2", k); HList(r2, 12, 0, TextAnchor.MiddleLeft); LE(r2, -1, 60);
            LBtn(r2, "btn_steel", T("Chơi lại hướng dẫn"), 21, 260, 58, () => { Prefs.tut = false; R.PushSaveSoon(); Toast(T("Hướng dẫn sẽ hiện ở ván tới.")); });
            LBtn(r2, "btn_steel", T("Giấy phép mô hình"), 21, 250, 58, CreditsModal);
            LBtn(r2, "btn_steel", L("Điều khoản", "Terms"), 21, 200, 58, () => ShowTerms(true));
            LBtn(r2, "btn_steel", L("Email lấy lại mật khẩu", "Recovery email"), 21, 300, 58, EmailModal);
            var r3 = New("r3", k); HList(r3, 12, 0, TextAnchor.MiddleLeft); LE(r3, -1, 60);
            LBtn(r3, "btn_red", T("Xoá tài khoản"), 21, 240, 58, DeleteModal);
            oCrash = AToggle(SRow(k, T("Gửi báo lỗi tự động"), 1100), Prefs.crash, v => Prefs.crash = v);
            var cn = Txt(k, "Khi game gặp lỗi, gửi câu báo lỗi, bản game và loại máy về máy chủ để sửa. Không gửi gì khác.", 17, Ash, TextAnchor.MiddleLeft); LE(cn, -1, 26);
            var note = Txt(k, "Đã đăng nhập thì cài đặt lưu vào tài khoản. Chưa đăng nhập thì chỉ giữ tới khi tắt game.", 17, Ash, TextAnchor.MiddleLeft); LE(note, -1, 28);
            // XONG
            var done = LBtn(head, "btn_gold", T("Xong").ToUpperInvariant() + "  »", 30, 230, 72, CloseSettings18);
            At((RectTransform)done.transform, 1, 0.5f, 230, 72, -100, 0, 1, 0.5f); // bản 38: đặt cạnh nút X, không còn che mục cuối
            RefreshSettings();
        }
        void CloseSettings18() { R.PushSaveSoon(); Show(from == "pause" ? "pause" : from == "onl" ? "onl" : "menu"); }

        // ---------------- Đăng nhập
        RectTransform aErr; Text aErrT; Image aDot;
        InputField LField(Transform p, string icon, string ph, float w, float h, bool pass, int max, bool eye = false)
        {
            var sp = UiArt.Get("lobby/input.png");
            var bg = Img(p, sp ? Color.white : new Color(0, 0, 0, 0.45f), sp ? sp : RoundS, "field", true); if (sp) bg.type = Image.Type.Sliced; LE(bg, w, h);
            float left = 22;
            var ic = icon != null ? UiArt.Get("lobby/" + icon + ".png") : null;
            if (ic) { var ii = Img(bg.transform, Ash, ic, "ic"); ii.preserveAspect = true; ii.raycastTarget = false; At(ii.rectTransform, 0, 0.5f, 30, 30, 22, 0, 0, 0.5f); left = 66; }
            int fs = Mathf.Clamp(Mathf.RoundToInt(h * 0.4f), 18, 28);
            var t = Txt(bg.transform, "", fs, Bone, TextAnchor.MiddleLeft, false, "text", false); Fill(t.rectTransform, left, 4, eye ? 70 : 20, 4); t.supportRichText = false; t.horizontalOverflow = HorizontalWrapMode.Overflow;
            var phT = Txt(bg.transform, ph, fs, Ash, TextAnchor.MiddleLeft, false, "ph"); Fill(phT.rectTransform, left, 4, eye ? 70 : 20, 4);
            var f = bg.gameObject.AddComponent<SafeInputField>(); f.textComponent = t; f.placeholder = phT; f.targetGraphic = bg; f.characterLimit = max;
            if (pass) { f.contentType = InputField.ContentType.Password; f.asteriskChar = '•'; }
            if (eye)
            {
                var es = UiArt.Get("lobby/ic_eye.png");
                var eb = Img(bg.transform, es ? Ash : new Color(1, 1, 1, 0.3f), es ? es : Circle, "eye", true); eb.preserveAspect = true; At(eb.rectTransform, 1, 0.5f, 40, 40, -20, 0, 1, 0.5f);
                var ebb = eb.gameObject.AddComponent<Button>(); ebb.targetGraphic = eb; ebb.transition = Selectable.Transition.None;
                ebb.onClick.AddListener(() => { bool hid = f.contentType == InputField.ContentType.Password; f.contentType = hid ? InputField.ContentType.Standard : InputField.ContentType.Password; eb.color = hid ? Amber : Ash; f.ForceLabelUpdate(); });
            }
            return f;
        }
        void BuildAcct18()
        {
            var s = Scr("acct", false, 1400, 790);
            var shade = Img(s, new Color(0, 0, 0, 0.7f), FadeR, "shade"); shade.raycastTarget = false; var sr = shade.rectTransform; sr.anchorMin = Vector2.zero; sr.anchorMax = new Vector2(0.55f, 1); sr.offsetMin = sr.offsetMax = Vector2.zero;
            // thanh trên: MENU | Máy chủ (chấm trạng thái)
            var mb = LBtn(s, "btn_steel", "‹  MENU", 30, 200, 74, () => R.ToMenu()); At((RectTransform)mb.transform, 0, 1, 200, 74, 40, -28, 0, 1);
            mb.GetComponentInChildren<Text>().color = Amber; mb.GetComponent<HoverTint>().normal = Amber;
            var sb = LBtn(s, "btn_steel", L("Máy chủ", "Server"), 26, 220, 74, () => Msg(aMsg, Net.ready ? L("Đã kết nối máy chủ.", "Connected to the server.") : Net.connecting ? L("Đang kết nối máy chủ…", "Connecting…") : L("Chưa kết nối được máy chủ. Game sẽ tự thử lại.", "Can't reach the server. The game keeps retrying."), !Net.ready));
            At((RectTransform)sb.transform, 1, 1, 230, 74, -40, -28, 1, 1); // bản 18: chỉ báo trạng thái, không còn ô nhập địa chỉ (bản 19: sửa lỗi nút trôi giữa màn hình)
            var dotHolder = sb.transform.Find("in"); aDot = Img(dotHolder, Cv.Hex(0xEF4444), Circle, "dot"); LE(aDot, 18, 18);
            // bảng
            var pan = UiArt.Get("lobby/panel.png");
            var p = Img(s, pan ? Color.white : Theme.Card, pan ? pan : Round, "panel", true); if (pan) p.type = Image.Type.Sliced;
            At(p.rectTransform, 0, 0.5f, 620, 10, 70, -30, 0, 0.5f); VList(p, 10, 28, TextAnchor.UpperCenter); Fit(p); if (Platform.Touch) { p.rectTransform.localScale = new Vector3(0.86f, 0.86f, 1); p.rectTransform.anchoredPosition = new Vector2(70, -52); } // bản 38: điện thoại bảng nhỏ lại, không chạm nút MENU
            var tt = UiArt.Get("lobby/title_tdm.png");
            if (tt) { var ti = Img(p.transform, Color.white, tt, "title"); ti.preserveAspect = true; LE(ti, 520, 520f * tt.rect.height / tt.rect.width); }
            else { Kicker(p.transform, L("TÀI KHOẢN / BACKROOMS", "ACCOUNT / BACKROOMS"), 552); var t0 = Txt(p.transform, "THE DEADLY MONKEY", 52, Bone, TextAnchor.MiddleLeft, true, "title", false); t0.font = FHead; LE(t0, 552, 62); var rl = Img(p.transform, new Color(0.55f, 0.45f, 0.26f, 0.7f), null, "rule"); LE(rl, 552, 2); } // bản 37: đầu bảng theo bộ UI Only
            var tabsBg = Img(p.transform, new Color(0, 0, 0, 0), RoundS, "tabs"); LE(tabsBg, 552, 72); HList(tabsBg, 12, 4, TextAnchor.MiddleCenter);
            tLogin = OptArt(tabsBg.transform, T("Đăng nhập"), 24, 266, 62, () => ATab(true)); tReg = OptArt(tabsBg.transform, T("Tạo tài khoản"), 24, 266, 62, () => ATab(false));
            // đăng nhập
            aLogin = New("login", p.transform); VList(aLogin, 12, 0, TextAnchor.UpperCenter); LE(aLogin, 552, -1);
            lUser = LField(aLogin, "ic_user", T("Tên đăng nhập"), 552, 66, false, 16);
            lPass = LField(aLogin, "ic_lock", T("Mật khẩu"), 552, 66, true, 128, true);
            lPass.onEndEdit.AddListener(_ => { if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter)) DoLogin(); });
            // dải báo lỗi (dùng chung cho hai thẻ)
            var errS = UiArt.Get("lobby/err.png");
            var eImg = Img(p.transform, errS ? Color.white : new Color(0.5f, 0.08f, 0.08f, 0.9f), errS ? errS : RoundS, "err"); if (errS) eImg.type = Image.Type.Sliced; LE(eImg, 552, 52); aErr = eImg.rectTransform;
            HList(eImg, 10, 14, TextAnchor.MiddleCenter);
            var wS = UiArt.Get("lobby/ic_warn.png"); Image wI = null; if (wS) { wI = Img(eImg.transform, Color.white, wS, "w"); wI.preserveAspect = true; LE(wI, 26, 26); }
            aErrT = Txt(eImg.transform, "", 20, Bone, TextAnchor.MiddleCenter, false, "t", false); LE(aErrT, -1, 46); aErrT.horizontalOverflow = HorizontalWrapMode.Wrap;
            var aLogin2 = New("login2", p.transform); VList(aLogin2, 12, 0, TextAnchor.UpperCenter); LE(aLogin2, 552, -1);
            LBtn(aLogin2, "btn_gold", T("Đăng nhập").ToUpperInvariant(), 36, 552, 80, () => DoLogin());
            LBtn(aLogin2, "btn_steel", T("Chơi bằng tài khoản khách"), 26, 552, 66, GuestModal);
            // bản 19: hai liên kết nhỏ: Quên mật khẩu? · Chơi thử offline (không cần máy chủ)
            var lk = New("links", aLogin2); HList(lk, 40, 0, TextAnchor.MiddleCenter); LE(lk, 552, 40);
            void Link(string text, System.Action act)
            {
                var fg = Txt(lk, text, 24, Ash, TextAnchor.MiddleCenter, false, "lk", false); LE(fg, -1, 38); fg.raycastTarget = true; fg.horizontalOverflow = HorizontalWrapMode.Overflow;
                var ul = Img(fg.transform, new Color(0.63f, 0.63f, 0.67f, 0.6f), null, "u"); ul.rectTransform.anchorMin = new Vector2(0, 0); ul.rectTransform.anchorMax = new Vector2(1, 0); ul.rectTransform.sizeDelta = new Vector2(0, 1.5f); ul.rectTransform.anchoredPosition = new Vector2(0, 3); ul.raycastTarget = false;
                var fgb = fg.gameObject.AddComponent<Button>(); fgb.targetGraphic = fg; fgb.onClick.AddListener(() => { OnClickSfx?.Invoke(); act(); });
            }
            Link(T("Quên mật khẩu?"), ForgotModal);
            if (GameRunner.OfflineOk) Link(L("Chơi thử offline", "Offline test"), OfflineModal);
            // tạo tài khoản
            aReg = New("reg", p.transform); VList(aReg, 10, 0, TextAnchor.UpperCenter); LE(aReg, 552, -1);
            var ur = New("ur", aReg); HList(ur, 10, 0, TextAnchor.MiddleLeft); LE(ur, 552, 62); // bản 19: gộp hai ô một hàng cho vừa màn điện thoại
            rUser = LField(ur, "ic_user", T("Tên đăng nhập"), 271, 62, false, 16);
            rName = LField(ur, null, T("Tên hiển thị"), 271, 62, false, 20);
            var pr = New("pr", aReg); HList(pr, 10, 0, TextAnchor.MiddleLeft); LE(pr, 552, 62);
            rPass = LField(pr, "ic_lock", T("Mật khẩu (8+ ký tự)"), 271, 62, true, 128); rPass2 = LField(pr, null, T("Nhập lại mật khẩu"), 271, 62, true, 128);
            var dr = New("dr", aReg); HList(dr, 10, 0, TextAnchor.MiddleLeft); LE(dr, 552, 62);
            var dl = Txt(dr, T("Ngày sinh"), 22, Ash, TextAnchor.MiddleLeft, false, "dl"); LE(dl, 130, 58);
            rDay = LField(dr, null, I18n.En ? "Day" : "Ngày", 120, 62, false, 2); rMon = LField(dr, null, I18n.En ? "Month" : "Tháng", 130, 62, false, 2); rYear = LField(dr, null, I18n.En ? "Year" : "Năm", 142, 62, false, 4);
            foreach (var f in new[] { rDay, rMon, rYear }) f.contentType = InputField.ContentType.IntegerNumber;
            var dn = Txt(aReg, T("Ngày sinh chỉ để xác nhận tuổi, không ai khác thấy. Dưới 13 tuổi không tạo được tài khoản."), 18, Ash, TextAnchor.MiddleCenter, false, "dn"); LE(dn, 552, 40);
            aOptB = OptArt(aReg, L("+ Email và mã mời (không bắt buộc)", "+ Email and invite code (optional)"), 20, 552, 44, () => Show(aOpt, !aOpt.gameObject.activeSelf));
            aOpt = New("opt", aReg); VList(aOpt, 10, 0, TextAnchor.UpperCenter); LE(aOpt, 552, -1);
            rEmail = LField(aOpt, null, T("Email (chỉ để lấy lại mật khẩu)"), 552, 58, false, 254); rEmail.contentType = InputField.ContentType.EmailAddress;
            rRef = LField(aOpt, null, L("Mã mời: tên đăng nhập người mời bạn", "Invite code: who invited you"), 552, 58, false, 16);
            Show(aOpt, false);
            LBtn(aReg, "btn_gold", T("Tạo tài khoản").ToUpperInvariant(), 32, 552, 70, () => DoRegister());
            // chữ ẩn giữ lời nhắn và trạng thái (dải đỏ đọc từ đây)
            var hold = New("hold", p.transform); hold.gameObject.SetActive(false);
            aMsg = Txt(hold, "", 18, Theme.Green); aSt = Txt(hold, "", 18, Theme.Red);
            var w = p.gameObject.AddComponent<AcctWatch>(); w.msg = aMsg; w.st = aSt; w.show = aErrT; w.banner = aErr; w.bannerImg = eImg; w.dot = aDot; w.warn = wI;
            // đổi thẻ: ẩn/hiện nút của thẻ đăng nhập
            loginExtra = aLogin2;
            ATab(true);
        }

        // ---------------- Menu chính (bộ hình the_deadly_monkey_main_menu_ui_pack)
        Text mAge;
        void BuildMenu18()
        {
            var s = Scr("menu", false, 1400, 820);
            var shade = Img(s, new Color(0.055f, 0.05f, 0.04f, 0.92f), FadeR, "shade"); shade.raycastTarget = false; var sr = shade.rectTransform; sr.anchorMin = Vector2.zero; sr.anchorMax = new Vector2(0.55f, 1); sr.offsetMin = new Vector2(-700, -700); sr.offsetMax = new Vector2(0, 700); // tràn ra vùng tai thỏ
            // nhãn tuổi góc trên trái
            var ab = UiArt.Get("lobby/m_18.png");
            var age = Img(s, ab ? Color.white : new Color(0.08f, 0.09f, 0.1f, 0.9f), ab ? ab : RoundS, "age"); age.preserveAspect = true; age.raycastTarget = false; At(age.rectTransform, 1, 1, 58, 54, -36, -20, 1, 1); // bản 37: nhãn tuổi góc trên phải như mẫu (trước ở góc trái, đè lên dòng chữ đầu cột)
            mAge = Txt(age.transform, ab ? "" : Net.AgeLabel, 26, Bone, TextAnchor.MiddleCenter, true, "t", false); Fill(mAge.rectTransform); mAge.font = FHead; mAge.raycastTarget = false;
            if (ab) mAge = null;
            // thanh trên phải: Cấp, chuối, + Nạp
            var tr = LChip(s, 470, 74); At(tr.rectTransform, 1, 1, 470, 74, -36, -86, 1, 1); HList(tr, 12, 16, TextAnchor.MiddleRight); tr.raycastTarget = false;
            var lv = Txt(tr.transform, "", 26, Bone, TextAnchor.MiddleRight, true, "lv", false); lv.font = FHead; LE(lv, -1, 64, 1); lv.horizontalOverflow = HorizontalWrapMode.Overflow; walletTexts.Add(lv);
            if (UiArt.Get("nap/bar.png")) BananaBar(tr.transform, 220); // bản 24: thanh đếm chuối của bạn, "+" mở Nạp chuối
            else
            {
                var bn = UiArt.Get("hud/banana.png"); if (bn) { var bi = Img(tr.transform, Color.white, bn, "banana"); bi.preserveAspect = true; LE(bi, 40, 40); }
                var wt = Txt(tr.transform, "", 28, Amber, TextAnchor.MiddleLeft, true, "wallet", false); wt.font = FHead; LE(wt, 90, 64); wt.name = "wallet"; walletTexts.Add(wt);
                var np = UiArt.Get("lobby/m_nap.png");
                if (np) { var ni = Img(tr.transform, Color.white, np, "nap", true); ni.preserveAspect = true; LE(ni, 140, 52); var nb = ni.gameObject.AddComponent<Button>(); nb.targetGraphic = ni; nb.onClick.AddListener(() => { OnClickSfx?.Invoke(); Show("topup"); }); ni.gameObject.AddComponent<PressPop>(); }
                else Btn(tr.transform, "+ Nạp", () => Show("topup"), "main", 22, 130, 52);
            }
            // cột trái
            var col = New("col", s); At(col, 0, 0.5f, 620, 10, 70, -36, 0, 0.5f); VList(col, 12, 0, TextAnchor.UpperLeft); Fit(col);
            // bản 36: đầu cột theo bộ Main UI: dòng nhỏ có vạch vàng, tên game chữ đậm hai dòng, câu giới thiệu
            // bản 38: bỏ "LEVEL 0" (map Tầng 0 đã bỏ) và câu giới thiệu cũ; hai dòng tên game sát nhau
            Kicker(col, L("BACKROOMS / TRỐN THOÁT", "BACKROOMS / ESCAPE"), 600);
            var th = New("title", col); VList(th, -20, 0, TextAnchor.UpperLeft); LE(th, 600, 138); // bản 38: hai dòng tên game sát lại (chữ to có khoảng trống trên dòng)
            var t1 = Txt(th, "THE DEADLY", 66, Bone, TextAnchor.LowerLeft, true, "logo1", false); t1.font = FHead; LE(t1, 600, 62);
            var t2 = Txt(th, "MONKEY", 108, Bone, TextAnchor.UpperLeft, true, "logo2", false); t2.font = FHead; LE(t2, 600, 96);
            foreach (var tt in new[] { t1, t2 }) { tt.verticalOverflow = VerticalWrapMode.Overflow; var sh = tt.gameObject.AddComponent<Shadow>(); sh.effectColor = new Color(0, 0, 0, 0.7f); sh.effectDistance = new Vector2(3, -4); }
            var g = New("g", col); LE(g, 10, 4);
            System.Action onl = () => { from = "menu"; gateToHub = true; R.OpenOnline(); };
            ArtOrBtn(col, "m_online", "btn_red", L("CHƠI ONLINE", "PLAY ONLINE"), 40, 600, 108, onl, "ic_online");
            mPlayNote = Txt(col, "", 21, Ash, TextAnchor.MiddleCenter, false, "playnote", false); LE(mPlayNote, 600, 30);
            if (GameRunner.OfflineOk) ArtOrBtn(col, "m_offline", "btn_amber", L("CHƠI THỬ OFFLINE", "PLAY OFFLINE"), 36, 600, 108, OfflineModal, "ic_offline");
            var tiles = New("tiles", col); HList(tiles, 24, 0, TextAnchor.MiddleLeft); LE(tiles, 600, 152);
            MTile(tiles, "tu_do", L("Tủ đồ", "Wardrobe"), () => { shTab = "khi"; Show("shop"); });
            MTile(tiles, "cach_choi", L("Cách chơi", "How to play"), () => { from = "menu"; Show("help"); });
            MTile(tiles, "cai_dat", L("Cài đặt", "Settings"), () => { from = "menu"; Show("settings"); });
            // góc dưới phải: phiên bản; PC có nút Thoát; quản trị khi là admin
            var br = New("br", s); At(br, 1, 0, 700, 64, -36, 20, 1, 0); HList(br, 12, 0, TextAnchor.MiddleRight);
            mAdmin = LBtn(br, "btn_steel", T("Quản trị"), 20, 170, 56, () => Show("admin"));
            if (!Platform.Mobile) LBtn(br, "btn_steel", T("Thoát"), 20, 150, 56, () => R.Quit());
            mFoot = Txt(s, "", 17, Ash, TextAnchor.LowerLeft, false, "foot", false); At(mFoot.rectTransform, 0, 0, 900, 30, 36, 8, 0, 0);
        }
        // nút có chữ in sẵn trên ảnh (tiếng Việt); tiếng Anh dùng nút trơn có chữ
        void ArtOrBtn(Transform p, string art, string plain, string label, int size, float w, float h, System.Action onClick, string icon)
        {
            var sp = UiArt.Get("lobby/" + art + ".png");
            if (sp && !I18n.En)
            {
                var im = Img(p, Color.white, sp, art, true); im.preserveAspect = true; LE(im, w, h);
                var b = im.gameObject.AddComponent<Button>(); b.targetGraphic = im;
                var cb = ColorBlock.defaultColorBlock; cb.normalColor = Color.white; cb.highlightedColor = new Color(1, 0.95f, 0.85f); cb.pressedColor = new Color(0.75f, 0.7f, 0.65f); cb.selectedColor = Color.white; b.colors = cb;
                im.gameObject.AddComponent<PressPop>(); b.onClick.AddListener(() => { OnClickSfx?.Invoke(); onClick(); });
            }
            else LBtn(p, plain, label, size, w, h, () => onClick(), icon);
        }
        // bản 36: ô Tủ đồ / Cách chơi / Cài đặt theo bộ Main UI: tiếng Việt dùng ảnh có chữ, tiếng Anh dùng nền trơn + biểu tượng + chữ
        void MTile(Transform p, string key, string label, System.Action onClick)
        {
            var full = I18n.En ? null : UiArt.Get("lobby/tile_" + key + ".png");
            var sp = full ? full : UiArt.Get("lobby/tile.png");
            var im = Img(p, sp ? Color.white : ChipBg, sp ? sp : RoundS, "tile", true); if (sp && !full) im.type = Image.Type.Sliced; im.preserveAspect = full; LE(im, 184, 143);
            var b = im.gameObject.AddComponent<Button>(); b.targetGraphic = im; im.gameObject.AddComponent<PressPop>();
            var cb = ColorBlock.defaultColorBlock; cb.normalColor = Color.white; cb.highlightedColor = new Color(1, 0.94f, 0.8f); cb.pressedColor = new Color(0.75f, 0.7f, 0.65f); cb.selectedColor = Color.white; b.colors = cb;
            b.onClick.AddListener(() => { OnClickSfx?.Invoke(); onClick(); });
            if (full) return;
            var ic = Img(im.transform, Bone, UiArt.Get("lobby/ic_" + key + ".png"), "ic"); ic.preserveAspect = true; ic.raycastTarget = false; At(ic.rectTransform, 0.5f, 1, 46, 46, 0, -26, 0.5f, 1);
            var lab = Txt(im.transform, label, 23, Bone, TextAnchor.MiddleCenter, true, "l", false); lab.font = FB; lab.raycastTarget = false; At(lab.rectTransform, 0.5f, 0, 180, 34, 0, 22, 0.5f, 0);
            var ht = im.gameObject.AddComponent<HoverTint>(); ht.g = new Graphic[] { ic, lab }; ht.normal = Bone; ht.hot = Amber;
        }
        // dòng nhỏ chữ vàng có vạch đứng bên trái (đầu màn / đầu bảng theo bộ giao diện mới)
        static void Kicker(Transform p, string s, float w)
        {
            var r = New("kicker", p); HList(r, 12, 0, TextAnchor.MiddleLeft); LE(r, w, 34);
            var bar = Img(r, Cv.Hex(0xFFCB43), null, "bar"); LE(bar, 4, 30);
            var t = Txt(r, s, 20, Cv.Hex(0xFFCB43), TextAnchor.MiddleLeft, true, "t", false); t.font = FB; LE(t, -1, 30, 1);
        }
        RectTransform loginExtra;
    }
}
