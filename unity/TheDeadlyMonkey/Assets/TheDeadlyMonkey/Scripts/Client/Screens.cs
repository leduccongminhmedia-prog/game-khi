// Các màn hình: menu, sảnh chờ bỏ phiếu, tủ đồ, cách chơi, cài đặt, tạm dừng, kết thúc, màn giới thiệu vai.
// Dựng hoàn toàn bằng code theo kiểu bản web vòng 10 (nền tối, viền đỏ máu, chữ vàng cho phím).
// Đổi ngôn ngữ thì dựng lại toàn bộ (chữ đi qua I18n.T).
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TDM.Core;
using static TDM.Client.UiKit;
using Char = TDM.Core.Char;

namespace TDM.Client
{
    public partial class Ui
    {
        public GameRunner R;
        public Canvas canvas; public RectTransform root;
        readonly Dictionary<string, RectTransform> scr = new Dictionary<string, RectTransform>();
        readonly Dictionary<RectTransform, RectTransform> scrIn = new Dictionary<RectTransform, RectTransform>();
        public string cur; public string from = "menu";
        public const string Version = "37";

        public static Ui Me;
        public Ui(GameRunner r)
        {
            R = r; Me = this;
            var go = new GameObject("UI", typeof(RectTransform)); go.layer = 5;
            canvas = go.AddComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay; canvas.sortingOrder = 10;
            var cs = go.AddComponent<CanvasScaler>(); cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; cs.referenceResolution = Platform.Mobile ? new Vector2(1600, 900) : new Vector2(1920, 1080); cs.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand; // bản 19: điện thoại phóng to cả giao diện ×1,2; khung tham chiếu luôn nằm gọn trong màn, tỉ lệ nào cũng vậy (bản 24: lệnh Expand trước nằm sau dấu // nên máy 20:9 bị co theo bề ngang, giao diện tràn trên dưới)
            go.AddComponent<GraphicRaycaster>();
            EnsureEventSystem();
        }
        public void Build()
        {
            if (root) Object.Destroy(root.gameObject);
            scr.Clear();
            root = Fill(New("root", canvas.transform));
            root.gameObject.AddComponent<SafeArea>(); // điện thoại: tránh tai thỏ / thanh vuốt; PC không đổi gì
            // mỗi màn dựng riêng: một màn lỗi thì ghi vào Console (tên màn) và các màn khác vẫn hiện
            Safe("HUD", BuildHud); Safe("menu", BuildMenu); Safe("lobby", BuildLobby); Safe("shop", BuildShop); Safe("help", BuildHelp); Safe("settings", BuildSettings);
            Safe("pause", BuildPause); Safe("end", BuildEnd); Safe("reveal", BuildReveal); Safe("topup", BuildTopup); Safe("admin", BuildAdmin); Safe("load", BuildLoad); Safe("online", BuildOnline); Safe("v15", BuildV15); Safe("v26", BuildV26); Safe("v27", BuildV27); Safe("offline", BuildOffline36);
            lockHint = Txt(root, "Bấm chuột vào màn hình để điều khiển", 26, Theme.Ink, TextAnchor.MiddleCenter, true, "lock");
            At(lockHint.rectTransform, 0.5f, 0.5f, 900, 60, 0, -120); Outline(lockHint, 2); lockHint.gameObject.SetActive(false);
            fps = Txt(root, "", 16, Color.white, TextAnchor.UpperLeft, false, "fps", false); At(fps.rectTransform, 0, 1, 620, 30, 10, -8); fps.raycastTarget = false; fps.gameObject.SetActive(false); Outline(fps);
            Show(cur ?? "menu");
        }
        public Text lockHint, fps;
        static void Safe(string what, System.Action a)
        {
            try { a(); }
            catch (System.Exception e) { Debug.LogError("[The Deadly Monkey] Lỗi khi dựng màn \"" + what + "\": " + e.Message); Debug.LogException(e); }
        }
        static void Show(Component c, bool on) => UiKit.Show(c, on);
        public void Show(string id)
        {
            if (id != cur && EmoWheelOpen) CloseEmoWheel(false); // bản 33
            cur = id;
            foreach (var kv in scr) Show(kv.Value, kv.Key == id);
            if (lockHint) lockHint.gameObject.SetActive(false);
            if (id == "menu") Safe("menu", RefreshMenu);
            if (id == "end") Safe("end26", () => { if (eReplay) Show(eReplay, R.ReplayReady); });
            if (id == "shop") Safe("shop", RenderShop);
            if (id == "topup") Safe("topup", RenderTopup);
            if (id == "admin" && adOut) adOut.text = "";
            if (id == "settings") Safe("settings", RefreshSettings);
            if (id == "acct") Safe("acct", RefreshAcct);
            if (id == "onl") { Safe("onl", RenderHub); Safe("onl", RenderFriends); }
            if (id == "room") { Safe("room", RenderRoom); Safe("room", RenderChat); }
        }
        // canvas con: phần hay đổi (HUD, tên trên đầu) dựng lại lưới riêng, không kéo cả giao diện theo.
        // Thứ tự vẽ giữ nguyên theo cây; có GraphicRaycaster riêng để nút (kể cả nút cảm ứng sau này) bấm được.
        static void OwnCanvas(RectTransform rt)
        {
            if (rt.GetComponent<Canvas>()) return;
            rt.gameObject.AddComponent<Canvas>(); rt.gameObject.AddComponent<GraphicRaycaster>();
        }
        // nw × nh: khung màn hình cần (đơn vị 1920×1080). Điện thoại: phóng to tối đa 1,2 lần cho chữ và nút dễ bấm,
        // nhưng không quá khung còn lại sau tai thỏ.
        RectTransform Scr(string id, bool dim = true, float nw = 1500, float nh = 940)
        {
            var rt = Fill(New("scr-" + id, root));
            if (dim) { var d = Img(rt, new Color(0.01f, 0.01f, 0.02f, 0.72f), null, "dim", true); Fill(d.rectTransform); }
            // bản 20: màn trong ván và màn chỉnh nút giữ khung 1920x1080 như bản 18 (khung chung điện thoại đã ×1,2 nên thu lại 1600/1920)
            if (Platform.Mobile && (id == "hud" || id == "layout"))
            {
                var inner = UiZoom.Make(rt, 1600f / 1920f);
                scr[id] = rt; rt.gameObject.SetActive(false); scrIn[rt] = inner; return inner;
            }
            if (Platform.Mobile && id != "hud" && id != "layout")
            {
                var inner = Fill(New("fit", rt)); var sf = inner.gameObject.AddComponent<ScaleFit>(); sf.need = new Vector2(nw, nh); sf.max = 1.35f;
                scr[id] = rt; rt.gameObject.SetActive(false); scrIn[rt] = inner; return inner;
            }
            scr[id] = rt; rt.gameObject.SetActive(false); return rt;
        }
        // tiêu đề bảng: chữ vàng viền tối ở giữa, gạch dưới đỏ máu mờ hai đầu
        static Text H2(Transform p, string s, int size = 40)
        {
            var box = New("h2box", p); LE(box, -1, size + 30);
            var t = Txt(box, s.ToUpperInvariant() == s ? s : T(s).ToUpperInvariant(), size, Theme.Gold, TextAnchor.MiddleCenter, true, "h2", false); Fill(t.rectTransform, 0, 8, 0, 0);
            // tiêu đề kiểu kim loại: chữ khắc khuôn, đổ màu đồng từ trên xuống, viền tối và bóng đổ (thay cho vật liệu TextMeshPro)
            // bản 37: tiêu đề kiểu mới: chữ đậm hẹp màu ngà, gạch dưới vàng mờ
            t.font = FHead; t.color = Cv.Hex(0xF5EFE1);
            var sh = t.gameObject.AddComponent<Shadow>(); sh.effectColor = new Color(0, 0, 0, 0.7f); sh.effectDistance = new Vector2(2, -3);
            var ln = Img(box, new Color(0.88f, 0.67f, 0.24f, 0.8f), FadeC, "rule"); var r = ln.rectTransform; r.anchorMin = new Vector2(0.15f, 0); r.anchorMax = new Vector2(0.85f, 0); r.sizeDelta = new Vector2(0, 3); r.anchoredPosition = new Vector2(0, 4);
            return t;
        }
        // ảnh tiêu đề theo ngôn ngữ; chưa có ảnh thì dùng chữ
        static Graphic TitleArt(Transform p, string vi, string en, string text, float h, Color? c = null)
        {
            var s = UiArt.Get(UiArt.Art(vi, en));
            if (s != null) { var im = Img(p, Color.white, s, "title"); im.preserveAspect = true; LE(im, s.rect.width * h / s.rect.height, h); return im; }
            var t = Txt(p, text, (int)(h * 0.62f), c ?? Cv.Hex(0xF5EFE1), TextAnchor.MiddleCenter, true, "title"); t.font = FHead; Outline(t, 3); LE(t, -1, h); return t;
        }

