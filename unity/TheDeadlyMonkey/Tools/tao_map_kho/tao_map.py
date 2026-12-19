# Bản 31: dựng map 2 "Kho Chứa" từ mô hình "Lethal Ape Ape Storage" (laov dev, Sketchfab, CC BY 4.0) Thắng gửi.
# Mô hình gốc: tầng chính ở y = 144,3, trần 155,9 (11,6 đơn vị). Ở đây 1 đơn vị = 0,48 m (trần khoảng 5,6 m, hành lang 4–5 m).
# Giữ khu tầng chính (hành lang, kho, phòng lớn), cắt bỏ phần dưới cùng (hố, dốc, tầng khác) và nhánh dốc phía đông;
# hai chỗ cắt thành hai lối ra. Va chạm đo từ chính hình: ô không có sàn tầng chính hoặc có vách đứng là tường,
# sàn nâng 0,58 m thành bục bước lên được, trần đo theo từng ô. Đèn trần rải đều cho sáng.
# Ra: StreamingAssets/models/level1.glb (hình), Core/Level1Data.cs (hộp va chạm, chỗ đặt đồ), ảnh kiểm tra.
# Chạy: python3 tao_map.py <lethal_ape_ape_storage.glb> <thư mục TheDeadlyMonkey> [ảnh kiểm tra.png]   (cần numpy, trimesh, Pillow)
import sys, math, json
import numpy as np, trimesh
from PIL import Image, ImageDraw

SRC, ROOT = sys.argv[1], sys.argv[2]
OUTPNG = sys.argv[3] if len(sys.argv) > 3 else None
K, Y0 = 0.48, 144.3
# chỗ cắt (đơn vị gốc): bỏ mọi thứ có z > ZCUT; bỏ góc đông nam x > XCUT2 và z > ZCUT2
ZCUT, XCUT2, ZCUT2 = 180.0, 284.5, 100.6
RES = 0.25

sc = trimesh.load(SRC)
parts = []
for n in sc.graph.nodes_geometry:
    T, gname = sc.graph[n]; g = sc.geometry[gname]; mt = g.visual.material
    v = trimesh.transform_points(g.vertices, T)
    uv = np.asarray(g.visual.uv) if getattr(g.visual, 'uv', None) is not None else np.zeros((len(v), 2))
    parts.append((mt.name, v, uv, np.asarray(g.faces), mt))
allv = np.vstack([p[1] for p in parts])
# tâm theo vùng giữ lại
keep_lo = np.array([allv[:, 0].min(), allv[:, 2].min()]); keep_hi = np.array([allv[:, 0].max(), ZCUT])
CX, CZ = (keep_lo[0] + keep_hi[0]) / 2, (keep_lo[1] + keep_hi[1]) / 2
def W(v):
    o = np.empty_like(v); o[:, 0] = (v[:, 0] - CX) * K; o[:, 1] = (v[:, 1] - Y0) * K; o[:, 2] = (v[:, 2] - CZ) * K; return o
wz_cut = (ZCUT - CZ) * K; wx_cut2 = (XCUT2 - CX) * K; wz_cut2 = (ZCUT2 - CZ) * K
XMIN, XMAX = (keep_lo[0] - CX) * K - 1, (keep_hi[0] - CX) * K + 1
ZMIN, ZMAX = (keep_lo[1] - CZ) * K - 1, wz_cut + 1
print(f'vùng giữ {XMAX - XMIN:.0f} x {ZMAX - ZMIN:.0f} m; cắt nam z={wz_cut:.1f}, cắt đông x={wx_cut2:.1f} (z>{wz_cut2:.1f})')

# ---- cắt đa giác theo mặt phẳng trục (đỉnh: x y z u v)
def clip(poly, ax, val, keep_less):
    out = []; n = len(poly)
    for i in range(n):
        a, b = poly[i], poly[(i + 1) % n]
        da, db = a[ax] - val, b[ax] - val
        ina, inb = (da <= 0) if keep_less else (da >= 0), (db <= 0) if keep_less else (db >= 0)
        if ina: out.append(a)
        if ina != inb:
            t = da / (da - db); out.append(a + (b - a) * t)
    return out if len(out) >= 3 else []
