// Bản 36: màn Chơi offline theo bộ Offline UI Kit của bạn (một màn riêng thay cho bảng nhỏ cũ).
// Trái: tiêu đề, thẻ bản đồ có ảnh, vai, chế độ, thanh "Tuỳ chọn thêm". Phải: ảnh vai đang chọn, mô tả và nút BẮT ĐẦU.
// Ảnh ở Assets/StreamingAssets/ui/offline và ui/maps (Tools/giao_dien_moi/tao_giao_dien.py tạo ra). Chưa có ảnh thì vẫn dùng được, chỉ trơn hơn.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TDM.Core;
using static TDM.Client.UiKit;

namespace TDM.Client
{
    public partial class Ui
    {
        static readonly Color KGold = Cv.Hex(0xFFCB43), KInk = Cv.Hex(0xF5EFE1), KBg = Cv.Hex(0x0B0A08);
        string offBack = "menu";
        readonly List<(string id, Image pic, Outline ring, GameObject tick)> offCards = new List<(string, Image, Outline, GameObject)>();
        readonly List<(string v, bool role, Image bg, Image ic, Text t)> offOpts = new List<(string, bool, Image, Image, Text)>();
        Image offHero; Text offHeroName, offHeroDesc, offSum; Image offMuteIc;

        // mở màn Chơi offline (từ menu chính hoặc màn đăng nhập)
        void OfflineModal()
        {
            if (!scr.ContainsKey("offline")) return;
            if (cur != "offline") offBack = cur ?? "menu";
            Show("offline"); PaintOff();
        }
        public void CloseOffline() { CloseModal(); Show(offBack == "offline" ? "menu" : offBack); }

