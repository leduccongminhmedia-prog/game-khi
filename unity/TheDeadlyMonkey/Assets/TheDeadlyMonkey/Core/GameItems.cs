// Súng cao su, cầm khỉ, chuối, thùng gom, trạm điện, cửa thoát, luật đứng yên, kết thúc trận.
using System;
using System.Collections.Generic;
using System.Linq;
using static TDM.Core.MathX;

namespace TDM.Core
{
    public partial class Game
    {
        // khoảng cách bình phương từ tia (o, d) tới đoạn [a, b]; trả về điểm gần nhất trên tia
        static float RaySegDistSq(V3 o, V3 d, V3 a, V3 b, out V3 onRay)
        {
            // theo cách của three.js Ray.distanceSqToSegment
            V3 segCenter = (a + b) * 0.5f; V3 segDir = (b - a).Normalized; V3 diff = o - segCenter;
            float segExtent = V3.Dist(a, b) * 0.5f;
            float a01 = -V3.Dot(d, segDir), b0 = V3.Dot(diff, d), b1 = -V3.Dot(diff, segDir), c = diff.LengthSq, det = MathF.Abs(1 - a01 * a01);
            float s0, s1, sqrDist, extDet;
            if (det > 0)
            {
                s0 = a01 * b1 - b0; s1 = a01 * b0 - b1; extDet = segExtent * det;
                if (s0 >= 0)
                {
                    if (s1 >= -extDet)
                    {
                        if (s1 <= extDet) { float invDet = 1 / det; s0 *= invDet; s1 *= invDet; sqrDist = s0 * (s0 + a01 * s1 + 2 * b0) + s1 * (a01 * s0 + s1 + 2 * b1) + c; }
                        else { s1 = segExtent; s0 = MathF.Max(0, -(a01 * s1 + b0)); sqrDist = -s0 * s0 + s1 * (s1 + 2 * b1) + c; }
                    }
                    else { s1 = -segExtent; s0 = MathF.Max(0, -(a01 * s1 + b0)); sqrDist = -s0 * s0 + s1 * (s1 + 2 * b1) + c; }
                }
                else
                {
                    if (s1 <= -extDet) { s0 = MathF.Max(0, -(-a01 * segExtent + b0)); s1 = s0 > 0 ? -segExtent : MathF.Min(MathF.Max(-segExtent, -b1), segExtent); sqrDist = -s0 * s0 + s1 * (s1 + 2 * b1) + c; }
                    else if (s1 <= extDet) { s0 = 0; s1 = MathF.Min(MathF.Max(-segExtent, -b1), segExtent); sqrDist = s1 * (s1 + 2 * b1) + c; }
                    else { s0 = MathF.Max(0, -(a01 * segExtent + b0)); s1 = s0 > 0 ? segExtent : MathF.Min(MathF.Max(-segExtent, -b1), segExtent); sqrDist = -s0 * s0 + s1 * (s1 + 2 * b1) + c; }
                }
            }
            else { s1 = a01 > 0 ? -segExtent : segExtent; s0 = MathF.Max(0, -(a01 * s1 + b0)); sqrDist = -s0 * s0 + s1 * (s1 + 2 * b1) + c; }
            onRay = o + d * s0;
            return MathF.Max(0, sqrDist);
        }

