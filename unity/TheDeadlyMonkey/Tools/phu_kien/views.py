# xem trước từng món: nhìn trước (x,y), nhìn ngang (z,y), nhìn trên (x,z) để biết hướng
import sys, numpy as np
sys.path.insert(0, '../khi_lethal'); from make import load; import ve
from PIL import Image, ImageDraw
SRC = '/mnt/user-data/uploads/'
PACKS = {'s': '10d00800-gorilla_tag_slingshots.glb', 'g': 'e924f377-all_gilla_cosmetics.glb', 'c': '28c5bdbd-gorilla_tag_main_city_cosmetics.glb', 'm': '97931dee-gorilla_tag_music_cosmetics.glb'}
def items(pack, idxs):
    prims, imgs, J = load(SRC + PACKS[pack]); arr = [np.asarray(i) for i in imgs]
    nodes = []
    for p in prims:
        if p['node'] not in nodes: nodes.append(p['node'])
    ps = [p for p in prims if nodes.index(p['node']) in idxs]
    return ps, arr, imgs
if __name__ == '__main__':
    pack = sys.argv[1]; idxs = [int(x) for x in sys.argv[2].split(',')]; out = sys.argv[3]
    prims, imgs, J = load(SRC + PACKS[pack]); arr = [np.asarray(i) for i in imgs]
    nodes = []
    for p in prims:
        if p['node'] not in nodes: nodes.append(p['node'])
    S = 150; W = Image.new('RGB', (S * 3, S * len(idxs)), (40, 40, 40)); d = ImageDraw.Draw(W)
    for r, i in enumerate(idxs):
        ps = [p for p in prims if nodes.index(p['node']) == i]
        parts = [(p['pos'], p['idx'], p['uv'], arr[p['img']] if p['img'] is not None else None, p['fac']) for p in ps]
        for c, (ax, fl) in enumerate((((0, 1, 2), (1, 1)), ((2, 1, 0), (-1, 1)), ((0, 2, 1), (1, -1)))):
            W.paste(ve.ortho(parts, ax, fl, S), (c * S, r * S))
        d.text((2, r * S + 2), f'{i} {nodes[i][:24]}', fill=(255, 255, 0))
    W.save(out)
