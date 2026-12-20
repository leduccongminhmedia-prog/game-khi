// Bản 38: đồ đạc dời được của map (ghế, thùng rác, thùng gỗ, hộp, bình chữa cháy, đèn cây...).
// - Khỉ con bấm Dùng cạnh đồ là nhặt lên (giơ trên đầu), bấm Dùng lần nữa là đặt xuống, bấm Đánh là ném.
// - Ném trúng quái: quái choáng một chút. Trúng khỉ con: khựng lại.
// - Ai chạy va vào (quái va mạnh hơn) thì đồ bị đẩy trượt đi, đồ cao (ghế, bình, đèn) đổ nghiêng xuống sàn.
// - Quái chém trúng thì đồ văng ra.
// Đồ dời được không chặn đường đi (nhân vật đẩy được), nên không đụng tới lưới dẫn đường. Chạy giống hệt trên máy chủ và máy chơi offline.
using System;
using System.Collections.Generic;
using static TDM.Core.MathX;

namespace TDM.Core
{
    public class Mover
    {
        public int id, kind, by = -1, thrower = -1, st; // st: 0 nằm yên, 1 đang được nhặt, 2 đang bay / trượt
        public V3 p, v, home; public float yaw, spin, t, hx, hz, h, tipYaw; public bool fallen;
        public bool AtHome => st == 0 && !fallen && MathF.Abs(p.x - home.x) < 0.02f && MathF.Abs(p.z - home.z) < 0.02f && MathF.Abs(p.y - home.y) < 0.02f && MathF.Abs(yaw) < 0.01f;
        public bool Tall => h > MathF.Max(hx, hz) * 1.6f; // cao hơn bề ngang: va vào là đổ
        public float Rad => MathF.Max(0.18f, MathF.Min(hx, hz));
    }

    public partial class Game
    {
        public List<Mover> movers = new List<Mover>();

