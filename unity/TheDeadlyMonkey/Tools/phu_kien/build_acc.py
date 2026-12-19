# Bản 31: phụ kiện (mũ, kính, khăn, cánh, ba lô...) và ná từ các gói mô hình Thắng gửi (Sketchfab, CC BY 4.0).
# Mỗi món thành một tệp tĩnh acc-<id>.glb / sling-<id>.glb, đã xoay đứng (y lên, mặt trước +z) và đưa gốc toạ độ về điểm gắn:
#   top (đội đầu): giữa đáy; face (trên mặt): giữa mặt trước; neck (cổ): giữa mép trên; back (lưng): giữa mặt trước.
# Bề ngang của món = 1 (món "byH" thì chiều cao = 1). Trong game: cỡ = bề ngang đầu (hoặc thân) của bộ lông đang mặc x k.
# Số đo đầu / thân của từng bộ lông khỉ con đo ở tư thế nghỉ và ghi vào Scripts/Client/AccFit.cs.
# Chạy: python3 build_acc.py <thư mục tải về> <thư mục models> <thư mục Scripts/Client> [ảnh xem thử]
import sys, os, io, json, struct, numpy as np
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '../khi_lethal'))
from make import load
from glb import G, worlds
from PIL import Image
PACKS = {'g': 'e924f377-all_gilla_cosmetics.glb', 'c': '28c5bdbd-gorilla_tag_main_city_cosmetics.glb', 'm': '97931dee-gorilla_tag_music_cosmetics.glb', 's': '10d00800-gorilla_tag_slingshots.glb'}
GOLD = [1.0, 0.76, 0.22, 1]
# id, gói, các nút, chỗ đeo, k, lún (top) / lệch dọc (face), tên, tên Anh, giá
ACC = [
    ('cap_red', 'g', [5], 'top', 1.08, 0.2, 'Mũ lưỡi trai đỏ', 'Red cap', 250),
    ('beanie', 'g', [9, 10], 'top', 1.05, 0.32, 'Mũ len đỏ', 'Red beanie', 250),
    ('chef', 'g', [19], 'top', 0.95, 0.15, 'Mũ đầu bếp', 'Chef hat', 300),
    ('cowboy', 'g', [21], 'top', 1.55, 0.14, 'Mũ cao bồi', 'Cowboy hat', 350),
    ('party', 'g', [50], 'top', 0.72, 0.04, 'Mũ sinh nhật', 'Party hat', 200),
    ('propeller', 'g', [53, 54], 'top', 1.08, 0.2, 'Mũ chong chóng', 'Propeller cap', 350),
    ('tophat', 'g', [62], 'top', 1.2, 0.1, 'Mũ chóp cao', 'Top hat', 400),
    ('viking', 'g', [64], 'top', 1.2, 0.3, 'Mũ Viking vàng', 'Golden viking helmet', 600),
    ('fedora', 'g', [65], 'top', 1.35, 0.3, 'Mũ phớt vàng', 'Golden fedora', 600),
    ('wizard', 'g', [74, 75], 'top', 1.5, 0.12, 'Mũ phù thuỷ sao', 'Star wizard hat', 450),
    ('crown', 'g', [22], 'top', 0.78, 0.04, 'Vương miện', 'Crown', 800),
    ('bunny', 'g', [14, 15, 16], 'top', 0.95, 0.06, 'Tai thỏ', 'Bunny ears', 300),
    ('nonla', 'g', [56], 'top', 1.7, 0.08, 'Nón lá', 'Straw hat', 300),
    ('coconut', 'g', [20], 'top', 1.05, 0.2, 'Mũ gáo dừa', 'Coconut hat', 200),
    ('horns', 'g', [25], 'top', 1.0, 0.35, 'Sừng rồng', 'Dragon horns', 450),
    ('sunhat', 'c', [0], 'top', 1.55, 0.13, 'Mũ rộng vành', 'Sun hat', 250),
    ('pineapple', 'c', [9], 'top', 0.68, 0.05, 'Mũ quả dứa', 'Pineapple hat', 300),
    ('banana', 'c', [10], 'top', 0.85, 0.05, 'Mũ quả chuối', 'Banana hat', 300),
    ('flowers', 'c', [24], 'top', 1.0, 0.1, 'Vòng hoa', 'Flower crown', 250),
    ('ushanka', 'c', [43], 'top', 1.12, 0.38, 'Mũ lông', 'Ushanka', 350),
    ('catears', 'c', [44], 'top', 1.0, 0.1, 'Tai mèo', 'Cat ears', 250),
    ('witch', 'c', [45], 'top', 1.45, 0.1, 'Mũ phù thuỷ đen', 'Witch hat', 400),
    ('trucker', 'c', [47], 'top', 1.08, 0.2, 'Mũ lưỡi trai Monke', 'Monke trucker cap', 300),
    ('helm', 'm', [9], 'top', 1.12, 0.92, 'Mũ bảo hiểm điện tử', 'Electro helmet', 500),
    ('wig_red', 'm', [11], 'top', 1.2, 0.88, 'Tóc giả đỏ', 'Red wig', 300),
    ('wig_black', 'm', [12], 'top', 1.2, 0.88, 'Tóc giả đen', 'Black wig', 300),
    ('shades', 'g', [59], 'face', 1.0, 0.0, 'Kính đen', 'Shades', 250),
    ('skullmask', 'c', [16], 'face', 1.05, -0.05, 'Mặt nạ đầu lâu', 'Skull mask', 400),
    ('goggles', 'c', [18], 'face', 1.05, 0.0, 'Kính bơi', 'Goggles', 250),
    ('sunglasses', 'c', [31], 'face', 1.0, 0.0, 'Kính râm đồi mồi', 'Tortoise sunglasses', 250),
    ('pacifier', 'g', [49], 'faceB', 0.32, -0.3, 'Núm vú giả', 'Pacifier', 150),
    ('bowtie', 'g', [13], 'neckF', 0.5, 0.0, 'Nơ chấm bi', 'Polka bow tie', 150),
    ('necktie', 'g', [41], 'neckF', 0.45, 0.0, 'Cà vạt', 'Necktie', 150),
    ('chain', 'g', [38], 'neck', 0.9, 0.0, 'Dây chuyền vàng', 'Gold chain', 500),
    ('scarf', 'g', [57, 58], 'neck', 1.0, 0.0, 'Khăn len sọc', 'Striped scarf', 200),
    ('bandana', 'g', [4], 'neck', 0.95, 0.0, 'Khăn bandana', 'Bandana', 200),
    ('cape', 'g', [17, 18], 'neck', 1.1, 0.0, 'Áo choàng đỏ', 'Red cape', 400),
    ('backpack', 'g', [3], 'back', 0.75, 0.5, 'Ba lô', 'Backpack', 300),
    ('jetpack', 'g', [40], 'back', 0.85, 0.5, 'Ba lô phản lực', 'Jetpack', 700),
    ('angel', 'g', [0, 1, 2], 'back', 3.0, 0.03, 'Cánh thiên thần', 'Angel wings', 600),
    ('bat', 'g', [6, 7, 8], 'back', 2.8, 0.03, 'Cánh dơi', 'Bat wings', 500),
    ('dragon', 'g', [33, 34, 35, 36, 37], 'back', 2.8, 0.03, 'Cánh rồng', 'Dragon wings', 700),
    ('turtle', 'g', [63], 'back', 1.5, 0.35, 'Mai rùa', 'Turtle shell', 350),
    ('guitar', 'm', [0], 'backH', 1.0, 0.0, 'Đàn ghi-ta điện', 'Electric guitar', 450),
    ('acoustic', 'm', [8], 'backH', 1.0, 0.0, 'Đàn ghi-ta mộc', 'Acoustic guitar', 400),
]
SLING = [('gt_red', 's', [0], 'Ná gỗ đỏ', 'Red wood slingshot', 300), ('gt_wood', 's', [1], 'Ná gỗ mộc', 'Plain wood slingshot', 250)]
SLOT = {'top': 0, 'face': 1, 'faceB': 4, 'neck': 2, 'neckF': 5, 'back': 3, 'backH': 6}