def cut_box(poly, box):  # phần của đa giác nằm ngoài hộp (x0,x1,z0,z1)
    x0, x1, z0, z1 = box; P = np.array(poly)
    if P[:, 0].max() <= x0 or P[:, 0].min() >= x1 or P[:, 2].max() <= z0 or P[:, 2].min() >= z1: return [poly]
    res = []; pieces = [poly]
    for ax, v in ((0, x0), (0, x1), (2, z0), (2, z1)):
        nxt = []
        for q in pieces:
            a = clip(q, ax, v, True); b = clip(q, ax, v, False)
            if a: nxt.append(a)
            if b: nxt.append(b)
        pieces = nxt
    for q in pieces:
        c = np.mean(q, axis=0)
        if not (x0 < c[0] < x1 and z0 < c[2] < z1): res.append(q)
    return res
# lối ra thứ hai: cắt đầu nhánh hành lang phía đông của khu kho phía bắc (toạ độ thế giới, m)
EX3, EZ3a, EZ3b = 73.0, -150.0, -118.0
CUTS = [(-1e4, 1e4, wz_cut, 1e4), (wx_cut2, 1e4, wz_cut2, 1e4), (EX3, 1e4, EZ3a, EZ3b)]

polys = {}; mats = {}
# Part1Mtl là các cánh cửa trượt khổng lồ (đóng kín hành lang trong game gốc): bỏ để các khu thông nhau
DROP = {'Part1Mtl'}
for (mname, v, uv, faces, mt) in parts:
    if mname in DROP: continue
    mats[mname] = mt; wv = W(v)
    for f in faces:
        P = [np.array([*wv[k], uv[k][0], uv[k][1]]) for k in f]
        ps = [P]
        for cb in CUTS:
            ps = [q for p in ps for q in cut_box(p, cb)]
        for q in ps: polys.setdefault(mname, []).append(q)
tris = []  # (3x3 điểm, tên vật liệu)
for mname, ps in polys.items():
    for p in ps:
        for k in range(1, len(p) - 1): tris.append((np.array([p[0][:3], p[k][:3], p[k + 1][:3]]), mname))
print('tam giác sau khi cắt', len(tris))

# ---- lưới ô
GX, GZ = int(math.ceil((XMAX - XMIN) / RES)), int(math.ceil((ZMAX - ZMIN) / RES))
def gi(x, z): return int((x - XMIN) / RES), int((z - ZMIN) / RES)
def gw(i, j): return XMIN + (i + 0.5) * RES, ZMIN + (j + 0.5) * RES
cxs = XMIN + (np.arange(GX) + 0.5) * RES; czs = ZMIN + (np.arange(GZ) + 0.5) * RES
floor0 = np.zeros((GX, GZ), bool); floor1 = np.zeros((GX, GZ), bool); ceil = np.full((GX, GZ), 99.0); wall = np.zeros((GX, GZ), bool)
def raster_tri(t):
    a, b, c = t[:, [0, 2]]
    x0, z0 = np.minimum(np.minimum(a, b), c); x1, z1 = np.maximum(np.maximum(a, b), c)
    i0, i1 = max(0, int((x0 - XMIN) / RES)), min(GX - 1, int((x1 - XMIN) / RES))
    j0, j1 = max(0, int((z0 - ZMIN) / RES)), min(GZ - 1, int((z1 - ZMIN) / RES))
    if i1 < i0 or j1 < j0: return None
    X, Z = np.meshgrid(cxs[i0:i1 + 1], czs[j0:j1 + 1], indexing='ij')
    v0, v1 = b - a, c - a; d = v0[0] * v1[1] - v0[1] * v1[0]
    if abs(d) < 1e-12: return None
    px, pz = X - a[0], Z - a[1]
    s = (px * v1[1] - pz * v1[0]) / d; tt = (v0[0] * pz - v0[1] * px) / d
    m = (s >= -1e-6) & (tt >= -1e-6) & (s + tt <= 1 + 1e-6)
    return (slice(i0, i1 + 1), slice(j0, j1 + 1)), m
