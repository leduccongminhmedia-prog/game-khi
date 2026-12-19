# Bản 30: đưa 4 mô hình khỉ Thắng gửi (Sketchfab, CC BY 4.0) vào bộ xương của game.
# Mỗi mô hình: nạp lưới + ảnh, gán trọng số theo xương nguồn (hoặc theo hình dáng nếu mô hình không có xương),
# chỉnh tư thế (hạ tay chữ T xuống chống sàn, khom lưng, chân đối xứng), rồi ghi glb mới dùng bộ xương khỉ con / quái
# (cùng tên xương, cùng hướng xương như cub-cocoa.glb / monster-maw.glb). Chân (nếu có) bám xương "Feet" đứng yên dưới sàn.
# Chạy: python3 make.py <thư mục tải về> <thư mục models>
import sys, io, json, struct, numpy as np
from PIL import Image
sys.path.insert(0, __import__('os').path.dirname(__file__)); from glb import G, worlds

BN = ['root','spine','head','armL','foreL','handL','armR','foreR','handR','thighL','shinL','footL','thighR','shinR','footR']
BI = {b: i for i, b in enumerate(BN)}

def sstep(a, b, x):
    t = np.clip((x - a) / (b - a), 0, 1); return t * t * (3 - 2 * t)
def unit(v): v = np.asarray(v, float); return v / (np.linalg.norm(v) + 1e-12)
def rot_between(a, b):
    a, b = unit(a), unit(b); v = np.cross(a, b); c = float(np.dot(a, b))
    if c < -0.9999:
        ax = unit(np.cross(a, [1, 0, 0]) if abs(a[0]) < 0.9 else np.cross(a, [0, 1, 0])); return axis_angle(ax, np.pi)
    K = np.array([[0, -v[2], v[1]], [v[2], 0, -v[0]], [-v[1], v[0], 0]]); return np.eye(3) + K + K @ K / (1 + c)
def axis_angle(ax, a):
    ax = unit(ax); K = np.array([[0, -ax[2], ax[1]], [ax[2], 0, -ax[0]], [-ax[1], ax[0], 0]]); return np.eye(3) + np.sin(a) * K + (1 - np.cos(a)) * K @ K
def about(R, p):  # 4x4: xoay R quanh điểm p
    M = np.eye(4); M[:3, :3] = R; M[:3, 3] = np.asarray(p) - R @ np.asarray(p); return M
def tr(t): M = np.eye(4); M[:3, 3] = t; return M
def ap(M, p): return M[:3, :3] @ np.asarray(p) + M[:3, 3]
def frame(f, n):  # khung trực chuẩn: cột 0 hướng ngón tay, cột 1 pháp tuyến lòng bàn tay
    f = unit(f); n = unit(n - f * np.dot(n, f)); return np.c_[f, n, np.cross(f, n)]
def ik(S, P, l1, l2, pole):
    d = P - S; dist = np.linalg.norm(d); dh = d / dist; dist = np.clip(dist, abs(l1 - l2) + 1e-3, (l1 + l2) * 0.995)
    along = (l1 * l1 - l2 * l2 + dist * dist) / (2 * dist); h = np.sqrt(max(0, l1 * l1 - along * along))
    p = unit(pole - dh * np.dot(pole, dh)); return S + dh * along + p * h

