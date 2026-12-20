# Bản 36: đưa 4 bộ giao diện bạn gửi (Main UI, Offline UI Kit, UI Only, Settings UI) vào game.
# Chạy: python3 tao_giao_dien.py <thư mục chứa các bộ đã giải nén> <thư mục unity/TheDeadlyMonkey>
#   cần các thư mục: The-Deadly-Monkey-Main-UI, Offline-UI-Kit, Deadly-Monkey-Settings-UI, và các gói map (ảnh xem trước)
# Ảnh ghi vào Assets/StreamingAssets/ui (lobby/, kit/, maps/, offline/). Tên tệp giữ như cũ nên mọi màn tự đổi theo.
# Nút có chữ in sẵn chỉ dùng cho tiếng Việt; tiếng Anh dùng bản nền trơn (cắt bỏ chữ) + chữ do game vẽ.
import os, sys
from PIL import Image, ImageDraw, ImageFilter

SRC, PRJ = sys.argv[1], sys.argv[2]
UI = os.path.join(PRJ, "Assets/StreamingAssets/ui")
MAIN = os.path.join(SRC, "The-Deadly-Monkey-Main-UI")
OFF = os.path.join(SRC, "Offline-UI-Kit")
SET = os.path.join(SRC, "Deadly-Monkey-Settings-UI/Buttons")
BG = (11, 10, 8)

def out(rel, im, q=None):
    p = os.path.join(UI, rel); os.makedirs(os.path.dirname(p), exist_ok=True)
    if rel.endswith(".jpg"): im.convert("RGB").save(p, quality=q or 84)
    else: im.save(p)
    print(rel, im.size)

def load(*p): return Image.open(os.path.join(*p)).convert("RGBA")

def blank(im, cap, mid=24, col=None):
    """bỏ chữ ở giữa nút: giữ hai đầu (cap px), phần giữa nối hai cột sạch sát hai đầu"""
    w, h = im.size; x = col if col is not None else cap + 2
    a = im.crop((x, 0, x + 1, h)).resize((mid, h)); b = im.crop((w - cap - 3, 0, w - cap - 2, h)).resize((mid, h))
    m = Image.linear_gradient("L").rotate(90).resize((mid, h))  # 0 trái → 255 phải
    c = Image.composite(b, a, m)  # cột giữa chuyển dần từ màu đầu trái sang màu đầu phải, không có vệt
    o = Image.new("RGBA", (cap * 2 + mid, h)); o.paste(im.crop((0, 0, cap, h)), (0, 0)); o.paste(c, (cap, 0)); o.paste(im.crop((w - cap, 0, w, h)), (cap + mid, 0))
    return o