def pack_nodes(prims):
    nodes = []
    for p in prims:
        if p['node'] not in nodes: nodes.append(p['node'])
    return nodes

def write_static(path, name, prims, imgs):
    nodes, meshes, mats, views, accs, images, textures = [], [], [], [], [], [], []
    bin_ = bytearray(); imap = {}
    def add(arr, ctype, typ, target=None, mm=False):
        nonlocal bin_
        dt = {5126: np.float32, 5125: np.uint32, 5123: np.uint16}[ctype]; data = np.ascontiguousarray(arr.astype(dt)).tobytes()
        while len(bin_) % 4: bin_.append(0)
        views.append({'buffer': 0, 'byteOffset': len(bin_), 'byteLength': len(data), **({'target': target} if target else {})}); bin_ += data
        a = {'bufferView': len(views) - 1, 'componentType': ctype, 'count': len(arr), 'type': typ}
        if mm: a['min'] = arr.min(0).tolist(); a['max'] = arr.max(0).tolist()
        accs.append(a); return len(accs) - 1
    for p in prims:
        ti = None
        if p['img'] is not None:
            if p['img'] not in imap:
                im = imgs[p['img']]; w0, h0 = im.size
                w1 = min(512, 1 << int(np.ceil(np.log2(w0)))); h1 = min(512, 1 << int(np.ceil(np.log2(h0))))
                if (w1, h1) != (w0, h0): im = im.resize((w1, h1), Image.LANCZOS)
                b = io.BytesIO(); im.save(b, 'PNG', optimize=True); data = b.getvalue()
                while len(bin_) % 4: bin_.append(0)
                views.append({'buffer': 0, 'byteOffset': len(bin_), 'byteLength': len(data)}); bin_ += data
                images.append({'bufferView': len(views) - 1, 'mimeType': 'image/png'}); textures.append({'sampler': 0, 'source': len(images) - 1})
                imap[p['img']] = len(textures) - 1
            ti = imap[p['img']]
        pbr = {'metallicFactor': 0.0, 'roughnessFactor': 0.7}
        if ti is not None: pbr['baseColorTexture'] = {'index': ti}
        if list(p['fac']) != [1, 1, 1, 1]: pbr['baseColorFactor'] = [float(x) for x in p['fac']]
        mats.append({'name': p['mname'], 'doubleSided': True, 'pbrMetallicRoughness': pbr})
        at = {'POSITION': add(p['pos'], 5126, 'VEC3', 34962, True), 'NORMAL': add(p['nrm'], 5126, 'VEC3', 34962), 'TEXCOORD_0': add(p['uv'], 5126, 'VEC2', 34962)}
        ix = add(p['idx'], 5125 if len(p['pos']) > 65535 else 5123, 'SCALAR', 34963)
        meshes.append({'name': p['mname'], 'primitives': [{'attributes': at, 'indices': ix, 'material': len(mats) - 1}]})
        nodes.append({'name': p['mname'], 'mesh': len(meshes) - 1})
    nodes.append({'name': name, 'children': list(range(len(nodes)))})
    j = {'asset': {'version': '2.0', 'generator': 'TDM phu_kien'}, 'scene': 0, 'scenes': [{'nodes': [len(nodes) - 1]}], 'nodes': nodes, 'meshes': meshes,
         'materials': mats, 'accessors': accs, 'bufferViews': views, 'buffers': [{'byteLength': 0}]}
    if images: j['images'] = images; j['textures'] = textures; j['samplers'] = [{'magFilter': 9729, 'minFilter': 9987}]
    while len(bin_) % 4: bin_.append(0)
    j['buffers'][0]['byteLength'] = len(bin_)
    js = json.dumps(j, separators=(',', ':')).encode()
    while len(js) % 4: js += b' '
    open(path, 'wb').write(struct.pack('<III', 0x46546C67, 2, 28 + len(js) + len(bin_)) + struct.pack('<II', len(js), 0x4E4F534A) + js + struct.pack('<II', len(bin_), 0x004E4942) + bytes(bin_))

