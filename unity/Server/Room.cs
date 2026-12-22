// Phòng chơi và ván online. Máy chủ chạy chính lõi luật chơi (thư mục Core, 60 bước mỗi giây) và chỉ nhận phím bấm từ người chơi.
using System.Text;
using TDM.Core;

namespace TDM.Server;

public class Member { public User user; public Conn conn; public string vote; public bool Dead => conn == null; }

public class Room
{
    // ---------------- bản đồ: mỗi ván cần một bản riêng (cổng thay đổi trong ván). Giữ lại vài bản để dùng lại.
    // bản 36: 5 map mới (MapData). Phòng riêng: chủ phòng chọn (rMap "" = ngẫu nhiên); phòng công khai và đấu tay đôi như dưới.
    static readonly Dictionary<string, Stack<World>> pools = new();
    static World TakeWorld(string id) { lock (pools) { if (pools.TryGetValue(id, out var p) && p.Count > 0) return p.Pop(); } return Game.SetupWorld(MapData.Build(id)); }
    static void GiveWorld(World w) { lock (pools) { if (!pools.TryGetValue(w.src.id, out var p)) pools[w.src.id] = p = new Stack<World>(); if (p.Count < 2) p.Push(w); } }
    public static void WarmWorlds() { foreach (var id in MapData.Shown) GiveWorld(TakeWorld(id)); }

    const int PLAYERS = 10; const string DIFF = "vua"; const float LOBBY_WAIT = 15, LOBBY_FAST = 5, END_WAIT = 9;
    const float SEE_NEAR = 18, SEE_FAR = 95, SEE_KEEP = 0.75f; // quái chỉ nhận vị trí khỉ nó có thể nhìn thấy
    const string CODE_CH = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";

    readonly Hub hub;
    public readonly bool priv; public readonly string code;
    public readonly Dictionary<long, Member> members = new();
    public long? host; public string state = "lobby"; public float count = -1;
    // bản 14: phòng riêng có mật khẩu và luật của chủ phòng (0 / "" = mặc định)
    public string pass; public readonly HashSet<long> invited = new(); public int rTime, rMons = 1; public bool rTraitor; public string rMap = ""; // bản 36: rMap "" ngẫu nhiên hoặc mã map trong MapData // bản 26: rTraitor: có khỉ phản bội
    public bool duel; // bản 15: khởi động 1 chọi 1 (3 phút, map Tầng 0, không tính chuối hay điểm hạng)
    public string chal; // bản 27: phòng thử thách tuần (luật lạ), không tính điểm hạng
    public double AvgRp() => members.Count == 0 ? 1000 : members.Values.Average(m => (double)m.user.rp);
    public readonly List<ChatRec> chat = new();
    // ván đang chơi
    public Game G; public Dictionary<long, Char> byUid = new();
    class InBox { public V3 lastPos; public bool hasPos, jail; public int burst; public float burstT; public Proto.NetIn cur = Proto.SanitizeInput(null); public Inp one = new(); public bool any; public int mash; public float mashT; public float actT, yaw; public bool warned; }
    readonly Dictionary<long, InBox> inputs = new(); readonly Dictionary<long, string> role0 = new();
    readonly Dictionary<int, float> seen = new(); readonly Dictionary<long, string> lastMv = new(), lastGf = new(); /* bản 38: đồ dời được gửi lần trước */ readonly Dictionary<long, (string coins, string picks, string bods, string crates, string sn, float snT)> last = new();
    public ReplayRec rec; // bản 26: ghi ván để phát lại
    readonly List<Ev> pendingEv = new(); readonly HashSet<long> afk = new();
    float endT, acc; int snapK; bool rewarded;

    public Room(Hub hub, bool priv)
    {
        this.hub = hub; this.priv = priv;
        do { code = new string(Enumerable.Range(0, 5).Select(_ => CODE_CH[Random.Shared.Next(CODE_CH.Length)]).ToArray()); } while (hub.rooms.ContainsKey(code));
    }
    public int Size => members.Count;
    // bản 45: chế độ phòng đang nghiêng về (phòng riêng: chủ phòng chọn; công khai: nhiều phiếu nhất), Vượt nước tối đa 6 người
    public string CurMode()
    {
        if (priv) return host != null && members.TryGetValue(host.Value, out var hm) && hm.vote != null ? hm.vote : "song";
        var t = members.Values.Where(m => m.vote != null).GroupBy(m => m.vote).Select(g => (id: g.Key, n: g.Count())).OrderByDescending(x => x.n).ToList();
        return t.Count > 0 && (t.Count == 1 || t[0].n > t[1].n) ? t[0].id : "song";
    }
    public int Cap => CurMode() == "vuot" ? Game.VuotCubs : Proto.ROOM_MAX;
    public JObj Info()
    {
        var pl = members.Values.Select(m => (object)new JObj { ["id"] = m.user.id, ["name"] = m.user.display, ["av"] = m.user.avatarVer, ["vote"] = m.vote, ["voice"] = m.user.agegrp == "adult", ["inGame"] = G != null && byUid.ContainsKey(m.user.id), ["title"] = hub.TitleOf(m.user) }).ToList();
        return new JObj("room") { ["code"] = code, ["priv"] = priv, ["host"] = host, ["state"] = state, ["count"] = count < 0 ? null : (object)(int)MathF.Ceiling(count), ["players"] = pl, ["max"] = Cap, ["vuotMax"] = Game.VuotCubs, ["locked"] = pass != null, ["duel"] = duel, ["chal"] = chal, ["rules"] = priv ? new JObj { ["time"] = rTime, ["map"] = rMap, ["monsters"] = rMons, ["traitor"] = rTraitor } : null };
    }
    public void Broadcast(JObj msg, Func<Member, bool> filter = null)
    {
        var s = Json.Write(msg);
        foreach (var m in members.Values) if (!m.Dead && (filter == null || filter(m))) m.conn.SendRaw(s);
    }
    public void Sync() => Broadcast(Info());
    void Sys(string text) => Broadcast(new JObj("chat") { ["sys"] = true, ["text"] = text });

