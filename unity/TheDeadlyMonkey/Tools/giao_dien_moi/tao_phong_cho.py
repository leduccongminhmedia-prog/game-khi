# Bản 40: bộ hình cho màn Phòng chờ và bảng Tuỳ chọn thêm, vẽ theo mẫu Phong-Cho (index.html) bạn gửi:
# khung bảng, nút thép / vàng / đỏ, ghế trống viền đứt, thẻ người chơi, ô nhập, khung thẻ chế độ, dải sọc, ảnh nền phòng.
# Chạy: python3 tao_phong_cho.py <thư mục đã giải nén Phong-Cho> <thư mục project TheDeadlyMonkey>
# (biểu tượng SVG đổi sang PNG bằng: node svg_sang_png.js <Phong-Cho/icon> <...>/StreamingAssets/ui/room)
import os, sys
from PIL import Image, ImageDraw, ImageFilter, ImageEnhance
SRC, PROJ = sys.argv[1], sys.argv[2]
OUT = os.path.join(PROJ, 'Assets', 'StreamingAssets', 'ui', 'room'); os.makedirs(OUT, exist_ok=True)
SS = 4  # vẽ to gấp 4 rồi thu lại cho mép mịn

def hexc(h, a=255):
    h = h.lstrip('#'); a = int(h[6:8], 16) if len(h) == 8 else a
    return (int(h[0:2], 16), int(h[2:4], 16), int(h[4:6], 16), a)

def vgrad(w, h, stops):  # stops: [(t, color)]
    im = Image.new('RGBA', (w, h)); px = im.load()
    for y in range(h):
        t = y / max(1, h - 1)
        for i in range(len(stops) - 1):
            if stops[i][0] <= t <= stops[i + 1][0]:
                a, b = stops[i], stops[i + 1]; k = (t - a[0]) / max(1e-6, b[0] - a[0]); break
        else: a = b = stops[-1]; k = 0
        c = tuple(int(a[1][j] + (b[1][j] - a[1][j]) * k) for j in range(4))
        for x in range(w): px[x, y] = c
    return im

def hgrad(w, h, c0, c1):
    return vgrad(h, w, [(0, c0), (1, c1)]).transpose(Image.Transpose.ROTATE_90).transpose(Image.Transpose.FLIP_TOP_BOTTOM)

def box(name, w, h, fill, border, bw, r, inner=None, left=None):
    W, H = w * SS, h * SS
    mask = Image.new('L', (W, H), 0); ImageDraw.Draw(mask).rounded_rectangle((0, 0, W - 1, H - 1), r * SS, fill=255)
    base = fill.resize((W, H)) if isinstance(fill, Image.Image) else Image.new('RGBA', (W, H), fill)
    im = Image.new('RGBA', (W, H), (0, 0, 0, 0)); im.paste(base, (0, 0), mask)
    d = ImageDraw.Draw(im)
    if inner: d.rounded_rectangle((bw * SS, bw * SS, W - 1 - bw * SS, H - 1 - bw * SS), max(1, (r - bw)) * SS, outline=inner[0], width=int(inner[1] * SS))
    if border: d.rounded_rectangle((0, 0, W - 1, H - 1), r * SS, outline=border, width=max(1, int(bw * SS)))
    if left: d.rectangle((0, 0, left[1] * SS, H), fill=left[0])
    im = im.resize((w, h), Image.LANCZOS); im.save(os.path.join(OUT, name + '.png')); return im

# khung bảng (section): nền chuyển màu tối, viền nâu vàng, viền trong tối 4 px
box('panel', 96, 256, vgrad(96, 256, [(0, hexc('#30291eea')), (0.53, hexc('#161512f7')), (1, hexc('#201e19f7'))]), hexc('#736346'), 1.5, 9, inner=(hexc('#100f0c77'), 4))
# nút thép, nút vàng (chọn / chính), nút đỏ (rời phòng)
box('btn', 64, 64, vgrad(64, 64, [(0, hexc('#3a362d')), (1, hexc('#23211e'))]), hexc('#77684e'), 1, 5)
box('btn_hot', 64, 64, vgrad(64, 64, [(0, hexc('#4a4436')), (1, hexc('#2d2a25'))]), hexc('#ffca50'), 1.5, 5)
box('btn_gold', 64, 64, vgrad(64, 64, [(0, hexc('#ffda72')), (1, hexc('#e6a532'))]), hexc('#ffe3a2'), 1, 5, inner=(hexc('#ba791a66'), 3))
box('btn_red', 64, 64, vgrad(64, 64, [(0, hexc('#4b251f')), (1, hexc('#311917'))]), hexc('#98493a'), 1, 5)
# chip mã phòng, ô nhập chữ, nhãn số phiếu, thẻ chủ phòng (viền trái vàng 4 px)
box('chip', 64, 64, hexc('#16130edb'), hexc('#97835d'), 1, 5)
box('input', 64, 64, hexc('#100f0c'), hexc('#77684e'), 1, 5)
box('tag', 32, 32, hexc('#120f09ce'), None, 0, 3)
box('member', 96, 64, hgrad(96, 64, hexc('#67481899'), hexc('#45331a66')), hexc('#a78242'), 1, 4, left=(hexc('#ffca50'), 3))
box('avatar', 64, 64, hexc('#221c11'), hexc('#a78242'), 1, 5)
# bản 41: nút đỏ lớn (Vào phòng công khai) của màn Chơi online, thẻ ô dưới
box('btn_bigred', 64, 64, vgrad(64, 64, [(0, hexc('#a3342a')), (1, hexc('#6e1a15'))]), hexc('#e0684d'), 1.5, 6, inner=(hexc('#3a0d0a88'), 3))
box('tile', 64, 64, vgrad(64, 64, [(0, hexc('#2c2924ee')), (1, hexc('#191714f2'))]), hexc('#77684e'), 1.5, 6, inner=(hexc('#0c0b0999'), 3))
# khung thẻ chế độ (rỗng giữa): thường viền 2 px, đang chọn viền vàng 3 px
box('mode', 64, 64, (0, 0, 0, 0), hexc('#736346'), 2, 2)
box('mode_on', 64, 64, (0, 0, 0, 0), hexc('#ffca50'), 3, 2)
# ghế trống: viền đứt (lát theo kiểu Tiled nên nét đứt không bị kéo giãn)
def dashed(name, n=32, dash=4, gap=3):
    W = n * SS; im = Image.new('RGBA', (W, W), hexc('#0d0c0955')); d = ImageDraw.Draw(im); c = hexc('#706248'); w = SS
    p = 0
    while p < W:
        d.rectangle((p, 0, min(W, p + dash * SS), w), fill=c); d.rectangle((p, W - w, min(W, p + dash * SS), W), fill=c)
        d.rectangle((0, p, w, min(W, p + dash * SS)), fill=c); d.rectangle((W - w, p, W, min(W, p + dash * SS)), fill=c)
        p += (dash + gap) * SS
    im.resize((n, n), Image.LANCZOS).save(os.path.join(OUT, name + '.png'))
