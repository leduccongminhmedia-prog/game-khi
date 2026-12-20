// Bản 27: chữ nhắc cõng bạn / bò trần / chuyền khỉ, sổ tay khám phá, thử thách tuần.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TDM.Core;
using static TDM.Client.UiKit;
using Char = TDM.Core.Char;
using V3 = TDM.Core.V3;

namespace TDM.Client
{
    public partial class Ui
    {
        void BuildV27() { }

        // ---------------- chữ nhắc
        void HudTexts27(Game G, Char p, bool meMon, bool alive, ref string pr, ref bool use)
        {
            if (!alive || p.grabbedBy != null || p.hideIn >= 0 || p.escaped) return;
            bool tch = Platform.Touch;
            if (!meMon)
            {
                if (p.carried) { pr = tch ? L("Đang được cõng · bấm Nhảy để xuống", "Being carried · tap Jump to get down") : L("Đang được cõng · Space để xuống", "Being carried · Space to get down"); return; }
                if (p.carrying) { use26 = "putdown"; use = true; pr = tch ? L("Đang cõng bạn, đi chậm hơn · Dùng: đặt xuống", "Carrying a friend, slower · Use: put down") : L("Đang cõng bạn, đi chậm hơn · E: đặt xuống", "Carrying a friend, slower · E: put down"); return; }
                if (pr == "" || use26 == null)
                {
                    var m = G.WeakMate(p);
                    if (m != null && p.ground) { use26 = "carry"; use = true; pr = (tch ? L("Bấm Dùng: cõng ", "Tap Use: carry ") : L("E: cõng ", "E: carry ")) + m.name + L(" (bạn đang yếu)", " (they're weak)"); }
                }
            }
            else if (pr == "" && !p.infected)
            {
                if (p.holding == null)
                    foreach (var o in G.chars)
                        if (o != p && o.monster && o.holding != null && o.killK == 0 && V3.Dist(o.pos, p.pos) < 3.2f)
                        { pr = tch ? L("Quái kia đang cầm khỉ · Tóm: giật lấy · Tấn công: chém luôn", "Your teammate holds a cub · Grab: take it · Attack: slash it") : L("Quái kia đang cầm khỉ · chuột phải: giật lấy · chuột trái: chém luôn", "Your teammate holds a cub · right click: take it · left click: slash it"); return; }
            }
        }

        // ---------------- sổ tay khám phá: trang nhặt trong ván (máy chủ lưu theo tài khoản; offline chỉ giữ trong lúc mở game)
        public static readonly HashSet<int> lorePages = new HashSet<int>();
        public void GotLore(int i) { if (i < 0 || i >= Lore.Count) return; bool nw = lorePages.Add(i); if (nw) Toast(L("Sổ tay: thêm trang \"", "Notebook: new page \"") + Lore.Title(i, I18n.En) + "\"", 5); }
        void LoreModal()
        {
            if (Net.LoggedIn && Net.ready) Net.Req("lore.list", null, r => { var l = Json.A(r.GetValueOrDefault("pages")); if (l != null) foreach (var o in l) lorePages.Add(Json.I(o)); LoreModalShow(); }, _ => LoreModalShow());
            else LoreModalShow();
        }
        void LoreModalShow()
        {
            Modal(p =>
            {
                var h = HeadTxt(p, L("Sổ tay khám phá", "Notebook"), 32, Theme.Gold, TextAnchor.MiddleLeft); LE(h, -1, 46);
                Note(p, L("Trang giấy rải trong map. Nhặt đủ " + Lore.Count + " trang để biết vì sao có toà nhà vàng và Quái Khỉ. Đã có " + lorePages.Count + "/" + Lore.Count + ".",
                          "Pages are scattered across the maps. Collect all " + Lore.Count + " to learn where the yellow building and the monster came from. Found " + lorePages.Count + "/" + Lore.Count + "."), 18, null, 52);
                var v = New("v", p); LE(v, -1, 470); var list = Scroll(v, out _); Fill((RectTransform)list.parent); VList(list, 8); Fit(list);
                for (int i = 0; i < Lore.Count; i++)
                {
                    bool have = lorePages.Contains(i);
                    var card = Img(list, Theme.Card2, RoundS, "pg"); VList(card, 4, 12); LE(card, -1, have ? -1 : 48);
                    var t = Txt(card.transform, (i + 1) + ". " + (have ? Lore.Title(i, I18n.En) : "???"), 20, have ? Theme.Gold : Theme.Mut, TextAnchor.MiddleLeft, true, "t", false); LE(t, -1, 28);
                    if (have) { var b = Txt(card.transform, Lore.Body(i, I18n.En), 17, Theme.Ink, TextAnchor.UpperLeft, false, "b", false); b.horizontalOverflow = HorizontalWrapMode.Wrap; var cf = b.gameObject.AddComponent<ContentSizeFitter>(); cf.verticalFit = ContentSizeFitter.FitMode.PreferredSize; card.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize; }
                }
                Btn(p, L("Đóng", "Close"), CloseModal, "sec", 20, -1, 56, false);
            }, 820);
        }

        // ---------------- thử thách tuần
        void ChallengeModal()
        {
            if (!Net.LoggedIn || !Net.ready) { Toast(L("Đăng nhập và kết nối máy chủ để chơi thử thách tuần.", "Log in and connect to play the weekly challenge.")); return; }
            Net.Req("challenge.info", null, r =>
            {
                string k = Json.S(r.GetValueOrDefault("rule")) ?? "", fur = Json.S(r.GetValueOrDefault("fur")); bool owned = Json.B(r.GetValueOrDefault("owned"));
                var it = Shop.Get("fur", fur);
                Modal(p =>
                {
                    var h = HeadTxt(p, L("Thử thách tuần: ", "Weekly challenge: ") + Game.ChallengeName(k, I18n.En), 30, Theme.Gold, TextAnchor.MiddleLeft); LE(h, -1, 46);
                    Note(p, Game.ChallengeDesc(k, I18n.En), 20, Theme.Ink, 56);
                    var rw = Row(p, 56, 10);
                    if (it != null) { var sw = Img(rw, Cv.Hex((int)it.c), RoundS, "sw"); LE(sw, 46, 46); }
                    var rt = Txt(rw, owned ? L("Bạn đã có lông \"" + (it?.name ?? fur) + "\" của thử thách này.", "You already own the \"" + (it?.nameEn ?? fur) + "\" fur from this challenge.")
                                           : L("Thắng một ván (khỉ thoát ra, hoặc quái bắt hết) để nhận lông riêng \"" + (it?.name ?? fur) + "\".", "Win one match (escape as a cub, or catch everyone as the monster) to get the exclusive \"" + (it?.nameEn ?? fur) + "\" fur."), 18, Theme.Mut, TextAnchor.MiddleLeft, false, "t", false); LE(rt, -1, 52, 1);
                    Note(p, L("Luật đổi mỗi tuần. Ván thử thách không tính điểm hạng.", "The rule changes every week. Challenge matches don't count for rank."), 16, null, 30);
                    var br = Row(p, 64, 10);
                    Btn(br, L("Đóng", "Close"), CloseModal, "sec", 20, 160, 60, false);
                    var sp = New("sp", br); LE(sp, -1, -1, 1);
                    Btn(br, L("Vào ván thử thách", "Play the challenge"), () => { CloseModal(); JoinRoom("room.challenge", null); }, "main", 22, 300, 60, false);
                }, 720);
            }, e => Toast(e));
        }
    }
}
