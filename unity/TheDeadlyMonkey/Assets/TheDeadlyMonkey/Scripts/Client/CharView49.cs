// Bản 49: hoạt ảnh hoá quái. Chỉ là hình, luật chơi nằm ở Core/GameV49.cs (turnT đếm ngược từ TURN_D, tới TURN_SWAP thì đổi model).
// Đoạn 1 (khỉ con, 1,5 giây): gập người ôm bụng, co giật mạnh dần, lông ngả xanh và mắt phát sáng, bị nhấc khỏi sàn, ưỡn ngược ra sau, thân phình giật từng nhịp.
// Đoạn 2 (khỉ quái, 1,1 giây): bung ra từ dáng co rúm, vọt to quá cỡ rồi thu về, ngửa cổ gầm lên, rùng mình một cái rồi đi săn.
using TDM.Core;
using TDM.Rig;
using UnityEngine;
using V3 = TDM.Core.V3;

namespace TDM.Client
{
    public partial class CharView
    {
        bool turning, turnSick;
        static float Smooth(float a, float b, float x) { float k = Mathf.Clamp01((x - a) / (b - a)); return k * k * (3 - 2 * k); }
        // gọi sau rig.Pose: xoay thêm xương và bóp / kéo cả thân
        void TurnPose(float time)
        {
            var w = rig.wrap; w.scale = new V3(1, 1, 1); turning = true;
            RNode spine = rig.Bone("Spine"), head = rig.Bone("Head"), fl = rig.Bone("ForearmL"), fr = rig.Bone("ForearmR");
            float n1 = Mathf.Sin(time * 47 + c.id) * 0.6f + Mathf.Sin(time * 71 + c.id * 2) * 0.4f, n2 = Mathf.Sin(time * 59 + c.id * 3) * 0.6f + Mathf.Sin(time * 83) * 0.4f;
            void Add(RNode b, float x, float y, float z) { if (b != null) b.rot = b.rot * Q.Euler(x, y, z, "YXZ"); }
            if (!c.infected)
            {
                float u = Mathf.Clamp01((Game.TURN_D - c.turnT) / (Game.TURN_D - Game.TURN_SWAP));
                float curl = Smooth(0, 0.22f, u) * (1 - Smooth(0.42f, 0.62f, u)), arch = Smooth(0.45f, 0.75f, u), amp = 0.05f + 0.3f * u * u;
                // từng nhịp phình: ba cú giật ở 0,3 / 0,55 / 0,8 rồi căng phồng ngay trước khi đổi
                float beat = 0; foreach (var b in BEATS) { float d = (u - b) / 0.09f; if (d > 0 && d < 4) beat += Mathf.Exp(-d) * Mathf.Min(1, d * 4); }
                Add(spine, 0.75f * curl - 0.6f * arch + 0.12f * n1 * u, 0.2f * n2 * u, 0.16f * n1 * u);
                Add(head, 0.5f * curl - 0.75f * arch + amp * n2, amp * 1.4f * n1, amp * n2);
                Add(fl, amp * 1.6f * n1, 0, amp * n2); Add(fr, amp * 1.6f * n2, 0, amp * n1);
                float grow = 1 + 0.16f * Smooth(0.7f, 1, u) + 0.14f * beat;
                w.scale = new V3(grow * (1 + 0.05f * n1 * u), grow * (1 - 0.12f * curl), grow * (1 + 0.05f * n2 * u));
                w.pos = new V3(w.pos.x + 0.035f * n1 * u, w.pos.y + 0.45f * Smooth(0.5f, 0.95f, u) + 0.03f * n2 * u, w.pos.z + 0.035f * n2 * u);
                w.rot = w.rot * Q.Euler(-0.3f * arch, 0, 0.09f * n1 * u, "YXZ");
                // nửa sau: lông ngả xanh, mắt sáng (vật liệu dùng chung, chỉ đổi một lần)
                if (!turnSick && u > 0.4f) { turnSick = true; Dress(false, true, null, null); }
            }
            else
            {
                float v = Mathf.Clamp01(1 - c.turnT / Game.TURN_SWAP), pop = Smooth(0, 0.2f, v), over = Mathf.Exp(-v * 5) * Mathf.Sin(v * 17) * 0.3f;
                float k = Mathf.Lerp(0.72f, 1, pop) + over, shake = (1 - v) * 0.12f, roar = Smooth(0.12f, 0.3f, v) * (1 - Smooth(0.72f, 1, v));
                Add(spine, 0.55f * (1 - pop) - 0.45f * roar + shake * n1, shake * n2, 0);
                Add(head, 0.4f * (1 - pop) - 0.6f * roar + shake * n2, roar * 0.16f * n1, shake * n1);
                w.scale = new V3(k * (1 + 0.25f * (1 - pop)), k * (1 - 0.3f * (1 - pop)), k * (1 + 0.25f * (1 - pop)));
                w.pos = new V3(w.pos.x, w.pos.y + 0.45f * (1 - Smooth(0, 0.16f, v)), w.pos.z);
            }
        }
        static readonly float[] BEATS = { 0.3f, 0.55f, 0.8f };
        void TurnEnd() { if (!turning) return; turning = false; rig.wrap.scale = new V3(1, 1, 1); }
    }
}
