// Bản 14: lối chơi cốt lõi mới (máy chủ quyết định, bot cũng dùng)
// - Đu xà: khỉ con đang bay gần xà thì bám vào, đu như con lắc, giữ đà; bấm nhảy để buông và phóng theo đà (không nhanh hơn quái).
// - Thể lực: chạy, leo, lướt và bám xà đều tốn; hết sạch thì mệt (đi chậm) tới khi hồi lại 30.
// - Tiếng động: chạy, tiếp đất mạnh, lướt, sập cửa gây tiếng; quái trong tầm nghe thấy chấm tiếng động trên bản đồ (bot quái đi tới đó).
// - Căng thẳng: còn 60 giây thì đèn chập chờn, mất điện từng khu (máy người chơi vẽ), quái nhanh dần thêm tới 6%.
// - Cửa sập: khỉ bấm E cạnh khung cửa để đóng sập / mở; quái phải đẩy hoặc chém 3 giây mới phá được.
using System;
using System.Collections.Generic;
using static TDM.Core.MathX;

namespace TDM.Core
{
    public partial class Game
    {
        // 0..1: độ căng thẳng cuối ván (0 khi còn hơn 60 giây)
        public float Tension => left >= Tuning.TenseAt || over ? 0 : MathX.Clamp(1 - left / Tuning.TenseAt, 0, 1);
        public float HunterTenseK => 1 + Tuning.TenseSpeed * Tension;

        void Step14(float dt)
        {
            Doors(dt);
            Noises(dt);
        }

        // ---------------- thể lực
        // gọi trong CtlMonkey thay cho phần chạy cũ: trả về có đang chạy không
        bool Stamina(Char c, bool wantSprint, float mag, float dt)
        {
            if (c.stamina <= 0.01f) c.tired = true; else if (c.tired && c.stamina >= Tuning.TiredUntil) c.tired = false;
            bool spr = wantSprint && !c.tired && c.stamina > 4 && mag > 0.1f;
            if (c.climbing) c.stamina = MathF.Max(0, c.stamina - (spr ? Tuning.ClimbRunDrain : Tuning.ClimbDrain) / Tuning.StamK * dt);
            else if (spr) c.stamina = MathF.Max(0, c.stamina - 22 / Tuning.StamK * dt);
            else c.stamina = MathF.Min(100, c.stamina + (wantSprint ? 21 : 56) * dt); // bản 33: Thắng muốn khỉ con hồi sức nhanh gấp 3–4 lần (6/16 → 21/56 mỗi giây)
            return spr;
        }

