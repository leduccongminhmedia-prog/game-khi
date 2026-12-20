# Bản 36: sinh Core/MapData.cs (va chạm, trần, điểm xuất phát, trạm, lối ra) cho các map mới từ gói map bạn gửi
# và chép mô hình vào StreamingAssets/models/map-<id>.glb.
# Chạy: python3 tao_map.py <thư mục đã giải nén các gói> <thư mục project TheDeadlyMonkey>
# Toạ độ JSON của gói: mét từ góc tây bắc, x sang đông, y xuống nam, z lên cao. Toạ độ game = toạ độ GLB = (x - W/2, z, y - D/2).
import json, os, shutil, sys, numpy as np
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from glbmini import Glb

SRC, PROJ = sys.argv[1], sys.argv[2]
MAPS = [
    # id, tên, tên tiếng Anh, glb, layout json, giao diện ánh sáng
    dict(id='relay', name='Trạm Relay', en='Relay', glb='Relay-Pack/Relay.glb', lay='Relay-Pack/Relay.json', theme='l0'),
    dict(id='loop', name='Vòng Lặp', en='Loop', glb='V2-Pack/Loop-V2.glb', lay='V2-Pack/Loop-V2.json', theme='l0'),
    dict(id='xmas', name='Vòng Lặp Giáng Sinh', en='Xmas Loop', glb='V2-Pack/Xmas-V2.glb', lay='V2-Pack/Xmas-V2.json', theme='xmas'),
    dict(id='noel', name='Noël', en='Noel', glb='Pack/Noel.glb', lay='Pack/Layout.json', theme='xmas'),
    dict(id='vault', name='Sau Giờ Đóng Cửa', en='After Closing', glb='Closing/Vault.glb', lay='Closing/Layout.json', mk='Closing/Markers.json', theme='l0'),
]
G = 0.5  # ô lưới kiểm tra chỗ trống

