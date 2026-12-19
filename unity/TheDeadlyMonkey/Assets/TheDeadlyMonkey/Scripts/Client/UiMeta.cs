// Bản 15 (phần 2): nhiệm vụ hằng ngày, quà đăng nhập 7 ngày, danh hiệu, mã quà tặng, giới thiệu bạn bè, rủ bạn chơi,
// khởi động 1 chọi 1, bảo trì có đếm ngược, gợi ý kỹ năng quái trên màn hình.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TDM.Core;
using static TDM.Client.UiKit;

namespace TDM.Client
{
    public partial class Ui
    {
        Button oQuestB, oDailyB; Text skillTip, maintTag; JObj maint; bool dailyAsked;

        void BuildMeta()
        {
            skillTip = Txt(root, "", 19, Theme.Gold, TextAnchor.MiddleLeft, true, "skill", false); At(skillTip.rectTransform, 0, 0, 520, 34, 24, 170, 0, 0); Outline(skillTip, 2); skillTip.raycastTarget = false;
            maintTag = Txt(root, "", 22, Theme.Red, TextAnchor.MiddleCenter, true, "maint", false); At(maintTag.rectTransform, 0.5f, 1, 900, 36, 0, -64); Outline(maintTag, 2); maintTag.raycastTarget = false;
        }
        public void TickMeta()
        {
            // gợi ý kỹ năng quái (bản máy tính; điện thoại có nút Kỹ năng)
            var G = R.G; var p = G?.player; string tip = "";
            if (R.state == GameRunner.St.Play && p != null && p.monster && p.alive && !Platform.Touch)
            {
                var k = Game.SkillOf(p); if (k != null) tip = "K · " + Game.SkillName(k, I18n.En) + (p.skillCd > 0 ? "  " + Mathf.CeilToInt(p.skillCd) + (I18n.En ? " s" : " giây") : L("  sẵn sàng", "  ready"));
            }
            if (skillTip && skillTip.text != tip) skillTip.text = tip;
            // bảo trì: đếm ngược ở mọi màn (trừ lúc đang chơi thì hiện ngắn hơn)
            string mt = "";
            if (maint != null)
            {
                if (Json.B(maint.GetValueOrDefault("on"))) mt = L("Máy chủ đang bảo trì", "Server under maintenance");
                else { double at = Json.Num(maint.GetValueOrDefault("at")); if (at > 0) { double left = (at - (double)System.DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()) / 1000; if (left > 0) mt = L("Bảo trì sau ", "Maintenance in ") + Mmss((float)left); } }
            }
            if (maintTag && maintTag.text != mt) maintTag.text = mt;
            if (skillTip) skillTip.transform.SetAsLastSibling(); if (maintTag) maintTag.transform.SetAsLastSibling();
        }
        void WireMeta()
        {
            Net.On("maint", m => { maint = m.GetValueOrDefault("maint") as JObj; if (maint != null && !Json.B(maint.GetValueOrDefault("on"))) Toast(L("Máy chủ sẽ bảo trì sau ít phút", "The server will go down for maintenance soon") + (Json.S(maint.GetValueOrDefault("text")) is string t ? ": " + t : "") + ".", 10); });
            Net.On("me", m =>
            {
                if (Json.B(m.GetValueOrDefault("hello")) && Net.lastHello?.GetValueOrDefault("maint") is JObj mo) maint = mo;
                // vào game xong: còn quà đăng nhập hôm nay thì nhắc một lần
                if (Net.LoggedIn && !Net.Guest && !Net.NeedTerms && !dailyAsked) { dailyAsked = true; Net.Req("daily.info", null, r => { if (!Json.B(r.GetValueOrDefault("claimed"))) Toast(L("Quà đăng nhập ngày " + Json.I(r.GetValueOrDefault("next")) + " đang chờ bạn.", "Your day " + Json.I(r.GetValueOrDefault("next")) + " login gift is waiting."), 10, L("Nhận", "Claim"), DailyModal); }, null); }
                if (!Net.LoggedIn) dailyAsked = false;
            });
        }

