// Bản 15: map thứ hai "Kho tối": nhà kho tối 100 x 76 m, giá kệ sắt cao 5,5 m xếp thành dãy.
// Mẹo riêng: leo lên nóc kệ để chạy trên cao (quái leo chậm hơn và mất dấu), dãy kệ có khe hở 2 m để lách qua,
// văn phòng giữa kho có hai cửa, cầu dao đặt ở bốn góc, lối ra là hai cửa bốc hàng ở hai đầu.
using System;
using System.Collections.Generic;

namespace TDM.Core
{
    public static class Level1
    {
        public const string Name = "Kho tối";
        public const float HX = 50, HZ = 38, CEIL = 12, RACK_H = 5.5f, T = 1;
        public static MapSource Build()
        {
            var S = new MapSource { name = Name, ceil = CEIL, climbMax = 8, wallH = CEIL };
            void box(float x, float y, float z, float w, float h, float d, string mat, bool collide = true, bool visual = true, bool noTop = false, string top = null)
            {
                if (w <= 0.01f || d <= 0.01f || h <= 0.01f) return;
                if (collide) S.coll.Add(Box.FromCenter(x, y, z, w, h, d));
                if (visual) S.vis.Add(new VisBox { x = x, y = y, z = z, w = w, h = h, d = d, mat = mat, noTop = noTop, top = top });
            }
            var solids = new List<float[]>();
            void put(float x, float y, float z, float w, float h, float d, string mat, string top = null) { box(x, y, z, w, h, d, mat, top: top); if (y < 0.1f) solids.Add(new[] { x - w / 2, z - d / 2, x + w / 2, z + d / 2 }); }
            bool clear(float x, float z, float w, float d, float gap = 1)
            {
                foreach (var q in solids) if (MathF.Max(MathF.Max(q[0] - (x + w / 2), (x - w / 2) - q[2]), MathF.Max(q[1] - (z + d / 2), (z - d / 2) - q[3])) < gap) return false;
                return MathF.Abs(x) + w / 2 <= HX - gap && MathF.Abs(z) + d / 2 <= HZ - gap;
            }
            // tường bao (bê tông), hai cửa bốc hàng ở hai đầu
            float O = T, EW = 5f, EH = 5f;
            box(-HX - O / 2, 0, 0, O, CEIL, 2 * HZ + 2 * O, "concrete", noTop: true); box(HX + O / 2, 0, 0, O, CEIL, 2 * HZ + 2 * O, "concrete", noTop: true);
            foreach (var (side, c) in new[] { ("n", 30f), ("s", -30f) })
            {
                float sg = side == "n" ? -1 : 1, fz = sg * (HZ + O / 2);
                void seg(float a, float b, float y = 0, float h = CEIL) => box((a + b) / 2, y, fz, b - a, h, O, "concrete", noTop: true);
                seg(-HX, c - EW / 2); seg(c + EW / 2, HX); seg(c - EW / 2, c + EW / 2, EH, CEIL - EH);
                S.markers.exit.Add(new ExitMarker { p = new V3(c, 0, fz), outDir = new V3(0, 0, sg), w = EW });
                float zz = fz + sg * (O / 2 + 3);
                box(c - EW / 2 - 0.5f, 0, zz, 1, CEIL, 6, "exitWall", noTop: true); box(c + EW / 2 + 0.5f, 0, zz, 1, CEIL, 6, "exitWall", noTop: true);
                box(c, 0, fz + sg * (O / 2 + 6.5f), EW + 2, CEIL, 1, "exitWall", noTop: true);
                box(c, -1, zz, EW + 2, 1, 7, "carpet", collide: false);
                S.deco.Add(new Deco { type = "exitLight", p = new V3(c, CEIL - 0.05f, zz) });
                S.ceilRects.Add(new[] { c - EW / 2 - 1, zz - 3.5f, c + EW / 2 + 1, zz + 3.5f, CEIL });
                // vạch sơn vàng trước cửa
                box(c, -0.98f, fz - sg * 2.2f, EW + 3, 1, 1.2f, "hazard", collide: false);
            }
            box(0, CEIL, 0, 2 * HX + 2 * O, 0.5f, 2 * HZ + 2 * O, "concrete", visual: false);
            box(0, -1, 0, 2 * HX + 2 * O, 1, 2 * HZ + 2 * O, "concrete", visual: false);
            box(0, -1, 0, 2 * HX, 1, 2 * HZ, "concrete", collide: false);
            // văn phòng giữa kho: 12 x 9 m, vách 3,6 m, hai cửa
            float ox = 0, oz = 0, ow = 12, od = 9, oh = 3.6f, dw = 2.4f;
            put(ox, 0, oz - od / 2, ow, oh, 0.3f, "partition"); // tường nam kín
            put(ox - ow / 4 - dw / 4, 0, oz + od / 2, ow / 2 - dw / 2, oh, 0.3f, "partition"); put(ox + ow / 4 + dw / 4, 0, oz + od / 2, ow / 2 - dw / 2, oh, 0.3f, "partition");
            put(ox - ow / 2, 0, oz - od / 4 - dw / 4, 0.3f, oh, od / 2 - dw / 2, "partition"); put(ox - ow / 2, 0, oz + od / 4 + dw / 4, 0.3f, oh, od / 2 - dw / 2, "partition");
            put(ox + ow / 2, 0, oz, 0.3f, oh, od, "partition");
            box(ox, oh, oz, ow, 0.25f, od, "partition", top: "wallTop"); // mái văn phòng: đứng lên được
            put(ox + 3, 0, oz - 2, 2.4f, 0.9f, 1.2f, "cardboard"); // bàn
            S.markers.gun.Add(new V3(ox - 3, 0, oz)); S.markers.gun.Add(new V3(ox, oh + 0.25f, oz));
            // dãy kệ: 4 cột x 6 hàng, kệ dài 14 m, sâu 2,2 m. Một số kệ có khe hở 2 m để lách qua.
            float[] COLS = { -36, -15, 15, 36 }; float[] ROWS = { -31, -23, -15, 15, 23, 31 };
            int k = 0;
            foreach (var z in ROWS) foreach (var x in COLS)
                {
                    k++; float L = 14, D = 2.2f;
                    bool gap = k % 3 == 0;
                    if (gap) { float half = (L - 2) / 2; put(x - 1 - half / 2, 0, z, half, RACK_H, D, "shelf", "shelfTop"); put(x + 1 + half / 2, 0, z, half, RACK_H, D, "shelf", "shelfTop"); }
                    else put(x, 0, z, L, RACK_H, D, "shelf", "shelfTop");
                    // thùng hàng trên nóc kệ chỗ có chỗ không (che tầm nhìn khi chạy trên cao)
                    if (k % 4 == 1) box(x - 3, RACK_H, z, 1.4f, 1.1f, 1.4f, "cardboard");
                }
            // hai dãy kệ dọc ở giữa hai bên văn phòng (chừa lối)
            foreach (var x in new[] { -26f, 26f }) { put(x, 0, -6, 2.2f, RACK_H, 7, "shelf", "shelfTop"); put(x, 0, 6, 2.2f, RACK_H, 7, "shelf", "shelfTop"); }
            // cầu dao ở bốn góc kho (chừa chỗ, không đặt đồ đè lên)
            var TASK = new[] { new V3(-45, 0, -33), new V3(45, 0, 33), new V3(45, 0, -33), new V3(-45, 0, 33) };
            foreach (var t in TASK) { S.markers.task.Add(t); solids.Add(new[] { t.x - 2.5f, t.z - 2.5f, t.x + 2.5f, t.z + 2.5f }); }
            // chồng thùng sát tường
            var STACKS = new[] { (-40f, -9f), (45f, 8f), (-40f, 10f), (45f, -12f), (-6f, -36f), (8f, 36f), (-30f, 0f), (30f, 0f), (0f, -20f), (0f, 20f) };
            foreach (var (x, z) in STACKS)
            {
                if (!clear(x, z, 2.6f, 2.6f, 0.8f)) continue;
                put(x, 0, z, 1.4f, 1.1f, 1.4f, "cardboard"); box(x + 0.06f, 1.1f, z - 0.05f, 1.1f, 0.9f, 1.1f, "cardboard"); put(x + 1.1f, 0, z + 0.2f, 0.8f, 0.8f, 0.8f, "cardboard");
            }
            // giàn xà để đu ở lối đi giữa
            foreach (var (x, z, alongX) in new[] { (-25f, -19f, true), (25f, 19f, true), (0f, -27f, true), (0f, 27f, true), (-44f, 0f, false), (44f, 0f, false) })
            {
                float len = 7f, BY = 3.4f, w = alongX ? len + 0.6f : 1.6f, d = alongX ? 1.6f : len + 0.6f;
                if (!clear(x, z, w + 1.6f, d + 1.6f, 0.4f)) continue;
                var dir = alongX ? new V3(1, 0, 0) : new V3(0, 0, 1);
                var a = new V3(x, BY, z) - dir * (len / 2); var b = new V3(x, BY, z) + dir * (len / 2);
                put(a.x, 0, a.z, 0.3f, BY + 0.2f, 0.3f, "partition"); put(b.x, 0, b.z, 0.3f, BY + 0.2f, 0.3f, "partition");
                S.markers.bars.Add(new Bar { a = a, b = b }); S.deco.Add(new Deco { type = "bar", p = a, q = b });
            }
            // đèn treo lẻ loi (vũng sáng nhỏ, phần lớn kho tối)
            foreach (var (x, z) in new[] { (0f, -34f), (0f, 34f), (-25f, 0f), (25f, 0f), (-40f, -19f), (40f, 19f), (0f, 0f) }) S.deco.Add(new Deco { type = "lamp", p = new V3(x, CEIL - 1.2f, z) });
            // chỗ xuất phát: khỉ ở giữa tường tây, quái giữa kho; cầu dao ở bốn góc nên góc nào cũng phải chạy xa
            for (int i = 0; i < 10; i++) { float a = i / 10f * MathX.TAU; S.markers.monkey.Add(new V3(-45 + MathF.Cos(a) * 1.6f, 0.1f, 0 + MathF.Sin(a) * 2.6f)); } // khỉ xuất phát giữa tường phía tây
            S.markers.monster.Add(new V3(0, 0.1f, 8)); // quái xuất phát ngay cửa văn phòng giữa kho: canh được cả bốn góc
            foreach (var g in new[] { new V3(-40, 0, -27), new V3(40, 0, 27), new V3(-20, 0, 11), new V3(20, 0, -11), new V3(-8, 0, 27), new V3(8, 0, -27) }) S.markers.gun.Add(g);
            S.markers.gun.Add(new V3(-36, RACK_H, -23)); S.markers.gun.Add(new V3(36, RACK_H, 23)); // đồ trên nóc kệ: phải leo mới lấy được
            float ext = HZ + 8, exX = HX + 8;
            S.play = new Box(new V3(-exX, -1, -ext), new V3(exX, CEIL + 1, ext));
            S.bounds = new Box(new V3(-exX, -1, -ext), new V3(exX, CEIL + 0.5f, ext));
            return S;
        }
    }
}