        // ---------------- đu xà
        static V3 Up => new V3(0, 1, 0);
        float HandY(Char c) => c.pos.y + c.r * 2 + c.h + 0.2f;
        // tìm xà trong tầm tay: trả về số xà và vị trí dọc xà
        int BarNear(Char c, out float s)
        {
            s = 0; var bars = world.markers.bars; if (bars.Count == 0) return -1;
            var hand = new V3(c.pos.x, HandY(c), c.pos.z); int best = -1; float bd = Tuning.SwingReach;
            for (int i = 0; i < bars.Count; i++)
            {
                var b = bars[i]; var ab = b.b - b.a; float L = ab.Length; if (L < 0.1f) continue; var u = ab / L;
                float t0 = MathX.Clamp(V3.Dot(hand - b.a, u), 0.3f, L - 0.3f);
                var q = b.a + u * t0; float d = V3.Dist(hand, q);
                if (hand.y > q.y + 0.45f) continue; // tay đã cao hơn xà (đang bay lên quá) thì chưa bám
                if (d < bd) { bd = d; best = i; s = t0; }
            }
            return best;
        }
        bool TryGrabBar(Char c)
        {
            if (c.ground || c.climbing || c.arms <= 0 || c.swingCd > 0 || c.lv < Tuning.UnlockSwing || c.holding != null || c.stamina < 5 || c.vel.y > 4) return false;
            int i = BarNear(c, out float s); if (i < 0) return false;
            var b = world.markers.bars[i]; var u = (b.b - b.a).Normalized; var w = new V3(-u.z, 0, u.x);
            var g = b.a + u * s; var rel = c.pos - g;
            float th = MathF.Atan2(V3.Dot(rel, w), -rel.y); th = MathX.Clamp(th, -1.3f, 1.3f);
            c.swing = i; c.swingS = s; c.swingTh = th; c.swingW = V3.Dot(c.vel, w) * MathF.Cos(th) / Tuning.SwingR;
            c.climbing = false; c.glideT = 0; c.flipT = 0; Sfx("climb", c.pos);
            return true;
        }
        // một bước đu: con lắc quanh trục xà, đẩy phím tới / lui để lấy đà, trái / phải để dịch dọc xà
        void SwingStep(Char c, float dt, float mx, float mz, float mag)
        {
            var b = world.markers.bars[c.swing]; var ab = b.b - b.a; float L = ab.Length; var u = ab / L; var w = new V3(-u.z, 0, u.x);
            float pump = (mx * w.x + mz * w.z) * mag, along = (mx * u.x + mz * u.z) * mag;
            if (c.bot) pump = c.swingW >= 0 ? 0.9f : -0.9f; // bot: đẩy theo chiều đang đu cho đà lớn dần
            float acc = -Tuning.Gravity / Tuning.SwingL * MathF.Sin(c.swingTh) + pump * Tuning.SwingPump * MathF.Cos(c.swingTh);
            c.swingW += acc * dt; c.swingW *= MathF.Exp(-0.25f * dt);
            c.swingTh += c.swingW * dt;
            if (MathF.Abs(c.swingTh) > 1.4f) { c.swingTh = MathF.Sign(c.swingTh) * 1.4f; c.swingW *= -0.3f; }
            c.swingS = MathX.Clamp(c.swingS + along * 2.2f * dt, 0.3f, L - 0.3f);
            c.stamina = MathF.Max(0, c.stamina - Tuning.SwingDrain * dt);
            var g = b.a + u * c.swingS;
            var target = g + (w * MathF.Sin(c.swingTh) - Up * MathF.Cos(c.swingTh)) * Tuning.SwingR;
            c.vel = (target - c.pos) / MathF.Max(dt, 1e-4f);
            c.yaw = MathF.Atan2(w.x * MathF.Sign(c.swingW == 0 ? 1 : c.swingW), w.z * MathF.Sign(c.swingW == 0 ? 1 : c.swingW));
            c.gait += dt * 1.5f; c.ground = false; c.coyote = 0;
            // buông: bấm nhảy, hết sức, hoặc bot thấy đang lao đúng hướng
            bool let = c.jumpBuf > 0 || c.stamina <= 0 || c.inp.drop;
            if (c.bot && MathF.Abs(c.swingTh) > 0.7f && MathF.Sign(c.swingTh) == MathF.Sign(c.swingW) && MathF.Abs(c.swingW) > 1.2f) let = true;
            if (let) ReleaseBar(c, u, w);
        }
        void ReleaseBar(Char c, V3 u, V3 w)
        {
            var tang = (w * MathF.Cos(c.swingTh) + Up * MathF.Sin(c.swingTh)) * (c.swingW * Tuning.SwingR);
            var v = tang * 1.12f + Up * 2.6f;
            float h = Hyp2(v.x, v.z); if (h > Tuning.SwingMax) { v.x *= Tuning.SwingMax / h; v.z *= Tuning.SwingMax / h; h = Tuning.SwingMax; }
            c.vel = v; c.airCap = MathF.Max(h, Tuning.Move.airCap * 0.6f);
            c.swing = -1; c.swingCd = 0.45f; c.jumpBuf = 0; c.leapT = 0.5f; if (h > 8) c.flipT = 0.6f;
            Sfx("leap", c.pos);
        }

