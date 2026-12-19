// Các màn hình online: tài khoản (đăng nhập / tạo tài khoản), sảnh online (vào nhanh, phòng riêng, bạn bè, hồ sơ),
// phòng chờ (bỏ phiếu, chat, mời bạn, tắt tiếng / chặn / báo cáo), chat trong ván, thông báo nhỏ, màn kết thúc online.
// Máy chủ quyết định mọi thứ; màn hình chỉ gửi yêu cầu và hiện câu trả lời.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TDM.Core;
using static TDM.Client.UiKit;

namespace TDM.Client
{
    public partial class Ui
    {
        // ---------------- trạng thái online
        public JObj room; public List<JObj> friends = new List<JObj>();
        readonly List<JObj> chatLog = new List<JObj>(); readonly Dictionary<long, List<(bool me, string text)>> dms = new Dictionary<long, List<(bool, string)>>();
        long dmWith; string dmName; readonly HashSet<long> dmUnread = new HashSet<long>();
        public readonly HashSet<long> mutes = new HashSet<long>();
        public bool chatOpen;

        static InputField Field(Transform p, string ph, float w = -1, float h = 50, bool pass = false, int max = 64)
        {
            var bg = Img(p, new Color(0, 0, 0, 0.45f), RoundS, "field", true); LE(bg, w, h);
            var ol = bg.gameObject.AddComponent<Outline>(); ol.effectColor = new Color(1, 1, 1, 0.12f); ol.effectDistance = new Vector2(1, -1);
            int fs = Mathf.Clamp(Mathf.RoundToInt(h * 0.4f), 18, 26);
            var t = Txt(bg.transform, "", fs, Theme.Ink, TextAnchor.MiddleLeft, false, "text", false); Fill(t.rectTransform, 14, 4, 14, 4); t.supportRichText = false; t.horizontalOverflow = HorizontalWrapMode.Overflow;
            var phT = Txt(bg.transform, ph, fs, new Color(1, 1, 1, 0.34f), TextAnchor.MiddleLeft, false, "ph"); Fill(phT.rectTransform, 14, 4, 14, 4); phT.fontStyle = FontStyle.Italic;
            var f = bg.gameObject.AddComponent<InputField>(); f.textComponent = t; f.placeholder = phT; f.targetGraphic = bg; f.characterLimit = max;
            if (pass) { f.contentType = InputField.ContentType.Password; f.asteriskChar = '•'; }
            return f;
        }
        static Text Note(Transform p, string s, int size = 18, Color? c = null, float h = -1) { var t = Txt(p, s, size, c ?? Theme.Mut, TextAnchor.UpperLeft, false, "note"); LE(t, -1, h); return t; }
        static RectTransform Row(Transform p, float h = 54, float sp = 10) { var r = New("row", p); HList(r, sp, 0, TextAnchor.MiddleLeft); LE(r, -1, h); return r; }
        static void Gap(Transform p, float h) { var g = New("gap", p); LE(g, -1, h); }
        void Msg(Text t, string s, bool bad = false) { if (!t) return; t.text = s == null ? "" : T(s); t.color = bad ? Theme.Red : Theme.Green; }

        public void BuildOnline() { BuildAcct(); BuildHub(); BuildRoom(); BuildChatOverlay(); BuildToasts(); }

