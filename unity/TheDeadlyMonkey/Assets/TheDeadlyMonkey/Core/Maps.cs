// Bản 36: 5 map mới dựng từ dữ liệu (MapData.cs, sinh bởi Tools/tao_map_moi/tao_map.py), thay cho Tầng 0 và Kho Chứa.
// Va chạm, trần, điểm xuất phát, trạm và lối ra nằm trong MapData; hình nhìn là mô hình map-<id>.glb (máy người chơi).
using System;

namespace TDM.Core
{
    public static partial class MapData
    {
        public sealed class Def
        {
            public string id, name, nameEn, theme;
            public float W, D, ceil, top;
            // boxes, ceils: x0, z0, x1, z1, y0, y1; monkey, monster, tasks: x, y, z; exits: x, z, hướng ra x, hướng ra z, bề rộng
            public float[] boxes, ceils, monkey, monster, tasks, exits;
        }
        public static string Default => All[0].id;
        public const string Duel = "vault"; // đấu tay đôi: map nhỏ
        public static Def Find(string id) { foreach (var d in All) if (d.id == id) return d; return null; }
        public static bool Has(string id) => Find(id) != null;
        public static Def Get(string id) => Find(id) ?? All[0];
        // id không có (ngẫu nhiên, "", map cũ) thì chọn ngẫu nhiên một map
        public static string Pick(string id, Func<int, int> rnd) => Has(id) ? id : All[rnd(All.Length)].id;
        public static string Name(string id, bool en) { var d = Get(id); return en ? d.nameEn : d.name; }

        public static MapSource Build(string id)
        {
            var d = Get(id);
            var S = new MapSource { name = d.name, id = d.id, ceil = d.ceil, climbMax = d.top, wallH = d.ceil, };
            void box(float[] a, int i) { if (a[i + 2] - a[i] > 0.01f && a[i + 3] - a[i + 1] > 0.01f && a[i + 5] - a[i + 4] > 0.01f) S.coll.Add(new Box(new V3(a[i], a[i + 4], a[i + 1]), new V3(a[i + 2], a[i + 5], a[i + 3]))); }
            for (int i = 0; i + 5 < d.boxes.Length; i += 6) box(d.boxes, i);
            for (int i = 0; i + 5 < d.ceils.Length; i += 6) box(d.ceils, i);
            // lưới trần 1 m cho máy quay (không chui lên trần thấp, lên được đại sảnh cao)
            S.roofX = -d.W / 2; S.roofZ = -d.D / 2; S.roofW = (int)MathF.Ceiling(d.W); S.roofD = (int)MathF.Ceiling(d.D); S.roof = new float[S.roofW * S.roofD];
            for (int k = 0; k < S.roof.Length; k++) S.roof[k] = d.ceil;
            for (int i = 0; i + 5 < d.ceils.Length; i += 6)
                for (int a = (int)MathF.Round(d.ceils[i] - S.roofX); a < (int)MathF.Round(d.ceils[i + 2] - S.roofX); a++)
                    for (int b = (int)MathF.Round(d.ceils[i + 1] - S.roofZ); b < (int)MathF.Round(d.ceils[i + 3] - S.roofZ); b++)
                        if (a >= 0 && b >= 0 && a < S.roofW && b < S.roofD) S.roof[a * S.roofD + b] = d.ceils[i + 4];
            for (int i = 0; i + 2 < d.monkey.Length; i += 3) S.markers.monkey.Add(new V3(d.monkey[i], d.monkey[i + 1], d.monkey[i + 2]));
            if (d.monster.Length >= 3) S.markers.monster.Add(new V3(d.monster[0], d.monster[1], d.monster[2]));
            for (int i = 0; i + 2 < d.tasks.Length; i += 3) S.markers.task.Add(new V3(d.tasks[i], d.tasks[i + 1], d.tasks[i + 2]));
            for (int i = 0; i + 4 < d.exits.Length; i += 5)
            {
                var o = new V3(d.exits[i + 2], 0, d.exits[i + 3]);
                S.markers.exit.Add(new ExitMarker { p = new V3(d.exits[i], 0, d.exits[i + 1]), outDir = o, w = d.exits[i + 4] });
                S.deco.Add(new Deco { type = "exitLight", p = new V3(d.exits[i], d.ceil - 0.05f, d.exits[i + 1]), q = new V3(0, 0, MathF.Abs(o.x) > 0.5f ? 1 : 0) });
            }
            float hx = d.W / 2 + 3, hz = d.D / 2 + 3;
            S.play = new Box(new V3(-hx, -1, -hz), new V3(hx, d.top + 1, hz));
            S.bounds = new Box(new V3(-hx, -1, -hz), new V3(hx, d.top + 0.5f, hz));
            return S;
        }
    }
}
