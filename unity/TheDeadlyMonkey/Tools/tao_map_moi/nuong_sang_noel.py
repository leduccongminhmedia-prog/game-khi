# Nướng lại ánh sáng cho map Noel (xmas): sàn thảm mới có tuyết phủ tự nhiên, đèn màu hắt sáng thật lên tường, ốp gỗ, vòng lá, dây lá.
# Bản gốc đã có sáng trong màu đỉnh nhưng rất phẳng, còn sàn là 9 ảnh lớn 72 x 54 m bị mờ khi nhìn gần.
# Chạy: python3 nuong_sang_noel.py <Xmas-Hall.glb gốc> <Xmas-Hall.json> <Rug.png của gói Blackout> <map-xmas.glb ra>
import io, json, math, os, sys, time
import numpy as np
from PIL import Image, ImageDraw
from scipy.ndimage import gaussian_filter
from scipy.spatial import cKDTree
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import nuong_sang as ns
import trang_tri_blackout as tt
from trang_tri_blackout import CELL, NCELL, Bag, fbm, ss

SNOW1, SNOW2, SNOW3, BANK, DRIP1, DRIP2, RING, GRIME, WREATH, SWAG, P_LOST, P_RULES, P_XMAS, PAPER, CLAW, VENT = range(16)
RA, RB, RD = 11.0, 12.85, 2.0          # Def.raiseA / raiseB / raiseD của map xmas
FL, CEIL = 7.2, 13.0
C9 = {'C9_0': (1, .04, .05), 'C9_1': (.06, 1, .12), 'C9_2': (.10, .22, 1), 'C9_3': (1, .55, .04), 'C9_4': (.75, .06, 1), 'C9_5': (1, .22, .03)}
LIGHT = {'light': ((1.0, .90, .70), 26.0, True), 'L2_Lamp': ((1.0, .72, .38), 40.0), **{k: (v, 24.0) for k, v in C9.items()}}
AMB = np.array([.135, .145, .170], np.float32); MID = 0.56
TINT = {'wood': np.array([1.15, .62, .55]), 'iron': np.array([.55, .42, .25])}
PAPER_TINT = np.array([1.08, .93, .84], np.float32)


