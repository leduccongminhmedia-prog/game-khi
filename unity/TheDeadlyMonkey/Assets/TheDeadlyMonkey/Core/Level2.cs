// Bản 26: map "Mê cung" ghép ngẫu nhiên mỗi ván từ các phòng kiểu Backrooms, và "Bản đồ tự làm" (người chơi xếp phòng rồi chia sẻ bằng mã).
// Lưới 7 x 5 ô, mỗi ô 14 x 14 m, trần 6,5 m. Mỗi ô là một loại phòng; giữa hai phòng là tường, cửa trống, cửa sập,
// tường mỏng (quái húc sập được) hoặc lỗ thông gió thấp 1,9 m (khỉ con chui lọt, quái thì không).
// Cùng mã (loại phòng + hạt giống) thì máy chủ và mọi máy người chơi dựng ra đúng một map, vì bộ số ngẫu nhiên ở đây tự viết, không phụ thuộc máy.
using System;
using System.Collections.Generic;
using System.Text;

namespace TDM.Core
{
    // bộ số ngẫu nhiên xorshift: cùng hạt giống thì cùng dãy số trên .NET của máy chủ lẫn Mono/IL2CPP của Unity
    public class Prng
    {
        uint s;
        public Prng(uint seed) { s = seed == 0 ? 0x9E3779B9u : seed; for (int i = 0; i < 4; i++) U(); }
        public uint U() { s ^= s << 13; s ^= s >> 17; s ^= s << 5; return s; }
        public float F() => (U() >> 8) * (1f / 16777216f);
        public float F(float a, float b) => a + F() * (b - a);
        public int I(int n) => n <= 0 ? 0 : (int)(U() % (uint)n);
        public bool P(float p) => F() < p;
    }

    public static class Level2
    {
        // bản 27: lưới 7 x 5 (map tự xếp, mã TDM1) hoặc 9 x 6 (Mê cung ngẫu nhiên rộng hơn, mã TDM2).
        // Cỡ lưới đang dùng giữ riêng cho từng luồng (máy chủ dựng map trước ở luồng nền), mặc định 7 x 5.
        [ThreadStatic] static int bigT;
        public const int CW0 = 7, CH0 = 5, CW1 = 9, CH1 = 6;
        public static int CW => bigT == 1 ? CW1 : CW0; public static int CH => bigT == 1 ? CH1 : CH0; public static int N => CW * CH;
        public const float S = 14, CEIL = 6.5f, T = 0.5f, O = 1, TRIM = 0.16f;
        static float HX => CW * S / 2; static float HZ => CH * S / 2;
        public static bool IsBig(int[] c) => c != null && c.Length == CW1 * CH1;
        // đặt cỡ lưới theo bảng phòng (35 ô hay 54 ô) trong lúc làm việc, xong trả lại cỡ cũ
        struct Dims : IDisposable { readonly int old; public Dims(bool big) { old = bigT; bigT = big ? 1 : 0; } public void Dispose() { bigT = old; } }
        public const int NONE = 0, OPEN = 1, PILLAR = 2, MAZE = 3, OFFICE = 4, STORE = 5, LEAK = 6, BARS = 7, PODS = 8, EXIT = 9, ELEV = 10, HATCH = 11, CUB = 12, MON = 13, POWER = 14, SMOKE = 15;
        public const string RandName = "Mê cung", CustomName = "Bản đồ tự làm";
        // tên các loại phòng (trình xếp bản đồ dùng)
        public static readonly string[] NAME_VI = { "Trống", "Phòng rộng", "Phòng cột", "Mê vách", "Văn phòng", "Kho thùng", "Phòng dột", "Phòng xà", "Bục cao", "Cửa ra", "Thang máy", "Nắp cống", "Khỉ xuất phát", "Quái xuất phát", "Cầu dao", "Phòng khói" };
        public static readonly string[] NAME_EN = { "Empty", "Open room", "Pillars", "Wall maze", "Office", "Crate store", "Leaky room", "Bar room", "Platforms", "Exit", "Elevator", "Sewer hatch", "Cub start", "Monster start", "Breaker", "Smoke room" };
        public static readonly string[] SHORT_VI = { "", "Rộng", "Cột", "Vách", "VP", "Kho", "Dột", "Xà", "Bục", "Ra", "Thang", "Cống", "Khỉ", "Quái", "Điện", "Khói" };
        public static readonly string[] SHORT_EN = { "", "Open", "Pill", "Maze", "Off", "Store", "Leak", "Bars", "Plat", "Exit", "Lift", "Hatch", "Cubs", "Mon", "Pow", "Smoke" };
        // cạnh giữa hai ô
        public const int E_WALL = 0, E_OPEN = 1, E_DOOR = 2, E_THIN = 3, E_VENT = 4;

