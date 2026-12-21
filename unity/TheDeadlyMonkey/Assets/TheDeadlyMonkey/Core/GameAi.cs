// Trí khôn bot: tìm đường, khỉ chạy trốn / nhặt đồ / sửa trạm, quái nhìn - nghe - đuổi - tuần tra.
using System;
using System.Collections.Generic;
using System.Linq;
using static TDM.Core.MathX;

namespace TDM.Core
{
    public partial class Game
    {
        Agent AgentOf(Char c) => c.monster ? Agent.Monster : c.arms > 0 ? Agent.Monkey : Agent.MonkeyNoArm;

        bool GoTo(Char c, int node, string md)
        {
            var nav = world.nav; int s = nav.Nearest(c.pos.WithY(c.pos.y + 0.4f), 4);
            bool far = md == "exit";
            if (s < 0 || node < 0 || (!far && c.ai.bad.TryGetValue(node, out float bt) && bt > t)) { c.ai.path = null; return false; }
            if (pathIt > 7000) return true;
            // bản 47: quái tìm đường tới chỗ nó không đi tới được (khỉ trên gờ cao...) thì A* duyệt hết 36 000 ô (~25 ms, giật hình): xem vùng đi tới trước
            var rch = c.ai.reach; if (!far && c.monster && rch != null && rch.Length == nav.N && rch[node] == 0 && rch[s] != 0) { c.ai.bad[node] = t + 4; c.ai.path = null; return false; }
            if (far) { if (farStep == t) { c.ai.path = null; return false; } farStep = t; }
            // bản 48: đi tuần trên map lớn (Noel): tìm đường chia ra nhiều nhịp, quái đứng chờ một chút (≤ 0,2 giây) thay vì cả game khựng lại
            if (md == "patrol" && nav.N > 30000)
            {
                pjob ??= nav.NewJob();
                if (pjob.running && pjob.owner == c && pjob.goal == node) return true; // vẫn đang tìm tới đúng chỗ này
                if (pjob.running && pjob.owner != c)
                {
                    // quái thứ hai: tìm luôn trong nhịp này nhưng giới hạn ít ô hơn
                    var p2 = nav.FindPath(s, node, AgentOf(c), 9000, 1.6f); pathIt += nav.lastIters;
                    if (p2 == null) c.ai.bad[node] = t + 4;
                    var a2 = c.ai; a2.path = p2; a2.pi = 0; a2.mode = md; a2.goal = node; a2.stuckT = 0; a2.lastP = c.pos; a2.chkT = 0; a2.pk = -1;
                    return p2 != null;
                }
                nav.StartJob(pjob, s, node, AgentOf(c), 36000, 1.6f); pjob.owner = c;
                var aj = c.ai; aj.path = null; aj.mode = md; aj.goal = node; aj.stuckT = 0; aj.lastP = c.pos; aj.chkT = 0; aj.pk = -1;
                return true;
            }
            var p = nav.FindPath(s, node, AgentOf(c), far ? 60000 : nav.N > 80000 ? 36000 : 14000, far ? 1.9f : md == "chase" ? 1 : 1.6f); // bản 47: ngoài lúc đuổi khỉ, tìm đường kiểu "tham" (A* nặng 1,6): ít ô hơn nhiều, đường gần như nhau // bản 31: map Kho Chứa hành lang dài, đường vòng xa cần tìm sâu hơn
            pathIt += nav.lastIters;
            if (p == null && !far) c.ai.bad[node] = t + 4;
            var ai = c.ai;
            ai.path = p; ai.pi = 0; ai.mode = md; ai.goal = node; ai.stuckT = 0; ai.lastP = c.pos; ai.chkT = 0; ai.pk = -1;
            return p != null;
        }
        Nav.PathJob pjob;
        void StepPatrolJob()
        {
            if (pjob == null || !pjob.running) return;
            if (!world.nav.StepJob(pjob, 2000)) return;
            pathIt += pjob.it;
            var c = pjob.owner as Char; pjob.owner = null; if (c == null || c.ai == null) return;
            var ai = c.ai;
            if (!c.alive || ai.mode != "patrol" || ai.goal != pjob.goal || ai.path != null) return; // đã đổi ý (đang đuổi khỉ...): bỏ kết quả
            if (pjob.result == null) { ai.bad[pjob.goal] = t + 4; return; }
            ai.path = pjob.result; ai.pi = 0; ai.stuckT = 0; ai.lastP = c.pos; ai.chkT = 0; ai.pk = -1;
        }
        bool Follow(Char c, float dt, bool sprint)
        {
            var I = c.inp; var ai = c.ai; var nav = world.nav;
            if (ai.path == null) return false;
            int k = ai.path[ai.pi];
            for (; ; )
            {
                float dx = nav.X[k] - c.pos.x, dz = nav.Z[k] - c.pos.z, dy = nav.Y[k] - c.pos.y;
                float d = Hyp2(dx, dz);
                if ((d < 0.55f && dy < 0.7f && dy > -1.5f) || (d < 1.0f && ai.pi < ai.path.Count - 1 && MathF.Abs(dy) < 0.5f && c.ground))
                {
                    ai.pi++; if (ai.pi >= ai.path.Count) { ai.path = null; return false; }
                    k = ai.path[ai.pi]; continue;
                }
                break;
            }
            int tk = k;
            for (int q = ai.pi + 1; q < Math.Min(ai.path.Count, ai.pi + 4); q++) { int kk = ai.path[q]; if (MathF.Abs(nav.Y[kk] - nav.Y[k]) > 0.4f) break; tk = kk; }
            float ix = nav.X[tk] - c.pos.x, iz = nav.Z[tk] - c.pos.z; float l = Hyp2(ix, iz); if (l < 1e-6f) l = 1; ix /= l; iz /= l;
            float sx = 0, sz = 0;
            foreach (var o in chars)
            {
                if (o == c || !o.alive || o.escaped || o.grabbedBy != null) continue;
                if (c.monster != o.monster) continue;
                float dx = c.pos.x - o.pos.x, dz = c.pos.z - o.pos.z, d = Hyp2(dx, dz), R = c.r + o.r + 0.6f;
                if (d < R && d > 1e-3f && MathF.Abs(c.pos.y - o.pos.y) < 1.5f) { float w = (R - d) / R; sx += dx / d * w; sz += dz / d * w; }
            }
            I.x = ix + sx * 1.4f; I.z = iz + sz * 1.4f;
            float nl = Hyp2(I.x, I.z); if (nl < 1e-6f) nl = 1; I.x /= nl; I.z /= nl;
            I.sprint = sprint;
            I.climb = nav.Y[k] - c.pos.y > 0.45f;
            if (I.climb && c.hasWall && Hyp2(nav.X[k] - c.pos.x, nav.Z[k] - c.pos.z) < 1.2f) { I.x = -c.wallN.x; I.z = -c.wallN.z; }
            float dk = Hyp2(nav.X[k] - c.pos.x, nav.Z[k] - c.pos.z) + MathF.Abs(nav.Y[k] - c.pos.y) * 0.7f;
            if (ai.pk != k || dk < ai.pBest - 0.3f) { ai.pk = k; ai.pBest = dk; ai.pT = 0; }
            else ai.pT += dt;
            if (ai.pT > 1.1f && c.ground && !c.climbing && ai.pT % 1 < dt * 1.5f) I.jump = true;
            if (ai.pT > 3.2f)
            {
                ai.bad[ai.goal] = t + 25; ai.path = null; ai.t = 0; ai.pT = 0; ai.pk = -1; c.climbing = false; c.climbCd = 0.6f;
                ai.fails++;
                if (ai.fails >= 3)
                {
                    ai.fails = 0; int kk = nav.Nearest(c.pos.WithY(c.pos.y + 0.4f), 3);
                    if (kk >= 0) { c.pos = new V3(nav.X[kk], nav.Y[kk] + 0.05f, nav.Z[kk]); c.vel = V3.Zero; }
                }
            }
            if (ai.pT == 0 && dk < 0.6f) ai.fails = 0;
            return true;
        }