# ---------- nạp mô hình nguồn ----------
def load(path):
    g = G(path); j = g.j; W = worlds(j); prims = []; imgs = []
    for im in j.get('images', []):
        bv = j['bufferViews'][im['bufferView']]; o = bv.get('byteOffset', 0)
        imgs.append(Image.open(io.BytesIO(bytes(g.bin[o:o + bv['byteLength']]))).convert('RGB'))
    texsrc = [t['source'] for t in j.get('textures', [])]
    jpos = {}
    for ni, node in enumerate(j['nodes']):
        if 'mesh' not in node or ni not in W: continue
        M = W[ni]; names = None
        if 'skin' in node:
            sk = j['skins'][node['skin']]; ibm = g.acc(sk['inverseBindMatrices']).reshape(-1, 4, 4).transpose(0, 2, 1)
            names = [j['nodes'][x]['name'] for x in sk['joints']]
            for k, nm in enumerate(names): jpos[nm] = (M @ np.linalg.inv(ibm[k]))[:3, 3]
        for p in j['meshes'][node['mesh']]['primitives']:
            a = p['attributes']; v = g.acc(a['POSITION']); P = v @ M[:3, :3].T + M[:3, 3]
            N = g.acc(a['NORMAL']) @ np.linalg.inv(M[:3, :3]) if 'NORMAL' in a else np.zeros_like(P)
            N = N / (np.linalg.norm(N, axis=1, keepdims=True) + 1e-12)
            uv = g.acc(a['TEXCOORD_0']) if 'TEXCOORD_0' in a else np.zeros((len(P), 2))
            idx = g.acc(p['indices'], raw=True).ravel().astype(np.int64) if 'indices' in p else np.arange(len(P))
            mat = j['materials'][p['material']] if 'material' in p else {}
            pbr = mat.get('pbrMetallicRoughness', {}); bt = pbr.get('baseColorTexture')
            jw = None
            if names is not None:
                Jn = g.acc(a['JOINTS_0'], raw=True).astype(int); Wt = g.acc(a['WEIGHTS_0']); Wt = Wt / (Wt.sum(1, keepdims=True) + 1e-12)
                jw = (Jn, Wt, names)
            prims.append(dict(pos=P, nrm=N, uv=uv, idx=idx, mname=mat.get('name', ''), img=texsrc[bt['index']] if bt else None,
                              fac=pbr.get('baseColorFactor', [1, 1, 1, 1]), rough=pbr.get('roughnessFactor', 0.8), jw=jw, node=node.get('name', '')))
    return prims, imgs, jpos

def skin_weights(prims, mapper):
    out = []
    for p in prims:
        Jn, Wt, names = p['jw']; m = np.array([BI[mapper(n)] for n in names]); w = np.zeros((len(p['pos']), len(BN)))
        for k in range(4): np.add.at(w, (np.arange(len(w)), m[Jn[:, k]]), Wt[:, k])
        out.append(w)
    return out

# trọng số theo hình dáng cho mô hình không có xương, tư thế chữ T (tay dọc trục x)
def tpose_weights(P, c):
    w = np.zeros((len(P), len(BN))); ax = np.abs(P[:, 0]); s = P[:, 0] >= 0
    arm = sstep(c['xs'] - c['b'], c['xs'] + c['b'], ax) * (P[:, 1] > c.get('armMinY', -1e9))
    up = 1 - sstep(c['xe'] - c['b'], c['xe'] + c['b'], ax); hand = sstep(c['xw'] - c['bw'], c['xw'] + c['bw'], ax); fore = 1 - up - hand
    fore = np.clip(fore, 0, 1)
    leg = np.zeros(len(P))
    if 'crotch' in c:
        leg = (1 - sstep(c['crotch'] - c['bl'], c['crotch'] + c['bl'], P[:, 1])) * (1 - arm)
        kn = sstep(c['knee'] - c['bl'], c['knee'] + c['bl'], P[:, 1]); an = sstep(c['ankle'] - c['bl'] * 0.5, c['ankle'] + c['bl'] * 0.5, P[:, 1])
        th, sh, ft = kn, an * (1 - kn), 1 - an
    body = 1 - arm - leg
    hd = sstep(c['neck'] - c['bh'], c['neck'] + c['bh'], P[:, 1]); sp = sstep(c['waist'] - c['bs'], c['waist'] + c['bs'], P[:, 1])
    w[:, BI['head']] = body * hd; w[:, BI['spine']] = body * sp * (1 - hd); w[:, BI['root']] = body * (1 - sp) * (1 - hd)
    for sd, msk in (('L', s), ('R', ~s)):
        w[:, BI['arm' + sd]] += arm * up * msk; w[:, BI['fore' + sd]] += arm * fore * msk; w[:, BI['hand' + sd]] += arm * hand * msk
        if 'crotch' in c:
            w[:, BI['thigh' + sd]] += leg * th * msk; w[:, BI['shin' + sd]] += leg * sh * msk; w[:, BI['foot' + sd]] += leg * ft * msk
    return w / (w.sum(1, keepdims=True) + 1e-12)

