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
        static readonly string[] KIT = { "plank_gold", "plank_steel", "plank_red" };
        static IEnumerable<string> All()
        {
            yield return "logo.png"; yield return "cover.png";
            // bản 37: bỏ hết ảnh giao diện cũ (btn/, art/, plank/, end/, role/, kit/frame + wall, khung Nạp chuối cũ): mọi màn vẽ theo bộ giao diện mới
            foreach (var k in KIT) yield return "kit/" + k + ".png"; // tấm nút trơn vàng / tối / đỏ (bộ giao diện mới)
            foreach (var f in TDM.Core.Catalog.Fur) foreach (var g in new[] { "gear", "hat", "plain", "scarf" }) yield return "shop/fur_" + f.id + "_" + g + ".png";
            foreach (var k in TDM.Core.Catalog.Skin) yield return "shop/skin_" + k.id + ".png";
            foreach (var w in TDM.Core.Catalog.Weap) if (w.id != "none") yield return "shop/weap_" + w.id + ".png"; yield return "shop/weap_talons.png"; // bản 36: ảnh mọi vũ khí
            yield return "hud/plate.png"; yield return "hud/map_frame.png"; yield return "hud/banana.png";
            // bản 17: bộ hình sảnh Chơi online của bạn (đã thu nhỏ, bỏ dấu lấp lánh ở góc)
            foreach (var e in new[] { "btn_red", "btn_steel", "tile", "ic_ban_be", "ic_danh_hieu", "ic_hop_mu", "ic_nhiem_vu", "ic_phong_cong_khai", "ic_qua_ngay", "ic_xep_hang",
                "panel", "opt_on", "opt_off", "input", "err", "ic_eye", "ic_lock", "ic_user", "ic_warn", "ic_gear", "close", "tog_on", "tog_off", "sl_fill", "sl_track", "sl_knob",
                "m_online", "m_offline", "m_18", "ic_cach_choi", "ic_cai_dat", "ic_tu_do" }) yield return "lobby/" + e + ".png"; // bản 18: bộ hình Cài đặt + Đăng nhập
            // bản 36: 4 bộ giao diện mới (Main UI, Offline UI Kit, UI Only, Settings UI). Tools/giao_dien_moi/tao_giao_dien.py tạo các ảnh này
            foreach (var e in new[] { "btn_gold", "btn_amber", "tile_tu_do", "tile_cach_choi", "tile_cai_dat", "ic_online", "ic_offline" }) yield return "lobby/" + e + ".png";
            yield return "kit2/card.png"; yield return "kit2/card_on.png";
            foreach (var e in new[] { "more", "action", "back", "grain", "ic_hunter", "ic_monkey", "ic_random", "ic_survive", "ic_infect", "ic_escape", "ic_water", "ic_adjust", "ic_play", "ic_next", "ic_back", "ic_check", "ic_sound", "ic_mute" }) yield return "offline/" + e + ".png";
            foreach (var e in new[] { "hunter", "survivor", "random" }) yield return "offline/" + e + ".jpg";
            foreach (var d in TDM.Core.MapData.All) yield return "maps/" + d.id + ".jpg"; yield return "maps/rnd.jpg"; foreach (var d in TDM.Core.MapData.All) yield return "maps/" + d.id + "_big.jpg"; yield return "maps/rnd_big.jpg"; // bản 39: ảnh nền lớn
            // bản 40: bộ hình Phòng chờ + Tuỳ chọn thêm (Tools/giao_dien_moi/tao_phong_cho.py)
            foreach (var e in new[] { "panel", "btn", "btn_hot", "btn_gold", "btn_red", "chip", "input", "tag", "member", "avatar", "mode", "mode_on", "slot", "dot", "dot_on", "mode_shade", "stripes", "titlebar",
                "ic_add", "ic_bolt", "ic_chat", "ic_check", "ic_claw", "ic_clock", "ic_copy", "ic_crown", "ic_door", "ic_key", "ic_leave", "ic_paw", "ic_pin", "ic_plus", "ic_send", "ic_shuffle", "ic_up", "ic_users", "ic_vote",
                "btn_bigred", "tile", "ic_back", "ic_book", "ic_box", "ic_calendar", "ic_camera", "ic_code", "ic_cross", "ic_cup", "ic_duel", "ic_event", "ic_gift", "ic_go", "ic_heart", "ic_lock", "ic_medal", "ic_pen", "ic_play", "ic_rank", "ic_refresh", "ic_star", "ic_task" }) yield return "room/" + e + ".png"; // bản 41: màn Chơi online + Hồ sơ
            foreach (var e in new[] { "bg", "mode_song", "mode_nhiem", "mode_thoat", "mode_vuot" }) yield return "room/" + e + ".jpg";
            foreach (var d in TDM.Core.MapData.Extra) { yield return "maps/" + d.id + ".jpg"; yield return "maps/" + d.id + "_big.jpg"; }
            yield return "maps/blackout.jpg"; yield return "maps/blackout_big.jpg"; // bản 43: map Mất Điện
            // bản 42: màn Nhận vai + bảng Người chơi (Tools/giao_dien_moi/tao_nhan_vai.js)
            foreach (var e in new[] { "band_cub", "band_mon", "frame_cub", "frame_mon", "fade", "ic_tram", "ic_key", "ic_gate", "ic_hunt", "ic_guard", "ic_pounce",
                "list_chip", "list_panel", "ic_pulse", "ic_chev", "oct", "oct_ring", "row_me", "row", "ic_users", "ic_claw", "ic_lock", "ic_door" }) yield return "r42/" + e + ".png";
            // bản 24: bộ hình Nạp chuối của bạn (khung, thẻ gói, thanh đếm chuối, hình chuối, nút X, nút Xong)
            foreach (var e in new[] { "bar", "ic_starter", "ic_small", "ic_medium", "ic_bunch", "ic_crate" }) yield return "nap/" + e + ".png";
            if (Platform.Touch) // nút cảm ứng: chỉ bản điện thoại mới tải
            {
                foreach (var b in TOUCH2) yield return "touch2/" + b + ".png";
            }
        }
        // bộ nút HUD kim loại (zip hud_vai_quai): ảnh chỉ có biểu tượng, chữ dưới nút do mã vẽ theo ngôn ngữ
        public static readonly string[] TOUCH2 = { "attack", "punch", "jump", "roar", "grab", "lunge", "run", "wave", "view", "pause", "stick_base", "stick_knob", "fire", "use", "release", "rip", "hand1", "hand2", "spec", "dash", "chat", "voice", "light", "smoke", "bandage", "hide", "ping", "skill_sense", "skill_invis", "skill_trap" }; // bản 18: 3 nút kỹ năng quái (vẽ cùng kiểu)
        // bản 43: đọc mọi ảnh song song, giải mã trên luồng chính theo ngân sách ~18 ms mỗi khung (trước: mỗi ảnh chờ một khung, ~6 giây)
        public static IEnumerator LoadAll(Action<float> prog = null)
        {
            var rels = new List<string>(All()); var paths = new List<string>(); string dir = Dir; foreach (var r in rels) paths.Add(Path.Combine(dir, r));
            var bulk = new BulkRead(paths); var sw = System.Diagnostics.Stopwatch.StartNew();
            for (int i = 0; i < rels.Count; i++)
            {
                while (!bulk.Ready(i)) { bulk.Pump(); prog?.Invoke(i / (float)rels.Count); yield return null; sw.Restart(); }
                if (sw.ElapsedMilliseconds > 18) { prog?.Invoke(i / (float)rels.Count); yield return null; sw.Restart(); }
                var rel = rels[i]; var b = bulk.data[i]; bulk.data[i] = null;
                if (b == null) continue;
                var t = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                if (!t.LoadImage(b)) continue;
                t.wrapMode = rel == "kit/wall.png" ? TextureWrapMode.Repeat : TextureWrapMode.Clamp; t.filterMode = FilterMode.Bilinear; t.name = rel;
                t.Apply(false, true); // bản 24: bỏ bản sao trong RAM (ảnh giao diện chỉ GPU đọc), đỡ ~nửa bộ nhớ ảnh trên điện thoại
                // ảnh cắt 9 mảnh: tấm nút giữ hai đầu có đinh tán, khung giữ bốn góc
                var bd = Border(rel);
                S[rel] = Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(0.5f, 0.5f), 100, 0, SpriteMeshType.FullRect, bd);
            }
        }
        // ảnh cắt 9 mảnh: giữ nguyên viền, góc, đinh tán; chỉ kéo phần giữa (trái, dưới, phải, trên; đơn vị điểm ảnh của ảnh)
        static Vector4 Border(string rel)
        {
            switch (rel)
            {
                case "kit/plank_gold.png": case "kit/plank_steel.png": case "kit/plank_red.png": case "lobby/btn_gold.png": case "lobby/btn_steel.png": return new Vector4(40, 28, 40, 28);
                case "lobby/btn_red.png": case "lobby/btn_amber.png": return new Vector4(64, 44, 64, 44);
                case "kit/frame.png": return new Vector4(60, 60, 60, 60);
                case "btn/slider_0.png": return new Vector4(100, 0, 100, 0);
                case "role/notice.png": return new Vector4(60, 40, 60, 40);
                case "hud/plate.png": case "hud/map_frame.png": return new Vector4(40, 40, 40, 40);
                case "lobby/tile.png": return new Vector4(44, 44, 44, 44);
                case "lobby/panel.png": return new Vector4(40, 40, 40, 40);
                case "lobby/opt_on.png": case "lobby/opt_off.png": return new Vector4(36, 36, 64, 56);
                case "lobby/input.png": return new Vector4(20, 20, 20, 20);
                case "lobby/err.png": return new Vector4(18, 18, 18, 18);
                case "lobby/sl_track.png": return new Vector4(12, 0, 12, 0);
                case "lobby/sl_fill.png": return new Vector4(9, 0, 9, 0);
                case "kit2/card.png": case "kit2/card_on.png": return new Vector4(20, 20, 20, 20);
                case "offline/more.png": return new Vector4(60, 40, 120, 40);
                case "offline/action.png": return new Vector4(90, 40, 90, 40);
                case "room/panel.png": return new Vector4(16, 16, 16, 16);
                case "room/btn_bigred.png": case "room/tile.png": case "room/btn.png": case "room/btn_hot.png": case "room/btn_gold.png": case "room/btn_red.png": case "room/chip.png": case "room/input.png": case "room/avatar.png": return new Vector4(10, 10, 10, 10);
                case "room/member.png": return new Vector4(12, 10, 10, 10);
                case "room/tag.png": return new Vector4(8, 8, 8, 8);
                case "room/mode.png": case "room/mode_on.png": return new Vector4(8, 8, 8, 8);
                case "room/slot.png": return new Vector4(7, 7, 7, 7);
                case "r42/list_panel.png": return new Vector4(110, 26, 26, 84); // 2x: góc cắt + vạch vàng trên trái, góc cắt dưới phải
                case "r42/row_me.png": case "r42/row.png": return new Vector4(8, 8, 8, 8);
            }
            return rel.StartsWith("nap/card_") ? new Vector4(40, 40, 40, 40) : Vector4.zero;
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
            Card = new Color(0.10f, 0.085f, 0.085f, 0.96f), Card2 = new Color(0, 0, 0, 0.34f), Line = new Color(1, 1, 1, 0.08f), Glass = new Color(0.07f, 0.06f, 0.05f, 0.78f),
            Dim = new Color(0.015f, 0.015f, 0.025f, 0.86f), Green = Cv.Hex(0x5ad06e), Red = Cv.Hex(0xe5533d), Sec = new Color(1, 1, 1, 0.07f);
    }

    public static class UiKit
    {
        static Font f, fb, fd; static Sprite round, roundS, circle;
        // bản 13: chữ thường Barlow (dễ đọc, đủ dấu tiếng Việt), tiêu đề và nút Saira Stencil One (kiểu chữ khắc khuôn công nghiệp). Đều giấy phép OFL.
        static Font Load(params string[] names) { foreach (var n in names) { var x = Resources.Load<Font>("fonts/" + n); if (x) return x; } return null; }
        public static Font F => f ? f : (f = Load("Barlow-Medium", "DejaVuSans") ?? Font.CreateDynamicFontFromOSFont("Arial", 16));
        public static Font FB => fb ? fb : (fb = Load("Barlow-Bold", "DejaVuSans-Bold") ?? F);
        static Font fs; public static Font FSym => fs ? fs : (fs = Load("DejaVuSans-Bold", "DejaVuSans") ?? FB); // bản 25: ▲ ▼ ► ★ ✓: Barlow / Saira / Anton không có các ký hiệu này
        public static Font FDisp => fd ? fd : (fd = Load("SairaStencilOne-Regular") ?? FB);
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
        // dải mờ hai đầu (gạch dưới tiêu đề)
        static Sprite fadeC;
        public static Sprite FadeC
        {
            get
            {
                if (fadeC) return fadeC;
                const int n = 256; var t = new Texture2D(n, 1, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
                var px = new Color[n];
                for (int x = 0; x < n; x++) { float u = Mathf.Abs(x / (n - 1f) * 2 - 1); px[x] = new Color(1, 1, 1, Mathf.SmoothStep(1, 0, u)); }
                t.SetPixels(px); t.Apply();
                return fadeC = Sprite.Create(t, new Rect(0, 0, n, 1), new Vector2(0.5f, 0.5f), 100);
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
        // khung sắt gỉ + giấy dán tường Backrooms tối (cùng kiểu bảng tạm dừng của bạn); tint: tô màu nền (vd. thẻ đang chọn)
        public static bool HasKit => UiArt.Get("kit/frame.png") != null && UiArt.Get("kit/wall.png") != null;
        // bản 36: khung tối viền vàng có đinh tán (bộ Cài đặt / Tủ đồ). Có tint = ô đang chọn: thẻ viền vàng sáng
        public static bool HasKit2 => UiArt.Get("lobby/panel.png") != null && UiArt.Get("kit2/card.png") != null;
        public static Image ArtPanel(Transform parent, string name = "panel", Color? tint = null)
        {
            if (HasKit2)
            {
                bool card = name == "item" || name.StartsWith("card-"); // thẻ trong lưới (Tủ đồ, chọn chế độ); còn lại là bảng lớn
                var sp = UiArt.Get(!card ? "lobby/panel.png" : tint != null ? "kit2/card_on.png" : "kit2/card.png");
                var pm = Img(parent, Color.white, sp, name, true); pm.type = Image.Type.Sliced;
                var ps = pm.gameObject.AddComponent<Shadow>(); ps.effectColor = new Color(0, 0, 0, 0.65f); ps.effectDistance = new Vector2(0, -8);
                New("frame2", pm.transform).gameObject.AddComponent<LayoutElement>().ignoreLayout = true; // dấu để chừa lề viền
                return pm;
            }
            if (!HasKit) return Panel(parent, name, Theme.Card, true);
            var im = Img(parent, tint ?? new Color(0.36f, 0.35f, 0.33f, 1), UiArt.Get("kit/wall.png"), name, true); im.type = Image.Type.Tiled;
            var sh = im.gameObject.AddComponent<Shadow>(); sh.effectColor = new Color(0, 0, 0, 0.7f); sh.effectDistance = new Vector2(0, -10);
            var fr = Img(im.transform, Color.white, UiArt.Get("kit/frame.png"), "frame"); fr.type = Image.Type.Sliced; fr.pixelsPerUnitMultiplier = 1.5f;
            Fill(fr.rectTransform, -4, -4, -4, -4); fr.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            return im;
        }
        static bool IsArt(Component c) => c.transform.Find("frame") != null;
        static int ArtPad(Component c) => c.transform.Find("frame") != null ? 26 : c.transform.Find("frame2") != null ? 10 : 0;
        public static Image Panel(Transform parent, string name = "panel", Color? c = null, bool redTop = true)
        {
            if (c == null && (HasKit || HasKit2)) return ArtPanel(parent, name);
            var im = Img(parent, c ?? Theme.Card, Round, name, true);
            var sh = im.gameObject.AddComponent<Shadow>(); sh.effectColor = new Color(0, 0, 0, 0.6f); sh.effectDistance = new Vector2(0, -8);
            if (redTop) { var top = Img(im.transform, Theme.Blood, RoundS, "top"); top.gameObject.AddComponent<LayoutElement>().ignoreLayout = true; var r = top.rectTransform; r.anchorMin = new Vector2(0, 1); r.anchorMax = new Vector2(1, 1); r.pivot = new Vector2(0.5f, 1); r.sizeDelta = new Vector2(-16, 4); r.anchoredPosition = Vector2.zero; }
            return im;
        }
        public static Text Txt(Transform parent, string s, int size = 20, Color? c = null, TextAnchor a = TextAnchor.MiddleLeft, bool bold = false, string name = "text", bool translate = true)
        {
            var rt = New(name, parent); var t = rt.gameObject.AddComponent<Text>();
            if (Platform.Mobile && size < 17) size = 17; // bản 19: điện thoại không có chữ nhỏ hơn 17 (dễ đọc mà không quá to)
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
            le.preferredWidth = pw < 0 && fw > 0 ? 0 : pw; le.preferredHeight = ph; le.flexibleWidth = fw; le.flexibleHeight = fh; le.minWidth = mw; le.minHeight = mh; return le;
        }
        public static VerticalLayoutGroup VList(Component c, float space = 8, int pad = 0, TextAnchor a = TextAnchor.UpperLeft, bool ctrlW = true, bool ctrlH = true)
        {
            pad += ArtPad(c); // chừa viền khung
            var g = c.gameObject.AddComponent<VerticalLayoutGroup>(); g.spacing = space; g.padding = new RectOffset(pad, pad, pad, pad); g.childAlignment = a;
            // luôn để nhóm điều khiển bề rộng: con dùng bề rộng LayoutElement, không giữ 100 px mặc định
            g.childControlWidth = true; g.childControlHeight = ctrlH; g.childForceExpandWidth = ctrlW; g.childForceExpandHeight = false; return g;
        }
        public static HorizontalLayoutGroup HList(Component c, float space = 8, int pad = 0, TextAnchor a = TextAnchor.MiddleLeft, bool expandW = false)
        {
            pad += ArtPad(c);
            var g = c.gameObject.AddComponent<HorizontalLayoutGroup>(); g.spacing = space; g.padding = new RectOffset(pad, pad, pad, pad); g.childAlignment = a;
            g.childControlWidth = true; g.childControlHeight = true; g.childForceExpandWidth = expandW; g.childForceExpandHeight = false; return g;
        }
        // bản 34: xoá ô nhập an toàn: đưa con trỏ / vùng chọn về 0 trước khi InputField vẽ lại (tránh lỗi "Index and length must refer to a location within the string")
        public static void Clear(this InputField f)
        {
            if (!f) return;
            f.selectionAnchorPosition = f.selectionFocusPosition = 0; f.caretPosition = 0; f.text = "";
            f.caretPosition = 0; f.selectionAnchorPosition = f.selectionFocusPosition = 0; f.ForceLabelUpdate();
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
            var ps = PlankSprite(kind);
            var bg = ps != null ? Img(parent, Color.white, ps, "btn:" + label, true) : Img(parent, kind == "main" || kind == "red" ? Theme.Blood : kind == "opt" ? Theme.Card2 : Theme.Sec, RoundS, "btn:" + label, true);
            if (ps != null) { bg.type = Image.Type.Sliced; bg.pixelsPerUnitMultiplier = ps.rect.height / Mathf.Max(30, h); bg.gameObject.AddComponent<PressPop>(); }
            var b = bg.gameObject.AddComponent<Button>(); b.targetGraphic = bg;
            var cs = b.colors; cs.normalColor = Color.white; cs.highlightedColor = new Color(1.25f, 1.2f, 1.2f, 1); cs.pressedColor = new Color(0.75f, 0.7f, 0.7f, 1); cs.selectedColor = Color.white; cs.colorMultiplier = 1.2f;
            if (ps != null) { cs.highlightedColor = new Color(1, 0.95f, 0.82f); cs.pressedColor = new Color(0.72f, 0.66f, 0.6f); cs.colorMultiplier = 1; cs.fadeDuration = 0.06f; }
            b.colors = cs;
            var t = Txt(bg.transform, label, size, Theme.Ink, TextAnchor.MiddleCenter, true, "label", translate); Fill(t.rectTransform, ps != null ? 34 : 14, 4, ps != null ? 34 : 14, 4);
            if (kind != "opt") t.font = FDisp; // nút: chữ khắc khuôn; ô chọn giữ chữ thường cho gọn
            if (ps != null) { if (kind == "main" && HasKit2) t.color = GoldInk; else Outline(t, 2, 0.9f); t.resizeTextForBestFit = true; t.resizeTextMinSize = Mathf.Max(12, size - 8); t.resizeTextMaxSize = size; }
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            if (onClick != null) b.onClick.AddListener(() => { OnClickSfx?.Invoke(); onClick(); });
            LE(bg, w, h);
            return b;
        }
        // tấm nút trơn: vàng = nút chính / ô đang chọn, thép = nút phụ / ô chưa chọn, đỏ = thoát, về menu
        public static readonly Color GoldInk = new Color(0.11f, 0.08f, 0.047f, 1); // chữ tối trên nền vàng
        public static Sprite PlankSprite(string kind) => UiArt.Get(kind == "main" ? "kit/plank_gold.png" : kind == "red" ? "kit/plank_red.png" : "kit/plank_steel.png");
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
            // bản 18: ô chọn bằng ảnh của bạn (đỏ = đang chọn, thép = chưa chọn)
            var oa = UiArt.Get("lobby/opt_on.png"); var ob = UiArt.Get("lobby/opt_off.png");
            if (oa != null && ob != null && (im.sprite == oa || im.sprite == ob)) { im.sprite = on ? oa : ob; im.color = Color.white; var lt = b.GetComponentInChildren<Text>(); if (lt) lt.color = on ? Cv.Hex(0xECE8DF) : Cv.Hex(0xA1A1AA); return; }
            if (im.sprite == RoundS) im.color = on ? Theme.Blood : Theme.Card2;
            var gold = UiArt.Get("kit/plank_gold.png"); var steel = UiArt.Get("kit/plank_steel.png");
            if (gold != null && (im.sprite == gold || im.sprite == steel)) { im.sprite = on ? gold : steel; im.color = Color.white; var lb = b.GetComponentInChildren<Text>(); if (lb) { lb.color = on ? (HasKit2 ? GoldInk : Color.white) : Theme.Mut; var shs = lb.GetComponents<Shadow>(); foreach (var x in shs) x.enabled = !(on && HasKit2); } }
            if (!b.TryGetComponent<Outline>(out var ol)) ol = b.gameObject.AddComponent<Outline>(); ol.effectColor = on ? Theme.Gold : new Color(0, 0, 0, 0); ol.effectDistance = new Vector2(2, -2);
        }
        // thanh trượt bằng ảnh cài đặt của bạn (bản 10): rãnh sắt, thanh vàng chạy bên trong, núm đồng
        // bản 23: núm thanh trượt dùng chung. Slider kéo giãn núm theo chiều cao vùng núm, nên vùng núm cao 0 (nằm giữa thanh)
        // để núm luôn tròn đúng cỡ "size", giữ tỉ lệ ảnh (trước đây núm bị kéo thành hình bầu dục ở Cài đặt và màn chỉnh nút)
        public static Image Knob(RectTransform track, Sprite sp, float padX, float size)
        {
            var ha = New("handle area", track); ha.anchorMin = new Vector2(0, 0.5f); ha.anchorMax = new Vector2(1, 0.5f); ha.offsetMin = new Vector2(padX, 0); ha.offsetMax = new Vector2(-padX, 0);
            var kn = Img(ha, Color.white, sp, "knob", true); kn.preserveAspect = true; kn.rectTransform.sizeDelta = new Vector2(size, size);
            return kn;
        }
        // bản 46: thanh trượt chung dùng bộ hình lobby/sl_* (rãnh + phần vàng kéo dãn theo 9 mảnh), phần vàng co giãn theo giá trị nên không bị méo như ảnh Filled cũ
        public static Slider Slider(Transform parent, float min, float max, float v, Action<float> on)
        {
            var rt = New("slider", parent); LE(rt, 380, 44);
            var tr = UiArt.Get("lobby/sl_track.png"); var fl = UiArt.Get("lobby/sl_fill.png"); var knS = UiArt.Get("lobby/sl_knob.png");
            var bg = Img(rt, tr ? Color.white : Theme.Sec, tr ? tr : RoundS, "bg"); bg.type = Image.Type.Sliced;
            bg.rectTransform.anchorMin = new Vector2(0, 0.5f); bg.rectTransform.anchorMax = new Vector2(1, 0.5f); bg.rectTransform.offsetMin = new Vector2(0, -11); bg.rectTransform.offsetMax = new Vector2(0, 11);
            var fa = New("fill area", rt); fa.anchorMin = new Vector2(0, 0.5f); fa.anchorMax = new Vector2(1, 0.5f); fa.offsetMin = new Vector2(4, -9); fa.offsetMax = new Vector2(-4, 9);
            var fill = Img(fa, fl ? Color.white : Theme.Gold, fl ? fl : RoundS, "fill"); fill.type = Image.Type.Sliced; fill.rectTransform.offsetMin = fill.rectTransform.offsetMax = Vector2.zero;
            var kn = Knob(rt, knS ? knS : Circle, 18, 38); if (!knS) kn.color = Theme.Gold;
            var s = rt.gameObject.AddComponent<Slider>(); s.fillRect = fill.rectTransform; s.handleRect = kn.rectTransform; s.targetGraphic = kn; s.direction = UnityEngine.UI.Slider.Direction.LeftToRight;
            s.minValue = min; s.maxValue = max; s.SetValueWithoutNotify(v);
            s.onValueChanged.AddListener(x => on?.Invoke(x));
            return s;
        }
        public static Toggle Check(Transform parent, bool v, Action<bool> on)
        {
            var off = UiArt.Get("btn/check_0.png"); var onS = UiArt.Get("btn/check_1.png");
            var bg = Img(parent, off ? Color.white : Theme.Sec, off ?? RoundS, "check", true); LE(bg, 48, 48);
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
        // bản 34: tách con ra khỏi bố cục ngay (Destroy chỉ xoá cuối khung, khung đó cũ và mới cùng xếp nên bảng nháy)
        public static void Clear(Transform t) { if (!t) return; for (int i = t.childCount - 1; i >= 0; i--) { var c = t.GetChild(i); c.gameObject.SetActive(false); c.SetParent(null, false); UnityEngine.Object.Destroy(c.gameObject); } }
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
    // bản 13: thu nhỏ một khối giao diện (cột menu…) cho vừa chiều cao khung cha, chừa lề trên dưới
    public class FitScale : MonoBehaviour
    {
        public float margin = 30; float lastH = -1, lastP = -1;
        void LateUpdate()
        {
            var rt = (RectTransform)transform; var p = rt.parent as RectTransform; if (!p) return;
            float need = rt.rect.height, have = p.rect.height - margin * 2;
            if (Mathf.Approximately(need, lastH) && Mathf.Approximately(have, lastP)) return; lastH = need; lastP = have;
            float k = need > 1 && have > 1 ? Mathf.Min(1, have / need) : 1;
            rt.localScale = new Vector3(k, k, 1);
        }
    }
    // điện thoại: phóng to cả màn hình giao diện (tối đa max lần) mà vẫn vừa khung need trong vùng an toàn
    public class ScaleFit : MonoBehaviour
    {
        public Vector2 need = new Vector2(1500, 940); public float max = 1.2f; Vector2 last;
        void LateUpdate()
        {
            var p = transform.parent as RectTransform; if (!p) return;
            var sz = p.rect.size; if (sz == last) return; last = sz;
            float k = Mathf.Max(0.6f, Mathf.Min(max, Mathf.Min(sz.x / need.x, sz.y / need.y))); // bản 19: thu nhỏ được nếu màn hẹp, phóng to tới max
            var rt = (RectTransform)transform; rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f); rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = sz / k; rt.anchoredPosition = Vector2.zero; rt.localScale = new Vector3(k, k, 1);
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