        // ---------------- khỉ bot
        void AiMonkey(Char c, float dt)
        {
            var I = c.inp; var ai = c.ai; var P = DiffFor(c);
            I.use = false; I.x = I.z = 0; I.sprint = false;
            if (c.grabbedBy != null) return;
            ai.t -= dt;
            if (ai.t <= 0 && thinks < 1) { thinks++; ai.t = P.think * Rng.F(0.8f, 1.2f); ThinkMonkey(c, P); } // bản 47: mỗi nhịp chỉ 1 khỉ máy suy tính (trước 2): bớt giật khung
            if (ai.mode == "rescue")
            {
                var h = ai.target; ai.rescueT -= dt;
                if (h == null || !IsHunter(h) || h.holding == null || ai.rescueT <= 0) { ai.mode = "idle"; ai.idleT = 0; ai.target = null; ai.noRescueT = t + 8; }
                else
                {
                    float dx = h.pos.x - c.pos.x, dz = h.pos.z - c.pos.z, d = Hyp2(dx, dz);
                    c.yaw += AngD(c.yaw, MathF.Atan2(dx, dz)) * MathF.Min(1, 12 * dt);
                    if (d < h.r + c.r + 0.75f) { if (c.slashCd <= 0) I.slash = true; }
                    else if (d > 1e-4f) { I.x = dx / d; I.z = dz / d; I.sprint = c.stamina > 10; I.climb = h.pos.y - c.pos.y > 0.6f; }
                    return;
                }
            }
            if (ai.mode == "shoot" && ai.target != null)
            {
                var h = ai.target;
                V3 hc = Center(h); float dx = hc.x - c.pos.x, dz = hc.z - c.pos.z;
                c.yaw += AngD(c.yaw, MathF.Atan2(dx, dz)) * MathF.Min(1, 10 * dt);
                float d = Hyp2(dx, dz);
                if (d < 6 && d > 1e-4f) { I.x = -dx / d + -dz / d * 0.4f * ai.strafe; I.z = -dz / d + dx / d * 0.4f * ai.strafe; }
                ai.fireT -= dt;
                if (ai.fireT <= 0 && MathF.Abs(AngD(c.yaw, MathF.Atan2(dx, dz))) < 0.3f && c.gun != null)
                {
                    ai.fireT = Rng.F(1.2f, 1.8f);
                    var o = new V3(c.pos.x, c.pos.y + c.r + c.h + 0.15f, c.pos.z);
                    var dir = (hc - o).Normalized;
                    float e = P.aim; dir.x += Rng.F(-e, e); dir.y += Rng.F(-e, e) * 0.6f; dir.z += Rng.F(-e, e);
                    I.fire = true; I.aim = dir.Normalized;
                }
                return;
            }
            bool sprint = ai.mode == "flee" || ai.mode == "exit" || (ai.mode == "gun" && c.stamina > 60);
            bool moving = Follow(c, dt, sprint && c.stamina > 8 && !c.tired);
            if (moving) BotSwingJump(c);
            // lướt né khi quái sát nút
            if (c.ground && !c.climbing && c.dashCd <= 0)
            {
                Char th = null; float td = 1e9f;
                foreach (var h in chars) { if (!IsHunter(h) || h.stunT > 0) continue; float d = Hyp2(h.pos.x - c.pos.x, h.pos.z - c.pos.z); if (d < td && MathF.Abs(h.pos.y - c.pos.y) < 1.5f) { td = d; th = h; } }
                if (th != null)
                {
                    float qx = th.pos.x - c.pos.x, qz = th.pos.z - c.pos.z, ml = Hyp2(I.x, I.z); if (ml < 1e-6f) ml = 1;
                    bool behind = (qx * I.x + qz * I.z) / (ml * (td > 0 ? td : 1)) < -0.3f;
                    if (td < 3.2f && c.dashCd <= 0 && Rng.F() < dt * (3 - P.react * 4))
                    {
                        if (ml < 0.1f || !behind) { I.x = -qz; I.z = qx; if (Rng.F() < 0.5f) { I.x = -I.x; I.z = -I.z; } }
                        I.lunge = true;
                    }
                }
            }
            if (!moving)
            {
                if (ai.mode == "task" && ai.task != null && !ai.task.done)
                {
                    var s = ai.task; float d = Hyp2(c.pos.x - s.p.x, c.pos.z - s.p.z);
                    if (d < 1.7f) { I.use = true; c.yaw += AngD(c.yaw, MathF.Atan2(s.p.x - c.pos.x, s.p.z - c.pos.z)) * 0.2f; }
                    else { I.x = (s.p.x - c.pos.x) / d; I.z = (s.p.z - c.pos.z) / d; }
                }
                else if (ai.mode == "cage" && CanFree(c)) { }
                else if (ai.mode != "idle") { ai.mode = "idle"; ai.idleT = Rng.F(1, 4); }
                else if (c.ground && c.emoteT <= 0 && Rng.F() < dt * 0.06f) I.emote = true;
            }
            if (ai.mode == "gun") I.use = true;
            Bot49(c);
        }
        (Char th, float td, bool vis) ThreatInfo(Char c, Diff P)
        {
            Char th = null; float td = 1e9f; bool vis = false;
            V3 a = Eye(c);
            foreach (var h in chars)
            {
                if (!IsHunter(h)) continue;
                if (!h.infected && releaseT > 1.5f) continue;
                float d = V3.Dist(h.pos, c.pos);
                if (d < td) { bool v = d < P.flee + 6 && world.Los(a, Eye(h)); if (d < 6 || v) { td = d; th = h; vis = v; } }
            }
            return (th, td, vis);
        }
        void ThinkMonkey(Char c, Diff P)
        {
            var ai = c.ai; var nav = world.nav;
            var (th, td, vis) = ThreatInfo(c, P);
            int node = nav.Nearest(c.pos.WithY(c.pos.y + 0.4f), 4);
            if (c.gun != null && th != null && vis && td < 9 && th.stunT <= 0 && (th.stunImm <= 0 || th.holding != null) && td < 7.5f && th.lungeT <= 0) { ai.mode = "shoot"; ai.target = th; ai.path = null; return; }
            if (ai.mode == "rescue" && ai.target != null && ai.target.holding != null) return;
            // cứu bạn: quái đang cầm khỉ ở gần, không có quái khác sát bên thì lao vào đấm (khoảng một nửa số khỉ dám làm)
            if (th != null && th.holding != null && th.holding.grabbedBy == th && td < 12 && c.arms > 0 && t > ai.noRescueT && !c.traitor && MathF.Abs(th.pos.y - c.pos.y) < 1.8f
                && ((c.id + (int)(t / 10)) % 2 == 0 || P.react < 0.2f) && !chars.Any(o => o != th && IsHunter(o) && o.holding == null && V3.Dist(o.pos, th.pos) < 6))
            { ai.mode = "rescue"; ai.target = th; ai.path = null; ai.rescueT = 7; return; }
            if (ai.mode == "shoot") ai.mode = "idle";
            bool safeHere = node >= 0 && reachUnion[node] == 0 && nav.Y[node] > 1;
            bool danger = th != null && th.stunT <= 0 && (td < 5.5f || (vis && td < P.flee));
            if (danger && !(safeHere && td > 4 && th.roarCd > 2))
            {
                if (ai.mode != "flee" || ai.path == null || (++ai.fleeT) > 3) { ai.fleeT = 0; ChooseFlee(c, th, node); }
                return;
            }
            if (Think49(c, th, td)) return; // bản 49: cứu bạn trong lồng, nhặt quà
            if (Think26(c, th, td)) return; // bản 26: thang máy, nắp cống, thẻ thang máy
            if (exitsOpen && !c.traitor)
            {
                if (ai.mode != "exit" || ai.path == null)
                {
                    int best = -1; float bd = 1e9f;
                    foreach (var e in OpenExitList())
                    {
                        int k = nav.Nearest(new V3(e.p.x + e.outDir.x * 2.4f, e.p.y + 0.4f, e.p.z + e.outDir.z * 2.4f), 3); if (k < 0) continue;
                        float d = Hyp2(nav.X[k] - c.pos.x, nav.Z[k] - c.pos.z); if (d < bd) { bd = d; best = k; }
                    }
                    if (best >= 0) GoTo(c, best, "exit");
                }
                return;
            }
            if (ai.mode == "flee" && ai.path != null) return;
            if (mode == "thoat" && powered && !exitsOpen)
            {
                if (keyBy == c)
                {
                    if (ai.mode == "keygo" && ai.path != null) return;
                    int best = -1; float bd = 1e9f;
                    foreach (var e in world.markers.exit)
                    {
                        int k = nav.Nearest(new V3(e.p.x - e.outDir.x * 1.5f, e.p.y + 0.4f, e.p.z - e.outDir.z * 1.5f), 3); if (k < 0) continue;
                        float d = Hyp2(nav.X[k] - c.pos.x, nav.Z[k] - c.pos.z); if (d < bd) { bd = d; best = k; }
                    }
                    if (best >= 0 && GoTo(c, best, "keygo")) return;
                }
                else if (keyOn)
                {
                    // hai khỉ gần chìa nhất đi nhặt
                    int closer = chars.Count(o => o != c && IsPrey(o) && o.grabbedBy == null && Hyp2(o.pos.x - keyP.x, o.pos.z - keyP.z) < Hyp2(c.pos.x - keyP.x, c.pos.z - keyP.z));
                    if (closer < 2)
                    {
                        if (ai.mode == "key" && ai.path != null) return;
                        if (GoTo(c, nav.Nearest(keyP.WithY(keyP.y + 0.4f), 3), "key")) return;
                    }
                }
            }
            if (ai.mode == "idle" && ai.idleT > 0) { ai.idleT -= P.think; if (safeHere && Rng.F() < 0.9f) return; if (ai.idleT > 0) return; }
            if (mode == "thoat" || (mode == "song" && !exitsOpen))
            {
                var open = tasks.Where(s => !s.done).ToList();
                if (open.Count > 0 && (mode == "thoat" || (c.id % 3 != 0 && th == null))) // bản 14: cầu dao là mục tiêu chính của Sống sót
                {
                    if (ai.mode == "task" && ai.task != null && !ai.task.done && (ai.path != null || Hyp2(c.pos.x - ai.task.p.x, c.pos.z - ai.task.p.z) < 2)) return;
                    TaskStation best = null; float bs = 1e9f;
                    foreach (var s in open)
                    {
                        int busy = chars.Count(o => o != c && IsPrey(o) && o.ai.task == s && o.ai.mode == "task");
                        float sc = Hyp2(s.p.x - c.pos.x, s.p.z - c.pos.z) + busy * 12 + (V3.Dist(s.p, chars[0].pos) < 10 ? 25 : 0);
                        if (sc < bs) { bs = sc; best = s; }
                    }
                    if (best != null && (Rng.F() < 0.8f || c.gun == null)) { ai.task = best; int k = nav.Nearest(best.p.WithY(best.p.y + 0.4f), 3); if (GoTo(c, k, "task")) return; }
                }
            }
            if (c.gun == null)
            {
                Pickup best = null; float bd = 22;
                foreach (var p in pickups) if (p.on && p.kind == 0) { float d = V3.Dist(p.p, c.pos); if (d < bd && !chars.Any(o => o != c && o.ai.gunP == p && IsPrey(o))) { bd = d; best = p; } }
                if (best != null) { ai.gunP = best; if (ai.mode == "gun" && ai.path != null) return; if (GoTo(c, nav.Nearest(best.p.WithY(best.p.y + 0.4f), 3), "gun")) return; }
            }
            if (ai.mode == "gun" && ai.path != null) return;
            // bản 13: bot khỉ đi nhặt vật phẩm gần (đèn pin, bom khói; băng gạc khi mệt)
            if (c.item == 0 && th == null)
            {
                if (ai.mode == "item" && ai.path != null) return;
                Pickup bi = null; float bd2 = 18;
                foreach (var p in pickups) if (p.on && p.kind != 0 && p.kind < PickK.Radio && (p.kind != ItemK.Band || c.stamina < 30)) { float d = V3.Dist(p.p, c.pos); if (d < bd2 && !chars.Any(o => o != c && IsPrey(o) && o.ai.mode == "item" && o.ai.gunP == p)) { bd2 = d; bi = p; } }
                if (bi != null && Rng.F() < 0.7f) { ai.gunP = bi; if (GoTo(c, nav.Nearest(bi.p.WithY(bi.p.y + 0.4f), 3), "item")) return; }
            }
            if (ai.mode != "coin" || ai.path == null)
            {
                Coin best = null; float bd = 13;
                foreach (var k in coins) if (k.on) { float d = V3.Dist(k.p, c.pos); if (d < bd) { bd = d; best = k; } }
                if (best != null && Rng.F() < 0.6f) { if (GoTo(c, nav.Nearest(best.p, 3), "coin")) return; }
            }
            else return;
            if (ai.path != null) return;
            // đi dạo / tìm chỗ cao để trốn
            var fl = nav.Flood(node, AgentOf(c), 22, 1100); // bản 47: đi dạo loang ít ô hơn (trước 28 / 2200): nhẹ hơn một nửa
            var cand = fl.list;
            if (cand.Count == 0) return;
            int goal = Rng.Pick(cand);
            if (Rng.F() < 0.45f)
            {
                var hi = cand.Where(k => nav.Y[k] > 1.5f && reachUnion[k] == 0).ToList();
                if (hi.Count > 0) goal = Rng.Pick(hi);
                else { var hi2 = cand.Where(k => nav.Y[k] > 1.5f).ToList(); if (hi2.Count > 0 && Rng.F() < 0.5f) goal = Rng.Pick(hi2); }
            }
            ai.path = Nav.PathFrom(fl, goal); ai.goal = goal; ai.pi = 0; ai.mode = "wander"; ai.stuckT = 0; ai.lastP = c.pos; ai.chkT = 0; ai.pk = -1;
            if (ai.path.Count == 0) ai.path = null;
        }
        readonly List<(float x, float z)> fleeLk = new List<(float x, float z)>();
        void ChooseFlee(Char c, Char th, int node)
        {
            var ai = c.ai; var nav = world.nav;
            var fl = nav.Flood(node, c.arms > 0 ? Agent.Monkey : Agent.MonkeyNoArm, 24, 2600);
            float dNow = Hyp2(th.pos.x - c.pos.x, th.pos.z - c.pos.z);
            var others = chars.Where(o => o != c && IsPrey(o) && o.ai.hasGoalP).ToList();
            // bản 47: tính sẵn chỗ đứng trước các tủ trống (trước tính lại cho từng ô trong vùng loang: hàng chục nghìn lần mỗi lần nghĩ)
            fleeLk.Clear(); foreach (var l in lockers) if (l.who < 0 && l.cd <= 0 && !l.Broken) { var f = LockerFront(l); fleeLk.Add((f.x, f.z)); }
            int best = -1; float bs = -1e9f;
            foreach (int k in fl.list)
            {
                float cost = fl.d[k];
                if (cost < 3) continue;
                float dx = nav.X[k] - th.pos.x, dz = nav.Z[k] - th.pos.z, dTh = Hyp2(dx, dz);
                float s = dTh * 1.2f - cost * 0.28f + MathF.Min(nav.Y[k], 5) * 0.4f;
                if (reachUnion[k] == 0) s += 9 + nav.Y[k];
                if (dTh < dNow + 1.5f) s -= 12;
                if (MathF.Abs(nav.Y[k] - th.pos.y) > 2) s += 3;
                float mx = nav.X[k] - c.pos.x, mz = nav.Z[k] - c.pos.z, ml = Hyp2(mx, mz); if (ml < 1e-6f) ml = 1;
                float cos = (mx * (th.pos.x - c.pos.x) + mz * (th.pos.z - c.pos.z)) / (ml * (dNow > 0 ? dNow : 1));
                if (cos > 0.4f) s -= 15 * cos;
                foreach (var o in others) if (Hyp2(o.ai.goalP.x - nav.X[k], o.ai.goalP.z - nav.Z[k]) < 3) s -= 5;
                // bản 13: chạy về phía tủ trống còn xa quái thì có chỗ trốn
                if (dTh > 7) foreach (var f in fleeLk) if (Hyp2(f.x - nav.X[k], f.z - nav.Z[k]) < 1.6f) { s += 7; break; }
                s += Rng.F(2);
                if (s > bs) { bs = s; best = k; }
            }
            if (best < 0) { ai.path = null; ai.mode = "flee"; c.inp.x = c.pos.x - th.pos.x; c.inp.z = c.pos.z - th.pos.z; return; }
            ai.path = Nav.PathFrom(fl, best); if (ai.path.Count == 0) ai.path = null;
            ai.goal = best; ai.pi = 0; ai.mode = "flee"; ai.stuckT = 0; ai.lastP = c.pos; ai.chkT = 0; ai.pk = -1;
            ai.goalP = new V3(nav.X[best], nav.Y[best], nav.Z[best]); ai.hasGoalP = true;
        }