def build(m):
    L = json.load(open(os.path.join(SRC, m['lay']))); W, D, H = float(L['W']), float(L['D']), float(L['H'])
    g = Glb(os.path.join(SRC, m['glb']))
    gx = lambda x: x - W / 2; gz = lambda y: y - D / 2
    boxes = []  # x0, z0, x1, z1, y0, y1 (toạ độ game)
    def add(x0, z0, x1, z1, y0, y1):
        if x1 - x0 > 0.01 and z1 - z0 > 0.01 and y1 - y0 > 0.01: boxes.append([x0, z0, x1, z1, y0, y1])
    cols = [i for i, nd in enumerate(g.j['nodes']) if nd.get('name', '').startswith('COL_')]
    if cols:
        # map có hộp va chạm riêng (After Closing): hộp thẳng giữ nguyên, mặt dốc cầu thang đổi thành bậc
        cube = np.array([[x, y, z, 1] for x in (-.5, .5) for y in (-.5, .5) for z in (-.5, .5)])
        for i in cols:
            Wm = g.world[i]; c = (cube @ Wm.T)[:, :3]; nd = g.j['nodes'][i]
            if 'rotation' not in nd: add(c[:, 0].min(), c[:, 2].min(), c[:, 0].max(), c[:, 2].max(), c[:, 1].min(), c[:, 1].max()); continue
            if min(nd['scale'][0], nd['scale'][2]) < 0.2: continue  # tay vịn nghiêng: bỏ
            top = (np.array([[x, .5, z, 1] for x in (-.5, .5) for z in (-.5, .5)]) @ Wm.T)[:, :3]
            k = np.polyfit(top[:, 2], top[:, 1], 1); z0, z1 = top[:, 2].min(), top[:, 2].max(); n = 26
            for s in range(n):
                a, b = z0 + (z1 - z0) * s / n, z0 + (z1 - z0) * (s + 1) / n; y = max(np.polyval(k, a), np.polyval(k, b))
                add(top[:, 0].min(), a, top[:, 0].max(), b, max(0, y - 0.3), y)
    else:
        for b in L['blocks']:
            if str(b[6]).startswith('Exit_') or b[6] == 'Cage_Gate_BREAK': continue  # cửa thoát / cửa lồng: lối đi (cổng game tự dựng)
            add(gx(b[0]), gz(b[1]), gx(b[2]), gz(b[3]), b[4], b[5])
    for d in L.get('decks', []): add(gx(d[0]), gz(d[1]), gx(d[2]), gz(d[3]), d[4] - 0.3, d[4])
    for s in L.get('stairs', []):
        x0, yf, wd, ln, dr, h = s; n = max(8, int(round(h / 0.18)))
        for i in range(n):
            a, b = yf + dr * ln * i / n, yf + dr * ln * (i + 1) / n; top = h * (i + 1) / n
            add(gx(x0), gz(min(a, b)), gx(x0 + wd), gz(max(a, b)), max(0, top - 0.3), top)
    B = np.array(boxes, dtype=float)
    # ---- trần: độ cao cao nhất của mô hình trong từng ô 1 m (đại sảnh, gác cao hơn trần 4,2 m)
    P = g.positions(lambda nm: nm.startswith('COL_'))
    nx, nz = int(np.ceil(W)), int(np.ceil(D)); hm = np.full((nx, nz), 0.0)
    ix = np.floor(P[:, 0] + W / 2).astype(int); iz = np.floor(P[:, 2] + D / 2).astype(int); ok = (ix >= 0) & (ix < nx) & (iz >= 0) & (iz < nz)
    np.maximum.at(hm, (ix[ok], iz[ok]), P[ok, 1])
    hm = np.where(hm < H - 0.2, H, np.minimum(hm, 30)); hm = np.round(hm / 0.1) * 0.1
    ceils = []; used = np.zeros_like(hm, bool)
    for i in range(nx):
        for j in range(nz):
            if used[i, j]: continue
            h = hm[i, j]; j1 = j
            while j1 + 1 < nz and not used[i, j1 + 1] and hm[i, j1 + 1] == h: j1 += 1
            i1 = i
            while i1 + 1 < nx and all(not used[i1 + 1, k] and hm[i1 + 1, k] == h for k in range(j, j1 + 1)): i1 += 1
            used[i:i1 + 1, j:j1 + 1] = True; ceils.append([i - W / 2, j - D / 2, i1 + 1 - W / 2, j1 + 1 - D / 2, h, h + 0.4])
    top = float(hm.max())
    # ---- lưới chỗ trống dưới sàn (vật cản thấp hơn 1,2 m tính là chặn)
    ox, oz = -W / 2, -D / 2; NX, NZ = int(W / G), int(D / G); occ = np.zeros((NX, NZ), bool)
    for b in boxes:
        if b[4] < 1.2 and b[5] > 0.15:
            a0, a1 = int(np.floor((b[0] - ox) / G)), int(np.ceil((b[2] - ox) / G)); c0, c1 = int(np.floor((b[1] - oz) / G)), int(np.ceil((b[3] - oz) / G))
            occ[max(0, a0):max(0, a1), max(0, c0):max(0, c1)] = True
    occ[0, :] = occ[-1, :] = occ[:, 0] = occ[:, -1] = True
    def free(x, z, r=0.6):
        a0, a1 = int((x - r - ox) / G), int((x + r - ox) / G) + 1; c0, c1 = int((z - r - oz) / G), int((z + r - oz) / G) + 1
        if a0 < 0 or c0 < 0 or a1 > NX or c1 > NZ: return False
        return not occ[a0:a1, c0:c1].any()
    def nudge(x, z, r=0.6, far=5):
        best = None
        for dx in np.arange(-far, far + 0.01, 0.25):
            for dz in np.arange(-far, far + 0.01, 0.25):
                d = dx * dx + dz * dz
                if (best is None or d < best[0]) and free(x + dx, z + dz, r): best = (d, x + dx, z + dz)
        return (best[1], best[2]) if best else (x, z)
    mk = json.load(open(os.path.join(SRC, m['mk']))) if m.get('mk') else {}
    # ---- khỉ con xuất phát
    if 'spawn' in L: start = (gx(L['spawn'][0][0]), gz(L['spawn'][0][1]))
    elif 'Runner_01' in mk: start = (gx(mk['Runner_01'][0]), gz(mk['Runner_01'][1]))
    else: start = (gx(L['routes'][0][0]), gz(L['routes'][0][1]))
    start = nudge(*start, r=1.0)
    monkey = []
    for rad in (0, 1.4, 2.6, 3.8, 5):
        for k in range(max(1, int(rad * 2.6))):
            a = k / max(1, int(rad * 2.6)) * 6.2832; x, z = start[0] + np.cos(a) * rad, start[1] + np.sin(a) * rad
            if free(x, z, 0.55) and all(np.hypot(x - p[0], z - p[2]) > 1.1 for p in monkey): monkey.append([x, 0.1, z])
            if len(monkey) >= 10: break
        if len(monkey) >= 10: break
    # ---- quái xuất phát
    if 'cage' in L: mon = (gx(L['cage']['spawn'][0]), gz(L['cage']['spawn'][1]))
    elif 'Hunter' in mk: mon = nudge(gx(mk['Hunter'][0]), gz(mk['Hunter'][1]), r=0.8)
    else:
        best = None
        for a in range(4, NX - 4, 4):
            for c in range(4, NZ - 4, 4):
                x, z = ox + (a + .5) * G, oz + (c + .5) * G
                if hm[int(x + W / 2), int(z + D / 2)] > H + 0.5: continue  # không đặt trong đại sảnh
                d = np.hypot(x - start[0], z - start[1])
                if (best is None or d > best[0]) and free(x, z, 1.4): best = (d, x, z)
        mon = (best[1], best[2])
    # ---- trạm sửa điện (panels của gói); thiếu thì game tự rải thêm
    tasks = []
    for p in L.get('panels', []):
        pt = p['point'] if isinstance(p, dict) else p
        x, z = nudge(gx(pt[0]), gz(pt[1]), r=0.6); tasks.append([x, 0, z])
    # ---- lối ra: điểm trên tường bao + hướng ra ngoài; cổng đặt lùi vào trong 2,6 m (chạm điểm sát tường là thoát)
    faces = []
    if 'exits' in L:
        for e in L['exits']:
            x, y = e['point'][:2]; o = (-1, 0) if x < W / 2 else (1, 0); faces.append((0.0 if o[0] < 0 else W, y, o))
    elif 'exit' in L:
        x, y = L['exit']; faces.append((x, 0.0, (0, -1)))
    def face_ok(fx, fy, o):
        n = (-o[0], -o[1]); t = (-n[1], n[0])
        for s in np.arange(1.0, 4.2, 0.4):
            for u in (-1.4, 0, 1.4):
                if not free(gx(fx + n[0] * s + t[0] * u), gz(fy + n[1] * s + t[1] * u), 0.3): return False
        return True
    if len(faces) < 2:
        cand = []
        for v in np.arange(8, W - 8, 2): cand += [(v, 0.0, (0, -1)), (v, D, (0, 1))]
        for v in np.arange(8, D - 8, 2): cand += [(0.0, v, (-1, 0)), (W, v, (1, 0))]
        cand = [c for c in cand if face_ok(*c)]
        sx, sy = start[0] + W / 2, start[1] + D / 2
        while len(faces) < 2 and cand:
            mx, my = mon[0] + W / 2, mon[1] + D / 2
            sc = lambda c: min([np.hypot(c[0] - sx, c[1] - sy), np.hypot(c[0] - mx, c[1] - my) * 1.5] + [np.hypot(c[0] - f[0], c[1] - f[1]) * 1.2 for f in faces])
            c = max(cand, key=sc); faces.append(c); cand.remove(c)
    exits = []
    for fx, fy, o in faces:
        n = (-o[0], -o[1]); t = (-n[1], n[0]); px, py = fx + n[0] * 2.6, fy + n[1] * 2.6
        # bề rộng cổng: vừa khoảng trống hai bên (tối đa 8 m)
        half = 0.5
        while half < 4 and free(gx(px + t[0] * (half + 0.3)), gz(py + t[1] * (half + 0.3)), 0.2) and free(gx(px - t[0] * (half + 0.3)), gz(py - t[1] * (half + 0.3)), 0.2): half += 0.25
        exits.append([float(gx(px)), float(gz(py)), o[0], o[1], max(2.2, 2 * half)])
        # tường chặn sau chỗ hở (Relay có khe cửa trên tường bao)
        bx, bz = gx(fx + o[0] * 0.8), gz(fy + o[1] * 0.8)
        add(bx - (0.5 if o[0] else 4), bz - (0.5 if o[1] else 4), bx + (0.5 if o[0] else 4), bz + (0.5 if o[1] else 4), 0, H)
    add(-W / 2 - 3, -D / 2 - 3, W / 2 + 3, D / 2 + 3, -1, 0)  # sàn
    for (a, b, c, d) in [(-W / 2 - 3, -D / 2 - 3, -W / 2 - 0.3, D / 2 + 3), (W / 2 + 0.3, -D / 2 - 3, W / 2 + 3, D / 2 + 3), (-W / 2, -D / 2 - 3, W / 2, -D / 2 - 0.3), (-W / 2, D / 2 + 0.3, W / 2, D / 2 + 3)]:
        add(a, b, c, d, 0, top + 0.5)  # tường bao ngoài (chặn rơi ra ngoài)
    return dict(W=W, D=D, H=H, top=top, boxes=boxes, ceils=ceils, monkey=monkey, monster=[mon[0], 0.1, mon[1]], tasks=tasks, exits=exits)

