// Bản 43: ô đỏ lối tắt của quái trên map Mất Điện (Doc-toi.txt): quái đứng lên ô đỏ ở sảnh dưới,
// sau 1,65 giây cảnh báo (tiếng nén khí) thì được đưa lên ô ra ở sàn trên phía đông / tây. Mỗi ô nghỉ 32 giây. Chỉ quái dùng được.
using System;
using static TDM.Core.MathX;

namespace TDM.Core
{
    public partial class Game
    {
        public const float LiftWarn = 1.65f, LiftCool = 32f;
        public float[] liftCd = new float[0];

        void StepLifts(float dt)
        {
            var L = world.markers.lifts; if (L.Count == 0) return;
            if (liftCd.Length != L.Count) liftCd = new float[L.Count];
            for (int i = 0; i < liftCd.Length; i++) if (liftCd[i] > 0) liftCd[i] -= dt;
            foreach (var c in chars)
            {
                if (!IsHunter(c)) { c.liftT = 0; c.liftIdx = -1; continue; }
                if (c.liftIdx >= 0)
                {
                    var a = L[c.liftIdx];
                    c.inp.x = c.inp.z = 0; c.vel.x = c.vel.z = 0;
                    c.liftT -= dt;
                    if (c.liftT <= 0)
                    {
                        c.pos = new V3(a[3], a[4] + 0.02f, a[5]); c.prev = c.pos; c.vel = V3.Zero; c.climbing = false;
                        Sfx("liftgo", c.pos); c.liftIdx = -1; c.liftT = 0;
                    }
                    continue;
                }
                if (releaseT > 0 || c.holding != null || c.grabbedBy != null) continue;
                for (int i = 0; i < L.Count; i++)
                {
                    var a = L[i];
                    if (liftCd[i] > 0 || Hyp2(c.pos.x - a[0], c.pos.z - a[2]) > 1.1f || MathF.Abs(c.pos.y - a[1]) > 0.7f) continue;
                    c.liftIdx = i; c.liftT = LiftWarn; liftCd[i] = LiftCool;
                    Sfx("lift", new V3(a[3], a[4], a[5])); Push(new Ev("lift") { id = c.id, p = new V3(a[3], a[4], a[5]) });
                    foreach (var p in chars) if (p.isPlayer && !p.monster && p.alive && !p.escaped && MathF.Abs(p.pos.y - a[4]) < 3 && Hyp2(p.pos.x - a[3], p.pos.z - a[5]) < 30) Banner(p.id, "CẢNH BÁO: QUÁI ĐANG LÊN BẰNG LỐI TẮT!");
                    break;
                }
            }
        }
        // bot quái ở sảnh dưới đang đuổi / nghe khỉ ở sàn trên: đi tới ô đỏ gần mục tiêu nếu ô đang sẵn sàng
        void LiftSteer(Char c)
        {
            var L = world.markers.lifts; if (L.Count == 0 || liftCd.Length != L.Count) return;
            if (c.liftIdx >= 0) { c.inp.x = c.inp.z = 0; return; }
            var t = c.ai.target; if (t == null || !t.alive || c.pos.y > 0.8f || t.pos.y < 4.5f || c.holding != null) return;
            int best = -1; float bd = 1e9f;
            for (int i = 0; i < L.Count; i++) { if (liftCd[i] > 0) continue; float d = Hyp2(t.pos.x - L[i][3], t.pos.z - L[i][5]); if (d < bd) { bd = d; best = i; } }
            if (best < 0 || bd > 30) return;
            var a = L[best]; float dx = a[0] - c.pos.x, dz = a[2] - c.pos.z, l = Hyp2(dx, dz); if (l < 1e-3f || l > 18) return;
            c.inp.x = dx / l; c.inp.z = dz / l; c.inp.sprint = true;
        }
    }
}
