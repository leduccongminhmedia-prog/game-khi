# Nướng sáng cho map Mất Điện: tính trước ánh sáng (đèn ống, đèn hổ phách, đèn đỏ, đèn xanh), bóng và ánh sáng dội
# rồi ghi vào màu đỉnh COLOR_0 của GLB. Lúc chơi không tốn thêm phép tính nào.
# Cần: pip install numpy scipy pillow embreex
# Chạy: python3 nuong_sang.py <Blackout.glb gốc> <Layout.json> <map-blackout.glb ra> [raiseA,raiseB,raiseD]
#   raise: cùng ba số Def.raiseA / raiseB / raiseD trong Core (tường kéo cao lúc chạy); vị trí ghi ra vẫn là vị trí gốc.
import json, os, struct, sys, time
from multiprocessing import get_context
import numpy as np
from scipy.spatial import cKDTree
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from trang_tri_blackout import build_decor, make_atlas

SCALE = 2.0                       # COLOR_0 lưu ánh sáng / SCALE (LevelView nhân lại): đủ chỗ cho vùng sáng hơn 1
EDGE = {'B_Paper': 1.9, 'B_Rug': 1.9, 'B_Concrete': 1.6, 'B_Ceil': 2.6, 'B_decal': 2.2, 'B_green': 2.4}; EDGE_DEF = 5.0  # chẻ thưa: nhiều tam giác nhỏ làm card màn hình chậm hẳn (bản đầu 0,9 m: FPS còn một nửa)
LIGHT = {'B_Tube': ((1.0, 0.92, 0.74), 30.0, True), 'B_Amber': ((1.0, 0.42, 0.08), 60.0), 'B_Red': ((1.0, 0.06, 0.03), 70.0), 'B_Mint': ((0.10, 1.0, 0.55), 45.0)}
AMB = np.array([0.150, 0.158, 0.165], np.float32)  # nền tối thiểu (nhân với độ thoáng) để không góc nào đen kịt
MID = 0.40; TINT = {'B_green': np.array([1.25, 1.5, 1.3])}  # MID: độ sáng của đỉnh trung vị; TINT: đồ trang trí sơn sáng hơn ảnh gốc
NRAY = 64; NEAR = 18; RANGE = 26.0


# ---------------------------------------------------------------- đọc GLB
CT = {5120: np.int8, 5121: np.uint8, 5122: np.int16, 5123: np.uint16, 5125: np.uint32, 5126: np.float32}
NC = {'SCALAR': 1, 'VEC2': 2, 'VEC3': 3, 'VEC4': 4}


def load(path):
    b = open(path, 'rb').read(); n = struct.unpack('<I', b[12:16])[0]
    j = json.loads(b[20:20 + n]); return j, b[20 + n + 8:]


def acc(j, bn, i):
    a = j['accessors'][i]; v = j['bufferViews'][a['bufferView']]; t = CT[a['componentType']]; c = NC[a['type']]
    o = v.get('byteOffset', 0) + a.get('byteOffset', 0); st = v.get('byteStride', 0); sz = np.dtype(t).itemsize * c
    if st and st != sz:
        r = np.frombuffer(bn, np.uint8, a['count'] * st - (st - sz), o)
        r = np.lib.stride_tricks.as_strided(r, (a['count'], sz), (st, 1)).copy().view(t)
    else: r = np.frombuffer(bn, t, a['count'] * c, o)
    r = r.reshape(-1, c)
    return r.astype(np.float32) / np.iinfo(t).max if a.get('normalized') else r


def local(n):
    if 'matrix' in n: return np.array(n['matrix'], float).reshape(4, 4).T
    x, y, z, w = n.get('rotation', [0, 0, 0, 1]); M = np.eye(4)
    M[:3, :3] = np.array([[1 - 2 * (y * y + z * z), 2 * (x * y - z * w), 2 * (x * z + y * w)], [2 * (x * y + z * w), 1 - 2 * (x * x + z * z), 2 * (y * z - x * w)],
                          [2 * (x * z - y * w), 2 * (y * z + x * w), 1 - 2 * (x * x + y * y)]]) * np.array(n.get('scale', [1, 1, 1]))
    M[:3, 3] = n.get('translation', [0, 0, 0]); return M