def arr(v, k=2): return 'new float[] { ' + ', '.join(f'{x:.{k}f}f' for x in v) + ' }'
out = ['// Tự sinh bởi Tools/tao_map_moi/tao_map.py từ các gói map (Relay, Loop V2, Xmas V2, Noël, After Closing). Đừng sửa tay.',
       'namespace TDM.Core', '{', '    public static partial class MapData', '    {', '        public static readonly Def[] All =', '        {']
models = os.path.join(PROJ, 'Assets', 'StreamingAssets', 'models')
for m in MAPS:
    r = build(m); flat = lambda rows: [x for row in rows for x in row]
    print(m['id'], 'hộp', len(r['boxes']), 'trần', len(r['ceils']), 'cao', r['top'], 'khỉ', len(r['monkey']), 'trạm', len(r['tasks']), 'lối ra', r['exits'])
    out.append(f'            new Def {{ id = "{m["id"]}", name = "{m["name"]}", nameEn = "{m["en"]}", theme = "{m["theme"]}", W = {r["W"]:.1f}f, D = {r["D"]:.1f}f, ceil = {r["H"]:.2f}f, top = {r["top"]:.2f}f,')
    out.append(f'                boxes = {arr(flat(r["boxes"]))},')
    out.append(f'                ceils = {arr(flat(r["ceils"]), 1)},')
    out.append(f'                monkey = {arr(flat(r["monkey"]))}, monster = {arr(r["monster"])},')
    out.append(f'                tasks = {arr(flat(r["tasks"]))}, exits = {arr(flat(r["exits"]))} }},')
    shutil.copyfile(os.path.join(SRC, m['glb']), os.path.join(models, 'map-' + m['id'] + '.glb'))
out += ['        };', '    }', '}', '']
open(os.path.join(PROJ, 'Assets', 'TheDeadlyMonkey', 'Core', 'MapData.cs'), 'w', encoding='utf-8').write('\n'.join(out))
