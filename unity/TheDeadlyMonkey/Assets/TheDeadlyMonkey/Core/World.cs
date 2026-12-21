// Thế giới va chạm: toàn bộ map là các hộp thẳng trục (AABB).
// Va chạm hình viên thuốc (capsule) đứng thẳng với hộp, tia (ray) với hộp, cổng thoát là hộp chặn bật/tắt được.
// Bản web dùng lưới tam giác (BVH); hộp cho cùng kết quả với map này mà nhẹ và chạy giống hệt trên máy chủ.
using System;
using System.Collections.Generic;

namespace TDM.Core
{
    public class ExitMarker { public V3 p, outDir; public float w; }

    public class Markers
    {
        public List<V3> monkey = new List<V3>(), monster = new List<V3>(), gun = new List<V3>(), coin = new List<V3>(), task = new List<V3>();
        public List<ExitMarker> exit = new List<ExitMarker>();
        public List<Bar> bars = new List<Bar>(); public List<DoorMarker> doors = new List<DoorMarker>();
        // bản 26: thùng gỗ dời được, tường mỏng quái phá được, thang máy, nắp cống, vũng nước dột (x, z, bán kính), chỗ khói bốc lên
        public List<V3> crates = new List<V3>(), hatch = new List<V3>(), haze = new List<V3>();
        public List<ThinMarker> thin = new List<ThinMarker>(); public List<ElevMarker> elev = new List<ElevMarker>();
        public List<float[]> puddles = new List<float[]>();
        public List<float[]> lockers = new List<float[]>(), lifts = new List<float[]>(); // bản 43: tủ và lối tắt của quái đặt sẵn trong map
    }
    public class ThinMarker { public V3 p, tan; public float w, h; }
    public class ElevMarker { public V3 p; public float yaw; } // p: tâm sàn buồng thang, yaw: hướng cửa buồng quay ra

    public class Blocker { public Box box; public bool on = true; public ExitMarker exit; public Door door; public int kind; public object tag; } // bản 26: kind 0 cổng, 1 cửa sập, 2 thùng gỗ, 3 tường mỏng, 4 buồng thang máy
    // bản 14: xà để đu (đoạn thẳng nằm ngang a-b) và khung cửa khỉ đóng sập được (p: tâm sàn, tan: hướng bề ngang cửa)
    public class Bar { public V3 a, b; }
    public class DoorMarker { public V3 p, tan; public float w, h = 4f; }
    public class Door { public int i; public V3 p, tan; public float w, h, hp, t, cd; public int st; public Blocker b; } // st: 0 mở, 1 đóng, 2 bị phá

    // vật thể chỉ để nhìn (máy người chơi vẽ), lõi luật chơi không dùng
    public class VisBox
    {
        public float x, y, z, w, h, d; public string mat; public string top; public bool noTop; public bool fallback;
    }
    public class Deco { public string type; public V3 p, q; }
    public class MoverDef { public V3 lo, hi; public int kind, src; } // bản 38: khối gốc của đồ dời được (toạ độ game)

    public class MapSource
    {
        public string name;
        public List<Box> coll = new List<Box>();
        public List<VisBox> vis = new List<VisBox>();
        public List<Deco> deco = new List<Deco>();
        public List<float[]> ceilRects = new List<float[]>();
        public Markers markers = new Markers();
        public float climbMax = float.PositiveInfinity, ceil, floor;
        public Box play, bounds;
        public float wallH;
        public string id = "";
        public float water = float.NaN; public float[] wet = new float[0], route = new float[0]; // bản 42: Vượt nước
        public bool own; public float release, repair; // bản 43: map tự có trạm, tủ, cổng (Blackout); giây nhốt quái, giây sửa một trạm
        // bản 36: độ cao trần theo ô 1 m (đại sảnh cao hơn trần thường); ô ngoài lưới dùng ceil
        public float[] roof; public float roofX, roofZ; public int roofW, roofD;
        // bản 38: phòng mới ở đầu cầu thang (nằm trên trần phòng dưới) và đồ dời được của map
        public List<Box> rooms = new List<Box>(); public List<MoverDef> movers = new List<MoverDef>();
        // bản 39: khối cầu thang (đi lên bằng bậc, không tự bật nhảy lên bậc)
        public List<Box> stairs = new List<Box>();
        public bool OnStairs(V3 p) { foreach (var b in stairs) if (p.x >= b.min.x - 0.6f && p.x <= b.max.x + 0.6f && p.z >= b.min.z - 0.6f && p.z <= b.max.z + 0.6f && p.y >= b.min.y - 0.5f && p.y <= b.max.y + 0.5f) return true; return false; }
        public float CeilAt(float x, float y, float z)
        {
            foreach (var r in rooms) if (x >= r.min.x && x <= r.max.x && z >= r.min.z && z <= r.max.z && y >= r.min.y - 0.8f) return r.max.y;
            return CeilAt(x, z);
        }
        public float CeilAt(float x, float z)
        {
            if (roof == null) return ceil > 0 ? ceil : 1e4f;
            int i = (int)MathF.Floor(x - roofX), j = (int)MathF.Floor(z - roofZ);
            return i < 0 || j < 0 || i >= roofW || j >= roofD ? ceil : roof[i * roofD + j];
        }
    }

