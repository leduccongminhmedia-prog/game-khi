# cấu hình từng mô hình + dựng. python3 build.py <thư mục tải về> <thư mục models (lấy xương mẫu)> <thư mục ghi> [tên...]
import sys, os, re, numpy as np
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from make import *
import ve

def gt_map(n):  # khớp xương kiểu Gorilla Tag (Lost, Old Dus) -> xương của mình
    m = re.match(r'Bone[._](\d+)(?:[._]([LR]))?', n)
    if not m: return 'root'
    k = int(m.group(1)); sides = re.findall(r'[._]([LR])(?=[._]|$)', n); sd = sides[-1] if sides else ''
    if k == 1 and not sd and n.startswith('Bone_01') or n.startswith('Bone_01_'): return 'root'
    if k == 1 and not sd: return 'spine'
    if k == 2 and not sd: return 'head'
    if k == 0: return 'root'
    if not sd: return 'spine'
    if k == 4: return 'arm' + sd
    if k == 5: return 'fore' + sd
    if k == 7: return 'thigh' + sd
    if k == 16 and '001' not in n and 'Bone.016' in n: return 'shin' + sd
    if k == 17 and 'Bone.017' in n: return 'foot' + sd
    return 'hand' + sd

CFG = {}
# ---- Lost: khỉ con, thân tròn không chân, tay chữ T rất dài, có xương ----
def lost_lm(J):
    g = lambda n: np.array(J[n], float)
    L = {}
    for sd, t in (('L', 'L'), ('R', 'R')):
        tag = {'L': ['Bone_004_L_06', 'Bone_005_L_07', 'Bone_006_L_08', 'Bone_010_L_011'], 'R': ['Bone_004_R_024', 'Bone_005_R_025', 'Bone_006_R_026', 'Bone_010_R_029']}[sd]
        L['sh' + sd], L['el' + sd], L['wr' + sd], L['tip' + sd] = (g(x) for x in tag)
    L['waist'] = g('Bone_001_02'); L['neck'] = g('Bone_002_03'); L['bottom'] = -0.737
    return L
CFG['lost'] = dict(src='e96578d4-lost_from_lethal_ape.glb', kind='cub', out='cub-lost', top='Lost', cx=0.076,
    lm=lost_lm, mapper=gt_map,
    palm=lambda S, s, L: [S[0] + s * 0.42 * L, -0.737 + 0.07, S[2] + 0.3 * L],
    pole=lambda s: [s * 1.0, 0.25, -0.35], handDir=lambda s: [s * 0.35, -0.05, 1], palmN=[0, -1, 0],
    mats={'lost_fur': 'Fur', 'GorillaFur_2': 'Fur chest', 'lost_face': 'Face'}, height=1.15)

# ---- Dead Ape: khỉ con, cùng dáng Gorilla Tag nhưng không có xương: gán trọng số theo hình chữ T ----
CFG['deadape'] = dict(src='d8d36498-lethal_ape_dead_ape.glb', kind='cub', out='cub-deadape', top='DeadApe', cx=0.0,
    lm={'shL': np.array([0.16, 0.39, -0.03]), 'elL': np.array([0.52, 0.39, -0.06]), 'wrL': np.array([0.89, 0.37, -0.02]), 'tipL': np.array([1.10, 0.37, -0.03]),
        'shR': np.array([-0.16, 0.39, -0.03]), 'elR': np.array([-0.52, 0.39, -0.06]), 'wrR': np.array([-0.89, 0.37, -0.02]), 'tipR': np.array([-1.10, 0.37, -0.03]),
        'waist': np.array([0, 0.22, 0.0]), 'neck': np.array([0, 0.45, 0.02])},
    tw=dict(xs=0.165, xe=0.52, xw=0.88, b=0.05, bw=0.03, neck=0.45, bh=0.04, waist=0.22, bs=0.08, armMinY=0.25),
    palm=lambda S, s, L: [S[0] + s * 0.42 * L, -0.011 + 0.035, S[2] + 0.3 * L],
    pole=lambda s: [s * 1.0, 0.25, -0.35], handDir=lambda s: [s * 0.35, -0.05, 1], palmN=[0, -1, 0],
    mats={'FurColour_2': 'Fur', 'material': 'Fur 2', 'Face': 'Face'}, height=1.15)

