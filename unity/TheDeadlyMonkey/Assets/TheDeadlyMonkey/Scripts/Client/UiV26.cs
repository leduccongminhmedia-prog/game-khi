// Bản 26: chữ nhắc trong ván cho thùng gỗ, nắp cống, thang máy, khỉ phản bội; báo mạng yếu;
// màn xem lại ván (góc nhìn quái); màn tự xếp bản đồ 7 x 5 ô (mã chia sẻ); ô nhập mã map trong phòng riêng; mã mời bản chơi thử kín.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TDM.Core;
using static TDM.Client.UiKit;
using Char = TDM.Core.Char;
using V3 = TDM.Core.V3;

namespace TDM.Client
{
    public partial class Ui
    {
        // nhãn nút Dùng trên điện thoại (null = để TouchUi tự chọn)
        public string use26;

        void BuildV26()
        {
            BuildWeakNet(); BuildReplay(); BuildMapMaker();
            Net.OnBetaNeeded = BetaModal;
        }

        // ---------------- chữ nhắc trong ván
        void HudTexts26(Game G, Char p, bool meMon, bool alive, ref string pr, ref bool use)
        {
            use26 = null;
            if (!alive || p.grabbedBy != null || p.hideIn >= 0 || p.escaped) return;
            bool tch = Platform.Touch;
            string Tap(string vi, string en) => tch ? L("Bấm Dùng: " + vi, "Tap Use: " + en) : L("E: " + vi, "E: " + en);
            string Hold(string vi, string en) => tch ? L("Giữ Dùng " + vi, "Hold Use " + en) : L("Giữ E " + vi, "Hold E " + en);
            if (!meMon)
            {
                if (p.crate >= 0)
                {
                    use26 = "place"; use = true;
                    pr = tch ? L("Đang bê thùng · Dùng: đặt xuống (kê để trèo, chặn cửa) · Tấn công: ném vào quái", "Carrying a crate · Use: put down (stack to climb, block a door) · Attack: throw at the monster")
                             : L("Đang bê thùng · E: đặt xuống (kê để trèo, chặn cửa) · Chuột trái: ném vào quái", "Carrying a crate · E: put down (stack to climb, block a door) · Left click: throw at the monster");
                    return;
                }
                foreach (var h in G.hatches)
                {
                    float d = MathX.Hyp2(p.pos.x - h.p.x, p.pos.z - h.p.z); if (Mathf.Abs(p.pos.y - h.p.y) > 1.2f) continue;
                    if (!h.open && d < 1.7f)
                    {
                        if (p.traitor) { pr = L("Kẻ phản bội cạy không ăn thua, cứ làm bộ cho khỏi lộ", "As the traitor your prying does nothing: just pretend"); return; }
                        if (!G.SideReady) { if (pr == "") pr = G.mode == "nhiem" ? L("Nắp cống hàn chết trong chế độ này", "The hatch is welded shut in this mode") : L("Nắp cống kẹt cứng: chỉ cạy được khi gần đủ điện (còn thiếu 1 cầu dao hoặc trạm)", "The hatch is stuck: it opens once power is almost back (1 breaker or station left)"); continue; }
                        use26 = "pry"; use = true;
                        pr = (p.inp.use ? L("Đang cạy nắp cống… ", "Prying the hatch… ") : Hold("để cạy nắp cống ", "to pry the sewer hatch ")) + Mathf.FloorToInt(h.prog * 100) + "%";
                        return;
                    }
                    if (h.open && d < 3 && pr == "")
                        pr = h.lockT > 0 ? L("Nắp cống bị khoá: còn " + Mathf.CeilToInt(h.lockT) + " giây", "Hatch locked: " + Mathf.CeilToInt(h.lockT) + " s left")
                                         : p.traitor ? L("Nắp cống đã mở · kẻ phản bội không thoát được", "Hatch open · the traitor can't escape")
                                         : L("Nắp cống đã mở: bước vào miệng cống để chui xuống", "Hatch open: step into it to drop down");
                }
                foreach (var e in G.elevs)
                {
                    var f = Game.CabinFront(e); if (MathX.Hyp2(p.pos.x - f.x, p.pos.z - f.z) > 2.8f || Mathf.Abs(p.pos.y - e.p.y) > 1.5f) continue;
                    if (e.st == 0)
                    {
                        if (p.card && !G.SideReady) { pr = L("Thang máy chưa có điện: bật thêm cầu dao rồi quẹt thẻ", "The elevator has no power yet: turn on more breakers"); continue; }
                        if (p.card) { use26 = "call"; use = true; pr = Tap("quẹt thẻ gọi thang máy", "swipe the card to call the elevator"); return; }
                        if (pr == "") pr = L("Thang máy cần thẻ: thẻ nằm đâu đó trong toà nhà", "The elevator needs a card: it's somewhere in the building");
                    }
                    else if (e.st == 1 && pr == "")
                        pr = e.lockT > 0 ? L("Thang máy bị khoá: còn " + Mathf.CeilToInt(e.lockT) + " giây", "Elevator locked: " + Mathf.CeilToInt(e.lockT) + " s left")
                                         : L("Vào buồng thang máy để thoát! Còn " + Mathf.CeilToInt(e.t) + " giây, chở 2 khỉ", "Get in the elevator to escape! " + Mathf.CeilToInt(e.t) + " s left, room for 2");
                }
                if (p.traitor && pr == "") TraitorHint(G, p, ref pr, ref use, tch);
                if (pr == "" && p.ground && p.gun == null && p.holding == null)
                {
                    var cr = G.NearCrate(p, 1.45f);
                    if (cr != null && cr.st == 0 && !G.CrateOnTop(cr) && !G.SomeoneOn(cr)) { use26 = "crate"; use = true; pr = Tap("bê thùng gỗ (kê trèo, chặn cửa, ném choáng quái)", "lift the crate (stack, block doors, stun the monster)"); }
                }
                if (pr == "" && G.InHaze(p.pos)) pr = L("Đang núp trong khói: quái khó thấy bạn", "Hiding in smoke: the monster can barely see you");
                if (pr == "" && p.wetT > 0 && p.slipK > 0.2f) pr = L("Sàn ướt trơn: khó dừng lại, mùi của bạn bị nước cuốn đi", "Wet floor: hard to stop, and the water washes your scent away");
            }
            else if (pr == "")
            {
                foreach (var b in G.world.thin)
                {
                    if (!b.on) continue; var q = b.box.Clamp(p.pos.WithY(1));
                    if (MathX.Hyp2(q.x - p.pos.x, q.z - p.pos.z) < 2.2f) { pr = tch ? L("Tường mỏng: chém hoặc lao vào để húc sập", "Thin wall: slash or lunge to smash it") : L("Tường mỏng: chém (chuột trái) hoặc lao (C) để húc sập", "Thin wall: slash (left click) or lunge (C) to smash it"); return; }
                }
                var cr = G.NearCrate(p, 1.8f);
                if (cr != null && cr.st == 0) { pr = L("Thùng gỗ chắn đường: chém để đập vỡ", "A crate is in the way: slash to smash it"); return; }
                if (G.scents.Count > 0 && G.mode == "song") foreach (var s in G.scents) if (MathX.Hyp2(s.p.x - p.pos.x, s.p.z - p.pos.z) < 2.5f) { pr = L("Vệt mùi khỉ còn mới: lần theo các đốm xanh", "Fresh monkey scent: follow the green wisps"); break; }
            }
        }
        void TraitorHint(Game G, Char p, ref string pr, ref bool use, bool tch)
        {
            string hold = tch ? L("Giữ Dùng 2,5 giây: ", "Hold Use 2.5 s: ") : L("Giữ E 2,5 giây: ", "Hold E 2.5 s: ");
            string wait = p.betrayCd > 0 ? L(" (chờ " + Mathf.CeilToInt(p.betrayCd) + " giây)", " (wait " + Mathf.CeilToInt(p.betrayCd) + " s)") : "";
            bool near = false; string kind = "lockx";
            if (G.exitsOpen) foreach (var e in G.OpenExitList()) if (MathX.Hyp2(p.pos.x - e.p.x, p.pos.z - e.p.z) < 3.5f) near = true;
            if (!near) foreach (var e in G.elevs) if (e.st == 1 && e.lockT <= 0 && V3.Dist(Game.CabinFront(e, 1.6f), p.pos) < 2.5f) near = true;
            if (!near) foreach (var h in G.hatches) if (h.open && h.lockT <= 0 && MathX.Hyp2(p.pos.x - h.p.x, p.pos.z - h.p.z) < 2.5f) near = true;
            if (!near) foreach (var b in G.world.thin) if (b.on) { var q = b.box.Clamp(p.pos.WithY(1)); if (MathX.Hyp2(q.x - p.pos.x, q.z - p.pos.z) < 1.6f) { near = true; kind = "breakw"; break; } }
            if (!near) return;
            use26 = kind; use = true;
            pr = hold + (kind == "lockx" ? L("khoá lối thoát 15 giây", "lock this exit for 15 s") : L("phá tường mở đường cho quái", "break the wall for the monster")) + wait;
        }

