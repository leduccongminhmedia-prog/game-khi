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
# bản 38: nâng trần. Phần dưới LIFT_A giữ nguyên (cửa, bàn ghế, tủ, bậc thang thấp); từ LIFT_A tới trần cũ H kéo giãn;
# trên trần cũ (đại sảnh, ban công, tầng trên) dời lên nguyên LIFT_D. Mô hình trong game dùng đúng hàm này (MapData.Def.Lift).
# bản 39: trần cao hơn nữa (4,2 m -> 6,8 m). Dải 0,3 m sát trần cũ (nẹp, khung trần, máng đèn) dời lên nguyên khối, không bị kéo dài;
# cầu thang nâng đều theo tỉ lệ (bậc đều nhau, không còn đoạn dốc đứng làm giật khi đi lên).
LIFT_A, LIFT_D, LIFT_TOP = 2.4, 2.6, 0.3
def lift(y, H):
    B = H - LIFT_TOP; y = np.asarray(y, dtype=float); k = (B + LIFT_D - LIFT_A) / (B - LIFT_A)
    return np.where(y <= LIFT_A, y, np.where(y <= B, LIFT_A + (y - LIFT_A) * k, y + LIFT_D))
def lift_lin(y, top, H):  # trong khối cầu thang: nâng theo tỉ lệ để bậc đều
    y = np.asarray(y, dtype=float); T = float(lift(top, H)); return np.where(y <= top, y * T / max(top, 1e-3), y + T - top)
ROOM_H, DOOR_W, DOOR_H = 6.0, 3.4, 4.2   # bản 39b: khu cao như trần map (6 m), cửa to 3,4 x 4,2 m
DOOR_CLEAR = 6.0   # khoảng trống sau cửa (không dựng vách chắn ngay trước mặt)
DEBUG = os.environ.get('TAO_MAP_DEBUG') == '1'