# ---- Old Dus: thân quái, khỉ đột khom, tay đen dài, có xương nhưng đang ở tư thế bước (lệch hai bên): đưa về tư thế đối xứng ----
def olddus_lm(J):
    g = lambda n: np.array(J[n], float)
    L = {}
    for sd in 'LR':
        k = {'L': ['05_48', '06_49', '07_50', 'L_end_011_61', '033_69', '034_70', '035_71', '036_72'],
             'R': ['019_34', '020_35', '021_36', 'R_end_025_47', '037_65', '038_66', '039_67', '040_68']}[sd]
        nm = lambda suf: next(n for n in J if n.endswith(suf))
        L['sh' + sd], L['el' + sd], L['wr' + sd], L['tip' + sd] = (g(nm(x)) for x in k[:4])
        L['hip' + sd], L['knee' + sd], L['ankle' + sd], L['toe' + sd] = (g(nm(x)) for x in k[4:])
    L['waist'] = np.array([0.33, 3.15, -0.75]); L['neck'] = g(next(n for n in J if n.startswith('Bone.002_03')))
    return L
CFG['olddus'] = dict(src='0aa471f1-lethal_ape_old_dus.glb', kind='mon', out='monster-olddus', top='OldDus', cx=0.33,
    lm=olddus_lm, mapper=gt_map, resplit=(3.15, 0.35),
    palm=lambda S, s, L: [s * 1.15, 1.05, S[2] + 0.55],
    pole=lambda s: [s * 0.5, 0.0, -1.0],
    foot=lambda H, s: [s * 0.55, 0.3, H[2] + 0.45], knee=lambda s: [s * 0.25, 0, 1], toeDir=lambda s: [s * 0.15, -0.15, 1],
    mats={}, height=2.39)

# ---- OG Dus: thân quái, người khỉ cao chân dài, tư thế chữ T, không có xương: khom lưng, co gối, tay chống sàn ----
CFG['ogdus'] = dict(src='20c96364-lethal_ape_roblox_og_dus.glb', kind='mon', out='monster-ogdus', top='OgDus', cx=0.0,
    lm={'shL': np.array([1.5, 3.2, -0.35]), 'elL': np.array([4.3, 3.25, -0.5]), 'wrL': np.array([7.0, 3.1, -0.25]), 'tipL': np.array([8.75, 3.1, -0.25]),
        'shR': np.array([-1.5, 3.2, -0.35]), 'elR': np.array([-4.3, 3.25, -0.5]), 'wrR': np.array([-7.0, 3.1, -0.25]), 'tipR': np.array([-8.75, 3.1, -0.25]),
        'hipL': np.array([0.7, -0.6, -0.1]), 'kneeL': np.array([0.7, -3.1, -0.05]), 'ankleL': np.array([0.7, -5.15, 0.0]), 'toeL': np.array([0.7, -5.45, 1.2]),
        'hipR': np.array([-0.7, -0.6, -0.1]), 'kneeR': np.array([-0.7, -3.1, -0.05]), 'ankleR': np.array([-0.7, -5.15, 0.0]), 'toeR': np.array([-0.7, -5.45, 1.2]),
        'waist': np.array([0, 0.6, -0.2]), 'neck': np.array([0, 3.45, -0.2])},
    tw=dict(xs=1.45, xe=4.3, xw=6.95, b=0.35, bw=0.25, armMinY=2.3, neck=3.45, bh=0.25, waist=0.6, bs=0.45, crotch=-0.6, bl=0.35, knee=-3.1, ankle=-5.15),
    lean=1.0, headBack=0.8,
    palm=lambda S, s, L: [s * 2.6, -3.0, S[2] + 1.0],
    pole=lambda s: [s * 0.6, 0.2, -1.0], handDir=lambda s: [s * 0.25, -0.55, 1], palmN=[0, -1, 0],
    foot=lambda H, s: [s * 0.9, -3.8, H[2] - 0.4], knee=lambda s: [s * 0.2, 0, 1], toeDir=lambda s: [s * 0.1, -0.05, 1],
    mats={}, height=2.39)

