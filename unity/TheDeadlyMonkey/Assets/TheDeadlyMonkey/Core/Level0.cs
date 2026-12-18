// Map "Tầng 0": dựng từ mô hình Backrooms Level 0 của bạn (phòng 96 x 72 m, giãn ngang x1.3 = 125 x 94 m), ghép hai bản quay lưng vào nhau.
// Bản A giữ nguyên dời về phía bắc, bản B quay 180 độ dời về phía nam, nối bằng vách giữa có 4 cửa rộng 7 m.
// Va chạm là các hộp theo khung bao của từng vách; phần nhìn của phòng lấy từ level0.glb (máy người chơi).
using System;
using System.Collections.Generic;

namespace TDM.Core
{
    public static class Level0
    {
        public const float W = 96, D = 72, H = 11.6f, OFF = 37, T = 1, WALL = 5.5f, CEIL = 14.5f;
        // giãn ngang cả map (va chạm lẫn mô hình) cho rộng, thoáng hơn; chiều cao giữ nguyên
        public const float K = 1.3f;
        public static readonly float[][] WALLS = {
            new float[]{-48, 19.8f, -35, 21}, new float[]{-24, 18.5f, -22.8f, 36}, new float[]{-12, 22.8f, -1, 24}, new float[]{-4, 13.5f, -1.3f, 22.8f}, new float[]{10, 21, 11.3f, 36},
            new float[]{24, 22.75f, 36, 24}, new float[]{34.75f, 13.5f, 36, 22.75f}, new float[]{-36, 7.7f, -22, 9}, new float[]{-36, -7.5f, -34.65f, 7.7f}, new float[]{-23, 0.3f, -22, 7.7f},
            new float[]{-11, 0.9f, -7.4f, 4.5f}, new float[]{6, -0.3f, 9.6f, 3.3f}, new float[]{19.5f, -1.5f, 22.5f, 12}, new float[]{22.5f, -1.5f, 35.5f, 1.5f}, new float[]{-48, -19.4f, -33, -18},
            new float[]{-22.5f, -14.25f, -19.75f, -11.5f}, new float[]{-21.1f, -25, -19.75f, -14.25f}, new float[]{-9.5f, -13.5f, 6, -11.5f}, new float[]{-9.5f, -24, -7.5f, -13.5f},
            new float[]{15.75f, -24, 18.75f, -11.5f}, new float[]{18.75f, -13, 24, -11.5f}, new float[]{35.25f, -14.25f, 48, -13}, new float[]{35.25f, -26, 36.5f, -14.25f},
            new float[]{-35.5f, -36, -34, -29.5f}, new float[]{2, -36, 3.25f, -25},
        };
        public struct Copy { public float x, z, rot; public Copy(float x, float z, float rot) { this.x = x; this.z = z; this.rot = rot; } }
        public static readonly Copy[] COPIES = { new Copy(0, -OFF * K, 0), new Copy(0, OFF * K, MathF.PI) };
        static (float, float) ToWorld(Copy cp, float x, float z) { x *= K; z *= K; return cp.rot != 0 ? (cp.x - x, cp.z - z) : (cp.x + x, cp.z + z); }

