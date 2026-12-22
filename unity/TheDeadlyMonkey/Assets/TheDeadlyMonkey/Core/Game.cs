// Luật chơi: tạo trận, vòng mô phỏng cố định 60 bước/giây. Không dùng UnityEngine, chạy được cả trên máy chủ.
// Chuyển từ game.js bản web vòng 10.
using System;
using System.Collections.Generic;
using System.Linq;
using static TDM.Core.MathX;

namespace TDM.Core
{
    public partial class Game
    {
        public const float DT = 1f / 60f;
        public World world;
        public string mode, role, diff;
        public float t, left, releaseT = 12; // bản 27: khỉ được chạy trước 12 giây (trước là 7) cho ván dài hơn
        public bool over; public string overWin, overWhy; public float overAt;
        public List<Char> chars = new List<Char>();
        public List<Ev> ev = new List<Ev>();
        public List<Pickup> pickups = new List<Pickup>();
        public List<Body> bodies = new List<Body>(); public int bodyNext; // bản 24
        public List<Coin> coins = new List<Coin>();
        public List<TaskStation> tasks = new List<TaskStation>();
        public List<Bin> bins = new List<Bin>();
        public bool exitsOpen; public List<int> openIdx = new List<int>(); public int door = -1, escaped;
        // Chạy trốn: sửa đủ trạm thì cổng có điện, rồi phải mang chìa khoá tới cổng mới mở
        public bool powered, keyOn; public V3 keyP; public Char keyBy;
        public List<Noise> noise = new List<Noise>();
        public byte[] reachUnion; float reachT;
        public Char player;
        public float bellT = Tuning.BellEvery, revealT;
        public float idleT; V3 idleP; bool hasIdleP;
        public int frame; int thinks, pathIt; float farStep = -1;
        Diff D, ND;
        List<(int ver, byte[] set)> reachCache = new List<(int, byte[])>(); int reachVer = -1;

        // ---------------- dựng thế giới: hộp chặn cổng thoát
        public static World SetupWorld(MapSource src, float cell = 0.5f)
        {
            var w = new World(src);
            w.nav = Nav.Build(w, src.bounds, cell, src.climbMax);
            foreach (var e in src.markers.exit)
            {
                var tan = new V3(-e.outDir.z, 0, e.outDir.x);
                var half = new V3(MathF.Abs(tan.x) * e.w / 2 + MathF.Abs(e.outDir.x) * 0.45f, 2.4f, MathF.Abs(tan.z) * e.w / 2 + MathF.Abs(e.outDir.z) * 0.45f);
                var c = e.p; c.y += 2.4f;
                w.blockers.Add(new Blocker { box = new Box(c - half, c + half), on = true, exit = e });
            }
            if (src.id == "blackout") w.blockers.Add(new Blocker { box = MapData.CageDoor, on = true, kind = 5 }); // bản 46: cửa lồng quái, đóng tới khi quái được thả
            // bản 14: cửa sập (tấm cửa dày 0,3 m; nav không tính cửa, bot gặp cửa đóng thì mở / phá)
            foreach (var dm in src.markers.doors)
            {
                var nrm = new V3(-dm.tan.z, 0, dm.tan.x);
                var half = new V3(MathF.Abs(dm.tan.x) * dm.w / 2 + MathF.Abs(nrm.x) * 0.15f, dm.h / 2, MathF.Abs(dm.tan.z) * dm.w / 2 + MathF.Abs(nrm.z) * 0.15f);
                var c = dm.p; c.y += dm.h / 2;
                var d = new Door { i = w.doors.Count, p = dm.p, tan = dm.tan, w = dm.w, h = dm.h };
                d.b = new Blocker { box = new Box(c - half, c + half), on = false, door = d, kind = 1 };
                w.blockers.Add(d.b); w.doors.Add(d);
            }
            // bản 26: tường mỏng chắn lối (quái húc sập được): như cổng, lưới dẫn đường coi là chặn cho tới khi vỡ
            foreach (var tm in src.markers.thin)
            {
                var nrm = new V3(-tm.tan.z, 0, tm.tan.x);
                var half = new V3(MathF.Abs(tm.tan.x) * tm.w / 2 + MathF.Abs(nrm.x) * 0.12f, tm.h / 2, MathF.Abs(tm.tan.z) * tm.w / 2 + MathF.Abs(nrm.z) * 0.12f);
                var c = tm.p; c.y += tm.h / 2;
                var b = new Blocker { box = new Box(c - half, c + half), on = true, kind = 3, tag = tm }; w.blockers.Add(b); w.thin.Add(b);
            }
            MarkGates(w);
            return w;
        }
        public static void MarkGates(World w)
        {
            var nav = w.nav; Array.Clear(nav.blocked, 0, nav.blocked.Length); nav.blockVer++;
            foreach (var g in w.blockers)
            {
                if (!g.on || g.door != null || g.kind == 2 || g.kind == 5) continue; var b = g.box.Expand(0.35f); // bản 26: thùng gỗ dời được không chặn lưới dẫn đường
                for (int k = 0; k < nav.N; k++)
                {
                    float x = nav.X[k], z = nav.Z[k], y = nav.Y[k];
                    if (x >= b.min.x && x <= b.max.x && z >= b.min.z && z <= b.max.z && y >= b.min.y - 1 && y <= b.max.y) nav.blocked[k] = 1;
                }
            }
        }
        // chọn các nút rải rác trong tập đến được
        List<V3> Spread(Nav nav, byte[] set, int n, float minD, Func<int, bool> filt = null)
        {
            var ids = new List<int>(); for (int k = 0; k < nav.N; k++) if (set[k] != 0 && !InCageZone(nav.X[k], nav.Z[k]) && (filt == null || filt(k))) ids.Add(k);
            Rng.Shuffle(ids);
            var o = new List<V3>();
            foreach (int k in ids)
            {
                if (o.Count >= n) break;
                float x = nav.X[k], y = nav.Y[k], z = nav.Z[k];
                if (o.All(p => Hypot(p.x - x, p.z - z, (p.y - y) * 2) >= minD)) o.Add(new V3(x, y, z));
            }
            return o;
        }

