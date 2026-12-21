// Cảnh xé xác: chụp thân khỉ đúng tư thế lúc chết (BakeMesh), cắt đôi hoặc vỡ nhiều mảnh, mảnh văng và nằm lại,
// máu phun, bắn lên sàn và tường, thịt vụn. Giống gore.js của bản web. Toạ độ ở đây là toạ độ Unity;
// vị trí và hướng từ luật chơi (toạ độ three) đổi bằng Cv khi gọi vào.
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.Rendering;
using TDM.Core;

namespace TDM.Client
{
    public class Gore
    {
        public static Gore I;
        const int MAXP = 900, MAXD = 1400, MAXC = 260, MAXHALF = 36;
        static float rf(float a, float b) => a + Random.value * (b - a);
        static readonly Vector3 UP = Vector3.up, ZP = Vector3.forward;
        public World world; public System.Action<string, Vector3> onSfx;
        public GameObject root; float t; public int lastN = 2;
        public Material pMat, dMat, cMat, inMat, capMat, boneMat, gutMat;
        Mesh partMesh, decalMesh, chunkMesh; Mesh partT, chunkT, blotchT; bool decalDirty;

        class Half
        {
            public GameObject g; public BoxCollider box; public float s; public Vector3 side, off, vel, ang; public Transform hand; public float held, heldMax = 0.32f;
            public List<Vector3> samples; public float rad; public bool rest, ground; public float restT, poolS, sprayT, ty; public float? fy;
            public GameObject pool; public Transform cap;
            public Rigidbody rb; public float hitCd; // vật lý Unity (Phys): lăn, va tường, chồng lên nhau
        }
        class Part { public Vector3 p, v; public float s, fy, trav; public bool hasWall; public float wallD; public Vector3 wallN; }
        class Chunk { public Vector3 p, v, rot, av; public float s, fy; public bool rest; }
        class Decal { public Vector3 p; public Quaternion q; public float s, t, grow, st = 1; }
        class Drop { public Transform bone; public float t, rate = 0.9f; }
        readonly List<Half> halves = new List<Half>(); readonly List<Part> parts = new List<Part>(); readonly List<Chunk> chunks = new List<Chunk>();
        readonly Decal[] decals = new Decal[MAXD]; int dNext, dCount; readonly List<Drop> drips = new List<Drop>();

        static Material M(int hex, int em = 0, bool twoSided = false, int cull = 2)
        {
            var m = Mats.Lit(Cv.Hex(hex), null, false, true, true, true, twoSided); if (em != 0) m.SetColor("_EmissionColor", Cv.Hex(em));
            if (!twoSided) m.SetFloat("_Cull", cull); return m;
        }
        public Gore()
        {
            I = this; root = new GameObject("gore");
            pMat = M(0x7a0000, 0x1a0000); dMat = M(0x4d0202, 0, true); dMat.SetFloat("_OffsetF", -2); dMat.SetFloat("_OffsetU", -2);
            cMat = M(0x8a1a14, 0x160000); inMat = M(0x5a0404, 0x120000, false, 1);
            capMat = Mats.Lit(Color.white, null, true, true, true, true, true); boneMat = M(0xe8dcc4); gutMat = M(0x8c2a2a, 0x1a0202);
            partT = CharView.Octa(1); chunkT = CharView.Sphere(1, 5, 3); blotchT = Blotch();
            partMesh = Dyn("blood", pMat); decalMesh = Dyn("stains", dMat); chunkMesh = Dyn("chunks", cMat);
        }
        Mesh Dyn(string n, Material m)
        {
            var go = new GameObject(n); go.transform.SetParent(root.transform, false);
            var me = new Mesh { name = n, indexFormat = IndexFormat.UInt32 }; me.MarkDynamic();
            go.AddComponent<MeshFilter>().sharedMesh = me; var r = go.AddComponent<MeshRenderer>(); r.sharedMaterial = m; r.shadowCastingMode = ShadowCastingMode.Off;
            return me;
        }
        // vết máu loang (hình tròn mép răng cưa) trên mặt XY, quay về +Z
        static Mesh Blotch()
        {
            var b = new MeshB(); int n = 20; var nz = new V3(0, 0, 1); int c = b.V(V3.Zero, nz);
            var ring = new int[n];
            for (int i = 0; i < n; i++) { float a = i / (float)n * Mathf.PI * 2, r = 0.55f + Random.value * 0.45f + (i % 3 == 0 ? 0.25f : 0); ring[i] = b.V(new V3(Mathf.Cos(a) * r, Mathf.Sin(a) * r, 0), nz); }
            for (int i = 0; i < n; i++) b.Tri(c, ring[i], ring[(i + 1) % n]);
            return b.Build("blotch");
        }
        public void Clear()
        {
            // Destroy chỉ xoá ở cuối khung hình: trước đó vật lý vẫn có thể bước và mảnh xác va nhau,
            // rắc máu xuống sàn (lỗi: vừa vào ván đã thấy máu dưới chân khỉ do lần làm nóng lúc tải).
            // Nên tắt hẳn mảnh và cắt liên kết ngay lập tức.
            foreach (var h in halves)
            {
                if (h.g) { var gb = h.g.GetComponent<GoreBody>(); if (gb) { gb.gore = null; gb.half = null; } h.g.SetActive(false); Object.Destroy(h.g); }
                if (h.pool) { h.pool.SetActive(false); Object.Destroy(h.pool); }
            }
            halves.Clear(); parts.Clear(); chunks.Clear(); drips.Clear(); for (int i = 0; i < MAXD; i++) decals[i] = null; dNext = 0; dCount = 0; decalDirty = true;
        }
        public static void Drip(Transform bone, float t, float rate = 0.9f) { if (I != null && !Low) I.drips.Add(new Drop { bone = bone, t = t, rate = rate }); }
        // bản 12: chế độ giảm máu me (bật trong Cài đặt; tài khoản dưới 18 tuổi luôn bật). Khỉ vỡ ra như thú bông:
        // ruột bông trắng thay cho máu, không vết loang trên sàn / tường, không nhỏ giọt.
        public static bool Low;
        public void SetLow(bool on)
        {
            Low = on;
            void C(Material m, int hex, int em) { if (!m) return; m.SetColor("_Color", Cv.Hex(hex)); m.SetColor("_EmissionColor", Cv.Hex(em)); }
            if (on) { C(pMat, 0xe4dccb, 0x000000); C(cMat, 0xd6ccb6, 0); C(inMat, 0xe8e0cc, 0x101010); C(gutMat, 0xd8d0c0, 0); C(boneMat, 0xf0ead8, 0); }
            else { C(pMat, 0x7a0000, 0x1a0000); C(cMat, 0x8a1a14, 0x160000); C(inMat, 0x5a0404, 0x120000); C(gutMat, 0x8c2a2a, 0x1a0202); C(boneMat, 0xe8dcc4, 0); }
            if (on) { drips.Clear(); for (int i = 0; i < MAXD; i++) decals[i] = null; dNext = 0; dCount = 0; decalDirty = true; }
        }

        // ---- tia đụng map (toạ độ Unity)
        bool Cast(Vector3 o, Vector3 d, float max, out float dist, out Vector3 n, out Vector3 p)
        {
            dist = 0; n = -d; p = o;
            if (world == null || !world.RayFirst(Cv.V(o), Cv.V(d), max, out var h) || h.dist > max) return false;
            dist = h.dist; n = Cv.P(h.n); if (Vector3.Dot(n, d) > 0) n = -n; p = Cv.P(h.point); return true;
        }
        float FloorAt(Vector3 p) { var o = new Vector3(p.x, p.y + 0.4f, p.z); return Cast(o, Vector3.down, 40, out float d, out _, out _) ? o.y - d : p.y - 40; }