# ---------- tư thế ----------
def pose(L, c):
    """L: mốc nguồn (tên -> điểm). c: cấu hình. Trả về {xương: ma trận 4x4} và mốc sau chỉnh."""
    M = {b: np.eye(4) for b in BN}; out = {}
    Msp = np.eye(4)
    if c.get('lean'):  # khom lưng quanh eo
        Msp = about(axis_angle([1, 0, 0], c['lean']), L['waist'])
    M['spine'] = Msp
    Mh = Msp
    if c.get('lean'): Mh = about(axis_angle([1, 0, 0], -c['lean'] * c.get('headBack', 0.7)), ap(Msp, L['neck'])) @ Msp
    M['head'] = Mh
    for sd, s in (('L', 1), ('R', -1)):
        S, E, Wr, T = (L[k + sd] for k in ('sh', 'el', 'wr', 'tip'))
        S1, E1, W1, T1 = (ap(Msp, x) for x in (S, E, Wr, T))
        l1, l2 = np.linalg.norm(E - S), np.linalg.norm(Wr - E)
        P = np.array(c['palm'](S1, s, l1 + l2)); pole = np.array(c['pole'](s))
        E2 = ik(S1, P, l1, l2, pole)
        Ma = about(rot_between(E1 - S1, E2 - S1), S1) @ Msp; W2 = ap(Ma, Wr)
        Mf = about(rot_between(W2 - E2, P - E2), E2) @ Ma
        Mhd = Mf
        if 'handDir' in c:
            Rf = Mf[:3, :3]; src = frame(Rf @ (T - Wr), Rf @ np.array(c.get('palmN', [0, -1, 0])))
            dst = frame(np.array(c['handDir'](s)), np.array([0, -1, 0]))
            Mhd = about(dst @ src.T, P) @ Mf
        M['arm' + sd], M['fore' + sd], M['hand' + sd] = Ma, Mf, Mhd
        out['sh' + sd], out['el' + sd], out['wr' + sd], out['tip' + sd] = S1, E2, P, ap(Mhd, T)
        if 'hip' + sd in L and 'foot' in c:
            Hp, K, A, Toe = (L[k + sd] for k in ('hip', 'knee', 'ankle', 'toe'))
            t1, t2 = np.linalg.norm(K - Hp), np.linalg.norm(A - Hp - (K - Hp))
            F = np.array(c['foot'](Hp, s)); K2 = ik(Hp, F, t1, t2, np.array(c['knee'](s)))
            Mt = about(rot_between(K - Hp, K2 - Hp), Hp); A1 = ap(Mt, A)
            Ms = about(rot_between(A1 - K2, F - K2), K2) @ Mt
            Rft = rot_between(Toe - A, c['toeDir'](s)) if 'toeDir' in c else np.eye(3)
            Mft = tr(F - A) @ about(Rft, A)
            M['thigh' + sd], M['shin' + sd], M['foot' + sd] = Mt, Ms, Mft
            out['hip' + sd], out['knee' + sd], out['ankle' + sd] = Hp, K2, F
    out['waist'] = L['waist']; out['neck'] = ap(Msp, L['neck'])
    return M, out

def lbs(P, N, w, M):
    Ms = np.stack([M[b] for b in BN]); R = Ms[:, :3, :3]; t = Ms[:, :3, 3]
    Pp = np.einsum('nb,bij,nj->ni', w, R, P) + w @ t; Np = np.einsum('nb,bij,nj->ni', w, R, N)
    return Pp, Np / (np.linalg.norm(Np, axis=1, keepdims=True) + 1e-12)

# ---------- ghi glb ----------
REFJ = ['Root', 'Spine', 'Head', 'Arm.L', 'Forearm.L', 'Palm.L', 'Thumb.L', 'ThumbTip.L', 'Index.L', 'IndexTip.L', 'Middle.L', 'MiddleTip.L', 'Outer.L', 'OuterTip.L',
        'Arm.R', 'Forearm.R', 'Palm.R', 'Thumb.R', 'ThumbTip.R', 'Index.R', 'IndexTip.R', 'Middle.R', 'MiddleTip.R', 'Outer.R', 'OuterTip.R']