TRI = {}
for t, mname in tris:
    nrm = np.cross(t[1] - t[0], t[2] - t[0]); ln = np.linalg.norm(nrm)
    if ln < 1e-9: continue
    ny = nrm[1] / ln; ym = t[:, 1].mean()
    if ny > 0.9:
        if abs(ym) < 0.15 or abs(ym - 0.576) < 0.15:
            r = raster_tri(t)
            if r: sl, m = r; (floor0 if abs(ym) < 0.15 else floor1)[sl] |= m
    elif ny < -0.9:
        if ym > 1.8:
            r = raster_tri(t)
            if r: sl, m = r; sub = ceil[sl]; sub[m] = np.minimum(sub[m], ym)
    elif abs(ny) < 0.5:
        if t[:, 1].max() < 0.7 or t[:, 1].min() > 2.2: continue  # vách không chạm tầm người
        a, b, c = t
        L = max(np.linalg.norm(b - a), np.linalg.norm(c - a), np.linalg.norm(c - b)); n = max(2, int(L / 0.1))
        st = TRI.get(n)
        if st is None:
            ss, tt2 = np.meshgrid(np.arange(n + 1), np.arange(n + 1), indexing='ij'); mm = ss + tt2 <= n
            st = TRI[n] = (ss[mm] / n, tt2[mm] / n)
        q = a + np.outer(st[0], b - a) + np.outer(st[1], c - a)
        q = q[(q[:, 1] > 0.15) & (q[:, 1] < 2.2)]
        ii = ((q[:, 0] - XMIN) / RES).astype(int); jj = ((q[:, 2] - ZMIN) / RES).astype(int)
        ok = (ii >= 0) & (ii < GX) & (jj >= 0) & (jj < GZ); wall[ii[ok], jj[ok]] = True
floor1 &= ~floor0  # chỗ có cả hai thì coi là sàn thấp
free = (floor0 | floor1) & ~wall
# bỏ ô lẻ: ô trống phải có ít nhất 2 ô trống kề cạnh (khe hở giữa hai mảnh sàn)
for _ in range(2):
    nb = np.zeros_like(free, np.int8)
    nb[1:, :] += free[:-1, :]; nb[:-1, :] += free[1:, :]; nb[:, 1:] += free[:, :-1]; nb[:, :-1] += free[:, 1:]
    free &= nb >= 2
CEIL0 = 11.6 * K
ceil[ceil > 50] = CEIL0
print('ô sàn', int(free.sum()), 'ô bục', int((free & floor1).sum()), 'ô vách', int(wall.sum()))

# ---- lối ra ở hai chỗ cắt: dãy ô trống sát mép cắt
def runs(mask1d):
    out = []; s = None
    for k, v in enumerate(list(mask1d) + [False]):
        if v and s is None: s = k
        if not v and s is not None: out.append((s, k - 1)); s = None
    return out
exits = []; seals = []  # seals: (x0, z0, x1, z1) chỗ hở ở mép cắt không làm lối ra: dựng vách bịt (cả hình lẫn va chạm)
def scan_z(zc, xlo, xhi, is_exit):
    j = int((zc - ZMIN) / RES) - 1
    for a, b in runs(free[:, j]):
        x0, x1 = gw(a, 0)[0] - RES / 2, gw(b, 0)[0] + RES / 2
        if x1 < xlo or x0 > xhi: continue
        if is_exit and x1 - x0 > 2.5: exits.append(((x0 + x1) / 2, zc, 0, 1, x1 - x0))
        else: seals.append((x0, zc - 0.4, x1, zc))
def scan_x(xc, zlo, zhi, is_exit):
    i = int((xc - XMIN) / RES) - 1
    for a, b in runs(free[i, :]):
        z0, z1 = gw(0, a)[1] - RES / 2, gw(0, b)[1] + RES / 2
        if z1 < zlo or z0 > zhi: continue
        if is_exit and z1 - z0 > 2.5: exits.append((xc, (z0 + z1) / 2, 1, 0, z1 - z0))
        else: seals.append((xc - 0.4, z0, xc, z1))
scan_z(wz_cut, -1e4, 1e4, True)          # lối ra nam: cuối hành lang chính
scan_x(wx_cut2, wz_cut2, 1e4, False)     # nhánh dốc phía đông nam: bịt lại
scan_x(EX3, EZ3a, EZ3b, True)            # lối ra bắc: đầu nhánh đông của khu kho
print('lối ra', [(round(e[0], 1), round(e[1], 1), round(e[4], 1)) for e in exits], 'bịt', seals)
assert len(exits) == 2, 'cần đúng hai lối ra'

for (x0, z0, x1, z1) in seals:
    i0, j0 = gi(x0 - 0.3, z0 - 0.3); i1, j1 = gi(x1 + 0.3, z1 + 0.3); free[max(0, i0):i1 + 1, max(0, j0):j1 + 1] = False
