// Bản 44: Vượt nước, sỏi dụ quái.
// Quái dưới hồ không nhìn thấy khỉ: nó chỉ định hướng bằng tiếng nước (khỉ chạm nước, sỏi rơi xuống nước).
// Mỗi khỉ con có VuotStones viên sỏi, chuột phải (điện thoại: nút Ném sỏi) ném theo hướng nhìn.
// Sỏi rơi xuống nước: quái rảnh gần nhất trong tầm nghe lao tới chỗ đó, đứng rình một lúc rồi mới đi tiếp.
// Sỏi trúng đá / bờ: chỉ kêu "cạch", không dụ được quái.
using System;
using System.Collections.Generic;
using System.Linq;
using static TDM.Core.MathX;

namespace TDM.Core
{
    public class Stone { public V3 p, v; public int by; public float t; }

    public partial class Game
    {
        public const int VuotStones = 5;
        public const float VuotThrowCd = 0.8f, VuotThrowSpeed = 15f, VuotThrowUp = 3.2f, VuotHear = 80f, VuotLureWait = 2.6f, VuotHearCub = 14f;
        public readonly List<Stone> stonesFly = new List<Stone>();

        void InitStones()
        {
            stonesFly.Clear();
            foreach (var c in chars) { c.stones = c.monster ? 0 : VuotStones; c.throwCd = 0; c.vLure = null; c.vLureGo = false; c.vLureT = 0; c.vWandT = 0; c.vCheck = null; c.vCheckT = 0; c.vIgnoreT = 0; }
        }

        // khỉ ném sỏi theo hướng nhắm (người chơi: hướng camera; bot: hướng tự chọn)
        void ThrowStone(Char c, V3? aim)
        {
            if (c.stones <= 0 || c.throwCd > 0 || c.grabbedBy != null || !IsPrey(c)) return;
            V3 d;
            if (aim.HasValue) d = aim.Value;
            else d = new V3(MathF.Sin(c.yaw), 0.3f, MathF.Cos(c.yaw));
            float l = d.Length; if (l < 1e-3f) return; d = d * (1 / l);
            var p = new V3(c.pos.x, c.pos.y + c.r + c.h + 0.1f, c.pos.z) + new V3(d.x, 0, d.z) * 0.35f;
            var v = d * VuotThrowSpeed + new V3(0, VuotThrowUp, 0);
            c.stones--; c.throwCd = VuotThrowCd;
            c.yaw = MathF.Atan2(d.x, d.z); c.throwFaceT = 0.45f; // bản 46: quay người theo hướng ném (hướng màn hình), giữ hướng đó một lúc
            stonesFly.Add(new Stone { p = p, v = v, by = c.id });
            Sfx("throw", c.pos); Push(new Ev("stone") { id = c.id, p = p, dir = v });
        }

        public void TestThrow(Char c, V3 dir) { c.throwCd = 0; ThrowStone(c, dir); } // chỉ dùng cho bộ chụp ảnh thử
        // bộ chụp ảnh thử: tìm hướng ném mà sỏi rơi xuống nước (không trúng đá), ưu tiên hướng gần "want"
        public V3 WaterThrowDir(Char c, V3 want)
        {
            V3 best = want; float bs = -1e9f;
            for (int a = 0; a < 24; a++)
                for (int e = 0; e < 3; e++)
                {
                    float yaw = a * MathF.PI / 12, up = 0.15f + e * 0.2f;
                    var d = new V3(MathF.Sin(yaw), up, MathF.Cos(yaw)).Normalized;
                    var p = new V3(c.pos.x, c.pos.y + c.r + c.h + 0.1f, c.pos.z) + new V3(d.x, 0, d.z) * 0.35f; var v = d * VuotThrowSpeed + new V3(0, VuotThrowUp, 0);
                    bool wet = false;
                    for (int k = 0; k < 300; k++)
                    {
                        var np = p + v * DT; v.y -= Tuning.Gravity * DT; var sg = np - p; float L = sg.Length;
                        if (L > 1e-5f && world.RayHit(p, sg * (1 / L), L) < L && np.y > Water) break;
                        if (np.y <= Water) { wet = true; break; }
                        p = np;
                    }
                    if (!wet) continue;
                    float sc = d.x * want.x + d.z * want.z; if (sc > bs) { bs = sc; best = d; }
                }
            return best;
        }
        void StepStones(float dt)
        {
            if (!Vuot) return;
            foreach (var c in chars) { if (c.throwCd > 0) c.throwCd = MathF.Max(0, c.throwCd - dt); if (c.throwFaceT > 0) c.throwFaceT = MathF.Max(0, c.throwFaceT - dt); }
            float wy = Water;
            for (int i = stonesFly.Count - 1; i >= 0; i--)
            {
                var s = stonesFly[i]; s.t += dt;
                var np = s.p + s.v * dt; s.v.y -= Tuning.Gravity * dt;
                var seg = np - s.p; float L = seg.Length;
                if (L > 1e-5f)
                {
                    float h = world.RayHit(s.p, seg * (1 / L), L);
                    if (h < L)
                    {
                        var hp = s.p + seg * (h / L);
                        if (hp.y > wy + 0.02f) { Sfx("clack", hp); stonesFly.RemoveAt(i); continue; } // trúng đá / bờ: không dụ được
                        np = hp;
                    }
                }
                if (np.y <= wy)
                {
                    // điểm sỏi chạm mặt nước
                    float k = MathF.Abs(np.y - s.p.y) > 1e-4f ? Cl01((s.p.y - wy) / (s.p.y - np.y)) : 1;
                    var at = s.p + (np - s.p) * k; at.y = wy;
                    Sfx("splash", at); Push(new Ev("splash") { p = at });
                    Lure(at);
                    stonesFly.RemoveAt(i); continue;
                }
                s.p = np;
                if (s.t > 5 || s.p.y < wy - 30) stonesFly.RemoveAt(i);
            }
        }
        static float Cl01(float x) => x < 0 ? 0 : x > 1 ? 1 : x;

