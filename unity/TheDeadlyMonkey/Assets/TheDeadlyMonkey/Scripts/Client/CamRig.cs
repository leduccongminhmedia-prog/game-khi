// Máy quay: góc nhìn thứ ba bám sau lưng (không xuyên tường), góc nhìn thứ nhất ở mắt,
// lượn quanh xác khi vừa bị giết, và máy quay màn chờ. Chép từ placeCamera() của bản web.
// Mọi phép tính làm trong toạ độ của luật chơi (three), chỉ đổi sang Unity ở bước cuối.
using UnityEngine;
using TDM.Core;
using Char = TDM.Core.Char;

namespace TDM.Client
{
    public class CamRig
    {
        public Camera cam;
        public float yaw, pitch = -0.25f, dist = 4.7f, shake, fov = 70, cd = 5.2f, deathT, demoT, kick; // kick: góc nhìn mở rộng thoáng chốc khi lướt
        public V3 tp; public bool init; public int spec;
        public bool fpNow; // vừa đặt máy quay ở mắt người chơi
        public CamRig(Camera c) { cam = c; }

        static float RayHit(World w, V3 o, V3 d, float max) => w.RayHit(o, d, max);

        // bắn 5 tia (giữa + 4 góc như một quả cầu nhỏ) và lấy chỗ chạm gần nhất
        static readonly int[][] CORN = { new[] { 1, 0 }, new[] { -1, 0 }, new[] { 0, 1 }, new[] { 0, -1 } };
        static float CamCast(World w, V3 o, V3 dir, float max, float rad)
        {
            var r = new V3(dir.z, 0, -dir.x); if (r.LengthSq < 1e-6f) r = new V3(1, 0, 0); r = r.Normalized;
            var u = V3.Cross(dir, r).Normalized;
            float d = RayHit(w, o, dir, max);
            foreach (var c in CORN)
            {
                var co = o + r * (c[0] * rad) + u * (c[1] * rad);
                if (RayHit(w, o, (co - o).Normalized, rad + 0.01f) <= rad) continue;
                d = Mathf.Min(d, RayHit(w, co, dir, max));
            }
            return d;
        }
        static readonly V3[] PUSH = { new V3(1, 0, 0), new V3(-1, 0, 0), new V3(0, 0, 1), new V3(0, 0, -1), new V3(0, 1, 0), new V3(0, -1, 0) };
        // đẩy điểm p ra khỏi mặt tường gần đó
        static V3 PushOut(World w, V3 p, float r)
        {
            foreach (var n in PUSH) { float h = RayHit(w, p, n, r); if (h < r) p = p + n * (h - r); }
            return p;
        }
        // giữ đoạn từ thân nhân vật tới p không xuyên tường
        static V3 ClampFrom(World w, V3 from, V3 p, float pad)
        {
            var d = p - from; float L = d.Length; if (L < 1e-4f) return p; d = d / L;
            float h = RayHit(w, from, d, L + pad);
            return h < L + pad ? from + d * Mathf.Max(0, h - pad) : p;
        }
        static float Rnd() => Random.value - 0.5f;

        void SetNear(float n) { if (!Mathf.Approximately(cam.nearClipPlane, n)) cam.nearClipPlane = n; }
        void LookAt(V3 pos, V3 at)
        {
            cam.transform.position = Cv.P(pos);
            var d = Cv.P(at) - cam.transform.position;
            if (d.sqrMagnitude > 1e-8f) cam.transform.rotation = Quaternion.LookRotation(d, Vector3.up);
        }
        void Fov(float want, float dt)
        {
            if (Mathf.Abs(fov - want) > 0.05f) fov += (want - fov) * (1 - Mathf.Exp(-dt * 6));
            kick = Mathf.MoveTowards(kick, 0, Time.deltaTime * 2.2f); cam.fieldOfView = VFov(fov + 6 * Mathf.Sin(Mathf.Clamp01(kick) * Mathf.PI)); // bản 21: góc nhìn nở ra rồi thu lại êm (trước bật +9° ngay khung đầu nên lao trông giật)
        }
        // three dùng góc dọc giống Unity: giữ nguyên số
        static float VFov(float f) => f;

        public Char ViewChar(Game G, bool demo)
        {
            var p = G.player;
            if (!demo && p != null && p.alive && !p.escaped) return p;
            Char c = spec >= 0 && spec < G.chars.Count ? G.chars[spec] : null;
            if (c == null || !c.alive || c.escaped)
            {
                c = null; foreach (var x in G.chars) if (x.alive && !x.escaped) { c = x; break; }
                c = c ?? p ?? G.chars[0]; spec = c.id;
            }
            return c;
        }
        public void CycleSpec(Game G, int d)
        {
            var live = G.chars.FindAll(x => x.alive && !x.escaped); if (live.Count == 0) return;
            int i = live.FindIndex(x => x.id == spec); spec = live[((i + d) % live.Count + live.Count) % live.Count].id;
        }

