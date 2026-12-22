// Lưới dẫn đường nhiều tầng: dò từ trên xuống, mỗi mặt đứng được có đủ khoảng trống là một nút.
// Cạnh: đi bộ (chênh <= 0.55 m), leo lên (khỉ còn tay và quái, chênh <= 6 m), nhảy xuống.
using System;
using System.Collections.Generic;

namespace TDM.Core
{
    public class Agent
    {
        public bool climb; public float drop, head; public int clear;
        public static readonly Agent Monkey = new Agent { climb = true, drop = 6.5f, head = 1.25f };
        public static readonly Agent MonkeyNoArm = new Agent { climb = false, drop = 6.5f, head = 1.25f };
        public static readonly Agent Monster = new Agent { climb = true, drop = 6.5f, head = 2.35f, clear = 0 };
    }

    public class FloodResult { public List<int> list = new List<int>(); public float[] d; public int[] f; public uint st; public uint[] seen; }

    public class Nav
    {
        const float STEP = 0.55f, CLIMB = 6.0f;
        public int W, H, N; public float x0, z0, cell;
        public float[] X, Y, Z, HEAD; public int[] CI;
        public int[][] cellNodes;
        public int[][] adj; // cặp (nút, loại cạnh)
        public float[] pen; public byte[] ok, blocked, clear;
        public int blockVer, lastIters;