    public string Join(User user, Conn conn)
    {
        if (members.Count >= Cap && !members.ContainsKey(user.id)) return Cap < Proto.ROOM_MAX ? "Phòng đang chọn Vượt nước, đã đủ " + Cap + " người." : "Phòng đã đủ " + Proto.ROOM_MAX + " người.";
        members.TryGetValue(user.id, out var old);
        members[user.id] = new Member { user = user, conn = conn, vote = old?.vote };
        conn.room = this;
        host ??= user.id;
        // đang có ván mà người này vốn có nhân vật (mất mạng rồi vào lại): trả lại quyền điều khiển
        if (G != null && byUid.ContainsKey(user.id)) TakeBack(user.id, conn);
        else if (state == "lobby" && !priv && count < 0) count = LOBBY_WAIT;
        // bản 46: phòng quá 6 người thì bỏ các phiếu Vượt nước (lúc phiếu hoà người thứ 7 vẫn vào được) và báo cả phòng
        bool dropV = false;
        if (members.Count > Game.VuotCubs) foreach (var x in members.Values) if (x.vote == "vuot") { x.vote = null; dropV = true; }
        Sync();
        Sys(user.display + " đã vào phòng.");
        if (dropV) Sys("Phòng đã hơn " + Game.VuotCubs + " người nên phiếu Vượt nước bị huỷ, hãy bầu chế độ khác.");
        return null;
    }
    public void Leave(long uid)
    {
        if (!members.TryGetValue(uid, out var m)) return;
        members.Remove(uid); if (m.conn != null && m.conn.room == this) m.conn.room = null;
        if (G != null) DropChar(uid);
        if (host == uid) host = members.Count > 0 ? members.Keys.First() : null;
        if (members.Count == 0) { Close(); return; }
        Sys(m.user.display + " đã rời phòng.");
        Sync();
    }
    // mất kết nối giữa ván: nhân vật chuyển cho máy tự chơi, vào lại thì lấy lại
    public void Disconnect(long uid)
    {
        if (!members.TryGetValue(uid, out var m)) return;
        if (G != null && byUid.ContainsKey(uid)) { DropChar(uid); m.conn = null; Sync(); return; }
        Leave(uid);
    }
    public void Close() { if (G != null) { GiveWorld(G.world); G = null; } hub.rooms.Remove(code); }

    public string Vote(long uid, string mode)
    {
        if (!members.TryGetValue(uid, out var m) || state != "lobby" || !Proto.MODE_IDS.Contains(mode)) return null;
        if (mode == "vuot" && members.Count > Game.VuotCubs) return "Vượt nước tối đa " + Game.VuotCubs + " người, phòng đang có " + members.Count + " người.";
        // phòng riêng: chủ phòng chọn chế độ. Bản 44f: phòng công khai: mỗi người bầu một phiếu, chế độ nhiều phiếu nhất được chơi
        if (priv)
        {
            if (uid != host) return null;
            foreach (var x in members.Values) x.vote = null;
        }
        m.vote = mode;
        Sync(); return null;
    }
    public string Start(long uid)
    {
        if (state != "lobby") return "Ván đang chơi.";
        if (priv && uid != host) return "Chỉ chủ phòng mới bắt đầu được.";
        count = 0.01f; return null;
    }