# ---- chỉ giữ vùng đi tới được từ hành lang chính (nối với cả hai lối ra)
from collections import deque
def flood(start):
    seen = np.zeros_like(free); q = deque([start]); seen[start] = True
    while q:
        i, j = q.popleft()
        for di, dj in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            a, b = i + di, j + dj
            if 0 <= a < GX and 0 <= b < GZ and free[a, b] and not seen[a, b]: seen[a, b] = True; q.append((a, b))
    return seen
e0 = exits[0]; si, sj = gi(e0[0] - e0[2] * 1.0, e0[1] - e0[3] * 1.0)
reach = flood((si, sj))
for e in exits[1:]:
    i, j = gi(e[0] - e[2] * 1.0, e[1] - e[3] * 1.0)
    assert reach[i, j], 'hai lối ra không nối nhau'
print('ô đi tới được', int(reach.sum()), '/', int(free.sum()))
free = reach

# ---- hộp va chạm: tường (ô không trống, sát ô trống, dày tới 1 m), bục, trần
dist_w = np.full((GX, GZ), 99, np.int32); cur = free.copy(); dist_w[free] = 0
for k in range(1, 5):
    nb = cur.copy(); nb[1:, :] |= cur[:-1, :]; nb[:-1, :] |= cur[1:, :]; nb[:, 1:] |= cur[:, :-1]; nb[:, :-1] |= cur[:, 1:]
    new = nb & ~cur; dist_w[new] = k; cur = nb
solid = ~free  # mọi chỗ không đi được đều đặc (không chừa khoảng rỗng sau vách)
# cửa ra: chừa trống hành lang phía ngoài để dựng buồng cổng
VEST = 7.0
for (x, z, ox, oz, w) in exits:
    if ox == 0: i0, j0 = gi(x - w / 2 - 1.2, z); i1, j1 = gi(x + w / 2 + 1.2, z + VEST)
    else: i0, j0 = gi(x, z - w / 2 - 1.2); i1, j1 = gi(x + VEST, z + w / 2 + 1.2)
    solid[max(0, i0):i1 + 1, max(0, j0):j1 + 1] = False
HTOP = float(np.ceil(ceil[free].max() + 1))
def merge(mask, val):
    used = np.zeros_like(mask); out = []
    for i in range(GX):
        col = mask[i]
        if not col.any(): continue
        for j in np.nonzero(col & ~used[i])[0]:
            if used[i, j]: continue
            k = val[i, j]; j2 = j
            while j2 + 1 < GZ and mask[i, j2 + 1] and not used[i, j2 + 1] and val[i, j2 + 1] == k: j2 += 1
            i2 = i
            while i2 + 1 < GX and np.all(mask[i2 + 1, j:j2 + 1] & ~used[i2 + 1, j:j2 + 1]) and np.all(val[i2 + 1, j:j2 + 1] == k): i2 += 1
            used[i:i2 + 1, j:j2 + 1] = True
            xa, za = gw(i, j); xb, zb = gw(i2, j2)
            out.append((xa - RES / 2, za - RES / 2, xb + RES / 2, zb + RES / 2, float(k)))
    return out
walls = [(r[0], r[1], r[2], r[3], 0.0, HTOP) for r in merge(solid, np.zeros((GX, GZ)))]
plat = [(r[0], r[1], r[2], r[3], 0.0, 0.56) for r in merge(free & floor1, np.zeros((GX, GZ)))]
cq = np.floor(np.where(free, ceil, 0) / 0.25) * 0.25 - 0.05
cells_c = free & (ceil < HTOP)
ceils = [(r[0], r[1], r[2], r[3], r[4], r[4] + 0.6) for r in merge(cells_c, cq)]
for s in seals: walls.append((s[0], s[1], s[2], s[3], 0.0, HTOP))
SEALS = [(s[0], s[1], s[2], s[3], CEIL0 + 1.5) for s in seals]
print('hộp: tường', len(walls), 'bục', len(plat), 'trần', len(ceils), 'trần cao nhất', HTOP)