        // ---------------- tài khoản
        Text aSt, aMsg; InputField aSrv, lUser, lPass, rUser, rName, rPass, rPass2, rDay, rMon, rYear, rEmail, rRef; RectTransform aLogin, aReg; Button tLogin, tReg;
        // bản 16: màn tài khoản làm lại cho gọn và to: chỉ còn 2 thẻ, ô nhập cao, chữ to.
        // Địa chỉ máy chủ ẩn vào nút "Máy chủ"; email + mã mời ẩn vào dòng "không bắt buộc".
        RectTransform aSrvRow, aOpt; Button aOptB;
        void BuildAcct()
        {
            var s = Scr("acct", true, 860, 900);
            var p = Panel(s, "panel"); At(p.rectTransform, 0.5f, 0.5f, 800, 10); VList(p, 12, 30); Fit(p);
            H2(p.transform, "The Deadly Monkey", 44);
            var tabs = Row(p.transform, 64, 12);
            tLogin = Btn(tabs, "Đăng nhập", () => ATab(true), "opt", 26, 364, 62); tReg = Btn(tabs, "Tạo tài khoản", () => ATab(false), "opt", 26, 364, 62);
            aLogin = New("login", p.transform); VList(aLogin, 12); LE(aLogin, -1, -1);
            lUser = Field(aLogin, "Tên đăng nhập", -1, 66, false, 16); lPass = Field(aLogin, "Mật khẩu", -1, 66, true, 128);
            lPass.onEndEdit.AddListener(_ => { if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter)) DoLogin(); });
            Btn(aLogin, "Đăng nhập", () => DoLogin(), "main", 30, -1, 74);
            Btn(aLogin, "Quên mật khẩu?", ForgotModal, "sec", 20, -1, 50);
            aReg = New("reg", p.transform); VList(aReg, 10); LE(aReg, -1, -1);
            rUser = Field(aReg, "Tên đăng nhập (chữ thường, số, dấu _)", -1, 60, false, 16);
            rName = Field(aReg, "Tên hiển thị trong game", -1, 60, false, 20);
            var pr = Row(aReg, 60, 10);
            rPass = Field(pr, "Mật khẩu (8+ ký tự)", 365, 60, true, 128); rPass2 = Field(pr, "Nhập lại mật khẩu", 365, 60, true, 128);
            var dr = Row(aReg, 60, 10);
            var dl = Txt(dr, "Ngày sinh", 22, Theme.Mut, TextAnchor.MiddleLeft, true); LE(dl, 160, 58);
            rDay = Field(dr, I18n.En ? "Day" : "Ngày", 150, 60, false, 2); rMon = Field(dr, I18n.En ? "Month" : "Tháng", 170, 60, false, 2); rYear = Field(dr, I18n.En ? "Year" : "Năm", 230, 60, false, 4);
            foreach (var f in new[] { rDay, rMon, rYear }) f.contentType = InputField.ContentType.IntegerNumber;
            Note(aReg, "Ngày sinh chỉ để xác nhận tuổi, không ai khác thấy. Dưới 13 tuổi không tạo được tài khoản.", 18, null, 50);
            aOptB = Btn(aReg, L("+ Email và mã mời (không bắt buộc)", "+ Email and invite code (optional)"), () => { Show(aOpt, !aOpt.gameObject.activeSelf); }, "sec", 19, -1, 48, false);
            aOpt = New("opt", aReg); VList(aOpt, 10); LE(aOpt, -1, -1);
            rEmail = Field(aOpt, "Email (chỉ để lấy lại mật khẩu)", -1, 56, false, 254); rEmail.contentType = InputField.ContentType.EmailAddress;
            rRef = Field(aOpt, L("Mã mời: tên đăng nhập người mời bạn", "Invite code: who invited you"), -1, 56, false, 16);
            Show(aOpt, false);
            Btn(aReg, "Tạo tài khoản", () => DoRegister(), "main", 28, -1, 70);
            aMsg = Note(p.transform, "", 20, null, 30);
            aSt = Note(p.transform, "", 18, null, 26);
            aSrvRow = Row(p.transform, 56, 10);
            aSrv = Field(aSrvRow, "ws://127.0.0.1:8787", 560, 54, false, 200);
            Btn(aSrvRow, "Lưu", () => { Net.SetUrl(aSrv.text); aSrv.text = Net.url; RefreshAcct(); }, "sec", 20, 160, 54);
            Show(aSrvRow, false);
            var br = Row(p.transform, 58, 10);
            Btn(br, "Chơi bằng tài khoản khách", GuestModal, "sec", 22, 420, 56);
            var sp = New("sp", br); LE(sp, -1, -1, 1);
            Btn(br, L("Máy chủ", "Server"), () => Show(aSrvRow, !aSrvRow.gameObject.activeSelf), "sec", 20, 150, 56, false);
            Btn(br, "Về menu", () => R.ToMenu(), "sec", 20, 160, 56);
            ATab(true);
        }
        void ATab(bool login) { Show(aLogin, login); Show(aReg, !login); SetOn(tLogin, login); SetOn(tReg, !login); Msg(aMsg, null); }
        public void RefreshAcct()
        {
            if (!aSt) return;
            if (aSrv && !aSrv.isFocused) aSrv.text = Net.url ?? "";
            aSt.text = Net.ready ? "" : Net.connecting ? T("Đang kết nối máy chủ…") : T(string.IsNullOrEmpty(Net.status) ? "Chưa kết nối được máy chủ." : Net.status) + "  " + L("(bấm Máy chủ để đổi địa chỉ)", "(tap Server to change the address)");
            aSt.color = Net.ready ? Theme.Green : Theme.Red;
            Show(aSt, !Net.ready);
        }
        void DoLogin()
        {
            if (!Net.ready) { Msg(aMsg, "Chưa kết nối được máy chủ.", true); return; }
            Msg(aMsg, null);
            Net.Login(lUser.text.Trim().ToLowerInvariant(), lPass.text, _ => { lPass.text = ""; AfterAuth(); }, e => Msg(aMsg, e, true));
        }
        void DoRegister()
        {
            if (!Net.ready) { Msg(aMsg, "Chưa kết nối được máy chủ.", true); return; }
            if (rPass.text != rPass2.text) { Msg(aMsg, "Hai lần nhập mật khẩu không khớp.", true); return; }
            if (!int.TryParse(rDay.text, out int d) || !int.TryParse(rMon.text, out int m) || !int.TryParse(rYear.text, out int y) || d < 1 || d > 31 || m < 1 || m > 12 || y < 1900) { Msg(aMsg, "Hãy nhập ngày sinh.", true); return; }
            string dob = y.ToString("0000") + "-" + m.ToString("00") + "-" + d.ToString("00");
            var o = new JObj { ["username"] = rUser.text.Trim().ToLowerInvariant(), ["display"] = rName.text.Trim(), ["password"] = rPass.text, ["dob"] = dob, ["save"] = R.SaveJ(), ["email"] = rEmail ? rEmail.text.Trim() : "", ["ref"] = rRef ? rRef.text.Trim().ToLowerInvariant() : "" };
            Msg(aMsg, null);
            Net.Register(o, _ => { rPass.text = rPass2.text = ""; AfterAuth(); }, e => Msg(aMsg, e, true));
        }

        // ---------------- sảnh online
        Text oWho, oCoins, oMsg, oNews, dmTitle; Text[] oStat; int[] oStatV; InputField oCode, fAdd, mName, mOld, mNew, dmIn; RectTransform fList, dmBox, dmLines;
        void BuildHub()
        {
            // bản 16: sảnh làm lại cho gọn: một nút CHƠI to, chọn vai, một hàng phòng, một hàng 4 nút.
            // Hồ sơ (thống kê, đổi tên, đổi mật khẩu, đăng xuất) và các mục ít dùng (danh hiệu, nhập mã, mời bạn) gom vào bảng riêng.
            var s = Scr("onl", true, 1480, 900);
            var left = Panel(s, "left"); At(left.rectTransform, 0.5f, 0.5f, 860, 10, -300, 0); VList(left, 14, 30); Fit(left);
            var hr = Row(left.transform, 56, 12);
            oWho = Txt(hr, "", 30, Theme.Gold, TextAnchor.MiddleLeft, true, "who", false); LE(oWho, -1, 54, 1);
            Btn(hr, L("Hồ sơ", "Profile"), ProfileModal, "sec", 20, 150, 52, false);
            oCoins = Note(left.transform, "", 20, null, 30);
            oNews = Txt(left.transform, "", 20, Theme.Gold, TextAnchor.MiddleLeft, true, "news", false); LE(oNews, -1, 30);
            Btn(left.transform, L("CHƠI NGAY", "PLAY NOW"), () => JoinRoom("room.quick", null), "main", 40, -1, 100, false);
            var rl = Txt(left.transform, L("Vai của bạn khi vào ván", "Your role in the match"), 20, Theme.Mut, TextAnchor.MiddleLeft, true, "rl", false); LE(rl, -1, 28);
            var ro = Row(left.transform, 64, 10); hubRoleB.Clear();
            foreach (var (id, vi, en) in RoleOpts) { var rid = id; hubRoleB.Add((Btn(ro, L(vi, en), () => SetRole(rid), "opt", 24, 258, 62, false), rid)); }
            var cr = Row(left.transform, 64, 10);
            Btn(cr, "Tạo phòng riêng", CreateModal, "sec", 22, 270, 62);
            oCode = Field(cr, I18n.En ? "Room code" : "Mã phòng", 190, 62, false, 5); oCode.characterValidation = InputField.CharacterValidation.Alphanumeric;
            Btn(cr, L("Vào", "Join"), () => { var c = oCode.text.Trim(); if (c.Length > 0) JoinRoom("room.join", c); }, "sec", 22, 120, 62, false);
            Btn(cr, L("1 chọi 1", "1v1"), () => JoinRoom("room.duel", null), "sec", 22, 180, 62, false);
            var xr = Row(left.transform, 66, 10);
            oQuestB = Btn(xr, L("Nhiệm vụ", "Quests"), QuestModal, "sec", 22, 192, 64, false);
            oDailyB = Btn(xr, L("Quà ngày", "Daily gift"), DailyModal, "sec", 22, 192, 64, false);
            Btn(xr, L("Xếp hạng", "Ranks"), LeaderModal, "sec", 22, 192, 64, false);
            Btn(xr, L("Thêm…", "More…"), MoreModal, "sec", 22, 192, 64, false);
            oMsg = Note(left.transform, "", 20, null, 30);
            var br = Row(left.transform, 60, 10);
            oUpg = Btn(br, "Nâng cấp tài khoản", UpgradeModal, "main", 20, 300, 56);
            var sp = New("sp", br); LE(sp, -1, -1, 1);
            Btn(br, "Về menu", () => R.ToMenu(), "sec", 20, 200, 56);
            oStat = null;

            var right = Panel(s, "right"); At(right.rectTransform, 0.5f, 0.5f, 560, 860, 430, 0); VList(right, 10, 24);
            H2(right.transform, "Bạn bè", 32);
            var ar = Row(right.transform, 50);
            fAdd = Field(ar, "Tên đăng nhập", 330, 54, false, 16);
            Btn(ar, "Kết bạn", () => { var n = fAdd.text.Trim().ToLowerInvariant(); if (n.Length == 0) return; Net.Req("friend.add", new JObj { ["username"] = n }, r => { TakeFriends(r); fAdd.text = ""; Msg(oMsg, Json.S(r.GetValueOrDefault("note")) ?? "Đã gửi lời mời kết bạn."); }, e => Msg(oMsg, e, true)); }, "sec", 18, 160, 48);
            var fv = New("fv", right.transform); LE(fv, -1, 360);
            fList = Scroll(fv, out _); Fill((RectTransform)fList.parent); VList(fList, 4); Fit(fList);
            dmBox = (RectTransform)Panel(right.transform, "dm", Theme.Card2, false).transform; VList(dmBox, 6, 12); LE(dmBox, -1, 300);
            var dt = Row(dmBox, 34); dmTitle = Txt(dt, "", 19, Theme.Gold, TextAnchor.MiddleLeft, true, "t", false); LE(dmTitle, -1, 32, 1);
            Btn(dt, "Đóng", () => { dmWith = 0; Show(dmBox, false); }, "sec", 16, 100, 32);
            var dv = New("dv", dmBox); LE(dv, -1, -1, -1, 1);
            dmLines = Scroll(dv, out _); Fill((RectTransform)dmLines.parent); VList(dmLines, 2); Fit(dmLines);
            var di = Row(dmBox, 48);
            dmIn = Field(di, "", 400, 46, false, 200); dmIn.onEndEdit.AddListener(_ => { if (Platform.Touch || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter)) SendDm(); });
            Btn(di, "Gửi", () => SendDm(), "main", 18, 110, 46);
            Show(dmBox, false);
        }
        public void OpenAcct() { Show("acct"); }
        public void OpenHub()
        {
            if (!Net.LoggedIn) { OpenAcct(); return; }
            if (Net.NeedTerms) { ShowTerms(false); return; }
            Show("onl"); Net.Req("friends", null, TakeFriends); SyncRole();
        }
        void RenderHub()
        {
            if (!oWho || !Net.LoggedIn) return;
            var u = Net.user;
            oWho.text = Json.S(u.GetValueOrDefault("display")) + "  <size=18><color=#a59a86>@" + Json.S(u.GetValueOrDefault("username")) + "</color></size>";
            string grp = Net.Group;
            oCoins.text = (I18n.En ? "Bananas: " : "Chuối: ") + (long)Json.Num(u.GetValueOrDefault("coins")) + RankLine(u)
                + (grp != null && grp != "adult" ? (I18n.En ? " · under-18 account: no voice, quick chat in rooms" : " · tài khoản dưới 18 tuổi: không voice, chỉ chat nhanh trong phòng") : "");
            if (mName && !mName.isFocused) mName.text = Json.S(u.GetValueOrDefault("display"));
            if (oNews) oNews.text = NewsLine() + PlayLine();
            RenderHub15();
            if (oStat != null)
            {
                int g = Json.I(u.GetValueOrDefault("games")), w = Json.I(u.GetValueOrDefault("wins"));
                int[] v = { g, g > 0 ? Mathf.RoundToInt(100f * w / g) : 0, Json.I(u.GetValueOrDefault("resc")), Json.I(u.GetValueOrDefault("esc")), Json.I(u.GetValueOrDefault("mg")), Json.I(u.GetValueOrDefault("catch")) };
                for (int i = 0; i < v.Length; i++)
                {
                    if (oStatV[i] == v[i]) continue; oStatV[i] = v[i];
                    var cu = oStat[i].GetComponent<CountUp>(); if (i == 1) cu.suffix = "%"; cu.Play(v[i], i * 0.06f);
                }
            }
        }
        void TakeFriends(JObj r) { var l = Json.A(r.GetValueOrDefault("list")); if (l == null) return; friends.Clear(); foreach (var x in l) if (x is JObj j) friends.Add(j); RenderFriends(); RenderRoom(); }
        static long Id(JObj o) => (long)Json.Num(o.GetValueOrDefault("id"));
        void RenderFriends()
        {
            if (!fList) return;
            Clear(fList);
            if (friends.Count == 0) { Note(fList, "Chưa có bạn bè. Nhập tên đăng nhập của bạn ấy ở trên để gửi lời mời.", 17, null, 50); return; }
            foreach (var f in friends)
            {
                long id = Id(f); string name = Json.S(f.GetValueOrDefault("name")), st = Json.S(f.GetValueOrDefault("state"));
                bool on = Json.B(f.GetValueOrDefault("online")), inRoom = Json.B(f.GetValueOrDefault("room"));
                var r = Img(fList, Theme.Card2, RoundS, "f"); HList(r, 8, 8); LE(r, -1, 58);
                var dot = Img(r.transform, on ? Theme.Green : new Color(1, 1, 1, 0.2f), Circle, "dot"); LE(dot, 12, 12);
                string sub = st == "in" ? T("muốn kết bạn với bạn") : st == "out" ? T("đã gửi lời mời") : inRoom ? T("đang trong phòng") : on ? T("đang online") : T("offline");
                var t = Txt(r.transform, name + "  <size=17><color=#a59a86>" + sub + "</color></size>", 21, Theme.Ink, TextAnchor.MiddleLeft, true, "n", false); LE(t, -1, 50, 1);
                if (st == "in") Btn(r.transform, "Đồng ý", () => Net.Req("friend.accept", new JObj { ["id"] = id }, TakeFriends, e => Msg(oMsg, e, true)), "main", 18, 110, 46);
                if (st == "ok") Btn(r.transform, dmUnread.Contains(id) ? "Nhắn tin •" : "Nhắn tin", () => OpenDm(id, name), "sec", 18, 130, 46);
                if (st == "ok" && on && room == null && !inRoom) Btn(r.transform, L("Rủ chơi", "Play"), () => PlayWith(id), "main", 18, 110, 46, false);
                if (st == "ok" && on && room != null) Btn(r.transform, "Mời", () => Net.Req("room.invite", new JObj { ["to"] = id }, _ => Toast(T("Đã gửi lời mời.")), e => Toast(T(e))), "sec", 18, 90, 46);
                Btn(r.transform, "×", () => Net.Req("friend.remove", new JObj { ["id"] = id }, TakeFriends), "sec", 20, 48, 46, false);
            }
        }
        void OpenDm(long id, string name) { dmWith = id; dmName = name; dmUnread.Remove(id); Show(dmBox, true); RenderDm(); RenderFriends(); }
        void RenderDm()
        {
            if (!dmLines || dmWith == 0) return;
            dmTitle.text = (I18n.En ? "Chat with " : "Nhắn với ") + dmName;
            Clear(dmLines);
            if (dms.TryGetValue(dmWith, out var l)) foreach (var (me, text) in l) { var t = Txt(dmLines, (me ? "<color=#ffd23a>" + T("Bạn") + ":</color> " : "<color=#efe6d2>" + dmName + ":</color> ") + Esc(text), 17, Theme.Ink, TextAnchor.UpperLeft, false, "l", false); LE(t, -1, -1); }
        }
        static string Esc(string s) => (s ?? "").Replace("<", "‹").Replace(">", "›");
        void DmPush(long id, bool me, string text) { if (!dms.TryGetValue(id, out var l)) dms[id] = l = new List<(bool, string)>(); l.Add((me, text)); if (l.Count > 60) l.RemoveAt(0); }
        void SendDm()
        {
            var t = dmIn.text.Trim(); if (t.Length == 0 || dmWith == 0) return; long to = dmWith; dmIn.text = "";
            Net.Req("dm", new JObj { ["to"] = to, ["text"] = t }, _ => { DmPush(to, true, t); RenderDm(); }, e => Msg(oMsg, e, true));
            dmIn.ActivateInputField();
        }
        void JoinRoom(string kind, string code, string pass = null)
        {
            var o = new JObj(); if (code != null) o["code"] = code.ToUpperInvariant(); if (pass != null) o["pass"] = pass;
            Msg(oMsg, null);
            Net.Req(kind, o, _ => CloseModal(), e =>
            {
                // bản 14: phòng có mật khẩu thì hỏi mật khẩu
                if (kind == "room.join" && (e == "Phòng này có mật khẩu." || e == "Sai mật khẩu phòng.")) PassModal(code, e); else Msg(oMsg, e, true);
            });
        }
        // ---------------- bản 14: hạng mùa giải, thông báo, phòng riêng có mật khẩu, bảng xếp hạng tuần
        public static string TierName(string id) { foreach (var t in Ranks.Tiers) if (t.id == id) return I18n.En ? t.en : t.vi; return id ?? ""; }
        public static string TierColor(string id) { foreach (var t in Ranks.Tiers) if (t.id == id) return "#" + t.c.ToString("x6"); return "#ffffff"; }
        static string RankLine(JObj u)
        {
            if (u == null || !u.ContainsKey("rp")) return "";
            string tier = Json.S(u.GetValueOrDefault("tier"));
            return "  ·  <color=" + TierColor(tier) + "><b>" + TierName(tier) + "</b></color> " + (long)Json.Num(u["rp"]) + (I18n.En ? " pts" : " điểm");
        }
        static string NewsLine()
        {
            string t = Net.NewsText; double mu = Net.EventMult; var parts = new List<string>();
            if (mu > 1) parts.Add((I18n.En ? "EVENT: bananas x" : "SỰ KIỆN: chuối x") + mu.ToString("0.#"));
            if (!string.IsNullOrEmpty(t)) parts.Add(Esc(t));
            return string.Join("  ·  ", parts);
        }
        void CreateModal()
        {
            Modal(p =>
            {
                var h = HeadTxt(p, L("Tạo phòng riêng", "Create private room"), 30, Theme.Gold, TextAnchor.MiddleLeft); LE(h, -1, 44);
                Note(p, L("Đặt mật khẩu nếu chỉ muốn người quen vào. Bạn bè bạn mời thì vào thẳng, không cần mật khẩu. Để trống là ai có mã cũng vào được.", "Set a password to keep strangers out. Friends you invite skip it. Leave empty and anyone with the code can join."), 16, null, 66);
                var f = Field(p, L("Mật khẩu (không bắt buộc)", "Password (optional)"), -1, 52, false, 12);
                var r = Row(p, 56); var sp = New("sp", r); LE(sp, -1, -1, 1);
                Btn(r, "Huỷ", CloseModal, "sec", 20, 150, 52);
                Btn(r, L("Tạo phòng", "Create"), () => { var o = new JObj(); if (f.text.Trim().Length > 0) o["pass"] = f.text.Trim(); Net.Req("room.create", o, _ => CloseModal(), e => Msg(oMsg, e, true)); }, "main", 20, 200, 52);
            });
        }
        void PassModal(string code, string why)
        {
            Modal(p =>
            {
                var h = HeadTxt(p, L("Phòng " + code, "Room " + code), 30, Theme.Gold, TextAnchor.MiddleLeft); LE(h, -1, 44);
                Note(p, why == "Sai mật khẩu phòng." ? L("Sai mật khẩu, hãy thử lại.", "Wrong password, try again.") : L("Phòng này có mật khẩu. Hỏi chủ phòng, hoặc nhờ họ mời bạn.", "This room has a password. Ask the host, or ask them to invite you."), 16, null, 44);
                var f = Field(p, L("Mật khẩu phòng", "Room password"), -1, 52, false, 12);
                var r = Row(p, 56); var sp = New("sp", r); LE(sp, -1, -1, 1);
                Btn(r, "Huỷ", CloseModal, "sec", 20, 150, 52);
                Btn(r, "Vào phòng", () => JoinRoom("room.join", code, f.text.Trim()), "main", 20, 200, 52);
            });
        }
        string lbTab = "catches"; JObj lbData;
        void LeaderModal()
        {
            Net.Req("lb.week", null, r => { lbData = r; RenderLeader(); }, e => Msg(oMsg, e, true));
        }
        void RenderLeader()
        {
            if (lbData == null) return;
            Modal(p =>
            {
                var h = HeadTxt(p, L("Bảng xếp hạng", "Leaderboards"), 32, Theme.Gold, TextAnchor.MiddleLeft); LE(h, -1, 46);
                var me = lbData.GetValueOrDefault("me") as JObj;
                Note(p, L("Tuần " + Json.S(lbData.GetValueOrDefault("week")) + " · Mùa " + Json.I(lbData.GetValueOrDefault("season")) + " · Bạn:", "Week " + Json.S(lbData.GetValueOrDefault("week")) + " · Season " + Json.I(lbData.GetValueOrDefault("season")) + " · You:") + RankLine(me), 17, null, 30);
                var tabs = Row(p, 48);
                foreach (var (id, vi, en) in new[] { ("catches", "Bắt khỉ tuần này", "Catches this week"), ("rescues", "Cứu bạn tuần này", "Rescues this week"), ("rp", "Điểm hạng mùa", "Season points") })
                { string k = id; var b = Btn(tabs, L(vi, en), () => { lbTab = k; RenderLeader(); }, "opt", 16, 166, 46, false); SetOn(b, lbTab == k); }
                var list = Json.A(lbData.GetValueOrDefault(lbTab)) ?? new List<object>();
                if (list.Count == 0) Note(p, L("Chưa có ai. Chơi ở phòng công khai để lên bảng.", "Nobody yet. Play public rooms to get on the board."), 17, null, 34);
                int i = 0;
                foreach (var x in list)
                {
                    if (!(x is JObj e)) continue; i++;
                    var r = Img(p, i == 1 ? new Color(0.55f, 0.42f, 0.08f, 0.45f) : Theme.Card2, RoundS, "e"); HList(r, 8, 6); LE(r, -1, 40);
                    var n = Txt(r.transform, i + ".", 20, i <= 3 ? Theme.Gold : Theme.Mut, TextAnchor.MiddleLeft, true, "i", false); LE(n, 44, 34);
                    var t = Txt(r.transform, Esc(Json.S(e.GetValueOrDefault("name"))), 19, Theme.Ink, TextAnchor.MiddleLeft, true, "n", false); LE(t, -1, 34, 1);
                    long v = (long)Json.Num(e.GetValueOrDefault("n"));
                    string vt = lbTab == "rp" ? "<color=" + TierColor(Ranks.Id(v)) + ">" + TierName(Ranks.Id(v)) + "</color> " + v : v.ToString();
                    var vv = Txt(r.transform, vt, 19, Theme.Gold, TextAnchor.MiddleRight, true, "v", false); LE(vv, 170, 34);
                }
                Note(p, L("Thắng +20 điểm, thua −12, cứu bạn hoặc bắt khỉ được thêm tới +8. Hết mùa nhận lông thưởng theo hạng cao nhất đã đạt (Bạc, Vàng, Kim cương).", "Win +20, loss −12, up to +8 more for rescues or catches. At season end you get a reward fur for the highest rank you reached (Silver, Gold, Diamond)."), 15, null, 48);
                var cl = Row(p, 56); var sp = New("sp", cl); LE(sp, -1, -1, 1); Btn(cl, "Đóng", CloseModal, "sec", 20, 160, 52);
            });
        }
        public void LeaveRoomNow() { if (room == null) return; room = null; chatLog.Clear(); Net.Req("room.leave", null, null); }

        // ---------------- phòng chờ online
        Text rCode, rState, rMsg; RectTransform rPlayers, rModes, rRules, rChat, rQuick, rInv; InputField roomPass; readonly List<(Button b, string k, object v)> rRuleBtn = new List<(Button, string, object)>(); InputField rChatIn; Button rStart; readonly Dictionary<string, Button> rModeBtn = new Dictionary<string, Button>();
        void BuildRoom()
        {
            var s = Scr("room", true, 1820, 960);
            var left = Panel(s, "left"); At(left.rectTransform, 0.5f, 0.5f, 520, 940, -640, 0); VList(left, 8, 22);
            var cRow = Row(left.transform, 46);
            rCode = Txt(cRow, "", 30, Theme.Gold, TextAnchor.MiddleLeft, true, "code", false); LE(rCode, -1, 42, 1);
            Btn(cRow, "Sao chép mã", () => { string c = room != null ? Json.S(room.GetValueOrDefault("code")) : null; if (c == null) return; GUIUtility.systemCopyBuffer = c; Msg(rMsg, L("Đã chép mã " + c + ". Gửi cho bạn để vào cùng phòng.", "Copied code " + c + ". Send it to a friend to join.")); }, "sec", 17, 170, 42, false);
            rState = Note(left.transform, "", 18, null, 28);
            var pv = New("pv", left.transform); LE(pv, -1, -1, -1, 1);
            rPlayers = Scroll(pv, out _); Fill((RectTransform)rPlayers.parent); VList(rPlayers, 4); Fit(rPlayers);

            var mid = Panel(s, "mid"); At(mid.rectTransform, 0.5f, 0.5f, 700, 940, -10, 0); VList(mid, 12, 24);
            H2(mid.transform, I18n.En ? "Vote for the mode" : "Bỏ phiếu chọn chế độ", 30);
            rModes = New("modes", mid.transform); VList(rModes, 8); LE(rModes, -1, 260);
            foreach (var m in Catalog.Modes)
            {
                string id = m.id;
                var b = Btn(rModes, "", () => Net.Req("room.vote", new JObj { ["mode"] = id }, null, e => Msg(rMsg, e, true)), "opt", 22, -1, 80, false);
                var lab = Label(b); lab.alignment = TextAnchor.MiddleLeft; lab.rectTransform.offsetMin = new Vector2(120, 4);
                var ic = ModeIcon(id); if (ic) { var im = Img(b.transform, Color.white, ic, "ic"); im.preserveAspect = true; At(im.rectTransform, 0, 0.5f, 90, 90, 14, 0); }
                rModeBtn[id] = b;
            }
            // bản 14: luật của chủ phòng riêng
            rRules = New("rules", mid.transform); VList(rRules, 6); LE(rRules, -1, 214); rRuleBtn.Clear();
            void RuleRow(string vi, string en, string key, (string vi, string en, object v)[] opts)
            {
                var row = Row(rRules, 46, 6); var lb = Txt(row, L(vi, en), 19, Theme.Mut, TextAnchor.MiddleLeft, true, "l", false); LE(lb, 120, 40);
                foreach (var o in opts) { var ov = o.v; var b = Btn(row, L(o.vi, o.en), () => SetRule(key, ov), "opt", 18, 128, 44, false); rRuleBtn.Add((b, key, ov)); }
            }
            RuleRow("Thời gian", "Time", "time", new (string, string, object)[] { ("Mặc định", "Default", 0), ("3 phút", "3 min", 180), ("5 phút", "5 min", 300), ("7 phút", "7 min", 420) });
            RuleRow("Bản đồ", "Map", "map", new (string, string, object)[] { ("Tự chọn", "Auto", ""), ("Tầng 0", "Level 0", "tam"), ("Tầng 0 nhỏ", "Small", "nho"), ("Kho tối", "Warehouse", "kho") });
            RuleRow("Số quái", "Monsters", "monsters", new (string, string, object)[] { ("1 quái", "1", 1), ("2 quái", "2", 2) });
            var pr = Row(rRules, 46, 6); var pl0 = Txt(pr, L("Mật khẩu", "Password"), 17, Theme.Mut, TextAnchor.MiddleLeft, true, "l", false); LE(pl0, 120, 40);
            roomPass = Field(pr, L("để trống = không khoá", "empty = open"), 300, 44, false, 12);
            Btn(pr, L("Đặt", "Set"), () => SetRule("pass", roomPass.text.Trim()), "sec", 16, 110, 42, false);
            Txt(mid.transform, "Người chơi trong phòng", 1, Color.clear); // giữ chỗ dịch
            RoleRowRoom(mid.transform); // bản 16: chọn vai (để chơi thử)
            rInv = New("inv", mid.transform); HList(rInv, 8, 0, TextAnchor.MiddleLeft); LE(rInv, -1, 48);
            rMsg = Note(mid.transform, "", 18, null, 30);
            var br = Row(mid.transform, 60);
            Btn(br, "Rời phòng", () => { LeaveRoomNow(); OpenHub(); }, "sec", 20, 220, 56);
            var sp = New("sp", br); LE(sp, -1, -1, 1);
            rStart = Btn(br, "Bắt đầu", () => Net.Req("room.start", null, null, e => Msg(rMsg, e, true)), "main", 22, 240, 56);

            var right = Panel(s, "right"); At(right.rectTransform, 0.5f, 0.5f, 520, 940, 630, 0); VList(right, 8, 20);
            H2(right.transform, "Chat", 28);
            var cv = New("cv", right.transform); LE(cv, -1, -1, -1, 1);
            rChat = Scroll(cv, out _); Fill((RectTransform)rChat.parent); VList(rChat, 2); Fit(rChat);
            rQuick = New("quick", right.transform); var gl = rQuick.gameObject.AddComponent<GridLayoutGroup>(); gl.cellSize = new Vector2(152, 40); gl.spacing = new Vector2(6, 6); LE(rQuick, -1, 230);
            for (int i = 0; i < Proto.QUICK.Length; i++) { int k = i; Btn(rQuick, Proto.QUICK[i], () => SendQuick(k), "sec", 15, -1, 40); }
            var ci = Row(right.transform, 48);
            rChatIn = Field(ci, I18n.En ? "Type a message…" : "Nhập tin nhắn…", 340, 46, false, 200);
            rChatIn.onEndEdit.AddListener(_ => { if (Platform.Touch || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter)) { SendChatText(rChatIn); rChatIn.ActivateInputField(); } });
            Btn(ci, "Gửi", () => SendChatText(rChatIn), "main", 18, 100, 46);
        }
        public void ShowRoom() { Show("room"); PaintRole(); }
        public void RenderRoom()
        {
            if (!rCode || room == null) return;
            string code = Json.S(room.GetValueOrDefault("code")); bool priv = Json.B(room.GetValueOrDefault("priv")); long host = (long)Json.Num(room.GetValueOrDefault("host"));
            string st = Json.S(room.GetValueOrDefault("state")); var cnt = room.GetValueOrDefault("count");
            rCode.text = (I18n.En ? "Room " : "Phòng ") + code + (priv ? (I18n.En ? " · private" : " · riêng") : "") + (Json.B(room.GetValueOrDefault("locked")) ? (I18n.En ? " · locked" : " · có khoá") : "");
            // bản 14: luật phòng riêng (chủ phòng đổi, người khác chỉ xem)
            Show(rRules, priv);
            if (priv && room.GetValueOrDefault("rules") is JObj ru)
                foreach (var (b, k, v) in rRuleBtn)
                {
                    object cur = ru.GetValueOrDefault(k); bool isOn = v is string sv ? (Json.S(cur) ?? "") == sv : Json.I(cur) == (int)v;
                    SetOn(b, isOn); b.interactable = host == Net.MyId && st == "lobby";
                }
            if (roomPass) roomPass.transform.parent.gameObject.SetActive(priv && host == Net.MyId);
            var pl = Json.A(room.GetValueOrDefault("players")) ?? new List<object>();
            rState.text = st == "playing" ? T("Ván đang chơi") : Json.IsNum(cnt) ? (I18n.En ? "Starting in " : "Bắt đầu sau ") + Json.I(cnt) + "s · " + pl.Count + "/" + Proto.ROOM_MAX
                : (host == Net.MyId ? T("Bấm Bắt đầu khi đủ người") : T("Đợi chủ phòng bắt đầu")) + " · " + pl.Count + "/" + Proto.ROOM_MAX;
            Show(rStart, priv && host == Net.MyId && st == "lobby");
            // bản 14: phòng công khai luôn chơi chế độ chính Sống sót; phòng riêng thì chủ phòng chọn chế độ
            Show(rModes, priv); foreach (var kv in rModeBtn) kv.Value.interactable = host == Net.MyId;
            var votes = new Dictionary<string, int>(); string myVote = null;
            Clear(rPlayers);
            foreach (var o in pl)
            {
                var p = o as JObj; if (p == null) continue; long id = Id(p); string name = Json.S(p.GetValueOrDefault("name")), v = Json.S(p.GetValueOrDefault("vote"));
                if (v != null) { votes.TryGetValue(v, out int n); votes[v] = n + 1; } if (id == Net.MyId) myVote = v;
                var r = Img(rPlayers, id == Net.MyId ? new Color(0.7f, 0.08f, 0.1f, 0.3f) : Theme.Card2, RoundS, "p"); HList(r, 6, 6); LE(r, -1, 48);
                string ttl = Json.S(p.GetValueOrDefault("title"));
                string tag = (id == host ? "★ " : "") + name + (ttl != null ? "  <size=14><color=#e8b84a>« " + ttl + " »</color></size>" : "") + (VoiceSpeaking(id) ? "  🔊" : "") + (mutes.Contains(id) ? (I18n.En ? "  (muted)" : "  (đã tắt tiếng)") : "");
                var t = Txt(r.transform, tag, 18, id == Net.MyId ? Theme.Gold : Theme.Ink, TextAnchor.MiddleLeft, true, "n", false); LE(t, -1, 38, 1);
                if (v != null) { var vt = Txt(r.transform, T(Catalog.Mode(v).name), 14, Theme.Mut, TextAnchor.MiddleRight, false, "v", false); LE(vt, 90, 38); }
                if (id != Net.MyId) Btn(r.transform, "⋯", () => PersonMenu(id, name), "sec", 18, 44, 36, false);
            }
            foreach (var m in Catalog.Modes)
            {
                if (!rModeBtn.TryGetValue(m.id, out var b)) continue; votes.TryGetValue(m.id, out int n);
                Label(b).text = "<b>" + T(m.name) + "</b>" + (n > 0 ? "   <color=#ffd23a>" + (I18n.En ? "host's pick" : "chủ phòng chọn") + "</color>" : "") + "\n<size=15><color=#a59a86>" + T(m.desc) + "</color></size>";
                SetOn(b, myVote == m.id);
            }
            // mời bạn đang online
            Clear(rInv);
            var on = friends.FindAll(f => Json.S(f.GetValueOrDefault("state")) == "ok" && Json.B(f.GetValueOrDefault("online")));
            var il = Txt(rInv, "Mời bạn", 17, Theme.Mut, TextAnchor.MiddleLeft, true); LE(il, 110, 44);
            if (on.Count == 0) { var n0 = Txt(rInv, "Chưa có bạn bè online", 16, Theme.Mut, TextAnchor.MiddleLeft); LE(n0, 300, 44); }
            foreach (var f in on.GetRange(0, Mathf.Min(3, on.Count))) { long fid = Id(f); Btn(rInv, Json.S(f.GetValueOrDefault("name")), () => Invite(fid), "sec", 15, 130, 42, false); }
            Btn(rInv, on.Count > 3 ? L("Tất cả (" + on.Count + ")", "All (" + on.Count + ")") : L("Mời bạn bè", "Invite friends"), InviteModal, "main", 15, 150, 42, false);
            bool adult = Net.Adult; Show(rChatIn.transform.parent, adult);
        }
        void SetRule(string key, object v)
        {
            var ru = room?.GetValueOrDefault("rules") as JObj; if (ru == null) return;
            var o = new JObj { ["time"] = ru.GetValueOrDefault("time"), ["map"] = ru.GetValueOrDefault("map"), ["monsters"] = ru.GetValueOrDefault("monsters") };
            if (key == "pass") o["pass"] = v; else o[key] = v is int iv ? (double)iv : v;
            Net.Req("room.rules", o, _ => { if (key == "pass") Msg(rMsg, (string)v == "" ? L("Đã bỏ mật khẩu phòng.", "Password removed.") : L("Đã đặt mật khẩu phòng.", "Password set.")); }, e => Msg(rMsg, e, true));
        }
        public static bool VoiceSpeaking(long id) => Voice.Speaking(id);
        void Invite(long fid) => Net.Req("room.invite", new JObj { ["to"] = fid }, _ => Msg(rMsg, "Đã gửi lời mời."), e => Msg(rMsg, e, true));
        // danh sách đầy đủ: mọi bạn bè đang online + mã phòng để gửi cho người chưa kết bạn
        void InviteModal()
        {
            Modal(p =>
            {
                var h = HeadTxt(p, L("Mời bạn vào phòng", "Invite to room"), 30, Theme.Gold, TextAnchor.MiddleLeft); LE(h, -1, 44);
                string code = room != null ? Json.S(room.GetValueOrDefault("code")) : "";
                var cr = Row(p, 52);
                var ct = StatNum(cr, Theme.Gold, 40); ct.GetComponent<CountUp>().enabled = false; ct.text = code; ct.alignment = TextAnchor.MiddleLeft; LE(ct, -1, 50, 1);
                Btn(cr, "Sao chép mã", () => { GUIUtility.systemCopyBuffer = code; Msg(rMsg, L("Đã chép mã " + code + ".", "Copied " + code + ".")); }, "sec", 18, 180, 48, false);
                Note(p, "Người chưa là bạn bè: gửi mã này, họ nhập ở ô Mã phòng rồi bấm Vào phòng.", 16, null, 44);
                var on = friends.FindAll(f => Json.S(f.GetValueOrDefault("state")) == "ok" && Json.B(f.GetValueOrDefault("online")));
                if (on.Count == 0) Note(p, "Chưa có bạn bè nào online.", 17, null, 30);
                var sv = New("sv", p); LE(sv, -1, Mathf.Min(6, Mathf.Max(1, on.Count)) * 54);
                var list = Scroll(sv, out _); Fill((RectTransform)list.parent); VList(list, 6, 2); Fit(list);
                foreach (var f in on)
                {
                    long fid = Id(f); var r = Img(list, Theme.Card2, RoundS, "f"); HList(r, 6, 6); LE(r, -1, 48);
                    var t = Txt(r.transform, Json.S(f.GetValueOrDefault("name")), 19, Theme.Ink, TextAnchor.MiddleLeft, true, "n", false); LE(t, -1, 38, 1);
                    Button b = null; b = Btn(r.transform, "Mời", () => { Invite(fid); if (b) { Label(b).text = T("Đã mời"); b.interactable = false; } }, "main", 17, 120, 38, false);
                }
                var cl = Row(p, 56); var sp = New("sp", cl); LE(sp, -1, -1, 1); Btn(cl, "Đóng", CloseModal, "sec", 20, 160, 52);
            });
        }

        // ---------------- người khác: kết bạn, tắt tiếng, chặn, báo cáo
        RectTransform modal;
        void Modal(System.Action<RectTransform> build, float w = 640)
        {
            if (modal) Object.Destroy(modal.gameObject);
            modal = Fill(New("modal", root)); var d = Img(modal, new Color(0, 0, 0, 0.6f), null, "dim", true); Fill(d.rectTransform);
            var b = d.gameObject.AddComponent<Button>(); b.transition = Selectable.Transition.None; b.onClick.AddListener(CloseModal);
            var p = Panel(modal, "box"); At(p.rectTransform, 0.5f, 0.5f, w, 10); VList(p, 12, 28); Fit(p);
            if (Platform.Mobile) p.transform.localScale = new Vector3(1.15f, 1.15f, 1); // bản 16: điện thoại chữ to hơn
            build((RectTransform)p.transform);
            if (R.state == GameRunner.St.Play) Controls.Lock(false);
        }
        public bool CloseModalIfOpen() { if (!modal) return false; CloseModal(); return true; }
        public void CloseModal() { if (modal) Object.Destroy(modal.gameObject); modal = null; }
        void PersonMenu(long id, string name)
        {
            Modal(p =>
            {
                H2(p, name, 30);
                bool fr = friends.Exists(f => Id(f) == id);
                if (!fr) Btn(p, "Kết bạn", () => { CloseModal(); Net.Req("friend.add", new JObj { ["id"] = id }, r => { TakeFriends(r); Toast(T(Json.S(r.GetValueOrDefault("note")) ?? "Đã gửi lời mời kết bạn.")); }, e => Toast(T(e))); }, "sec", 20, -1, 52);
                Btn(p, mutes.Contains(id) ? "Bật tiếng (chat và voice)" : "Tắt tiếng (chat và voice)", () => { CloseModal(); ToggleMute(id); }, "sec", 20, -1, 52);
                Btn(p, "Chặn người này", () => { CloseModal(); Net.Req("block", new JObj { ["id"] = id }, r => { TakeFriends(r); Toast(T("Đã chặn") + " " + name); }, e => Toast(T(e))); }, "sec", 20, -1, 52);
                Btn(p, "Báo cáo", () => ReportMenu(id, name), "red", 20, -1, 52);
                Btn(p, "Đóng", CloseModal, "sec", 18, -1, 46);
            });
        }
        void ReportMenu(long id, string name)
        {
            string[] rs = { "chat", "Tin nhắn xúc phạm hoặc quấy rối", "voice", "Nói xúc phạm qua voice", "name", "Tên không phù hợp", "avatar", "Ảnh đại diện không phù hợp", "cheat", "Gian lận", "other", "Lý do khác" };
            Modal(p =>
            {
                H2(p, T("Báo cáo") + " " + name, 28);
                Note(p, "Máy chủ lưu kèm vài tin nhắn gần đây giữa hai bạn để người quản lý xem lại.", 16, null, 46);
                for (int i = 0; i < rs.Length; i += 2) { string why = rs[i]; Btn(p, rs[i + 1], () => { CloseModal(); Net.Req("report", new JObj { ["id"] = id, ["reason"] = why }, r => Toast(T(Json.S(r.GetValueOrDefault("note")) ?? "Đã gửi báo cáo. Cảm ơn bạn.")), e => Toast(T(e))); }, "sec", 18, -1, 46); }
                Btn(p, "Huỷ", CloseModal, "sec", 18, -1, 44);
            });
        }
        void ToggleMute(long id)
        {
            if (!mutes.Remove(id)) mutes.Add(id);
            R.PushSaveSoon(); RenderRoom();
        }

        // ---------------- chat
        void SendQuick(int i) { Net.Req("chat", new JObj { ["quick"] = i }, null, e => ChatLine(new JObj { ["sys"] = true, ["text"] = e })); }
        void SendChatText(InputField f)
        {
            var t = f.text.Trim(); f.text = ""; if (t.Length == 0) return;
            Net.Req("chat", new JObj { ["text"] = t }, null, e => ChatLine(new JObj { ["sys"] = true, ["text"] = e }));
        }
        public void ChatLine(JObj m)
        {
            if (!Json.B(m.GetValueOrDefault("sys")) && mutes.Contains((long)Json.Num(m.GetValueOrDefault("from")))) return;
            m["at"] = (double)Time.unscaledTime;
            chatLog.Add(m); if (chatLog.Count > 80) chatLog.RemoveAt(0);
            RenderChat();
        }
        static string ChatText(JObj m)
        {
            string text = Json.S(m.GetValueOrDefault("text")) ?? "";
            if (Json.IsInt(m.GetValueOrDefault("qi"))) { int qi = Json.I(m["qi"]); if (qi >= 0 && qi < Proto.QUICK.Length) text = I18n.En ? Proto.QUICK_EN[qi] : Proto.QUICK[qi]; }
            if (Json.B(m.GetValueOrDefault("sys"))) return "<color=#a59a86><i>" + Esc(T(text)) + "</i></color>";
            string who = Esc(Json.S(m.GetValueOrDefault("name")));
            return (Json.B(m.GetValueOrDefault("ghost")) ? "<color=#8a8a8a>👻 " : "<color=#ffd23a>") + who + ":</color> " + Esc(text);
        }
        void RenderChat()
        {
            if (rChat && cur == "room")
            {
                Clear(rChat);
                int a = Mathf.Max(0, chatLog.Count - 40);
                for (int i = a; i < chatLog.Count; i++) { var t = Txt(rChat, ChatText(chatLog[i]), 17, Theme.Ink, TextAnchor.UpperLeft, false, "l", false); LE(t, -1, -1); }
            }
            RenderChatOverlay();
        }

        // chat trong ván: góc dưới trái; T để mở (chuột được thả ra để bấm câu chat nhanh)
        RectTransform gChat, gLines, gBar; InputField gIn; Text gVoice;
        void BuildChatOverlay()
        {
            gChat = New("gchat", root); At(gChat, 0, 0, 640, 420, 24, 150); VList(gChat, 4, 0, TextAnchor.LowerLeft);
            gLines = New("lines", gChat); VList(gLines, 2, 0, TextAnchor.LowerLeft); LE(gLines, -1, -1, -1, 1);
            gBar = (RectTransform)Panel(gChat, "bar", Theme.Glass, false).transform; VList(gBar, 6, 10); LE(gBar, -1, -1);
            var q = New("q", gBar); var gl = q.gameObject.AddComponent<GridLayoutGroup>(); gl.cellSize = new Vector2(150, 38); gl.spacing = new Vector2(6, 6); LE(q, -1, 132);
            for (int i = 0; i < Proto.QUICK.Length; i++) { int k = i; Btn(q, Proto.QUICK[i], () => { SendQuick(k); CloseChat(); }, "sec", 15, -1, 38); }
            gIn = Field(gBar, Platform.Touch ? (I18n.En ? "Type a message, then tap Send" : "Nhập tin nhắn rồi bấm Gửi") : I18n.En ? "Type a message, Enter to send" : "Nhập tin nhắn, Enter để gửi", -1, 46, false, 200);
            gIn.onEndEdit.AddListener(_ => { if (Platform.Touch || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter)) { SendChatText(gIn); CloseChat(); } });
            gVoice = Txt(root, "", 20, Theme.Gold, TextAnchor.LowerRight, true, "voice", false); At(gVoice.rectTransform, 1, 0, 500, 200, -30, 170); Outline(gVoice, 2);
            Show(gBar, false); Show(gChat, false);
        }
        public void OpenChat()
        {
            if (room == null) return;
            chatOpen = true; Show(gBar, true); Show(gIn, Net.Adult); Controls.Lock(false); Controls.ClearPend(); RenderChatOverlay();
            if (Net.Adult) { gIn.text = ""; gIn.ActivateInputField(); }
        }
        public void CloseChat()
        {
            if (!chatOpen) return; chatOpen = false; Show(gBar, false);
            if (gIn) gIn.DeactivateInputField();
            if (R.state == GameRunner.St.Play && modal == null) Controls.Lock(true);
            RenderChatOverlay();
        }
        void RenderChatOverlay()
        {
            if (!gLines) return;
            bool inGame = R.online && (R.state == GameRunner.St.Play || R.state == GameRunner.St.Pause || R.state == GameRunner.St.End);
            Show(gChat, inGame && cur != "room");
            if (!inGame) return;
            Clear(gLines);
            float now = Time.unscaledTime; int shown = 0;
            for (int i = chatLog.Count - 1; i >= 0 && shown < 7; i--)
            {
                var m = chatLog[i]; if (!chatOpen && now - Json.F(m.GetValueOrDefault("at")) > 12) break;
                var t = Txt(gLines, ChatText(m), 18, Theme.Ink, TextAnchor.LowerLeft, false, "l", false); LE(t, -1, -1); Outline(t, 1.5f); t.transform.SetAsFirstSibling(); shown++;
            }
        }
        float chatT, voiceT; readonly System.Text.StringBuilder voiceSb = new System.Text.StringBuilder();
        public void TickOnline(float dt)
        {
            chatT -= dt; if (chatT <= 0) { chatT = 1; RenderChatOverlay(); if (cur == "room") RenderRoomVoice(); }
            voiceT -= dt;
            if (gVoice && voiceT <= 0)
            {
                voiceT = 0.15f; // ai đang nói: 6–7 lần mỗi giây là đủ, không dựng chuỗi mỗi khung
                var sb = voiceSb; sb.Clear();
                if (Voice.Talking) sb.Append(T("🎙 Bạn đang nói").Replace("🎙 ", "● ")).Append('\n');
                var players = room != null ? Json.A(room.GetValueOrDefault("players")) : null;
                if (players != null) foreach (var o in players) { var p = o as JObj; if (p != null && Voice.Speaking(Id(p))) sb.Append("♪ ").Append(Json.S(p.GetValueOrDefault("name"))).Append('\n'); }
                if (sb.Length != 0 || gVoice.text.Length != 0) Set(gVoice, sb.ToString());
            }
            TickToasts(dt);
        }
        string lastSpeak = "";
        void RenderRoomVoice() { var k = Voice.SpeakKey(); if (k != lastSpeak) { lastSpeak = k; RenderRoom(); } }

        // ---------------- thông báo nhỏ góc phải (có thể kèm nút)
        RectTransform toasts; readonly List<(RectTransform r, float until)> toastList = new List<(RectTransform, float)>();
        void BuildToasts() { toasts = New("toasts", root); At(toasts, 1, 1, 480, 600, -24, -120); VList(toasts, 8, 0, TextAnchor.UpperRight); toastList.Clear(); }
        public void Toast(string text, float sec = 7, string act = null, System.Action onAct = null)
        {
            if (!toasts) return;
            // tấm sắt "khung thông báo góc phải" của bạn (cắt 9 mảnh nên dài ngắn đều giữ góc đinh tán)
            var ns = UiArt.Get("role/notice.png");
            Image p = ns != null ? Img(toasts, Color.white, ns, "toast", true) : Panel(toasts, "toast", Theme.Card, true);
            if (ns != null) p.type = Image.Type.Sliced;
            VList(p, 6, 0); var vl = p.GetComponent<VerticalLayoutGroup>(); vl.padding = new RectOffset(30, 30, 20, 22); LE(p, -1, -1);
            var t = Txt(p.transform, text, 20, Cv.Hex(0xe6e1d3), TextAnchor.UpperLeft, false, "t", false); t.font = FHead; LE(t, -1, -1);
            var sh = t.gameObject.AddComponent<Shadow>(); sh.effectColor = new Color(0, 0, 0, 0.8f); sh.effectDistance = new Vector2(1.5f, -2);
            var rt = (RectTransform)p.transform;
            if (act != null) { var r = Row(p.transform, 42); Btn(r, act, () => { onAct?.Invoke(); Object.Destroy(rt.gameObject); }, "main", 16, 140, 40); Btn(r, "Đóng", () => Object.Destroy(rt.gameObject), "sec", 16, 110, 40); }
            toastList.Add((rt, Time.unscaledTime + sec));
            while (toastList.Count > 4) { if (toastList[0].r) Object.Destroy(toastList[0].r.gameObject); toastList.RemoveAt(0); }
        }
        void TickToasts(float dt)
        {
            for (int i = toastList.Count - 1; i >= 0; i--) if (!toastList[i].r || Time.unscaledTime > toastList[i].until) { if (toastList[i].r) Object.Destroy(toastList[i].r.gameObject); toastList.RemoveAt(i); }
        }

        // ---------------- tin từ máy chủ
        int roomSeen, roomSeenAtClose = -1;
        public void WireNet()
        {
            Net.onStatus = () => { RefreshAcct(); if (!Net.ready && !Net.connecting && (cur == "onl" || cur == "room")) Msg(cur == "onl" ? oMsg : rMsg, "Mất kết nối tới máy chủ, đang thử lại…", true); };
            Net.On("me", m =>
            {
                if (Net.user != null) Prefs.coins = (int)Json.Num(Net.user.GetValueOrDefault("coins")); // trước ApplySave: cấp tính từ số chuối này
                TakeWallet(Net.user);
                if (m.GetValueOrDefault("save") is JObj sv) R.ApplySave(sv);
                RenderHub(); if (cur == "shop") RenderShop(); if (cur == "topup") RenderTopup(); if (cur == "menu") RefreshMenu();
                // mất mạng rồi vào lại: đang dở ván thì máy chủ tự đưa vào lại phòng (gửi "room" và "init" trước câu trả lời hello);
                // không thấy "room" mới nghĩa là phòng đã mất
                if (Json.B(m.GetValueOrDefault("hello")) && room != null && roomSeen == roomSeenAtClose)
                {
                    room = null; chatLog.Clear();
                    if (R.online) { R.ToMenu(); Toast(T("Mất kết nối tới máy chủ.")); } else if (cur == "room") OpenHub();
                }
                if (Json.B(m.GetValueOrDefault("hello")) && Net.user == null && (cur == "onl" || cur == "room")) OpenAcct();
                if (Net.user != null && Net.NeedTerms && !R.online && cur != "terms" && cur != "load") ShowTerms(false);
            });
            Net.On("kicked", m => { room = null; Toast(T(Json.S(m.GetValueOrDefault("reason")) ?? "Bạn đã bị ngắt kết nối.")); if (R.online) R.ToMenu(); else if (cur == "onl" || cur == "room") OpenAcct(); });
            Net.On("closed", _ => roomSeenAtClose = roomSeen);
            Net.On("room", m =>
            {
                roomSeen++;
                bool first = room == null; room = m;
                if (first) chatLog.Clear();
                if (!R.online && cur != "end") ShowRoom();
                else RenderRoom();
            });
            Net.On("chat", ChatLine);
            Net.On("news", m => { RenderHub(); if (cur == "menu") RefreshMenu(); var nl = NewsLine(); if (nl.Length > 0) Toast(nl, 9); });
            // bản 12: đứng yên quá lâu trong ván
            Net.On("afkwarn", m => { if (R.online) Banner(I18n.En ? "MOVE! AFK in " + Json.I(m.GetValueOrDefault("sec")) + " s" : "CỬ ĐỘNG ĐI! Còn " + Json.I(m.GetValueOrDefault("sec")) + " giây là bị coi như treo máy", 4f); });
            Net.On("afk", _ => { if (!R.online) return; R.BackToRoom(); Toast(I18n.En ? "You were idle too long. A bot took your place." : "Bạn đứng yên quá lâu nên máy đã chơi thay. Bạn được đưa về phòng chờ.", 8); });
            Net.On("init", m => { CloseModal(); CloseChat(); R.StartOnline(m); });
            Net.On("s", m => R.OnSnap(m));
            Net.On("end", m => { lvBefore = Prefs.Lv; if (Net.user != null && Json.IsNum(m.GetValueOrDefault("coins"))) { Net.user["coins"] = m["coins"]; Prefs.coins = Json.I(m["coins"]); }
                if (Net.user != null && m.GetValueOrDefault("user") is JObj nu) foreach (var k in new[] { "games", "wins", "resc", "esc", "mg", "catch", "rp", "tier", "peak" }) if (nu.ContainsKey(k)) Net.user[k] = nu[k];
                R.OnEnd(m); });
            Net.On("friends", TakeFriends);
            WireNet15();
            Net.On("friendReq", m => { long id = (long)Json.Num(m.GetValueOrDefault("from")); Toast(Json.S(m.GetValueOrDefault("name")) + " " + T("muốn kết bạn với bạn") + ".", 10, "Đồng ý", () => Net.Req("friend.accept", new JObj { ["id"] = id }, TakeFriends)); });
            Net.On("invite", m => { var code = Json.S(m.GetValueOrDefault("code")); Toast(Json.S(m.GetValueOrDefault("name")) + (I18n.En ? " invites you to room " : " mời bạn vào phòng ") + code + ".", 15, "Vào", () => { if (!R.online) JoinRoom("room.join", code); }); });
            Net.On("dm", m =>
            {
                long from = (long)Json.Num(m.GetValueOrDefault("from")); string name = Json.S(m.GetValueOrDefault("name")), text = Json.S(m.GetValueOrDefault("text"));
                DmPush(from, false, text);
                if (dmWith == from && cur == "onl") RenderDm();
                else { dmUnread.Add(from); Toast(name + ": " + Esc(text), 6); RenderFriends(); }
            });
        }

        // ---------------- kết thúc ván online: máy chủ gửi kết quả và số chuối được cộng
        public bool endOnline;
        public void ShowEndOnline(JObj m)
        {
            endOnline = true; SetArtBtn(eMenu, eMenuL, "btn_menu", L("Rời phòng", "Leave room")); SetArtBtn(eAgain, eAgainL, "btn_again", L("Về phòng chờ", "Back to room"));
            bool won = Json.B(m.GetValueOrDefault("won"));
            EndTitle(won);
            eWhy.text = T((Json.S(m.GetValueOrDefault("why")) ?? "") + ".");
            var sm = Json.A(m.GetValueOrDefault("sum")); int[] sum = null;
            if (sm != null && sm.Count >= 5) { sum = new int[5]; for (int i = 0; i < 5; i++) sum[i] = Json.I(sm[i]); }
            EndSum(sum);
            bool acct = Net.user != null && Json.IsNum(m.GetValueOrDefault("coins"));
            if (acct) { EndLevel(lvBefore, Json.I(m["coins"])); if (Json.IsNum(m.GetValueOrDefault("bal"))) { Prefs.bal = (long)Json.Num(m["bal"]); Net.user["bal"] = m["bal"]; } } else Show(eLv, false);
            EndReward(Json.IsNum(m.GetValueOrDefault("earn")) ? Json.I(m["earn"]) : 0, Prefs.bal, acct);
            var lines = new List<string>(); foreach (var l in Json.A(m.GetValueOrDefault("lines")) ?? new List<object>()) if (l is string s) lines.Add(s);
            // bản 14: điểm hạng (chỉ phòng công khai)
            int rpd = Json.I(m.GetValueOrDefault("rpd"));
            if (rpd != 0 && Json.IsNum(m.GetValueOrDefault("rp"))) { long rp = (long)Json.Num(m["rp"]); lines.Add(L("Điểm hạng ", "Rank points ") + (rpd > 0 ? "+" : "−") + Mathf.Abs(rpd) + "  (" + TierName(Ranks.Id(rp)) + " " + rp + ")"); }
            EndLines(lines);
            Clear(eTable); TRow(null, null, true, false);
            foreach (var o in Json.A(m.GetValueOrDefault("table")) ?? new List<object>())
            {
                var r = o as JObj; if (r == null) continue; string cls = Json.S(r.GetValueOrDefault("cls"));
                Color rc = cls == "g" ? Theme.Green : cls == "y" ? Theme.Gold : Theme.Red;
                bool me = (long)Json.Num(r.GetValueOrDefault("uid")) == Net.MyId && Net.MyId > 0;
                TRow(new[] { Json.S(r.GetValueOrDefault("name")), T(Json.S(r.GetValueOrDefault("role"))), T(Json.S(r.GetValueOrDefault("res"))), Json.S(r.GetValueOrDefault("alive")) ?? "" }, rc, false, me);
            }
            RefreshWallet();
            Show("end");
        }
    }
}
