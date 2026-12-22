// Điều khiển khỉ con và quái: đi, chạy, leo tường, bật tường, phóng theo hướng nhìn, nhảy qua đầu quái.
using System;
using static TDM.Core.MathX;

namespace TDM.Core
{
    public partial class Game
    {
        // bật lên bậc thấp (thùng, bục thấp): chạy tới là nhảy phắt lên mép
        bool Vault(Char c, V3 n, float maxH, float fwdV)
        {
            if (world.src != null && world.src.OnStairs(c.pos)) return false; // bản 39: trên cầu thang đi lên từng bậc, không bật nhảy (giật)
            float ox = c.pos.x - n.x * (c.r + 0.22f), oz = c.pos.z - n.z * (c.r + 0.22f);
            float dh = -1;
            foreach (float hh in new[] { 0.8f, 1.3f, maxH })
            {
                if (!world.RayFirst(new V3(ox, c.pos.y + hh + 0.25f, oz), V3.Down, 1e9f, out var h) || h.n.y < 0.7f) continue;
                float d = h.point.y - c.pos.y; if (d < 0.25f || d > MathF.Min(hh + 0.05f, maxH)) continue;
                if (world.RayFirst(new V3(ox, h.point.y + 0.05f, oz), V3.Up, 1e9f, out var up) && up.dist < 1.0f) continue;
                dh = d; break;
            }
            if (dh < 0) return false;
            c.vel.y = MathF.Sqrt(2 * 22 * (dh + 0.35f));
            float along = -(c.vel.x * n.x + c.vel.z * n.z), f = MathF.Max(along, fwdV);
            c.vel.x = -n.x * f; c.vel.z = -n.z * f; c.climbing = false; c.ground = false;
            c.mantleT = 0.3f; c.climbCd = 0.3f; c.vaultT = 0.6f; c.vaultX = -n.x; c.vaultZ = -n.z; c.vaultF = f; Sfx("climb", c.pos);
            return true;
        }
        // bản 37: người chơi đứng dưới đất phải đẩy vào tường đủ WallPushT giây mới bắt đầu trèo (lỡ chạm tường không bị kéo lên);
        // đang ở trên không (nhảy vào tường) thì bám ngay như cũ. Bot không đổi (bot trèo theo đường đi).
        // bản 39: đứng dưới đất đi vào tường không bao giờ tự trèo nữa: phải bấm Nhảy (Space / nút Nhảy) khi đang hướng vào tường.
        //   Đang ở trên không (nhảy vào tường) thì bám ngay như cũ.
        public const float WallPushT = 0.4f;
        static bool WallPushGate(Char c, bool hasN, float into, float mag, float dt)
        {
            if (!c.isPlayer) return false;
            if (hasN && mag > 0.1f && into > 0.5f) c.pushT += dt; else c.pushT = 0;
            return c.ground && !(c.inp.jump || c.jumpBuf > 0);
        }
        // bắt đầu trèo từ dưới đất bằng nút Nhảy: nút đó dùng để bám tường, không tính là nhảy / bật tường nữa
        static void EatClimbJump(Char c) { if (c.isPlayer && c.ground) { c.inp.jump = false; c.jumpBuf = 0; } }
        // bản 39: người chơi đi vào bậc cao quá 1,2 m không tự bật lên (phải bấm Nhảy); bot giữ như cũ
        static float VaultMax(Char c, float full) => c.isPlayer && c.ground && !(c.inp.jump || c.jumpBuf > 0) ? MathF.Min(full, 1.2f) : full;
        static void VaultCarry(Char c)
        {
            if (!(c.vaultT > 0) || c.ground || c.climbing) return;
            float along = c.vel.x * c.vaultX + c.vel.z * c.vaultZ;
            if (along < c.vaultF) { c.vel.x += c.vaultX * (c.vaultF - along); c.vel.z += c.vaultZ * (c.vaultF - along); }
        }
        bool RealWall(Char c, V3 n, float h1, float h2, float reach)
        {
            foreach (float hy in new[] { h1, h2 })
                if (world.RayFirst(new V3(c.pos.x, c.pos.y + hy, c.pos.z), new V3(-n.x, 0, -n.z), 1e9f, out var h) && h.dist < c.r + reach && MathF.Abs(h.n.y) < 0.5f) return true;
            return false;
        }
        static float ArmsF(Char c, float a0, float a1) => c.arms <= 0 ? a0 : c.arms == 1 ? a1 : 1f;