def atlas():
    base = Image.open(io.BytesIO(tt.make_atlas())); rs = np.random.default_rng(21); W = CELL * NCELL; im = Image.new('RGBA', (W, W))
    for dst, src in ((DRIP1, tt.DRIP1), (DRIP2, tt.DRIP2), (RING, tt.RING), (GRIME, tt.GRIME), (P_LOST, tt.P_LOST), (P_RULES, tt.P_RULES), (PAPER, tt.PAPER), (CLAW, tt.CLAW), (VENT, tt.VENT)):
        x, y = src % NCELL * CELL, src // NCELL * CELL; im.paste(base.crop((x, y, x + CELL, y + CELL)), (dst % NCELL * CELL, dst // NCELL * CELL))
    def paste(k, c): im.paste(c, (k % NCELL * CELL, k // NCELL * CELL))
    y, x = np.mgrid[0:CELL, 0:CELL] / (CELL - 1.0); r = np.hypot(x - .5, y - .5) * 2
    def snow(k, h):  # h: độ dày tuyết 0..1; bóng xanh nhẹ ở mép và chỗ trũng
        gx, gy = np.gradient(gaussian_filter(h, 3)); sh = np.clip(.93 + (gx + gy * .6) * 11, .66, 1.0) - .05 * rs.random((CELL, CELL)) ** 3
        c = np.zeros((CELL, CELL, 4), np.uint8); c[..., 0] = 236 * sh; c[..., 1] = 242 * sh; c[..., 2] = np.clip(252 * (sh * .8 + .2), 0, 255); c[..., 3] = ss(.30, .46, h + (rs.random((CELL, CELL)) - .5) * .10) * 245; paste(k, Image.fromarray(c))
    for k in (SNOW1, SNOW2, SNOW3): snow(k, np.clip(fbm(rs, octs=(3, 6, 12, 24, 48, 96)) * 1.5 - .12 - .62 * ss(.25, 1, r), 0, 1) * ss(1, .9, r))
    snow(BANK, np.clip((fbm(rs, octs=(4, 8, 16, 32, 64)) * .75 + .42 - (1 - y) * 1.05), 0, 1) * ss(0, .1, x) * ss(0, .1, 1 - x))  # dải tuyết dồn sát chân tường (cạnh dưới ảnh = sát tường)
    def needles(d, cx, cy, a, n, ln):
        for _ in range(n):
            t = a + rs.normal(0, 1.0); g = int(rs.integers(48, 118)); l = ln * rs.uniform(.6, 1.2); d.line([cx, cy, cx + math.cos(t) * l, cy + math.sin(t) * l], fill=(int(g * .42), g, int(g * .5), 255), width=3)
    red, gold = (176, 26, 22, 255), (222, 170, 62, 255)
    def ball(d, cx, cy, q, c): d.ellipse([cx - q, cy - q, cx + q, cy + q], fill=c); d.ellipse([cx - q * .5, cy - q * .6, cx - q * .05, cy - q * .15], fill=tuple(min(255, v + 80) for v in c[:3]) + (255,))
    def bow(d, cx, cy, s):
        for g in (-1, 1): d.polygon([(cx, cy), (cx + g * s, cy - s * .62), (cx + g * s, cy + s * .42)], fill=red); d.polygon([(cx, cy), (cx + g * s * .3, cy + s * 1.25), (cx + g * s * .72, cy + s * 1.05)], fill=(142, 18, 16, 255))
        d.ellipse([cx - s * .22, cy - s * .22, cx + s * .22, cy + s * .22], fill=(206, 44, 36, 255))
    c = Image.new('RGBA', (CELL, CELL), (30, 62, 32, 0)); d = ImageDraw.Draw(c)
    for i in range(420): a = rs.uniform(0, 6.283); q = 165 + rs.normal(0, 22); needles(d, 256 + q * math.cos(a), 256 + q * math.sin(a), a + rs.choice([-1, 1]) * .9, 5, 44)
    for i in range(11): a = i / 11 * 6.283 + .3; ball(d, 256 + 168 * math.cos(a), 256 + 168 * math.sin(a), 15, red if i % 2 else gold)
    bow(d, 256, 414, 74); paste(WREATH, c)
    c = Image.new('RGBA', (CELL, CELL), (30, 62, 32, 0)); d = ImageDraw.Draw(c); f = lambda t: 110 + 250 * 4 * t * (1 - t)  # một nhịp dây lá võng
    for t in np.linspace(0, 1, 240): needles(d, t * 511, f(t), math.pi / 2 * rs.choice([-1, 1]), 7, 40)
    for i, t in enumerate(np.linspace(.09, .91, 8)): ball(d, t * 511, f(t) + 8, 15, red if i % 2 else gold)
    for e in (0, 511): bow(d, e, 112, 50)
    paste(SWAG, c)
    c = Image.new('RGBA', (CELL, CELL)); d = ImageDraw.Draw(c); from PIL import ImageFont; F = lambda s: ImageFont.truetype(os.path.join(tt.FONTS, 'Anton-Regular.ttf'), s)
    d.rectangle([66, 16, 446, 496], fill=(148, 28, 22, 255)); d.rectangle([82, 32, 430, 480], outline=(226, 208, 164, 255), width=6)
    for t, yy, s, col in (('OFFICE', 92, 62, (232, 218, 180, 255)), ('PARTY', 178, 100, (232, 218, 180, 255)), ('DEC 24', 390, 70, (226, 176, 72, 255)), ('NOBODY WENT HOME', 450, 36, (232, 218, 180, 255))): d.text((256, yy), t, font=F(s), fill=col, anchor='mm')
    for i in range(3): d.polygon([(256, 238 + i * 26), (256 - 34 - i * 14, 288 + i * 26), (256 + 34 + i * 14, 288 + i * 26)], fill=(36, 84, 48, 255))
    a = np.asarray(c).astype(float); a[..., :3] *= (.74 + .4 * fbm(rs))[..., None]; paste(P_XMAS, Image.fromarray(np.clip(a, 0, 255).astype(np.uint8)))
    o = io.BytesIO(); im.save(o, 'PNG', compress_level=6); return o.getvalue()


def decor(L, taken):
    rs = np.random.default_rng(9); B = Bag(); U = np.array([0, 1., 0]); ox, oz = L['W'] / 2, L['D'] / 2; dec = B.decal
    snowed = []                                                                          # các mảng tuyết đã đặt: không cho chồng nhau (hai lớp trong suốt chồng khít bị loang tam giác)
    def free(p, q):
        if any(abs(p[1] - a[1]) < 1 and math.hypot(p[0] - a[0], p[2] - a[2]) < q + b for a, b in snowed): return False
        snowed.append((p, q)); return True
    bank = lambda p, r, n, w, d: free(p, w * .42) and dec(BANK, p, r if np.cross(r, n)[1] > 0 else -r, n, w, d)  # cạnh dưới ảnh (tuyết dày) nằm sát tường
    walls = [(b[0] - ox, b[1] - oz, b[2] - ox, b[3] - oz, b[4], b[5]) for b in L['blocks'] if b[6] == 'wall']
    tree = cKDTree(taken); mine = []; clear = lambda c, d: tree.query(c)[0] > d and all(np.linalg.norm(c - m) > d + .75 for m in mine)
    solid = lambda x, z: any(a - .02 < x < c + .02 and b - .02 < z < d + .02 for a, b, c, d, y0, y1 in walls if y0 > 7 and y1 > 12.9)
    posters = [P_LOST, P_XMAS, P_RULES, VENT]; pi = 0; ng = 0
    for a, b, c, d, y0, y1 in walls:
        if y0 < 7 or y0 > 8: continue
        full = y1 > 12.9; sx, sz = c - a, d - b; ln = max(sx, sz); alongx = sx >= sz
        if ln < 1.2: continue
        for sg in (-1, 1):
            n = np.array([0, 0, sg]) if alongx else np.array([sg, 0, 0]); cx, cz = (a + c) / 2, (b + d) / 2; h = (sz if alongx else sx) / 2; o = np.array([cx, 0, cz]) + n * h
            if abs(o[0]) > 108.1 or abs(o[2]) > 81.1: continue                         # mặt ngoài map
            r = np.cross(U, n); r = r.astype(float)
            m = o + n * .4
            if solid(m[0], m[2]): continue
            if full:                                                                     # ốp gỗ + nẹp vàng đồng (một mặt trước và nẹp nổi)
                e = n * .03; q = lambda y, s: o + e + U * y + r * s * ln / 2
                B.quad('wood', [q(FL + .1, -1), q(FL + .1, 1), q(FL + 1.16, 1), q(FL + 1.16, -1)], n, [(FL * .5, 0), (FL * .5, ln * .5), (FL * .5 + .55, ln * .5), (FL * .5 + .55, 0)])
                lo = np.minimum(o - r * ln / 2, o + r * ln / 2); hi = np.maximum(o - r * ln / 2, o + r * ln / 2)
                def bar(y, t, ex): p, g = lo.copy(), hi.copy(); f = n * ex; v = lambda w, yy, s: o + f * w + U * yy + r * s * ln / 2; [B.quad('iron', [v(w0, y0_, -1), v(w0, y0_, 1), v(w1, y1_, 1), v(w1, y1_, -1)], nn, [(0, 0), (ln * .5, 0), (ln * .5, .05), (0, .05)]) for w0, y0_, w1, y1_, nn in ((1, y, 1, y + t, n), (1, y + t, 0, y + t, U))]  # chỉ mặt trước và mặt trên
                bar(FL + 1.16, .08, .065)
                for s in (-1, 1): z = lambda w, y: o + r * s * ln / 2 + n * w + U * y; B.quad('iron', [z(0, FL + .1), z(.065, FL + .1), z(.065, FL + 1.24), z(0, FL + 1.24)], r * s, [(0, 0), (.03, 0), (.03, .5), (0, .5)])  # bịt hai đầu, nhìn ngang không thấy hở
                k = max(1, round(ln / 1.8))
                for i in range(k + 1): p = o + r * (-ln / 2 + ln * i / k); f = p + n * .045; z = lambda s, y: f + r * s * .03 + U * y; B.quad('iron', [z(-1, FL + .1), z(1, FL + .1), z(1, FL + 1.16), z(-1, FL + 1.16)], n, [(0, 0), (.03, 0), (.03, .5), (0, .5)])
            for _ in range(int(rs.poisson(ln / (7 if full else 9)))):                                          # tuyết dồn chân tường
                w = rs.uniform(2.2, 4.6); t = rs.uniform(-ln / 2, ln / 2); dp = rs.uniform(1.0, 1.9); p = o + r * t + n * (dp / 2 + .03) + U * (FL + .014 + rs.uniform(0, .003))
                bank(p, r, n, min(w, ln), dp)
            if not full: continue
            o = o + n * .014
            for _ in range(int(rs.poisson(ln / 9))):
                w, hh = rs.uniform(1.2, 2.6), rs.uniform(1.2, 2.4)
                if ln > w: t = rs.uniform(-ln / 2 + w / 2, ln / 2 - w / 2); dec(int(rs.choice([DRIP1, DRIP2])), o + r * t + U * (CEIL - .15 - hh / 2), r, U, w, hh)
            if ln >= 5 and rs.random() < .85 and ng < 90:                                                     # dây lá võng, vòng lá ở giữa
                k = int(ln // 2.6); y = FL + 3.25
                ok = all(clear(o + r * (-ln / 2 + ln * (i + .5) / k) + U * y, 1.45) for i in range(k))
                if ok: ng += 1; mine += [o + r * (-ln / 2 + ln * (i + .5) / k) + U * y for i in range(k)]; [dec(SWAG, o + r * (-ln / 2 + ln * (i + .5) / k) + U * y + n * .006, r, U, ln / k, 1.15) for i in range(k)]
            elif ln >= 2.4 and rs.random() < .45:
                p = o + U * (FL + 2.75)
                if clear(p, .9): dec(WREATH, p + n * .006, r, U, 1.35, 1.35); mine.append(p)
            for _ in range(int(rs.poisson(ln / 11))):
                t = rs.uniform(-ln / 2 + .8, ln / 2 - .8) if ln > 1.7 else 0; k = posters[pi % 4]; p = o + r * t + U * (FL + (2.2 if k != VENT else 3.1))
                if clear(p, 1.15): dec(k, p + n * .004, r, U, 1.15, 1.15); pi += 1; mine.append(p)
    for sx, sz in ((0, -1), (0, 1), (-1, 0), (1, 0)):                                                        # sảnh dưới: dây lá quanh bốn tường
        n = np.array([-sx, 0, -sz]); r = np.cross(U, n).astype(float); o = np.array([sx, 0, sz]) * 17.98
        for i in range(13): dec(SWAG, o + r * (-16.8 + i * 2.8) + U * 5.6 + n * .01, r, U, 2.8, 1.25)
        for i in (-2, -1, 1, 2):
            p = o + r * i * 5.6 + U * 4.45 + n * .012
            if clear(p, .8): dec(WREATH, p, r, U, 1.3, 1.3)
    inwall = lambda x, z, w: any(a - w < x < c + w and b - w < z < d + w for a, b, c, d, y0, y1 in walls if y0 > 7)
    void = lambda x, z, w: abs(x) < 18 + w and abs(z) < 18 + w
    def flat(k, x, y, z, w, up=1):
        a = rs.uniform(0, 6.28); c, s = math.cos(a), math.sin(a); dec(k, (x, y, z), (c, 0, s), (s, 0, -c) if up > 0 else (-s, 0, c), w, w)
    def spots(n, w0, w1, k=.3):
        while n:
            w = rs.uniform(w0, w1); x, z = rs.uniform(-105, 105), rs.uniform(-78, 78)
            if void(x, z, w * .7) or inwall(x, z, w * k): continue
            n -= 1; yield x, z, w
    for i, (x, z, w) in enumerate(spots(250, 2.5, 6.5)):
        if free((x, FL, z), w * .45): flat(int(rs.integers(0, 3)), x, FL + .010 + i * 1.5e-5, z, w)
    for x, z, w in spots(120, 3, 6, .0): flat(GRIME, x, FL + .007, z, w)
    for x, z, w in spots(70, .7, 1.1): flat(PAPER, x, FL + .019, z, w)
    for x, z, w in spots(110, 2, 4.2, .0): flat(RING, x, CEIL - .012, z, w, -1)
    for i in range(26):
        x, z, w = rs.uniform(-14, 14), rs.uniform(-14, 14), rs.uniform(2.5, 5.5)
        if free((x, 0, z), w * .45): flat(int(rs.integers(0, 3)), x, .010 + i * 1.5e-5, z, w)
    for i in range(26):                                                                                      # tuyết trên ban công quanh sảnh
        a, b = rs.uniform(-15.5, 15.5), rs.choice([-1, 1]) * rs.uniform(14.9, 16.6); c = (a, FL + .012 + i * 2e-5, b) if i % 2 else (b, FL + .012 + i * 2e-5, a); w = rs.uniform(1.6, 2.6)
        if free(c, w * .45): flat(int(rs.integers(0, 3)), *c, w)
    for sx, sz in ((0, -1), (0, 1), (-1, 0), (1, 0)):
        n = np.array([-sx, 0, -sz]); r = np.cross(U, n).astype(float)
        for _ in range(7): p = np.array([sx, 0, sz]) * 17.95 + r * rs.uniform(-15, 15) + n * .85 + U * .015; bank(p, r, n, rs.uniform(3, 5), 1.7)
    return {m: tuple(np.array(a, np.int64 if i == 3 else np.float64) for i, a in enumerate(v)) for m, v in B.d.items()}


def main():
    src, lay, rug, out = sys.argv[1:5]; t0 = time.time(); j, bn = ns.load(src); L = json.load(open(lay, encoding='utf-8')); mats = [m['name'] for m in j['materials']]
    lift = lambda y: np.where(y <= RA, y, np.where(y >= RB, y + RD, RA + (y - RA) * (RB + RD - RA) / (RB - RA)))
    def newmat(name, raw, mime, **k):
        j['images'].append({'name': name, 'mimeType': mime, '_raw': raw}); j['textures'].append({'source': len(j['images']) - 1})
        j['materials'].append({'name': name, 'pbrMetallicRoughness': {'baseColorTexture': {'index': len(j['textures']) - 1}, 'metallicFactor': 0, 'roughnessFactor': 1}, **k}); mats.append(name); return len(mats) - 1
    fl = newmat('N_floor', open(rug, 'rb').read(), 'image/png'); newmat('N_decal', atlas(), 'image/png', alphaMode='BLEND')
    prims = []; near = []; oldP, oldL = [], []
    for i, n in enumerate(j['nodes']):
        if 'mesh' not in n: continue
        W = ns.local(n)
        for p in j['meshes'][n['mesh']]['primitives']:
            A = p['attributes']; P = ns.acc(j, bn, A['POSITION']).astype(np.float64); mi = p['material']; nm = mats[mi]; col = ns.acc(j, bn, A['COLOR_0'])[:, :3].astype(np.float64); wp = P @ W[:3, :3].T + W[:3, 3]
            uv = ns.acc(j, bn, A['TEXCOORD_0']).astype(np.float64) if 'TEXCOORD_0' in A else np.zeros((len(P), 2)); N = ns.acc(j, bn, A['NORMAL']).astype(np.float64)
            T = ns.acc(j, bn, p['indices']).reshape(-1, 3).astype(np.int64) if 'indices' in p else np.arange(len(P)).reshape(-1, 3)
            if nm == 'L2_Lamp':  # hai đèn ống sảnh dưới đè ngang biển B2: bỏ
                m = wp[T].mean(1); T = T[~((np.abs(m[:, 2]) > 17.5) & (np.abs(np.abs(m[:, 0] - np.sign(m[:, 2]) * .55) - 6.45) < 1.6) & (m[:, 0] * m[:, 2] > 0) & (m[:, 1] < 4.2))]
            if nm.startswith('Carpet_') or nm == 'frost': mi = fl; uv = wp[:, [0, 2]] / 3.2; col[:] = 1
            elif nm in ('paper', 'tile'): oldP.append(wp); oldL.append(col.mean(1))
            elif mi != fl: near.append(wp[np.abs(wp[:, 1] - CEIL) > .3])
            prims.append([i, mi, P, N, uv, T, W, col])
    root = j['scenes'][j.get('scene', 0)]['nodes']
    for name, (P, N, U, T) in decor(L, np.concatenate(near)).items():
        name = 'N_decal' if name == 'B_decal' else name; j['nodes'].append({'name': 'Decor49 ' + name}); root.append(len(j['nodes']) - 1)
        prims.append([len(j['nodes']) - 1, mats.index(name), P, N, U, T, np.eye(4), None])
    # màu gốc của đồ đạc (bản cũ lưu màu x ánh sáng): chia cho ánh sáng cũ của tường / trần gần nhất
    kd = cKDTree(np.concatenate(oldP)); ol = np.concatenate(oldL)
    WP, WN, TT, TM, SO, AL = [], [], [], [], [], []; off = 0
    tex = {}
    for k, m in enumerate(j['materials']):
        tx = m.get('pbrMetallicRoughness', {}).get('baseColorTexture'); c = np.ones(3)
        if tx:
            im = j['images'][j['textures'][tx['index']]['source']]; v = j['bufferViews'][im['bufferView']] if '_raw' not in im else None
            raw = im['_raw'] if v is None else bn[v.get('byteOffset', 0):v.get('byteOffset', 0) + v['byteLength']]; c = ((np.asarray(Image.open(io.BytesIO(raw)).convert('RGB').resize((32, 32), Image.BOX), np.float32) / 255) ** 2.2).mean((0, 1))
        tex[k] = c
    for q in prims:
        i, mi, P, N, uv, T, W, col = q; nm = mats[mi]; emi = nm in LIGHT; big = 2.2 if nm == 'N_floor' else 2.4 if nm == 'N_decal' else 2.4 if col is None or nm in ('paper', 'wood') else 1e9
        if col is None: a = np.ones((len(P), 3)) * TINT.get(nm, 1)
        elif emi: a = col / ns.SCALE  # đèn không bị LevelView nhân sáng lên: giữ màu bóng đậm
        elif nm == 'N_floor': a = np.ones_like(col) * (1.55, 1.42, 1.15)
        elif nm == 'tile': a = np.ones_like(col)
        elif nm == 'paper': a = np.ones_like(col) * PAPER_TINT
        else: wp = P @ W[:3, :3].T + W[:3, 3]; a = np.clip(col / np.maximum(ol[kd.query(wp, k=6, workers=4)[1]].mean(1, keepdims=True), .18), 0, 1)
        if big < 1e8:  # chẻ nhỏ: ghép màu gốc vào uv để nội suy cùng nhau
            P, N, UA, T = ns.tess(P, N, np.concatenate([uv, a], 1), T, W, big); uv, a = UA[:, :2], UA[:, 2:]
        q[2:6] = P, N, uv, T; q[7] = a; wp = P @ W[:3, :3].T + W[:3, 3]; wp[:, 1] = lift(wp[:, 1]); wn = N @ np.linalg.inv(W[:3, :3]); wn /= np.linalg.norm(wn, axis=1, keepdims=True) + 1e-9
        WP.append(wp); WN.append(wn); TT.append(T + off); off += len(P); TM.append(np.full(len(T), mi)); so = nm != 'N_decal'; SO.append(np.full(len(T), so))
        if so: AL.append(np.zeros((len(T), 3)) if emi else np.minimum(a[T].mean(1) * tex[mi], .8))
    for k in sorted(set(q[1] for q in prims)): print(mats[k], sum(len(q[5]) for q in prims if q[1] == k), end='  ')
    P, N, T, TM, SO, AL = (np.concatenate(v) for v in (WP, WN, TT, TM, SO, AL)); print('đỉnh', len(P), 'tam giác', len(T), '%.0fs' % (time.time() - t0), flush=True)
    X, inv = ns.light(P, N, T, TM, SO, mats, AL.astype(np.float32), LIGHT, t0, zone=(19, 19), amb=AMB)
    X = X * MID / np.median(X[inv[T[np.isin(TM, [fl, mats.index('paper')])]]].max(2)); C = ns.squash(X)[inv] * np.concatenate([q[7] for q in prims])
    for q in prims:
        if mats[q[1]] not in LIGHT: q.pop()
    # bỏ ảnh / vật liệu sàn cũ không còn dùng (giữ thứ tự vật liệu)
    use = {q[1] for q in prims}
    for k, m in enumerate(j['materials']):
        if k not in use: m.pop('pbrMetallicRoughness', None)
    img = sorted({j['textures'][m['pbrMetallicRoughness']['baseColorTexture']['index']]['source'] for m in j['materials'] if 'baseColorTexture' in m.get('pbrMetallicRoughness', {})}); re = {o: k for k, o in enumerate(img)}
    j['images'] = [j['images'][o] for o in img]; j['textures'] = [{**t, 'source': re.get(t['source'], 0)} for t in j['textures']]
    ns.write(out, j, bn, prims, mats, C, LIGHT, {}, t0)


if __name__ == '__main__': main()
