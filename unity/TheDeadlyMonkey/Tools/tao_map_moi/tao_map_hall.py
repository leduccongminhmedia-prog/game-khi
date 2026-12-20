# Bản 41: 4 map bạn tự sửa (Loop-Hall, Xmas-Hall, Noel-Hall, After-Closing-Hall): hội trường dưới (sàn 0 m), khu chơi chính ở trên
# (sàn +7,2 m, After Closing +4,65 m), cầu thang trong hội trường dẫn lên ban công. Trần đã cao sẵn trong mô hình nên KHÔNG nâng trần,
# KHÔNG dựng thêm khu sau cửa cầu thang (bản 38/39) cho 4 map này. Map Relay giữ nguyên như bản 39.
# Chạy: python3 tao_map_hall.py <thư mục có 4 thư mục đã giải nén> <thư mục project TheDeadlyMonkey>
# Mỗi thư mục chứa <Tên>.glb + <Tên>.json (+ Markers.json cho After Closing). Toạ độ JSON: mét từ góc tây bắc, x sang đông, y xuống nam,
# cao độ riêng; toạ độ game = toạ độ GLB = (x - W/2, cao, y - D/2).
import json, os, re, shutil, sys, numpy as np

SRC, PROJ = sys.argv[1], sys.argv[2]
MAPS = [
    dict(id='loop', name='Vòng Lặp', en='Loop', dir='Loop-Hall', file='Loop-Hall', theme='l0'),
    dict(id='xmas', name='Vòng Lặp Giáng Sinh', en='Xmas Loop', dir='Hall', file='Xmas-Hall', theme='xmas'),
    dict(id='noel', name='Noël', en='Noel', dir='Noel-Hall', file='Noel-Hall', theme='xmas'),
    dict(id='vault', name='Sau Giờ Đóng Cửa', en='After Closing', dir='After-Closing-Hall', file='After-Closing-Hall', mk='Markers.json', theme='l0'),
]
G = 0.5  # ô lưới kiểm tra chỗ trống

def mover_kind(w, d, h):
    a, b = sorted((w, d))
    if b <= 1.2 and a >= 0.95 and 0.9 <= h <= 1.15: return 2           # thùng gỗ
    if b > 0.66 or h > 2.0 or h < 0.3: return -1                      # tủ, bàn, kệ: nặng, đứng yên
    if 0.55 <= a and h > 0.85 and h < 1.1: return 0                    # ghế
    if b <= 0.45 and h < 0.7: return 1                                 # thùng rác
    return 3 if h <= 1.2 else 4                                        # hộp, chậu cây / đèn cây, bình chữa cháy

