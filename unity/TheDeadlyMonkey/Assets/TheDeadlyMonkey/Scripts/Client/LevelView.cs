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
    public partial class LevelView
    {
        public GameObject root;
        // vị trí các đèn trần, f = -1 đèn thường, -2 đèn hỏng chập chờn
        public readonly List<(Vector3 p, int f)> lights = new List<(Vector3, int)>();
        readonly Dictionary<string, Material> mats = new Dictionary<string, Material>();
        static readonly HashSet<string> LIGHT_MATS = new HashSet<string> { "light", "Fluorescent", "Ice", "B_Tube", "B_Amber" }; // bản 42: "Ice" = đèn tuýp xanh của Undertow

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
            var L = new LevelView { root = new GameObject("map"), src = src, def = MapData.Find(src.id) };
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
            if (L.dynRoot) L.dynRoot.transform.SetParent(L.root.transform, false); // gắn sau khi gộp tĩnh để còn di chuyển được
            return L;
        }

        // ---- mô hình map: gộp mọi primitive cùng vật liệu thành một lưới (chia nhiều lưới nếu quá 1 triệu đỉnh)
        // bản 38: kéo cao theo trần mới (Def.Lift, ảnh lặp trên tường không bị giãn), khoét cửa vào phòng mới,
        // tách các tam giác của đồ dời được (ghế, thùng...) ra lưới riêng để di chuyển được.
        // bản 43: phần chuyển động của map Mất Điện (cổng nâng lên, cánh lồng quái mở ra): tên node -> vật thể riêng, tâm tại gốc node
        public static readonly Dictionary<string, Transform> Dyn = new Dictionary<string, Transform>();
        static readonly HashSet<string> DYN_NODES = new HashSet<string> { "Gate0", "Gate1", "Cell_CageL", "Cell_CageR", "Cell_LockBar" };
        GameObject dynRoot;
        void BuildDyn(GltfModel glb, ModelGfx gfx, RNode n)
        {
            if (!dynRoot) dynRoot = new GameObject("dyn");
            var piv = n.world.Point(V3.Zero);
            var go = new GameObject(n.name); go.transform.SetParent(dynRoot.transform, false); go.transform.localPosition = Cv.P(piv);
            var per = new Dictionary<int, (List<Vector3> p, List<Vector3> nr, List<Vector2> uv, List<Color> c, List<int> t)>();
            void Grab(RNode o)
            {
                if (o.index >= 0 && glb.nodes[o.index].mesh >= 0)
                    foreach (var p in glb.meshes[glb.nodes[o.index].mesh].prims)
                    {
                        if (!per.TryGetValue(p.mat, out var b)) per[p.mat] = b = (new List<Vector3>(), new List<Vector3>(), new List<Vector2>(), new List<Color>(), new List<int>());
                        int b0 = b.p.Count, n2 = p.VCount, k = p.colComps; var W = o.world;
                        for (int v = 0; v < n2; v++)
                        {
                            var g = W.Point(new V3(p.pos[v * 3], p.pos[v * 3 + 1], p.pos[v * 3 + 2]));
                            b.p.Add(Cv.P(g) - Cv.P(piv));
                            b.nr.Add(p.nrm != null ? Cv.P(W.Dir(new V3(p.nrm[v * 3], p.nrm[v * 3 + 1], p.nrm[v * 3 + 2]))).normalized : Vector3.up);
                            b.uv.Add(p.uv != null ? new Vector2(p.uv[v * 2], 1 - p.uv[v * 2 + 1]) : Vector2.zero);
                            b.c.Add(p.col != null ? new Color(p.col[v * k], p.col[v * k + 1], p.col[v * k + 2], 1) : Color.white);
                        }
                        var idx = p.idx; int nt = idx != null ? idx.Length / 3 : n2 / 3;
                        for (int t = 0; t < nt; t++) { int a = idx != null ? idx[t * 3] : t * 3, bb = idx != null ? idx[t * 3 + 1] : t * 3 + 1, c = idx != null ? idx[t * 3 + 2] : t * 3 + 2; b.t.Add(b0 + a); b.t.Add(b0 + c); b.t.Add(b0 + bb); }
                    }
                foreach (var c in o.children) Grab(c);
            }
            Grab(n);
            foreach (var kv in per)
            {
                var me = new Mesh { name = "dyn-" + n.name + "-" + kv.Key }; if (kv.Value.p.Count > 65000) me.indexFormat = IndexFormat.UInt32;
                me.SetVertices(kv.Value.p); me.SetNormals(kv.Value.nr); me.SetUVs(0, kv.Value.uv); me.SetColors(kv.Value.c); me.SetTriangles(kv.Value.t, 0); me.RecalculateBounds();
                var part = new GameObject("m" + kv.Key); part.transform.SetParent(go.transform, false);
                part.AddComponent<MeshFilter>().sharedMesh = me; var r = part.AddComponent<MeshRenderer>();
                var mat = gfx.Mat(kv.Key, true); if (baked) Bake(mat); else mat.SetFloat("_Lit", 1); Layer(mat, mat.name); r.sharedMaterial = mat; r.shadowCastingMode = ShadowCastingMode.Off;
            }
            Dyn[n.name] = go.transform;
        }
        // bản 44b: map Mất Điện có nhiều mặt chồng khít lên nhau (bậc thang bê tông + nẹp sắt + viền sơn, thân máy + nhãn):
        // máy vẽ không biết mặt nào ở trên nên nhấp nháy. Đẩy lớp chi tiết lên trước bằng độ lệch chiều sâu theo vật liệu.
        // bản 47: B_Rug: mép sàn ban công (tấm thảm dày 0,4 m) trùng mặt với đỉnh tường giấy 5 cm, nhìn từ dưới bị nhấp nháy
        static readonly Dictionary<string, int> LAYER = new Dictionary<string, int> {
            ["B_iron"] = 1, ["B_Rug"] = 1, ["B_green"] = 1, ["B_Mint"] = 1, ["B_Amber"] = 1, ["B_cloth"] = 1, ["B_brass"] = 1, ["B_Tube"] = 1,
            ["B_paint"] = 2, ["B_red"] = 2, ["B_Red"] = 2, ["B_edge"] = 2, ["B_blood"] = 2,
            ["B_black"] = 3, ["B_decal"] = 4, ["N_decal"] = 4 };
        static void Layer(Material mat, string mname)
        {
            if (!mat || mname == null || !LAYER.TryGetValue(mname, out int k)) return;
            mat.SetFloat("_OffsetF", -1f * k); mat.SetFloat("_OffsetU", -2f * k);
        }
        // bản 49: map Mất Điện và Noel đã nướng sáng (Tools/tao_map_moi/nuong_sang.py, nuong_sang_noel.py): ánh sáng, bóng nằm trong màu đỉnh, lưu chia đôi để chỗ gần đèn sáng được hơn 1
        public bool baked; const float BAKE_SCALE = 2f;
        void Bake(Material mat)
        {
            if (!mat || mat.GetFloat("_Baked") > 0.5f) return; // vật liệu dùng chung giữa phần tĩnh và cổng / cánh lồng: chỉ nhân một lần
            mat.SetFloat("_Lit", 0); mat.SetFloat("_Baked", 1); var c = mat.GetVector("_Color"); mat.SetVector("_Color", new Vector4(c.x * BAKE_SCALE, c.y * BAKE_SCALE, c.z * BAKE_SCALE, c.w));
        }
        void AddGlb(GltfModel glb, ModelGfx gfx)
        {
            glbRef = glb; Dyn.Clear();
            baked = false; if (src != null && src.own) foreach (var gm in glb.meshes) foreach (var pr in gm.prims) baked |= pr.col != null;
            foreach (var gm in glb.mats) baked |= gm.name == "N_decal"; // Noel bản nướng lại (nuong_sang_noel.py); các map khác giữ cách cũ
            var sceneRoot = glb.Instantiate(out var _); sceneRoot.UpdateWorld();
            var buckets = new Dictionary<int, List<(GPrim, M4)>>(); var order = new List<int>();
            bool own = src != null && src.own;
            void Walk(RNode o)
            {
                // bản 43: map tự có tủ / cổng / lồng: tủ để game vẽ (có cửa mở, rung khi bị đập), cổng và cánh lồng tách riêng để chuyển động
                if (own && o.name != null && (o.name.StartsWith("Hide") || DYN_NODES.Contains(o.name))) { if (DYN_NODES.Contains(o.name)) BuildDyn(glb, gfx, o); return; }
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
            PrepMovers(); PrepDoors();
            const int MAXV = 1000000; bool uw = src != null && (src.id == "undertow" || src.own); // bản 43: Mất Điện bản cũ chưa nướng sáng (bản 49 đã nướng: baked)
            foreach (var mi in order)
            {
                string mname = mi >= 0 && mi < glb.mats.Count ? glb.mats[mi].name : "";
                bool isLight = LIGHT_MATS.Contains(mname); if (isLight && lightMat < 0) lightMat = mi;
                var pos = new List<Vector3>(); var nrm = new List<Vector3>(); var uv = new List<Vector2>(); var col = new List<Color>(); var tris = new List<int>();
                int part = 0;
                void Flush()
                {
                    if (tris.Count == 0) return;
                    if (isLight) GatherLights(pos, tris);
                    var mat = gfx.Mat(mi, true); if (baked) Bake(mat); else mat.SetFloat("_Lit", uw ? 1 : 0); if (own || baked) Layer(mat, mname); // ánh sáng đã nằm sẵn trong màu đỉnh / ảnh (Undertow chưa nướng sáng: dùng ánh sáng bán cầu)
                    if (uw && mname == "Water") mat = Mats.Water() ?? mat; // bản 42: mặt nước gợn + phản chiếu thay cho màu gần đen
                    if (uw && mname == "buoy") mat.SetColor("_EmissionColor", Color.black); // phao không tự phát sáng trắng
                    foreach (var me in Chunks("map-" + mi + "-" + part, pos, nrm, uv, col, tris)) Add(me.name, me, mat);
                    pos.Clear(); nrm.Clear(); uv.Clear(); col.Clear(); tris.Clear(); part++;
                }
                foreach (var (prim, W) in buckets[mi])
                {
                    int n = prim.VCount; if (pos.Count + n > MAXV) Flush();
                    int b0 = pos.Count, k = prim.colComps;
                    var gp = new V3[n]; var raw = new V3[n]; var vu = new Vector2[n];
                    float u0 = 1e9f, u1 = -1e9f, w0 = 1e9f, w1 = -1e9f; bool moved = false;
                    for (int v = 0; v < n; v++)
                    {
                        raw[v] = W.Point(new V3(prim.pos[v * 3], prim.pos[v * 3 + 1], prim.pos[v * 3 + 2]));
                        gp[v] = raw[v]; if (def != null) { gp[v].y = def.Lift(raw[v].x, raw[v].y, raw[v].z); moved |= gp[v].y != raw[v].y; } // bản 39: cầu thang nâng theo tỉ lệ
                        vu[v] = prim.uv != null ? new Vector2(prim.uv[v * 2], prim.uv[v * 2 + 1]) : Vector2.zero;
                        u0 = Mathf.Min(u0, vu[v].x); u1 = Mathf.Max(u1, vu[v].x); w0 = Mathf.Min(w0, vu[v].y); w1 = Mathf.Max(w1, vu[v].y);
                    }
                    var idx = prim.idx; int nt = idx != null ? idx.Length / 3 : n / 3;
                    var uvRaw = raw; // bản 48: vật nhỏ trong dải nâng trần dời nguyên khối, ảnh không trượt
                    if (moved && def.Raised) { var rc = (V3[])raw.Clone(); if (RigidSmall(def, rc, gp, idx, nt)) uvRaw = rc; }
                    // ảnh lặp (giấy dán tường, gạch...): giữ mật độ ảnh theo chiều cao, không kéo giãn hoa văn
                    if (moved && prim.uv != null && (u1 - u0 > 1.2f || w1 - w0 > 1.2f)) FixUv(uvRaw, gp, vu, idx, nt);
                    for (int v = 0; v < n; v++)
                    {
                        var P = Cv.P(gp[v]); pos.Add(P);
                        var N = prim.nrm != null ? Cv.P(W.Dir(new V3(prim.nrm[v * 3], prim.nrm[v * 3 + 1], prim.nrm[v * 3 + 2]))).normalized : Vector3.up; nrm.Add(N);
                        uv.Add(new Vector2(vu[v].x, 1 - vu[v].y));
                        col.Add(prim.col != null ? new Color(prim.col[v * k], prim.col[v * k + 1], prim.col[v * k + 2], k == 4 ? prim.col[v * k + 3] : 1) : Color.white);
                        Stat(mi, gp[v].y, N, col[col.Count - 1]);
                    }
                    for (int t = 0; t < nt; t++)
                    {
                        int a = idx != null ? idx[t * 3] : t * 3, b = idx != null ? idx[t * 3 + 1] : t * 3 + 1, c = idx != null ? idx[t * 3 + 2] : t * 3 + 2;
                        if (b0 + a >= pos.Count || b0 + b >= pos.Count || b0 + c >= pos.Count) continue;
                        if (TryMover(mi, gp[a], gp[b], gp[c], pos, nrm, uv, col, b0 + a, b0 + b, b0 + c)) continue;
                        if (TryDoorCut(gp[a], gp[b], gp[c], pos, nrm, uv, col, b0 + a, b0 + b, b0 + c, tris)) continue;
                        UvDensity(mi, gp[a], gp[b], vu[a], vu[b]);
                        tris.Add(b0 + a); tris.Add(b0 + c); tris.Add(b0 + b); // lật trục x nên đảo chiều tam giác
                    }
                }
                Flush();
            }
            BuildMovers(gfx); BuildRooms(gfx); BuildGrooves(gfx);
        }
        // bản 47: vật liệu nhiều tam giác (sàn, tường, lan can... cả map một lưới) chia theo ô 32 m để máy quay bỏ qua phần ngoài khung nhìn / ngoài tầm xa
        // (trước cả map vẽ hết mỗi khung dù chỉ thấy một góc). Vật liệu ít tam giác giữ một lưới cho ít lệnh vẽ.
        const int CHUNK_MIN_TRIS = 12000; const float CHUNK_M = 32f;
        static IEnumerable<Mesh> Chunks(string name, List<Vector3> pos, List<Vector3> nrm, List<Vector2> uv, List<Color> col, List<int> tris)
        {
            Mesh Make(string nm, List<Vector3> p, List<Vector3> n, List<Vector2> u, List<Color> c, List<int> t)
            {
                var me = new Mesh { name = nm }; if (p.Count > 65000) me.indexFormat = IndexFormat.UInt32;
                me.SetVertices(p); me.SetNormals(n); me.SetUVs(0, u); me.SetColors(c); me.SetTriangles(t, 0); me.RecalculateBounds(); return me;
            }
            if (tris.Count / 3 < CHUNK_MIN_TRIS) { yield return Make(name, pos, nrm, uv, col, tris); yield break; }
            var groups = new Dictionary<(int, int), List<int>>();
            for (int i = 0; i + 2 < tris.Count; i += 3)
            {
                var ctr = (pos[tris[i]] + pos[tris[i + 1]] + pos[tris[i + 2]]) / 3f;
                var key = (Mathf.FloorToInt(ctr.x / CHUNK_M), Mathf.FloorToInt(ctr.z / CHUNK_M));
                if (!groups.TryGetValue(key, out var g)) groups[key] = g = new List<int>();
                g.Add(tris[i]); g.Add(tris[i + 1]); g.Add(tris[i + 2]);
            }
            var map = new int[pos.Count]; int stamp = 0; var seen = new int[pos.Count];
            foreach (var kv in groups)
            {
                stamp++;
                var p = new List<Vector3>(); var n = new List<Vector3>(); var u = new List<Vector2>(); var c = new List<Color>(); var t = new List<int>(kv.Value.Count);
                foreach (int v in kv.Value)
                {
                    if (seen[v] != stamp) { seen[v] = stamp; map[v] = p.Count; p.Add(pos[v]); n.Add(nrm[v]); u.Add(uv[v]); c.Add(col[v]); }
                    t.Add(map[v]);
                }
                yield return Make(name + "-" + kv.Key.Item1 + "_" + kv.Key.Item2, p, n, u, c, t);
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
            DestroyMovers();
            if (!root) return;
            foreach (var mf in root.GetComponentsInChildren<MeshFilter>()) if (mf.sharedMesh) Object.Destroy(mf.sharedMesh);
            Object.Destroy(root);
        }
    }
}