        // ---------------- menu
        Text mFoot, mPlayNote; Button mAdmin;
        readonly List<Button> oFps = new List<Button>(); Text oQualNote; Toggle oShowFps; static readonly int[] FPSV = { 0, 30, 60, 90, 120, -1 };
        void BuildMenu()
        {
            BuildMenu18(); return; // bản 18: menu chính theo mẫu của bạn (UiV18.cs)
        }
        public void RefreshMenu()
        {
            if (!mFoot) return;
            mFoot.text = (ModelLib.note.Count > 0 ? T("Đã nạp model của bạn: " + string.Join(", ", ModelLib.note) + ".") + "  " : "")
                + (Platform.Touch ? "" : L("Bấm M để bật hoặc tắt nhạc", "Press M to toggle music")); // bản 18: không hiện địa chỉ máy chủ
            if (mAdmin) mAdmin.gameObject.SetActive(Prefs.admin && Net.LoggedIn);
            if (mPlayNote) mPlayNote.text = Net.LoggedIn ? (Net.EventMult > 1 ? L("SỰ KIỆN: chuối x" + Net.EventMult.ToString("0.#") + " đang diễn ra", "EVENT: bananas x" + Net.EventMult.ToString("0.#") + " is on") : L("Thiếu người sẽ tự thêm bot", "Empty slots are filled with bots"))
                : L("Đăng nhập hoặc tạo tài khoản để chơi", "Log in or create an account to play");
            RefreshWallet();
            R.SetFocus("menu");
        }

