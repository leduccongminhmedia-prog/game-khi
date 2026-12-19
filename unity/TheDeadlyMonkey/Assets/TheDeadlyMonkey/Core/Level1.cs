// Bản 31: map 2 "Kho Chứa", dựng từ mô hình "Lethal Ape Ape Storage" (laov dev, Sketchfab, CC BY 4.0) Thắng gửi.
// Khu kho tầng chính: hành lang có dãy kho cuốn, phòng lớn phía tây, hành lang dài xuống phía nam. Khoảng 240 x 335 m, trần 5,6 m.
// Hình lấy từ level1.glb; va chạm, lối ra, chỗ đặt đồ, đèn trần do Tools/tao_map_kho/tao_map.py đo từ chính mô hình (Level1Data.cs).
// Hai lối ra: cuối hành lang phía nam và đầu nhánh đông của khu kho phía bắc. Quái xuất phát ở phòng lớn phía tây.
using System;
using System.Collections.Generic;

namespace TDM.Core
{
    public static class Level1
    {
        public const string Name = "Kho Chứa", Id = "kho";
        public static MapSource Build()
        {
            float CEIL = Level1Data.CEIL;
            var S = new MapSource { name = Name, id = Id, ceil = CEIL, climbMax = CEIL - 1.0f, wallH = CEIL, copyK = 1 };
            S.copies.Add((0, 0, 0));
            void box(float x0, float z0, float x1, float z1, float y0, float y1, string mat = null)
            {
                if (x1 - x0 < 0.01f || z1 - z0 < 0.01f || y1 - y0 < 0.01f) return;
                S.coll.Add(new Box(new V3(x0, y0, z0), new V3(x1, y1, z1)));
                if (mat != null) S.vis.Add(new VisBox { x = (x0 + x1) / 2, y = y0, z = (z0 + z1) / 2, w = x1 - x0, h = y1 - y0, d = z1 - z0, mat = mat, noTop = true });
            }
            void vis(float x, float y, float z, float w, float h, float d, string mat, bool collide = true)
            {
                if (collide) S.coll.Add(Box.FromCenter(x, y, z, w, h, d));
                S.vis.Add(new VisBox { x = x, y = y, z = z, w = w, h = h, d = d, mat = mat });
            }
            var W = Level1Data.WALLS; for (int i = 0; i + 5 < W.Length; i += 6) box(W[i], W[i + 1], W[i + 2], W[i + 3], W[i + 4], W[i + 5]);
            var P = Level1Data.PLAT; for (int i = 0; i + 5 < P.Length; i += 6) box(P[i], P[i + 1], P[i + 2], P[i + 3], P[i + 4], P[i + 5]);
            var C = Level1Data.CEILS; for (int i = 0; i + 5 < C.Length; i += 6) box(C[i], C[i + 1], C[i + 2], C[i + 3], C[i + 4], C[i + 5]);
            // vách bịt chỗ cắt mô hình (nhìn thấy được)
            var SE = Level1Data.SEALS; for (int i = 0; i + 4 < SE.Length; i += 5) box(SE[i] - 0.15f, SE[i + 1] - 0.15f, SE[i + 2] + 0.15f, SE[i + 3] + 0.15f, 0, SE[i + 4], "concrete");
            float X0 = Level1Data.XMIN, X1 = Level1Data.XMAX, Z0 = Level1Data.ZMIN, Z1 = Level1Data.ZMAX;
            // sàn và nóc chặn ngoài cùng
            box(X0 - 12, Z0 - 12, X1 + 12, Z1 + 12, -1, 0);
            box(X0 - 12, Z0 - 12, X1 + 12, Z1 + 12, Level1Data.HTOP, Level1Data.HTOP + 0.5f);
            // lối ra: cổng ở mép cắt, buồng cổng sâu 7 m phía ngoài
            var E = Level1Data.EXITS;
            for (int i = 0; i + 4 < E.Length; i += 5)
            {
                var p = new V3(E[i], 0, E[i + 1]); var o = new V3(E[i + 2], 0, E[i + 3]); var t = new V3(-o.z, 0, o.x); float w = E[i + 4], H = CEIL;
                S.markers.exit.Add(new ExitMarker { p = p, outDir = o, w = w });
                float ax = MathF.Abs(o.x), az = MathF.Abs(o.z), tx = MathF.Abs(t.x), tz = MathF.Abs(t.z);
                for (int s = -1; s <= 1; s += 2)
                {
                    var c = p + o * 3.5f + t * (s * (w / 2 + 0.5f));
                    vis(c.x, 0, c.z, ax * 7 + tx * 1, H, az * 7 + tz * 1, "concrete");
                }
                var e2 = p + o * 7.5f; vis(e2.x, 0, e2.z, ax * 1 + tx * (w + 2), H, az * 1 + tz * (w + 2), "concrete");
                var f = p + o * 3.5f; vis(f.x, -1, f.z, ax * 7 + tx * (w + 2), 1, az * 7 + tz * (w + 2), "carpet", false);
                S.deco.Add(new Deco { type = "exitLight", p = new V3(f.x, H - 0.05f, f.z), q = new V3(0, 0, ax > 0.5f ? 1 : 0) });
                float hx = (ax * 7 + tx * (w + 2)) / 2, hz = (az * 7 + tz * (w + 2)) / 2;
                S.ceilRects.Add(new[] { f.x - hx, f.z - hz, f.x + hx, f.z + hz, H });
            }
            // đèn trần
            var L = Level1Data.LAMPS; for (int i = 0; i + 2 < L.Length; i += 3) S.deco.Add(new Deco { type = "ceilLamp", p = new V3(L[i], L[i + 2], L[i + 1]) });
            // đồ: chồng thùng / bục có bậc
            var PR = Level1Data.PROPS;
            for (int i = 0, k = 0; i + 1 < PR.Length; i += 2, k++)
            {
                float x = PR[i], z = PR[i + 1];
                if (k % 3 == 2) { vis(x, 0, z, 2.6f, 2.8f, 2.6f, "partition"); vis(x - 1.95f, 0, z, 1.3f, 1.3f, 1.3f, "cardboard"); }
                else { vis(x, 0, z, 1.4f, 1.1f, 1.4f, "cardboard"); vis(x + 0.08f, 1.1f, z - 0.06f, 1.1f, 0.9f, 1.1f, "cardboard"); vis(x + 1.1f, 0, z, 0.8f, 0.8f, 0.8f, "cardboard"); }
            }
            // giàn xà để đu
            var B = Level1Data.BARS;
            for (int i = 0, k = 0; Game.BARS_ON && i + 1 < B.Length; i += 2, k++)
            {
                float x = B[i], z = B[i + 1], len = 7f, BY = 3.4f; var dir = k % 2 == 0 ? new V3(1, 0, 0) : new V3(0, 0, 1);
                var a = new V3(x, BY, z) - dir * (len / 2); var b = new V3(x, BY, z) + dir * (len / 2);
                vis(a.x, 0, a.z, 0.3f, BY + 0.2f, 0.3f, "partition"); vis(b.x, 0, b.z, 0.3f, BY + 0.2f, 0.3f, "partition");
                S.markers.bars.Add(new Bar { a = a, b = b }); S.deco.Add(new Deco { type = "bar", p = a, q = b });
            }
            float sx = Level1Data.CUB[0], sz = Level1Data.CUB[1];
            for (int k = 0; k < 10; k++) { float a = k / 10f * MathX.TAU; S.markers.monkey.Add(new V3(sx + MathF.Cos(a) * 2.2f, 0.1f, sz + MathF.Sin(a) * 2.2f)); }
            S.markers.monster.Add(new V3(Level1Data.MON[0], 0.1f, Level1Data.MON[1]));
            var T = Level1Data.TASKS; for (int i = 0; i + 1 < T.Length; i += 2) S.markers.task.Add(new V3(T[i], 0, T[i + 1]));
            var G = Level1Data.GUNS; for (int i = 0; i + 1 < G.Length; i += 2) S.markers.gun.Add(new V3(G[i], 0, G[i + 1]));
            S.play = new Box(new V3(X0 - 9, -1, Z0 - 9), new V3(X1 + 9, Level1Data.HTOP + 1, Z1 + 9));
            S.bounds = new Box(new V3(X0 - 9, -1, Z0 - 9), new V3(X1 + 9, CEIL + 1.5f, Z1 + 9)); // lưới dẫn đường chỉ cần tới trần chính
            return S;
        }
    }
}
