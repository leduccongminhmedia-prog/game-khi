# Bản 39: ảnh map cho thẻ chọn map (548x250) và ảnh nền lớn (giữ độ phân giải gốc 1440-1600 px, làm nét nhẹ) của màn Chơi offline / màn vào trận.
# Chạy: python3 tao_anh_map.py <thư mục đã giải nén các gói map> <thư mục project TheDeadlyMonkey>
import os, sys
from PIL import Image, ImageEnhance, ImageFilter
SRC, PROJ = sys.argv[1], sys.argv[2]
OUT = os.path.join(PROJ, 'Assets', 'StreamingAssets', 'ui', 'maps')
VIEW = {'relay': 'Relay-Pack/Views/Overview.jpg', 'loop': 'V2-Pack/Views/LOOPHall.jpg', 'xmas': 'V2-Pack/Views/XMASHall.jpg',
        'noel': 'Pack/Views/Tree.jpg', 'vault': 'Closing/Vault-Hall.jpg', 'rnd': 'V2-Pack/Views/LOOPCorridor.jpg'}
def fit(im, w, h):
    sw, sh = im.size; k = max(w / sw, h / sh); im = im.resize((round(sw * k), round(sh * k)), Image.LANCZOS)
    x, y = (im.width - w) // 2, (im.height - h) // 2; return im.crop((x, y, x + w, y + h))
cards = {}
for mid, f in VIEW.items():
    im = Image.open(os.path.join(SRC, f)).convert('RGB')
    if mid != 'rnd': cards[mid] = fit(im, 548, 250); cards[mid].save(os.path.join(OUT, mid + '.jpg'), quality=86)
    # bản 39b: phóng sẵn lên 1920x1080 bằng Lanczos rồi làm nét (trước 1280x720, máy phóng song tuyến lên màn 1920 nên mờ, vỡ hạt)
    big = fit(im, 1920, 1080).filter(ImageFilter.UnsharpMask(radius=1.8, percent=80, threshold=2))
    if mid == 'rnd': big = ImageEnhance.Color(big).enhance(0.75)
    big.save(os.path.join(OUT, mid + '_big.jpg'), quality=93, subsampling=0)
    print(mid, 'xong')
# thẻ Ngẫu nhiên: ghép 5 ảnh thành dải, tối và mờ đi (như tao_giao_dien.py)
r = Image.new('RGB', (548, 250)); ids = [k for k in VIEW if k != 'rnd']
for i, mid in enumerate(ids):
    x0, x1 = 548 * i // len(ids), 548 * (i + 1) // len(ids); r.paste(cards[mid].crop((x0, 0, x1, 250)), (x0, 0))
r = Image.blend(r.filter(ImageFilter.GaussianBlur(3)), Image.new('RGB', r.size, (20, 18, 14)), 0.55)
r.save(os.path.join(OUT, 'rnd.jpg'), quality=86)