        // gọi lúc vào ván: mọi đồ về chỗ cũ
        void Init38()
        {
            movers.Clear();
            var defs = world.src != null ? world.src.movers : null; if (defs == null) return;
            for (int i = 0; i < defs.Count; i++)
            {
                var d = defs[i];
                movers.Add(new Mover { id = i, kind = d.kind, p = new V3((d.lo.x + d.hi.x) / 2, d.lo.y, (d.lo.z + d.hi.z) / 2), home = new V3((d.lo.x + d.hi.x) / 2, d.lo.y, (d.lo.z + d.hi.z) / 2), hx = (d.hi.x - d.lo.x) / 2, hz = (d.hi.z - d.lo.z) / 2, h = d.hi.y - d.lo.y });
            }
            foreach (var c in chars) c.mover = -1;
        }
        Mover MoverOf(Char c) { if (c.mover < 0 || c.mover >= movers.Count) { c.mover = -1; return null; } var m = movers[c.mover]; if (m.st != 1 || m.by != c.id) { c.mover = -1; return null; } return m; }
        public Mover NearMover(Char c, float reach)
        {
            Mover best = null; float bd = reach;
            foreach (var m in movers)
            {
                if (m.st == 1) continue;
                float d = Hyp2(m.p.x - c.pos.x, m.p.z - c.pos.z) - MathF.Max(m.hx, m.hz) * 0.5f;
                if (d < bd && m.p.y < c.pos.y + 1.4f && m.p.y + m.h > c.pos.y - 0.4f) { bd = d; best = m; }
            }
            return best;
        }
        // nút Dùng của khỉ con: đang cầm thì đặt xuống, không thì nhặt đồ gần nhất. true = đã dùng nút
        bool Use38(Char c)
        {
            var held = MoverOf(c);
            if (held != null) { PlaceMover(c, held); return true; }
            if (c.crate >= 0 || c.gun != null || !c.ground) return false;
            var m = NearMover(c, 1.25f); if (m == null) return false;
            int di = NearDoor(c, Tuning.DoorReach); if (di >= 0 && V3.Dist(world.doors[di].p.WithY(c.pos.y), c.pos) < Hyp2(c.pos.x - m.p.x, c.pos.z - m.p.z) - 0.2f) return false;
            m.st = 1; m.by = c.id; m.thrower = -1; m.fallen = false; m.v = V3.Zero; m.spin = 0; c.mover = m.id; c.emoteT = 0;
            Sfx("pick", c.pos); Push(new Ev("mover") { id = c.id, s = 1, idx = new[] { m.id } });
            if (c.isPlayer) Banner(c.id, "ĐANG CẦM ĐỒ: DÙNG ĐỂ ĐẶT, ĐÁNH ĐỂ NÉM");
            return true;
        }
        void PlaceMover(Char c, Mover m)
        {
            c.mover = -1; var f = Fwd(c); float dist = c.r + MathF.Max(m.hx, m.hz) + 0.25f;
            float hh = world.RayHit(new V3(c.pos.x, c.pos.y + 0.5f, c.pos.z), f, dist + 0.4f); if (hh < dist + 0.4f) dist = MathF.Max(0, hh - MathF.Max(m.hx, m.hz) - 0.1f);
            m.p = new V3(c.pos.x + f.x * dist, c.pos.y + 0.15f, c.pos.z + f.z * dist); m.v = V3.Zero; m.st = 2; m.by = -1; m.thrower = -1; m.t = 0; m.fallen = false; m.spin = 0;
            Push(new Ev("mover") { id = c.id, s = 2, idx = new[] { m.id } });
        }
        void ThrowMover(Char c, Mover m)
        {
            c.mover = -1; var f = Fwd(c);
            float k = m.kind == 2 ? 0.75f : 1; // thùng gỗ nặng: bay gần hơn
            m.p = new V3(c.pos.x + f.x * (c.r + 0.5f), c.pos.y + 1.35f, c.pos.z + f.z * (c.r + 0.5f));
            m.v = new V3(f.x * 11f * k + c.vel.x * 0.5f, 3.8f * k, f.z * 11f * k + c.vel.z * 0.5f); m.st = 2; m.by = -1; m.thrower = c.id; m.t = 0; m.spin = Rng.F(-7, 7);
            m.tipYaw = c.yaw; m.fallen = m.Tall && Rng.F() < 0.75f;
            c.attackCd = 0.5f; Sfx("throw", c.pos); Push(new Ev("mover") { id = c.id, s = 3, idx = new[] { m.id } }); MakeNoise(c, 12);
        }
        void DropMover(Char c)
        {
            var m = MoverOf(c); c.mover = -1; if (m == null) return;
            m.p = new V3(c.pos.x, c.pos.y + 1.2f, c.pos.z); m.v = new V3(Rng.F(-1, 1), 1, Rng.F(-1, 1)); m.st = 2; m.by = -1; m.thrower = -1; m.t = 0; m.fallen = m.Tall;
            m.tipYaw = Rng.F(TAU);
        }
        // đẩy / làm đổ đồ đang nằm yên
        void Knock(Mover m, V3 push, bool topple)
        {
            if (m.st == 1) return;
            m.v = new V3(push.x, MathF.Max(m.v.y, 0.6f), push.z); m.st = 2; m.t = 0; m.thrower = -1;
            if (topple && m.Tall && !m.fallen) { m.fallen = true; m.tipYaw = MathF.Atan2(push.x, push.z); Sfx("thud", m.p); }
            m.spin = Rng.F(-2.5f, 2.5f);
        }