# ---- chỗ đặt: khoảng cách tới tường
def free_dist(occ, maxd=60):
    d = np.where(occ, 0, maxd).astype(np.int32); cur = occ.copy()
    for k in range(1, maxd):
        nb = cur.copy(); nb[1:, :] |= cur[:-1, :]; nb[:-1, :] |= cur[1:, :]; nb[:, 1:] |= cur[:, :-1]; nb[:, :-1] |= cur[:, 1:]
        new = nb & ~cur; d[new] = np.minimum(d[new], k); cur = nb
        if cur.all(): break
    return d
dist = free_dist(~free | floor1) * RES
rng = np.random.RandomState(31)
exit_pts = [(e[0], e[1]) for e in exits]
def spots(minclear, n, sep, avoid=(), avoid_r=10, pref=None):
    cand = np.argwhere((dist >= minclear) & free & ~floor1); rng.shuffle(cand); out = []
    if pref is not None: cand = sorted(cand, key=lambda c: pref(*gw(*c)))
    for i, j in cand:
        x, z = gw(i, j)
        if any(math.hypot(x - a, z - b) < avoid_r for a, b in avoid): continue
        if all(math.hypot(x - a, z - b) > sep for a, b in out): out.append((round(x, 2), round(z, 2)))
        if len(out) >= n: break
    return out