        public static Nav Build(World world, Box bounds, float cell = 0.5f, float maxY = float.PositiveInfinity, bool strict = false)
        {
            var nav = new Nav { cell = cell, x0 = bounds.min.x, z0 = bounds.min.z };
            nav.W = (int)MathF.Ceiling((bounds.max.x - nav.x0) / cell); nav.H = (int)MathF.Ceiling((bounds.max.z - nav.z0) / cell);
            int W = nav.W, H = nav.H;
            var X = new List<float>(); var Y = new List<float>(); var Z = new List<float>(); var HD = new List<float>(); var CI = new List<int>();
            var cellNodes = new int[W * H][];
            var hits = new List<(float y, float ny)>(); var list = new List<int>();
            for (int j = 0; j < H; j++) for (int i = 0; i < W; i++)
                {
                    float x = nav.x0 + (i + 0.5f) * cell, z = nav.z0 + (j + 0.5f) * cell;
                    world.ColumnHits(x, z, hits);
                    hits.Sort((a, b) => b.y.CompareTo(a.y));
                    list.Clear();
                    for (int hi = 0; hi < hits.Count; hi++)
                    {
                        var h = hits[hi]; float y = h.y;
                        if (h.ny <= 0.7f || y > maxY) continue;
                        float head = float.PositiveInfinity;
                        for (int h2i = 0; h2i < hits.Count; h2i++)
                        {
                            if (h2i == hi) continue; var h2 = hits[h2i]; float d = h2.y - y;
                            if (d > 0.02f || (d > -0.02f && h2.ny < -0.5f)) head = MathF.Min(head, MathF.Max(0, d));
                        }
                        if (head < 1.2f) continue;
                        if (strict && world.Overlaps(x - cell * 0.45f, y + 0.25f, z - cell * 0.45f, x + cell * 0.45f, y + 1.1f, z + cell * 0.45f)) continue; // bản 26: vách mỏng nằm lọt giữa hai tâm ô
                        bool dup = false; foreach (int k in list) if (MathF.Abs(Y[k] - y) < 0.05f) dup = true;
                        if (dup) continue;
                        int id = X.Count; X.Add(x); Y.Add(y); Z.Add(z); HD.Add(MathF.Min(head, 99)); CI.Add(j * W + i); list.Add(id);
                    }
                    if (list.Count > 0) { list.Sort((p, q) => Y[q].CompareTo(Y[p])); cellNodes[j * W + i] = list.ToArray(); }
                }
            int N = X.Count; nav.N = N;
            nav.X = X.ToArray(); nav.Y = Y.ToArray(); nav.Z = Z.ToArray(); nav.HEAD = HD.ToArray(); nav.CI = CI.ToArray(); nav.cellNodes = cellNodes;
            var adj = new int[N][]; var pen = new float[N]; var ok = new byte[N];
            int[,] DIRS = { { 1, 0 }, { -1, 0 }, { 0, 1 }, { 0, -1 }, { 1, 1 }, { 1, -1 }, { -1, 1 }, { -1, -1 } };
            for (int a = 0; a < N; a++)
            {
                int ci = nav.CI[a], i = ci % W, j = ci / W; float y = nav.Y[a];
                int flat = 0, walls = 0;
                for (int d = 0; d < 4; d++)
                {
                    int ii = i + DIRS[d, 0], jj = j + DIRS[d, 1];
                    if (ii < 0 || jj < 0 || ii >= W || jj >= H) continue;
                    if (nav.Near(jj * W + ii, y, STEP) >= 0) flat++; else walls++;
                }
                ok[a] = (byte)(flat >= 3 ? 1 : 0); pen[a] = walls;
            }
            var pen2 = (float[])pen.Clone();
            for (int a = 0; a < N; a++)
            {
                if (ok[a] == 0) continue; int ci = nav.CI[a], i = ci % W, j = ci / W;
                float m = 0;
                for (int d = 0; d < 8; d++) { int ii = i + DIRS[d, 0], jj = j + DIRS[d, 1]; if (ii < 0 || jj < 0 || ii >= W || jj >= H) continue; int b = nav.Near(jj * W + ii, nav.Y[a], STEP); if (b >= 0) m = MathF.Max(m, pen[b]); }
                pen2[a] = pen[a] * 1.2f + m * 0.4f;
            }
            bool solidBetween(int a, int b)
            {
                float dx = nav.X[b] - nav.X[a], dz = nav.Z[b] - nav.Z[a], l = MathX.Hyp2(dx, dz);
                var dir = new V3(dx / l, 0, dz / l);
                foreach (float f in new[] { 0.35f, 0.8f })
                {
                    float hy = nav.Y[a] + MathF.Min(f * (nav.Y[b] - nav.Y[a]), nav.Y[b] - nav.Y[a] - 0.15f);
                    if (!world.RayFirst(new V3(nav.X[a], hy, nav.Z[a]), dir, 1e9f, out var h) || h.dist > l + 0.05f || MathF.Abs(h.n.y) > 0.5f) return false;
                }
                return true;
            }
            // bản 49: vách mỏng hơn một ô (0,3 m) nằm lọt giữa hai tâm ô: trước đây lưới coi như đi xuyên được, bot trên map Noel cứ húc vào vách rồi đứng đó.
            // Bắn tia ngang ngực giữa hai ô kề nhau, có vách là không đi được. Vượt nước giữ nguyên lưới cũ.
            bool thinWalls = world.src == null || float.IsNaN(world.src.water);
            bool wallBetween(int a, int b)
            {
                float dx = nav.X[b] - nav.X[a], dz = nav.Z[b] - nav.Z[a], l = MathX.Hyp2(dx, dz);
                return world.RayHit(new V3(nav.X[a], MathF.Max(nav.Y[a], nav.Y[b]) + 0.7f, nav.Z[a]), new V3(dx / l, 0, dz / l), l) < l - 0.01f;
            }
            var e = new List<int>();
            for (int a = 0; a < N; a++)
            {
                e.Clear();
                if (ok[a] != 0)
                {
                    int ci = nav.CI[a], i = ci % W, j = ci / W; float y = nav.Y[a];
                    for (int d = 0; d < 8; d++)
                    {
                        int ii = i + DIRS[d, 0], jj = j + DIRS[d, 1];
                        if (ii < 0 || jj < 0 || ii >= W || jj >= H) continue;
                        var l = cellNodes[jj * W + ii]; if (l == null) continue;
                        foreach (int b in l)
                        {
                            if (ok[b] == 0) continue;
                            float dh = nav.Y[b] - y; int t = -1;
                            if (MathF.Abs(dh) <= STEP) t = 0; else if (dh > 0 && dh <= CLIMB) t = 1; else if (dh < 0) t = 2;
                            if (t < 0) continue;
                            if (t == 1 && (nav.Near(jj * W + ii, y, STEP) >= 0 || !solidBetween(a, b))) continue;
                            if (d >= 4)
                            {
                                if (t != 0) continue;
                                if (nav.Near(j * W + ii, y, STEP) < 0 || nav.Near(jj * W + i, y, STEP) < 0) continue;
                            }
                            // rơi xuống / leo lên thì phải thoáng: không rơi xuyên qua bậc cầu thang, không leo xuyên qua sàn trên
                            if (thinWalls && (t == 2 && nav.HEAD[b] < 0.9f - dh || t == 1 && nav.HEAD[a] < 0.9f + dh)) continue;
                            if (thinWalls && t != 1 && wallBetween(a, b)) continue;
                            e.Add(b); e.Add(t);
                        }
                    }
                }
                adj[a] = e.ToArray();
            }
            var clr = new byte[N]; for (int a = 0; a < N; a++) clr[a] = 9;
            var qq = new List<int>();
            for (int a = 0; a < N; a++) if (ok[a] == 0 || pen[a] > 0) { clr[a] = 0; qq.Add(a); }
            for (int h = 0; h < qq.Count; h++)
            {
                int a = qq[h]; if (clr[a] >= 3) continue; var ea = adj[a];
                for (int q = 0; q < ea.Length; q += 2) { int b = ea[q]; if (ea[q + 1] == 0 && clr[b] > clr[a] + 1) { clr[b] = (byte)(clr[a] + 1); qq.Add(b); } }
            }
            nav.adj = adj; nav.pen = pen2; nav.ok = ok; nav.blocked = new byte[N]; nav.clear = clr;
            return nav;
        }

