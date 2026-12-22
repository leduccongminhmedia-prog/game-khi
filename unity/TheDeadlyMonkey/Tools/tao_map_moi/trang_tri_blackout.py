# Đồ trang trí cho map Mất Điện, chỉ để nhìn (không có va chạm nên không đổi lối chơi):
# ốp chân tường, ống nước, ống gió, dây điện chùng, và một ảnh decal chung (vết ố, vết nứt, giấy rơi, biển báo, vết cào).
# Mọi thứ dùng lại vật liệu sẵn có của map; decal chỉ thêm một vật liệu. Toạ độ game: x, y lên trên, z = -y Blender.
import io, math, os
import numpy as np
from PIL import Image, ImageDraw, ImageFilter, ImageFont

FONTS = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', 'Assets', 'TheDeadlyMonkey', 'Resources', 'fonts')
FL, CEIL, HX, HZ = 6.0, 12.0, 16.2, 12.2      # sàn tầng trên, trần, nửa sảnh trống
CELL = 512; NCELL = 4
DRIP1, DRIP2, RING, GRIME, CRACK, MOLD, PAPER, ARROW, P_VOLT, P_LOST, P_RULES, P_POWER, CLAW, SMEAR, VENT, STENCIL = range(16)


# ---------------------------------------------------------------- ảnh decal 2048 x 2048
def fbm(rs, n=CELL, octs=(4, 8, 16, 32, 64), fall=0.55):
    a = np.zeros((n, n)); w = 1; s = 0
    for o in octs:
        a += w * np.asarray(Image.fromarray(rs.random((o + 1, o + 1)).astype(np.float32)).resize((n, n), Image.BICUBIC)); s += w; w *= fall
    return a / s


def ss(a, b, x): t = np.clip((x - a) / (b - a), 0, 1); return t * t * (3 - 2 * t)