        void Step38(float dt)
        {
            foreach (var c in chars)
            {
                if (c.mover < 0) continue;
                var m = MoverOf(c); if (m == null) continue;
                if (!c.alive || c.escaped || c.grabbedBy != null || c.thrown || c.hideIn >= 0 || c.crate >= 0 || c.monster) { DropMover(c); continue; }
                c.climbing = false; c.climbCd = MathF.Max(c.climbCd, 0.2f); c.inp.lunge = false;
                if (c.inp.slash && c.attackCd <= 0) ThrowMover(c, m);
                c.inp.slash = false;
            }
            if (movers.Count == 0) return;
            // va vào đồ đang nằm yên: đồ bị đẩy đi, đồ cao thì đổ
            foreach (var c in chars)
            {
                if (!c.alive || c.escaped || c.hideIn >= 0 || c.grabbedBy != null) continue;
                float sp = Hyp2(c.vel.x, c.vel.z); if (sp < 0.6f) continue; // bản 39: đi bộ chạm vào cũng đổ (trước phải chạy nhanh)
                foreach (var m in movers)
                {
                    if (m.st == 1 || (m.st == 2 && m.t < 0.15f)) continue;
                    if (MathF.Abs(m.p.y - c.pos.y) > 1.0f) continue;
                    float dx = m.p.x - c.pos.x, dz = m.p.z - c.pos.z, d = Hyp2(dx, dz), lim = c.r + MathF.Max(m.Rad, (m.hx + m.hz) * 0.5f) + 0.08f;
                    if (d > lim || d < 1e-4f) continue;
                    if (dx * c.vel.x + dz * c.vel.z <= 0) continue; // chỉ khi đang đi về phía đồ
                    if (!world.Los(c.pos + new V3(0, 0.5f, 0), m.p + new V3(0, MathF.Min(0.4f, m.h * 0.5f), 0))) continue; // bản 39b: không đẩy đồ xuyên qua tường / gầm bàn
                    float k = c.monster ? 1.35f : (m.kind == 2 ? 0.5f : 0.95f);
                    var push = new V3(c.vel.x * k + dx / d * 1.2f, 0, c.vel.z * k + dz / d * 1.2f);
                    Knock(m, push, m.kind != 2 || c.monster || sp > 2.4f);
                    if (m.kind != 2 && !m.fallen && m.h > 0.35f) { m.fallen = true; m.tipYaw = MathF.Atan2(push.x, push.z); Sfx("thud", m.p); } // ghế, thùng, hộp, đèn: va vào là đổ
                    if (m.kind == 2 && !c.monster) { c.vel.x *= 0.6f; c.vel.z *= 0.6f; } else { c.vel.x *= 0.9f; c.vel.z *= 0.9f; }
                }
            }
            // quái chém / vồ trúng đồ: đồ văng ra
            foreach (var c in chars)
            {
                if (!c.monster || !c.alive || c.escaped || c.stunT > 0 || c.holding != null) continue;
                bool hit = (c.inp.slash && c.slashCd <= 0) || c.lungeT > 0; if (!hit) continue;
                var f = Fwd(c); float reach = c.lungeT > 0 ? 1.6f : 2.3f;
                foreach (var m in movers)
                {
                    if (m.st == 1) continue;
                    var d = m.p + new V3(0, m.h * 0.5f, 0) - Center(c); float along = d.x * f.x + d.z * f.z;
                    if (along > -0.2f && along < reach + 0.4f && MathF.Abs(-d.x * f.z + d.z * f.x) < 1.0f && MathF.Abs(d.y) < 1.8f)
                    { Knock(m, new V3(f.x * 7f, 0, f.z * 7f), true); m.v.y = 2.6f; m.spin = Rng.F(-8, 8); }
                }
            }
        }

