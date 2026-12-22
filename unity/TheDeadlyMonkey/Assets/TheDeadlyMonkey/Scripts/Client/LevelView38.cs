// Bản 38: phần nhìn của trần cao hơn, phòng mới ở đầu cầu thang và đồ dời được.
// - FixUv: tường kéo cao lên nhưng hoa văn ảnh lặp giữ nguyên cỡ (toạ độ ảnh chạy tiếp theo chiều cao).
// - Đồ dời được: tam giác nằm trọn trong khối của đồ (MapData.movers) được tách khỏi lưới tĩnh thành lưới riêng,
//   rồi mỗi khung hình đặt theo vị trí / hướng / độ nghiêng (đổ) của lõi luật chơi.
// - Cửa: khoét lỗ trên tường ban công (cắt tam giác theo hình chữ nhật cửa), dựng sàn / trần / tường / đèn cho phòng mới
//   bằng chính vật liệu của map (lấy vật liệu sàn, trần, tường nhiều nhất và màu ánh sáng trung bình của chúng).
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using TDM.Core;
using TDM.Glb;

namespace TDM.Client
{
    public partial class LevelView
    {
        MapSource src; MapData.Def def; int lightMat = -1;

        // ---------------- thống kê vật liệu: sàn / trần / tường nào nhiều nhất, màu trung bình, mật độ ảnh
        class MatStat { public float floorN, ceilN, wallN; public Color floorC, ceilC, wallC; public float dens, densN; }
        readonly Dictionary<int, MatStat> stats = new Dictionary<int, MatStat>();
        MatStat St(int mi) { if (!stats.TryGetValue(mi, out var s)) stats[mi] = s = new MatStat(); return s; }
        void Stat(int mi, float y, Vector3 n, Color c)
        {
            if (src == null || mi < 0) return; var s = St(mi); float ceil = src.ceil > 0 ? src.ceil : 5;
            if (n.y > 0.9f && y < 0.05f) { s.floorN++; s.floorC += c; }
            else if (n.y < -0.9f && Mathf.Abs(y - ceil) < 0.35f) { s.ceilN++; s.ceilC += c; }
            else if (Mathf.Abs(n.y) < 0.2f && y > 0.8f && y < ceil - 0.5f) { s.wallN++; s.wallC += c; }
        }
        void UvDensity(int mi, V3 a, V3 b, Vector2 ua, Vector2 ub)
        {
            if (mi < 0) return; var s = St(mi); if (s.densN > 4000) return;
            float d = V3.Dist(a, b); if (d < 0.3f) return;
            s.dens += (ua - ub).magnitude / d; s.densN++;
        }
        int Best(System.Func<MatStat, float> f) { int bi = -1; float bv = 0; foreach (var kv in stats) if (f(kv.Value) > bv && !IsLightMat(kv.Key)) { bv = f(kv.Value); bi = kv.Key; } return bi; }
        GltfModel glbRef; bool IsLightMat(int mi) => glbRef != null && mi >= 0 && mi < glbRef.mats.Count && LIGHT_MATS.Contains(glbRef.mats[mi].name);

        // bản 48: nâng trần (def.Raise) giãn dải raiseA..raiseB; vật nhỏ trong dải (bóng đèn dây, biển, đèn ống...) không giãn mà dời nguyên khối
        // theo tâm của nó. Khối = các tam giác nối nhau (kể cả đỉnh trùng vị trí). Trả về true nếu có khối dời; raw của khối đó được đặt bằng gp
        // (dời đều) để FixUv không trượt ảnh.
        const float RIGID_H = 1.5f;
        static bool RigidSmall(MapData.Def def, V3[] raw, V3[] gp, int[] idx, int nt)
        {
            int n = raw.Length; bool any = false;
            for (int v = 0; v < n && !any; v++) any = raw[v].y > def.raiseA && raw[v].y < def.raiseB;
            if (!any) return false;
            var par = new int[n]; for (int v = 0; v < n; v++) par[v] = v;
            int F(int x) { while (par[x] != x) { par[x] = par[par[x]]; x = par[x]; } return x; }
            void U(int a, int b) { a = F(a); b = F(b); if (a != b) par[a] = b; }
            for (int t = 0; t < nt; t++)
            {
                int a = idx != null ? idx[t * 3] : t * 3, b = idx != null ? idx[t * 3 + 1] : t * 3 + 1, c = idx != null ? idx[t * 3 + 2] : t * 3 + 2;
                if (a >= n || b >= n || c >= n) continue;
                U(a, b); U(a, c);
            }
            var same = new Dictionary<(int, int, int), int>();
            for (int v = 0; v < n; v++)
            {
                var key = ((int)System.MathF.Round(raw[v].x * 1000), (int)System.MathF.Round(raw[v].y * 1000), (int)System.MathF.Round(raw[v].z * 1000));
                if (same.TryGetValue(key, out int o)) U(v, o); else same[key] = v;
            }
            var lo = new Dictionary<int, float>(); var hi = new Dictionary<int, float>();
            for (int v = 0; v < n; v++)
            {
                int r = F(v); float y = raw[v].y;
                lo[r] = lo.TryGetValue(r, out float l) ? System.MathF.Min(l, y) : y; hi[r] = hi.TryGetValue(r, out float h) ? System.MathF.Max(h, y) : y;
            }
            bool moved = false;
            for (int v = 0; v < n; v++)
            {
                int r = F(v); float l = lo[r], h = hi[r];
                if (h - l >= RIGID_H || h <= def.raiseA || l >= def.raiseB) continue;
                float cy = (l + h) * 0.5f, d = def.Raise(cy) - cy;
                gp[v].y = raw[v].y + d; raw[v] = gp[v]; moved = true;
            }
            return moved;
        }

