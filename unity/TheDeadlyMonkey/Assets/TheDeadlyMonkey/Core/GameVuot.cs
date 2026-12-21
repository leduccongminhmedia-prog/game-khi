// Bản 42: chế độ Vượt nước trên map Undertow MAX. Mọi người chơi là khỉ con (trừ quái), nhảy qua đá từ bến xuất phát tới đích.
// Chạm nước: có VuotGrace giây (0,75) để leo lại lên đá; quá giờ thì quái gần nhất lao tới thật nhanh (xuyên mọi thứ) và giết.
// Hai đoạn có biển WATER (chặng 2 và 5) bắt buộc lội: trong vùng đó được VuotWetGrace giây.
// Khỉ: chạy chậm, nhảy tầm ~3,8 m như số liệu của bạn thiết kế (4,5 m/s ngang, bay 0,84 s), không lướt, không leo tường, không bật tường.
// Quái: đi / lội chậm hơn khỉ một chút, vẫn tóm được khỉ đứng sát; cú lao tới khi khỉ rơi nước là đòn chính.
using System;
using System.Collections.Generic;
using System.Linq;
using static TDM.Core.MathX;

namespace TDM.Core
{
    public partial class Game
    {
        public const float VuotGrace = 0.75f, VuotWetGrace = 4.5f, VuotRush = 42f, VuotScare = 24f, VuotWalk = 4.0f, VuotRun = 4.6f, VuotWade = 2.3f, VuotMonWalk = 3.4f, VuotMonRun = 4.0f, VuotMonWade = 0.5f;
        public bool Vuot => mode == "vuot";
        // bản 43: mỗi ván 6 khỉ con và 2 quái máy: Quỷ Hang Sâu (Underhollow) canh đầu hồ, Cá Mập Khỉ (Mako) canh giữa hồ.
        // Khỉ đứng trên đá / bờ thì quái không tóm được; chỉ khi khỉ chạm nước.
        public const float VuotFace = 0.95f; // bản 43d: trước cú giết, quái dí sát mặt khỉ gầm vào mặt (người chơi thấy cận mặt quái)
        public const int VuotCubs = 6; public const string VuotSkin1 = "underhollow", VuotSkin2 = "mako";
        V3 VuotSpawn2(V3 first)
        {
            // giữa hồ, khoảng 43 % quãng từ bến xuất phát tới đích (giữa hai bến đá lớn, dưới nước)
            var ex = world.markers.exit; float z1 = ex.Count > 0 ? ex[0].p.z : first.z - 240;
            var m0 = world.markers.monster.Count > 0 ? world.markers.monster[0] : first;
            return new V3(m0.x, m0.y, m0.z + (z1 - m0.z) * 0.43f);
        }
        public float Water => world.src != null && !float.IsNaN(world.src.water) ? world.src.water : -99;
        // chân dưới mặt nước (đứng trên đá thấp nhất 0,16 m vẫn khô)
        public bool InWater(Char c) => Vuot && c.pos.y < Water - 0.12f;
        public float WetLimit(Char c)
        {
            var w = world.src?.wet; if (w != null) for (int i = 0; i + 3 < w.Length; i += 4) if (c.pos.x >= w[i] && c.pos.x <= w[i + 2] && c.pos.z >= w[i + 1] && c.pos.z <= w[i + 3]) return VuotWetGrace;
            return VuotGrace;
        }

        void InitVuot()
        {
            startCubs = Math.Max(1, chars.Count(c => !c.monster));
            exitLock = new float[world.markers.exit.Count];
            releaseT = 5;
            // đích luôn mở: bỏ tấm chặn cửa, không báo "cửa đã mở"
            exitsOpen = true; openIdx = Enumerable.Range(0, world.markers.exit.Count).ToList();
            foreach (var b in world.blockers) if (b.exit != null) b.on = false;
            Regate();
            var R = world.src?.route; int nr = 0; if (R != null) for (int i = 4; i < R.Length; i += 5) nr = Math.Max(nr, (int)R[i - 1] + 1);
            int k = 0;
            InitStones(); // bản 44: mỗi khỉ con 5 viên sỏi
            foreach (var c in chars) { c.vWetT = 0; c.vDoom = false; c.vFaced = false; c.vFaceT = 0; c.vRush = null; c.vScare = false; c.vRoute = nr > 0 ? k++ % nr : -1; c.vIdx = 0; c.stamina = 100; }
        }

