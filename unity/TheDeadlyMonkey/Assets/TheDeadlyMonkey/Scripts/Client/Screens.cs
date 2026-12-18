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
        public const string Version = "bản Unity 9";

        public Ui(GameRunner r)
        {
            R = r;
            var go = new GameObject("UI", typeof(RectTransform)); go.layer = 5;
            canvas = go.AddComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay; canvas.sortingOrder = 10;
            var cs = go.AddComponent<CanvasScaler>(); cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; cs.referenceResolution = new Vector2(1920, 1080); cs.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand; // khung 1920x1080 luôn nằm gọn trong cửa sổ, tỉ lệ nào cũng vậy
            go.AddComponent<GraphicRaycaster>();
            EnsureEventSystem();
        }
        public void Build()
        {
            if (root) Object.Destroy(root.gameObject);
            scr.Clear();
            root = Fill(New("root", canvas.transform));
            root.gameObject.AddComponent<SafeArea>(); // điện thoại: tránh tai thỏ / thanh vuốt; PC không đổi gì
            BuildHud(); BuildMenu(); BuildLobby(); BuildShop(); BuildHelp(); BuildSettings(); BuildPause(); BuildEnd(); BuildReveal(); BuildLoad(); BuildOnline();
            lockHint = Txt(root, "Bấm chuột vào màn hình để điều khiển", 26, Theme.Ink, TextAnchor.MiddleCenter, true, "lock");
            At(lockHint.rectTransform, 0.5f, 0.5f, 900, 60, 0, -120); Outline(lockHint, 2); lockHint.gameObject.SetActive(false);
            fps = Txt(root, "", 16, Color.white, TextAnchor.UpperLeft, false, "fps", false); At(fps.rectTransform, 0, 1, 300, 30, 10, -8); fps.gameObject.SetActive(false); Outline(fps);
            Show(cur ?? "menu");
        }
        public Text lockHint, fps;
        static void Show(Component c, bool on) => UiKit.Show(c, on);
        public void Show(string id)
        {
            cur = id;
            foreach (var kv in scr) Show(kv.Value, kv.Key == id);
            if (lockHint) lockHint.gameObject.SetActive(false);
            if (id == "menu") RefreshMenu();
            if (id == "shop") RenderShop();
            if (id == "settings") RefreshSettings();
            if (id == "acct") RefreshAcct();
            if (id == "onl") { RenderHub(); RenderFriends(); }
            if (id == "room") { RenderRoom(); RenderChat(); }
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
            if (Platform.Mobile && id != "hud" && id != "layout")
            {
                var inner = Fill(New("fit", rt)); var sf = inner.gameObject.AddComponent<ScaleFit>(); sf.need = new Vector2(nw, nh); sf.max = 1.2f;
                scr[id] = rt; rt.gameObject.SetActive(false); scrIn[rt] = inner; return inner;
            }
            scr[id] = rt; rt.gameObject.SetActive(false); return rt;
        }
        // tiêu đề bảng: chữ vàng viền tối ở giữa, gạch dưới đỏ máu mờ hai đầu
        static Text H2(Transform p, string s, int size = 40)
        {
            var box = New("h2box", p); LE(box, -1, size + 30);
            var t = Txt(box, s.ToUpperInvariant() == s ? s : T(s).ToUpperInvariant(), size, Theme.Gold, TextAnchor.MiddleCenter, true, "h2", false); Fill(t.rectTransform, 0, 8, 0, 0); Outline(t, 3, 0.95f);
            var ln = Img(box, Theme.Blood2, FadeC, "rule"); var r = ln.rectTransform; r.anchorMin = new Vector2(0.15f, 0); r.anchorMax = new Vector2(0.85f, 0); r.sizeDelta = new Vector2(0, 3); r.anchoredPosition = new Vector2(0, 4);
            return t;
        }
        // ảnh tiêu đề theo ngôn ngữ; chưa có ảnh thì dùng chữ
        static Graphic TitleArt(Transform p, string vi, string en, string text, float h, Color? c = null)
        {
            var s = UiArt.Get(UiArt.Art(vi, en));
            if (s != null) { var im = Img(p, Color.white, s, "title"); im.preserveAspect = true; LE(im, s.rect.width * h / s.rect.height, h); return im; }
            var t = Txt(p, text, (int)(h * 0.62f), c ?? Theme.Gold, TextAnchor.MiddleCenter, true, "title"); Outline(t, 3); LE(t, -1, h); return t;
        }

        // ---------------- menu
        Text mFoot;
        void BuildMenu()
        {
            var s = Scr("menu", false, 1300, 900);
            // nền mờ phía trái cho chữ dễ đọc, bên phải để lộ khỉ và Quái Khỉ đứng trong hành lang
            var shade = Img(s, new Color(0, 0, 0, 0.72f), FadeR, "shade"); shade.raycastTarget = false; shade.rectTransform.anchorMin = Vector2.zero; shade.rectTransform.anchorMax = new Vector2(0.6f, 1); shade.rectTransform.offsetMin = shade.rectTransform.offsetMax = Vector2.zero;
            var col = New("col", s); At(col, 0, 0.5f, 620, 1000, 110, 0, 0, 0.5f); VList(col, 14, 0, TextAnchor.MiddleLeft, false, true);
            var logo = UiArt.Get("logo.png");
            if (logo) { var im = Img(col, Color.white, logo, "logo"); im.preserveAspect = true; LE(im, 600, 600 * logo.rect.height / logo.rect.width); }
            else { var t = Txt(col, "THE DEADLY MONKEY", 64, Theme.Gold, TextAnchor.MiddleLeft, true, "logo", false); Outline(t, 3); LE(t, 600, 90); }
            var sub = Txt(col, "Đu bằng hai tay, trốn khỏi Quái Khỉ, tìm cửa thoát.", 24, Theme.Mut, TextAnchor.MiddleLeft, false, "sub"); LE(sub, 600, 44);
            var gap = New("gap", col); LE(gap, 10, 10);
            PlankBtn(col, "menu_choi", "Choi_icon", "▶ Chơi", () => { from = "menu"; OpenLobby(); }, 470, 80);
            if (R.onlineAvailable) PlankBtn(col, "menu_choi_online", null, "Chơi online", () => R.OpenOnline(), 470, 80, "sec");
            PlankBtn(col, "menu_tu_do", "Tu_do", "Tủ đồ", () => { shTab = "khi"; Show("shop"); }, 470, 80);
            PlankBtn(col, "menu_cach_choi", "Cach_choi", "Cách chơi", () => { from = "menu"; Show("help"); }, 470, 80);
            PlankBtn(col, "menu_cai_dat", "Cai_dat", "Cài đặt", () => { from = "menu"; Show("settings"); }, 470, 80);
            if (!Platform.Mobile) PlankBtn(col, "menu_thoat", "Thoat", "Thoát", () => R.Quit(), 470, 80, "red"); // điện thoại không có nút thoát (hệ điều hành tự đóng app)
            mFoot = Txt(s, "", 20, Theme.Mut, TextAnchor.LowerLeft, false, "foot"); At(mFoot.rectTransform, 0, 0, 900, 70, 110, 24);
            var ver = Txt(s, Version, 18, Theme.Mut, TextAnchor.LowerRight, false, "ver"); At(ver.rectTransform, 1, 0, 300, 30, -24, 16);
        }
        public void RefreshMenu()
        {
            if (!mFoot) return;
            mFoot.text = ModelLib.note.Count > 0 ? T("Đã nạp model của bạn: " + string.Join(", ", ModelLib.note) + ".")
                : Platform.Touch ? T("Chơi một mình với máy, không cần mạng.") : T("Chơi một mình với máy, không cần mạng. Bấm M để bật hoặc tắt nhạc. Bỏ model của bạn vào thư mục models để thay hình.");
            R.SetFocus("menu");
        }

        // ---------------- sảnh chờ: cả sảnh bỏ phiếu chọn chế độ
        class LBot { public string name, fur, vote; public float at; }
        readonly List<LBot> lbBots = new List<LBot>(); string lbMe; float lbT; bool lbDone = true, lbOpen; float lbWin = -1; string lbWinMode;
        Text lTimer, lCount; RectTransform lPlayers, lCards; readonly Dictionary<string, List<Button>> optRows = new Dictionary<string, List<Button>>();
        static readonly string[] MODE_IC = { "song", "icon_song_sot", "nhiem", "icon_lay_nhiem", "thoat", "icon_chay_tron" };
        public static Sprite ModeIcon(string m) { for (int i = 0; i < MODE_IC.Length; i += 2) if (MODE_IC[i] == m) return UiArt.Get("art/" + MODE_IC[i + 1] + ".png"); return null; }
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
            var pl = Panel(body, "players"); LE(pl, 360, -1); VList(pl, 6, 14);
            lCount = Txt(pl.transform, "Người chơi", 22, Theme.Gold, TextAnchor.MiddleLeft, true); LE(lCount, -1, 34);
            lPlayers = New("list", pl.transform); VList(lPlayers, 4); LE(lPlayers, -1, -1, -1, 1);
            // thẻ chế độ
            var mid = New("mid", body); LE(mid, -1, -1, 1); VList(mid, 14, 0, TextAnchor.UpperLeft);
            lCards = New("cards", mid); HList(lCards, 18, 0, TextAnchor.UpperLeft, true); LE(lCards, -1, 340);
            var opts = Panel(mid, "opts", null, false); VList(opts, 6, 18); LE(opts, -1, -1);
            OptRow(opts.transform, "Vai của bạn", "role", new[] { "random", "Ngẫu nhiên", "monkey", "Khỉ", "monster", "Quái Khỉ" });
            OptRow(opts.transform, "Độ khó máy", "diff", new[] { "de", "Dễ", "vua", "Vừa", "kho", "Khó" });
            OptRow(opts.transform, "Số người", "players", new[] { "6", "6", "8", "8", "10", "10" });
            OptRow(opts.transform, "Map", "map", new[] { "tam", "Tầng 0", "glb", "Map của bạn" });
            var note = Txt(opts.transform, I18n.En ? "Tầng 0: your Backrooms map, doubled, about 126 × 193 m, 2 gates. A map.glb of your own is not supported in the Unity version yet." : "Tầng 0: map Backrooms của bạn, nhân đôi, khoảng 126 × 193 m, 2 cổng. Bản Unity chưa đọc được map.glb của riêng bạn.", 16, Theme.Mut, TextAnchor.UpperLeft, false, "note", false); LE(note, -1, 44);
            var row = New("btns", mid); HList(row, 14, 0, TextAnchor.MiddleRight); LE(row, -1, 64);
            var spc = New("sp", row); LE(spc, -1, -1, 1);
            Btn(row, "Rời sảnh", () => { LeaveLobby(); Show("menu"); }, "sec", 22, 220, 58);
            Btn(row, "Vào ván ngay", () => FinishLobby(), "main", 22, 260, 58);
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
                if (key == "map" && v == "glb") { b.interactable = false; Label(b).color = new Color(1, 1, 1, 0.35f); continue; }
                b.onClick.AddListener(() => { OnClickSfx(); SetOpt(key, v); MarkOpts(); if (key == "players" && !lbDone) { MakeBots(true); RenderLobby(); } });
            }
            optRows[key] = list; MarkOpts();
        }
        static string GetOpt(string key) => key == "role" ? Prefs.role : key == "diff" ? Prefs.diff : key == "players" ? Prefs.players.ToString() : Prefs.map;
        static void SetOpt(string key, string v)
        {
            if (key == "role") Prefs.role = v; else if (key == "diff") Prefs.diff = v; else if (key == "players") Prefs.players = int.Parse(v); else Prefs.map = v;
        }
        static readonly Dictionary<string, string[]> OPTV = new Dictionary<string, string[]> { ["role"] = new[] { "random", "monkey", "monster" }, ["diff"] = new[] { "de", "vua", "kho" }, ["players"] = new[] { "6", "8", "10" }, ["map"] = new[] { "tam", "glb" } };
        void MarkOpts() { foreach (var kv in optRows) for (int i = 0; i < kv.Value.Count; i++) SetOn(kv.Value[i], OPTV[kv.Key][i] == GetOpt(kv.Key)); }

        void MakeBots(bool keep)
        {
            var old = new List<LBot>(lbBots); lbBots.Clear();
            var names = new List<string>(Catalog.Names); for (int i = names.Count - 1; i > 0; i--) { int j = Random.Range(0, i + 1); (names[i], names[j]) = (names[j], names[i]); }
            for (int i = 0; i < Prefs.players - 1; i++)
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
            lCount.text = T("Người chơi " + (lbBots.Count + 1) + "/" + Prefs.players);
            void Row(string name, string fur, string vote, bool me)
            {
                var r = Img(lPlayers, me ? new Color(0.7f, 0.08f, 0.1f, 0.35f) : Theme.Card2, RoundS, "pl"); HList(r, 8, 6, TextAnchor.MiddleLeft); LE(r, -1, 40);
                Dot(r.transform, FurCol(fur), me);
                var t = Txt(r.transform, name, 19, me ? Theme.Gold : Theme.Ink, TextAnchor.MiddleLeft, me, "n", false); LE(t, -1, 28, 1);
                if (vote != null) { var ic = Img(r.transform, Color.white, ModeIcon(vote), "ic"); ic.preserveAspect = true; LE(ic, 24, 24); }
                var v = Txt(r.transform, vote != null ? Catalog.Mode(vote).name : "đang chọn…", 16, Theme.Mut, TextAnchor.MiddleRight); LE(v, 110, 28);
            }
            Row(T("Bạn"), Prefs.fur, lbMe, true);
            foreach (var b in lbBots) Row(b.name, b.fur, b.vote, false);
            Clear(lCards);
            foreach (var m in Catalog.Modes)
            {
                string k = m.id; bool on = lbMe == k, win = lbWin >= 0 && lbWinMode == k;
                var c = HasKit ? ArtPanel(lCards, "card-" + k, on ? new Color(0.62f, 0.22f, 0.2f, 1) : (Color?)null) : Panel(lCards, "card-" + k, on ? new Color(0.3f, 0.05f, 0.06f, 0.97f) : Theme.Card, true);
                var bt = c.gameObject.AddComponent<Button>(); bt.targetGraphic = c;
                bt.onClick.AddListener(() => { if (lbDone) return; Sfx.Play("vote"); lbMe = k; RenderLobby(); });
                if (on || win) { var o = c.gameObject.AddComponent<Outline>(); o.effectColor = win ? Theme.Green : Theme.Gold; o.effectDistance = new Vector2(3, -3); }
                VList(c, 6, 4, TextAnchor.UpperCenter); LE(c, -1, 340, 1);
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

        // ---------------- tủ đồ
        string shTab = "khi"; RectTransform shList; Text shLv; Image shBar; readonly List<Button> shTabs = new List<Button>();
        static readonly string[] TABS = { "khi", "Khỉ", "tp", "Trang phục", "quai", "Quái Khỉ", "vk", "Vũ khí quái" };
        void BuildShop()
        {
            var s = Scr("shop", false);
            var p = Panel(s, "panel"); var rt = p.rectTransform; rt.anchorMin = new Vector2(0, 0); rt.anchorMax = new Vector2(0, 1); rt.pivot = new Vector2(0, 0.5f); rt.sizeDelta = new Vector2(860, -120); rt.anchoredPosition = new Vector2(70, 0);
            VList(p, 14, 26);
            H2(p.transform, "Tủ đồ", 36);
            shLv = Txt(p.transform, "", 19, Theme.Mut, TextAnchor.MiddleLeft, false, "lv", false); LE(shLv, -1, 28);
            var bar = Img(p.transform, new Color(0, 0, 0, 0.45f), Round, "lvbar"); LE(bar, -1, 12);
            shBar = Img(bar.transform, Theme.Gold, Round, "fill"); Fill(shBar.rectTransform);
            var tabs = New("tabs", p.transform); HList(tabs, 8, 0); LE(tabs, -1, 50); shTabs.Clear();
            for (int i = 0; i < TABS.Length; i += 2) { string id = TABS[i]; shTabs.Add(Btn(tabs, TABS[i + 1], () => { shTab = id; RenderShop(); }, "opt", 20, 196, 48)); }
            var sv = New("scroll", p.transform); LE(sv, -1, -1, -1, 1);
            shList = Scroll(sv, out _); Fill((RectTransform)shList.parent);
            var g = shList.gameObject.AddComponent<GridLayoutGroup>(); g.cellSize = new Vector2(190, 250); g.spacing = new Vector2(12, 12); g.padding = new RectOffset(4, 4, 4, 4);
            Fit(shList);
            var row = New("btns", p.transform); HList(row, 10, 0, TextAnchor.MiddleRight); LE(row, -1, 70);
            var sp = New("sp", row); LE(sp, -1, -1, 1);
            ImgBtn(row, "Xong", "Xong", () => { R.SetFocus("menu"); Show("menu"); }, 186, 70);
        }
        void RenderShop()
        {
            if (!shList) return;
            for (int i = 0; i < shTabs.Count; i++) SetOn(shTabs[i], TABS[i * 2] == shTab);
            R.SetFocus(shTab == "vk" || shTab == "quai" ? "quai" : "khi"); R.RefreshShow();
            Clear(shList);
            if (shLv)
            {
                int lv = Prefs.Lv;
                if (!Prefs.Ranked) shLv.text = L("Chơi offline: mở sẵn tất cả. Đăng nhập online để lên cấp và mở khoá dần.", "Offline: everything is open. Log in online to level up and unlock as you go.");
                else if (lv >= Progress.MaxLevel) shLv.text = L("Cấp " + lv + " (tối đa) · " + Prefs.coins + " chuối", "Level " + lv + " (max) · " + Prefs.coins + " bananas");
                else shLv.text = L("Cấp " + lv + " · " + Prefs.coins + "/" + Progress.Need(lv + 1) + " chuối tới cấp " + (lv + 1), "Level " + lv + " · " + Prefs.coins + "/" + Progress.Need(lv + 1) + " bananas to level " + (lv + 1));
                float k = Prefs.Ranked ? Progress.Frac(Prefs.coins) : 1;
                var r = shBar.rectTransform; r.anchorMin = Vector2.zero; r.anchorMax = new Vector2(Mathf.Clamp01(k), 1); r.offsetMin = r.offsetMax = Vector2.zero;
            }
            if (shTab == "tp")
            {
                ShopCard(Pic("shop/fur_" + Prefs.fur + "_hat.png"), "Mũ thợ mỏ", Prefs.hat ? "Đang đội · bấm để tháo" : "Không đội · bấm để đội", Prefs.hat, Color.gray, () => { Prefs.hat = !Prefs.hat; RenderShop(); });
                ShopCard(Pic("shop/fur_" + Prefs.fur + "_scarf.png"), "Khăn quàng sao", Prefs.scarf ? "Đang quàng · bấm để tháo" : "Không quàng · bấm để quàng", Prefs.scarf, Color.gray, () => { Prefs.scarf = !Prefs.scarf; RenderShop(); });
                return;
            }
            bool khi = shTab == "khi", vk = shTab == "vk";
            var list = khi ? Catalog.Fur : vk ? Catalog.Weap : Catalog.Skin;
            foreach (var f in list)
            {
                string id = f.id; bool on = (khi ? Prefs.fur : vk ? Prefs.weap : Prefs.skin) == id;
                string pic = khi ? "shop/fur_" + id + "_" + Prefs.GearPic + ".png" : vk ? "shop/weap_" + id + ".png" : "shop/skin_" + id + ".png";
                bool open = Prefs.Open(f);
                ShopCard(Pic(pic), f.name, on ? T("Đang dùng") : open ? T("Bấm để dùng") : L("Khoá · mở ở cấp " + f.lv, "Locked · opens at level " + f.lv), on, Cv.Hex((int)f.c), () =>
                {
                    if (!open) { Toast(L("Lên cấp " + f.lv + " để mở. Chơi online để nhận chuối.", "Reach level " + f.lv + " to unlock. Play online to earn bananas.")); return; }
                    if (khi) Prefs.fur = id; else if (vk) Prefs.weap = id; else Prefs.skin = id;
                    RenderShop();
                }, !open);
            }
        }
        static Sprite Pic(string rel) => UiArt.Get(rel);
        void ShopCard(Sprite pic, string name, string sub, bool on, Color c, System.Action click, bool locked = false)
        {
            var d = Img(shList, on ? new Color(0.35f, 0.06f, 0.07f, 0.95f) : Theme.Card2, Round, "item", true);
            var b = d.gameObject.AddComponent<Button>(); b.targetGraphic = d; b.onClick.AddListener(() => { OnClickSfx(); click(); });
            if (on) { var o = d.gameObject.AddComponent<Outline>(); o.effectColor = Theme.Gold; o.effectDistance = new Vector2(2, -2); }
            var im = Img(d.transform, pic ? Color.white : c, pic ? pic : Round, "pic"); im.preserveAspect = pic; At(im.rectTransform, 0.5f, 1, 160, 160, 0, -10);
            var t = Txt(d.transform, name, 18, Theme.Ink, TextAnchor.MiddleCenter, true); At(t.rectTransform, 0.5f, 0, 180, 30, 0, 44);
            var s = Txt(d.transform, sub, 13, on ? Theme.Gold : Theme.Mut, TextAnchor.MiddleCenter, false, "text", false); At(s.rectTransform, 0.5f, 0, 180, 36, 0, 8);
            if (locked)
            {
                im.color = new Color(0.25f, 0.22f, 0.22f, 1); // tối hình đồ đang khoá
                var lk = Img(d.transform, new Color(0, 0, 0, 0.6f), Round, "lock"); At(lk.rectTransform, 0.5f, 1, 120, 44, 0, -70);
                var lt = Txt(lk.transform, "KHOÁ", 22, Theme.Gold, TextAnchor.MiddleCenter, true); Fill(lt.rectTransform);
            }
        }

        // ---------------- cách chơi
        void BuildHelp()
        {
            var s = Scr("help", true, 1300, 920);
            var p = Panel(s, "panel"); At(p.rectTransform, 0.5f, 0.5f, 1240, 900); VList(p, 12, 28);
            H2(p.transform, "Cách chơi", 40);
            var sv = New("scroll", p.transform); LE(sv, -1, -1, -1, 1);
            var content = Scroll(sv, out _); Fill((RectTransform)content.parent); VList(content, 10, 6); Fit(content);
            var lines = I18n.En ? I18n.HelpEn : I18n.HelpVi; int at = 0;
            for (int i = 0; i < I18n.HelpTitles.Length; i++)
            {
                var card = Img(content, Theme.Card2, Round, "sec"); VList(card, 6, 16); Fit(card);
                var h = Txt(card.transform, I18n.HelpTitles[i], 24, Theme.Gold, TextAnchor.MiddleLeft, true); LE(h, -1, 34);
                for (int k = 0; k < I18n.HelpCounts[i] && at < lines.Length; k++, at++)
                {
                    var t = Txt(card.transform, "•  " + Keys(lines[at]), 19, Theme.Ink, TextAnchor.UpperLeft, false, "li", false); LE(t, -1, -1);
                }
            }
            var row = New("btns", p.transform); HList(row, 10, 0, TextAnchor.MiddleRight); LE(row, -1, 70);
            var sp = New("sp", row); LE(sp, -1, -1, 1);
            ImgBtn(row, "Xong", "Quay lại", () => Show(from == "pause" ? "pause" : "menu"), 186, 70);
        }

        // ---------------- cài đặt
        Slider oVol, oMus, oSens, oTs; Toggle oInv, oFp, oFull, oVib; readonly List<Button> oQual = new List<Button>(), oLang = new List<Button>();
        void BuildSettings()
        {
            var s = Scr("settings", true, 1100, 940);
            var p = Panel(s, "panel"); At(p.rectTransform, 0.5f, 0.5f, 980, 920); VList(p, 12, 30);
            H2(p.transform, "Cài đặt", 40);
            var sv = New("scroll", p.transform); LE(sv, -1, -1, -1, 1);
            var c = Scroll(sv, out _); Fill((RectTransform)c.parent); VList(c, 12, 4); Fit(c);
            bool tch = Platform.Touch;
            oVol = Slider(SetRow(c, "Âm lượng"), 0, 1, Prefs.vol, v => { Prefs.vol = v; R.ApplyAudio(); });
            oMus = Slider(SetRow(c, tch ? "Nhạc nền" : "Nhạc nền (M)"), 0, 1, Prefs.mus, v => { Prefs.mus = v; R.ApplyAudio(); });
            if (tch)
            {
                oTs = Slider(SetRow(c, "Độ nhạy vuốt nhìn"), 0.3f, 3, Prefs.tsens, v => Prefs.tsens = Mathf.Round(v * 10) / 10);
                oVib = Check(SetRow(c, "Rung khi quái ở gần"), Prefs.vib, v => Prefs.vib = v);
                var lb = SetRow(c, "Nút trên màn hình");
                Btn(lb, "Chỉnh vị trí, cỡ nút", () => OpenLayoutEditor(), "sec", 19, 300, 50);
            }
            else oSens = Slider(SetRow(c, "Độ nhạy chuột"), 0.2f, 3, Prefs.sens, v => Prefs.sens = Mathf.Round(v * 10) / 10);
            oInv = Check(SetRow(c, "Đảo chiều nhìn lên xuống"), Prefs.inv, v => Prefs.inv = v);
            oFp = Check(SetRow(c, tch ? "Góc nhìn thứ nhất" : "Góc nhìn thứ nhất (V)"), Prefs.fp, v => Prefs.fp = v);
            var q = SetRow(c, "Chất lượng hình"); oQual.Clear();
            string[] qa = { "Thap", "Thấp", "Vua", "Vừa", "Cao", "Cao" };
            for (int i = 0; i < 3; i++) { int v = i; var b = ImgBtn(q, qa[i * 2], qa[i * 2 + 1], () => { Prefs.qual = v; R.ApplyQuality(); RefreshSettings(); }, 160, 60); oQual.Add(b); }
            if (!Platform.Mobile) oFull = Check(SetRow(c, "Toàn màn hình (F11)"), Prefs.full, v => { Prefs.full = v; R.ApplyFull(); });
            var l = SetRow(c, "Ngôn ngữ"); oLang.Clear();
            oLang.Add(Btn(l, "Tiếng Việt", () => R.SetLang("vi"), "opt", 19, 170, 46, false));
            oLang.Add(Btn(l, "English", () => R.SetLang("en"), "opt", 19, 170, 46, false));
            var tu = SetRow(c, "Hướng dẫn");
            Btn(tu, "Chơi lại hướng dẫn", () => { Prefs.tut = false; R.PushSaveSoon(); Toast(T("Hướng dẫn sẽ hiện ở ván tới.")); }, "sec", 19, 300, 50);
            var note = Txt(c, "Đã đăng nhập thì cài đặt lưu vào tài khoản. Chưa đăng nhập thì chỉ giữ tới khi tắt game.", 16, Theme.Mut, TextAnchor.MiddleLeft); LE(note, -1, 30);
            var row = New("btns", p.transform); HList(row, 10, 0, TextAnchor.MiddleRight); LE(row, -1, 70);
            var sp = New("sp", row); LE(sp, -1, -1, 1);
            ImgBtn(row, "Xong", "Xong", () => { R.PushSaveSoon(); Show(from == "pause" ? "pause" : "menu"); }, 186, 70);
            RefreshSettings();
        }
        static RectTransform SetRow(Transform p, string label)
        {
            var r = New("row", p); HList(r, 14, 0, TextAnchor.MiddleLeft); LE(r, -1, 62);
            var t = Txt(r, label, 22, Theme.Ink, TextAnchor.MiddleLeft); LE(t, 330, 50);
            var box = New("ctl", r); HList(box, 10, 0, TextAnchor.MiddleLeft); LE(box, -1, 60, 1); return box;
        }
        public void RefreshSettings()
        {
            if (!oVol) return;
            oVol.SetValueWithoutNotify(Prefs.vol); oMus.SetValueWithoutNotify(Prefs.mus);
            if (oSens) oSens.SetValueWithoutNotify(Prefs.sens); if (oTs) oTs.SetValueWithoutNotify(Prefs.tsens);
            foreach (var sl in new[] { oVol, oMus, oSens, oTs }) { if (!sl) continue; var f = sl.transform.Find("fill area/fill"); if (f) f.GetComponent<Image>().fillAmount = Mathf.InverseLerp(sl.minValue, sl.maxValue, sl.value); }
            oInv.SetIsOnWithoutNotify(Prefs.inv); oFp.SetIsOnWithoutNotify(Prefs.fp); if (oFull) oFull.SetIsOnWithoutNotify(Prefs.full); if (oVib) oVib.SetIsOnWithoutNotify(Prefs.vib);
            for (int i = 0; i < oQual.Count; i++) SetOn(oQual[i], Prefs.qual == i);
            SetOn(oLang[0], !I18n.En); SetOn(oLang[1], I18n.En);
        }

        // ---------------- tạm dừng
        void BuildPause()
        {
            var s = Scr("pause", true, 700, 860);
            // tấm bảng vàng khung sắt của bạn làm nền; chưa có ảnh thì dùng khung tối như cũ
            var pnl = UiArt.Get("plank/panel_tam_dung.png");
            Graphic bgp = pnl != null ? Img(s, Color.white, pnl, "panel", true) : (Graphic)Panel(s, "panel");
            At(bgp.rectTransform, 0.5f, 0.5f, 600, 830);
            var col = New("col", bgp.transform); Fill(col, 50, 60, 50, 60); VList(col, 18, 0, TextAnchor.MiddleCenter, false, true);
            TitleArt(col, "tam_dung", "paused", "TẠM DỪNG", 110);
            var gap = New("gap", col); LE(gap, 10, 6);
            PlankBtn(col, "pause_choi_tiep", null, "Chơi tiếp", () => R.Resume(), 470, 84);
            PlankBtn(col, "pause_cai_dat", null, "Cài đặt", () => { from = "pause"; Show("settings"); }, 470, 84, "sec");
            PlankBtn(col, "pause_cach_choi", null, "Cách chơi", () => { from = "pause"; Show("help"); }, 470, 84, "sec");
            PlankBtn(col, "pause_ve_menu", null, "Về menu", () => R.ToMenu(), 470, 84, "red");
        }

        // ---------------- kết thúc ván
        RectTransform eTitle, eStats, eTable, eSum, eLv; Text eWhy, eLvT, eLvUp; Image eLvBar; Button eMenu, eAgain;
        public int lvBefore = 1; // cấp trước khi máy chủ cộng chuối của ván vừa xong
        void BuildEnd()
        {
            var s = Scr("end", true, 1300, 1010);
            var p = Panel(s, "panel"); At(p.rectTransform, 0.5f, 0.5f, 1240, 1000); VList(p, 10, 26, TextAnchor.UpperCenter);
            eTitle = New("title", p.transform); HList(eTitle, 0, 0, TextAnchor.MiddleCenter); LE(eTitle, -1, 130);
            eWhy = Txt(p.transform, "", 26, Theme.Ink, TextAnchor.MiddleCenter, false, "why", false); LE(eWhy, -1, 44);
            // ô số lớn: thoát, còn sống, bị bắt, quái bắt, cứu bạn
            eSum = New("sum", p.transform); HList(eSum, 12, 0, TextAnchor.MiddleCenter); LE(eSum, -1, 104);
            // cấp độ (chỉ khi chơi bằng tài khoản)
            eLv = New("lv", p.transform); VList(eLv, 4); LE(eLv, -1, 74);
            var lr = New("lr", eLv); HList(lr, 12, 0, TextAnchor.MiddleLeft); LE(lr, -1, 30);
            eLvT = Txt(lr, "", 20, Theme.Ink, TextAnchor.MiddleLeft, true, "t", false); LE(eLvT, 520, 30);
            eLvUp = Txt(lr, "", 20, Theme.Gold, TextAnchor.MiddleLeft, true, "up", false); LE(eLvUp, -1, 30, 1);
            var lb = Img(eLv, new Color(0, 0, 0, 0.45f), Round, "bar"); LE(lb, -1, 14);
            eLvBar = Img(lb.transform, Theme.Gold, Round, "fill"); Fill(eLvBar.rectTransform);
            var cols = New("cols", p.transform); HList(cols, 24, 0, TextAnchor.UpperLeft); LE(cols, -1, -1, -1, 1);
            eStats = New("stats", cols); VList(eStats, 6); LE(eStats, 440, -1);
            var tv = New("table", cols); LE(tv, -1, -1, 1, 1);
            eTable = Scroll(tv, out _); Fill((RectTransform)eTable.parent); VList(eTable, 2); Fit(eTable);
            var row = New("btns", p.transform); HList(row, 18, 0, TextAnchor.MiddleCenter); LE(row, -1, 84);
            eMenu = Btn(row, "Về menu", () => R.ToMenu(), "sec", 22, 240, 64);
            eAgain = Btn(row, "Chơi lại", () => R.PlayAgain(), "main", 30, 420, 80);
        }
        public void ShowEnd(Game G, string role0)
        {
            endOnline = false; Label(eMenu).text = T("Về menu"); Label(eAgain).text = T("Chơi lại");
            var p = G.player; var r = Rewards.Compute(G, p, role0, I18n.En);
            bool won = r.won;
            Clear(eTitle);
            // ảnh tiêu đề của bạn theo ngôn ngữ; cặp nào chưa có ảnh (VICTORY tiếng Anh, THẤT BẠI tiếng Việt) thì dùng chữ cùng kiểu
            Sprite art = won && !I18n.En ? UiArt.Get("art/chien_thang.png") : !won && I18n.En ? UiArt.Get("art/defeat.png") : null;
            if (art) { var im = Img(eTitle, Color.white, art, "t"); im.preserveAspect = true; LE(im, 150 * art.rect.width / art.rect.height, 150); }
            else { var t = Txt(eTitle, won ? "VICTORY" : "THẤT BẠI", 96, won ? Theme.Gold : Theme.Blood2, TextAnchor.MiddleCenter, true, "t", false); Outline(t, 4); LE(t, 900, 150); }
            eWhy.text = T(G.overWhy + ".");
            EndSum(Rewards.Summary(G)); Show(eLv, false);
            Clear(eStats);
            var lines = new List<string>(r.lines); lines.Add("Chơi offline nên chuối không được cộng vào tài khoản.");
            foreach (var l in lines) { var t = Txt(eStats, StripEmoji(T(l)), 20, Theme.Ink, TextAnchor.UpperLeft, false, "l", false); LE(t, 440, -1); }
            Clear(eTable);
            TRow(new[] { T("Tên"), T("Vai"), T("Kết quả"), T("Thời gian sống") }, null, true, false);
            var order = new List<Char>(G.chars);
            int Rank(Char c) => c.escaped ? 0 : (!c.monster && c.alive) ? 1 : (c.monster && !c.infected) ? 3 : 2;
            order.Sort((a, b) => Rank(a) != Rank(b) ? Rank(a) - Rank(b) : b.st.alive.CompareTo(a.st.alive));
            foreach (var c in order)
            {
                bool big = c.monster && !c.infected;
                string res; Color rc;
                if (c.escaped) { res = "Đã thoát"; rc = Theme.Green; } else if (big) { res = "Bắt " + c.st.catches + " con"; rc = Theme.Gold; }
                else if (c.infected) { res = "Bị nhiễm"; rc = Theme.Red; } else if (!c.alive) { res = "Bị bắt"; rc = Theme.Red; } else { res = "Còn sống"; rc = Theme.Green; }
                TRow(new[] { c.name, T(big ? Catalog.MonsterName : c.infected ? "Khỉ nhiễm" : "Khỉ"), T(res), big ? "" : Mmss(c.st.alive) }, rc, false, c.isPlayer);
            }
            Show("end");
        }
        void EndSum(int[] v)
        {
            Clear(eSum); if (v == null || v.Length < 5) return;
            string[] lab = { "Đã thoát", "Còn sống", "Bị bắt", "Quái bắt được", "Lần cứu bạn" };
            Color[] col = { Theme.Green, Theme.Green, Theme.Red, Theme.Gold, Theme.Gold };
            for (int i = 0; i < 5; i++)
            {
                var g = Img(eSum, Theme.Card2, Round, "tile"); LE(g, 210, 100); VList(g, 0, 8, TextAnchor.MiddleCenter);
                var n = Txt(g.transform, v[i].ToString(), 44, col[i], TextAnchor.MiddleCenter, true, "n", false); LE(n, -1, 54);
                var t = Txt(g.transform, lab[i], 17, Theme.Mut, TextAnchor.MiddleCenter); LE(t, -1, 24);
            }
        }
        // thanh cấp sau ván online: cấp mới, chuối tới cấp sau, đồ vừa mở khoá
        public void EndLevel(int lv0, int coins)
        {
            Show(eLv, true);
            int lv = Progress.Level(coins);
            eLvT.text = lv >= Progress.MaxLevel ? L("Cấp " + lv + " (tối đa)", "Level " + lv + " (max)") : L("Cấp " + lv + " · " + coins + "/" + Progress.Need(lv + 1) + " chuối tới cấp " + (lv + 1), "Level " + lv + " · " + coins + "/" + Progress.Need(lv + 1) + " bananas to level " + (lv + 1));
            var r = eLvBar.rectTransform; r.anchorMin = Vector2.zero; r.anchorMax = new Vector2(Mathf.Clamp01(Progress.Frac(coins)), 1); r.offsetMin = r.offsetMax = Vector2.zero;
            if (lv > lv0)
            {
                var names = new List<string>(); foreach (var it in Progress.Unlocked(lv0, lv)) names.Add(I18n.En && it.nameEn != null ? it.nameEn : it.name);
                eLvUp.text = L("LÊN CẤP " + lv + "!", "LEVEL UP " + lv + "!") + (names.Count > 0 ? L(" Mở khoá: ", " Unlocked: ") + string.Join(", ", names) : "");
                Sfx.Play("win");
            }
            else eLvUp.text = "";
        }
        void TRow(string[] cells, Color? rc, bool head, bool me)
        {
            var r = Img(eTable, me ? new Color(0.7f, 0.08f, 0.1f, 0.35f) : head ? new Color(0, 0, 0, 0) : Theme.Card2, RoundS, "tr"); HList(r, 6, 6); LE(r, -1, 38);
            float[] w = { 230, 170, 160, 150 };
            for (int i = 0; i < cells.Length; i++)
            {
                var t = Txt(r.transform, cells[i], head ? 17 : 19, head ? Theme.Mut : i == 2 && rc.HasValue ? rc.Value : me ? Theme.Gold : Theme.Ink, TextAnchor.MiddleLeft, head || me, "c", false); LE(t, w[i], 30);
            }
        }
        public static string Mmss(float s) { int t = Mathf.Max(0, Mathf.FloorToInt(s)); return (t / 60) + ":" + (t % 60).ToString("00"); }
        // phông DejaVu không có hình emoji: đổi 🍌 thành chữ
        public static string StripEmoji(string s) => s == null ? s : s.Replace("🍌", I18n.En ? "bananas" : "chuối").Replace("🎯", "").Replace("🤚", "").Replace("💨", "").Replace("📢", "");

        // ---------------- màn giới thiệu vai
        Image rvIc; Text rvMode, rvRole, rvSub; float rvT;
        void BuildReveal()
        {
            var s = Scr("reveal", false);
            var col = New("col", s); At(col, 0.5f, 0.42f, 1300, 600); VList(col, 10, 0, TextAnchor.MiddleCenter, true, true);
            rvIc = Img(col, Color.white, null, "ic"); rvIc.preserveAspect = true; LE(rvIc, -1, 150);
            rvMode = Txt(col, "", 34, Theme.Ink, TextAnchor.MiddleCenter, true, "mode", false); Outline(rvMode, 2); LE(rvMode, -1, 50);
            rvRole = Txt(col, "", 84, Theme.Gold, TextAnchor.MiddleCenter, true, "role", false); Outline(rvRole, 4); LE(rvRole, -1, 110);
            rvSub = Txt(col, "", 26, Theme.Ink, TextAnchor.MiddleCenter, false, "sub", false); Outline(rvSub, 2); LE(rvSub, -1, 80);
        }
        public void ShowReveal(Game G, string monName)
        {
            var p = G.player; bool mon = p.monster; string m = G.mode;
            rvIc.sprite = ModeIcon(m); rvIc.color = rvIc.sprite ? Color.white : Color.clear;
            rvMode.text = T("CHẾ ĐỘ " + Catalog.Mode(m).name.ToUpperInvariant());
            rvRole.text = T(mon ? "BẠN LÀ " + Catalog.MonsterName.ToUpperInvariant() : "BẠN LÀ KHỈ"); rvRole.color = mon ? Cv.Hex(0xff4a32) : Theme.Gold;
            string sub = mon
                ? (m == "song" ? "Bắt hết khỉ trước khi chúng chạy ra. Canh cửa thoát (mũi tên đỏ) và cầu dao." : m == "nhiem" ? "Bắt khỉ để biến chúng thành quái đi săn cùng bạn." : "Canh trạm điện và chìa khoá. Đừng để khỉ mang chìa tới cổng.")
                : (m == "song" ? "Trốn đi. Khi còn 75 giây, cửa thoát mở. Bật cầu dao (giữ E) để cửa mở sớm hơn." : m == "nhiem" ? "Đừng để bị bắt, khỉ bị bắt sẽ hoá quái." : "Sửa 4 trạm điện (giữ E), rồi mang chìa khoá tới cổng để mở.");
            rvSub.text = (monName != null ? T(monName + " được chọn làm " + Catalog.MonsterName + ". ") : "") + T(sub);
            hModeIc.sprite = rvIc.sprite;
            rvT = 0; Show("reveal");
        }
        public void TickReveal(float dt)
        {
            if (cur != "reveal") return;
            rvT += dt;
            // hiện lần lượt từng dòng
            float a(float t0) => Mathf.Clamp01((rvT - t0) / 0.35f);
            rvIc.transform.localScale = Vector3.one * Mathf.Lerp(0.6f, 1, a(0)); SetA(rvIc, a(0));
            SetA(rvMode, a(0.25f)); SetA(rvRole, a(0.55f)); SetA(rvSub, a(1.0f));
            rvRole.transform.localScale = Vector3.one * Mathf.Lerp(1.4f, 1, a(0.55f));
        }
        static void SetA(Graphic g, float a) { var c = g.color; c.a = a; g.color = c; }

        // ---------------- màn chờ tải
        Text loadT;
        void BuildLoad()
        {
            var s = Scr("load", false);
            var bg = Img(s, Cv.Hex(0x060608), null, "bg", true); Fill(bg.rectTransform);
            loadT = Txt(s, "Đang tải…", 30, Theme.Ink, TextAnchor.MiddleCenter, true, "t"); At(loadT.rectTransform, 0.5f, 0.5f, 1200, 80);
        }
        public void SetLoad(string text) { if (loadT) loadT.text = T(text); }
    }
}