# ---------------------------------------------------------------- chia nhỏ tam giác: chẻ đôi mọi cạnh dài hơn L (hai mặt kề nhau chẻ cùng chỗ nên không hở)
def tess(P, N, U, T, W, L):
    WP = P @ W[:3, :3].T + W[:3, 3]
    for _ in range(40):
        e = np.stack([np.linalg.norm(WP[T[:, (k + 1) % 3]] - WP[T[:, k]], axis=1) for k in range(3)], 1)
        k = e.argmax(1); big = e[np.arange(len(T)), k] > L
        if not big.any(): break
        t = T[big]; k = k[big]; r = np.arange(len(t)); a, b, c = t[r, k], t[r, (k + 1) % 3], t[r, (k + 2) % 3]
        key = np.sort(np.stack([a, b], 1), 1); uq, inv = np.unique(key, axis=0, return_inverse=True); inv = inv.ravel(); m = len(P) + inv
        mid = lambda A: np.concatenate([A, (A[uq[:, 0]] + A[uq[:, 1]]) / 2])
        P, U, WP, N = mid(P), mid(U), mid(WP), mid(N)
        T = np.concatenate([T[~big], np.stack([a, m, c], 1), np.stack([m, b, c], 1)])
    return P, N, U, T


# ---------------------------------------------------------------- bắn tia (mỗi tiến trình một phần đỉnh)
G = {}


def scene():
    from embreex import rtcore_scene as rs
    from embreex.mesh_construction import TriangleMesh
    if 'sc' not in G: G['sc'] = rs.EmbreeScene(); TriangleMesh(G['sc'], G['tri'])
    return G['sc']


def basis(n):
    s = np.where(n[:, 2] >= 0, 1.0, -1.0); a = -1 / (s + n[:, 2]); b = n[:, 0] * n[:, 1] * a
    return np.stack([1 + s * n[:, 0] ** 2 * a, s * b, -s * n[:, 0]], 1), np.stack([b, s + n[:, 1] ** 2 * a, -n[:, 1]], 1)


def job(rng):
    a, b = rng; sc = scene(); P = G['P'][a:b]; N = G['N'][a:b]; n = len(P); rs = np.random.default_rng(a + 1)
    O = (P + N * 0.02).astype(np.float32); E = np.zeros((n, 3), np.float32)
    # trực tiếp: các cụm đèn góp nhiều nhất, mỗi cụm 3 điểm ngẫu nhiên trên mặt đèn
    lp, ln, le = G['lp'], G['ln'], G['le']; S = lp.shape[1]
    d = lp[:, 0][None] - O[:, None]; r2 = (d ** 2).sum(2) + 0.05; r = np.sqrt(r2)
    w = le.max(1)[None] * np.clip((d * N[:, None]).sum(2) / r + 0.25, 0, 1) / r2; w[r > RANGE] = 0
    pick = np.argpartition(-w, NEAR, axis=1)[:, :NEAR]
    for q in range(NEAR):
        li = pick[:, q]
        for s in rs.permutation(S)[:3]:
            D = lp[li, s] - O; q2 = (D ** 2).sum(1); q1 = np.sqrt(q2) + 1e-6; D = D / q1[:, None]
            g = np.clip((D * N).sum(1), 0, None) * np.clip(-(D * ln[li, s]).sum(1), 0, None) / np.maximum(q2, 0.12)
            on = np.flatnonzero((g > 1e-6) & (w[np.arange(n), li] > 0))
            if not len(on): continue
            dist = np.full(len(on), 1e6, np.float32)
            h = sc.run(O[on], D[on].astype(np.float32), dists=dist, query='DISTANCE')
            vis = h >= q1[on] - 0.06; on = on[vis]
            E[on] += (le[li[on]] * (g[on] / np.pi / 3)[:, None]).astype(np.float32)
    # bán cầu: tia phân bố cosin, xoay ngẫu nhiên từng đỉnh
    i = np.arange(NRAY); u = (i + 0.5) / NRAY; ph = i * 2.399963; sn = np.sqrt(u); loc = np.stack([sn * np.cos(ph), sn * np.sin(ph), np.sqrt(1 - u)], 1)
    t1, t2 = basis(N); an = rs.random(n) * 6.2832; ca, sa = np.cos(an)[:, None], np.sin(an)[:, None]; b1 = t1 * ca + t2 * sa; b2 = t2 * ca - t1 * sa
    D = (loc[None, :, 0, None] * b1[:, None] + loc[None, :, 1, None] * b2[:, None] + loc[None, :, 2, None] * N[:, None]).astype(np.float32)
    res = sc.run(np.repeat(O, NRAY, 0), D.reshape(-1, 3), output=1)
    hit = res['primID'].reshape(n, NRAY).astype(np.int32); tf = res['tfar'].reshape(n, NRAY); ok = hit >= 0
    back = ok & ((D * G['fn'][np.maximum(hit, 0)]).sum(2) > 0)
    ao = np.where(ok, np.clip(tf / 3.2, 0, 1), 1).mean(1)
    hit[back] = -1
    return E, hit, ao.astype(np.float32), (back & (tf < 1.5)).mean(1) > 0.25