        // ---------------- báo mạng yếu (góc trên, giữa)
        Image weakPill; Text weakTxt; int weakMs = -1;
        void BuildWeakNet()
        {
            if (!hud) return;
            weakPill = Img(hud, new Color(0.55f, 0.06f, 0.06f, 0.82f), RoundS, "weaknet"); At(weakPill.rectTransform, 0.5f, 1, 300, 40, 0, -118); weakPill.raycastTarget = false;
            // ba vạch sóng, vạch cao nhất mờ đi
            for (int i = 0; i < 3; i++) { var b = Img(weakPill.transform, new Color(1, 1, 1, i == 2 ? 0.25f : 0.95f), null, "bar" + i); At(b.rectTransform, 0, 0, 6, 8 + i * 7, 18 + i * 9, 9, 0, 0); b.raycastTarget = false; }
            weakTxt = Txt(weakPill.transform, "", 18, Theme.Ink, TextAnchor.MiddleLeft, true, "t", false); Fill(weakTxt.rectTransform, 56, 0, 8, 0); weakTxt.raycastTarget = false;
            weakPill.gameObject.SetActive(false);
        }
        public void SetWeakNet(bool on, float rtt)
        {
            if (!weakPill) return;
            if (weakPill.gameObject.activeSelf != on) weakPill.gameObject.SetActive(on);
            if (!on) return;
            int ms = Mathf.RoundToInt(rtt / 10) * 10; if (ms == weakMs) return; weakMs = ms;
            weakTxt.text = L("Mạng yếu", "Weak network") + (ms > 0 ? "  " + ms + " ms" : "");
        }