        // tường kéo cao: toạ độ ảnh theo chiều cao chạy tiếp (độ dốc của u, v theo y lấy từ các mặt đứng)
        static void FixUv(V3[] raw, V3[] gp, Vector2[] vu, int[] idx, int nt)
        {
            int n = raw.Length; var gu = new float[n]; var gv = new float[n]; var cnt = new int[n];
            for (int t = 0; t < nt; t++)
            {
                int a = idx != null ? idx[t * 3] : t * 3, b = idx != null ? idx[t * 3 + 1] : t * 3 + 1, c = idx != null ? idx[t * 3 + 2] : t * 3 + 2;
                if (a >= n || b >= n || c >= n) continue;
                var e1 = raw[b] - raw[a]; var e2 = raw[c] - raw[a]; var nn = V3.Cross(e1, e2); float nl = nn.Length; if (nl < 1e-6f || Mathf.Abs(nn.y / nl) > 0.5f) continue;
                float d11 = V3.Dot(e1, e1), d22 = V3.Dot(e2, e2), d12 = V3.Dot(e1, e2), den = d11 * d22 - d12 * d12; if (den < 1e-8f) continue;
                for (int ch = 0; ch < 2; ch++)
                {
                    float q1 = ch == 0 ? vu[b].x - vu[a].x : vu[b].y - vu[a].y, q2 = ch == 0 ? vu[c].x - vu[a].x : vu[c].y - vu[a].y;
                    float ka = (q1 * d22 - q2 * d12) / den, kb = (q2 * d11 - q1 * d12) / den; float gy = ka * e1.y + kb * e2.y;
                    if (ch == 0) { gu[a] += gy; gu[b] += gy; gu[c] += gy; } else { gv[a] += gy; gv[b] += gy; gv[c] += gy; }
                }
                cnt[a]++; cnt[b]++; cnt[c]++;
            }
            for (int v = 0; v < n; v++)
            {
                if (cnt[v] == 0) continue; float dy = gp[v].y - raw[v].y; if (dy == 0) continue;
                vu[v] = new Vector2(vu[v].x + gu[v] / cnt[v] * dy, vu[v].y + gv[v] / cnt[v] * dy);
            }
        }