        // ---------------- sảnh chờ: cả sảnh bỏ phiếu chọn chế độ
        class LBot { public string name, fur, vote; public float at; }
        readonly List<LBot> lbBots = new List<LBot>(); string lbMe; float lbT; bool lbDone = true, lbOpen; float lbWin = -1; string lbWinMode;
        Text lTimer, lCount; RectTransform lPlayers, lCards; readonly Dictionary<string, List<Button>> optRows = new Dictionary<string, List<Button>>();
        // bản 37: biểu tượng chế độ lấy từ bộ Offline UI Kit (nét trắng, tô màu theo chỗ dùng)
        public static Sprite ModeIcon(string m) => UiArt.Get("offline/ic_" + (m == "nhiem" ? "infect" : m == "thoat" ? "escape" : m == "vuot" ? "water" : "survive") + ".png");
        static Color FurCol(string id) => Cv.Hex((int)Catalog.Find(Catalog.Fur, id).c);
        void BuildLobby()
        {
            var s = Scr("lobby");
            var top = New("top", s); top.anchorMin = new Vector2(0, 1); top.anchorMax = new Vector2(1, 1); top.pivot = new Vector2(0.5f, 1); top.sizeDelta = new Vector2(-120, 110); top.anchoredPosition = new Vector2(0, -30); HList(top, 20, 0, TextAnchor.MiddleLeft);
            TitleArt(top, "sanh_cho", "lobby", "SẢNH CHỜ", 92);
            var sp = New("sp", top); LE(sp, -1, -1, 1);
            lTimer = Txt(top, "12", 64, Theme.Gold, TextAnchor.MiddleRight, true, "timer", false); Outline(lTimer, 3); LE(lTimer, 140, 92);
            // danh sách người chơi
            // thân: danh sách người chơi bên trái, thẻ chế độ + tuỳ chọn bên phải; co giãn theo màn (PC và điện thoại)
            var body = New("body", s); Fill(body, 60, 30, 60, 160); HList(body, 22, 0, TextAnchor.UpperLeft); body.GetComponent<HorizontalLayoutGroup>().childForceExpandHeight = true;
            var pl = Panel(body, "players"); LE(pl, 400, -1, 0, -1, 380); VList(pl, 6, 14); // bề rộng tối thiểu: tên không bị bóp còn một chữ mỗi dòng
            lCount = Txt(pl.transform, "Người chơi", 22, Theme.Gold, TextAnchor.MiddleLeft, true); LE(lCount, -1, 34);
            lPlayers = New("list", pl.transform); VList(lPlayers, 4); LE(lPlayers, -1, -1, -1, 1);
            // thẻ chế độ
            var mid = New("mid", body); LE(mid, 0, -1, 1, -1, 600); VList(mid, 14, 0, TextAnchor.UpperLeft);
            lCards = New("cards", mid); HList(lCards, 18, 0, TextAnchor.UpperLeft, true); LE(lCards, -1, 340);
            var opts = Panel(mid, "opts", null, false); VList(opts, 6, 18); LE(opts, -1, -1);
            OptRow(opts.transform, "Vai của bạn", "role", new[] { "random", "Ngẫu nhiên", "monkey", "Khỉ", "monster", "Quái Khỉ" });
            OptRow(opts.transform, "Độ khó máy", "diff", new[] { "de", "Dễ", "vua", "Vừa", "kho", "Khó" });
            OptRow(opts.transform, "Số người", "players", new[] { "6", "6", "8", "8", "10", "10" });
            var row = New("btns", mid); HList(row, 14, 0, TextAnchor.MiddleRight); LE(row, -1, 64);
            var spc = New("sp", row); LE(spc, -1, -1, 1);
            Btn(row, "Rời sảnh", () => { LeaveLobby(); Show("menu"); }, "sec", 22, 220, 58);
            Btn(row, "Chơi ngay", () => { if (lbMe == null) lbMe = Prefs.mode; FinishLobby(); }, "main", 24, 280, 62);
        }
        void OptRow(Transform p, string label, string key, string[] kv)
        {
            var r = New("row-" + key, p); HList(r, 10, 0, TextAnchor.MiddleLeft); LE(r, -1, 50);
            var l = Txt(r, label, 20, Theme.Mut, TextAnchor.MiddleLeft, true); LE(l, 200, 48);
            var list = new List<Button>();
            for (int i = 0; i < kv.Length; i += 2)
            {
                string v = kv[i];
                var b = Btn(r, kv[i + 1], null, "opt", 19, 190, 46); list.Add(b);
                b.onClick.AddListener(() => { OnClickSfx(); SetOpt(key, v); MarkOpts(); if (key == "players" && !lbDone) { MakeBots(true); RenderLobby(); } });
            }
            optRows[key] = list; MarkOpts();
        }
        static string GetOpt(string key) => key == "role" ? Prefs.role : key == "diff" ? Prefs.diff : Prefs.players.ToString();
        static void SetOpt(string key, string v)
        {
            if (key == "role") Prefs.role = v; else if (key == "diff") Prefs.diff = v; else if (key == "players") Prefs.players = int.Parse(v);
        }
        static readonly Dictionary<string, string[]> OPTV = new Dictionary<string, string[]> { ["role"] = new[] { "random", "monkey", "monster" }, ["diff"] = new[] { "de", "vua", "kho" }, ["players"] = new[] { "6", "8", "10" } };
        void MarkOpts() { foreach (var kv in optRows) for (int i = 0; i < kv.Value.Count; i++) SetOn(kv.Value[i], OPTV[kv.Key][i] == GetOpt(kv.Key)); }