        // ---------------- xem lại ván
        Text repTitle, repTime, repPlay, repSpd; RectTransform repFill; float repLast = -1;
        void BuildReplay()
        {
            var s = Scr("replay", false);
            var top = Img(s, new Color(0, 0, 0, 0.55f), RoundS, "top"); At(top.rectTransform, 0.5f, 1, 620, 54, 0, -20);
            repTitle = Txt(top.transform, "", 24, Theme.Gold, TextAnchor.MiddleCenter, true, "t", false); Fill(repTitle.rectTransform); repTitle.font = FB;
            var bar = Img(s, new Color(0.05f, 0.045f, 0.04f, 0.88f), RoundS, "bar", true); At(bar.rectTransform, 0.5f, 0, 1240, 96, 0, 24);
            var row = New("row", bar.transform); Fill(row, 18, 12, 18, 12); HList(row, 14, 0, TextAnchor.MiddleLeft);
            var bp = Btn(row, "", () => R.ReplayToggle(), "main", 22, 150, 64, false); repPlay = Label(bp);
            var bs = Btn(row, "", () => R.ReplaySpeed(), "sec", 22, 110, 64, false); repSpd = Label(bs);
            var track = Img(row, new Color(1, 1, 1, 0.12f), RoundS, "track"); LE(track, -1, 18, 1);
            var fl = Img(track.transform, Theme.Blood2, RoundS, "fill"); repFill = fl.rectTransform; repFill.anchorMin = Vector2.zero; repFill.anchorMax = new Vector2(0, 1); repFill.offsetMin = repFill.offsetMax = Vector2.zero;
            repTime = Txt(row, "", 20, Theme.Ink, TextAnchor.MiddleCenter, true, "time", false); LE(repTime, 150, 60);
            Btn(row, L("Thoát", "Exit"), () => R.ExitReplay(), "red", 22, 150, 64, false);
        }
        public void RefreshReplay()
        {
            if (!repTitle) return;
            repTitle.text = L("XEM LẠI · GÓC NHÌN CỦA QUÁI", "REPLAY · MONSTER'S VIEW");
            repPlay.text = R.RepProgress >= 0.999f ? L("Xem lại", "Again") : R.repPause ? L("Chạy", "Play") : L("Dừng", "Pause");
            repSpd.text = "x" + Mathf.RoundToInt(R.repSpeed);
            repLast = -1; TickReplay();
        }
        public void TickReplay()
        {
            if (!repFill) return;
            float k = R.RepProgress; if (Mathf.Abs(k - repLast) < 0.002f) return;
            bool endNow = k >= 0.999f, endWas = repLast >= 0.999f; repLast = k;
            repFill.anchorMax = new Vector2(k, 1); repTime.text = R.RepTime;
            if (endNow != endWas) repPlay.text = endNow ? L("Xem lại", "Again") : R.repPause ? L("Chạy", "Play") : L("Dừng", "Pause");
        }

