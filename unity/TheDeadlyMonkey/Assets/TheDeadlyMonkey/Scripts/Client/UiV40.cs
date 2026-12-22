// Bản 40: màn Phòng chờ online làm lại theo bộ Phong-Cho bạn gửi (bố cục tham chiếu 1600 × 790):
// đầu trang PHÒNG CHỜ + mã phòng + đồng hồ đếm ngược; ba bảng Người chơi / Bỏ phiếu chế độ / Trò chuyện; chân trang 18+.
// Bảng Tuỳ chọn thêm (Chơi offline) và bảng Luật phòng dùng cùng kiểu: khung tối viền nâu vàng, nút thép, ô đang chọn màu vàng.
// Ảnh ở Assets/StreamingAssets/ui/room (Tools/giao_dien_moi/tao_phong_cho.py tạo ra). Chưa có ảnh thì vẫn dùng được, chỉ trơn hơn.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TDM.Core;
using static TDM.Client.UiKit;

namespace TDM.Client
{
    // ảnh nền phủ kín cả màn hình thật (kể cả phần tai thỏ / thanh vuốt nằm ngoài vùng an toàn), giữ tỉ lệ ảnh (aspect > 0)
    public class FullBleed : MonoBehaviour
    {
        public float aspect = 16f / 9f; static readonly Vector3[] cs = new Vector3[4]; Vector3 lastA, lastB;
        void LateUpdate()
        {
            var me = (RectTransform)transform; var par = me.parent as RectTransform; var cv = GetComponentInParent<Canvas>(); if (!par || !cv) return;
            ((RectTransform)cv.rootCanvas.transform).GetWorldCorners(cs);
            Vector3 a = par.InverseTransformPoint(cs[0]), b = par.InverseTransformPoint(cs[2]); if (a == lastA && b == lastB) return; lastA = a; lastB = b;
            float w = Mathf.Abs(b.x - a.x), h = Mathf.Abs(b.y - a.y);
            if (aspect > 0 && h > 0) { if (w / h > aspect) h = w / aspect; else w = h * aspect; }
            me.anchorMin = me.anchorMax = me.pivot = new Vector2(0.5f, 0.5f); me.sizeDelta = new Vector2(w + 2, h + 2);
            me.anchoredPosition = (Vector2)((a + b) * 0.5f) - par.rect.center;
        }
    }

    public partial class Ui
    {
        static readonly Color RY = Cv.Hex(0xFFCA50), RInk = Cv.Hex(0xFAF1DB), RSoft = Cv.Hex(0xC8BDA6), RLine = Cv.Hex(0x61543E), RDark = Cv.Hex(0x241908), RRedT = Cv.Hex(0xFFB2A0);
        static Sprite RS(string n) => UiArt.Get("room/" + (n.Contains(".") ? n : n + ".png"));
        static Image RImg(Transform p, string sprite, string name = "img", bool ray = false, Color? c = null)
        {
            var s = RS(sprite); var im = Img(p, c ?? (s ? Color.white : new Color(0.1f, 0.09f, 0.07f, 0.9f)), s ?? RoundS, name, ray);
            im.type = s && s.border != Vector4.zero ? Image.Type.Sliced : s ? Image.Type.Simple : Image.Type.Sliced; return im;
        }
        static Image RIcon(Transform p, string ic, float size, Color c)
        {
            var im = Img(p, c, RS("ic_" + ic), "ic:" + ic); im.preserveAspect = true; LE(im, size, size); if (!im.sprite) im.color = Color.clear; return im;
        }
        static Text RHead(Transform p, string s, int size, Color c, TextAnchor a = TextAnchor.MiddleLeft)
        {
            var t = Txt(p, s, size, c, a, true, "head", false); t.font = FHead; t.horizontalOverflow = HorizontalWrapMode.Overflow; return t;
        }
        // nút kiểu Phòng chờ: kind "btn" (thép), "btn_gold" (vàng: nút chính / ô đang chọn), "btn_red" (rời phòng)
        static Button RBtn(Transform p, string label, string icon, Action onClick, string kind = "btn", int size = 20, float w = -1, float h = 56)
        {
            var bg = RImg(p, kind, "rbtn:" + label, true); LE(bg, w, h, w < 0 ? 1 : -1);
            var b = bg.gameObject.AddComponent<Button>(); b.targetGraphic = bg;
            var cb = ColorBlock.defaultColorBlock; cb.normalColor = Color.white; cb.highlightedColor = new Color(1.12f, 1.08f, 1f); cb.pressedColor = new Color(0.75f, 0.72f, 0.66f); cb.selectedColor = Color.white; cb.disabledColor = new Color(0.6f, 0.6f, 0.6f, 0.7f); cb.colorMultiplier = 1.1f; cb.fadeDuration = 0.06f; b.colors = cb;
            bg.gameObject.AddComponent<PressPop>();
            var row = Fill(New("in", bg.transform), 10, 2, 10, 2); var hl = HList(row, 10, 0, TextAnchor.MiddleCenter); hl.childForceExpandWidth = false;
            Color tc = kind == "btn_gold" ? RDark : kind == "btn_red" ? RRedT : RInk;
            if (icon != null) RIcon(row, icon, Mathf.Min(30, h * 0.48f), tc);
            if (!string.IsNullOrEmpty(label)) { var t = Txt(row, label, size, tc, TextAnchor.MiddleCenter, true, "label", false); t.horizontalOverflow = HorizontalWrapMode.Overflow; }
            if (onClick != null) b.onClick.AddListener(() => { OnClickSfx?.Invoke(); onClick(); });
            return b;
        }
        // ô đang chọn: tấm vàng, chữ và biểu tượng tối; chưa chọn: tấm thép, chữ ngà
        static void RSetOn(Button b, bool on)
        {
            if (!b) return; var im = b.targetGraphic as Image; if (!im) return;
            var g = RS("btn_gold"); var s = RS("btn"); if (g && s) im.sprite = on ? g : s; else im.color = on ? RY : Color.white;
            foreach (var t in b.GetComponentsInChildren<Text>(true)) t.color = on ? RDark : RInk;
            foreach (var ic in b.GetComponentsInChildren<Image>(true)) if (ic != im && ic.name.StartsWith("ic:")) ic.color = on ? RDark : RInk;
        }
        // bảng có tiêu đề: khung tối, biểu tượng vàng + chữ hẹp + (bên phải) dải sọc hoặc chữ phụ; trả về phần thân
        static RectTransform RSection(Transform p, string title, string icon, out RectTransform headRight, float fw = 1)
        {
            var box = RImg(p, "panel", "sec:" + title, true); LE(box, -1, -1, fw, 1);
            var v = VList(box, 0, 0); v.padding = new RectOffset(23, 23, 0, 23);
            var head = New("head", box.transform); LE(head, -1, 73); var hl = HList(head, 12, 0, TextAnchor.MiddleLeft); hl.childForceExpandWidth = false;
            RIcon(head, icon, 30, RY);
            var t = RHead(head, title, 29, RInk); LE(t, -1, 60, 1);
            headRight = New("right", head); var hr = HList(headRight, 8, 0, TextAnchor.MiddleRight); hr.childForceExpandWidth = false; LE(headRight, -1, 60);
            var ln = Img(box.transform, RLine, null, "rule"); LE(ln, -1, 1);
            var body = New("body", box.transform); LE(body, -1, -1, -1, 1);
            return body;
        }
        static void RStripes(Transform p, float w = 52) { var s = RS("stripes"); if (!s) return; var im = Img(p, new Color(1, 1, 1, 0.75f), s, "stripes"); im.preserveAspect = true; LE(im, w, 15); }