        // ---------------- bắn súng cao su
        public void Fire(Char c, V3? dir)
        {
            if (c.gun == null || c.fireCd > 0 || c.grabbedBy != null || c.monster) return;
            var SL = Tuning.Sling;
            c.fireCd = SL.cd;
            V3 fw = Fwd(c);
            var o = new V3(c.pos.x, c.pos.y + c.r + c.h + 0.15f, c.pos.z) + fw * 0.35f;
            V3 dv = (dir ?? fw).Normalized; if (dv.LengthSq < 0.5f) dv = fw;
            float mapD = world.RayHit(o, dv, 45);
            Char hit = null; float hd = mapD;
            foreach (var h in chars)
            {
                if (!IsHunter(h)) continue;
                var a = new V3(h.pos.x, h.pos.y + h.r, h.pos.z); var b = new V3(h.pos.x, h.pos.y + h.r + h.h, h.pos.z);
                float d2 = RaySegDistSq(o, dv, a, b, out V3 pr);
                if (d2 < (h.r + 0.18f) * (h.r + 0.18f)) { float tt = V3.Dist(pr, o); if (tt < hd) { hd = tt; hit = h; } }
            }
            var end = o + dv * hd;
            Push(new Ev("shot") { a = o, b = end, hit = hit != null });
            Sfx("shoot", c.pos);
            noise.Add(new Noise { p = c.pos, t = t });
            c.gun.ammo--;
            if (hit != null)
            {
                c.st.hits++;
                if (hit.holding != null && hit.holding.grabbedBy == hit) Rescue(hit, c); // bắn trúng quái đang cầm khỉ: quái buông bạn ra
                else if (hit.stunImm > 0) { Sfx("hit", hit.pos); if (c.isPlayer) Banner(c.id, "QUÁI CÒN ĐANG LỲ ĐÒN"); }
                else
                {
                    hit.stunT = SL.stun * StunK(hit); hit.stunImm = SL.imm; Feed(c.name + " bắn trúng " + hit.name + ", quái khựng lại!", "good");
                    Sfx("stun", hit.pos); Push(new Ev("stun") { id = hit.id });
                    hit.lungeT = 0; hit.climbing = false;
                }
            }
            if (c.gun.ammo <= 0) { c.gun = null; Sfx("break", c.pos); if (c.isPlayer) Banner(c.id, "SÚNG HẾT ĐẠN, GÃY RỒI"); }
        }
        void DropGun(Char c)
        {
            if (c.gun == null) return;
            pickups.Add(new Pickup { p = c.pos, on = true, ammo = c.gun.ammo, t = 0, temp = true });
            c.gun = null;
        }

        // ---------------- đang bị cầm: khỉ đi theo tay quái, không thoát được
        void Grabs()
        {
            foreach (var m in chars)
            {
                var c = m.grabbedBy; if (c == null) continue;
                if (!c.alive || !c.monster) { Release(m, false); continue; }
                V3 hp = HoldPoint(c);
                m.pos = new V3(hp.x, hp.y - (c.infected ? 1.03f : 0.83f), hp.z);
                m.vel = V3.Zero; m.yaw = c.yaw + PI;
                m.escapeBar = 0;
            }
        }
        // quái cầm khỉ bằng tay trái, giơ cao và đưa ra theo hướng nhìn; cầm 2 tay thì ở giữa ngực.
        // Lúc ra đòn kết liễu, điểm cầm di chuyển theo đòn.
        public V3 HoldPoint(Char c)
        {
            var HO = Tuning.Hold;
            float k = c.infected ? 0.62f : 1, cy = MathF.Cos(c.yaw), sy = MathF.Sin(c.yaw);
            bool two = c.hand2 || c.killK == Kill.Tear;
            float side = two ? 0 : HO.side;
            var sh = new V3(c.pos.x + cy * side * k, c.pos.y + (two ? 1.95f : HO.sh) * k, c.pos.z - sy * side * k);
            var I = c.inp;
            float yw = c.isPlayer && I.lookYaw.HasValue ? I.lookYaw.Value : c.yaw;
            yw = c.yaw + Clamp(AngD(c.yaw, yw), -0.9f, 0.9f) + (two ? 0 : HO.outA);
            float pt = Clamp((c.isPlayer && I.lookP.HasValue ? I.lookP.Value : 0) + (two ? 0.05f : HO.lift), -0.35f, two ? 0.5f : 1.15f);
            float reach = (two ? 0.9f : HO.reach) * k, drop = 0;
            if (c.killK != 0 && c.killD > 0)
            {
                float u = 1 - c.killT / c.killD;
                if (c.killK == Kill.Crush) { float a = Smooth(MathF.Min(1, u * 2)); reach *= 1 - 0.3f * a; pt = Lerp(pt, 0.55f, a); yw += MathF.Sin(u * 60) * 0.03f; }
                else if (c.killK == Kill.Slam)
                {
                    if (u < 0.4f) { float a = Smooth(u / 0.4f); pt = Lerp(pt, 1.15f, a); reach *= Lerp(1, 0.75f, a); }
                    else { float a = Smooth((u - 0.4f) / 0.6f); pt = Lerp(1.15f, -1.25f, a); reach = Lerp(reach * 0.75f, 1.35f * k, a); drop = a; }
                    yw = Lerp(yw, c.yaw, 0.6f);
                }
                else if (c.killK == Kill.Throw)
                {
                    if (u < 0.6f) { float a = Smooth(u / 0.6f); yw += a * 1.6f; pt = Lerp(pt, 0.6f, a); reach *= Lerp(1, 0.7f, a); }
                    else { float a = Smooth((u - 0.6f) / 0.4f); yw += (1 - a) * 1.6f; pt = Lerp(0.6f, 0.15f, a); reach *= Lerp(0.7f, 1.15f, a); }
                }
            }
            var dir = new V3(MathF.Sin(yw) * MathF.Cos(pt), MathF.Sin(pt), MathF.Cos(yw) * MathF.Cos(pt));
            float hit = world.RayHit(sh, dir, reach + 0.4f);
            if (hit < reach + 0.4f) reach = MathF.Max(0.35f * k, hit - 0.4f);
            var o = sh + dir * reach;
            if (drop > 0)
            {
                float fd = world.RayHit(new V3(o.x, o.y + 0.6f, o.z), V3.Down, 3);
                float floorY = o.y + 0.6f - fd + 0.62f * k;
                if (o.y < floorY) o.y = floorY;
            }
            return o;
        }