# ================= bản 31: 5 quái Gilla (Sketchfab, CC BY 4.0) =================
# Tệp gốc nằm ngửa (trục z là chiều cao, z âm là lên trên, mặt nhìn về +y): xoay về y lên, mặt nhìn +z.
ZUP = np.array([[1, 0, 0], [0, 0, -1], [0, 1, 0]], float)
def gilla_map(n):
    b = re.sub(r'_\d+$', '', n); sides = re.findall(r'_([LR])(?:_|$)', b); sd = sides[-1] if sides else ''
    if re.match(r'(saw|grab)', b): return 'handR' if b.startswith('saw') else 'root'
    if re.match(r'(root|hips|_root|Armature|tail|fin)', b): return 'root'
    if re.match(r'(spine|chest|clavicle|shoulder)', b): return 'spine'
    if re.match(r'(neck|head|jaw|eye)', b): return 'head'
    if not sd: return 'spine'
    if b.startswith('upperarm'): return 'arm' + sd
    if b.startswith('lowerarm'): return 'fore' + sd
    if re.match(r'(hand|index|pinkie|thumb|middle|ring)', b): return 'hand' + sd
    if b.startswith('thigh'): return 'thigh' + sd
    if b.startswith('shin') or b.startswith('calf'): return 'shin' + sd
    if re.match(r'(foot|toe|ball)', b): return 'foot' + sd
    return 'spine'
def gilla_lm(J):
    def g(pfx, sd=''):
        for n, v in J.items():
            b = re.sub(r'_\d+$', '', n)
            if b == pfx + ('_' + sd if sd else '') and np.linalg.norm(v) > 1e-6: return ZUP @ v
        return None
    L = {}
    for sd, s in (('L', 1), ('R', -1)):
        o = 'R' if sd == 'L' else 'L'
        for k, nm in (('sh', 'upperarm'), ('el', 'lowerarm'), ('wr', 'hand'), ('hip', 'thigh'), ('knee', 'shin'), ('ankle', 'foot')):
            v = g(nm, sd)
            if v is None:
                w = g(nm, o)
                if w is not None: v = w * [-1, 1, 1]
            if v is not None: L[k + sd] = v
        L['tip' + sd] = L['wr' + sd] + (L['wr' + sd] - L['el' + sd]) * 0.35
        if 'ankle' + sd in L: L['toe' + sd] = L['ankle' + sd] + np.array([0, -0.05, 0.35]) * np.linalg.norm(L['knee' + sd] - L['hip' + sd])
    L['waist'] = g('spine'); L['neck'] = g('neck') if g('neck') is not None else g('head')
    return L
def gcfg(src, out, top, **kw):
    c = dict(src=src, kind='mon', out=out, top=top, cx=0.0, pre=ZUP, lm=gilla_lm, mapper=gilla_map, mats={}, height=2.39,
             palm=lambda S, s, L: [S[0] + s * 0.28 * L, 0.06 * L, S[2] + 0.32 * L], pole=lambda s: [s * 0.55, 0.1, -1.0])
    c.update(kw); return c
CFG['crush'] = gcfg('8cfe3c8b-monster__crush.glb', 'monster-crush', 'Crush')
CFG['grinner'] = gcfg('be600ef5-monster__grinner_gilla.glb', 'monster-grinner', 'Grinner')
CFG['robot'] = gcfg('0f8f7e4b-monster__robot_gilla.glb', 'monster-robot', 'Robot')
CFG['pickaxe'] = gcfg('36169a2b-monster__pickaxe_gilla.glb', 'monster-pickaxe', 'Pickaxe', lean=0.85, headBack=0.8,
    foot=lambda H, s: [s * 0.3, 0.25, H[2] - 0.15], knee=lambda s: [s * 0.2, 0, 1], toeDir=lambda s: [s * 0.1, -0.05, 1])
CFG['mako'] = gcfg('b0f9a792-monster__mako_gilla.glb', 'monster-mako', 'Mako', lean=0.35, headBack=0.8,
    foot=lambda H, s: [s * 0.45, 0.2, H[2] - 0.2], knee=lambda s: [s * 0.2, 0, 1], toeDir=lambda s: [s * 0.1, -0.05, 1])

# ================= bản 31: khỉ con Gorilla Tag (gói người chơi, CC BY 4.0), ba màu lông =================
def gtp_map(n):
    m = re.match(r'Bone[._](\d+)', n)
    if not m: return 'root'
    k = int(m.group(1)); sides = re.findall(r'[._]([LR])(?=[._]|$)', n); sd = sides[-1] if sides else ''
    if k == 1 and n.startswith('Bone_01'): return 'root'
    if k == 1: return 'spine'
    if k in (2, 3): return 'head'
    if k == 4 or not sd: return 'spine'
    if k == 5: return 'arm' + sd
    if k == 6: return 'fore' + sd
    return 'hand' + sd