        // ---------------- tự xếp bản đồ
        public static string myMapCode = ""; // mã map đang xếp (giữ trong lúc mở game, lưu lâu dài thì bấm Lưu lên máy chủ)
        int[] mk = new int[Level2.N]; uint mkSeed; int mkPick = Level2.OPEN; string mkFrom = "menu";
        readonly Button[] mkCell = new Button[Level2.N]; readonly List<(Button b, int t)> mkPal = new List<(Button, int)>();
        InputField mkCodeIn; Text mkMsg; RectTransform mkSaved;
        static readonly Color[] MK_COL =
        {
            new Color(0, 0, 0, 0.35f), Cv.Hex(0x8a7a42), Cv.Hex(0x7a6c3c), Cv.Hex(0x6e5f33), Cv.Hex(0x5f6a72), Cv.Hex(0x7a5530), Cv.Hex(0x3f6c80), Cv.Hex(0x6a6a6a),
            Cv.Hex(0x806a50), Cv.Hex(0x2f8a45), Cv.Hex(0x3a6fb0), Cv.Hex(0x4b5a36), Cv.Hex(0xb08a20), Cv.Hex(0xa2232b), Cv.Hex(0xc0a030), Cv.Hex(0x707a80),
        };
        static string MkName(int t, bool shortN) => (shortN ? (I18n.En ? Level2.SHORT_EN : Level2.SHORT_VI) : (I18n.En ? Level2.NAME_EN : Level2.NAME_VI))[t];
        void BuildMapMaker()
        {
            var s = Scr("mapmk", true, 1600, 940);
            var pn = Panel(s, "panel"); At(pn.rectTransform, 0.5f, 0.5f, 1560, 900);
            var col = New("col", pn.transform); Fill(col, 26, 20, 26, 20); VList(col, 10);
            var head = Row(col, 56, 12);
            var ht = HeadTxt(head, L("Tự xếp bản đồ", "Map maker"), 34, Theme.Gold, TextAnchor.MiddleLeft); LE(ht, -1, 52, 1);
            Btn(head, L("Quay lại", "Back"), MapMakerBack, "sec", 20, 170, 50, false);
            Note(col, L("Chọn loại phòng bên phải rồi bấm vào ô để đặt. Cần ít nhất: 1 Cửa ra ở mép, 1 Khỉ xuất phát, 1 Quái xuất phát, 1 Cầu dao. Các phòng phải nối liền nhau. Gửi mã cho bạn để chơi cùng map.",
                     "Pick a room type on the right, then tap a cell. You need at least 1 Exit on the edge, 1 Cub start, 1 Monster start and 1 Breaker, all connected. Share the code to play the same map."), 17, null, 48);
            var body = Row(col, 640, 22); body.GetComponent<HorizontalLayoutGroup>().childAlignment = TextAnchor.UpperLeft;
            // lưới 7 x 5
            var grid = New("grid", body); LE(grid, 890, 640);
            var gl = grid.gameObject.AddComponent<GridLayoutGroup>(); gl.cellSize = new Vector2(122, 122); gl.spacing = new Vector2(6, 6); gl.constraint = GridLayoutGroup.Constraint.FixedColumnCount; gl.constraintCount = Level2.CW; gl.childAlignment = TextAnchor.UpperLeft;
            for (int j = 0; j < Level2.CH; j++)
                for (int i = 0; i < Level2.CW; i++)
                {
                    int k = Level2.Idx(i, j);
                    var b = Btn(grid, "", () => { mk[k] = mk[k] == mkPick ? Level2.NONE : mkPick; PaintMk(); }, "opt", 20, -1, -1, false); mkCell[k] = b;
                    var lab = Label(b); lab.resizeTextForBestFit = true; lab.resizeTextMinSize = 12; lab.resizeTextMaxSize = 22;
                    if (Level2.Edge(k)) { var e = Img(b.transform, new Color(1, 1, 1, 0.12f), null, "edge"); At(e.rectTransform, 0.5f, 0, 110, 4, 0, 4); e.raycastTarget = false; }
                }
            // bảng chọn loại phòng + mã
            var right = New("right", body); VList(right, 8); LE(right, 600, 640);
            var pal = New("pal", right); LE(pal, -1, 340);
            var pg = pal.gameObject.AddComponent<GridLayoutGroup>(); pg.cellSize = new Vector2(194, 38); pg.spacing = new Vector2(6, 6); pg.constraint = GridLayoutGroup.Constraint.FixedColumnCount; pg.constraintCount = 3;
            mkPal.Clear();
            for (int t = 1; t < MK_COL.Length; t++)
            {
                int tt = t; var b = Btn(pal, MkName(t, false), () => { mkPick = tt; PaintMk(); }, "opt", 16, -1, -1, false); mkPal.Add((b, t));
                var sw = Img(b.transform, MK_COL[t], RoundS, "sw"); At(sw.rectTransform, 0, 0.5f, 10, 26, 8, 0, 0, 0.5f); sw.raycastTarget = false;
            }
            var r1 = Row(right, 48, 8);
            Btn(r1, L("Ngẫu nhiên", "Random"), () => { mkSeed = Level2.NewSeed(); mk = Level2.RandomLayout(mkSeed); PaintMk(); }, "sec", 17, 145, 46, false);
            Btn(r1, L("Xoá hết", "Clear"), () => { for (int k = 0; k < mk.Length; k++) mk[k] = Level2.NONE; PaintMk(); }, "sec", 17, 120, 46, false);
            Btn(r1, L("Chép mã", "Copy code"), () => { GUIUtility.systemCopyBuffer = MkCode(); Toast(L("Đã chép mã bản đồ.", "Map code copied.")); }, "sec", 17, 145, 46, false);
            Btn(r1, L("Dán mã", "Paste"), () => LoadMk(GUIUtility.systemCopyBuffer), "sec", 17, 145, 46, false);
            mkCodeIn = Field(right, L("Mã bản đồ (TDM1-…)", "Map code (TDM1-…)"), -1, 46, false, 80);
            mkCodeIn.onEndEdit.AddListener(v => { if (v != MkCode()) LoadMk(v); });
            mkMsg = Note(right, "", 17, null, 46);
            var r2 = Row(right, 56, 8);
            if (GameRunner.OFFLINE_TEST) Btn(r2, L("Chơi thử", "Test play"), () => { if (MkOk()) { myMapCode = MkCode(); R.StartTest(offMode, "ma:" + myMapCode, offRole == "mon" ? "monster" : offRole == "cub" ? "monkey" : "random"); } }, "main", 20, 190, 54, false);
            Btn(r2, L("Dùng cho phòng", "Use in room"), () => { if (!MkOk()) return; myMapCode = MkCode(); if (room != null && Json.B(room.GetValueOrDefault("priv"))) { SetRule("map", "ma:" + myMapCode); ShowRoom(); } else Toast(L("Vào phòng riêng (bạn là chủ phòng) rồi bấm lại.", "Join a private room you host, then try again.")); }, "sec", 18, 190, 54, false);
            Btn(r2, L("Lưu", "Save"), SaveMk, "sec", 18, 150, 54, false);
            var sl = Txt(right, L("Bản đồ đã lưu", "Saved maps"), 17, Theme.Mut, TextAnchor.MiddleLeft, true, "sl", false); LE(sl, -1, 24);
            mkSaved = New("saved", right); HList(mkSaved, 6, 0, TextAnchor.MiddleLeft); LE(mkSaved, -1, 44);
        }
        string MkCode() => Level2.Encode(mk, mkSeed);
        bool MkOk() { var pr = Level2.Problem(mk, I18n.En); if (pr == null) return true; Toast(pr); return false; }
        void LoadMk(string code)
        {
            code = (code ?? "").Trim();
            if (code.StartsWith("ma:")) code = code.Substring(3);
            if (!Level2.Decode(code, out var c, out var sd) || c.Length != Level2.N) { if (mkMsg) { mkMsg.text = L("Mã bản đồ không đúng.", "That map code isn't valid."); mkMsg.color = Theme.Red; } return; }
            mk = c; mkSeed = sd; PaintMk();
        }
        public void OpenMapMaker(string from)
        {
            mkFrom = from; CloseModal();
            if (!string.IsNullOrEmpty(myMapCode) && Level2.Decode(myMapCode, out var c, out var sd) && c.Length == Level2.N) { mk = c; mkSeed = sd; }
            else if (System.Array.TrueForAll(mk, x => x == Level2.NONE)) { mkSeed = Level2.NewSeed(); mk = Level2.RandomLayout(mkSeed); }
            Show("mapmk"); PaintMk(); RefreshSavedMaps();
        }
        void MapMakerBack()
        {
            if (Level2.Problem(mk, false) == null) myMapCode = MkCode();
            if (mkFrom == "room" && room != null) ShowRoom();
            else { Show("menu"); if (mkFrom == "off") OfflineModal(); }
        }
        void PaintMk()
        {
            if (mkCell[0] == null) return;
            for (int k = 0; k < mk.Length; k++)
            {
                var b = mkCell[k]; int t = mk[k];
                ((Image)b.targetGraphic).color = t == Level2.NONE ? new Color(0, 0, 0, 0.35f) : MK_COL[t];
                Label(b).text = t == Level2.NONE ? "" : MkName(t, false);
            }
            foreach (var (b, t) in mkPal) SetOn(b, t == mkPick);
            string code = MkCode(); if (mkCodeIn && !mkCodeIn.isFocused) mkCodeIn.SetTextWithoutNotify(code);
            var pr = Level2.Problem(mk, I18n.En);
            if (mkMsg) { mkMsg.text = pr ?? L("Bản đồ chơi được. Gửi mã cho bạn bè để chơi cùng.", "This map is playable. Send the code to friends."); mkMsg.color = pr == null ? Theme.Green : Theme.Gold; }
        }
        void SaveMk()
        {
            if (!MkOk()) return; myMapCode = MkCode();
            if (!Net.LoggedIn) { Toast(L("Đã giữ map trong lần mở game này. Đăng nhập để lưu lên máy chủ.", "Kept for this session. Log in to save it on the server.")); return; }
            Net.Req("maps.save", new JObj { ["code"] = myMapCode, ["name"] = L("Map ", "Map ") + System.DateTime.Now.ToString("dd/MM HH:mm") }, r => { Toast(L("Đã lưu bản đồ.", "Map saved.")); FillSaved(Json.A(r.GetValueOrDefault("list"))); }, e => Toast(e));
        }
        void RefreshSavedMaps()
        {
            if (!mkSaved) return; Clear(mkSaved);
            if (!Net.LoggedIn) { var n = Txt(mkSaved, L("Đăng nhập để lưu tối đa 8 bản đồ.", "Log in to save up to 8 maps."), 16, Theme.Mut, TextAnchor.MiddleLeft, false, "n", false); LE(n, -1, 40); return; }
            Net.Req("maps.list", null, r => FillSaved(Json.A(r.GetValueOrDefault("list"))), _ => { });
        }
        void FillSaved(List<object> list)
        {
            if (!mkSaved) return; Clear(mkSaved);
            if (list == null || list.Count == 0) { var n = Txt(mkSaved, L("Chưa có bản đồ nào.", "No saved maps yet."), 16, Theme.Mut, TextAnchor.MiddleLeft, false, "n", false); LE(n, -1, 40); return; }
            int shown = 0;
            foreach (var o in list)
            {
                if (!(o is JObj m) || shown >= 4) continue; shown++;
                string code = Json.S(m.GetValueOrDefault("code")), name = Json.S(m.GetValueOrDefault("name")) ?? "Map";
                Btn(mkSaved, name, () => LoadMk(code), "sec", 14, 112, 40, false);
                Btn(mkSaved, "x", () => Net.Req("maps.del", new JObj { ["code"] = code }, r => FillSaved(Json.A(r.GetValueOrDefault("list"))), e => Toast(e)), "red", 14, 30, 40, false);
            }
        }

