// Giao thức online (bản 1), dùng chung cho máy chủ .NET và máy người chơi Unity. Giống src/net/proto.js của bản web,
// nên máy chủ C# nói chuyện được với cả bản web cũ. Mọi thứ máy người chơi gửi lên đều qua các hàm làm sạch ở đây.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace TDM.Core
{
    public static class Proto
    {
        public const int PROTO = 19, TERMS_VER = 1, TICK = 60, SNAP_HZ = 20, INPUT_HZ = 30, ROOM_MAX = 12, MAX_CHAT = 200, MIN_AGE = 13, ADULT_AGE = 18;
        public const float VOICE_RANGE = 35;
        public static readonly string[] FUR_IDS = { "cocoa", "black", "honey", "ivory", "lagoon", "lost", "deadape", "gtag", "gtag_lava", "gtag_sky" };
        public static readonly string[] SKIN_IDS = { "maw", "hollow", "black", "umber", "sulfur", "ivory", "gaunt", "ogdus", "olddus", "crush", "grinner", "robot", "pickaxe", "mako" }; // bản 23: thêm Ma Đói (bản 22 quên, mặc vào bị trả về Mõm Quỷ)
        public static readonly string[] WEAP_IDS = { "saw", "cleaver", "axe", "hammer", "crescent", "thornbat", "auger", "wrench", "valve", "spade", "cutters", "tripbox", "none" };
        public static readonly string[] FX_IDS = { "base", "ember", "frost", "toxic", "void", "gold" };
        public static readonly string[] MODE_IDS = { "song", "thoat", "vuot" };
        // câu chat nhanh: ai cũng dùng được, kể cả tài khoản dưới 18 tuổi
        public static readonly string[] QUICK = { "Chạy đi!", "Quái ở đây!", "Theo tôi!", "Cứu với!", "Cảm ơn!", "Hay lắm!", "GG", "Sửa trạm này đi!", "Cửa mở rồi!", "Xin lỗi!" };
        public static readonly string[] QUICK_EN = { "Run!", "Monster here!", "Follow me!", "Help!", "Thanks!", "Nice!", "GG", "Fix this station!", "Exit is open!", "Sorry!" };

        // ---------------- tuổi. dob: "YYYY-MM-DD". Trả về số tuổi, hoặc null nếu ngày không hợp lệ.
        static readonly Regex DobRe = new Regex(@"^(\d{4})-(\d{2})-(\d{2})$");
        public static int? AgeOf(string dob, DateTime? nowUtc = null)
        {
            var now = nowUtc ?? DateTime.UtcNow;
            var m = DobRe.Match(dob ?? ""); if (!m.Success) return null;
            int y = int.Parse(m.Groups[1].Value), mo = int.Parse(m.Groups[2].Value), d = int.Parse(m.Groups[3].Value);
            if (y < 1900 || mo < 1 || mo > 12 || d < 1 || d > DateTime.DaysInMonth(y, mo)) return null;
            var dt = new DateTime(y, mo, d, 0, 0, 0, DateTimeKind.Utc);
            if (dt > now) return null;
            int a = now.Year - y;
            if (now.Month < mo || (now.Month == mo && now.Day < d)) a--;
            return a;
        }
        public static string AgeGroup(int? a) => a == null ? null : a < MIN_AGE ? "child" : a < ADULT_AGE ? "teen" : "adult";

        // ---------------- kiểm tra chữ
        static readonly Regex UserRe = new Regex("^[a-z0-9_]{3,16}$");
        public static bool OkUsername(string s) => s != null && UserRe.IsMatch(s);
        public static bool OkPassword(object s) => s is string p && p.Length >= 8 && p.Length <= 128;
        // bản 15: email (không bắt buộc), chỉ dùng để lấy lại mật khẩu
        static readonly Regex EmailRe = new Regex(@"^[^@\s]{1,64}@[^@\s]{1,190}\.[^@\s.]{2,24}$");
        public static string CleanEmail(object o) { if (!(o is string s)) return null; s = s.Trim().ToLowerInvariant(); return s.Length <= 254 && EmailRe.IsMatch(s) ? s : null; }
        public static bool IsGuestName(string u) => u != null && u.StartsWith("khach_");
        static readonly Regex Ctrl = new Regex("[\u0000-\u001f\u007f-\u009f\u200b-\u200f\u202a-\u202e\u2060-\u206f]");
        static readonly Regex Spaces = new Regex(@"\s+");
        static readonly Regex NameRe = new Regex(@"^[\p{L}\p{M}\p{N} _.\-]+$");
        static string Nfc(string s) { try { return s.Normalize(NormalizationForm.FormC); } catch { return s; } }
        // tên hiển thị: 2-20 ký tự, chữ (cả tiếng Việt), số, khoảng trắng, _ - .
        public static string CleanName(object o)
        {
            if (!(o is string s)) return null;
            s = Spaces.Replace(Ctrl.Replace(Nfc(s), ""), " ").Trim();
            if (s.Length < 2 || s.Length > 20) return null;
            if (!NameRe.IsMatch(s)) return null;
            return MaskBad(s);
        }
        // lời nhắn chat: bỏ ký tự điều khiển, cắt 200 ký tự, che từ tục
        public static string CleanChat(object o)
        {
            if (!(o is string s)) return null;
            s = Spaces.Replace(Ctrl.Replace(Nfc(s), " "), " ").Trim();
            if (s.Length == 0) return null;
            return MaskBad(s.Length > MAX_CHAT ? s.Substring(0, MAX_CHAT) : s);
        }
        static readonly string[] BAD = { "đm", "dm", "đmm", "dmm", "vcl", "vkl", "vl", "cặc", "cac", "lồn", "lon", "buồi", "buoi", "đéo", "deo", "địt", "dit", "đĩ", "chó đẻ", "cho de", "óc chó", "oc cho", "fuck", "fucking", "shit", "bitch", "cunt", "dick", "pussy", "nigger", "nigga", "faggot", "retard" };
        static readonly Regex BadRe = new Regex(@"(^|[^\p{L}\p{N}])(" + string.Join("|", BAD.OrderByDescending(w => w.Length).Select(Regex.Escape)) + @")(?=$|[^\p{L}\p{N}])", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        public static string MaskBad(string s) => BadRe.Replace(s, m => m.Groups[1].Value + new string('*', m.Groups[2].Value.Length));

        // ---------------- phím bấm: thứ duy nhất máy chủ nhận để điều khiển nhân vật
        public class NetIn
        {
            public float x, z, lookYaw, lookP, kf, ks; public bool sprint, use, fp, hold;
            public bool jump, lunge, roar, drop, emote, grab, slash, fire, item, ping, skill, toss; public int mash, emo; public float[] aim;
        }
        static int Sgn(object v) { double d = Json.Num(v); return d > 0.5 ? 1 : d < -0.5 ? -1 : 0; }
        // Hướng đi tối đa dài 1, góc nhìn trong giới hạn, nút bấm chỉ đúng/sai. Hướng quay mặt máy chủ tự tính.
        public static NetIn SanitizeInput(object m)
        {
            float x = Json.F(Json.Get(m, "x")), z = Json.F(Json.Get(m, "z"));
            float L = MathF.Sqrt(x * x + z * z); if (L > 1) { x /= L; z /= L; }
            const float TAU = MathF.PI * 2;
            var ly = Json.Get(m, "ly");
            var o = new NetIn
            {
                x = x, z = z,
                lookYaw = Json.IsNum(ly) ? (float)(((Json.Num(ly) % TAU) + TAU) % TAU) : 0,
                lookP = Json.IsNum(Json.Get(m, "lp")) ? Math.Clamp(Json.F(Json.Get(m, "lp")), -1.45f, 1.45f) : 0,
                kf = Sgn(Json.Get(m, "kf")), ks = Sgn(Json.Get(m, "ks")),
                sprint = Json.B(Json.Get(m, "sp")), use = Json.B(Json.Get(m, "use")), fp = Json.B(Json.Get(m, "fp")), hold = Json.B(Json.Get(m, "ho")),
                jump = Json.B(Json.Get(m, "j")), lunge = Json.B(Json.Get(m, "lu")), roar = Json.B(Json.Get(m, "ro")), drop = Json.B(Json.Get(m, "dr")),
                emote = Json.B(Json.Get(m, "em")), grab = Json.B(Json.Get(m, "gr")), slash = Json.B(Json.Get(m, "sl")), fire = Json.B(Json.Get(m, "fi")),
                item = Json.B(Json.Get(m, "it")), ping = Json.B(Json.Get(m, "pg")), skill = Json.B(Json.Get(m, "sk")), toss = Json.B(Json.Get(m, "tq")), emo = Math.Max(0, Math.Min(9, Json.I(Json.Get(m, "eo")))),
                mash = Json.IsInt(Json.Get(m, "ma")) ? Math.Clamp(Json.I(Json.Get(m, "ma"), 0), 0, 10) : 0,
            };
            var aim = Json.A(Json.Get(m, "aim"));
            if (o.fire && aim != null && aim.Count == 3 && aim.All(Json.IsNum))
            {
                float a = Json.F(aim[0]), b = Json.F(aim[1]), c = Json.F(aim[2]), l = MathF.Sqrt(a * a + b * b + c * c);
                if (l > 0.01f) o.aim = new[] { a / l, b / l, c / l }; else o.fire = false;
            }
            else o.fire = false;
            return o;
        }
        // máy người chơi: phím của mình -> tin "in"
        public static JObj PackInput(Inp I, bool fp)
        {
            var o = new JObj("in");
            o["x"] = R3(I.x); o["z"] = R3(I.z); o["ly"] = R3(I.lookYaw ?? 0); o["lp"] = R3(I.lookP ?? 0);
            if (I.kf.HasValue && I.kf != 0) o["kf"] = (int)I.kf; if (I.ks.HasValue && I.ks != 0) o["ks"] = (int)I.ks;
            if (I.sprint) o["sp"] = 1; if (I.use) o["use"] = 1; if (fp) o["fp"] = 1; if (I.hold) o["ho"] = 1;
            if (I.jump) o["j"] = 1; if (I.lunge) o["lu"] = 1; if (I.roar) o["ro"] = 1; if (I.drop) o["dr"] = 1; if (I.emote) o["em"] = 1;
            if (I.grab) o["gr"] = 1; if (I.slash) o["sl"] = 1; if (I.mash > 0) o["ma"] = Math.Min(10, I.mash);
            if (I.item) o["it"] = 1; if (I.ping) o["pg"] = 1; if (I.skill) o["sk"] = 1; if (I.toss) o["tq"] = 1; if (I.emote && I.emoteId > 0) o["eo"] = I.emoteId;
            if (I.fire && I.aim.HasValue) { o["fi"] = 1; var a = I.aim.Value; o["aim"] = new object[] { R3(a.x), R3(a.y), R3(a.z) }; }
            return o;
        }

        // ---------------- dữ liệu lưu của người chơi (chỉ lưu trên máy chủ)
        public class SaveData
        {
            public string fur = "cocoa", skin = "maw", weap = "saw", fx = "base", lang = "vi", acc = "none", sling = "base"; public bool hat = true, scarf = true, inv, fp;
            public double vol = 0.8, mus = 0.5, sens = 1; public int qual = -1, fps = 0; public List<int> mutes = new List<int>();
            // bản 7: rung máy, độ nhạy xoay cảm ứng, vị trí/cỡ nút cảm ứng ("tên:x:y:cỡ;..."), đã xem hướng dẫn lần đầu
            public bool vib = true, tut, aim = true, gore = true, sfps; public double tsens = 1, hud = 1; // bản 24: sfps = hiện FPS và thời gian khung hình // bản 35: gore = giảm máu me, mặc định bật (máu trắng)
            public string lay = ""; // bản 23: hud = cỡ giao diện trong ván (0,7–1,3)
            public SaveData Clone() { var s = (SaveData)MemberwiseClone(); s.mutes = new List<int>(mutes); return s; }
            public JObj ToJ() => new JObj { ["fur"] = fur, ["skin"] = skin, ["weap"] = weap, ["fx"] = fx, ["hat"] = hat, ["scarf"] = scarf, ["acc"] = acc, ["sling"] = sling, ["vol"] = vol, ["mus"] = mus, ["sens"] = sens, ["inv"] = inv, ["qual"] = qual, ["fps"] = fps, ["fp"] = fp, ["lang"] = lang, ["mutes"] = mutes.ToList(), ["vib"] = vib, ["tut"] = tut, ["aim"] = aim, ["gore2"] = gore, ["tsens"] = tsens, ["hud"] = hud, ["lay"] = lay, ["sfps"] = sfps };
        }
        static readonly Regex LayRe = new Regex(@"^([a-z0-9_]{1,12}:-?\d{1,4}:-?\d{1,4}:\d{2,3};){0,40}$");
        static double Clamp(object v, double a, double b, double d) => Json.IsNum(v) ? Math.Min(b, Math.Max(a, Json.Num(v))) : d;
        static string Pick(object v, string[] list, string d) => v is string s && list.Contains(s) ? s : d;
        // bản 30: lông / thân quái / vũ khí / hiệu ứng nhận mọi món có trong danh mục (kể cả lông quà, lông thử thách và món thêm trong content.json).
        // Trước đây chỉ nhận danh sách cố định nên lông quà bị trả về Nâu ca cao mỗi lần đăng nhập. Món chưa sở hữu vẫn bị Shop.Lock trả về mặc định.
        // bản 35: "vũ khí+găng"; mỗi nửa phải có trong danh mục, mã cũ không có "+" vẫn nhận
        static string PickWeap(object v, string d) => v is string s && s.Length <= 40 && (Catalog.Has(Catalog.Weap, Catalog.WMain(s)) || WEAP_IDS.Contains(Catalog.WMain(s))) && Catalog.Has(Catalog.Glove, Catalog.WGlove(s)) ? Catalog.WJoin(Catalog.WMain(s), Catalog.WGlove(s)) : d;
        static string PickItem(object v, string[] list, Item[] cat, string d) => v is string s && (list.Contains(s) || Catalog.Has(cat, s)) ? s : d;
        // chỉ nhận các trường biết, đúng kiểu, đúng danh sách
        public static SaveData CleanSave(object o, SaveData b = null)
        {
            b = b ?? new SaveData();
            var s = new SaveData
            {
                fur = PickItem(Json.Get(o, "fur"), FUR_IDS, Catalog.Fur, b.fur), skin = PickItem(Json.Get(o, "skin"), SKIN_IDS, Catalog.Skin, b.skin), weap = PickWeap(Json.Get(o, "weap"), b.weap), fx = PickItem(Json.Get(o, "fx"), FX_IDS, Catalog.Fx, b.fx),
                hat = Json.Get(o, "hat") is bool h ? h : b.hat, scarf = Json.Get(o, "scarf") is bool sc ? sc : b.scarf,
                acc = Json.Get(o, "acc") is string accS ? AccSlots.Join(AccSlots.List(accS)) : b.acc, sling = PickItem(Json.Get(o, "sling"), new string[0], Catalog.Sling, b.sling),
                vol = Clamp(Json.Get(o, "vol"), 0, 1, b.vol), mus = Clamp(Json.Get(o, "mus"), 0, 1, b.mus), sens = Clamp(Json.Get(o, "sens"), 0.2, 3, b.sens),
                inv = Json.Get(o, "inv") is bool iv ? iv : b.inv,
                qual = Json.IsInt(Json.Get(o, "qual")) && Json.I(Json.Get(o, "qual"), -1) is int q && q >= -1 && q <= 3 ? q : b.qual,
                fps = Json.IsInt(Json.Get(o, "fps")) && Json.I(Json.Get(o, "fps"), 0) is int fp0 && (fp0 == 0 || fp0 == -1 || fp0 == 30 || fp0 == 60 || fp0 == 90 || fp0 == 120) ? fp0 : b.fps,
                fp = Json.Get(o, "fp") is bool f ? f : b.fp,
                lang = Json.Get(o, "lang") as string == "en" ? "en" : Json.Get(o, "lang") as string == "vi" ? "vi" : b.lang,
                vib = Json.Get(o, "vib") is bool vb ? vb : b.vib, aim = Json.Get(o, "aim") is bool am ? am : b.aim, gore = Json.Get(o, "gore2") is bool gr ? gr : b.gore, // bản 35: khoá mới để tài khoản cũ cũng về mặc định ít máu tut = Json.Get(o, "tut") is bool tu ? tu : b.tut, sfps = Json.Get(o, "sfps") is bool sf ? sf : b.sfps,
                tsens = Clamp(Json.Get(o, "tsens"), 0.3, 3, b.tsens), hud = Clamp(Json.Get(o, "hud"), 0.7, 1.3, b.hud),
                lay = Json.Get(o, "lay") is string ly && ly.Length <= 900 && LayRe.IsMatch(ly) ? ly : b.lay,
            };
            var mu = Json.A(Json.Get(o, "mutes"));
            s.mutes = mu != null ? mu.Where(x => Json.IsInt(x) && Json.Num(x) > 0 && Json.Num(x) < int.MaxValue).Select(x => Json.I(x)).Distinct().Take(200).ToList() : new List<int>(b.mutes);
            return s;
        }

        // ---------------- ảnh chụp trạng thái
        // cờ (bit) của mỗi nhân vật
        public const int F_ALIVE = 1, F_ESCAPED = 2, F_INFECTED = 4, F_CLIMBING = 8, F_GROUND = 16, F_GUN = 32, F_MONSTER = 64, F_HIDE = 128, F_FLIP = 256, F_EMOTE = 512, F_BOT = 1024, F_WALL = 2048, F_SPRINT = 4096, F_HAND2 = 8192, F_THROWN = 16384, F_SWING = 32768, F_TIRED = 65536; // bản 14: đang đu xà, đang mệt
        // thứ tự trường: id, flags, x, y, z, vx, vy, vz, yaw, gait, stride, grab, hold, wx, wz, armsLost, carry, stunT, landT, landV, lungeT, slashT, ripT, flipT, emoteT, invulnT, mantleT, attackCd, killK, killU, limb, fearT, spotT, dashT, roarT, workT,
        // bản 11-12: hideIn + 1 (tủ đang trốn), blindT, invisT, item (vật phẩm đang cầm)
        // grab/hold: id + 1 (0 là không có). Số 0 ở cuối mảng được cắt bớt.
        public static float R2(float v) => MathF.Round(v * 100) / 100;
        public static float R3(float v) => MathF.Round(v * 1000) / 1000;
        public static int Flags(Char c)
        {
            int f = 0;
            if (c.alive) f |= F_ALIVE; if (c.escaped) f |= F_ESCAPED; if (c.infected) f |= F_INFECTED; if (c.climbing) f |= F_CLIMBING; if (c.ground) f |= F_GROUND;
            if (c.gun != null) f |= F_GUN; if (c.monster) f |= F_MONSTER; if (c.bot) f |= F_BOT; if (c.hasWall) f |= F_WALL; if (c.inp != null && c.inp.sprint) f |= F_SPRINT;
            if (c.hand2) f |= F_HAND2; if (c.thrown) f |= F_THROWN; if (c.swing >= 0) f |= F_SWING; if (c.tired) f |= F_TIRED;
            if (c.card) f |= Proto26.F_CARD; // bản 26: đang cầm thẻ thang máy
            if (c.radio) f |= Proto26.F_RADIO; if (c.piggyBy != null || c.carried) f |= Proto26.F_CARRIED; if (c.piggy != null || c.carrying) f |= Proto26.F_CARRYING; if (c.ceilT > 0) f |= Proto26.F_CEIL; // bản 27
            return f;
        }
        static readonly float[] tmp = new float[46];
        public static void WriteChar(StringBuilder sb, Char c, bool hide)
        {
            int f = Flags(c);
            if (hide || !c.alive || c.escaped) { sb.Append('[').Append(c.id).Append(',').Append(hide ? f | F_HIDE : f).Append(']'); return; }
            var w = c.hasWall ? c.wallN : c.lastN;
            var a = tmp;
            a[0] = c.id; a[1] = f; a[2] = R2(c.pos.x); a[3] = R2(c.pos.y); a[4] = R2(c.pos.z); a[5] = R2(c.vel.x); a[6] = R2(c.vel.y); a[7] = R2(c.vel.z); a[8] = R2(c.yaw);
            a[9] = R3(c.gait); a[10] = R3(c.stride); a[11] = c.grabbedBy != null ? c.grabbedBy.id + 1 : 0; a[12] = c.holding != null ? c.holding.id + 1 : 0;
            a[13] = R2(w.x); a[14] = R2(w.z); a[15] = 2 - c.arms; a[16] = c.carry;
            a[17] = R2(c.stunT); a[18] = R2(c.landT); a[19] = R2(c.landV); a[20] = R2(c.lungeT); a[21] = R2(c.slashT); a[22] = R2(c.ripT); a[23] = R2(c.flipT); a[24] = R2(c.emoteT);
            a[25] = R2(c.invulnT); a[26] = R2(c.mantleT); a[27] = R2(c.attackCd); a[28] = c.killK; a[29] = c.killK != 0 && c.killD > 0 ? R2(1 - c.killT / c.killD) : 0; a[30] = c.limb;
            a[31] = R2(c.fearT); a[32] = R2(c.spotT); a[33] = R2(c.dashT); a[34] = R2(c.roarT); a[35] = R2(c.workT);
            a[36] = c.hideIn + 1; a[37] = R2(c.blindT); a[38] = R2(c.invisT); a[39] = c.item; a[40] = c.emoteId; a[41] = R2(c.senseT);
            a[42] = c.jail ? MathF.Max(0.01f, R2(c.jailT)) : 0; a[43] = c.turnT > 0 ? MathF.Max(0.01f, R2(c.turnT)) : 0; a[44] = c.gift + 1; a[45] = c.caught; // bản 49: trong lồng, đang hoá quái, đang mang quà, số lần bị bắt
            int n = a.Length; while (n > 2 && a[n - 1] == 0) n--;
            sb.Append('[');
            for (int i = 0; i < n; i++) { if (i > 0) sb.Append(','); Json.Num(sb, a[i]); }
            sb.Append(']');
        }
        public static void WriteMe(StringBuilder sb, Char c, float foe = -1)
        {
            sb.Append('[');
            Json.Num(sb, MathF.Round(c.stamina)); sb.Append(','); Json.Num(sb, R2(c.slashCd)); sb.Append(','); Json.Num(sb, R2(c.dashCd)); sb.Append(',');
            Json.Num(sb, R2(c.lungeCd)); sb.Append(','); Json.Num(sb, R2(c.roarCd)); sb.Append(',');
            sb.Append(c.gun != null ? c.gun.ammo : 0).Append(','); Json.Num(sb, R2(c.escapeBar)); sb.Append(','); Json.Num(sb, MathF.Round(foe));
            sb.Append(',').Append(c.item).Append(','); Json.Num(sb, R2(c.pingCd)); sb.Append(','); Json.Num(sb, R2(c.hideT));
            sb.Append(','); Json.Num(sb, R2(c.skillCd)); // bản 15: hồi kỹ năng quái
            sb.Append(',').Append(c.stones); // bản 44: số sỏi còn lại (Vượt nước)
            sb.Append(']');
        }
        // sự kiện: V3 -> {x,y,z,_v:1}; không gửi trường 'to'
        public static void WriteEvent(StringBuilder sb, Ev e)
        {
            sb.Append("{\"t\":"); Json.Q(sb, e.type);
            if (e.id >= 0) sb.Append(",\"id\":").Append(e.id);
            if (e.by >= 0) sb.Append(",\"by\":").Append(e.by);
            if (e.s != 0) sb.Append(",\"s\":").Append(e.s);
            void S(string k, string v) { if (v != null) { sb.Append(",\"").Append(k).Append("\":"); Json.Q(sb, v); } }
            void V(string k, V3? v) { if (v.HasValue) { var p = v.Value; sb.Append(",\"").Append(k).Append("\":{\"x\":"); Json.Num(sb, R3(p.x)); sb.Append(",\"y\":"); Json.Num(sb, R3(p.y)); sb.Append(",\"z\":"); Json.Num(sb, R3(p.z)); sb.Append(",\"_v\":1}"); } }
            S("text", e.text); S("cls", e.cls); S("n", e.n); S("side", e.side); S("win", e.win); S("why", e.why);
            V("p", e.p); V("dir", e.dir); V("right", e.right); V("a", e.a); V("b", e.b);
            if (e.hit) sb.Append(",\"hit\":true");
            if (e.idx != null) { sb.Append(",\"idx\":"); Json.W(sb, e.idx.Take(16)); }
            sb.Append('}');
        }
        public static Ev ReadEvent(object o)
        {
            var e = new Ev(Json.S(Json.Get(o, "t")) ?? "?");
            object g(string k) => Json.Get(o, k);
            e.id = Json.IsInt(g("id")) ? Json.I(g("id")) : -1; e.by = Json.IsInt(g("by")) ? Json.I(g("by")) : -1; e.s = Json.I(g("s"));
            e.text = Json.S(g("text")); e.cls = Json.S(g("cls")); e.n = Json.S(g("n")); e.side = Json.S(g("side")); e.win = Json.S(g("win")); e.why = Json.S(g("why"));
            e.p = Vec(g("p")); e.dir = Vec(g("dir")); e.right = Vec(g("right")); e.a = Vec(g("a")); e.b = Vec(g("b"));
            e.hit = g("hit") is bool h && h;
            var idx = Json.A(g("idx")); if (idx != null) e.idx = idx.Select(x => Json.I(x)).ToArray();
            return e;
        }
        public static V3? Vec(object o)
        {
            if (o is JObj d && Json.IsNum(Json.Get(d, "x"))) return new V3(Json.F(d["x"]), Json.F(Json.Get(d, "y")), Json.F(Json.Get(d, "z")));
            if (o is List<object> l && l.Count == 3) return new V3(Json.F(l[0]), Json.F(l[1]), Json.F(l[2]));
            return null;
        }
    }
}