def rrect(w, h, r, fill_top, fill_bot, line, lw, rivets=False, line2=None, S=3):
    """khung bo góc vẽ to gấp S rồi thu nhỏ cho mịn: nền đổ dọc, viền vàng, đinh tán ở 4 góc (tuỳ chọn)"""
    W, H = w * S, h * S
    g = Image.new("RGBA", (W, H))
    grad = Image.new("RGBA", (1, H))
    for y in range(H):
        t = y / max(1, H - 1); grad.putpixel((0, y), tuple(int(fill_top[i] + (fill_bot[i] - fill_top[i]) * t) for i in range(3)) + (fill_top[3] if len(fill_top) > 3 else 255,))
    grad = grad.resize((W, H))
    m = Image.new("L", (W, H)); ImageDraw.Draw(m).rounded_rectangle((0, 0, W - 1, H - 1), r * S, fill=255)
    g.paste(grad, (0, 0), m)
    d = ImageDraw.Draw(g)
    d.rounded_rectangle((lw * S // 2, lw * S // 2, W - 1 - lw * S // 2, H - 1 - lw * S // 2), r * S, outline=line, width=lw * S)
    if line2: d.rounded_rectangle((6 * S, 6 * S, W - 1 - 6 * S, H - 1 - 6 * S), max(1, r - 5) * S, outline=line2, width=S)
    if rivets:
        for (x, y) in ((11, 11), (w - 12, 11), (11, h - 12), (w - 12, h - 12)):
            d.ellipse(((x - 3) * S, (y - 3) * S, (x + 3) * S, (y + 3) * S), fill=(214, 178, 96, 255))
    return g.resize((w, h), Image.LANCZOS)

def cover(im, w, h):
    s = max(w / im.width, h / im.height); im = im.resize((int(im.width * s + 0.5), int(im.height * s + 0.5)), Image.LANCZOS)
    x, y = (im.width - w) // 2, (im.height - h) // 2; return im.crop((x, y, x + w, y + h))

# ---------- menu chính
out("lobby/m_online.png", load(MAIN, "Buttons/Co-chu/Online.png"))
out("lobby/m_offline.png", load(MAIN, "Buttons/Co-chu/Offline.png"))
for k, n in (("tu_do", "Tu-do"), ("cach_choi", "Cach-choi"), ("cai_dat", "Cai-dat")):
    out("lobby/tile_" + k + ".png", load(MAIN, "Buttons/Co-chu/" + n + ".png"))
out("lobby/tile.png", load(MAIN, "Buttons/Khong-chu/Tu-do.png"))
out("lobby/btn_red.png", load(MAIN, "Buttons/Khong-chu/Online.png"))      # nút đỏ (online, xoá tài khoản)
out("lobby/btn_amber.png", load(MAIN, "Buttons/Khong-chu/Offline.png"))   # nút vàng sẫm (offline, tiếng Anh)
for k, n in (("ic_tu_do", "wardrobe"), ("ic_cach_choi", "guide"), ("ic_cai_dat", "settings"), ("ic_online", "online"), ("ic_offline", "offline")):
    out("lobby/" + k + ".png", load(MAIN, "Icons/" + n + ".png"))

# ---------- nút chung (Cài đặt): vàng = chính, tối viền vàng = phụ
gold = blank(load(SET, "Xong.png"), 40); steel = blank(load(SET, "Mac-dinh.png"), 40)
out("lobby/btn_gold.png", gold); out("lobby/btn_steel.png", steel)
out("kit/plank_gold.png", gold); out("kit/plank_steel.png", steel)
red = load(MAIN, "Buttons/Khong-chu/Online.png"); red = red.resize((int(red.width * 96 / red.height), 96), Image.LANCZOS)
out("kit/plank_red.png", blank(red, 40))
out("lobby/tog_on.png", load(SET, "Cong-tac-Bat.png")); out("lobby/tog_off.png", load(SET, "Cong-tac-Tat.png"))

# ---------- ô chọn (Offline kit): thường / đang chọn (có dấu ✓ ở góc)
out("lobby/opt_off.png", load(OFF, "Unity/Buttons/choice.png")); out("lobby/opt_on.png", load(OFF, "Unity/Buttons/choice_on.png"))
out("offline/more.png", load(OFF, "Unity/Buttons/more.png")); out("offline/action.png", load(OFF, "Unity/Buttons/action.png"))
sq = load(OFF, "Unity/Buttons/square.png")
for n in ("hunter", "monkey", "random", "survive", "infect", "escape", "adjust", "play", "next", "back", "check", "sound", "mute"):
    out("offline/ic_" + n + ".png", load(OFF, "Unity/Icons/" + n + ".png"))
def sqicon(n):
    b = sq.resize((128, 128), Image.LANCZOS); ic = load(OFF, "Unity/Icons/" + n + ".png").resize((64, 64), Image.LANCZOS)
    b.alpha_composite(ic, (32, 32)); return b
out("lobby/close.png", sqicon("close")); out("offline/back.png", sqicon("back"))

# ---------- khung, thẻ, ô nhập, báo lỗi, thanh trượt (vẽ theo màu bộ Cài đặt / Tủ đồ)
out("lobby/panel.png", rrect(200, 200, 12, (30, 27, 21, 250), (19, 17, 13, 250), (140, 116, 66, 255), 2, rivets=True))
out("kit2/card.png", rrect(120, 120, 8, (32, 29, 23, 255), (24, 22, 17, 255), (66, 57, 40, 255), 2))
out("kit2/card_on.png", rrect(120, 120, 8, (52, 44, 24, 255), (36, 31, 18, 255), (240, 190, 70, 255), 3))
out("lobby/input.png", rrect(160, 80, 8, (16, 15, 12, 255), (14, 13, 10, 255), (84, 71, 48, 255), 2))
out("lobby/err.png", rrect(160, 60, 8, (62, 27, 22, 255), (52, 22, 18, 255), (122, 54, 40, 255), 2))
out("lobby/sl_track.png", rrect(120, 24, 12, (10, 9, 8, 255), (16, 14, 11, 255), (66, 57, 40, 255), 2))
out("lobby/sl_fill.png", rrect(120, 18, 9, (250, 214, 110, 255), (220, 162, 48, 255), (250, 214, 110, 255), 1))
S = 4; k = Image.new("RGBA", (96 * S, 96 * S)); d = ImageDraw.Draw(k)
d.ellipse((6 * S, 6 * S, 90 * S, 90 * S), fill=(42, 33, 18, 255)); d.ellipse((14 * S, 14 * S, 82 * S, 82 * S), fill=(246, 200, 82, 255))
out("lobby/sl_knob.png", k.resize((96, 96), Image.LANCZOS))

# ---------- màn Chơi offline: thẻ map, nhân vật, nền hạt
def card_img(path, crop_y=0.5):
    im = Image.open(path).convert("RGB"); return cover(im, 548, 250)
packs = {"relay": "Relay-Pack/Views/Overview.jpg", "loop": "V2-Pack/Views/LOOPHall.jpg", "xmas": "V2-Pack/Views/XMASHall.jpg", "noel": "Pack/Views/Tree.jpg", "vault": "Closing/Vault-Hall.jpg"}  # bản 39: Noël, Relay dùng ảnh góc nhìn (ảnh cũ là hai ảnh ghép / sơ đồ); ảnh nền lớn: tao_anh_map.py
cards = {}
for mid, rel in packs.items():
    c = card_img(os.path.join(SRC, rel)); cards[mid] = c; out("maps/" + mid + ".jpg", c)
# Ngẫu nhiên: ghép 5 ảnh thành dải, tối và mờ đi
r = Image.new("RGB", (548, 250)); ids = list(packs)
for i, mid in enumerate(ids):
    x0, x1 = 548 * i // len(ids), 548 * (i + 1) // len(ids); r.paste(cards[mid].crop((x0, 0, x1, 250)), (x0, 0))
r = Image.blend(r.filter(ImageFilter.GaussianBlur(3)), Image.new("RGB", r.size, (20, 18, 14)), 0.55)
out("maps/rnd.jpg", r)

def hero(path, w=640, h=800):
    im = cover(Image.open(path).convert("RGB"), w, h)
    # mờ dần về màu nền ở mép trái và mép dưới để ghép liền với nền màn
    m = Image.new("L", (w, h), 255); px = m.load()
    for y in range(h):
        for x in range(w):
            a = min(1.0, x / (w * 0.35)) * min(1.0, (h - y) / (h * 0.30)) * min(1.0, y / (h * 0.10) + 0.4)
            px[x, y] = int(255 * a * a * (3 - 2 * a))
    base = Image.new("RGB", (w, h), BG); base.paste(im, (0, 0), m); return base
out("offline/hunter.jpg", hero(os.path.join(OFF, "Web/assets/hunter.png")))
out("offline/survivor.jpg", hero(os.path.join(OFF, "Web/assets/survivor.png")))
out("offline/random.jpg", hero(os.path.join(OFF, "Web/assets/empty.jpg")))
g = Image.open(os.path.join(OFF, "Web/assets/grain.png")).convert("L"); gg = Image.new("RGBA", g.size, (255, 255, 255, 0)); gg.putalpha(g.point(lambda v: max(0, v - 120) // 3))
out("offline/grain.png", gg)

# ---------- bản 37: giao diện trong ván (nút cảm ứng, khung HUD, bản đồ nhỏ) theo cùng kiểu
# biểu tượng nút lấy từ Tools/giao_dien_moi/hud_icons (nét trắng, đã tách khỏi bộ nút kim loại cũ)
HERE = os.path.dirname(os.path.abspath(__file__)); ICONS = os.path.join(HERE, "hud_icons")
GOLD_BTN = {"attack", "punch", "fire"}  # nút chính: đĩa vàng, biểu tượng tối
def disc(n, gold=False, S=4, N=256):
    W = N * S; g = Image.new("RGBA", (W, W)); d = ImageDraw.Draw(g); c = W / 2
    def circ(r, **k): d.ellipse((c - r, c - r, c + r, c + r), **k)
    if gold:
        circ(W * 0.47, fill=(60, 42, 14, 235))
        # đĩa vàng đổ dọc
        gr = Image.new("RGBA", (1, W))
        for y in range(W):
            t = y / (W - 1); gr.putpixel((0, y), (int(255 - 30 * t), int(222 - 60 * t), int(120 - 70 * t), 255))
        gr = gr.resize((W, W)); m = Image.new("L", (W, W)); ImageDraw.Draw(m).ellipse((c - W * 0.43, c - W * 0.43, c + W * 0.43, c + W * 0.43), fill=255)
        g.paste(gr, (0, 0), m); d = ImageDraw.Draw(g)
        d.ellipse((c - W * 0.40, c - W * 0.40, c + W * 0.40, c + W * 0.40), outline=(255, 236, 160, 200), width=S * 2)
    else:
        circ(W * 0.47, fill=(140, 116, 66, 255)); circ(W * 0.445, fill=(24, 22, 17, 225))
        d.ellipse((c - W * 0.40, c - W * 0.40, c + W * 0.40, c + W * 0.40), outline=(96, 80, 48, 255), width=S * 2)
    out_im = g.resize((N, N), Image.LANCZOS)
    p = os.path.join(ICONS, n + ".png")
    if os.path.exists(p):
        ic = Image.open(p).convert("RGBA"); ic = ic.resize((int(N * 0.86), int(N * 0.86)), Image.LANCZOS)
        if gold: ic = Image.merge("RGBA", (Image.new("L", ic.size, 34), Image.new("L", ic.size, 24), Image.new("L", ic.size, 10), ic.split()[3]))
        else: ic = Image.merge("RGBA", (Image.new("L", ic.size, 245), Image.new("L", ic.size, 236), Image.new("L", ic.size, 214), ic.split()[3]))
        o = (N - ic.width) // 2; out_im.alpha_composite(ic, (o, o))
    return out_im
TOUCH = ["attack", "punch", "jump", "roar", "grab", "lunge", "run", "wave", "view", "pause", "use", "release", "rip", "hand1", "hand2", "spec", "dash", "chat", "voice", "light", "smoke", "bandage", "hide", "ping", "skill_sense", "skill_invis", "skill_trap", "fire"]
for n in TOUCH: out("touch2/" + n + ".png", disc(n, n in GOLD_BTN))
# cần gạt: đế tối viền vàng có 4 mũi tên, núm vàng
S = 4; N = 320; W = N * S; b = Image.new("RGBA", (W, W)); d = ImageDraw.Draw(b); c = W / 2
d.ellipse((c - W * 0.48, c - W * 0.48, c + W * 0.48, c + W * 0.48), fill=(140, 116, 66, 230)); d.ellipse((c - W * 0.46, c - W * 0.46, c + W * 0.46, c + W * 0.46), fill=(18, 16, 12, 170))
d.ellipse((c - W * 0.30, c - W * 0.30, c + W * 0.30, c + W * 0.30), outline=(96, 80, 48, 200), width=S * 2)
for ang in range(4):
    import math
    a = ang * math.pi / 2; r0 = W * 0.40; tip = (c + math.cos(a) * (r0 + W * 0.03), c + math.sin(a) * (r0 + W * 0.03))
    l = (c + math.cos(a) * r0 - math.sin(a) * W * 0.035, c + math.sin(a) * r0 + math.cos(a) * W * 0.035); r = (c + math.cos(a) * r0 + math.sin(a) * W * 0.035, c + math.sin(a) * r0 - math.cos(a) * W * 0.035)
    d.polygon([tip, l, r], fill=(255, 203, 67, 230))
out("touch2/stick_base.png", b.resize((N, N), Image.LANCZOS))
N = 192; W = N * S; k = Image.new("RGBA", (W, W)); d = ImageDraw.Draw(k); c = W / 2
d.ellipse((c - W * 0.47, c - W * 0.47, c + W * 0.47, c + W * 0.47), fill=(52, 38, 14, 240)); d.ellipse((c - W * 0.40, c - W * 0.40, c + W * 0.40, c + W * 0.40), fill=(246, 200, 82, 255))
d.ellipse((c - W * 0.22, c - W * 0.22, c + W * 0.22, c + W * 0.22), outline=(200, 150, 50, 255), width=S * 3)
out("touch2/stick_knob.png", k.resize((N, N), Image.LANCZOS))
# khung HUD và khung bản đồ nhỏ (giữa trong suốt)
out("hud/plate.png", rrect(160, 160, 12, (28, 25, 19, 236), (18, 16, 12, 236), (140, 116, 66, 255), 2, rivets=True))
f = rrect(200, 200, 12, (0, 0, 0, 0), (0, 0, 0, 0), (170, 140, 80, 255), 3, rivets=True); out("hud/map_frame.png", f)
ban = load(MAIN, "Icons/banana.png"); ban = Image.merge("RGBA", (Image.new("L", ban.size, 255), Image.new("L", ban.size, 203), Image.new("L", ban.size, 67), ban.split()[3]))
out("hud/banana.png", ban)
# thanh chuối (chuối, số, nút +): ô số 31%..79%, nút + 80%..95% như bản cũ để mã giữ nguyên
bar = rrect(478, 150, 18, (24, 22, 17, 240), (16, 14, 11, 240), (140, 116, 66, 255), 3)
bb = ban.resize((84, 84), Image.LANCZOS); bar.alpha_composite(bb, (40, 33))
pl = rrect(70, 70, 10, (255, 214, 106, 255), (220, 160, 46, 255), (255, 230, 150, 255), 2); d = ImageDraw.Draw(pl)
d.rectangle((32, 18, 38, 52), fill=(34, 24, 10, 255)); d.rectangle((18, 32, 52, 38), fill=(34, 24, 10, 255))
bar.alpha_composite(pl, (int(478 * 0.875) - 35, 40)); out("nap/bar.png", bar)
# nhãn 18+
from PIL import ImageFont
try: ft = ImageFont.truetype(os.path.join(OFF, "Web/assets/bold.ttf"), 76)
except Exception: ft = ImageFont.load_default()
ag = rrect(160, 150, 16, (26, 24, 20, 240), (18, 17, 14, 240), (120, 112, 96, 255), 3); d = ImageDraw.Draw(ag)
tw = d.textbbox((0, 0), "18+", font=ft); d.text(((160 - (tw[2] - tw[0])) / 2 - tw[0], (150 - (tw[3] - tw[1])) / 2 - tw[1]), "18+", font=ft, fill=(245, 239, 225, 255))
out("lobby/m_18.png", ag)