def normalize(ps, slot):
    A = np.vstack([p['pos'] for p in ps]); mn, mx = A.min(0), A.max(0); c = (mn + mx) / 2
    if slot == 'top': o = [c[0], mn[1], c[2]]
    elif slot == 'face': o = [c[0], c[1], mx[2]]
    elif slot in ('faceB', 'neckF'): o = [c[0], c[1] if slot == 'faceB' else mx[1], mn[2]]
    elif slot == 'neck': o = [c[0], mx[1], c[2]]
    else: o = [c[0], c[1], mx[2]]
    k = 1 / ((mx[1] - mn[1]) if slot == 'backH' else (mx[0] - mn[0]))
    out = []
    for p in ps:
        q = dict(p); q['pos'] = (p['pos'] - o) * k; out.append(q)
    return out

def cub_fit(path):
    """số đo đầu / thân ở tư thế nghỉ (đơn vị của mô hình)"""
    g = G(path); j = g.j; W = worlds(j); H, B = [], []
    for ni, n in enumerate(j['nodes']):
        if 'mesh' not in n or 'skin' not in n: continue
        if any(t in n.get('name', '').lower() for t in ('hat', 'scarf')): continue
        sk = j['skins'][n['skin']]; names = [j['nodes'][x]['name'] for x in sk['joints']]
        ibm = g.acc(sk['inverseBindMatrices']).reshape(-1, 4, 4).transpose(0, 2, 1)
        Ms = np.array([W[jj] @ ibm[k] for k, jj in enumerate(sk['joints'])])
        hi = names.index('Head'); bi = [names.index(x) for x in ('Spine', 'Root') if x in names]
        for p in j['meshes'][n['mesh']]['primitives']:
            a = p['attributes']; v = g.acc(a['POSITION']); Jn = g.acc(a['JOINTS_0'], raw=True).astype(int); Wt = g.acc(a['WEIGHTS_0']); Wt /= Wt.sum(1, keepdims=True)
            vh = np.c_[v, np.ones(len(v))]; P = np.zeros((len(v), 3))
            for k in range(4): P += Wt[:, k:k + 1] * np.einsum('nij,nj->ni', Ms[Jn[:, k]], vh)[:, :3]
            wh = sum(Wt[:, k] * (Jn[:, k] == hi) for k in range(4)); wb = sum(Wt[:, k] * np.isin(Jn[:, k], bi) for k in range(4))
            H.append(P[wh > 0.5]); B.append(P[wb > 0.5])
    H = np.vstack(H); B = np.vstack(B)
    hmn, hmx = np.percentile(H, 1, 0), np.percentile(H, 99, 0); bmn, bmx = np.percentile(B, 1, 0), np.percentile(B, 99, 0)
    return dict(hx=(hmn[0] + hmx[0]) / 2, hw=hmx[0] - hmn[0], htop=H[:, 1].max(), hbot=hmn[1], hcz=(hmn[2] + hmx[2]) / 2, hfront=hmx[2], hd=hmx[2] - hmn[2],
                bback=bmn[2], bfront=np.percentile(B[B[:, 1] > bmn[1] + (bmx[1] - bmn[1]) * 0.6][:, 2], 98), chest=bmn[1] + (bmx[1] - bmn[1]) * 0.62, bw=bmx[0] - bmn[0], bh=bmx[1] - bmn[1], bcz=(bmn[2] + bmx[2]) / 2)

