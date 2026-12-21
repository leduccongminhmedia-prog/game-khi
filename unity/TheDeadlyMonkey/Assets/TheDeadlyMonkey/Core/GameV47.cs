// Bản 47: khỉ con đu trần bằng hai tay (như đu xà, nhưng di chuyển được khắp mặt trần).
// - Bám: đang leo tường mà lên sát trần, hoặc đang nhảy lên gần trần và bấm nhảy thêm lần nữa.
// - Đu: kéo cần đi theo mọi hướng, tay thay nhau với lên; tốn sức như đu xà.
// - Buông: bấm nhảy / thả, hết sức, bị choáng, hết trần phía trên (trần đổi độ cao) hoặc trần quá thấp.
// Chỉ khỉ con người chơi (khỉ máy không tự đu), mất một tay thì không đu được. Không có ở Vượt nước.
using System;
using static TDM.Core.MathX;

namespace TDM.Core
{
    public partial class Game
    {
        public const float CeilHang = 1.85f, CeilReach = 0.3f, CeilWalk = 2.3f, CeilRun = 3.0f, CeilMinRoom = 2.7f, CeilDrain = 4.5f;

        // độ cao mặt dưới trần ngay trên đầu khỉ (NaN nếu không có trần trong tầm)
        float CeilAbove(Char c, float range)
        {
            var o = new V3(c.pos.x, c.pos.y + 0.6f, c.pos.z);
            float h = world.RayHit(o, Up, range);
            return h < range ? o.y + h : float.NaN;
        }
        // thử bám trần; true nếu vừa bám
        bool TryCeil(Char c)
        {
            if (c.bot || c.arms < 2 || c.ground || c.climbCd > 0 || c.piggy != null || c.carrying || c.stamina < 8 || c.tired) return false;
            var I = c.inp;
            if (!(c.climbing || (I.jump && c.vel.y > -2f))) return false;
            float cy = CeilAbove(c, CeilHang + CeilReach);
            if (float.IsNaN(cy)) return false;
            // trần quá thấp (đu thì chân chạm đất): không bám
            float fl = world.RayHit(new V3(c.pos.x, c.pos.y + 0.3f, c.pos.z), V3.Down, 6f);
            if (fl < 6f && cy - (c.pos.y + 0.3f - fl) < CeilMinRoom) return false;
            c.ceilT = 1e-3f; c.ceilY = cy; c.climbing = false; c.autoGrip = false; c.jumpBuf = 0; c.glideT = 0; c.flipT = 0; c.dashT = 0;
            if (c.hasWall) { c.vel.x = c.wallN.x * 1.2f; c.vel.z = c.wallN.z * 1.2f; } // rời tường một chút
            c.st.swings++; Sfx("climb", c.pos);
            return true;
        }
        void ReleaseCeil(Char c, bool push)
        {
            c.ceilT = 0; c.climbCd = 0.45f; c.jumpBuf = 0; c.coyote = 0;
            if (push) { c.vel.y = MathF.Min(c.vel.y, -1f); c.leapT = 0.3f; Sfx("leap", c.pos); }
        }
        // một bước đu trần
        void CeilStep(Char c, float dt, float mx, float mz, float mag, bool spr)
        {
            var I = c.inp; c.ceilT += dt;
            c.stamina = MathF.Max(0, c.stamina - (spr ? CeilDrain * 1.8f : CeilDrain) * dt);
            float cy = CeilAbove(c, CeilHang + CeilReach + 0.3f);
            bool lost = float.IsNaN(cy) || MathF.Abs(cy - c.ceilY) > 0.45f;
            if (lost || c.arms < 2 || c.stamina <= 0 || ((c.jumpBuf > 0 || I.drop) && c.ceilT > 0.25f)) { ReleaseCeil(c, !lost); return; }
            c.ceilY += (cy - c.ceilY) * MathF.Min(1, dt * 10);
            float top = (spr ? CeilRun : CeilWalk) * ArmsF(c, 0.55f, 0.75f) * mag;
            float k = MathF.Min(1, (mag > 0.1f ? 7f : 5f) * dt);
            c.vel.x += (mx * top - c.vel.x) * k; c.vel.z += (mz * top - c.vel.z) * k;
            c.vel.y = (c.ceilY - CeilHang - c.pos.y) * 10;
            if (mag > 0.1f) c.yaw += AngD(c.yaw, MathF.Atan2(mx, mz)) * MathF.Min(1, 10 * dt);
            float prev = c.gait, sp = Hyp2(c.vel.x, c.vel.z);
            c.gait = prev + dt * (sp > 0.3f ? 0.9f + sp * 0.35f : 0.1f);
            if (MathF.Floor(c.gait * 2) != MathF.Floor(prev * 2) && sp > 0.3f) Sfx("climb", c.pos);
            c.ground = false; c.coyote = 0; c.climbing = false;
        }
    }
}