        // ---------------- tạo trận
        public readonly GameOpts opts;
        public Game(World w, GameOpts opts)
        {
            this.opts = opts; world = w; var nav = w.nav; var M = w.markers;
            nav?.Warm(); if (nav != null && nav.N > 30000) { pjob = nav.NewJob(); nav.StartJob(pjob, 0, 1, Agent.Monkey, 20, 1); nav.StepJob(pjob, 20); pjob.running = false; } // bản 48: cấp sẵn bộ tìm đường chia nhịp
            mode = opts.mode ?? "song"; diff = opts.diff ?? "vua"; D = Tuning.DiffOf(diff); ND = opts.humans != null ? D : Tuning.Vua; // online: mọi bot cùng một độ khó
            var H = opts.humans; int mi = H != null ? opts.monsterIdx : -1;
            role = H != null ? "monkey" : opts.role == "random" ? (Rng.F() < 1f / Math.Max(2, opts.players) * 2 ? "monster" : "monkey") : (opts.role ?? "monkey");
            if (mode == "vuot") { mi = -1; role = "monkey"; } // bản 42: Vượt nước: ai cũng là khỉ con, quái luôn là máy
            left = opts.time >= 120 ? Math.Min(opts.time, 420) : Catalog.Mode(mode).time;
            reachUnion = new byte[nav.N];
            w.blockers.RemoveAll(b => b.kind == 2 || b.kind == 4); // bản 26: thùng gỗ và buồng thang máy của ván trước (thế giới dùng lại)
            foreach (var b in w.blockers) b.on = b.door == null; foreach (var d in w.doors) { d.st = 0; d.hp = 0; d.t = 0; d.cd = 0; } MarkGates(w);
            int n = Clamp(opts.players, opts.duel ? 2 : 4, 12); // bản 15: khởi động 1 chọi 1 chỉ có 2 nhân vật
            if (mode == "vuot") n = VuotCubs + 2; // bản 43: Vượt nước: 6 khỉ con, 2 quái máy dưới hồ (Quỷ Hang Sâu và Cá Mập Khỉ)
            // bản 43: Sống sót không còn cầu dao / cửa thoát: sống tới hết giờ là thắng
            V3 mSpawn = M.monster.Count > 0 ? M.monster[0] : M.monkey.Count > 0 ? M.monkey[0] : V3.Zero;
            var monster = MkChar(true, H != null ? mi >= 0 : role == "monster", Catalog.MonsterName);
            if (H != null && mi >= 0) { monster.uid = H[mi].uid; monster.name = H[mi].name; monster.skin = H[mi].skin ?? "maw"; monster.weap = H[mi].weap ?? "saw"; monster.fx = H[mi].fx ?? "base"; }
            int mi2 = H != null && opts.monsters >= 2 && (opts.mode ?? "song") == "song" ? opts.monsterIdx2 : -1;
            if (mode == "vuot") { monster.skin = VuotSkin1; monster.weap = "none"; monster.name = "Underhollow"; }
            var hm = H?.Where((_, i) => i != mi && i != mi2).ToList();
            monster.pos = mSpawn; monster.yaw = MathF.Atan2(-mSpawn.x, -mSpawn.z);
            // bản 14: quái thứ hai (phòng đông): xuất phát cạnh quái thứ nhất, cùng được thả sau 7 giây
            Char monster2 = null;
            if ((opts.monsters >= 2 && mode == "song") || mode == "vuot") // chỉ chế độ chính; Vượt nước luôn có 2 quái máy
            {
                monster2 = MkChar(true, H != null && mi2 >= 0, Catalog.MonsterName + " 2");
                if (H != null && mi2 >= 0) { monster2.uid = H[mi2].uid; monster2.name = H[mi2].name; monster2.skin = H[mi2].skin ?? "maw"; monster2.weap = H[mi2].weap ?? "saw"; monster2.fx = H[mi2].fx ?? "base"; }
                else { monster2.skin = Rng.Pick(Catalog.BotSkins); monster2.weap = Rng.Pick(Catalog.BotWeaps); }
                var p2 = M.monster.Count > 1 ? M.monster[1] : mSpawn;
                int k2 = nav.Nearest(mSpawn.WithY(mSpawn.y + 0.5f), 8);
                if (M.monster.Count <= 1) { var near = nav.Flood(k2, Agent.Monster, 6, 400).list; var far = near.Where(k => Hyp2(nav.X[k] - mSpawn.x, nav.Z[k] - mSpawn.z) > 2.5f && OnFloor(w, nav.Y[k])).ToList(); if (far.Count > 0) { int kk = far[0]; p2 = new V3(nav.X[kk], nav.Y[kk] + 0.1f, nav.Z[kk]); } }
                if (mode == "vuot") { monster2.skin = VuotSkin2; monster2.weap = "none"; monster2.name = "Cá Mập Khỉ"; p2 = VuotSpawn2(mSpawn); }
                monster2.pos = p2; monster2.yaw = monster.yaw;
            }
            Place49(); // bản 49: biết chỗ lồng trước, để đồ rải ngẫu nhiên không rơi vào trong lồng
            int startNode = nav.Nearest((M.monkey.Count > 0 ? M.monkey[0].WithY(M.monkey[0].y + 0.5f) : new V3(0, 0.5f, 0)), 8);
            var monkeyReach = nav.ReachSet(startNode, Agent.Monkey);
            var spawns = M.monkey.Count >= n - 1 ? M.monkey : M.monkey.Concat(Spread(nav, monkeyReach, n, 2, k => OnFloor(w, nav.Y[k]))).ToList();
            var names = Catalog.Names.ToList(); Rng.Shuffle(names);
            int bi = 0;
            int nCubs = n - (monster2 != null ? 2 : 1);
            for (int i = 0; i < nCubs; i++)
            {
                var hu = hm != null && i < hm.Count ? hm[i] : null; bool isP = hm != null ? hu != null : role == "monkey" && i == 0;
                var lb = !isP && opts.bots != null && bi < opts.bots.Count ? opts.bots[bi++] : null;
                var c = MkChar(false, isP, hu != null ? hu.name : isP ? "Bạn" : lb != null ? lb.name : names[i % names.Count]);
                if (isP) { c.fx = hu != null ? hu.fx ?? "base" : opts.fx ?? "base"; c.fur = hu != null ? hu.fur : opts.fur; c.hat = hu != null ? hu.hat : opts.hat; c.scarf = hu != null ? hu.scarf : opts.scarf; c.acc = hu != null ? hu.acc ?? "none" : opts.acc ?? "none"; c.sling = hu != null ? hu.sling ?? "base" : opts.sling ?? "base"; }
                else { c.fur = lb != null ? lb.fur : Catalog.BotFur[Rng.I(Catalog.BotFur.Length)]; c.hat = Rng.F() < 0.7f; c.scarf = Rng.F() < 0.7f; c.acc = Catalog.BotAcc(i); } // bản 31: bot đeo phụ kiện ngẫu nhiên (khoảng 1/3)
                if (hu != null) { c.uid = hu.uid; c.lv = hu.lv; }
                c.pos = spawns.Count > 0 ? spawns[i % spawns.Count] : V3.Zero; c.pos.x += i >= spawns.Count ? Rng.F(-1, 1) : 0;
                c.yaw = Rng.F(TAU);
            }
            if (role == "monster") monster.name = "Bạn";
            if (!(H != null && mi >= 0) && mode != "vuot")
            {
                monster.skin = role == "monster" ? opts.skin ?? "maw" : Rng.Pick(Catalog.BotSkins);
                monster.weap = role == "monster" ? opts.weap ?? "saw" : Rng.Pick(Catalog.BotWeaps);
                if (role == "monster") monster.fx = opts.fx ?? "base";
            }
            player = H != null ? null : chars.FirstOrDefault(c => c.isPlayer);
            if (opts.allBots) foreach (var c in chars) c.bot = true;
            bool vu = mode == "vuot"; // bản 42: Vượt nước không có ná, thùng chuối, chuối, đồ nhặt, tủ, thùng gỗ, thang máy
            // súng
            if (!vu) {
            var guns = (M.gun.Count > 0 ? M.gun.Where(p => !InCageZone(p.x, p.z)).ToList() : Spread(nav, monkeyReach, Tuning.Sling.max, 22)).Take(Tuning.Sling.max);
            foreach (var p in guns) pickups.Add(new Pickup { p = p, on = true, ammo = Tuning.Sling.ammo });
            // thùng gom chuối: dưới sàn, cách xa nhau
            foreach (var p in Spread(nav, monkeyReach, Tuning.BinN, 26, k => OnFloor(w, nav.Y[k]) && nav.HEAD[k] > 2.4f)) bins.Add(new Bin { p = p });
            // chuối
            float area = (w.play.max.x - w.play.min.x) * (w.play.max.z - w.play.min.z);
            int nCoin = Clamp((int)MathF.Round(area / 95), 46, 120);
            var coinPs = M.coin.Count >= 15 ? M.coin : M.coin.Concat(Spread(nav, monkeyReach, nCoin - M.coin.Count, 3.2f)).ToList();
            foreach (var p in coinPs) if (!InCageZone(p.x, p.z)) coins.Add(new Coin { p = p.WithY(p.y + 0.6f), on = true });
            }
            if (mode == "thoat")
            {
                // bản 43: Trốn thoát: mọi trạm của map (Mất Điện có 6), sửa đủ số cần (1–2 khỉ: 2, 3 khỉ: 3, từ 4: 4) là hai cổng có điện và mở; không còn chìa khoá
                var mReach = nav.ReachSet(nav.Nearest(mSpawn.WithY(mSpawn.y + 0.5f), 8), Agent.Monster);
                var tp = M.task.ToList();
                if (tp.Count < 4) tp.AddRange(Spread(nav, mReach, 4 - tp.Count, 14, k => monkeyReach[k] != 0));
                foreach (var p in tp) tasks.Add(new TaskStation { p = p });
                if (w.src != null && w.src.release > 0) releaseT = w.src.release;
            }
            foreach (var b in w.blockers) if (b.kind == 5) b.on = releaseT > 0; // bản 46: cửa lồng quái
            if (vu) { InitVuot(); Init38(); foreach (var c in chars) if (!c.monster) c.yaw = MathF.PI; }
            else { Init11(nav, monkeyReach); Init26(nav, monkeyReach); Init27(nav, monkeyReach); Init38(); Init49(nav, monkeyReach); }
            foreach (var c in chars) { int k = nav.Nearest(c.pos.WithY(c.pos.y + 0.5f), 6); if (k >= 0) c.pos.y = MathF.Max(c.pos.y, nav.Y[k] + 0.02f); }
            var md = Catalog.Mode(mode);
            // bản 45: bỏ dòng giới thiệu chế độ đầu ván (thanh mục tiêu ở trên đã nói)
            UpdateReach();
        }
        public Diff DiffFor(Char c) => (!c.monster) == (role == "monkey") ? ND : D;
        public void ForceOpenExits() { foreach (var s in tasks) { s.done = true; s.prog = 1; } OpenExits(door >= 0 ? new List<int> { door } : null); }

