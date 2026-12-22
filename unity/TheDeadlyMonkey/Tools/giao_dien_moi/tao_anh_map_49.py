# Bản 49: ảnh map cho màn tải game (splash.jpg), thẻ map và nền màn Chơi offline, theo map Noel / Mất Điện đã làm đẹp.
# Phần Vượt Nước trong splash.jpg giữ nguyên từng điểm ảnh của ảnh cũ. Ảnh vào phải là 16:9, từ 1920x1080 trở lên.
# Chạy: python3 tao_anh_map_49.py <noel.jpg> <noel_dai_trai.jpg (cây thông ở 1/4 trái)> <mat_dien.jpg> <thư mục project TheDeadlyMonkey>
import os, sys
from PIL import Image, ImageDraw, ImageFilter
noel, dai, dien, proj = sys.argv[1:5]; UI = os.path.join(proj, 'Assets', 'StreamingAssets', 'ui'); W, H = 1920, 1080
def load(f): return Image.open(f).convert('RGB').resize((W, H), Image.LANCZOS).filter(ImageFilter.UnsharpMask(radius=1.2, percent=50, threshold=2))
def cover(im, w, h):
    k = max(w / im.width, h / im.height); im = im.resize((round(im.width * k), round(im.height * k)), Image.LANCZOS); x, y = (im.width - w) // 2, (im.height - h) // 2
    return im.crop((x, y, x + w, y + h))
xmas, bo, left = load(noel), load(dien), load(dai)
for mid, im in (('xmas', xmas), ('blackout', bo)):
    im.save(os.path.join(UI, 'maps', mid + '_big.jpg'), quality=92, subsampling=0); cover(im, 548, 250).save(os.path.join(UI, 'maps', mid + '.jpg'), quality=88)
# màn tải: ba dải chéo, hai vạch vàng (toạ độ đo từ ảnh cũ: đỉnh 800 / 1440, đáy 480 / 1120)
f = os.path.join(UI, 'splash.jpg'); im = Image.open(f).convert('RGB'); S = 4
def mask(pts): return Image.new('L', (W, H)) if not pts else (lambda m: (ImageDraw.Draw(m).polygon([(x * S, y * S) for x, y in pts], fill=255), m.resize((W, H), Image.LANCZOS))[1])(Image.new('L', (W * S, H * S)))
dim = lambda a: a.point(lambda v: round(v * .82))  # tối nhẹ để chữ tên game nổi
im.paste(dim(bo), (0, 0), mask([(800, 0), (1440, 0), (1120, H), (480, H)])); im.paste(dim(left), (0, 0), mask([(0, 0), (800, 0), (480, H), (0, H)]))
for x in (800, 1440): im.paste((205, 163, 60), (0, 0), mask([(x - 3, 0), (x + 3, 0), (x - 317, H), (x - 323, H)]))
im.save(f, quality=92, subsampling=0)
