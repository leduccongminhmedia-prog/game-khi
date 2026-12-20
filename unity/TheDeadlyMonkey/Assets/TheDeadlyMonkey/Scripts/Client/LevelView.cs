// Phần nhìn của map: mô hình map-<id>.glb (bản 36) gộp theo vật liệu (vài chục lệnh vẽ cho cả map),
// giữ màu đỉnh COLOR_0 (bóng và ánh sáng đã tính sẵn trong mô hình) nên vẽ không cần đèn thật.
// Thêm: hộp nhìn của MapSource.vis (nếu có), tấm đèn lối ra, vị trí đèn trần cho LookFx (gom từ mặt vật liệu "light").
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using TDM.Core;
using TDM.Glb;
using TDM.Rig;

namespace TDM.Client
{
    public class LevelView
    {
        public GameObject root;
        // vị trí các đèn trần, f = -1 đèn thường, -2 đèn hỏng chập chờn
        public readonly List<(Vector3 p, int f)> lights = new List<(Vector3, int)>();
        readonly Dictionary<string, Material> mats = new Dictionary<string, Material>();
        static readonly HashSet<string> LIGHT_MATS = new HashSet<string> { "light", "Fluorescent" };

        Material Mat(string k)
        {
            if (mats.TryGetValue(k, out var m)) return m;
            switch (k)
            {
                case "exitLight": m = Mats.Unlit(Cv.Hex(0xd8f0ff)); break;
                case "carpet": case "concrete": case "cardboard": case "partition": m = Mats.Lit(Color.white, Tex.Get(k), vcol: true); break;
                default: m = Mats.Lit(Color.white, Tex.Get("paper"), vcol: true); break;
            }
            m.name = k; mats[k] = m; return m;
        }
        GameObject Add(string name, Mesh mesh, Material m)
        {
            var go = new GameObject(name); go.transform.SetParent(root.transform, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var r = go.AddComponent<MeshRenderer>(); r.sharedMaterial = m; r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false;
            go.isStatic = true; return go;
        }

        public static LevelView Build(MapSource src, GltfModel glb, ModelGfx gfx, Transform parent)
        {
            var L = new LevelView { root = new GameObject("map") };
            if (parent) L.root.transform.SetParent(parent, false);
            // hộp nhìn phụ: mỗi vật liệu một lưới
            var bag = new Dictionary<string, MeshB>();
            foreach (var v in src.vis)
            {
                if (!bag.TryGetValue(v.mat, out var mb)) bag[v.mat] = mb = new MeshB();
                mb.Box(v.x, v.y, v.z, v.w, v.h, v.d, Color.white, !v.noTop);
            }
            foreach (var kv in bag) L.Add("map-" + kv.Key, kv.Value.Build(kv.Key), L.Mat(kv.Key));
            if (glb != null && gfx != null) L.AddGlb(glb, gfx);
            // tấm đèn trên mỗi lối ra
            var ex = new MeshB();
            foreach (var d in src.deco) if (d.type == "exitLight") { if (d.q.z > 0.5f) ex.Box(d.p.x, d.p.y - 0.03f, d.p.z, 1.2f, 0.06f, 3.2f, Color.white, true, true); else ex.Box(d.p.x, d.p.y - 0.03f, d.p.z, 3.2f, 0.06f, 1.2f, Color.white, true, true); }
            if (ex.Count > 0) L.Add("exit-lights", ex.Build("exitLights"), L.Mat("exitLight"));
            try { StaticBatchingUtility.Combine(L.root); } catch (System.Exception e) { Debug.LogWarning("Static batching: " + e.Message); }
            return L;
        }

        // ---- mô hình map: gộp mọi primitive cùng vật liệu thành một lưới (chia nhiều lưới nếu quá 1 triệu đỉnh)
        void AddGlb(GltfModel glb, ModelGfx gfx)
        {
            var sceneRoot = glb.Instantiate(out var _); sceneRoot.UpdateWorld();
            var buckets = new Dictionary<int, List<(GPrim, M4)>>(); var order = new List<int>();
            void Walk(RNode o)
            {
                // node đánh dấu / hộp va chạm (COL_, MonkeySpawn, Hide_…) không có lưới nên tự bỏ qua
                if (o.index >= 0 && glb.nodes[o.index].mesh >= 0)
                    foreach (var p in glb.meshes[glb.nodes[o.index].mesh].prims)
                    {
                        if (!buckets.TryGetValue(p.mat, out var l)) { buckets[p.mat] = l = new List<(GPrim, M4)>(); order.Add(p.mat); }
                        l.Add((p, o.world));
                    }
                foreach (var c in o.children) Walk(c);
            }
            Walk(sceneRoot);
            const int MAXV = 1000000;
            foreach (var mi in order)
            {
                string mname = mi >= 0 && mi < glb.mats.Count ? glb.mats[mi].name : "";
                bool isLight = LIGHT_MATS.Contains(mname);
                var pos = new List<Vector3>(); var nrm = new List<Vector3>(); var uv = new List<Vector2>(); var col = new List<Color>(); var tris = new List<int>();
                int part = 0;
                void Flush()
                {
                    if (tris.Count == 0) return;
                    if (isLight) GatherLights(pos, tris);
                    var me = new Mesh { name = "map-" + mi + "-" + part }; if (pos.Count > 65000) me.indexFormat = IndexFormat.UInt32;
                    me.SetVertices(pos); me.SetNormals(nrm); me.SetUVs(0, uv); me.SetColors(col); me.SetTriangles(tris, 0); me.RecalculateBounds();
                    var mat = gfx.Mat(mi, true); mat.SetFloat("_Lit", 0); // ánh sáng đã nằm sẵn trong màu đỉnh / ảnh
                    Add(me.name, me, mat);
                    pos.Clear(); nrm.Clear(); uv.Clear(); col.Clear(); tris.Clear(); part++;
                }
                foreach (var (prim, W) in buckets[mi])
                {
                    int n = prim.VCount; if (pos.Count + n > MAXV) Flush();
                    int b0 = pos.Count, k = prim.colComps;
                    for (int v = 0; v < n; v++)
                    {
                        pos.Add(Cv.P(W.Point(new V3(prim.pos[v * 3], prim.pos[v * 3 + 1], prim.pos[v * 3 + 2]))));
                        if (prim.nrm != null) nrm.Add(Cv.P(W.Dir(new V3(prim.nrm[v * 3], prim.nrm[v * 3 + 1], prim.nrm[v * 3 + 2]))).normalized); else nrm.Add(Vector3.up);
                        uv.Add(prim.uv != null ? new Vector2(prim.uv[v * 2], 1 - prim.uv[v * 2 + 1]) : Vector2.zero);
                        col.Add(prim.col != null ? new Color(prim.col[v * k], prim.col[v * k + 1], prim.col[v * k + 2], k == 4 ? prim.col[v * k + 3] : 1) : Color.white);
                    }
                    var idx = prim.idx; int nt = idx != null ? idx.Length / 3 : n / 3;
                    for (int t = 0; t < nt; t++)
                    {
                        int a = idx != null ? idx[t * 3] : t * 3, b = idx != null ? idx[t * 3 + 1] : t * 3 + 1, c = idx != null ? idx[t * 3 + 2] : t * 3 + 2;
                        tris.Add(b0 + a); tris.Add(b0 + c); tris.Add(b0 + b); // lật trục x nên đảo chiều tam giác
                    }
                }
                Flush();
            }
        }
        // gom tâm các mặt đèn theo ô 1,6 m thành từng bóng đèn (vũng sáng cho LookFx)
        void GatherLights(List<Vector3> pos, List<int> tris)
        {
            var cells = new Dictionary<(int, int, int), (Vector3 s, int n)>();
            for (int i = 0; i + 2 < tris.Count; i += 3)
            {
                var c = (pos[tris[i]] + pos[tris[i + 1]] + pos[tris[i + 2]]) / 3f;
                var key = (Mathf.RoundToInt(c.x / 1.6f), Mathf.RoundToInt(c.y / 2f), Mathf.RoundToInt(c.z / 1.6f));
                cells.TryGetValue(key, out var a); cells[key] = (a.s + c, a.n + 1);
            }
            int k = lights.Count;
            foreach (var kv in cells) if (kv.Value.n >= 2) lights.Add((kv.Value.s / kv.Value.n - new Vector3(0, 0.4f, 0), (k++ % 23) == 7 ? -2 : -1));
        }
        // độ sáng hiện tại của đèn số i (vài đèn hỏng chập chờn; 60 giây cuối có khu mất điện từng lúc)
        public float LightK(int i, float t, float tense)
        {
            var (p, f) = lights[i]; float k = 1;
            if (f == -2) k = Mathf.Sin(t * 7.3f + i * 1.7f) + Mathf.Sin(t * 19.1f + i) > -0.7f ? 1 : 0.5f;
            if (tense > 0)
            {
                int zx = Mathf.FloorToInt(p.x / 24), zz = Mathf.FloorToInt(p.z / 24); float h = Mathf.Abs(Mathf.Sin(zx * 12.9898f + zz * 78.233f) * 43758.5453f) % 1;
                if (h < tense * 0.55f && Mathf.Sin(t * (0.8f + h) + h * 30) > 0.2f) k *= 0.4f;
            }
            return k;
        }
        public void Tick(float t, float tense = 0) { }
        public void Destroy()
        {
            if (!root) return;
            foreach (var mf in root.GetComponentsInChildren<MeshFilter>()) if (mf.sharedMesh) Object.Destroy(mf.sharedMesh);
            Object.Destroy(root);
        }
    }
}