    public struct RayHitInfo { public float dist; public V3 n; public V3 point; public int box; }

    public class World
    {
        public MapSource src;
        public Box[] boxes; public bool[] stepBox;
        public List<Blocker> blockers = new List<Blocker>();
        public List<Door> doors = new List<Door>(); public List<Blocker> thin = new List<Blocker>(); // bản 26: tường mỏng
        public Markers markers;
        public float climbMax;
        public Box play;
        public Nav nav;

        // lưới chia ô để tìm nhanh các hộp gần một điểm
        const float GC = 4f;
        float gx0, gz0; int gw, gh; List<int>[] grid;

        public World(MapSource s)
        {
            src = s; boxes = s.coll.ToArray(); markers = s.markers; climbMax = s.climbMax; play = s.play;
            // bản 39: đánh dấu các bậc cầu thang (tấm mỏng nằm trong khối cầu thang): đi lên là đặt chân lên mặt bậc, không coi là tường
            stepBox = new bool[boxes.Length];
            if (s.stairs.Count > 0)
                for (int k = 0; k < boxes.Length; k++)
                {
                    var b = boxes[k]; float th = b.max.y - b.min.y, lx = b.max.x - b.min.x, lz = b.max.z - b.min.z;
                    if (th > 0.45f || MathF.Min(lx, lz) > 0.4f) continue;
                    foreach (var st in s.stairs)
                        if (b.min.x >= st.min.x - 0.05f && b.max.x <= st.max.x + 0.05f && b.min.z >= st.min.z - 0.05f && b.max.z <= st.max.z + 0.05f && b.max.y <= st.max.y + 0.05f) { stepBox[k] = true; break; }
                }
            BuildGrid();
        }

        void BuildGrid()
        {
            float x0 = float.MaxValue, z0 = float.MaxValue, x1 = float.MinValue, z1 = float.MinValue;
            foreach (var b in boxes) { x0 = MathF.Min(x0, b.min.x); z0 = MathF.Min(z0, b.min.z); x1 = MathF.Max(x1, b.max.x); z1 = MathF.Max(z1, b.max.z); }
            gx0 = x0 - 1; gz0 = z0 - 1; gw = (int)MathF.Ceiling((x1 - gx0 + 1) / GC) + 1; gh = (int)MathF.Ceiling((z1 - gz0 + 1) / GC) + 1;
            grid = new List<int>[gw * gh];
            for (int k = 0; k < boxes.Length; k++)
            {
                var b = boxes[k];
                int i0 = CX(b.min.x), i1 = CX(b.max.x), j0 = CZ(b.min.z), j1 = CZ(b.max.z);
                for (int j = j0; j <= j1; j++) for (int i = i0; i <= i1; i++) { int ci = j * gw + i; (grid[ci] ??= new List<int>()).Add(k); }
            }
            stamp = new int[boxes.Length];
        }
        int CX(float x) => MathX.Clamp((int)MathF.Floor((x - gx0) / GC), 0, gw - 1);
        int CZ(float z) => MathX.Clamp((int)MathF.Floor((z - gz0) / GC), 0, gh - 1);
        int[] stamp; int stampN;
        readonly List<int> qbuf = new List<int>(64);
        // các hộp có thể chạm vùng [x0..x1]x[z0..z1]
        List<int> Query(float x0, float z0, float x1, float z1)
        {
            qbuf.Clear(); stampN++;
            int i0 = CX(x0), i1 = CX(x1), j0 = CZ(z0), j1 = CZ(z1);
            for (int j = j0; j <= j1; j++) for (int i = i0; i <= i1; i++)
            {
                var l = grid[j * gw + i]; if (l == null) continue;
                foreach (int k in l) if (stamp[k] != stampN) { stamp[k] = stampN; qbuf.Add(k); }
            }
            return qbuf;
        }