        void MakeBots(bool keep)
        {
            var old = new List<LBot>(lbBots); lbBots.Clear();
            var names = new List<string>(Catalog.Names); for (int i = names.Count - 1; i > 0; i--) { int j = Random.Range(0, i + 1); (names[i], names[j]) = (names[j], names[i]); }
            for (int i = 0; i < Prefs.PlayersEff - 1; i++)
            {
                var b = keep && i < old.Count ? old[i] : new LBot { name = names[i % names.Count], fur = Catalog.Fur[Random.Range(0, Catalog.Fur.Length)].id, at = 0.8f + Random.value * 8 };
                lbBots.Add(b);
            }
        }
        static string BotVote() { float r = Random.value; return r < 0.45f ? "song" : r < 0.75f ? "nhiem" : "thoat"; }
        public void OpenLobby()
        {
            Show("lobby"); R.SetFocus("menu");
            lbMe = null; lbT = 12; lbDone = false; lbWin = -1; MakeBots(false); RenderLobby(); lbOpen = true;
        }
        void LeaveLobby() { lbDone = true; lbOpen = false; }
        public void TickLobby(float dt)
        {
            if (lbWin >= 0) { lbWin -= dt; if (lbWin < 0) { lbOpen = false; var bots = new List<BotLook>(); foreach (var b in lbBots) bots.Add(new BotLook { name = b.name, fur = b.fur }); R.StartMatch(lbWinMode, bots); } return; }
            if (!lbOpen || lbDone || cur != "lobby") return;
            lbT -= dt; float el = 12 - lbT; bool ch = false;
            foreach (var b in lbBots) if (b.vote == null && el >= b.at) { b.vote = BotVote(); ch = true; }
            if (ch) { Sfx.Play("vote"); RenderLobby(); }
            if (lbMe != null && lbBots.TrueForAll(b => b.vote != null) && lbT > 3) lbT = 3;
            Set(lTimer, Mathf.Max(0, Mathf.CeilToInt(lbT)).ToString());
            if (lbT <= 0) FinishLobby();
        }
        Dictionary<string, int> Tally()
        {
            var n = new Dictionary<string, int>(); foreach (var m in Catalog.Modes) n[m.id] = 0;
            foreach (var b in lbBots) if (b.vote != null) n[b.vote]++; if (lbMe != null) n[lbMe]++; return n;
        }
        static Image Dot(Transform p, Color c, bool me = false, float sz = 16)
        {
            var d = Img(p, c, Circle, "dot"); LE(d, sz, sz);
            if (me) { var o = d.gameObject.AddComponent<Outline>(); o.effectColor = Theme.Gold; o.effectDistance = new Vector2(2, -2); }
            return d;
        }
        void RenderLobby()
        {
            var n = Tally(); Clear(lPlayers);
            lCount.text = T("Người chơi " + (lbBots.Count + 1) + "/" + Prefs.PlayersEff);
            void Row(string name, string fur, string vote, bool me)
            {
                var r = Img(lPlayers, me ? new Color(0.7f, 0.08f, 0.1f, 0.35f) : Theme.Card2, RoundS, "pl"); HList(r, 8, 6, TextAnchor.MiddleLeft); LE(r, -1, 40);
                Dot(r.transform, FurCol(fur), me);
                var t = Txt(r.transform, Short(name, 14), 19, me ? Theme.Gold : Theme.Ink, TextAnchor.MiddleLeft, me, "n", false); LE(t, 0, 28, 1, -1, 90);
                t.verticalOverflow = VerticalWrapMode.Truncate; // một dòng (dòng thừa bị cắt), tên dài rút gọn có "…"
                if (vote != null) { var ic = Img(r.transform, Color.white, ModeIcon(vote), "ic"); ic.preserveAspect = true; LE(ic, 24, 24, -1, -1, 24, 24); }
                var v = Txt(r.transform, vote != null ? Catalog.Mode(vote).name : "đang chọn…", 16, Theme.Mut, TextAnchor.MiddleRight); LE(v, 104, 28, -1, -1, 104);
                v.verticalOverflow = VerticalWrapMode.Truncate;
            }
            Row(T("Bạn"), Prefs.fur, lbMe, true);
            foreach (var b in lbBots) Row(b.name, b.fur, b.vote, false);
            Clear(lCards);
            foreach (var m in Catalog.Modes)
            {
                string k = m.id; bool on = lbMe == k, win = lbWin >= 0 && lbWinMode == k;
                var c = HasKit || HasKit2 ? ArtPanel(lCards, "card-" + k, on ? new Color(0.62f, 0.22f, 0.2f, 1) : (Color?)null) : Panel(lCards, "card-" + k, on ? new Color(0.3f, 0.05f, 0.06f, 0.97f) : Theme.Card, true);
                var bt = c.gameObject.AddComponent<Button>(); bt.targetGraphic = c;
                bt.onClick.AddListener(() => { if (lbDone) return; Sfx.Play("vote"); lbMe = k; RenderLobby(); });
                if (on || win) { var o = c.gameObject.AddComponent<Outline>(); o.effectColor = win ? Theme.Green : Theme.Gold; o.effectDistance = new Vector2(3, -3); }
                VList(c, 6, 4, TextAnchor.UpperCenter); LE(c, 0, 340, 1, -1, 180);
                var ic = Img(c.transform, Color.white, ModeIcon(k), "ic"); ic.preserveAspect = true; LE(ic, -1, 96);
                var nm = Txt(c.transform, m.name, 28, Theme.Ink, TextAnchor.MiddleCenter, true); LE(nm, -1, 38);
                var ds = Txt(c.transform, m.desc + " " + (Mathf.Round(m.time / 60 * 10) / 10).ToString(System.Globalization.CultureInfo.InvariantCulture) + " phút.", 17, Theme.Mut, TextAnchor.UpperCenter); LE(ds, -1, 96);
                var vr = New("votes", c.transform); HList(vr, 4, 0, TextAnchor.MiddleCenter); LE(vr, -1, 26);
                if (on) Dot(vr, FurCol(Prefs.fur), true);
                foreach (var b in lbBots) if (b.vote == k) Dot(vr, FurCol(b.fur));
                var cnt = Txt(vr, n[k] + " phiếu", 17, Theme.Gold, TextAnchor.MiddleLeft, true); LE(cnt, 90, 24);
            }
        }
        void FinishLobby()
        {
            if (lbDone) return; lbDone = true;
            var n = Tally(); int top = -1; var win = new List<string>();
            foreach (var kv in n) { if (kv.Value > top) { top = kv.Value; win.Clear(); win.Add(kv.Key); } else if (kv.Value == top) win.Add(kv.Key); }
            string mode = win.Count > 1 && lbMe != null && win.Contains(lbMe) && Random.value < 0.5f ? lbMe : win[Random.Range(0, win.Count)];
            Prefs.mode = mode; lbWinMode = mode; lbWin = 0.9f; Sfx.Play("gate"); RenderLobby();
        }