        // ---------------- khỉ con: chống hai tay để đi, áp tường để leo, đạp tường để bật
        // bản 21: 25% cuối của cú lướt / vồ: tốc độ ngang hạ dần về ~60% (trước giữ nguyên rồi khựng lại)
        static void EaseOut(Char c, float left, float v0)
        {
            if (left >= 0.25f) return;
            float want = v0 * (0.6f + 0.4f * MathF.Max(0, left) / 0.25f), h = Hyp2(c.vel.x, c.vel.z);
            if (h > want && h > 1e-3f) { float k = want / h; c.vel.x *= k; c.vel.z *= k; }
        }
        void CtlMonkey(Char c, float dt)
        {
            var I = c.inp; var MV = Tuning.Move;
            float mx = I.x, mz = I.z; float ml = Hyp2(mx, mz); float mag = MathF.Min(1, ml); if (ml > 1e-3f) { mx /= ml; mz /= ml; }
            float armsF = ArmsF(c, 0.55f, 0.75f);
            c.jumpBuf = MathF.Max(0, c.jumpBuf - dt); c.coyote = MathF.Max(0, c.coyote - dt); c.kickCd = MathF.Max(0, c.kickCd - dt); c.groundT = c.ground ? c.groundT + dt : 0;
            if (I.jump) c.jumpBuf = MV.buffer;
            if (c.ground) c.coyote = MV.coyote;
            if (c.stunT > 0) { if (c.swing >= 0) { c.swing = -1; c.swingCd = 0.8f; } if (c.ceilT > 0) ReleaseCeil(c, false); if (c.ground) { float f = MathF.Exp(-5 * dt); c.vel.x *= f; c.vel.z *= f; } c.climbing = false; return; }
            // bản 47: đu trần bằng hai tay
            if (c.ceilT > 0) { CeilStep(c, dt, mx, mz, mag, I.sprint && c.stamina > 0); return; }
            if (TryCeil(c)) { CeilStep(c, dt, mx, mz, mag, false); return; }
            // bản 14: đang đu xà / vừa bay tới gần xà thì bám
            if (c.swing >= 0) { SwingStep(c, dt, mx, mz, mag); return; }
            if (TryGrabBar(c)) { c.st.swings++; SwingStep(c, dt, mx, mz, mag); return; }
            // lướt: phóng nhanh một đoạn ngắn, trong lúc lướt quái không tóm, không chém trúng
            if (c.ground || c.climbing) c.airDashed = false;
            // bản 20: lướt được cả khi đang nhảy (bạn chọn "Lao trên không"): mỗi lần nhảy một lần, vẫn rơi tự nhiên, không bay lơ lửng
            bool dashAir = !c.ground && !c.airDashed;
            if (I.lunge && c.dashCd <= 0 && !c.climbing && c.fearT <= 0 && (c.ground && c.groundT >= 0.07f && MathF.Abs(c.vel.y) < 1f || dashAir) && c.leapT <= 0 && c.flipT <= 0 && c.mantleT <= 0 && c.vaultT <= 0 && c.stamina >= Tuning.DashCost / Tuning.StamK && !c.tired)
            {
                c.stamina -= Tuning.DashCost / Tuning.StamK;
                float dx = mx, dz = mz; if (mag < 0.1f) { var fw = Fwd(c); dx = fw.x; dz = fw.z; }
                var D = Tuning.Dash;
                c.dashT = D.t; c.dashCd = D.cd; c.invulnT = MathF.Max(c.invulnT, D.safe);
                c.vel.x = dx * D.v; c.vel.z = dz * D.v; if (!c.ground) { c.vel.y = MathF.Min(MathF.Max(c.vel.y, 0f), 2f); c.airDashed = true; } c.airCap = D.v;
                c.emoteT = 0; Sfx("dash", c.pos); Push(new Ev("dash") { id = c.id });
            }
            if (c.dashT > 0)
            {
                c.stamina = MathF.Min(100, c.stamina + 10 * dt);
                EaseOut(c, c.dashT / Tuning.Dash.t, Tuning.Dash.v); // bản 21: cuối cú lướt giảm tốc êm, không khựng lại
                return;
            }
            bool spr = Stamina(c, I.sprint, mag, dt);
            if (mag > 0.1f && !(c.isPlayer && I.face.HasValue && (c.gun != null || I.fp))) c.yaw += AngD(c.yaw, MathF.Atan2(mx, mz)) * MathF.Min(1, 12 * dt);
            if (c.isPlayer && (c.gun != null || I.fp) && I.face.HasValue) c.yaw += AngD(c.yaw, I.face.Value) * MathF.Min(1, 16 * dt);
            bool hasN = c.hasWall; V3 n = c.wallN;
            float into = hasN ? -(mx * n.x + mz * n.z) : 0;
            VaultCarry(c);
            if (hasN && c.arms > 0 && (c.ground || c.coyote > 0 || c.vaultT > 0) && !c.climbing && mag > 0.1f && into > 0.5f && c.climbCd <= 0 && Vault(c, n, VaultMax(c, 1.75f), 4.6f * Tuning.SpeedK)) return;
            bool wantClimb = c.arms > 0 && hasN && mag > 0.1f && into > 0.5f && c.climbCd <= 0 && (!c.bot || I.climb) && c.pos.y < world.climbMax;
            bool stick = c.climbing && c.isPlayer && I.kf.HasValue && hasN && c.arms > 0;
            float kf = I.kf ?? 0, ks = I.ks ?? 0;
            if (stick && !(kf < -0.1f && c.ground)) wantClimb = true;
            if (!wantClimb && c.wallJumpT > 0 && c.arms > 0 && hasN && !c.ground && c.climbCd <= 0 && c.hasBounce && -(c.bounceX * n.x + c.bounceZ * n.z) > 0.45f && c.pos.y < world.climbMax) { wantClimb = true; if (!c.climbing) c.autoGrip = true; }
            if (c.climbing && c.autoGrip && hasN && into > -0.5f) wantClimb = true;
            if (WallPushGate(c, hasN, into, mag, dt) && !c.climbing) wantClimb = false; // bản 37: đứng dưới đất phải đẩy vào tường một lúc mới trèo
            if (wantClimb && !c.climbing && RealWall(c, n, 0.3f, 0.75f, 0.35f)) { EatClimbJump(c); c.climbing = true; c.vel.y = MathF.Max(c.vel.y, 0); }
            if (c.climbing)
            {
                if (!hasN)
                {
                    // lên tới mép: đu người qua mép
                    c.vel.y = c.climbBoostT > 0 ? MathF.Min(MathF.Max(c.vel.y, 4.8f), 5.2f) : MathF.Max(c.vel.y, 4.8f); c.climbBoostT = 0;
                    c.vel.x = -c.lastN.x * 3.4f; c.vel.z = -c.lastN.z * 3.4f; c.climbing = false; c.climbCd = 0.25f; c.mantleT = 0.35f;
                }
                else if (c.pos.y >= world.climbMax) { c.climbing = false; c.climbCd = 1.2f; c.vel = new V3(n.x * 2, 0, n.z * 2); }
                else if (!wantClimb && c.jumpBuf <= 0) { c.climbing = false; c.autoGrip = false; }
                else
                {
                    c.lastN = n;
                    float prev = c.gait;
                    bool still = stick ? MathF.Abs(kf) < 0.1f && MathF.Abs(ks) < 0.1f : c.autoGrip && into <= 0.5f;
                    c.gait = prev + dt * (spr ? 2.5f : 1.9f) * (still ? 0.15f : 1);
                    if (MathF.Floor(c.gait * 2) != MathF.Floor(prev * 2)) Sfx("climb", c.pos);
                    if (into > 0.5f) c.autoGrip = false;
                    bool hang = stick ? MathF.Abs(kf) < 0.1f : c.autoGrip && into <= 0.5f;
                    float sp = hang ? -0.25f : (spr ? Tuning.CubClimbRun : Tuning.CubClimb) * armsF * (0.82f + 0.18f * MathF.Cos(c.gait * TAU * 2));
                    float along = -mx * n.z + mz * n.x;
                    if (stick) { along = -ks; if (kf < -0.1f) sp = -3.2f; }
                    if (c.climbBoostT > 0) sp = Tuning.ClimbBoost.cub * armsF;
                    if (c.stamina <= 0.01f) sp = MathF.Min(sp, -1.4f); // bản 14: hết sức thì tuột dần xuống
                    float k = MathF.Min(1, 14 * dt);
                    // bản 35: bò ngang trên tường: sang trái / phải nhanh gần bằng leo lên (trước chỉ 1,8 m/s)
                    float lat = (spr ? Tuning.CubClimbRun : Tuning.CubClimb) * armsF * Tuning.CrawlSide; if (c.stamina <= 0.01f) lat = 1.8f;
                    c.vel.x += (-n.x * 1.2f - n.z * along * lat - c.vel.x) * k; c.vel.z += (-n.z * 1.2f + n.x * along * lat - c.vel.z) * k; c.vel.y += (sp - c.vel.y) * k;
                    if (c.jumpBuf > 0) { if (!LookLeap(c, n, I)) WallBounce(c, n, mx, mz, mag); return; }
                    return;
                }
            }
            float top = (spr ? MV.sprint : MV.walk) * armsF * (c.fearT > 0 ? Tuning.RoarSlow : 1) * (c.tired ? Tuning.TiredSlow : 1) * (c.piggy != null ? PIGGY_SLOW : 1) * (c.gift >= 0 ? GIFT_SLOW : 1) * (c.jail ? 0.6f : 1);
            float sp0 = Hyp2(c.vel.x, c.vel.z);
            if (c.ground)
            {
                if (mag > 0.1f)
                {
                    float prev = c.gait; c.gait = prev + dt * (1.2f + sp0 * 0.36f);
                    if (MathF.Floor(c.gait * 2) != MathF.Floor(prev * 2))
                    {
                        Sfx("push", c.pos);
                        if (sp0 > 1.5f && sp0 < top * 1.12f)
                        {
                            c.vel.x += mx * MV.push * mag; c.vel.z += mz * MV.push * mag;
                            float s1 = Hyp2(c.vel.x, c.vel.z), lim = top * 1.12f; if (s1 > lim) { c.vel.x *= lim / s1; c.vel.z *= lim / s1; }
                        }
                    }
                    float tx = mx * top * mag, tz = mz * top * mag;
                    float dvx = tx - c.vel.x, dvz = tz - c.vel.z; float dl = Hyp2(dvx, dvz);
                    float dot = sp0 > 0.5f ? (c.vel.x * mx + c.vel.z * mz) / sp0 : 1;
                    float acc = (dot < 0.3f ? MV.turnAccel : MV.accel) * dt;
                    if (sp0 > top * 1.02f && dot > 0.7f) acc = 4 * dt;
                    acc *= c.slipK; // bản 26: sàn nước dột trơn, khó đổi hướng
                    if (dl > acc) { dvx *= acc / dl; dvz *= acc / dl; }
                    c.vel.x += dvx; c.vel.z += dvz;
                }
                else
                {
                    float acc = MV.brake * dt * c.slipK;
                    if (sp0 <= acc) { c.vel.x = 0; c.vel.z = 0; } else { c.vel.x -= c.vel.x / sp0 * acc; c.vel.z -= c.vel.z / sp0 * acc; }
                }
            }
            else
            {
                c.vel.x += mx * MV.airAccel * dt * mag; c.vel.z += mz * MV.airAccel * dt * mag;
                float sp = Hyp2(c.vel.x, c.vel.z), cap = MathF.Max(MV.airCap, c.airCap); if (sp > cap) { c.vel.x *= cap / sp; c.vel.z *= cap / sp; }
                if (c.jumpBuf > 0 && c.coyote <= 0 && hasN && c.arms > 0 && c.kickCd <= 0) { WallBounce(c, n, mx, mz, mag); c.kickCd = 0.35f; }
            }
            // nhảy qua đầu quái
            if (c.jumpBuf > 0 && c.coyote > 0 && c.arms > 0)
            {
                var m = NearHunter(c, 3.4f);
                if (m != null)
                {
                    float dx = m.pos.x - c.pos.x, dz = m.pos.z - c.pos.z, d = Hyp2(dx, dz); if (d < 1e-6f) d = 1;
                    float ux = dx / d, uz = dz / d;
                    float toward = mag > 0.1f ? mx * ux + mz * uz : 1;
                    if (toward > 0.35f)
                    {
                        if (mag > 0.1f) { ux = ux * 0.6f + mx * 0.4f; uz = uz * 0.6f + mz * 0.4f; float l = Hyp2(ux, uz); if (l < 1e-6f) l = 1; ux /= l; uz /= l; }
                        float H = MathF.Max(9.5f * Tuning.SpeedK, Hyp2(c.vel.x, c.vel.z)) * ArmsF(c, 0.8f, 0.9f);
                        c.vel = new V3(ux * H, 11.6f, uz * H); c.airCap = H + 0.3f; c.yaw = MathF.Atan2(ux, uz);
                        c.ground = false; c.coyote = 0; c.jumpBuf = 0; c.flipT = 0.75f; c.leapT = 0.5f; Sfx("leap", c.pos);
                        if (c.tauntCd <= 0) { c.tauntCd = 4; Sfx("emote", c.pos); Feed(c.name + " lộn qua đầu " + m.name + ", trêu tức quái!", "good"); }
                        return;
                    }
                }
            }
            // rơi trúng đầu quái: nảy lên lại
            if (!c.ground && c.vel.y < 0 && c.arms > 0)
            {
                foreach (var m in chars)
                {
                    if (!m.monster || !m.alive || m.escaped) continue;
                    float tp = m.pos.y + m.r * 2 + m.h, dx = c.pos.x - m.pos.x, dz = c.pos.z - m.pos.z;
                    if (c.pos.y < tp - 0.45f || c.pos.y > tp + 0.35f || Hyp2(dx, dz) > m.r + c.r + 0.15f) continue;
                    c.pos.y = MathF.Max(c.pos.y, tp); c.vel.y = 9.6f; c.flipT = 0.6f; c.coyote = 0; c.jumpBuf = 0;
                    float d = Hyp2(dx, dz); if (d > 0.05f) { c.vel.x += dx / d * 3; c.vel.z += dz / d * 3; c.airCap = MathF.Max(c.airCap, Hyp2(c.vel.x, c.vel.z)); }
                    Sfx("emote", c.pos);
                    if (c.tauntCd <= 0) { c.tauntCd = 4; Feed(c.name + " nhảy lên đầu " + m.name + " rồi bật đi!", "good"); }
                    break;
                }
            }
            if (c.jumpBuf > 0 && c.coyote > 0)
            {
                c.vel.y = MV.jump; c.vel.x += mx * 3.0f * mag; c.vel.z += mz * 3.0f * mag;
                c.airCap = Hyp2(c.vel.x, c.vel.z);
                c.ground = false; c.coyote = 0; c.jumpBuf = 0; Sfx("leap", c.pos); c.leapT = 0.5f;
            }
        }