        // bản 26: có hộp nào chạm vùng [x0..x1]x[y0..y1]x[z0..z1] không (lưới dẫn đường của map Mê cung bỏ ô bị vách mỏng cắt ngang)
        public bool Overlaps(float x0, float y0, float z0, float x1, float y1, float z1)
        {
            var l = Query(x0, z0, x1, z1);
            foreach (int k in l) { var b = boxes[k]; if (b.max.x > x0 && b.min.x < x1 && b.max.z > z0 && b.min.z < z1 && b.max.y > y0 && b.min.y < y1) return true; }
            return false;
        }
        // ---------------- tia
        // Mặt hộp tính cả hai phía (như DoubleSide): gốc nằm trong hộp thì tia chạm mặt ra.
        static bool RayBox(in Box b, V3 o, V3 d, out float t, out V3 n)
        {
            t = 0; n = V3.Zero;
            float tmin = float.MinValue, tmax = float.MaxValue; int amin = -1, amax = -1; float smin = 0, smax = 0;
            for (int a = 0; a < 3; a++)
            {
                float oa = a == 0 ? o.x : a == 1 ? o.y : o.z, da = a == 0 ? d.x : a == 1 ? d.y : d.z;
                float lo = a == 0 ? b.min.x : a == 1 ? b.min.y : b.min.z, hi = a == 0 ? b.max.x : a == 1 ? b.max.y : b.max.z;
                if (MathF.Abs(da) < 1e-9f) { if (oa < lo || oa > hi) return false; continue; }
                float t1 = (lo - oa) / da, t2 = (hi - oa) / da; float s1 = -1, s2 = 1;
                if (t1 > t2) { (t1, t2) = (t2, t1); s1 = 1; s2 = -1; }
                if (t1 > tmin) { tmin = t1; amin = a; smin = s1; }
                if (t2 < tmax) { tmax = t2; amax = a; smax = s2; }
                if (tmin > tmax) return false;
            }
            if (tmax < 0) return false;
            if (tmin >= 0 && amin >= 0) { t = tmin; n = Axis(amin, smin); return true; }
            if (amax < 0) return false;
            t = tmax; n = Axis(amax, smax); return true;
        }
        static V3 Axis(int a, float s) => a == 0 ? new V3(s, 0, 0) : a == 1 ? new V3(0, s, 0) : new V3(0, 0, s);