        // ---------------- cách chơi
        // bản 12: hướng dẫn theo máy: dòng PC| chỉ hiện trên máy tính, TOUCH| chỉ trên điện thoại; trên điện thoại đổi tên phím sang tên nút
        static readonly (string k, string vi, string en)[] TouchKeys = {
            ("[chuột trái] hoặc [X]", "[nút đánh]", ""), ("[Left click] or [X]", "", "[Attack]"), ("[chuột phải] hoặc [F]", "[nút Tóm]", ""), ("[Right click] or [F]", "", "[Grab]"),
            ("[chuột trái]", "[nút đánh]", ""), ("[left click]", "", "[Attack]"), ("[chuột phải]", "[nút Tóm]", ""), ("[right click]", "", "[Grab]"),
            ("[W A S D]", "[cần gạt]", "[the stick]"), ("[A]/[D]", "[gạt ngang]", "[stick sideways]"), ("[W]", "[gạt lên]", "[stick up]"), ("[S]", "[gạt xuống]", "[stick down]"),
            ("[Shift]", "[nút Chạy]", "[Run]"), ("[Space]", "[nút Nhảy]", "[Jump]"), ("[E]", "[nút Dùng]", "[Use]"), ("[C]", "[nút Lướt/Vồ]", "[Dash/Lunge]"),
            ("[R]", "[nút Gầm]", "[Roar]"), ("[Q]", "[nút Thả]", "[Release]"), ("[Z]", "[nút Vật phẩm]", "[Item]"),
            ("[H] (hoặc bấm nút giữa chuột)", "[nút Ping]", ""), ("[H] (or the middle mouse button)", "", "[Ping]"),
        };
        static string HelpLine(string l)
        {
            bool touch = Platform.Touch;
            if (l.StartsWith("PC|")) { if (touch) return null; return l.Substring(3); }
            if (l.StartsWith("TOUCH|")) { if (!touch) return null; return l.Substring(6); }
            if (!touch) return l;
            foreach (var (k, vi, en) in TouchKeys) { var r = I18n.En ? en : vi; if (r.Length > 0) l = l.Replace(k, r); }
            return l;
        }
        // bản 37: Cách chơi theo bộ UI Only: bảng tối viền vàng, hàng tab vàng / tối, mỗi ý một thẻ có vạch vàng bên trái, nút XONG vàng
        static readonly string[] HelpTabVi = { "Chế độ", "Làm khỉ", "Vật phẩm", "Làm quái", "Nhìn & nghe", "Online", "Đu xà & khác" }, HelpTabEn = { "Modes", "Monkey", "Items", "Monster", "See & hear", "Online", "Bars & more" };
        int helpTab; RectTransform helpBody; Text helpHead; readonly List<Button> helpTabs = new List<Button>();
        void BuildHelp()
        {
            var s = Scr("help", true, 1300, 920);
            var p = Panel(s, "panel"); At(p.rectTransform, 0.5f, 0.5f, 1240, 900);
            var col = New("col", p.transform); Fill(col, 44, 36, 44, 34); VList(col, 12, 0);
            var head = New("head", col); LE(head, -1, 96);
            var hk = New("k", head); Fill(hk, 0, 0, 100, 0); VList(hk, 0, 0);
            Kicker(hk, L("THƯ VIỆN / HƯỚNG DẪN", "LIBRARY / GUIDE"), 900);
            var ht = Txt(hk, L("CÁCH CHƠI", "HOW TO PLAY"), 56, Cv.Hex(0xF5EFE1), TextAnchor.MiddleLeft, true, "title", false); ht.font = FHead; LE(ht, 900, 60);
            var xs = UiArt.Get("lobby/close.png");
            var xb = Img(head, xs ? Color.white : Theme.Card2, xs ? xs : RoundS, "x", true); At(xb.rectTransform, 1, 0.5f, 72, 72, 0, 0, 1, 0.5f);
            var xbb = xb.gameObject.AddComponent<Button>(); xbb.targetGraphic = xb; xbb.onClick.AddListener(() => { OnClickSfx?.Invoke(); Show(from == "pause" ? "pause" : "menu"); }); xb.gameObject.AddComponent<PressPop>();
            var rule = Img(col, new Color(0.55f, 0.45f, 0.26f, 0.7f), null, "rule"); LE(rule, -1, 2);
            var tabs = New("tabs", col); HList(tabs, 10, 0); LE(tabs, -1, 58); helpTabs.Clear();
            for (int i = 0; i < I18n.HelpTitles.Length; i++)
            {
                int k = i; var b = Btn(tabs, L(i < HelpTabVi.Length ? HelpTabVi[i] : I18n.HelpTitles[i], i < HelpTabEn.Length ? HelpTabEn[i] : I18n.HelpTitlesEn[i]), () => { helpTab = k; RenderHelp(); }, "opt", 21, -1, 56, false);
                LE(b, -1, 56, 1, -1, 100); var lt = Label(b); if (lt) { lt.horizontalOverflow = HorizontalWrapMode.Overflow; lt.resizeTextForBestFit = false; lt.font = FB; }
                helpTabs.Add(b);
            }
            helpHead = Txt(col, "", 26, Cv.Hex(0xFFCB43), TextAnchor.MiddleLeft, true, "sec", false); helpHead.font = FHead; LE(helpHead, -1, 40);
            var sv = New("scroll", col); LE(sv, -1, -1, -1, 1);
            helpBody = Scroll(sv, out _); Fill((RectTransform)helpBody.parent); VList(helpBody, 10, 2); Fit(helpBody);
            var row = New("btns", col); HList(row, 10, 0, TextAnchor.MiddleRight); LE(row, -1, 80);
            var nt = Txt(row, L("Chọn một mục để xem hướng dẫn.", "Pick a topic to read the guide."), 19, Ash, TextAnchor.MiddleLeft, false, "n", false); LE(nt, -1, 60, 1);
            LBtn(row, "btn_gold", T("Xong").ToUpperInvariant() + "  »", 30, 280, 76, () => Show(from == "pause" ? "pause" : "menu"));
            RenderHelp();
        }
        void RenderHelp()
        {
            if (!helpBody) return;
            for (int i = 0; i < helpTabs.Count; i++) SetOn(helpTabs[i], i == helpTab);
            helpHead.text = "<color=#FFCB43>|</color>  " + (I18n.En ? I18n.HelpTitlesEn[helpTab] : I18n.HelpTitles[helpTab]).ToUpperInvariant();
            Clear(helpBody);
            var lines = I18n.En ? I18n.HelpEn : I18n.HelpVi; int at = 0;
            for (int i = 0; i < helpTab; i++) at += I18n.HelpCounts[i];
            for (int k = 0; k < I18n.HelpCounts[helpTab] && at < lines.Length; k++, at++)
            {
                var line = HelpLine(lines[at]); if (line == null) continue;
                var card = KCard(helpBody, "li", -1, -1); var cl = card.gameObject.AddComponent<HorizontalLayoutGroup>(); cl.padding = new RectOffset(0, 18, 14, 14); cl.spacing = 16; cl.childControlWidth = cl.childControlHeight = true; cl.childForceExpandWidth = false; cl.childForceExpandHeight = true;
                LE(card, -1, -1);
                var bar = Img(card.transform, Cv.Hex(0xE1AC3E), null, "bar"); LE(bar, 4, -1);
                var t = Txt(card.transform, Keys(line), 22, Cv.Hex(0xF2EBDD), TextAnchor.UpperLeft, false, "li", false); t.lineSpacing = 1.1f; LE(t, -1, -1, 1);
            }
        }