        // ---------------- phòng chờ online
        Text rMsg, rCodeT, rTimeT, rTimeL, rStateT, rCountT, rInfo, rModeNote, rGoal; RectTransform rPlayers, rChat, rQuick, rTimeBox; Image rClock; InputField roomPass, rChatIn; Button rStart, rRulesB;
        readonly List<(Button b, string k, object v)> rRuleBtn = new List<(Button, string, object)>();
        readonly List<(Button b, string id)> rRoleB = new List<(Button, string)>();
        readonly Dictionary<string, (Button b, Image frame, Text tag, Image dot, Image tick, Text name, CanvasGroup cg)> rModeCard = new Dictionary<string, (Button, Image, Text, Image, Image, Text, CanvasGroup)>();
        ScrollRect rChatSR; bool rQuickOpen = true; Image rQuickArrow; string rShownMode = "song";

        void BuildRoom()
        {
            var inner = Scr("room", false, 1640, 830); var outer = scr["room"];
            // nền: hành lang Backrooms tối hai bên, phủ cả phần ngoài vùng an toàn của điện thoại
            var bgS = RS("bg.jpg");
            var bg = Img(outer, bgS ? Color.white : Cv.Hex(0x100e0b), bgS, "bg", true); bg.rectTransform.SetAsFirstSibling(); bg.gameObject.AddComponent<FullBleed>();
            RectTransform s = inner;
            if (!Platform.Mobile) { s = Fill(New("fit", inner)); var sf = s.gameObject.AddComponent<ScaleFit>(); sf.need = new Vector2(1640, 830); sf.max = 1.25f; }
            var stage = Fill(New("stage", s)); var sv = VList(stage, 0, 0); sv.padding = new RectOffset(62, 62, 26, 14);

            // đầu trang
            var head = New("head", stage); LE(head, -1, 92); var hh = HList(head, 22, 0, TextAnchor.MiddleLeft); hh.childForceExpandWidth = false;
            var tb = RS("titlebar"); if (tb) { var ti = Img(head, RY, tb, "bar"); ti.preserveAspect = true; LE(ti, 40, 48); }
            var title = RHead(head, L("PHÒNG CHỜ", "LOBBY"), 59, RInk); var tsh = title.gameObject.AddComponent<Shadow>(); tsh.effectColor = new Color(0, 0, 0, 0.6f); tsh.effectDistance = new Vector2(0, -3);
            var chip = RImg(head, "chip", "chip", true); LE(chip, -1, 54); var ch = HList(chip, 12, 0, TextAnchor.MiddleLeft); ch.padding = new RectOffset(18, 10, 4, 4); ch.childForceExpandWidth = false;
            Txt(chip.transform, L("Mã phòng", "Room code"), 17, RSoft, TextAnchor.MiddleLeft, false, "l", false);
            rCodeT = RHead(chip.transform, "", 32, RY); rCodeT.text = "-----";
            var dv = Img(chip.transform, RLine, null, "div"); LE(dv, 1, 30);
            var cpy = RBtn(chip.transform, null, "copy", CopyRoomCode, "btn", 18, 40, 40); cpy.GetComponent<Image>().color = new Color(1, 1, 1, 0);
            var hs = New("sp", head); LE(hs, -1, -1, 1);
            rTimeBox = New("time", head); var th = HList(rTimeBox, 12, 0, TextAnchor.MiddleRight); th.childForceExpandWidth = false; LE(rTimeBox, -1, 80);
            rClock = RIcon(rTimeBox, "clock", 34, RY);
            rTimeL = Txt(rTimeBox, L("Bắt đầu sau", "Starts in"), 21, RY, TextAnchor.MiddleLeft, true, "l", false);
            rTimeT = RHead(rTimeBox, "00:00", 46, RY);
            rStateT = Txt(rTimeBox, "", 20, RSoft, TextAnchor.MiddleRight, true, "state", false); rStateT.horizontalOverflow = HorizontalWrapMode.Overflow;
            rStart = RBtn(head, L("BẮT ĐẦU", "START"), "check", () => Net.Req("room.start", null, null, e => Msg(rMsg, e, true)), "btn_gold", 24, 210, 60);
            Label(rStart).font = FHead; Label(rStart).fontSize = 28;
            var g0 = New("gap", stage); LE(g0, -1, 12);

            // ba bảng
            var mid = New("mid", stage); LE(mid, -1, -1, -1, 1); var mh = HList(mid, 20, 0, TextAnchor.UpperLeft); mh.childForceExpandHeight = true; mh.childControlHeight = true;
            BuildRoomPlayers(mid); BuildRoomModes(mid); BuildRoomChat(mid);

            // chân trang
            var foot = New("foot", stage); LE(foot, -1, 50); var fh = HList(foot, 14, 0, TextAnchor.MiddleLeft); fh.childForceExpandWidth = false;
            var age = RImg(foot, "chip", "18", false); LE(age, 44, 34); var at = RHead(age.transform, "18+", 20, RInk, TextAnchor.MiddleCenter); Fill(at.rectTransform);
            Txt(foot, "THE DEADLY MONKEY", 17, RSoft, TextAnchor.MiddleLeft, true, "brand", false);
            rMsg = Txt(foot, "", 18, Theme.Green, TextAnchor.MiddleCenter, true, "msg", false); LE(rMsg, -1, 40, 1);
            rInfo = Txt(foot, "", 16, RSoft, TextAnchor.MiddleRight, true, "info", false); rInfo.horizontalOverflow = HorizontalWrapMode.Overflow;
        }
        void CopyRoomCode()
        {
            string c = room != null ? Json.S(room.GetValueOrDefault("code")) : null; if (c == null) return;
            GUIUtility.systemCopyBuffer = c; Msg(rMsg, L("Đã chép mã " + c + ". Gửi cho bạn để vào cùng phòng.", "Copied code " + c + ". Send it to a friend so they can join."));
        }
        void BuildRoomPlayers(Transform mid)
        {
            var body = RSection(mid, L("NGƯỜI CHƠI", "PLAYERS"), "users", out var hr, 354);
            rCountT = RHead(hr, "0 / " + Proto.ROOM_MAX, 29, RY, TextAnchor.MiddleRight);
            VList(body, 12, 0).padding = new RectOffset(0, 0, 18, 0);
            var pv = New("pv", body); LE(pv, -1, -1, -1, 1);
            rPlayers = Scroll(pv, out _); Fill((RectTransform)rPlayers.parent); VList(rPlayers, 10); Fit(rPlayers);
            RBtn(body, L("Mời bạn bè", "Invite friends"), "add", InviteModal, "btn", 20, -1, 56);
            RBtn(body, L("Rời phòng", "Leave room"), "leave", LeaveRoomAsk, "btn_red", 20, -1, 56);
        }
        void LeaveRoomAsk()
        {
            RModal(L("RỜI PHÒNG?", "LEAVE ROOM?"), "leave", p =>
            {
                Note(p, L("Bạn sẽ ra khỏi phòng này và về sảnh online.", "You will leave this room and go back to the online lobby."), 19, RSoft, 34);
                var br = Row(p, 60, 12);
                RBtn(br, L("Ở lại", "Stay"), null, CloseModal, "btn", 20, -1, 56);
                RBtn(br, L("Rời phòng", "Leave room"), "leave", () => { CloseModal(); LeaveRoomNow(); OpenHub(); }, "btn_red", 20, -1, 56);
            }, 600);
        }
        static readonly (string id, string vi, string en)[] ModeSub = { ("song", "Gom quà, mở cửa", "Gather gifts, get out"), ("thoat", "Sửa trạm, mở cổng", "Power the gates"), ("vuot", "Đừng chạm nước", "Stay out of the water") };
        // bản 42: máy chủ gửi danh hiệu bằng tên tiếng Việt: đổi sang tên tiếng Anh khi đang chọn tiếng Anh
        static string TitleL(string t) { if (!I18n.En || t == null) return t; foreach (var d in Meta.Titles) if (d.name == t) return d.nameEn; return t; }
        static string GoalText(string mode, bool mon)
        {
            if (mon) return mode == "thoat" ? L("Canh các trạm điện ở map Mất Điện. Bắt khỉ trước khi đủ điện mở hai cổng. Ô đỏ dưới sảnh đưa bạn lên sàn trên.", "Guard the power stations on Blackout. Catch the cubs before the gates get power. Red tiles in the hall lift you upstairs.")
                : mode == "vuot" ? L("Quái do máy điều khiển, rình dưới hồ.", "The monsters are bots lurking in the lake.")
                : L("Bắt khỉ nhốt vào lồng, đừng cho chúng gom đủ quà mở cửa. Con nào bị bắt lần hai sẽ hoá quái đi săn cùng bạn.", "Cage the cubs and stop them gathering enough gifts to open the exit. Cubs caught twice turn and hunt with you.");
            return mode == "thoat" ? L("Sửa đủ trạm điện để hai cổng có điện và mở ra, rồi chạy ra ngoài. Bạn bị nhốt thì tới lồng giữa sảnh để cứu.", "Repair enough power stations to power both gates open, then run out. Free caged friends in the hall.")
                : mode == "vuot" ? L("Nhảy qua đá tới đích. Hai quái dưới hồ chỉ nghe tiếng nước: rơi xuống là bị vồ, ném sỏi xuống nước để dụ chúng đi.", "Jump across the stones to the finish. The lake monsters only hear the water: fall in and they strike, throw stones in to lure them away.")
                : L("Nhặt quà mang về cây thông. Đủ quà thì cửa thoát mở, chạy ra ngoài. Bạn bị nhốt thì tới lồng giữ nút Dùng để cứu.", "Bring gifts to the Christmas tree. Enough gifts open the exit, then run out. Hold Use at the cage to free friends.");
        }
        void BuildRoomModes(Transform mid)
        {
            var body = RSection(mid, L("BỎ PHIẾU CHẾ ĐỘ", "VOTE FOR A MODE"), "vote", out var hr, 660);
            rRulesB = RBtn(hr, L("Luật phòng", "Room rules"), "key", RulesModal, "btn", 18, 170, 44); RStripes(hr);
            VList(body, 10, 0).padding = new RectOffset(0, 0, 18, 0);
            var cards = New("cards", body); LE(cards, -1, 226); var cl = HList(cards, 12, 0, TextAnchor.MiddleLeft, true); cl.childForceExpandHeight = true;
            rModeCard.Clear();
            foreach (var m in Catalog.Modes)
            {
                string id = m.id;
                var card = Img(cards, new Color(0.06f, 0.05f, 0.04f, 1), null, "mode:" + id, true); LE(card, -1, 226, 1); card.gameObject.AddComponent<RectMask2D>();
                var cg = card.gameObject.AddComponent<CanvasGroup>();
                var pic = Img(card.transform, Color.white, RS("mode_" + id + ".jpg"), "pic"); if (!pic.sprite) pic.color = Color.clear;
                var asp = pic.gameObject.AddComponent<AspectRatioFitter>(); asp.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent; asp.aspectRatio = 520f / 440f;
                var sh = Img(card.transform, Color.white, RS("mode_shade"), "shade"); Fill(sh.rectTransform); if (!sh.sprite) sh.color = new Color(0, 0, 0, 0.5f);
                var fr = RImg(card.transform, "mode", "frame"); Fill(fr.rectTransform);
                var tag = RImg(card.transform, "tag", "tag"); At(tag.rectTransform, 0, 1, 100, 32, 14, -14);
                var tt = Txt(tag.transform, "", 16, RInk, TextAnchor.MiddleCenter, true, "t", false); Fill(tt.rectTransform, 6, 0, 6, 0);
                var fitT = tag.gameObject.AddComponent<HorizontalLayoutGroup>(); fitT.padding = new RectOffset(9, 9, 2, 2); fitT.childControlWidth = fitT.childControlHeight = true; var cf = tag.gameObject.AddComponent<ContentSizeFitter>(); cf.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
                var dot = RImg(card.transform, "dot", "dot"); dot.preserveAspect = true; At(dot.rectTransform, 1, 1, 34, 34, -12, -12);
                var tick = Img(dot.transform, RDark, RS("ic_check"), "tick"); tick.preserveAspect = true; Fill(tick.rectTransform, 7, 7, 7, 7);
                var nm = RHead(card.transform, (I18n.En ? m.nameEn : m.name).ToUpperInvariant(), 30, RInk, TextAnchor.LowerLeft); At(nm.rectTransform, 0, 0, -32, 40, 16, 38, 0, 0); nm.rectTransform.anchorMax = new Vector2(1, 0); nm.resizeTextForBestFit = true; nm.resizeTextMinSize = 18; nm.resizeTextMaxSize = 30; nm.horizontalOverflow = HorizontalWrapMode.Wrap; nm.verticalOverflow = VerticalWrapMode.Truncate; // bản 42: 4 thẻ: tên dài tự nhỏ lại trên một dòng, không đè chữ phụ
                var sb = Array.Find(ModeSub, x => x.id == id);
                var st = Txt(card.transform, L(sb.vi, sb.en), 17, RSoft, TextAnchor.LowerLeft, false, "sub", false); At(st.rectTransform, 0, 0, -32, 26, 16, 12, 0, 0); st.rectTransform.anchorMax = new Vector2(1, 0); st.resizeTextForBestFit = true; st.resizeTextMinSize = 13; st.resizeTextMaxSize = 17; st.verticalOverflow = VerticalWrapMode.Truncate;
                var b = card.gameObject.AddComponent<Button>(); b.targetGraphic = card; b.transition = Selectable.Transition.None; card.gameObject.AddComponent<PressPop>();
                b.onClick.AddListener(() => { OnClickSfx?.Invoke(); Net.Req("room.vote", new JObj { ["mode"] = id }, null, e => Msg(rMsg, e, true)); });
                rModeCard[id] = (b, fr, tt, dot, tick, nm, cg);
            }
            rModeNote = Txt(body, "", 17, RSoft, TextAnchor.MiddleLeft, false, "mnote", false); LE(rModeNote, -1, 26);
            var rl = RHead(body, L("VAI TRÒ MONG MUỐN", "PREFERRED ROLE"), 26, RInk); LE(rl, -1, 36);
            var rr = New("roles", body); LE(rr, -1, 67); HList(rr, 14, 0, TextAnchor.MiddleLeft, true).childForceExpandHeight = true;
            rRoleB.Clear();
            string[] ri = { "shuffle", "claw", "paw" };
            for (int i = 0; i < RoleOpts.Length; i++) { var (rid, vi, en) = RoleOpts[i]; rRoleB.Add((RBtn(rr, L(vi, en), ri[i], () => SetRole(rid), "btn", 21, -1, 67), rid)); }
            Note(body, L("Vai trò thực tế còn tùy vào số người trong mỗi đội.", "Your actual role still depends on how many players are on each team."), 17, RSoft, 26);
            var sp = New("sp", body); LE(sp, -1, -1, -1, 1);
            var ln = Img(body, RLine, null, "rule"); LE(ln, -1, 1);
            var gr = New("goal", body); LE(gr, -1, 64); var gh = HList(gr, 14, 0, TextAnchor.MiddleLeft); gh.childForceExpandWidth = false;
            RIcon(gr, "pin", 28, RY);
            rGoal = Txt(gr, "", 19, RInk, TextAnchor.MiddleLeft, false, "goal", false); LE(rGoal, -1, 60, 1);
        }
        void BuildRoomChat(Transform mid)
        {
            var body = RSection(mid, L("TRÒ CHUYỆN", "CHAT"), "chat", out var hr, 422); RStripes(hr);
            VList(body, 10, 0).padding = new RectOffset(0, 0, 16, 0);
            var cv = New("cv", body); LE(cv, -1, -1, -1, 1);
            rChat = Scroll(cv, out rChatSR); Fill((RectTransform)rChat.parent); VList(rChat, 8); Fit(rChat);
            // chat nhanh: thu gọn được, lưới 2 cột cuộn được
            var qh = Img(body, new Color(0, 0, 0, 0.001f), null, "qhead", true); LE(qh, -1, 40); var qhl = HList(qh, 10, 0, TextAnchor.MiddleLeft); qhl.childForceExpandWidth = false;
            RIcon(qh.transform, "bolt", 26, RY); var qt = RHead(qh.transform, L("CHAT NHANH", "QUICK CHAT"), 23, RY); LE(qt, -1, 36, 1);
            rQuickArrow = RIcon(qh.transform, "up", 24, RInk);
            var qb = qh.gameObject.AddComponent<Button>(); qb.transition = Selectable.Transition.None; qb.onClick.AddListener(() => { OnClickSfx?.Invoke(); rQuickOpen = !rQuickOpen; PaintQuick(); });
            var qv = New("qv", body); LE(qv, -1, 165);
            rQuick = Scroll(qv, out _); Fill((RectTransform)rQuick.parent);
            var gl = rQuick.gameObject.AddComponent<GridLayoutGroup>(); gl.constraint = GridLayoutGroup.Constraint.FixedColumnCount; gl.constraintCount = 2; gl.spacing = new Vector2(10, 9); gl.cellSize = new Vector2(180, 47);
            rQuick.gameObject.AddComponent<GridFill>().cols = 2; Fit(rQuick);
            for (int i = 0; i < Proto.QUICK.Length; i++) { int k = i; RBtn(rQuick, L(Proto.QUICK[i], Proto.QUICK_EN[i]), null, () => SendQuick(k), "btn", 18, -1, 47); }
            var ci = New("compose", body); LE(ci, -1, 58); var cil = HList(ci, 10, 0, TextAnchor.MiddleLeft); cil.childForceExpandHeight = true;
            rChatIn = Field(ci, L("Nhập tin nhắn…", "Type a message…"), -1, 58, false, 200); LE(rChatIn, -1, 58, 1);
            var fim = rChatIn.GetComponent<Image>(); var ins = RS("input"); if (fim && ins) { fim.sprite = ins; fim.type = Image.Type.Sliced; fim.color = Color.white; }
            rChatIn.onEndEdit.AddListener(_ => { if (Platform.Touch || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter)) { SendChatText(rChatIn); rChatIn.ActivateInputField(); } });
            RBtn(ci, null, "send", () => SendChatText(rChatIn), "btn_gold", 18, 62, 58);
        }
        void PaintQuick()
        {
            if (!rQuick) return; Show(rQuick.parent.parent, rQuickOpen);
            if (rQuickArrow) rQuickArrow.rectTransform.localEulerAngles = new Vector3(0, 0, rQuickOpen ? 0 : 180);
        }
        void PaintRole40() { foreach (var (b, id) in rRoleB) RSetOn(b, id == role); RenderGoal(); }
        void RenderGoal() { if (rGoal) rGoal.text = GoalText(rShownMode, role == "mon"); }