        public static int Idx(int i, int j) => j * CW + i;
        public static bool Room(int[] c, int k) => k >= 0 && k < N && c[k] != NONE;
        public static bool Edge(int k) { int i = k % CW, j = k / CW; return i == 0 || j == 0 || i == CW - 1 || j == CH - 1; }

        // ---------------- mã chia sẻ: "TDM1" + base32 của [phiên bản, 3 byte hạt giống, 18 byte loại phòng (4 bit một ô), 1 byte kiểm tra]
        const string B32 = "0123456789ABCDEFGHJKMNPQRSTVWXYZ";
        public static string Encode(int[] cells, uint seed)
        {
            using var dm = new Dims(IsBig(cells));
            var b = new byte[1 + 3 + (N + 1) / 2 + 1];
            b[0] = (byte)(bigT == 1 ? 2 : 1); b[1] = (byte)(seed & 255); b[2] = (byte)((seed >> 8) & 255); b[3] = (byte)((seed >> 16) & 255);
            for (int k = 0; k < N; k++) { int v = Math.Max(0, Math.Min(15, cells[k])); b[4 + k / 2] |= (byte)(k % 2 == 0 ? v : v << 4); }
            byte x = 0x5A; for (int i = 0; i < b.Length - 1; i++) x = (byte)((x * 31 + b[i]) & 255); b[b.Length - 1] = x;
            var sb = new StringBuilder(bigT == 1 ? "TDM2" : "TDM1"); int acc = 0, bits = 0;
            foreach (var v in b) { acc = (acc << 8) | v; bits += 8; while (bits >= 5) { bits -= 5; sb.Append(B32[(acc >> bits) & 31]); } }
            if (bits > 0) sb.Append(B32[(acc << (5 - bits)) & 31]);
            var o = new StringBuilder();
            for (int i = 0; i < sb.Length; i++) { if (i > 0 && i % 4 == 0) o.Append('-'); o.Append(sb[i]); }
            return o.ToString();
        }
        public static bool Decode(string code, out int[] cells, out uint seed)
        {
            cells = null; seed = 0; if (string.IsNullOrEmpty(code) || code.Length > 80) return false;
            var s = new StringBuilder();
            foreach (char ch in code.ToUpperInvariant()) { char c = ch == 'O' ? '0' : ch == 'I' || ch == 'L' ? '1' : ch; if (char.IsLetterOrDigit(c)) s.Append(c); }
            var str = s.ToString(); if (!str.StartsWith("TDM1") && !str.StartsWith("TDM2")) return false; bool big = str[3] == '2'; str = str.Substring(4);
            using var dm = new Dims(big);
            var bytes = new List<byte>(); int acc = 0, bits = 0;
            foreach (char c in str) { int v = B32.IndexOf(c); if (v < 0) return false; acc = (acc << 5) | v; bits += 5; if (bits >= 8) { bits -= 8; bytes.Add((byte)((acc >> bits) & 255)); } }
            int need = 1 + 3 + (N + 1) / 2 + 1; if (bytes.Count < need || bytes[0] != (big ? 2 : 1)) return false;
            byte x = 0x5A; for (int i = 0; i < need - 1; i++) x = (byte)((x * 31 + bytes[i]) & 255); if (x != bytes[need - 1]) return false;
            seed = (uint)(bytes[1] | bytes[2] << 8 | bytes[3] << 16);
            cells = new int[N]; for (int k = 0; k < N; k++) { int v = bytes[4 + k / 2]; cells[k] = k % 2 == 0 ? v & 15 : v >> 4; }
            return true;
        }