        // ---------------- cài đặt
        Slider oVol, oMus, oSens, oTs; Toggle oInv, oFp, oFull, oVib, oAim, oGore; Text oGoreNote; readonly List<Button> oQual = new List<Button>(), oLang = new List<Button>();
        void BuildSettings()
        {
            BuildSettings18(); return; // bản 18: màn cài đặt theo mẫu của bạn (UiV18.cs)
        }
        static readonly string[] CREDITS = {
            "\"Flashlight\" by shortpaca",
            "\"Smoke Grenade\" by MeeyoMee",
            "\"Game Locker\" by amanpatel9725",
            "\"Distribution_Box\" by ESs_3D",
            "\"Fluorescent Light Fixtures - 4x 4096px²\" by Mark Peters",
            "\"Backrooms Wallpapers\" by Huuxloc",
            "\"Slingshot with grip\" by Kuruzeus",
            "\"Victorian Key\" by cnseto",
            "\"LOST from lethal ape\" by purgatorvr.mp3 (lông Tím Lạc Lối, bản 30: đổi tư thế, gắn xương)",
            "\"Lethal ape Dead ape\" by GTMonkey (lông Xác Trắng, bản 30: đổi tư thế, gắn xương)",
            "\"lethal ape roblox OG Dus\" by KaijuGamerPro (thân Khổng Lồ Máu, bản 30: đổi tư thế)",
            "\"Lethal ape old dus\" by idk what to put (thân Lão Tay Đen, bản 30: đổi tư thế)",
            // bản 31
            "\"Monster_ Crush\" by Gilla AssetRipper (thân Búa Nghiền: đổi tư thế, gắn xương)",
            "\"Monster_ Grinner Gilla\" by gaber123s (thân Kẻ Nhe Răng: đổi tư thế, gắn xương)",
            "\"Monster_ Pickaxe Gilla\" by Gilla AssetRipper (thân Thợ Cuốc: đổi tư thế, gắn xương)",
            "\"Monster_ Mako Gilla\" by Gilla AssetRipper (thân Cá Mập Khỉ: đổi tư thế, gắn xương)",
            "\"Monster_ Robot Gilla\" by Gilla AssetRipper (thân Khỉ Máy Cưa: đổi tư thế, gắn xương)",
            "\"Gorilla tag playermodel pack\" by gtagisfunfrfr (lông Khỉ Xám Gorilla và hai bản đổi màu)",
            "\"All GILLA Cosmetics\" by Gilla AssetRipper (phụ kiện: mũ, kính, khăn, cánh, ba lô…)",
            "\"Gorilla Tag Main City Cosmetics\" by KPMisParrot (phụ kiện)",
            "\"Gorilla Tag Music Cosmetics\" by KPMisParrot (phụ kiện đàn)",
            "\"Gorilla Tag Slingshots\" by KPMisParrot (ná Ná gỗ đỏ, Ná gỗ mộc)",
            "Map Sau Giờ Đóng Cửa: đồ nội thất Poly Haven, CC0 (polyhaven.com/license): sofa_02, painted_wooden_bench, painted_wooden_cabinet_02 by Kirill Sannikov; sofa_03 by Fran Calvente; painted_wooden_chair_01 by Kuutti Siitonen; metal_office_desk, drawer_cabinet, wooden_bookshelf_worn by Ulan Cabanilla; cardboard_box_01 by Rahul Chaudhary; metal_trash_can by GurJas Studios; wooden_crate_01 by James Ray Cock; classic_laptop by Arrangemonk; Television_01 by Gabriel Radić; vintage_suitcase by Maximilian Schuster; wall_clock by PierreB3D; korean_fire_extinguisher_01 by UM JOORIN",
        };
        void CreditsModal()
        {
            Modal(p =>
            {
                var h = HeadTxt(p, L("Giấy phép mô hình 3D", "3D model licenses"), 28, Theme.Gold, TextAnchor.MiddleLeft); LE(h, -1, 40);
                Note(p, "Sketchfab, CC BY 4.0 (creativecommons.org/licenses/by/4.0), resized textures:", 15, null, 26);
                // bản 30: khung rộng hơn, dòng dài xuống hai dòng (trước đây chữ dài đè lên dòng sau)
                // bản 31: danh sách dài nên cuộn được
                var box = New("box", p); LE(box, -1, 470); var lst = Scroll(box, out _); Fill((RectTransform)lst.parent); VList(lst, 4, 4); Fit(lst);
                foreach (var c in CREDITS) { var t = Txt(lst, c, 16, Theme.Ink, TextAnchor.MiddleLeft, false, "c", false); LE(t, -1, c.Length > 90 ? 44 : 24); }
                var cl = Row(p, 56); var sp = New("sp", cl); LE(sp, -1, -1, 1); Btn(cl, "Đóng", CloseModal, "sec", 20, 160, 52);
            }, 900);
        }
        static RectTransform SetRow(Transform p, string label)
        {
            var r = New("row", p); HList(r, 14, 0, TextAnchor.MiddleLeft); LE(r, -1, 62);
            var t = Txt(r, label, 22, Theme.Ink, TextAnchor.MiddleLeft); LE(t, 330, 50);
            var box = New("ctl", r); HList(box, 10, 0, TextAnchor.MiddleLeft); LE(box, -1, 60, 1); return box;
        }
        public void RefreshSettingsIfOpen() { if (oShowFps) oShowFps.SetIsOnWithoutNotify(Prefs.showFps); }
        public void RefreshSettings()
        {
            if (!oVol) return;
            oVol.SetValueWithoutNotify(Prefs.vol); oMus.SetValueWithoutNotify(Prefs.mus);
            if (oSens) oSens.SetValueWithoutNotify(Prefs.sens); if (oTs) oTs.SetValueWithoutNotify(Prefs.tsens);
            foreach (var sl in new[] { oVol, oMus, oSens, oTs }) { if (!sl) continue; var f = sl.transform.Find("fill area/fill"); if (f) f.GetComponent<Image>().fillAmount = Mathf.InverseLerp(sl.minValue, sl.maxValue, sl.value); }
            oInv.SetIsOnWithoutNotify(Prefs.inv); oFp.SetIsOnWithoutNotify(Prefs.fp); if (oFull) oFull.SetIsOnWithoutNotify(Prefs.full); if (oVib) oVib.SetIsOnWithoutNotify(Prefs.vib); if (oAim) oAim.SetIsOnWithoutNotify(Prefs.aim); if (oShowFps) oShowFps.SetIsOnWithoutNotify(Prefs.showFps);
            if (oGore) { oGore.SetIsOnWithoutNotify(Prefs.LowGore); oGore.interactable = !Prefs.GoreForced; oGoreNote.text = Net.RegionLowGore ? L("Máy chủ ở vùng này luôn bật chế độ ít máu.", "This server's region always uses less gore.") : Prefs.GoreForced ? L("Tài khoản dưới 18 tuổi luôn bật giảm máu me.", "Under-18 accounts always have reduced gore on.") : L("Khỉ vỡ ra thành bông trắng, không có vết máu.", "Cubs burst into white stuffing, no blood stains."); }
            int qe = Prefs.qual < 0 ? Platform.AutoQuality() : Prefs.qual;
            for (int i = 0; i < oQual.Count; i++) SetOn(oQual[i], qe == i);
            for (int i = 0; i < oFps.Count; i++) SetOn(oFps[i], Prefs.fps == FPSV[i]);
            if (oQualNote) oQualNote.text = (Prefs.qual < 0 ? L("Mức hình đang tự chọn theo máy. ", "Graphics level picked for your device. ") : "") + QualDesc(qe) + " " + L("Máy yếu hoặc nóng: chọn Thấp và 30 khung hình.", "Weak or hot device: pick Low and 30 FPS.");
            SetOn(oLang[0], !I18n.En); SetOn(oLang[1], I18n.En);
        }