def make_atlas():
    rs = np.random.default_rng(11); W = CELL * NCELL; im = Image.new('RGBA', (W, W), (0, 0, 0, 0))
    y, x = np.mgrid[0:CELL, 0:CELL] / (CELL - 1.0); cx, cy = x - .5, y - .5; r = np.hypot(cx, cy) * 2
    edge = ss(0, .08, x) * ss(0, .08, 1 - x) * ss(0, .06, y) * ss(0, .06, 1 - y)
    def put(k, rgb, a):
        c = np.zeros((CELL, CELL, 4), np.uint8); c[..., :3] = np.clip(np.broadcast_to(np.asarray(rgb, float), (CELL, CELL, 3)), 0, 255); c[..., 3] = np.clip(a, 0, 1) * 255
        im.paste(Image.fromarray(c), ((k % NCELL) * CELL, (k // NCELL) * CELL))
    for k in (DRIP1, DRIP2):  # nước chảy từ mép trên xuống
        col = np.asarray(Image.fromarray(rs.random((1, 46)).astype(np.float32)).resize((CELL, 1), Image.BICUBIC))[0]; ln = np.clip(col, 0, 1) ** 1.6
        body = ss(0, .35, ln[None] * 1.05 - y) * (.45 + .55 * fbm(rs)); top = ss(.22, 0, y) * fbm(rs) * .9
        put(k, (58, 38, 16), np.maximum(body * .8, top) * ss(0, .1, x) * ss(0, .1, 1 - x) * .8)
    q = r + (fbm(rs) - .5) * .7
    put(RING, (92, 62, 24), (ss(.82, .74, q) * .30 + ss(.12, 0, np.abs(q - .76)) * .45 + ss(.08, 0, np.abs(q - .5)) * .22) * ss(1, .9, r))
    put(GRIME, (22, 17, 11), ss(.38, .72, fbm(rs) * 1.15) * ss(1, .35, r) * .42)
    c = Image.new('L', (CELL, CELL), 0); d = ImageDraw.Draw(c)
    def crack(px, py, an, ln, w):
        for _ in range(ln):
            nx, ny = px + math.cos(an) * 13, py + math.sin(an) * 13; d.line([px, py, nx, ny], fill=235, width=max(1, int(w))); px, py = nx, ny; an += rs.normal(0, .42); w *= .965
            if rs.random() < .13 and w > 1.4: crack(px, py, an + rs.choice([-1, 1]) * .9, ln // 2, w * .6)
    for a0 in (0.3, 2.3, 4.4): crack(256, 256, a0, 19, 5)
    put(CRACK, (14, 11, 8), np.asarray(c.filter(ImageFilter.GaussianBlur(.8))) / 255. * ss(1, .8, r))
    put(MOLD, (24, 34, 20), ss(.52, .66, fbm(rs, octs=(8, 16, 32, 64, 128), fall=.8)) * ss(.95, .2, r) * .8)
    p = Image.new('RGBA', (CELL, CELL), (150, 142, 118, 0))
    for _ in range(6):  # giấy rơi
        s = Image.new('RGBA', (120, 160), (205, 197, 170, 255)); e = ImageDraw.Draw(s)
        for ly in range(18, 140, 10): e.line([14, ly, 14 + int(rs.integers(50, 92)), ly], fill=(110, 104, 92, 255), width=3)
        s = s.rotate(float(rs.integers(0, 360)), expand=True, resample=Image.BICUBIC); p.alpha_composite(s, (int(rs.integers(0, CELL - s.width)), int(rs.integers(0, CELL - s.height))))
    im.paste(p, ((PAPER % 4) * CELL, (PAPER // 4) * CELL))
    font = lambda n, s: ImageFont.truetype(os.path.join(FONTS, n), s)
    def art(k, fn, wear, bg=(0, 0, 0, 0)):
        s = Image.new('RGBA', (CELL, CELL), bg); fn(ImageDraw.Draw(s)); a = np.asarray(s).astype(float); n = fbm(rs, octs=(8, 16, 32, 64, 128), fall=.85)
        a[..., :3] *= (.72 + .4 * fbm(rs))[..., None]; a[..., 3] *= 1 - wear * ss(.5, .62, n); im.paste(Image.fromarray(np.clip(a, 0, 255).astype(np.uint8)), ((k % 4) * CELL, (k // 4) * CELL))
    def T(d, xy, s, f, fill): d.text(xy, s, font=f, fill=fill, anchor='mm')
    A = 'Anton-Regular.ttf'; B = 'BarlowCondensed-Bold.ttf'; K = (24, 22, 18, 255)
    art(ARROW, lambda d: d.polygon([(256, 40), (420, 220), (318, 220), (318, 470), (194, 470), (194, 220), (92, 220)], fill=(205, 158, 52, 235)), .9)
    def volt(d):
        d.rectangle([66, 16, 446, 496], fill=(196, 152, 34, 255)); d.rectangle([80, 30, 432, 482], outline=K, width=8)
        d.polygon([(280, 60), (180, 220), (246, 220), (216, 340), (336, 170), (264, 170), (310, 60)], fill=K); T(d, (256, 390), 'DANGER', font(A, 78), K); T(d, (256, 452), 'HIGH VOLTAGE', font(B, 46), K)
    def lost(d):
        d.rectangle([66, 16, 446, 496], fill=(206, 196, 166, 255)); T(d, (256, 66), 'MISSING', font(A, 78), (140, 28, 18, 255)); d.rectangle([116, 122, 396, 372], fill=(92, 84, 68, 255))
        m = (40, 34, 28, 255); f = (150, 124, 94, 255)
        for sx in (-1, 1): d.ellipse([256 + sx * 84 - 30, 206, 256 + sx * 84 + 30, 266], fill=m)
        d.ellipse([176, 150, 336, 330], fill=m); d.ellipse([200, 196, 312, 324], fill=f)
        for sx in (-1, 1): d.ellipse([256 + sx * 26 - 13, 222, 256 + sx * 26 + 13, 248], fill=K)
        d.arc([226, 262, 286, 304], 200, 340, fill=K, width=6); T(d, (256, 408), 'LAST SEEN: SECTOR B', font(B, 40), K); T(d, (256, 456), 'DO NOT SEARCH ALONE', font(B, 38), K)
    def rules(d):
        d.rectangle([66, 16, 446, 496], fill=(52, 78, 70, 255)); d.rectangle([66, 16, 446, 112], fill=(178, 60, 34, 255)); T(d, (256, 64), 'IF IT IS LOOSE', font(A, 58), (232, 222, 194, 255))
        for i, s in enumerate(('1  STAY QUIET', '2  FIND A LOCKER', '3  COUNT TO TEN', '4  FIX THE POWER')): d.text((100, 146 + i * 82), s, font=font(B, 54), fill=(232, 222, 194, 255))
    def power(d):
        d.rectangle([66, 16, 446, 496], fill=(198, 188, 158, 255)); T(d, (256, 80), 'FOUR STATIONS', font(A, 60), K); T(d, (256, 440), 'TWO DOORS', font(A, 72), (36, 104, 74, 255))
        for i in range(4): d.rectangle([110 + i * 76, 150, 170 + i * 76, 330], fill=(58, 54, 46, 255)); d.rectangle([126 + i * 76, 170 + (i % 2) * 60, 154 + i * 76, 230 + (i % 2) * 60], fill=(190, 66, 36, 255))
    art(P_VOLT, volt, .3); art(P_LOST, lost, .3); art(P_RULES, rules, .3); art(P_POWER, power, .3)
    c = Image.new('L', (CELL, CELL), 0); d = ImageDraw.Draw(c)
    for i in range(4):
        x0 = 120 + i * 78 + int(rs.integers(-12, 12)); pts = [(x0 + 60 * math.sin(t * 1.6) + rs.normal(0, 2), 30 + t * 440) for t in np.linspace(0, 1, 24)]
        for k in range(23): d.line([pts[k], pts[k + 1]], fill=240, width=int(3 + 13 * math.sin(math.pi * (k + 1) / 24)))
    put(CLAW, (26, 18, 10), np.asarray(c.filter(ImageFilter.GaussianBlur(1.2))) / 255. * .92)
    put(SMEAR, (74, 8, 5), ss(.42, .6, np.asarray(Image.fromarray(rs.random((14, 60)).astype(np.float32)).resize((CELL, CELL), Image.BICUBIC)).T * .7 + fbm(rs) * .4) * ss(1, .5, r) * .9)
    def vent(d):
        d.rectangle([16, 96, 496, 416], fill=(84, 82, 72, 255))
        for i in range(8): d.rectangle([44, 122 + i * 35, 468, 142 + i * 35], fill=(14, 13, 11, 255)); d.rectangle([44, 142 + i * 35, 468, 146 + i * 35], fill=(124, 120, 104, 255))
    art(VENT, vent, 0)
    art(STENCIL, lambda d: (T(d, (256, 200), 'STAFF', font('SairaStencilOne-Regular.ttf', 150), (30, 26, 18, 225)), T(d, (256, 330), 'ONLY', font('SairaStencilOne-Regular.ttf', 150), (30, 26, 18, 225))), .9)
    o = io.BytesIO(); im.save(o, 'PNG', compress_level=6); return o.getvalue()


# ---------------------------------------------------------------- hình khối
class Bag:
    def __init__(s): s.d = {}
    def quad(s, mat, p, n, uv):
        P, N, U, T = s.d.setdefault(mat, ([], [], [], [])); b = len(P); P.extend(p); N.extend([n] * 4); U.extend(uv); T.extend([(b, b + 1, b + 2), (b, b + 2, b + 3)])
    def box(s, mat, x0, y0, z0, x1, y1, z1, k=0.5):
        a, b = np.array([x0, y0, z0], float), np.array([x1, y1, z1], float)
        for ax in range(3):
            i, j = (ax + 1) % 3, (ax + 2) % 3
            for sg in (0, 1):
                n = np.zeros(3); n[ax] = 1 if sg else -1; c = []
                for u, v in ((0, 0), (1, 0), (1, 1), (0, 1)) if sg else ((0, 0), (0, 1), (1, 1), (1, 0)):
                    p = np.zeros(3); p[ax] = (a, b)[sg][ax]; p[i] = (a, b)[u][i]; p[j] = (a, b)[v][j]; c.append(p)
                s.quad(mat, c, n, [((p[2] if ax == 0 else p[0]) * k, (p[2] if ax == 1 else p[1]) * k) for p in c])
    def tube(s, mat, pts, r, seg=8):
        P, N, U, T = s.d.setdefault(mat, ([], [], [], [])); pts = [np.array(p, float) for p in pts]; b = len(P); ln = 0
        for i, p in enumerate(pts):
            t = pts[min(i + 1, len(pts) - 1)] - pts[max(i - 1, 0)]; t /= np.linalg.norm(t); up = np.array([0, 1., 0]) if abs(t[1]) < .9 else np.array([1., 0, 0]); e = np.cross(up, t); e /= np.linalg.norm(e); f = np.cross(t, e)
            if i: ln += np.linalg.norm(p - pts[i - 1])
            for k in range(seg + 1): a = 2 * math.pi * k / seg; n = e * math.cos(a) + f * math.sin(a); P.append(p + n * r); N.append(n); U.append((k / seg * .5, ln * .5))
        for i in range(len(pts) - 1):
            for k in range(seg): q = b + i * (seg + 1) + k; T.extend([(q, q + 1, q + seg + 2), (q, q + seg + 2, q + seg + 1)])
    # decal hình chữ nhật: tâm c, hướng ngang r, hướng lên u, cỡ w x h, ô ảnh k
    def decal(s, k, c, r, u, w, h):
        c, r, u = (np.array(v, float) for v in (c, r, u)); m = 3 / (CELL * NCELL); x0, y0 = (k % NCELL) / NCELL + m, (k // NCELL) / NCELL + m; e = 1 / NCELL - 2 * m
        p = [c - r * w / 2 - u * h / 2, c + r * w / 2 - u * h / 2, c + r * w / 2 + u * h / 2, c - r * w / 2 + u * h / 2]
        s.quad('B_decal', p, np.cross(r, u), [(x0, y0 + e), (x0 + e, y0 + e), (x0 + e, y0), (x0, y0)])


def build_decor(L, signs=()):
    rs = np.random.default_rng(5); B = Bag(); pt = L['points']; walls = L['boxes']['Walls_Paper']
    keep = [(p[0], p[2], -p[1]) for k, p in pt.items() if k.startswith(('Station', 'Tools', 'Hide', 'Watch', 'Soda', 'Time', 'Machine', 'Mannequin', 'Gate'))]
    free = lambda x, y, z, d=2.0: all((x - a) ** 2 + (z - c) ** 2 > d * d or abs(y - b) > 4 for a, b, c in keep)
    keep += [((a[0] + b[0]) / 2, a[1], (a[2] + b[2]) / 2) for a, b, n in signs] + [(x + .15, FL + 1, s * 37.6) for x in (-41, -23, -7, 9, 25, 41) for s in (-1, 1)]
    for a, b, n in signs:  # bảng tôn sơn sau chữ cho dễ đọc (trước chữ vàng chìm vào tường vàng)
        e = 1 - np.abs(n); p, q = a - e * (.24, .16, .24), b + e * (.24, .16, .24); p, q = np.minimum(p - n * .03, p - n * .012), np.maximum(q - n * .03, q - n * .012); B.box('B_green', *p, *q, .5)
    faces = []  # mặt tường: gốc, hướng ngang, pháp tuyến, chiều dài, đáy, đỉnh
    for bx, by, bz, sx, sy, sz, _ in walls:
        x, z = bx, -by; up = bz > FL; lowhall = not up and max(sx, sy) > 20
        if not up and not lowhall: continue
        if sz < 5: continue
        y0 = FL if up else 0.0; h = 1.22 if up else 1.45
        # ốp chân tường sơn xanh + nẹp ngang + nẹp đứng, nhô ra 3-7 cm
        ln = max(sx, sy); m = max(1, round(ln / 1.7))
        for sg in (-1, 1):  # hai đầu tường: cùng ốp xanh + nẹp (mặt nào áp vào tường khác thì bước lọc mặt khuất tự bỏ)
            e = np.array([sg, 0, 0]) if sx > sy else np.array([0, 0, sg]); w = min(sx, sy) / 2 + .03; q = np.cross([0, 1., 0], e); c = np.array([x, y0, z]) + e * ln / 2; up1 = np.array([0, 1., 0])
            for mat, dd, ya, yb in (('B_green', .03, .16, h), ('B_iron', .065, h, h + .09), ('B_iron', .045, h - .20, h - .16)): B.quad(mat, [c + e * dd + q * s * w + up1 * v for s, v in ((-1, ya), (1, ya), (1, yb), (-1, yb))], e, [(-w * .5, ya * .5), (w * .5, ya * .5), (w * .5, yb * .5), (-w * .5, yb * .5)])
        for sg in (-1, 1):
            nrm = np.array([0, 0, sg]) if sx > sy else np.array([sg, 0, 0]); d = (sy if sx > sy else sx) / 2; o = np.array([x, 0, z]) + nrm * (d + .012)
            if up and max(abs(o[0]) - 47.5, abs(o[2]) - 37.5) > .4: continue            # mặt ngoài map
            if not up and (abs(o[0]) > HX - .1 or abs(o[2]) > HZ - .1): continue
            r = np.cross([0, 1., 0], nrm); up1 = np.array([0, 1., 0]); at = lambda s, w, y: o - nrm * .012 + r * s + nrm * w + up1 * (y0 + y)  # chỉ dựng mặt nhìn thấy (hộp 6 mặt làm card màn hình nặng thêm)
            def face(mat, a, b, w, y, yy, k=.5): B.quad(mat, [at(a, w, y), at(b, w, y), at(b, w, yy), at(a, w, yy)], nrm, [(a * k, y * k), (b * k, y * k), (b * k, yy * k), (a * k, yy * k)])
            hl = ln / 2 + .03; face('B_green', -hl, hl, .03, .16, h); face('B_iron', -hl, hl, .065, h, h + .09); face('B_iron', -hl, hl, .045, h - .20, h - .16)
            B.quad('B_iron', [at(-hl, .065, h + .09), at(hl, .065, h + .09), at(hl, 0, h + .09), at(-hl, 0, h + .09)], up1, [(-hl * .5, 0), (hl * .5, 0), (hl * .5, .03), (-hl * .5, .03)])
            for i in range(m + 1): t = -ln / 2 + ln * i / m; face('B_iron', t - .035, t + .035, .05, .16, h)
            for s in (-1, 1): B.quad('B_iron', [at(s * hl, 0, .16), at(s * hl, .065, .16), at(s * hl, .065, h + .09), at(s * hl, 0, h + .09)], r * s, [(0, 0), (.03, 0), (.03, .6), (0, .6)])
            faces.append((o, np.cross([0, 1., 0], nrm), nrm, ln, y0, CEIL if up else 5.45, h))
    U = np.array([0, 1., 0]); posters = [P_VOLT, P_LOST, P_RULES, P_POWER, STENCIL, VENT]; pi = 0
    for o, r, n, ln, y0, y1, h in faces:
        for _ in range(max(1, int(ln / 4.5))):                                           # nước chảy từ trần
            w, hh = rs.uniform(1.2, 2.8), rs.uniform(1.4, 3.2 if y0 else 2.2); t = rs.uniform(-ln / 2 + w / 2, ln / 2 - w / 2) if ln > w else 0
            if ln > w: B.decal(int(rs.choice([DRIP1, DRIP2])), o + r * t + U * (y1 - .28 - hh / 2), r, U, w, hh)
        for _ in range(max(1, int(ln / 7))):                                             # biển báo, áp phích, lưới gió
            t = rs.uniform(-ln / 2 + .8, ln / 2 - .8); c = o + r * t + U * (y0 + 2.35)
            if not free(*c, 2.1): continue
            k = posters[pi % 6]; pi += 1
            if k == VENT: c = c + U * 1.9
            s = 1.35 if k in (VENT, STENCIL) else 1.15; B.decal(k, c + n * .004, r, U, s, s)
        if rs.random() < .55 and ln > 4:                                                 # mốc sát ốp tường
            w = rs.uniform(1.6, 2.8); t = rs.uniform(-ln / 2 + w / 2, ln / 2 - w / 2); B.decal(MOLD, o + r * t + U * (y0 + h + .1 + w * .3), r, U, w, w * .6)
    for i, (x, z) in enumerate([(-24.8, 3.6), (24.8, -3.6), (-18.7, 6.5), (18.7, -6.5)]):  # vết cào gần chỗ quái chui lên
        for o, r, n, ln, y0, y1, h in faces:
            if y0 and abs(n[0]) > .5 and abs(o[0] - x) < .5 and abs(o[2] - z) < ln / 2 + 1: B.decal(CLAW, (o[0] + n[0] * .006, y0 + 2.5, np.clip(z, o[2] - ln / 2 + .8, o[2] + ln / 2 - .8)), r, U, 1.5, 1.9)
    def flat(k, x, y, z, w, up=1, a=None):
        a = rs.uniform(0, 6.28) if a is None else a; c, s = math.cos(a), math.sin(a); B.decal(k, (x, y, z), (c, 0, s), (s, 0, -c) if up > 0 else (-s, 0, c), w, w)
    def spots(n, w0, w1):
        while n:
            w = rs.uniform(w0, w1); x, z = rs.uniform(-46, 46), rs.uniform(-36, 36)
            if abs(x) < HX + w * .75 and abs(z) < HZ + w * .75: continue
            n -= 1; yield x, z, w
    for i, (x, z, w) in enumerate(spots(75, 3, 6)): flat(GRIME, x, FL + .013 + i * 5e-5, z, w)
    for x, z, w in spots(46, .7, 1.1): flat(PAPER, x, FL + .019, z, w)
    for x, z, w in spots(5, 1.6, 2.4): flat(SMEAR, x, FL + .018, z, w)
    for x, z, w in spots(60, 2, 4.2): flat(RING, x, CEIL - .012, z, w, -1)
    for i in range(16): flat(GRIME, rs.uniform(-13, 13), .013 + i * 5e-5, rs.uniform(-9, 9), rs.uniform(3, 5))
    for i in range(9): flat(CRACK, rs.uniform(-13, 13), .016, rs.uniform(-9.5, 9.5), rs.uniform(2, 3.6))
    for x in (-28.5, -38.5, 28.5, 38.5): flat(ARROW, x, FL + .017, 1.6 if x < 0 else -1.6, 1.5, 1, math.copysign(math.pi / 2, x))  # mũi tên sơn sàn chỉ về hai cổng
    # ống nước dưới trần (nằm trên 11,3 m nên dời nguyên khối khi nâng trần) và ống gió
    for sg in (-1, 1):
        z = sg * 16.4
        for dz, y, r, m in ((0, 11.52, .15, 'B_iron'), (.36, 11.56, .085, 'B_red'), (.60, 11.56, .06, 'B_brass')): B.tube(m, [(x, y, z + sg * dz) for x in (-47.8, 0, 47.8)], r, 6)
        x = sg * 23.4
        for dx, y, r, m in ((0, 11.42, .13, 'B_green'), (.32, 11.44, .07, 'B_red')): B.tube(m, [(x + sg * dx, y, q) for q in (-37.8, 0, 37.8)], r, 6)
        for q in np.arange(-46, 47, 6.0): B.box('B_black', q - .04, 11.33, z - .22, q + .04, 11.37, z + .72) if sg > 0 else B.box('B_black', q - .04, 11.33, z - .72, q + .04, 11.37, z + .22)
        z = sg * 24.6; B.box('B_edge', -47.8, 11.36, z - .55, 47.8, 11.86, z + .55, .4)
        for q in np.arange(-45, 46, 3.0): B.box('B_iron', q - .05, 11.32, z - .60, q + .05, 11.90, z + .60)
        for x in (-41, -23, -7, 9, 25, 41):  # ống đứng sát tường ngoài
            for dx, r, m in ((0, .10, 'B_iron'), (.3, .065, 'B_red')): B.tube(m, [(x + dx, y, sg * 37.62) for y in (6.05, 11.99)], r, 6)
            for y in (7.9, 10.0): B.box('B_black', x - .2, y, sg * 37.62 - .13, x + .45, y + .07, sg * 37.62 + .2)
    for z0, z1, x, sag in ((-10, -4, -6, .9), (-4, 4, -2.5, 1.0), (-4, 4, 3.2, .8), (4, 10, 7, .9), (4, 10, -9, .7), (-10, -4, 10, .8)):  # dây điện chùng giữa các xà trên sảnh
        B.tube('B_black', [(x + .5 * t, 11.05 - sag * 4 * t * (1 - t), z0 + (z1 - z0) * t) for t in np.linspace(0, 1, 11)], .035, 4)
    return {m: tuple(np.array(a, np.int64 if i == 3 else np.float64) for i, a in enumerate(v)) for m, v in B.d.items()}
