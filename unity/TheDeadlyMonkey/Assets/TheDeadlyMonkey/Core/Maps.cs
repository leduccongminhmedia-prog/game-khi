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
            // bản 38: nâng trần (mô hình nhìn kéo theo cùng hàm), phòng mới ở đầu cầu thang
            // rooms: x0, z0, x1, z1, sàn, cao, tâm cửa x, tâm cửa z, trục (0 đi vào theo x, 1 theo z), chiều (+1/-1), dày tường
            // movers: x0, z0, x1, z1, y0, y1, loại (0 ghế, 1 thùng rác, 2 thùng gỗ, 3 hộp / bình, 4 đồ cao), mẫu hình (-1: hình nằm sẵn trong map)
            public float liftA, liftH, liftD; public float[] rooms = new float[0], movers = new float[0];
            // bản 39: stairs: x0, z0, x1, z1, đỉnh (chưa nâng), hướng đi lên theo z - trong khối cầu thang nâng theo tỉ lệ để bậc đều;
            // walls: vách trong các khu mới sau cửa cầu thang x0, z0, x1, z1, y0, y1 (va chạm đã nằm trong boxes)
            public float[] stairs = new float[0], walls = new float[0];
            // bản 41: cao độ sàn khu chơi chính (map hội trường: hội trường ở 0 m, khu chính +7,2 m); cửa thoát nằm ở sàn này
            public float floor;
            // bản 42: map lệch tâm (Undertow: z từ +6 tới −246), mặt nước, đáy hồ, vùng lội bắt buộc (x0, z0, x1, z1), tuyến đá (x, đỉnh, z, nhánh, sau đó là nước)
            public float cx, cz, water = float.NaN, lakeFloor; public float[] wet = new float[0], route = new float[0];
            // bản 43: map có sẵn trạm, tủ, cổng, lồng quái trong mô hình (Blackout): không vẽ thêm đồ của game, tủ đặt theo map
            // lockers: x, y, z, hướng mặt tủ; lifts: ô đỏ lối tắt của quái (x, y, z vào) -> (x, y, z ra); release: giây nhốt quái; time: giây một ván; repair: giây sửa một trạm
            public bool own; public float release, time, repair; public float[] lockers = new float[0], lifts = new float[0];
            // bản 48: nâng tường / trần tầng chính lúc chạy (không sửa mô hình): y ≤ raiseA giữ nguyên (đồ đạc, cửa, biển),
            // raiseA..raiseB giãn đều thành raiseA..raiseB+raiseD (phần trên của tường), y ≥ raiseB dời lên raiseD (đèn, trần)
            public float raiseA, raiseB, raiseD;
            public float Raise(float y)
            {
                if (raiseD <= 0 || y <= raiseA) return y;
                return y >= raiseB ? y + raiseD : raiseA + (y - raiseA) * (raiseB + raiseD - raiseA) / (raiseB - raiseA);
            }
            public bool Raised => raiseD > 0;
            public float Lift(float y)
            {
                if (liftD <= 0 || y <= liftA) return Raise(y);
                return Raise(y <= liftH ? liftA + (y - liftA) * (liftH + liftD - liftA) / (liftH - liftA) : y + liftD);
            }
            public float Lift(float x, float y, float z)
            {
                for (int i = 0; i + 5 < stairs.Length; i += 6)
                {
                    if (x < stairs[i] - 0.05f || x > stairs[i + 2] + 0.05f || z < stairs[i + 1] - 0.05f || z > stairs[i + 3] + 0.05f) continue;
                    float top = stairs[i + 4], T = Lift(top); if (top < 0.1f) break;
                    return y <= top ? y * T / top : raiseD > 0 ? Lift(y) : y + T - top;
                }
                return Lift(y);
            }
        }
        public const int ROOM = 11, MOVER = 8;
        public const int STAIR = 6;
        public const float DOOR_W = 3.4f, DOOR_H = 4.2f; // bản 39: cửa ở đầu cầu thang to (trước 1,8 x 2,6); phải khớp tao_map.py
        // bản 43: chỉ còn 3 map, mỗi chế độ một map: Noel (Sống sót), Mất Điện (Trốn thoát), Undertow (Vượt nước); các map cũ ẩn đi
        public const string Main = "xmas";
        public static string Default => Main;
        public const string Duel = "vault"; // đấu tay đôi: map nhỏ
        public static Def Find(string id) { foreach (var d in All) if (d.id == id) return d; foreach (var d in Extra) if (d.id == id) return d; return BlackoutDef.id == id ? BlackoutDef : null; }
        public static string ForMode(string mode, string id = "") => mode == "vuot" ? "undertow" : mode == "thoat" ? "blackout" : Main;
        public static string[] Shown => new[] { Main, "blackout", "undertow" };
        public static bool Has(string id) => Find(id) != null;
        public static Def Get(string id) => Find(id) ?? Find(Main);
        // id không có (ngẫu nhiên, "", map cũ) thì vào map chính
        public static string Pick(string id, Func<int, int> rnd) => Has(id) ? id : Main;
        public static string Name(string id, bool en) { var d = Get(id); return en ? d.nameEn : d.name; }

        // bản 46: lồng quái map Mất Điện (theo khối Cell_Cage trong Blackout.glb: x -1,8..1,8, z -1,52..1,52, cao 3,57; cửa hai cánh ở phía +z)
        static readonly float[][] CageWalls =
        {
            new[] { -1.80f, -1.52f, -1.60f, 1.52f, 0f, 3.57f }, new[] { 1.60f, -1.52f, 1.80f, 1.52f, 0f, 3.57f },
            new[] { -1.80f, -1.52f, 1.80f, -1.34f, 0f, 3.57f }, new[] { -1.80f, -1.52f, 1.80f, 1.55f, 3.40f, 3.57f },
        };
        public static readonly Box CageDoor = new Box(new V3(-1.60f, 0f, 1.34f), new V3(1.60f, 3.40f, 1.55f));
        public static MapSource Build(string id)
        {
            var d = Get(id); System.Func<float, float> R = d.Raise; // bản 48: va chạm nâng theo cùng hàm với mô hình
            var S = new MapSource { name = d.name, id = d.id, ceil = R(d.ceil), climbMax = R(d.top), wallH = R(d.ceil), water = d.water, wet = d.wet, route = d.route, own = d.own, floor = R(d.floor), release = d.release, repair = d.repair };
            for (int i = 0; i + 3 < d.lockers.Length; i += 4) S.markers.lockers.Add(new float[] { d.lockers[i], R(d.lockers[i + 1]), d.lockers[i + 2], d.lockers[i + 3] });
            for (int i = 0; i + 5 < d.lifts.Length; i += 6) S.markers.lifts.Add(new float[] { d.lifts[i], R(d.lifts[i + 1]), d.lifts[i + 2], d.lifts[i + 3], R(d.lifts[i + 4]), d.lifts[i + 5] });
            void box(float[] a, int i) { if (a[i + 2] - a[i] > 0.01f && a[i + 3] - a[i + 1] > 0.01f && a[i + 5] - a[i + 4] > 0.01f) S.coll.Add(new Box(new V3(a[i], R(a[i + 4]), a[i + 1]), new V3(a[i + 2], R(a[i + 5]), a[i + 3]))); }
            for (int i = 0; i + 5 < d.boxes.Length; i += 6) box(d.boxes, i);
            for (int i = 0; i + 5 < d.ceils.Length; i += 6) box(d.ceils, i);
            if (d.id == "blackout") foreach (var cb in CageWalls) box(cb, 0); // bản 46: lồng quái có vách (song sắt) ba mặt và nóc, chỉ vào được từ cửa (+z)
            // lưới trần 1 m cho máy quay (không chui lên trần thấp, lên được đại sảnh cao)
            S.roofX = d.cx - d.W / 2; S.roofZ = d.cz - d.D / 2; S.roofW = (int)MathF.Ceiling(d.W); S.roofD = (int)MathF.Ceiling(d.D); S.roof = new float[S.roofW * S.roofD];
            for (int k = 0; k < S.roof.Length; k++) S.roof[k] = R(d.ceil);
            for (int i = 0; i + 5 < d.ceils.Length; i += 6)
                for (int a = (int)MathF.Round(d.ceils[i] - S.roofX); a < (int)MathF.Round(d.ceils[i + 2] - S.roofX); a++)
                    for (int b = (int)MathF.Round(d.ceils[i + 1] - S.roofZ); b < (int)MathF.Round(d.ceils[i + 3] - S.roofZ); b++)
                        if (a >= 0 && b >= 0 && a < S.roofW && b < S.roofD) S.roof[a * S.roofD + b] = R(d.ceils[i + 4]);
            for (int i = 0; i + 2 < d.monkey.Length; i += 3) S.markers.monkey.Add(new V3(d.monkey[i], R(d.monkey[i + 1]), d.monkey[i + 2]));
            if (d.monster.Length >= 3) S.markers.monster.Add(new V3(d.monster[0], R(d.monster[1]), d.monster[2]));
            for (int i = 0; i + 2 < d.tasks.Length; i += 3) S.markers.task.Add(new V3(d.tasks[i], R(d.tasks[i + 1]), d.tasks[i + 2]));
            for (int i = 0; i + 4 < d.exits.Length; i += 5)
            {
                var o = new V3(d.exits[i + 2], 0, d.exits[i + 3]);
                S.markers.exit.Add(new ExitMarker { p = new V3(d.exits[i], R(d.floor), d.exits[i + 1]), outDir = o, w = d.exits[i + 4] });
                S.deco.Add(new Deco { type = "exitLight", p = new V3(d.exits[i], R(d.ceil) - 0.05f, d.exits[i + 1]), q = new V3(0, 0, MathF.Abs(o.x) > 0.5f ? 1 : 0) });
            }
            for (int i = 0; i + ROOM - 1 < d.rooms.Length; i += ROOM)
            {
                var r = d.rooms; S.rooms.Add(new Box(new V3(r[i], R(r[i + 4]), r[i + 1]), new V3(r[i + 2], R(r[i + 4] + r[i + 5]), r[i + 3])));
                var tan = r[i + 8] < 0.5f ? new V3(0, 0, 1) : new V3(1, 0, 0);
                S.markers.doors.Add(new DoorMarker { p = new V3(r[i + 6], r[i + 4], r[i + 7]), tan = tan, w = DOOR_W, h = DOOR_H });
            }
            for (int i = 0; i + STAIR - 1 < d.stairs.Length; i += STAIR) { var st = d.stairs; S.stairs.Add(new Box(new V3(st[i], 0, st[i + 1]), new V3(st[i + 2], d.Lift(st[i + 4]), st[i + 3]))); }
            for (int i = 0; i + MOVER - 1 < d.movers.Length; i += MOVER)
            {
                var m = d.movers; S.movers.Add(new MoverDef { lo = new V3(m[i], R(m[i + 4]), m[i + 1]), hi = new V3(m[i + 2], R(m[i + 5]), m[i + 3]), kind = (int)m[i + 6], src = (int)m[i + 7] });
            }
            float hx = d.W / 2 + 3, hz = d.D / 2 + 3, y0 = MathF.Min(-1, d.lakeFloor - 0.6f);
            S.play = new Box(new V3(d.cx - hx, y0, d.cz - hz), new V3(d.cx + hx, R(d.top) + 1, d.cz + hz));
            S.bounds = new Box(new V3(d.cx - hx, y0, d.cz - hz), new V3(d.cx + hx, R(d.top) + 0.5f, d.cz + hz));
            return S;
        }
    }
}