# khỉ con xuất phát ở khu phía bắc (xa lối ra), quái ở phòng lớn phía tây
ZN = ZMIN + 0.22 * (ZMAX - ZMIN)
cub = spots(3.0, 1, 1, exit_pts, 40, pref=lambda x, z: math.hypot(x - 0, z - ZN))[0]
# quái xuất phát giữa phòng lớn phía tây (xa khỉ con, xa hai lối ra)
big = np.argwhere(dist >= dist.max() - 0.5)[0]; bx, bz = gw(*big)
mon = spots(3.5, 1, 1, exit_pts + [cub], 40, pref=lambda x, z: math.hypot(x - bx, z - bz))[0]
tasks = spots(2.4, 8, 42, exit_pts + [cub, mon], 18)
guns = spots(2.0, 12, 20, exit_pts, 6)
props = [p for p in spots(3.4, 40, 14, exit_pts + [cub, mon], 8) if all(math.hypot(p[0] - a, p[1] - b) > 4 for a, b in tasks + guns)][:26]
bars = [p for p in spots(4.6, 20, 30, exit_pts + [cub, mon], 10) if all(math.hypot(p[0] - a, p[1] - b) > 6 for a, b in tasks + guns + props)][:6]
# đèn trần: rải đều chỗ trống (cách nhau khoảng 9 m), đặt ở trần của ô đó
lamp_c = np.argwhere(free & (dist >= 1.0)); rng.shuffle(lamp_c); lamps = []
occ_l = {}
for i, j in lamp_c:
    x, z = gw(i, j); key = (int(x // 9), int(z // 9))
    if any(math.hypot(x - a, z - b) < 8.5 for a, b, _ in occ_l.get(key, [])): continue
    ok = True
    for dx in (-1, 0, 1):
        for dz in (-1, 0, 1):
            if any(math.hypot(x - a, z - b) < 8.5 for a, b, _ in occ_l.get((key[0] + dx, key[1] + dz), [])): ok = False
    if not ok: continue
    occ_l.setdefault(key, []).append((x, z, float(ceil[i, j])))
for v in occ_l.values(): lamps += v
print('trạm', len(tasks), 'ná', len(guns), 'đồ', len(props), 'xà', len(bars), 'đèn', len(lamps))

# ---- xuất glb: mỗi vật liệu một lưới, giữ ảnh gốc (tối đa 512)
scene = trimesh.Scene()
for mname, ps in polys.items():
    if not ps: continue
    V, U, F = [], [], []
    for p in ps:
        b = len(V)
        for v in p: V.append(v[:3]); U.append(v[3:5])
        for k in range(1, len(p) - 1): F.append((b, b + k, b + k + 1))
    mt = mats[mname]; img = getattr(mt, 'baseColorTexture', None)
    if img is not None:
        img = img.convert('RGB')
        if max(img.size) > 512: img = img.resize((512, 512), Image.LANCZOS)
    pm = trimesh.visual.material.PBRMaterial(name=mname, baseColorTexture=img, baseColorFactor=getattr(mt, 'baseColorFactor', None) if img is None else None, doubleSided=True, metallicFactor=0.0, roughnessFactor=1.0)
    m = trimesh.Trimesh(np.array(V), np.array(F), visual=trimesh.visual.TextureVisuals(uv=np.array(U), material=pm), process=False)
    scene.add_geometry(m, node_name='kho_' + mname, geom_name='kho_' + mname)
out = ROOT + '/Assets/StreamingAssets/models/level1.glb'
glb = trimesh.exchange.gltf.export_glb(scene, include_normals=False)
open(out, 'wb').write(glb); print('glb', len(glb) // 1024, 'KB')

# ---- dữ liệu C#
def arr(name, rows, fmt='%.2ff'):
    return f'        public static readonly float[] {name} = {{ ' + ', '.join(fmt % v for r in rows for v in r) + ' };\n'
cs = '// Tự sinh bởi Tools/tao_map_kho/tao_map.py từ "Lethal Ape Ape Storage" (laov dev, CC BY 4.0). Đừng sửa tay.\nnamespace TDM.Core\n{\n    public static class Level1Data\n    {\n'
cs += f'        public const float XMIN = {XMIN:.2f}f, XMAX = {XMAX:.2f}f, ZMIN = {ZMIN:.2f}f, ZMAX = {ZMAX:.2f}f, CEIL = {CEIL0:.2f}f, HTOP = {HTOP:.2f}f;\n'
cs += '        // hộp va chạm: x0, z0, x1, z1, y0, y1 (tường, bục, trần)\n' + arr('WALLS', walls) + arr('PLAT', plat) + arr('CEILS', ceils)
cs += '        // lối ra: x, z, hướng ra ngoài (x, z), bề rộng\n' + arr('EXITS', exits)
cs += '        // vách bịt chỗ cắt (x0, z0, x1, z1, cao)\n' + arr('SEALS', SEALS)
cs += arr('TASKS', tasks) + arr('GUNS', guns) + arr('PROPS', props) + arr('BARS', bars)
cs += '        // đèn trần: x, z, độ cao trần\n' + arr('LAMPS', lamps)
cs += f'        public static readonly float[] CUB = {{ {cub[0]:.2f}f, {cub[1]:.2f}f }}, MON = {{ {mon[0]:.2f}f, {mon[1]:.2f}f }};\n    }}\n}}\n'
open(ROOT + '/Assets/TheDeadlyMonkey/Core/Level1Data.cs', 'w').write(cs)
print('Level1Data.cs', len(cs) // 1024, 'KB')

if OUTPNG:
    S = 3; im = Image.new('RGB', (GX * S // 2 + 1, GZ * S // 2 + 1), (16, 16, 20)); dr = ImageDraw.Draw(im)
    def P(x, z): return (x - XMIN) / RES * S / 2, (z - ZMIN) / RES * S / 2
    fr = np.argwhere(free)
    for i, j in fr: x, z = gw(i, j); a, b = P(x, z); dr.point((a, b), fill=(150, 150, 140) if not floor1[i, j] else (110, 140, 220))
    for r in walls: dr.rectangle([P(r[0], r[1]), P(r[2], r[3])], outline=(200, 50, 50))
    for x, z, _ in lamps: a, b = P(x, z); dr.point((a, b), fill=(255, 255, 120))
    for x, z in props: a, b = P(x, z); dr.ellipse([a - 3, b - 3, a + 3, b + 3], fill=(240, 180, 40))
    for x, z in guns: a, b = P(x, z); dr.ellipse([a - 3, b - 3, a + 3, b + 3], fill=(60, 200, 255))
    for x, z in tasks: a, b = P(x, z); dr.rectangle([a - 5, b - 5, a + 5, b + 5], fill=(40, 220, 80))
    for x, z in bars: a, b = P(x, z); dr.rectangle([a - 4, b - 2, a + 4, b + 2], fill=(255, 255, 255))
    for e in exits: a, b = P(e[0], e[1]); dr.rectangle([a - 7, b - 7, a + 7, b + 7], fill=(40, 120, 255))
    a, b = P(*cub); dr.ellipse([a - 7, b - 7, a + 7, b + 7], fill=(255, 140, 0)); a, b = P(*mon); dr.ellipse([a - 7, b - 7, a + 7, b + 7], fill=(255, 0, 255))
    im.save(OUTPNG)
json.dump({'exits': exits, 'cub': cub, 'mon': mon}, open('/tmp/b31/kho/map1.json', 'w'))