def ref_skeleton(path):
    g = G(path); j = g.j; W = worlds(j); out = {}; par = {}
    for i, n in enumerate(j['nodes']):
        for ch in n.get('children', []): par[j['nodes'][ch]['name']] = n['name']
        if n.get('name') in REFJ: out[n['name']] = W[i]
    return out, par

def write(path, name, prims, imgs, Wg, jw, jpar, top):
    """prims: list(pos,nrm,uv,idx,mname,img,fac,rough); Wg: list (N x len(joints)) trọng số; jw: tên khớp -> ma trận thế giới 4x4"""
    joints = list(jw.keys()); ji = {n: i for i, n in enumerate(joints)}
    nodes = []; jn = {}
    for n in joints: jn[n] = len(nodes); nodes.append({'name': n})
    for n in joints:
        p = jpar.get(n); Pm = jw[p] if p else np.eye(4); Lm = np.linalg.inv(Pm) @ jw[n]
        R = Lm[:3, :3]; sc = np.linalg.norm(R, axis=0); R = R / sc; tr_ = Lm[:3, 3]
        q = mat2quat(R); nd = nodes[jn[n]]; nd['translation'] = [float(x) for x in tr_]; nd['rotation'] = [float(x) for x in q]
        if p: nodes[jn[p]].setdefault('children', []).append(jn[n])
    bin_ = bytearray(); views = []; accs = []
    def add(arr, ctype, typ, target=None, mm=False):
        nonlocal bin_
        dt = {5126: np.float32, 5125: np.uint32, 5123: np.uint16, 5121: np.uint8}[ctype]; data = np.ascontiguousarray(arr.astype(dt)).tobytes()
        while len(bin_) % 4: bin_.append(0)
        views.append({'buffer': 0, 'byteOffset': len(bin_), 'byteLength': len(data), **({'target': target} if target else {})}); bin_ += data
        a = {'bufferView': len(views) - 1, 'componentType': ctype, 'count': len(arr), 'type': typ}
        if mm: a['min'] = arr.min(0).tolist(); a['max'] = arr.max(0).tolist()
        accs.append(a); return len(accs) - 1
    ibm = np.stack([np.linalg.inv(jw[n]) for n in joints]).transpose(0, 2, 1).reshape(-1, 16)
    ibma = add(ibm, 5126, 'MAT4')
    images = []; textures = []; imap = {}; seen = {}
    used = sorted({p['img'] for p in prims if p['img'] is not None})
    for k0 in used:  # chỉ ghi ảnh có dùng, ảnh trùng nhau ghi một lần
        h = hash(imgs[k0].tobytes())
        if h in seen: imap[k0] = seen[h]; continue
        k = len(textures); seen[h] = k; imap[k0] = k; im = imgs[k0]
        w0, h0 = im.size; w1 = min(1024, 1 << int(np.ceil(np.log2(w0)))); h1 = min(1024, 1 << int(np.ceil(np.log2(h0))))
        if (w1, h1) != (w0, h0): im = im.resize((w1, h1), Image.LANCZOS)
        b = io.BytesIO(); big = w1 * h1 > 256 * 256
        (im.save(b, 'JPEG', quality=86) if big else im.save(b, 'PNG', optimize=True))
        data = b.getvalue()
        while len(bin_) % 4: bin_.append(0)
        views.append({'buffer': 0, 'byteOffset': len(bin_), 'byteLength': len(data)}); bin_ += data
        images.append({'bufferView': len(views) - 1, 'mimeType': 'image/jpeg' if big else 'image/png'}); textures.append({'sampler': 0, 'source': len(images) - 1})
    mats = []; mkey = {}; meshes = []; mnodes = []
    for p, w in zip(prims, Wg):
        ti = imap.get(p['img']) if p['img'] is not None else None
        key = (p['mname'], ti, tuple(p['fac']))
        if key not in mkey:
            pbr = {'metallicFactor': 0.0, 'roughnessFactor': float(max(0.55, p['rough'] or 0.8))}
            if ti is not None: pbr['baseColorTexture'] = {'index': ti}
            if list(p['fac']) != [1, 1, 1, 1]: pbr['baseColorFactor'] = [float(x) for x in p['fac']]
            mkey[key] = len(mats); mats.append({'name': p['mname'], 'doubleSided': True, 'pbrMetallicRoughness': pbr})
        top4 = np.argsort(-w, axis=1)[:, :4]; tw = np.take_along_axis(w, top4, 1); tw[tw < 0.01] = 0; tw /= tw.sum(1, keepdims=True)
        at = {'POSITION': add(p['pos'], 5126, 'VEC3', 34962, True), 'NORMAL': add(p['nrm'], 5126, 'VEC3', 34962),
              'TEXCOORD_0': add(p['uv'], 5126, 'VEC2', 34962), 'JOINTS_0': add(top4, 5121, 'VEC4', 34962), 'WEIGHTS_0': add(tw, 5126, 'VEC4', 34962)}
        ix = add(p['idx'], 5125 if len(p['pos']) > 65535 else 5123, 'SCALAR', 34963)
        meshes.append({'name': name + ' ' + p['mname'], 'primitives': [{'attributes': at, 'indices': ix, 'material': mkey[key]}]})
        mnodes.append(len(nodes)); nodes.append({'name': name + ' ' + p['mname'] + ' ' + str(len(meshes)), 'mesh': len(meshes) - 1, 'skin': 0})
    roots = [jn[n] for n in joints if not jpar.get(n)]
    nodes.append({'name': top, 'children': mnodes + roots})
    j = {'asset': {'version': '2.0', 'generator': 'TDM khi_lethal'}, 'scene': 0, 'scenes': [{'nodes': [len(nodes) - 1]}], 'nodes': nodes,
         'meshes': meshes, 'materials': mats, 'skins': [{'joints': [jn[n] for n in joints], 'inverseBindMatrices': ibma}],
         'accessors': accs, 'bufferViews': views, 'buffers': [{'byteLength': 0}]}
    if images: j['images'] = images; j['textures'] = textures; j['samplers'] = [{'magFilter': 9729, 'minFilter': 9987, 'wrapS': 10497, 'wrapT': 10497}]
    while len(bin_) % 4: bin_.append(0)
    j['buffers'][0]['byteLength'] = len(bin_)
    js = json.dumps(j, separators=(',', ':')).encode()
    while len(js) % 4: js += b' '
    open(path, 'wb').write(struct.pack('<III', 0x46546C67, 2, 28 + len(js) + len(bin_)) + struct.pack('<II', len(js), 0x4E4F534A) + js + struct.pack('<II', len(bin_), 0x004E4942) + bytes(bin_))

def mat2quat(R):
    t = np.trace(R)
    if t > 0: s = np.sqrt(t + 1) * 2; return np.array([(R[2, 1] - R[1, 2]) / s, (R[0, 2] - R[2, 0]) / s, (R[1, 0] - R[0, 1]) / s, 0.25 * s])
    i = int(np.argmax(np.diag(R)))
    if i == 0: s = np.sqrt(1 + R[0, 0] - R[1, 1] - R[2, 2]) * 2; return np.array([0.25 * s, (R[0, 1] + R[1, 0]) / s, (R[0, 2] + R[2, 0]) / s, (R[2, 1] - R[1, 2]) / s])
    if i == 1: s = np.sqrt(1 + R[1, 1] - R[0, 0] - R[2, 2]) * 2; return np.array([(R[0, 1] + R[1, 0]) / s, 0.25 * s, (R[1, 2] + R[2, 1]) / s, (R[0, 2] - R[2, 0]) / s])
    s = np.sqrt(1 + R[2, 2] - R[0, 0] - R[1, 1]) * 2; return np.array([(R[0, 2] + R[2, 0]) / s, (R[1, 2] + R[2, 1]) / s, 0.25 * s, (R[1, 0] - R[0, 1]) / s])