        // ---------------- mỗi bước: nước, cú lao của quái, về đích
        void StepVuot(float dt)
        {
            if (!Vuot) return;
            StepStones(dt);
            foreach (var c in chars)
            {
                if (c.monster || !IsPrey(c) || c.grabbedBy != null) continue;
                if (InWater(c))
                {
                    float was = c.vWetT; float lim = WetLimit(c);
                    // quái còn bị nhốt đầu ván: rơi nước chưa tính giờ (quái chưa được lao ra)
                    if (releaseT <= 0) c.vWetT += dt; else if (was == 0) c.vWetT = 1e-4f;
                    if (was == 0) { Sfx("splash", c.pos); Push(new Ev("splash") { id = c.id, p = c.pos }); if (releaseT <= 0) Scare(c); }
                    if (!c.vDoom && c.vWetT > lim) Doom(c);
                }
                else if (c.ground) c.vWetT = 0;
                // bản 44c: cờ "đã cận mặt" chỉ giữ trong lúc quái đang dí mặt / đang cầm; thoát được thì lần sau vẫn có cảnh cận mặt
                if (c.vFaced && c.grabbedBy == null && !chars.Any(m => m.vRush == c && m.vFaceT > 0)) c.vFaced = false;
                // về đích: đứng trên bến cuối
                var ex = world.markers.exit; if (!c.vDoom && ex.Count > 0 && c.ground && c.pos.z < ex[0].p.z + 0.2f && c.pos.y > Water + 0.2f) { Escape26(c, " đã về đích!"); Sfx("finish", c.pos); continue; }
            }
            // quái rảnh nhận khỉ đang chờ chết gần nhất (quái đang lao dọa khỉ đó thì chuyển thành lao giết)
            foreach (var c in chars)
            {
                if (!c.vDoom || !IsPrey(c) || c.grabbedBy != null) continue;
                var cur = chars.FirstOrDefault(m => m.vRush == c); if (cur != null) { cur.vScare = false; continue; }
                Char best = null; float bd = 1e9f;
                foreach (var m in chars) { if (!IsHunter(m) || m.vRush != null || m.holding != null) continue; float d = V3.Dist(m.pos, c.pos); if (d < bd) { bd = d; best = m; } }
                if (best == null) continue;
                best.vRush = c; best.stunT = 0; best.climbing = false; ClearLure(best); best.vCheck = null; best.vCheckT = 0;
                Sfx("roar", best.pos); Push(new Ev("roar") { id = best.id });
            }
        }
        // bản 42: khỉ vừa chạm nước: quái rảnh gần nhất gầm lên và lao tới thật nhanh, kể cả khi khỉ kịp leo lên (cho sợ).
        // Lên kịp thì quái chỉ dừng sát bên rồi thôi; quá giờ thì cú lao thành đòn giết.
        void Scare(Char c)
        {
            if (chars.Any(m => m.vRush == c)) return;
            Char best = null; float bd = 1e9f;
            foreach (var m in chars) { if (!IsHunter(m) || m.vRush != null || m.holding != null || m.isPlayer) continue; float d = V3.Dist(m.pos, c.pos); if (d < bd) { bd = d; best = m; } }
            if (best == null) return;
            best.vRush = c; best.vScare = true; best.stunT = 0; best.climbing = false; ClearLure(best); best.vCheck = null; best.vCheckT = 0;
            Sfx("roar", best.pos); Push(new Ev("roar") { id = best.id });
        }
        // cận mặt: quái quay mặt vào khỉ, khỉ đứng sững, gầm thẳng vào mặt rồi mới ra đòn
        void Face(Char m, Char c)
        {
            c.vFaced = true; m.vFaceT = VuotFace; m.vel = V3.Zero; c.vel = V3.Zero; c.stunT = MathF.Max(c.stunT, VuotFace + 0.2f);
            var d = c.pos - m.pos; m.yaw = MathF.Atan2(d.x, d.z); c.yaw = MathF.Atan2(-d.x, -d.z);
            Sfx("roar", m.pos); Push(new Ev("roar") { id = m.id }); Push(new Ev("face") { id = c.id, by = m.id });
        }
        void Doom(Char c)
        {
            c.vDoom = true; // bản 43b: không báo chữ khi chạm nước (bạn muốn bỏ mọi thông báo kiểu này)
        }
        // quái đang lao: bay thẳng tới khỉ (bỏ qua va chạm), tới nơi thì giết. Trả về true nếu bước này quái đã được di chuyển.
        bool RushStep(Char m, float dt)
        {
            var c = m.vRush; if (c == null) return false;
            if (!IsPrey(c) || c.grabbedBy != null) { m.vRush = null; return false; }
            var tgt = new V3(c.pos.x, c.pos.y, c.pos.z); var d = tgt - m.pos; float L = d.Length;
            m.yaw = MathF.Atan2(d.x, d.z); m.vel = V3.Zero; m.climbing = false;
            if (m.vScare && !c.vDoom && L <= m.r + c.r + 1.3f && InWater(c))
            {
                // khỉ còn dưới nước: quái đứng chờ sát bên (giữ mục tiêu), hết 0,75 giây là ra đòn ngay
                m.vel = V3.Zero; m.lungeT = 0.2f; return true;
            }
            if (m.vScare && !c.vDoom && L <= m.r + c.r + 1.3f)
            {
                // lao dọa: dừng sát bên khỉ đã lên bờ, đứng gầm một chút, không tóm ngay
                m.vRush = null; m.vScare = false; m.vel = V3.Zero; m.ground = false; m.grabCd = MathF.Max(m.grabCd, 1.6f); m.stunT = 0.5f;
                StartCheck(m, c); return true;
            }
            if (L <= m.r + c.r + 0.35f && !InWater(c) && !c.vDoom)
            {
                // khỉ đã lên đá: không tóm được, quái thôi lao
                m.vRush = null; m.vScare = false; m.vel = V3.Zero; m.grabCd = MathF.Max(m.grabCd, 1.6f); m.stunT = 0.5f;
                StartCheck(m, c); return true;
            }
            if (L <= m.r + c.r + 0.35f && !c.vFaced) { Face(m, c); return true; }
            if (m.vFaceT > 0) { m.vFaceT -= dt; m.vel = V3.Zero; c.vel = V3.Zero; c.stunT = MathF.Max(c.stunT, 0.2f); if (m.vFaceT > 0) return true; }
            if (L <= m.r + c.r + 0.35f)
            {
                m.vRush = null; m.ground = false; c.vDoom = false; c.vel = V3.Zero; c.vFaced = false;
                Push(new Ev("hit") { id = c.id }); Caught(c, m, Kill.Slam);
                return true;
            }
            float step = MathF.Min(L, (m.vScare && !c.vDoom ? VuotScare : VuotRush) * dt); m.pos += d * (step / L); m.lungeT = 0.2f;
            return true;
        }