        // ---------------- đồ dời được
        class MovB { public readonly List<Vector3> pos = new List<Vector3>(), nrm = new List<Vector3>(); public readonly List<Vector2> uv = new List<Vector2>(); public readonly List<Color> col = new List<Color>(); public readonly Dictionary<int, List<int>> subs = new Dictionary<int, List<int>>(); public readonly List<int> order = new List<int>(); }
        MovB[] movB; readonly Dictionary<(int, int), List<int>> movGrid = new Dictionary<(int, int), List<int>>();
        GameObject movRoot; Transform[] movOuter, movInner; Vector3[] movPos; float[] movTip; Quaternion[] movYaw;
        void PrepMovers()
        {
            movGrid.Clear(); int n = src != null ? src.movers.Count : 0; movB = new MovB[n];
            for (int i = 0; i < n; i++)
            {
                var d = src.movers[i]; if (d.src >= 0) continue; // chép hình của đồ khác
                for (int x = Mathf.FloorToInt(d.lo.x - 0.05f); x <= Mathf.FloorToInt(d.hi.x + 0.05f); x++)
                    for (int z = Mathf.FloorToInt(d.lo.z - 0.05f); z <= Mathf.FloorToInt(d.hi.z + 0.05f); z++)
                    { if (!movGrid.TryGetValue((x, z), out var l)) movGrid[(x, z)] = l = new List<int>(); l.Add(i); }
            }
        }
        bool TryMover(int mi, V3 a, V3 b, V3 c, List<Vector3> pos, List<Vector3> nrm, List<Vector2> uv, List<Color> col, int ia, int ib, int ic)
        {
            if (movGrid.Count == 0 || IsLightMat(mi)) return false;
            var cx = (a.x + b.x + c.x) / 3; var cz = (a.z + b.z + c.z) / 3;
            if (!movGrid.TryGetValue((Mathf.FloorToInt(cx), Mathf.FloorToInt(cz)), out var l)) return false;
            foreach (int i in l)
            {
                var d = src.movers[i]; const float E = 0.04f;
                bool In(V3 p) => p.x >= d.lo.x - E && p.x <= d.hi.x + E && p.z >= d.lo.z - E && p.z <= d.hi.z + E && p.y >= d.lo.y - E && p.y <= d.hi.y + 0.1f; // bản 46: thanh tựa lưng ghế nhô cao hơn khối va chạm ~6 cm (trước bị bỏ lại, lơ lửng khi xô ghế)
                if (!In(a) || !In(b) || !In(c)) continue;
                var nn = V3.Cross(b - a, c - a); float nl = nn.Length;
                if (nl > 1e-7f && nn.y / nl > 0.7f && Mathf.Max(a.y, Mathf.Max(b.y, c.y)) < d.lo.y + 0.03f) return false; // mặt sàn / thảm dưới chân đồ: để lại
                var mb = movB[i] ??= new MovB();
                if (!mb.subs.TryGetValue(mi, out var tl)) { mb.subs[mi] = tl = new List<int>(); mb.order.Add(mi); }
                var piv = Cv.P(new V3((d.lo.x + d.hi.x) / 2, d.lo.y, (d.lo.z + d.hi.z) / 2));
                foreach (int s in new[] { ia, ic, ib }) { tl.Add(mb.pos.Count); mb.pos.Add(pos[s] - piv); mb.nrm.Add(nrm[s]); mb.uv.Add(uv[s]); mb.col.Add(col[s]); }
                return true;
            }
            return false;
        }
        void BuildMovers(ModelGfx gfx)
        {
            int n = src != null ? src.movers.Count : 0; if (n == 0) return;
            movRoot = new GameObject("map-movers"); if (root.transform.parent) movRoot.transform.SetParent(root.transform.parent, false);
            movOuter = new Transform[n]; movInner = new Transform[n]; movPos = new Vector3[n]; movTip = new float[n]; movYaw = new Quaternion[n];
            var meshes = new Mesh[n]; var matsOf = new Material[n][];
            for (int i = 0; i < n; i++)
            {
                var mb = movB[i]; if (mb == null || mb.pos.Count == 0) continue;
                var me = new Mesh { name = "mover-" + i }; me.SetVertices(mb.pos); me.SetNormals(mb.nrm); me.SetUVs(0, mb.uv); me.SetColors(mb.col);
                me.subMeshCount = mb.order.Count; var ms = new Material[mb.order.Count];
                for (int k = 0; k < mb.order.Count; k++) { me.SetTriangles(mb.subs[mb.order[k]], k, false); ms[k] = gfx.Mat(mb.order[k], true); if (baked) Bake(ms[k]); }
                me.RecalculateBounds(); meshes[i] = me; matsOf[i] = ms;
            }
            for (int i = 0; i < n; i++)
            {
                var d = src.movers[i]; int from = d.src >= 0 && d.src < n ? d.src : i; if (meshes[from] == null) continue;
                var outer = new GameObject("mover-" + i).transform; outer.SetParent(movRoot.transform, false);
                var inner = new GameObject("m").transform; inner.SetParent(outer, false);
                inner.gameObject.AddComponent<MeshFilter>().sharedMesh = meshes[from];
                var r = inner.gameObject.AddComponent<MeshRenderer>(); r.sharedMaterials = matsOf[from]; r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false;
                movOuter[i] = outer; movInner[i] = inner; movYaw[i] = Quaternion.identity;
                movPos[i] = Cv.P(new V3((d.lo.x + d.hi.x) / 2, d.lo.y, (d.lo.z + d.hi.z) / 2)); outer.localPosition = movPos[i];
            }
            movB = null; movGrid.Clear();
        }
        void DestroyMovers()
        {
            if (!movRoot) return;
            var done = new HashSet<Mesh>(); foreach (var mf in movRoot.GetComponentsInChildren<MeshFilter>()) if (mf.sharedMesh && done.Add(mf.sharedMesh)) Object.Destroy(mf.sharedMesh);
            Object.Destroy(movRoot); movRoot = null;
        }
        // mỗi khung hình: đặt đồ theo lõi luật chơi (vị trí mượt dần, đổ nghiêng quanh mép dưới)
        public void TickMovers(Game G, float dt)
        {
            if (movOuter == null || G == null) return;
            float k = 1 - Mathf.Exp(-18 * dt);
            for (int i = 0; i < movOuter.Length && i < G.movers.Count; i++)
            {
                var o = movOuter[i]; if (!o) continue; var m = G.movers[i];
                var target = Cv.P(m.p); movPos[i] = m.st == 1 || (target - movPos[i]).sqrMagnitude > 9 ? target : Vector3.Lerp(movPos[i], target, k);
                movTip[i] = Mathf.MoveTowards(movTip[i], m.fallen && m.st != 1 ? 90 : 0, 300 * dt);
                var yawQ = Quaternion.Euler(0, -m.yaw * Mathf.Rad2Deg, 0); movYaw[i] = Quaternion.Slerp(movYaw[i], yawQ, m.st == 1 ? 1 : k);
                var dU = Cv.P(new V3(Mathf.Sin(m.tipYaw), 0, Mathf.Cos(m.tipYaw)));
                float ext = Mathf.Abs(Mathf.Sin(m.tipYaw)) * m.hx + Mathf.Abs(Mathf.Cos(m.tipYaw)) * m.hz;
                var E = dU * ext; var axis = Vector3.Cross(Vector3.up, dU);
                var q = Quaternion.AngleAxis(movTip[i], axis); if (movTip[i] > 1 && Vector3.Dot(q * Vector3.up, dU) < 0) q = Quaternion.AngleAxis(-movTip[i], axis);
                o.localPosition = movPos[i] + (movTip[i] > 0.01f ? E : Vector3.zero); o.localRotation = movTip[i] > 0.01f ? q : Quaternion.identity;
                movInner[i].localPosition = movTip[i] > 0.01f ? -E : Vector3.zero; movInner[i].localRotation = movYaw[i];
            }
        }

