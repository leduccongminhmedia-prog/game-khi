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

def build(name, src_dir, out_dir, prev_dir=None):
    c = CFG[name]; prims, imgs, J = load(os.path.join(src_dir, c['src']))
    if 'mapper' in c and prims[0]['jw'] is not None: Ws = skin_weights(prims, c['mapper'])
    else: Ws = [tpose_weights(p['pos'], c['tw']) for p in prims]
    L = c['lm'](J) if callable(c['lm']) else c['lm']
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
    if legs:
        jw['Feet'] = np.eye(4); jpar['Feet'] = None
    names = list(jw.keys()); gi = {n: i for i, n in enumerate(names)}
    gmap = {'root': 'Root', 'spine': 'Spine', 'head': 'Head'}
    for sd in 'LR': gmap.update({'arm' + sd: 'Arm.' + sd, 'fore' + sd: 'Forearm.' + sd, 'hand' + sd: 'Palm.' + sd})
    Wg = []
    hipY = P(O.get('hipL', [0, 0, 0]))[1] if legs else 0
    for p, w in zip(prims, Ws):
        g = np.zeros((len(w), len(names)))
        for b, gname in gmap.items(): g[:, gi[gname]] += w[:, BI[b]]
        if legs:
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
