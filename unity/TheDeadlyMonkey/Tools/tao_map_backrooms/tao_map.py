# Bản 29: dựng map "Tầng 0" mới từ mô hình original_backrooms.glb (Huuxloc, CC BY 4.0).
# Phòng gốc 25 x 25 m, trần 2,7 m. Ở đây: phóng to (ngang x2,4, cao x2,8 → trần 7,6 m, tường cao tới trần),
# ghép 2 x 3 bản (xoay 180 độ / lật gương cho đỡ giống nhau), bỏ tường trùng ở chỗ nối, khoét cửa giữa các bản,
# khoét hai lối ra ở hai đầu, rồi đo lại tường để làm hộp va chạm khớp với hình.
# Ra: StreamingAssets/models/level0.glb (hình) và Core/Level0Data.cs (hộp va chạm, điểm đặt đồ).
# Chạy: python3 tao_map.py <original_backrooms.glb> <thư mục TheDeadlyMonkey>   (cần numpy, trimesh, Pillow)
import sys, io, json, math
import numpy as np, trimesh
from PIL import Image

SRC, ROOT = sys.argv[1], sys.argv[2]
KH, KV = 2.4, 2.8
COLS, ROWS = 2, 3
VARIANT = [(1, 1), (-1, -1), (-1, 1), (1, -1), (-1, -1), (1, 1)]  # (lật x, lật z) cho từng bản
WALLS = {'BR_2', 'StripeWallpaper', 'Dot_Wallpaper', 'GreenSkirting', 'PlugSocket', 'Piece1'}
DROP = {'Ceiling_Grid'}  # lưới trần đã có sẵn trong ảnh tấm trần: bỏ cho nhẹ (55 nghìn tam giác)
DOOR_W, EXIT_W, EXIT_H = 7.0, 4.4, 4.8

sc = trimesh.load(SRC)
parts = []  # (tên vật liệu, đỉnh Nx3, uv Nx2, mặt Mx3, ảnh)
for n in sc.graph.nodes_geometry:
    T, gname = sc.graph[n]; g = sc.geometry[gname]; mt = g.visual.material
    v = trimesh.transform_points(g.vertices, T)
    uv = g.visual.uv if getattr(g.visual, 'uv', None) is not None else np.zeros((len(v), 2))
    img = getattr(mt, 'baseColorTexture', None)
    parts.append((mt.name, v, np.asarray(uv), np.asarray(g.faces), img, mt))
br = np.vstack([p[1] for p in parts if p[0] == 'BR_2'])
X0, X1, Z0, Z1 = br[:, 0].min(), br[:, 0].max(), br[:, 2].min(), br[:, 2].max()
CX, CZ = (X0 + X1) / 2, (Z0 + Z1) / 2; HWX, HWZ = (X1 - X0) / 2, (Z1 - Z0) / 2
PX, PZ = 2 * HWX * KH, 2 * HWZ * KH
CEIL = 2.71 * KV
W, D = COLS * PX, ROWS * PZ
print(f'phòng gốc {2*HWX:.2f} x {2*HWZ:.2f} m → mỗi bản {PX:.1f} x {PZ:.1f} m, cả map {W:.1f} x {D:.1f} m, trần {CEIL:.2f} m')

def copy_center(i): c, r = i % COLS, i // COLS; return (-W / 2 + (c + 0.5) * PX, -D / 2 + (r + 0.5) * PZ)

# ---- cắt đa giác (đỉnh: x y z u v) theo mặt phẳng trục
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

def cut_box(polys, box):  # bỏ phần nằm trong hộp (x0,x1,y0,y1,z0,z1)
    x0, x1, y0, y1, z0, z1 = box; res = []
    for p in polys:
        P = np.array(p)
        if P[:, 0].max() <= x0 or P[:, 0].min() >= x1 or P[:, 1].max() <= y0 or P[:, 1].min() >= y1 or P[:, 2].max() <= z0 or P[:, 2].min() >= z1: res.append(p); continue
        pieces = [p]
        for ax, v in ((0, x0), (0, x1), (1, y0), (1, y1), (2, z0), (2, z1)):
            nxt = []
            for q in pieces:
                a = clip(q, ax, v, True); b = clip(q, ax, v, False)
                if a: nxt.append(a)
                if b: nxt.append(b)
            pieces = nxt
        for q in pieces:
            c = np.mean(q, axis=0)
            if not (x0 < c[0] < x1 and y0 < c[1] < y1 and z0 < c[2] < z1): res.append(q)
    return res