        // ---------------- phòng riêng: dùng mã map tự xếp
        InputField roomMapIn; RectTransform roomMapRow;
        void RoomMapRow(Transform p)
        {
            var row = Row(p, 46, 6); roomMapRow = row;
            var lb = Txt(row, L("Mã map", "Map code"), 19, Theme.Mut, TextAnchor.MiddleLeft, true, "l", false); LE(lb, 120, 40);
            roomMapIn = Field(row, L("dán mã TDM1-…", "paste a TDM1-… code"), 250, 44, false, 80);
            Btn(row, L("Đặt", "Set"), () => { var c = roomMapIn.text.Trim(); if (c.StartsWith("ma:")) c = c.Substring(3); if (c.Length > 0) SetRule("map", "ma:" + c); }, "sec", 16, 80, 42, false);
            Btn(row, L("Tự xếp", "Make"), () => OpenMapMaker("room"), "sec", 16, 100, 42, false);
        }
        void RenderRoomMap(bool priv, bool canEdit)
        {
            if (!roomMapRow) return;
            roomMapRow.gameObject.SetActive(priv);
            var ru = room?.GetValueOrDefault("rules") as JObj; string mp = ru != null ? Json.S(ru.GetValueOrDefault("map")) ?? "" : "";
            if (mp.StartsWith("ma:") && !roomMapIn.isFocused) roomMapIn.SetTextWithoutNotify(mp.Substring(3));
            foreach (var b in roomMapRow.GetComponentsInChildren<Button>()) b.interactable = canEdit;
            roomMapIn.interactable = canEdit;
        }

