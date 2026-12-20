// Phím và chuột (Input Manager cũ của Unity, chạy được ở mọi bản Unity 6 mà không cần gói thêm).
// Máy này chỉ gom phím thành "ý muốn" (đi hướng nào, vừa bấm nhảy...) rồi đưa vào luật chơi;
// chơi online thì gửi đúng những phím đó lên máy chủ, máy chủ tự quyết định mọi thứ.
using UnityEngine;
using TDM.Core;
using Char = TDM.Core.Char;

namespace TDM.Client
{
    public static class Controls
    {
        public static bool jump, fire, grab, lunge, roar, drop, emote, slash, item, ping, skill, toss; public static int mash, emoteId;
        static void ClearEdges() { jump = fire = grab = lunge = roar = drop = emote = slash = item = ping = skill = toss = false; mash = 0; }
        // xoá hết (vào ván, tạm dừng): cả nút cảm ứng đang chờ
        public static void ClearPend() { ClearEdges(); acts = 0; lookDelta = Vector2.zero; }
        // màn cảm ứng không khoá con trỏ: "đang điều khiển" chỉ là một cờ
        static bool softLock;
        public static bool Locked => Platform.Touch ? softLock : Cursor.lockState == CursorLockMode.Locked;
        public static void Lock(bool on)
        {
            if (Platform.Touch) { softLock = on; return; }
            Cursor.lockState = on ? CursorLockMode.Locked : CursorLockMode.None; Cursor.visible = !on;
        }
        static bool rmbHeld, lmbCarry;
        // bản 33: giữ / bấm nhanh khi đang cầm xác (chuột phải và nút Tóm cảm ứng)
        static float carryDownT = -1; const float CARRY_TAP = 0.22f;
        public static void CarryDown() { carryDownT = Time.unscaledTime; }
        public static void CarryUp(bool carrying) { if (carryDownT >= 0 && carrying && Time.unscaledTime - carryDownT < CARRY_TAP) toss = true; carryDownT = -1; }
        public static bool CarryHolding => carryDownT >= 0 && Time.unscaledTime - carryDownT >= CARRY_TAP;

        // ---------------- chỗ cắm cho điều khiển cảm ứng (giao diện nút / cần gạt làm sau chỉ cần ghi vào đây)
        // Cũng như phím, đây chỉ là "ý muốn" của người chơi; luật chơi / máy chủ vẫn tự quyết định tốc độ và kết quả.
        public enum Act { Attack, Primary, Jump, Lunge, Roar, Drop, Emote, Slash, ToggleView, Item, Ping, Skill }
        static int acts;
        public static Vector2 stick;      // cần gạt di chuyển, mỗi trục -1..1 (y = tiến)
        public static Vector2 lookDelta;  // điểm ảnh đã kéo để xoay máy quay từ lần đọc trước (cộng dồn)
        public static bool useHeld, voiceHeld; // giữ nhặt-sửa, giữ để nói
        public const float StickRun = 0.9f; // bản 35: không còn nút Chạy: kéo cần gạt nhẹ là đi chậm, kéo hết cỡ (từ 90%) là chạy nhanh
        public static void Press(Act a) { acts |= 1 << (int)a; }
        static bool Took(Act a) { int b = 1 << (int)a; if ((acts & b) == 0) return false; acts &= ~b; return true; }