        // ---------------- quái bot
        void AiHunter(Char c, float dt)
        {
            var I = c.inp; var ai = c.ai; var P = DiffFor(c); var nav = world.nav;
            I.x = I.z = 0; I.sprint = false;
            if (!c.infected && releaseT > 0) return;
            if (c.stunT > 0) { ai.path = null; return; }
            if (c.holding != null)
            {
                if (!ai.hasPlan) { ai.hasPlan = true; float kr = Rng.F(); ai.killPick = kr < 0.35f ? Kill.Throw : kr < 0.6f ? Kill.Slam : kr < 0.8f ? Kill.Crush : Kill.Tear; ai.atkT = Rng.F(0.9f, 1.9f); if (ai.killPick == Kill.Tear) c.hand2 = true; } // bản 28: bot đôi khi cầm 2 tay xé đôi
                ai.atkT -= dt;
                if (ai.atkT <= 0)
                {
                    ai.atkT = 0.35f;
                    I.slash = true; // bản 24: bỏ đòn xé (dứt tay)
                }
                return;
            }
            ai.hasPlan = false;
            ai.t -= dt;
            if (ai.t <= 0 && thinks < 3)
            {
                thinks++;
                ai.t = P.think * Rng.F(0.8f, 1.2f);
                V3 eyeP = Eye(c), fw = Fwd(c);
                foreach (var m in chars)
                {
                    if (!IsPrey(m) || m.traitor || m.grabbedBy != null || m.hideIn >= 0) continue;
                    if (revealT > 0 || m.spotT > 0) { ai.mem[m.id] = new Mem { p = m.pos, t = t, m = m }; continue; }
                    float d = V3.Dist(m.pos, c.pos);
                    if (d > P.vision) continue;
                    float dx = m.pos.x - c.pos.x, dz = m.pos.z - c.pos.z, dl = Hyp2(dx, dz); if (dl < 1e-6f) dl = 1;
                    bool inFov = (dx * fw.x + dz * fw.z) / dl > -0.2f;
                    bool heard = d < P.hear * (m.inp.sprint ? 1.6f : 1);
                    if (c.blindT > 0 || (Concealed(c, m) && d > 3)) continue;
                    if (heard || (inFov && world.Los(eyeP, Center(m)))) ai.mem[m.id] = new Mem { p = m.pos, t = t, m = m };
                }
                foreach (var n in noise) if (V3.Dist(n.p, c.pos) < 30 && t - n.t < 1) { ai.noiseP = n.p; ai.hasNoise = true; }
                Char tgt = null; float ts = 1e9f;
                foreach (var id in ai.mem.Keys.ToList())
                {
                    var mm = ai.mem[id]; var m = mm.m;
                    if (m.hideIn >= 0 && t - mm.t < 3 && IsPrey(m)) { ai.noiseP = mm.p; ai.hasNoise = true; } // bản 13: khỉ biến mất gần đây: tới chỗ đó lục tủ
                    if (!IsPrey(m) || m.traitor || m.grabbedBy != null || m.hideIn >= 0 || t - mm.t > 5) { ai.mem.Remove(id); continue; }
                    int k = nav.Nearest(mm.p.WithY(mm.p.y + 0.4f), 3);
                    bool reach = k >= 0 && ai.reach != null && ai.reach[k] != 0;
                    float s = Hyp2(mm.p.x - c.pos.x, mm.p.z - c.pos.z) + MathF.Abs(mm.p.y - c.pos.y) * 2 + (reach ? 0 : 14) + (m.invulnT > 0 ? 6 : 0) + (ai.unreach.TryGetValue(id, out float ut) && ut > t ? 25 : 0);
                    if (ai.target == m) s -= 4;
                    s += chars.Count(o => o != c && IsHunter(o) && o.ai.target == m) * 12; // bản 26: hai quái chia nhau săn hai con khác nhau
                    if (s < ts) { ts = s; tgt = m; }
                }
                ai.target = tgt;
                if (tgt != null)
                {
                    var mm = ai.mem[tgt.id];
                    int k = nav.Nearest(mm.p.WithY(mm.p.y + 0.4f), 3);
                    if (k >= 0 && ai.reach != null && ai.reach[k] == 0) k = nav.NearReachable(ai.reach, mm.p);
                    if (k >= 0 && (ai.goal != k || ai.path == null || ai.mode != "chase")) { if (!GoTo(c, k, "chase")) { ai.mode = "chase"; ai.unreach[tgt.id] = t + 3; } }
                    float d = Hyp2(tgt.pos.x - c.pos.x, tgt.pos.z - c.pos.z), dy = tgt.pos.y - c.pos.y;
                    bool seen = t - mm.t < 0.4f;
                    if (seen && d < 5.8f && d > 2.2f && MathF.Abs(dy) < 0.8f && c.lungeCd <= 0 && c.ground && Rng.F() < P.lungeP)
                    { c.yaw = MathF.Atan2(tgt.pos.x - c.pos.x, tgt.pos.z - c.pos.z); I.lunge = true; }
                    if (seen && d < 7 && (dy > 1.1f || tgt.climbing) && c.roarCd <= 0 && Rng.F() < 0.35f) I.roar = true;
                    // bản 13: khỉ đang bỏ chạy trong tầm 6–12 m: gầm cho chúng hoảng, chạy chậm lại
                    else if (seen && d > 6 && d < 12 && c.roarCd <= 0 && tgt.stunT <= 0 && Rng.F() < P.lungeP * 0.35f) I.roar = true;
                }
                else
                {
                    if (ai.hasNoise) { int k = nav.NearReachable(ai.reach, ai.noiseP); ai.hasNoise = false; if (k >= 0) GoTo(c, k, "patrol"); }
                    else if (ai.path == null || ai.mode == "chase")
                    {
                        int goal = Patrol49(c);
                        if (goal < 0 && (mode == "thoat" || mode == "song"))
                        {
                            var pts = exitsOpen ? OpenExitList().Select(e => e.p).ToList() : tasks.Where(s => !s.done && s.prog > 0.05f).Select(s => s.p).ToList();
                            if (pts.Count > 0 && Rng.F() < 0.6f) goal = nav.NearReachable(ai.reach, Rng.Pick(pts));
                        }
                        if (goal < 0 && ai.reach != null)
                        {
                            var live = chars.Where(x => IsPrey(x) && !x.traitor).ToList();
                            bool hasHint = live.Count > 0 && Rng.F() < 0.55f; V3 hint = hasHint ? Rng.Pick(live).pos : default;
                            for (int tries = 0; tries < 60; tries++)
                            {
                                int k = Rng.I(nav.N);
                                if (ai.reach[k] == 0 || nav.ok[k] == 0 || nav.HEAD[k] < 2.4f) continue;
                                if (hasHint && Hyp2(nav.X[k] - hint.x, nav.Z[k] - hint.z) > 18) continue;
                                if (!hasHint && Hyp2(nav.X[k] - c.pos.x, nav.Z[k] - c.pos.z) > 40) continue;
                                goal = k; break;
                            }
                        }
                        if (goal >= 0) GoTo(c, goal, "patrol");
                    }
                }
            }
            // đứng canh một chỗ quá lâu thì bỏ, đi tìm con khác
            if (!ai.hasCamp) { ai.hasCamp = true; ai.campP = c.pos; }
            if (V3.Dist(c.pos, ai.campP) > 2.5f) { ai.campP = c.pos; ai.campT = 0; }
            else if ((ai.campT += dt) > 8)
            {
                ai.campT = 0; ai.campP = c.pos;
                if (ai.target != null) { ai.unreach[ai.target.id] = t + 10; ai.mem.Remove(ai.target.id); ai.target = null; }
                ai.path = null; ai.mode = "patrol"; ai.t = 0;
            }
            bool chasing = ai.mode == "chase" && ai.target != null;
            bool moving = Follow(c, dt, chasing);
            if (chasing)
            {
                var tg = ai.target; float d = Hyp2(tg.pos.x - c.pos.x, tg.pos.z - c.pos.z), dy = tg.pos.y - c.pos.y;
                if (!moving || d < 2.5f) { if (d > 0.6f && dy < 2) { I.x = (tg.pos.x - c.pos.x) / d; I.z = (tg.pos.z - c.pos.z) / d; I.sprint = true; } }
                if (d < 2.1f && dy < 2 && dy > -1.4f && c.slashCd <= 0 && c.grabCd > 0 && Rng.F() < dt * 2.5f) { c.yaw = MathF.Atan2(tg.pos.x - c.pos.x, tg.pos.z - c.pos.z); I.slash = true; }
                if (d < 2.1f && dy < 2.5f && dy > -1.5f)
                {
                    if (ai.grabT == 0) ai.slashPick = mode != "nhiem" && Rng.F() < 0.33f;
                    ai.grabT += dt;
                    if (ai.grabT > P.react && ai.slashPick && c.slashCd <= 0 && dy < 2 && dy > -1.4f) { c.yaw = MathF.Atan2(tg.pos.x - c.pos.x, tg.pos.z - c.pos.z); I.slash = true; ai.grabT = 0; }
                    else if (ai.grabT > P.react && c.grabCd <= 0) { c.yaw = MathF.Atan2(tg.pos.x - c.pos.x, tg.pos.z - c.pos.z); I.grab = true; ai.grabT = 0; }
                }
                else ai.grabT = 0;
            }
            if (!moving && ai.mode == "patrol") ai.path = null;
        }
    }
}
