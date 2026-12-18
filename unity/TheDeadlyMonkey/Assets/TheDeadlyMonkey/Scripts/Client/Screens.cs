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
        public string cur; public string from = "menu";
        public const string Version = "bản Unity 4";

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
        RectTransform Scr(string id, bool dim = true)
        {
            var rt = Fill(New("scr-" + id, root));
            if (dim) { var d = Img(rt, new Color(0.01f, 0.01f, 0.02f, 0.72f), null, "dim", true); Fill(d.rectTransform); }
            scr[id] = rt; rt.gameObject.SetActive(false); return rt;
        }
        static Text H2(Transform p, string s, int size = 40) { var t = Txt(p, s, size, Theme.Ink, TextAnchor.MiddleLeft, true, "h2"); LE(t, -1, size + 18); return t; }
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
            var s = Scr("menu", false);
            // nền mờ phía trái cho chữ dễ đọc, bên phải để lộ khỉ và Quái Khỉ đứng trong hành lang
            var shade = Img(s, new Color(0, 0, 0, 0.72f), FadeR, "shade"); shade.raycastTarget = false; shade.rectTransform.anchorMin = Vector2.zero; shade.rectTransform.anchorMax = new Vector2(0.6f, 1); shade.rectTransform.offsetMin = shade.rectTransform.offsetMax = Vector2.zero;
            var col = New("col", s); At(col, 0, 0.5f, 620, 1000, 110, 0, 0, 0.5f); VList(col, 14, 0, TextAnchor.MiddleLeft, false, true);
            var logo = UiArt.Get("logo.png");
            if (logo) { var im = Img(col, Color.white, logo, "logo"); im.preserveAspect = true; LE(im, 600, 600 * logo.rect.height / logo.rect.width); }
            else { var t = Txt(col, "THE DEADLY MONKEY", 64, Theme.Gold, TextAnchor.MiddleLeft, true, "logo", false); Outline(t, 3); LE(t, 600, 90); }
            var sub = Txt(col, "Đu bằng hai tay, trốn khỏi Quái Khỉ, tìm cửa thoát.", 24, Theme.Mut, TextAnchor.MiddleLeft, false, "sub"); LE(sub, 600, 44);
            var gap = New("gap", col); LE(gap, 10, 10);
            ImgBtn(col, "Choi_icon", "▶ Chơi", () => { from = "menu"; OpenLobby(); }, 450, 75);
            if (R.onlineAvailable) Btn(col, "Chơi online", () => R.OpenOnline(), "sec", 24, 450, 56);
            ImgBtn(col, "Tu_do", "Tủ đồ", () => { shTab = "khi"; Show("shop"); }, 450, 75);
            ImgBtn(col, "Cach_choi", "Cách chơi", () => { from = "menu"; Show("help"); }, 450, 75);
            ImgBtn(col, "Cai_dat", "Cài đặt", () => { from = "menu"; Show("settings"); }, 450, 75);
            ImgBtn(col, "Thoat", "Thoát", () => R.Quit(), 450, 75);
            mFoot = Txt(s, "", 20, Theme.Mut, TextAnchor.LowerLeft, false, "foot"); At(mFoot.rectTransform, 0, 0, 900, 70, 110, 24);
            var ver = Txt(s, Version, 18, Theme.Mut, TextAnchor.LowerRight, false, "ver"); At(ver.rectTransform, 1, 0, 300, 30, -24, 16);
            // thẻ "có gì mới"
            var news = Panel(s, "news"); At(news.rectTransform, 1, 0, 560, 10, -36, 60); VList(news, 8, 20, TextAnchor.UpperLeft); Fit(news);
            var nh = Txt(news.transform, "Bản Unity · có gì mới", 22, Theme.Gold, TextAnchor.MiddleLeft, true); LE(nh, -1, 34);
            NewsRow(news.transform, "C#", I18n.En ? "Rebuilt in Unity C#, the same rules will run on the online server" : "Làm lại bằng Unity C#, luật chơi dùng chung với máy chủ online");
            NewsRow(news.transform, "Shift", I18n.En ? "Monster and cubs run faster, the monster is still faster" : "Quái Khỉ và khỉ con chạy nhanh hơn, quái vẫn nhanh hơn khỉ");
            NewsRow(news.transform, I18n.En ? "Right click" : "Chuột phải", T("Đang cầm khỉ: đổi cầm 1 tay / 2 tay"));
            NewsRow(news.transform, "G", T("Nhổ tay khỉ con rồi cầm tay đó làm vũ khí"));
        }
        static void NewsRow(Transform p, string k, string v)
        {
            var r = New("ni", p); HList(r, 12, 0, TextAnchor.UpperLeft); LE(r, -1, -1);
            var kb = Txt(r, k, 18, Theme.Gold, TextAnchor.UpperLeft, true, "k", false); LE(kb, 130, -1);
            var t = Txt(r, v, 18, Theme.Ink, TextAnchor.UpperLeft, false, "v", false); LE(t, 380, -1);
        }
        public void RefreshMenu()
        {
            if (!mFoot) return;
            mFoot.text = ModelLib.note.Count > 0 ? T("Đã nạp model của bạn: " + string.Join(", ", ModelLib.note) + ".")
                : T("Chơi một mình với máy, không cần mạng. Bấm M để bật hoặc tắt nhạc. Bỏ model của bạn vào thư mục models để thay hình.");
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
            var top = New("top", s); At(top, 0.5f, 1, 1500, 110, 0, -40); HList(top, 20, 0, TextAnchor.MiddleLeft);
            TitleArt(top, "sanh_cho", "lobby", "SẢNH CHỜ", 92);
            var sp = New("sp", top); LE(sp, -1, -1, 1);
            lTimer = Txt(top, "12", 64, Theme.Gold, TextAnchor.MiddleRight, true, "timer", false); Outline(lTimer, 3); LE(lTimer, 140, 92);
            // danh sách người chơi
            var pl = Panel(s, "players"); At(pl.rectTransform, 0.5f, 1, 330, 720, -585, -170, 0.5f, 1); VList(pl, 6, 18);
            lCount = Txt(pl.transform, "Người chơi", 22, Theme.Gold, TextAnchor.MiddleLeft, true); LE(lCount, -1, 34);
            lPlayers = New("list", pl.transform); VList(lPlayers, 4); LE(lPlayers, -1, -1, -1, 1);
            // thẻ chế độ
            var mid = New("mid", s); At(mid, 0.5f, 1, 1130, 760, 180, -170, 0.5f, 1); VList(mid, 18, 0, TextAnchor.UpperLeft);
            lCards = New("cards", mid); HList(lCards, 18, 0, TextAnchor.UpperLeft, true); LE(lCards, -1, 330);
            var opts = Panel(mid, "opts", null, false); VList(opts, 6, 18); LE(opts, -1, -1);
            OptRow(opts.transform, "Vai của bạn", "role", new[] { "random", "Ngẫu nhiên", "monkey", "Khỉ", "monster", "Quái Khỉ" });
            OptRow(opts.transform, "Độ khó máy", "diff", new[] { "de", "Dễ", "vua", "Vừa", "kho", "Khó" });
            OptRow(opts.transform, "Số người", "players", new[] { "6", "6", "8", "8", "10", "10" });
            OptRow(opts.transform, "Map", "map", new[] { "tam", "Tầng 0", "glb", "Map của bạn" });
            var note = Txt(opts.transform, I18n.En ? "Tầng 0: your Backrooms map, doubled, about 97 × 148 m, 2 gates. A map.glb of your own is not supported in the Unity version yet." : "Tầng 0: map Backrooms của bạn, nhân đôi, khoảng 97 × 148 m, 2 cổng. Bản Unity chưa đọc được map.glb của riêng bạn.", 16, Theme.Mut, TextAnchor.UpperLeft, false, "note", false); LE(note, -1, 44);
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
                var c = Panel(lCards, "card-" + k, on ? new Color(0.3f, 0.05f, 0.06f, 0.97f) : Theme.Card, true);
                var bt = c.gameObject.AddComponent<Button>(); bt.targetGraphic = c;
                bt.onClick.AddListener(() => { if (lbDone) return; Sfx.Play("vote"); lbMe = k; RenderLobby(); });
                if (on || win) { var o = c.gameObject.AddComponent<Outline>(); o.effectColor = win ? Theme.Green : Theme.Gold; o.effectDistance = new Vector2(3, -3); }
                VList(c, 8, 18, TextAnchor.UpperCenter); LE(c, -1, 330, 1);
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
        string shTab = "khi"; RectTransform shList; readonly List<Button> shTabs = new List<Button>();
        static readonly string[] TABS = { "khi", "Khỉ", "tp", "Trang phục", "quai", "Quái Khỉ", "vk", "Vũ khí quái" };
        void BuildShop()
        {
            var s = Scr("shop", false);
            var p = Panel(s, "panel"); var rt = p.rectTransform; rt.anchorMin = new Vector2(0, 0); rt.anchorMax = new Vector2(0, 1); rt.pivot = new Vector2(0, 0.5f); rt.sizeDelta = new Vector2(860, -120); rt.anchoredPosition = new Vector2(70, 0);
            VList(p, 14, 26);
            H2(p.transform, "Tủ đồ · tất cả miễn phí", 36);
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
                ShopCard(Pic(pic), f.name, on ? "Đang dùng" : "Miễn phí · bấm để dùng", on, Cv.Hex((int)f.c), () =>
                {
                    if (khi) Prefs.fur = id; else if (vk) Prefs.weap = id; else Prefs.skin = id;
                    RenderShop();
                });
            }
        }
        static Sprite Pic(string rel) => UiArt.Get(rel);
        void ShopCard(Sprite pic, string name, string sub, bool on, Color c, System.Action click)
        {
            var d = Img(shList, on ? new Color(0.35f, 0.06f, 0.07f, 0.95f) : Theme.Card2, Round, "item", true);
            var b = d.gameObject.AddComponent<Button>(); b.targetGraphic = d; b.onClick.AddListener(() => { OnClickSfx(); click(); });
            if (on) { var o = d.gameObject.AddComponent<Outline>(); o.effectColor = Theme.Gold; o.effectDistance = new Vector2(2, -2); }
            var im = Img(d.transform, pic ? Color.white : c, pic ? pic : Round, "pic"); im.preserveAspect = pic; At(im.rectTransform, 0.5f, 1, 160, 160, 0, -10);
            var t = Txt(d.transform, name, 18, Theme.Ink, TextAnchor.MiddleCenter, true); At(t.rectTransform, 0.5f, 0, 180, 30, 0, 44);
            var s = Txt(d.transform, sub, 13, on ? Theme.Gold : Theme.Mut, TextAnchor.MiddleCenter); At(s.rectTransform, 0.5f, 0, 180, 36, 0, 8);
        }

        // ---------------- cách chơi
        void BuildHelp()
        {
            var s = Scr("help");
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
        Slider oVol, oMus, oSens; Toggle oInv, oFp, oFull; readonly List<Button> oQual = new List<Button>(), oLang = new List<Button>();
        void BuildSettings()
        {
            var s = Scr("settings");
            var p = Panel(s, "panel"); At(p.rectTransform, 0.5f, 0.5f, 900, 760); VList(p, 12, 30);
            H2(p.transform, "Cài đặt", 40);
            oVol = Slider(SetRow(p.transform, "Âm lượng"), 0, 1, Prefs.vol, v => { Prefs.vol = v; R.ApplyAudio(); });
            oMus = Slider(SetRow(p.transform, "Nhạc nền (M)"), 0, 1, Prefs.mus, v => { Prefs.mus = v; R.ApplyAudio(); });
            oSens = Slider(SetRow(p.transform, "Độ nhạy chuột"), 0.2f, 3, Prefs.sens, v => Prefs.sens = Mathf.Round(v * 10) / 10);
            oInv = Check(SetRow(p.transform, "Đảo chuột lên xuống"), Prefs.inv, v => Prefs.inv = v);
            oFp = Check(SetRow(p.transform, "Góc nhìn thứ nhất (V)"), Prefs.fp, v => Prefs.fp = v);
            var q = SetRow(p.transform, "Chất lượng hình"); oQual.Clear();
            string[] qa = { "Thap", "Thấp", "Vua", "Vừa", "Cao", "Cao" };
            for (int i = 0; i < 3; i++) { int v = i; var b = ImgBtn(q, qa[i * 2], qa[i * 2 + 1], () => { Prefs.qual = v; R.ApplyQuality(); RefreshSettings(); }, 160, 60); oQual.Add(b); }
            oFull = Check(SetRow(p.transform, "Toàn màn hình (F11)"), Prefs.full, v => { Prefs.full = v; R.ApplyFull(); });
            var l = SetRow(p.transform, "Ngôn ngữ"); oLang.Clear();
            oLang.Add(Btn(l, "Tiếng Việt", () => R.SetLang("vi"), "opt", 19, 170, 46, false));
            oLang.Add(Btn(l, "English", () => R.SetLang("en"), "opt", 19, 170, 46, false));
            var row = New("btns", p.transform); HList(row, 10, 0, TextAnchor.MiddleRight); LE(row, -1, 70);
            var sp = New("sp", row); LE(sp, -1, -1, 1);
            ImgBtn(row, "Xong", "Xong", () => Show(from == "pause" ? "pause" : "menu"), 186, 70);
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
            oVol.SetValueWithoutNotify(Prefs.vol); oMus.SetValueWithoutNotify(Prefs.mus); oSens.SetValueWithoutNotify(Prefs.sens);
            foreach (var sl in new[] { oVol, oMus, oSens }) { var f = sl.transform.Find("fill area/fill"); if (f) f.GetComponent<Image>().fillAmount = Mathf.InverseLerp(sl.minValue, sl.maxValue, sl.value); }
            oInv.SetIsOnWithoutNotify(Prefs.inv); oFp.SetIsOnWithoutNotify(Prefs.fp); oFull.SetIsOnWithoutNotify(Prefs.full);
            for (int i = 0; i < oQual.Count; i++) SetOn(oQual[i], Prefs.qual == i);
            SetOn(oLang[0], !I18n.En); SetOn(oLang[1], I18n.En);
        }

        // ---------------- tạm dừng
        void BuildPause()
        {
            var s = Scr("pause");
            var col = New("col", s); At(col, 0.5f, 0.5f, 560, 700); VList(col, 16, 0, TextAnchor.MiddleCenter, false, true);
            TitleArt(col, "tam_dung", "paused", "TẠM DỪNG", 150);
            Btn(col, "Chơi tiếp", () => R.Resume(), "main", 26, 400, 64);
            Btn(col, "Cài đặt", () => { from = "pause"; Show("settings"); }, "sec", 24, 400, 60);
            Btn(col, "Cách chơi", () => { from = "pause"; Show("help"); }, "sec", 24, 400, 60);
            Btn(col, "Về menu", () => R.ToMenu(), "red", 24, 400, 60);
        }

        // ---------------- kết thúc ván
        RectTransform eTitle, eStats, eTable; Text eWhy; Button eMenu, eAgain;
        void BuildEnd()
        {
            var s = Scr("end");
            var p = Panel(s, "panel"); At(p.rectTransform, 0.5f, 0.5f, 1240, 900); VList(p, 12, 30, TextAnchor.UpperCenter);
            eTitle = New("title", p.transform); HList(eTitle, 0, 0, TextAnchor.MiddleCenter); LE(eTitle, -1, 150);
            eWhy = Txt(p.transform, "", 26, Theme.Ink, TextAnchor.MiddleCenter, false, "why", false); LE(eWhy, -1, 44);
            var cols = New("cols", p.transform); HList(cols, 24, 0, TextAnchor.UpperLeft); LE(cols, -1, -1, -1, 1);
            eStats = New("stats", cols); VList(eStats, 6); LE(eStats, 440, -1);
            var tv = New("table", cols); LE(tv, -1, -1, 1, 1);
            eTable = Scroll(tv, out _); Fill((RectTransform)eTable.parent); VList(eTable, 2); Fit(eTable);
            var row = New("btns", p.transform); HList(row, 14, 0, TextAnchor.MiddleCenter); LE(row, -1, 70);
            eMenu = Btn(row, "Về menu", () => R.ToMenu(), "sec", 22, 260, 60);
            eAgain = Btn(row, "Chơi lại", () => R.PlayAgain(), "main", 24, 300, 60);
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
                ? (m == "song" ? "Bắt hết khỉ trước khi chúng chạy ra. Mũi tên chỉ chỗ cửa thoát sẽ mở, hãy canh nó." : m == "nhiem" ? "Bắt khỉ để biến chúng thành quái đi săn cùng bạn." : "Canh 4 trạm điện. Đừng để khỉ sửa xong và chạy ra cổng.")
                : (m == "song" ? "Trốn đi. Khi còn 75 giây, cửa thoát mở, chạy ra theo mũi tên xanh." : m == "nhiem" ? "Đừng để bị bắt, khỉ bị bắt sẽ hoá quái." : "Cùng bạn bè sửa 4 trạm điện (giữ E) để mở cổng.");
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