        // đồ thêm (toạ độ bản gốc, đặt ở cả hai bản): pod bục cao có bậc thùng, loft gác 5 m, tower tháp 5 m, stack chồng thùng
        static readonly (string type, float x, float z, float h)[] PROPS = {
            ("pod", -27, -5, 2.8f), ("stack", 14, -6, 0), ("pod", -8, 30, 3.0f), ("stack", 3, 31, 0), ("loft", 22, 30, 0),
            ("stack", -42, -27, 0), ("pod", -28, -28, 2.7f), ("stack", 9, -30, 0), ("pod", 42, 5, 3.1f), ("loft", 27, -20, 0),
            ("stack", -30, 14, 0), ("stack", -42, 8, 0), ("tower", -14, -30, 0), ("stack", 42, 30, 0), ("pod", -42, -6, 2.9f),
        };
        static readonly float[] SPAWN = { -0.7f, 2.2f };
        // bản 14: chỗ thử dựng giàn xà (toạ độ bản gốc, true = xà nằm dọc trục x)
        static readonly (float x, float z, bool alongX)[] BARS = {
            (-30, -14, true), (28, 8, false), (-16, 8, true), (8, -20, true), (-40, 2, false), (40, -4, false), (0, 32, true), (-30, 30, true), (30, -28, true), (14, 6, false), (-2, -30, false), (16, 30, false),
        };
        static readonly float[][] TASKS = { new float[] { -44, 30 }, new float[] { 44, -32 } };
        // bản 12: map nhỏ cho 3–5 người = chỉ một bản phòng (125 x 94 m), 4 trạm điện ở 4 góc, quái xuất phát ở góc xa
        static readonly float[][] TASKS_SMALL = { new float[] { -44, 30 }, new float[] { 44, -32 }, new float[] { 44, 32 }, new float[] { -44, -32 } };
        static readonly float[] MON_SMALL = { 28, -31 };
        public static readonly Copy[] COPY_SMALL = { new Copy(0, 0, 0) };
        public const string SmallName = "Tầng 0 nhỏ";
        static readonly float[][] GUNS = { new float[] { -30, -32 }, new float[] { 31, 5 }, new float[] { -16, 12 }, new float[] { 14, 16 }, new float[] { 40, -20 } };

