// Vật lý có sẵn của Unity (PhysX), chỉ ở máy người chơi và chỉ để nhìn.
// Luật chơi (ai chết, ai bị ném, rơi ở đâu) vẫn do lõi TDM.Core / máy chủ quyết; ở đây chỉ có xác, mảnh thịt,
// cánh tay bị vứt lăn, va, chồng lên nhau và nảy khỏi tường cho thật.
// Map "Tầng 0" là các hộp thẳng trục nên mỗi hộp va chạm thành một BoxCollider tĩnh; cổng thoát bật/tắt theo luật chơi.
// Vật lý chạy theo kiểu Script: Phys.Step tự bước, nên khi dừng game (Pause) các mảnh cũng đứng yên.
using System.Collections.Generic;
using UnityEngine;
using TDM.Core;

namespace TDM.Client
{
    public static class Phys
    {
        public const float STEP = 1 / 60f;
        static GameObject mapGo; static float acc;
        static readonly List<(Blocker b, BoxCollider c)> gates = new List<(Blocker, BoxCollider)>();
        static World built;

        // dựng va chạm của map (gọi mỗi khi vào ván / đổi map)
        public static void Build(World w)
        {
            if (w == built && mapGo) return;
            if (mapGo) Object.Destroy(mapGo);
            gates.Clear(); built = w; acc = 0;
            Platform.ScriptPhysics();
            Physics.gravity = new Vector3(0, -18, 0); // cùng trọng lực với nhân vật trong luật chơi
            Physics.defaultSolverIterations = 8; Physics.bounceThreshold = 1.5f; Physics.sleepThreshold = 0.02f;
            mapGo = new GameObject("phys-map");
            if (w == null) return;
            float minY = float.MaxValue; Vector3 lo = Vector3.one * float.MaxValue, hi = Vector3.one * float.MinValue;
            foreach (var b in w.boxes)
            {
                Add(b); Vector3 a = Cv.P(b.min), c = Cv.P(b.max);
                minY = Mathf.Min(minY, Mathf.Min(a.y, c.y)); lo = Vector3.Min(lo, Vector3.Min(a, c)); hi = Vector3.Max(hi, Vector3.Max(a, c));
            }
            foreach (var g in w.blockers) gates.Add((g, Add(g.box)));
            // sàn an toàn dưới cùng: mảnh văng ra ngoài map không rơi mãi
            if (minY < float.MaxValue)
            {
                var f = new GameObject("floor-safe"); f.transform.SetParent(mapGo.transform, false);
                f.transform.position = new Vector3((lo.x + hi.x) / 2, minY - 0.5f, (lo.z + hi.z) / 2);
                f.AddComponent<BoxCollider>().size = new Vector3(hi.x - lo.x + 40, 1, hi.z - lo.z + 40);
            }
            Physics.SyncTransforms();
        }

        static BoxCollider Add(Box b)
        {
            Vector3 a = Cv.P(b.min), c = Cv.P(b.max), mn = Vector3.Min(a, c), mx = Vector3.Max(a, c);
            var go = new GameObject("b"); go.transform.SetParent(mapGo.transform, false); go.transform.position = (mn + mx) * 0.5f;
            var bc = go.AddComponent<BoxCollider>(); bc.size = Vector3.Max(mx - mn, Vector3.one * 0.01f);
            return bc;
        }

        // bước vật lý theo bước cố định (60 lần/giây), tối đa 4 bước một khung hình để máy yếu không bị kẹt
        public static void Step(float dt)
        {
            if (!mapGo) return;
            foreach (var (b, c) in gates) if (c && c.enabled != b.on) c.enabled = b.on;
            acc += Mathf.Min(dt, 0.1f);
            if (acc < STEP) return;
            Physics.SyncTransforms(); // mảnh đang nằm trong tay quái được dời bằng Transform
            int n = 0;
            while (acc >= STEP && n < 4) { Physics.Simulate(STEP); acc -= STEP; n++; }
            if (n == 4) acc = 0;
        }

        public static void Clear() { if (mapGo) Object.Destroy(mapGo); mapGo = null; built = null; gates.Clear(); }
    }
}
