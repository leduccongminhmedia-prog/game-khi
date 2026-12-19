// Bản 29: map "Tầng 0" dựng từ mô hình Original Backrooms (Huuxloc, CC BY 4.0) bạn gửi.
// Phòng gốc 25 x 25 m trần 2,7 m được phóng to (ngang x2,4, cao x2,8: trần 7,6 m, tường cao tới trần),
// ghép 2 x 3 phòng (121 x 180 m), có cửa giữa các phòng và hai lối ra ở hai đầu.
// Hình lấy từ level0.glb (đã ghép sẵn), va chạm lấy từ Level0Data (đo lại từ chính hình đó), cả hai do
// Tools/tao_map_backrooms/tao_map.py sinh ra nên luôn khớp nhau. Map cũ (bản 1–28) vẫn trong lịch sử GitHub.
using System;
using System.Collections.Generic;

namespace TDM.Core
{
    public static class Level0
    {
        public const float CEIL = Level0Data.CEIL, T = 1;
        const float EH = 4.8f, EW = 4.4f;

        public static MapSource Build()
        {
            float HX = Level0Data.W / 2, HZ = Level0Data.D / 2;
            var S = new MapSource { name = "Tầng 0", ceil = CEIL, climbMax = CEIL - 1.0f, wallH = 100, copyK = 1 };
            S.copies.Add((0, 0, 0)); // hình đã ghép sẵn trong level0.glb
            var solids = new List<float[]>();
            void box(float x, float y, float z, float w, float h, float d, string mat = "l0paper", bool collide = true, bool visual = true, bool noTop = false, string top = null, bool fallback = false)
            {
                if (w <= 0.01f || d <= 0.01f || h <= 0.01f) return;
                if (collide) S.coll.Add(Box.FromCenter(x, y, z, w, h, d));
                if (!visual) return;
                S.vis.Add(new VisBox { x = x, y = y, z = z, w = w, h = h, d = d, mat = mat, noTop = noTop, top = top, fallback = fallback });
            }
            // tường (đo từ hình). Không có level0.glb thì vẽ hộp thay
            var Wd = Level0Data.WALLS;
            for (int i = 0; i + 5 < Wd.Length; i += 6)
            {
                float x0 = Wd[i], z0 = Wd[i + 1], x1 = Wd[i + 2], z1 = Wd[i + 3], y0 = Wd[i + 4], y1 = Wd[i + 5];
                box((x0 + x1) / 2, y0, (z0 + z1) / 2, x1 - x0, y1 - y0, z1 - z0, "l0paper", noTop: y1 >= CEIL - 0.05f, fallback: true);
                if (y0 < 0.1f) solids.Add(new[] { x0, z0, x1, z1 });
            }
            // sàn, trần, tường an toàn bên ngoài tường bao (chừa hai lối ra)
            float O = T;
            box(0, CEIL, 0, 2 * HX + 6, 0.5f, 2 * HZ + 6, "carpet", visual: false);
            box(0, -1, 0, 2 * HX + 6, 1, 2 * HZ + 6, "carpet", visual: false);
            box(0, -1, 0, 2 * HX, 1, 2 * HZ, "carpet", collide: false, fallback: true);
            box(-HX - 1.2f, 0, 0, O, CEIL, 2 * HZ + 4, visual: false); box(HX + 1.2f, 0, 0, O, CEIL, 2 * HZ + 4, visual: false);
            var E = Level0Data.EXITS;
            for (int i = 0; i + 2 < E.Length; i += 3)
            {
                float c = E[i], sg = E[i + 2], fz = sg * (HZ + 0.4f);
                float oz = sg * (HZ + 1.2f);
                box((-HX - 2 + c - EW / 2) / 2, 0, oz, c - EW / 2 + HX + 2, CEIL, O, visual: false); box((c + EW / 2 + HX + 2) / 2, 0, oz, HX + 2 - c - EW / 2, CEIL, O, visual: false);
                box(c, EH, oz, EW, CEIL - EH, O, visual: false);
                S.markers.exit.Add(new ExitMarker { p = new V3(c, 0, fz), outDir = new V3(0, 0, sg), w = EW });
                // hành lang ngắn sau cổng
                float zz = sg * (HZ + 0.4f + 3);
                box(c - EW / 2 - 0.5f, 0, zz, 1, CEIL, 6, "exitWall", noTop: true); box(c + EW / 2 + 0.5f, 0, zz, 1, CEIL, 6, "exitWall", noTop: true);
                box(c, 0, sg * (HZ + 0.4f + 6.5f), EW + 2, CEIL, 1, "exitWall", noTop: true);
                box(c, -1, zz, EW + 2, 1, 7, "carpet", collide: false);
                S.deco.Add(new Deco { type = "exitLight", p = new V3(c, EH - 0.05f, zz) });
                S.ceilRects.Add(new[] { c - EW / 2 - 1, zz - 3.5f, c + EW / 2 + 1, zz + 3.5f, EH });
                box(c, EH, zz, EW + 2, CEIL - EH, 7, "exitWall", noTop: true);
            }
            // ốp mép cửa: tường trong mô hình là hai mặt mỏng, chỗ khoét cửa để lộ khe rỗng nên bọc lại bằng hộp
            {
                var Dc = Level0Data.DOORS;
                for (int i = 0; i + 2 < Dc.Length; i += 3)
                {
                    float x = Dc[i], z = Dc[i + 1]; bool alongZ = Dc[i + 2] > 0.5f;
                    foreach (float s in new[] { -1f, 1f })
                    {
                        if (alongZ) box(x, 0, z + s * (3.5f + 0.15f), 1.1f, CEIL, 0.3f, "l0paper", collide: false, noTop: true);
                        else box(x + s * (3.5f + 0.15f), 0, z, 0.3f, CEIL, 1.1f, "l0paper", collide: false, noTop: true);
                    }
                }
                var Ec = Level0Data.EXITS;
                for (int i = 0; i + 2 < Ec.Length; i += 3)
                {
                    float c = Ec[i], zb = Ec[i + 1];
                    foreach (float s in new[] { -1f, 1f }) box(c + s * (EW / 2 + 0.15f), 0, zb, 0.3f, EH, 1.1f, "l0paper", collide: false, noTop: true);
                    box(c, EH - 0.2f, zb, EW + 0.6f, 0.2f, 1.1f, "l0base", collide: false);
                }
            }
            // hai cửa sập (đóng / mở được) ở hai cửa giữa cột trái và cột phải của hàng giữa: khung hẹp lại 3,6 m, cao 4 m
            var Dr = Level0Data.DOORS; int nd = 0;
            for (int i = 0; i + 2 < Dr.Length && nd < 2; i += 3)
            {
                float x = Dr[i], z = Dr[i + 1]; bool alongZ = Dr[i + 2] > 0.5f;
                if (!alongZ || MathF.Abs(z) > Level0Data.PZ / 2) continue;
                float DWn = 3.6f, side = (7f - DWn) / 2, DH = 4f, th = 0.8f;
                foreach (float s in new[] { -1f, 1f })
                {
                    float zc = z + s * (DWn / 2 + side / 2);
                    box(x, 0, zc, th, CEIL, side, "l0paper", noTop: true); solids.Add(new[] { x - th / 2, zc - side / 2, x + th / 2, zc + side / 2 });
                }
                box(x, DH, z, th, CEIL - DH, DWn, "l0paper", noTop: true);
                S.markers.doors.Add(new DoorMarker { p = new V3(x, 0, z), tan = new V3(0, 0, 1), w = DWn, h = DH }); nd++;
            }
            // đồ để leo: bục, gác, tháp, chồng thùng, giàn xà (đặt ở những khoảng thoáng)
            bool clear(float x, float z, float w, float d, float gap = 1)
            {
                foreach (var q in solids) if (MathF.Max(MathF.Max(q[0] - (x + w / 2), (x - w / 2) - q[2]), MathF.Max(q[1] - (z + d / 2), (z - d / 2) - q[3])) < gap) return false;
                foreach (var e in S.markers.exit) if (MathF.Abs(e.p.x - x) < 6 && MathF.Abs(e.p.z - z) < 8) return false;
                return MathF.Abs(x) + w / 2 <= HX - gap && MathF.Abs(z) + d / 2 <= HZ - gap;
            }
            void put(float x, float y, float z, float w, float h, float d, string mat) { box(x, y, z, w, h, d, mat); if (y < 0.1f) solids.Add(new[] { x - w / 2, z - d / 2, x + w / 2, z + d / 2 }); }
            string[] kinds = { "pod", "stack", "bars", "loft", "stack", "tower", "pod", "bars" };
            var Pp = Level0Data.PROPS;
            for (int i = 0, k = 0; i + 1 < Pp.Length; i += 2, k++)
            {
                float x = Pp[i], z = Pp[i + 1], sg = (k & 1) == 0 ? 1 : -1; string type = kinds[k % kinds.Length];
                if (type == "pod")
                {
                    float hh = 2.7f + (k % 3) * 0.2f;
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
                else if (type == "bars")
                {
                    // giàn xà để đu (hai cột, xà cao 3,4 m dài 7 m), thử nằm ngang rồi nằm dọc
                    float len = 7f, BY = 3.4f;
                    foreach (bool alongX in new[] { (k & 2) == 0, (k & 2) != 0 })
                    {
                        float w = alongX ? len + 0.6f : 1.6f, d = alongX ? 1.6f : len + 0.6f;
                        if (!clear(x, z, w + 2.4f, d + 2.4f, 0.6f)) continue;
                        var dir = alongX ? new V3(1, 0, 0) : new V3(0, 0, 1);
                        var a = new V3(x, BY, z) - dir * (len / 2); var b = new V3(x, BY, z) + dir * (len / 2);
                        put(a.x, 0, a.z, 0.3f, BY + 0.2f, 0.3f, "partition"); put(b.x, 0, b.z, 0.3f, BY + 0.2f, 0.3f, "partition");
                        S.markers.bars.Add(new Bar { a = a, b = b });
                        S.deco.Add(new Deco { type = "bar", p = a, q = b });
                        break;
                    }
                }
                else
                {
                    if (!clear(x + sg * 0.4f, z, 3.0f, 1.6f)) continue;
                    put(x, 0, z, 1.4f, 1.1f, 1.4f, "cardboard"); box(x + 0.08f, 1.1f, z - 0.06f, 1.1f, 0.9f, 1.1f, "cardboard");
                    put(x + sg * 1.1f, 0, z, 0.8f, 0.8f, 0.8f, "cardboard");
                }
            }
            // chỗ xuất phát, trạm điện, súng cao su
            float sx = Level0Data.CUB[0], sz = Level0Data.CUB[1];
            for (int k = 0; k < 10; k++) { float a = k / 10f * MathX.TAU; S.markers.monkey.Add(new V3(sx + MathF.Cos(a) * 2.6f, 0.1f, sz + MathF.Sin(a) * 2.6f)); }
            S.markers.monster.Add(new V3(Level0Data.MON[0], 0.1f, Level0Data.MON[1]));
            var Tk = Level0Data.TASKS; for (int i = 0; i + 1 < Tk.Length; i += 2) S.markers.task.Add(new V3(Tk[i], 0, Tk[i + 1]));
            var Gn = Level0Data.GUNS; for (int i = 0; i + 1 < Gn.Length; i += 2) S.markers.gun.Add(new V3(Gn[i], 0, Gn[i + 1]));
            float ext = HZ + 9, exX = HX + 3;
            S.play = new Box(new V3(-exX, -1, -ext), new V3(exX, CEIL + 1, ext));
            S.bounds = new Box(new V3(-exX, -1, -ext), new V3(exX, CEIL + 0.5f, ext));
            return S;
        }
    }
}