dashed('slot', 28, 4, 3)
# chấm tròn góc thẻ chế độ (thường / đang chọn)
def circ(name, fill, border):
    W = 64 * SS; im = Image.new('RGBA', (W, W), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.ellipse((SS, SS, W - SS, W - SS), fill=fill, outline=border, width=2 * SS); im.resize((64, 64), Image.LANCZOS).save(os.path.join(OUT, name + '.png'))
circ('dot', hexc('#161108b8'), hexc('#d2bd89aa')); circ('dot_on', hexc('#ffca50'), hexc('#ffca50'))
# dải tối chân thẻ chế độ (ảnh map phía sau)
vgrad(4, 128, [(0, hexc('#08080314')), (0.52, hexc('#14110fd6')), (0.77, hexc('#100e0bf0')), (1, hexc('#100e0b'))]).save(os.path.join(OUT, 'mode_shade.png'))
# dải sọc chéo ở đầu bảng, vạch vàng nghiêng trước tiêu đề
def stripes(name, w, h, col, period, width, slant, alpha=1.0):
    W, H = w * SS, h * SS; im = Image.new('RGBA', (W, H), (0, 0, 0, 0)); d = ImageDraw.Draw(im); c = col[:3] + (int(col[3] * alpha),)
    x = -H
    while x < W + H:
        d.polygon([(x, H), (x + width * SS, H), (x + width * SS + slant * H, 0), (x + slant * H, 0)], fill=c); x += period * SS
    im.resize((w, h), Image.LANCZOS).save(os.path.join(OUT, name + '.png'))
stripes('stripes', 52, 15, hexc('#aa8a48'), 8, 4, 0.47, 0.72)
stripes('titlebar', 40, 48, hexc('#ffca50'), 12, 7, 0.31)
# ảnh minh hoạ chế độ (lấy từ map trong game) và ảnh nền phòng
IMG = os.path.join(SRC, 'img')
for mid, f in (('song', 'Cage.jpg'), ('nhiem', 'LOOPHall.jpg'), ('thoat', 'Vault-Lounge.jpg')):
    im = Image.open(os.path.join(IMG, f)).convert('RGB'); k = 520 / im.width; im = im.resize((520, round(im.height * k)), Image.LANCZOS)
    im = ImageEnhance.Color(im).enhance(0.8); y = max(0, (im.height - 440) // 2); im.crop((0, y, 520, y + 440)).save(os.path.join(OUT, 'mode_' + mid + '.jpg'), quality=88)
bg = Image.open(os.path.join(IMG, 'LOOPCorridor.jpg')).convert('RGB'); k = max(1920 / bg.width, 1080 / bg.height)
bg = bg.resize((round(bg.width * k), round(bg.height * k)), Image.LANCZOS); x, y = (bg.width - 1920) // 2, (bg.height - 1080) // 2; bg = bg.crop((x, y, x + 1920, y + 1080)).convert('RGBA')
# phủ như mẫu: tối hai bên (90deg #090907db, #19130378, #100e07aa) và tối dần trên / dưới
side = Image.new('RGBA', (1920, 1080)); px = side.load(); cols = [hexc('#090907db'), hexc('#19130378'), hexc('#100e07aa')]
for xx in range(1920):
    t = xx / 1919; a, b, kk = (cols[0], cols[1], t * 2) if t < 0.5 else (cols[1], cols[2], (t - 0.5) * 2)
    c = tuple(int(a[j] + (b[j] - a[j]) * kk) for j in range(4))
    for yy in range(0, 1080, 1): px[xx, yy] = c
bg = Image.alpha_composite(bg, side)
bg = Image.alpha_composite(bg, vgrad(1920, 1080, [(0, hexc('#130d0377')), (0.42, (0, 0, 0, 0)), (1, hexc('#0d0902bb'))]))
bg.convert('RGB').save(os.path.join(OUT, 'bg.jpg'), quality=88)
print('xong', sorted(os.listdir(OUT)))