        // tia đầu tiên chạm map (không tính cổng)
        public bool RayFirst(V3 o, V3 d, float maxD, out RayHitInfo hit)
        {
            hit = default; float best = maxD; bool ok = false;
            V3 e = o + d * MathF.Min(maxD, 400f);
            var l = Query(MathF.Min(o.x, e.x), MathF.Min(o.z, e.z), MathF.Max(o.x, e.x), MathF.Max(o.z, e.z));
            foreach (int k in l)
            {
                if (RayBox(boxes[k], o, d, out float t, out V3 n) && t <= best) { best = t; hit.dist = t; hit.n = n; hit.box = k; ok = true; }
            }
            if (ok) hit.point = o + d * hit.dist;
            return ok;
        }
        // quét một quả cầu bán kính r (thân khỉ bị ném) dọc tia: va chạm thật với hộp map và cổng đóng.
        // hit.point = điểm chạm trên mặt khối, hit.n = pháp tuyến mặt (hướng ra ngoài khối), hit.box = khối (-1 là cổng).
        // edge = chạm vào cạnh / góc khối chứ không phải mặt phẳng (khỉ sượt qua đầu vách, không đập thẳng).
        public bool SweepSphere(V3 o, V3 d, float maxD, float r, out RayHitInfo hit, out bool edge, out float top)
        {
            hit = default; edge = false; top = float.MaxValue; float best = maxD; bool ok = false; Box hb = default;
            V3 e = o + d * MathF.Min(maxD, 400f);
            var l = Query(MathF.Min(o.x, e.x) - r, MathF.Min(o.z, e.z) - r, MathF.Max(o.x, e.x) + r, MathF.Max(o.z, e.z) + r);
            foreach (int k in l) if (SweepBox(boxes[k], o, d, r, out float t, out V3 n) && t <= best) { best = t; hit.dist = t; hit.n = n; hit.box = k; hb = boxes[k]; ok = true; }
            foreach (var g in blockers)
            {
                if (!g.on) continue;
                if (SweepBox(g.box, o, d, r, out float t, out V3 n) && t <= best) { best = t; hit.dist = t; hit.n = n; hit.box = -1; hb = g.box; ok = true; }
            }
            if (!ok) return false;
            V3 c = o + d * hit.dist; hit.point = hb.Clamp(c);
            top = hit.box < 0 ? float.MaxValue : hb.max.y;
            // tâm cầu nằm ngoài mặt phẳng của mặt chạm theo cả hai trục còn lại = chạm cạnh / góc
            int out_ = 0;
            if (c.x < hb.min.x - 1e-3f || c.x > hb.max.x + 1e-3f) out_++;
            if (c.y < hb.min.y - 1e-3f || c.y > hb.max.y + 1e-3f) out_++;
            if (c.z < hb.min.z - 1e-3f || c.z > hb.max.z + 1e-3f) out_++;
            edge = out_ >= 2;
            if (edge) { V3 dn = c - hit.point; float L = dn.Length; if (L > 1e-4f) hit.n = dn / L; }
            return true;
        }
        static bool SweepBox(in Box b0, V3 o, V3 d, float r, out float t, out V3 n)
        {
            var b = b0.Expand(r); t = 0; n = V3.Zero;
            bool inside = o.x > b.min.x && o.x < b.max.x && o.y > b.min.y && o.y < b.max.y && o.z > b.min.z && o.z < b.max.z;
            if (inside)
            {
                // đã lún vào (do bước trước): đẩy ra theo mặt gần nhất, chỉ tính khi đang đi vào khối
                float[] pen = { o.x - b.min.x, b.max.x - o.x, o.y - b.min.y, b.max.y - o.y, o.z - b.min.z, b.max.z - o.z };
                int bi = 0; for (int i = 1; i < 6; i++) if (pen[i] < pen[bi]) bi = i;
                n = Axis(bi / 2, bi % 2 == 0 ? -1 : 1);
                if (d.x * n.x + d.y * n.y + d.z * n.z >= 0) return false;
                return true;
            }
            if (!RayBox(b, o, d, out t, out n)) return false;
            return t >= 0;
        }
        // tất cả các mặt trên/dưới mà tia thẳng đứng từ trên xuống chạm (cho lưới dẫn đường)
        public void ColumnHits(float x, float z, List<(float y, float ny)> outHits)
        {
            outHits.Clear();
            var l = Query(x, z, x, z);
            foreach (int k in l)
            {
                var b = boxes[k];
                if (x < b.min.x || x > b.max.x || z < b.min.z || z > b.max.z) continue;
                outHits.Add((b.max.y, 1)); outHits.Add((b.min.y, -1));
            }
        }
        // tia chạm map hoặc cổng đóng: trả về khoảng cách (maxD nếu không chạm)
        public float RayHit(V3 o, V3 d, float maxD)
        {
            float r = RayFirst(o, d, maxD, out var h) && h.dist < maxD ? h.dist : maxD;
            foreach (var g in blockers)
            {
                if (!g.on) continue;
                float t = g.box.RayEnter(o, d); if (t >= 0) r = MathF.Min(r, t);
            }
            return r;
        }
        // như RayHit nhưng trả thêm pháp tuyến mặt chạm (để biết là tường, sàn hay trần)
        public float RayHitN(V3 o, V3 d, float maxD, out V3 n) => RayHitN(o, d, maxD, out n, out _);
        // top: độ cao đỉnh khối bị chạm (cửa đóng coi như tường cao vô hạn) — để phân biệt tường thật với thùng, kệ thấp
        public float RayHitN(V3 o, V3 d, float maxD, out V3 n, out float top)
        {
            n = V3.Zero; float r = maxD; top = float.MaxValue;
            if (RayFirst(o, d, maxD, out var h) && h.dist < maxD) { r = h.dist; n = h.n; top = boxes[h.box].max.y; }
            foreach (var g in blockers)
            {
                if (!g.on) continue;
                float t = g.box.RayEnter(o, d); if (t >= 0 && t < r) { r = t; top = float.MaxValue; n = MathF.Abs(d.x) > MathF.Abs(d.z) ? new V3(-MathF.Sign(d.x), 0, 0) : new V3(0, 0, -MathF.Sign(d.z)); }
            }
            return r;
        }
        public bool Los(V3 a, V3 b)
        {
            V3 dv = b - a; float d = dv.Length; if (d < 0.01f) return true;
            dv /= d;
            if (RayFirst(a, dv, d, out var h) && h.dist < d - 0.05f) return false;
            foreach (var g in blockers) if (g.on) { float t = g.box.RayEnter(a, dv); if (t >= 0 && t < d) return false; }
            return true;
        }
        // có đang nằm lọt trong khối đặc không
        public bool InsideSolid(V3 p)
        {
            var l = Query(p.x, p.z, p.x, p.z);
            foreach (int k in l)
            {
                var b = boxes[k];
                if (p.x > b.min.x + 1e-3f && p.x < b.max.x - 1e-3f && p.z > b.min.z + 1e-3f && p.z < b.max.z - 1e-3f && p.y > b.min.y + 1e-3f && p.y < b.max.y - 1e-3f) return true;
            }
            return false;
        }

