# Bản 42: map Undertow MAX (hồ ngập nước 54 x 252 m, nhảy đá 6 chặng tới đích) cho chế độ Vượt nước.
# Chạy: python3 tao_map_undertow.py <thư mục giải nén Undertow-MAX.zip> <thư mục project TheDeadlyMonkey>
# Va chạm chỉ gồm các node Pad_ (hộp đơn vị, xoay quanh trục đứng) và 4 vách + đáy hồ, như hướng dẫn của bạn thiết kế
# (biển, tàu, đồ trang trí không va chạm). Đá xoay được chia thành dải 0,25 m theo trục z để khít mép.
# Ghi Core/MapDataExtra.cs (map riêng của chế độ, không nằm trong danh sách map thường) và chép GLB sang models/map-undertow.glb.
import csv, math, os, shutil, sys, numpy as np
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import glbmini

SRC, PROJ = sys.argv[1], sys.argv[2]
g = glbmini.Glb(os.path.join(SRC, 'Undertow-MAX.glb')); J = g.j
names = {n.get('name', ''): i for i, n in enumerate(J['nodes'])}
STEP = 0.25
WATER = float(g.world[names['WaterLine']][1, 3])

def corners(i):
    W = g.world[i]; c = []
    for sx in (-0.5, 0.5):
        for sy in (-0.5, 0.5):
            for sz in (-0.5, 0.5): c.append((W @ np.array([sx, sy, sz, 1.0]))[:3])
    return np.array(c)

boxes = []
def add(x0, z0, x1, z1, y0, y1):
    if x1 - x0 > 0.01 and z1 - z0 > 0.01 and y1 - y0 > 0.01: boxes.append([x0, z0, x1, z1, y0, y1])

pads = {}
for nm, i in names.items():
    if not nm.startswith('Pad_'): continue
    C = corners(i); y0, y1 = C[:, 1].min(), C[:, 1].max()
    xz = C[:, [0, 2]]; W = g.world[i]; ax = W[:3, 0]; ang = math.atan2(ax[2], ax[0]) % (math.pi / 2)
    pads[nm[4:]] = dict(c=xz.mean(0), top=y1, lo=xz.min(0), hi=xz.max(0))
    if min(ang, math.pi / 2 - ang) < math.radians(2):  # gần thẳng trục: một hộp
        add(xz[:, 0].min(), xz[:, 1].min(), xz[:, 0].max(), xz[:, 1].max(), y0, y1); continue
    # đáy hình chữ nhật xoay: 4 góc (bỏ trùng theo y) -> đa giác lồi; cắt dải theo z
    P = np.unique(np.round(xz, 4), axis=0); cen = P.mean(0); P = P[np.argsort(np.arctan2(P[:, 1] - cen[1], P[:, 0] - cen[0]))]
    zmin, zmax = P[:, 1].min(), P[:, 1].max(); n = max(1, int(math.ceil((zmax - zmin) / STEP)))
    for k in range(n):
        za, zb = zmin + (zmax - zmin) * k / n, zmin + (zmax - zmin) * (k + 1) / n; zc = (za + zb) / 2
        xs = []
        for a in range(len(P)):
            p, q = P[a], P[(a + 1) % len(P)]
            if (p[1] - zc) * (q[1] - zc) <= 0 and abs(q[1] - p[1]) > 1e-6: xs.append(p[0] + (zc - p[1]) / (q[1] - p[1]) * (q[0] - p[0]))
        if len(xs) >= 2: add(min(xs), za, max(xs), zb, y0, y1)
npad = len(pads)
# vách: Wall.001 (sau xuất phát), Wall.002 (sau đích), Wall.003 / .004 (hai bên); đáy hồ (Wall, mặt trên −0,58)
for wn in ('Wall.001', 'Wall.002', 'Wall.003', 'Wall.004'):
    C = corners(names[wn]); add(C[:, 0].min(), C[:, 2].min(), C[:, 0].max(), C[:, 2].max(), C[:, 1].min(), C[:, 1].max())
Cb = corners(names['Wall']); FLOOR = float(Cb[:, 1].max())
add(-28.5, -248.5, 28.5, 8.5, FLOOR - 1.0, FLOOR)
x0 = min(b[0] for b in boxes); x1 = max(b[2] for b in boxes); z0 = min(b[1] for b in boxes); z1 = max(b[3] for b in boxes)
W, D = math.ceil(x1 - x0) + 1, math.ceil(z1 - z0) + 1; cx, cz = (x0 + x1) / 2, (z0 + z1) / 2
TOP = max(b[5] for b in boxes)