def anchor(f, slot, k, a):
    """điểm gắn (đơn vị mô hình) và cỡ cho món ở chỗ đeo slot"""
    hh = f['htop'] - f['hbot']
    if slot == 'top': return [f['hx'], f['htop'] - a * hh, f['hcz']], f['hw'] * k
    if slot == 'face': return [f['hx'], f['hbot'] + (0.55 + a) * hh, f['hfront'] + 0.03 * f['hd']], f['hw'] * k
    if slot == 'faceB': return [f['hx'], f['hbot'] + (0.55 + a) * hh, f['hfront'] - 0.04 * f['hd']], f['hw'] * k
    if slot == 'neckF': return [f['hx'], f['hbot'] + 0.05 * hh, max(f['hfront'] - 0.3 * f['hd'], f['bfront'] - 0.03 * f['hd'])], f['hw'] * k
    if slot == 'neck': return [f['hx'], f['hbot'] + 0.1 * hh, f['hcz'] + 0.12 * f['hd']], f['hw'] * k
    if slot == 'back': return [f['hx'], f['chest'], f['bback'] + a * f['bw'] * k], f['bw'] * k  # a: đẩy vào thân (phần dây đeo khuất trong thân)
    return [f['hx'], f['chest'] - 0.1 * f['bh'], f['bback'] + a * f['bw']], f['bh'] * k  # backH

