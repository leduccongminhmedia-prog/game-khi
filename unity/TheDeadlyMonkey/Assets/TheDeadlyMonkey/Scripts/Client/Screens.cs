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
        public const string Version = "bản Unity 17";

        public static Ui Me;
        public Ui(GameRunner r)
        {
            R = r; Me = this;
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
            // mỗi màn dựng riêng: một màn lỗi thì ghi vào Console (tên màn) và các màn khác vẫn hiện
            Safe("HUD", BuildHud); Safe("menu", BuildMenu); Safe("lobby", BuildLobby); Safe("shop", BuildShop); Safe("help", BuildHelp); Safe("settings", BuildSettings);
            Safe("pause", BuildPause); Safe("end", BuildEnd); Safe("reveal", BuildReveal); Safe("topup", BuildTopup); Safe("admin", BuildAdmin); Safe("load", BuildLoad); Safe("online", BuildOnline); Safe("v15", BuildV15);
            lockHint = Txt(root, "Bấm chuột vào màn hình để điều khiển", 26, Theme.Ink, TextAnchor.MiddleCenter, true, "lock");
            At(lockHint.rectTransform, 0.5f, 0.5f, 900, 60, 0, -120); Outline(lockHint, 2); lockHint.gameObject.SetActive(false);
            fps = Txt(root, "", 16, Color.white, TextAnchor.UpperLeft, false, "fps", false); At(fps.rectTransform, 0, 1, 300, 30, 10, -8); fps.gameObject.SetActive(false); Outline(fps);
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
            cur = id;
            foreach (var kv in scr) Show(kv.Value, kv.Key == id);
            if (lockHint) lockHint.gameObject.SetActive(false);
            if (id == "menu") Safe("menu", RefreshMenu);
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
            var t = Txt(box, s.ToUpperInvariant() == s ? s : T(s).ToUpperInvariant(), size, Theme.Gold, TextAnchor.MiddleCenter, true, "h2", false); Fill(t.rectTransform, 0, 8, 0, 0);
            // tiêu đề kiểu kim loại: chữ khắc khuôn, đổ màu đồng từ trên xuống, viền tối và bóng đổ (thay cho vật liệu TextMeshPro)
            t.font = FDisp; t.color = Color.white; var g = t.gameObject.AddComponent<VGrad>(); g.top = Cv.Hex(0xf7e3a1); g.bottom = Cv.Hex(0xa86b1e);
            Outline(t, 3, 0.95f); var sh = t.gameObject.AddComponent<Shadow>(); sh.effectColor = new Color(0, 0, 0, 0.7f); sh.effectDistance = new Vector2(3, -4);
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
        Text mFoot, mPlayNote; Button mAdmin;
        readonly List<Button> oFps = new List<Button>(); Text oQualNote; static readonly int[] FPSV = { 0, 30, 60, 90, 120, -1 };
        void BuildMenu()
        {
            var s = Scr("menu", false, 1300, 900);
            // nền mờ phía trái cho chữ dễ đọc, bên phải để lộ khỉ và Quái Khỉ đứng trong hành lang
            var shade = Img(s, new Color(0, 0, 0, 0.72f), FadeR, "shade"); shade.raycastTarget = false; shade.rectTransform.anchorMin = Vector2.zero; shade.rectTransform.anchorMax = new Vector2(0.6f, 1); shade.rectTransform.offsetMin = shade.rectTransform.offsetMax = Vector2.zero;
            // bản 13: cột menu tự co lại cho vừa mọi khung hình (điện thoại ngang, cửa sổ thấp), các nút cùng bề rộng
            const float BW = 520;
            var col = New("col", s); At(col, 0, 0.5f, BW + 20, 900, 110, 0, 0, 0.5f); VList(col, 12, 0, TextAnchor.MiddleLeft, false, true); Fit(col);
            col.gameObject.AddComponent<FitScale>().margin = 40;
            var logo = UiArt.Get("logo.png");
            if (logo) { var im = Img(col, Color.white, logo, "logo"); im.preserveAspect = true; LE(im, BW, BW * logo.rect.height / logo.rect.width); }
            else { var t = Txt(col, "THE DEADLY MONKEY", 60, Theme.Gold, TextAnchor.MiddleLeft, true, "logo", false); Outline(t, 3); LE(t, BW, 84); }
            var sub = Txt(col, "Đu bằng hai tay, trốn khỏi Quái Khỉ, tìm cửa thoát.", 22, Theme.Mut, TextAnchor.MiddleLeft, false, "sub"); LE(sub, BW, 36);
            // chỉ chơi online. Một nút chính: chưa đăng nhập thì mở màn đăng nhập, đã đăng nhập thì vào sảnh phòng
            var play = PlankBtn(col, "menu_choi_online", "Choi_icon", "Chơi online", () => { from = "menu"; gateToHub = true; R.OpenOnline(); }, BW, 100);
            { var pt = play.GetComponentInChildren<Text>(); if (pt) { pt.fontSize = Mathf.Max(pt.fontSize, 38); } }
            mPlayNote = Txt(col, "", 18, Theme.Mut, TextAnchor.MiddleLeft, false, "playnote", false); LE(mPlayNote, BW, 26);
            if (GameRunner.OFFLINE_TEST) PlankBtn(col, "menu_choi_thu", null, L("Chơi thử offline", "Offline test"), OfflineModal, BW, 76, "sec"); // bản 16: tạm thời để thử
            PlankBtn(col, "menu_tu_do", "Tu_do", "Tủ đồ", () => { shTab = "khi"; Show("shop"); }, BW, 76);
            PlankBtn(col, "menu_cach_choi", "Cach_choi", "Cách chơi", () => { from = "menu"; Show("help"); }, BW, 76);
            PlankBtn(col, "menu_cai_dat", "Cai_dat", "Cài đặt", () => { from = "menu"; Show("settings"); }, BW, 76);
            mAdmin = PlankBtn(col, "menu_admin", null, "Quản trị", () => Show("admin"), BW, 70, "sec");
            if (!Platform.Mobile) PlankBtn(col, "menu_thoat", "Thoat", "Thoát", () => R.Quit(), BW, 76, "red"); // điện thoại không có nút thoát (hệ điều hành tự đóng app)
            mFoot = Txt(col, "", 17, Theme.Mut, TextAnchor.UpperLeft, false, "foot", false); LE(mFoot, BW, 48);
            // góc trên phải: cấp, ví chuối, nút Nạp
            var tb = TopBar(s, false); tb.anchorMin = tb.anchorMax = tb.pivot = new Vector2(1, 1); tb.anchoredPosition = new Vector2(-30, -26); tb.sizeDelta = new Vector2(560, 68);
            var ver = Txt(s, Version, 18, Theme.Mut, TextAnchor.LowerRight, false, "ver"); At(ver.rectTransform, 1, 0, 300, 30, -24, 16);
        }
        public void RefreshMenu()
        {
            if (!mFoot) return;
            mFoot.text = (ModelLib.note.Count > 0 ? T("Đã nạp model của bạn: " + string.Join(", ", ModelLib.note) + ".") + "\n" : "")
                + L("Máy chủ: ", "Server: ") + Net.url + (Platform.Touch ? "" : L(" · Bấm M để bật hoặc tắt nhạc", " · Press M to toggle music"));
            if (mAdmin) mAdmin.gameObject.SetActive(Prefs.admin && Net.LoggedIn);
            if (mPlayNote) mPlayNote.text = Net.LoggedIn ? (Net.EventMult > 1 ? L("SỰ KIỆN: chuối x" + Net.EventMult.ToString("0.#") + " đang diễn ra", "EVENT: bananas x" + Net.EventMult.ToString("0.#") + " is on") : L("Thiếu người thì máy chủ cho bot vào chỗ trống", "Empty slots are filled with bots"))
                : L("Đăng nhập hoặc tạo tài khoản để chơi", "Log in or create an account to play");
            RefreshWallet();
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
            OptRow(opts.transform, "Map", "map", new[] { "tam", "Tầng 0", "nho", "Tầng 0 nhỏ", "glb", "Map của bạn" });
            var note = Txt(opts.transform, I18n.En ? "Tầng 0: your Backrooms map doubled, about 126 × 193 m. Tầng 0 nhỏ: one room, about 125 × 94 m, at most 5 players, 4 stations. Your own map.glb is not supported in the Unity version yet." : "Tầng 0: map Backrooms của bạn nhân đôi, khoảng 126 × 193 m. Tầng 0 nhỏ: một phòng, khoảng 125 × 94 m, tối đa 5 người, 4 trạm điện. Bản Unity chưa đọc được map.glb của riêng bạn.", 16, Theme.Mut, TextAnchor.UpperLeft, false, "note", false); LE(note, -1, 44);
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
                if (key == "map" && v == "glb") { b.interactable = false; Label(b).color = new Color(1, 1, 1, 0.35f); continue; }
                b.onClick.AddListener(() => { OnClickSfx(); SetOpt(key, v); MarkOpts(); if ((key == "players" || key == "map") && !lbDone) { MakeBots(true); RenderLobby(); } });
            }
            optRows[key] = list; MarkOpts();
        }
        static string GetOpt(string key) => key == "role" ? Prefs.role : key == "diff" ? Prefs.diff : key == "players" ? Prefs.players.ToString() : Prefs.map;
        static void SetOpt(string key, string v)
        {
            if (key == "role") Prefs.role = v; else if (key == "diff") Prefs.diff = v; else if (key == "players") Prefs.players = int.Parse(v); else Prefs.map = v;
        }
        static readonly Dictionary<string, string[]> OPTV = new Dictionary<string, string[]> { ["role"] = new[] { "random", "monkey", "monster" }, ["diff"] = new[] { "de", "vua", "kho" }, ["players"] = new[] { "6", "8", "10" }, ["map"] = new[] { "tam", "nho", "glb" } };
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
                var c = HasKit ? ArtPanel(lCards, "card-" + k, on ? new Color(0.62f, 0.22f, 0.2f, 1) : (Color?)null) : Panel(lCards, "card-" + k, on ? new Color(0.3f, 0.05f, 0.06f, 0.97f) : Theme.Card, true);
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
            ("[R]", "[nút Gầm]", "[Roar]"), ("[G]", "[nút Xé]", "[Tear]"), ("[Q]", "[nút Thả]", "[Release]"), ("[Z]", "[nút Vật phẩm]", "[Item]"),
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
                var h = Txt(card.transform, I18n.En ? I18n.HelpTitlesEn[i] : I18n.HelpTitles[i], 24, Theme.Gold, TextAnchor.MiddleLeft, true, "h", false); LE(h, -1, 34);
                for (int k = 0; k < I18n.HelpCounts[i] && at < lines.Length; k++, at++)
                {
                    var line = HelpLine(lines[at]); if (line == null) continue;
                    var t = Txt(card.transform, "•  " + Keys(line), 19, Theme.Ink, TextAnchor.UpperLeft, false, "li", false); LE(t, -1, -1);
                }
            }
            var row = New("btns", p.transform); HList(row, 10, 0, TextAnchor.MiddleRight); LE(row, -1, 70);
            var sp = New("sp", row); LE(sp, -1, -1, 1);
            ImgBtn(row, "Xong", "Quay lại", () => Show(from == "pause" ? "pause" : "menu"), 186, 70);
        }

        // ---------------- cài đặt
        Slider oVol, oMus, oSens, oTs; Toggle oInv, oFp, oFull, oVib, oAim, oGore; Text oGoreNote; readonly List<Button> oQual = new List<Button>(), oLang = new List<Button>();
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
                oAim = Check(SetRow(c, "Hỗ trợ nhắm khi tóm, chém"), Prefs.aim, v => Prefs.aim = v);
                var lb = SetRow(c, "Nút trên màn hình");
                Btn(lb, "Chỉnh vị trí, cỡ nút", () => OpenLayoutEditor(), "sec", 19, 300, 50);
            }
            else oSens = Slider(SetRow(c, "Độ nhạy chuột"), 0.2f, 3, Prefs.sens, v => Prefs.sens = Mathf.Round(v * 10) / 10);
            oInv = Check(SetRow(c, "Đảo chiều nhìn lên xuống"), Prefs.inv, v => Prefs.inv = v);
            oFp = Check(SetRow(c, tch ? "Góc nhìn thứ nhất" : "Góc nhìn thứ nhất (V)"), Prefs.fp, v => Prefs.fp = v);
            var q = SetRow(c, "Chất lượng hình"); oQual.Clear();
            string[] qa = { "Thap", "Thấp", "Vua", "Vừa", "Cao", "Cao", null, "Rất cao" };
            for (int i = 0; i < 4; i++) { int v = i; var b = qa[i * 2] != null ? ImgBtn(q, qa[i * 2], qa[i * 2 + 1], () => { Prefs.qual = v; R.ApplyQuality(); RefreshSettings(); }, 140, 56) : Btn(q, qa[i * 2 + 1], () => { Prefs.qual = v; R.ApplyQuality(); RefreshSettings(); }, "opt", 19, 140, 52); oQual.Add(b); }
            // bản 13: giới hạn khung hình
            var fr = SetRow(c, "Khung hình (FPS)"); oFps.Clear();
            foreach (var fv in FPSV) { int v = fv; oFps.Add(Btn(fr, v == 0 ? "Tự động" : v < 0 ? "Tối đa" : v.ToString(), () => { Prefs.fps = v; R.ApplyQuality(); RefreshSettings(); }, "opt", 18, v == 0 ? 120 : v < 0 ? 100 : 70, 48)); }
            oQualNote = Txt(c, "", 16, Theme.Mut, TextAnchor.MiddleLeft); LE(oQualNote, -1, 26);
            if (!Platform.Mobile) oFull = Check(SetRow(c, "Toàn màn hình (F11)"), Prefs.full, v => { Prefs.full = v; R.ApplyFull(); });
            // bản 12: giảm máu me (khỉ vỡ thành bông trắng, không vết máu). Dưới 18 tuổi: luôn bật, không tắt được.
            oGore = Check(SetRow(c, "Giảm máu me"), Prefs.LowGore, v => { if (Prefs.GoreForced) { oGore.SetIsOnWithoutNotify(true); return; } Prefs.lowGore = v; Gore.I?.SetLow(Prefs.LowGore); });
            oGoreNote = Txt(c, "", 16, Theme.Mut, TextAnchor.MiddleLeft); LE(oGoreNote, -1, 26);
            var l = SetRow(c, "Ngôn ngữ"); oLang.Clear();
            oLang.Add(Btn(l, "Tiếng Việt", () => R.SetLang("vi"), "opt", 19, 170, 46, false));
            oLang.Add(Btn(l, "English", () => R.SetLang("en"), "opt", 19, 170, 46, false));
            var tu = SetRow(c, "Hướng dẫn");
            Btn(tu, "Chơi lại hướng dẫn", () => { Prefs.tut = false; R.PushSaveSoon(); Toast(T("Hướng dẫn sẽ hiện ở ván tới.")); }, "sec", 19, 300, 50);
            // bản 14: giấy phép CC BY bắt buộc ghi tên tác giả: chỉ để ở đây, không hiện ở menu hay trong trận
            var cr = SetRow(c, "Giấy phép mô hình");
            Btn(cr, "Xem", CreditsModal, "sec", 19, 160, 50);
            // bản 15: điều khoản, quyền riêng tư, tài khoản, báo lỗi
            var lg = SetRow(c, "Điều khoản và quyền riêng tư");
            Btn(lg, "Đọc", () => ShowTerms(true), "sec", 19, 160, 50);
            var ac = SetRow(c, "Tài khoản");
            Btn(ac, "Email lấy lại mật khẩu", EmailModal, "sec", 17, 280, 50);
            Btn(ac, "Xoá tài khoản", DeleteModal, "red", 17, 220, 50);
            oCrash = Check(SetRow(c, "Gửi báo lỗi tự động"), Prefs.crash, v => Prefs.crash = v);
            var cn = Txt(c, "Khi game gặp lỗi, gửi câu báo lỗi, bản game và loại máy về máy chủ để sửa. Không gửi gì khác.", 16, Theme.Mut, TextAnchor.MiddleLeft); LE(cn, -1, 26);
            var note = Txt(c, "Đã đăng nhập thì cài đặt lưu vào tài khoản. Chưa đăng nhập thì chỉ giữ tới khi tắt game.", 16, Theme.Mut, TextAnchor.MiddleLeft); LE(note, -1, 30);
            var row = New("btns", p.transform); HList(row, 10, 0, TextAnchor.MiddleRight); LE(row, -1, 70);
            var sp = New("sp", row); LE(sp, -1, -1, 1);
            ImgBtn(row, "Xong", "Xong", () => { R.PushSaveSoon(); Show(from == "pause" ? "pause" : "menu"); }, 186, 70);
            RefreshSettings();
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
        };
        void CreditsModal()
        {
            Modal(p =>
            {
                var h = HeadTxt(p, L("Giấy phép mô hình 3D", "3D model licenses"), 28, Theme.Gold, TextAnchor.MiddleLeft); LE(h, -1, 40);
                Note(p, "Sketchfab, CC BY 4.0 (creativecommons.org/licenses/by/4.0), resized textures:", 15, null, 26);
                foreach (var c in CREDITS) { var t = Txt(p, c, 16, Theme.Ink, TextAnchor.MiddleLeft, false, "c", false); LE(t, -1, 24); }
                var cl = Row(p, 56); var sp = New("sp", cl); LE(sp, -1, -1, 1); Btn(cl, "Đóng", CloseModal, "sec", 20, 160, 52);
            });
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
            oInv.SetIsOnWithoutNotify(Prefs.inv); oFp.SetIsOnWithoutNotify(Prefs.fp); if (oFull) oFull.SetIsOnWithoutNotify(Prefs.full); if (oVib) oVib.SetIsOnWithoutNotify(Prefs.vib); if (oAim) oAim.SetIsOnWithoutNotify(Prefs.aim);
            if (oGore) { oGore.SetIsOnWithoutNotify(Prefs.LowGore); oGore.interactable = !Prefs.GoreForced; oGoreNote.text = Net.RegionLowGore ? L("Máy chủ ở vùng này luôn bật chế độ ít máu.", "This server's region always uses less gore.") : Prefs.GoreForced ? L("Tài khoản dưới 18 tuổi luôn bật giảm máu me.", "Under-18 accounts always have reduced gore on.") : L("Khỉ vỡ ra thành bông trắng, không có vết máu.", "Cubs burst into white stuffing, no blood stains."); }
            int qe = Prefs.qual < 0 ? Platform.AutoQuality() : Prefs.qual;
            for (int i = 0; i < oQual.Count; i++) SetOn(oQual[i], qe == i);
            for (int i = 0; i < oFps.Count; i++) SetOn(oFps[i], Prefs.fps == FPSV[i]);
            if (oQualNote) oQualNote.text = (Prefs.qual < 0 ? L("Mức hình đang tự chọn theo máy. ", "Graphics level picked for your device. ") : "") + L("Máy yếu hoặc nóng: chọn Thấp và 30 khung hình.", "Weak or hot device: pick Low and 30 FPS.");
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

        public static string Short(string s, int n) => string.IsNullOrEmpty(s) || s.Length <= n ? s : s.Substring(0, n - 1).TrimEnd() + "…";
        public static string Mmss(float s) { int t = Mathf.Max(0, Mathf.FloorToInt(s)); return (t / 60) + ":" + (t % 60).ToString("00"); }
        // phông DejaVu không có hình emoji: đổi 🍌 thành chữ
        public static string StripEmoji(string s) => s == null ? s : s.Replace("🍌", I18n.En ? "bananas" : "chuối").Replace("🎯", "").Replace("🤚", "").Replace("💨", "").Replace("📢", "");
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