        void TickMovers(float dt)
        {
            foreach (var m in movers)
            {
                if (m.st == 1)
                {
                    var h = m.by >= 0 && m.by < chars.Count ? chars[m.by] : null;
                    if (h == null || !h.alive || h.escaped || h.mover != m.id) { m.st = 2; m.v = V3.Zero; m.by = -1; m.t = 0; continue; }
                    m.p = new V3(h.pos.x + MathF.Sin(h.yaw) * 0.2f, h.pos.y + 1.5f, h.pos.z + MathF.Cos(h.yaw) * 0.2f); m.yaw = h.yaw; continue;
                }
                if (m.st == 0)
                {
                    if ((frame + m.id) % 15 == 0 && SurfaceBelow38(m) < m.p.y - 0.12f) { m.st = 2; m.v = V3.Zero; m.t = 0; }
                    continue;
                }
                // đang bay / trượt
                m.t += dt; m.v.y -= Tuning.Gravity * dt; if (m.v.y < -20) m.v.y = -20; m.yaw += m.spin * dt;
                // quả cầu va chạm hở sàn một chút để không kẹt vào sàn khi trượt
                float R = m.Rad; var c0 = m.p + new V3(0, R + 0.04f, 0); var mv = m.v * dt; float L = mv.Length;
                if (m.thrower >= 0 && L > 0)
                    foreach (var c in chars)
                    {
                        if (!c.alive || c.escaped || c.id == m.thrower || c.hideIn >= 0 || c.grabbedBy != null) continue;
                        if (V3.Dist(Center(c), c0) > c.r + R + 0.45f + L) continue;
                        if (c.monster && !c.traitor)
                        {
                            c.stunT = MathF.Max(c.stunT, m.kind == 2 ? 1.2f : 0.8f); c.vel = c.vel * 0.3f; if (c.holding != null && m.kind == 2) LetGo(c);
                            Push(new Ev("stun") { id = c.id }); Push(new Ev("hit") { id = c.id }); Sfx("hit", c.pos);
                            if (m.thrower < chars.Count) { var th = chars[m.thrower]; th.st.hits++; Feed(th.name + " ném đồ trúng quái! Quái choáng.", "good"); }
                        }
                        else if (!c.monster) { c.stunT = MathF.Max(c.stunT, 0.25f); c.vel.x += m.v.x * 0.25f; c.vel.z += m.v.z * 0.25f; }
                        m.v = new V3(-m.v.x * 0.25f, MathF.Max(1.2f, m.v.y), -m.v.z * 0.25f); m.thrower = -1; m.fallen = m.Tall; m.tipYaw = MathF.Atan2(-m.v.x, -m.v.z); Sfx("thud", c0);
                        break;
                    }
                if (L > 0 && world.SweepSphere(c0, mv / L, L, R, out var hit, out _, out _))
                {
                    var n = hit.n; c0 = c0 + mv / L * MathF.Max(0, hit.dist - 0.01f);
                    float vn = V3.Dot(m.v, n); m.v = m.v - n * vn * 1.3f; m.v = m.v * 0.55f; m.spin *= 0.5f;
                    if (n.y > 0.6f && MathF.Abs(m.v.y) < 2.5f) m.v.y = 0;
                    if (vn < -6) Sfx("thud", c0);
                }
                else c0 = c0 + mv;
                m.p = c0 - new V3(0, R + 0.04f, 0);
                float fy = SurfaceBelow38(m);
                if (m.p.y <= fy + 0.06f && m.v.y <= 0.01f)
                {
                    m.p.y = fy; m.v.y = 0; float sp = Hyp2(m.v.x, m.v.z);
                    if (sp < 0.35f || m.t > 4) { m.st = 0; m.v = V3.Zero; m.thrower = -1; m.spin = 0; }
                    else { float fr = MathF.Max(0, 1 - (m.fallen ? 7f : 4.5f) * dt); m.v.x *= fr; m.v.z *= fr; m.spin *= fr; }
                }
                if (m.p.y < world.play.min.y - 3 || !m.p.IsFinite) { m.p = m.home; m.v = V3.Zero; m.st = 0; m.fallen = false; m.yaw = 0; }
            }
        }
        float SurfaceBelow38(Mover m)
        {
            float best = -10, ox = MathF.Min(m.hx, 0.3f), oz = MathF.Min(m.hz, 0.3f);
            foreach (var (ax, az) in new[] { (0f, 0f), (ox, oz), (-ox, oz), (ox, -oz), (-ox, -oz) })
            {
                var o = new V3(m.p.x + ax, m.p.y + 0.6f, m.p.z + az);
                if (world.RayFirst(o, V3.Down, 30, out var h) && h.n.y > 0.6f) best = MathF.Max(best, o.y - h.dist);
            }
            foreach (var o in movers)
                if (o != m && o.st == 0 && !o.fallen && MathF.Abs(o.p.x - m.p.x) < o.hx + 0.1f && MathF.Abs(o.p.z - m.p.z) < o.hz + 0.1f && o.p.y + o.h <= m.p.y + 0.6f) best = MathF.Max(best, o.p.y + o.h);
            return best;
        }
    }
}