        // ---- chụp các đỉnh của nhân vật đúng tư thế hiện tại (toạ độ thế giới), mỗi lưới con một khối
        class Baked { public Vector3[] wp, wn; public Vector2[] uv; public Color[] col; public int[][] subs; public Material[] mats; public SkinnedMeshRenderer smr; public bool[] opaque; }
        public int heavyFrame = -1; // bản 48: khung hình vừa chụp / cắt thân khỉ (việc nặng): xác nằm lại để khung sau mới dựng
        List<Baked> Bake(CharView cub, Regex skip, out Bounds box)
        {
            heavyFrame = Time.frameCount;
            box = new Bounds(); var list = new List<Baked>(); bool first = true;
            if (cub?.view == null) return list;
            bool was = cub.root.activeSelf; if (!was) cub.root.SetActive(true);
            foreach (var (smr, name) in cub.view.skinned)
            {
                if (!smr || !smr.enabled || (skip != null && skip.IsMatch(name))) continue;
                // bản 48: lưới chụp dùng lại; uv / màu / tam giác / vật liệu không đổi theo tư thế nên giữ theo từng lưới gốc (trước đây mỗi lần xé xác đọc lại hết)
                if (!bakeMesh) bakeMesh = new Mesh { name = "bake" };
                var me = bakeMesh; smr.BakeMesh(me, true);
                var tr = Matrix4x4.TRS(smr.transform.position, smr.transform.rotation, Vector3.one);
                var st = StaticOf(smr, me);
                me.GetVertices(bakeV); me.GetNormals(bakeN); int nv = bakeV.Count;
                var b = new Baked { smr = smr, wp = new Vector3[nv], wn = new Vector3[nv], uv = st.uv, col = st.col, mats = st.mats, subs = st.subs, opaque = st.opaque };
                for (int i = 0; i < nv; i++)
                {
                    b.wp[i] = tr.MultiplyPoint3x4(bakeV[i]); b.wn[i] = bakeN.Count > i ? tr.MultiplyVector(bakeN[i]).normalized : Vector3.up;
                    if (first) { box = new Bounds(b.wp[i], Vector3.zero); first = false; } else box.Encapsulate(b.wp[i]);
                }
                list.Add(b);
            }
            if (!was) cub.root.SetActive(false);
            return list;
        }
        static Mesh bakeMesh; static readonly List<Vector3> bakeV = new List<Vector3>(), bakeN = new List<Vector3>();
        class MeshStatic { public Vector2[] uv; public Color[] col; public int[][] subs; public bool[] opaque; public Material[] mats; public Mesh src; }
        static readonly Dictionary<SkinnedMeshRenderer, MeshStatic> statics = new Dictionary<SkinnedMeshRenderer, MeshStatic>();
        static MeshStatic StaticOf(SkinnedMeshRenderer smr, Mesh baked)
        {
            if (statics.TryGetValue(smr, out var st) && st.src == smr.sharedMesh) return st;
            if (statics.Count > 400) { var dead = new List<SkinnedMeshRenderer>(); foreach (var k in statics.Keys) if (!k) dead.Add(k); foreach (var k in dead) statics.Remove(k); }
            st = new MeshStatic { src = smr.sharedMesh, uv = baked.uv, col = baked.colors, mats = smr.sharedMaterials };
            if (st.uv != null && st.uv.Length == 0) st.uv = null; if (st.col != null && st.col.Length == 0) st.col = null;
            st.subs = new int[baked.subMeshCount][]; st.opaque = new bool[baked.subMeshCount];
            for (int s = 0; s < baked.subMeshCount; s++) { st.subs[s] = baked.GetTriangles(s); var mt = s < st.mats.Length ? st.mats[s] : null; st.opaque[s] = mt && mt.renderQueue < 2450 && mt.GetFloat("_Cutoff") < 0; }
            statics[smr] = st; return st;
        }
        // một mảnh: các tam giác (đỉnh thế giới) nhóm theo vật liệu
        class Piece { public readonly Dictionary<Material, (List<Vector3> p, List<Vector3> n, List<Vector2> u, List<Color> c, bool op)> by = new Dictionary<Material, (List<Vector3>, List<Vector3>, List<Vector2>, List<Color>, bool)>(); public int count; }
        static void AddTri(Piece P, Baked b, int s, int ia, int ib, int ic)
        {
            var m = s < b.mats.Length ? b.mats[s] : null; if (!m) return;
            if (!P.by.TryGetValue(m, out var e)) { e = (new List<Vector3>(), new List<Vector3>(), new List<Vector2>(), new List<Color>(), b.opaque[s]); P.by[m] = e; }
            AddV(e, b, ia); AddV(e, b, ib); AddV(e, b, ic); // bản 48: không tạo mảng 3 số cho mỗi tam giác (hàng chục nghìn lần mỗi lần xé xác)
            P.count += 3;
        }
        static void AddV((List<Vector3> p, List<Vector3> n, List<Vector2> u, List<Color> c, bool op) e, Baked b, int v)
        {
            e.p.Add(b.wp[v]); e.n.Add(b.wn[v]); e.u.Add(b.uv != null ? b.uv[v] : Vector2.zero); e.c.Add(b.col != null ? b.col[v] : Color.white);
        }
        Piece[] Split(List<Baked> baked, int K, System.Func<Vector3, int> own)
        {
            var ps = new Piece[K]; for (int k = 0; k < K; k++) ps[k] = new Piece();
            var ents = new (List<Vector3> p, List<Vector3> n, List<Vector2> u, List<Color> c, bool op)[K]; var has = new bool[K];
            foreach (var b in baked) for (int s = 0; s < b.subs.Length; s++)
                {
                    var I = b.subs[s]; var m = s < b.mats.Length ? b.mats[s] : null; if (!m) continue;
                    System.Array.Clear(has, 0, K); // bản 48: tra từ điển vật liệu một lần cho mỗi (lưới con, mảnh) thay vì mỗi tam giác
                    for (int t = 0; t + 2 < I.Length; t += 3)
                    {
                        int k = own((b.wp[I[t]] + b.wp[I[t + 1]] + b.wp[I[t + 2]]) / 3f);
                        if (!has[k])
                        {
                            var P = ps[k]; if (!P.by.TryGetValue(m, out var e)) { e = (new List<Vector3>(), new List<Vector3>(), new List<Vector2>(), new List<Color>(), b.opaque[s]); P.by[m] = e; }
                            ents[k] = e; has[k] = true;
                        }
                        var en = ents[k]; AddV(en, b, I[t]); AddV(en, b, I[t + 1]); AddV(en, b, I[t + 2]); ps[k].count += 3;
                    }
                }
            return ps;
        }
        // gộp một mảnh thành MỘT khối (mỗi vật liệu một lưới con) + khối mặt trong đỏ thịt
        (List<Vector3> samples, float rad) Build(Piece P, Vector3 off, int every, Transform g)
        {
            var samples = new List<Vector3>(); float rad = 0; if (P.count == 0) return (samples, 0);
            var pos = new List<Vector3>(); var nor = new List<Vector3>(); var uv = new List<Vector2>(); var col = new List<Color>(); var mats = new List<Material>(); var subs = new List<int[]>(); var opT = new List<int>();
            var ents = new List<KeyValuePair<Material, (List<Vector3> p, List<Vector3> n, List<Vector2> u, List<Color> c, bool op)>>(P.by);
            ents.Sort((a, b) => (b.Value.op ? 1 : 0) - (a.Value.op ? 1 : 0));
            foreach (var kv in ents)
            {
                var e = kv.Value; var tri = new int[e.p.Count];
                for (int i = 0; i < e.p.Count; i++)
                {
                    var x = e.p[i] - off; int v = pos.Count; pos.Add(x); nor.Add(e.n[i]); uv.Add(e.u[i]); col.Add(e.c[i]); tri[i] = v;
                    if (x.sqrMagnitude > rad) rad = x.sqrMagnitude; if (v % every == 0) samples.Add(x);
                    if (e.op) opT.Add(v);
                }
                subs.Add(tri); mats.Add(kv.Key);
            }
            var me = new Mesh { name = "piece", indexFormat = pos.Count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
            me.SetVertices(pos); me.SetNormals(nor); me.SetUVs(0, uv); me.SetColors(col); me.subMeshCount = subs.Count;
            for (int i = 0; i < subs.Count; i++) me.SetTriangles(subs[i], i, false);
            me.RecalculateBounds();
            Add(g, me, mats.ToArray());
            if (opT.Count > 0) { var im = new Mesh { name = "inner", indexFormat = me.indexFormat }; im.SetVertices(pos); im.SetNormals(nor); im.SetTriangles(opT, 0); im.RecalculateBounds(); Add(g, im, new[] { inMat }); }
            return (samples, Mathf.Sqrt(rad));
        }
        static GameObject Add(Transform parent, Mesh me, Material[] m, string name = "part")
        {
            var go = new GameObject(name); go.transform.SetParent(parent, false);
            go.AddComponent<MeshFilter>().sharedMesh = me; var r = go.AddComponent<MeshRenderer>(); r.sharedMaterials = m; r.shadowCastingMode = ShadowCastingMode.Off; return go;
        }
        static Mesh cylBone, cylRib, cylSpine, stumpSph;
        static Mesh Cyl(float rt, float rb, float h, int seg) { var b = new MeshB(); CharView.Cyl(b, rt, rb, h, seg, V3.Zero, 0, Color.white); return b.Build("cyl"); }
        // ống mềm theo đường cong Catmull-Rom (ruột)
        static Mesh Tube(Vector3[] pts, int seg, float r, int rs)
        {
            var c = new List<Vector3>();
            for (int i = 0; i <= seg; i++)
            {
                float u = i / (float)seg * (pts.Length - 1); int k = Mathf.Min(pts.Length - 2, Mathf.FloorToInt(u)); float t = u - k;
                Vector3 p0 = pts[Mathf.Max(0, k - 1)], p1 = pts[k], p2 = pts[k + 1], p3 = pts[Mathf.Min(pts.Length - 1, k + 2)];
                c.Add(0.5f * (2 * p1 + (-p0 + p2) * t + (2 * p0 - 5 * p1 + 4 * p2 - p3) * t * t + (-p0 + 3 * p1 - 3 * p2 + p3) * t * t * t));
            }
            var pos = new List<Vector3>(); var nor = new List<Vector3>(); var tri = new List<int>();
            Vector3 nPrev = Vector3.Cross(c[1] - c[0], Vector3.right); if (nPrev.sqrMagnitude < 1e-6f) nPrev = Vector3.Cross(c[1] - c[0], Vector3.up); nPrev.Normalize();
            for (int i = 0; i <= seg; i++)
            {
                var T = (c[Mathf.Min(seg, i + 1)] - c[Mathf.Max(0, i - 1)]).normalized; var N = Vector3.Cross(Vector3.Cross(T, nPrev), T).normalized; if (N.sqrMagnitude < 1e-6f) N = nPrev; nPrev = N; var B = Vector3.Cross(T, N);
                for (int j = 0; j <= rs; j++) { float a = j / (float)rs * Mathf.PI * 2; var d = N * Mathf.Cos(a) + B * Mathf.Sin(a); pos.Add(c[i] + d * r); nor.Add(d); }
            }
            for (int i = 0; i < seg; i++) for (int j = 0; j < rs; j++) { int a = i * (rs + 1) + j, b = a + rs + 1; tri.Add(a); tri.Add(a + 1); tri.Add(b); tri.Add(b); tri.Add(a + 1); tri.Add(b + 1); }
            var me = new Mesh { name = "tube" }; me.SetVertices(pos); me.SetNormals(nor); me.SetTriangles(tri, 0); me.RecalculateBounds(); return me;
        }
        void TrimHalves(int add) { while (halves.Count + add > MAXHALF) { var h = halves[0]; halves.RemoveAt(0); Object.Destroy(h.g); if (h.pool) Object.Destroy(h.pool); } }

        // ---- khỉ bị xé đôi. right, fwd: toạ độ three; hands: bàn tay quái (có thể null)
        public void Kill(CharView cub, V3 rightT, Transform[] hands, V3 fwdT)
        {
            lastN = 2;
            var baked = Bake(cub, null, out var box); if (baked.Count == 0) return;
            var c0 = box.center; var R = Cv.P(rightT); R.y = 0; R.Normalize(); var fwd = Cv.P(fwdT);
            var near = new List<Vector2>(); var w2 = Vector3.Cross(R, UP).normalized;
            var sides = Split(baked, 2, p =>
            {
                var c = p - c0; float d = c.x * R.x + c.z * R.z + 0.035f * Mathf.Sin(c.y * 38) + 0.02f * Mathf.Sin((c.x * w2.x + c.z * w2.z) * 51);
                if (Mathf.Abs(d) < 0.04f && near.Count < 2000) near.Add(new Vector2(c.x * w2.x + c.z * w2.z, c.y));
                return d >= 0 ? 0 : 1;
            });
            const int NA = 28; var rad = new float[NA];
            foreach (var q in near) { float a = Mathf.Atan2(q.y, q.x), r = q.magnitude; int k = (int)(((a / (Mathf.PI * 2) + 1) % 1) * NA) % NA; rad[k] = Mathf.Max(rad[k], r); }
            float avg = 0; int cnt = 0; foreach (var r in rad) if (r > 0) { avg += r; cnt++; } avg = cnt > 0 ? avg / cnt : 0.25f;
            for (int i = 0; i < NA; i++) if (rad[i] <= 0) rad[i] = avg * 0.8f;
            TrimHalves(2);
            if (!cylSpine) { cylSpine = Cyl(0.035f, 0.03f, 1, 6); cylRib = Cyl(0.012f, 0.008f, 1, 4); }
            for (int s = 0; s < 2; s++)
            {
                float sg = s == 0 ? 1 : -1;
                var g = new GameObject("half"); g.transform.SetParent(root.transform, false); g.transform.position = c0;
                var (samples, _) = Build(sides[s], c0, 37, g.transform);
                // mặt cắt: z quay ra ngoài vết cắt
                var capGo = Add(g.transform, CapMesh(rad, NA, sg), new[] { capMat }, "cap");
                var zOut = R * -sg; capGo.transform.rotation = Quaternion.LookRotation(zOut, UP);
                var sp = Add(g.transform, cylSpine, new[] { boneMat }, "spine"); sp.transform.localScale = new Vector3(1, 0.7f * avg * 2.2f, 1); sp.transform.localPosition = w2 * (-avg * 0.35f) + R * (-sg * 0.015f);
                for (int k = 0; k < 4; k++)
                {
                    var rb = Add(g.transform, cylRib, new[] { boneMat }, "rib"); rb.transform.localScale = new Vector3(1, rf(0.08f, 0.16f), 1);
                    var lp = w2 * (rf(-0.2f, 0.2f) * avg * 2); lp.y = rf(-0.1f, 0.25f) * avg * 2; rb.transform.localPosition = lp + R * (-sg * rf(0.02f, 0.06f));
                    rb.transform.localRotation = Quaternion.FromToRotation(UP, (R * -sg + UP * rf(-0.5f, 0.5f)).normalized);
                }
                int ng = 2 + Random.Range(0, 2);
                for (int k = 0; k < ng; k++)
                {
                    var pts = new Vector3[5]; pts[0] = new Vector3(rf(-0.3f, 0.3f) * avg, rf(-0.4f, 0.2f) * avg, 0);
                    for (int j = 1; j < 5; j++) { var p = pts[j - 1]; p.x += rf(-0.06f, 0.06f); p.y -= rf(0.03f, 0.08f); p.z += sg * rf(0.02f, 0.07f) * (j < 3 ? 1 : 0.3f); pts[j] = p; }
                    var wpts = new Vector3[5]; for (int j = 0; j < 5; j++) { var q = w2 * pts[j].x; q.y = pts[j].y; wpts[j] = q + R * (-sg * Mathf.Abs(pts[j].z)); }
                    Add(g.transform, Tube(wpts, 16, rf(0.018f, 0.03f), 6), new[] { gutMat }, "gut");
                }
                var side = R * sg; int hi = -1; float hd = 1e9f;
                if (hands != null) for (int i = 0; i < hands.Length; i++) { if (!hands[i]) continue; float d = Vector3.Dot(hands[i].position - c0, side); if (-d < hd) { hd = -d; hi = i; } }
                var h = new Half
                {
                    g = g, s = sg, side = side, hand = hi >= 0 ? hands[hi] : null, held = 0.32f, off = hi >= 0 ? c0 - hands[hi].position : Vector3.zero,
                    samples = samples, rad = avg, sprayT = 2.2f, cap = capGo.transform,
                };
                h.vel = side * rf(2.2f, 3.2f) + UP * rf(1.8f, 3f) + (fwd.sqrMagnitude > 0 ? fwd : ZP) * rf(0.6f, 1.8f);
                h.ang = (fwd.sqrMagnitude > 0 ? fwd : ZP) * (sg * rf(5, 8)) + new Vector3(rf(-2, 2), rf(-3, 3), rf(-2, 2));
                halves.Add(h); Body(h);
            }
            float fy = FloorAt(c0);
            for (int i = 0; i < 160; i++) { float sgn = Random.value < 0.5f ? 1 : -1; Particle(c0 + R * (sgn * rf(0, 0.12f)), R * (sgn * rf(1, 5)) + UP * rf(0.5f, 5.5f) + new Vector3(rf(-1.8f, 1.8f), 0, rf(-1.8f, 1.8f)), rf(0.014f, 0.05f), fy, 0.3f); }
            for (int i = 0; i < 9; i++) AddChunk(c0, R * ((Random.value < 0.5f ? 1 : -1) * rf(1, 3.5f)) + UP * rf(1.5f, 4) + new Vector3(rf(-1, 1), 0, rf(-1, 1)), rf(0.03f, 0.07f), fy);
            for (int i = 0; i < 6; i++) AddDecal(new Vector3(c0.x + rf(-0.6f, 0.6f), fy, c0.z + rf(-0.6f, 0.6f)), UP, rf(0.18f, 0.45f), 1);
        }
        // mặt cắt hình quạt: đỏ sẫm ở giữa, hồng ở mép (mặt phẳng XY của khối, +Z quay ra ngoài)
        static Mesh CapMesh(float[] rad, int NA, float sg)
        {
            var pos = new List<Vector3> { Vector3.zero }; var col = new List<Color> { Low ? new Color(0.8f, 0.77f, 0.7f) : new Color(0.18f, 0, 0) }; var tri = new List<int>();
            for (int i = 0; i < NA; i++)
            {
                float a = (i + 0.5f) / NA * Mathf.PI * 2, r = rad[i] * rf(0.82f, 0.98f), cx = Mathf.Cos(a) * sg, sy = Mathf.Sin(a), mid = 0.55f * r;
                // khối nhìn ra +Z trong toạ độ three; đổi sang Unity: lật x
                pos.Add(new Vector3(-cx * mid, sy * mid, rf(0, 0.02f))); col.Add(Low ? new Color(0.9f, 0.87f, 0.8f) : new Color(0.42f, 0.03f, 0.03f));
                pos.Add(new Vector3(-cx * r, sy * r, rf(-0.01f, 0.01f))); col.Add(Low ? new Color(0.95f, 0.93f, 0.88f) : new Color(0.75f, 0.3f, 0.26f));
            }
            for (int i = 0; i < NA; i++) { int a = 1 + i * 2, b = 1 + ((i + 1) % NA) * 2; tri.AddRange(new[] { 0, a, b, a, a + 1, b + 1, a, b + 1, b }); }
            var me = new Mesh { name = "cap" }; me.SetVertices(pos); me.SetColors(col); me.SetTriangles(tri, 0); me.RecalculateNormals(); me.RecalculateBounds(); return me;
        }
        public void Shred(CharView cub, V3 dir) => Smash(cub, new SmashOpt { dir = Cv.P(dir), K = 9 });
        public void Crush(CharView cub, Transform hand)
        {
            Smash(cub, new SmashOpt { K = 14, outR = new Vector2(0.2f, 1.3f), fwdR = Vector2.zero, upR = new Vector2(-0.6f, 1.2f), nP = 170, pOut = new Vector2(0.4f, 2.4f), pUp = new Vector2(-1, 2.2f), nC = 26, nD = 8, dR = 0.5f, hand = hand, held = 0.16f, spin = 6 });
            if (hand) drips.Add(new Drop { bone = hand, t = 2.2f });
        }
        public void Slam(CharView cub, V3 dirT)
        {
            var c0 = Smash(cub, new SmashOpt { dir = Cv.P(dirT), K = 11, outR = new Vector2(2, 5.5f), fwdR = new Vector2(0.5f, 2), upR = new Vector2(0.3f, 2.2f), nP = 320, pOut = new Vector2(1.5f, 7), pUp = new Vector2(0.2f, 2.5f), nC = 30, nD = 16, dR = 1.2f, wallP = 0.55f });
            if (c0 == null) return; var c = c0.Value; float fy = FloorAt(c);
            AddDecal(new Vector3(c.x, fy, c.z), UP, rf(0.7f, 0.95f), 0.3f);
            for (int i = 0; i < 10; i++) { float a = rf(0, Mathf.PI * 2), r = rf(0.5f, 1.6f); AddDecal(new Vector3(c.x + Mathf.Cos(a) * r, fy, c.z + Mathf.Sin(a) * r), UP, rf(0.12f, 0.35f), 0.2f, 1); }
        }
        public void Splat(CharView cub, V3 pT, V3 dirT)
        {
            var p = Cv.P(pT); var D = Cv.P(dirT); if (D.sqrMagnitude < 1e-6f) D = ZP; D.Normalize();
            bool hit = Cast(p - D * 0.6f, D, 1.6f, out _, out var n, out var wp); if (!hit) { n = -D; wp = p; } // lõi đã đặt p đúng trên mặt tường (va chạm cầu)
            var u = Vector3.Cross(UP, n); if (u.sqrMagnitude < 1e-4f) u = Vector3.right; u.Normalize(); var w = Vector3.Cross(n, u).normalized;
            Smash(cub, new SmashOpt { dir = n, K = 12, outR = new Vector2(0.8f, 2.8f), fwdR = new Vector2(1, 3), upR = new Vector2(0.2f, 2.5f), nP = 200, pOut = new Vector2(0.5f, 3), pUp = new Vector2(0, 3), nC = 24, nD = 6, dR = 0.7f, wallP = 0.15f });
            AddDecal(wp, n, rf(0.75f, 1f), 0.25f);
            for (int i = 0; i < 16; i++) { float a = rf(0, Mathf.PI * 2), r = rf(0.25f, 1.3f) * (i < 6 ? 0.6f : 1); AddDecal(wp + u * (Mathf.Cos(a) * r) + w * (Mathf.Sin(a) * r * 0.8f), n, rf(0.12f, 0.38f), 0.15f, i % 3 == 0 ? rf(2.2f, 4.5f) : 1); }
            for (int i = 0; i < 120; i++) { float a = rf(0, Mathf.PI * 2); Particle(wp + n * 0.08f, u * (Mathf.Cos(a) * rf(1, 6)) + w * (Mathf.Sin(a) * rf(1, 5)) + n * rf(0.5f, 3.5f), rf(0.012f, 0.045f), null, 0.1f); }
        }
        public class SmashOpt
        {
            public Vector3 dir; public int K = 9; public Vector2 outR = new Vector2(2.2f, 5.5f), fwdR = new Vector2(1.5f, 4.5f), upR = new Vector2(2, 5.5f);
            public int nP = 280, nC = 22, nD = 10; public Vector2 pOut = new Vector2(1, 6), pUp = new Vector2(0.3f, 6.5f); public float dR = 0.9f, wallP = 0.2f, held, spin = 14; public Transform hand;
        }
        static readonly Regex SKIP_SMASH = new Regex("guard|hair", RegexOptions.IgnoreCase);
        public Vector3? Smash(CharView cub, SmashOpt o)
        {
            int K = o.K; lastN = K;
            var baked = Bake(cub, SKIP_SMASH, out var box); if (baked.Count == 0) return null;
            var c0 = box.center; var size = box.size;
            var D = o.dir; D.y = 0; if (D.sqrMagnitude < 1e-6f) D = new Vector3(rf(-1, 1), 0, rf(-1, 1)); D.Normalize();
            var seeds = new Vector3[K]; for (int i = 0; i < K; i++) seeds[i] = new Vector3(c0.x + rf(-0.5f, 0.5f) * size.x, c0.y + rf(-0.5f, 0.5f) * size.y, c0.z + rf(-0.5f, 0.5f) * size.z);
            var ps = Split(baked, K, p => { int best = 0; float bd = 1e9f; for (int k = 0; k < K; k++) { float d = (seeds[k] - p).sqrMagnitude; if (d < bd) { bd = d; best = k; } } return best; });
            TrimHalves(K);
            Vector3? handP = o.hand ? o.hand.position : (Vector3?)null;
            if (!cylBone) cylBone = Cyl(0.014f, 0.01f, 1, 4);
            for (int k = 0; k < K; k++)
            {
                if (ps[k].count == 0) continue;
                var sc = seeds[k]; var g = new GameObject("piece"); g.transform.SetParent(root.transform, false); g.transform.position = sc;
                var (samples, rad) = Build(ps[k], sc, 23, g.transform);
                var meat = Add(g.transform, chunkT, new[] { gutMat }, "meat"); float ms = Mathf.Min(0.12f, rad * 0.45f); meat.transform.localScale = new Vector3(ms, ms * 0.7f, ms * 1.2f);
                if (Random.value < 0.5f) { var bn = Add(g.transform, cylBone, new[] { boneMat }, "bone"); bn.transform.localScale = new Vector3(1, rf(0.08f, 0.18f), 1); bn.transform.localRotation = Quaternion.Euler(rf(0, 170), rf(0, 170), rf(0, 170)); }
                var outD = sc - c0; outD.y *= 0.4f; if (outD.sqrMagnitude < 1e-4f) outD = new Vector3(rf(-1, 1), 0, rf(-1, 1)); outD.Normalize();
                var h = new Half
                {
                    g = g, s = 1, side = outD, hand = o.held > 0 && o.hand ? o.hand : null, held = o.held, heldMax = Mathf.Max(0.01f, o.held), off = handP.HasValue ? (sc - handP.Value) * 0.5f : Vector3.zero,
                    samples = samples, rad = Mathf.Max(0.05f, rad * 0.6f), poolS = k < 3 ? 0 : 1, sprayT = rf(1, 2.4f),
                };
                h.vel = outD * rf(o.outR.x, o.outR.y) + D * rf(o.fwdR.x, o.fwdR.y) + UP * rf(o.upR.x, o.upR.y);
                h.ang = new Vector3(rf(-o.spin, o.spin), rf(-o.spin, o.spin), rf(-o.spin, o.spin));
                halves.Add(h); Body(h);
            }
            float fy = FloorAt(c0);
            for (int i = 0; i < o.nP; i++) { var v = new Vector3(rf(-1, 1), 0, rf(-1, 1)).normalized * rf(o.pOut.x, o.pOut.y) + D * rf(0, o.fwdR.y) + UP * rf(o.pUp.x, o.pUp.y); Particle(new Vector3(c0.x + rf(-0.15f, 0.15f), c0.y + rf(-0.2f, 0.2f), c0.z + rf(-0.15f, 0.15f)), v, rf(0.014f, 0.055f), fy, o.wallP); }
            for (int i = 0; i < o.nC; i++) AddChunk(c0, new Vector3(rf(-1, 1), 0, rf(-1, 1)).normalized * (rf(1, 4.5f) * (o.outR.y / 5.5f)) + D * rf(0, o.fwdR.y * 0.7f) + UP * rf(Mathf.Max(0, o.upR.x), Mathf.Max(0.6f, o.upR.y)), rf(0.025f, 0.07f), fy);
            for (int i = 0; i < o.nD; i++) AddDecal(new Vector3(c0.x + rf(-o.dR, o.dR) + D.x * rf(0, 1.2f), fy, c0.z + rf(-o.dR, o.dR) + D.z * rf(0, 1.2f)), UP, rf(0.2f, 0.55f), 1);
            return c0;
        }
        // nhổ một cánh tay khỉ (side "L" / "R"): trả về khối cánh tay, gốc ở bàn tay, trục +Y chỉ về vai
        public class LimbObj : MonoBehaviour { public float len, rad; public List<Vector3> samples; }
        static readonly Regex SKIP_LIMB = new Regex("guard|hair|hard.?hat|star.?scarf", RegexOptions.IgnoreCase);
        public GameObject Limb(CharView cub, string side)
        {
            var baked = Bake(cub, SKIP_LIMB, out _); if (baked.Count == 0) return null;
            var re = new Regex("^(Arm|Forearm|Palm|Thumb|ThumbTip|Index|IndexTip|Middle|MiddleTip|Outer|OuterTip)" + side + "$");
            var shT = cub.Bone("Arm" + side); var paT = cub.Bone("Palm" + side); if (!shT || !paT) return null;
            Vector3 sh = shT.position, pa = paT.position;
            var P = new Piece();
            foreach (var b in baked)
            {
                var bw = b.smr.sharedMesh.boneWeights; var bones = b.smr.bones; var isArm = new bool[bones.Length];
                for (int i = 0; i < bones.Length; i++) isArm[i] = bones[i] && re.IsMatch(bones[i].name);
                for (int s = 0; s < b.subs.Length; s++)
                {
                    var I = b.subs[s];
                    for (int t = 0; t + 2 < I.Length; t += 3)
                    {
                        float ws = 0;
                        for (int j = 0; j < 3; j++)
                        {
                            if (I[t + j] >= bw.Length) continue; var w = bw[I[t + j]];
                            if (w.weight0 > 0 && w.boneIndex0 < isArm.Length && isArm[w.boneIndex0]) ws += w.weight0; if (w.weight1 > 0 && w.boneIndex1 < isArm.Length && isArm[w.boneIndex1]) ws += w.weight1;
                            if (w.weight2 > 0 && w.boneIndex2 < isArm.Length && isArm[w.boneIndex2]) ws += w.weight2; if (w.weight3 > 0 && w.boneIndex3 < isArm.Length && isArm[w.boneIndex3]) ws += w.weight3;
                        }
                        if (ws > 1.5f) AddTri(P, b, s, I[t], I[t + 1], I[t + 2]);
                    }
                }
            }
            if (P.count == 0) return null;
            var g = new GameObject("limb"); var inner = new GameObject("inner"); inner.transform.SetParent(g.transform, false);
            var (samples, rad) = Build(P, pa, 7, inner.transform);
            var ax = sh - pa; float len = ax.magnitude; if (len < 1e-4f) len = 0.3f; ax /= len;
            inner.transform.localRotation = Quaternion.FromToRotation(ax, UP);
            if (!stumpSph) stumpSph = CharView.Sphere(0.055f, 8, 6);
            var st = Add(g.transform, stumpSph, new[] { gutMat }, "stump"); st.transform.localPosition = new Vector3(0, len, 0); st.transform.localScale = new Vector3(1, 0.6f, 1);
            var bn = Add(g.transform, Cyl(0.016f, 0.012f, 0.12f, 5), new[] { boneMat }, "bone"); bn.transform.localPosition = new Vector3(-0.01f, len + 0.05f, 0);
            for (int i = 0; i < 2; i++) Add(g.transform, Tube(new[] { new Vector3(rf(-0.02f, 0.02f), len, 0), new Vector3(rf(-0.05f, 0.05f), len + 0.06f, rf(-0.04f, 0.04f)), new Vector3(rf(-0.07f, 0.07f), len + rf(0.08f, 0.13f), rf(-0.06f, 0.06f)) }, 6, 0.01f, 4), new[] { gutMat }, "gut");
            var lo = g.AddComponent<LimbObj>(); lo.len = len; lo.rad = Mathf.Max(0.06f, rad * 0.4f); lo.samples = new List<Vector3>(); foreach (var s in samples) lo.samples.Add(inner.transform.localRotation * s);
            Burst(sh, new Vector3(rf(-0.5f, 0.5f), 0.6f, rf(-0.5f, 0.5f)).normalized, 70);
            return g;
        }
        // quái vứt cánh tay xuống: rơi và nằm lại như các mảnh xác khác
        public void DropLimb(GameObject g, Vector3 vel)
        {
            if (!g) return; var p = g.transform.position; var q = g.transform.rotation;
            g.transform.SetParent(root.transform, false); g.transform.position = p; g.transform.rotation = q; g.transform.localScale = Vector3.one;
            TrimHalves(1); var lo = g.GetComponent<LimbObj>();
            var h = new Half { g = g, s = 1, side = Vector3.right, vel = vel, ang = new Vector3(rf(-6, 6), rf(-6, 6), rf(-6, 6)), samples = lo ? new List<Vector3>(lo.samples) : new List<Vector3>(), rad = lo ? lo.rad : 0.08f, poolS = 0.6f, sprayT = 0.6f };
            halves.Add(h); Body(h);
        }
        // ---- bản 24: xác nguyên vẹn (thay cho việc vỡ vụn thành mảnh) để quái nhặt lên mang đi.
        // off: bit 1 tay trái, bit 2 tay phải đã rời (không vẽ, thêm mỏm cụt). Gốc ở giữa thân, quay về +Z (mặt trước), trục +Y từ chân lên đầu.
        public class CorpseObj : MonoBehaviour { public float half, depth = 0.4f; }
        public GameObject Corpse(CharView cub, int off, float yaw)
        {
            var baked = Bake(cub, SKIP_LIMB, out var box); if (baked.Count == 0) return null;
            Regex reL = new Regex("^(Arm|Forearm|Palm|Thumb|ThumbTip|Index|IndexTip|Middle|MiddleTip|Outer|OuterTip)L$"), reR = new Regex("^(Arm|Forearm|Palm|Thumb|ThumbTip|Index|IndexTip|Middle|MiddleTip|Outer|OuterTip)R$");
            var P = new Piece();
            foreach (var b in baked)
            {
                var bw = b.smr.sharedMesh.boneWeights; var bones = b.smr.bones; var drop = new bool[bones.Length];
                for (int i = 0; i < bones.Length; i++) drop[i] = bones[i] && (((off & 1) != 0 && reL.IsMatch(bones[i].name)) || ((off & 2) != 0 && reR.IsMatch(bones[i].name)));
                for (int s = 0; s < b.subs.Length; s++)
                {
                    var I = b.subs[s];
                    for (int t = 0; t + 2 < I.Length; t += 3)
                    {
                        float ws = 0;
                        if (off != 0) for (int j = 0; j < 3; j++)
                            {
                                if (I[t + j] >= bw.Length) continue; var w = bw[I[t + j]];
                                if (w.weight0 > 0 && w.boneIndex0 < drop.Length && drop[w.boneIndex0]) ws += w.weight0; if (w.weight1 > 0 && w.boneIndex1 < drop.Length && drop[w.boneIndex1]) ws += w.weight1;
                                if (w.weight2 > 0 && w.boneIndex2 < drop.Length && drop[w.boneIndex2]) ws += w.weight2; if (w.weight3 > 0 && w.boneIndex3 < drop.Length && drop[w.boneIndex3]) ws += w.weight3;
                            }
                        if (ws <= 1.5f) AddTri(P, b, s, I[t], I[t + 1], I[t + 2]);
                    }
                }
            }
            if (P.count == 0) return null;
            var c0 = box.center;
            var g = new GameObject("corpse"); g.transform.SetParent(root.transform, false);
            var inner = new GameObject("inner"); inner.transform.SetParent(g.transform, false);
            Build(P, c0, 997, inner.transform);
            inner.transform.localRotation = Quaternion.Inverse(Cv.Yaw(yaw)); // về hướng chuẩn: mặt trước +Z
            if (!Low)
            {
                if (!stumpSph) stumpSph = CharView.Sphere(0.055f, 8, 6);
                for (int sd = 1; sd <= 2; sd++)
                {
                    if ((off & sd) == 0) continue; var sh = cub.Bone(sd == 1 ? "ArmL" : "ArmR"); if (!sh) continue;
                    var st = Add(inner.transform, stumpSph, new[] { gutMat }, "stump"); st.transform.localPosition = sh.position - c0; st.transform.localScale = new Vector3(1, 0.8f, 1);
                }
                // vệt máu sẫm trên thân
                for (int i = 0; i < 3; i++) { var bl = Add(inner.transform, chunkT, new[] { gutMat }, "wound"); bl.transform.localPosition = new Vector3(rf(-0.1f, 0.1f), rf(-0.15f, 0.2f), rf(-0.1f, 0.1f)); bl.transform.localScale = Vector3.one * rf(0.05f, 0.09f); }
            }
            var cob = g.AddComponent<CorpseObj>(); cob.half = Mathf.Max(0.15f, box.size.y * 0.5f); cob.depth = Mathf.Clamp(Mathf.Min(box.size.x, box.size.z), 0.12f, 0.8f);
            return g;
        }
        // máu, thịt vụn và vệt máu của một cú giết, không cắt lưới nhân vật (xác nguyên vẹn do Corpse vẽ)
        public void BloodAt(Vector3 c0, Vector3 dir, float k = 1)
        {
            if (Low) return;
            var D = dir; D.y = 0; if (D.sqrMagnitude < 1e-6f) D = new Vector3(rf(-1, 1), 0, rf(-1, 1)); D.Normalize();
            float fy = FloorAt(c0); int nP = Mathf.RoundToInt(220 * k), nC = Mathf.RoundToInt(14 * k), nD = Mathf.RoundToInt(9 * k);
            for (int i = 0; i < nP; i++) Particle(new Vector3(c0.x + rf(-0.15f, 0.15f), c0.y + rf(-0.2f, 0.2f), c0.z + rf(-0.15f, 0.15f)), new Vector3(rf(-1, 1), 0, rf(-1, 1)).normalized * rf(1, 5) + D * rf(0, 3) + UP * rf(0.3f, 5f), rf(0.014f, 0.05f), fy, 0.25f);
            for (int i = 0; i < nC; i++) AddChunk(c0, new Vector3(rf(-1, 1), 0, rf(-1, 1)).normalized * rf(1, 3.5f) + D * rf(0, 2) + UP * rf(1, 4), rf(0.025f, 0.06f), fy);
            for (int i = 0; i < nD; i++) AddDecal(new Vector3(c0.x + rf(-0.9f, 0.9f) + D.x * rf(0, 1.2f), fy, c0.z + rf(-0.9f, 0.9f) + D.z * rf(0, 1.2f)), UP, rf(0.2f, 0.55f), 1);
        }
        // máu nhỏ giọt theo xác đang bị mang đi
        public void Trail(Vector3 p) { if (Low || Random.value > 0.5f) return; Particle(p, new Vector3(rf(-0.3f, 0.3f), rf(-0.5f, 0.2f), rf(-0.3f, 0.3f)), rf(0.012f, 0.025f), FloorAt(p), 0.05f); }
        // ---- vật lý Unity cho một mảnh: khối va chạm theo các điểm mẫu của mảnh, khối lượng theo kích thước
        public class GoreBody : MonoBehaviour
        {
            internal Gore gore; internal object half;
            void OnCollisionEnter(Collision col)
            {
                if (gore == null || col.contactCount == 0) return;
                float v = col.relativeVelocity.magnitude; if (v < 2f) return;
                var cp = col.GetContact(0);
                gore.Impact((Half)half, cp.point, cp.normal, v, col.collider.attachedRigidbody != null);
            }
        }
        void Body(Half h)
        {
            var g = h.g; if (!g) return;
            var b = new Bounds(Vector3.zero, Vector3.one * (h.rad * 2));
            if (h.samples != null && h.samples.Count > 0) { b = new Bounds(h.samples[0], Vector3.zero); foreach (var q in h.samples) b.Encapsulate(q); }
            var size = Vector3.Max(b.size * 0.78f, Vector3.one * 0.05f);
            var bc = g.AddComponent<BoxCollider>(); bc.center = b.center; bc.size = size;
            var rb = g.AddComponent<Rigidbody>(); h.rb = rb;
            rb.mass = Mathf.Clamp(size.x * size.y * size.z * 500, 0.2f, 15);
            Platform.SetDamping(rb, 0.08f, 0.6f);
            rb.maxAngularVelocity = 30; rb.maxDepenetrationVelocity = 2; // các mảnh vừa tách nằm sát nhau: đẩy ra từ từ, không nổ tung
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
            bool held = h.held > 0 && h.hand;
            rb.isKinematic = held;
            if (!held) { Platform.SetVel(rb, h.vel); rb.angularVelocity = h.ang; }
            var gb = g.AddComponent<GoreBody>(); gb.gore = this; gb.half = h;
        }
        // mảnh va vào tường / sàn / mảnh khác: vệt máu tại chỗ chạm, bắn máu, tiếng
        void Impact(Half h, Vector3 p, Vector3 n, float v, bool other)
        {
            if (h == null || t < h.hitCd || !halves.Contains(h)) return; h.hitCd = t + 0.15f;
            bool floor = n.y > 0.6f;
            if (!other)
            {
                if (floor) AddDecal(p, UP, rf(0.22f, 0.42f) * Mathf.Clamp(v / 4, 0.7f, 1.5f), 0.4f);
                else if (n.y > -0.4f) AddDecal(p, n, rf(0.25f, 0.45f), 0, rf(1.6f, 2.6f));
            }
            int k = Mathf.Min(22, (int)(v * 3));
            for (int i = 0; i < k; i++) Particle(p + n * 0.03f, n * rf(0.4f, 2.2f) + new Vector3(rf(-1.6f, 1.6f), rf(0.3f, 2f), rf(-1.6f, 1.6f)), rf(0.012f, 0.03f));
            if (v > 3) onSfx?.Invoke(floor && !h.ground ? "thump" : "splat", p);
            if (floor) h.ground = true;
        }
        public void Burst(Vector3 p, Vector3 dir, int n = 90)
        {
            for (int i = 0; i < n; i++) Particle(p, dir * rf(1, 4) + new Vector3(rf(-2, 2), rf(0.5f, 4), rf(-2, 2)), rf(0.012f, 0.04f));
            float fy = FloorAt(p); for (int i = 0; i < 3; i++) AddDecal(new Vector3(p.x + rf(-0.5f, 0.5f), fy, p.z + rf(-0.5f, 0.5f)), UP, rf(0.12f, 0.3f), 1);
        }
        // bản 24: điện thoại giới hạn số hạt máu / thịt vụn / vệt theo mức hình (Thấp 35%, Vừa 60%, Cao 85%)
        public static float Budget => !Platform.Mobile ? 1 : Platform.CurQ <= 0 ? 0.35f : Platform.CurQ == 1 ? 0.6f : Platform.CurQ == 2 ? 0.85f : 1;
        void Particle(Vector3 p, Vector3 vel, float size, float? fy = null, float wallP = 0.45f)
        {
            float bg = Budget; if (bg < 1 && Random.value > bg) return;
            if (parts.Count >= MAXP * bg) parts.RemoveAt(0);
            var q = new Part { p = p, v = vel, s = size, fy = fy ?? FloorAt(p) };
            if (Random.value < wallP) { var wd = new Vector3(vel.x, 0, vel.z); float l = wd.magnitude; if (l > 0.5f && Cast(p, wd / l, 6, out float d, out var n, out _)) { q.hasWall = true; q.wallD = d; q.wallN = n; } }
            parts.Add(q);
        }
        void AddChunk(Vector3 p, Vector3 vel, float size, float fy)
        {
            float bg = Budget; if (bg < 1 && Random.value > bg) return;
            if (chunks.Count >= MAXC * bg) chunks.RemoveAt(0);
            chunks.Add(new Chunk { p = p, v = vel, s = size, rot = new Vector3(rf(0, 360), rf(0, 360), rf(0, 360)), av = new Vector3(rf(-9, 9), rf(-9, 9), rf(-9, 9)) * Mathf.Rad2Deg, fy = fy });
        }
        // vệt máu trên tường phải nằm gọn trong mặt tường thật: tìm khối ngay sau điểm đặt, kẹp vệt vào trong
        // mặt đó (thu nhỏ nếu mặt hẹp như đầu vách). Không có tường phía sau thì bỏ, để máu không treo giữa không trung.
        bool FitDecal(ref Vector3 p, Vector3 n, ref float size, float stretch)
        {
            if (world == null || Mathf.Abs(n.y) > 0.5f) return true;
            V3 o = Cv.V(p + n * 0.25f), d = Cv.V(-n);
            if (!world.RayFirst(o, d, 0.6f, out var h) || h.dist > 0.6f) return false;
            var b = world.boxes[h.box]; V3 q = h.point; V3 nc = h.n;
            float sy = size * stretch;
            bool ax = Mathf.Abs(nc.x) > Mathf.Abs(nc.z);
            float lo = ax ? b.min.z : b.min.x, hi = ax ? b.max.z : b.max.x, w = hi - lo;
            float hh = b.max.y - b.min.y;
            size = Mathf.Min(size, w * 0.48f); if (size < 0.04f) return false;
            sy = Mathf.Min(size * stretch, hh * 0.48f);
            float c = Mathf.Clamp(ax ? q.z : q.x, lo + size, hi - size);
            if (ax) q.z = c; else q.x = c;
            q.y = Mathf.Clamp(q.y, b.min.y + sy, b.max.y - sy);
            p = Cv.P(q);
            return true;
        }
        void AddDecal(Vector3 p, Vector3 n, float size, float grow = 0, float stretch = 1)
        {
            if (Low) return;
            float bg = Budget; if (bg < 1 && Random.value > bg * 1.2f) return;
            if (!FitDecal(ref p, n, ref size, stretch)) return;
            int i = dNext; dNext = (dNext + 1) % MAXD; var d = decals[i] ?? (decals[i] = new Decal());
            d.p = p + n * (0.012f + Random.value * 0.006f);
            var q1 = Quaternion.FromToRotation(ZP, n);
            if (stretch != 1)
            {   // vệt chảy dọc tường: kéo dài theo chiều xuống
                var dl = Quaternion.Inverse(q1) * Vector3.down; float a = Mathf.Atan2(dl.y, dl.x) - Mathf.PI / 2;
                d.q = q1 * Quaternion.AngleAxis(a * Mathf.Rad2Deg, ZP); d.p.y -= size * (stretch - 1) * 0.5f;
            }
            else d.q = q1 * Quaternion.AngleAxis(Random.value * 360, ZP);
            d.s = size; d.st = stretch; d.t = 0; d.grow = grow; dCount = Mathf.Max(dCount, i + 1); decalDirty = true;
        }
        void Spray(Half h, int n)
        {
            var p = h.g.transform.position;
            var dir = h.cap ? h.cap.forward : new Vector3(rf(-1, 1), rf(0.2f, 1), rf(-1, 1)).normalized;
            float pulse = 0.6f + 0.4f * Mathf.Max(0, Mathf.Sin(t * 9));
            for (int i = 0; i < n; i++) Particle(p, dir * (rf(1.2f, 3.2f) * pulse) + new Vector3(rf(-0.6f, 0.6f), rf(0, 1.2f), rf(-0.6f, 0.6f)) + h.vel * 0.5f, rf(0.01f, 0.028f));
        }
        static Mesh poolMesh;
        void GrowPool(Half h, float dt)
        {
            if (h.poolS >= 1) return;
            if (!h.pool)
            {
                h.pool = Add(root.transform, blotchT, new[] { dMat }, "pool");
                h.pool.transform.position = new Vector3(h.g.transform.position.x, h.ty + 0.016f, h.g.transform.position.z);
                h.pool.transform.rotation = Quaternion.Euler(90, Random.value * 360, 0); h.pool.transform.localScale = Vector3.one * 0.01f;
            }
            h.poolS = Mathf.Min(1, h.poolS + dt / 5); float s = 0.15f + (1 - Mathf.Pow(1 - h.poolS, 2)) * (0.55f + h.rad); h.pool.transform.localScale = Vector3.one * s;
        }
        public Vector3? LastCenter()
        {
            int n = Mathf.Min(lastN, halves.Count); if (n == 0) return null; var s = Vector3.zero;
            for (int i = halves.Count - n; i < halves.Count; i++) s += halves[i].g.transform.position; return s / n;
        }

        // có sàn, nóc tủ hay mảnh khác ngay dưới mảnh này không (tia từ giữa mảnh xuống, dài hơn nửa bề cao một chút)
        static bool Supported(Half h, Transform tr)
        {
            var bc = h.box ? h.box : (h.box = h.g.GetComponent<BoxCollider>());
            var b = bc ? bc.bounds : new Bounds(tr.position, Vector3.one * (h.rad * 2));
            return Physics.Raycast(b.center, Vector3.down, b.extents.y + 0.3f, ~0, QueryTriggerInteraction.Ignore);
        }
        // ---- mỗi khung hình
        readonly List<Vector3> bv = new List<Vector3>(); readonly List<Vector3> bn = new List<Vector3>(); readonly List<int> bt = new List<int>();
        public void Tick(float dt)
        {
            dt = Mathf.Min(dt, 0.05f); t += dt; const float G = 18;
            if (world != null) Phys.Build(world);
            PerfProbe.Mark("movers"); Phys.Step(dt); PerfProbe.Mark("vat_ly_unity"); // bản 48: tách thời gian vật lý khỏi phần xác
            foreach (var h in halves)
            {
                var tr = h.g.transform;
                if (h.held > 0 && h.hand)
                {
                    h.held -= dt; float k = 1 - Mathf.Exp(-dt * 18);
                    var target = h.hand.position + h.off + h.side * (0.15f * (1 - h.held / h.heldMax));
                    tr.position = Vector3.Lerp(tr.position, target, k);
                    tr.Rotate(Vector3.Cross(h.side, UP).normalized, h.s * dt * 1.6f * Mathf.Rad2Deg, Space.World);
                    if (Random.value < 0.7f) Spray(h, 3);
                    continue;
                }
                if (h.rest) { GrowPool(h, dt); if (h.sprayT > 0) { h.sprayT -= dt; if (Random.value < h.sprayT * 0.2f) Spray(h, 1); } continue; }
                var rb = h.rb;
                if (rb == null) { h.rest = true; h.ty = FloorAt(tr.position); continue; }
                if (rb.isKinematic) { rb.isKinematic = false; Platform.SetVel(rb, h.vel); rb.angularVelocity = h.ang; rb.WakeUp(); } // vừa rời tay quái
                h.vel = Platform.Vel(rb);
                // nằm yên đủ lâu VÀ có gì đỡ bên dưới: đóng băng (vẫn chặn mảnh khác), loang vũng máu.
                // Mảnh "ngủ" giữa không trung (vừa đổi từ cầm trong tay sang rơi tự do) thì đánh thức cho rơi tiếp,
                // trước đây chỗ này làm mảnh xác treo lơ lửng trên không.
                if (rb.IsSleeping() || (h.vel.sqrMagnitude < 0.06f && rb.angularVelocity.sqrMagnitude < 0.4f))
                {
                    if (!Supported(h, tr)) { h.restT = 0; rb.WakeUp(); if (h.vel.y > -0.5f) Platform.SetVel(rb, h.vel + Vector3.down * 0.8f); }
                    else { h.restT += dt; if (h.restT > 0.45f) { h.rest = true; rb.isKinematic = true; h.vel = Vector3.zero; h.ty = FloorAt(tr.position + UP * 0.2f); } }
                }
                else h.restT = 0;
                if (tr.position.y < -60) { h.rest = true; rb.isKinematic = true; h.ty = tr.position.y; }
                if (Random.value < 0.6f) Spray(h, 1);
            }
            for (int i = drips.Count - 1; i >= 0; i--)
            {
                var d = drips[i]; d.t -= dt; if (d.t <= 0 || !d.bone) { drips.RemoveAt(i); continue; }
                if (!d.bone.gameObject.activeInHierarchy) continue;
                if (Random.value < Mathf.Min(1, d.t) * d.rate) Particle(d.bone.position, new Vector3(rf(-0.4f, 0.4f), rf(-1.5f, 0.3f), rf(-0.4f, 0.4f)), rf(0.01f, 0.026f), null, 0);
            }
            for (int i = parts.Count - 1; i >= 0; i--)
            {
                var q = parts[i]; q.v.y -= G * dt; float dx = q.v.x * dt, dz = q.v.z * dt;
                q.p.x += dx; q.p.y += q.v.y * dt; q.p.z += dz; q.trav += Mathf.Sqrt(dx * dx + dz * dz);
                if (q.hasWall && q.trav >= q.wallD - 0.02f && q.p.y > q.fy + 0.05f) { AddDecal(q.p, q.wallN, q.s * rf(3, 6), 0, Random.value < 0.5f ? rf(2, 4) : 1); parts.RemoveAt(i); continue; }
                if (q.p.y <= q.fy) { q.p.y = q.fy; if (Random.value < 0.75f) AddDecal(q.p, UP, q.s * rf(2.5f, 5.5f), 0.15f); parts.RemoveAt(i); }
            }
            // giọt máu: hình kéo dài theo hướng bay
            partM ??= i => { var q = parts[i]; var v = q.v.sqrMagnitude > 1e-6f ? q.v.normalized : UP; return Matrix4x4.TRS(q.p, Quaternion.FromToRotation(UP, v), new Vector3(q.s, q.s * 1.8f, q.s)); };
            chunkM ??= i => { var k = chunks[i]; return Matrix4x4.TRS(k.p, Quaternion.Euler(k.rot), new Vector3(k.s, k.s * 0.7f, k.s * 1.2f)); };
            decalM ??= i =>
            {
                var d = decals[i]; if (d == null) return Matrix4x4.zero;
                float k = d.grow > 0 ? Mathf.Min(1, 0.25f + d.t / d.grow * 0.75f) : 1;
                return Matrix4x4.TRS(d.p, d.q, new Vector3(d.s * k, d.s * k * d.st, 1));
            };
            Batch(partMesh, partT, parts.Count, partM);
            foreach (var k in chunks)
            {
                if (k.rest) continue;
                k.v.y -= G * dt; k.p += k.v * dt; k.rot += k.av * dt;
                if (k.p.y - k.s <= k.fy) { k.p.y = k.fy + k.s * 0.6f; if (k.v.y < -2) { k.v.y *= -0.3f; k.v.x *= 0.5f; k.v.z *= 0.5f; AddDecal(new Vector3(k.p.x, k.fy, k.p.z), UP, k.s * rf(3, 5), 0.2f); } else k.rest = true; }
            }
            Batch(chunkMesh, chunkT, chunks.Count, chunkM);
            for (int i = 0; i < dCount; i++) { var d = decals[i]; if (d != null && d.grow > 0 && d.t < d.grow) { d.t += dt; decalDirty = true; } }
            if (decalDirty)
            {
                decalDirty = false;
                Batch(decalMesh, blotchT, dCount, decalM);
            }
        }
        System.Func<int, Matrix4x4> partM, chunkM, decalM; // tạo một lần (lambda mới mỗi khung là một lần cấp phát)
        // đỉnh / tam giác của hình mẫu: đọc mesh.vertices tạo mảng mới mỗi lần, nên giữ sẵn
        readonly Dictionary<Mesh, (Vector3[] v, Vector3[] n, int[] t)> tplCache = new Dictionary<Mesh, (Vector3[], Vector3[], int[])>();
        // gộp nhiều bản của một hình nhỏ thành một lưới (một lệnh vẽ)
        void Batch(Mesh dst, Mesh tpl, int n, System.Func<int, Matrix4x4> m)
        {
            if (n == 0 && dst.vertexCount == 0) return; // không có gì và lưới đã trống: khỏi dựng lại
            if (!tplCache.TryGetValue(tpl, out var tc)) tplCache[tpl] = tc = (tpl.vertices, tpl.normals, tpl.triangles);
            var tv = tc.v; var tn = tc.n; var tt = tc.t;
            bv.Clear(); bn.Clear(); bt.Clear();
            for (int i = 0; i < n; i++)
            {
                var M = m(i); if (M.m33 == 0) continue; int b = bv.Count;
                for (int v = 0; v < tv.Length; v++) { bv.Add(M.MultiplyPoint3x4(tv[v])); bn.Add(M.MultiplyVector(tn[v]).normalized); }
                for (int k = 0; k < tt.Length; k++) bt.Add(b + tt[k]);
            }
            dst.Clear(); dst.SetVertices(bv); dst.SetNormals(bn); dst.SetTriangles(bt, 0, false);
            dst.bounds = new Bounds(Vector3.zero, Vector3.one * 1e5f);
        }
    }
}
