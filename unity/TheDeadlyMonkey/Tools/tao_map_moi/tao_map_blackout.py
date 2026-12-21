# Bản 43: map Blackout (Doc-toi.txt của gói Blackout-V2) cho chế độ Trốn thoát.
# Chạy: python3 tao_map_blackout.py <thư mục giải nén Blackout-V2.zip> <thư mục project TheDeadlyMonkey>
# Va chạm lấy từ Extras/Layout.json đúng như BlackoutSetup.cs: nhóm Walls_, Floor_, Cover_, Rail_, Ramp_, Proxy_, Roof_
# (Trim, Treads, Light, Fixtures chỉ để nhìn). Toạ độ Blender (z lên) -> game: x = x, y = z, z = -y.
# Dốc sắt (Ramp_, nghiêng quanh trục x) cắt thành bậc mỏng 0,25 m và khai báo khối cầu thang để đi lên êm.
# Ghi Core/MapDataBlackout.cs và chép GLB sang models/map-blackout.glb.
import json, math, os, shutil, sys

SRC, PROJ = sys.argv[1], sys.argv[2]
L = json.load(open(os.path.join(SRC, 'Extras', 'Layout.json'), encoding='utf-8'))
P = L['points']; B = L['boxes']
COLL = ('Walls_', 'Floor_', 'Cover_', 'Rail_', 'Ramp_', 'Proxy_', 'Roof_')
STEP = 0.25; FLOOR = 6.0; CEIL = 12.0

def G(p): return [float(p[0]), float(p[2]), float(-p[1])]  # Blender -> game

boxes, stairs = [], []
def add(x0, z0, x1, z1, y0, y1):
    if x1 - x0 > 0.01 and z1 - z0 > 0.01 and y1 - y0 > 0.01: boxes.append([x0, z0, x1, z1, y0, y1])

for grp, lst in B.items():
    if not grp.startswith(COLL): continue
    for bx, by, bz, sx, sy, sz, rx in lst:
        if abs(rx) < 1e-4:
            y0, y1 = bz - sz / 2, bz + sz / 2
            # lan can ban công (thanh mảnh ở 1 m) kéo xuống tới sàn để không chui qua / rơi xuống sảnh
            if grp.startswith('Rail_') and y0 > FLOOR + 0.3 and y0 < FLOOR + 1.4: y0 = FLOOR
            add(bx - sx / 2, -by - sy / 2, bx + sx / 2, -by + sy / 2, y0, y1); continue
        if not grp.startswith('Ramp_'): continue  # tay vịn nghiêng dọc dốc: chỉ để nhìn
        # hình chữ nhật (sy x sz) xoay rx quanh trục x, trong mặt phẳng (y, z) của Blender
        c, s = math.cos(rx), math.sin(rx)
        pts = [(by + u * c - v * s, bz + u * s + v * c) for u in (-sy / 2, sy / 2) for v in (-sz / 2, sz / 2)]
        ya, yb = min(p[0] for p in pts), max(p[0] for p in pts)
        n = max(1, int(math.ceil((yb - ya) / STEP)))
        top_of = lambda y: bz + (y - by) * math.tan(rx) + sz / 2 / c
        tops = []
        for k in range(n):
            y_a, y_b = ya + (yb - ya) * k / n, ya + (yb - ya) * (k + 1) / n
            t = max(top_of(y_a), top_of(y_b)); t = min(max(t, 0.0), FLOOR)
            tops.append(t); add(bx - sx / 2, -y_b, bx + sx / 2, -y_a, t - 0.4, t)
        # khối cầu thang: x0, z0, x1, z1, đỉnh, hướng đi lên theo z (game)
        hi_end = -ya if top_of(ya) > top_of(yb) else -yb
        lo_end = -yb if hi_end == -ya else -ya
        stairs.append([bx - sx / 2, -yb, bx + sx / 2, -ya, FLOOR, 1.0 if hi_end > lo_end else -1.0])

x0 = min(b[0] for b in boxes); x1 = max(b[2] for b in boxes); z0 = min(b[1] for b in boxes); z1 = max(b[3] for b in boxes)
W, D = math.ceil(x1 - x0) + 1, math.ceil(z1 - z0) + 1; cx, cz = (x0 + x1) / 2, (z0 + z1) / 2

monkey = [v for i in range(9) for v in G(P['Spawn%d' % i])]
monster = G(P['Beast'])
# trạm: tâm máy (Station) ở cao độ chỗ đứng sửa (Work); khỉ đứng trong 1,9 m là sửa được
tasks = []
for i in range(6):
    st, wk = G(P['Station%d' % i]), G(P['Work%d' % i]); tasks += [st[0], wk[1] - 0.04, st[2]]
# cổng: giữa khung cửa ở mép map, hướng ra ngoài theo Finish
exits = []
for i in range(2):
    g, f = G(P['Gate%d' % i]), G(P['Finish%d' % i]); dx = f[0] - g[0]
    exits += [g[0], g[2], 1.0 if dx > 0 else -1.0, 0.0, 3.0]
# tủ trốn: tâm tủ trên sàn, mặt tủ quay về điểm Return
lockers = []
for i in range(12):
    h, r = G(P['Hide%d' % i]), G(P['Return%d' % i])
    lockers += [h[0], r[1] - 0.04, h[2], math.atan2(r[0] - h[0], r[2] - h[2])]
# ô đỏ lối tắt của quái: Lift (sảnh dưới) -> Out (sàn trên)
lifts = []
for i in range(2): lifts += G(P['Lift%d' % i]) + G(P['Out%d' % i])

print('hộp', len(boxes), 'bậc dốc', len(stairs), 'W', W, 'D', D, 'tâm', round(cx, 2), round(cz, 2))
shutil.copyfile(os.path.join(SRC, 'Extras', 'Blackout.glb'), os.path.join(PROJ, 'Assets', 'StreamingAssets', 'models', 'map-blackout.glb'))
F = lambda a: ', '.join('%.3ff' % v for v in (x for r in a for x in (r if isinstance(r, list) else [r])))
out = f'''// Tự sinh bởi Tools/tao_map_moi/tao_map_blackout.py (bản 43: Blackout cho chế độ Trốn thoát). Đừng sửa tay.
namespace TDM.Core
{{
    public static partial class MapData
    {{
        public static readonly Def BlackoutDef =
            new Def {{ id = "blackout", name = "Mất Điện", nameEn = "Blackout", theme = "l0", W = {W:.1f}f, D = {D:.1f}f, cx = {cx:.2f}f, cz = {cz:.2f}f, ceil = {CEIL:.2f}f, top = {CEIL:.2f}f, floor = {FLOOR:.2f}f,
                own = true, release = 18, time = 330, repair = 7,
                boxes = new float[] {{ {F(boxes)} }},
                ceils = new float[] {{  }},
                monkey = new float[] {{ {F(monkey)} }}, monster = new float[] {{ {F(monster)} }},
                tasks = new float[] {{ {F(tasks)} }}, exits = new float[] {{ {F(exits)} }},
                stairs = new float[] {{ {F(stairs)} }},
                lockers = new float[] {{ {F(lockers)} }},
                lifts = new float[] {{ {F(lifts)} }} }};
    }}
}}
'''
path = os.path.join(PROJ, 'Assets', 'TheDeadlyMonkey', 'Core', 'MapDataBlackout.cs')
open(path, 'w', encoding='utf-8').write(out); print('đã ghi', path)