        // tiếng sỏi rơi nước: quái máy rảnh gần nhất (trong tầm nghe) lao tới chỗ đó
        public string lureWhy = ""; // bản 44f: lý do lần dụ gần nhất (ghi vào ảnh thử)
        void Lure(V3 at)
        {
            if (releaseT > 0) { lureWhy = "quai con bi nhot"; return; }
            // ưu tiên quái rảnh; không có thì lấy quái đang lao dọa (khỉ đã lên bờ / chưa hết giờ): cú lao dọa chỉ để hù
            Char best = null; float bd = VuotHear; bool busy = false; var why = new System.Text.StringBuilder();
            foreach (var m in chars)
            {
                if (!IsHunter(m) || !m.bot) continue;
                float d = Hyp2(m.pos.x - at.x, m.pos.z - at.z);
                if (m.holding != null) { why.Append(m.name).Append(": dang cam khi; "); continue; }
                if (m.vCheck != null && m.vCheckT > 0) { why.Append(m.name).Append(": dang canh sau khi; "); continue; } // bản 46b: đang canh đá sau lưng khỉ thì không bị sỏi dụ đi
                if (m.vIgnoreT > 0) { why.Append(m.name).Append(": vua bi lua, bo qua; "); continue; } // bản 45: quái quen trò ném sỏi liên tục
                bool scare = m.vRush != null && m.vScare && !m.vRush.vDoom && m.vFaceT <= 0;
                if (m.vRush != null && !scare) { why.Append(m.name).Append(": dang lao giet; "); continue; }
                if (d >= VuotHear) { why.Append(m.name).Append($": xa {d:0} m; "); continue; }
                if (best == null || (busy && !scare) || ((busy == scare) && d < bd)) { best = m; bd = d; busy = scare; }
            }
            if (best == null) { lureWhy = why.ToString(); return; }
            if (busy) { best.vRush = null; best.vScare = false; }
            // đáy hồ ngay dưới chỗ sỏi rơi
            float probe = world.RayHit(new V3(at.x, at.y + 0.3f, at.z), V3.Down, 30f);
            float fy = probe < 30f ? at.y + 0.3f - probe : best.pos.y;
            best.vCheck = null; best.vCheckT = 0;
            best.vLure = new V3(at.x, fy, at.z); best.vLureGo = true; best.vLureT = VuotLureWait; best.stunT = 0; best.climbing = false;
            lureWhy = best.name + (busy ? " (bo cu lao doa)" : "") + $" cach {bd:0} m";
            Sfx("growl", best.pos); Push(new Ev("roar") { id = best.id });
        }
        // quái đang lao tới chỗ sỏi: bay thẳng (như cú lao khi khỉ chạm nước), tới nơi thì đứng rình
        bool LureStep(Char m, float dt)
        {
            if (m.vLure == null || m.vRush != null) { m.vLureGo = false; return false; }
            var d = m.vLure.Value - m.pos; float L = d.Length;
            if (L < 0.5f) { m.vLureGo = false; m.vel = V3.Zero; return true; }
            m.yaw = MathF.Atan2(d.x, d.z); m.vel = V3.Zero; m.climbing = false;
            float step = MathF.Min(L, VuotScare * dt); m.pos += d * (step / L); m.lungeT = 0.2f;
            return true;
        }
        // quái bị tiếng khỉ chạm nước gọi đi: bỏ chỗ sỏi đang rình
        static void ClearLure(Char m) { m.vLure = null; m.vLureGo = false; m.vLureT = 0; }

        // bot khỉ: khi quái ở gần thì ném sỏi ra xa (về phía sau / sang bên) để kéo quái đi
        void BotThrow(Char c)
        {
            if (c.stones <= 0 || c.throwCd > 0 || !c.ground || InWater(c) || releaseT > 0) return;
            Char near = null; float nd = 20f;
            foreach (var m in chars) { if (!IsHunter(m)) continue; float d = Hyp2(m.pos.x - c.pos.x, m.pos.z - c.pos.z); if (d < nd) { nd = d; near = m; } }
            if (near == null || Rng.F() > 0.02f) return;
            // ném về phía sau tuyến (đích ở phía -z) và lệch sang bên, xa khỏi chỗ mình sắp nhảy
            float sx = near.pos.x > c.pos.x ? -1 : 1;
            var a = new V3(sx * Rng.F(0.3f, 0.8f), 0.35f, 1f); float l = a.Length; a = a * (1 / l);
            c.inp.fire = true; c.inp.aim = a;
        }

        // quái máy đi lòng vòng quanh khúc hồ của mình khi không nghe thấy gì
        void Wander(Char c, float dt, float homeZ, Inp I)
        {
            c.vWandT -= dt;
            float hx = world.markers.monster.Count > 0 ? world.markers.monster[0].x : c.pos.x;
            if (c.vWandT <= 0 || Hyp2(c.vWand.x - c.pos.x, c.vWand.z - c.pos.z) < 1.2f)
            {
                c.vWandT = Rng.F(5f, 9f);
                c.vWand = new V3(hx + Rng.F(-9f, 9f), c.pos.y, homeZ + Rng.F(-22f, 22f));
            }
            float dx = c.vWand.x - c.pos.x, dz = c.vWand.z - c.pos.z, l = Hyp2(dx, dz); if (l < 1e-3f) return;
            I.x = dx / l * 0.7f; I.z = dz / l * 0.7f; I.sprint = false;
        }
    }
}