        public void RenderRoom()
        {
            if (!rCodeT || room == null) return;
            string code = Json.S(room.GetValueOrDefault("code")); bool priv = Json.B(room.GetValueOrDefault("priv")); long host = (long)Json.Num(room.GetValueOrDefault("host"));
            string st = Json.S(room.GetValueOrDefault("state")); var cnt = room.GetValueOrDefault("count"); bool isHost = host == Net.MyId;
            var pl = Json.A(room.GetValueOrDefault("players")) ?? new List<object>();
            rCodeT.text = code ?? "-----";
            // đồng hồ: đang đếm ngược thì hiện mm:ss to; chưa đếm thì hiện trạng thái
            bool counting = st != "playing" && Json.IsNum(cnt);
            Show(rClock, counting); Show(rTimeL, counting); Show(rTimeT, counting); Show(rStateT, !counting);
            if (counting) { int sec = Mathf.Max(0, Json.I(cnt)); rTimeT.text = (sec / 60).ToString("00") + ":" + (sec % 60).ToString("00"); }
            else rStateT.text = st == "playing" ? L("Ván đang chơi, đợi ván sau", "A match is in progress, wait for the next one") : isHost ? L("Bấm Bắt đầu khi đủ người", "Press Start when everyone is here") : L("Đợi chủ phòng bắt đầu", "Waiting for the host to start");
            Show(rStart, priv && isHost && st == "lobby");
            int cap = Json.IsNum(room.GetValueOrDefault("max")) ? Json.I(room["max"]) : Proto.ROOM_MAX; // bản 45: phòng chọn Vượt nước chỉ 6 chỗ
            rCountT.text = pl.Count + " / " + cap;
            // chân trang: loại phòng, khoá, thử thách, bản đồ
            var info = new List<string> { priv ? L("PHÒNG RIÊNG", "PRIVATE ROOM") : L("PHÒNG CÔNG KHAI", "PUBLIC ROOM") };
            if (Json.B(room.GetValueOrDefault("locked"))) info.Add(L("CÓ KHOÁ", "LOCKED"));
            if (Json.S(room.GetValueOrDefault("chal")) is string chal && chal != "") info.Add(Game.ChallengeName(chal, I18n.En).ToUpperInvariant());
            var ru = room.GetValueOrDefault("rules") as JObj;
            // bản 43: mỗi chế độ một map (Noel, Mất Điện, Undertow) nên không còn chọn bản đồ
            rInfo.text = string.Join("   /   ", info);
            Show(rRulesB, priv); PaintRules();
            if (roomPass) roomPass.transform.parent.gameObject.SetActive(priv && isHost);

            // người chơi + ghế trống
            var votes = new Dictionary<string, int>(); string myVote = null;
            Clear(rPlayers);
            foreach (var o in pl)
            {
                var p = o as JObj; if (p == null) continue; long id = Id(p); string name = Json.S(p.GetValueOrDefault("name")) ?? "?", v = Json.S(p.GetValueOrDefault("vote"));
                if (v != null) { votes.TryGetValue(v, out int n); votes[v] = n + 1; } if (id == Net.MyId) myVote = v;
                bool me = id == Net.MyId, isH = id == host;
                var r = RImg(rPlayers, me || isH ? "member" : "btn", "p", true); LE(r, -1, 82);
                if (!me && !isH) r.color = new Color(1, 1, 1, 0.75f);
                var hl = HList(r, 14, 0, TextAnchor.MiddleLeft); hl.padding = new RectOffset(16, 16, 8, 8); hl.childForceExpandWidth = false;
                var av = RImg(r.transform, "avatar", "av"); LE(av, 56, 56); var ai = Img(av.transform, RY, RS(isH ? "ic_crown" : "ic_paw"), "i"); ai.preserveAspect = true; Fill(ai.rectTransform, 11, 11, 11, 11);
                var col = New("col", r.transform); LE(col, -1, 64, 1); var cv = VList(col, 0, 0, TextAnchor.MiddleLeft); cv.childForceExpandHeight = false;
                var nt = Txt(col, Esc(name), 22, me ? RY : RInk, TextAnchor.MiddleLeft, true, "n", false); LE(nt, -1, 32); nt.horizontalOverflow = HorizontalWrapMode.Overflow;
                string ttl = Json.S(p.GetValueOrDefault("title"));
                var sub = new List<string>(); if (isH) sub.Add(L("Chủ phòng", "Host")); if (me) sub.Add(L("Bạn", "You")); if (ttl != null) sub.Add("« " + Esc(TitleL(ttl)) + " »");
                if (VoiceSpeaking(id)) sub.Add(L("đang nói", "talking")); if (mutes.Contains(id)) sub.Add(L("đã tắt tiếng", "muted"));
                if (v != null) sub.Add(L("chọn ", "picked ") + (I18n.En ? Catalog.Mode(v).nameEn : Catalog.Mode(v).name));
                var stt = Txt(col, string.Join(" · ", sub), 17, isH ? RY : RSoft, TextAnchor.MiddleLeft, false, "s", false); LE(stt, -1, 24);
                SignalBars(r.transform, VoiceSpeaking(id));
                if (!me) { var b = r.gameObject.AddComponent<Button>(); b.targetGraphic = r; b.transition = Selectable.Transition.None; long pid = id; b.onClick.AddListener(() => { OnClickSfx?.Invoke(); PersonMenu(pid, name); }); }
            }
            int free = Mathf.Max(0, cap - pl.Count);
            for (int i = 0; i < free; i += 4)
            {
                var row = New("slots", rPlayers); LE(row, -1, 56); HList(row, 10, 0, TextAnchor.MiddleLeft, true).childForceExpandHeight = true;
                for (int j = 0; j < 4; j++)
                {
                    if (i + j >= free) { var e = New("e", row); LE(e, -1, 56, 1); continue; }
                    var sl = Img(row, Color.white, RS("slot"), "slot", true); if (sl.sprite) sl.type = Image.Type.Tiled; else { sl.sprite = RoundS; sl.type = Image.Type.Sliced; sl.color = new Color(1, 1, 1, 0.05f); }
                    LE(sl, -1, 56, 1);
                    var pi = Img(sl.transform, RSoft, RS("ic_plus"), "plus"); pi.preserveAspect = true; At(pi.rectTransform, 0.5f, 0.5f, 22, 22);
                    var sb = sl.gameObject.AddComponent<Button>(); sb.targetGraphic = sl; sb.onClick.AddListener(() => { OnClickSfx?.Invoke(); InviteModal(); });
                }
            }
            // thẻ chế độ: phòng riêng thì chủ phòng chọn; bản 44f: phòng công khai thì mọi người bầu, thẻ sáng là chế độ đang nhiều phiếu nhất
            string shown = "song"; int best = 0;
            foreach (var kv in votes) if (kv.Value > best) { best = kv.Value; shown = kv.Key; }
            if (priv && myVote != null && isHost) shown = myVote;
            rShownMode = shown;
            foreach (var m in Catalog.Modes)
            {
                if (!rModeCard.TryGetValue(m.id, out var c)) continue; votes.TryGetValue(m.id, out int n);
                bool on = m.id == shown;
                c.frame.sprite = RS(on ? "mode_on" : "mode") ?? c.frame.sprite; c.name.color = on ? RY : RInk;
                c.dot.sprite = RS(on ? "dot_on" : "dot") ?? c.dot.sprite; Show(c.tick, on);
                c.tag.text = n + (I18n.En ? (n == 1 ? " vote" : " votes") : " phiếu");
                bool full = m.id == "vuot" && pl.Count > Game.VuotCubs; // bản 45: Vượt nước tối đa 6 người
                if (full) c.tag.text = L("Tối đa " + Game.VuotCubs + " người", "Max " + Game.VuotCubs + " players");
                c.b.interactable = (!priv || isHost) && st == "lobby" && !full; c.cg.alpha = full ? 0.5f : 1;
            }
            rModeNote.text = !priv ? L("Bấm một thẻ để bầu chế độ. Chế độ nhiều phiếu nhất sẽ được chơi (Vượt nước tối đa 6 người).", "Tap a card to vote. The mode with the most votes is played (Undertow: 6 players max).")
                : isHost ? L("Bấm một thẻ để chọn chế độ cho cả phòng.", "Tap a card to pick the mode for the whole room.") : L("Chủ phòng chọn chế độ và luật chơi.", "The host picks the mode and the rules.");
            PaintRole40(); PaintQuick();
            Show(rChatIn.transform.parent, Net.Adult);
        }
        // vạch sóng (xanh); đang nói thì sáng hơn
        static void SignalBars(Transform p, bool hot)
        {
            var box = New("sig", p); LE(box, 22, 24);
            for (int i = 0; i < 3; i++) { var b = Img(box, hot ? Theme.Green : new Color(0.35f, 0.75f, 0.42f, 0.8f), null, "b"); var rt = b.rectTransform; rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0, 0); rt.sizeDelta = new Vector2(5, 8 + i * 7); rt.anchoredPosition = new Vector2(i * 8, 2); }
        }
        void PaintRules()
        {
            if (room == null) return; var ru = room.GetValueOrDefault("rules") as JObj; long host = (long)Json.Num(room.GetValueOrDefault("host")); string st = Json.S(room.GetValueOrDefault("state"));
            foreach (var (b, k, v) in rRuleBtn)
            {
                if (!b || ru == null) continue;
                object cur = ru.GetValueOrDefault(k); bool isOn = v is string sv ? (Json.S(cur) ?? "") == sv : k == "traitor" ? Json.B(cur) == ((int)v != 0) : Json.I(cur) == (int)v;
                RSetOn(b, isOn); b.interactable = host == Net.MyId && st == "lobby";
            }
        }
        // luật phòng riêng (chủ phòng đổi, người khác chỉ xem)
        void RulesModal()
        {
            RModal(L("LUẬT PHÒNG", "ROOM RULES"), "key", p =>
            {
                rRuleBtn.Clear();
                void RuleRow(string vi, string en, string key, (string vi, string en, object v)[] opts)
                {
                    var lb = Txt(p, L(vi, en), 18, RSoft, TextAnchor.MiddleLeft, true, "l", false); LE(lb, -1, 26);
                    // bản 42: tối đa 4 nút một hàng (hàng Bản đồ 6–7 nút trước bị cắt chữ "Vòng Lặp Giáng Sinh", "Sau Giờ Đóng Cửa")
                    RectTransform row = null; int per = opts.Length > 4 ? Mathf.CeilToInt(opts.Length / 2f) : 4;
                    for (int i = 0; i < opts.Length; i++)
                    {
                        if (i % per == 0) { row = New("row", p); LE(row, -1, 50); HList(row, 8, 0, TextAnchor.MiddleLeft, true).childForceExpandHeight = true; }
                        var ov = opts[i].v; var rb = RBtn(row, L(opts[i].vi, opts[i].en), null, () => SetRule(key, ov), "btn", 18, -1, 50); rRuleBtn.Add((rb, key, ov));
                        var rt = rb.GetComponentInChildren<Text>(); if (rt) { rt.resizeTextForBestFit = true; rt.resizeTextMinSize = 13; rt.resizeTextMaxSize = 18; rt.horizontalOverflow = HorizontalWrapMode.Wrap; }
                    }
                }
                RuleRow("Thời gian", "Time", "time", new (string, string, object)[] { ("Mặc định", "Default", 0), ("3 phút", "3 min", 180), ("5 phút", "5 min", 300), ("7 phút", "7 min", 420) });
                RuleRow("Số quái", "Monsters", "monsters", new (string, string, object)[] { ("1 quái", "1 monster", 1), ("2 quái", "2 monsters", 2) });
                RuleRow("Khỉ phản bội", "Traitor cub", "traitor", new (string, string, object)[] { ("Không", "Off", 0), ("Có 1 khỉ", "1 cub", 1) });
                bool isHost = room != null && (long)Json.Num(room.GetValueOrDefault("host")) == Net.MyId;
                if (isHost)
                {
                    var pl0 = Txt(p, L("Mật khẩu phòng", "Room password"), 18, RSoft, TextAnchor.MiddleLeft, true, "l", false); LE(pl0, -1, 26);
                    var pr = New("pass", p); LE(pr, -1, 52); HList(pr, 10, 0, TextAnchor.MiddleLeft).childForceExpandHeight = true;
                    roomPass = Field(pr, L("Để trống = không khoá", "Leave empty = no lock"), -1, 52, false, 12); LE(roomPass, -1, 52, 1);
                    var fim = roomPass.GetComponent<Image>(); var ins = RS("input"); if (fim && ins) { fim.sprite = ins; fim.type = Image.Type.Sliced; fim.color = Color.white; }
                    RBtn(pr, L("Đặt", "Set"), "key", () => SetRule("pass", roomPass.text.Trim()), "btn", 18, 130, 52);
                }
                else Note(p, L("Chỉ chủ phòng đổi được luật.", "Only the host can change the rules."), 17, RSoft, 28);
                var br = Row(p, 62, 12); var sp = New("sp", br); LE(sp, -1, -1, 1);
                RBtn(br, L("Xong", "Done"), "check", CloseModal, "btn_gold", 22, 200, 58);
                PaintRules();
            }, 860);
        }
        // bảng nổi kiểu mới: khung tối viền nâu vàng, tiêu đề hẹp có biểu tượng vàng
        void RModal(string title, string icon, Action<RectTransform> build, float w = 720, bool closeX = false)
        {
            Modal(p =>
            {
                var im = p.GetComponent<Image>(); var ps = RS("panel"); if (im && ps) { im.sprite = ps; im.type = Image.Type.Sliced; im.color = Color.white; }
                var v = p.GetComponent<VerticalLayoutGroup>(); if (v) { v.padding = new RectOffset(30, 30, 18, 28); v.spacing = 10; }
                var head = New("head", p); LE(head, -1, 60); var hl = HList(head, 12, 0, TextAnchor.MiddleLeft); hl.childForceExpandWidth = false;
                if (icon != null) RIcon(head, icon, 30, RY); else { var tb = RS("titlebar"); if (tb) { var ti = Img(head, RY, tb, "bar"); ti.preserveAspect = true; LE(ti, 56, 26); } }
                var t = RHead(head, title, icon != null ? 32 : 44, RInk); LE(t, -1, 56, 1);
                if (closeX) RBtn(head, null, "cross", CloseModal, "btn", 18, 58, 58); else RStripes(head);
                var ln = Img(p, RLine, null, "rule"); LE(ln, -1, 1);
                var g = New("gap", p); LE(g, -1, 4);
                build(p);
            }, w);
        }

        // ---------------- chat (tên vàng đậm, tin hệ thống nghiêng màu nhạt)
        static string ChatText(JObj m)
        {
            string text = Json.S(m.GetValueOrDefault("text")) ?? "";
            if (Json.IsInt(m.GetValueOrDefault("qi"))) { int qi = Json.I(m["qi"]); if (qi >= 0 && qi < Proto.QUICK.Length) text = I18n.En ? Proto.QUICK_EN[qi] : Proto.QUICK[qi]; }
            if (Json.B(m.GetValueOrDefault("sys"))) return "<color=#c8bda6><i>" + Esc(T(text)) + "</i></color>";
            string who = Esc(Json.S(m.GetValueOrDefault("name")));
            return (Json.B(m.GetValueOrDefault("ghost")) ? "<color=#8a8a8a><b>" : "<color=#ffca50><b>") + who + "</b></color>  " + Esc(text);
        }
        void RenderChat()
        {
            if (rChat && cur == "room")
            {
                Clear(rChat);
                int a = Mathf.Max(0, chatLog.Count - 40);
                for (int i = a; i < chatLog.Count; i++) { var t = Txt(rChat, ChatText(chatLog[i]), 19, RInk, TextAnchor.UpperLeft, false, "l", false); LE(t, -1, -1); }
                if (rChatSR) { Canvas.ForceUpdateCanvases(); rChatSR.verticalNormalizedPosition = 0; }
            }
            RenderChatOverlay();
        }

        // ảnh kiểm tra (-tdmshots): phòng riêng giả 5 người, đang đếm ngược, vài dòng chat
        public void ShotRoom()
        {
            var pl = new List<object>();
            string[] nm = { "Admin", "Mít", "Ổi", "Sấu", "Bưởi" };
            for (int i = 0; i < nm.Length; i++) pl.Add(new JObj { ["id"] = (double)(i == 0 ? Net.MyId : 9000 + i), ["name"] = nm[i], ["vote"] = i < 3 ? (i == 2 ? "thoat" : "song") : null, ["title"] = i == 1 ? "Kẻ đào tẩu" : null });
            room = new JObj { ["code"] = "8TJTA", ["priv"] = true, ["host"] = (double)Net.MyId, ["state"] = "lobby", ["count"] = 6.0, ["players"] = pl, ["rules"] = new JObj { ["time"] = 0.0, ["map"] = "", ["monsters"] = 1.0, ["traitor"] = false } };
            chatLog.Clear();
            chatLog.Add(new JObj { ["sys"] = true, ["text"] = "Admin đã vào phòng." });
            chatLog.Add(new JObj { ["name"] = "Mít", ["qi"] = 7.0 }); chatLog.Add(new JObj { ["name"] = "Ổi", ["qi"] = 3.0 }); chatLog.Add(new JObj { ["name"] = "Admin", ["text"] = L("Vào nhanh nào!", "Let's go, quick!") });
            ShowRoom(); RenderRoom(); RenderChat();
        }
        public void ShotRoomRules() => RulesModal();
        public void ShotRoomLeave() => LeaveRoomAsk();
        public void ShotRoomEnd() { room = null; chatLog.Clear(); }

        // ---------------- bảng Tuỳ chọn thêm (Chơi offline) theo kiểu mới
        void OffMoreModal()
        {
            RModal(L("TUỲ CHỌN THÊM", "MORE OPTIONS"), "key", p =>
            {
                var paints = new List<Action>();
                Action Group(string title, string note, (string v, string vi, string en)[] opts, Func<string> get, Action<string> set)
                {
                    var lb = Txt(p, title, 19, RInk, TextAnchor.MiddleLeft, true, "l", false); LE(lb, -1, 28);
                    if (note != null) Note(p, note, 16, RSoft, 24);
                    var row = New("row", p); LE(row, -1, 54); HList(row, 10, 0, TextAnchor.MiddleLeft, true).childForceExpandHeight = true;
                    var bs = new List<(Button b, string v)>();
                    void Paint() { var cur = get(); foreach (var (b, v) in bs) RSetOn(b, v == cur); }
                    foreach (var o in opts) { var ov = o.v; bs.Add((RBtn(row, L(o.vi, o.en), null, () => { set(ov); Paint(); }, "btn", 19, -1, 54), ov)); }
                    Paint(); var g = New("gap", p); LE(g, -1, 6); return Paint;
                }
                paints.Add(Group(L("Khỉ phản bội", "Traitor cub"), L("Một khỉ con bí mật về phe quái.", "One cub secretly sides with the monster."), new[] { ("0", "Không", "Off"), ("1", "Có 1 khỉ", "1 cub") },
                    () => GameRunner.offTraitor.ToString(), v => { GameRunner.offTraitor = v == "1" ? 1 : 0; PaintOff(); }));
                if (offMode == "song")
                    paints.Add(Group(L("Số quái", "Monsters"), L("Chỉ có ở chế độ Sống sót.", "Survival mode only."), new[] { ("1", "1 quái", "1 monster"), ("2", "2 quái", "2 monsters") },
                        () => GameRunner.offMons.ToString(), v => { GameRunner.offMons = v == "2" ? 2 : 1; PaintOff(); }));
                var ch = new List<(string, string, string)> { ("", "Thường", "Normal") };
                foreach (var k in new[] { "toi", "nhanh", "suong", "tay" }) ch.Add((k, Game.ChallengeName(k, false), Game.ChallengeName(k, true)));
                paints.Add(Group(L("Luật thử thách", "Challenge rule"), null, ch.ToArray(), () => GameRunner.offChal ?? "", v => { GameRunner.offChal = v; PaintOff(); }));
                var ln = Img(p, RLine, null, "rule"); LE(ln, -1, 1);
                var br = Row(p, 62, 12);
                RBtn(br, L("Mặc định", "Reset"), "shuffle", () => { GameRunner.offTraitor = 0; GameRunner.offMons = 1; GameRunner.offChal = ""; foreach (var f in paints) f(); PaintOff(); }, "btn", 20, 210, 58);
                var sp = New("sp", br); LE(sp, -1, -1, 1);
                RBtn(br, L("Xong", "Done"), "check", CloseModal, "btn_gold", 22, 220, 58);
            }, 900);
        }
    }

    // bản 40: ô nhập chữ không ném ArgumentOutOfRangeException khi bấm Backspace lúc con trỏ / vùng chọn nằm quá cuối chữ
    // (lỗi trong InputField.Delete của Unity, hay gặp với bộ gõ tiếng Việt gửi phím xoá lùi): kẹp vị trí trước khi xử lý phím
    public class SafeInputField : InputField
    {
        void Clamp()
        {
            int n = (text ?? "").Length; if (!string.IsNullOrEmpty(Input.compositionString)) return;
            if (caretPositionInternal > n) caretPositionInternal = n; if (caretSelectPositionInternal > n) caretSelectPositionInternal = n;
            if (caretPositionInternal < 0) caretPositionInternal = 0; if (caretSelectPositionInternal < 0) caretSelectPositionInternal = 0;
        }
        // bản 47: tự đọc hàng phím. Trước: một phím xoá lùi của bộ gõ tiếng Việt (Unikey xoá cả chữ rồi gõ lại) ném lỗi thì bị bỏ,
        // các chữ gõ lại vẫn vào nên chữ bị lặp ("admin" thành "adminadmin"). Giờ xoá lùi tự làm (luôn đúng chỗ), phím lỗi không làm mất các phím sau.
        readonly Event ev = new Event();
        // bản 48: bộ gõ tiếng Việt có sẵn của Windows (Telex/VNI của Microsoft) giữ cả từ trong "chuỗi đang gõ" tới khi xác nhận;
        // Unity hay chèn từ đó hai lần (lỗi đã biết của Unity với bộ gõ Microsoft), nhất là khi bấm sang ô khác.
        // Ô chỉ nhận chữ không dấu (tên đăng nhập, mật khẩu, mã phòng, ngày tháng) tắt hẳn bộ gõ khi đang gõ;
        // ô có dấu (chat, tên hiển thị) gỡ bản lặp nếu ngay sau lúc xác nhận chữ xuất hiện "từ+từ" mà trước đó không có.
        bool ascii; string comp = "", compPre = "", dup; float dupT;
        protected override void Start()
        {
            base.Start();
            ascii = contentType == ContentType.Password || inputType == InputType.Password || (characterLimit > 0 && characterLimit <= 16);
        }
        protected override void LateUpdate()
        {
            if (ascii && isFocused && Input.imeCompositionMode != IMECompositionMode.Off) Input.imeCompositionMode = IMECompositionMode.Off;
            base.LateUpdate();
            string c = isFocused ? (Input.compositionString ?? "") : "";
            if (c.Length > 0) { if (comp.Length == 0) compPre = text ?? ""; comp = c; }
            else if (comp.Length > 0) { dup = comp.Length >= 2 ? comp : null; dupT = Time.unscaledTime; comp = ""; }
            if (dup == null) return;
            if (Time.unscaledTime - dupT > 0.5f) { dup = null; return; }
            string s = text ?? "", dd = dup + dup;
            if (compPre.Contains(dd) || !s.Contains(dd)) return;
            while (s.Contains(dd)) s = s.Replace(dd, dup);
            text = s; if (isFocused) caretPositionInternal = caretSelectPositionInternal = s.Length;
        }
        public override void OnUpdateSelected(UnityEngine.EventSystems.BaseEventData e)
        {
            if (!isFocused) return;
            bool used = false;
            while (Event.PopEvent(ev))
            {
                if (ev.rawType == EventType.KeyDown)
                {
                    used = true; Clamp();
                    if (ev.keyCode == KeyCode.Backspace && !ev.control && !ev.command && !ev.alt && !readOnly && string.IsNullOrEmpty(Input.compositionString))
                    {
                        string s0 = text ?? ""; int a0 = Mathf.Clamp(Mathf.Min(caretPositionInternal, caretSelectPositionInternal), 0, s0.Length), b0 = Mathf.Clamp(Mathf.Max(caretPositionInternal, caretSelectPositionInternal), 0, s0.Length);
                        if (a0 == b0 && a0 > 0) a0--;
                        if (b0 > a0) { text = s0.Remove(a0, b0 - a0); caretPositionInternal = caretSelectPositionInternal = Mathf.Min(a0, (text ?? "").Length); }
                        continue;
                    }
                    EditState st = EditState.Continue;
                    try { st = KeyPressed(ev); }
                    catch (ArgumentOutOfRangeException) { caretPositionInternal = caretSelectPositionInternal = (text ?? "").Length; }
                    if (st == EditState.Finish) { DeactivateInputField(); break; }
                }
                else if ((ev.type == EventType.ValidateCommand || ev.type == EventType.ExecuteCommand) && ev.commandName == "SelectAll") { SelectAll(); used = true; }
            }
            if (used) UpdateLabel();
            e.Use();
        }
    }

    // lưới chia đều bề rộng cho N cột (ô chat nhanh)
    public class GridFill : MonoBehaviour
    {
        public int cols = 2; float last = -1;
        void LateUpdate()
        {
            var g = GetComponent<GridLayoutGroup>(); var rt = (RectTransform)transform; if (!g) return;
            float w = rt.rect.width; if (Mathf.Abs(w - last) < 0.5f) return; last = w;
            g.cellSize = new Vector2(Mathf.Max(40, (w - g.spacing.x * (cols - 1) - g.padding.horizontal) / cols), g.cellSize.y);
        }
    }
}
