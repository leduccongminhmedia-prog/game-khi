// Đòn đánh: chém, tóm, các đòn kết liễu khi đang cầm khỉ, nhổ tay, vỏ chuối, gầm.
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
            bool blade = mon && (c.weap == "saw" || c.weap == "cleaver");
            Sfx(blade ? "slash" : "swipe", c.pos);
            Push(new Ev("swing") { id = c.id });
            if (!mon) CubPunch(c);
        }
        // khỉ đấm trúng quái đang cầm bạn mình: đủ số cú trong ít giây thì quái buông ra
        void CubPunch(Char c)
        {
            V3 a = Center(c), fw = Fwd(c);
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
            Sfx("free", m.pos); Sfx("stun", h.pos); Push(new Ev("stun") { id = h.id });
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
                if (!IsPrey(m) || m.grabbedBy != null || m.invulnT > 0) continue;
                V3 mc = Center(m); float dx = mc.x - a.x, dz = mc.z - a.z, dy = mc.y - a.y, d = Hyp2(dx, dz);
                if (d > c.r + m.r + 1.45f || dy > 2.2f || dy < -1.7f) continue;
                if (d > 0.8f && (dx * fw.x + dz * fw.z) / d < 0.4f) continue;
                if (!world.Los(Eye(c), mc)) continue;
                if (d < bd) { bd = d; best = m; }
            }
            if (best == null) return;
            var mm = best; c.st.catches++;
            if (mm.gun != null) DropGun(mm);
            if (mode == "nhiem") { c.holding = mm; mm.grabbedBy = c; Caught(mm, c); return; }
            mm.alive = false; mm.carry = 0; c.ripT = 0.35f;
            Sfx("hitcub", mm.pos); Sfx("split", mm.pos);
            Push(new Ev("shred") { id = mm.id, by = c.id, p = mm.pos, dir = fw });
            Feed(c.name + " chém nát " + mm.name + "!", "bad");
            if (mm.isPlayer) Banner(mm.id, "BẠN ĐÃ BỊ CHÉM NÁT");
            Push(new Ev("caught") { id = mm.id });
        }
        // thả vỏ chuối ngay sau lưng; quái giẫm phải là trượt ngã
        void DropPeel(Char c)
        {
            V3 fw = Fwd(c);
            var p = new V3(c.pos.x - fw.x * (c.r + 0.35f), c.pos.y + 0.05f, c.pos.z - fw.z * (c.r + 0.35f));
            if (world.RayHit(Center(c), new V3(-fw.x, 0, -fw.z), c.r + 0.4f) < c.r + 0.35f) p = new V3(c.pos.x, c.pos.y + 0.05f, c.pos.z);
            var o = new V3(p.x, p.y + 0.4f, p.z); float dd = world.RayHit(o, V3.Down, 12); if (dd < 12) p.y = o.y - dd + 0.02f;
            c.peels--; c.peelRe = c.peels < Tuning.Peel.max ? c.peelRe : 0;
            var pe = new PeelItem { id = peelId++, p = p, by = c.id, life = Tuning.Peel.life, arm = 0.12f };
            peelsOut.Add(pe); Push(new Ev("peel") { id = pe.id, p = p }); Sfx("emote", c.pos);
            if (peelsOut.Count > 24) { var old = peelsOut[0]; peelsOut.RemoveAt(0); Push(new Ev("peelGone") { id = old.id }); }
        }
        void Peels(float dt)
        {
            if (peelsOut.Count == 0) return;
            var PL = Tuning.Peel;
            foreach (var pe in peelsOut)
            {
                pe.life -= dt; if (pe.arm > 0) pe.arm -= dt;
                if (pe.life <= 0 || pe.used || pe.arm > 0) continue;
                foreach (var h in chars)
                {
                    if (!IsHunter(h) || h.holding != null || h.stunImm > 0) continue;
                    float dx = h.pos.x - pe.p.x, dz = h.pos.z - pe.p.z, dy = h.pos.y - pe.p.y;
                    if (dx * dx + dz * dz > PL.r * PL.r || dy > 0.7f || dy < -0.5f) continue;
                    pe.used = true;
                    h.stunT = MathF.Max(h.stunT, PL.stun); h.stunImm = PL.imm; h.climbing = false; h.lungeT = 0;
                    float sp = Hyp2(h.vel.x, h.vel.z); if (sp < 1e-6f) sp = 1; h.vel = new V3(h.vel.x / sp * 4, 3.2f, h.vel.z / sp * 4);
                    Sfx("thud", h.pos); Push(new Ev("slip") { id = h.id, p = pe.p });
                    var by = pe.by >= 0 && pe.by < chars.Count ? chars[pe.by] : null; if (by != null) by.st.slips++;
                    Feed(h.name + " giẫm vỏ chuối" + (by != null ? " của " + by.name : "") + ", trượt ngã!", "good");
                    break;
                }
            }
            peelsOut.RemoveAll(pe => { bool keep = pe.life > 0 && !pe.used; if (!keep) Push(new Ev("peelGone") { id = pe.id }); return !keep; });
        }
        void TryGrab(Char c, bool auto)
        {
            V3 a = Center(c), fw = Fwd(c);
            Char best = null; float bd = 1e9f;
            foreach (var m in chars)
            {
                if (!IsPrey(m) || m.grabbedBy != null || m.invulnT > 0) continue;
                if (m.flipT > 0 && m.pos.y > c.pos.y + 1.1f) continue;
                V3 mc = Center(m); float dx = mc.x - a.x, dz = mc.z - a.z, dy = mc.y - a.y, d = Hyp2(dx, dz);
                float reach = auto ? c.r + m.r + 0.45f : 1.55f + c.r;
                if (d > reach || dy > 2.5f || dy < -1.6f) continue;
                if (d > 0.9f && (dx * fw.x + dz * fw.z) / d < 0.35f) continue;
                if (!world.Los(Eye(c), mc)) continue;
                if (d < bd) { bd = d; best = m; }
            }
            if (!auto) c.grabCd = best != null ? 0.9f : 0.55f;
            if (best == null) { if (!auto) Sfx("swipe", c.pos); return; }
            c.holding = best; c.hand2 = false; c.grabT = 0.6f; best.grabbedBy = c; best.health = 100; best.escapeBar = 0; best.climbing = false; best.mashAcc = 0;
            c.lungeT = 0; c.vel.x *= 0.2f; c.vel.z *= 0.2f; c.attackCd = c.isPlayer ? 0.3f : DiffFor(c).atk * Rng.F(0.9f, 1.2f); c.climbing = false;
            if (best.gun != null) DropGun(best);
            Sfx("grab", best.pos);
            Feed(c.name + " tóm được " + best.name + "!", "bad");
            if (best.isPlayer) Banner(best.id, "BỊ TÓM RỒI, KHÔNG THOÁT ĐƯỢC NỮA!");
        }
        // cầm 2 tay: xé đôi. Cầm 1 tay: tự chọn theo hướng đang quay mặt, không cần ngẩng hay cúi —
        // trước mặt có tường trong tầm ném thì ném nát vào tường, không có thì đập xuống sàn.
        public const float THROW_RANGE = 14, WALL_ABOVE = 0.9f;
        public int KillChoice(Char c)
        {
            if (c.bot) return c.hand2 ? Kill.Tear : c.ai.killPick == Kill.Throw ? Kill.Throw : Kill.Slam;
            // người chơi cầm một tay: luôn ném theo hướng đang quay mặt. Trước đây không có tường trong 14 m
            // thì chuyển sang đập xuống đất ngay tại chỗ, nhìn như khỉ chết ngay khi vừa rời tay.
            return Kill.Throw;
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
        void Flights(float dt)
        {
            foreach (var m in chars)
            {
                if (!m.thrown || !m.alive) continue;
                m.thrownT += dt;
                m.vel.y -= 11 * dt;
                V3 a = Center(m);
                float sp = m.vel.Length, st = sp * dt;
                V3 dir = m.vel / (sp > 1e-6f ? sp : 1);
                float d = world.RayHitN(a, dir, st + m.r, out V3 n, out float top);
                if (d < st + m.r)
                {
                    float go = MathF.Max(0, d - m.r * 0.6f);
                    m.pos += dir * MathF.Min(go, st); m.thrownD += MathF.Min(go, st);
                    if (n.y > 0.6f) { Land(m, dir); continue; }                       // rơi xuống sàn / nóc tủ: sống
                    if (n.y < -0.6f) { m.vel.y = -MathF.Abs(m.vel.y) * 0.3f; continue; } // đụng trần: rơi xuống
                    // chỉ tường thật (cao hơn hẳn người khỉ) mới làm khỉ nát; thùng, kệ thấp: nảy ra rồi rơi xuống sống
                    if (top < Center(m).y + WALL_ABOVE)
                    {
                        float vn = m.vel.x * n.x + m.vel.z * n.z;
                        m.vel = new V3((m.vel.x - 2 * vn * n.x) * 0.35f, MathF.Max(m.vel.y, 2.5f), (m.vel.z - 2 * vn * n.z) * 0.35f);
                        m.pos += new V3(n.x, 0, n.z) * 0.05f;
                        continue;
                    }
                    var by = m.thrownBy >= 0 && m.thrownBy < chars.Count ? chars[m.thrownBy] : m; m.thrown = false;
                    var p = m.pos + dir * m.r; p.y = m.pos.y + m.r + m.h * 0.5f;
                    SplatKill(m, by, p, n.Length > 0.5f ? -n : dir);
                    continue;
                }
                if (m.thrownT > Tuning.Throw.max) { Land(m, dir); continue; }
                m.pos += m.vel * dt; m.thrownD += st;
                m.yaw += dt * 9;
            }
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
            m.alive = false; m.vel = V3.Zero; m.health = 0; if (by != m) by.st.catches++;
            Push(new Ev("hit") { id = m.id });
            Sfx("wallsplat", p);
            Push(new Ev("splat") { id = m.id, by = by.id, p = p, dir = dir });
            Feed(by.name + " ném " + m.name + " nát bét vào tường!", "bad");
            if (m.isPlayer) Banner(m.id, "BẠN BỊ NÉM NÁT VÀO TƯỜNG");
            Push(new Ev("caught") { id = m.id });
        }
        // G: nhổ một tay khỉ đang cầm (tay trái trước). Quái cầm luôn cánh tay đó thay vũ khí.
        void RipArm(Char c)
        {
            var m = c.holding; if (m == null || c.ripCd > 0) return;
            c.ripCd = 0.7f;
            if (m.arms <= 0) { if (c.isPlayer) Banner(c.id, "KHỈ NÀY HẾT TAY ĐỂ NHỔ RỒI"); return; }
            m.arms--; c.limb = m.id + 1;
            string side = m.arms == 1 ? "L" : "R";
            Sfx("armrip", m.pos);
            Push(new Ev("limb") { id = m.id, by = c.id, side = side });
            Feed(c.name + " nhổ phăng " + (side == "L" ? "tay trái" : "tay phải") + " của " + m.name + "!", "bad");
            if (m.isPlayer) Banner(m.id, side == "L" ? "BỊ NHỔ MẤT TAY TRÁI" : "BỊ NHỔ MẤT CẢ HAI TAY");
        }
        void DropLimb(Char c)
        {
            c.limb = 0;
            Push(new Ev("limbDrop") { by = c.id });
            Sfx("thump", c.pos);
        }
        // quái tự buông khỉ đang cầm. Khỉ đã bị nhổ tay thì sống tiếp với số tay còn lại (chạy, leo chậm hơn).
        void LetGo(Char c)
        {
            var m = c.holding; if (m == null || m.grabbedBy != c) return;
            Release(m, false);
            c.grabCd = MathF.Max(c.grabCd, 1.2f);
            Sfx("grab", m.pos);
            Push(new Ev("armlost") { id = m.id });
            string arms = m.arms == 2 ? "" : m.arms == 1 ? " (còn một tay)" : " (không còn tay)";
            Feed(c.name + " thả " + m.name + " ra" + arms + ".", "good");
            if (m.isPlayer) Banner(m.id, m.arms == 2 ? "ĐƯỢC THẢ RA! CHẠY NGAY" : m.arms == 1 ? "ĐƯỢC THẢ RA, CÒN MỘT TAY: CHẠY CHẬM HƠN" : "ĐƯỢC THẢ RA, HẾT TAY: CHẠY CHẬM, KHÔNG LEO ĐƯỢC");
        }
        void Release(Char m, bool escaped)
        {
            var c = m.grabbedBy; if (c == null) return;
            c.holding = null; m.grabbedBy = null; c.hand2 = false; c.killK = 0; c.killT = 0; V3 fw = Fwd(c);
            float want = c.r + m.r + 0.2f, hit = world.RayHit(Center(c), fw, want + m.r);
            float d = MathF.Max(0, MathF.Min(want, hit - m.r - 0.05f));
            m.pos = new V3(c.pos.x + fw.x * d, c.pos.y + 0.3f, c.pos.z + fw.z * d);
            m.vel = new V3(fw.x * 5, 4.5f, fw.z * 5); m.invulnT = escaped ? 2.4f : 1.6f;
            if (escaped)
            {
                m.arms = Math.Max(0, m.arms - 1); m.st.freed++; c.stunT = MathF.Max(c.stunT, 1.1f);
                Sfx("free", m.pos);
                Feed(m.name + " thoát được! " + (m.arms == 1 ? "Mất tay trái!" : "Mất cả hai tay!"), "good");
                Push(new Ev("armlost") { id = m.id });
                if (m.isPlayer) Banner(m.id, m.arms == 1 ? "THOÁT! MẤT TAY TRÁI" : "THOÁT! HẾT TAY RỒI");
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
            LoseCarry(m);
            if (m.gun != null) DropGun(m);
            if (mode == "nhiem")
            {
                m.monster = true; m.infected = true; m.r = 0.42f; m.h = 0.75f; m.health = 100; m.climbing = false; m.stamina = 100; m.arms = 2;
                SafeSpot(by, m); m.vel = new V3(0, 3, 0); m.invulnT = 0; m.stunT = 1.5f; m.lungeCd = 3; m.roarCd = 10;
                m.ai.path = null; m.ai.mode = "patrol"; m.ai.t = 0;
                Feed(by.name + " cắn " + m.name + ", " + m.name + " bị nhiễm và thành quái!", "bad"); Sfx("infect", m.pos); Sfx("bite", m.pos);
                if (m.isPlayer) Banner(m.id, "BẠN BỊ NHIỄM! GIỜ ĐI BẮT KHỈ");
                Push(new Ev("gore") { id = m.id, by = by.id });
            }
            else
            {
                m.alive = false; V3 fw = Fwd(by);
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
            }
            Push(new Ev("caught") { id = m.id });
        }
        void Roar(Char c)
        {
            c.roarCd = c.isPlayer ? 12 : 14; Sfx("roar", c.pos); Push(new Ev("roar") { id = c.id });
            V3 a = Eye(c); int n = 0;
            foreach (var m in chars)
            {
                if (!IsPrey(m) || m.grabbedBy != null) continue;
                V3 b = Center(m); float d = V3.Dist(a, b); if (d > 8) continue;
                if (!world.Los(a, b)) continue;
                bool high = m.climbing || m.pos.y - c.pos.y > 1.1f;
                float dx = m.pos.x - c.pos.x, dz = m.pos.z - c.pos.z, l = Hyp2(dx, dz); if (l < 1e-6f) l = 1;
                if (high) { m.climbing = false; m.climbCd = 1.5f; m.stunT = 0.9f; m.vel = new V3(-dx / l * 3.5f, 2.5f, -dz / l * 3.5f); n++; }
                else if (d < 5) { m.stunT = 0.5f; m.vel.x += dx / l * 3; m.vel.z += dz / l * 3; n++; }
            }
            if (n > 0) Feed(c.name + " gầm lên, khỉ trên cao rơi xuống!", "bad");
        }
    }
}