def build(m):
    base = os.path.join(SRC, m['dir'])
    L = json.load(open(os.path.join(base, m['file'] + '.json'), encoding='utf-8'))
    W, D, H = float(L['W']), float(L['D']), float(L['H']); F = float(L['mainFloor']); HC = float(L['hallCeiling'])
    gx = lambda x: x - W / 2; gz = lambda y: y - D / 2
    boxes, movers, stairs = [], [], []
    def add(x0, z0, x1, z1, y0, y1):
        if x1 - x0 > 0.01 and z1 - z0 > 0.01 and y1 - y0 > 0.01: boxes.append([float(x0), float(z0), float(x1), float(z1), float(y0), float(y1)])
    for b in L['blocks']:
        t = str(b[6])
        if t.startswith('Exit_') or t == 'Cage_Gate_BREAK': continue
        if t.startswith('prop'):
            k = mover_kind(b[2] - b[0], b[3] - b[1], b[5] - b[4])
            if k >= 0: movers.append([gx(b[0]), gz(b[1]), gx(b[2]), gz(b[3]), float(b[4]), float(b[5]), k, -1]); continue
        add(gx(b[0]), gz(b[1]), gx(b[2]), gz(b[3]), b[4], b[5])
    add(-W / 2 - 3, -D / 2 - 3, W / 2 + 3, D / 2 + 3, -1.0, 0.0)  # nền đất 0 m (sàn hội trường)
    # sàn khu chính: khối đặc từ 0 tới sàn (không có gầm rỗng dưới sàn để đồ hay người rơi vào)
    for d in L['mainDecks']: add(gx(d[0]), gz(d[1]), gx(d[2]), gz(d[3]), 0.0, d[4])
    # ban công, ngưỡng cửa quanh hội trường: tấm dày 0,3 m (dưới vẫn đi được)
    for d in L.get('decks', []): add(gx(d[0]), gz(d[1]), gx(d[2]), gz(d[3]), d[4] - 0.3, d[4])
    # cầu thang: bậc va chạm thấp, đều (0,1 m) để đi lên êm; dưới bậc để trống (gầm thang)
    for s in L.get('stairs', []):
        x0, yf, wd, ln, dr, h = s; n = max(8, int(round(h / 0.1)))
        stairs.append([gx(x0), gz(min(yf, yf + dr * ln)), gx(x0 + wd), gz(max(yf, yf + dr * ln)), float(h), float(np.sign(dr))])
        for i in range(n):
            a, b = yf + dr * ln * i / n, yf + dr * ln * (i + 1) / n; top = h * (i + 1) / n
            add(gx(x0), gz(min(a, b)), gx(x0 + wd), gz(max(a, b)), max(0, top - 0.3), top)
    # ---- trần: khu chính F + H, hội trường hallCeiling
    nx, nz = int(np.ceil(W)), int(np.ceil(D)); hm = np.full((nx, nz), round(F + H, 1))
    for hl in L['halls']:
        hm[int(np.floor(hl[0])):int(np.ceil(hl[2])), int(np.floor(hl[1])):int(np.ceil(hl[3]))] = HC
    ceils = []; used = np.zeros_like(hm, bool)
    for i in range(nx):
        for j in range(nz):
            if used[i, j]: continue
            h = hm[i, j]; j1 = j
            while j1 + 1 < nz and not used[i, j1 + 1] and hm[i, j1 + 1] == h: j1 += 1
            i1 = i
            while i1 + 1 < nx and all(not used[i1 + 1, k] and hm[i1 + 1, k] == h for k in range(j, j1 + 1)): i1 += 1
            used[i:i1 + 1, j:j1 + 1] = True; ceils.append([i - W / 2, j - D / 2, i1 + 1 - W / 2, j1 + 1 - D / 2, float(h), float(h) + 0.4])
    top = float(hm.max())
    # ---- chỗ trống theo tầng: tầng chính (sàn F) và hội trường (sàn 0)
    ox, oz = -W / 2, -D / 2; NX, NZ = int(W / G), int(D / G)
    def grid(fl):
        occ = np.zeros((NX, NZ), bool)
        for b in boxes:
            if b[4] < fl + 1.2 and b[5] > fl + 0.15:
                a0, a1 = int(np.floor((b[0] - ox) / G)), int(np.ceil((b[2] - ox) / G)); c0, c1 = int(np.floor((b[1] - oz) / G)), int(np.ceil((b[3] - oz) / G))
                occ[max(0, a0):max(0, a1), max(0, c0):max(0, c1)] = True
        # phải đứng trên sàn của tầng đó
        floor = np.zeros((NX, NZ), bool)
        rects = [d for d in L['mainDecks'] + L.get('decks', []) if abs(d[4] - fl) < 0.2] if fl > 0.5 else L['halls']
        for d in rects:
            a0, a1 = int(np.ceil((gx(d[0]) - ox) / G)), int(np.floor((gx(d[2]) - ox) / G)); c0, c1 = int(np.ceil((gz(d[1]) - oz) / G)), int(np.floor((gz(d[3]) - oz) / G))
            floor[max(0, a0):max(0, a1), max(0, c0):max(0, c1)] = True
        occ |= ~floor; occ[0, :] = occ[-1, :] = occ[:, 0] = occ[:, -1] = True
        return occ
    OCC = {F: grid(F), 0.0: grid(0.0)}
    def free(x, z, r=0.6, fl=F):
        occ = OCC[fl]; a0, a1 = int((x - r - ox) / G), int((x + r - ox) / G) + 1; c0, c1 = int((z - r - oz) / G), int((z + r - oz) / G) + 1
        if a0 < 0 or c0 < 0 or a1 > NX or c1 > NZ: return False
        return not occ[a0:a1, c0:c1].any()
    def nudge(x, z, r=0.6, far=5, fl=F):
        best = None
        for dx in np.arange(-far, far + 0.01, 0.25):
            for dz in np.arange(-far, far + 0.01, 0.25):
                d = dx * dx + dz * dz
                if (best is None or d < best[0]) and free(x + dx, z + dz, r, fl): best = (d, x + dx, z + dz)
        return (best[1], best[2]) if best else (x, z)
    def lvl(z): return F if z > 0.5 else 0.0
    mk = json.load(open(os.path.join(base, m['mk']))) if m.get('mk') else {}
    # ---- khỉ con xuất phát (tầng chính)
    if 'Runner_01' in mk: sx, sz, sf = gx(mk['Runner_01'][0]), gz(mk['Runner_01'][1]), lvl(mk['Runner_01'][2])
    else:
        r0 = next((r for r in L.get('routes', []) if r[2] > 0.5), None)
        if r0: sx, sz, sf = gx(r0[0]), gz(r0[1]), F
        else:  # không có mốc: ô trống gần góc tây bắc của tầng chính
            sx, sz, sf = gx(W * 0.2), gz(D * 0.2), F
    start = nudge(sx, sz, r=1.0, far=12, fl=sf)
    monkey = []
    for rad in (0, 1.4, 2.6, 3.8, 5, 6.5):
        for k in range(max(1, int(rad * 2.6))):
            a = k / max(1, int(rad * 2.6)) * 6.2832; x, z = start[0] + np.cos(a) * rad, start[1] + np.sin(a) * rad
            if free(x, z, 0.55, sf) and all(np.hypot(x - p[0], z - p[2]) > 1.1 for p in monkey): monkey.append([x, sf + 0.1, z])
            if len(monkey) >= 10: break
        if len(monkey) >= 10: break
    # ---- quái xuất phát: mốc Hunter, không thì chỗ xa khỉ nhất trên tầng chính
    if 'Hunter' in mk:
        mf = lvl(mk['Hunter'][2]); mxz = nudge(gx(mk['Hunter'][0]), gz(mk['Hunter'][1]), r=0.8, fl=mf); mon = (mxz[0], mf, mxz[1])
    else:
        best = None
        for a in range(4, NX - 4, 4):
            for c in range(4, NZ - 4, 4):
                x, z = ox + (a + .5) * G, oz + (c + .5) * G
                d = np.hypot(x - start[0], z - start[1])
                if (best is None or d > best[0]) and free(x, z, 1.4, F): best = (d, x, z)
        mon = (best[1], F, best[2])
    # ---- trạm sửa điện (panels: x, y, cao, số); thiếu thì game tự rải thêm
    tasks = []
    for p in L.get('panels', []):
        fl = lvl(p[2]); x, z = nudge(gx(p[0]), gz(p[1]), r=0.6, fl=fl); tasks.append([x, fl, z])
    # ---- lối ra trên tường bao của tầng chính; cổng lùi vào trong 2,6 m
    faces = []
    if 'exit' in L:
        x, y = L['exit']; faces.append((x, 0.0, (0, -1)) if y < D / 2 else (x, D, (0, 1)))
    def face_ok(fx, fy, o):
        n = (-o[0], -o[1]); t = (-n[1], n[0])
        for s in np.arange(1.0, 4.2, 0.4):
            for u in (-1.4, 0, 1.4):
                if not free(gx(fx + n[0] * s + t[0] * u), gz(fy + n[1] * s + t[1] * u), 0.3, F): return False
        return True
    if len(faces) < 2:
        cand = []
        for v in np.arange(8, W - 8, 2): cand += [(v, 0.0, (0, -1)), (v, D, (0, 1))]
        for v in np.arange(8, D - 8, 2): cand += [(0.0, v, (-1, 0)), (W, v, (1, 0))]
        cand = [c for c in cand if face_ok(*c)]
        ssx, ssy = start[0] + W / 2, start[1] + D / 2
        while len(faces) < 2 and cand:
            mx, my = mon[0] + W / 2, mon[2] + D / 2
            sc = lambda c: min([np.hypot(c[0] - ssx, c[1] - ssy), np.hypot(c[0] - mx, c[1] - my) * 1.5] + [np.hypot(c[0] - f[0], c[1] - f[1]) * 1.2 for f in faces])
            c = max(cand, key=sc); faces.append(c); cand.remove(c)
    exits = []
    for fx, fy, o in faces:
        n = (-o[0], -o[1]); t = (-n[1], n[0]); px, py = fx + n[0] * 2.6, fy + n[1] * 2.6
        half = 0.5
        while half < 4 and free(gx(px + t[0] * (half + 0.3)), gz(py + t[1] * (half + 0.3)), 0.2, F) and free(gx(px - t[0] * (half + 0.3)), gz(py - t[1] * (half + 0.3)), 0.2, F): half += 0.25
        exits.append([float(gx(px)), float(gz(py)), o[0], o[1], max(2.2, 2 * half)])
    print(m['id'], 'W', W, 'D', D, 'sàn', F, 'hộp', len(boxes), 'trần', len(ceils), 'đồ dời', len(movers), 'thang', len(stairs), 'khỉ', len(monkey), 'quái', [round(v, 1) for v in mon], 'trạm', len(tasks), 'cửa', [[round(v, 1) for v in e] for e in exits])
    # chép mô hình
    shutil.copyfile(os.path.join(base, m['file'] + '.glb'), os.path.join(PROJ, 'Assets', 'StreamingAssets', 'models', 'map-' + m['id'] + '.glb'))
    f2 = lambda a: ', '.join('%.2f' % v for v in np.asarray(a, float).ravel())
    f1 = lambda a: ', '.join('%.1f' % v for v in np.asarray(a, float).ravel())
    return ('            new Def { id = "%s", name = "%s", nameEn = "%s", theme = "%s", W = %.1ff, D = %.1ff, ceil = %.2ff, top = %.2ff, floor = %.2ff,\n'
            '                boxes = new float[] { %s },\n                ceils = new float[] { %s },\n'
            '                monkey = new float[] { %s }, monster = new float[] { %s },\n                tasks = new float[] { %s }, exits = new float[] { %s },\n'
            '                liftA = 0f, liftH = 0f, liftD = 0f, rooms = new float[] {  },\n                stairs = new float[] { %s }, walls = new float[] {  },\n'
            '                movers = new float[] { %s } },') % (
        m['id'], m['name'], m['en'], m['theme'], W, D, F + H, top, F,
        f2(boxes).replace(', ', 'f, ') + 'f' if boxes else '', f1(ceils).replace(', ', 'f, ') + 'f' if ceils else '',
        f2(monkey).replace(', ', 'f, ') + 'f' if monkey else '', f2(mon).replace(', ', 'f, ') + 'f',
        f2(tasks).replace(', ', 'f, ') + 'f' if tasks else '', f2(exits).replace(', ', 'f, ') + 'f' if exits else '',
        f2(stairs).replace(', ', 'f, ') + 'f' if stairs else '', f2(movers).replace(', ', 'f, ') + 'f' if movers else '')