        // ---------------- va chạm capsule đứng: đoạn từ pos.y + r tới pos.y + r + h, bán kính r
        public void Collide(Char c)
        {
            float sx = c.pos.x, sz = c.pos.z, y0 = c.pos.y + c.r, h = c.h, r = c.r;
            bool ground = false, ceil = false; float wx = 0, wz = 0; int nw = 0;
            for (int it = 0; it < 3; it++)
            {
                bool moved = false;
                var l = Query(sx - r - 0.1f, sz - r - 0.1f, sx + r + 0.1f, sz + r + 0.1f);
                for (int qi = 0; qi < l.Count; qi++)
                {
                    var b = boxes[l[qi]];
                    // bậc cầu thang: chân trong khoảng 0,4 m dưới mặt bậc thì đứng lên mặt bậc (êm, không khựng như va tường)
                    if (stepBox != null && stepBox[l[qi]] && sx > b.min.x - r * 0.7f && sx < b.max.x + r * 0.7f && sz > b.min.z - r * 0.7f && sz < b.max.z + r * 0.7f)
                    {
                        float feet = y0 - r;
                        if (feet > b.max.y - 0.42f && feet < b.max.y + 0.02f && c.vel.y <= 2.5f) { if (feet < b.max.y) { y0 = b.max.y + r; moved = true; } ground = true; continue; }
                        if (feet >= b.max.y) continue;
                    }
                    if (PushOut(in b, ref sx, ref y0, ref sz, h, r, out V3 dir))
                    {
                        if (dir.y > 0.45f) ground = true;
                        else if (dir.y < -0.6f) ceil = true;
                        else if (MathF.Abs(dir.y) < 0.45f) { wx += dir.x; wz += dir.z; nw++; }
                        moved = true;
                    }
                }
                foreach (var g in blockers)
                {
                    if (!g.on) continue;
                    var bb = g.box;
                    float cy = MathX.Clamp((bb.min.y + bb.max.y) / 2, y0, y0 + h);
                    var pp = new V3(sx, cy, sz); var q = bb.Clamp(pp);
                    float d = V3.Dist(pp, q);
                    if (d < r && d > 1e-5f)
                    {
                        var dir = (pp - q) / d; float depth = r - d;
                        sx += dir.x * depth; y0 += dir.y * depth; sz += dir.z * depth;
                        if (MathF.Abs(dir.y) < 0.5f) { wx += dir.x; wz += dir.z; nw++; } else if (dir.y > 0.55f) ground = true;
                        moved = true;
                    }
                }
                if (!moved) break;
            }
            c.pos = new V3(sx, y0 - r, sz);
            c.ground = ground;
            if (ground && c.vel.y < 0) c.vel.y = 0;
            if (ceil && c.vel.y > 0) c.vel.y = 0;
            if (nw > 0)
            {
                float l = MathX.Hyp2(wx, wz); if (l < 1e-6f) l = 1; wx /= l; wz /= l;
                c.hasWall = true; c.wallN = new V3(wx, 0, wz);
                float vn = c.vel.x * wx + c.vel.z * wz;
                if (vn < 0) { c.vel.x -= wx * vn; c.vel.z -= wz * vn; }
            }
            else c.hasWall = false;
        }