        // ---------------- xếp ngẫu nhiên (mỗi ván một kiểu)
        public static int[] RandomLayout(uint seed, bool big = false)
        {
            using var dm = new Dims(big);
            var r = new Prng(seed ^ 0x51ED270Bu); var c = new int[N];
            int[] pool = { OPEN, OPEN, PILLAR, PILLAR, MAZE, MAZE, OFFICE, OFFICE, STORE, STORE, LEAK, BARS, PODS, PODS, SMOKE };
            for (int k = 0; k < N; k++) c[k] = pool[r.I(pool.Length)];
            // 0-2 ô trống ở giữa cạnh để mặt bằng không vuông vức
            int voids = r.I(3);
            for (int v = 0; v < voids; v++) { int k = r.I(N); if (!Edge(k) || (k % CW != 0 && k % CW != CW - 1)) continue; c[k] = NONE; }
            int corner = r.I(4); int ci = corner % 2 == 0 ? 0 : CW - 1, cj = corner < 2 ? 0 : CH - 1;
            c[Idx(ci, cj)] = CUB; c[Idx(CW / 2, CH / 2)] = MON;
            // cửa ra ở cạnh xa phía bên kia, thang máy ở một cạnh khác, nắp cống trong lòng map
            c[Idx(CW - 1 - ci, Math.Clamp(CH - 1 - cj + (r.P(0.5f) ? 0 : (cj == 0 ? -1 : 1)), 0, CH - 1))] = EXIT;
            c[Idx(Math.Clamp(CW / 2 + (r.P(0.5f) ? 1 : -1), 0, CW - 1), CH - 1 - cj)] = ELEV;
            c[Idx(r.P(0.5f) ? 1 : CW - 2, Math.Clamp(cj == 0 ? CH - 2 : 1, 0, CH - 1))] = HATCH;
            // 3 cầu dao rải đều (map rộng thêm 1 cái ở giữa cạnh kia)
            int[][] pw = big ? new[] { new[] { CW - 1 - ci, cj }, new[] { ci, CH - 1 - cj }, new[] { CW / 2, cj }, new[] { CW / 2 - 2, CH - 1 - cj } } : new[] { new[] { CW - 1 - ci, cj }, new[] { ci, CH - 1 - cj }, new[] { CW / 2, cj } };
            foreach (var p in pw) { int k = Idx(p[0], p[1]); if (c[k] != CUB && c[k] != EXIT && c[k] != ELEV && c[k] != MON) c[k] = POWER; }
            return c;
        }
        public static uint NewSeed() => (uint)(Rng.I(1 << 23) + 1);

        // ---------------- kiểm tra map tự làm (trình xếp bản đồ hiện lỗi này)
        public static string Problem(int[] c, bool en)
        {
            using var dm = new Dims(IsBig(c));
            int rooms = 0; foreach (var v in c) if (v != NONE) rooms++;
            if (rooms < 6) return en ? "Place at least 6 rooms." : "Cần ít nhất 6 phòng.";
            var comp = Biggest(c); int nc = 0; foreach (var b in comp) if (b) nc++;
            if (nc < rooms) return en ? "Some rooms are cut off. Every room must touch another room." : "Có phòng bị tách rời. Phòng nào cũng phải sát một phòng khác.";
            bool exit = false; for (int k = 0; k < N; k++) if (c[k] == EXIT && Edge(k)) exit = true;
            if (!exit) return en ? "Put an Exit on the outer edge." : "Cần một Cửa ra nằm ở mép ngoài.";
            int cub = 0, mon = 0; foreach (var v in c) { if (v == CUB) cub++; if (v == MON) mon++; }
            if (cub != 1) return en ? "Place exactly one Cub start." : "Cần đúng một ô Khỉ xuất phát.";
            if (mon != 1) return en ? "Place exactly one Monster start." : "Cần đúng một ô Quái xuất phát.";
            return null;
        }
        static bool[] Biggest(int[] c)
        {
            var best = new bool[N]; int bestN = 0; var seen = new bool[N];
            for (int s = 0; s < N; s++)
            {
                if (seen[s] || c[s] == NONE) continue;
                var cur = new bool[N]; int n = 0; var q = new Queue<int>(); q.Enqueue(s); seen[s] = true;
                while (q.Count > 0) { int k = q.Dequeue(); cur[k] = true; n++; foreach (int m in Nb(k)) if (!seen[m] && c[m] != NONE) { seen[m] = true; q.Enqueue(m); } }
                if (n > bestN) { bestN = n; best = cur; }
            }
            return best;
        }
        static IEnumerable<int> Nb(int k)
        {
            int i = k % CW, j = k / CW;
            if (i > 0) yield return k - 1; if (i < CW - 1) yield return k + 1; if (j > 0) yield return k - CW; if (j < CH - 1) yield return k + CW;
        }
        static int[] Bfs(int[] c, int s)
        {
            var d = new int[N]; for (int k = 0; k < N; k++) d[k] = -1; if (s < 0) return d;
            var q = new Queue<int>(); q.Enqueue(s); d[s] = 0;
            while (q.Count > 0) { int k = q.Dequeue(); foreach (int m in Nb(k)) if (d[m] < 0 && c[m] != NONE) { d[m] = d[k] + 1; q.Enqueue(m); } }
            return d;
        }