        Char MkChar(bool isMonster, bool isPlayer, string name)
        {
            var c = new Char
            {
                id = chars.Count, monster = isMonster, isPlayer = isPlayer, bot = !isPlayer, name = name,
                r = isMonster ? 0.62f : 0.5f, h = isMonster ? 1.84f : 0.63f, // bản 10: to thêm ~1,15 lần nữa
            };
            c.ai.t = Rng.F(0.3f); c.ai.strafe = Rng.F() < 0.5f ? 1 : -1;
            chars.Add(c);
            return c;
        }
        public static V3 Center(Char c) => new V3(c.pos.x, c.pos.y + c.r + c.h * 0.5f, c.pos.z);
        public static V3 Eye(Char c) => new V3(c.pos.x, c.pos.y + c.r * 2 + c.h * 0.85f, c.pos.z);
        public static V3 Fwd(Char c) => new V3(MathF.Sin(c.yaw), 0, MathF.Cos(c.yaw));
        public static bool IsHunter(Char c) => c.alive && c.monster;
        public static bool IsPrey(Char c) => c.alive && !c.escaped && !c.monster && !c.thrown && !c.jail && c.turnT <= 0;
        void Push(Ev e) => ev.Add(e);
        void Sfx(string n, V3? p) => ev.Add(new Ev("sfx") { n = n, p = p });
        public void Feed(string text, string cls) => ev.Add(new Ev("feed") { text = text, cls = cls });
        void Banner(int to, string text) => ev.Add(new Ev("banner") { to = to, text = text });