def sign_boxes(j, bn):  # khung bao + pháp tuyến các chữ số phòng, EXIT, SECTOR (node Sign...)
    par = {c: i for i, n in enumerate(j['nodes']) for c in n.get('children', [])}; r = []
    world = lambda i: world(par[i]) @ local(j['nodes'][i]) if i in par else local(j['nodes'][i])
    for i, n in enumerate(j['nodes']):
        if 'mesh' in n and n.get('name', '').startswith('Sign'):
            A = j['meshes'][n['mesh']]['primitives'][0]['attributes']; W = world(i); P = acc(j, bn, A['POSITION']) @ W[:3, :3].T + W[:3, 3]
            r.append((P.min(0), P.max(0), np.round((acc(j, bn, A['NORMAL']) @ W[:3, :3].T).mean(0))))
    return r


def main():
    src, lay, out = sys.argv[1:4]; ra, rb, rd = [float(x) for x in sys.argv[4].split(',')] if len(sys.argv) > 4 else (1e9, 2e9, 0)
    t0 = time.time(); j, bn = load(src); L = json.load(open(lay, encoding='utf-8'))
    lift = lambda y: np.where(y <= ra, y, np.where(y >= rb, y + rd, ra + (y - ra) * (rb + rd - ra) / (rb - ra)))
    mats = [m['name'] for m in j['materials']]
    # đồ trang trí: thêm node + vật liệu decal
    atlas = make_atlas(); dec = build_decor(L, sign_boxes(j, bn))
    j['images'].append({'name': 'Decal', 'mimeType': 'image/png', '_raw': atlas}); j['textures'].append({'source': len(j['images']) - 1, 'sampler': 0} if j.get('samplers') else {'source': len(j['images']) - 1})
    j['materials'].append({'name': 'B_decal', 'alphaMode': 'BLEND', 'pbrMetallicRoughness': {'baseColorTexture': {'index': len(j['textures']) - 1}, 'metallicFactor': 0, 'roughnessFactor': 1}}); mats.append('B_decal')
    def seen(name, P, N, T, W):  # bỏ các mặt không bao giờ nhìn thấy (mặt dưới sàn, mặt trên trần, mặt ngoài tường bao)
        c = P[T].mean(1) @ W[:3, :3].T + W[:3, 3]; n = N[T].mean(1) @ W[:3, :3].T; ny = n[:, 1]; hid = np.zeros(len(T), bool)
        if name == 'B_Rug': hid = ny < -0.5
        if name == 'B_Ceil': hid = ny > 0.5
        if name == 'B_Concrete': hid = (ny < -0.5) & (c[:, 1] < 0)
        if name in ('B_Paper', 'B_green', 'B_iron'):
            hid = ((n[:, 0] * np.sign(c[:, 0]) > 0.5) & (np.abs(c[:, 0]) > 48.1) & (np.abs(c[:, 2]) > 1.6)) | ((n[:, 2] * np.sign(c[:, 2]) > 0.5) & (np.abs(c[:, 2]) > 38.05))
            hid |= (c[:, 1] < 5.55) & (((np.abs(c[:, 0]) > 16.3) & (np.abs(n[:, 0]) > 0.5)) | ((np.abs(c[:, 2]) > 12.3) & (np.abs(n[:, 2]) > 0.5)))
        if name == 'B_Paper': hid |= (ny < -0.5) | ((ny > 0.5) & (c[:, 1] > 5))
        return T[~hid]
    root = j['scenes'][j.get('scene', 0)]['nodes']; prims = []  # (node, mi, P, N, U, T, W)
    par = {c: i for i, n in enumerate(j['nodes']) for c in n.get('children', [])}
    def world(i): M = local(j['nodes'][i]); return world(par[i]) @ M if i in par else M
    for i, n in enumerate(j['nodes']):
        if 'mesh' not in n: continue
        W = world(i)
        for p in j['meshes'][n['mesh']]['primitives']:
            A = p['attributes']; P = acc(j, bn, A['POSITION']).astype(np.float64)
            prims.append([i, p['material'], P, acc(j, bn, A['NORMAL']).astype(np.float64), acc(j, bn, A['TEXCOORD_0']).astype(np.float64), acc(j, bn, p['indices']).reshape(-1, 3).astype(np.int64), W])
    for name, (P, N, U, T) in dec.items():
        j['nodes'].append({'name': 'Decor_' + name}); root.append(len(j['nodes']) - 1)
        prims.append([len(j['nodes']) - 1, mats.index(name), P, N, U, T, np.eye(4)])
    # chia nhỏ + đưa về toạ độ thật (đã nâng trần)
    WPs, WNs, tris, tmat, off, solid = [], [], [], [], 0, []
    for q in prims: q[5] = seen(mats[q[1]], q[2], q[3], q[5], q[6])
    prims = [q for q in prims if len(q[5])]; cnt = {}
    for q in prims: cnt[mats[q[1]]] = cnt.get(mats[q[1]], 0) + len(q[5])
    print('gốc', cnt)
    for q in prims:
        q[2], q[3], q[4], q[5] = tess(q[2], q[3], q[4], q[5], q[6], EDGE.get(mats[q[1]], EDGE_DEF))
        W = q[6]; wp = q[2] @ W[:3, :3].T + W[:3, 3]; wp[:, 1] = lift(wp[:, 1]); wn = q[3] @ np.linalg.inv(W[:3, :3]); wn /= np.linalg.norm(wn, axis=1, keepdims=True) + 1e-9
        T = q[5]; T = T[:, ::-1] if np.linalg.det(W[:3, :3]) < 0 else T
        WPs.append(wp); WNs.append(wn); tris.append(T + off); tmat.append(np.full(len(T), q[1])); off += len(wp); solid.append(np.full(len(T), mats[q[1]] != 'B_decal'))
    cnt = {}
    for q in prims: cnt[mats[q[1]]] = cnt.get(mats[q[1]], 0) + len(q[5])
    print('sau', cnt)
    P = np.concatenate(WPs); N = np.concatenate(WNs); T = np.concatenate(tris); TM = np.concatenate(tmat); solid = np.concatenate(solid)
    print('đỉnh', len(P), 'tam giác', len(T), '%.0fs' % (time.time() - t0), flush=True)
    # màu phản xạ trung bình từng vật liệu
    from PIL import Image; import io
    alb = np.zeros((len(mats), 3), np.float32)
    for k, m in enumerate(j['materials']):
        pb = m.get('pbrMetallicRoughness', {}); c = np.array(pb.get('baseColorFactor', [1, 1, 1, 1])[:3], np.float32); tx = pb.get('baseColorTexture')
        if tx and mats[k] != 'B_decal':
            v = j['bufferViews'][j['images'][j['textures'][tx['index']]['source']]['bufferView']]; o = v.get('byteOffset', 0)
            im = np.asarray(Image.open(io.BytesIO(bn[o:o + v['byteLength']])).convert('RGB').resize((64, 64), Image.BOX), np.float32) / 255
            c = c * (im ** 2.2).mean((0, 1))
        alb[k] = 0 if mats[k] in LIGHT else np.minimum(c, 0.8)
    X, inv = light(P, N, T, TM, solid, mats, alb[TM[solid]], LIGHT, t0)
    X = X * MID / np.median(X.max(1)); C = squash(X)[inv]
    write(out, j, bn, prims, mats, C, LIGHT, TINT, t0)