        // ---------------- quái: chạy nhanh, áp tường là bò lên, tới mép thì đu qua
        void CtlHunter(Char c, float dt)
        {
            var I = c.inp;
            if (!c.infected && releaseT > 0) { c.vel.x = c.vel.z = 0; c.climbing = false; return; }
            if (c.stunT > 0) { float f = MathF.Exp(-6 * dt); c.vel.x *= f; c.vel.z *= f; c.climbing = false; return; }
            if (c.ripT > 0) { float f = MathF.Exp(-10 * dt); c.vel.x *= f; c.vel.z *= f; c.climbing = false; return; }
            var P = DiffFor(c); var HU = Tuning.Hunt; c.groundT = c.ground ? c.groundT + dt : 0;
            float mx = I.x, mz = I.z; float ml = Hyp2(mx, mz); float mag = MathF.Min(1, ml); if (ml > 1e-3f) { mx /= ml; mz /= ml; }
            float run = c.isPlayer ? HU.run : P.run, walk = c.isPlayer ? HU.walk : P.walk;
            float spd = (I.sprint ? run : walk) * HunterTenseK * FrenzyK(c) * (c.infected ? (rules49 ? (c.bot ? INF_SPEED_AI : INF_SPEED) : 0.94f) : 1) * (c.holding != null ? (c.killK != 0 ? 0.15f : c.hand2 ? 0.55f : 0.7f) : c.limb != 0 ? 0.85f : 1) * (c.roarT > 0 ? 0.45f : 1) * (c.blindT > 0 ? Tuning.BlindSlow : 1) * mag;
            bool hasN = c.hasWall; V3 n = c.wallN;
            float into = hasN ? -(mx * n.x + mz * n.z) : 0;
            float kf = I.kf ?? 0, ks = I.ks ?? 0;
            VaultCarry(c);
            if (hasN && (c.ground || c.vaultT > 0) && !c.climbing && c.holding == null && c.lungeT <= 0 && mag > 0.1f && into > 0.5f && c.climbCd <= 0 && Vault(c, n, VaultMax(c, 2.0f), 5.2f * Tuning.SpeedK)) return;
            bool canHoldClimb = c.holding == null || c.killK == 0; // bản 21: đang cầm khỉ vẫn leo được (chỉ không leo khi đang ra đòn kết liễu)
            bool wantClimb = canHoldClimb && c.lungeT <= 0 && hasN && mag > 0.1f && into > 0.5f && c.climbCd <= 0 && (!c.bot || I.climb) && c.pos.y < world.climbMax;
            bool stick = c.climbing && c.isPlayer && I.kf.HasValue && hasN && canHoldClimb;
            if (stick && !(kf < -0.1f && c.ground)) wantClimb = true;
            if (!wantClimb && c.isPlayer && c.wallJumpT > 0 && hasN && !c.ground && canHoldClimb && c.climbCd <= 0 && c.hasBounce && -(c.bounceX * n.x + c.bounceZ * n.z) > 0.45f && c.pos.y < world.climbMax) wantClimb = true;
            if (WallPushGate(c, hasN, into, mag, dt) && !c.climbing) wantClimb = false; // bản 37: như khỉ
            if (wantClimb && !c.climbing && RealWall(c, n, 0.35f, 1.1f, 0.4f)) { EatClimbJump(c); c.climbing = true; c.vel.y = MathF.Max(c.vel.y, 0); Sfx("scrape", c.pos); }
            if (c.climbing)
            {
                if (!hasN)
                {
                    c.vel.y = c.climbBoostT > 0 ? MathF.Min(MathF.Max(c.vel.y, 5.0f), 5.6f) : MathF.Max(c.vel.y, 5.0f); c.climbBoostT = 0;
                    c.vel.x = -c.lastN.x * 3.8f; c.vel.z = -c.lastN.z * 3.8f; c.climbing = false; c.climbCd = 0.35f; c.mantleT = 0.4f;
                }
                else if (c.pos.y >= world.climbMax || !canHoldClimb) { c.climbing = false; c.climbCd = 1.2f; c.vel = new V3(n.x * 2, 0, n.z * 2); }
                else if (!wantClimb && !I.jump) { c.climbing = false; c.climbCd = 0.2f; }
                else
                {
                    c.lastN = n;
                    bool still = stick && MathF.Abs(kf) < 0.1f && MathF.Abs(ks) < 0.1f;
                    float prev = c.gait; c.gait = prev + dt * (I.sprint ? 2.6f : 2) * (still ? 0.15f : 1);
                    if (MathF.Floor(c.gait * 2) != MathF.Floor(prev * 2)) Sfx("claw", c.pos);
                    float bas = c.isPlayer ? (I.sprint ? HU.climbRun : HU.climb) : P.climb * (I.sprint ? 1.2f : 1);
                    float sp = bas * ClimbK(c) * (c.infected ? 0.9f : 1) * (c.holding != null ? (c.hand2 ? 0.6f : 0.8f) : c.limb != 0 ? 0.9f : 1) * (0.85f + 0.15f * MathF.Cos(c.gait * TAU * 2));
                    float along = -mx * n.z + mz * n.x;
                    if (stick) { along = -ks; if (kf < -0.1f) sp = -3.6f; else if (MathF.Abs(kf) < 0.1f) sp = -0.25f; }
                    if (c.climbBoostT > 0) sp = Tuning.ClimbBoost.mon;
                    float k = MathF.Min(1, 12 * dt);
                    float lat = bas * ClimbK(c) * Tuning.CrawlSide; // bản 35: bò ngang
                    c.vel.x += (-n.x * 1.2f - n.z * along * lat - c.vel.x) * k; c.vel.z += (-n.z * 1.2f + n.x * along * lat - c.vel.z) * k; c.vel.y += (sp - c.vel.y) * k;
                    if (I.jump && !LookLeap(c, n, I)) { c.vel = new V3(n.x * 5.5f + mx * 1.5f, 6.4f, n.z * 5.5f + mz * 1.5f); c.climbing = false; c.climbCd = 0.5f; Sfx("leap", c.pos); }
                    c.yaw += AngD(c.yaw, MathF.Atan2(-n.x, -n.z)) * MathF.Min(1, 10 * dt);
                    if (I.roar && c.roarCd <= 0 && c.holding == null && !(rules49 && c.infected)) Roar(c);
                    return;
                }
            }
            if (c.lungeT > 0) { EaseOut(c, c.lungeT / LungeT(c), LungeV(c)); } // bản 21: giữ đà rồi giảm tốc êm ở cuối cú vồ
            else if (c.ground)
            {
                float k = MathF.Min(1, 6.5f * dt); c.vel.x += (mx * spd - c.vel.x) * k; c.vel.z += (mz * spd - c.vel.z) * k;
                if (mag > 0.1f) { float prev = c.gait; c.gait = prev + dt * (1 + Hyp2(c.vel.x, c.vel.z) * 0.3f); if (MathF.Floor(c.gait * 2) != MathF.Floor(prev * 2)) Sfx(c.monster && !c.infected ? "mstep" : "step", c.pos); }
            }
            else
            {
                c.vel.x += mx * 6 * dt; c.vel.z += mz * 6 * dt;
                float sp = Hyp2(c.vel.x, c.vel.z), cap = MathF.Max(run, c.airCap); if (sp > cap) { c.vel.x *= cap / sp; c.vel.z *= cap / sp; }
            }
            if (c.isPlayer && I.face.HasValue) c.yaw += AngD(c.yaw, I.face.Value) * MathF.Min(1, 14 * dt);
            else if (mag > 0.1f && c.lungeT <= 0) c.yaw += AngD(c.yaw, MathF.Atan2(mx, mz)) * MathF.Min(1, 8 * dt);
            if (I.jump && c.ground && c.lungeT <= 0) // bản 18: đang vồ thì không nhảy (vồ + nhảy trông như lướt trên không)
            {
                c.vel.y = Tuning.MonJump; c.ground = false;
                float b = mag > 0.1f ? 4.2f * Tuning.SpeedK : 0; c.vel.x += mx * b; c.vel.z += mz * b; c.airCap = Hyp2(c.vel.x, c.vel.z) + 0.5f; Sfx("leap", c.pos);
            }
            if (c.ground || c.climbing) c.airDashed = false;
            // bản 20: quái vồ được cả khi đang nhảy (một lần mỗi lần nhảy, vẫn rơi tự nhiên); trên đất vẫn như cũ
            bool lungeGround = c.ground && c.groundT >= 0.07f && MathF.Abs(c.vel.y) < 1.0f, lungeAir = !c.ground && !c.climbing && !c.airDashed;
            if (I.lunge && c.lungeCd <= 0 && (lungeGround || lungeAir) && c.holding == null)
            {
                var fw = Fwd(c); float lv = LungeV(c); c.lungeT = LungeT(c); c.lungeCd = LungeCd(c); c.vel.x = fw.x * lv; c.vel.z = fw.z * lv;
                if (lungeGround) c.vel.y = 1.0f; // bản 18: vồ sát đất hơn (trước 2.4 trông như bay)
                else { c.vel.y = MathF.Min(MathF.Max(c.vel.y, 0f), 2f); c.airDashed = true; }
                Sfx("lunge", c.pos); Push(new Ev("dash") { id = c.id }); OnLunge(c); // bản 20: ba lệnh này trước nằm sau dấu // nên không chạy (mất tiếng vồ, mất tàng hình của Quỷ Rỗng)
            }
            // đang cầm khỉ: chuột trái luôn NÉM (1 hay 2 tay đều vậy), chuột phải đổi 1 tay / 2 tay,
            // G: cầm 1 tay thì nhổ tay khỉ, cầm 2 tay thì xé đôi. Trước đây bấm tóm 2 lần là lỡ sang cầm 2 tay,
            // rồi chuột trái thành xé đôi: khỉ tan xác ngay khi vừa bấm thay vì bay vào tường.
            if (c.holding != null)
            {
                // bản 14: đơn giản hoá: chuột trái = đập / bóp / ném theo góc nhìn; G (nút XÉ) = đòn kết liễu đặc biệt: xé đôi
                // bản 24: bỏ dứt tay và đổi 1 tay / 2 tay. Q, G hay nút Thả: buông khỉ ra; Tấn công: đập / bóp / ném theo góc nhìn
                if ((I.emote || I.drop) && c.killK == 0) { LetGo(c); I.emote = false; I.drop = false; }
                // bản 28: chuột phải / nút Tóm lại đổi cầm 1 tay ↔ 2 tay. 1 tay đi nhanh hơn; 2 tay chậm hơn nhưng Tấn công thành xé đôi
                if (I.grab && c.killK == 0 && c.grabT <= 0.25f && c.grabCd <= 0) { c.hand2 = !c.hand2; c.grabCd = 0.3f; Push(new Ev("hand") { id = c.id }); }
                if (I.slash) StartKill(c, c.hand2 && mode != "nhiem" ? (opts.lowGore ? Kill.Slam : Kill.Tear) : 0);
            }
            else if (!CarryCtl(c))
            {
                // Tóm: khỉ trong tầm trước, không có thì nhặt xác / cánh tay. Đang lao vào khỉ thì tự tóm (bỏ xác đang cầm)
                if (I.grab && c.grabCd <= 0 && c.limb == 0) { if (!TryGrab(c, false, true) && BodyInReach(c) != null) TryPickBody(c); else TryGrab(c, false); }
                else if (c.lungeT > 0) TryGrab(c, true);
            }
            if (I.roar && c.roarCd <= 0 && c.holding == null && !(rules49 && c.infected)) Roar(c); // đang cầm khỉ thì không gầm (chỉ nghe khỉ con hét)
        }