        void Items(float dt)
        {
            var SL = Tuning.Sling;
            foreach (var p in pickups)
            {
                if (!p.on) { if (!p.temp) { p.t -= dt; if (p.t <= 0) { p.on = true; p.ammo = SL.ammo; } } continue; }
                foreach (var c in chars)
                {
                    if (!IsPrey(c) || c.grabbedBy != null || c.hideIn >= 0) continue;
                    if (!(c.inp.use || c.bot)) continue;
                    if (c.lv < Tuning.UnlockItems) continue; // bản 14: vật phẩm và ná mở từ cấp 3
                    if (p.kind != 0) { if (Hyp2(c.pos.x - p.p.x, c.pos.z - p.p.z) < 1.5f && MathF.Abs(c.pos.y - p.p.y) < 1.3f && PickItem(c, p)) break; continue; }
                    if (c.gun != null) continue;
                    if (Hyp2(c.pos.x - p.p.x, c.pos.z - p.p.z) < 1.5f && MathF.Abs(c.pos.y - p.p.y) < 1.3f)
                    {
                        c.gun = new Gun { ammo = p.ammo }; p.on = false; p.t = SL.respawn; Sfx("pick", c.pos);
                        if (c.isPlayer) Banner(c.id, "NHẶT SÚNG CAO SU (" + p.ammo + " VIÊN)");
                        break;
                    }
                }
            }
            pickups.RemoveAll(p => !(p.on || !p.temp));
            foreach (var k in coins)
            {
                if (!k.on) { k.t -= dt; if (k.t <= 0) k.on = true; continue; }
                foreach (var c in chars)
                {
                    if (!IsPrey(c) || c.grabbedBy != null || c.hideIn >= 0) continue;
                    float dx = c.pos.x - k.p.x, dz = c.pos.z - k.p.z, dy = c.pos.y + 0.5f - k.p.y;
                    if (dx * dx + dz * dz < 1.1f && MathF.Abs(dy) < 1.2f) { k.on = false; k.t = 30; c.carry++; if (c.isPlayer) Push(new Ev("sfx") { n = "coin", to = c.id }); break; }
                }
            }
            foreach (var b in bins)
            {
                if (b.pulse > 0) b.pulse -= dt;
                foreach (var c in chars)
                {
                    if (!IsPrey(c) || c.grabbedBy != null || c.hideIn >= 0 || c.carry == 0) continue;
                    if (Hyp2(c.pos.x - b.p.x, c.pos.z - b.p.z) < Tuning.BinR && MathF.Abs(c.pos.y - b.p.y) < 1.4f)
                    {
                        c.st.coins += c.carry; if (c.isPlayer) { Sfx("bank", b.p); Banner(c.id, "ĐÃ CẤT " + c.carry + " CHUỐI VÀO THÙNG"); }
                        c.carry = 0; b.pulse = 0.6f;
                    }
                }
            }
            if (mode == "thoat" || mode == "song")
            {
                bool brk = mode == "song";
                foreach (var s in tasks)
                {
                    if (s.done) continue; s.who = 0;
                    if (brk && exitsOpen) continue;
                    foreach (var c in chars)
                    {
                        if (!IsPrey(c) || c.grabbedBy != null || c.hideIn >= 0 || !c.inp.use) continue;
                        if (c.traitor) { if (Hyp2(c.pos.x - s.p.x, c.pos.z - s.p.z) < 1.9f && MathF.Abs(c.pos.y - s.p.y) < 1.5f) { s.who++; c.workT = 0.2f; } continue; } // bản 26: kẻ phản bội làm bộ sửa
                        if (Hyp2(c.pos.x - s.p.x, c.pos.z - s.p.z) < 1.9f && MathF.Abs(c.pos.y - s.p.y) < 1.5f) { s.prog += dt / (brk ? Tuning.BreakerHold : world.src != null && world.src.repair > 0 ? world.src.repair * REPAIR_K : 9); s.who++; c.st.tasks += dt; c.workT = 0.2f; }
                    }
                    if (s.who > 0 && Rng.F() < dt * 3) Sfx("work", s.p);
                    if (s.prog >= 1)
                    {
                        s.done = true; s.prog = 1; Sfx("task", s.p); foreach (var cc in chars) if (!cc.monster && Hyp2(cc.pos.x - s.p.x, cc.pos.z - s.p.z) < 1.9f) cc.st.fixes++;
                        int left = tasks.Count(x => !x.done);
                        if (brk)
                        {
                            float doorAt = DoorAt();
                            // bản 14: chế độ chính: bật đủ cầu dao là cửa thoát mở ngay; chưa đủ thì mỗi cái làm cửa mở sớm hơn
                            if (left == 0) { if (this.left > doorAt) this.left = doorAt; Feed("Đủ cầu dao! Cửa thoát đã có điện.", "good"); Banner(-1, "ĐỦ CẦU DAO! CỬA THOÁT MỞ"); }
                            else
                            {
                                if (this.left > doorAt) this.left = MathF.Max(doorAt, this.left - Tuning.BreakerGain);
                                Feed("Bật một cầu dao: cửa thoát mở sớm hơn " + (int)Tuning.BreakerGain + " giây. Còn " + left + " cầu dao.", "good");
                                Banner(-1, "CẦU DAO ĐÃ BẬT! CỬA MỞ SỚM HƠN");
                            }
                        }
                        else
                        {
                            int need = Math.Max(0, NeedStations() - tasks.Count(x => x.done));
                            Feed("Sửa xong một trạm điện. Còn " + need + " trạm.", "good");
                            if (need == 0 && !powered) PowerOn();
                        }
                    }
                }
            }
            if (mode == "thoat") KeyTick();
            if (exitsOpen)
            {
                foreach (var c in chars)
                {
                    if (!IsPrey(c) || c.grabbedBy != null || c.hideIn >= 0 || c.traitor) continue;
                    foreach (var e in OpenExitList())
                    {
                        if (ExitLocked(world.markers.exit.IndexOf(e))) continue; // bản 26: kẻ phản bội vừa khoá cửa
                        float ex = e.p.x + e.outDir.x * 2.4f, ez = e.p.z + e.outDir.z * 2.4f;
                        if (Hyp2(c.pos.x - ex, c.pos.z - ez) < 2.1f && MathF.Abs(c.pos.y - e.p.y) < 2)
                        {
                            c.escaped = true; escaped++; c.st.coins += c.carry; c.carry = 0; Sfx("escape", c.pos); Feed(c.name + " đã chạy thoát ra ngoài!", "good");
                            if (c.isPlayer) Banner(c.id, "BẠN ĐÃ THOÁT!");
                            break;
                        }
                    }
                }
            }
            noise.RemoveAll(n => t - n.t >= 6);
        }
        // ---------------- chìa khoá cổng (Chạy trốn)
        void PowerOn()
        {
            powered = true; Sfx("alarm", null);
            if (keyOn || keyBy != null) { Banner(-1, "CỔNG CÓ ĐIỆN! MANG CHÌA KHOÁ TỚI CỔNG"); Feed("Đủ 4 trạm điện. Tìm chìa khoá rồi mang tới một cổng để mở.", "good"); }
            else { Feed("Đủ trạm điện! Hai cổng có điện và đang mở.", "good"); OpenExits(null); }
        }
        void DropKey(V3 at)
        {
            var o = new V3(at.x, at.y + 0.6f, at.z); float dd = world.RayHit(o, V3.Down, 20);
            keyP = new V3(at.x, dd < 20 ? o.y - dd : at.y, at.z); keyOn = true;
            if (keyBy != null) Feed(keyBy.name + " đánh rơi chìa khoá!", "bad");
            keyBy = null; Push(new Ev("key") { s = 0, p = keyP });
        }
        void KeyTick()
        {
            if (exitsOpen) { keyBy = null; keyOn = false; return; }
            if (keyBy != null && (!IsPrey(keyBy) || keyBy.grabbedBy != null)) DropKey(keyBy.pos);
            if (keyOn)
            {
                foreach (var c in chars)
                {
                    if (!IsPrey(c) || c.grabbedBy != null || c.hideIn >= 0) continue;
                    if (Hyp2(c.pos.x - keyP.x, c.pos.z - keyP.z) < 1.3f && MathF.Abs(c.pos.y - keyP.y) < 1.4f)
                    {
                        keyOn = false; keyBy = c; Sfx("keypick", c.pos); Push(new Ev("key") { s = 1, id = c.id });
                        Feed(c.name + " nhặt được chìa khoá cổng!", "good");
                        if (c.isPlayer) Banner(c.id, powered ? "CÓ CHÌA KHOÁ! CHẠY TỚI CỔNG" : "CÓ CHÌA KHOÁ! SỬA ĐỦ TRẠM ĐIỆN RỒI MỞ CỔNG");
                        break;
                    }
                }
            }
            if (keyBy != null && powered)
            {
                foreach (var e in world.markers.exit)
                {
                    if (Hyp2(keyBy.pos.x - e.p.x, keyBy.pos.z - e.p.z) < 3.6f && MathF.Abs(keyBy.pos.y - e.p.y) < 2.2f)
                    {
                        Feed(keyBy.name + " tra chìa khoá, mở cổng!", "good"); keyBy.st.coins += 3;
                        keyBy = null; keyOn = false; OpenExits(null); break;
                    }
                }
            }
        }
        public List<ExitMarker> OpenExitList()
        {
            var ex = world.markers.exit;
            return openIdx.Count > 0 ? openIdx.Select(i => ex[i]).ToList() : ex;
        }
        public void OpenExits(List<int> idx)
        {
            exitsOpen = true;
            var ex = world.markers.exit;
            openIdx = idx ?? Enumerable.Range(0, ex.Count).ToList();
            foreach (var b in world.blockers) if (b.exit != null && openIdx.Contains(ex.IndexOf(b.exit))) b.on = false;
            Regate();
            Banner(-1, openIdx.Count > 1 ? "CỔNG ĐÃ MỞ! CHẠY RA NGOÀI!" : "CỬA THOÁT ĐÃ MỞ! CHẠY RA CỬA!");
            Push(new Ev("gates") { idx = openIdx.ToArray() }); Sfx("gate", null);
            Feed(openIdx.Count > 1 ? "Hai cổng đã mở." : "Cửa thoát đã mở. Theo mũi tên xanh để chạy ra.", "good");
        }
        // Sống sót: quái người chơi đứng một chỗ quá lâu thì bị cảnh báo, rồi ngủ gật và khỉ thắng
        void IdleRule(float dt)
        {
            if (mode != "song" || releaseT > 0) return;
            var m = chars.FirstOrDefault(c => c.monster && !c.infected && c.alive); if (m == null || !m.isPlayer) return;
            if (!hasIdleP) { hasIdleP = true; idleP = m.pos; }
            if (V3.Dist(m.pos, idleP) > 2.5f || m.holding != null || m.lungeT > 0) { idleP = m.pos; if (idleT > Tuning.IdleWarn) Push(new Ev("idle") { s = -1 }); idleT = 0; return; }
            float was = idleT; idleT = was + dt;
            if (idleT > Tuning.IdleWarn && MathF.Ceiling(Tuning.IdleEnd - idleT) != MathF.Ceiling(Tuning.IdleEnd - was)) Push(new Ev("idle") { s = (int)MathF.Ceiling(Tuning.IdleEnd - idleT) });
        }
        void CheckEnd()
        {
            if (chars.Any(c => c.thrown && c.alive)) return;
            var live = chars.Where(c => IsPrey(c) && !c.traitor).ToList();
            string win = null, why = "";
            if (idleT > Tuning.IdleEnd && live.Count > 0) { win = "monkey"; why = "Quái đứng yên quá lâu nên ngủ gật"; }
            if (win == null && End49(live, ref win, ref why)) { }
            else if (live.Count == 0) { if (escaped > 0) { win = "monkey"; why = escaped + " khỉ đã thoát ra ngoài"; } else { win = "monster"; why = "Tất cả khỉ đã bị bắt"; } }
            else if (win == null && left <= 0)
            {
                if (mode == "thoat" || mode == "vuot") { win = escaped > 0 ? "monkey" : "monster"; why = escaped > 0 ? "Hết giờ, " + escaped + " khỉ đã thoát" : "Hết giờ mà chưa con khỉ nào thoát được"; }
                else { win = "monkey"; why = "Hết giờ, còn " + live.Count + " khỉ sống sót" + (escaped > 0 ? ", " + escaped + " khỉ đã thoát" : ""); }
            }
            if (win != null)
            {
                over = true; overWin = win; overWhy = why; overAt = t;
                Push(new Ev("over") { win = win, why = why });
            }
        }
    }
}