        // ---------------- cửa vào phòng mới: khoét lỗ trên tường ban công
        struct DoorCut { public int A; public float mid, half, c, y0, y1, hw; } // A: trục pháp tuyến tường (0 = x, 1 = z) theo toạ độ game
        readonly List<DoorCut> cuts = new List<DoorCut>();
        void PrepDoors()
        {
            cuts.Clear(); if (def == null) return; var r = def.rooms;
            for (int i = 0; i + MapData.ROOM - 1 < r.Length; i += MapData.ROOM)
            {
                int A = r[i + 8] < 0.5f ? 0 : 1; float mid = A == 0 ? r[i + 6] : r[i + 7], c = A == 0 ? r[i + 7] : r[i + 6];
                cuts.Add(new DoorCut { A = A, mid = mid, half = r[i + 10] / 2 + 0.05f, c = c, hw = MapData.DOOR_W / 2, y0 = r[i + 4] - 0.02f, y1 = r[i + 4] + MapData.DOOR_H });
            }
        }
        static float Al(V3 p, int A) => A == 0 ? p.x : p.z;
        static float La(V3 p, int A) => A == 0 ? p.z : p.x;
        bool TryDoorCut(V3 a, V3 b, V3 c, List<Vector3> pos, List<Vector3> nrm, List<Vector2> uv, List<Color> col, int ia, int ib, int ic, List<int> tris)
        {
            foreach (var d in cuts)
            {
                if (Mathf.Abs(Al(a, d.A) - d.mid) > d.half || Mathf.Abs(Al(b, d.A) - d.mid) > d.half || Mathf.Abs(Al(c, d.A) - d.mid) > d.half) continue;
                float l0 = Mathf.Min(La(a, d.A), Mathf.Min(La(b, d.A), La(c, d.A))), l1 = Mathf.Max(La(a, d.A), Mathf.Max(La(b, d.A), La(c, d.A)));
                float y0 = Mathf.Min(a.y, Mathf.Min(b.y, c.y)), y1 = Mathf.Max(a.y, Mathf.Max(b.y, c.y));
                if (l1 <= d.c - d.hw || l0 >= d.c + d.hw || y1 <= d.y0 || y0 >= d.y1) continue;
                // đa giác (vị trí game + thuộc tính), cắt bằng các nửa mặt phẳng: phần trên cửa, dưới cửa, trái, phải
                var poly = new List<(V3 p, Vector3 n, Vector2 u, Color k)> { (a, nrm[ia], uv[ia], col[ia]), (b, nrm[ib], uv[ib], col[ib]), (c, nrm[ic], uv[ic], col[ic]) };
                var outs = new List<List<(V3, Vector3, Vector2, Color)>>
                {
                    Clip(poly, p => p.y - d.y1),
                    Clip(poly, p => d.y0 - p.y),
                    Clip(Clip(Clip(poly, p => d.y1 - p.y), p => p.y - d.y0), p => (d.c - d.hw) - La(p, d.A)),
                    Clip(Clip(Clip(poly, p => d.y1 - p.y), p => p.y - d.y0), p => La(p, d.A) - (d.c + d.hw)),
                };
                foreach (var pg in outs)
                {
                    if (pg.Count < 3) continue; int b0 = pos.Count;
                    foreach (var (p, n, u, k) in pg) { pos.Add(Cv.P(p)); nrm.Add(n); uv.Add(u); col.Add(k); }
                    for (int t = 1; t + 1 < pg.Count; t++) { tris.Add(b0); tris.Add(b0 + t + 1); tris.Add(b0 + t); }
                }
                return true;
            }
            return false;
        }
        // giữ phần f(p) >= 0 của đa giác lồi, nội suy thuộc tính trên cạnh cắt
        static List<(V3 p, Vector3 n, Vector2 u, Color k)> Clip(List<(V3 p, Vector3 n, Vector2 u, Color k)> pg, System.Func<V3, float> f)
        {
            var o = new List<(V3, Vector3, Vector2, Color)>(); int m = pg.Count; if (m == 0) return o;
            for (int i = 0; i < m; i++)
            {
                var A = pg[i]; var B = pg[(i + 1) % m]; float fa = f(A.p), fb = f(B.p);
                if (fa >= 0) o.Add(A);
                if ((fa >= 0) != (fb >= 0))
                {
                    float t = fa / (fa - fb);
                    o.Add((A.p + (B.p - A.p) * t, Vector3.Lerp(A.n, B.n, t).normalized, Vector2.Lerp(A.u, B.u, t), Color.Lerp(A.k, B.k, t)));
                }
            }
            return o;
        }