        // bám tường mà bấm nhảy: nhìn vào tường = leo vọt lên; nhìn chỗ khác = phóng theo hướng màn hình
        bool LookLeap(Char c, V3 n, Inp I)
        {
            if (!c.isPlayer || !I.lookYaw.HasValue) return false;
            float lx = MathF.Sin(I.lookYaw.Value), lz = MathF.Cos(I.lookYaw.Value);
            float away = lx * n.x + lz * n.z;
            bool mon = c.monster; var CB = Tuning.ClimbBoost;
            if (away < -0.35f)
            {
                if (c.pos.y >= world.climbMax - 0.5f) return false;
                c.climbBoostT = CB.t; c.climbing = true; c.jumpBuf = 0;
                c.vel.y = mon ? CB.mon : CB.cub * ArmsF(c, 0.7f, 0.85f);
                c.gait += 0.25f; c.boostN++;
                Sfx(mon ? "claw" : "climb", c.pos); c.leapT = 0.3f;
                return true;
            }
            if (away < 0.3f) { lx += n.x * (0.3f - away); lz += n.z * (0.3f - away); }
            float l = Hyp2(lx, lz); if (l < 1e-6f) l = 1; lx /= l; lz /= l;
            float p = Clamp(I.lookP ?? 0, -0.6f, 0.9f);
            float H = (mon ? Tuning.LeapMon : Tuning.LeapCub * ArmsF(c, 0.7f, 0.85f)) * (1 - MathF.Max(0, p) * 0.3f);
            float vy = Clamp(6.2f + MathF.Sin(p) * 8, 3.4f, 12);
            c.vel = new V3(lx * H, vy, lz * H); c.airCap = H + 0.3f; c.glideT = 0.18f;
            c.climbing = false; c.autoGrip = false; c.climbCd = 0.22f; c.jumpBuf = 0; c.wallJumpT = 1.8f; c.ground = false; c.climbBoostT = 0;
            c.yaw = MathF.Atan2(lx, lz); c.hasBounce = true; c.bounceX = lx; c.bounceZ = lz;
            Sfx("leap", c.pos); c.leapT = 0.5f;
            return true;
        }
    }
}