def squash(X): m = np.maximum(X.max(1, keepdims=True), 1e-4); return np.clip(np.where(m > .55, .55 + .6 * (1 - np.exp(-(m - .55) / .6)), m) / m * X / SCALE, 0, 1)  # nén mềm, trần 1,15: vật liệu map không nén màu lúc vẽ (_ToneMap 0) nên sáng quá là cháy


# P, N, T: đỉnh + tam giác toàn map (toạ độ thật); TM: vật liệu từng tam giác; ta: màu phản xạ từng tam giác đặc
# trả về ánh sáng từng đỉnh đã gộp và bảng đỉnh gốc -> đỉnh gộp
def light(P, N, T, TM, solid, mats, ta, LIGHT, t0, zone=(16, 12), amb=AMB):
    # đèn: gom mặt phát sáng thành cụm theo ô 2,6 m + hướng, mỗi cụm 6 điểm mẫu theo diện tích
    rs = np.random.default_rng(3); lp, ln, le = [], [], []
    for name, (col, k, *ceil_lamp) in LIGHT.items():
        if name not in mats: continue
        t = T[TM == mats.index(name)]; a, b, c = P[t[:, 0]], P[t[:, 1]], P[t[:, 2]]; cr = np.cross(b - a, c - a); ar = np.linalg.norm(cr, axis=1) / 2; fn = cr / (2 * ar[:, None] + 1e-12)
        cen = (a + b + c) / 3; ax = np.abs(fn).argmax(1); key = np.concatenate([np.round(cen / (2.6 if k > 25 else 5.0)), ax[:, None], np.sign(fn[np.arange(len(fn)), ax])[:, None]], 1)
        if k <= 25: key = key[:, :3]  # bóng đèn dây nhỏ: gộp cả cụm, không tách theo hướng
        _, inv = np.unique(key, axis=0, return_inverse=True); inv = inv.ravel()
        for g in range(inv.max() + 1):
            ii = np.flatnonzero(inv == g); A = ar[ii].sum()
            if A < 0.02: continue
            s = rs.choice(ii, 6, p=ar[ii] / A); u = np.sqrt(rs.random((6, 1))); v = rs.random((6, 1))
            lp.append(a[s] * (1 - u) + b[s] * u * (1 - v) + c[s] * u * v + fn[s] * 0.01); ln.append(fn[s]); q = 1.0; tone = np.ones(3)
            if ceil_lamp and A > 0.3:  # đèn trần: từng khu sáng / tối khác nhau, bóng cũ vàng hơn, bóng mới trắng lạnh hơn (mặt nào cũng sáng đều thì trông phẳng)
                h = lambda x, z, m: (np.sin(x * 12.9898 + z * 78.233 + m) * 43758.5453) % 1; c0 = cen[ii].mean(0); zx, zz = np.floor(c0[0] / 13), np.floor(c0[2] / 13)
                q = (0.30 + 1.35 * h(zx, zz, 1)) * (0.7 + 0.6 * h(round(c0[0]), round(c0[2]), 2)); q = max(q, 0.8) if abs(c0[0]) < zone[0] and abs(c0[2]) < zone[1] else q
                tone = np.array([1.0, 0.86, 0.62]) if h(zx, zz, 3) < 0.45 else np.array([0.93, 1.0, 1.06])
            le.append(np.array(col) * tone * k * A * q)
    st = T[solid]; G['tri'] = P[st].astype(np.float32); f = np.cross(P[st[:, 1]] - P[st[:, 0]], P[st[:, 2]] - P[st[:, 0]]); G['fn'] = (f / (np.linalg.norm(f, axis=1, keepdims=True) + 1e-12)).astype(np.float32)
    # gộp đỉnh trùng vị trí + hướng: chỉ tính một lần
    _, first, inv = np.unique(np.round(np.concatenate([P * 200, N * 20], 1)).astype(np.int32), axis=0, return_index=True, return_inverse=True); inv = inv.ravel()
    G.update(P=P[first].astype(np.float32), N=N[first].astype(np.float32), lp=np.array(lp, np.float32), ln=np.array(ln, np.float32), le=np.array(le, np.float32)); n = len(first)
    print('cụm đèn', len(lp), 'đỉnh cần tính', n, flush=True)
    with get_context('fork').Pool(4) as po: R = po.map(job, [(a, min(a + 3000, n)) for a in range(0, n, 3000)], chunksize=1)
    E = np.concatenate([r[0] for r in R]); hit = np.concatenate([r[1] for r in R]); ao = np.concatenate([r[2] for r in R]); bad = np.concatenate([r[3] for r in R])
    print('bắn tia xong %.0fs' % (time.time() - t0), 'đỉnh nằm trong vật khác', int(bad.sum()), flush=True)
    ed = inv[np.concatenate([T[:, [0, 1]], T[:, [1, 2]], T[:, [2, 0]]])]; ed = ed[ed[:, 0] != ed[:, 1]]; ed = np.unique(np.sort(ed, 1), axis=0)
    ed = ed[(G['N'][ed[:, 0]] * G['N'][ed[:, 1]]).sum(1) > 0.9]; ed = np.concatenate([ed, ed[:, ::-1]])
    def nb(X, ok):  # trung bình các đỉnh kề hợp lệ
        s = np.stack([np.bincount(ed[:, 0], X[ed[:, 1], c] * ok[ed[:, 1]], n) for c in range(X.shape[1])], 1); return s, np.bincount(ed[:, 0], ok[ed[:, 1]].astype(float), n)
    def fix(X):
        X = X.copy(); ok = ~bad
        for _ in range(2): s, c = nb(X, ok); m = ~ok & (c > 0); X[m] = s[m] / c[m][:, None]; ok = ok | m
        X[bad2] = X[near_ok].mean(1)  # còn lại: 4 đỉnh hợp lệ gần nhất cùng hướng
        return X
    ok2 = ~bad
    for _ in range(2): ok2 = ok2 | (np.bincount(ed[:, 0], ok2[ed[:, 1]].astype(float), n) > 0)
    bad2 = np.flatnonzero(~ok2); good = np.flatnonzero(~bad); key = np.concatenate([G['P'], G['N'] * 3], 1)
    near_ok = good[cKDTree(key[good]).query(key[bad2], k=4, workers=4)[1]]
    def smooth(X, it):
        for _ in range(it): s, c = nb(X, np.ones(n, bool)); X = (X + s) / (1 + c)[:, None]
        return X
    E = smooth(fix(E), 1); ao = smooth(fix(ao[:, None]), 1)
    tri_v = inv[st]; ind = np.zeros_like(E)
    for _ in range(3):  # ba lần dội
        rad = ta * (E + ind + amb * ao)[tri_v].mean(1); rad = rad * 0.45 + rad.mean(1, keepdims=True) * 0.55; rad = np.concatenate([rad, np.zeros((1, 3))]).astype(np.float32)
        ind = smooth(fix(np.concatenate([rad[hit[a:a + 50000]].mean(1) for a in range(0, n, 50000)])), 2)
    X = (E + ind * 1.25 + amb * ao) * (0.3 + 0.7 * ao)
    print('phân vị ánh sáng', np.percentile(X.max(1), [5, 25, 50, 75, 95]).round(2))
    return X, inv