def build(m):
    L = json.load(open(os.path.join(SRC, m['lay']))); W, D, H = float(L['W']), float(L['D']), float(L['H'])
    g = Glb(os.path.join(SRC, m['glb']))
    gx = lambda x: x - W / 2; gz = lambda y: y - D / 2
    boxes = []  # x0, z0, x1, z1, y0, y1 (toạ độ game, đã nâng trần)
    def add(x0, z0, x1, z1, y0, y1, raw=False):
        if not raw: y0, y1 = float(lift(y0, H)), float(lift(y1, H))
        if x1 - x0 > 0.01 and z1 - z0 > 0.01 and y1 - y0 > 0.01: boxes.append([float(x0), float(z0), float(x1), float(z1), y0, y1])
    movers = []  # x0, z0, x1, z1, y0, y1, loại (đồ dời được: nhặt, ném, va vào là đổ)
    stairs = []  # bản 39: khối cầu thang x0, z0, x1, z1, đỉnh (chưa nâng), hướng đi lên theo z (+1/-1) - mô hình trong khối này nâng theo tỉ lệ
    walls = []   # bản 39: vách trong khu mới ở đầu cầu thang (để máy người chơi dựng hình): x0, z0, x1, z1, y0, y1
    def mover_kind(w, d, h):
        a, b = sorted((w, d))
        if b <= 1.2 and a >= 0.95 and 0.9 <= h <= 1.15: return 2           # thùng gỗ
        if b > 0.66 or h > 2.0 or h < 0.3: return -1                      # tủ, bàn, kệ: nặng, đứng yên
        if 0.55 <= a and h > 0.85 and h < 1.1: return 0                    # ghế
        if b <= 0.45 and h < 0.7: return 1                                 # thùng rác
        return 3 if h <= 1.2 else 4                                        # hộp, chậu cây / đèn cây, bình chữa cháy
    cols = [i for i, nd in enumerate(g.j['nodes']) if nd.get('name', '').startswith('COL_')]
    if cols:
        # map có hộp va chạm riêng (After Closing): hộp thẳng giữ nguyên, mặt dốc cầu thang đổi thành bậc
        cube = np.array([[x, y, z, 1] for x in (-.5, .5) for y in (-.5, .5) for z in (-.5, .5)])
        for i in cols:
            Wm = g.world[i]; c = (cube @ Wm.T)[:, :3]; nd = g.j['nodes'][i]
            if 'rotation' not in nd: add(c[:, 0].min(), c[:, 2].min(), c[:, 0].max(), c[:, 2].max(), c[:, 1].min(), c[:, 1].max()); continue
            if min(nd['scale'][0], nd['scale'][2]) < 0.2: continue  # tay vịn nghiêng: bỏ
            top = (np.array([[x, .5, z, 1] for x in (-.5, .5) for z in (-.5, .5)]) @ Wm.T)[:, :3]
            k = np.polyfit(top[:, 2], top[:, 1], 1); z0, z1 = top[:, 2].min(), top[:, 2].max(); n = 90
            ytop = float(max(np.polyval(k, z0), np.polyval(k, z1)))
            stairs.append([float(top[:, 0].min()), float(z0), float(top[:, 0].max()), float(z1), ytop, 1.0 if k[0] > 0 else -1.0])
            for s in range(n):
                a, b = z0 + (z1 - z0) * s / n, z0 + (z1 - z0) * (s + 1) / n; y = float(lift_lin(max(np.polyval(k, a), np.polyval(k, b)), ytop, H))
                add(top[:, 0].min(), a, top[:, 0].max(), b, max(0, y - 0.3), y, raw=True)
        # đồ đạc riêng từng node (PH_...): ghế, hộp, thùng rác, va li, thùng gỗ, bình chữa cháy thành đồ dời được;
        # bỏ hộp va chạm COL nằm gần trọn trong khối của đồ đó
        for i, nd in enumerate(g.j['nodes']):
            nm = nd.get('name', '')
            if 'mesh' not in nd or not nm.startswith('PH_') or not any(k in nm for k in ('chair', 'cardboard_box', 'trash_can', 'suitcase', 'wooden_crate', 'extinguisher')): continue
            Wm = g.world[i]; P = np.concatenate([g.acc(pr['attributes']['POSITION']) @ Wm[:3, :3].T + Wm[:3, 3] for pr in g.j['meshes'][nd['mesh']]['primitives']])
            lo, hi = P.min(0), P.max(0); w, d, h = hi[0] - lo[0], hi[2] - lo[2], hi[1] - lo[1]
            k = 0 if 'chair' in nm else 1 if 'trash' in nm else 2 if 'crate' in nm else 3
            if max(w, d) > 1.3 or h > 2.0: continue
            mv = [float(lo[0]), float(lo[2]), float(hi[0]), float(hi[2]), float(lift(lo[1], H)), float(lift(hi[1], H)), k]
            def inside(b, m=mv):
                ix = max(0, min(b[2], m[2] + 0.05) - max(b[0], m[0] - 0.05)); iz = max(0, min(b[3], m[3] + 0.05) - max(b[1], m[1] - 0.05)); iy = max(0, min(b[5], m[5] + 0.05) - max(b[4], m[4] - 0.05))
                v = (b[2] - b[0]) * (b[3] - b[1]) * (b[5] - b[4]); return v > 0 and ix * iz * iy > 0.6 * v
            boxes[:] = [b for b in boxes if not inside(b)]; movers.append(mv)
    else:
        for b in L['blocks']:
            if str(b[6]).startswith('Exit_') or b[6] == 'Cage_Gate_BREAK': continue  # cửa thoát / cửa lồng: lối đi (cổng game tự dựng)
            if str(b[6]).startswith('prop'):
                k = mover_kind(b[2] - b[0], b[3] - b[1], b[5] - b[4])
                if k >= 0: movers.append([gx(b[0]), gz(b[1]), gx(b[2]), gz(b[3]), float(lift(b[4], H)), float(lift(b[5], H)), k]); continue
            add(gx(b[0]), gz(b[1]), gx(b[2]), gz(b[3]), b[4], b[5])
    for d in L.get('decks', []): add(gx(d[0]), gz(d[1]), gx(d[2]), gz(d[3]), d[4] - 0.3, d[4])
    for s in L.get('stairs', []):
        x0, yf, wd, ln, dr, h = s; T = float(lift(h, H)); n = max(8, int(round(T / 0.1)))  # bậc va chạm thấp, đều: đi lên êm
        stairs.append([gx(x0), gz(min(yf, yf + dr * ln)), gx(x0 + wd), gz(max(yf, yf + dr * ln)), float(h), float(np.sign(dr))])
        for i in range(n):
            a, b = yf + dr * ln * i / n, yf + dr * ln * (i + 1) / n; top = T * (i + 1) / n
            add(gx(x0), gz(min(a, b)), gx(x0 + wd), gz(max(a, b)), max(0, top - 0.3), top, raw=True)
    B = np.array(boxes, dtype=float)
    # ---- trần: độ cao cao nhất của mô hình trong từng ô 1 m (đại sảnh, gác cao hơn trần 4,2 m)
    P = g.positions(lambda nm: nm.startswith('COL_'))
    nx, nz = int(np.ceil(W)), int(np.ceil(D)); hm = np.full((nx, nz), 0.0)
    ix = np.floor(P[:, 0] + W / 2).astype(int); iz = np.floor(P[:, 2] + D / 2).astype(int); ok = (ix >= 0) & (ix < nx) & (iz >= 0) & (iz < nz)
    np.maximum.at(hm, (ix[ok], iz[ok]), P[ok, 1])
    hm = np.where(hm < H - 0.2, H, np.minimum(hm, 30)); hm = np.round(lift(hm, H) / 0.1) * 0.1; HN = H + LIFT_D
    # bản 39: trên khối cầu thang không có trần thấp (trước có tấm trần ở độ cao tay vịn chặn đầu khi đi lên giữa chừng)
    for st in stairs:
        i0_, i1_ = int(np.floor(st[0] - 0.6 + W / 2)), int(np.ceil(st[2] + 0.6 + W / 2)); j0_, j1_ = int(np.floor(st[1] - 0.6 + D / 2)), int(np.ceil(st[3] + 0.6 + D / 2))
        sl = hm[max(0, i0_):i1_, max(0, j0_):j1_]; sl[...] = np.maximum(sl, np.round((float(lift(st[4], H)) + 3.0) / 0.1) * 0.1)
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
                if hm[int(x + W / 2), int(z + D / 2)] > HN + 0.5: continue  # không đặt trong đại sảnh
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
    # ---- bản 38: cửa ở đầu cầu thang dẫn vào một phòng mới (nằm trên trần các phòng dưới, cùng độ cao ban công)
    tops = []  # (x, z, cao độ sàn ban công (đã nâng), hướng đi lên dx, dz)
    def deck_h(x, z, dflt):
        best = None
        for d in L.get('decks', []):
            if gx(d[0]) - 0.3 <= x <= gx(d[2]) + 0.3 and gz(d[1]) - 0.3 <= z <= gz(d[3]) + 0.3: best = d[4] if best is None else max(best, d[4])
        return float(lift(best if best is not None else dflt, H))
    for st in L.get('stairs', []):
        x0, yf, wd, ln, dr, h = st; x, z = gx(x0 + wd / 2), gz(yf + dr * ln)
        tops.append((x, z, deck_h(x, z + dr * 0.5, h), 0, int(np.sign(dr))))
    for i, nd in enumerate(g.j['nodes'] if not L.get('stairs') else []):
        if not nd.get('name', '').startswith('Stair') or 'mesh' not in nd: continue
        Wm = g.world[i]; P = np.concatenate([g.acc(pr['attributes']['POSITION']) @ Wm[:3, :3].T + Wm[:3, 3] for pr in g.j['meshes'][nd['mesh']]['primitives']])
        hi = P[P[:, 1] > P[:, 1].max() - 0.05].mean(0); lo = P[P[:, 1] < 0.05].mean(0); dv = hi - lo
        ax = (int(np.sign(dv[0])), 0) if abs(dv[0]) > abs(dv[2]) else (0, int(np.sign(dv[2])))
        tops.append((float(hi[0]), float(hi[2]), deck_h(hi[0] + ax[0] * 0.5, hi[2] + ax[1] * 0.5, 4.2), ax[0], ax[1]))
    rooms = []; rooms_boxes = []; room_leaves = []; rng = np.random.default_rng(39)
    def hits(b, lo, hi):
        return b[0] < hi[0] and b[2] > lo[0] and b[1] < hi[1] and b[3] > lo[1] and b[4] < hi[2] and b[5] > lo[2]
    def sub(b, lo, hi):  # b trừ khối [lo, hi] -> các mảnh còn lại
        out = []; b = list(b)
        for ax in range(3):
            i0, i1 = (0, 2) if ax == 0 else (1, 3) if ax == 1 else (4, 5)
            if b[i0] < lo[ax]: p = list(b); p[i1] = lo[ax]; out.append(p); b[i0] = lo[ax]
            if b[i1] > hi[ax]: p = list(b); p[i0] = hi[ax]; out.append(p); b[i1] = hi[ax]
        return [p for p in out if p[2] - p[0] > 0.01 and p[3] - p[1] > 0.01 and p[5] - p[4] > 0.01]
    for (tx, tz, hd, dx, dz) in tops:
        A = 0 if dx else 1  # trục đi vào phòng: 0 = x, 1 = z
        sg = dx if dx else dz
        along = lambda b, s0: (b[0], b[2]) if A == 0 else (b[1], b[3])
        wall = None
        for k in range(160):
            s0 = k * 0.05; px, pz = tx + dx * s0, tz + dz * s0
            for bi, b in enumerate(boxes):
                if b[0] <= px <= b[2] and b[1] <= pz <= b[3] and b[4] <= hd + 0.3 and b[5] >= hd + DOOR_H + 0.2: wall = b; break
            if wall: break
        if not wall: print('  cầu thang', (round(tx, 1), round(tz, 1)), 'không thấy tường sau ban công'); continue
        a0, a1 = along(wall, 0)
        if a1 - a0 > 0.8: print('  tường quá dày', a1 - a0); continue
        far = a1 if sg > 0 else a0; near = a0 if sg > 0 else a1
        c = tz if A == 0 else tx  # toạ độ ngang của cửa
        l0, l1 = (wall[1], wall[3]) if A == 0 else (wall[0], wall[2])
        done = False
        # bản 39: sau cửa là cả một khu (nhiều phòng, hành lang, vách có lối đi) chứ không phải một căn phòng trống
        for depth, width in ((24, 28), (20, 24), (16, 20), (13, 16), (10, 13), (8, 10)):
            for shift in (0, 2, -2, 4, -4, 6, -6, 9, -9):
                q0, q1 = c + shift - width / 2, c + shift + width / 2
                q0, q1 = max(q0, l0 + 0.3), min(q1, l1 - 0.3)
                if q1 - q0 < 7 or q0 > c - DOOR_W / 2 - 0.4 or q1 < c + DOOR_W / 2 + 0.4: continue
                r0, r1 = (far, far + depth) if sg > 0 else (far - depth, far)
                if A == 0: lo, hi = (r0 - 0.3, q0 - 0.3, hd - 0.35), (r1 + 0.3, q1 + 0.3, hd + ROOM_H + 0.35)
                else: lo, hi = (q0 - 0.3, r0 - 0.3, hd - 0.35), (q1 + 0.3, r1 + 0.3, hd + ROOM_H + 0.35)
                lo2, hi2 = list(lo), list(hi)
                if sg > 0: lo2[A] = far + 0.02
                else: hi2[A] = far - 0.02
                ilo, ihi = list(lo2), list(hi2)
                if sg > 0: ilo[A] = far + 1.2
                else: ihi[A] = far - 1.2
                ia0, ia1 = int(np.floor(ilo[0] + 0.3 + W / 2)), int(np.ceil(ihi[0] - 0.3 + W / 2)); ib0, ib1 = int(np.floor(ilo[1] + 0.3 + D / 2)), int(np.ceil(ihi[1] - 0.3 + D / 2))
                if ia0 < 0 or ib0 < 0 or ia1 > hm.shape[0] or ib1 > hm.shape[1] or hm[ia0:ia1, ib0:ib1].max() > HN + 0.6: continue
                if any(hits(b, lo2, hi2) and b[5] > hd - 0.2 for b in boxes) or lo[0] < -W / 2 + 1 or hi[0] > W / 2 - 1 or lo[1] < -D / 2 + 1 or hi[1] > D / 2 - 1: continue
                if any(hits(b, lo2, hi2) for b in rooms_boxes): continue
                # khoét cửa qua tường ban công
                if A == 0: dlo, dhi = (min(near, far) - 0.05, c - DOOR_W / 2, hd - 0.05), (max(near, far) + 0.05, c + DOOR_W / 2, hd + DOOR_H)
                else: dlo, dhi = (c - DOOR_W / 2, min(near, far) - 0.05, hd - 0.05), (c + DOOR_W / 2, max(near, far) + 0.05, hd + DOOR_H)
                nb = []
                for b in boxes: nb += sub(b, dlo, dhi) if hits(b, dlo, dhi) else [b]
                boxes[:] = nb
                # sàn, trần, 3 vách bao của khu (toạ độ đã nâng)
                def R(a0_, a1_, b0_, b1_, y0, y1, keep=False):
                    if A == 0: add(a0_, b0_, a1_, b1_, y0, y1, raw=True); bx_ = [a0_, b0_, a1_, b1_, y0, y1]
                    else: add(b0_, a0_, b1_, a1_, y0, y1, raw=True); bx_ = [b0_, a0_, b1_, a1_, y0, y1]
                    if keep: walls.append([float(v) for v in bx_])
                R(r0, r1, q0, q1, hd - 0.3, hd); R(r0, r1, q0, q1, hd + ROOM_H, hd + ROOM_H + 0.3)
                R(r0, r1, q0 - 0.25, q0, hd, hd + ROOM_H); R(r0, r1, q1, q1 + 0.25, hd, hd + ROOM_H)
                back = r1 if sg > 0 else r0
                R(back, back + 0.25, q0 - 0.25, q1 + 0.25, hd, hd + ROOM_H) if sg > 0 else R(back - 0.25, back, q0 - 0.25, q1 + 0.25, hd, hd + ROOM_H)
                # vách trong: chia đôi dần (kiểu mê cung Backrooms), mỗi vách có lối đi rộng 2 m; chừa trống 3,5 m sau cửa
                U = lambda u: far + sg * u  # u: khoảng cách vào trong khu tính từ tường ban công
                def wall_u(u, v0, v1):   # vách ngang (song song tường ban công) tại u, từ v0 tới v1
                    a, b = sorted((U(u - 0.1), U(u + 0.1))); R(a, b, v0, v1, hd, hd + ROOM_H, keep=True)
                def wall_v(v, u0, u1):   # vách dọc tại v, từ u0 tới u1
                    a, b = sorted((U(u0), U(u1))); R(a, b, v - 0.1, v + 0.1, hd, hd + ROOM_H, keep=True)
                leaves = []
                def divide(u0, u1, v0, v1, lvl):
                    su, sv = u1 - u0, v1 - v0
                    if max(su, sv) < 7 or lvl > 4: leaves.append((u0, u1, v0, v1)); return
                    order = ['u', 'v'] if su >= sv else ['v', 'u']
                    for ax in order:
                        lo_, hi_ = (u0, u1) if ax == 'u' else (v0, v1)
                        if hi_ - lo_ < 6.5: continue
                        for _ in range(12):
                            t = float(rng.uniform(lo_ + 3, hi_ - 3))
                            if ax == 'u' and t < DOOR_CLEAR: continue
                            if ax == 'v' and u0 < DOOR_CLEAR and abs(t - c) < DOOR_W / 2 + 1.4: continue
                            break
                        else: continue
                        L_ = (v1 - v0) if ax == 'u' else (u1 - u0); nop = 2 if L_ > 11 else 1
                        cuts = sorted(float(rng.uniform(0.3 + k * L_ / nop, (k + 1) * L_ / nop - 2.3)) for k in range(nop))
                        segs = []; p0 = 0
                        for ct in cuts: segs.append((p0, ct)); p0 = ct + 2.0
                        segs.append((p0, L_))
                        for a_, b_ in segs:
                            if b_ - a_ < 0.05: continue
                            if ax == 'u': wall_u(t, v0 + a_, v0 + b_)
                            else: wall_v(t, u0 + a_, u0 + b_)
                        if ax == 'u': divide(u0, t - 0.1, v0, v1, lvl + 1); divide(t + 0.1, u1, v0, v1, lvl + 1)
                        else: divide(u0, u1, v0, t - 0.1, lvl + 1); divide(u0, u1, t + 0.1, v1, lvl + 1)
                        return
                    leaves.append((u0, u1, v0, v1))
                divide(0, depth, q0, q1, 0)
                x0r, z0r, x1r, z1r = (min(U(0), U(depth)), q0, max(U(0), U(depth)), q1) if A == 0 else (q0, min(U(0), U(depth)), q1, max(U(0), U(depth)))
                dcx, dcz = ((near + far) / 2, c) if A == 0 else (c, (near + far) / 2)
                rooms.append([x0r, z0r, x1r, z1r, hd, ROOM_H, dcx, dcz, A, sg, abs(far - near)])
                rooms_boxes.append([x0r - 0.5, z0r - 0.5, x1r + 0.5, z1r + 0.5, hd - 1, hd + ROOM_H + 1])
                room_leaves.append([(U(a_), U(b_), v0_, v1_, A, hd) for a_, b_, v0_, v1_ in leaves])
                print('  khu mới', [round(v, 2) for v in rooms[-1]], 'ô', len(leaves))
                done = True; break
            if done: break
        if not done: print('  cầu thang', (round(tx, 1), round(tz, 1)), 'không đủ chỗ dựng khu')
    # đồ dời được trong khu mới: chép hình ghế / hộp / thùng của map, 1-3 món mỗi ô
    tmpl = {}
    for i, m in enumerate(movers):
        if m[6] not in tmpl: tmpl[m[6]] = i
    for m in movers: m.append(-1)
    for lv in room_leaves:
        for (ua, ub, v0_, v1_, A_, hd_) in lv:
            u0_, u1_ = sorted((ua, ub))
            if u1_ - u0_ < 2.2 or v1_ - v0_ < 2.2: continue
            for _ in range(int(rng.integers(1, 4))):
                k = int(rng.choice([0, 0, 1, 2, 3])); 
                if k not in tmpl: continue
                t = movers[tmpl[k]]; w, d = t[2] - t[0], t[3] - t[1]
                u, v = float(rng.uniform(u0_ + 0.9, u1_ - 0.9)), float(rng.uniform(v0_ + 0.9, v1_ - 0.9))
                x, z = (u, v) if A_ == 0 else (v, u)
                if any(abs(x - (m[0] + m[2]) / 2) < 1.0 and abs(z - (m[1] + m[3]) / 2) < 1.0 and abs(m[4] - hd_) < 0.5 for m in movers): continue
                movers.append([x - w / 2, z - d / 2, x + w / 2, z + d / 2, hd_, hd_ + (t[5] - t[4]), k, tmpl[k]])
    add(-W / 2 - 3, -D / 2 - 3, W / 2 + 3, D / 2 + 3, -1, 0)  # sàn
    for (a, b, c, d) in [(-W / 2 - 3, -D / 2 - 3, -W / 2 - 0.3, D / 2 + 3), (W / 2 + 0.3, -D / 2 - 3, W / 2 + 3, D / 2 + 3), (-W / 2, -D / 2 - 3, W / 2, -D / 2 - 0.3), (-W / 2, D / 2 + 0.3, W / 2, D / 2 + 3)]:
        add(a, b, c, d, 0, top + 0.5, raw=True)  # tường bao ngoài (chặn rơi ra ngoài)
    if len(movers) > 400:  # bản 39: giữ hết đồ của map (trước chỉ 110, phần bị bỏ thành vật đứng yên đi xuyên qua)
        must = {i for i, m in enumerate(movers) if m[6] == 2 or m[7] >= 0} | {m[7] for m in movers if m[7] >= 0}
        rest = [i for i in range(len(movers)) if i not in must]
        pick = set(np.random.default_rng(7).permutation(rest)[:max(0, 400 - len(must))].tolist()) | must
        order = sorted(pick); remap = {o: n for n, o in enumerate(order)}
        movers[:] = [movers[o][:7] + [remap.get(movers[o][7], -1) if movers[o][7] >= 0 else -1] for o in order]
    return dict(W=W, D=D, H=HN, liftH=H - LIFT_TOP, rooms=rooms, stairs=stairs, walls=walls, movers=movers, top=top, boxes=boxes, ceils=ceils, monkey=monkey, monster=[mon[0], 0.1, mon[1]], tasks=tasks, exits=exits)