        int Near(int ci, float y, float tol)
        {
            var l = cellNodes[ci]; if (l == null) return -1; int b = -1; float bd = tol;
            foreach (int k in l) { float d = MathF.Abs(Y[k] - y); if (d <= bd) { bd = d; b = k; } }
            return b;
        }

        static bool CanEdge(int t, float dh, Agent ag) => t == 0 || (t == 1 && ag.climb) || (t == 2 && -dh <= ag.drop);

        // nút gần vị trí nhất (ưu tiên mặt ngay dưới chân)
        public int Nearest(V3 p, float maxR = 4)
        {
            int ci = (int)MathF.Floor((p.x - x0) / cell), cj = (int)MathF.Floor((p.z - z0) / cell);
            int best = -1; float bd = float.PositiveInfinity;
            int R = (int)MathF.Ceiling(maxR / cell);
            for (int r = 0; r <= R; r++)
            {
                for (int j = cj - r; j <= cj + r; j++) for (int i = ci - r; i <= ci + r; i++)
                    {
                        if (Math.Max(Math.Abs(i - ci), Math.Abs(j - cj)) != r) continue;
                        if (i < 0 || j < 0 || i >= W || j >= H) continue;
                        var l = cellNodes[j * W + i]; if (l == null) continue;
                        foreach (int k in l)
                        {
                            if (ok[k] == 0 || blocked[k] != 0) continue;
                            float dy = Y[k] - p.y; if (dy > 1.0f) continue;
                            float dx = X[k] - p.x, dz = Z[k] - p.z;
                            float d = dx * dx + dz * dz + (dy < 0 ? dy * dy * 4 : 0);
                            if (d < bd) { bd = d; best = k; }
                        }
                    }
                if (best >= 0 && r * cell > MathF.Sqrt(bd) + cell) break;
            }
            return best;
        }

        // nút gần nhất trong tập đến được
        public int NearReachable(byte[] reach, V3 p)
        {
            if (reach == null) return Nearest(p.WithY(p.y + 0.4f), 3);
            int ci = (int)MathF.Floor((p.x - x0) / cell), cj = (int)MathF.Floor((p.z - z0) / cell);
            int best = -1; float bd = 1e9f;
            for (int r = 0; r <= 14; r++)
            {
                for (int j = cj - r; j <= cj + r; j++) for (int i = ci - r; i <= ci + r; i++)
                    {
                        if (Math.Max(Math.Abs(i - ci), Math.Abs(j - cj)) != r || i < 0 || j < 0 || i >= W || j >= H) continue;
                        var l = cellNodes[j * W + i]; if (l == null) continue;
                        foreach (int k in l) { if (reach[k] == 0 || blocked[k] != 0) continue; float d = MathX.Hyp2(X[k] - p.x, Z[k] - p.z) + MathF.Abs(Y[k] - p.y) * 0.3f; if (d < bd) { bd = d; best = k; } }
                    }
                if (best >= 0) break;
            }
            return best;
        }

        // hàng đợi ưu tiên bằng mảng số
        internal class FHeap
        {
            double[] k = new double[4096]; int[] v = new int[4096]; public int size;
            public void Clear() { size = 0; }
            public void Push(double key, int val)
            {
                if (size >= k.Length) { Array.Resize(ref k, k.Length * 2); Array.Resize(ref v, v.Length * 2); }
                int i = size++;
                while (i > 0) { int p = (i - 1) >> 1; if (k[p] <= key) break; k[i] = k[p]; v[i] = v[p]; i = p; }
                k[i] = key; v[i] = val;
            }
            public int Pop()
            {
                int top = v[0], n = --size;
                if (n > 0)
                {
                    double lk = k[n]; int lv = v[n], i = 0;
                    for (; ; ) { int c = 2 * i + 1; if (c >= n) break; if (c + 1 < n && k[c + 1] < k[c]) c++; if (k[c] >= lk) break; k[i] = k[c]; v[i] = v[c]; i = c; }
                    k[i] = lk; v[i] = lv;
                }
                return top;
            }
        }
        float EdgeCost(int a, int b, int t)
        {
            float dx = X[b] - X[a], dz = Z[b] - Z[a], dh = Y[b] - Y[a];
            return MathF.Sqrt(dx * dx + dz * dz) + (t == 1 ? 1.5f + dh * 0.6f : t == 2 ? 0.6f : 0) + pen[b] * 0.35f;
        }