        // vùng quái đến được (dùng chung khi nhiều quái đứng trong vùng của nhau)
        void UpdateReach()
        {
            var nav = world.nav;
            if (reachVer != nav.blockVer) { reachVer = nav.blockVer; reachCache.Clear(); }
            var used = new List<byte[]>();
            foreach (var h in chars)
            {
                if (!IsHunter(h)) continue;
                int k = nav.Nearest(h.pos.WithY(h.pos.y + 0.4f), 4); if (k < 0) continue;
                byte[] r = null; foreach (var x in reachCache) if (x.set[k] != 0) { r = x.set; break; }
                if (r == null) { r = nav.ReachSet(k, Agent.Monster); reachCache.Add((reachVer, r)); if (reachCache.Count > 6) reachCache.RemoveAt(0); }
                h.ai.reach = r; if (!used.Contains(r)) used.Add(r);
            }
            if (used.Count == 1) { Array.Copy(used[0], reachUnion, reachUnion.Length); return; }
            Array.Clear(reachUnion, 0, reachUnion.Length);
            foreach (var r in used) for (int i = 0; i < nav.N; i++) if (r[i] != 0) reachUnion[i] = 1;
        }

        // ---------------- vòng mô phỏng
        public void Step(float dt)
        {
            if (over) { t += dt; return; }
            t += dt; left -= dt; frame++;
            thinks = 0; pathIt = 0; StepPatrolJob(); // bản 48: tìm đường đi tuần dở dang của nhịp trước
            foreach (var c in chars) { c.prev = c.pos; c.pyaw = c.yaw; c.pgait = c.gait; }
            if (releaseT > 0) { releaseT -= dt; if (releaseT <= 0) { if (world.src != null && world.src.own) Sfx("cage", chars[0].pos); foreach (var b in world.blockers) if (b.kind == 5) b.on = false; Banner(-1, Catalog.MonsterName.ToUpperInvariant() + " ĐÃ ĐƯỢC THẢ!"); Sfx("roar", chars[0].pos); Push(new Ev("roar") { id = chars[0].id }); } }
            reachT -= dt; if (reachT <= 0) { reachT = 1; if (!Vuot) UpdateReach(); } // bản 47: Vượt nước không dùng vùng quái đi tới (trước tính lại mỗi giây, giật ~10 ms)
            if (revealT > 0) revealT -= dt;
            bellT -= dt;
            if (bellT <= 0 && Vuot) bellT = Tuning.BellEvery; // bản 42: Vượt nước không có chuông
            if (bellT <= 0)
            {
                bellT = Tuning.BellEvery; revealT = Tuning.BellShow;
                Sfx("bell", null); Push(new Ev("bell"));
                foreach (var p in chars) if (p.isPlayer && p.alive && !p.escaped) Banner(p.id, p.monster ? "CHUÔNG! THẤY KHỈ XUYÊN TƯỜNG" : "CHUÔNG! QUÁI ĐANG THẤY BẠN");
            }
            IdleRule(dt); StepVuot(dt); StepLifts(dt);
            foreach (var c in chars)
            {
                if (!c.alive || c.escaped || c.thrown || c.hideIn >= 0) continue;
                if (c.jail || c.turnT > 0) { if (c.bot) AiJail(c, dt); continue; } // bản 49
                if (c.bot) { if (Vuot) { if (c.monster) AiVuotHunter(c, dt); else AiVuotMonkey(c, dt); } else if (c.monster) { AiHunter(c, dt); LiftSteer(c); } else AiMonkey(c, dt); }
            }
            Step11(dt); Step14(dt); Step15(dt); Step26(dt); Step38(dt); Step27(dt); Step49(dt);
            foreach (var c in chars)
            {
                if (!c.alive || c.escaped) continue;
                c.st.alive += dt;
                Tick(ref c.stunT, dt); Tick(ref c.stunImm, dt); Tick(ref c.lungeT, dt); Tick(ref c.lungeCd, dt); Tick(ref c.grabCd, dt); Tick(ref c.attackCd, dt);
                Tick(ref c.roarCd, dt); Tick(ref c.fearT, dt); Tick(ref c.spotT, dt); Tick(ref c.roarT, dt); Tick(ref c.workT, dt); Tick(ref c.fireCd, dt); Tick(ref c.invulnT, dt); Tick(ref c.climbCd, dt); Tick(ref c.leapT, dt); Tick(ref c.mantleT, dt);
                Tick(ref c.emoteT, dt); Tick(ref c.ripT, dt); Tick(ref c.slashT, dt); Tick(ref c.slashCd, dt); Tick(ref c.wallJumpT, dt); Tick(ref c.vaultT, dt);
                Tick(ref c.dashT, dt); Tick(ref c.dashCd, dt); Tick(ref c.flipT, dt); Tick(ref c.tauntCd, dt); Tick(ref c.climbBoostT, dt); Tick(ref c.glideT, dt); Tick(ref c.ripCd, dt); Tick(ref c.rescueT, dt); Tick(ref c.grabT, dt);
                if (c.grabbedBy != null || c.thrown || c.hideIn >= 0 || c.piggyBy != null) { c.ceilT = 0; continue; }
                if (c.vRush != null && RushStep(c, dt)) continue; // bản 42: quái đang lao tới khỉ rơi nước
                if (c.vLureGo && LureStep(c, dt)) continue; // bản 44: quái lao tới chỗ sỏi rơi xuống nước
                if (c.isPlayer) Buffer(c, dt);
                if (c.jail || c.turnT > 0) { c.climbCd = 0.3f; c.inp.jump = c.inp.lunge = c.inp.fire = c.inp.grab = c.inp.slash = c.inp.roar = c.inp.drop = false; c.jumpBuf = 0; } // bản 49: trong lồng chỉ đi lại, đang hoá quái thì đứng yên
                if (Vuot) { if (!c.monster) CtlVuot(c, dt); else CtlVuotHunter(c, dt); }
                else if (!c.monster) CtlMonkey(c, dt); else CtlHunter(c, dt);
                // chuột trái: quái chém (trúng khỉ là nát xác), khỉ đấm vào không khí
                if (c.inp.slash && c.slashCd <= 0 && c.holding == null && c.stunT <= 0 && !(c.ripT > 0) && !(c.monster && !c.infected && releaseT > 0)) Swing(c);
                if (c.slashPend > 0) { c.slashPend -= dt; if (c.slashPend <= 0) SlashHit(c); }
                if (c.inp.fire && c.gun != null) Fire(c, c.inp.aim);
                if (c.inp.drop && c.gun != null) DropGun(c);
                if (c.inp.emote && c.ground && c.holding == null) { c.emoteT = c.emoteT > 0 && c.emoteId == c.inp.emoteId ? 0 : 3; c.emoteId = c.inp.emoteId; if (c.emoteT > 0) Sfx("emote", c.pos); }
                if (c.emoteT > 0 && (Hyp2(c.vel.x, c.vel.z) > 1.2f || !c.ground)) c.emoteT = 0;
            }
            // vật lý: di chuyển, tách nhau, rồi va chạm tường
            foreach (var c in chars)
            {
                if (!c.alive || c.escaped || c.grabbedBy != null || c.thrown || c.hideIn >= 0 || c.piggyBy != null || c.vRush != null || c.vLureGo) continue;
                if (!c.climbing && c.swing < 0 && c.ceilT <= 0) c.vel.y -= Tuning.Gravity * dt * (c.glideT > 0 ? 0.35f : 1);
                if (c.vel.y < -20) c.vel.y = -20;
                int sub = Math.Min(4, (int)MathF.Ceiling(c.vel.Length * dt / (c.r * 0.7f)));
                if (sub > 1) for (int i = 1; i < sub; i++) { c.pos += c.vel * (dt / sub); world.Collide(c); }
                c.pos += c.vel * (sub > 1 ? dt / sub : dt);
            }
            Separate();
            foreach (var c in chars)
            {
                if (!c.alive || c.escaped || c.grabbedBy != null || c.thrown || c.hideIn >= 0 || c.piggyBy != null || c.vRush != null || c.vLureGo) continue;
                bool wasG = c.ground; float vy = c.vel.y;
                world.Collide(c);
                if (!wasG && c.ground && vy < -3) { c.landT = 0.22f; c.landV = MathF.Min(1, -vy / 14); if (c.monster && vy < -7) Sfx("thud", c.pos); else if (vy < -6) Sfx("land", c.pos); }
                if (c.ground) c.airCap = 0;
                if (c.landT > 0) c.landT -= dt;
                c.stride += Hyp2(c.vel.x, c.vel.z) * dt;
                if (c.hasWall && c.ground && !c.climbing && Hyp2(c.vel.x, c.vel.z) > 0.3f) world.StepUp(c, c.vel.x, c.vel.z, 0.6f);
                if (((frame + c.id) % 20) == 0 && world.InsideSolid(Center(c))) Unstick(c);
                var pl = world.play;
                if (c.pos.y < pl.min.y - 6 || c.pos.x < pl.min.x || c.pos.x > pl.max.x || c.pos.z < pl.min.z || c.pos.z > pl.max.z || !c.pos.IsFinite) Respawn(c);
            }
            Grabs();
            HoldKills(dt);
            TickBodies(dt);
            TickCrates(dt); TickMovers(dt); Post26(dt); Post27(dt);
            Flights(dt);
            Items(dt);
            Post11(); Post49();
            foreach (var c in chars) c.inp.ClearEdges();
            CheckEnd();
        }
        // v có nhìn thấy c không (đường nhìn từ mắt v tới thân c, thử thêm tầm máy quay cao hơn đầu và chân c)
        public bool Sees(Char v, Char c, float near = 6, float far = 95)
        {
            if (Concealed(v, c)) return false;
            float d = V3.Dist(c.pos, v.pos);
            if (d < near) return true; if (d > far) return false;
            var a = new V3(v.pos.x, v.pos.y + v.r * 2 + v.h * 0.85f, v.pos.z);
            var b = new V3(c.pos.x, c.pos.y + c.r + c.h, c.pos.z);
            if (world.Los(a, b)) return true;
            a.y += 2.6f; if (world.Los(a, b)) return true;
            b.y = c.pos.y + 0.2f; return world.Los(a, b);
        }
        // khoảng cách tới đối thủ gần nhất (để tim đập / viền đỏ)
        public float NearFoe(Char p)
        {
            float best = 1e9f;
            foreach (var c in chars) { if (!c.alive || c.escaped || c == p || c.monster == p.monster) continue; float d = V3.Dist(c.pos, p.pos); if (d < best) best = d; }
            return best > 1e8f ? -1 : best;
        }
        // bấm vồ / chém sớm hơn lúc hết hồi chiêu một chút thì vẫn ăn: giữ phím 0,18 giây rồi tự bấm hộ
        void Buffer(Char c, float dt)
        {
            const float B = 0.18f; var I = c.inp;
            if (I.grab && c.grabCd > 0 && c.grabCd < B && c.holding == null) c.grabBuf = B;
            if (I.slash && c.slashCd > 0 && c.slashCd < B) c.slashBuf = B;
            if (c.grabBuf > 0) { c.grabBuf -= dt; if (c.grabCd <= 0 && c.holding == null) { I.grab = true; c.grabBuf = 0; } }
            if (c.slashBuf > 0) { c.slashBuf -= dt; if (c.slashCd <= 0) { I.slash = true; c.slashBuf = 0; } }
        }
        static void Tick(ref float v, float dt) { if (v > 0) v -= dt; }