    // ---------------- ván
    void Begin()
    {
        var ms = members.Values.Where(m => !m.Dead).ToList();
        if (ms.Count == 0) { count = -1; return; }
        string mode = "song";
        if (priv && host != null && members.TryGetValue(host.Value, out var hm) && hm.vote != null) mode = hm.vote;
        if (!priv)
        {
            // bản 44f: phòng công khai: chế độ nhiều phiếu nhất (bằng phiếu thì bốc thăm trong số đó), chưa ai bầu thì Sống sót
            var tally = ms.Where(m => m.vote != null && Proto.MODE_IDS.Contains(m.vote) && !(m.vote == "vuot" && ms.Count > Game.VuotCubs)).GroupBy(m => m.vote).Select(g => (id: g.Key, n: g.Count())).ToList();
            if (tally.Count > 0) { int top = tally.Max(t => t.n); var tops = tally.Where(t => t.n == top).ToList(); mode = tops[Random.Shared.Next(tops.Count)].id; }
        }
        var humans = ms.Select(m => { var s = m.user.save; return new HumanSlot { uid = m.user.id.ToString(), name = m.user.display, fur = s.fur, hat = s.hat, scarf = s.scarf, acc = s.acc, sling = s.sling, skin = s.skin, weap = s.weap, fx = s.fx, lv = Progress.Level(m.user.coins) }; }).ToList();
        // bản 43: còn 3 chế độ; Vượt nước tối đa 6 người (6 khỉ con + 2 quái máy): phòng đông hơn thì chơi Sống sót
        if (!Proto.MODE_IDS.Contains(mode)) mode = "song";
        if (mode == "vuot" && humans.Count > Game.VuotCubs) mode = "song";
        // chọn quái: nhiều người thật thì một người ngẫu nhiên; một mình thì như "ngẫu nhiên" ở bản offline
        int mi = humans.Count >= 2 ? Random.Shared.Next(humans.Count) : (Random.Shared.NextDouble() < 0.25 ? 0 : -1);
        // bản 16: người chơi chọn vai trước ván (để chơi thử). Có người chọn quái thì bốc thăm trong số đó;
        // ai chọn khỉ con thì không bị làm quái; tất cả chọn khỉ con thì máy làm quái.
        var roles = ms.Select(m => m.conn?.role ?? "").ToList();
        var wantMon = Enumerable.Range(0, roles.Count).Where(i => roles[i] == "mon").ToList();
        var okMon = Enumerable.Range(0, roles.Count).Where(i => roles[i] != "cub").ToList();
        if (wantMon.Count > 0) mi = wantMon[Random.Shared.Next(wantMon.Count)];
        else if (okMon.Count == 0) mi = -1;
        else if (mi >= 0 && roles[mi] == "cub") mi = okMon[Random.Shared.Next(okMon.Count)];
        // bản 14: phòng có 8–10 người thật thì chế độ chính có 2 quái (quái thứ hai cũng là người thật)
        // phòng riêng: chủ phòng chọn 1 hay 2 quái (chỉ chế độ Sống sót); quái thứ hai là người thật khi phòng có từ 3 người, không thì máy chơi
        int mons = mode != "song" ? 1 : priv ? rMons : humans.Count >= 10 ? 2 : 1, mi2 = -1; // bản 26: phòng công khai từ 10 người thật mới có 2 quái
        if (mons == 2 && humans.Count >= 3 && mi >= 0)
        {
            var pick = Enumerable.Range(0, roles.Count).Where(i => i != mi && roles[i] == "mon").ToList();
            if (pick.Count == 0) pick = Enumerable.Range(0, roles.Count).Where(i => i != mi && roles[i] != "cub").ToList();
            mi2 = pick.Count > 0 ? pick[Random.Shared.Next(pick.Count)] : -1;
        }
        if (mode == "vuot") { mi = -1; mi2 = -1; mons = 1; } // bản 42: Vượt nước: mọi người là khỉ con, quái luôn là máy
        if (duel) { mode = "song"; mons = 1; mi2 = -1; mi = roles.Count > 0 && roles[0] == "mon" ? 0 : roles.Count > 0 && roles[0] == "cub" ? -1 : Random.Shared.NextDouble() < 0.5 ? 0 : -1; }
        // bản 13: bot giỏi theo trình người chơi: cấp trung bình 1–4 = Dễ, 5–11 = Vừa, từ 12 = Khó
        double avgLv = ms.Average(m => Progress.Level(m.user.coins));
        string diff = avgLv < 5 ? "de" : avgLv < 12 ? DIFF : "kho";
        string mapId = duel ? MapData.Duel : MapData.Pick(MapData.ForMode(mode, priv ? rMap : ""), Random.Shared.Next);
        World world = TakeWorld(mapId);
        int players = duel ? 2 : Math.Min(12, Math.Max(PLAYERS, humans.Count + mons));
        var g = new Game(world, new GameOpts { mode = mode, diff = diff, players = players, humans = humans, monsterIdx = mi, monsterIdx2 = mi2, monsters = mons, time = duel ? 180 : priv ? rTime : 0, lowGore = Hub.Region.lowGore, events = !duel, duel = duel, traitor = !duel && priv && rTraitor && mode != "nhiem" && mode != "vuot", challenge = duel ? null : chal });
        rec = new ReplayRec(g);
        byUid.Clear(); inputs.Clear(); role0.Clear(); afk.Clear(); seen.Clear(); last.Clear(); lastMv.Clear(); lastGf.Clear(); pendingEv.Clear();
        foreach (var c in g.chars) if (c.uid != null && long.TryParse(c.uid, out long id)) { byUid[id] = c; role0[id] = c.Kind; inputs[id] = new InBox(); }
        G = g; state = "play"; count = -1; acc = 0; snapK = 0; endT = 0; rewarded = false;
        foreach (var m in ms) m.vote = null;
        foreach (var m in ms) SendInit(m);
        Sync();
    }
    void SendInit(Member m)
    {
        byUid.TryGetValue(m.user.id, out var me);
        static object V(V3 p) => new object[] { Proto.R3(p.x), Proto.R3(p.y), Proto.R3(p.z) };
        m.conn?.Send(new JObj("init")
        {
            ["me"] = me != null ? me.id : -1, ["mode"] = G.mode, ["map"] = Proto26.MapId(G.world.src), ["diff"] = G.diff, ["n"] = G.chars.Count, ["gameT"] = G.t,
            ["chars"] = G.chars.Select(c => (object)new JObj { ["id"] = c.id, ["kind"] = c.Kind, ["name"] = c.name, ["uid"] = c.uid != null ? long.Parse(c.uid) : 0, ["fur"] = c.fur, ["hat"] = c.hat, ["scarf"] = c.scarf, ["acc"] = c.monster ? null : c.acc, ["sling"] = c.sling, ["skin"] = c.monster ? c.skin : null, ["weap"] = c.monster ? c.weap : null, ["fx"] = c.fx }).ToList(),
            ["coins"] = G.coins.Select(k => V(k.p)).ToList(), ["bins"] = G.bins.Select(b => V(b.p)).ToList(), ["tasks"] = G.tasks.Select(t => V(t.p)).ToList(),
            ["door"] = me != null && me.monster ? G.door : -1,
            ["lk"] = G.lockers.Select(l => (object)new object[] { Proto.R3(l.p.x), Proto.R3(l.p.y), Proto.R3(l.p.z), Proto.R3(l.yaw) }).ToList(), ["sc"] = G.startCubs,
        }.Also(o => Proto26.Init(o, G)));
        last.Remove(m.user.id); lastMv.Remove(m.user.id); lastGf.Remove(m.user.id);
    }
    void TakeBack(long uid, Conn conn)
    {
        var c = byUid[uid];
        if (c.alive && !c.escaped) { c.bot = false; c.isPlayer = true; }
        var m = members[uid]; m.conn = conn;
        SendInit(m);
    }
    void DropChar(long uid)
    {
        if (G == null || !byUid.TryGetValue(uid, out var c)) return;
        c.bot = true; c.isPlayer = false;
        var I = c.inp; I.x = I.z = 0; I.sprint = I.use = false; I.lookYaw = I.lookP = I.kf = I.ks = I.face = null;
    }
    // phím từ người chơi: đã làm sạch. Nút bấm một lần được gộp lại tới bước mô phỏng kế tiếp.
    public void Input(long uid, object msg)
    {
        if (G == null || !inputs.TryGetValue(uid, out var box)) return;
        // bản 14 chống gian lận: máy thường gửi khoảng 30 gói phím mỗi giây. Quá 70 gói/giây là dùng phần mềm bơm phím: bỏ qua và phạt.
        if (G.t - box.burstT > 1) { box.burstT = G.t; box.burst = 0; }
        if (++box.burst > 70) { if (members.TryGetValue(uid, out var fm) && !fm.Dead) fm.conn.Strike(2); if (box.burst == 71) Anomaly(uid, "gửi phím quá dày"); return; }
        var I = Proto.SanitizeInput(msg);
        // bản 12: có bấm gì, đi lại hoặc xoay góc nhìn thì không tính là treo máy
        if (I.x != 0 || I.z != 0 || I.jump || I.lunge || I.roar || I.drop || I.emote || I.grab || I.slash || I.fire || I.item || I.ping || I.skill || I.toss || I.use || I.mash > 0 || MathF.Abs(I.lookYaw - box.yaw) > 0.03f)
        { box.actT = G.t; box.warned = false; }
        box.yaw = I.lookYaw;
        box.cur = I; var o = box.one;
        if (I.jump) o.jump = true; if (I.lunge) o.lunge = true; if (I.roar) o.roar = true; if (I.drop) o.drop = true;
        if (I.emote) { o.emote = true; o.emoteId = hub.EmoteOk(uid, I.emo); } if (I.grab) o.grab = true; if (I.slash) o.slash = true; if (I.toss) o.toss = true; if (I.item) o.item = true; if (I.ping) o.ping = true; if (I.skill) o.skill = true;
        if (I.fire) { o.fire = true; o.aim = new V3(I.aim[0], I.aim[1], I.aim[2]); }
        // giãy thoát: tối đa 14 lần bấm mỗi giây, nhiều hơn là dùng phần mềm bấm hộ
        if (I.mash > 0) { if (G.t - box.mashT > 1) { box.mashT = G.t; box.mash = 0; } int ok = Math.Max(0, Math.Min(I.mash, 14 - box.mash)); box.mash += ok; o.mash += ok; }
    }
    void ApplyInputs()
    {
        foreach (var (uid, box) in inputs)
        {
            if (!byUid.TryGetValue(uid, out var c) || !c.isPlayer) continue;
            var I = c.inp; var s = box.cur;
            I.x = s.x; I.z = s.z; I.lookYaw = s.lookYaw; I.lookP = s.lookP; I.kf = s.kf; I.ks = s.ks; I.sprint = s.sprint; I.use = s.use; I.fp = s.fp; I.hold = s.hold;
            // hướng quay mặt do máy chủ tính (máy người chơi không gửi)
            I.face = (c.monster || c.gun != null || s.fp) ? s.lookYaw : null;
            var o = box.one;
            if (o.jump) I.jump = true; if (o.lunge) I.lunge = true; if (o.roar) I.roar = true; if (o.drop) I.drop = true;
            if (o.emote) { I.emote = true; I.emoteId = o.emoteId; } if (o.grab) I.grab = true; if (o.slash) I.slash = true; if (o.toss) I.toss = true; if (o.item) I.item = true; if (o.ping) I.ping = true; if (o.skill) I.skill = true;
            if (o.fire && o.aim.HasValue) { I.fire = true; I.aim = o.aim; }
            if (o.mash > 0) I.mash = o.mash;
            box.one = new Inp();
        }
    }