        // bản 39b: màu ánh sáng trung bình của vài map (Noel) rất tối, khu mới nhìn như không có đèn: nâng độ sáng tối thiểu, giữ sắc màu
        static Color Lum(Color c, float min)
        {
            float l = 0.3f * c.r + 0.59f * c.g + 0.11f * c.b; if (l >= min || l < 1e-4f) return l < 1e-4f ? new Color(min, min, min, 1) : c;
            float k = min / l; return new Color(Mathf.Min(1, c.r * k), Mathf.Min(1, c.g * k), Mathf.Min(1, c.b * k), 1);
        }
        // ---------------- phòng mới: sàn, trần, 4 tường (tường phía ban công có lỗ cửa), ô cửa, đèn trần
        class RoomB { public readonly List<Vector3> pos = new List<Vector3>(), nrm = new List<Vector3>(); public readonly List<Vector2> uv = new List<Vector2>(); public readonly List<Color> col = new List<Color>(); public readonly List<int> tris = new List<int>(); }
        void BuildRooms(ModelGfx gfx)
        {
            if (def == null || def.rooms.Length < MapData.ROOM) return;
            int mFloor = Best(s => s.floorN), mCeil = Best(s => s.ceilN), mWall = Best(s => s.wallN);
            if (mWall < 0) return; if (mFloor < 0) mFloor = mWall; if (mCeil < 0) mCeil = mWall;
            float bs = baked ? BAKE_SCALE : 1; // map nướng sáng lưu màu chia đôi
            Color Avg(Color c, float n) => n > 0 ? new Color(c.r / n * bs, c.g / n * bs, c.b / n * bs, 1) : Color.white;
            var sF = St(mFloor); var sC = St(mCeil); var sW = St(mWall);
            Color cF = Lum(Avg(sF.floorC, sF.floorN), 0.4f), cC = Lum(Avg(sC.ceilC, sC.ceilN), 0.5f), cW = Lum(Avg(sW.wallC, sW.wallN), 0.55f);
            float Dn(MatStat s) => s.densN > 10 ? s.dens / s.densN : 0.5f;
            float dF = Dn(sF), dC = Dn(sC), dW = Dn(sW);
            var bF = new RoomB(); var bC = new RoomB(); var bW = new RoomB(); var bL = new RoomB();
            var r = def.rooms; const float HW = MapData.DOOR_W / 2, DH = MapData.DOOR_H;
            for (int i = 0; i + MapData.ROOM - 1 < r.Length; i += MapData.ROOM)
            {
                float x0 = r[i], z0 = r[i + 1], x1 = r[i + 2], z1 = r[i + 3], fy = r[i + 4], h = r[i + 5], dcx = r[i + 6], dcz = r[i + 7], sg = r[i + 9], th = r[i + 10]; int A = r[i + 8] < 0.5f ? 0 : 1;
                float cy = fy + h;
                // sàn, trần
                Quad(bF, new V3(x0, fy, z0), new V3(x1, fy, z0), new V3(x1, fy, z1), new V3(x0, fy, z1), new V3(0, 1, 0), dF, cF, 0);
                Quad(bC, new V3(x0, cy, z0), new V3(x1, cy, z0), new V3(x1, cy, z1), new V3(x0, cy, z1), new V3(0, -1, 0), dC, cC, 0);
                // bốn tường (mặt trong). Tường phía ban công: chừa lỗ cửa rộng 1,8 m cao 2,6 m
                float nearA = A == 0 ? (sg > 0 ? x0 : x1) : (sg > 0 ? z0 : z1); float off = 0.015f * sg;
                void Wall(V3 p0, V3 p1, float ya, float yb, V3 n) => Quad(bW, new V3(p0.x, ya, p0.z), new V3(p1.x, ya, p1.z), new V3(p1.x, yb, p1.z), new V3(p0.x, yb, p0.z), n, dW, cW, 1);
                if (A == 1)
                {
                    float zb = sg > 0 ? z1 : z0, zn = nearA + off;
                    Wall(new V3(x0, 0, zb), new V3(x1, 0, zb), fy, cy, new V3(0, 0, -sg));
                    Wall(new V3(x0, 0, z0), new V3(x0, 0, z1), fy, cy, new V3(1, 0, 0)); Wall(new V3(x1, 0, z0), new V3(x1, 0, z1), fy, cy, new V3(-1, 0, 0));
                    Wall(new V3(x0, 0, zn), new V3(dcx - HW, 0, zn), fy, cy, new V3(0, 0, sg)); Wall(new V3(dcx + HW, 0, zn), new V3(x1, 0, zn), fy, cy, new V3(0, 0, sg));
                    Wall(new V3(dcx - HW, 0, zn), new V3(dcx + HW, 0, zn), fy + DH, cy, new V3(0, 0, sg));
                    // ô cửa xuyên qua bề dày tường
                    float za = dcz - th / 2 - 0.02f, zc = dcz + th / 2 + 0.02f;
                    Wall(new V3(dcx - HW, 0, za), new V3(dcx - HW, 0, zc), fy, fy + DH, new V3(1, 0, 0)); Wall(new V3(dcx + HW, 0, za), new V3(dcx + HW, 0, zc), fy, fy + DH, new V3(-1, 0, 0));
                    Quad(bW, new V3(dcx - HW, fy + DH, za), new V3(dcx + HW, fy + DH, za), new V3(dcx + HW, fy + DH, zc), new V3(dcx - HW, fy + DH, zc), new V3(0, -1, 0), dW, cW, 0);
                    Quad(bF, new V3(dcx - HW, fy + 0.005f, za), new V3(dcx + HW, fy + 0.005f, za), new V3(dcx + HW, fy + 0.005f, zc), new V3(dcx - HW, fy + 0.005f, zc), new V3(0, 1, 0), dF, cF, 0);
                }
                else
                {
                    float xb = sg > 0 ? x1 : x0, xn = nearA + off;
                    Wall(new V3(xb, 0, z0), new V3(xb, 0, z1), fy, cy, new V3(-sg, 0, 0));
                    Wall(new V3(x0, 0, z0), new V3(x1, 0, z0), fy, cy, new V3(0, 0, 1)); Wall(new V3(x0, 0, z1), new V3(x1, 0, z1), fy, cy, new V3(0, 0, -1));
                    Wall(new V3(xn, 0, z0), new V3(xn, 0, dcz - HW), fy, cy, new V3(sg, 0, 0)); Wall(new V3(xn, 0, dcz + HW), new V3(xn, 0, z1), fy, cy, new V3(sg, 0, 0));
                    Wall(new V3(xn, 0, dcz - HW), new V3(xn, 0, dcz + HW), fy + DH, cy, new V3(sg, 0, 0));
                    float xa = dcx - th / 2 - 0.02f, xc = dcx + th / 2 + 0.02f;
                    Wall(new V3(xa, 0, dcz - HW), new V3(xc, 0, dcz - HW), fy, fy + DH, new V3(0, 0, 1)); Wall(new V3(xa, 0, dcz + HW), new V3(xc, 0, dcz + HW), fy, fy + DH, new V3(0, 0, -1));
                    Quad(bW, new V3(xa, fy + DH, dcz - HW), new V3(xc, fy + DH, dcz - HW), new V3(xc, fy + DH, dcz + HW), new V3(xa, fy + DH, dcz + HW), new V3(0, -1, 0), dW, cW, 0);
                    Quad(bF, new V3(xa, fy + 0.005f, dcz - HW), new V3(xc, fy + 0.005f, dcz - HW), new V3(xc, fy + 0.005f, dcz + HW), new V3(xa, fy + 0.005f, dcz + HW), new V3(0, 1, 0), dF, cF, 0);
                }
                // bản 39: khu lớn: lưới đèn trần mỗi ~6 m (vũng sáng cho LookFx)
                int nlx = Mathf.Max(1, Mathf.RoundToInt((x1 - x0) / 6)), nlz = Mathf.Max(1, Mathf.RoundToInt((z1 - z0) / 6));
                for (int la = 0; la < nlx; la++) for (int lb = 0; lb < nlz; lb++)
                {
                    float mx = x0 + (x1 - x0) * (la + 0.5f) / nlx, mz = z0 + (z1 - z0) * (lb + 0.5f) / nlz;
                    Quad(bL, new V3(mx - 0.6f, cy - 0.02f, mz - 1.2f), new V3(mx + 0.6f, cy - 0.02f, mz - 1.2f), new V3(mx + 0.6f, cy - 0.02f, mz + 1.2f), new V3(mx - 0.6f, cy - 0.02f, mz + 1.2f), new V3(0, -1, 0), 0.4f, Color.white, 0);
                    if ((la + lb) % 2 == 0 || nlx * nlz <= 4) lights.Add((Cv.P(new V3(mx, cy - 0.4f, mz)), -1));
                }
            }
            // bản 39: vách trong các khu mới (bốn mặt đứng, mặt trên chạm trần nên không cần)
            var w = def.walls;
            for (int i = 0; i + 5 < w.Length; i += 6)
            {
                float x0 = w[i], z0 = w[i + 1], x1 = w[i + 2], z1 = w[i + 3], y0 = w[i + 4], y1 = w[i + 5];
                void Side(V3 p0, V3 p1, V3 n) => Quad(bW, new V3(p0.x, y0, p0.z), new V3(p1.x, y0, p1.z), new V3(p1.x, y1, p1.z), new V3(p0.x, y1, p0.z), n, dW, cW, 1);
                Side(new V3(x0, 0, z0), new V3(x1, 0, z0), new V3(0, 0, -1)); Side(new V3(x0, 0, z1), new V3(x1, 0, z1), new V3(0, 0, 1));
                Side(new V3(x0, 0, z0), new V3(x0, 0, z1), new V3(-1, 0, 0)); Side(new V3(x1, 0, z0), new V3(x1, 0, z1), new V3(1, 0, 0));
            }
            void Emit(RoomB b, int mi, string name)
            {
                if (b.tris.Count == 0 || mi < 0) return;
                var me = new Mesh { name = name }; if (b.pos.Count > 65000) me.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32; me.SetVertices(b.pos); me.SetNormals(b.nrm); me.SetUVs(0, b.uv); if (baked) for (int i = 0; i < b.col.Count; i++) b.col[i] = new Color(b.col[i].r / BAKE_SCALE, b.col[i].g / BAKE_SCALE, b.col[i].b / BAKE_SCALE, 1); me.SetColors(b.col); me.SetTriangles(b.tris, 0); me.RecalculateBounds();
                var mat = gfx.Mat(mi, true); mat.SetFloat("_Lit", 0); if (baked) Bake(mat); Add(name, me, mat);
            }
            Emit(bF, mFloor, "room-floor"); Emit(bC, mCeil, "room-ceil"); Emit(bW, mWall, "room-wall"); Emit(bL, lightMat >= 0 ? lightMat : mCeil, "room-light");
        }
        // bản 39: rãnh giữa tường và trần (như ảnh mẫu): dải tối lõm sát trần + nẹp sáng nhô ra bên dưới + vệt tối trên trần sát tường.
        // Dựng từ hộp va chạm: mặt đứng của mọi khối cao chạm trần; chia mỗi mặt thành đoạn 1 m, bỏ đoạn bị khối khác che.
        void BuildGrooves(ModelGfx gfx)
        {
            if (src == null || src.coll.Count == 0 || src.own) return; // bản 44b: map tự có nẹp viền riêng (Mất Điện): không thêm rãnh, tránh chồng mặt nhấp nháy
            int mCeil = Best(s => s.ceilN), mWall = Best(s => s.wallN); if (mWall < 0) return; if (mCeil < 0) mCeil = mWall;
            float bs = baked ? BAKE_SCALE : 1; // map nướng sáng lưu màu chia đôi
            Color Avg(Color c, float n) => n > 0 ? new Color(c.r / n * bs, c.g / n * bs, c.b / n * bs, 1) : Color.white;
            var sC = St(mCeil); var sW = St(mWall);
            Color cC = Lum(Avg(sC.ceilC, sC.ceilN), 0.45f), cW = Lum(Avg(sW.wallC, sW.wallN), 0.45f);
            Color dark = new Color(cW.r * 0.16f, cW.g * 0.15f, cW.b * 0.13f, 1), trim = Color.Lerp(cC, Color.white, 0.45f), shade = new Color(cC.r * 0.42f, cC.g * 0.42f, cC.b * 0.4f, 1);
            if (baked) trim = new Color(cC.r * 0.62f, cC.g * 0.58f, cC.b * 0.5f, 1); // nẹp gỗ nhạt thay cho vạch trắng gắt
            var boxes = src.coll; const float G = 4;
            // lưới 4 m để tìm nhanh khối che
            var grid = new Dictionary<long, List<int>>();
            long Key(int a, int b) => ((long)a << 32) ^ (uint)b;
            for (int i = 0; i < boxes.Count; i++)
            {
                var b = boxes[i]; if (b.max.y - b.min.y < 0.05f) continue;
                for (int a = Mathf.FloorToInt(b.min.x / G); a <= Mathf.FloorToInt(b.max.x / G); a++)
                    for (int c = Mathf.FloorToInt(b.min.z / G); c <= Mathf.FloorToInt(b.max.z / G); c++)
                    { if (!grid.TryGetValue(Key(a, c), out var l)) grid[Key(a, c)] = l = new List<int>(); if (l.Count < 4000) l.Add(i); }
            }
            bool Solid(float x, float y, float z, int self)
            {
                if (!grid.TryGetValue(Key(Mathf.FloorToInt(x / G), Mathf.FloorToInt(z / G)), out var l)) return false;
                foreach (int k in l) { if (k == self) continue; var b = boxes[k]; if (x > b.min.x && x < b.max.x && z > b.min.z && z < b.max.z && y > b.min.y && y < b.max.y) return true; }
                return false;
            }
            var bG = new RoomB(); var bT = new RoomB(); var bS = new RoomB();
            int pieces = 0;
            for (int i = 0; i < boxes.Count && pieces < 40000; i++)
            {
                var b = boxes[i]; if (b.max.y - b.min.y < 2.0f) continue;
                for (int f = 0; f < 4; f++)
                {
                    // mặt: 0 -x, 1 +x, 2 -z, 3 +z
                    V3 n = f == 0 ? new V3(-1, 0, 0) : f == 1 ? new V3(1, 0, 0) : f == 2 ? new V3(0, 0, -1) : new V3(0, 0, 1);
                    bool alongZ = f < 2; float plane = f == 0 ? b.min.x : f == 1 ? b.max.x : f == 2 ? b.min.z : b.max.z;
                    float t0 = alongZ ? b.min.z : b.min.x, t1 = alongZ ? b.max.z : b.max.x; float len = t1 - t0; if (len < 0.3f) continue;
                    int np = Mathf.Max(1, Mathf.RoundToInt(len)); float step = len / np;
                    for (int k = 0; k < np; k++)
                    {
                        float s0 = t0 + k * step, s1 = s0 + step, sm = (s0 + s1) * 0.5f;
                        float ox = alongZ ? plane + n.x * 0.25f : sm, oz = alongZ ? sm : plane + n.z * 0.25f;
                        float C = src.CeilAt(ox, b.min.y + 1.0f, oz);
                        // bản 39b: lưới trần cao hơn mặt tường 0,1 m (6,9 so với 6,8) làm gần hết tường bị bỏ: chấp nhận lệch 0,3 m, rãnh đặt ở đỉnh tường
                        if (C > 40 || b.max.y < C - 0.3f || b.min.y > C - 2.0f) continue;
                        C = Mathf.Min(C, b.max.y);
                        if (Solid(ox, C - 0.1f, oz, i) || Solid(ox, C - 1.0f, oz, i)) continue;
                        V3 P(float t, float y, float o) => alongZ ? new V3(plane + n.x * o, y, t) : new V3(t, y, plane + n.z * o);
                        float yA = C - 0.26f, yB = C - 0.005f, yL = C - 0.36f; // dải lõm 0,26 m, nẹp 0,1 m nhô 0,06 m: nhìn rõ từ máy quay ở xa
                        // dải lõm tối
                        Quad(bG, P(s0, yA, 0.006f), P(s1, yA, 0.006f), P(s1, yB, 0.006f), P(s0, yB, 0.006f), n, 0.02f, dark, 1);
                        // nẹp: mặt trước, mặt trên, mặt dưới
                        Quad(bT, P(s0, yL, 0.06f), P(s1, yL, 0.06f), P(s1, yA, 0.06f), P(s0, yA, 0.06f), n, 0.02f, trim, 1);
                        Quad(bT, P(s0, yA, 0.006f), P(s1, yA, 0.006f), P(s1, yA, 0.06f), P(s0, yA, 0.06f), new V3(0, 1, 0), 0.02f, trim, 0);
                        Quad(bT, P(s0, yL, 0.006f), P(s1, yL, 0.006f), P(s1, yL, 0.06f), P(s0, yL, 0.06f), new V3(0, -1, 0), 0.02f, Color.Lerp(trim, dark, 0.45f), 0);
                        // vệt tối trên trần sát tường
                        Quad(bS, P(s0, C - 0.004f, 0.006f), P(s1, C - 0.004f, 0.006f), P(s1, C - 0.004f, 0.16f), P(s0, C - 0.004f, 0.16f), new V3(0, -1, 0), 0.02f, shade, 0);
                        pieces++;
                    }
                }
            }
            void Emit(RoomB rb, int mi, string name)
            {
                if (rb.tris.Count == 0 || mi < 0) return;
                var me = new Mesh { name = name }; if (rb.pos.Count > 65000) me.indexFormat = IndexFormat.UInt32;
                me.SetVertices(rb.pos); me.SetNormals(rb.nrm); me.SetUVs(0, rb.uv); if (baked) for (int i = 0; i < rb.col.Count; i++) rb.col[i] = new Color(rb.col[i].r / BAKE_SCALE, rb.col[i].g / BAKE_SCALE, rb.col[i].b / BAKE_SCALE, 1); me.SetColors(rb.col); me.SetTriangles(rb.tris, 0); me.RecalculateBounds();
                var mat = gfx.Mat(mi, true); mat.SetFloat("_Lit", 0); if (baked) Bake(mat); Add(name, me, mat);
            }
            Emit(bG, mWall, "groove"); Emit(bT, mCeil, "groove-trim"); Emit(bS, mCeil, "groove-shade");
        }
        // một mặt phẳng 4 đỉnh (toạ độ game), toạ độ ảnh theo mét x mật độ; plane 0: theo x-z, 1: theo chiều ngang tường và y
        static void Quad(RoomB b, V3 p0, V3 p1, V3 p2, V3 p3, V3 n, float dens, Color c, int plane)
        {
            Vector2 U(V3 p) => plane == 0 ? new Vector2(p.x * dens, p.z * dens) : new Vector2((p.x + p.z) * dens, p.y * dens);
            int i0 = b.pos.Count; var N = Cv.P(n);
            foreach (var p in new[] { p0, p1, p2, p3 }) { b.pos.Add(Cv.P(p)); b.nrm.Add(N); b.uv.Add(U(p)); b.col.Add(c); }
            // chiều tam giác theo pháp tuyến mong muốn (Unity: mặt trước theo chiều kim đồng hồ)
            var f = Vector3.Cross(b.pos[i0 + 1] - b.pos[i0], b.pos[i0 + 2] - b.pos[i0]);
            if (Vector3.Dot(f, N) >= 0) { b.tris.Add(i0); b.tris.Add(i0 + 1); b.tris.Add(i0 + 2); b.tris.Add(i0); b.tris.Add(i0 + 2); b.tris.Add(i0 + 3); }
            else { b.tris.Add(i0); b.tris.Add(i0 + 2); b.tris.Add(i0 + 1); b.tris.Add(i0); b.tris.Add(i0 + 3); b.tris.Add(i0 + 2); }
        }
    }
}