# ---- dựng các bản
polys = {}  # vật liệu → danh sách đa giác
mats = {}
for i in range(ROWS * COLS):
    cx, cz = copy_center(i); fx, fz = VARIANT[i]; col, row = i % COLS, i // COLS
    for (mname, v, uv, faces, img, mt) in parts:
        if mname in DROP: continue
        mats[mname] = (img, mt)
        lv = v.copy(); lv[:, 0] = (lv[:, 0] - CX) * fx * KH + cx; lv[:, 2] = (lv[:, 2] - CZ) * fz * KH + cz; lv[:, 1] = v[:, 1] * KV
        bx0, bx1, bz0, bz1 = cx - PX / 2, cx + PX / 2, cz - PZ / 2, cz + PZ / 2
        for f in faces:
            P = [np.array([*lv[k], uv[k][0], uv[k][1]]) for k in f]
            pp = np.array(P)
            # tường bao trùng nhau ở chỗ nối: chỉ bản bên trái / bên dưới giữ tường
            if mname in WALLS:
                band = 0.35 * KH
                if col > 0 and np.all(np.abs(pp[:, 0] - bx0) < band): continue
                if row > 0 and np.all(np.abs(pp[:, 2] - bz0) < band): continue
            e = 0.03
            q = P
            for ax, val, kl in ((0, bx0 - e, False), (0, bx1 + e, True), (2, bz0 - e, False), (2, bz1 + e, True)):
                q = clip(q, ax, val, kl)
                if not q: break
            if q: polys.setdefault(mname, []).append(q)

# ---- lưới chiếm chỗ của tường (để chọn chỗ khoét cửa, đặt đồ, làm va chạm)
RES = 0.25
GX, GZ = int(math.ceil(W / RES)) + 8, int(math.ceil(D / RES)) + 8
def gi(x, z): return int((x + W / 2) / RES) + 4, int((z + D / 2) / RES) + 4
def gw(i, j): return (i - 4 + 0.5) * RES - W / 2, (j - 4 + 0.5) * RES - D / 2
TRI = {}
def raster(poly_list):
    lo = np.full((GX, GZ), 99.0); hi = np.full((GX, GZ), -1.0)
    for name in WALLS:
        for p in poly_list.get(name, []):
            P = np.array(p)
            # chỉ mặt đứng
            if len(P) < 3: continue
            nrm = np.cross(P[1, :3] - P[0, :3], P[2, :3] - P[0, :3]); ln = np.linalg.norm(nrm)
            if ln < 1e-9 or abs(nrm[1]) / ln > 0.5: continue
            for k in range(1, len(P) - 1):
                a, b, c = P[0, :3], P[k, :3], P[k + 1, :3]
                L = max(np.linalg.norm(b - a), np.linalg.norm(c - a), np.linalg.norm(c - b)); n = max(2, int(L / 0.08))
                st = TRI.get(n)
                if st is None:
                    ss, tt = np.meshgrid(np.arange(n + 1), np.arange(n + 1), indexing='ij'); m = ss + tt <= n
                    st = TRI[n] = (ss[m] / n, tt[m] / n)
                q = a + np.outer(st[0], b - a) + np.outer(st[1], c - a)
                ii = ((q[:, 0] + W / 2) / RES).astype(int) + 4; jj = ((q[:, 2] + D / 2) / RES).astype(int) + 4
                ok = (ii >= 0) & (ii < GX) & (jj >= 0) & (jj < GZ)
                np.minimum.at(lo, (ii[ok], jj[ok]), q[ok, 1]); np.maximum.at(hi, (ii[ok], jj[ok]), q[ok, 1])
    return lo, hi

def free_dist(occ, maxd=80):  # khoảng cách (ô) tới ô tường gần nhất
    d = np.where(occ, 0, maxd).astype(np.int32); cur = occ.copy()
    for k in range(1, maxd):
        nb = cur.copy(); nb[1:, :] |= cur[:-1, :]; nb[:-1, :] |= cur[1:, :]; nb[:, 1:] |= cur[:, :-1]; nb[:, :-1] |= cur[:, 1:]
        new = nb & ~cur; d[new] = np.minimum(d[new], k); cur = nb
        if cur.all(): break
    return d