def arr(v, k=2): return 'new float[] { ' + ', '.join(f'{x:.{k}f}f' for x in v) + ' }'
out = ['// Tự sinh bởi Tools/tao_map_moi/tao_map.py từ các gói map (Relay, Loop V2, Xmas V2, Noël, After Closing). Đừng sửa tay.',
       'namespace TDM.Core', '{', '    public static partial class MapData', '    {', '        public static readonly Def[] All =', '        {']
models = os.path.join(PROJ, 'Assets', 'StreamingAssets', 'models')
for m in MAPS:
    r = build(m); flat = lambda rows: [x for row in rows for x in row]
    print(m['id'], 'đồ dời được', len(r['movers']), 'phòng', len(r['rooms']), 'hộp', len(r['boxes']), 'trần', len(r['ceils']), 'cao', r['top'], 'khỉ', len(r['monkey']), 'trạm', len(r['tasks']), 'lối ra', r['exits'])
    out.append(f'            new Def {{ id = "{m["id"]}", name = "{m["name"]}", nameEn = "{m["en"]}", theme = "{m["theme"]}", W = {r["W"]:.1f}f, D = {r["D"]:.1f}f, ceil = {r["H"]:.2f}f, top = {r["top"]:.2f}f,')
    out.append(f'                boxes = {arr(flat(r["boxes"]))},')
    out.append(f'                ceils = {arr(flat(r["ceils"]), 1)},')
    out.append(f'                monkey = {arr(flat(r["monkey"]))}, monster = {arr(r["monster"])},')
    out.append(f'                tasks = {arr(flat(r["tasks"]))}, exits = {arr(flat(r["exits"]))},')
    out.append(f'                liftA = {LIFT_A:.2f}f, liftH = {r["liftH"]:.2f}f, liftD = {LIFT_D:.2f}f, rooms = {arr(flat(r["rooms"]))},')
    out.append(f'                stairs = {arr(flat(r["stairs"]))}, walls = {arr(flat(r["walls"]))},')
    out.append(f'                movers = {arr(flat(r["movers"]))} }},')
    shutil.copyfile(os.path.join(SRC, m['glb']), os.path.join(models, 'map-' + m['id'] + '.glb'))
out += ['        };', '    }', '}', '']
open(os.path.join(PROJ, 'Assets', 'TheDeadlyMonkey', 'Core', 'MapData.cs'), 'w', encoding='utf-8').write('\n'.join(out))
