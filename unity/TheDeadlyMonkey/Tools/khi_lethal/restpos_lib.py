# lưới khỉ ở tư thế nghỉ (để vẽ thử phụ kiện)
import io, numpy as np
from glb import G, worlds
from PIL import Image
def rest_parts(path):
    g = G(path); j = g.j; W = worlds(j); out = []; imgs = []
    for im in j.get('images', []):
        bv = j['bufferViews'][im['bufferView']]; o = bv.get('byteOffset', 0); imgs.append(np.asarray(Image.open(io.BytesIO(bytes(g.bin[o:o + bv['byteLength']]))).convert('RGB')))
    for ni, n in enumerate(j['nodes']):
        if 'mesh' not in n or 'skin' not in n: continue
        if any(t in n.get('name', '').lower() for t in ('hat', 'scarf', 'hair', 'nap', 'tuft')): continue
        sk = j['skins'][n['skin']]; ibm = g.acc(sk['inverseBindMatrices']).reshape(-1, 4, 4).transpose(0, 2, 1)
        Ms = np.array([W[jj] @ ibm[k] for k, jj in enumerate(sk['joints'])])
        for p in j['meshes'][n['mesh']]['primitives']:
            a = p['attributes']; v = g.acc(a['POSITION']); Jn = g.acc(a['JOINTS_0'], raw=True).astype(int); Wt = g.acc(a['WEIGHTS_0']); Wt /= Wt.sum(1, keepdims=True)
            vh = np.c_[v, np.ones(len(v))]; P = np.zeros((len(v), 3))
            for k in range(4): P += Wt[:, k:k + 1] * np.einsum('nij,nj->ni', Ms[Jn[:, k]], vh)[:, :3]
            mt = j['materials'][p['material']]; pbr = mt.get('pbrMetallicRoughness', {}); t = pbr.get('baseColorTexture')
            col = np.array([0.55, 0.42, 0.3, 1]) if 'COLOR_0' in a else pbr.get('baseColorFactor', [1, 1, 1, 1])
            if 'COLOR_0' in a: col = list(np.clip(g.acc(a['COLOR_0'])[:, :3].mean(0) * 1.6, 0, 1)) + [1]
            uv = g.acc(a['TEXCOORD_0']) if 'TEXCOORD_0' in a else np.zeros((len(v), 2))
            out.append((P, g.acc(p['indices'], raw=True).ravel().astype(int), uv, imgs[j['textures'][t['index']]['source']] if t else None, col))
    return out