lo0, hi0 = raster(polys)
occ0 = hi0 > 1.0
dist0 = free_dist(occ0)

# ---- cửa giữa các bản: chọn chỗ thoáng cả hai bên
holes, doors = [], []
def clear_at(x, z): i, j = gi(x, z); return dist0[max(0, i - 2):i + 3, max(0, j - 2):j + 3].min() * RES
for i in range(ROWS * COLS):
    cx, cz = copy_center(i); col, row = i % COLS, i // COLS
    if col + 1 < COLS:  # biên phải
        xb = cx + PX / 2; cands = []
        for f in np.linspace(-0.4, 0.4, 33):
            z = cz + f * PZ; s = min(clear_at(xb - 4, z), clear_at(xb + 4, z), min(clear_at(xb + dx, z + dz) for dx in (-1.5, 1.5) for dz in (-DOOR_W / 2, DOOR_W / 2)))
            cands.append((s, z))
        cands.sort(reverse=True); pick = []
        for s, z in cands:
            if all(abs(z - q) > PZ * 0.3 for q in pick): pick.append(z)
            if len(pick) == 2: break
        for z in pick: holes.append((xb - 0.9, xb + 0.9, -1, CEIL + 1, z - DOOR_W / 2, z + DOOR_W / 2)); doors.append((xb, z, 1))
    if row + 1 < ROWS:  # biên trên
        zb = cz + PZ / 2; cands = []
        for f in np.linspace(-0.4, 0.4, 33):
            x = cx + f * PX; s = min(clear_at(x, zb - 4), clear_at(x, zb + 4), min(clear_at(x + dx, zb + dz) for dz in (-1.5, 1.5) for dx in (-DOOR_W / 2, DOOR_W / 2)))
            cands.append((s, x))
        cands.sort(reverse=True); pick = []
        for s, x in cands:
            if all(abs(x - q) > PX * 0.3 for q in pick): pick.append(x)
            if len(pick) == 2: break
        for x in pick: holes.append((x - DOOR_W / 2, x + DOOR_W / 2, -1, CEIL + 1, zb - 0.9, zb + 0.9)); doors.append((x, zb, 0))
# hai lối ra: tường bao phía bắc (z lớn) và phía nam
exits = []
for side in (1, -1):
    zb = side * D / 2; best = None
    for f in (np.linspace(-0.42, -0.05, 20) if side > 0 else np.linspace(0.05, 0.42, 20)):  # lối bắc bên trái, lối nam bên phải
        x = f * W; s = min(clear_at(x, zb - side * 4), min(clear_at(x + dx, zb - side * 1.5) for dx in (-EXIT_W / 2, EXIT_W / 2)))
        if best is None or s > best[0]: best = (s, x)
    x = best[1]; holes.append((x - EXIT_W / 2, x + EXIT_W / 2, -1, EXIT_H, zb - 0.9, zb + 0.9)); exits.append((x, zb, side))
print('cửa', len(doors), 'lối ra', exits)
for name in list(polys):
    if name not in WALLS: continue
    ps = polys[name]
    for h in holes: ps = cut_box(ps, h)
    polys[name] = ps

# ---- va chạm: đo lại tường sau khi khoét, gộp ô thành hộp
lo, hi = raster(polys)
occ = hi > 0.4
# làm dày tường: 1 ô mỗi bên (tường dày khoảng 0,75 m)
th = occ.copy(); th[1:, :] |= occ[:-1, :]; th[:-1, :] |= occ[1:, :]; th[:, 1:] |= occ[:, :-1]; th[:, :-1] |= occ[:, 1:]
lo2 = lo.copy(); hi2 = hi.copy()
for di, dj in ((1, 0), (-1, 0), (0, 1), (0, -1)):
    sl = np.roll(lo, (di, dj), (0, 1)); sh = np.roll(hi, (di, dj), (0, 1)); lo2 = np.minimum(lo2, sl); hi2 = np.maximum(hi2, sh)