        // gọi mỗi khung hình lúc đang chơi
        public static void Poll(Game G, CamRig cam, float dt, System.Action onToggleView, System.Action onToggleMusic)
        {
            var p = G.player; if (p == null) return;
            if (Platform.Touch) PollTouch(G, cam, onToggleView);
            else
            {
                bool overUi = UnityEngine.EventSystems.EventSystem.current != null && UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject();
                if (!Locked && Input.GetMouseButtonDown(0) && !overUi) { Lock(true); return; }
                // chuột trái: chém hoặc đấm (quái đang cầm khỉ thì giết); chuột phải: khỉ bắn ná, quái tóm khỉ / đổi tay cầm
                // bản 37: quái đang cầm xác / cánh tay: giữ chuột trái = giơ món đang cầm theo hướng nhìn, bấm nhanh chuột trái = chém như thường
                //   (chuột phải vẫn như cũ: giữ = giơ, bấm nhanh = ném)
                bool carryNow = p.monster && p.limb != 0 && p.alive;
                if (Locked && Input.GetMouseButtonDown(0)) { if (carryNow) { CarryDown(); lmbCarry = true; } else Attack(G, cam); }
                if (Input.GetMouseButtonUp(0) && lmbCarry) { lmbCarry = false; bool quick = carryDownT >= 0 && Time.unscaledTime - carryDownT < CARRY_TAP; carryDownT = -1; if (quick && Locked) Attack(G, cam); }
                if (Input.GetMouseButtonDown(1)) { if (Locked && carryNow) { CarryDown(); lmbCarry = false; } else if (Locked) Primary(G, cam); else rmbHeld = true; }
                if (Input.GetMouseButtonUp(1)) { rmbHeld = false; if (carryDownT >= 0) CarryUp(carryNow); }
                if (Locked || rmbHeld)
                {
                    float k = 0.0024f * Prefs.sens * 10f; // Input.GetAxis của chuột tính theo "điểm/khung" nhỏ hơn movementX của trình duyệt
                    Look(cam, Input.GetAxisRaw("Mouse X") * k, Input.GetAxisRaw("Mouse Y") * k);
                }
                float wh = Input.mouseScrollDelta.y; if (wh != 0 && !Prefs.fp) cam.dist = Mathf.Clamp(cam.dist - Mathf.Sign(wh) * 0.5f, 2.2f, 10);
            }
            // mũi tên trái phải xoay máy quay
            float t = (Input.GetKey(KeyCode.LeftArrow) ? 1 : 0) - (Input.GetKey(KeyCode.RightArrow) ? 1 : 0); if (t != 0) cam.yaw += t * 2.4f * dt;
            if (Input.GetKeyDown(KeyCode.Space) && p.grabbedBy == null) jump = true;
            if (Input.GetKeyDown(KeyCode.Space) && p.grabbedBy != null) mash++;
            if (Input.GetKeyDown(KeyCode.X)) SlashKey(G);
            if (Input.GetKeyDown(KeyCode.C)) lunge = true;
            if (Input.GetKeyDown(KeyCode.R)) roar = true;
            if (Input.GetKeyDown(KeyCode.G)) drop = true;
            if (Input.GetKeyDown(KeyCode.Q)) { if (p.holding != null || p.limb != 0) drop = true; else Ui.Me?.ToggleEmoWheel(); } // bản 33: Q mở vòng chọn hành động (đang cầm khỉ / xác thì Q vẫn là thả)
            if (Input.GetKeyDown(KeyCode.Escape) && Ui.Me != null && Ui.Me.EmoWheelOpen) Ui.Me.CloseEmoWheel(false);
            // bản 15: biểu cảm 1-5 (phải có trong tủ đồ), K = kỹ năng quái
            for (int k = 0; k < 5; k++) if (Input.GetKeyDown(KeyCode.Alpha1 + k)) { if (EmoteOwned(k)) { emote = true; emoteId = k; } else Ui.Me?.Toast(I18n.En ? "Buy this emote in the Shop first." : "Mua biểu cảm này trong Cửa hàng trước."); }
            if (Input.GetKeyDown(KeyCode.K)) skill = true;
            if (Input.GetKeyDown(KeyCode.F)) Primary(G, cam);
            if (Input.GetKeyDown(KeyCode.Z)) item = true;
            if (Input.GetKeyDown(KeyCode.H) || Input.GetMouseButtonDown(2)) ping = true;
            if (Input.GetKeyDown(KeyCode.V)) onToggleView?.Invoke();
            if (Input.GetKeyDown(KeyCode.M)) onToggleMusic?.Invoke();
        }
        static int emoCycle; public static int NextEmote() { for (int n = 0; n < Catalog.Emote.Length; n++) { emoCycle = (emoCycle + 1) % Catalog.Emote.Length; if (EmoteOwned(emoCycle)) return emoCycle; } return 0; }
        public static bool EmoteOwned(int k) => k == 0 || (k < Catalog.Emote.Length && Shop.Owns(Prefs.owned, "emo", Catalog.Emote[k]));
        static void Look(CamRig cam, float dx, float dy)
        {
            cam.yaw -= dx;
            cam.pitch = Mathf.Clamp(cam.pitch + dy * (Prefs.inv ? -1 : 1), Prefs.fp ? -1.45f : -1.25f, Prefs.fp ? 1.4f : 0.75f);
        }
        // cảm ứng: kéo để nhìn, các nút gọi Press(...)
        static void PollTouch(Game G, CamRig cam, System.Action onToggleView)
        {
            if (lookDelta != Vector2.zero)
            {
                float dpi = Screen.dpi > 0 ? Screen.dpi : 160;
                float k = 0.006f * Prefs.tsens * (160f / dpi); // cùng một quãng kéo bằng ngón tay xoay như nhau trên mọi màn
                Look(cam, lookDelta.x * k, lookDelta.y * k); lookDelta = Vector2.zero;
            }
            if (Took(Act.Attack)) Attack(G, cam);
            if (Took(Act.Primary)) Primary(G, cam);
            if (Took(Act.Jump)) { if (G.player.grabbedBy == null) jump = true; else mash++; }
            if (Took(Act.Slash)) SlashKey(G);
            if (Took(Act.Lunge)) lunge = true;
            if (Took(Act.Roar)) roar = true;
            if (Took(Act.Drop)) drop = true;
            if (Took(Act.Emote)) emote = true;
            if (Took(Act.ToggleView)) onToggleView?.Invoke();
            if (Took(Act.Item)) item = true;
            if (Took(Act.Ping)) ping = true;
            if (Took(Act.Skill)) skill = true;
        }
        static void Attack(Game G, CamRig cam)
        {
            var p = G.player;
            if (!p.alive || p.escaped) { cam.CycleSpec(G, 1); return; }
            if (p.monster && p.holding != null) { slash = true; return; }
            SlashKey(G);
        }
        static void SlashKey(Game G) { var p = G.player; if (p != null && p.alive && !p.escaped && p.grabbedBy == null) slash = true; } // bản 35: cầm xác / tay vẫn chém được
        static void Primary(Game G, CamRig cam)
        {
            var p = G.player;
            if (!p.alive || p.escaped) { cam.CycleSpec(G, -1); return; } // bản 15: chuột phải xem người trước
            if (p.grabbedBy != null) return;
            if (!p.monster) fire = true; else grab = true;
        }