        float[] _g; int[] _f; uint[] _s, _c; uint _stamp; FHeap _heap = new FHeap();
        // bản 48: tìm đường chia ra nhiều nhịp (mảng riêng, không đụng lần tìm đường thường). Dùng cho đường đi tuần rất xa trên map lớn:
        // trước đây một lần tìm như vậy duyệt tới 36 000 ô trong một nhịp (giật 30–50 ms); giờ mỗi nhịp tối đa vài nghìn ô.
        public class PathJob
        {
            internal float[] g; internal int[] f; internal uint[] s, c; internal uint st; internal readonly FHeap open = new FHeap();
            internal float gx, gy, gz, w; internal int needC; internal float needH;
            public int start = -1, goal = -1, it, maxIter; public Agent ag; public bool running; public List<int> result; public object owner;
        }
        public PathJob NewJob() => new PathJob { g = new float[N], f = new int[N], s = new uint[N], c = new uint[N] };
        public void StartJob(PathJob j, int s, int g, Agent ag, int maxIter, float w)
        {
            j.result = null; j.start = s; j.goal = g; j.it = 0; j.maxIter = maxIter; j.ag = ag; j.running = s >= 0 && g >= 0;
            if (!j.running) return;
            if (s == g) { j.result = new List<int> { g }; j.running = false; return; }
            j.st++; j.gx = X[g]; j.gy = Y[g]; j.gz = Z[g];
            float d0 = MathX.Hyp2(X[s] - j.gx, Z[s] - j.gz);
            if (d0 > 18) w = MathF.Max(w, d0 > 45 ? 1.9f : 1.5f);
            j.w = w; j.needC = ag.clear; j.needH = ag.head;
            j.open.Clear(); j.s[s] = j.st; j.g[s] = 0; j.f[s] = -1; j.open.Push(JobH(j, s), s);
        }
        float JobH(PathJob j, int k) { float dx = X[k] - j.gx, dz = Z[k] - j.gz, dy = Y[k] - j.gy; return (MathF.Sqrt(dx * dx + dz * dz) + MathF.Abs(dy) * 0.5f) * j.w; }
        // chạy tiếp tối đa budget ô; trả về true khi xong (j.result = đường đi, hoặc null nếu không tới được)
        public bool StepJob(PathJob j, int budget)
        {
            if (!j.running) return true;
            var open = j.open; uint st = j.st; int g = j.goal, n = 0; bool found = false;
            while (open.size > 0 && j.it < j.maxIter && n < budget)
            {
                int a = open.Pop();
                if (j.c[a] == st) continue;
                j.c[a] = st; j.it++; n++;
                if (a == g) { found = true; break; }
                var e = adj[a]; float ga = j.g[a];
                for (int q = 0; q < e.Length; q += 2)
                {
                    int b = e[q], t = e[q + 1];
                    if (j.c[b] == st || blocked[b] != 0 || HEAD[b] < j.needH || clear[b] < j.needC) continue;
                    if (!CanEdge(t, Y[b] - Y[a], j.ag)) continue;
                    float c = ga + EdgeCost(a, b, t);
                    if (j.s[b] != st || c < j.g[b]) { j.s[b] = st; j.g[b] = c; j.f[b] = a; open.Push(c + JobH(j, b), b); }
                }
            }
            if (!found && open.size > 0 && j.it < j.maxIter) return false; // còn việc: nhịp sau làm tiếp
            j.running = false;
            if (found) { var path = new List<int>(); for (int k = g; k >= 0; k = j.f[k]) path.Add(k); path.Reverse(); j.result = path; }
            return true;
        }
        // A*: đích xa thì tăng trọng số heuristic (gần tối ưu mà xét ít nút hơn)
        public List<int> FindPath(int s, int g, Agent ag, int maxIter = 24000, float w = 1)
        {
            lastIters = 0;
            if (s < 0 || g < 0) return null;
            if (s == g) return new List<int> { g };
            _g ??= new float[N]; _f ??= new int[N]; _s ??= new uint[N]; _c ??= new uint[N];
            uint st = ++_stamp;
            float gx = X[g], gy = Y[g], gz = Z[g];
            float d0 = MathX.Hyp2(X[s] - gx, Z[s] - gz);
            if (d0 > 18) w = MathF.Max(w, d0 > 45 ? 1.9f : 1.5f);
            int needC = ag.clear; float needH = ag.head;
            float hf(int k) { float dx = X[k] - gx, dz = Z[k] - gz, dy = Y[k] - gy; return (MathF.Sqrt(dx * dx + dz * dz) + MathF.Abs(dy) * 0.5f) * w; }
            var open = _heap; open.Clear();
            _s[s] = st; _g[s] = 0; _f[s] = -1; open.Push(hf(s), s);
            int it = 0;
            while (open.size > 0 && it < maxIter)
            {
                int a = open.Pop();
                if (_c[a] == st) continue;
                _c[a] = st; it++;
                if (a == g) break;
                var e = adj[a]; float ga = _g[a];
                for (int q = 0; q < e.Length; q += 2)
                {
                    int b = e[q], t = e[q + 1];
                    if (_c[b] == st || blocked[b] != 0 || HEAD[b] < needH || clear[b] < needC) continue;
                    if (!CanEdge(t, Y[b] - Y[a], ag)) continue;
                    float c = ga + EdgeCost(a, b, t);
                    if (_s[b] != st || c < _g[b]) { _s[b] = st; _g[b] = c; _f[b] = a; open.Push(c + hf(b), b); }
                }
            }
            lastIters = it;
            if (_c[g] != st) return null;
            var path = new List<int>(); for (int k = g; k >= 0; k = _f[k]) path.Add(k);
            path.Reverse();
            return path;
        }