        // ---------------- tiếng động: khỉ gây tiếng, quái ở trong tầm nghe được (chấm trên bản đồ của quái người chơi)
        float NoiseOf(Char c)
        {
            if (!IsPrey(c) || c.hideIn >= 0 || c.grabbedBy != null) return 0;
            float sp = Hyp2(c.vel.x, c.vel.z);
            if (c.dashT > 0) return Tuning.NoiseDash;
            if (c.landT > 0.15f && c.landV > 0.55f) return Tuning.NoiseLand;
            if (c.ground && sp > 7.5f) return Tuning.NoiseRun;
            if (c.ground && sp > 3.5f) return Tuning.NoiseWalk;
            return 0; // đi chậm / rón rén: im lặng
        }
        void MakeNoise(Char c, float R)
        {
            if (R <= 0) return;
            foreach (var m in chars)
            {
                if (!IsHunter(m) || m.escaped) continue;
                float d = V3.Dist(m.pos, c.pos); if (d > R || d < 4) continue;
                // chấm lệch 1–2 m: biết hướng chứ không biết chính xác
                var p = new V3(c.pos.x + Rng.F(-1.6f, 1.6f), c.pos.y, c.pos.z + Rng.F(-1.6f, 1.6f));
                if (m.isPlayer) Push(new Ev("noise") { to = m.id, p = p, s = (int)R });
                else if (m.bot && m.ai.target == null) { m.ai.noiseP = p; m.ai.hasNoise = true; }
            }
        }
        // bot khỉ chạy dưới xà theo hướng đang đi: nhảy lên bám để đu qua (khi đủ sức)
        void BotSwingJump(Char c)
        {
            if (!c.ground || c.climbing || c.stamina < 35 || c.lv < Tuning.UnlockSwing || c.swingCd > 0 || c.arms < 2) return;
            float ml = Hyp2(c.inp.x, c.inp.z); if (ml < 0.5f) return; float dx = c.inp.x / ml, dz = c.inp.z / ml;
            foreach (var b in world.markers.bars)
            {
                var ab = b.b - b.a; float L = ab.Length; if (L < 0.1f) continue; var u = ab / L;
                var ahead = new V3(c.pos.x + dx * 1.6f, b.a.y, c.pos.z + dz * 1.6f);
                float t0 = V3.Dot(ahead - b.a, u); if (t0 < 0.5f || t0 > L - 0.5f) continue;
                var q = b.a + u * t0; if (Hyp2(q.x - ahead.x, q.z - ahead.z) > 0.9f) continue;
                if (MathF.Abs(dx * u.z - dz * u.x) < 0.5f) continue; // chạy song song với xà thì thôi
                if (Rng.F() < 0.6f) { c.inp.jump = true; c.jumpBuf = Tuning.Move.buffer; }
                return;
            }
        }
        void Noises(float dt)
        {
            foreach (var c in chars)
            {
                Tick(ref c.noiseCd, dt); Tick(ref c.swingCd, dt);
                if (c.swing >= 0 && (c.grabbedBy != null || c.thrown || !c.alive || c.escaped || c.hideIn >= 0)) c.swing = -1;
                if (c.monster || !c.alive || c.escaped) { c.noiseR = 0; continue; }
                float R = NoiseOf(c); c.noiseR = R;
                if (R > 0 && c.noiseCd <= 0) { c.noiseCd = Tuning.NoiseEvery; MakeNoise(c, R); }
            }
        }