        // điền ý muốn vào p.inp (gọi trước mỗi bước mô phỏng)
        public static void Feed(Game G, CamRig cam, bool playing)
        {
            var p = G.player; if (p == null) return; var I = p.inp;
            if (!playing) { I.x = I.z = 0; I.kf = I.ks = 0; I.sprint = I.use = false; ClearEdges(); return; }
            if ((grab || slash) && Platform.Touch && Prefs.aim) AimAssist(G, p, cam);
            float y = cam.yaw;
            float fw = (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow) ? 1 : 0) - (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow) ? 1 : 0);
            float st = (Input.GetKey(KeyCode.D) ? 1 : 0) - (Input.GetKey(KeyCode.A) ? 1 : 0);
            // cần gạt cảm ứng cộng vào phím, rồi giới hạn trong -1..1 như bàn phím (không thể "đi nhanh hơn" bằng cách cộng hai nguồn)
            fw = Mathf.Clamp(fw + stick.y, -1, 1); st = Mathf.Clamp(st + stick.x, -1, 1);
            float fx = Mathf.Sin(y), fz = Mathf.Cos(y), rx = -Mathf.Cos(y), rz = Mathf.Sin(y);
            I.x = fx * fw + rx * st; I.z = fz * fw + rz * st;
            I.lookYaw = y; I.lookP = cam.pitch; I.kf = fw; I.ks = st;
            I.sprint = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift) || stick.magnitude >= StickRun; I.use = Input.GetKey(KeyCode.E) || useHeld;
            I.face = (p.monster || p.gun != null || Prefs.fp) ? y : (float?)null; I.fp = Prefs.fp;
            if (!(p.monster && p.limb != 0)) carryDownT = -1;
            I.hold = CarryHolding;
            if (jump) I.jump = true; if (lunge) I.lunge = true; if (roar) I.roar = true; if (drop) I.drop = true; if (emote) { I.emote = true; I.emoteId = emoteId; } if (skill) I.skill = true;
            if (grab) I.grab = true; if (slash) I.slash = true; if (toss) I.toss = true; if (item) I.item = true; if (ping) I.ping = true;
            if (mash > 0) I.mash = mash;
            if (fire) { I.fire = true; I.aim = AimDir(G, p, cam); }
            ClearEdges();
        }
        // hỗ trợ nhắm (chỉ điện thoại, tắt được trong Cài đặt): lúc bấm tóm / chém, xoay nhẹ về mục tiêu gần nhất
        // trong 4,5 m và lệch không quá 50° so với hướng đang nhìn, chỉ khi nhìn thấy (không hút qua tường)
        static void AimAssist(Game G, Char p, CamRig cam)
        {
            if (!p.alive || p.escaped || p.grabbedBy != null || p.holding != null) return;
            Char best = null; float bestS = 1e9f;
            foreach (var c in G.chars)
            {
                if (c == p || !c.alive || c.escaped) continue;
                if (p.monster ? c.monster : !c.monster) continue; // quái nhắm khỉ, khỉ nhắm quái (đấm cứu bạn)
                float dx = c.pos.x - p.pos.x, dz = c.pos.z - p.pos.z, d = Mathf.Sqrt(dx * dx + dz * dz);
                if (d > 4.5f || d < 0.05f) continue;
                float da = Mathf.Abs(Mathf.DeltaAngle(cam.yaw * Mathf.Rad2Deg, Mathf.Atan2(dx, dz) * Mathf.Rad2Deg));
                if (da > 50 || !G.Sees(p, c, 1.5f, 6)) continue;
                float sc = d + da * 0.04f; if (sc < bestS) { bestS = sc; best = c; }
            }
            if (best == null) return;
            float want = Mathf.Atan2(best.pos.x - p.pos.x, best.pos.z - p.pos.z);
            cam.yaw += Mathf.DeltaAngle(cam.yaw * Mathf.Rad2Deg, want * Mathf.Rad2Deg) * Mathf.Deg2Rad * 0.75f;
        }
        // hướng bắn ná: từ ngực nhân vật tới chỗ tâm màn hình chỉ vào
        public static V3 AimDir(Game G, Char p, CamRig cam)
        {
            var o = Cv.V(cam.cam.transform.position); var d = Cv.V(cam.cam.transform.forward);
            float hd = G.world.RayHit(o, d, 80);
            var b = o + d * Mathf.Max(hd, 4);
            var c = new V3(p.pos.x, p.pos.y + p.r + p.h + 0.15f, p.pos.z);
            return (b - c).Normalized;
        }
    }
}