# MapData.cs: giữ nguyên Relay (và map khác không có trong danh sách), thay 4 map
path = os.path.join(PROJ, 'Assets', 'TheDeadlyMonkey', 'Core', 'MapData.cs')
src = open(path, encoding='utf-8').read()
ents = re.findall(r'            new Def \{ id = "(\w+)".*?\n                movers = new float\[\] \{[^}]*\} \},', src, re.S)
blocks = {i: t for t, i in re.findall(r'(            new Def \{ id = "(\w+)".*?\n                movers = new float\[\] \{[^}]*\} \},)', src, re.S)}
new = {m['id']: build(m) for m in MAPS}
order = [e for e in ents]
for m in MAPS:
    if m['id'] not in order: order.append(m['id'])
out = ['// Tự sinh bởi Tools/tao_map_moi/tao_map.py (Relay) và tao_map_hall.py (bản 41: Loop, Xmas, Noël, After Closing bản hội trường bạn sửa). Đừng sửa tay.',
       'namespace TDM.Core', '{', '    public static partial class MapData', '    {', '        public static readonly Def[] All =', '        {']
for i in order: out.append(new.get(i) or blocks[i])
out += ['        };', '    }', '}', '']
open(path, 'w', encoding='utf-8').write('\n'.join(out))
print('đã ghi', path, 'thứ tự', order)