        void BuildOffline36()
        {
            var s = Scr("offline", false, 1860, 1000);
            var bg = Img(s, KBg, null, "bg", true); Fill(bg.rectTransform);
            var gr = UiArt.Get("offline/grain.png");
            if (gr) { var g = Img(s, new Color(1, 1, 1, 0.5f), gr, "grain"); g.type = Image.Type.Tiled; Fill(g.rectTransform); }

            // ---- phải: ảnh vai (cao hết màn, rộng theo tỉ lệ 4:5), tên vai, mô tả, nút BẮT ĐẦU
            offHero = Img(s, Color.white, UiArt.Get("offline/hunter.jpg"), "hero"); var hr = offHero.rectTransform;
            hr.anchorMin = new Vector2(1, 0); hr.anchorMax = new Vector2(1, 1); hr.pivot = new Vector2(1, 0.5f); hr.sizeDelta = new Vector2(860, 0);
            var asp = offHero.gameObject.AddComponent<AspectRatioFitter>(); asp.aspectMode = AspectRatioFitter.AspectMode.HeightControlsWidth; asp.aspectRatio = 0.8f;
            if (!offHero.sprite) offHero.color = new Color(0, 0, 0, 0);
            var side = New("side", s); At(side, 1, 0, 640, 360, -70, 56, 1, 0); VList(side, 6, 0, TextAnchor.LowerCenter);
            offHeroName = Txt(side, "", 92, KInk, TextAnchor.MiddleCenter, true, "name", false); offHeroName.font = FHead; LE(offHeroName, 640, 104);
            var ns = offHeroName.gameObject.AddComponent<Shadow>(); ns.effectColor = new Color(0.6f, 0.05f, 0.05f, 0.9f); ns.effectDistance = new Vector2(4, -4);
            offHeroDesc = Txt(side, "", 24, KInk, TextAnchor.UpperCenter, false, "desc", false); LE(offHeroDesc, 600, 70); Outline(offHeroDesc, 2, 0.9f);
            var gap = New("gap", side); LE(gap, 10, 18);
            var act = UiArt.Get("offline/action.png");
            var go = Img(side, act ? Color.white : Theme.Gold, act ? act : RoundS, "start", true); if (act) { go.type = Image.Type.Sliced; go.pixelsPerUnitMultiplier = act.rect.height / 104f; } LE(go, 600, 104);
            var gb = go.gameObject.AddComponent<Button>(); gb.targetGraphic = go; go.gameObject.AddComponent<PressPop>();
            var gcb = ColorBlock.defaultColorBlock; gcb.normalColor = Color.white; gcb.highlightedColor = new Color(1, 0.95f, 0.85f); gcb.pressedColor = new Color(0.78f, 0.72f, 0.6f); gcb.selectedColor = Color.white; gb.colors = gcb;
            gb.onClick.AddListener(() => { OnClickSfx?.Invoke(); CloseModal(); R.StartTest(offMode, Prefs.map, offRole == "mon" ? "monster" : offRole == "cub" ? "monkey" : "random"); });
            var gt = Txt(go.transform, L("BẮT ĐẦU  »", "START  »"), 50, GoldInk, TextAnchor.MiddleCenter, true, "t", false); gt.font = FHead; Fill(gt.rectTransform);

            // góc trên phải: nhãn tuổi + nút tắt / bật nhạc
            var tr = New("tr", s); At(tr, 1, 1, 300, 64, -40, -34, 1, 1); HList(tr, 12, 0, TextAnchor.MiddleRight);
            var ab = UiArt.Get("lobby/m_18.png"); if (ab) { var ai = Img(tr, Color.white, ab, "age"); ai.preserveAspect = true; LE(ai, 64, 60); }
            var mb = SquareBtn(tr, null, 64, () => { Prefs.mus = Prefs.mus > 0.01f ? 0 : 0.6f; R.ApplyAudio(); R.PushSaveSoon(); PaintOff(); });
            offMuteIc = mb;

            // ---- trái: tiêu đề + các lựa chọn
            var col = New("col", s); At(col, 0, 1, 1060, 960, 80, -46, 0, 1); VList(col, 12, 0, TextAnchor.UpperLeft);
            var head = New("head", col); HList(head, 22, 0, TextAnchor.MiddleLeft); LE(head, 1060, 84);
            SquareBtn(head, "offline/back.png", 72, CloseOffline);
            var title = Txt(head, L("CHƠI <color=#FFCB43>OFFLINE</color>", "PLAY <color=#FFCB43>OFFLINE</color>"), 76, KInk, TextAnchor.MiddleLeft, true, "title", false); title.font = FHead; LE(title, -1, 84, 1);
            var sub = Txt(col, L("Chơi với bot · Không cần mạng · Không nhận chuối hay điểm", "Play with bots · No network needed · No bananas or points"), 22, Cv.Hex(0xB9B09E), TextAnchor.MiddleLeft, false, "sub", false); LE(sub, 1060, 32);

            SecHead(col, L("BẢN ĐỒ", "MAP"));
            var grid = New("maps", col); LE(grid, 1060, 2 * 150 + 14);
            var gl = grid.gameObject.AddComponent<GridLayoutGroup>(); gl.cellSize = new Vector2(344, 150); gl.spacing = new Vector2(14, 14); gl.constraint = GridLayoutGroup.Constraint.FixedColumnCount; gl.constraintCount = 3;
            offCards.Clear(); offOpts.Clear();
            foreach (var d in MapData.All) MapCard(grid, d.id, L(d.name, d.nameEn));
            MapCard(grid, "rnd", L("Ngẫu nhiên", "Random"));

            SecHead(col, L("VAI CỦA BẠN", "YOUR ROLE"));
            var rr = New("roles", col); HList(rr, 14, 0, TextAnchor.MiddleLeft); LE(rr, 1060, 78);
            OffOpt(rr, "", true, "random", L("Ngẫu nhiên", "Random"));
            OffOpt(rr, "mon", true, "hunter", L("Quái", "Monster"));
            OffOpt(rr, "cub", true, "monkey", L("Khỉ con", "Monkey cub"));

            SecHead(col, L("CHẾ ĐỘ", "MODE"));
            var mr = New("modes", col); HList(mr, 14, 0, TextAnchor.MiddleLeft); LE(mr, 1060, 78);
            foreach (var m in Catalog.Modes) OffOpt(mr, m.id, false, m.id == "nhiem" ? "infect" : m.id == "thoat" ? "escape" : "survive", L(m.name, m.nameEn));

            var g2 = New("gap", col); LE(g2, 10, 6);
            var ms = UiArt.Get("offline/more.png");
            var more = Img(col, ms ? Color.white : new Color(1, 1, 1, 0.05f), ms ? ms : RoundS, "more", true); if (ms) { more.type = Image.Type.Sliced; more.pixelsPerUnitMultiplier = ms.rect.height / 76f; } LE(more, 1060, 76);
            var mbt = more.gameObject.AddComponent<Button>(); mbt.targetGraphic = more;
            var mcb = ColorBlock.defaultColorBlock; mcb.normalColor = Color.white; mcb.highlightedColor = new Color(1.1f, 1.05f, 0.95f); mcb.pressedColor = new Color(0.8f, 0.76f, 0.7f); mcb.selectedColor = Color.white; mbt.colors = mcb;
            mbt.onClick.AddListener(() => { OnClickSfx?.Invoke(); OffMoreModal(); });
            var mrow = New("in", more.transform); Fill(mrow, 26, 0, 22, 0); HList(mrow, 16, 0, TextAnchor.MiddleLeft);
            var adj = UiArt.Get("offline/ic_adjust.png"); if (adj) { var ai2 = Img(mrow, KInk, adj, "ic"); ai2.preserveAspect = true; LE(ai2, 34, 34); }
            var mt = Txt(mrow, L("Tuỳ chọn thêm", "More options"), 24, KInk, TextAnchor.MiddleLeft, true, "t", false); mt.font = FB; LE(mt, -1, 50); mt.horizontalOverflow = HorizontalWrapMode.Overflow;
            var sep = Img(mrow, new Color(1, 1, 1, 0.2f), null, "sep"); LE(sep, 2, 30);
            offSum = Txt(mrow, "", 20, Cv.Hex(0xB9B09E), TextAnchor.MiddleLeft, false, "sum", false); LE(offSum, -1, 50, 1);
            var nx = UiArt.Get("offline/ic_next.png"); if (nx) { var ni = Img(mrow, KGold, nx, "next"); ni.preserveAspect = true; LE(ni, 30, 30); }
            PaintOff();
        }

