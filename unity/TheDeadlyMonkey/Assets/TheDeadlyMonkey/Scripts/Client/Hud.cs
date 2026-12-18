// Giao diện trong ván: thời gian, nhiệm vụ, danh sách người chơi, tin tức, thông báo lớn, gợi ý,
// bảng chọn kiểu giết khi đang cầm khỉ, các ô kỹ năng có vòng hồi chiêu, máu bắn lên màn hình, mũi tên cửa thoát, tên trên đầu.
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
        public float blood, flash;
        RectTransform hud, hFeed, hList, hArrow, hHold, hBot, tagsRoot;
        Image hBlood, hVig, hModeIc, hStam, hCross;
        Text hMode, hTime, hObj, hListN, hBanner, hPrompt, hEscW, hSpec, hArrowT, hKeys, hHoldN, hHoldS, hHoldG;
        Chip cArms, cStam, cAmmo, cLunge, cRoar, cDash, cPeel, cCoins;
        readonly Image[] holdRows = new Image[4];
        float banT; float listT;
        readonly List<(Text t, float until)> feed = new List<(Text, float)>();
        readonly List<Text> tags = new List<Text>(); readonly Dictionary<int, (float t, bool vis)> tagLos = new Dictionary<int, (float, bool)>();
        float now;

        class Chip { public RectTransform r; public Text main, sub; public Image cd; }

        static Texture2D vignette;
        static Sprite Vignette()
        {
            if (!vignette)
            {
                int n = 128; vignette = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
                var px = new Color[n * n];
                for (int y = 0; y < n; y++) for (int x = 0; x < n; x++)
                    {
                        float dx = (x + 0.5f) / n * 2 - 1, dy = (y + 0.5f) / n * 2 - 1, d = Mathf.Sqrt(dx * dx * 0.8f + dy * dy * 0.8f);
                        px[y * n + x] = new Color(1, 1, 1, Mathf.SmoothStep(0, 1, Mathf.InverseLerp(0.45f, 1.25f, d)));
                    }
                vignette.SetPixels(px); vignette.Apply();
            }
            return UnityEngine.Sprite.Create(vignette, new Rect(0, 0, vignette.width, vignette.height), new Vector2(0.5f, 0.5f));
        }
        static Image Glass(Transform p, string name)
        {
            var g = Img(p, Theme.Glass, Round, name);
            var o = g.gameObject.AddComponent<Outline>(); o.effectColor = new Color(1, 0.82f, 0.23f, 0.35f); o.effectDistance = new Vector2(1.5f, -1.5f);
            return g;
        }
        void BuildHud()
        {
            hud = Scr("hud", false); ResetHudCache();
            OwnCanvas(hud); // chữ HUD đổi liên tục: canvas riêng để không bắt cả giao diện dựng lại lưới
            hBlood =Img(hud, new Color(0.45f, 0, 0, 0), Vignette(), "blood"); Fill(hBlood.rectTransform);
            hVig = Img(hud, new Color(0.8f, 0, 0, 0), Vignette(), "vig"); Fill(hVig.rectTransform);
            tagsRoot = Fill(New("tags", hud)); tags.Clear(); OwnCanvas(tagsRoot); // tên trên đầu di chuyển mỗi khung
            // trên cùng giữa: chế độ, thời gian
            var top = Glass(hud, "top"); At(top.rectTransform, 0.5f, 1, 440, 86, 0, -18); HList(top, 14, 10, TextAnchor.MiddleCenter);
            hModeIc = Img(top.transform, Color.white, null, "ic"); hModeIc.preserveAspect = true; LE(hModeIc, 62, 62);
            var tc = New("tc", top.transform); VList(tc, 0, 0, TextAnchor.MiddleLeft); LE(tc, 320, 66);
            hMode = Txt(tc, "", 18, Theme.Mut, TextAnchor.MiddleLeft, true, "mode", false); LE(hMode, -1, 24);
            hTime = Txt(tc, "", 34, Theme.Ink, TextAnchor.MiddleLeft, true, "time", false); LE(hTime, -1, 40);
            hObj = Txt(hud, "", 21, Theme.Ink, TextAnchor.UpperCenter, false, "obj", false); At(hObj.rectTransform, 0.5f, 1, 1000, 60, 0, -112); Outline(hObj, 2);
            // mũi tên cửa thoát
            hArrow = New("arrow", hud); At(hArrow, 0.5f, 1, 300, 90, 0, -170);
            var arT = Txt(hArrow, "▲", 48, Theme.Green, TextAnchor.MiddleCenter, true, "i", false); At(arT.rectTransform, 0.5f, 1, 60, 60, 0, 0, 0.5f, 0.5f); arT.rectTransform.anchoredPosition = new Vector2(0, -30); Outline(arT, 2); arrowTxt = arT;
            hArrowT = Txt(hArrow, "", 20, Theme.Green, TextAnchor.MiddleCenter, true, "t", false); At(hArrowT.rectTransform, 0.5f, 0, 300, 28, 0, 0); Outline(hArrowT, 2);
            // danh sách người chơi
            var lw = Glass(hud, "list"); At(lw.rectTransform, 1, 1, 300, 10, -18, -18); VList(lw, 3, 12); Fit(lw);
            var lh = New("lh", lw.transform); HList(lh, 6); LE(lh, -1, 26);
            var lt = Txt(lh, "NGƯỜI CHƠI", 16, Theme.Gold, TextAnchor.MiddleLeft, true); LE(lt, -1, 24, 1);
            hListN = Txt(lh, "", 16, Theme.Ink, TextAnchor.MiddleRight, true, "n", false); LE(hListN, 120, 24);
            hList = New("rows", lw.transform); VList(hList, 2); LE(hList, -1, -1);
            // tin tức góc trái
            hFeed = New("feed", hud); At(hFeed, 0, 1, 620, 300, 18, -18); VList(hFeed, 4, 0, TextAnchor.UpperLeft);
            // giữa màn hình
            hCross = Img(hud, new Color(1, 1, 1, 0.85f), Circle, "cross"); At(hCross.rectTransform, 0.5f, 0.5f, 7, 7);
            var ol = hCross.gameObject.AddComponent<Outline>(); ol.effectColor = new Color(0, 0, 0, 0.7f);
            hBanner = Txt(hud, "", 46, Theme.Gold, TextAnchor.MiddleCenter, true, "banner", false); At(hBanner.rectTransform, 0.5f, 0.5f, 1600, 70, 0, 190); Outline(hBanner, 3);
            hPrompt = Txt(hud, "", 22, Theme.Ink, TextAnchor.MiddleCenter, true, "prompt", false); At(hPrompt.rectTransform, 0.5f, 0, 1300, 40, 0, 170); Outline(hPrompt, 2);
            hEscW = Txt(hud, "BỊ TÓM RỒI, KHÔNG THOÁT ĐƯỢC NỮA…", 40, Theme.Red, TextAnchor.MiddleCenter, true, "esc"); At(hEscW.rectTransform, 0.5f, 0.5f, 1400, 60, 0, -150); Outline(hEscW, 3);
            hSpec = Txt(hud, "", 22, Theme.Ink, TextAnchor.MiddleCenter, true, "spec", false); At(hSpec.rectTransform, 0.5f, 0, 1300, 40, 0, 110); Outline(hSpec, 2);
            // bảng chọn kiểu giết
            var hold = Glass(hud, "hold"); hHold = hold.rectTransform; At(hHold, 1, 0.5f, 330, 10, -24, -40); VList(hold, 4, 14); Fit(hold);
            var hh = New("hht", hold.transform); HList(hh, 6); LE(hh, -1, 28);
            var hl = Txt(hh, "ĐANG CẦM KHỈ", 18, Theme.Gold, TextAnchor.MiddleLeft, true); LE(hl, -1, 26, 1);
            hHoldN = Txt(hh, "1 tay", 18, Theme.Ink, TextAnchor.MiddleRight, true); LE(hHoldN, 80, 26);
            string[][] rows = { new[] { "↑", "Bóp nát", "ngẩng lên" }, new[] { "→", "Ném vào tường", "nhìn thẳng" }, new[] { "↓", "Đập xuống sàn", "nhìn xuống" }, new[] { "2", "Xé đôi", "cầm 2 tay" } };
            for (int i = 0; i < 4; i++)
            {
                var r = Img(hold.transform, new Color(1, 1, 1, 0.04f), RoundS, "r" + i); HList(r, 8, 6); LE(r, -1, 38); holdRows[i] = r;
                var ic = Txt(r.transform, rows[i][0], 20, Theme.Gold, TextAnchor.MiddleCenter, true, "i", false); LE(ic, 28, 28);
                var b = Txt(r.transform, rows[i][1], 19, Theme.Ink, TextAnchor.MiddleLeft, true); LE(b, -1, 28, 1);
                var sm = Txt(r.transform, rows[i][2], 15, Theme.Mut, TextAnchor.MiddleRight); LE(sm, 110, 28);
            }
            var hf = New("hf", hold.transform); VList(hf, 0); LE(hf, -1, -1);
            var f1 = Txt(hf, Keys("[" + T("Chuột trái") + "] " + T("giết")), 15, Theme.Ink, TextAnchor.MiddleLeft, false, "f1", false); LE(f1, -1, 22);
            hHoldS = Txt(hf, "", 15, Theme.Ink, TextAnchor.MiddleLeft, false, "f2", false); LE(hHoldS, -1, 22);
            hHoldG = Txt(hf, Keys("[G] " + T("nhổ tay")), 15, Theme.Ink, TextAnchor.MiddleLeft, false, "f3", false); LE(hHoldG, -1, 22);
            // ô kỹ năng dưới cùng
            hBot = New("bot", hud); At(hBot, 0.5f, 0, 1200, 84, 0, 20); HList(hBot, 10, 0, TextAnchor.MiddleCenter);
            cArms = MkChip("", "tay", null, 96); cStam = MkChip("Sức", "", null, 220);
            var sw = Img(cStam.r, new Color(1, 1, 1, 0.1f), RoundS, "stw"); At(sw.rectTransform, 0.5f, 0, 180, 12, 0, 14);
            hStam = Img(sw.transform, Theme.Green, RoundS, "st"); var srt = hStam.rectTransform; srt.anchorMin = Vector2.zero; srt.anchorMax = new Vector2(1, 1); srt.pivot = new Vector2(0, 0.5f); srt.offsetMin = srt.offsetMax = Vector2.zero;
            cAmmo = MkChip("", "đạn", "F", 110); cLunge = MkChip(">>", "lao", "C", 96, true); cRoar = MkChip("!!", "gầm", "R", 96, true);
            cDash = MkChip(">>", "lướt né", "C", 110, true); cPeel = MkChip("", "vỏ chuối", "Z", 120, true); cCoins = MkChip("", "chuối", null, 130);
            // phím tắt
            hKeys = Txt(hud, "", 15, new Color(1, 1, 1, 0.75f), TextAnchor.LowerLeft, false, "keys", false); At(hKeys.rectTransform, 0, 0, 1500, 40, 18, 8); Outline(hKeys);
            hKeys.text = Keys(I18n.En
                ? "[Shift] run · [Space] jump; on a wall: look at it to climb fast, look away to leap · [E] pick up, repair · [C] dash · [Z] drop a banana peel · [Q] wave · [V] view · [Esc] pause"
                : "[Shift] chạy · [Space] nhảy; bám tường: nhìn vào tường thì leo vọt, nhìn chỗ khác thì phóng đi · [E] nhặt, sửa · [C] lướt né · [Z] thả vỏ chuối · [Q] vẫy tay · [V] góc nhìn · [Esc] dừng");
            hBanner.color = new Color(Theme.Gold.r, Theme.Gold.g, Theme.Gold.b, 0);
        }
        Text arrowTxt;
        Chip MkChip(string main, string sub, string key, float w, bool cd = false)
        {
            var g = Glass(hBot, "chip"); LE(g, w, 74);
            var c = new Chip { r = g.rectTransform };
            if (cd) { c.cd = Img(g.transform, new Color(0, 0, 0, 0.6f), RoundS, "cd"); var r = c.cd.rectTransform; r.anchorMin = Vector2.zero; r.anchorMax = new Vector2(1, 0); r.pivot = new Vector2(0.5f, 0); r.offsetMin = r.offsetMax = Vector2.zero; }
            c.main = Txt(g.transform, main, 24, Theme.Ink, TextAnchor.MiddleCenter, true, "m", false); At(c.main.rectTransform, 0.5f, 1, w, 40, 0, -4);
            c.sub = Txt(g.transform, sub, 14, Theme.Mut, TextAnchor.MiddleCenter, false, "s"); At(c.sub.rectTransform, 0.5f, 0, w, 24, 0, 4);
            if (key != null) { var k = Txt(g.transform, key, 14, Theme.Gold, TextAnchor.UpperRight, true, "k", false); At(k.rectTransform, 1, 1, 30, 22, -6, -4); }
            return c;
        }
        public void ResetHud()
        {
            foreach (var f in feed) if (f.t) Object.Destroy(f.t.gameObject); feed.Clear();
            blood = flash = 0; banT = 0; SetA(hBanner, 0); tagLos.Clear(); ResetHudCache();
        }
        public void Feed(string text, string cls)
        {
            var c = cls == "bad" ? Cv.Hex(0xff6a5a) : cls == "good" ? Cv.Hex(0x7be08c) : cls == "kill" ? Cv.Hex(0xff4a32) : Theme.Ink;
            var t = Txt(hFeed, StripEmoji(T(text)), 18, c, TextAnchor.MiddleLeft, true, "f", false); Outline(t, 1.5f); LE(t, 620, -1);
            feed.Add((t, now + 7.2f));
            while (feed.Count > 6) { if (feed[0].t) Object.Destroy(feed[0].t.gameObject); feed.RemoveAt(0); }
        }
        public void Banner(string text, float sec = 2.4f) { hBanner.text = StripEmoji(T(text)); banT = sec; SetA(hBanner, 1); }

        static string Status(Char c, out Color col)
        {
            col = Theme.Ink;
            if (c.escaped) { col = Theme.Green; return "đã thoát"; }
            if (!c.alive) { col = new Color(1, 1, 1, 0.4f); return "bị bắt"; }
            if (c.monster) { col = Theme.Red; return c.infected ? "nhiễm" : "quái"; }
            if (c.grabbedBy != null) { col = Theme.Red; return "bị tóm!"; }
            return c.arms == 2 ? "sống" : c.arms == 1 ? "một tay" : "hết tay";
        }
        // dấu vân của bảng người chơi: chỉ dựng lại khi có ai đổi trạng thái (trước đây xoá và dựng lại mỗi 0,5 giây)
        int listSig;
        static int ListSig(Game G)
        {
            int h = G.chars.Count;
            foreach (var c in G.chars)
                h = h * 31 + ((c.monster ? 1 : 0) | (c.infected ? 2 : 0) | (c.alive ? 4 : 0) | (c.escaped ? 8 : 0) | (c.grabbedBy != null ? 16 : 0) | (c.isPlayer ? 32 : 0) | (c.arms << 6)) + c.id * 7;
            return h;
        }
        readonly List<Char> order = new List<Char>();
        static int K(Char c) => (c.monster ? 2 : 0) + (c.alive && !c.escaped ? 0 : 1);
        static readonly System.Comparison<Char> byK = (a, b) => K(a) != K(b) ? K(a) - K(b) : a.id - b.id;
        void UpdateList(Game G, bool force)
        {
            if (!force && now - listT < 0.25f) return; listT = now;
            int sig = ListSig(G); if (!force && sig == listSig) return; listSig = sig;
            Clear(hList);
            order.Clear(); order.AddRange(G.chars);
            order.Sort(byK);
            foreach (var c in order)
            {
                string s = Status(c, out var col);
                var r = New("r", hList); HList(r, 6); LE(r, -1, 24);
                Dot(r, c.monster ? (c.infected ? Cv.Hex(0x8fd05a) : Cv.Hex(0xe5533d)) : FurCol(c.fur), c.isPlayer, 12);
                var n = Txt(r, c.name, 16, c.isPlayer ? Theme.Gold : (c.alive && !c.escaped ? Theme.Ink : new Color(1, 1, 1, 0.45f)), TextAnchor.MiddleLeft, c.isPlayer, "n", false); LE(n, -1, 22, 1);
                var t = Txt(r, s, 15, col, TextAnchor.MiddleRight); LE(t, 90, 22);
            }
        }
        public void ForceList(Game G) => UpdateList(G, true);
        static bool Near(Char c, V3 p, float r, float dy = 1.5f) => MathX.Hyp2(c.pos.x - p.x, c.pos.z - p.z) < r && Mathf.Abs(c.pos.y - p.y) < dy;

        public void TickHud(Game G, CamRig cam, float dt, float danger, bool locked)
        {
            now += dt;
            for (int i = feed.Count - 1; i >= 0; i--) if (now > feed[i].until) { if (feed[i].t) Object.Destroy(feed[i].t.gameObject); feed.RemoveAt(i); }
            if (banT > 0) { banT -= dt; if (banT <= 0.3f) SetA(hBanner, Mathf.Max(0, banT / 0.3f)); }
            var p = G.player; if (p == null) return;
            // chữ (ghép chuỗi, dịch) chỉ làm 10 lần mỗi giây; thanh, màu, độ mờ vẫn chạy mỗi khung cho mượt
            hudTxtT -= dt; bool txt = hudTxtT <= 0; if (txt) hudTxtT = 0.1f;
            bool meMon = p.monster;
            bool alive = p.alive && !p.escaped;
            if (txt) HudTexts(G, cam, p, meMon, alive);
            ExitArrow(G, cam, txt);
            UpdateList(G, false);
            Show(hBot, alive);
            Show(cArms.r, !meMon);
            hStam.rectTransform.anchorMax = new Vector2(meMon ? 1 : Mathf.Clamp01(p.stamina / 100f), 1); hStam.color = p.stamina < 25 && !meMon ? Theme.Red : Theme.Green;
            Show(cAmmo.r, p.gun != null);
            Show(cLunge.r, meMon); Show(cRoar.r, meMon); Show(cDash.r, !meMon); Show(cPeel.r, !meMon);
            if (!meMon)
            {
                cDash.cd.rectTransform.anchorMax = new Vector2(1, Mathf.Clamp01(p.dashCd / Tuning.Dash.cd));
                cPeel.cd.rectTransform.anchorMax = new Vector2(1, p.peels < Tuning.Peel.max ? Mathf.Clamp01(1 - p.peelRe / Tuning.Peel.re) : 0);
            }
            else { cLunge.cd.rectTransform.anchorMax = new Vector2(1, Mathf.Clamp01(p.lungeCd / 5)); cRoar.cd.rectTransform.anchorMax = new Vector2(1, Mathf.Clamp01(p.roarCd / 12)); }
            Show(hCross, alive && (meMon || p.gun != null || Prefs.fp));
            blood = Mathf.Max(0, blood - dt * 0.28f); SetA(hBlood, blood * 0.95f);
            // bảng chọn kiểu giết khi đang cầm khỉ (đọc hướng nhìn giống luật trên máy chủ)
            bool hold = alive && meMon && p.holding != null && G.mode != "nhiem";
            Show(hHold, hold);
            if (hold)
            {
                int m = p.hand2 ? 3 : cam.pitch > 0.3f ? 0 : cam.pitch < -0.4f ? 2 : 1;
                for (int i = 0; i < 4; i++) holdRows[i].color = i == m ? new Color(0.75f, 0.08f, 0.1f, p.killK != 0 ? 0.4f : 0.85f) : new Color(1, 1, 1, (i == 3) == p.hand2 ? 0.05f : 0.015f);
                Show(hHoldG, p.holding.arms > 0);
            }
            Show(hEscW, p.grabbedBy != null && p.alive);
            // cảnh báo màu đỏ
            flash = Mathf.Max(0, flash - dt);
            float dg = !p.monster && alive ? danger : 0;
            SetA(hVig, Mathf.Clamp01(Mathf.Max(flash, dg > 0.6f ? (dg - 0.6f) * 0.8f : 0) * 1.6f));
            lockHint.gameObject.SetActive(!locked && alive);
            if (alive) Show(hSpec, false);
        }
        float hudTxtT;
        // phần chữ của HUD (gọi 10 lần mỗi giây)
        void HudTexts(Game G, CamRig cam, Char p, bool meMon, bool alive)
        {
            int live = 0, hunters = 0; foreach (var c in G.chars) { if (c.alive && !c.escaped && !c.monster) live++; if (c.alive && c.monster) hunters++; }
            Set(hMode, T(Catalog.Mode(G.mode).name + " · " + Tuning.DiffOf(G.diff).name));
            Set(hListN, (I18n.En ? "Cubs " : "Khỉ ") + live + "   " + (I18n.En ? "Mon " : "Quái ") + hunters);
            Set(hTime, G.releaseT > 0 ? T(Catalog.MonsterName + " ra sau " + Mathf.CeilToInt(G.releaseT)) : Mmss(G.left));
            string obj;
            if (!p.alive) obj = "Bạn đã bị bắt. Đang xem người khác chơi.";
            else if (p.escaped) obj = "Bạn đã thoát! Đang xem người khác chơi.";
            else if (G.mode == "thoat")
            {
                int done = 0; foreach (var t in G.tasks) if (t.done) done++;
                obj = meMon ? (G.exitsOpen ? "Cổng đã mở! Chặn khỉ ở lối ra." : "Canh trạm điện, bắt khỉ trước khi cổng mở. Đã sửa " + done + "/4.") : (G.exitsOpen ? "Cổng đã mở! Chạy ra lối ra có đèn xanh." : "Sửa trạm điện: " + done + "/4 xong. Còn " + live + " khỉ.");
            }
            else if (G.mode == "nhiem") obj = meMon ? "Bắt khỉ để lây nhiễm. Còn " + live + " khỉ." : "Đừng để bị bắt. " + live + " khỉ, " + hunters + " quái.";
            else if (meMon) obj = G.exitsOpen ? "Cửa thoát đã mở! Chặn khỉ ở cửa. Còn " + live + " khỉ." : "Bắt khỉ trước khi cửa thoát mở. Còn " + live + " khỉ.";
            else obj = G.exitsOpen ? "Cửa thoát đã mở! Chạy theo mũi tên xanh." : "Trốn đi. Cửa thoát mở sau " + Mmss(Mathf.Max(0, G.left - Catalog.Mode("song").door)) + ". Còn " + live + " khỉ.";
            Set(hObj, T(obj));
            Set(cArms.main, p.arms == 2 ? "II" : p.arms == 1 ? "I" : "X");
            Set(cStam.main, T(meMon ? "Quái" : "Sức"));
            if (p.gun != null) Set(cAmmo.main, p.gun.ammo.ToString());
            if (!meMon) Set(cPeel.main, "x" + p.peels);
            Set(cCoins.main, meMon || p.carry == 0 ? p.st.coins.ToString() : p.st.coins + " + " + p.carry);
            // gợi ý thao tác
            string pr = "";
            if (alive && p.grabbedBy == null)
            {
                if (!meMon)
                {
                    if (p.gun == null) foreach (var k in G.pickups) if (k.on && Near(p, k.p, 1.6f, 1.3f)) { pr = "Giữ E để nhặt súng cao su"; break; }
                    if (G.mode == "thoat") foreach (var s in G.tasks) if (!s.done && Near(p, s.p, 1.9f)) { pr = (p.inp.use ? "Đang sửa… " : "Giữ E để sửa trạm điện ") + Mathf.FloorToInt(s.prog * 100) + "%"; break; }
                    if (p.arms == 0 && pr == "" && p.hasWall) pr = "Hết tay nên không leo được";
                    if (pr == "" && p.climbing) pr = "Xoay màn hình về hướng muốn bay rồi Space: bay thật xa, trúng tường khác sẽ tự bám";
                    if (pr == "" && p.carry >= 3 && G.bins.Count > 0) pr = "Đang mang " + p.carry + " chuối: đem tới thùng gom (cột sáng xanh lá) để giữ, bị giết là mất hết";
                }
                else
                {
                    if (p.holding != null && G.mode == "nhiem") pr = "Chuột trái để cắn lây nhiễm! · G: nhổ tay";
                    else if (p.holding == null && p.limb > 0 && p.slashCd <= 0) pr = "Đang cầm tay khỉ làm vũ khí · G: vứt xuống";
                    if (pr == "" && p.holding == null && p.slashCd <= 0 && CubNear(G, p)) pr = "Chuột trái để chém!";
                    else if (pr != "" || p.holding != null) { }
                    else if (G.releaseT > 0) pr = "Đợi được thả…";
                    else if (p.climbing) pr = "Đang bám tường. Xoay màn hình về hướng muốn bay rồi Space để phóng tới tường khác";
                    else if (p.hasWall && p.ground) pr = "Đi thẳng vào tường để trèo lên như khỉ";
                }
            }
            if (pr != lastPr) { lastPr = pr; Set(hPrompt, StripEmoji(T(pr))); }
            Show(hPrompt, pr != "");
            if (alive && meMon && p.holding != null && G.mode != "nhiem" && p.hand2 != lastHand2)
            {
                lastHand2 = p.hand2;
                Set(hHoldN, T(p.hand2 ? "2 tay" : "1 tay"));
                Set(hHoldS, Keys("[" + T("Chuột phải") + "] " + T(p.hand2 ? "cầm 1 tay" : "cầm 2 tay")));
            }
            if (!alive) { var c = cam.ViewChar(G, false); Show(hSpec, true); if (c.id != lastSpec) { lastSpec = c.id; Set(hSpec, T("Đang xem: " + c.name + ". Bấm chuột để đổi người.")); } }
        }
        string lastPr; bool? lastHand2; int lastSpec = -1;
        void ResetHudCache() { lastPr = null; lastHand2 = null; lastSpec = -1; listSig = 0; hudTxtT = 0; tagName.Clear(); }
        static bool CubNear(Game G, Char p)
        {
            foreach (var m in G.chars) if (!m.monster && m.alive && !m.escaped && Near(p, m.pos, 2.3f, 2)) return true;
            return false;
        }
        // mũi tên chỉ cửa thoát: khỉ thấy khi cửa đã mở, Quái Khỉ (chế độ Sống sót) thấy từ đầu ván
        void ExitArrow(Game G, CamRig cam, bool txt)
        {
            var p = G.player; ExitMarker tgt = null; Color col = Theme.Green;
            if (p.alive && !p.escaped)
            {
                var ex = G.world.markers.exit;
                if (p.monster && !p.infected && G.mode == "song" && G.door >= 0 && G.door < ex.Count) { tgt = ex[G.door]; col = Cv.Hex(0xff5a3c); }
                else if (!p.monster && G.exitsOpen) { float bd = 1e9f; foreach (var e in G.OpenExitList()) { float d = MathX.Hyp2(e.p.x - p.pos.x, e.p.z - p.pos.z); if (d < bd) { bd = d; tgt = e; } } }
            }
            Show(hArrow, tgt != null); if (tgt == null) return;
            float tx = tgt.p.x + tgt.outDir.x * 2.4f - p.pos.x, tz = tgt.p.z + tgt.outDir.z * 2.4f - p.pos.z, y = cam.yaw;
            float f = tx * Mathf.Sin(y) + tz * Mathf.Cos(y), r = -tx * Mathf.Cos(y) + tz * Mathf.Sin(y);
            arrowTxt.rectTransform.localRotation = Quaternion.Euler(0, 0, -Mathf.Atan2(r, f) * Mathf.Rad2Deg);
            arrowTxt.color = col; hArrowT.color = col;
            if (txt) Set(hArrowT, T((p.monster ? "Cửa thoát " : "Cửa ra ") + Mathf.RoundToInt(MathX.Hyp2(tx, tz)) + " m"));
        }
        readonly Dictionary<int, (bool grab, string s)> tagName = new Dictionary<int, (bool, string)>();
        string TagText(Char c)
        {
            bool g = c.grabbedBy != null;
            if (!tagName.TryGetValue(c.id, out var e) || e.grab != g || (object)e.s == null) { e = (g, g ? c.name + " !!" : c.name); tagName[c.id] = e; }
            return e.s;
        }
        // tên trên đầu: chỉ hiện khi nhìn thấy nhân vật (không hiện xuyên tường), trong vòng 32 m
        public void Tags(Game G, CamRig cam, bool show)
        {
            while (tags.Count < G.chars.Count) { var t = Txt(tagsRoot, "", 17, Theme.Ink, TextAnchor.MiddleCenter, true, "tag", false); t.rectTransform.sizeDelta = new Vector2(240, 26); Outline(t, 1.5f, 0.9f); tags.Add(t); }
            var me = cam.ViewChar(G, false); var camP = cam.cam.transform.position; var cv = Cv.V(camP);
            var canvasRt = (RectTransform)canvas.transform;
            for (int i = 0; i < tags.Count; i++)
            {
                var t = tags[i]; Char c = i < G.chars.Count ? G.chars[i] : null;
                bool ok = show && c != null && c.alive && !c.escaped && c != me && (Cv.P(c.pos) - camP).sqrMagnitude < 32 * 32;
                if (ok)
                {
                    float top = c.monster && !c.infected ? 2.75f : c.infected ? 1.55f : 1.4f;
                    if (!tagLos.TryGetValue(c.id, out var lv) || now - lv.t > 0.22f + (i * 17 % 90) / 1000f)
                    {
                        var tp = new V3(c.pos.x, c.pos.y + top * 0.7f, c.pos.z); var d = tp - cv; float L = d.Length;
                        lv = (now, L < 0.01f || G.world.RayHit(cv, d * (1 / L), L) >= L - 0.05f); tagLos[c.id] = lv;
                    }
                    ok = lv.vis;
                    if (ok)
                    {
                        var sp = cam.cam.WorldToScreenPoint(Cv.P(c.pos.x, c.pos.y + top, c.pos.z));
                        if (sp.z <= 0) ok = false;
                        else if (RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRt, sp, null, out var lp)) t.rectTransform.localPosition = lp;
                        Set(t, TagText(c)); t.color = c.monster ? (c.infected ? Cv.Hex(0x8fd05a) : Cv.Hex(0xff6a50)) : Theme.Ink;
                    }
                }
                if (t.gameObject.activeSelf != ok) t.gameObject.SetActive(ok);
            }
        }
    }
}