def gtp_lm(J):
    g = lambda pfx: ZUP @ np.array(next(v for n, v in J.items() if n.startswith(pfx)), float)
    L = {}
    for sd in 'LR':
        L['sh' + sd], L['el' + sd], L['wr' + sd] = g('Bone.005.' + sd), g('Bone.006.' + sd), g('Bone.007.' + sd)
        L['tip' + sd] = L['wr' + sd] + (L['wr' + sd] - L['el' + sd]) / np.linalg.norm(L['wr' + sd] - L['el' + sd]) * 1.4
    L['waist'] = g('Bone_01') * 0.4 + g('Bone.001') * 0.6; L['neck'] = g('Bone.001')
    return L
def gtcfg(out, top, tint=None):
    return dict(src='a6dda589-gorilla_tag_playermodel_pack.glb', kind='cub', out=out, top=top, cx=0.0, pre=ZUP, lm=gtp_lm, mapper=gtp_map,
        palm=lambda S, s, L: [S[0] + s * 0.42 * L, 0.035 * L, S[2] + 0.3 * L],
        pole=lambda s: [s * 1.0, 0.25, -0.35], handDir=lambda s: [s * 0.35, -0.05, 1], palmN=[0, -1, 0],
        mats={'Material.004': 'Fur', 'Material.005': 'Fur chest', 'Material.006': 'Face'}, height=1.15, tint=tint)
CFG['gtag'] = gtcfg('cub-gtag', 'GTag')
CFG['gtag_lava'] = gtcfg('cub-gtag_lava', 'GTagLava', {0: (1.55, 0.62, 0.30), 1: (1.45, 0.75, 0.45)})
CFG['gtag_sky'] = gtcfg('cub-gtag_sky', 'GTagSky', {0: (0.42, 0.85, 1.6), 1: (0.6, 0.9, 1.45)})

def build(name, src_dir, out_dir, prev_dir=None):
    c = CFG[name]; prims, imgs, J = load(os.path.join(src_dir, c['src']))
    if 'mapper' in c and prims[0]['jw'] is not None: Ws = skin_weights(prims, c['mapper'])
    else: Ws = [tpose_weights(p['pos'], c['tw']) for p in prims]
    if c.get('tint'):  # đổi màu lông: nhân màu vào ảnh lông (ảnh mặt giữ nguyên)
        for k, mul in c['tint'].items():
            a = np.asarray(imgs[k]).astype(np.float32) * np.array(mul, np.float32)
            imgs[k] = Image.fromarray(np.clip(a, 0, 255).astype(np.uint8))
    if 'pre' in c:
        R = c['pre']
        for p in prims: p['pos'] = p['pos'] @ R.T; p['nrm'] = p['nrm'] @ R.T
    L = c['lm'](J) if callable(c['lm']) else c['lm']
    if c.get('pre') is not None:  # mốc tính theo sàn: dời sàn về y = 0
        fy = min(p['pos'][:, 1].min() for p in prims)
        for p in prims: p['pos'] = p['pos'] - [0, fy, 0]
        L = {k: (v - [0, fy, 0] if isinstance(v, np.ndarray) else v) for k, v in L.items()}
    if 'resplit' in c:  # chia lại thân dưới / thân trên theo chiều cao (xương nguồn chia thân không hợp với khớp Spine của game)
        y0, b = c['resplit']
        for p, w in zip(prims, Ws):
            body = w[:, BI['root']] + w[:, BI['spine']]; f = sstep(y0 - b, y0 + b, p['pos'][:, 1])
            w[:, BI['root']] = body * (1 - f); w[:, BI['spine']] = body * f
    # dời tâm x về 0 trước
    cx = c.get('cx', 0.0)
    for p in prims: p['pos'] = p['pos'] - [cx, 0, 0]
    L = {k: (v - [cx, 0, 0] if isinstance(v, np.ndarray) else v) for k, v in L.items()}
    M, O = pose(L, c)
    for p, w in zip(prims, Ws): p['pos'], p['nrm'] = lbs(p['pos'], p['nrm'], w, M)
    return prims, imgs, Ws, O, c