        // ctx: deathCenter = tâm xác vừa xé (Unity), views = phần nhìn nhân vật
        // bản 43d: cận mặt quái trước khi chết (Vượt nước): máy quay dí sát mặt quái, rung mạnh
        public float faceT; public int faceBy = -1;
        public void Face(int by, float d) { faceBy = by; faceT = d; }
        public void Place(Game G, float dt, float time, bool demo, bool fpWanted, World w, System.Func<float, float, float> ceilAt, System.Func<int, CharView> view, Vector3? deathCenter)
        {
            fpNow = false;
            if (faceT > 0 && faceBy >= 0 && faceBy < G.chars.Count)
            {
                faceT -= dt; var m = G.chars[faceBy];
                var f = new V3(Mathf.Sin(m.yaw), 0, Mathf.Cos(m.yaw)); float k = Mathf.Clamp01(1 - faceT / 0.95f);
                var face = new V3(m.pos.x, m.pos.y + m.r * 2 + m.h * 0.9f + 0.1f, m.pos.z) + f * 0.25f;
                var at = face + f * (3.0f - 0.9f * k); // máy quay lao sát vào mặt (bản 44c: lùi ra 2,1 m để không cắt mất mặt quái to)
                float s = 0.06f + 0.1f * k; at = new V3(at.x + Rnd() * s, at.y + Rnd() * s, at.z + Rnd() * s);
                SetNear(0.05f); LookAt(at, face); Fov(56, dt * 3); init = false;
                if (faceT <= 0) faceBy = -1;
                return;
            }
            if (demo)
            {
                demoT -= dt;
                Char dc = spec >= 0 && spec < G.chars.Count ? G.chars[spec] : null;
                if (demoT <= 0 || dc == null || !dc.alive || dc.escaped || dc.monster)
                {
                    var live = G.chars.FindAll(x => x.alive && !x.escaped && !x.monster);
                    dc = live.Count > 0 ? live[Random.Range(0, live.Count)] : G.chars[0]; spec = dc.id; demoT = 12; init = false;
                }
                float sp = MathX.Hyp2(dc.vel.x, dc.vel.z);
                if (sp > 1) yaw += MathX.AngD(yaw, Mathf.Atan2(dc.vel.x, dc.vel.z)) * (1 - Mathf.Exp(-dt * 1.6f));
                pitch = -0.3f; dist = 4.7f;
            }
            // vừa bị xé xác: lượn quanh xác vài giây
            if (deathT > 0 && !demo)
            {
                deathT -= dt;
                V3 ctr = deathCenter.HasValue ? Cv.V(deathCenter.Value) : G.player.pos;
                float a = time * 0.45f;
                var c0 = new V3(ctr.x, ctr.y + 0.5f, ctr.z); var dir = new V3(Mathf.Cos(a), 0.55f, Mathf.Sin(a)).Normalized;
                float dd = Mathf.Min(3.4f, RayHit(w, c0, dir, 3.7f) - 0.3f);
                var cp = PushOut(w, c0 + dir * Mathf.Max(0.3f, dd), 0.2f);
                if (shake > 0) { shake = Mathf.Max(0, shake - dt); float s = shake * 0.4f; cp.x += Rnd() * s; cp.y += Rnd() * s; }
                LookAt(cp, new V3(ctr.x, ctr.y + 0.25f, ctr.z)); SetNear(0.08f);
                if (deathT <= 0) init = false;
                return;
            }
            var c = ViewChar(G, demo); var v = view(c.id);
            bool mon = c.monster && !c.infected;
            float h = mon ? 3.0f : c.infected ? 1.85f : 1.6f;
            V3 P = v != null && v.rig != null ? v.rig.wrap.pos : c.pos;
            // bản 11: đang trốn trong tủ: nhìn ra qua khe cửa, chỉ quay được về phía trước tủ
            if (c == G.player && !demo && c.alive && c.hideIn >= 0 && c.hideIn < G.lockers.Count)
            {
                var L = G.lockers[c.hideIn];
                float dy = MathX.AngD(L.yaw, yaw); if (Mathf.Abs(dy) > 1.0f) yaw = L.yaw + Mathf.Sign(dy) * 1.0f;
                pitch = Mathf.Clamp(pitch, -0.5f, 0.4f);
                var e = new V3(L.p.x + Mathf.Sin(L.yaw) * 0.35f, L.p.y + (mon ? 2.0f : 1.6f), L.p.z + Mathf.Cos(L.yaw) * 0.35f);
                var D = new V3(Mathf.Sin(yaw) * Mathf.Cos(pitch), Mathf.Sin(pitch), Mathf.Cos(yaw) * Mathf.Cos(pitch));
                if (shake > 0) { shake = Mathf.Max(0, shake - dt); float s = shake * 0.2f; e.x += Rnd() * s; e.y += Rnd() * s; }
                LookAt(e, e + D); SetNear(0.02f); init = false; fpNow = true; Fov(66, dt);
                return;
            }
            // góc nhìn thứ nhất
            if (c == G.player && fpWanted && !demo && c.alive && !c.escaped)
            {
                float ht = v != null && v.rig != null ? v.rig.H : (mon ? 2.9f : 1.75f);
                var hb = v != null && v.rig != null ? v.rig.Bone("Head") : null;
                V3 e = hb != null ? hb.WorldPos() : new V3(P.x, P.y + ht * 0.8f, P.z);
                var D = new V3(Mathf.Sin(yaw) * Mathf.Cos(pitch), Mathf.Sin(pitch), Mathf.Cos(yaw) * Mathf.Cos(pitch));
                e.y += ht * 0.11f; e.x += Mathf.Sin(yaw) * ht * 0.05f; e.z += Mathf.Cos(yaw) * ht * 0.05f;
                if (ceilAt != null) e.y = Mathf.Min(e.y, ceilAt(e.x, e.z) - 0.12f); // bản 36: trần theo chỗ đứng (đại sảnh cao hơn)
                e = ClampFrom(w, new V3(P.x, P.y + ht * 0.45f, P.z), e, 0.14f); e = PushOut(w, e, 0.12f);
                if (shake > 0) { shake = Mathf.Max(0, shake - dt); float s = shake * 0.3f; e.x += Rnd() * s; e.y += Rnd() * s; e.z += Rnd() * s; }
                LookAt(e, e + D); SetNear(0.03f); init = false; fpNow = true;
                bool fastF = MathX.Hyp2(c.vel.x, c.vel.z) > (mon ? 5.4f : 5.6f) * Tuning.SpeedK && c.ground;
                Fov(88 + (fastF ? 8 : 0), dt); // bản 34: góc nhìn thứ nhất rộng hơn (78 → 88)
                return;
            }
            SetNear(0.08f);
            float by = c.grabbedBy != null ? c.grabbedBy.pos.y + 0.6f : P.y;
            var tgt = new V3(P.x, by + h, P.z);
            // điểm nhìn đuổi theo: ngang nhanh, dọc chậm hơn để bớt giật khi nhảy
            if (!init || (tp - tgt).LengthSq > 64) { tp = tgt; init = true; cd = dist; }
            float kx = 1 - Mathf.Exp(-dt * 14), ky = 1 - Mathf.Exp(-dt * 7);
            tp.x += (tgt.x - tp.x) * kx; tp.z += (tgt.z - tp.z) * kx; tp.y += (tgt.y - tp.y) * ky;
            var T = tp;
            var Dc = new V3(Mathf.Sin(yaw) * Mathf.Cos(pitch), Mathf.Sin(pitch), Mathf.Cos(yaw) * Mathf.Cos(pitch));
            bool aiming = c == G.player && (c.gun != null || mon);
            if (aiming) T = T + new V3(-Mathf.Cos(yaw), 0, Mathf.Sin(yaw)) * (mon ? 0.7f : 0.55f);
            bool caged = c.jail; // bản 49: ngồi trong lồng thì máy quay đứng ngoài song sắt, không bị ép sát người
            if (!caged) { T = ClampFrom(w, new V3(P.x, by + h * 0.6f, P.z), T, 0.3f); T = PushOut(w, T, 0.25f); }
            float want = dist * (mon ? 1.12f : 1) * (aiming && !mon ? 0.85f : 1) * (Platform.Touch ? 1.18f : 1); // bản 38: điện thoại máy quay lùi xa hơn một chút // bản 16: máy quay gần hơn, nhân vật to hơn trên màn hình
            var back = -Dc;
            float hit = caged ? want + 0.5f : CamCast(w, T, back, want + 0.5f, 0.34f); // bản 20: dò rộng hơn, dừng cách tường xa hơn (đi sát góc tường không chui ra sau tường)
            float lim = Mathf.Max(0.12f, Mathf.Min(want, hit - 0.45f));
            if (lim < cd) cd = lim; else cd += (lim - cd) * (1 - Mathf.Exp(-dt * 5));
            var cpos = caged ? T + back * cd : PushOut(w, T + back * cd, 0.34f); if (caged) cpos.y = Mathf.Max(cpos.y, G.cageP.y + 0.35f);
            if (cd < 1.2f) SetNear(0.04f);
            if (ceilAt != null) cpos.y = Mathf.Min(cpos.y, ceilAt(cpos.x, cpos.z) - 0.35f);
            if (shake > 0) { shake = Mathf.Max(0, shake - dt); float s = shake * 0.4f; cpos.x += Rnd() * s; cpos.y += Rnd() * s; cpos.z += Rnd() * s; }
            LookAt(cpos, T + Dc * 6);
            bool fast = MathX.Hyp2(c.vel.x, c.vel.z) > (mon ? 5.4f : 5.6f) * Tuning.SpeedK && c.ground;
            Fov(64 + (fast ? 6 : 0), dt);
            // máy quay quá sát thì ẩn chính mình
            if (v != null && cd <= 0.9f) v.SetVisible(false);
        }
    }
}