        // bản 37: mỗi mức hình đổi gì (để thấy rõ không chỉ là sáng hơn)
        static string QualDesc(int q) => q <= 0 ? L("Thấp: ảnh nửa độ nét, không khử răng cưa, nhìn gần, không bụi, không hậu kỳ.", "Low: half-res textures, no anti-aliasing, short view, no dust or post effects.")
            : q == 1 ? L("Vừa: ảnh đủ nét, khử răng cưa nhẹ, 6 đèn gần, ít bụi.", "Medium: full textures, light anti-aliasing, 6 nearby lights, a little dust.")
            : q == 2 ? L("Cao: lọc dị hướng (sàn xa nét), khử răng cưa x4, 10 đèn, đèn trần 3D, loá đèn nhẹ.", "High: anisotropic filtering, 4x anti-aliasing, 10 lights, 3D ceiling lamps, soft lamp glow.")
            : L("Rất cao: khử răng cưa cao nhất, 16 đèn, nhìn xa nhất, nhiều bụi và đèn trần 3D hơn.", "Very high: max anti-aliasing, 16 lights, longest view, more dust and lamps.");
        // ---------------- tạm dừng
        void BuildPause()
        {
            // bản 37: bảng tối viền vàng theo bộ giao diện mới (bỏ tấm bảng sắt cũ)
            var s = Scr("pause", true, 700, 860);
            var bgp = Panel(s, "panel"); At(bgp.rectTransform, 0.5f, 0.5f, 620, 720);
            var col = New("col", bgp.transform); Fill(col, 56, 50, 56, 44); VList(col, 16, 0, TextAnchor.UpperCenter, true, true);
            Kicker(col, L("TRẬN ĐẤU / THE DEADLY MONKEY", "MATCH / THE DEADLY MONKEY"), 508);
            var t = Txt(col, L("TẠM DỪNG", "PAUSED"), 84, Cv.Hex(0xF5EFE1), TextAnchor.MiddleLeft, true, "title", false); t.font = FHead; LE(t, 508, 96);
            var rule = Img(col, new Color(0.55f, 0.45f, 0.26f, 0.7f), null, "rule"); LE(rule, 508, 2);
            var gap = New("gap", col); LE(gap, 10, 8);
            LBtn(col, "btn_gold", L("CHƠI TIẾP  »", "RESUME  »"), 34, 508, 88, () => R.Resume());
            LBtn(col, "btn_steel", T("Cài đặt"), 28, 508, 78, () => { from = "pause"; Show("settings"); }); // bản 38: bỏ biểu tượng (nút Cài đặt bị rộng, lệch)
            LBtn(col, "btn_steel", T("Cách chơi"), 28, 508, 78, () => { from = "pause"; Show("help"); });
            LBtn(col, "btn_red", T("Về menu"), 28, 508, 78, () => R.ToMenu());
        }