        // ---------------- dựng map từ bảng loại phòng
        public static MapSource BuildRandom(uint seed) { var S0 = Build(RandomLayout(seed, true), seed, false); return S0; }
        public static MapSource Build(int[] cells0, uint seed, bool custom)
        {
            using var dm = new Dims(IsBig(cells0));
            var c = (int[])cells0.Clone();
            // chỉ giữ cụm phòng lớn nhất; quá ít phòng thì dùng map ngẫu nhiên
            var keep = Biggest(c); int rooms = 0;
            for (int k = 0; k < N; k++) { if (!keep[k]) c[k] = NONE; if (c[k] != NONE) rooms++; }
            if (rooms < 4) { c = RandomLayout(seed, bigT == 1); custom = false; }
            var r = new Prng(seed * 2654435761u ^ 0xA5A5u);
            int cub = Array.IndexOf(c, CUB);
            if (cub < 0) { int best = int.MaxValue; for (int k = 0; k < N; k++) if (c[k] != NONE && (k % CW) + (k / CW) < best) { best = (k % CW) + (k / CW); cub = k; } c[cub] = CUB; }
            for (int k = 0; k < N; k++) if (c[k] == CUB && k != cub) c[k] = OPEN;
            var dist = Bfs(c, cub); int maxD = 0; foreach (var d in dist) maxD = Math.Max(maxD, d);
            int mon = Array.IndexOf(c, MON);
            if (mon < 0) { float bd = 1e9f; for (int k = 0; k < N; k++) if (c[k] != NONE && k != cub && MathF.Abs(dist[k] - maxD * 0.6f) < bd && c[k] != EXIT) { bd = MathF.Abs(dist[k] - maxD * 0.6f); mon = k; } if (mon >= 0) c[mon] = MON; }
            for (int k = 0; k < N; k++) if (c[k] == MON && k != mon) c[k] = OPEN;
            int exits = 0; for (int k = 0; k < N; k++) if (c[k] == EXIT) { if (!Edge(k) || exits >= 2) c[k] = OPEN; else exits++; }
            if (exits == 0) { int ex = -1, bd = -1; for (int k = 0; k < N; k++) if (c[k] != NONE && Edge(k) && k != cub && k != mon && dist[k] > bd) { bd = dist[k]; ex = k; } if (ex >= 0) c[ex] = EXIT; }
            int elevs = 0; for (int k = 0; k < N; k++) if (c[k] == ELEV && ++elevs > 1) c[k] = OPEN;
            int hatches = 0; for (int k = 0; k < N; k++) if (c[k] == HATCH && ++hatches > 2) c[k] = OPEN;

            var S0 = new MapSource { name = custom ? CustomName : RandName, ceil = CEIL, climbMax = CEIL - 0.6f, wallH = CEIL, id = custom ? "ma" : "ngau", code = Encode(cells0, seed), bake = true };
            void box(float x, float y, float z, float w, float h, float d, string mat, bool collide = true, bool visual = true, bool noTop = false, string top = null)
            {
                if (w <= 0.01f || d <= 0.01f || h <= 0.01f) return;
                if (collide) S0.coll.Add(Box.FromCenter(x, y, z, w, h, d));
                if (visual) S0.vis.Add(new VisBox { x = x, y = y, z = z, w = w, h = h, d = d, mat = mat, noTop = noTop, top = top });
            }
            float CX(int k) => -HX + S * (k % CW + 0.5f); float CZ(int k) => -HZ + S * (k / CW + 0.5f);
            // ---- cạnh giữa các phòng: cây khung nối mọi phòng (cửa trống / cửa sập), rồi thêm lối vòng (tường mỏng, lỗ thông gió, cửa trống)
            var eType = new Dictionary<long, int>();
            long Key(int a, int b) => a < b ? (long)a * 1000 + b : (long)b * 1000 + a;
            {
                var seen = new bool[N]; var st = new Stack<int>(); st.Push(cub); seen[cub] = true;
                while (st.Count > 0)
                {
                    int k = st.Peek(); var opts = new List<int>(); foreach (int m in Nb(k)) if (!seen[m] && c[m] != NONE) opts.Add(m);
                    if (opts.Count == 0) { st.Pop(); continue; }
                    int nx = opts[r.I(opts.Count)]; seen[nx] = true; st.Push(nx);
                    eType[Key(k, nx)] = r.P(0.28f) ? E_DOOR : E_OPEN;
                }
                for (int k = 0; k < N; k++) foreach (int m in Nb(k))
                    {
                        if (m < k || c[k] == NONE || c[m] == NONE || eType.ContainsKey(Key(k, m))) continue;
                        if (!r.P(0.45f)) continue;
                        float p = r.F(); eType[Key(k, m)] = p < 0.36f ? E_THIN : p < 0.72f ? E_VENT : E_OPEN;
                    }
            }
            const float DW = 3.2f, DH = 3.6f, FW = 3.6f, FH = 4.0f, VW = 1.4f, VH = 1.9f;
            // một bức tường giữa hai ô, có thể có một lỗ (w, h) ở vị trí off dọc tường
            void Wall(bool alongX, float line, float c0, float len, float off, float w, float h)
            {
                float a = c0 - len / 2, b = c0 + len / 2;
                void seg(float s0, float s1, float y, float hh)
                {
                    if (s1 - s0 < 0.02f) return; float m = (s0 + s1) / 2, l = s1 - s0;
                    if (alongX) box(m, y, line, l, hh, T, "l0paper", noTop: y + hh >= CEIL - 0.01f); else box(line, y, m, T, hh, l, "l0paper", noTop: y + hh >= CEIL - 0.01f);
                    // bản 27: nẹp chân tường gỗ sẫm (chỉ là hình, không va chạm)
                    if (y < 0.01f) { if (alongX) box(m, 0, line, l, TRIM, T + 0.05f, "trim", collide: false); else box(line, 0, m, T + 0.05f, TRIM, l, "trim", collide: false); }
                }
                if (w <= 0) { seg(a, b, 0, CEIL); return; }
                seg(a, off - w / 2, 0, CEIL); seg(off + w / 2, b, 0, CEIL); seg(off - w / 2, off + w / 2, h, CEIL - h);
            }
            for (int k = 0; k < N; k++) foreach (int m in Nb(k))
                {
                    if (m < k) continue;
                    bool rk = c[k] != NONE, rm = c[m] != NONE; if (!rk || !rm) continue; // giáp ô trống: mặt khối trống làm tường
                    bool alongX = m == k + CW; // hai ô trên dưới: tường nằm dọc trục x
                    float line = alongX ? -HZ + S * (k / CW + 1) : -HX + S * (k % CW + 1), c0 = alongX ? CX(k) : CZ(k), len = S + T;
                    int et = eType.TryGetValue(Key(k, m), out var e) ? e : E_WALL;
                    float off = c0 + (et == E_WALL ? 0 : r.F(-3f, 3f));
                    var tan = alongX ? new V3(1, 0, 0) : new V3(0, 0, 1);
                    V3 P(float o) => alongX ? new V3(o, 0, line) : new V3(line, 0, o);
                    switch (et)
                    {
                        case E_WALL: Wall(alongX, line, c0, len, 0, 0, 0); break;
                        case E_OPEN: Wall(alongX, line, c0, len, off, DW, DH); break;
                        case E_DOOR: Wall(alongX, line, c0, len, off, FW, FH); S0.markers.doors.Add(new DoorMarker { p = P(off), tan = tan, w = FW, h = FH }); break;
                        case E_THIN: Wall(alongX, line, c0, len, off, DW, DH); S0.markers.thin.Add(new ThinMarker { p = P(off), tan = tan, w = DW, h = DH }); break;
                        case E_VENT: Wall(alongX, line, c0, len, off, VW, VH); S0.deco.Add(new Deco { type = "vent", p = P(off), q = tan }); break;
                    }
                }
            // ---- ô trống: khối đặc cao tới trần
            for (int k = 0; k < N; k++) if (c[k] == NONE) { box(CX(k), 0, CZ(k), S, CEIL, S, "l0paper", noTop: true); box(CX(k), 0, CZ(k), S + 0.05f, TRIM, S + 0.05f, "trim", collide: false); }
            // ---- tường bao và cửa ra (phòng chờ 6 m bên ngoài như Tầng 0)
            float EW = 4f, EH = 4.2f;
            var holes = new List<(int side, float c)>();
            for (int k = 0; k < N; k++)
            {
                if (c[k] != EXIT) continue; int i = k % CW, j = k / CW;
                int side = j == 0 ? 0 : j == CH - 1 ? 1 : i == 0 ? 2 : 3;
                holes.Add((side, side < 2 ? CX(k) : CZ(k)));
            }
            for (int side = 0; side < 4; side++)
            {
                bool zs = side < 2; float sg = side % 2 == 0 ? -1 : 1, half = zs ? HX : HZ, line = sg * ((zs ? HZ : HX) + O / 2);
                var hs = new List<float>(); foreach (var h in holes) if (h.side == side) hs.Add(h.c); hs.Sort();
                float s0 = -half - O;
                void seg(float a, float b, float y, float hh)
                {
                    if (b - a < 0.02f) return;
                    if (zs) box((a + b) / 2, y, line, b - a, hh, O, "l0paper", noTop: true); else box(line, y, (a + b) / 2, O, hh, b - a, "l0paper", noTop: true);
                    if (y < 0.01f) { if (zs) box((a + b) / 2, 0, line, b - a, TRIM, O + 0.05f, "trim", collide: false); else box(line, 0, (a + b) / 2, O + 0.05f, TRIM, b - a, "trim", collide: false); }
                }
                foreach (float hc in hs)
                {
                    seg(s0, hc - EW / 2, 0, CEIL); seg(hc - EW / 2, hc + EW / 2, EH, CEIL - EH); s0 = hc + EW / 2;
                    var outDir = zs ? new V3(0, 0, sg) : new V3(sg, 0, 0);
                    var p = zs ? new V3(hc, 0, line) : new V3(line, 0, hc);
                    S0.markers.exit.Add(new ExitMarker { p = p, outDir = outDir, w = EW });
                    float far = (zs ? HZ : HX) + O / 2 + 3, ff = (zs ? HZ : HX) + O / 2 + 6.5f;
                    if (zs)
                    {
                        float zz = sg * far;
                        box(hc - EW / 2 - 0.5f, 0, zz, 1, CEIL, 6, "exitWall", noTop: true); box(hc + EW / 2 + 0.5f, 0, zz, 1, CEIL, 6, "exitWall", noTop: true);
                        box(hc, 0, sg * ff, EW + 2, CEIL, 1, "exitWall", noTop: true);
                        box(hc, -1, zz, EW + 2, 1, 7, "carpet", collide: false);
                        S0.deco.Add(new Deco { type = "exitLight", p = new V3(hc, CEIL - 0.05f, zz) });
                        S0.ceilRects.Add(new[] { hc - EW / 2 - 1, zz - 3.5f, hc + EW / 2 + 1, zz + 3.5f, CEIL });
                    }
                    else
                    {
                        float xx = sg * far;
                        box(xx, 0, hc - EW / 2 - 0.5f, 6, CEIL, 1, "exitWall", noTop: true); box(xx, 0, hc + EW / 2 + 0.5f, 6, CEIL, 1, "exitWall", noTop: true);
                        box(sg * ff, 0, hc, 1, CEIL, EW + 2, "exitWall", noTop: true);
                        box(xx, -1, hc, 7, 1, EW + 2, "carpet", collide: false);
                        S0.deco.Add(new Deco { type = "exitLight", p = new V3(xx, CEIL - 0.05f, hc), q = new V3(0, 0, 1) });
                        S0.ceilRects.Add(new[] { xx - 3.5f, hc - EW / 2 - 1, xx + 3.5f, hc + EW / 2 + 1, CEIL });
                    }
                }
                seg(s0, half + O, 0, CEIL);
            }
            // sàn, trần (va chạm) và thảm từng ô 2 x 2 m (chia nhỏ để đổ bóng sẵn theo đèn trần)
            box(0, CEIL, 0, 2 * HX + 2 * O + 16, 0.5f, 2 * HZ + 2 * O + 16, "carpet", visual: false);
            box(0, -1, 0, 2 * HX + 2 * O + 16, 1, 2 * HZ + 2 * O + 16, "carpet", visual: false);
            for (int k = 0; k < N; k++)
            {
                if (c[k] == NONE) continue;
                for (int a = 0; a < 7; a++) for (int b = 0; b < 7; b++) box(CX(k) - S / 2 + 1 + a * 2, -1, CZ(k) - S / 2 + 1 + b * 2, 2, 1, 2, "rcarpet", collide: false);
            }
            // ---- đồ trong phòng (trong vùng 9 x 9 m giữa ô, chừa lối ở các cạnh)
            var solids = new List<float[]>();
            void put(float x, float y, float z, float w, float h, float d, string mat, string top = null) { box(x, y, z, w, h, d, mat, top: top); if (y < 0.1f) solids.Add(new[] { x - w / 2, z - d / 2, x + w / 2, z + d / 2 }); }
            bool free(float x, float z, float rad)
            {
                foreach (var q in solids) if (x + rad > q[0] && x - rad < q[2] && z + rad > q[1] && z - rad < q[3]) return false;
                return true;
            }
            V3 spot(int k, float rad, float lim = 4f)
            {
                for (int t = 0; t < 24; t++) { float x = CX(k) + r.F(-lim, lim), z = CZ(k) + r.F(-lim, lim); if (free(x, z, rad)) return new V3(x, 0, z); }
                return new V3(CX(k), 0, CZ(k));
            }
            void crate(int k, float pr = 0.55f) { if (!r.P(pr)) return; var p = spot(k, 1.2f); S0.markers.crates.Add(p); solids.Add(new[] { p.x - 0.7f, p.z - 0.7f, p.x + 0.7f, p.z + 0.7f }); }
            void stack(float x, float z) { put(x, 0, z, 1.4f, 1.1f, 1.4f, "cardboard"); box(x + 0.06f, 1.1f, z - 0.05f, 1.1f, 0.9f, 1.1f, "cardboard"); }
            void bar(float x, float z, bool alongX)
            {
                float len = 7f, BY = 3.4f; var dir = alongX ? new V3(1, 0, 0) : new V3(0, 0, 1);
                var a = new V3(x, BY, z) - dir * (len / 2); var b = new V3(x, BY, z) + dir * (len / 2);
                put(a.x, 0, a.z, 0.3f, BY + 0.2f, 0.3f, "partition"); put(b.x, 0, b.z, 0.3f, BY + 0.2f, 0.3f, "partition");
                S0.markers.bars.Add(new Bar { a = a, b = b }); S0.deco.Add(new Deco { type = "bar", p = a, q = b });
            }
            int guns = 0;
            for (int k = 0; k < N; k++)
            {
                if (c[k] == NONE) continue;
                float x = CX(k), z = CZ(k); bool flip = r.P(0.5f);
                switch (c[k])
                {
                    case OPEN: if (r.P(0.6f)) stack(x + r.F(-3, 3), z + r.F(-3, 3)); crate(k); break;
                    case PILLAR: foreach (var (px, pz) in new[] { (-3.5f, -3.5f), (3.5f, -3.5f), (-3.5f, 3.5f), (3.5f, 3.5f) }) put(x + px, 0, z + pz, 1.2f, CEIL, 1.2f, "l0paper"); crate(k); break;
                    case MAZE:
                        // hai vách ngăn chữ L cao 3 m: trèo lên được, đứng trên đỉnh vẫn còn khoảng trống tới trần
                        if (flip) { put(x - 1.5f, 0, z + 1.5f, 6, 3, 0.3f, "partition"); put(x + 1.5f, 0, z - 1.0f, 0.3f, 3, 5, "partition"); }
                        else { put(x + 1.5f, 0, z - 1.5f, 6, 3, 0.3f, "partition"); put(x - 1.5f, 0, z + 1.0f, 0.3f, 3, 5, "partition"); }
                        crate(k); break;
                    case OFFICE:
                        for (int a = -1; a <= 1; a += 2) for (int b = -1; b <= 1; b += 2) { put(x + a * 2.6f, 0, z + b * 2.4f, 1.8f, 0.85f, 0.9f, "partition"); put(x + a * 2.6f, 0, z + b * 2.4f + b * 0.75f, 2.2f, 1.7f, 0.3f, "partition"); }
                        crate(k); break;
                    case STORE:
                        put(x - 2.5f, 0, z, 1.0f, 2.6f, 6, "shelf", "shelfTop"); put(x + 2.5f, 0, z, 1.0f, 2.6f, 6, "shelf", "shelfTop");
                        stack(x, z + 3.6f); crate(k, 1); crate(k, 1); crate(k, 0.5f); break;
                    case LEAK:
                        for (int p = 0, n = 2 + r.I(2); p < n; p++) { var q = spot(k, 1.0f, 3.5f); S0.markers.puddles.Add(new[] { q.x, q.z, r.F(1.3f, 2.1f) }); }
                        crate(k); break;
                    case BARS: bar(x, z + (flip ? 2 : -2), true); put(x + (flip ? -3 : 3), 0, z - (flip ? 2.5f : -2.5f), 2.4f, 2.4f, 2.4f, "partition"); stack(x + (flip ? -4.4f : 4.4f), z - (flip ? 2.5f : -2.5f)); break;
                    case PODS:
                        put(x - 2.6f, 0, z - 2.2f, 2.6f, 2.8f, 2.6f, "partition"); put(x - 2.6f + 1.95f, 0, z - 2.2f, 1.3f, 1.3f, 1.3f, "cardboard");
                        put(x + 2.8f, 0, z + 2.4f, 2.6f, 2.4f, 2.6f, "partition"); crate(k); break;
                    case SMOKE:
                        put(x - 3.5f, 0, z - 3.5f, 1.2f, CEIL, 1.2f, "l0paper"); put(x + 3.5f, 0, z + 3.5f, 1.2f, CEIL, 1.2f, "l0paper");
                        S0.markers.haze.Add(new V3(x, 0, z)); S0.deco.Add(new Deco { type = "hazeVent", p = new V3(x, 0, z) }); break;
                    case HATCH: S0.markers.hatch.Add(new V3(x + r.F(-1.5f, 1.5f), 0, z + r.F(-1.5f, 1.5f))); solids.Add(new[] { x - 2.4f, z - 2.4f, x + 2.4f, z + 2.4f }); crate(k); break;
                    case POWER: { var q = new V3(x + (flip ? 2.5f : -2.5f), 0, z + 2.5f); S0.markers.task.Add(q); solids.Add(new[] { q.x - 2f, q.z - 2f, q.x + 2f, q.z + 2f }); crate(k); break; }
                    case CUB: for (int i2 = 0; i2 < 10; i2++) { float a = i2 / 10f * MathX.TAU; S0.markers.monkey.Add(new V3(x + MathF.Cos(a) * 2.4f, 0.1f, z + MathF.Sin(a) * 2.4f)); } solids.Add(new[] { x - 3.2f, z - 3.2f, x + 3.2f, z + 3.2f }); crate(k); break;
                    case MON: S0.markers.monster.Add(new V3(x, 0.1f, z)); solids.Add(new[] { x - 2.5f, z - 2.5f, x + 2.5f, z + 2.5f }); break;
                    case EXIT: crate(k); break;
                    case ELEV:
                        {
                            // buồng thang máy dựa vào bức tường kín (ưu tiên tường bao ngoài), cửa quay vào phòng
                            int i = k % CW, j = k / CW; float yaw = 0; V3 p = new V3(x, 0, z);
                            var sides = new List<(int nk, float yw, V3 pp)> { (j == 0 ? -1 : k - CW, 0, new V3(x, 0, z - S / 2 + 2.0f)), (j == CH - 1 ? -1 : k + CW, MathF.PI, new V3(x, 0, z + S / 2 - 2.0f)), (i == 0 ? -1 : k - 1, MathF.PI / 2, new V3(x - S / 2 + 2.0f, 0, z)), (i == CW - 1 ? -1 : k + 1, -MathF.PI / 2, new V3(x + S / 2 - 2.0f, 0, z)) };
                            bool ok = false;
                            foreach (var sd in sides) if (sd.nk < 0 || c[sd.nk] == NONE || !eType.ContainsKey(Key(k, sd.nk))) { yaw = sd.yw; p = sd.pp; ok = true; if (sd.nk < 0) break; }
                            if (!ok) { yaw = 0; p = new V3(x, 0, z); }
                            S0.markers.elev.Add(new ElevMarker { p = p, yaw = yaw }); solids.Add(new[] { p.x - 3f, p.z - 3f, p.x + 3f, p.z + 3f });
                            break;
                        }
                }
                if (c[k] != MON && c[k] != CUB && guns < 6 && r.P(0.3f)) { S0.markers.gun.Add(spot(k, 0.8f)); guns++; }
                // đèn trần: hai tấm đèn mỗi phòng
                S0.deco.Add(new Deco { type = "panel", p = new V3(x - 3.2f, CEIL - 0.02f, z), q = new V3(r.P(0.12f) ? 1 : 0, 0, 0) });
                S0.deco.Add(new Deco { type = "panel", p = new V3(x + 3.2f, CEIL - 0.02f, z), q = new V3(0, 0, 0) });
            }
            float ext = HZ + O + 8, exX = HX + O + 8;
            S0.play = new Box(new V3(-exX, -1, -ext), new V3(exX, CEIL + 1, ext));
            S0.bounds = new Box(new V3(-exX, -1, -ext), new V3(exX, CEIL + 0.5f, ext));
            return S0;
        }
    }
}
