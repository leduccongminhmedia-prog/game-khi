// Bản 28: bảng Chơi thử offline gọn hơn (mỗi lựa chọn một thanh chọn, tuỳ chọn thêm thu gọn) và thanh chọn dùng chung.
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
        // ---------------- thanh chọn: một khung tối, các ô phẳng bên trong, ô đang chọn màu vàng chữ tối
        static readonly Color SegOn = Cv.Hex(0xf2c23a), SegOnTxt = Cv.Hex(0x1c140c), SegOff = new Color(1, 1, 1, 0.04f);
        public static Action Seg(Transform parent, string label, (string v, string vi, string en)[] opts, Func<string> get, Action<string> set, float h = 50, int size = 19, float labelW = 150)
        {
            var row = New("seg-row", parent); HList(row, 10, 0, TextAnchor.MiddleLeft); LE(row, -1, h);
            if (label != null) { var lb = Txt(row, label, 18, Theme.Mut, TextAnchor.MiddleLeft, true, "l", false); LE(lb, labelW, h); }
            var box = Img(row, new Color(0, 0, 0, 0.42f), RoundS, "seg"); LE(box, -1, h, 1);
            var hl = HList(box.transform, 4, 4, TextAnchor.MiddleCenter, true); hl.childForceExpandHeight = true; hl.childControlHeight = true;
            var cells = new List<(Image bg, Text t, string v)>();
            void Paint() { var cur = get(); foreach (var (bg, t, v) in cells) { bool on = v == cur; bg.color = on ? SegOn : SegOff; t.color = on ? SegOnTxt : Theme.Ink; t.font = on ? FB : F; } }
            foreach (var o in opts)
            {
                var v = o.v;
                var bg = Img(box.transform, SegOff, RoundS, "seg:" + v, true); LE(bg, -1, h - 8, 1);
                var b = bg.gameObject.AddComponent<Button>(); b.targetGraphic = bg; b.transition = Selectable.Transition.None;
                var t = Txt(bg.transform, L(o.vi, o.en), size, Theme.Ink, TextAnchor.MiddleCenter, false, "t", false); Fill(t.rectTransform, 6, 2, 6, 2);
                t.resizeTextForBestFit = true; t.resizeTextMinSize = Mathf.Max(12, size - 6); t.resizeTextMaxSize = size;
                b.onClick.AddListener(() => { OnClickSfx?.Invoke(); set(v); Paint(); });
                cells.Add((bg, t, v));
            }
            Paint();
            return Paint;
        }

        // ---------------- Chơi thử offline: vai, chế độ, rồi "Tuỳ chọn thêm" (thu gọn sẵn), nút Bắt đầu to
        static string offRole = "", offMode = "song"; static bool offMore;
        void OfflineModal()
        {
            Modal(p =>
            {
                var h = HeadTxt(p, L("Chơi thử offline", "Offline test"), 32, Theme.Gold, TextAnchor.MiddleLeft); LE(h, -1, 46);
                Note(p, L("Chơi với bot, không cần máy chủ. Không cộng chuối hay điểm.", "Play with bots, no server needed. No bananas or points."), 17, null, 28);
                { var mo = new List<(string, string, string)>(); foreach (var d in MapData.All) mo.Add((d.id, d.name, d.nameEn)); mo.Add(("rnd", "Ngẫu nhiên", "Random"));
                  Seg(p, L("Bản đồ", "Map"), mo.ToArray(), () => MapData.Has(Prefs.map) ? Prefs.map : "rnd", v => Prefs.map = v, 50, 15); } // bản 36: 5 map mới
                Seg(p, L("Vai của bạn", "Your role"), new[] { ("", "Ngẫu nhiên", "Random"), ("mon", "Quái", "Monster"), ("cub", "Khỉ con", "Monkey cub") }, () => offRole, v => offRole = v);
                var modes = new List<(string, string, string)>(); foreach (var m in Catalog.Modes) modes.Add((m.id, m.name, m.nameEn));
                Action paintMons = null; RectTransform monsRow = null;
                Seg(p, L("Chế độ", "Mode"), modes.ToArray(), () => offMode, v => { offMode = v; if (monsRow) monsRow.gameObject.SetActive(v == "song"); });

                // tuỳ chọn thêm: một dòng tóm tắt bấm để mở / đóng
                var tog = Img(p, new Color(1, 1, 1, 0.05f), RoundS, "more", true); LE(tog, -1, 46);
                var tb = tog.gameObject.AddComponent<Button>(); tb.targetGraphic = tog; tb.transition = Selectable.Transition.None;
                var tt = Txt(tog.transform, "", 18, Theme.Ink, TextAnchor.MiddleLeft, false, "t", false); Fill(tt.rectTransform, 16, 2, 16, 2);
                var more = New("moreBox", p); VList(more, 8, 0);
                string Sum() => (GameRunner.offTraitor == 1 ? L("Có phản bội", "Traitor") : L("Không phản bội", "No traitor")) + " · " + (GameRunner.offMons == 2 ? L("2 quái", "2 monsters") : L("1 quái", "1 monster"))
                    + " · " + (string.IsNullOrEmpty(GameRunner.offChal) ? L("Luật thường", "Normal rules") : Game.ChallengeName(GameRunner.offChal, I18n.En));
                void PaintMore() { tt.text = "<b>" + L("Tuỳ chọn thêm", "More options") + "</b>   <color=#a59a86>" + Sum() + "</color>" + "<color=#ffd23a>   " + (offMore ? L("Thu gọn", "Hide") : L("Mở", "Show")) + "</color>"; more.gameObject.SetActive(offMore); }
                tb.onClick.AddListener(() => { OnClickSfx?.Invoke(); offMore = !offMore; PaintMore(); });
                Seg(more, L("Khỉ phản bội", "Traitor cub"), new[] { ("0", "Không", "Off"), ("1", "Có 1 khỉ", "1 cub") }, () => GameRunner.offTraitor.ToString(), v => { GameRunner.offTraitor = v == "1" ? 1 : 0; PaintMore(); }, 46, 18);
                var mr = New("mons", more); VList(mr, 0, 0); monsRow = mr;
                paintMons = Seg(mr, L("Số quái", "Monsters"), new[] { ("1", "1 quái", "1"), ("2", "2 quái", "2") }, () => GameRunner.offMons.ToString(), v => { GameRunner.offMons = v == "2" ? 2 : 1; PaintMore(); }, 46, 18);
                mr.gameObject.SetActive(offMode == "song");
                var ch = new List<(string, string, string)> { ("", "Thường", "Normal") };
                foreach (var k in new[] { "toi", "nhanh", "suong", "tay" }) ch.Add((k, Game.ChallengeName(k, false), Game.ChallengeName(k, true)));
                Seg(more, L("Luật thử thách", "Challenge rule"), ch.ToArray(), () => GameRunner.offChal ?? "", v => { GameRunner.offChal = v; PaintMore(); }, 46, 16);
                PaintMore();

                var sp0 = New("gap", p); LE(sp0, -1, 4);
                var br = Row(p, 70, 12);
                Btn(br, "Đóng", CloseModal, "sec", 18, 140, 54);
                var sp = New("sp", br); LE(sp, -1, -1, 1);
                Btn(br, L("Bắt đầu", "Start"), () => R.StartTest(offMode, Prefs.map, offRole == "mon" ? "monster" : offRole == "cub" ? "monkey" : "random"), "main", 28, 320, 68, false);
            }, 780);
        }

        // ---------------- ảnh đại diện tròn (dùng ở sảnh và hồ sơ)
        public static RawImage AvatarCircle(Transform parent, float size, float ring = 3)
        {
            var fr = Img(parent, Theme.Gold, Circle, "avatar"); LE(fr, size, size); fr.raycastTarget = false;
            var mk = Img(fr.transform, Cv.Hex(0x221a12), Circle, "mask"); Fill(mk.rectTransform, ring, ring, ring, ring); mk.raycastTarget = false;
            mk.gameObject.AddComponent<Mask>().showMaskGraphic = true;
            var go = new GameObject("pic", typeof(RectTransform)); go.transform.SetParent(mk.transform, false);
            var ri = go.AddComponent<RawImage>(); ri.raycastTarget = false; Fill(ri.rectTransform); ri.color = new Color(1, 1, 1, 0);
            return ri;
        }
        // tài khoản có ảnh thì tải về, chưa có thì hiện chân dung khỉ con đang mặc
        public static void PaintAvatar(RawImage ri, JObj u = null)
        {
            if (!ri) return; u = u ?? Net.user;
            long id = u != null ? (long)Json.Num(u.GetValueOrDefault("id")) : 0; int ver = u != null ? Json.I(u.GetValueOrDefault("av")) : 0;
            void Def() { var t = Avatars.Shot(false, Prefs.fur, Prefs.hat, Prefs.scarf, null, 256, Prefs.acc); if (ri) { ri.texture = t; ri.color = t ? Color.white : new Color(1, 1, 1, 0); } }
            if (ver <= 0) { Def(); return; }
            Avatars.Get(id, ver, t => { if (!ri) return; if (t) { ri.texture = t; ri.color = Color.white; } else Def(); });
        }

        // ---------------- Hồ sơ: ảnh, tên, cấp, hạng, danh hiệu, thống kê, đồ đang mặc; các việc tài khoản để cuối, thu gọn
        static bool profAcct;
        void ProfileModal()
        {
            if (!Net.LoggedIn) return;
            var u = Net.user;
            Modal(p =>
            {
                // ---- đầu hồ sơ: ảnh to + tên, cấp, hạng, danh hiệu
                var top = Row(p, 200, 24);
                var avc = New("avc", top); VList(avc, 8, 0, TextAnchor.UpperCenter); LE(avc, 190, 200);
                var big = AvatarCircle(avc, 150, 4); PaintAvatar(big, u);
                Btn(avc, L("Đổi ảnh", "Change picture"), AvatarPicker, "sec", 17, 170, 40, false);
                var info = New("info", top); VList(info, 6, 0, TextAnchor.UpperLeft); LE(info, -1, 200, 1);
                var nr = New("nr", info); HList(nr, 10, 0, TextAnchor.MiddleLeft); LE(nr, -1, 52);
                var nm = Txt(nr, Json.S(u.GetValueOrDefault("display")), 36, Theme.Ink, TextAnchor.MiddleLeft, true, "n", false); nm.font = FDisp; LE(nm, -1, 52, 1); nm.horizontalOverflow = HorizontalWrapMode.Overflow;
                Btn(nr, L("Sửa tên", "Rename"), RenameModal, "sec", 16, 120, 40, false);
                Note(info, "@" + Json.S(u.GetValueOrDefault("username")) + (Net.Guest ? L("  ·  tài khoản khách", "  ·  guest account") : ""), 17, null, 24);
                // cấp và thanh kinh nghiệm (theo tổng chuối đã nhận)
                long coins = (long)Json.Num(u.GetValueOrDefault("coins")); int lv = Progress.Level(coins); float fr = Progress.Frac(coins);
                var lr = New("lv", info); HList(lr, 10, 0, TextAnchor.MiddleLeft); LE(lr, -1, 34);
                var lt = Txt(lr, L("Cấp ", "Level ") + lv, 22, Theme.Gold, TextAnchor.MiddleLeft, true, "lv", false); lt.font = FDisp; LE(lt, 110, 34);
                var bar = Img(lr, new Color(0, 0, 0, 0.5f), RoundS, "xp"); LE(bar, -1, 16, 1);
                var fill = Img(bar.transform, Theme.Gold, RoundS, "f"); fill.rectTransform.anchorMin = Vector2.zero; fill.rectTransform.anchorMax = new Vector2(Mathf.Clamp01(fr), 1); fill.rectTransform.offsetMin = fill.rectTransform.offsetMax = Vector2.zero;
                var pc = Txt(lr, lv >= Progress.MaxLevel ? L("tối đa", "max") : Mathf.RoundToInt(fr * 100) + "%", 17, Theme.Mut, TextAnchor.MiddleRight, false, "pc", false); LE(pc, 70, 34);
                // hạng và danh hiệu
                var rr = New("rank", info); HList(rr, 10, 0, TextAnchor.MiddleLeft); LE(rr, -1, 40);
                string tier = Json.S(u.GetValueOrDefault("tier"));
                var badge = Img(rr, new Color(0, 0, 0, 0.45f), RoundS, "badge"); HList(badge, 8, 8, TextAnchor.MiddleLeft); LE(badge, -1, 38);
                var dot = Img(badge.transform, Color.white, Circle, "d"); LE(dot, 20, 20); if (ColorUtility.TryParseHtmlString(TierColor(tier), out var tc)) dot.color = tc;
                var rk = Txt(badge.transform, (TierName(tier) + "  " + (long)Json.Num(u.GetValueOrDefault("rp")) + L(" điểm", " pts")).Trim(), 19, Theme.Ink, TextAnchor.MiddleLeft, true, "r", false); LE(rk, -1, 30); rk.horizontalOverflow = HorizontalWrapMode.Overflow;
                string ttl = Meta.TitleName(Json.S(u.GetValueOrDefault("title")), I18n.En);
                var tb = Img(rr, new Color(0, 0, 0, 0.45f), RoundS, "title", true); HList(tb, 8, 8, TextAnchor.MiddleLeft); LE(tb, -1, 38);
                var tbb = tb.gameObject.AddComponent<Button>(); tbb.targetGraphic = tb; tbb.onClick.AddListener(() => { OnClickSfx?.Invoke(); CloseModal(); TitleModal(); });
                var tst = Txt(tb.transform, "\u2605", 18, Theme.Gold, TextAnchor.MiddleCenter, true, "s", false); tst.font = FSym; LE(tst, 22, 30);
                var ti = Txt(tb.transform, ttl ?? L("Chọn danh hiệu", "Pick a title"), 19, ttl != null ? Theme.Ink : Theme.Mut, TextAnchor.MiddleLeft, ttl != null, "t", false); LE(ti, -1, 30);

                // ---- thống kê: 6 thẻ có biểu tượng
                int g = Json.I(u.GetValueOrDefault("games")), w = Json.I(u.GetValueOrDefault("wins"));
                (string ic, Color c, string v, string vi, string en)[] st = {
                    ("\u25B6", Theme.Ink, g.ToString(), "Ván đã chơi", "Matches"), ("\u2605", Theme.Gold, (g > 0 ? Mathf.RoundToInt(100f * w / g) : 0) + "%", "Tỉ lệ thắng", "Win rate"),
                    ("\u271A", Theme.Green, Json.I(u.GetValueOrDefault("resc")).ToString(), "Cứu bạn", "Rescues"), ("\u279C", Theme.Green, Json.I(u.GetValueOrDefault("esc")).ToString(), "Thoát ra", "Escapes"),
                    ("\u2620", Theme.Blood2, Json.I(u.GetValueOrDefault("mg")).ToString(), "Ván làm quái", "As monster"), ("\u2694", Theme.Blood2, Json.I(u.GetValueOrDefault("catch")).ToString(), "Khỉ đã bắt", "Cubs caught") };
                for (int r = 0; r < 2; r++)
                {
                    var row = Row(p, 84, 12);
                    for (int i = r * 3; i < r * 3 + 3; i++)
                    {
                        var cell = Img(row, new Color(0, 0, 0, 0.38f), RoundS, "st"); LE(cell, -1, 82, 1); HList(cell, 12, 12, TextAnchor.MiddleLeft);
                        var icb = Img(cell.transform, new Color(st[i].c.r, st[i].c.g, st[i].c.b, 0.18f), Circle, "ic"); LE(icb, 54, 54);
                        var ic = Txt(icb.transform, st[i].ic, 26, st[i].c, TextAnchor.MiddleCenter, true, "i", false); ic.font = FSym; Fill(ic.rectTransform);
                        var col = New("col", cell.transform); VList(col, 0, 0, TextAnchor.MiddleLeft); LE(col, -1, 64, 1);
                        var n = Txt(col, st[i].v, 30, st[i].c, TextAnchor.MiddleLeft, true, "n", false); n.font = FDisp; LE(n, -1, 38);
                        var lb = Txt(col, L(st[i].vi, st[i].en), 16, Theme.Mut, TextAnchor.MiddleLeft, false, "l", false); LE(lb, -1, 22);
                    }
                }

                // ---- đồ đang mặc
                var eq = Row(p, 96, 14);
                void Wear(Texture2D t, string head, string line)
                {
                    var box = Img(eq, new Color(0, 0, 0, 0.3f), RoundS, "eq"); LE(box, -1, 92, 1); HList(box, 12, 8, TextAnchor.MiddleLeft);
                    var pic = AvatarCircle(box.transform, 76, 2); pic.texture = t; pic.color = t ? Color.white : new Color(1, 1, 1, 0);
                    var col = New("col", box.transform); VList(col, 2, 0, TextAnchor.MiddleLeft); LE(col, -1, 76, 1);
                    var h1 = Txt(col, head, 16, Theme.Mut, TextAnchor.MiddleLeft, true, "h", false); LE(h1, -1, 22);
                    var h2 = Txt(col, line, 19, Theme.Ink, TextAnchor.UpperLeft, false, "l", false); LE(h2, -1, 48);
                }
                var fi = Catalog.Find(Catalog.Fur, Prefs.fur); var sk = Catalog.Find(Catalog.Skin, Prefs.skin); var wp = Catalog.Find(Catalog.Weap, Catalog.WMain(Prefs.weap));
                string Nm(Item it) => it == null ? "" : I18n.En ? it.nameEn ?? it.name : it.name;
                Wear(Avatars.Shot(false, Prefs.fur, Prefs.hat, Prefs.scarf, null, 128, Prefs.acc), L("KHỈ CON", "MONKEY CUB"), Nm(fi) + (Prefs.hat ? L(" · mũ", " · hat") : "") + (Prefs.scarf ? L(" · khăn", " · scarf") : "") + (Prefs.acc != "none" ? " · " + string.Join(", ", AccSlots.List(Prefs.acc).ConvertAll(a => Nm(Catalog.Find(Catalog.Acc, a)))) : ""));
                Wear(Avatars.Shot(true, Prefs.skin, false, false, Prefs.weap, 128), L("QUÁI", "MONSTER"), Nm(sk) + " · " + Nm(wp));

                // ---- tài khoản: thu gọn sẵn
                var at = Img(p, new Color(1, 1, 1, 0.05f), RoundS, "acct", true); LE(at, -1, 46);
                var atb = at.gameObject.AddComponent<Button>(); atb.targetGraphic = at; atb.transition = Selectable.Transition.None;
                var att = Txt(at.transform, "", 18, Theme.Ink, TextAnchor.MiddleLeft, false, "t", false); Fill(att.rectTransform, 16, 2, 16, 2);
                var acct = New("acctBox", p); VList(acct, 8, 0);
                void PaintAcct() { att.text = "<b>" + L("Tài khoản", "Account") + "</b>   <color=#a59a86>" + L("mật khẩu, email, mã quà, đăng xuất, xoá tài khoản", "password, email, gift code, log out, delete") + "</color><color=#ffd23a>   " + (profAcct ? L("Thu gọn", "Hide") : L("Mở", "Show")) + "</color>"; acct.gameObject.SetActive(profAcct); }
                atb.onClick.AddListener(() => { OnClickSfx?.Invoke(); profAcct = !profAcct; PaintAcct(); });
                var a1 = Row(acct, 54, 10);
                if (Net.Guest) Btn(a1, L("Nâng cấp tài khoản", "Upgrade account"), () => { CloseModal(); UpgradeModal(); }, "main", 18, -1, 52, false);
                else { Btn(a1, L("Đổi mật khẩu", "Change password"), PasswordModal, "sec", 18, -1, 52, false); Btn(a1, L("Email", "Email"), () => { CloseModal(); EmailModal(); }, "sec", 18, -1, 52, false); }
                foreach (var b in a1.GetComponentsInChildren<LayoutElement>()) if (b.transform.parent == a1) b.flexibleWidth = 1;
                var a2 = Row(acct, 54, 10);
                Btn(a2, L("Nhập mã quà tặng", "Redeem a code"), () => { CloseModal(); CodeModal(); }, "sec", 18, -1, 52, false);
                Btn(a2, L("Mời bạn chơi", "Invite friends"), () => { CloseModal(); RefModal(); }, "sec", 18, -1, 52, false);
                foreach (var b in a2.GetComponentsInChildren<LayoutElement>()) if (b.transform.parent == a2) b.flexibleWidth = 1;
                var a3 = Row(acct, 54, 10);
                Btn(a3, "Đăng xuất", () => { CloseModal(); LeaveRoomNow(); Net.Logout(() => OpenAcct()); }, "red", 18, -1, 52);
                Btn(a3, L("Xoá tài khoản", "Delete account"), () => { CloseModal(); DeleteModal(); }, "red", 18, -1, 52, false);
                foreach (var b in a3.GetComponentsInChildren<LayoutElement>()) if (b.transform.parent == a3) b.flexibleWidth = 1;
                PaintAcct();

                var br = Row(p, 60, 10); var sp = New("sp", br); LE(sp, -1, -1, 1);
                Btn(br, "Đóng", CloseModal, "sec", 20, 180, 56);
            }, 1000);
        }

        // ---------------- đổi tên (máy chủ: 2–20 ký tự, lọc từ cấm như khi đăng ký)
        void RenameModal()
        {
            var u = Net.user; if (u == null) return;
            Modal(p =>
            {
                var h = HeadTxt(p, L("Đổi tên hiển thị", "Change display name"), 28, Theme.Gold, TextAnchor.MiddleLeft); LE(h, -1, 42);
                Note(p, L("2 đến 20 ký tự. Tên không phù hợp có thể bị người khác báo cáo.", "2 to 20 characters. Unsuitable names can be reported."), 16, null, 26);
                var f = Field(p, "Tên hiển thị", -1, 56, false, 20); f.text = Json.S(u.GetValueOrDefault("display"));
                Text msg = Note(p, "", 17, null, 26);
                var br = Row(p, 60, 10);
                Btn(br, "Huỷ", ProfileModal, "sec", 18, 150, 54); var sp = New("sp", br); LE(sp, -1, -1, 1);
                Btn(br, L("Lưu tên", "Save"), () =>
                {
                    var n = f.text.Trim(); if (n.Length < 2 || n.Length > 20) { Msg(msg, L("Tên hiển thị 2-20 ký tự.", "Display name must be 2-20 characters."), true); return; }
                    Net.Req("profile", new JObj { ["display"] = n }, r => { Net.user = r.GetValueOrDefault("user") as JObj ?? Net.user; RenderHub(); Toast(L("Đã đổi tên.", "Name changed.")); ProfileModal(); }, e => Msg(msg, e, true));
                }, "main", 22, 220, 56, false);
            }, 620);
        }

        // ---------------- đổi mật khẩu
        void PasswordModal()
        {
            Modal(p =>
            {
                var h = HeadTxt(p, L("Đổi mật khẩu", "Change password"), 28, Theme.Gold, TextAnchor.MiddleLeft); LE(h, -1, 42);
                var o = Field(p, I18n.En ? "Old password" : "Mật khẩu cũ", -1, 54, true, 128); var n = Field(p, I18n.En ? "New password" : "Mật khẩu mới", -1, 54, true, 128);
                Text msg = Note(p, "", 17, null, 26);
                var br = Row(p, 60, 10);
                Btn(br, "Huỷ", ProfileModal, "sec", 18, 150, 54); var sp = New("sp", br); LE(sp, -1, -1, 1);
                Btn(br, L("Đổi mật khẩu", "Change"), () => Net.Req("password", new JObj { ["oldPassword"] = o.text, ["newPassword"] = n.text }, r => { Net.token = r.GetValueOrDefault("token") as string ?? Net.token; Toast(L("Đã đổi mật khẩu. Các máy khác đã bị đăng xuất.", "Password changed. Other devices were logged out.")); ProfileModal(); }, e => Msg(msg, e, true)), "main", 20, 240, 56, false);
            }, 600);
        }

        // ---------------- chọn ảnh đại diện: chân dung từ các bộ lông và da quái bạn có
        void AvatarPicker()
        {
            Modal(p =>
            {
                var h = HeadTxt(p, L("Chọn ảnh đại diện", "Pick a profile picture"), 28, Theme.Gold, TextAnchor.MiddleLeft); LE(h, -1, 42);
                Note(p, L("Chân dung chụp từ bộ lông khỉ con và da quái bạn đang có. Mở thêm lông, da trong cửa hàng để có thêm ảnh.", "Portraits of the cub furs and monster skins you own. Unlock more in the shop for more pictures."), 16, null, 44);
                var box = New("box", p); LE(box, -1, 420); var grid = Scroll(box, out _); Fill((RectTransform)grid.parent);
                var gl = grid.gameObject.AddComponent<GridLayoutGroup>(); gl.cellSize = new Vector2(132, 150); gl.spacing = new Vector2(12, 12); gl.padding = new RectOffset(6, 6, 6, 6); Fit(grid);
                Text msg = null; bool busy = false;
                void Tile(bool mon, Item it)
                {
                    var t = Avatars.Shot(mon, it.id, !mon && Prefs.hat, !mon && Prefs.scarf, mon ? Prefs.weap : null, 128, mon ? null : Prefs.acc);
                    var cell = Img(grid, new Color(0, 0, 0, 0.3f), RoundS, "tile", true); VList(cell, 4, 6, TextAnchor.UpperCenter);
                    var pic = AvatarCircle(cell.transform, 104, 3); pic.texture = t; pic.color = t ? Color.white : new Color(1, 1, 1, 0);
                    var nm = Txt(cell.transform, I18n.En ? it.nameEn ?? it.name : it.name, 15, Theme.Ink, TextAnchor.MiddleCenter, false, "n", false); LE(nm, -1, 22);
                    var b = cell.gameObject.AddComponent<Button>(); b.targetGraphic = cell;
                    b.onClick.AddListener(() =>
                    {
                        if (busy) return; OnClickSfx?.Invoke(); busy = true; Msg(msg, L("Đang gửi ảnh…", "Sending…"));
                        var full = Avatars.Shot(mon, it.id, !mon && Prefs.hat, !mon && Prefs.scarf, mon ? Prefs.weap : null, 256, mon ? null : Prefs.acc);
                        Avatars.Upload(full, ver => { busy = false; if (Net.user != null && ver > 0) Net.user["av"] = (double)ver; RenderHub(); Toast(L("Đã đổi ảnh đại diện.", "Profile picture changed.")); ProfileModal(); },
                            e => { busy = false; Msg(msg, e, true); });
                    });
                }
                foreach (var it in Catalog.Fur) if (Prefs.Wear("fur", it) && Shop.Owns(Prefs.owned, "fur", it)) Tile(false, it);
                foreach (var it in Catalog.Skin) if (Shop.Owns(Prefs.owned, "skin", it)) Tile(true, it);
                msg = Note(p, "", 17, null, 26);
                var br = Row(p, 60, 10);
                Btn(br, "Huỷ", ProfileModal, "sec", 18, 150, 54);
                if (Json.I(Net.user?.GetValueOrDefault("av")) > 0)
                    Btn(br, L("Bỏ ảnh", "Remove"), () => Avatars.Remove(() => { if (Net.user != null) Net.user["av"] = 0.0; RenderHub(); ProfileModal(); }, e => Msg(msg, e, true)), "sec", 18, 160, 54, false);
            }, 900);
        }
    }
}