        // rủ một người bạn chơi: tạo phòng riêng rồi mời luôn
        void PlayWith(long fid)
        {
            Net.Req("room.create", new JObj(), _ => Net.Req("room.invite", new JObj { ["to"] = fid }, __ => Toast(L("Đã tạo phòng riêng và gửi lời mời.", "Private room created, invite sent.")), e => Toast(T(e))), e => Msg(oMsg, e, true));
        }

        // ---------------- nhiệm vụ hằng ngày
        void QuestModal()
        {
            Net.Req("quest.list", null, r => Modal(p =>
            {
                var h = HeadTxt(p, L("Nhiệm vụ hôm nay", "Today's quests"), 30, Theme.Gold, TextAnchor.MiddleLeft); LE(h, -1, 44);
                Note(p, L("Đổi mới mỗi ngày. Xong thì bấm Nhận để lấy chuối.", "New every day. Tap Claim when done to get bananas."), 16, null, -1);
                foreach (var o in Json.A(r.GetValueOrDefault("list")) ?? new List<object>())
                {
                    var q = o as JObj; if (q == null) continue; string id = Json.S(q["id"]); int prog = Json.I(q["prog"]), tg = Json.I(q["target"]), rw = Json.I(q["reward"]); bool cl = Json.B(q["claimed"]);
                    var row = Img(p, Theme.Card2, RoundS, "q"); HList(row, 10, 10); LE(row, -1, 62);
                    var t = Txt(row.transform, (I18n.En ? Json.S(q["nameEn"]) : Json.S(q["name"])) + "  <color=#a59a86>" + prog + "/" + tg + "</color>", 19, Theme.Ink, TextAnchor.MiddleLeft, true, "n", false); LE(t, -1, 50, 1);
                    var rt = Txt(row.transform, "+" + rw + L(" chuối", " bananas"), 17, Theme.Gold, TextAnchor.MiddleRight, true, "r", false); LE(rt, 130, 50);
                    if (cl) { var d = Txt(row.transform, L("Đã nhận", "Claimed"), 16, Theme.Green, TextAnchor.MiddleCenter, true, "d", false); LE(d, 110, 46); }
                    else { var b = Btn(row.transform, L("Nhận", "Claim"), () => Net.Req("quest.claim", new JObj { ["id"] = id }, x => { Net.TakeMe(x); Sfx.Play("win"); Toast(T(Json.S(x.GetValueOrDefault("note")) ?? "")); CloseModal(); QuestModal(); }, e => Toast(T(e))), "main", 17, 110, 46, false); b.interactable = prog >= tg; }
                }
                var cl2 = Row(p, 56); var sp = New("sp", cl2); LE(sp, -1, -1, 1); Btn(cl2, "Đóng", CloseModal, "sec", 20, 160, 52);
            }), e => Toast(T(e)));
        }
        // ---------------- quà đăng nhập 7 ngày liền
        void DailyModal()
        {
            if (Net.Guest) { Toast(L("Tài khoản khách chưa nhận quà đăng nhập được. Hãy nâng cấp tài khoản.", "Guest accounts can't claim login gifts. Upgrade your account.")); return; }
            Net.Req("daily.info", null, r => Modal(p =>
            {
                bool claimed = Json.B(r.GetValueOrDefault("claimed")); int next = Json.I(r.GetValueOrDefault("next")), streak = Json.I(r.GetValueOrDefault("streak"));
                var h = HeadTxt(p, L("Quà đăng nhập 7 ngày", "7-day login gift"), 30, Theme.Gold, TextAnchor.MiddleLeft); LE(h, -1, 44);
                Note(p, L("Vào game mỗi ngày để nhận quà. Bỏ một ngày thì quay lại ngày 1. Ngày 7: lông Huyền thoại.", "Log in every day for gifts. Miss a day and it restarts at day 1. Day 7: the Legend fur."), 16, null, -1);
                var g = Row(p, 104, 6); var rw = Json.A(r.GetValueOrDefault("rewards"));
                for (int d = 1; d <= 7; d++)
                {
                    bool done = claimed ? d <= streak : d < next, today = !claimed && d == next;
                    var cell = Img(g, today ? new Color(0.6f, 0.15f, 0.1f, 0.95f) : done ? new Color(0.15f, 0.35f, 0.15f, 0.9f) : Theme.Card2, RoundS, "d"); LE(cell, 70, 100); VList(cell, 0, 4, TextAnchor.MiddleCenter);
                    var dl = Txt(cell.transform, L("Ngày ", "Day ") + d, 14, Theme.Mut, TextAnchor.MiddleCenter, false, "l", false); LE(dl, -1, 22);
                    var v = Txt(cell.transform, d == 7 ? "★" : (rw != null && d - 1 < rw.Count ? Json.I(rw[d - 1]).ToString() : ""), d == 7 ? 32 : 24, Theme.Gold, TextAnchor.MiddleCenter, true, "v", false); if (d == 7) v.font = FSym; LE(v, -1, 40);
                    var s = Txt(cell.transform, done ? "✓" : "", 18, Theme.Green, TextAnchor.MiddleCenter, true, "s", false); s.font = FSym; LE(s, -1, 24);
                }
                var br = Row(p, 56); var sp = New("sp", br); LE(sp, -1, -1, 1);
                Btn(br, "Đóng", CloseModal, "sec", 20, 140, 52);
                var cb = Btn(br, claimed ? L("Mai quay lại nhé", "Come back tomorrow") : L("Nhận quà ngày " + next, "Claim day " + next), () => Net.Req("daily.claim", null, x => { Net.TakeMe(x); Sfx.Play("win"); Toast(T(Json.S(x.GetValueOrDefault("note")) ?? "")); CloseModal(); }, e => Toast(T(e))), "main", 20, 260, 52, false);
                cb.interactable = !claimed;
            }), e => Toast(T(e)));
        }
        // ---------------- danh hiệu
        void TitleModal()
        {
            Net.Req("title.list", null, r => Modal(p =>
            {
                var h = HeadTxt(p, L("Danh hiệu", "Titles"), 30, Theme.Gold, TextAnchor.MiddleLeft); LE(h, -1, 44);
                Note(p, L("Mở bằng thành tích. Chọn một danh hiệu để hiện cạnh tên trong phòng.", "Unlocked by achievements. Pick one to show next to your name in rooms."), 16, null, -1);
                foreach (var o in Json.A(r.GetValueOrDefault("list")) ?? new List<object>())
                {
                    var t = o as JObj; if (t == null) continue; string id = Json.S(t["id"]); bool open = Json.B(t["open"]), on = Json.B(t["on"]);
                    var row = Img(p, on ? new Color(0.5f, 0.12f, 0.1f, 0.9f) : Theme.Card2, RoundS, "t"); HList(row, 10, 8); LE(row, -1, 50);
                    var n = Txt(row.transform, (I18n.En ? Json.S(t["nameEn"]) : Json.S(t["name"])) + "  <size=15><color=#a59a86>" + (I18n.En ? Json.S(t["needEn"]) : Json.S(t["need"])) + "</color></size>", 18, open ? Theme.Gold : new Color(1, 1, 1, 0.4f), TextAnchor.MiddleLeft, true, "n", false); LE(n, -1, 44, 1);
                    if (open) Btn(row.transform, on ? L("Bỏ", "Remove") : L("Đeo", "Wear"), () => Net.Req("title.set", new JObj { ["id"] = on ? "" : id }, x => { Net.TakeMe(x); CloseModal(); TitleModal(); }, e => Toast(T(e))), on ? "sec" : "main", 16, 100, 40, false);
                    else { var l = Txt(row.transform, L("Chưa mở", "Locked"), 15, Theme.Mut, TextAnchor.MiddleCenter, false, "l", false); LE(l, 100, 40); }
                }
                var cl = Row(p, 56); var sp = New("sp", cl); LE(sp, -1, -1, 1); Btn(cl, "Đóng", CloseModal, "sec", 20, 160, 52);
            }), e => Toast(T(e)));
        }
        // ---------------- mã quà tặng
        void CodeModal()
        {
            InputField f = null; Text msg = null;
            Modal(p =>
            {
                var h = HeadTxt(p, L("Nhập mã quà tặng", "Redeem a gift code"), 30, Theme.Gold, TextAnchor.MiddleLeft); LE(h, -1, 44);
                Note(p, L("Mã quà được phát trên kênh của game. Mỗi mã dùng một lần cho mỗi tài khoản.", "Codes are shared on the game's channels. Each code works once per account."), 16, null, -1);
                f = Field(p, "Mã", -1, 52, false, 20); f.characterValidation = InputField.CharacterValidation.Alphanumeric;
                msg = Note(p, "", 17, null, 26);
                var br = Row(p, 56); Btn(br, "Đóng", CloseModal, "sec", 20, 140, 52); var sp = New("sp", br); LE(sp, -1, -1, 1);
                Btn(br, L("Nhận quà", "Redeem"), () => Net.Req("code.redeem", new JObj { ["code"] = f.text.Trim() }, x => { Net.TakeMe(x); Sfx.Play("win"); Msg(msg, Json.S(x.GetValueOrDefault("note"))); f.text = ""; }, e => Msg(msg, e, true)), "main", 20, 200, 52, false);
            });
        }
        // ---------------- giới thiệu bạn bè
        void RefModal()
        {
            Net.Req("ref.info", null, r => Modal(p =>
            {
                var h = HeadTxt(p, L("Mời bạn chơi cùng", "Invite friends"), 30, Theme.Gold, TextAnchor.MiddleLeft); LE(h, -1, 44);
                int rw = Json.I(r.GetValueOrDefault("reward")), gm = Json.I(r.GetValueOrDefault("games"));
                if (Json.B(r.GetValueOrDefault("guest"))) { Note(p, L("Hãy nâng cấp tài khoản khách để có mã giới thiệu.", "Upgrade your guest account to get an invite code."), 17, Theme.Ink, -1); }
                else
                {
                    Note(p, L("Bạn mới nhập tên đăng nhập của bạn làm mã giới thiệu khi tạo tài khoản. Khi họ chơi đủ " + gm + " ván, cả hai nhận " + rw + " chuối và lông Bạn thân.", "New players enter your username as the invite code when they sign up. After they play " + gm + " rounds, you both get " + rw + " bananas and the Best buddy fur."), 16, Theme.Ink, -1);
                    var cr = Row(p, 60); var c = Txt(cr, L("Mã của bạn: ", "Your code: ") + "<b>" + Json.S(r.GetValueOrDefault("code")) + "</b>", 24, Theme.Gold, TextAnchor.MiddleLeft, false, "c", false); LE(c, -1, 56, 1);
                    Btn(cr, L("Chép", "Copy"), () => { GUIUtility.systemCopyBuffer = Json.S(r.GetValueOrDefault("code")); Toast(L("Đã chép mã.", "Code copied.")); }, "sec", 17, 110, 50, false);
                    Note(p, L("Đã mời: " + Json.I(r.GetValueOrDefault("count")) + " · đã nhận quà: " + Json.I(r.GetValueOrDefault("paid")) + "/" + Json.I(r.GetValueOrDefault("max")), "Invited: " + Json.I(r.GetValueOrDefault("count")) + " · rewarded: " + Json.I(r.GetValueOrDefault("paid")) + "/" + Json.I(r.GetValueOrDefault("max"))), 16, null, -1);
                    var rr = Row(p, 54); var f = Field(rr, L("Ai mời bạn? (tên đăng nhập)", "Who invited you? (username)"), 340, 50, false, 16);
                    Btn(rr, L("Lưu", "Save"), () => Net.Req("ref.set", new JObj { ["ref"] = f.text.Trim() }, x => Toast(T(Json.S(x.GetValueOrDefault("note")) ?? "")), e => Toast(T(e))), "sec", 17, 110, 50, false);
                }
                var cl = Row(p, 56); var sp = New("sp", cl); LE(sp, -1, -1, 1); Btn(cl, "Đóng", CloseModal, "sec", 20, 160, 52);
            }), e => Toast(T(e)));
        }
    }
}