    public void Tick(float dt)
    {
        if (state == "lobby")
        {
            if (count > 0)
            {
                float before = MathF.Ceiling(count); count -= dt;
                if (count <= 0) Begin(); else if (MathF.Ceiling(count) != before) Sync();
            }
            return;
        }
        if (G == null) return;
        acc += dt; int n = 0;
        while (acc >= 1f / Proto.TICK && n < 4)
        {
            ApplyInputs(); G.Step(1f / Proto.TICK); acc -= 1f / Proto.TICK; n++; SanityCheck();
            rec?.Step(G);
            pendingEv.AddRange(G.ev); G.ev.Clear();
            if (++snapK >= Proto.TICK / Proto.SNAP_HZ) { snapK = 0; Snapshot(); }
        }
        if (n == 4) acc = 0;
        if (!G.over) { CheckAfk(); if (G == null) return; }
        if (G.over && !rewarded && G.t - G.overAt > 2.6f) Finish();
        if (rewarded) { endT += dt; if (endT > END_WAIT) ToLobby(); }
    }

    // ---------------- bản 12: treo máy. 30 giây nhắc, 45 giây thì máy chơi thay và người đó về phòng chờ (không nhận chuối ván này)
    // biến môi trường TDM_AFK="giây nhắc,giây đuổi" chỉ để thử máy chủ (mặc định 30,45)
    static readonly float[] AFK = Environment.GetEnvironmentVariable("TDM_AFK") is string ev && ev.Split(',') is { Length: 2 } sp && float.TryParse(sp[0], out var w0) && float.TryParse(sp[1], out var k0) && w0 > 0 && k0 > w0 ? new[] { w0, k0 } : new[] { Tuning.AfkWarn, Tuning.AfkKick };
    // ---------------- bản 14 chống gian lận. Máy chủ tự chạy luật chơi nên máy người chơi không thể tự đặt vị trí hay tốc độ
    // (hack tốc độ / dịch chuyển không có tác dụng). Bước này canh lỗi lạ: nhân vật người thật di chuyển quá nhanh trong một bước
    // thì ghi nhật ký để xem lại. Không đuổi người vì lý do này, vì nếu có thì đó là lỗi của máy chủ chứ không phải của người chơi.
    public static int Anomalies;
    void Anomaly(long uid, string what)
    {
        Anomalies++;
        Console.WriteLine(DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ") + " anticheat room " + code + " uid " + uid + ": " + what);
    }
    void SanityCheck()
    {
        const float MAXV = 45; // nhanh nhất hợp lệ: bị ném 24 m/s + rơi; 45 m/s là chắc chắn bất thường
        foreach (var (uid, box) in inputs)
        {
            if (!byUid.TryGetValue(uid, out var c)) continue;
            if (box.hasPos && c.alive && !c.escaped && c.hideIn < 0 && c.grabbedBy == null)
            {
                float d = V3.Dist(c.pos, box.lastPos);
                if (c.jail == box.jail && c.turnT <= 0 && d > MAXV / Proto.TICK && d < 50) Anomaly(uid, $"di chuyển {d * Proto.TICK:0} m/giây");
            }
            box.lastPos = c.pos; box.hasPos = c.alive; box.jail = c.jail; // bản 49: vào / ra lồng, đứng dậy từ xác là dịch chuyển hợp lệ
        }
    }
    void CheckAfk()
    {
        List<long> kick = null;
        foreach (var (uid, box) in inputs)
        {
            if (!byUid.TryGetValue(uid, out var c) || !c.isPlayer) { box.actT = G.t; continue; }
            // không tính lúc còn đếm ngược thả quái, lúc bị tóm, lúc đang trốn trong tủ hay đã chết/thoát
            if (!c.alive || c.escaped || c.grabbedBy != null || c.hideIn >= 0 || c.jail || c.turnT > 0 || G.releaseT > 0) { box.actT = G.t; box.warned = false; continue; }
            float idle = G.t - box.actT;
            if (idle >= AFK[1]) (kick ??= new()).Add(uid);
            else if (idle >= AFK[0] && !box.warned)
            {
                box.warned = true;
                if (members.TryGetValue(uid, out var m) && !m.Dead) m.conn.Send(new JObj("afkwarn") { ["sec"] = (int)(AFK[1] - AFK[0]) });
            }
        }
        if (kick == null) return;
        foreach (var uid in kick)
        {
            DropChar(uid); afk.Add(uid); byUid.Remove(uid); inputs.Remove(uid);
            if (members.TryGetValue(uid, out var m) && !m.Dead) m.conn.Send(new JObj("afk"));
        }
        // không còn ai thật trong ván: dừng ván, cả phòng về chờ
        if (!byUid.Keys.Any(u => members.TryGetValue(u, out var mm) && !mm.Dead)) { ToLobby(); return; }
        Sync();
    }

    // ---------------- gửi trạng thái: mỗi người nhận bản riêng (quái chỉ thấy khỉ trong tầm nhìn)
    bool VisibleTo(Char v, Char c)
    {
        if (v == null || !v.alive || v.escaped || c == v || !c.alive || c.escaped) return true;
        if (c.jail || c.turnT > 0) return true; // bản 49: ai cũng thấy khỉ trong lồng và khỉ đang hoá quái
        if (!v.monster && c.monster)
        {
            // khỉ không còn thấy quái xuyên tường: chỉ nhận vị trí quái khi có đường nhìn (hoặc vừa thấy, hoặc đang bị tóm)
            if (v.grabbedBy == c || c.holding == v) return true;
            if (G.Concealed(v, c)) return false; // bản 12: Quỷ Rỗng đang tàng hình
            if (G.revealT > 0) return true; // bản 35: chuông kêu thì khỉ con cũng thấy quái
            int k2 = v.id * 64 + c.id;
            if (G.Sees(v, c, 6, SEE_FAR)) { seen[k2] = G.t; return true; }
            return seen.TryGetValue(k2, out var t2) && G.t - t2 < SEE_KEEP;
        }
        if (!v.monster || c.monster) return true;
        if (v.holding == c || c.grabbedBy == v) return true;
        if (G.Senses(v, c) && c.hideIn < 0) return true; // bản 15: quái đánh hơi
        if (G.Concealed(v, c)) return false; // bản 11: khỉ trốn trong tủ hoặc trong khói
        if (G.revealT > 0 || c.spotT > 0) return true; // khỉ bị tiếng gầm làm lộ vị trí cũng thấy được
        float d = V3.Dist(c.pos, v.pos);
        if (d < SEE_NEAR) return true;
        int key = v.id * 64 + c.id; float s = seen.TryGetValue(key, out var x) ? x : -9;
        if (G.t - s < SEE_KEEP) return true;
        if (d > SEE_FAR) return false;
        var w = G.world;
        var a = new V3(v.pos.x, v.pos.y + v.r * 2 + v.h * 0.85f, v.pos.z);
        var b = new V3(c.pos.x, c.pos.y + c.r + c.h, c.pos.z);
        bool ok = w.Los(a, b);
        if (!ok) { a.y += 2.6f; ok = w.Los(a, b); } // máy quay góc nhìn thứ ba đặt cao hơn đầu
        if (!ok) { b.y = c.pos.y + 0.2f; ok = w.Los(a, b); }
        if (ok) seen[key] = G.t;
        return ok;
    }
    // bản 24: xác và cánh tay rời [id, loại, khỉ, bên, mất tay, người cầm, x, y, z, hướng].
    // Xác đang bị quái cầm mà người xem không thấy quái thì không gửi (không lộ vị trí quái sau tường).
    readonly StringBuilder sbB = new();
    string BodiesFor(Char v)
    {
        sbB.Clear(); sbB.Append('['); bool first = true;
        foreach (var b in G.bodies)
        {
            if (b.by >= 0 && b.by < G.chars.Count && !VisibleTo(v, G.chars[b.by])) continue;
            if (!first) sbB.Append(','); first = false;
            sbB.Append('[').Append(b.id).Append(',').Append(b.kind).Append(',').Append(b.cub).Append(',').Append(b.side).Append(',').Append(b.off).Append(',').Append(b.by).Append(',');
            Json.Num(sbB, Proto.R2(b.p.x)); sbB.Append(','); Json.Num(sbB, Proto.R2(b.p.y)); sbB.Append(','); Json.Num(sbB, Proto.R2(b.p.z)); sbB.Append(','); Json.Num(sbB, Proto.R2(b.yaw)); sbB.Append(']');
        }
        sbB.Append(']'); return sbB.ToString();
    }
    void Snapshot()
    {
        var ev = pendingEv.ToList(); pendingEv.Clear();
        var sbT = new StringBuilder(); sbT.Append('[');
        for (int i = 0; i < G.tasks.Count; i++) { var t = G.tasks[i]; if (i > 0) sbT.Append(','); sbT.Append('['); Json.Num(sbT, MathF.Round(t.prog * 100) / 100); sbT.Append(',').Append(t.done ? 1 : 0).Append(',').Append(t.who != 0 ? 1 : 0).Append(']'); }
        sbT.Append(']'); var tasks = sbT.ToString();
        var coins = string.Concat(G.coins.Select(k => k.on ? '1' : '0'));
        var sbP = new StringBuilder(); sbP.Append('[');
        for (int i = 0; i < G.pickups.Count; i++) { var p = G.pickups[i]; if (i > 0) sbP.Append(','); sbP.Append('[').Append(p.on ? 1 : 0).Append(','); Json.Num(sbP, Proto.R2(p.p.x)); sbP.Append(','); Json.Num(sbP, Proto.R2(p.p.y)); sbP.Append(','); Json.Num(sbP, Proto.R2(p.p.z)); if (p.kind != 0) sbP.Append(',').Append(p.kind); sbP.Append(']'); }
        sbP.Append(']'); var picks = sbP.ToString();
        var bins = new StringBuilder("["); for (int i = 0; i < G.bins.Count; i++) { if (i > 0) bins.Append(','); Json.Num(bins, MathF.Round(G.bins[i].pulse * 100) / 100); }
        bins.Append(']');
        var crates = G.crates.Count > 0 ? Proto26.Crates(G) : null;
        var gf = G.gifts.Count > 0 ? Proto26.Gifts(G) : null; // bản 49
        var movers = G.movers.Count > 0 ? Proto26.Movers(G) : null; // bản 38
        var sb = new StringBuilder(2048);
        foreach (var m in members.Values)
        {
            if (m.Dead || !byUid.TryGetValue(m.user.id, out var v)) continue;
            last.TryGetValue(m.user.id, out var L);
            sb.Clear();
            sb.Append("{\"t\":\"s\",\"gt\":"); Json.Num(sb, Proto.R3(G.t));
            sb.Append(",\"c\":[");
            for (int i = 0; i < G.chars.Count; i++) { if (i > 0) sb.Append(','); var c = G.chars[i]; Proto.WriteChar(sb, c, !VisibleTo(v, c)); }
            sb.Append("],\"me\":"); Proto.WriteMe(sb, v, G.NearFoe(v));
            sb.Append(",\"g\":{\"l\":"); Json.Num(sb, Proto.R2(G.left)); sb.Append(",\"rl\":"); Json.Num(sb, Proto.R2(G.releaseT)); sb.Append(",\"rv\":"); Json.Num(sb, Proto.R2(G.revealT));
            sb.Append(",\"eo\":").Append(G.exitsOpen ? 1 : 0).Append(",\"oi\":"); Json.W(sb, G.openIdx);
            sb.Append(",\"tk\":").Append(tasks).Append(",\"bp\":").Append(bins).Append(",\"esc\":").Append(G.escaped);
            if (G.mode == "thoat") { sb.Append(",\"ky\":[").Append(G.keyOn ? 1 : 0).Append(','); Json.Num(sb, Proto.R2(G.keyP.x)); sb.Append(','); Json.Num(sb, Proto.R2(G.keyP.y)); sb.Append(','); Json.Num(sb, Proto.R2(G.keyP.z)); sb.Append(',').Append(G.keyBy != null ? G.keyBy.id : -1).Append(',').Append(G.powered ? 1 : 0).Append(']'); }
            if (v.monster || G.exitsOpen) sb.Append(",\"d\":").Append(G.door);
            if (G.world.doors.Count > 0) { sb.Append(",\"dr\":\""); foreach (var dd in G.world.doors) sb.Append(dd.st); sb.Append('"'); } // bản 14: cửa sập (0 mở, 1 đóng, 2 vỡ)
            if (G.gevKind != null) { sb.Append(",\"ge\":["); Json.Q(sb, G.gevKind); sb.Append(','); Json.Num(sb, Proto.R2(G.gevT)); sb.Append(']'); } // bản 15: sự kiện đang diễn ra
            { bool first = true; foreach (var tr in G.traps) { if (!v.monster && V3.Dist(tr.p, v.pos) > 4.5f) continue; sb.Append(first ? ",\"tr\":[" : ","); first = false; Json.Num(sb, Proto.R2(tr.p.x)); sb.Append(','); Json.Num(sb, Proto.R2(tr.p.y)); sb.Append(','); Json.Num(sb, Proto.R2(tr.p.z)); } if (!first) sb.Append(']'); } // bẫy: quái thấy hết, khỉ chỉ thấy khi đến gần
            if (L.coins != coins) { sb.Append(",\"co\":"); Json.Q(sb, coins); L.coins = coins; }
            if (L.picks != picks) { sb.Append(",\"pk\":").Append(picks); L.picks = picks; }
            var bods = BodiesFor(v);
            if (L.bods != bods) { sb.Append(",\"bd\":").Append(bods); L.bods = bods; }
            // bản 26: thùng gỗ (gửi khi đổi), vệt mùi cho quái (nửa giây một lần), các trạng thái nhỏ khác
            if (L.crates != crates) { sb.Append(",\"cr\":").Append(crates); L.crates = crates; }
            if (movers != null && (!lastMv.TryGetValue(m.user.id, out var lm) || lm != movers)) { sb.Append(",\"mv\":").Append(movers); lastMv[m.user.id] = movers; }
            if (gf != null && (!lastGf.TryGetValue(m.user.id, out var lg) || lg != gf)) { sb.Append(",\"gf\":").Append(gf); lastGf[m.user.id] = gf; }
            if (v.monster && G.t - L.snT > 0.5f) { L.snT = G.t; var sn = Proto26.Scents(G, v.pos); if (sn != L.sn) { sb.Append(",\"sn\":").Append(sn); L.sn = sn; } }
            Proto26.WriteG(sb, G, v, false);
            last[m.user.id] = L;
            sb.Append('}');
            bool any = false;
            foreach (var e in ev)
            {
                if (e.to != -1 && e.to != v.id) continue;
                sb.Append(any ? "," : ",\"ev\":["); any = true; Proto.WriteEvent(sb, e);
            }
            if (any) sb.Append(']');
            if (G.over) { sb.Append(",\"over\":{\"win\":"); Json.Q(sb, G.overWin ?? ""); sb.Append(",\"why\":"); Json.Q(sb, G.overWhy ?? ""); sb.Append(",\"at\":"); Json.Num(sb, G.overAt); sb.Append('}'); }
            sb.Append('}');
            m.conn.SendRaw(sb.ToString());
        }
    }

    // ---------------- hết ván: máy chủ tính chuối và cộng vào tài khoản
    void Finish()
    {
        rewarded = true; endT = 0;
        static int Rank(Char c) => c.escaped ? 0 : (!c.monster && c.alive && !c.jail) ? 1 : (c.monster && !c.infected) ? 3 : 2;
        var table = G.chars.OrderBy(Rank).ThenByDescending(c => c.st.alive).Select(c =>
        {
            bool big = c.monster && !c.infected;
            var res = c.escaped ? ("Đã thoát", "g") : big ? ("Bắt " + c.st.catches + " con", "y") : c.infected ? (G.rules49 ? "Hoá quái" : "Bị nhiễm", "b") : !c.alive || c.jail ? ("Bị bắt", "b") : ("Còn sống", "g");
            return (object)new JObj { ["id"] = c.id, ["uid"] = c.uid != null ? long.Parse(c.uid) : 0, ["name"] = c.name, ["role"] = big ? Catalog.MonsterName : c.traitor ? "Khỉ phản bội" : c.infected ? (G.rules49 ? "Khỉ quái" : "Khỉ nhiễm") : "Khỉ", ["res"] = res.Item1, ["cls"] = res.Item2, ["alive"] = big ? "" : MathX.MMSS(c.st.alive) };
        }).ToList();
        // bản 14: sự kiện của quản trị nhân chuối; điểm hạng và bảng tuần chỉ tính ở phòng công khai (phòng riêng tự đặt luật nên không tính)
        double mult = hub.EventMult(); string wk = Hub.Week();
        string rid = null; if (rec != null && rec.frames.Count > 10) { try { rid = hub.StoreReplay(rec); } catch (Exception e) { Console.WriteLine("replay: " + e.Message); } } rec = null;
        foreach (var (uid, c) in byUid)
        {
            var r = Rewards.Compute(G, c, role0[uid]);
            if (duel) { r.earn = 0; r.lines.Clear(); r.lines.Add("Khởi động 1 chọi 1: không tính chuối và điểm hạng."); }
            else hub.QuestProgress(uid, c, r.won, role0[uid] == "monster", r.lines);
            int earn = (int)Math.Round(r.earn * mult); if (mult > 1) r.lines.Add($"Sự kiện chuối x{mult:0.#}: tổng thành {earn} 🍌");
            int catches = c.monster ? c.st.catches : 0, rpd = priv || duel || chal != null ? 0 : Ranks.Delta(r.won, c.st.rescues, catches);
            if (!priv && !duel && chal == null) hub.db.AddWeekly(wk, uid, catches, c.st.rescues);
            var lore = duel ? null : hub.AddLore(uid, c.pages); if (lore != null) foreach (var pi in lore) r.lines.Add("Sổ tay: nhặt được trang \"" + Lore.Title(pi, false) + "\"");
            if (!duel && chal != null && r.won && hub.GrantChallenge(uid, chal)) r.lines.Add("Hoàn thành thử thách tuần \"" + Game.ChallengeName(chal, false) + "\": nhận lông riêng!");
            var row = duel ? hub.db.UserById(uid) : hub.AddCoins(uid, earn, r.won, c.st.rescues, catches, c.escaped, role0[uid] == "monster", rpd);
            if (members.TryGetValue(uid, out var m) && !m.Dead)
                m.conn.Send(new JObj("end") { ["rpd"] = rpd, ["rp"] = row?.rp, ["mult"] = mult, ["won"] = r.won, ["lines"] = r.lines, ["earn"] = earn, ["coins"] = row?.coins, ["bal"] = row?.bal, ["user"] = members.TryGetValue(uid, out var mu) ? mu.user.MeInfo() : null, ["why"] = G.overWhy, ["table"] = table, ["sum"] = Rewards.Summary(G).Select(x => (object)(double)x).ToList(), ["replay"] = rid, ["traitor"] = G.traitorC?.id, ["lore"] = lore?.Select(x => (object)(double)x).ToList() });
        }
    }
    void ToLobby()
    {
        if (G != null) { GiveWorld(G.world); G = null; } rec = null;
        foreach (var uid in members.Where(kv => kv.Value.Dead).Select(kv => kv.Key).ToList()) members.Remove(uid);
        if (members.Count == 0) { Close(); return; }
        if (host == null || !members.ContainsKey(host.Value)) host = members.Keys.First();
        state = "lobby"; count = priv ? -1 : LOBBY_WAIT; rewarded = false;
        Sync();
    }

    // ---------------- chat và voice: ai được nghe ai
    // trong ván, người đã chết hoặc đã thoát chỉ nói với nhau (không mách nước cho người đang chơi)
    public string Side(long uid) => G != null && state == "play" && byUid.TryGetValue(uid, out var c) && (!c.alive || c.escaped) ? "ghost" : "live";
    public bool CanHear(long from, long to)
    {
        if (G == null || state != "play") return true;
        return Side(from) == "live" || Side(to) == "ghost";
    }
    // bản 27: trong ván, hai người còn sống chỉ nghe nhau khi đứng gần, trừ khi cả hai cùng có bộ đàm
    public const float CHAT_RANGE = 30;
    public bool InRange(long from, long to, float range)
    {
        if (G == null || state != "play" || Side(from) != "live" || Side(to) != "live") return true;
        if (!byUid.TryGetValue(from, out var ca) || !byUid.TryGetValue(to, out var cb)) return true;
        if (ca.radio && cb.radio) return true;
        return V3.Dist(ca.pos, cb.pos) <= range;
    }
    public List<Member> VoiceTargets(long from)
    {
        var o = new List<Member>(); Char ca = null; if (G != null) byUid.TryGetValue(from, out ca);
        foreach (var m in members.Values)
        {
            if (m.user.id == from || m.Dead || m.user.agegrp != "adult") continue;
            if (!CanHear(from, m.user.id)) continue;
            if (!InRange(from, m.user.id, Proto.VOICE_RANGE)) continue;
            o.Add(m);
        }
        return o;
    }
}
