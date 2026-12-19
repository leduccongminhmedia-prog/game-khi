// Bản 24: bỏ hẳn dứt tay. Khỉ bị giết để lại xác (và cánh tay văng ra nếu không bật chế độ ít máu).
// Quái nhặt xác hoặc cánh tay bằng Tóm, mang đi, Thả để đặt xuống, Tấn công để ném. Máy chủ giữ vị trí và
// vật lý đơn giản (rơi, nảy, trượt, dừng), máy khách chỉ vẽ theo.
using System;
using System.Collections.Generic;
using static TDM.Core.MathX;

namespace TDM.Core
{
    public partial class Game
    {
        public const int BODY_MAX = 14;
        public const float BODY_R = 0.24f, ARM_R = 0.07f, BODY_REACH = 2.3f;
        public static float BodyR(Body b) => b.kind == 0 ? BODY_R : ARM_R;
        public Body BodyById(int id) { foreach (var b in bodies) if (b.id == id) return b; return null; }
        public Body Carried(Char c) => c.limb > 0 ? BodyById(c.limb - 1) : null;

        Body AddBody(int kind, Char cub, int side, V3 p, V3 v, float yaw)
        {
            // giữ tối đa BODY_MAX vật trên map: bỏ cái cũ nhất không ai cầm
            while (bodies.Count >= BODY_MAX)
            {
                int k = bodies.FindIndex(x => x.by < 0); if (k < 0) k = 0;
                var old = bodies[k]; if (old.by >= 0 && old.by < chars.Count && chars[old.by].limb == old.id + 1) chars[old.by].limb = 0;
                bodies.RemoveAt(k);
            }
            var b = new Body { id = bodyNext++, kind = kind, cub = cub.id, side = side, p = p, v = v, yaw = yaw, spin = kind == 1 ? Rng.F(-9, 9) : Rng.F(-2, 2) };
            bodies.Add(b); return b;
        }
        // gọi khi khỉ chết (không phải chế độ nhiễm). how: Kill.* hoặc -1 chém, -2 ném vào tường. p: chỗ chết, dir: hướng đòn
        void LeaveBody(Char m, Char by, int how, V3 p, V3 dir)
        {
            if (mode == "nhiem") return;
            float dl = Hyp2(dir.x, dir.z); V3 fl = dl > 1e-4f ? new V3(dir.x / dl, 0, dir.z / dl) : Fwd(by);
            V3 side = new V3(fl.z, 0, -fl.x);
            V3 c = new V3(p.x, MathF.Max(p.y, m.pos.y) + BODY_R + 0.05f, p.z);
            if (how == -2) c = new V3(p.x - fl.x * (BODY_R + 0.05f), p.y, p.z - fl.z * (BODY_R + 0.05f)); // dính tường rồi tuột xuống
            int arms = opts.lowGore ? 0 : 2; // bản 28: giết kiểu nào cũng rơi cả hai tay và để lại xác (ít máu: chỉ có xác)
            V3 v = how == Kill.Slam ? fl * 1.5f + new V3(0, 1.5f, 0) : how == -2 ? fl * -1.2f : how == -1 ? fl * 3 + new V3(0, 2.5f, 0) : V3.Zero;
            var corpse = AddBody(0, m, 0, c, v, m.yaw);
            for (int i = 0; i < arms; i++)
            {
                int sd = i == 0 ? (Rng.F() < 0.5f ? 1 : 2) : (corpse.off == 1 ? 2 : 1);
                corpse.off |= sd;
                float sk = how == Kill.Tear ? 1.6f : 1; // cầm 2 tay xé: hai tay văng mạnh sang hai bên
                V3 sv = side * (sd == 1 ? -1 : 1) * Rng.F(2.5f, 4.5f) * sk + fl * Rng.F(0.5f, 2.5f) + new V3(0, Rng.F(2.5f, 4.5f), 0);
                AddBody(1, m, sd, new V3(c.x, c.y + 0.25f, c.z), sv, m.yaw);
            }
            // bóp nát trên tay: quái vẫn cầm xác sau đòn
            if (how == Kill.Crush && by != null && by.alive && by.limb == 0 && !by.bot) { corpse.by = by.id; by.limb = corpse.id + 1; corpse.v = V3.Zero; } // bot quái không cầm xác (để còn đi bắt khỉ)
            Push(new Ev("bodies") { id = m.id });
        }
        // Tóm khi không có khỉ trong tầm: nhặt xác / cánh tay gần nhất trước mặt
        bool TryPickBody(Char c)
        {
            var best = BodyInReach(c); if (best == null) return false;
            best.by = c.id; best.rest = false; best.v = V3.Zero; c.limb = best.id + 1; c.grabCd = 0.4f;
            Sfx("grab", best.p); Push(new Ev("bodyPick") { id = c.id, s = best.id });
            if (c.isPlayer) Banner(c.id, best.kind == 0 ? "ĐANG CẦM XÁC" : "ĐANG CẦM CÁNH TAY");
            return true;
        }
        // thả (throwIt = false: đặt xuống trước mặt) hoặc ném theo hướng nhìn
        void DropBody(Char c, bool throwIt)
        {
            var b = Carried(c); c.limb = 0; if (b == null) return;
            b.by = -1; b.rest = false;
            float yw = c.isPlayer && c.inp.lookYaw.HasValue ? c.inp.lookYaw.Value : c.yaw;
            V3 fw = new V3(MathF.Sin(yw), 0, MathF.Cos(yw));
            // đặt ở trước ngực nhưng không lọt vào tường
            V3 chest = new V3(c.pos.x, c.pos.y + c.r + c.h * 0.55f, c.pos.z);
            float room = world.RayHit(chest, fw, c.r + 0.8f), off = MathF.Max(0, MathF.Min(c.r + 0.35f, room - BodyR(b) - 0.05f));
            b.p = new V3(chest.x + fw.x * off, chest.y, chest.z + fw.z * off);
            if (throwIt)
            {
                float pt = c.isPlayer && c.inp.lookP.HasValue ? ClampF(c.inp.lookP.Value + 0.25f, -0.4f, 0.7f) : 0.2f;
                float v = b.kind == 0 ? 10 : 14;
                b.v = new V3(fw.x * MathF.Cos(pt) * v, MathF.Sin(pt) * v + 2, fw.z * MathF.Cos(pt) * v) + new V3(c.vel.x, 0, c.vel.z) * 0.5f;
                b.spin = Rng.F(-12, 12); c.attackCd = 0.6f;
                Sfx("lunge", c.pos); Push(new Ev("bodyThrow") { id = c.id, s = b.id });
            }
            else { b.v = fw * 1.2f + new V3(0, 0.5f, 0); Sfx("thump", b.p); Push(new Ev("bodyDrop") { id = c.id, s = b.id }); }
        }
        static float ClampF(float x, float a, float b) => x < a ? a : x > b ? b : x;
        // điều khiển cầm xác của quái (gọi trong CtlHunter). Trả true nếu đã xử lý phím (để không chém / múa nữa).
        bool CarryCtl(Char c)
        {
            if (c.limb == 0) return false;
            var I = c.inp;
            if (Carried(c) == null) { c.limb = 0; return false; }
            if (c.bot) { DropBody(c, false); return false; }
            if (I.emote || I.drop) { DropBody(c, false); I.emote = false; I.drop = false; c.grabCd = MathF.Max(c.grabCd, 0.2f); return true; }
            // Tóm khi đang cầm xác: có khỉ trong tầm thì bỏ xác xuống và tóm khỉ luôn; không có thì chỉ đặt xác xuống
            if (I.grab && c.grabCd <= 0) { I.grab = false; if (TryGrab(c, false, true)) TryGrab(c, false); else { DropBody(c, false); c.grabCd = 0.35f; } return true; }
            // bản 34: chỉ cú nhấn nhanh dứt khoát (toss) mới ném; chuột trái / nút Đánh khi đang cầm không ném, không chém
            if (I.toss && c.attackCd <= 0) { DropBody(c, true); I.toss = false; I.slash = false; return true; }
            I.slash = false; I.toss = false;
            return false;
        }
        void TickBodies(float dt)
        {
            for (int i = bodies.Count - 1; i >= 0; i--)
            {
                var b = bodies[i]; b.t += dt; float R = BodyR(b);
                if (b.by >= 0)
                {
                    var h = b.by < chars.Count ? chars[b.by] : null;
                    if (h == null || !h.alive || h.escaped || h.limb != b.id + 1) { b.by = -1; b.rest = false; if (h != null && h.limb == b.id + 1) h.limb = 0; continue; }
                    V3 fw = Fwd(h), ch = new V3(h.pos.x, h.pos.y + h.r + h.h * 0.55f, h.pos.z);
                    // bản 33: quái giữ nút (chuột phải / nút Tóm) thì giơ xác / cánh tay theo hướng nhìn: lên, xuống, trái, phải (không ném)
                    float reach = h.r + 0.3f;
                    if (h.inp.hold && h.isPlayer && h.inp.lookYaw.HasValue)
                    {
                        float ly = h.inp.lookYaw.Value, lp = ClampF(h.inp.lookP ?? 0, -0.9f, 1.2f);
                        fw = new V3(MathF.Sin(ly) * MathF.Cos(lp), MathF.Sin(lp), MathF.Cos(ly) * MathF.Cos(lp)); reach = h.r + 1.05f;
                        ch = new V3(ch.x, ch.y + 0.25f, ch.z);
                    }
                    float room = world.RayHit(ch, fw, reach + R + 0.3f), off = MathF.Max(0, MathF.Min(reach, room - R - 0.05f));
                    b.p = new V3(ch.x + fw.x * off, ch.y + fw.y * off, ch.z + fw.z * off); b.yaw = h.yaw; b.v = V3.Zero;
                    continue;
                }
                if (b.rest) continue;
                b.v.y -= Tuning.Gravity * dt; if (b.v.y < -20) b.v.y = -20;
                V3 d = b.v * dt; float L = d.Length; bool floor = false;
                for (int it = 0; it < 3 && L > 1e-5f; it++)
                {
                    V3 dir = d / L;
                    if (world.SweepSphere(b.p, dir, L, R, out var hit, out _, out _))
                    {
                        float go = MathF.Max(0, hit.dist - 0.002f); b.p += dir * go; var n = hit.n;
                        float vn = V3.Dot(b.v, n);
                        if (vn < 0)
                        {
                            float sp = b.v.Length;
                            if (n.y > 0.6f) { floor = true; b.v = b.v - n * vn * (sp > 6 ? 1.25f : 1f); b.v.x *= 0.7f; b.v.z *= 0.7f; }
                            else b.v = (b.v - n * vn * 1.35f) * 0.5f;
                            if (sp > 5 && b.t > 0.15f) Sfx(b.kind == 0 ? "thump" : "splat", b.p);
                        }
                        d = dir * (L - go); d = d - n * MathF.Min(0, V3.Dot(d, n)); L = d.Length;
                    }
                    else { b.p += d; break; }
                }
                if (!floor && b.v.y <= 0.2f && world.SweepSphere(b.p, V3.Down, 0.04f, R, out var g, out _, out _) && g.n.y > 0.6f) floor = true;
                if (floor)
                {
                    float k = MathF.Exp(-7 * dt); b.v.x *= k; b.v.z *= k; b.spin *= MathF.Exp(-6 * dt);
                    if (Hyp2(b.v.x, b.v.z) < 0.25f && MathF.Abs(b.v.y) < 0.6f && b.t > 0.3f) { b.rest = true; b.v = V3.Zero; b.spin = 0; }
                }
                b.yaw += b.spin * dt;
                var pl = world.play;
                if (!b.p.IsFinite || b.p.y < pl.min.y - 6) { bodies.RemoveAt(i); continue; }
                if (b.p.x < pl.min.x || b.p.x > pl.max.x || b.p.z < pl.min.z || b.p.z > pl.max.z) { b.p = new V3(ClampF(b.p.x, pl.min.x, pl.max.x), b.p.y, ClampF(b.p.z, pl.min.z, pl.max.z)); b.v.x = 0; b.v.z = 0; }
            }
        }
        // có khỉ trong tầm tóm không (nút Tóm ưu tiên khỉ hơn xác)
        public bool CubInReach(Char c) => c != null && c.holding == null && TryGrab(c, false, true);
        // xác / cánh tay gần trước mặt quái mà Tóm sẽ nhặt (cho nút chạm và gợi ý), null nếu không có
        public Body BodyInReach(Char c)
        {
            // bản 28: xác và cánh tay cùng một cách chọn: cái gần nhất ngay trước hướng nhìn (lệch góc cộng thêm khoảng cách),
            // nên chữ "Nhặt xác / Nhặt tay" trên nút luôn đúng với thứ sẽ nhặt
            if (c == null || c.limb != 0 || c.holding != null || bodies.Count == 0) return null;
            float yw = c.isPlayer && c.inp.lookYaw.HasValue ? c.inp.lookYaw.Value : c.yaw;
            V3 a = Center(c), fw = new V3(MathF.Sin(yw), 0, MathF.Cos(yw)); Body best = null; float bd = 1e9f;
            foreach (var b in bodies)
            {
                if (b.by >= 0) continue;
                float dx = b.p.x - a.x, dz = b.p.z - a.z, dy = b.p.y - c.pos.y, d = Hyp2(dx, dz);
                if (d > BODY_REACH + c.r || dy > 2.2f || dy < -1.2f) continue;
                float cs = d > 0.01f ? (dx * fw.x + dz * fw.z) / d : 1;
                if (d > 0.7f && cs < 0.2f) continue;
                if (!world.Los(Eye(c), b.p)) continue;
                float s = d + (1 - cs) * 1.5f;
                if (s < bd) { bd = s; best = b; }
            }
            return best;
        }
    }
}
