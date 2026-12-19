# Bản 34: bỏ bóng tối "nướng" sẵn trong ảnh thảm (carpet) và trần (tile) của level0.glb: chia cho độ sáng làm mờ, giữ chi tiết vân
import json, struct, io, sys, numpy as np
from PIL import Image, ImageFilter
src, dst = sys.argv[1], sys.argv[2]
b = open(src, 'rb').read(); L = struct.unpack('<I', b[12:16])[0]; j = json.loads(b[20:20 + L]); o = 20 + L; blen = struct.unpack('<I', b[o:o + 4])[0]; binb = b[o + 8:o + 8 + blen]
mats = {m['name']: m for m in j['materials']}
want = set()
for nm in ('carpet', 'tile'):
    t = mats[nm]['pbrMetallicRoughness']['baseColorTexture']['index']; want.add(j['textures'][t]['source'])
repl = {}
for i in want:
    im = j['images'][i]; bv = j['bufferViews'][im['bufferView']]; s0 = bv.get('byteOffset', 0)
    a = np.asarray(Image.open(io.BytesIO(binb[s0:s0 + bv['byteLength']])).convert('RGB')).astype(np.float32) / 255
    lum = a.mean(2); L8 = Image.fromarray((lum * 255).astype(np.uint8))
    bl = np.asarray(L8.filter(ImageFilter.GaussianBlur(40))).astype(np.float32) / 255
    bl2 = np.asarray(L8.filter(ImageFilter.GaussianBlur(6))).astype(np.float32) / 255
    base = np.maximum(np.minimum(bl, bl2), 0.03); tgt = np.percentile(lum, 85)
    d = np.clip(a / base[..., None] * tgt, 0, 1)
    buf = io.BytesIO(); Image.fromarray((d * 255).astype(np.uint8)).save(buf, 'JPEG', quality=88); repl[im['bufferView']] = buf.getvalue()
    im['mimeType'] = 'image/jpeg'
nb = bytearray()
for k, bv in enumerate(j['bufferViews']):
    s0 = bv.get('byteOffset', 0); data = repl.get(k, binb[s0:s0 + bv['byteLength']])
    while len(nb) % 4: nb.append(0)
    bv['byteOffset'] = len(nb); bv['byteLength'] = len(data); nb += data
while len(nb) % 4: nb.append(0)
j['buffers'][0]['byteLength'] = len(nb)
js = json.dumps(j, separators=(',', ':')).encode()
while len(js) % 4: js += b' '
out = struct.pack('<III', 0x46546C67, 2, 12 + 8 + len(js) + 8 + len(nb)) + struct.pack('<II', len(js), 0x4E4F534A) + js + struct.pack('<II', len(nb), 0x004E4942) + bytes(nb)
open(dst, 'wb').write(out); print('ok', len(out), sorted(want))