        static void SecHead(Transform p, string s)
        {
            var t = Txt(p, "<color=#FFCB43>//</color>  " + s, 26, KInk, TextAnchor.LowerLeft, true, "sec", false); t.font = FHead; LE(t, 1060, 40);
        }
        // nút vuông tối (quay lại, tắt nhạc). icon = null: trả về ảnh biểu tượng để đổi sau
        Image SquareBtn(Transform p, string art, float size, Action click)
        {
            var sp = art != null ? UiArt.Get(art) : null;
            var im = Img(p, Color.white, sp ? sp : null, "sq", true); LE(im, size, size);
            Image icon = null;
            if (!sp)
            {
                im.color = Cv.Hex(0x23211C); im.sprite = RoundS; im.type = Image.Type.Sliced;
                var ol = im.gameObject.AddComponent<Outline>(); ol.effectColor = new Color(0.55f, 0.46f, 0.28f, 0.9f); ol.effectDistance = new Vector2(1.5f, -1.5f);
                icon = Img(im.transform, KInk, UiArt.Get("offline/ic_sound.png"), "ic"); icon.preserveAspect = true; Fill(icon.rectTransform, size * 0.24f, size * 0.24f, size * 0.24f, size * 0.24f);
                if (art != null) { icon.sprite = UiArt.Get("offline/ic_back.png"); if (!icon.sprite) { icon.enabled = false; var t = Txt(im.transform, "‹", 44, KInk, TextAnchor.MiddleCenter, true, "t", false); Fill(t.rectTransform); } }
            }
            var b = im.gameObject.AddComponent<Button>(); b.targetGraphic = im; im.gameObject.AddComponent<PressPop>();
            b.onClick.AddListener(() => { OnClickSfx?.Invoke(); click(); });
            return icon ?? im;
        }
        void MapCard(Transform p, string id, string name)
        {
            var frame = Img(p, Cv.Hex(0x1A1813), RoundS, "map:" + id, true);
            var b = frame.gameObject.AddComponent<Button>(); b.targetGraphic = frame; b.transition = Selectable.Transition.None; frame.gameObject.AddComponent<PressPop>();
            var ring = frame.gameObject.AddComponent<Outline>(); ring.effectDistance = new Vector2(3, -3);
            var pic = Img(frame.transform, Color.white, UiArt.Get("maps/" + id + ".jpg"), "pic"); Fill(pic.rectTransform, 3, 3, 3, 3);
            if (!pic.sprite) pic.color = new Color(0.2f, 0.19f, 0.16f, 1);
            var shade = Img(frame.transform, new Color(0, 0, 0, 0.75f), FadeUp, "shade"); var sr = shade.rectTransform; sr.anchorMin = new Vector2(0, 0); sr.anchorMax = new Vector2(1, 0.6f); sr.offsetMin = new Vector2(3, 3); sr.offsetMax = new Vector2(-3, 0);
            var row = New("lab", frame.transform); At(row, 0, 0, 330, 50, 16, 8, 0, 0); HList(row, 10, 0, TextAnchor.MiddleLeft);
            if (id == "rnd" && UiArt.Get("offline/ic_random.png")) { var ri = Img(row, KInk, UiArt.Get("offline/ic_random.png"), "ic"); ri.preserveAspect = true; LE(ri, 30, 30); }
            var t = Txt(row, name, 28, KInk, TextAnchor.MiddleLeft, true, "t", false); t.font = FHead; LE(t, -1, 50, 1); Outline(t, 2, 0.9f);
            // dấu ✓ vàng ở góc trên phải khi đang chọn
            var tick = Img(frame.transform, KGold, RoundS, "tick"); At(tick.rectTransform, 1, 1, 38, 38, -6, -6, 1, 1);
            var ck = UiArt.Get("offline/ic_check.png");
            if (ck) { var ci = Img(tick.transform, GoldInk, ck, "c"); ci.preserveAspect = true; Fill(ci.rectTransform, 6, 6, 6, 6); }
            else { var ct = Txt(tick.transform, "✓", 26, GoldInk, TextAnchor.MiddleCenter, true, "c", false); ct.font = FSym; Fill(ct.rectTransform); }
            b.onClick.AddListener(() => { OnClickSfx?.Invoke(); Prefs.map = id; R.PushSaveSoon(); PaintOff(); });
            offCards.Add((id, pic, ring, tick.gameObject));
        }
        void OffOpt(Transform p, string v, bool role, string icon, string label)
        {
            var off = UiArt.Get("lobby/opt_off.png");
            var bg = Img(p, off ? Color.white : Theme.Card2, off ? off : RoundS, "opt:" + v, true); bg.type = Image.Type.Sliced; if (off) bg.pixelsPerUnitMultiplier = off.rect.height / 78f; LE(bg, 344, 78);
            var b = bg.gameObject.AddComponent<Button>(); b.targetGraphic = bg; bg.gameObject.AddComponent<PressPop>();
            var cb = ColorBlock.defaultColorBlock; cb.normalColor = Color.white; cb.highlightedColor = new Color(1.1f, 1.05f, 0.95f); cb.pressedColor = new Color(0.8f, 0.76f, 0.7f); cb.selectedColor = Color.white; b.colors = cb;
            var row = New("in", bg.transform); Fill(row); HList(row, 14, 0, TextAnchor.MiddleCenter);
            Image ic = null; var isp = UiArt.Get("offline/ic_" + icon + ".png");
            if (isp) { ic = Img(row, KInk, isp, "ic"); ic.preserveAspect = true; LE(ic, 36, 36); }
            var t = Txt(row, label, 26, KInk, TextAnchor.MiddleCenter, true, "t", false); t.font = FB; t.horizontalOverflow = HorizontalWrapMode.Overflow; LE(t, -1, 60);
            b.onClick.AddListener(() => { OnClickSfx?.Invoke(); if (role) offRole = v; else offMode = v; PaintOff(); });
            offOpts.Add((v, role, bg, ic, t));
        }
        // dải tối từ dưới lên (chữ tên map dễ đọc trên ảnh)
        static Sprite fadeUp;
        static Sprite FadeUp
        {
            get
            {
                if (fadeUp) return fadeUp;
                const int n = 64; var t = new Texture2D(1, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
                for (int y = 0; y < n; y++) { float u = y / (n - 1f); t.SetPixel(0, y, new Color(1, 1, 1, (1 - u) * (1 - u))); }
                t.Apply(); return fadeUp = Sprite.Create(t, new Rect(0, 0, 1, n), new Vector2(0.5f, 0.5f), 100);
            }
        }

        string OffSum() => (GameRunner.offTraitor == 1 ? L("Có phản bội", "Traitor") : L("Không phản bội", "No traitor"))
            + (offMode == "song" ? " · " + (GameRunner.offMons == 2 ? L("2 quái", "2 monsters") : L("1 quái", "1 monster")) : "")
            + " · " + (string.IsNullOrEmpty(GameRunner.offChal) ? L("Thường", "Normal") : Game.ChallengeName(GameRunner.offChal, I18n.En));

        void PaintOff()
        {
            string map = MapData.Has(Prefs.map) ? Prefs.map : "rnd";
            foreach (var (id, pic, ring, tick) in offCards)
            {
                bool on = id == map;
                if (pic.sprite) pic.color = on ? Color.white : new Color(0.62f, 0.6f, 0.56f, 1);
                if (ring) ring.effectColor = on ? KGold : new Color(0.3f, 0.26f, 0.18f, 1);
                if (tick) tick.SetActive(on);
            }
            var a = UiArt.Get("lobby/opt_on.png"); var b = UiArt.Get("lobby/opt_off.png");
            foreach (var (v, role, bg, ic, t) in offOpts)
            {
                bool on = role ? v == offRole : v == offMode;
                if (a && b) bg.sprite = on ? a : b; else bg.color = on ? new Color(0.3f, 0.24f, 0.1f, 1) : Theme.Card2;
                t.color = on ? KGold : KInk; if (ic) ic.color = on ? KGold : KInk;
            }
            if (offHero)
            {
                var hs = UiArt.Get(offRole == "mon" ? "offline/hunter.jpg" : offRole == "cub" ? "offline/survivor.jpg" : "offline/random.jpg");
                offHero.sprite = hs; offHero.color = hs ? Color.white : new Color(0, 0, 0, 0);
            }
            if (offHeroName) offHeroName.text = offRole == "mon" ? L("QUÁI KHỈ", "THE MONSTER") : offRole == "cub" ? L("KHỈ CON", "MONKEY CUB") : L("NGẪU NHIÊN", "RANDOM");
            if (offHeroDesc)
            {
                var md = Catalog.Mode(offMode);
                offHeroDesc.text = offRole == "mon"
                    ? (offMode == "nhiem" ? L("Bắt khỉ con để biến chúng thành quái, đi săn cùng bạn.", "Catch cubs to turn them into monsters that hunt with you.")
                        : offMode == "thoat" ? L("Canh trạm điện và cổng, đừng để khỉ con chạy thoát.", "Guard the stations and gates, don't let the cubs escape.")
                        : L("Truy tìm và bắt hết khỉ con.", "Hunt down and catch every cub."))
                    : offRole == "cub" ? L(md.desc, md.descEn)
                    : L("Game chọn vai cho bạn khi vào trận.", "The game picks your role when the match starts.");
            }
            if (offSum) offSum.text = OffSum();
            if (offMuteIc) { var ms = UiArt.Get(Prefs.mus > 0.01f ? "offline/ic_sound.png" : "offline/ic_mute.png"); if (ms) offMuteIc.sprite = ms; }
        }

        // bảng phụ: khỉ phản bội, số quái (chỉ ở Sống sót), luật thử thách; Mặc định chỉ đặt lại ba dòng này
        void OffMoreModal()
        {
            Modal(p =>
            {
                var h = HeadTxt(p, L("Tuỳ chọn thêm", "More options"), 32, KGold, TextAnchor.MiddleLeft); LE(h, -1, 46);
                var paints = new List<Action>();
                paints.Add(Seg(p, L("Khỉ phản bội", "Traitor cub"), new[] { ("0", "Không", "Off"), ("1", "Có 1 khỉ", "1 cub") }, () => GameRunner.offTraitor.ToString(), v => { GameRunner.offTraitor = v == "1" ? 1 : 0; PaintOff(); }, 50, 18));
                if (offMode == "song")
                    paints.Add(Seg(p, L("Số quái", "Monsters"), new[] { ("1", "1 quái", "1"), ("2", "2 quái", "2") }, () => GameRunner.offMons.ToString(), v => { GameRunner.offMons = v == "2" ? 2 : 1; PaintOff(); }, 50, 18));
                var ch = new List<(string, string, string)> { ("", "Thường", "Normal") };
                foreach (var k in new[] { "toi", "nhanh", "suong", "tay" }) ch.Add((k, Game.ChallengeName(k, false), Game.ChallengeName(k, true)));
                paints.Add(Seg(p, L("Luật thử thách", "Challenge rule"), ch.ToArray(), () => GameRunner.offChal ?? "", v => { GameRunner.offChal = v; PaintOff(); }, 50, 16));
                var sp0 = New("gap", p); LE(sp0, -1, 4);
                var br = Row(p, 70, 12);
                Btn(br, L("Mặc định", "Defaults"), () => { GameRunner.offTraitor = 0; GameRunner.offMons = 1; GameRunner.offChal = ""; foreach (var f in paints) f(); PaintOff(); }, "sec", 20, 200, 58, false);
                var sp = New("sp", br); LE(sp, -1, -1, 1);
                Btn(br, L("Xong", "Done"), CloseModal, "main", 24, 220, 62, false);
            }, 820);
        }
    }
}