        // ---------------- mã mời bản chơi thử kín
        void BetaModal()
        {
            Modal(p =>
            {
                var h = HeadTxt(p, L("Bản chơi thử kín", "Closed test"), 30, Theme.Gold, TextAnchor.MiddleLeft); LE(h, -1, 44);
                Note(p, L("Đang chơi thử kín: cần mã mời để tạo tài khoản mới. Nhập mã người làm game gửi cho bạn rồi bấm lại Đăng ký hoặc Chơi bằng tài khoản khách.",
                          "This is a closed test: new accounts need an invite code. Enter the code you were given, then tap Register or Play as guest again."), 18, null, 74);
                var f = Field(p, L("Mã mời (TDM-…)", "Invite code (TDM-…)"), -1, 54, false, 24); f.text = Net.BetaCode;
                var br = Row(p, 60, 10);
                Btn(br, L("Đóng", "Close"), CloseModal, "sec", 20, 160, 56, false);
                var sp = New("sp", br); LE(sp, -1, -1, 1);
                Btn(br, L("Lưu mã", "Save code"), () => { Net.BetaCode = f.text.Trim().ToUpperInvariant(); CloseModal(); Toast(L("Đã nhớ mã mời. Bấm lại để tạo tài khoản.", "Code saved. Try creating the account again.")); }, "main", 22, 220, 56, false);
            }, 640);
        }
    }
}
