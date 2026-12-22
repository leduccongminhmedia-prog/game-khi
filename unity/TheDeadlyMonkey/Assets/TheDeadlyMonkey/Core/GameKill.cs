// Đòn đánh: chém, tóm, các đòn kết liễu khi đang cầm khỉ, nhổ tay, gầm.
using System;
using static TDM.Core.MathX;

namespace TDM.Core
{
    public static class Kill { public const int None = 0, Crush = 1, Slam = 2, Throw = 3, Tear = 4; }

    public partial class Game
    {
        static readonly float[] KILL_T = { 0, 0.55f, 0.46f, 0.34f, 0.3f };

        Char NearHunter(Char c, float R)
        {
            Char best = null; float bd = R;
            foreach (var m in chars)
            {
                if (m == c || !m.monster || !m.alive || m.escaped || MathF.Abs(m.pos.y - c.pos.y) > 1.3f) continue;
                float d = Hyp2(m.pos.x - c.pos.x, m.pos.z - c.pos.z); if (d < bd) { bd = d; best = m; }
            }
            return best;
        }
        // bám tường mà bấm nhảy: bật mạnh ra xa để bay sang tường bên cạnh
        void WallBounce(Char c, V3 n, float mx, float mz, float mag)
        {
            float dx = n.x, dz = n.z;
            if (mag > 0.1f)
            {
                float along = mx * -n.z + mz * n.x, away = mx * n.x + mz * n.z;
                dx = n.x * (0.75f + MathF.Max(0, away) * 0.25f) + -n.z * along * 0.95f; dz = n.z * (0.75f + MathF.Max(0, away) * 0.25f) + n.x * along * 0.95f;
            }
            float l = Hyp2(dx, dz); if (l < 1e-6f) l = 1;
            float H = Tuning.WallBounceH * ArmsF(c, 0.7f, 0.85f);
            c.vel = new V3(dx / l * H, 8.4f, dz / l * H); c.airCap = H + 0.3f;
            c.climbing = false; c.autoGrip = false; c.climbCd = 0.28f; c.jumpBuf = 0; c.wallJumpT = 1.4f; c.ground = false;
            c.yaw = MathF.Atan2(dx, dz); c.hasBounce = true; c.bounceX = dx / l; c.bounceZ = dz / l;
            Sfx("leap", c.pos); c.leapT = 0.5f;
        }
        void Swing(Char c)
        {
            bool mon = c.monster;
            c.slashT = mon ? 0.5f : 0.32f; c.slashCd = mon ? 1.25f : 0.55f;
            if (mon) c.slashPend = 0.16f;
            bool blade = mon && Catalog.Blade(c.weap);
            var ws = mon ? Catalog.WSound(c.weap) : null; Sfx(ws != null ? "w_" + ws + "_atk" : blade ? "slash" : "swipe", c.pos); // bản 36: tiếng vung riêng của vũ khí mới
            Push(new Ev("swing") { id = c.id });
            if (!mon) CubPunch(c);
        }
        // khỉ đấm trúng quái đang cầm bạn mình: đủ số cú trong ít giây thì quái buông ra
        void CubPunch(Char c)
        {
            V3 a = Center(c), fw = Fwd(c);
            if (c.lv < Tuning.UnlockRescue) return; // bản 14: cứu bạn mở từ cấp 4
            foreach (var h in chars)
            {
                if (!IsHunter(h) || h.holding == null || h.holding.grabbedBy != h) continue;
                V3 hc = Center(h); float dx = hc.x - a.x, dz = hc.z - a.z, dy = hc.y - a.y, d = Hyp2(dx, dz);
                if (d > c.r + h.r + 0.9f || dy > 1.8f || dy < -1.6f) continue;
                if (d > 0.5f && (dx * fw.x + dz * fw.z) / d < 0.2f) continue;
                if (h.rescueT <= 0) h.rescueN = 0;
                h.rescueN++; h.rescueT = Tuning.RescueWin;
                Sfx("hit", hc); Push(new Ev("hit") { id = h.id });
                if (h.rescueN >= Tuning.RescueHits) Rescue(h, c);
                else if (c.isPlayer) Banner(c.id, "ĐẤM TIẾP! " + h.rescueN + "/" + Tuning.RescueHits);
                return;
            }
        }
        void Rescue(Char h, Char by)
        {
            var m = h.holding; if (m == null || m.grabbedBy != h) return;
            Release(m, false);
            h.rescueN = 0; h.rescueT = 0;
            h.stunT = MathF.Max(h.stunT, 0.9f); h.grabCd = MathF.Max(h.grabCd, 2.5f); h.lungeT = 0;
            m.invulnT = MathF.Max(m.invulnT, 2.2f);
            by.st.rescues++; m.st.rescued++;
            Sfx("rescue", m.pos); Sfx("stun", h.pos); Push(new Ev("stun") { id = h.id });
            Feed(by.name + " cứu " + m.name + " khỏi tay " + h.name + "!", "good");
            if (m.isPlayer) Banner(m.id, "ĐƯỢC " + by.name.ToUpperInvariant() + " CỨU! CHẠY NGAY");
            if (by.isPlayer) Banner(by.id, "BẠN ĐÃ CỨU " + m.name.ToUpperInvariant() + "!");
            if (h.isPlayer) Banner(h.id, "BỊ KHỈ ĐÁNH, TUỘT MẤT " + m.name.ToUpperInvariant());
        }
        void SlashHit(Char c)
        {
            if (!c.alive || !c.monster || c.stunT > 0) return;
            V3 a = Center(c), fw = Fwd(c);
            Char best = null; float bd = 1e9f;
            foreach (var m in chars)
            {
                if (!IsPrey(m) || m.traitor || m.hideIn >= 0 || m.invulnT > 0) continue;
                if (m.grabbedBy != null && !HeldByMate(m, c)) continue; // bản 27: khỉ đang nằm trong tay quái kia thì vẫn chém chết được
                V3 mc = Center(m); float dx = mc.x - a.x, dz = mc.z - a.z, dy = mc.y - a.y, d = Hyp2(dx, dz);
                if (d > c.r + m.r + 1.85f || dy > 2.7f || dy < -1.7f) continue;
                if (d > 0.8f && (dx * fw.x + dz * fw.z) / d < 0.4f) continue;
                if (!world.Los(Eye(c), mc)) continue;
                if (d < bd) { bd = d; best = m; }
            }
            if (best == null) return;
            var mm = best; c.st.catches++;
            if (mm.grabbedBy != null) { Detach(mm); if (mode == "nhiem") { c.holding = mm; mm.grabbedBy = c; Caught(mm, c); return; } }
            if (Jail(mm, c)) { c.ripT = 0.35f; Sfx("hitcub", c.pos); return; } // bản 49: lần đầu bị bắt thì vào lồng
            if (mm.gun != null) DropGun(mm);
            if (mode == "nhiem") { c.holding = mm; mm.grabbedBy = c; Caught(mm, c); return; }
            mm.alive = false; mm.riseT = rules49 ? RISE_T : 0; mm.carry = 0; c.ripT = 0.35f;
            var hs = Catalog.WSound(c.weap); Sfx(hs != null ? "w_" + hs + "_hit" : "hitcub", mm.pos); Sfx("split", mm.pos);
            Push(new Ev("shred") { id = mm.id, by = c.id, p = mm.pos, dir = fw });
            LeaveBody(mm, c, -1, mm.pos, fw);
            Feed(c.name + " chém nát " + mm.name + "!", "bad");
            if (mm.isPlayer) Banner(mm.id, "BẠN ĐÃ BỊ CHÉM NÁT");
            Push(new Ev("caught") { id = mm.id });
        }
        bool TryGrab(Char c, bool auto, bool dry = false)
        {
            V3 a = Center(c), fw = Fwd(c);
            Char best = null; float bd = 1e9f;
            foreach (var m in chars)
            {
                if (!IsPrey(m) || m.traitor || m.grabbedBy != null || m.hideIn >= 0 || m.invulnT > 0 || (Vuot && !InWater(m))) continue; // bản 43: Vượt nước chỉ tóm được khỉ dưới nước
                if (m.flipT > 0 && m.pos.y > c.pos.y + 1.1f) continue;
                V3 mc = Center(m); float dx = mc.x - a.x, dz = mc.z - a.z, dy = mc.y - a.y, d = Hyp2(dx, dz);
                float reach = (auto ? c.r + m.r + 0.5f : 2.05f + c.r) + ReachK(c);
                if (d > reach || dy > 2.5f || dy < -1.6f) continue;
                if (d > 0.9f && (dx * fw.x + dz * fw.z) / d < 0.35f) continue;
                if (!world.Los(Eye(c), mc)) continue;
                if (d < bd) { bd = d; best = m; }
            }
            // bản 27: hai quái chuyền khỉ cho nhau: không có khỉ rảnh trong tầm thì giật lấy khỉ đang nằm trong tay quái kia
            if (best == null && !auto && c.holding == null)
                foreach (var m in chars)
                {
                    if (!IsPrey(m) || !HeldByMate(m, c)) continue;
                    V3 mc = Center(m); float dx = mc.x - a.x, dz = mc.z - a.z, dy = mc.y - a.y, d = Hyp2(dx, dz);
                    if (d > 2.4f + c.r || dy > 2.5f || dy < -1.6f || (d > 0.9f && (dx * fw.x + dz * fw.z) / d < 0.2f)) continue;
                    if (dry) return true;
                    var giver = m.grabbedBy; Detach(m);
                    if (c.limb != 0) DropBody(c, false);
                    c.holding = m; c.hand2 = false; c.grabT = 0.6f; m.grabbedBy = c; c.grabCd = 0.9f; c.attackCd = c.isPlayer ? 0.3f : DiffFor(c).atk;
                    giver.grabCd = MathF.Max(giver.grabCd, 1.2f);
                    Push(new Ev("grabTry") { id = c.id }); Push(new Ev("grabbed") { id = m.id, by = c.id }); Sfx("grab", m.pos);
                    Feed(giver.name + " chuyền " + m.name + " cho " + c.name + ".", "bad");
                    return true;
                }
            if (dry) return best != null;
            if (!auto) { c.grabCd = best != null ? 0.9f : 0.55f; Push(new Ev("grabTry") { id = c.id }); }
            if (best == null) { if (!auto) Sfx("swipe", c.pos); return false; }
            if (c.limb != 0) DropBody(c, false); // bản 24: đang cầm xác mà tóm được khỉ thì bỏ xác xuống
            Push(new Ev("grabbed") { id = best.id, by = c.id });
            c.holding = best; c.hand2 = false; c.grabT = 0.6f; best.grabbedBy = c; best.health = 100; best.escapeBar = 0; best.climbing = false; best.mashAcc = 0;
            c.lungeT = 0; c.vel.x *= 0.2f; c.vel.z *= 0.2f; c.attackCd = c.isPlayer ? 0.3f : DiffFor(c).atk * Rng.F(0.9f, 1.2f); c.climbing = false;
            if (best.gun != null) DropGun(best);
            Sfx("grab", best.pos);
            Feed(c.name + " tóm được " + best.name + "!", "bad");
            // bản 43b: chữ "BỊ TÓM RỒI…" đã có sẵn giữa màn hình (Hud), không hiện thêm biểu ngữ trùng
            return true;
        }
        // cầm khỉ mà bấm chuột trái: chọn đòn theo góc nhìn lúc bấm (máy chủ cũng tính y hệt từ góc nhìn gửi lên).
        // Cúi hẳn xuống (qua PITCH_SLAM) = đập xuống sàn; ngẩng hẳn lên (qua PITCH_CRUSH) = bóp nát trên tay;
        // còn lại (góc nhìn bình thường, mặc định -0,25) = ném như bản 9: khỉ bay, chỉ chết khi đâm thẳng vào tường cao.
        // Hai ngưỡng cách xa góc mặc định nên không lỡ tay đập/bóp khi chỉ định ném.
        public const float THROW_RANGE = 14, WALL_ABOVE = 0.9f, PITCH_SLAM = -0.78f, PITCH_CRUSH = 0.42f;
        public static int PitchKill(float p) => p <= PITCH_SLAM ? Kill.Slam : p >= PITCH_CRUSH ? Kill.Crush : Kill.Throw;
        public int KillChoice(Char c)
        {
            if (c.bot) return c.ai.killPick == Kill.Throw ? Kill.Throw : c.ai.killPick == Kill.Crush ? Kill.Crush : c.ai.killPick == Kill.Tear && !opts.lowGore && mode != "nhiem" ? Kill.Tear : Kill.Slam;
            return c.inp.lookP.HasValue ? PitchKill(c.inp.lookP.Value) : Kill.Throw;
        }
        // khoảng cách tới tường theo hướng quay mặt (ngang ngực), dùng chung cho luật chơi và gợi ý trên màn hình
        public float WallAhead(Char c)
        {
            float yw = c.isPlayer && c.inp.lookYaw.HasValue ? c.inp.lookYaw.Value : c.yaw;
            var chest = new V3(c.pos.x, c.pos.y + c.r + c.h * 0.55f, c.pos.z);
            return world.RayHit(chest, new V3(MathF.Sin(yw), 0, MathF.Cos(yw)), THROW_RANGE);
        }
        void StartKill(Char c, int force = 0)
        {
            if (c.attackCd > 0 || c.killK != 0 || c.holding == null) return;
            var m = c.holding;
            if (mode == "nhiem") { c.attackCd = 1.2f; Push(new Ev("hit") { id = m.id }); Caught(m, c); return; }
            int k = force != 0 ? force : KillChoice(c);
            c.killK = k; c.killT = c.killD = KILL_T[k]; c.attackCd = 1.2f;
            if (k == Kill.Crush) Sfx("grab", m.pos);
            else if (k == Kill.Throw) Sfx("lunge", c.pos);
            else Sfx("swipe", c.pos);
        }
        void HoldKills(float dt)
        {
            foreach (var c in chars)
            {
                if (c.killK == 0) continue;
                var m = c.holding;
                if (!c.alive || m == null || m.grabbedBy != c) { c.killK = 0; c.killT = 0; continue; }
                c.killT -= dt; if (c.killT > 0) continue;
                int k = c.killK; c.killK = 0; c.killT = 0;
                if (k == Kill.Throw) { ThrowCub(c, m); continue; } // ném: chưa chết, chỉ chết khi đập vào tường
                m.health = 0; Push(new Ev("hit") { id = m.id });
                Caught(m, c, k);
            }
        }
        void LoseCarry(Char m)
        {
            if (m.carry == 0) return;
            if (m.isPlayer) Push(new Ev("feed") { to = m.id, text = "Mất " + m.carry + " chuối đang mang vì chưa kịp cất vào thùng.", cls = "bad" });
            m.carry = 0;
        }
        // ném khỉ: bay theo hướng nhìn. Chỉ đập vào tường (hay cửa đóng) mới chết;
        // rơi xuống sàn hay bay hết đà thì khỉ lăn lộn, choáng một chút rồi chạy tiếp.
        void ThrowCub(Char c, Char m)
        {
            c.holding = null; m.grabbedBy = null; c.hand2 = false;
            var I = c.inp;
            float yw = c.isPlayer && I.lookYaw.HasValue ? I.lookYaw.Value : c.yaw, pt = 0.06f; // ném gần như ngang để trúng bức tường trước mặt
            if (!c.isPlayer) yw = BotThrowYaw(c, yw);
            var dir = new V3(MathF.Sin(yw) * MathF.Cos(pt), MathF.Sin(pt), MathF.Cos(yw) * MathF.Cos(pt));
            // khỉ rời tay từ trước ngực quái (luôn ở phía trong, không lọt vào tường) để thấy rõ nó bay đi
            var chest = new V3(c.pos.x, c.pos.y + c.r + c.h * 0.55f, c.pos.z);
            V3 flat = new V3(dir.x, 0, dir.z); float fl = flat.Length; flat = fl > 1e-4f ? flat / fl : new V3(MathF.Sin(c.yaw), 0, MathF.Cos(c.yaw));
            float room = world.RayHit(chest, flat, c.r + 0.6f);
            float off = MathF.Max(0, MathF.Min(c.r + 0.25f, room - m.r - 0.05f));
            m.thrown = true; m.thrownBy = c.id; m.thrownT = 0; m.thrownD = 0;
            m.pos = new V3(chest.x + flat.x * off, chest.y - m.r - m.h * 0.5f, chest.z + flat.z * off);
            // tường sát trước mặt: ném chậm lại cho kịp thấy khỉ bay tới đập vào tường (ít nhất ~0.16 giây),
            // không thì khỉ nát ngay trên tay, nhìn như tan xác lúc vừa bấm
            float gap = world.RayHit(chest, flat, 6) - off - m.r;
            float v = Tuning.Throw.v, upK = 1;
            if (gap < v * 0.16f) { v = MathF.Max(5.5f, MathF.Max(0, gap) / 0.16f); upK = v / Tuning.Throw.v; }
            m.vel = dir * v; m.vel.y += Tuning.Throw.up * upK;
            m.climbing = false; m.ground = false; c.ripT = 0.5f;
            LoseCarry(m);
            if (m.gun != null) DropGun(m);
            Push(new Ev("throw") { id = m.id, by = c.id, dir = dir });
            Sfx("scream", m.pos); Sfx("whoosh", c.pos);
        }
        // máy ném: chọn hướng có bức tường trong tầm (gần hướng đang nhìn nhất)
        float BotThrowYaw(Char c, float yw)
        {
            var o = new V3(c.pos.x, c.pos.y + c.r + c.h * 0.55f, c.pos.z);
            float best = yw, bs = float.MaxValue;
            for (int i = 0; i < 16; i++)
            {
                float a = yw + i * MathF.PI / 8;
                float d = world.RayHit(o, new V3(MathF.Sin(a), 0, MathF.Cos(a)), 16);
                if (d < 4f || d >= 16) continue;
                float sc = MathF.Abs(AngD(yw, a)) * 4 + d * 0.15f;
                if (sc < bs) { bs = sc; best = a; }
            }
            return best;
        }
        // khỉ bay: mô phỏng vật lý thật cho thân khỉ (quả cầu bán kính r, trọng lực, nảy, trượt, ma sát),
        // quét va chạm liên tục với từng khối map nên không xuyên tường, không nổ giữa không trung.
        // Chỉ nát khi đập THẲNG vào MẶT một bức tường cao: góc tới đủ chính diện, điểm chạm nằm trên mặt tường
        // (không phải cạnh / đầu vách), tốc độ đập đủ mạnh. Sượt cạnh, đập thùng thấp, rơi xuống sàn: nảy ra, sống.
        public const float SPLAT_V = 6.5f, SPLAT_FACE = 0.45f, SPLAT_EDGE = 0.25f;
        void Flights(float dt)
        {
            foreach (var m in chars)
            {
                if (!m.thrown || !m.alive) continue;
                m.thrownT += dt;
                int sub = Math.Max(1, (int)MathF.Ceiling(m.vel.Length * dt / (m.r * 0.5f))); if (sub > 8) sub = 8;
                float h = dt / sub; bool done = false;
                for (int it = 0; it < sub && !done; it++) done = FlyStep(m, h);
                if (done || !m.thrown) continue;
                if (m.thrownT > Tuning.Throw.max) { V3 vd = m.vel; vd.y = 0; float L = vd.Length; Land(m, L > 1e-3f ? vd / L : Fwd(m)); continue; }
                m.yaw += dt * MathX.Clamp(m.vel.Length * 0.6f, 2, 10);
            }
        }
        // một bước con; trả về true nếu chuyến bay kết thúc (nát hoặc tiếp đất)
        bool FlyStep(Char m, float h)
        {
            m.vel.y -= 11 * h;
            V3 a = Center(m);
            float sp = m.vel.Length, st = sp * h; if (st < 1e-5f) { m.thrownT = MathF.Max(m.thrownT, Tuning.Throw.max + 1); return false; }
            V3 dir = m.vel / sp;
            if (!world.SweepSphere(a, dir, st, m.r, out var hit, out bool edge, out float top)) { m.pos += m.vel * h; m.thrownD += st; return false; }
            float go = MathF.Max(0, hit.dist - 0.01f);
            m.pos += dir * go; m.thrownD += go;
            V3 n = hit.n;
            float vn = m.vel.x * n.x + m.vel.y * n.y + m.vel.z * n.z; // < 0: đang lao vào mặt
            if (n.y > 0.6f)
            {
                // chạm sàn / nóc tủ: nảy nhẹ, trượt; chậm hẳn thì đứng dậy
                m.vel = new V3(m.vel.x * 0.72f, -vn * 0.28f, m.vel.z * 0.72f);
                if (MathF.Abs(vn) < 3.2f || m.thrownT > 0.25f && Hyp2(m.vel.x, m.vel.z) < 3) { V3 vd = new V3(m.vel.x, 0, m.vel.z); float L = vd.Length; Land(m, L > 1e-3f ? vd / L : Fwd(m)); return true; }
                return false;
            }
            if (n.y < -0.6f) { m.vel.y = -MathF.Abs(m.vel.y) * 0.3f; return false; } // đụng trần
            V3 nh = new V3(n.x, 0, n.z); float nl = nh.Length; if (nl > 1e-4f) nh /= nl;
            float hs = Hyp2(m.vel.x, m.vel.z);
            float head = hs > 1e-3f ? -(m.vel.x * nh.x + m.vel.z * nh.z) / hs : 0; // 1 = đập thẳng vào mặt
            bool tall = top >= Center(m).y + WALL_ABOVE;
            bool onFace = !edge && FaceRoom(hit, nh) >= SPLAT_EDGE;
            if (tall && onFace && head >= SPLAT_FACE && -vn >= SPLAT_V)
            {
                var by = m.thrownBy >= 0 && m.thrownBy < chars.Count ? chars[m.thrownBy] : m; m.thrown = false;
                V3 p = hit.point; p.y = MathX.Clamp(Center(m).y, 0.3f, top - 0.2f);
                SplatKill(m, by, p, -nh);
                return true;
            }
            // nảy ra (phản xạ có mất năng lượng), sượt cạnh thì trượt theo tường
            float e = tall && onFace ? 0.3f : 0.4f;
            m.vel -= n * ((1 + e) * vn);
            m.vel.x *= 0.8f; m.vel.z *= 0.8f; if (!tall) m.vel.y = MathF.Max(m.vel.y, 2f);
            m.pos += n * 0.02f;
            return false;
        }
        // khoảng trống ngang trên mặt tường quanh điểm chạm (tới mép trái/phải gần nhất)
        float FaceRoom(in RayHitInfo hit, V3 nh)
        {
            Box b = hit.box >= 0 ? world.boxes[hit.box] : default;
            if (hit.box < 0) return 1;
            V3 p = hit.point;
            if (MathF.Abs(nh.x) > MathF.Abs(nh.z)) return MathF.Min(p.z - b.min.z, b.max.z - p.z);
            return MathF.Min(p.x - b.min.x, b.max.x - p.x);
        }
        // khỉ bị ném mà không trúng tường: lăn ra sàn, choáng chốc lát rồi chạy được
        void Land(Char m, V3 dir)
        {
            m.thrown = false; m.thrownBy = -1;
            m.vel = new V3(dir.x * 4, 0, dir.z * 4); m.stunT = Tuning.Throw.stun; m.health = 100;
            Push(new Ev("land") { id = m.id, p = m.pos, dir = dir });
            Sfx("throwland", m.pos);
            if (m.isPlayer) Banner(m.id, "THOÁT CHẾT! CHẠY NGAY");
        }
        void SplatKill(Char m, Char by, V3 p, V3 dir)
        {
            if (by != m) by.st.catches++;
            if (Jail(m, by)) { Sfx("wallsplat", p); return; }
            m.alive = false; m.riseT = rules49 ? RISE_T : 0; m.vel = V3.Zero; m.health = 0;
            Push(new Ev("hit") { id = m.id });
            Sfx("wallsplat", p);
            Push(new Ev("splat") { id = m.id, by = by.id, p = p, dir = dir });
            LeaveBody(m, by, -2, p, dir);
            Feed(by.name + " ném " + m.name + " nát bét vào tường!", "bad");
            if (m.isPlayer) Banner(m.id, "BẠN BỊ NÉM NÁT VÀO TƯỜNG");
            Push(new Ev("caught") { id = m.id });
        }
        // quái tự buông khỉ đang cầm (bản 24: khỉ không bao giờ mất tay)
        void LetGo(Char c)
        {
            var m = c.holding; if (m == null || m.grabbedBy != c) return;
            Release(m, false);
            c.grabCd = MathF.Max(c.grabCd, 1.2f);
            Sfx("grab", m.pos);
            Feed(c.name + " thả " + m.name + " ra.", "good");
            if (m.isPlayer) Banner(m.id, "ĐƯỢC THẢ RA! CHẠY NGAY");
        }
        // bản 27: khỉ m đang nằm trong tay một quái khác (không phải c) và quái đó chưa ra đòn kết liễu
        bool HeldByMate(Char m, Char c) { var h = m.grabbedBy; return h != null && h != c && h.monster && h.alive && h.killK == 0; }
        // gỡ khỉ khỏi tay quái đang cầm (không văng ra, không được miễn đòn): dùng khi quái kia chém hoặc giật lấy
        void Detach(Char m)
        {
            var h = m.grabbedBy; if (h == null) return;
            h.holding = null; h.hand2 = false; h.killK = 0; h.killT = 0; m.grabbedBy = null;
            Push(new Ev("release") { id = m.id, by = h.id });
        }
        void Release(Char m, bool escaped)
        {
            var c = m.grabbedBy; if (c == null) return;
            c.holding = null; m.grabbedBy = null; c.hand2 = false; c.killK = 0; c.killT = 0; V3 fw = Fwd(c);
            Push(new Ev("release") { id = m.id, by = c.id });
            float want = c.r + m.r + 0.2f, hit = world.RayHit(Center(c), fw, want + m.r);
            float d = MathF.Max(0, MathF.Min(want, hit - m.r - 0.05f));
            m.pos = new V3(c.pos.x + fw.x * d, c.pos.y + 0.3f, c.pos.z + fw.z * d);
            m.vel = new V3(fw.x * 5, 4.5f, fw.z * 5); m.invulnT = escaped ? 2.4f : 1.6f;
            if (escaped)
            {
                m.st.freed++; c.stunT = MathF.Max(c.stunT, 1.1f);
                m.stamina = MathF.Min(m.stamina, 25); m.fearT = MathF.Max(m.fearT, 3.5f); // bản 24: thay cho mất tay: hụt hơi và choáng váng 3,5 giây (chạy chậm, không lướt)
                Sfx("free", m.pos);
                Feed(m.name + " thoát được!", "good");
                if (m.isPlayer) Banner(m.id, "THOÁT RỒI! CHẠY NGAY");
            }
        }
        // đặt khỉ vừa hoá quái cạnh quái nhưng không lọt vào tường
        void SafeSpot(Char by, Char m)
        {
            V3 bc = Center(by); float best = -1, bx = 0, bz = 0;
            for (int i = 0; i < 8; i++)
            {
                float a = i * PI / 4 + by.yaw;
                var dir = new V3(MathF.Sin(a), 0, MathF.Cos(a));
                float d = MathF.Min(world.RayHit(bc, dir, 3), world.RayHit(new V3(by.pos.x, by.pos.y + 0.25f, by.pos.z), dir, 3));
                if (d > best) { best = d; bx = dir.x; bz = dir.z; }
                if (d >= 2.5f) break;
            }
            float want = by.r + m.r + 0.25f, dd = MathF.Max(0, MathF.Min(want, best - m.r - 0.1f));
            m.pos = new V3(by.pos.x + bx * dd, by.pos.y + 0.2f, by.pos.z + bz * dd);
        }
        void Caught(Char m, Char by, int how = Kill.Tear)
        {
            by.holding = null; m.grabbedBy = null; by.st.catches++; by.hand2 = false;
            if (Jail(m, by)) { by.ripT = 0.6f; Sfx("grab", by.pos); return; }
            LoseCarry(m);
            if (m.gun != null) DropGun(m);
            if (mode == "nhiem")
            {
                m.monster = true; m.infected = true; m.r = 0.56f; m.h = 1.03f; m.health = 100; m.climbing = false; m.stamina = 100; m.arms = 2;
                SafeSpot(by, m); m.vel = new V3(0, 3, 0); m.invulnT = 0; m.stunT = 1.5f; m.lungeCd = 3; m.roarCd = 10;
                m.ai.path = null; m.ai.mode = "patrol"; m.ai.t = 0;
                Feed(by.name + " cắn " + m.name + ", " + m.name + " bị nhiễm và thành quái!", "bad"); Sfx("infect", m.pos); Sfx("bite", m.pos);
                if (m.isPlayer) Banner(m.id, "BẠN BỊ NHIỄM! GIỜ ĐI BẮT KHỈ");
                Push(new Ev("gore") { id = m.id, by = by.id });
            }
            else
            {
                m.alive = false; m.riseT = rules49 ? RISE_T : 0; V3 fw = Fwd(by);
                if (how == Kill.Crush)
                {
                    by.ripT = 0.6f; Sfx("crush", m.pos);
                    Push(new Ev("crush") { id = m.id, by = by.id, p = m.pos });
                    Feed(by.name + " bóp nát " + m.name + " trong tay!", "bad");
                    if (m.isPlayer) Banner(m.id, "BẠN BỊ BÓP NÁT");
                }
                else if (how == Kill.Slam)
                {
                    by.ripT = 0.6f; Sfx("floorsplat", m.pos); Sfx("crack", m.pos);
                    Push(new Ev("slam") { id = m.id, by = by.id, p = m.pos, dir = fw });
                    Feed(by.name + " đập " + m.name + " xuống sàn nát bấy!", "bad");
                    if (m.isPlayer) Banner(m.id, "BẠN BỊ ĐẬP NÁT XUỐNG SÀN");
                }
                else
                {
                    by.ripT = 1.1f; Sfx("rip", m.pos);
                    Push(new Ev("kill") { id = m.id, by = by.id, p = m.pos, right = new V3(fw.z, 0, -fw.x) });
                    Feed(by.name + " đã xé xác " + m.name + "!", "bad");
                    if (m.isPlayer) Banner(m.id, "BẠN ĐÃ BỊ XÉ XÁC");
                }
                LeaveBody(m, by, how, m.pos, fw);
            }
            Push(new Ev("caught") { id = m.id });
        }
        // gầm: khỉ trong 14 m (thấy được) hoặc 7 m (sau tường) hoảng sợ 2,5 giây: chạy chậm 35%, không lướt được,
        // bị lộ vị trí cho quái 4 giây; khỉ đang leo / trên cao rơi xuống; khỉ sát bên (5 m) choáng nửa giây.
        // Đổi lại quái phải đứng gầm, đi chậm hơn nửa trong 1,2 giây. Hồi chiêu 12 giây.
        void Roar(Char c)
        {
            c.roarCd = RoarCdOf(c); c.roarT = Tuning.RoarSelf; Sfx("roar", c.pos); Push(new Ev("roar") { id = c.id });
            V3 a = Eye(c); int n = 0, fell = 0;
            foreach (var m in chars)
            {
                if (!IsPrey(m) || m.traitor || m.grabbedBy != null || m.hideIn >= 0) continue;
                V3 b = Center(m); float d = V3.Dist(a, b); if (d > Tuning.RoarR) continue;
                bool los = world.Los(a, b);
                if (!los && d > Tuning.RoarRWall) continue;
                m.fearT = MathF.Max(m.fearT, Tuning.RoarFear); m.spotT = MathF.Max(m.spotT, Tuning.RoarSpot); n++;
                if (m.isPlayer) Banner(m.id, "QUÁI GẦM! BẠN HOẢNG SỢ, CHẠY CHẬM VÀ BỊ LỘ");
                Push(new Ev("fear") { id = m.id, by = c.id });
                bool high = m.climbing || m.pos.y - c.pos.y > 1.1f;
                float dx = m.pos.x - c.pos.x, dz = m.pos.z - c.pos.z, l = Hyp2(dx, dz); if (l < 1e-6f) l = 1;
                if (high && los && d < 10) { m.climbing = false; m.climbCd = 1.5f; m.stunT = 0.9f; m.vel = new V3(-dx / l * 3.5f, 2.5f, -dz / l * 3.5f); fell++; }
                else if (d < 5 && los) { m.stunT = MathF.Max(m.stunT, 0.6f); m.vel.x += dx / l * 3; m.vel.z += dz / l * 3; }
            }
            if (n > 0) Feed(c.name + " gầm lên: " + n + " khỉ hoảng sợ" + (fell > 0 ? ", " + fell + " khỉ rơi xuống" : "") + "!", "bad");
        }
    }
}