REF = {'cub': 'cub-cocoa.glb', 'mon': 'monster-maw.glb'}
def finalize(prims, imgs, Ws, O, c, models_dir, out_path):
    ref, par = ref_skeleton(os.path.join(models_dir, REF[c['kind']]))
    A = np.vstack([p['pos'] for p in prims]); floor = A[:, 1].min()
    off = np.array([0, -floor, -O['waist'][2]])
    k = c['height'] / (A[:, 1].max() - floor)
    P = lambda x: (np.asarray(x) + off) * k
    for p in prims: p['pos'] = P(p['pos'])
    pos = {'Root': np.zeros(3), 'Spine': P([0, O['waist'][1], O['waist'][2]]) * [0, 1, 1], 'Head': P(O['neck']) * [0, 1, 1]}
    for sd in 'LR':
        pos['Arm.' + sd], pos['Forearm.' + sd], pos['Palm.' + sd] = P(O['sh' + sd]), P(O['el' + sd]), P(O['wr' + sd])
        rp = ref['Palm.' + sd][:3, 3]; kh = np.linalg.norm(P(O['tip' + sd]) - pos['Palm.' + sd]) / np.linalg.norm(ref['MiddleTip.' + sd][:3, 3] - rp) * 0.8
        for f in ('Thumb', 'Index', 'Middle', 'Outer'):
            for t in ('', 'Tip'):
                n = f + t + '.' + sd; pos[n] = pos['Palm.' + sd] + (ref[n][:3, 3] - rp) * kh
    jw = {}
    for n in REFJ:
        Mx = ref[n].copy(); Rm = Mx[:3, :3]; Mx[:3, :3] = Rm / np.linalg.norm(Rm, axis=0); Mx[:3, 3] = pos[n]; jw[n] = Mx
    jpar = {n: par.get(n) if par.get(n) in REFJ else None for n in REFJ}
    legs = any(Ws_.sum(0)[BI['thighL']] > 0 for Ws_ in Ws)
    # bản 33: quái có chân và có mốc hông / gối / cổ chân: thêm xương đùi, cẳng chân, bàn chân thật (game tự bước bằng IK, đi bằng cả tay lẫn chân);
    # không có mốc thì vẫn dùng khớp "Feet" đứng yên như bản 30
    legBones = legs and all(lk + sd in O for lk in ('hip', 'knee', 'ankle') for sd in 'LR')
    if legBones:
        for sd in 'LR':
            for nm, lk, par0 in (('Thigh', 'hip', 'Root'), ('Shin', 'knee', 'Thigh.'), ('Foot', 'ankle', 'Shin.')):
                Mx = np.eye(4); Mx[:3, 3] = P(O[lk + sd]); n = nm + '.' + sd; jw[n] = Mx; jpar[n] = par0 if par0 == 'Root' else par0 + sd
    elif legs:
        jw['Feet'] = np.eye(4); jpar['Feet'] = None
    names = list(jw.keys()); gi = {n: i for i, n in enumerate(names)}
    gmap = {'root': 'Root', 'spine': 'Spine', 'head': 'Head'}
    for sd in 'LR': gmap.update({'arm' + sd: 'Arm.' + sd, 'fore' + sd: 'Forearm.' + sd, 'hand' + sd: 'Palm.' + sd})
    Wg = []
    hipY = P(O.get('hipL', [0, 0, 0]))[1] if legs else 0
    for p, w in zip(prims, Ws):
        g = np.zeros((len(w), len(names)))
        for b, gname in gmap.items(): g[:, gi[gname]] += w[:, BI[b]]
        if legBones:
            for sd in 'LR':
                for b, nm in (('thigh', 'Thigh'), ('shin', 'Shin'), ('foot', 'Foot')): g[:, gi[nm + '.' + sd]] += w[:, BI[b + sd]]
        elif legs:
            lw = sum(w[:, BI[b + sd]] for b in ('thigh', 'shin', 'foot') for sd in 'LR')
            f = np.clip(1 - p['pos'][:, 1] / max(hipY, 1e-3), 0, 1) ** 1.3
            g[:, gi['Feet']] += lw * f; g[:, gi['Root']] += lw * (1 - f)
        Wg.append(g)
    for p in prims: p['mname'] = c.get('mats', {}).get(p['mname'], p['mname'])
    write(out_path, c['top'], prims, imgs, Wg, jw, jpar, c['top'])
    return pos

if __name__ == '__main__':
    src, models, out = sys.argv[1], sys.argv[2], sys.argv[3]; names = sys.argv[4:] or list(CFG)
    for n in names:
        prims, imgs, Ws, O, c = build(n, src, out)
        arr = [np.asarray(i) for i in imgs]
        parts = [(p['pos'], p['idx'], p['uv'], arr[p['img']] if p['img'] is not None else None, p['fac']) for p in prims]
        ve.sheet(parts, f"/tmp/b30/w/{n}_posed.png")
        pos = finalize(prims, imgs, Ws, O, CFG[n], models, os.path.join(out, CFG[n]['out'] + '.glb'))
        A = np.vstack([p['pos'] for p in prims]); print(n, A.min(0).round(3), A.max(0).round(3), {k: np.round(v, 2) for k, v in O.items() if isinstance(v, np.ndarray)})