        public static string Short(string s, int n) => string.IsNullOrEmpty(s) || n < 2 || s.Length <= n ? s : s.Substring(0, System.Math.Min(n - 1, s.Length)).TrimEnd() + "…"; // bản 34: không cắt quá độ dài chuỗi
        public static string Mmss(float s) { int t = Mathf.Max(0, Mathf.FloorToInt(s)); return (t / 60) + ":" + (t % 60).ToString("00"); }
        // phông DejaVu không có hình emoji: đổi 🍌 thành chữ
        public static string StripEmoji(string s) => s == null ? s : NoAstral(s.Replace("🍌", I18n.En ? "bananas" : "chuối"));
        // bản 25: bỏ mọi biểu tượng emoji (ký tự ngoài mặt phẳng cơ bản): không phông nào trong game có, máy hiện ô vuông
        static string NoAstral(string s) { bool any = false; foreach (var ch in s) if (char.IsSurrogate(ch)) { any = true; break; } if (!any) return s; var sb = new System.Text.StringBuilder(s.Length); for (int i = 0; i < s.Length; i++) { if (char.IsHighSurrogate(s[i])) { i++; if (i + 1 < s.Length && s[i + 1] == ' ') i++; continue; } if (char.IsSurrogate(s[i])) continue; sb.Append(s[i]); } return sb.ToString().Trim(); }
        // ---------------- màn chờ tải
        Text loadT;
        void BuildLoad()
        {
            BuildLoad37(); // bản 37: màn chờ theo kiểu mới (UiV36.cs)
        }
        public void SetLoad(string text) { if (loadT) loadT.text = T(text); }
    }
}