        public static MapSource Build(bool small = false)
        {
            var COPIES = small ? COPY_SMALL : Level0.COPIES;
            float HX = W / 2 * K, HZ = small ? D / 2 * K : OFF * K * 2, WH = WALL, MW = 2 * K;
            var S = new MapSource { name = small ? SmallName : "Tầng 0", ceil = CEIL, climbMax = 8, wallH = WH, copyK = K };
            foreach (var cp in COPIES) S.copies.Add((cp.x, cp.z, cp.rot));
            void box(float x, float y, float z, float w, float h, float d, string mat = "l0paper", bool collide = true, bool visual = true, bool noTop = false, string top = null, bool fallback = false)
            {
                if (w <= 0.01f || d <= 0.01f || h <= 0.01f) return;
                if (collide) S.coll.Add(Box.FromCenter(x, y, z, w, h, d));
                if (!visual) return;
                S.vis.Add(new VisBox { x = x, y = y, z = z, w = w, h = h, d = d, mat = mat, noTop = noTop, top = top, fallback = fallback });
            }
            void wall(float x, float z, float w, float d, float y = 0, float h = CEIL)
            {
                box(x, y, z, w, h, d, "l0paper", noTop: true);
                if (y < 0.01f) box(x, 0, z, w + 0.06f, 0.16f, d + 0.06f, "l0base", collide: false, noTop: true);
            }
            // vách trong của mô hình
            var solids = new List<float[]>();
            foreach (var cp in COPIES) foreach (var wv in WALLS)
                {
                    var (ax, az) = ToWorld(cp, wv[0], wv[1]); var (bx, bz) = ToWorld(cp, wv[2], wv[3]);
                    float mx = MathF.Min(ax, bx), Mx = MathF.Max(ax, bx), mz = MathF.Min(az, bz), Mz = MathF.Max(az, bz);
                    box((mx + Mx) / 2, 0, (mz + Mz) / 2, Mx - mx, WH, Mz - mz, "l0paper", noTop: true, fallback: true);
                    box((mx + Mx) / 2, WH - 0.12f, (mz + Mz) / 2, Mx - mx + 0.1f, 0.12f, Mz - mz + 0.1f, "l0base", collide: false, top: "wallCap");
                    solids.Add(new[] { mx, mz, Mx, Mz });
                }
            // tường bao, hai lối ra ở hai đầu
            float EH = 4.8f, EW = 4.4f, O = T;
            wall(-HX - O / 2, 0, O, 2 * HZ + 2 * O); wall(HX + O / 2, 0, O, 2 * HZ + 2 * O);
            foreach (var (side, c) in new[] { ("n", 20f * K), ("s", -20f * K) })
            {
                float sg = side == "n" ? -1 : 1, fz = sg * (HZ + O / 2);
                void seg(float a, float b, float y = 0, float h = CEIL) => wall((a + b) / 2, fz, b - a, O, y, h);
                seg(-HX, c - EW / 2); seg(c + EW / 2, HX); seg(c - EW / 2, c + EW / 2, EH, CEIL - EH);
                S.markers.exit.Add(new ExitMarker { p = new V3(c, 0, fz), outDir = new V3(0, 0, sg), w = EW });
                float zz = fz + sg * (O / 2 + 3);
                box(c - EW / 2 - 0.5f, 0, zz, 1, CEIL, 6, "exitWall", noTop: true); box(c + EW / 2 + 0.5f, 0, zz, 1, CEIL, 6, "exitWall", noTop: true);
                box(c, 0, fz + sg * (O / 2 + 6.5f), EW + 2, CEIL, 1, "exitWall", noTop: true);
                box(c, -1, zz, EW + 2, 1, 7, "carpet", collide: false);
                S.deco.Add(new Deco { type = "exitLight", p = new V3(c, CEIL - 0.05f, zz) });
                S.ceilRects.Add(new[] { c - EW / 2 - 1, zz - 3.5f, c + EW / 2 + 1, zz + 3.5f, CEIL });
            }
            // vách giữa hai bản: dày 2 m, 4 cửa rộng 7 m
            float[] DOORS = { -38 * K, -17 * K, 3 * K, 30 * K }; float DW = 7 * K;
            void mid(float x, float w) { wall(x, 0, w, MW, 0, WH); box(x, WH - 0.12f, 0, w + 0.1f, 0.12f, MW + 0.1f, "l0base", collide: false, top: "wallCap"); }
            if (!small)
            {
                float s = -HX;
                foreach (var d in DOORS)
                {
                    mid((s + d - DW / 2) / 2, d - DW / 2 - s); s = d + DW / 2;
                    // bản 14: hai lối giữa có khung cửa sập rộng 3,6 m (hai lối ngoài cùng vẫn để trống cho thoáng)
                    if (d == DOORS[1] || d == DOORS[2])
                    {
                        float DWn = 3.6f, side = (DW - DWn) / 2, DH = 4f;
                        mid(d - DWn / 2 - side / 2, side); mid(d + DWn / 2 + side / 2, side);
                        box(d, DH, 0, DWn, WH - DH, MW, "l0paper", noTop: true);
                        S.markers.doors.Add(new DoorMarker { p = new V3(d, 0, 0), tan = new V3(1, 0, 0), w = DWn, h = DH });
                    }
                }
                mid((s + HX) / 2, HX - s);
                box(0, -1, 0, 2 * HX, 1, MW, "carpet", collide: false);
                S.ceilRects.Add(new[] { -HX, -MW / 2, HX, MW / 2, CEIL });
            }
            box(0, CEIL, 0, 2 * HX + 2 * O, 0.5f, 2 * HZ + 2 * O, "carpet", visual: false);
            box(0, -1, 0, 2 * HX + 2 * O, 1, 2 * HZ + 2 * O, "carpet", visual: false);
            box(0, -1, 0, 2 * HX, 1, 2 * HZ, "carpet", collide: false, fallback: true);

            bool clear(float x, float z, float w, float d, float gap = 1)
            {
                foreach (var q in solids) if (MathF.Max(MathF.Max(q[0] - (x + w / 2), (x - w / 2) - q[2]), MathF.Max(q[1] - (z + d / 2), (z - d / 2) - q[3])) < gap) return false;
                return MathF.Abs(x) + w / 2 <= HX - gap && MathF.Abs(z) + d / 2 <= HZ - gap && (small || MathF.Abs(z) - d / 2 >= MW / 2 + gap);
            }
            var TASKS = small ? TASKS_SMALL : Level0.TASKS;
            // map nhỏ: chừa chỗ cho trạm điện ở góc (không đặt thùng đè lên)
            if (small) foreach (var t in TASKS) { var (wx, wz) = ToWorld(COPIES[0], t[0], t[1]); solids.Add(new[] { wx - 2.5f, wz - 2.5f, wx + 2.5f, wz + 2.5f }); }
            void put(float x, float y, float z, float w, float h, float d, string mat) { box(x, y, z, w, h, d, mat); if (y < 0.1f) solids.Add(new[] { x - w / 2, z - d / 2, x + w / 2, z + d / 2 }); }
            foreach (var cp in COPIES) foreach (var (type, lx, lz, hh) in PROPS)
                {
                    var (x, z) = ToWorld(cp, lx, lz); float sg = cp.rot != 0 ? -1 : 1;
                    if (type == "pod")
                    {
                        if (!clear(x - sg * 0.65f, z, 4.0f, 2.6f)) continue;
                        put(x, 0, z, 2.6f, hh, 2.6f, "partition"); put(x - sg * 1.95f, 0, z, 1.3f, 1.3f, 1.3f, "cardboard");
                    }
                    else if (type == "loft")
                    {
                        if (!clear(x - sg * 0.6f, z, 6.2f, 5)) continue;
                        put(x, 0, z, 5, 3.5f, 5, "partition");
                        put(x - sg * 3.15f, 0, z, 1.3f, 1.2f, 1.3f, "cardboard"); box(x - sg * 3.05f, 1.2f, z, 1.1f, 0.9f, 1.1f, "cardboard");
                        S.markers.gun.Add(new V3(x, 3.55f, z));
                    }
                    else if (type == "tower")
                    {
                        if (!clear(x - sg * 0.7f, z, 4.4f, 3)) continue;
                        put(x, 0, z, 3, 5.2f, 3, "partition");
                        put(x - sg * 2.2f, 0, z, 1.4f, 1.6f, 1.4f, "cardboard"); box(x - sg * 2.1f, 1.6f, z, 1.2f, 1.4f, 1.2f, "cardboard");
                    }
                    else
                    {
                        if (!clear(x + sg * 0.4f, z, 3.0f, 1.6f)) continue;
                        put(x, 0, z, 1.4f, 1.1f, 1.4f, "cardboard"); box(x + 0.08f, 1.1f, z - 0.06f, 1.1f, 0.9f, 1.1f, "cardboard");
                        put(x + sg * 1.1f, 0, z, 0.8f, 0.8f, 0.8f, "cardboard");
                    }
                }
            // bản 14: giàn xà để đu (hai cột 3,6 m, xà cao 3,4 m dài 7 m); thử từng chỗ, chỗ nào thoáng mới dựng
            foreach (var cp in COPIES) foreach (var (lx, lz, alongX) in BARS)
                {
                    var (x, z) = ToWorld(cp, lx, lz); float len = 7f, BY = 3.4f;
                    float w = alongX ? len + 0.6f : 1.6f, d = alongX ? 1.6f : len + 0.6f;
                    if (!clear(x, z, w + 2.4f, d + 2.4f, 0.6f)) continue;
                    var dir = alongX ? new V3(1, 0, 0) : new V3(0, 0, 1);
                    var a = new V3(x, BY, z) - dir * (len / 2); var b = new V3(x, BY, z) + dir * (len / 2);
                    put(a.x, 0, a.z, 0.3f, BY + 0.2f, 0.3f, "partition"); put(b.x, 0, b.z, 0.3f, BY + 0.2f, 0.3f, "partition");
                    S.markers.bars.Add(new Bar { a = a, b = b });
                    S.deco.Add(new Deco { type = "bar", p = a, q = b });
                }
            var (sx, sz) = ToWorld(COPIES[0], SPAWN[0], SPAWN[1]);
            for (int k = 0; k < 10; k++) { float a = k / 10f * MathX.TAU; S.markers.monkey.Add(new V3(sx + MathF.Cos(a) * 2.6f, 0.1f, sz + MathF.Sin(a) * 2.6f)); }
            var (msx, msz) = small ? ToWorld(COPIES[0], MON_SMALL[0], MON_SMALL[1]) : ToWorld(COPIES[1], SPAWN[0], SPAWN[1]); S.markers.monster.Add(new V3(msx, 0.1f, msz));
            foreach (var cp in COPIES) foreach (var t in TASKS) { var (wx, wz) = ToWorld(cp, t[0], t[1]); S.markers.task.Add(new V3(wx, 0, wz)); }
            foreach (var cp in COPIES) foreach (var g in GUNS) { var (wx, wz) = ToWorld(cp, g[0], g[1]); S.markers.gun.Add(new V3(wx, 0, wz)); }
            float ext = HZ + 8, exX = HX + 8;
            S.play = new Box(new V3(-exX, -1, -ext), new V3(exX, CEIL + 1, ext));
            S.bounds = new Box(new V3(-exX, -1, -ext), new V3(exX, CEIL + 0.5f, ext));
            return S;
        }
    }
}
