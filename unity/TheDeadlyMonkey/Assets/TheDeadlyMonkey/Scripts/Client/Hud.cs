// Giao diện trong ván: thời gian, nhiệm vụ, danh sách người chơi, tin tức, thông báo lớn, gợi ý,
// bản đồ nhỏ góc trái, các ô kỹ năng có vòng hồi chiêu, máu bắn lên màn hình, mũi tên cửa thoát, tên trên đầu.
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
        UiZoom hcZoom; // bản 23
        RectTransform hud, hFeed, hList, hArrow, hBot, tagsRoot; Text listArrow; bool listOpen = true;
        Image hBlood, hVig, hModeIc, hStam, hCross, hObjBg; Text hKillIc;
        Text hMode, hTime, hObj, hListN, hBanner, hPrompt, hEscW, hSpec, hArrowT;
        Chip cArms, cStam, cAmmo, cLunge, cRoar, cDash, cCoins;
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
        // tấm kim loại gỉ (zip hud_vai_quai) cho mọi bảng HUD; thiếu ảnh thì dùng kính tối như cũ
        static Image Glass(Transform p, string name)
        {
            var pl = UiArt.Get("hud/plate.png");
            if (pl) { var g2 = Img(p, new Color(1, 1, 1, 0.94f), pl, name); g2.type = Image.Type.Sliced; g2.pixelsPerUnitMultiplier = 2.2f; return g2; }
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
            bool touch = Platform.Touch;
            // điện thoại: chữ và bảng phóng to 1,3 lần cho dễ đọc (nút cảm ứng đặt riêng, không phóng)
            var hc = touch ? UiZoom.Make(hud, Prefs.hud) : hud; hcZoom = touch ? hc.GetComponent<UiZoom>() : null; SubCanvas(hc); // bản 23: chữ, bảng trong ván 1,0 lần × "Cỡ nút và chữ trong ván" (bản 20: 1,15 vẫn chiếm chỗ)
            // trên cùng giữa: chế độ, thời gian
            var top = Glass(hc, "top"); At(top.rectTransform, 0.5f, 1, 440, 86, 0, touch ? -10 : -18); HList(top, 14, 10, TextAnchor.MiddleCenter); if (touch) top.transform.localScale = new Vector3(0.8f, 0.8f, 1);
            hModeIc = Img(top.transform, Color.white, null, "ic"); hModeIc.preserveAspect = true; LE(hModeIc, 62, 62);
            var tc = New("tc", top.transform); VList(tc, 0, 0, TextAnchor.MiddleLeft); LE(tc, 320, 66);
            hMode = Txt(tc, "", 20, Cv.Hex(0xE6C27A), TextAnchor.MiddleLeft, true, "mode", false); LE(hMode, -1, 24); hMode.font = FHead;
            hTime = Txt(tc, "", 38, Cv.Hex(0xF2EDE0), TextAnchor.MiddleLeft, true, "time", false); LE(hTime, -1, 40); hTime.font = FNum; Outline(hTime, 1.5f);
            hObjBg = Glass(hc, "objbg"); At(hObjBg.rectTransform, 0.5f, 1, touch ? 430 : 1000, touch ? 44 : 52, 0, touch ? -84 : -114); hObjBg.raycastTarget = false;
            hObj = Txt(hc, "", 21, Cv.Hex(0xE6E1D3), TextAnchor.MiddleCenter, false, "obj", false); At(hObj.rectTransform, 0.5f, 1, touch ? 410 : 960, touch ? 44 : 52, 0, touch ? -84 : -114); hObj.resizeTextForBestFit = true; hObj.resizeTextMinSize = 16; hObj.resizeTextMaxSize = 24; Outline(hObj, 1.5f); hObj.font = FHead; hObj.fontSize = 24;
            // mũi tên cửa thoát
            hArrow = New("arrow", hc); At(hArrow, 0.5f, 1, 300, 90, 0, touch ? -136 : -170);
            var arT = Txt(hArrow, "▲", 48, Theme.Green, TextAnchor.MiddleCenter, true, "i", false); arT.font = FSym; At(arT.rectTransform, 0.5f, 1, 60, 60, 0, 0, 0.5f, 0.5f); arT.rectTransform.anchoredPosition = new Vector2(0, -30); Outline(arT, 2); arrowTxt = arT;
            hArrowT = Txt(hArrow, "", 20, Theme.Green, TextAnchor.MiddleCenter, true, "t", false); At(hArrowT.rectTransform, 0.5f, 0, 300, 28, 0, 0); Outline(hArrowT, 2);
            // danh sách người chơi
            // bản 16: điện thoại đặt bảng người chơi bên trái dưới bản đồ nhỏ và thu gọn sẵn (chạm tiêu đề để mở),
            // không còn đè lên các nút Nói / Chat / Vẫy tay / Góc nhìn / Tạm dừng / Lướt ở góc phải.
            var lw = Glass(hc, "list");
            if (touch) At(lw.rectTransform, 0, 1, 260, 10, 18, -236); else At(lw.rectTransform, 1, 1, 300, 10, -18, -18); // bản 38: điện thoại thấp hơn, hẹp hơn để không đè dòng nhiệm vụ
            VList(lw, 3, 12); Fit(lw);
            var lh = New("lh", lw.transform); HList(lh, 6); LE(lh, -1, 26);
            var lt = Txt(lh, "NGƯỜI CHƠI", 16, Theme.Gold, TextAnchor.MiddleLeft, true); LE(lt, -1, 24, 1);
            hListN = Txt(lh, "", 16, Theme.Ink, TextAnchor.MiddleRight, true, "n", false); LE(hListN, 120, 24);
            hList = New("rows", lw.transform); VList(hList, 2); LE(hList, -1, -1);
            if (touch)
            {
                listArrow = Txt(lh, "▼", 16, Theme.Gold, TextAnchor.MiddleRight, true, "ar", false); listArrow.font = FSym; LE(listArrow, 24, 24);
                lw.raycastTarget = true; var lb = lw.gameObject.AddComponent<Button>(); lb.transition = Selectable.Transition.None;
                lb.onClick.AddListener(() => { listOpen = !listOpen; Show(hList, listOpen); listArrow.text = listOpen ? "▲" : "▼"; });
                listOpen = false; Show(hList, false);
            }
            // bản đồ nhỏ góc trái trên, tin tức ngay dưới
            BuildMinimap(hc);
            hFeed = New("feed", hc); At(hFeed, 0, 1, touch ? 360 : 470, 300, 18, touch ? -312 : -18 - MAP - 14); VList(hFeed, 8, 0, TextAnchor.UpperLeft); // bản 38: dòng cách xa hơn, điện thoại thấp hơn bảng người chơi
            if (touch) lw.transform.SetAsLastSibling();
            // giữa màn hình
            hCross = Img(hc, new Color(1, 1, 1, 0.85f), Circle, "cross"); At(hCross.rectTransform, 0.5f, 0.5f, 7, 7);
            var ol = hCross.gameObject.AddComponent<Outline>(); ol.effectColor = new Color(0, 0, 0, 0.7f);
            // dấu nhỏ dưới tâm khi đang cầm khỉ: ▼ đập sàn, ▲ bóp nát, ► ném (không có bảng chữ)
            hKillIc = Txt(hc, "", 26, Theme.Ink, TextAnchor.MiddleCenter, true, "killic", false); hKillIc.font = FSym; At(hKillIc.rectTransform, 0.5f, 0.5f, 60, 34, 0, -34); Outline(hKillIc, 2);
            hBanner = Txt(hc, "", 46, Theme.Gold, TextAnchor.MiddleCenter, true, "banner", false); At(hBanner.rectTransform, 0.5f, 0.5f, touch ? 680 : 1500, 64, 0, touch ? 90 : 190); Outline(hBanner, 3);
            hBanner.resizeTextForBestFit = true; hBanner.resizeTextMinSize = 22; hBanner.resizeTextMaxSize = touch ? 40 : 46; // bản 20: chữ dài tự nhỏ lại, không tràn
            hPrompt = Txt(hc, "", 22, Theme.Ink, TextAnchor.MiddleCenter, true, "prompt", false); At(hPrompt.rectTransform, 0.5f, 0, touch ? 380 : 1300, 40, 0, touch ? 130 : 170); hPrompt.resizeTextForBestFit = true; hPrompt.resizeTextMinSize = 16; hPrompt.resizeTextMaxSize = 22; Outline(hPrompt, 2);
            hEscW = Txt(hc, "BỊ TÓM RỒI, KHÔNG THOÁT ĐƯỢC NỮA…", 40, Theme.Red, TextAnchor.MiddleCenter, true, "esc"); At(hEscW.rectTransform, 0.5f, 0.5f, 1400, 60, 0, -150); Outline(hEscW, 3);
            hSpec = Txt(hc, "", 22, Theme.Ink, TextAnchor.MiddleCenter, true, "spec", false); At(hSpec.rectTransform, 0.5f, 0, touch ? 900 : 1300, 40, 0, 110); Outline(hSpec, 2);
            // ô kỹ năng dưới cùng
            hBot = New("bot", hc); At(hBot, 0.5f, 0, 1200, 84, 0, touch ? 14 : 20); if (touch) hBot.localScale = new Vector3(0.8f, 0.8f, 1); HList(hBot, 10, 0, TextAnchor.MiddleCenter); // bản 23: thanh vai / sức / chuối mỏng hơn (bản 24: lệnh xếp hàng trước nằm sau dấu //)
            cArms = MkChip("", "tay", null, 96); cStam = MkChip("Sức", "", null, 220);
            var sw = Img(cStam.r, new Color(1, 1, 1, 0.1f), RoundS, "stw"); At(sw.rectTransform, 0.5f, 0, 180, 12, 0, 14);
            hStam = Img(sw.transform, Theme.Green, RoundS, "st"); var srt = hStam.rectTransform; srt.anchorMin = Vector2.zero; srt.anchorMax = new Vector2(1, 1); srt.pivot = new Vector2(0, 0.5f); srt.offsetMin = srt.offsetMax = Vector2.zero;
            cAmmo = MkChip("", "đạn", "F", 110); cLunge = MkChip(">>", "lao", "C", 96, true); cRoar = MkChip("!!", "gầm", "R", 96, true);
            cDash = MkChip(">>", "lướt né", "C", 110, true); cCoins = MkChip("", "chuối", null, 130);
            var bn = UiArt.Get("hud/banana.png"); if (bn) { var bi = Img(cCoins.r, Color.white, bn, "banana"); bi.preserveAspect = true; bi.raycastTarget = false; At(bi.rectTransform, 1, 1, 40, 40, -8, -6, 1, 1); }
            hBanner.color = new Color(Theme.Gold.r, Theme.Gold.g, Theme.Gold.b, 0);
            BuildHud11(hc); BuildHud14(hc);
            if (touch) { BuildTouch(hud); SubCanvas(tLayer); } else tLayer = null;
            BuildTut(hud, touch);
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
            var t = Txt(hFeed, StripEmoji(T(text)), 18, c, TextAnchor.MiddleLeft, true, "f", false); Outline(t, 1.5f); LE(t, Platform.Touch ? 360 : 470, -1); t.horizontalOverflow = HorizontalWrapMode.Wrap; t.lineSpacing = 1.15f;
            feed.Add((t, now + 5f));
            while (feed.Count > (Platform.Touch ? 2 : 3)) // bản 16: tối đa 3 dòng cho đỡ rối (bản 23: điện thoại 2 dòng)
                 { if (feed[0].t) Object.Destroy(feed[0].t.gameObject); feed.RemoveAt(0); }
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
            Show(cArms.r, false); // bản 24: khỉ không mất tay nữa
            hStam.rectTransform.anchorMax = new Vector2(meMon ? 1 : Mathf.Clamp01(p.stamina / 100f), 1); hStam.color = p.stamina < 25 && !meMon ? Theme.Red : Theme.Green;
            Show(cAmmo.r, p.gun != null);
            bool tc = tLayer != null; // điện thoại: hồi chiêu hiện ngay trên nút
            Show(cLunge.r, meMon && !tc); Show(cRoar.r, meMon && !tc); Show(cDash.r, !meMon && !tc);
            if (!meMon) cDash.cd.rectTransform.anchorMax = new Vector2(1, Mathf.Clamp01(p.dashCd / Tuning.Dash.cd));
            else { cLunge.cd.rectTransform.anchorMax = new Vector2(1, Mathf.Clamp01(p.lungeCd / Game.LungeCd(p))); cRoar.cd.rectTransform.anchorMax = new Vector2(1, Mathf.Clamp01(p.roarCd / Game.RoarCdOf(p))); }
            Show(hCross, alive && (meMon || p.gun != null || Prefs.fp));
            bool hk = alive && meMon && p.holding != null && G.mode != "nhiem";
            Show(hKillIc, hk);
            if (hk) { int kk = Game.PitchKill(cam.pitch); Set(hKillIc, kk == Kill.Slam ? "▼" : kk == Kill.Crush ? "▲" : "►"); hKillIc.color = kk == Kill.Throw ? new Color(1, 1, 1, 0.8f) : Theme.Red; }
            blood = Mathf.Max(0, blood - dt * 0.28f); SetA(hBlood, Gore.Low ? 0 : blood * 0.95f);
            Show(hEscW, p.grabbedBy != null && p.alive);
            // cảnh báo màu đỏ
            flash = Mathf.Max(0, flash - dt);
            float dg = !p.monster && alive ? danger : 0;
            // bản 35: bỏ viền đỏ báo quái ở gần (khỉ chỉ thấy quái màu đỏ lúc chuông kêu); viền đỏ chỉ còn loé khi bị đánh
            SetA(hVig, Mathf.Clamp01(flash * 1.6f));
            // điện thoại: rung theo nhịp khi quái sát bên (tắt được trong Cài đặt)
            vibT -= dt;
            if (dg > 0.8f && vibT <= 0 && Prefs.vib) { Platform.Vibrate(); vibT = Mathf.Lerp(1.6f, 0.75f, (dg - 0.8f) / 0.2f); }
            lockHint.gameObject.SetActive(!locked && alive && !Platform.Touch);
            TickMinimap(G, cam, dt);
            TickTouch(G);
            TickTut(G, cam, dt);
            TickHud11(G, cam, p, dt, alive, meMon, tc); TickHud14(G, p, dt, alive);
            if (alive) Show(hSpec, false);
        }
        float hudTxtT, vibT;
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
                if (G.exitsOpen) obj = meMon ? "Cổng đã mở! Chặn khỉ ở lối ra." : "Cổng đã mở! Chạy ra lối ra có đèn xanh.";
                else if (!G.powered) obj = meMon ? "Canh trạm điện, bắt khỉ trước khi cổng mở. Đã sửa " + done + "/" + G.NeedStations() + "." : "Sửa trạm điện: " + done + "/" + G.NeedStations() + " xong. Còn " + live + " khỉ.";
                else if (meMon) obj = G.keyBy != null ? L(G.keyBy.name + " đang cầm chìa khoá! Bắt nó trước khi tới cổng.", G.keyBy.name + " has the key! Catch them before they reach a gate.") : L("Cổng đã có điện. Canh chìa khoá, đừng để khỉ mang tới cổng.", "The gates have power. Guard the key, don’t let the cubs bring it to a gate.");
                else if (G.keyBy == p) obj = L("Bạn đang cầm chìa khoá! Mang tới cổng theo mũi tên vàng.", "You have the key! Bring it to a gate, follow the yellow arrow.");
                else if (G.keyBy != null) obj = L(G.keyBy.name + " đang cầm chìa khoá. Che chở bạn ấy tới cổng.", G.keyBy.name + " has the key. Cover them on the way to a gate.");
                else obj = L("Cổng đã có điện! Tìm chìa khoá (chấm vàng trên bản đồ) rồi mang tới cổng.", "The gates have power! Find the key (yellow dot on the map) and bring it to a gate.");
            }
            else if (G.mode == "nhiem") obj = meMon ? "Bắt khỉ để lây nhiễm. Còn " + live + " khỉ." : "Đừng để bị bắt. " + live + " khỉ, " + hunters + " quái.";
            else if (meMon) obj = G.exitsOpen ? "Cửa thoát đã mở! Chặn khỉ ở cửa. Còn " + live + " khỉ." : L("Bắt khỉ trước khi cửa thoát mở. Canh cầu dao. Còn " + live + " khỉ.", "Catch cubs before the exit opens. Guard the breakers. " + live + " cubs left.");
            else if (G.exitsOpen) obj = "Cửa thoát đã mở! Chạy theo mũi tên xanh.";
            else
            {
                int bd = 0, bn = G.tasks.Count; foreach (var t in G.tasks) if (t.done) bd++;
                string tm = Mmss(Mathf.Max(0, G.left - G.DoorAt()));
                obj = bn > 0 && bd < bn ? L("Trốn đi. Cửa thoát mở sau " + tm + ". Bật cầu dao để mở sớm: " + bd + "/" + bn + ".", "Hide. The exit opens in " + tm + ". Flip breakers to open it sooner: " + bd + "/" + bn + ".")
                    : "Trốn đi. Cửa thoát mở sau " + tm + ". Còn " + live + " khỉ.";
            }
            string objT = T(obj); if (hObj.text != objT) { hObj.text = objT; hObjBg.rectTransform.sizeDelta = new Vector2(Mathf.Min(1000, hObj.preferredWidth + 70), 52); Show(hObjBg, obj.Length > 0); }
            Set(cArms.main, p.arms == 2 ? "II" : p.arms == 1 ? "I" : "X");
            Set(cStam.main, T(meMon ? "Quái" : p.tired ? "Mệt" : "Sức"));
            if (p.gun != null) Set(cAmmo.main, p.gun.ammo.ToString());
            Set(cCoins.main, meMon || p.carry == 0 ? p.st.coins.ToString() : p.st.coins + " + " + p.carry);
            // gợi ý thao tác: chỉ những câu thật cần (nhặt, sửa, hết tay, mang chuối); không dạy phím nữa
            string pr = ""; bool use = false;
            if (alive && p.grabbedBy == null && !meMon)
            {
                bool tch = Platform.Touch;
                if (p.gun == null && Prefs.Lv >= Tuning.UnlockItems) foreach (var k in G.pickups) if (k.on && k.kind == 0 && Near(p, k.p, 1.6f, 1.3f)) { use = true; pr = tch ? (I18n.En ? "Hold Pick up for the slingshot" : "Giữ nút Nhặt để lấy súng cao su") : "Giữ E để nhặt súng cao su"; break; }
                if (G.mode == "thoat") foreach (var s in G.tasks) if (!s.done && Near(p, s.p, 1.9f)) { use = true; pr = (p.inp.use ? (I18n.En ? "Repairing… " : "Đang sửa… ") : tch ? (I18n.En ? "Hold Repair " : "Giữ nút Sửa ") : (I18n.En ? "Hold E to repair " : "Giữ E để sửa trạm điện ")) + Mathf.FloorToInt(s.prog * 100) + "%"; break; }
                if (G.mode == "song" && !G.exitsOpen) foreach (var s in G.tasks) if (!s.done && Near(p, s.p, 1.9f)) { use = true; pr = (p.inp.use ? L("Đang bật cầu dao… ", "Flipping the breaker… ") : tch ? L("Giữ nút Sửa để bật cầu dao ", "Hold Repair to flip the breaker ") : L("Giữ E để bật cầu dao ", "Hold E to flip the breaker ")) + Mathf.FloorToInt(s.prog * 100) + "%"; break; }
                if (pr == "" && p.carry >= 3 && G.bins.Count > 0) pr = I18n.En ? "Carrying " + p.carry + " bananas: bring them to the green bin to keep them" : "Đang mang " + p.carry + " chuối: đem tới thùng gom xanh lá để giữ";
            }
            // bản 14: đang cầm khỉ: nhắc gọn ba đòn theo góc nhìn và đòn kết liễu
            if (alive && meMon && p.holding != null && G.mode != "nhiem" && p.killK == 0)
                pr = p.hand2 && !G.opts.lowGore
                    ? (Platform.Touch ? L("Cầm 2 tay · Tấn công: xé đôi · Cầm 1 tay: đi nhanh hơn · Thả: buông ra", "Two hands · Attack: tear in half · One hand: move faster · Release: let go")
                                      : L("Cầm 2 tay · Chuột trái: xé đôi · Chuột phải: cầm 1 tay (nhanh hơn) · Q: thả", "Two hands · Left click: tear in half · Right click: one hand (faster) · Q: let go"))
                    : Platform.Touch ? L("Tấn công: nhìn xuống đập, nhìn lên bóp, nhìn ngang ném · Cầm 2 tay: xé đôi · Thả: buông ra", "Attack: look down slam, up crush, ahead throw · Two hands: tear · Release: let go")
                                     : L("Chuột trái: cúi xuống đập, ngẩng lên bóp, nhìn ngang ném · Chuột phải: cầm 2 tay · Q: thả", "Left click: look down slam, up crush, ahead throw · Right click: two hands · Q: let go");
            // bản 24: cầm xác / cánh tay, hoặc có xác ngay trước mặt
            if (alive && meMon && p.holding == null)
            {
                var cb = G.Carried(p);
                if (cb != null) pr = Platform.Touch ? L("Đang cầm " + (cb.kind == 0 ? "xác" : "cánh tay") + " · Giữ Tóm: giơ theo hướng nhìn · Chạm nhanh Tóm: ném · Thả: đặt xuống", "Carrying " + (cb.kind == 0 ? "a body" : "an arm") + " · Hold Grab: raise where you look · Tap Grab: throw · Release: put down")
                                                    : L("Đang cầm " + (cb.kind == 0 ? "xác" : "cánh tay") + " · Giữ chuột trái: giơ theo hướng nhìn · Nhấn nhanh chuột trái: ném · Chuột phải hoặc Q: đặt xuống", "Carrying " + (cb.kind == 0 ? "a body" : "an arm") + " · Hold left click: raise where you look · Quick left click: throw · Right click or Q: put down");
                else if (pr == "" && G.BodyInReach(p) is Body nb) pr = Platform.Touch ? L("Bấm Tóm để nhặt " + (nb.kind == 0 ? "xác" : "cánh tay"), "Tap Grab to pick up the " + (nb.kind == 0 ? "body" : "arm")) : L("Chuột phải để nhặt " + (nb.kind == 0 ? "xác" : "cánh tay"), "Right click to pick up the " + (nb.kind == 0 ? "body" : "arm"));
            }
            HudTexts11(G, p, meMon, alive, ref pr, ref use); HudTexts14(G, p, meMon, alive, ref pr, ref use); HudTexts26(G, p, meMon, alive, ref pr, ref use); HudTexts27(G, p, meMon, alive, ref pr, ref use);
            nearUse = use;
            if (pr != lastPr) { lastPr = pr; Set(hPrompt, StripEmoji(I18n.En && pr.StartsWith("Giữ E") || pr.StartsWith("Hết") ? T(pr) : pr)); }
            Show(hPrompt, pr != "");
            if (!alive) { var c = cam.ViewChar(G, false); Show(hSpec, true); if (c.id != lastSpec) { lastSpec = c.id; Set(hSpec, Platform.Touch ? (I18n.En ? "Watching: " + c.name + ". Tap Switch for another player." : "Đang xem: " + c.name + ". Bấm Đổi người để xem người khác.") : T("Đang xem: " + c.name + ". Bấm chuột để đổi người.")); } }
        }
        string lastPr; int lastSpec = -1;
        void ResetHudCache() { lastPr = null; lastSpec = -1; listSig = 0; hudTxtT = 0; tagName.Clear(); }
        // mũi tên chỉ cửa thoát: khỉ thấy khi cửa đã mở, Quái Khỉ (chế độ Sống sót) thấy từ đầu ván
        void ExitArrow(Game G, CamRig cam, bool txt)
        {
            var p = G.player; ExitMarker tgt = null; Color col = Theme.Green; V3? key = null; string what = null;
            if (p.alive && !p.escaped)
            {
                var ex = G.world.markers.exit;
                if (p.monster && !p.infected && G.mode == "song" && G.door >= 0 && G.door < ex.Count) { tgt = ex[G.door]; col = Cv.Hex(0xff5a3c); }
                else if (!p.monster && G.exitsOpen) { float bd = 1e9f; foreach (var e in G.OpenExitList()) { float d = MathX.Hyp2(e.p.x - p.pos.x, e.p.z - p.pos.z); if (d < bd) { bd = d; tgt = e; } } }
                else if (!p.monster && G.mode == "thoat" && G.powered)
                {
                    col = Theme.Gold;
                    if (G.keyBy == p) { float bd = 1e9f; foreach (var e in ex) { float d = MathX.Hyp2(e.p.x - p.pos.x, e.p.z - p.pos.z); if (d < bd) { bd = d; tgt = e; } } what = L("Cổng ", "Gate "); }
                    else if (G.keyOn) { key = G.keyP; what = L("Chìa khoá ", "Key "); }
                }
            }
            Show(hArrow, tgt != null || key != null); if (tgt == null && key == null) return;
            float tx = (key.HasValue ? key.Value.x : tgt.p.x + tgt.outDir.x * 2.4f) - p.pos.x, tz = (key.HasValue ? key.Value.z : tgt.p.z + tgt.outDir.z * 2.4f) - p.pos.z, y = cam.yaw;
            float f = tx * Mathf.Sin(y) + tz * Mathf.Cos(y), r = -tx * Mathf.Cos(y) + tz * Mathf.Sin(y);
            arrowTxt.rectTransform.localRotation = Quaternion.Euler(0, 0, -Mathf.Atan2(r, f) * Mathf.Rad2Deg);
            arrowTxt.color = col; hArrowT.color = col;
            if (txt) Set(hArrowT, what != null ? what + Mathf.RoundToInt(MathX.Hyp2(tx, tz)) + " m" : T((p.monster ? "Cửa thoát " : "Cửa ra ") + Mathf.RoundToInt(MathX.Hyp2(tx, tz)) + " m"));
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
                bool ok = show && c != null && c.alive && !c.escaped && c != me && (Cv.P(c.pos) - camP).sqrMagnitude < (c.monster && !c.infected ? 18 * 18 : 32 * 32); // bản 38: tên quái chỉ hiện khi ở gần (xa đã có chỉ báo khoảng cách)
                if (ok)
                {
                    float top = c.monster && !c.infected ? 2.75f : c.infected ? 1.75f : 1.62f;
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
            Declutter(camP, G);
        }
        // bản 38: tên trên đầu không chồng lên nhau khi nhiều người đứng sát (đẩy tên ở xa hơn lên trên)
        readonly List<(float d, Text t)> tagOn = new List<(float, Text)>();
        void Declutter(Vector3 camP, Game G)
        {
            tagOn.Clear();
            for (int i = 0; i < tags.Count && i < G.chars.Count; i++)
                if (tags[i].gameObject.activeSelf) tagOn.Add(((Cv.P(G.chars[i].pos) - camP).sqrMagnitude, tags[i]));
            if (tagOn.Count < 2) return;
            tagOn.Sort((a, b) => a.d.CompareTo(b.d));
            for (int i = 1; i < tagOn.Count; i++)
            {
                var rt = tagOn[i].t.rectTransform; var p = (Vector2)rt.localPosition;
                for (int guard = 0; guard < 8; guard++)
                {
                    bool hit = false;
                    for (int j = 0; j < i; j++)
                    {
                        var q = (Vector2)tagOn[j].t.rectTransform.localPosition; float w = (tagOn[i].t.preferredWidth + tagOn[j].t.preferredWidth) * 0.5f + 6;
                        if (Mathf.Abs(p.x - q.x) < w && Mathf.Abs(p.y - q.y) < 24) { p.y = q.y + 24; hit = true; }
                    }
                    if (!hit) break;
                }
                rt.localPosition = p;
            }
        }
    }
}