def q(v, s=0.5): return round(v / s) * s
y0g = np.where(th, np.round(np.clip(lo2, 0, CEIL) / 0.5) * 0.5, 0)
y1g = np.where(th, np.round(np.clip(hi2, 0, CEIL) / 0.5) * 0.5, 0)
# tường gần đủ cao thì kéo tới trần; dưới 0,3 m bỏ (chân tường, ổ cắm)
full = th & (hi2 > CEIL * 0.8); y1g[full] = CEIL
y0g[th & (lo2 < 1.5)] = 0  # khe dưới tường thấp hơn 1,5 m: coi như kín tới sàn
used = np.zeros_like(th); rects = []
key = lambda i, j: (y0g[i, j], y1g[i, j])
for i in range(GX):
    for j in range(GZ):
        if not th[i, j] or used[i, j] or y1g[i, j] - y0g[i, j] < 0.3: continue
        k = key(i, j); j2 = j
        while j2 + 1 < GZ and th[i, j2 + 1] and not used[i, j2 + 1] and key(i, j2 + 1) == k: j2 += 1
        i2 = i
        while i2 + 1 < GX and all(th[i2 + 1, jj] and not used[i2 + 1, jj] and key(i2 + 1, jj) == k for jj in range(j, j2 + 1)): i2 += 1
        used[i:i2 + 1, j:j2 + 1] = True
        xa, za = gw(i, j); xb_, zb_ = gw(i2, j2)
        rects.append((xa - RES / 2, za - RES / 2, xb_ + RES / 2, zb_ + RES / 2, float(k[0]), float(k[1])))
print('hộp va chạm', len(rects))

# ---- chỗ đặt đồ (khoảng thoáng lớn), trạm điện, súng, chỗ xuất phát
dist = free_dist(occ)
def spots(minclear, n, sep, avoid=()):
    cand = np.argwhere(dist * RES >= minclear); np.random.seed(29); np.random.shuffle(cand); out = []
    for i, j in cand:
        x, z = gw(i, j)
        if abs(x) > W / 2 - 4 or abs(z) > D / 2 - 4: continue
        if all(math.hypot(x - a, z - b) > sep for a, b in out + list(avoid)): out.append((round(x, 2), round(z, 2)))
        if len(out) >= n: break
    return out
door_pts = [(x, z) for x, z, _ in doors] + [(x, z) for x, z, _ in exits]
props = spots(4.5, 42, 11, door_pts)
tasks = spots(3.0, 4, 34, door_pts)
guns = spots(2.5, 10, 18, door_pts)
cub_spawn = min(spots(3.5, 60, 4), key=lambda p: math.hypot(p[0] - copy_center(0)[0], p[1] - copy_center(0)[1]))
mon_spawn = min(spots(3.5, 60, 4), key=lambda p: math.hypot(p[0] - copy_center(ROWS * COLS - 1)[0], p[1] - copy_center(ROWS * COLS - 1)[1]))

# ---- xuất glb: mỗi vật liệu một lưới, ảnh 1024 (nhẹ cho điện thoại, kích thước luỹ thừa 2)
scene = trimesh.Scene()
# tường, sọc, chấm, chân tường, ổ cắm dùng chung một ảnh: gộp thành một lưới, một ảnh (đỡ tốn bộ nhớ)
SHARED = ['BR_2', 'StripeWallpaper', 'Dot_Wallpaper', 'GreenSkirting', 'PlugSocket']
groups = {'Walls': sum((polys.get(n, []) for n in SHARED), [])}
mats['Walls'] = mats['BR_2']
for name, ps in polys.items():
    if name not in SHARED: groups[name] = ps
for name, ps in groups.items():
    if not ps: continue
    V, U, F = [], [], []
    for p in ps:
        b = len(V)
        for v in p: V.append(v[:3]); U.append(v[3:5])
        for k in range(1, len(p) - 1): F.append((b, b + k, b + k + 1))
    img, mt = mats[name]
    if img is not None:
        img = img.convert('RGB')
        if max(img.size) > 1024: img = img.resize((1024, 1024), Image.LANCZOS)
    pm = trimesh.visual.material.PBRMaterial(name=name, baseColorTexture=img, baseColorFactor=([255, 242, 200, 255] if name == 'Ceiling_Lights' else getattr(mt, 'baseColorFactor', None)) if img is None else None,
                                             emissiveFactor=getattr(mt, 'emissiveFactor', None) if name == 'Ceiling_Lights' else None, doubleSided=True, metallicFactor=0.0, roughnessFactor=1.0)
    m = trimesh.Trimesh(np.array(V), np.array(F), visual=trimesh.visual.TextureVisuals(uv=np.array(U), material=pm), process=False)
    scene.add_geometry(m, node_name=name, geom_name=name)