# điểm xuất phát: lưới trên bến CP0 quanh StartPoint; quái đứng dưới nước sau bến
sp = g.world[names['StartPoint']][:3, 3]; cp0 = pads['CP0']
monkey = []
for zz in (0.9, -0.9):
    for xx in (-4.5, -3.0, -1.5, 0.0, 1.5, 3.0, 4.5): monkey.append([sp[0] + xx, cp0['top'], sp[2] + zz])
monster = [0.0, FLOOR, cp0['hi'][1] + 2.2]
fl = g.world[names['FinishLine']][:3, 3]; cp6 = pads['CP6']
exits = [float(fl[0]), float(cp6['c'][1] + 0.4), 0.0, -1.0, float(cp6['hi'][0] - cp6['lo'][0])]

# tuyến: CSV theo thứ tự, mỗi nhánh (Easy / Risk) đi từ CP0 tới CP6; đổi bên ở bến
rows = list(csv.reader(open(os.path.join(SRC, 'Jump-Check.csv'), encoding='utf-8-sig')))[1:]
edges = {}
for r in rows: edges.setdefault(r[0], []).append((r[1], r[5]))
route, wet = [], []
for ri, key in enumerate(('Easy', 'Risk')):
    cur, path, seen = 'CP0', ['CP0'], {'CP0'}
    while cur != 'CP6':
        opts = [e for e in edges.get(cur, []) if e[0] not in seen]
        pick = [e for e in opts if key in e[0]] or [e for e in opts if e[0].startswith('CP')] or opts
        if not pick: raise SystemExit('tuyến ' + key + ' đứt ở ' + cur)
        nx, kind = pick[0]
        path.append(nx); seen.add(nx)
        if kind != 'Nhảy':  # đoạn nước bắt buộc lội: vùng ân hạn dài
            a, b = pads[cur], pads[nx]
            wet.append([min(a['lo'][0], b['lo'][0]) - 1.2, min(a['lo'][1], b['lo'][1]) - 1.2, max(a['hi'][0], b['hi'][0]) + 1.2, max(a['hi'][1], b['hi'][1]) + 1.2])
        cur = nx
    for k, nm in enumerate(path):
        p = pads[nm]; nxt = path[k + 1] if k + 1 < len(path) else None
        water = 1.0 if nxt and any(e[0] == nxt and e[1] != 'Nhảy' for e in edges.get(nm, [])) else 0.0
        route.append([float(p['c'][0]), float(p['top']), float(p['c'][1]), float(ri), water])
print('đá', npad, 'hộp', len(boxes), 'W', W, 'D', D, 'tâm', round(cx, 2), round(cz, 2), 'nước', WATER, 'đáy', FLOOR, 'đỉnh', round(TOP, 2), 'tuyến', len(route), 'vùng lội', len(wet))

shutil.copyfile(os.path.join(SRC, 'Undertow-MAX.glb'), os.path.join(PROJ, 'Assets', 'StreamingAssets', 'models', 'map-undertow.glb'))
F = lambda a: ', '.join('%.2ff' % v for v in np.asarray(a, float).ravel())
out = f'''// Tự sinh bởi Tools/tao_map_moi/tao_map_undertow.py (bản 42: Undertow MAX cho chế độ Vượt nước). Đừng sửa tay.
// Map riêng của chế độ: không nằm trong All (không hiện trong danh sách chọn map, không vào ngẫu nhiên).
namespace TDM.Core
{{
    public static partial class MapData
    {{
        public static readonly Def[] Extra =
        {{
            new Def {{ id = "undertow", name = "Undertow", nameEn = "Undertow", theme = "l0", W = {W:.1f}f, D = {D:.1f}f, cx = {cx:.2f}f, cz = {cz:.2f}f, ceil = {TOP + 6:.2f}f, top = {TOP + 6:.2f}f, floor = {cp6['top']:.2f}f,
                water = {WATER:.2f}f, lakeFloor = {FLOOR:.2f}f,
                boxes = new float[] {{ {F(boxes)} }},
                ceils = new float[] {{  }},
                monkey = new float[] {{ {F(monkey)} }}, monster = new float[] {{ {F(monster)} }},
                tasks = new float[] {{  }}, exits = new float[] {{ {F(exits)} }},
                wet = new float[] {{ {F(wet)} }},
                route = new float[] {{ {F(route)} }} }},
        }};
    }}
}}
'''
path = os.path.join(PROJ, 'Assets', 'TheDeadlyMonkey', 'Core', 'MapDataExtra.cs')
open(path, 'w', encoding='utf-8').write(out); print('đã ghi', path)