if __name__ == '__main__':
    src, models, client = sys.argv[1], sys.argv[2], sys.argv[3]
    loaded = {}
    def pk(k):
        if k not in loaded: loaded[k] = load(os.path.join(src, PACKS[k]))
        return loaded[k]
    built = {}
    for (aid, pack, idx, slot, k, a, vi, en, price) in ACC + [(s[0], s[1], s[2], 'sling', 1, 0, s[3], s[4], s[5]) for s in SLING]:
        prims, imgs, _ = pk(pack); nodes = pack_nodes(prims)
        ps = [dict(p) for p in prims if nodes.index(p['node']) in idx]
        for p in ps:
            if p['img'] is None and 'gold' in p['mname'].lower(): p['fac'] = GOLD
            if p['img'] is None and 'dragon' in p['mname'].lower(): p['fac'] = [0.55, 0.12, 0.1, 1]  # cánh rồng gốc không có ảnh màu (chỉ trắng): tô đỏ sẫm
        if slot == 'sling':  # ná: giữa đáy, cao 0,42 m (như ná vẽ sẵn của game)
            A = np.vstack([p['pos'] for p in ps]); mn, mx = A.min(0), A.max(0); kk = 0.42 / (mx[1] - mn[1])
            for p in ps: p['pos'] = (p['pos'] - [(mn[0] + mx[0]) / 2, mn[1], (mn[2] + mx[2]) / 2]) * kk
            write_static(os.path.join(models, 'sling-' + aid + '.glb'), aid, ps, imgs)
        else:
            ps = normalize(ps, slot); built[aid] = ps
            write_static(os.path.join(models, 'acc-' + aid + '.glb'), aid, ps, imgs)
    furs = ['cocoa', 'black', 'honey', 'ivory', 'lagoon', 'lost', 'deadape', 'gtag', 'gtag_lava', 'gtag_sky']
    fits = {f: cub_fit(os.path.join(models, 'cub-' + f + '.glb')) for f in furs if os.path.exists(os.path.join(models, 'cub-' + f + '.glb'))}
    cs = ['// Tự sinh bởi Tools/phu_kien/build_acc.py (bản 31). Không sửa tay: chạy lại công cụ.',
          '// FIT: số đo bộ lông khỉ con ở tư thế nghỉ (đơn vị mô hình): hx, hw, htop, hbot, hcz, hfront, hd, bback, chest, bw, bh, bfront.',
          '// ACC: chỗ đeo (0 đầu, 1 mặt (gốc ở mặt trước món), 2 cổ, 3 lưng, 4 mặt (gốc ở mặt sau món), 5 trước ngực, 6 lưng theo chiều cao), k (cỡ so với đầu / thân), a (lún xuống / lệch dọc), byH (cỡ theo chiều cao thân).',
          'using System.Collections.Generic;', 'namespace TDM.Client', '{', '    public static class AccFit', '    {',
          '        public static readonly Dictionary<string, float[]> FIT = new Dictionary<string, float[]>', '        {']
    for f, d in fits.items():
        cs.append('            ["%s"] = new[] { %s },' % (f, ', '.join('%.4ff' % d[x] for x in ('hx', 'hw', 'htop', 'hbot', 'hcz', 'hfront', 'hd', 'bback', 'chest', 'bw', 'bh', 'bfront'))))
    cs += ['        };', '        public static readonly Dictionary<string, (int slot, float k, float a, bool byH)> ACC = new Dictionary<string, (int, float, float, bool)>', '        {']
    for (aid, pack, idx, slot, k, a, vi, en, price) in ACC:
        cs.append('            ["%s"] = (%d, %.3ff, %.3ff, %s),' % (aid, SLOT[slot], k, a, 'false'))
    cs += ['        };', '    }', '}']
    open(os.path.join(client, 'AccFit.cs'), 'w').write('\n'.join(cs) + '\n')
    json.dump({'acc': [(x[0], x[6], x[7], x[8]) for x in ACC], 'sling': [(s[0], s[3], s[4], s[5]) for s in SLING]}, open('/tmp/b30/w/acc_list.json', 'w'), ensure_ascii=False)
    # xem thử: ghép từng món lên khỉ đứng nghỉ
    if len(sys.argv) > 4:
        sys.path.insert(0, '/tmp/b30'); import ve
        from PIL import ImageDraw
        sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), '../khi_lethal'))
        import restpos_lib as RP
        out = sys.argv[4]; Sz = 170
        for fur in sys.argv[5].split(','):
            body = RP.rest_parts(os.path.join(models, 'cub-' + fur + '.glb'))
            f = fits[fur]; n = len(ACC); cols = 8; rows = (n + cols - 1) // cols
            Wim = Image.new('RGB', (cols * Sz, rows * Sz * 2), (40, 40, 40)); d = ImageDraw.Draw(Wim)
            for i, (aid, pack, idx, slot, k, a, vi, en, price) in enumerate(ACC):
                prims, imgs, _ = pk(pack); arr = [np.asarray(im) for im in imgs]
                anc, size = anchor(f, slot, k, a)
                parts = list(body) + [(p['pos'] * size + anc, p['idx'], p['uv'], arr[p['img']] if p['img'] is not None else None, p['fac']) for p in built[aid]]
                Ap = np.vstack([q[0] for q in parts]); ctr = np.array([0, (f['hbot'] + f['htop']) / 2 - 0.1, 0]); span = (f['htop'] - 0) * 1.25
                Wim.paste(ve.ortho(parts, (0, 1, 2), (1, 1), Sz, span, ctr), ((i % cols) * Sz, (i // cols) * Sz * 2))
                Wim.paste(ve.ortho(parts, (2, 1, 0), (-1, 1), Sz, span, ctr), ((i % cols) * Sz, (i // cols) * Sz * 2 + Sz))
                d.text(((i % cols) * Sz + 2, (i // cols) * Sz * 2 + 2), aid, fill=(255, 255, 0))
            Wim.save(out.replace('.png', '_' + fur + '.png'))