        // ---------------- điều khiển khỉ trên đá
        void CtlVuot(Char c, float dt)
        {
            var I = c.inp; var MV = Tuning.Move;
            float mx = I.x, mz = I.z; float ml = Hyp2(mx, mz); float mag = MathF.Min(1, ml); if (ml > 1e-3f) { mx /= ml; mz /= ml; }
            c.jumpBuf = MathF.Max(0, c.jumpBuf - dt); c.coyote = MathF.Max(0, c.coyote - dt); c.groundT = c.ground ? c.groundT + dt : 0;
            if (I.jump) c.jumpBuf = MV.buffer;
            if (c.ground) c.coyote = MV.coyote;
            c.climbing = false; c.stamina = 100; c.tired = false;
            if (I.fire && c.gun == null) ThrowStone(c, I.aim); // bản 44: chuột phải / nút Ném sỏi
            if (c.stunT > 0) { if (c.ground) { float f = MathF.Exp(-5 * dt); c.vel.x *= f; c.vel.z *= f; } return; }
            if (mag > 0.1f && c.throwFaceT <= 0 && !(c.isPlayer && I.face.HasValue && I.fp)) c.yaw += AngD(c.yaw, MathF.Atan2(mx, mz)) * MathF.Min(1, 12 * dt);
            if (c.isPlayer && I.fp && I.face.HasValue) c.yaw += AngD(c.yaw, I.face.Value) * MathF.Min(1, 16 * dt);
            bool wet = InWater(c);
            float top = wet ? VuotWade : I.sprint ? VuotRun : VuotWalk;
            float sp0 = Hyp2(c.vel.x, c.vel.z);
            if (c.ground)
            {
                if (mag > 0.1f)
                {
                    float prev = c.gait; c.gait = prev + dt * (1.2f + sp0 * 0.36f);
                    if (MathF.Floor(c.gait * 2) != MathF.Floor(prev * 2)) Sfx(wet ? "wade" : "push", c.pos);
                    float tx = mx * top * mag, tz = mz * top * mag, dvx = tx - c.vel.x, dvz = tz - c.vel.z, dl = Hyp2(dvx, dvz), acc = 30 * dt;
                    if (dl > acc) { dvx *= acc / dl; dvz *= acc / dl; }
                    c.vel.x += dvx; c.vel.z += dvz;
                }
                else { float acc = 22 * dt; if (sp0 <= acc) { c.vel.x = 0; c.vel.z = 0; } else { c.vel.x -= c.vel.x / sp0 * acc; c.vel.z -= c.vel.z / sp0 * acc; } }
            }
            else
            {
                // trên không: lái nhẹ, không nhanh hơn tốc độ chạy (tầm nhảy cố định như số liệu của bạn thiết kế)
                c.vel.x += mx * 7f * dt * mag; c.vel.z += mz * 7f * dt * mag;
                float sp = Hyp2(c.vel.x, c.vel.z), cap = MathF.Max(VuotRun + 0.15f, c.airCap); if (sp > cap) { c.vel.x *= cap / sp; c.vel.z *= cap / sp; }
            }
            // dưới nước, đi vào mép đá: tự bật lên (bám mép), khỏi phải canh nút
            bool climbOut = wet && c.ground && c.hasWall && mag > 0.1f && -(mx * c.wallN.x + mz * c.wallN.z) > 0.4f;
            if ((c.jumpBuf > 0 && c.coyote > 0) || climbOut)
            {
                c.vel.y = climbOut ? MV.jump * 0.86f : MV.jump;
                if (climbOut) { c.vel.x = -c.wallN.x * 2.6f; c.vel.z = -c.wallN.z * 2.6f; }
                c.airCap = MathF.Min(VuotRun + 0.15f, MathF.Max(Hyp2(c.vel.x, c.vel.z), 0)); if (c.airCap < VuotRun) c.airCap = 0;
                c.ground = false; c.coyote = 0; c.jumpBuf = 0; Sfx("leap", c.pos); c.leapT = 0.5f;
            }
        }
        // ---------------- điều khiển quái: chậm, lội được, không leo / vồ
        void CtlVuotHunter(Char c, float dt)
        {
            var I = c.inp; var MV = Tuning.Move;
            if (!c.infected && releaseT > 0) { c.vel.x = c.vel.z = 0; return; }
            if (c.stunT > 0 || c.ripT > 0) { float f = MathF.Exp(-8 * dt); c.vel.x *= f; c.vel.z *= f; return; }
            c.climbing = false; c.coyote = MathF.Max(0, c.coyote - dt); if (c.ground) c.coyote = MV.coyote;
            float mx = I.x, mz = I.z; float ml = Hyp2(mx, mz); float mag = MathF.Min(1, ml); if (ml > 1e-3f) { mx /= ml; mz /= ml; }
            if (mag > 0.1f && !(c.isPlayer && I.face.HasValue && I.fp)) c.yaw += AngD(c.yaw, MathF.Atan2(mx, mz)) * MathF.Min(1, 10 * dt);
            if (c.isPlayer && I.fp && I.face.HasValue) c.yaw += AngD(c.yaw, I.face.Value) * MathF.Min(1, 16 * dt);
            // lội nước chỉ bằng một nửa: khỉ nhảy đá nhanh hơn quái lội thẳng
            float top = (I.sprint ? VuotMonRun : VuotMonWalk) * (c.holding != null ? 0.6f : 1) * (InWater(c) ? VuotMonWade : 1) * mag;
            if (c.ground)
            {
                float prev = c.gait; float sp0 = Hyp2(c.vel.x, c.vel.z); c.gait = prev + dt * (0.9f + sp0 * 0.3f);
                if (mag > 0.1f && MathF.Floor(c.gait * 2) != MathF.Floor(prev * 2)) Sfx(InWater(c) ? "wade" : "step", c.pos);
                float dvx = mx * top - c.vel.x, dvz = mz * top - c.vel.z, dl = Hyp2(dvx, dvz), acc = 24 * dt;
                if (dl > acc) { dvx *= acc / dl; dvz *= acc / dl; }
                c.vel.x += dvx; c.vel.z += dvz;
            }
            bool up = c.ground && c.hasWall && mag > 0.1f && -(mx * c.wallN.x + mz * c.wallN.z) > 0.4f;
            if ((I.jump && c.coyote > 0) || up) { c.vel.y = MV.jump * 0.9f; c.ground = false; c.coyote = 0; Sfx("leap", c.pos); }
            // tóm khỉ đứng sát, đang cầm thì Tấn công để giết, Thả để buông
            if (c.holding != null)
            {
                if ((I.emote || I.drop) && c.killK == 0) { LetGo(c); I.emote = false; I.drop = false; }
                if (I.slash) StartKill(c, 0);
            }
            else if (I.grab && c.grabCd <= 0 && c.limb == 0) TryGrab(c, false);
        }