        // đẩy đoạn thẳng đứng (x, y0..y0+h, z) bán kính r ra khỏi hộp; trả về hướng đẩy
        static bool PushOut(in Box b, ref float x, ref float y0, ref float z, float h, float r, out V3 dir)
        {
            dir = V3.Zero;
            float y1 = y0 + h;
            if (x < b.min.x - r || x > b.max.x + r || z < b.min.z - r || z > b.max.z + r || y1 < b.min.y - r || y0 > b.max.y + r) return false;
            float qx = MathX.Clamp(x, b.min.x, b.max.x), qz = MathX.Clamp(z, b.min.z, b.max.z);
            float sy, by;
            if (y1 < b.min.y) { sy = y1; by = b.min.y; }
            else if (y0 > b.max.y) { sy = y0; by = b.max.y; }
            else { sy = MathX.Clamp((b.min.y + b.max.y) * 0.5f, y0, y1); by = sy; }
            float dx = x - qx, dy = sy - by, dz = z - qz;
            float d = MathF.Sqrt(dx * dx + dy * dy + dz * dz);
            if (d >= r) return false;
            if (d > 1e-5f)
            {
                dir = new V3(dx / d, dy / d, dz / d); float depth = r - d;
                x += dir.x * depth; y0 += dir.y * depth; z += dir.z * depth;
                return true;
            }
            // lõi đoạn nằm hẳn trong hộp: đẩy theo hướng ngắn nhất
            float up = b.max.y - y0 + r, dn = y1 - b.min.y + r, px = b.max.x - x + r, nx = x - b.min.x + r, pz = b.max.z - z + r, nz = z - b.min.z + r;
            float m = up; dir = V3.Up;
            if (px < m) { m = px; dir = new V3(1, 0, 0); }
            if (nx < m) { m = nx; dir = new V3(-1, 0, 0); }
            if (pz < m) { m = pz; dir = new V3(0, 0, 1); }
            if (nz < m) { m = nz; dir = new V3(0, 0, -1); }
            if (dn < m) { m = dn; dir = V3.Down; }
            x += dir.x * m; y0 += dir.y * m; z += dir.z * m;
            return true;
        }

        // bước lên bậc thấp
        public bool StepUp(Char c, float dx, float dz, float maxStep)
        {
            float l = MathX.Hyp2(dx, dz); if (l < 0.01f) return false;
            var o = new V3(c.pos.x + dx / l * (c.r + 0.18f), c.pos.y + maxStep + 0.05f, c.pos.z + dz / l * (c.r + 0.18f));
            if (!RayFirst(o, V3.Down, 1e9f, out var hh) || hh.dist > maxStep + 0.04f || hh.n.y < 0.7f) return false;
            float top = hh.point.y; if (top - c.pos.y < 0.06f) return false;
            if (RayFirst(new V3(o.x, top + 0.05f, o.z), V3.Up, 1e9f, out var up) && up.dist < c.h + c.r * 2) return false;
            c.pos.y = top + 0.02f; if (c.vel.y < 0) c.vel.y = 0;
            return true;
        }
    }
}
