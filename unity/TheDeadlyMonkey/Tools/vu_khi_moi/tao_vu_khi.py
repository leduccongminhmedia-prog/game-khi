# Bản 36: đưa 10 vũ khí mới (gói Level-0 Horror 06–10, Relay Tools 11–15) vào game:
# - GLB: thu ảnh vân về tối đa 256 px (vũ khí nhỏ trên màn hình, đỡ tốn bộ nhớ điện thoại), lưu StreamingAssets/models/weap-<mã>.glb
# - Âm thanh: Equip / Attack / Impact -> Resources/snd/weap/<mã>_equip|atk|hit.wav; nhạc nền hai gói -> Resources/snd/amb/
# Chạy: python3 tao_vu_khi.py <thư mục đã giải nén các gói> <thư mục project TheDeadlyMonkey>
import io, json, os, shutil, struct, sys
from PIL import Image
SRC, PROJ = sys.argv[1], sys.argv[2]
W = [('axe', '0-Horror-Pack/06_Fire-Axe'), ('hammer', '0-Horror-Pack/07_Pile-Hammer'), ('crescent', '0-Horror-Pack/08_Crescent'),
     ('thornbat', '0-Horror-Pack/09_Thorn-Bat'), ('auger', '0-Horror-Pack/10_Auger'), ('wrench', 'Tools-Pack/11_Pipe-Wrench'),
     ('valve', 'Tools-Pack/12_Valve'), ('spade', 'Tools-Pack/13_Spade'), ('cutters', 'Tools-Pack/14_Cutters'), ('tripbox', 'Tools-Pack/15_Trip-Box')]
MAXPX = 256

def shrink_glb(src, dst):
    b = open(src, 'rb').read(); n = struct.unpack('<I', b[12:16])[0]; j = json.loads(b[20:20 + n]); o = 20 + n
    bl = struct.unpack('<I', b[o:o + 4])[0]; binb = b[o + 8:o + 8 + bl]
    views = j['bufferViews']; imgv = {im['bufferView']: im for im in j.get('images', []) if 'bufferView' in im}
    out = bytearray()
    for i, v in enumerate(views):
        data = binb[v.get('byteOffset', 0):v.get('byteOffset', 0) + v['byteLength']]
        if i in imgv:
            im = Image.open(io.BytesIO(data)); im.load()
            if max(im.size) > MAXPX:
                k = MAXPX / max(im.size); im = im.resize((max(4, int(im.width * k)), max(4, int(im.height * k))), Image.LANCZOS)
            buf = io.BytesIO()
            if im.mode in ('RGBA', 'LA') or imgv[i].get('mimeType') == 'image/png': im.save(buf, 'PNG'); imgv[i]['mimeType'] = 'image/png'
            else: im.convert('RGB').save(buf, 'JPEG', quality=88); imgv[i]['mimeType'] = 'image/jpeg'
            data = buf.getvalue()
        while len(out) % 4: out.append(0)
        v['byteOffset'] = len(out); v['byteLength'] = len(data); out += data
    while len(out) % 4: out.append(0)
    j['buffers'] = [{'byteLength': len(out)}]
    js = json.dumps(j, separators=(',', ':')).encode()
    while len(js) % 4: js += b' '
    total = 12 + 8 + len(js) + 8 + len(out)
    open(dst, 'wb').write(struct.pack('<III', 0x46546C67, 2, total) + struct.pack('<II', len(js), 0x4E4F534A) + js + struct.pack('<II', len(out), 0x004E4942) + bytes(out))

models = os.path.join(PROJ, 'Assets', 'StreamingAssets', 'models'); snd = os.path.join(PROJ, 'Assets', 'TheDeadlyMonkey', 'Resources', 'snd')
os.makedirs(os.path.join(snd, 'weap'), exist_ok=True); os.makedirs(os.path.join(snd, 'amb'), exist_ok=True)
for wid, d in W:
    base = os.path.join(SRC, d); name = os.path.basename(d)
    shrink_glb(os.path.join(base, name + '.glb'), os.path.join(models, 'weap-' + wid + '.glb'))
    for k, kk in (('Equip', 'equip'), ('Attack', 'atk'), ('Impact', 'hit')):
        shutil.copyfile(os.path.join(base, name + '_' + k + '.wav'), os.path.join(snd, 'weap', wid + '_' + kk + '.wav'))
    # ảnh ô tủ đồ: 256 x 256 nền trong, món nằm giữa
    im = Image.open(os.path.join(base, name + '.png')).convert('RGBA'); bb = im.getbbox(); im = im.crop(bb) if bb else im
    k = 236 / max(im.size); im = im.resize((max(1, int(im.width * k)), max(1, int(im.height * k))), Image.LANCZOS)
    card = Image.new('RGBA', (256, 256), (0, 0, 0, 0)); card.paste(im, ((256 - im.width) // 2, (256 - im.height) // 2), im)
    card.save(os.path.join(PROJ, 'Assets', 'StreamingAssets', 'ui', 'shop', 'weap_' + wid + '.png'))
    print(wid, os.path.getsize(os.path.join(models, 'weap-' + wid + '.glb')) // 1024, 'KB')
shutil.copyfile(os.path.join(SRC, '0-Horror-Pack/Level-0_Loop.wav'), os.path.join(snd, 'amb', 'level0_loop.wav'))
shutil.copyfile(os.path.join(SRC, 'Tools-Pack/Relay_Hum.wav'), os.path.join(snd, 'amb', 'relay_hum.wav'))
