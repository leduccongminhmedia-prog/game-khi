// Bản 24: vẽ xác khỉ và cánh tay rời theo danh sách Game.bodies (máy chủ quyết định vị trí, ai đang cầm).
// Xác dựng một lần từ lưới nhân vật lúc chết; đang bị quái cầm thì treo ở bàn tay quái, nằm dưới sàn thì nằm sấp theo hướng.
using System.Collections.Generic;
using TDM.Core;
using UnityEngine;

namespace TDM.Client
{
    public class BodiesView
    {
        class Vis { public GameObject g; public float half, len, depth = 0.4f; public bool placed; public int kind; }
        readonly Dictionary<int, Vis> vis = new Dictionary<int, Vis>();
        readonly List<int> gone = new List<int>(); readonly HashSet<int> seen = new HashSet<int>();
        public int Count => vis.Count;

        readonly Dictionary<int, int> corpseOf = new Dictionary<int, int>();
        // vị trí xác của một khỉ (máy quay lúc chết nhìn vào xác mình)
        public Vector3? CorpseOf(int cub) { if (cub >= 0 && corpseOf.TryGetValue(cub, out var id) && vis.TryGetValue(id, out var v) && v.g) return v.g.transform.position; return null; }
        public void Clear() { foreach (var v in vis.Values) if (v.g) Object.Destroy(v.g); vis.Clear(); corpseOf.Clear(); }

        public void Tick(Game G, Gore gore, System.Func<int, CharView> view, float dt)
        {
            seen.Clear();
            foreach (var b in G.bodies)
            {
                seen.Add(b.id);
                if (!vis.TryGetValue(b.id, out var v))
                {
                    // bản 48: dựng xác / tay rời là việc nặng (chụp lưới, cắt mảnh): mỗi khung tối đa một cái, và không cùng khung với cảnh xé xác
                    if (gore != null && gore.heavyFrame == Time.frameCount) continue;
                    v = Make(b, gore, view); vis[b.id] = v; if (b.kind == 0) corpseOf[b.cub] = b.id;
                }
                if (v.g == null) continue;
                Place(G, b, v, view, gore, dt);
            }
            gone.Clear(); foreach (var k in vis.Keys) if (!seen.Contains(k)) gone.Add(k);
            foreach (var k in gone) { if (vis[k].g) Object.Destroy(vis[k].g); vis.Remove(k); }
        }
        Vis Make(Body b, Gore gore, System.Func<int, CharView> view)
        {
            var v = new Vis { kind = b.kind }; var cv = view(b.cub); if (cv == null || gore == null) return v;
            try
            {
                if (b.kind == 0)
                {
                    v.g = gore.Corpse(cv, b.off, cv.vyaw);
                    var co = v.g ? v.g.GetComponent<Gore.CorpseObj>() : null; v.half = co ? co.half : 0.45f; v.depth = co ? co.depth : 0.4f;
                }
                else
                {
                    v.g = gore.Limb(cv, b.side == 1 ? "L" : "R");
                    if (v.g) { v.g.transform.SetParent(gore.root.transform, false); var lo = v.g.GetComponent<Gore.LimbObj>(); v.len = lo ? lo.len : 0.3f; }
                }
            }
            catch (System.Exception ex) { Debug.LogException(ex); }
            return v;
        }
        void Place(Game G, Body b, Vis v, System.Func<int, CharView> view, Gore gore, float dt)
        {
            var t = v.g.transform; Vector3 pos; Quaternion rot;
            Transform palm = null;
            if (b.by >= 0) { var k = view(b.by); if (k != null) palm = k.Bone(k.weapSide == "L" ? "PalmR" : "PalmL") ?? k.Bone("PalmL"); }
            var yawQ = Cv.Yaw(b.yaw);
            if (b.by >= 0)
            {
                var hp = palm ? palm.position : Cv.P(b.p);
                if (v.kind == 0) { rot = yawQ * Quaternion.Euler(0, 180, 0) * Quaternion.Euler(-12, 0, 0); pos = hp - rot * new Vector3(0, v.half * 0.85f, 0); }
                else { rot = yawQ * Quaternion.Euler(180, 0, 0); pos = hp; } // cầm cánh tay ở bàn tay, vai chúc xuống
                if (Random.value < dt * 6) gore?.Trail(pos);
                t.SetPositionAndRotation(pos, rot); v.placed = true; return;
            }
            // nằm sấp dưới sàn (trục đầu-chân nằm ngang theo hướng b.yaw)
            rot = yawQ * Quaternion.Euler(90, 0, 0);
            var c = Cv.P(b.p);
            // bản 33: xác nằm hẳn trên mặt sàn (trước đây tâm xác đặt ở tâm quả cầu va chạm nên nửa thân lún xuống sàn, trông như khỉ sống bị kẹt)
            if (v.kind == 0 && b.rest) c.y = c.y - Game.BodyR(b) + v.depth * 0.5f + 0.03f;
            pos = v.kind == 0 ? c : c - rot * new Vector3(0, v.len * 0.5f, 0);
            if (!v.placed) { t.SetPositionAndRotation(pos, rot); v.placed = true; return; }
            float k2 = 1 - Mathf.Exp(-dt * 16);
            t.SetPositionAndRotation(Vector3.Lerp(t.position, pos, k2), Quaternion.Slerp(t.rotation, rot, 1 - Mathf.Exp(-dt * 10)));
        }
    }
}
