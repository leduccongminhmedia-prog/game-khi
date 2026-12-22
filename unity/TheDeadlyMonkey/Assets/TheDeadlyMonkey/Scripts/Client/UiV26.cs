// Bản 26: chữ nhắc trong ván cho thùng gỗ, nắp cống, thang máy, khỉ phản bội; báo mạng yếu;
// màn xem lại ván (góc nhìn quái); mã mời bản chơi thử kín. (Bản 28: bỏ màn tự xếp bản đồ và mã map.)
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
            BuildWeakNet(); BuildReplay();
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
            if (Prompt49(G, p, ref pr, ref use)) return; // bản 49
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
                // bản 38: đồ dời được (ghế, thùng rác, hộp...)
                if (pr == "" && p.mover >= 0) { use26 = "crate"; use = true; pr = tch ? L("Đang cầm đồ: Dùng để đặt xuống, Đánh để ném", "Holding an object: Use to put it down, Attack to throw") : L("Đang cầm đồ: E để đặt xuống, chuột trái để ném", "Holding an object: E to put it down, left click to throw"); }
                else if (pr == "" && p.ground && p.gun == null && p.holding == null && p.crate < 0 && G.NearMover(p, 1.25f) != null) { use26 = "crate"; use = true; pr = Tap("nhặt đồ lên (ném trúng quái thì quái choáng)", "pick it up (hit the monster to stun it)"); }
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