out = ROOT + '/Assets/StreamingAssets/models/level0.glb'
glb = trimesh.exchange.gltf.export_glb(scene, include_normals=False)
open(out, 'wb').write(glb); print('glb', out, len(glb) // 1024, 'KB')

# ---- xuất dữ liệu C#
def arr(name, rows, fmt):
    return f'        public static readonly float[] {name} = {{ ' + ', '.join(fmt % v for r in rows for v in r) + ' };\n'
cs = '''// Tự sinh bởi Tools/tao_map_backrooms/tao_map.py từ original_backrooms.glb (Huuxloc, CC BY 4.0). Đừng sửa tay.
namespace TDM.Core
{
    public static class Level0Data
    {
'''
cs += f'        public const float W = {W:.3f}f, D = {D:.3f}f, CEIL = {CEIL:.3f}f, PX = {PX:.3f}f, PZ = {PZ:.3f}f;\n'
cs += '        // hộp va chạm: x0, z0, x1, z1, y0, y1\n' + arr('WALLS', rects, '%.2ff')
cs += '        // cửa giữa các bản: x, z, trục (1 = vách dọc theo z)\n' + arr('DOORS', doors, '%.2ff')
cs += '        // lối ra: x, z, hướng ra ngoài (1 = bắc)\n' + arr('EXITS', exits, '%.2ff')
cs += arr('PROPS', props, '%.2ff') + arr('TASKS', tasks, '%.2ff') + arr('GUNS', guns, '%.2ff')
cs += f'        public static readonly float[] CUB = {{ {cub_spawn[0]:.2f}f, {cub_spawn[1]:.2f}f }}, MON = {{ {mon_spawn[0]:.2f}f, {mon_spawn[1]:.2f}f }};\n'
cs += '    }\n}\n'
open(ROOT + '/Assets/TheDeadlyMonkey/Core/Level0Data.cs', 'w').write(cs)
json.dump({'W': W, 'D': D, 'CEIL': CEIL, 'rects': rects, 'doors': doors, 'exits': exits, 'props': props, 'tasks': tasks, 'guns': guns, 'cub': cub_spawn, 'mon': mon_spawn}, open('/tmp/b29/map.json', 'w'))
# ---- ảnh kiểm tra nhìn từ trên: hình tường (trắng), hộp va chạm (đỏ), cửa, đồ
S = 4; im = Image.new('RGB', (GX * S // 2, GZ * S // 2), (20, 18, 10)); px = im.load()
from PIL import ImageDraw
dr = ImageDraw.Draw(im)
def P(x, z): i, j = gi(x, z); return i * S // 2, (GZ - j) * S // 2
for r in rects: dr.rectangle([P(r[0], r[3]), P(r[2], r[1])], outline=(200, 40, 40), fill=(120, 30, 30) if r[5] - r[4] > 3 else (60, 60, 160))
for i, j in np.argwhere(occ):
    x, z = gw(i, j); a, b = P(x, z); dr.point((a, b), fill=(255, 255, 255))
for x, z in props: a, b = P(x, z); dr.ellipse([a - 4, b - 4, a + 4, b + 4], fill=(240, 200, 40))
for x, z in tasks: a, b = P(x, z); dr.rectangle([a - 6, b - 6, a + 6, b + 6], fill=(40, 220, 80))
for x, z, _ in exits: a, b = P(x, z); dr.rectangle([a - 8, b - 8, a + 8, b + 8], fill=(40, 120, 255))
a, b = P(*cub_spawn); dr.ellipse([a - 7, b - 7, a + 7, b + 7], fill=(255, 140, 0)); a, b = P(*mon_spawn); dr.ellipse([a - 7, b - 7, a + 7, b + 7], fill=(255, 0, 255))
im.save('/tmp/b29/top_map.png'); print('ok')