        // ---------------- bot khỉ: đi theo tuyến đá, tới mép thì nhảy
        void AiVuotMonkey(Char c, float dt)
        {
            var I = c.inp; I.x = I.z = 0; I.sprint = true; I.jump = false; I.fire = false;
            BotThrow(c);
            var R = world.src?.route; if (R == null || R.Length < 10 || c.vRoute < 0 || c.grabbedBy != null) return;
            int n = R.Length / 5;
            // điểm hiện tại: điểm gần nhất của tuyến mình ở phía trước (chỉ tiến)
            int Next(int from) { for (int k = from + 1; k < n; k++) if ((int)R[k * 5 + 3] == c.vRoute) return k; return -1; }
            if (c.vIdx <= 0 || (int)R[c.vIdx * 5 + 3] != c.vRoute) { c.vIdx = Next(-1); }
            int cur = c.vIdx, nx = Next(cur); if (cur < 0) return;
            // đã tới điểm kế (đứng trên đá đó) thì tiến lên
            if (nx >= 0 && c.ground && Hyp2(R[nx * 5] - c.pos.x, R[nx * 5 + 2] - c.pos.z) < 1.1f && c.pos.y > R[nx * 5 + 1] - 0.3f) { c.vIdx = cur = nx; nx = Next(cur); }
            if (nx < 0) { I.x = 0; I.z = -1; return; } // bến cuối: chạy về vạch đích
            float tx = R[nx * 5], tz = R[nx * 5 + 2], dx = tx - c.pos.x, dz = tz - c.pos.z, d = Hyp2(dx, dz); if (d < 1e-4f) return;
            I.x = dx / d; I.z = dz / d;
            var P = DiffFor(c);
            bool wet = InWater(c);
            float ty = R[nx * 5 + 1];
            if (!c.ground && c.vel.y < 6.5f && c.vel.y > -12f && !wet && c.vWetT <= 0)
            {
                // trên không: bot canh hướng tới đá kế (như người chơi lái phím giữa không trung), không nhanh hơn tốc độ chạy
                float g = Tuning.Gravity, disc = c.vel.y * c.vel.y + 2 * g * (c.pos.y - ty);
                if (disc > 0)
                {
                    float t = (c.vel.y + MathF.Sqrt(disc)) / g;
                    if (t > 0.05f)
                    {
                        float cap = VuotRun + 0.15f, vx = dx / t, vz = dz / t, sp = Hyp2(vx, vz); if (sp > cap) { vx *= cap / sp; vz *= cap / sp; }
                        float k = MathF.Min(1, (c.vMiss ? 1.5f : 9f) * dt); c.vel.x += (vx - c.vel.x) * k; c.vel.z += (vz - c.vel.z) * k;
                        I.x = I.z = 0;
                    }
                }
                return;
            }
            if (c.ground && !wet && c.jumpBuf <= 0)
            {
                // dò trước mặt 0,45 m theo hướng đá kế: hết đá (hụt xuống) thì nhảy
                float Probe(float a) => world.RayHit(new V3(c.pos.x + I.x * a, c.pos.y + 0.4f, c.pos.z + I.z * a), V3.Down, 1.6f);
                float h = Probe(0.3f);
                if (h > 0.55f && d > 1.0f && ty < c.pos.y + 1.6f)
                {
                    // đá kế trong tầm, hoặc dò thấy chỗ đáp khô trong tầm nhảy (đá to / bến lớn)
                    bool ok = d < 4.3f + MathF.Max(0, c.pos.y - ty) * 0.9f;
                    for (float L = 2.0f; !ok && L <= 3.5f; L += 0.25f)
                    {
                        var lo = new V3(c.pos.x + I.x * L, c.pos.y + 2.5f, c.pos.z + I.z * L);
                        float lh = world.RayHit(lo, V3.Down, 6f); if (lh < 6f && lo.y - lh > Water + 0.1f && lo.y - lh < c.pos.y + 1.2f) ok = true;
                    }
                    // chưa thấy chỗ đáp: chạy tiếp tới sát mép rồi mới bật (lấy hết đà)
                    if (ok || Probe(0.05f) > 0.55f || c.vWait > 0.6f)
                    {
                        I.jump = true; c.vWait = 0;
                        // bot đôi khi nhảy hụt (bot dễ hụt nhiều hơn): không canh hướng trên không
                        float miss = P.think > 0.6f ? 0.06f : P.think > 0.35f ? 0.035f : 0.015f;
                        c.vMiss = Rng.F() < miss;
                    }
                    else c.vWait += dt;
                }
            }
            if (wet)
            {
                // dưới nước: bơi về đá gần nhất trên tuyến (điểm hiện tại hoặc kế)
                float cx = R[cur * 5] - c.pos.x, cz = R[cur * 5 + 2] - c.pos.z, cd = Hyp2(cx, cz);
                if (cd < d && cd > 1e-3f) { I.x = cx / cd; I.z = cz / cd; }
            }
        }
        // ---------------- bot quái (bản 45): không nhìn thấy khỉ, lần theo tiếng nước và tiếng bước trên đá.
        // Khỉ chạm nước mà leo kịp: quái ở lại đá phía sau khỉ, đi qua đi lại canh. Nghe sỏi rơi thì lao tới rình (ném liên tục thì quen, bỏ qua).
        // Đông khỉ: hai quái chia hai khúc hồ. Còn ít khỉ: hai quái dồn lại kẹp đám khỉ còn lại (một con trước, một con sau).
        void AiVuotHunter(Char c, float dt)
        {
            var I = c.inp; I.x = I.z = 0; I.sprint = true; I.grab = false; I.slash = false;
            if (!c.infected && releaseT > 0) return;
            if (c.vIgnoreT > 0) c.vIgnoreT -= dt;
            if (c.holding != null)
            {
                if (!c.holding.vFaced) { c.holding.vFaced = true; c.ai.atkT = VuotFace; Sfx("roar", c.pos); Push(new Ev("roar") { id = c.id }); Push(new Ev("face") { id = c.holding.id, by = c.id }); }
                c.ai.atkT -= dt; if (c.ai.atkT <= 0) { c.ai.atkT = 0.4f; I.slash = true; } return;
            }
            c.ai.atkT = Rng.F(0.4f, 0.9f);
            // khỉ đang ở dưới nước gần đó: nghe tiếng lội, đuổi theo
            Char best = null; float bd = VuotHearCub;
            foreach (var m in chars) { if (!IsPrey(m) || m.grabbedBy != null || !InWater(m)) continue; float d = Hyp2(m.pos.x - c.pos.x, m.pos.z - c.pos.z); if (d < bd) { bd = d; best = m; } }
            if (best != null)
            {
                ClearLure(c);
                float dx = best.pos.x - c.pos.x, dz = best.pos.z - c.pos.z, l = Hyp2(dx, dz); if (l < 1e-4f) return;
                I.x = dx / l; I.z = dz / l;
                if (l < c.r + best.r + 0.9f && MathF.Abs(best.pos.y - c.pos.y) < 1.6f && c.grabCd <= 0) I.grab = true;
                return;
            }
            // vừa lao tới chỗ sỏi rơi: đứng rình, đảo mắt quanh; không thấy gì thì một lúc sau bỏ qua tiếng sỏi
            if (c.vLure != null)
            {
                c.vLureT -= dt; c.yaw += dt * 1.4f * MathF.Sin(c.vLureT * 2.3f);
                if (c.vLureT <= 0) { ClearLure(c); c.vIgnoreT = VuotLureIgnore; }
                return;
            }
            // canh khỉ vừa thoát nước: đứng ở đá phía sau khỉ, đi qua đi lại
            if (c.vCheckT > 0 && c.vCheck != null) { CheckStep(c, dt, I); return; }
            int alive = chars.Count(m => IsPrey(m) && !m.monster);
            V3 home = Home(c, alive);
            // nghe tiếng bước / tiếp đất trên đá gần đó: ra rình dưới nước ngay phía trước khỉ (chỗ nó sắp nhảy qua)
            Char step = null; float sd = VuotHearStep;
            foreach (var m in chars)
            {
                if (!IsPrey(m) || m.grabbedBy != null || m.monster) continue;
                if (alive >= VuotSplit && MathF.Abs(m.pos.z - home.z) > VuotZone) continue; // đông khỉ: chỉ lo khúc hồ của mình
                float d = Hyp2(m.pos.x - c.pos.x, m.pos.z - c.pos.z); if (d < sd) { sd = d; step = m; }
            }
            if (step != null)
            {
                var ahead = new V3(step.pos.x + MathF.Sin(c.id * 1.7f) * 1.5f, c.pos.y, step.pos.z - VuotAhead);
                float dx = ahead.x - c.pos.x, dz = ahead.z - c.pos.z, l = Hyp2(dx, dz);
                if (l > 0.8f) { I.x = dx / l; I.z = dz / l; }
                else { var f = step.pos - c.pos; c.yaw = MathF.Atan2(f.x, f.z); }
                return;
            }
            Wander(c, dt, home.z, I);
        }
        public const float VuotLureIgnore = 6f, VuotHearStep = 22f, VuotAhead = 5f, VuotZone = 60f, VuotCheck = 7f; public const int VuotSplit = 4;
        // chỗ quái canh: đông khỉ thì mỗi con một khúc hồ; còn ít thì dồn về đám khỉ còn lại, con đầu đứng chặn phía trước, con sau bám phía sau
        V3 Home(Char c, int alive)
        {
            float z0 = world.markers.monster.Count > 0 ? world.markers.monster[0].z : c.pos.z;
            float own = c.id == 0 ? z0 : VuotSpawn2(c.pos).z;
            if (alive >= VuotSplit || alive == 0) return new V3(c.pos.x, c.pos.y, own);
            float sz = 0; int n = 0; foreach (var m in chars) if (IsPrey(m) && !m.monster) { sz += m.pos.z; n++; }
            float mid = sz / n, k = Clamp01f((VuotSplit - alive) / (float)(VuotSplit - 1)); // càng ít khỉ càng dồn sát
            float target = mid + (c.id == 0 ? 6f : -8f); // đích ở phía -z: con thứ hai chặn phía trước
            return new V3(c.pos.x, c.pos.y, own + (target - own) * (0.5f + 0.5f * k));
        }
        static float Clamp01f(float x) => x < 0 ? 0 : x > 1 ? 1 : x;
        // bắt đầu canh: điểm ngay sau lưng khỉ (phía bến xuất phát, +z), trên đá hoặc dưới nước
        public int checksN; // số lần quái ở lại canh (thống kê cho bộ chạy thử)
        void StartCheck(Char m, Char c)
        {
            if (!m.bot) return;
            checksN++;
            m.vCheck = new V3(c.pos.x, c.pos.y, c.pos.z + 2.4f); m.vCheckT = VuotCheck; m.vPace = 0; m.vPaceT = 0; ClearLure(m);
        }
        void CheckStep(Char c, float dt, Inp I)
        {
            c.vCheckT -= dt; c.vPaceT -= dt;
            // khỉ đang canh nhảy sang đá khác (gần): dời chỗ canh theo, vẫn đứng sau lưng nó
            Char near = null; float nd = 9f;
            foreach (var m in chars) { if (!IsPrey(m) || m.monster || m.grabbedBy != null) continue; float d = Hyp2(m.pos.x - c.vCheck.Value.x, m.pos.z - (c.vCheck.Value.z - 2.4f)); if (d < nd) { nd = d; near = m; } }
            if (near != null && near.ground && !InWater(near)) c.vCheck = new V3(near.pos.x, near.pos.y, near.pos.z + 2.4f);
            if (c.vPaceT <= 0) { c.vPace = c.vPace == 0 ? 1 : -c.vPace; c.vPaceT = Rng.F(1.2f, 1.9f); }
            var tgt = new V3(c.vCheck.Value.x + c.vPace * 1.8f, c.pos.y, c.vCheck.Value.z);
            float dx = tgt.x - c.pos.x, dz = tgt.z - c.pos.z, l = Hyp2(dx, dz);
            if (l > 0.4f) { I.x = dx / l; I.z = dz / l; I.sprint = l > 3; }
            if (near != null && l < 1.2f) { var f = near.pos - c.pos; c.yaw = MathF.Atan2(f.x, f.z); }
            if (c.vCheckT <= 0) c.vCheck = null;
        }
    }
}