        void Unstick(Char c)
        {
            var nav = world.nav; int k = nav.Nearest(c.pos.WithY(c.pos.y + 0.3f), 6);
            if (k < 0) { Respawn(c); return; }
            c.pos = new V3(nav.X[k], nav.Y[k] + 0.05f, nav.Z[k]); c.vel = V3.Zero; c.climbing = false;
        }
        void Respawn(Char c)
        {
            var nav = world.nav; var M = world.markers;
            V3 p = !c.monster && M.monkey.Count > 0 ? Rng.Pick(M.monkey) : M.monster.Count > 0 ? M.monster[0] : M.monkey.Count > 0 ? M.monkey[0] : V3.Zero;
            int k = nav.Nearest(p.WithY(p.y + 0.4f), 10);
            c.pos = k >= 0 ? new V3(nav.X[k], nav.Y[k] + 0.05f, nav.Z[k]) : p;
            c.vel = V3.Zero; c.climbing = false; c.ai.path = null;
        }
        void Separate()
        {
            var cs = chars;
            for (int i = 0; i < cs.Count; i++)
            {
                var a = cs[i]; if (!a.alive || a.escaped || a.grabbedBy != null || a.thrown || a.hideIn >= 0 || a.piggyBy != null) continue;
                for (int j = i + 1; j < cs.Count; j++)
                {
                    var b = cs[j]; if (!b.alive || b.escaped || b.grabbedBy != null || b.thrown || b.hideIn >= 0 || b.piggyBy != null) continue;
                    if (a.jail != b.jail) continue; if (a.holding == b || b.holding == a) continue;
                    if (Vuot && a.monster != b.monster) continue; // bản 44d: Vượt nước: quái không đẩy được khỉ trên bờ xuống nước
                    float dx = b.pos.x - a.pos.x, dz = b.pos.z - a.pos.z, R = a.r + b.r;
                    if (MathF.Abs(dx) > R || MathF.Abs(dz) > R) continue;
                    float ya = a.pos.y + a.r * 2 + a.h, yb = b.pos.y + b.r * 2 + b.h;
                    if (a.pos.y > yb - 0.2f || b.pos.y > ya - 0.2f) continue;
                    float d = Hyp2(dx, dz); if (d >= R) continue;
                    float nx, nz; if (d < 1e-4f) { float an = Rng.F(TAU); nx = MathF.Cos(an); nz = MathF.Sin(an); d = 0; } else { nx = dx / d; nz = dz / d; }
                    float ma = a.monster ? 3 : 1, mb = b.monster ? 3 : 1, ov = R - d;
                    float fa = mb / (ma + mb), fb = ma / (ma + mb);
                    a.pos.x -= nx * ov * fa; a.pos.z -= nz * ov * fa; b.pos.x += nx * ov * fb; b.pos.z += nz * ov * fb;
                }
            }
        }
    }
}