        float[] _fd; int[] _ff; uint[] _fs, _fc; uint _fstamp; FHeap _fheap = new FHeap();
        // Dijkstra giới hạn. Kết quả dùng mảng chung, phải dùng ngay trước lần flood sau.
        // bản 48: cấp mảng tìm đường và chạy thử một lần lúc dựng ván (trước đây lần loang đầu tiên trong ván giật ~12 ms)
        public void Warm()
        {
            if (N <= 1) return;
            Flood(0, Agent.Monkey, 2, 20); FindPath(0, 1, Agent.Monkey, 20);
        }
        public FloodResult Flood(int s, Agent ag, float maxCost = 40, int maxNodes = 4000)
        {
            _fd ??= new float[N]; _ff ??= new int[N]; _fs ??= new uint[N]; _fc ??= new uint[N];
            uint st = ++_fstamp;
            var o = new FloodResult { d = _fd, f = _ff, st = st, seen = _fs };
            if (s < 0) return o;
            var open = _fheap; open.Clear();
            _fs[s] = st; _fd[s] = 0; _ff[s] = -1; open.Push(0, s);
            int needC = ag.clear; float needH = ag.head;
            while (open.size > 0 && o.list.Count < maxNodes)
            {
                int a = open.Pop();
                if (_fc[a] == st) continue;
                float da = _fd[a];
                if (da > maxCost) break;
                _fc[a] = st; o.list.Add(a);
                var e = adj[a];
                for (int q = 0; q < e.Length; q += 2)
                {
                    int b = e[q], t = e[q + 1];
                    if (_fc[b] == st || blocked[b] != 0 || HEAD[b] < needH || clear[b] < needC) continue;
                    if (!CanEdge(t, Y[b] - Y[a], ag)) continue;
                    float c = da + EdgeCost(a, b, t);
                    if (_fs[b] != st || c < _fd[b]) { _fs[b] = st; _fd[b] = c; _ff[b] = a; open.Push(c, b); }
                }
            }
            return o;
        }
        public static List<int> PathFrom(FloodResult fl, int g)
        {
            var p = new List<int>(); if (fl.seen[g] != fl.st) return p;
            for (int k = g; k >= 0; k = fl.f[k]) p.Add(k);
            p.Reverse(); return p;
        }

        // tập nút đến được (duyệt có hướng)
        public byte[] ReachSet(int s, Agent ag, byte[] outSet = null)
        {
            outSet ??= new byte[N]; Array.Clear(outSet, 0, outSet.Length);
            if (s < 0) return outSet;
            var q = new Stack<int>(); q.Push(s); outSet[s] = 1;
            while (q.Count > 0)
            {
                int a = q.Pop(); var e = adj[a];
                for (int k = 0; k < e.Length; k += 2)
                {
                    int b = e[k], t = e[k + 1];
                    if (outSet[b] != 0 || blocked[b] != 0 || HEAD[b] < ag.head || clear[b] < ag.clear) continue;
                    if (!CanEdge(t, Y[b] - Y[a], ag)) continue;
                    outSet[b] = 1; q.Push(b);
                }
            }
            return outSet;
        }
    }
}