        // ---------------- cửa sập
        public int NearDoor(Char c, float reach)
        {
            int best = -1; float bd = reach;
            foreach (var d in world.doors)
            {
                float dd = Hyp2(c.pos.x - d.p.x, c.pos.z - d.p.z); if (MathF.Abs(c.pos.y - d.p.y) > 2) continue;
                if (dd < bd) { bd = dd; best = d.i; }
            }
            return best;
        }
        bool InDoorway(Door d)
        {
            var b = d.b.box.Expand(0.35f);
            foreach (var c in chars) if (c.alive && !c.escaped && c.pos.x > b.min.x - c.r && c.pos.x < b.max.x + c.r && c.pos.z > b.min.z - c.r && c.pos.z < b.max.z + c.r && c.pos.y < b.max.y) return true;
            return false;
        }
        void SetDoor(Door d, int st)
        {
            d.st = st; d.b.on = st == 1; d.hp = 0; d.t = st == 1 ? Tuning.DoorShut : st == 2 ? Tuning.DoorFix : 0; d.cd = 0.6f;
            Push(new Ev("door") { id = d.i, s = st, p = d.p });
        }
        // khỉ bấm E cạnh cửa: đóng sập (nếu không ai đứng giữa khung) hoặc mở lại
        bool UseDoor(Char c)
        {
            int i = NearDoor(c, Tuning.DoorReach); if (i < 0) return false; var d = world.doors[i];
            if (d.cd > 0 || d.st == 2) return false;
            if (d.st == 0)
            {
                if (InDoorway(d)) return false;
                SetDoor(d, 1); Sfx("thud", d.p); c.st.doors++;
                MakeNoise(c, Tuning.NoiseDoor);
                Feed(c.name + " đóng sập cửa!", "good");
            }
            else { SetDoor(d, 0); Sfx("push", d.p); }
            return true;
        }
        void Doors(float dt)
        {
            foreach (var d in world.doors)
            {
                Tick(ref d.cd, dt);
                if (d.st == 1 || d.st == 2) { d.t -= dt; if (d.t <= 0) { if (d.st == 2 || !InDoorway(d)) SetDoor(d, 0); else d.t = 1; } }
                if (d.st != 1) continue;
                // quái sát cửa đóng và đang đẩy vào (hoặc chém): phá dần; khỉ bot đứng sát cửa thì mở ra
                foreach (var c in chars)
                {
                    if (!c.alive || c.escaped || c.grabbedBy != null || c.thrown || c.hideIn >= 0) continue;
                    var q = d.b.box.Clamp(Center(c)); float dist = Hyp2(c.pos.x - q.x, c.pos.z - q.z); if (dist > c.r + 0.9f) continue;
                    if (c.monster)
                    {
                        float push = c.inp.x * (q.x - c.pos.x) + c.inp.z * (q.z - c.pos.z);
                        float k = (push > 0.05f ? 1 : 0) + (c.slashT > 0 ? 0.8f : 0); if (c.infected) k *= 0.7f;
                        if (k <= 0) continue;
                        float before = d.hp; d.hp += k * dt / Tuning.DoorBreak;
                        if ((int)(before * 4) != (int)(d.hp * 4)) { Sfx("thud", d.p); Push(new Ev("doorhit") { id = d.i, p = d.p }); }
                        if (d.hp >= 1) { SetDoor(d, 2); Sfx("gore", d.p); Feed(c.name + " phá tung cửa!", "bad"); break; }
                    }
                    else if (c.bot && d.cd <= 0)
                    {
                        // bot khỉ: quái đang ở gần phía bên kia thì không mở
                        bool foe = false; foreach (var m in chars) if (IsHunter(m) && V3.Dist(m.pos, d.p) < 8) foe = true;
                        if (!foe) { SetDoor(d, 0); break; }
                    }
                }
            }
            // bot khỉ đang chạy trốn vừa qua cửa, quái đuổi phía sau: đóng sập lại
            foreach (var c in chars)
            {
                if (!c.bot || !IsPrey(c) || c.hideIn >= 0 || c.grabbedBy != null || c.ai.mode != "flee") continue;
                int i = NearDoor(c, Tuning.DoorReach); if (i < 0) continue; var d = world.doors[i]; if (d.st != 0 || d.cd > 0) continue;
                Char near = null; float nd = 16;
                foreach (var m in chars) if (IsHunter(m)) { float dm = V3.Dist(m.pos, c.pos); if (dm < nd) { nd = dm; near = m; } }
                if (near == null || nd < 3.5f) continue;
                var nrm = new V3(-d.tan.z, 0, d.tan.x);
                float sideC = V3.Dot(c.pos - d.p, nrm), sideM = V3.Dot(near.pos - d.p, nrm);
                if (MathF.Abs(sideC) > 0.9f && MathF.Sign(sideC) != MathF.Sign(sideM) && Rng.F() < 0.05f) UseDoor(c);
            }
        }
    }
}
