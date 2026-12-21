// Hướng dẫn khoảng 30 giây ở ván đầu tiên (Prefs.tut = false). Mỗi bước tự qua khi người chơi làm đúng việc,
// hoặc sau vài giây. Bỏ qua: Tab (PC) hoặc nút Bỏ qua (điện thoại). Xem lại: Cài đặt > Chơi lại hướng dẫn.
// Prefs.tut chỉ nằm trong bộ nhớ; có tài khoản thì máy chủ giữ hộ (không ghi xuống máy).
using UnityEngine;
using UnityEngine.UI;
using TDM.Core;
using static TDM.Client.UiKit;
using Char = TDM.Core.Char;

namespace TDM.Client
{
    public partial class Ui
    {
        class TutStep { public string vi, en, viT, enT; public System.Func<Char, bool> done; public float max = 8; }
        Image tutBox, tutBar; Text tutTxt, tutN, tutSkip; Button tutSkipBtn;
        TutStep[] tutSteps; int tutI = -1; float tutT, tutYaw0, tutYawSum, tutSprint; V3 tutP0; bool tutOn; int tutTabFrame = -1;

        bool tutTouch; // bản 19: theo đúng kiểu HUD đã dựng (có nút chạm thì chữ hướng dẫn nói về nút chạm)
        void BuildTut(RectTransform parent, bool touch)
        {
            tutTouch = touch;
            // trong ván: giữ khung tối gọn, không che màn
            tutBox = Panel(parent, "tut", Theme.Card); At(tutBox.rectTransform, 0.5f, 1, 900, touch ? 130 : 140, 0, touch ? -140 : -178, 0.5f, 1); // bản 38: PC nằm dưới dòng nhiệm vụ (trước đè lên) // bản 23 // bản 20: điện thoại nằm dưới thanh nhiệm vụ
            tutN = Txt(tutBox.transform, "", touch ? 20 : 17, Theme.Gold, TextAnchor.UpperLeft, true, "n", false); At(tutN.rectTransform, 0, 1, 300, 26, 24, -14, 0, 1);
            tutTxt = Txt(tutBox.transform, "", touch ? 30 : 25, Theme.Ink, TextAnchor.MiddleCenter, true, "t", false); Fill(tutTxt.rectTransform, 24, 22, 24, 36);
            tutTxt.horizontalOverflow = HorizontalWrapMode.Wrap; Outline(tutTxt, 2);
            var bb = Img(tutBox.transform, new Color(0, 0, 0, 0.5f), Round, "bar"); var r = bb.rectTransform; r.anchorMin = new Vector2(0, 0); r.anchorMax = new Vector2(1, 0); r.pivot = new Vector2(0.5f, 0); r.offsetMin = new Vector2(24, 12); r.offsetMax = new Vector2(-24, 20);
            tutBar = Img(bb.transform, Theme.Gold, Round, "fill"); Fill(tutBar.rectTransform);
            if (touch) { tutSkipBtn = Btn(tutBox.transform, "Bỏ qua", EndTut, "sec", 20, 150, 50); At((RectTransform)tutSkipBtn.transform, 1, 1, 150, 50, -14, -10, 1, 1); }
            else { tutSkip = Txt(tutBox.transform, "Tab: bỏ qua", 16, Theme.Mut, TextAnchor.UpperRight, false); At(tutSkip.rectTransform, 1, 1, 240, 24, -20, -14, 1, 1); }
            tutBox.gameObject.SetActive(false); tutOn = false; tutI = -1;
        }