def write(out, j, bn, prims, mats, C, LIGHT, TINT, t0):
    # ---------------- ghi GLB: giữ cây node, mỗi node một lưới riêng có màu
    blob = bytearray(); views, accs, meshes = [], [], []
    def put(raw):
        while len(blob) % 4: blob.append(0)
        views.append({'buffer': 0, 'byteOffset': len(blob), 'byteLength': len(raw)}); blob.extend(raw); return len(views) - 1
    def A(arr, ct, ty, **k): accs.append({'bufferView': put(arr.tobytes()), 'componentType': ct, 'count': len(arr), 'type': ty, **k}); return len(accs) - 1
    per = {}; o = 0
    for i, mi, p, nr, uv, t, W, *ex in prims:
        raw = ex[0] if ex else None
        c = C[o:o + len(p)]; o += len(p); c = np.clip(c * TINT.get(mats[mi], 1), 0, 1) if j['nodes'][i].get('name', '').startswith('Decor_') else c; p = p.astype(np.float32); emi = mats[mi] in LIGHT
        n4 = np.zeros((len(p), 4), np.int8); n4[:, :3] = np.round(np.clip(nr, -1, 1) * 127)
        c4 = np.full((len(p), 4), 65535, np.uint16); c4[:, :3] = (65535 if raw is None else np.round(raw * 65535)) if emi else np.round(c * 65535)
        at = {'POSITION': A(p, 5126, 'VEC3', min=p.min(0).tolist(), max=p.max(0).tolist()), 'TEXCOORD_0': A(uv.astype(np.float32), 5126, 'VEC2'), 'COLOR_0': A(c4, 5123, 'VEC4', normalized=True)}
        accs.append({'bufferView': put(n4.tobytes()), 'componentType': 5120, 'count': len(p), 'type': 'VEC3', 'normalized': True}); views[-1]['byteStride'] = 4; at['NORMAL'] = len(accs) - 1
        ix = t.astype(np.uint16 if len(p) < 65535 else np.uint32).ravel()
        per.setdefault(i, []).append({'attributes': at, 'indices': A(ix, 5123 if len(p) < 65535 else 5125, 'SCALAR'), 'material': mi})
    for i, n in enumerate(j['nodes']):  # tủ Hide...: game tự vẽ tủ riêng, chỉ giữ node (vẫn đổ bóng khi nướng)
        if str(n.get('name', '')).startswith('Hide'):
            st = [i]
            while st: k = st.pop(); st += j['nodes'][k].get('children', []); per.pop(k, None); j['nodes'][k].pop('mesh', None)
    for i, pr in per.items(): meshes.append({'primitives': pr}); j['nodes'][i]['mesh'] = len(meshes) - 1
    for im in j['images']:
        if '_raw' in im: raw = im.pop('_raw')
        else: v = j['bufferViews'][im['bufferView']]; raw = bn[v.get('byteOffset', 0):v.get('byteOffset', 0) + v['byteLength']]
        im['bufferView'] = put(raw)
    while len(blob) % 4: blob.append(0)
    j.update(meshes=meshes, accessors=accs, bufferViews=views, buffers=[{'byteLength': len(blob)}])
    js = json.dumps(j, separators=(',', ':'), ensure_ascii=False).encode(); js += b' ' * (-len(js) % 4)
    with open(out, 'wb') as fo:
        fo.write(struct.pack('<4sII', b'glTF', 2, 28 + len(js) + len(blob)) + struct.pack('<I4s', len(js), b'JSON') + js + struct.pack('<I4s', len(blob), b'BIN\0') + blob)
    print('đã ghi', out, '%.1f MB' % ((len(js) + len(blob)) / 1e6), '%.0fs' % (time.time() - t0))


if __name__ == '__main__': main()