        // gọi khi vào ván (không phải ván xem nền ở menu)
        public void StartTut(Game G, CamRig cam)
        {
            if (!tutBox) return;
            tutOn = false; tutBox.gameObject.SetActive(false);
            if (Prefs.tut || G.player == null) return;
            var p = G.player; bool m = p.monster;
            string obj = G.mode == "vuot" ? "Nhảy qua đá về đích. Quái dưới hồ chỉ nghe tiếng nước: ném sỏi (chuột phải) xuống nước để dụ nó đi chỗ khác."
                : G.mode == "thoat" ? "Sửa đủ trạm điện (giữ E) để hai cổng có điện và mở, rồi chạy ra."
                : G.rules49 ? "Chạm vào hộp quà để nhặt, mang về cây thông ở sảnh giữa. Đủ quà là cửa thoát mở." : "Trốn Quái Khỉ, sống tới hết giờ là thắng.";
            string objEn = G.mode == "vuot" ? "Jump across the stones to the finish. The lake monsters only hear the water: throw stones (right-click) into the water to lure them away."
                : G.mode == "thoat" ? "Repair enough power stations (hold E) to power both gates open, then run out."
                : G.rules49 ? "Touch a gift to pick it up and bring it to the tree in the hall. Enough gifts open the exit." : "Hide from the monster and survive until time runs out.";
            string objT = obj.Replace("(giữ E)", "(giữ nút Sửa)").Replace("Giữ E", "Giữ nút Sửa").Replace("(chuột phải)", "(nút Ném sỏi)"), objEnT = objEn.Replace("(hold E)", "(hold Repair)").Replace("Hold E", "Hold Repair").Replace("(right-click)", "(Throw stone button)");
            tutSteps = m ? new[]
            {
                new TutStep { vi = "Đi bằng W A S D, rê chuột để nhìn.", en = "Move with W A S D, move the mouse to look.", viT = "Kéo cần gạt bên trái để đi, vuốt bên phải để nhìn.", enT = "Drag the left stick to move, swipe on the right to look.", done = c => Moved(c, 5) && tutYawSum > 0.8f },
                new TutStep { vi = "Chuột phải: tóm khỉ con ở gần.", en = "Right click: grab a cub near you.", viT = "Bấm nút Tóm khi khỉ con ở gần.", enT = "Tap Grab when a cub is near.", done = c => c.holding != null, max = 9 },
                new TutStep { vi = "Đang cầm: chuột trái. Cúi xuống là đập sàn, ngẩng lên là bóp nát, nhìn ngang là ném.", en = "Holding: left click. Look down to slam, look up to crush, look ahead to throw.", viT = "Đang cầm: bấm Tấn công. Vuốt nhìn xuống là đập sàn, nhìn lên là bóp nát, nhìn ngang là ném.", enT = "Holding: tap Attack. Look down to slam, up to crush, ahead to throw.", max = 7 },
                new TutStep { vi = "Q thả khỉ ra. Giết xong, chuột phải nhặt xác, giữ chuột trái để giơ, nhấn nhanh chuột trái để ném, Q đặt xuống. C lao tới, R gầm.", en = "Q lets go. After a kill, right click picks up the body, hold left click to raise it, a quick left click throws it, Q puts it down. C lunges, R roars.", viT = "Nút Thả để buông. Giết xong, bấm Tóm để nhặt xác, giữ Tóm để giơ, chạm nhanh Tóm để ném, Thả để đặt xuống.", enT = "Let go releases. After a kill, tap Grab to pick up the body, hold Grab to raise it, tap Grab quickly to throw it, Release to put it down.", max = 7 },
                new TutStep { vi = "Khỉ con đấm bạn 3 phát sẽ cứu được bạn chúng. Giết nhanh!", en = "Cubs that punch you 3 times free their friend. Kill fast!", viT = "Khỉ con đấm bạn 3 phát sẽ cứu được bạn chúng. Giết nhanh!", enT = "Cubs that punch you 3 times free their friend. Kill fast!", max = 5 },
            } : new[]
            {
                new TutStep { vi = "Đi bằng W A S D, rê chuột để nhìn.", en = "Move with W A S D, move the mouse to look.", viT = "Kéo cần gạt bên trái để đi, vuốt bên phải để nhìn.", enT = "Drag the left stick to move, swipe on the right to look.", done = c => Moved(c, 5) && tutYawSum > 0.8f },
                new TutStep { vi = "Giữ Shift để chạy (tốn sức), C để lướt né.", en = "Hold Shift to run (uses stamina), C to dash.", viT = "Bấm nút Chạy để bật chạy, nút Lướt để né.", enT = "Tap Run to toggle running, Dash to dodge.", done = c => tutSprint > 0.6f, max = 8 },
                new TutStep { vi = "Space để nhảy. Nhìn vào tường rồi Space để leo.", en = "Space to jump. Face a wall and press Space to climb.", viT = "Bấm Nhảy. Quay vào tường rồi Nhảy để leo.", enT = "Tap Jump. Face a wall and Jump to climb.", done = c => c.climbing, max = 8 },
                new TutStep { vi = obj, en = objEn, viT = objT, enT = objEnT, max = 6 },
                new TutStep { vi = "Bạn bị nhốt thì tới sát lồng, giữ E 3 giây để cứu. Bị bắt lần hai là hoá quái.", en = "If friends are caged, stand by the cage and hold E for 3 seconds. Caught twice, you turn.", viT = "Bạn bị nhốt thì tới sát lồng, giữ nút Dùng 3 giây để cứu. Bị bắt lần hai là hoá quái.", enT = "If friends are caged, stand by the cage and hold Use for 3 seconds. Caught twice, you turn.", max = 6 },
                new TutStep { vi = "Viền đỏ và tim đập là quái đang gần. Bạn bị tóm thì đồng đội đấm quái 3 phát để cứu.", en = "Red edges and a heartbeat mean the monster is near. If a friend is grabbed, punch the monster 3 times.", viT = "Viền đỏ và tim đập là quái đang gần. Bạn bị tóm thì đồng đội đấm quái 3 phát để cứu.", enT = "Red edges and a heartbeat mean the monster is near. If a friend is grabbed, punch the monster 3 times.", max = 6 },
            };
            if (!m && !G.rules49) { var l = new System.Collections.Generic.List<TutStep>(tutSteps); l.RemoveAt(4); tutSteps = l.ToArray(); } // bản 49: bước cứu bạn trong lồng chỉ có ở Noel và Mất Điện
            tutOn = true; tutI = -1; tutP0 = p.pos; NextTut(cam);
        }
        bool Moved(Char c, float d) => V3.Dist(c.pos.WithY(0), tutP0.WithY(0)) > d;
        void NextTut(CamRig cam)
        {
            tutI++; tutT = 0; tutYawSum = 0; tutSprint = 0; tutYaw0 = cam != null ? cam.yaw : 0;
            if (tutSteps == null || tutI >= tutSteps.Length) { EndTut(); return; }
            var st = tutSteps[tutI]; bool tch = tutTouch || Platform.Touch;
            tutTxt.text = I18n.En ? (tch ? st.enT : st.en) : (tch ? st.viT : st.vi);
            tutN.text = L("Hướng dẫn ", "Tutorial ") + (tutI + 1) + "/" + tutSteps.Length;
            tutBox.gameObject.SetActive(true); Sfx.Play("click");
        }
        public void EndTut()
        {
            if (!tutOn) return;
            tutOn = false; if (tutBox) tutBox.gameObject.SetActive(false);
            Prefs.tut = true; R.PushSaveSoon();
            Toast(T("Xong hướng dẫn. Xem lại trong Cài đặt."), 4);
        }
        void TickTut(Game G, CamRig cam, float dt)
        {
            if (!tutOn || tutSteps == null || tutI < 0) return;
            var p = G.player; if (p == null || !p.alive || p.escaped || G.over) { tutOn = false; tutBox.gameObject.SetActive(false); return; }
            if (!Platform.Touch && Input.GetKeyDown(KeyCode.Tab)) { tutTabFrame = Time.frameCount; EndTut(); return; }
            tutT += dt;
            if (cam != null) { tutYawSum += Mathf.Abs(Mathf.DeltaAngle(tutYaw0 * Mathf.Rad2Deg, cam.yaw * Mathf.Rad2Deg)) * Mathf.Deg2Rad; tutYaw0 = cam.yaw; }
            if (p.inp != null && p.inp.sprint && (p.vel.x * p.vel.x + p.vel.z * p.vel.z) > 9) tutSprint += dt;
            var st = tutSteps[tutI];
            bool ok = st.done != null && st.done(p);
            float k = st.done != null ? (ok ? 1 : tutT / st.max) : tutT / st.max;
            var r = tutBar.rectTransform; r.anchorMin = Vector2.zero; r.anchorMax = new Vector2(Mathf.Clamp01(k), 1); r.offsetMin = r.offsetMax = Vector2.zero;
            if ((ok && tutT > 2.2f) || tutT >= st.max) NextTut(cam);
        }
    }
}
