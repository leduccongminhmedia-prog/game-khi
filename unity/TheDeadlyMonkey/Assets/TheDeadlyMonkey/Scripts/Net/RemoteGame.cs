// Ván online ở máy người chơi: KHÔNG chạy luật chơi. Máy này dựng một "bản sao" ván đấu trên cùng bản đồ,
// rồi mỗi ảnh chụp máy chủ gửi về (20 lần/giây) thì chép trạng thái vào bản sao để vẽ.
// Nhân vật người khác được nội suy chậm 100 ms cho mượt; nhân vật của mình chậm 50 ms.
using System.Collections.Generic;
using TDM.Core;
using UnityEngine;
using V3 = TDM.Core.V3;
using Char = TDM.Core.Char;

namespace TDM.Client
{
    public class RemoteGame
    {
        const float DELAY = 0.1f, DELAY_ME = 0.075f; // bản 21: 0,05 đúng bằng nhịp gói 20/giây nên hay thiếu gói sau → đứng rồi nhảy (lao trông giật)
        class Snap { public double gt; public List<object> c; }
        public readonly Game G; public readonly JObj init; public JObj end; public bool gotOver;
        readonly List<Snap> snaps = new List<Snap>(); double? offset;
        // bản 26: bản phát lại dùng đồng hồ riêng (tua nhanh, tạm dừng); ván thật dùng giờ máy
        public System.Func<double> clock; public bool replay;
        double Now => clock != null ? clock() : Time.realtimeSinceStartupAsDouble;
        // bản 26: độ trễ nội suy tự tăng khi mạng chập chờn (gói tới không đều), để hình vẫn mượt
        public float jitter, gapMax; double lastArrive; public float delayNow = DELAY;

        public RemoteGame(World world, JObj init)
        {
            this.init = init;
            int n = Json.I(init.GetValueOrDefault("n"), 10);
            G = new Game(world, new GameOpts { mode = Json.S(init.GetValueOrDefault("mode")) ?? "song", diff = Json.S(init.GetValueOrDefault("diff")) ?? "vua", players = n, role = "monkey" });
            G.ev.Clear();
            int me = Json.I(init.GetValueOrDefault("me"), -1);
            var chars = Json.A(init.GetValueOrDefault("chars"));
            if (chars != null) foreach (var o in chars)
                {
                    var d = o as JObj; if (d == null) continue; int id = Json.I(d.GetValueOrDefault("id"), -1);
                    if (id < 0 || id >= G.chars.Count) continue; var c = G.chars[id];
                    c.name = Json.S(d.GetValueOrDefault("name")) ?? c.name;
                    long uid = (long)Json.Num(d.GetValueOrDefault("uid")); c.uid = uid > 0 ? uid.ToString() : null;
                    c.fur = Json.S(d.GetValueOrDefault("fur")) ?? c.fur; c.hat = Json.B(d.GetValueOrDefault("hat")); c.scarf = Json.B(d.GetValueOrDefault("scarf")); c.acc = Json.S(d.GetValueOrDefault("acc")) ?? "none"; c.sling = Json.S(d.GetValueOrDefault("sling")) ?? "base";
                    if (d.GetValueOrDefault("skin") is string sk) c.skin = sk; if (d.GetValueOrDefault("weap") is string wp) c.weap = wp; if (d.GetValueOrDefault("fx") is string fx) c.fx = fx;
                    c.monster = Json.S(d.GetValueOrDefault("kind")) == "monster";
                    c.isPlayer = id == me; c.bot = uid <= 0; c.netHide = false;
                    c.prev = c.pos; c.pyaw = c.yaw; c.pgait = 0;
                }
            G.player = me >= 0 && me < G.chars.Count ? G.chars[me] : null;
            G.role = G.player != null ? G.player.Kind : "monkey";
            G.coins.Clear(); foreach (var p in Vs(init.GetValueOrDefault("coins"))) G.coins.Add(new Coin { p = p, on = true });
            G.bins.Clear(); foreach (var p in Vs(init.GetValueOrDefault("bins"))) G.bins.Add(new Bin { p = p });
            G.tasks.Clear(); foreach (var p in Vs(init.GetValueOrDefault("tasks"))) G.tasks.Add(new TaskStation { p = p });
            G.pickups.Clear(); G.bodies.Clear(); G.door = Json.I(init.GetValueOrDefault("door"), -1); G.t = Json.F(init.GetValueOrDefault("gameT"));
            // bản 11: tủ trốn do máy chủ đặt
            G.lockers.Clear(); G.smokes.Clear();
            var lk = Json.A(init.GetValueOrDefault("lk"));
            if (lk != null) foreach (var o in lk) { var a = Json.A(o); if (a == null || a.Count < 4) continue; G.lockers.Add(new Locker { p = new V3(Json.F(a[0]), Json.F(a[1]), Json.F(a[2])), yaw = Json.F(a[3]), hp = a.Count >= 5 ? Json.I(a[4]) : Tuning.LockerHp }); }
            if (Json.IsInt(init.GetValueOrDefault("sc"))) G.startCubs = Json.I(init["sc"]);
            Init26(init);
        }
        // bản 26: thùng gỗ, thang máy, nắp cống, vũng nước do máy chủ đặt (bỏ những thứ bản sao tự đặt)
        void Init26(JObj init)
        {
            G.world.blockers.RemoveAll(b => b.kind == 2 || b.kind == 4); G.crates.Clear(); G.elevs.Clear(); G.hatches.Clear(); G.puddles.Clear();
            G.cardOn = false; G.cardBy = null; G.traitorC = null; G.scents.Clear(); G.hazes.Clear();
            foreach (var c in G.chars) { c.traitor = false; c.card = false; c.crate = -1; }
            G.challenge = Json.S(init.GetValueOrDefault("chal")); // bản 27
            var el = Json.A(init.GetValueOrDefault("el0")); if (el != null) foreach (var o in el) { var a = Json.A(o); if (a != null && a.Count >= 4) G.AddElev(new V3(Json.F(a[0]), Json.F(a[1]), Json.F(a[2])), Json.F(a[3])); }
            var hc = Json.A(init.GetValueOrDefault("hc0")); if (hc != null) foreach (var o in hc) { var a = Json.A(o); if (a != null && a.Count >= 2) G.hatches.Add(new Hatch { p = new V3(Json.F(a[0]), 0, Json.F(a[1])) }); }
            var pd = Json.A(init.GetValueOrDefault("pd")); if (pd != null) foreach (var o in pd) { var a = Json.A(o); if (a != null && a.Count >= 3) G.puddles.Add(new[] { Json.F(a[0]), Json.F(a[1]), Json.F(a[2]) }); }
            G.exitLock = new float[G.world.markers.exit.Count];
            // bản 49: lồng, cây thông, quà
            G.gifts.Clear(); G.needGifts = G.gaveGifts = 0; G.cageProg = 0; foreach (var c in G.chars) { c.jail = false; c.gift = -1; c.caught = 0; c.turnT = 0; }
            G.rules49 = Json.B(init.GetValueOrDefault("r49")); if (!G.rules49) G.hasCage = false;
            ApplyGifts(Json.A(init.GetValueOrDefault("gf0")));
            ApplyCrates(Json.A(init.GetValueOrDefault("cr0")));
        }
        void ApplyGifts(List<object> gf)
        {
            if (gf == null || gf.Count < 2) return;
            G.needGifts = Json.I(gf[0]); G.gaveGifts = Json.I(gf[1]);
            for (int i = 2; i < gf.Count; i++)
            {
                var a = Json.A(gf[i]); if (a == null || a.Count < 3) continue; int id = Json.I(a[0]); if (id < 0 || id > 99) continue;
                while (G.gifts.Count <= id) G.gifts.Add(new Gift { id = G.gifts.Count, st = 2 });
                var g = G.gifts[id]; g.st = Json.I(a[1]); g.by = Json.I(a[2], -1); if (g.by >= G.chars.Count) g.by = -1; if (a.Count >= 6) g.p = new V3(Json.F(a[3]), Json.F(a[4]), Json.F(a[5]));
            }
        }
        void ApplyCrates(List<object> cr)
        {
            if (cr == null) return;
            foreach (var c in G.chars) c.crate = -1;
            foreach (var o in cr)
            {
                var a = Json.A(o); if (a == null || a.Count < 7) continue; int id = Json.I(a[0]);
                Crate k = null; foreach (var x in G.crates) if (x.id == id) { k = x; break; }
                var p = new V3(Json.F(a[3]), Json.F(a[4]), Json.F(a[5]));
                if (k == null) k = G.AddCrate(p, id);
                k.st = Json.I(a[1]); k.by = Json.I(a[2], -1); k.p = p; k.yaw = Json.F(a[6]); k.b.on = k.st == 0; Game.SetCrateBox(k);
                if (k.st == 1 && k.by >= 0 && k.by < G.chars.Count) G.chars[k.by].crate = k.id;
            }
        }
        // bản 38: đồ dời được (máy chủ chỉ gửi đồ đã rời chỗ cũ)
        void ApplyMovers(List<object> mv)
        {
            if (mv == null) return;
            var seen = new HashSet<int>();
            foreach (var c in G.chars) c.mover = -1;
            foreach (var o in mv)
            {
                var a = Json.A(o); if (a == null || a.Count < 9) continue; int id = Json.I(a[0]); if (id < 0 || id >= G.movers.Count) continue;
                var m = G.movers[id]; seen.Add(id);
                m.st = Json.I(a[1]); m.by = Json.I(a[2], -1); m.p = new V3(Json.F(a[3]), Json.F(a[4]), Json.F(a[5])); m.yaw = Json.F(a[6]); m.fallen = Json.I(a[7]) == 1; m.tipYaw = Json.F(a[8]); m.v = V3.Zero;
                if (m.st == 1 && m.by >= 0 && m.by < G.chars.Count) G.chars[m.by].mover = m.id;
            }
            foreach (var m in G.movers) if (!seen.Contains(m.id)) { m.st = 0; m.by = -1; m.p = m.home; m.yaw = 0; m.fallen = false; m.v = V3.Zero; }
        }
        void Apply26(JObj g)
        {
            ApplyCrates(Json.A(g.GetValueOrDefault("cr")));
            ApplyMovers(Json.A(g.GetValueOrDefault("mv")));
            ApplyGifts(Json.A(g.GetValueOrDefault("gf"))); G.cageProg = Json.F(g.GetValueOrDefault("cg"));
            if (g.GetValueOrDefault("tw") is string tw) for (int i = 0; i < G.world.thin.Count && i < tw.Length; i++) G.world.thin[i].on = tw[i] == '1';
            var el = Json.A(g.GetValueOrDefault("el")); if (el != null) for (int i = 0; i < el.Count && i < G.elevs.Count; i++) { var a = Json.A(el[i]); if (a == null || a.Count < 3) continue; var e = G.elevs[i]; e.st = Json.I(a[0]); e.t = Json.F(a[1]); e.lockT = Json.F(a[2]); e.door.on = e.st != 1; }
            var hh = Json.A(g.GetValueOrDefault("hh")); if (hh != null) for (int i = 0; i < hh.Count && i < G.hatches.Count; i++) { var a = Json.A(hh[i]); if (a == null || a.Count < 3) continue; G.hatches[i].prog = Json.F(a[0]); G.hatches[i].open = Json.I(a[1]) == 1; G.hatches[i].lockT = Json.F(a[2]); }
            var cd = Json.A(g.GetValueOrDefault("cd")); if (cd != null && cd.Count >= 5) { G.cardOn = Json.I(cd[0]) == 1; G.cardP = new V3(Json.F(cd[1]), Json.F(cd[2]), Json.F(cd[3])); int b = Json.I(cd[4], -1); G.cardBy = b >= 0 && b < G.chars.Count ? G.chars[b] : null; }
            var xl = Json.A(g.GetValueOrDefault("xl")); for (int i = 0; i < G.exitLock.Length; i++) G.exitLock[i] = xl != null && i < xl.Count ? Json.F(xl[i]) : 0;
            var hz = Json.A(g.GetValueOrDefault("hz")); G.hazes.Clear(); if (hz != null) foreach (var o in hz) { var a = Json.A(o); if (a != null && a.Count >= 5) G.hazes.Add(new Haze { p = new V3(Json.F(a[0]), 0, Json.F(a[1])), r = Json.F(a[2]), t = Json.F(a[3]), max = Json.F(a[4]) }); }
            var sn = Json.A(g.GetValueOrDefault("sn")); if (sn != null) { G.scents.Clear(); foreach (var o in sn) { var a = Json.A(o); if (a != null && a.Count >= 4) G.scents.Insert(0, new Scent { p = new V3(Json.F(a[0]), Json.F(a[1]), Json.F(a[2])), t = G.t - Json.F(a[3]) }); } }
            if (Json.IsInt(g.GetValueOrDefault("tt"))) { int t = Json.I(g["tt"]); if (t >= 0 && t < G.chars.Count && G.traitorC != G.chars[t]) { if (G.traitorC != null) G.traitorC.traitor = false; G.traitorC = G.chars[t]; G.traitorC.traitor = true; } }
        }
        static IEnumerable<V3> Vs(object o) { var l = Json.A(o); if (l == null) yield break; foreach (var x in l) { var v = Proto.Vec(x); if (v.HasValue) yield return v.Value; } }

        // nhận một ảnh chụp: phần chung áp ngay, vị trí nhân vật đợi nội suy
        public void OnSnapshot(JObj m)
        {
            double gt = Json.Num(m.GetValueOrDefault("gt")), now = Now;
            if (replay) offset = 0;
            else
            {
                offset = offset == null ? gt - now : offset + (gt - now - offset.Value) * 0.1;
                if (gt - now > offset.Value + 0.25) offset = gt - now; // gói tới sớm hẳn: bắt kịp
                // bản 26: đo độ chập chờn (gói tới lệch so với nhịp 20 gói/giây) để nới độ trễ nội suy
                double rt = Time.realtimeSinceStartupAsDouble;
                if (lastArrive > 0) { float gap = (float)(rt - lastArrive); jitter = Mathf.Lerp(jitter, Mathf.Abs(gap - 1f / Proto.SNAP_HZ), 0.1f); gapMax = Mathf.Max(gapMax * 0.995f, gap); }
                lastArrive = rt;
                delayNow = Mathf.Lerp(delayNow, Mathf.Clamp(DELAY + jitter * 2.5f, DELAY, 0.3f), 0.05f);
            }
            var cs = Json.A(m.GetValueOrDefault("c")) ?? new List<object>();
            snaps.Add(new Snap { gt = gt, c = cs }); if (snaps.Count > 40) snaps.RemoveAt(0);
            if (m.GetValueOrDefault("g") is JObj g)
            {
                G.left = Json.F(g.GetValueOrDefault("l")); G.releaseT = Json.F(g.GetValueOrDefault("rl")); G.revealT = Json.F(g.GetValueOrDefault("rv"));
                bool eo = Json.B(g.GetValueOrDefault("eo"));
                G.exitsOpen = eo; G.escaped = Json.I(g.GetValueOrDefault("esc"));
                var oi = Json.A(g.GetValueOrDefault("oi")); G.openIdx.Clear(); if (oi != null) foreach (var x in oi) G.openIdx.Add(Json.I(x));
                if (Json.IsInt(g.GetValueOrDefault("d"))) G.door = Json.I(g["d"]);
                var tk = Json.A(g.GetValueOrDefault("tk"));
                if (tk != null) for (int i = 0; i < tk.Count && i < G.tasks.Count; i++) { var t = Json.A(tk[i]); if (t == null || t.Count < 3) continue; G.tasks[i].prog = Json.F(t[0]); G.tasks[i].done = Json.B(t[1]); G.tasks[i].who = Json.I(t[2]); }
                var ky = Json.A(g.GetValueOrDefault("ky"));
                if (ky != null && ky.Count >= 6)
                {
                    G.keyOn = Json.I(ky[0]) == 1; G.keyP = new V3(Json.F(ky[1]), Json.F(ky[2]), Json.F(ky[3]));
                    int kb = Json.I(ky[4], -1); G.keyBy = kb >= 0 && kb < G.chars.Count ? G.chars[kb] : null; G.powered = Json.I(ky[5]) == 1;
                }
                var bp = Json.A(g.GetValueOrDefault("bp"));
                if (bp != null) for (int i = 0; i < bp.Count && i < G.bins.Count; i++) G.bins[i].pulse = Json.F(bp[i]);
                if (g.GetValueOrDefault("dr") is string dr) for (int i = 0; i < G.world.doors.Count && i < dr.Length; i++) { var dd = G.world.doors[i]; dd.st = dr[i] - '0'; dd.b.on = dd.st == 1; }
                var ge = Json.A(g.GetValueOrDefault("ge")); if (ge != null && ge.Count >= 2) { G.gevKind = Json.S(ge[0]); G.gevT = Json.F(ge[1]); } else G.gevKind = null;
                var tr = Json.A(g.GetValueOrDefault("tr")); G.traps.Clear(); if (tr != null) for (int i = 0; i + 2 < tr.Count; i += 3) G.traps.Add(new Trap { p = new V3(Json.F(tr[i]), Json.F(tr[i + 1]), Json.F(tr[i + 2])) });
                Apply26(g);
                if (g.GetValueOrDefault("co") is string co) for (int i = 0; i < G.coins.Count && i < co.Length; i++) G.coins[i].on = co[i] == '1';
                var bd = Json.A(g.GetValueOrDefault("bd")); // bản 24: xác / cánh tay rời
                if (bd != null)
                {
                    var keep = new List<Body>(bd.Count);
                    foreach (var o in bd)
                    {
                        var a = Json.A(o); if (a == null || a.Count < 10) continue;
                        int id = Json.I(a[0]); Body b = null; foreach (var x in G.bodies) if (x.id == id) { b = x; break; }
                        b = b ?? new Body { id = id };
                        b.kind = Json.I(a[1]); b.cub = Json.I(a[2]); b.side = Json.I(a[3]); b.off = Json.I(a[4]); b.by = Json.I(a[5], -1);
                        b.p = new V3(Json.F(a[6]), Json.F(a[7]), Json.F(a[8])); b.yaw = Json.F(a[9]); keep.Add(b);
                    }
                    G.bodies.Clear(); G.bodies.AddRange(keep);
                }
                var pk = Json.A(g.GetValueOrDefault("pk"));
                if (pk != null)
                {
                    while (G.pickups.Count < pk.Count) G.pickups.Add(new Pickup());
                    while (G.pickups.Count > pk.Count) G.pickups.RemoveAt(G.pickups.Count - 1);
                    for (int i = 0; i < pk.Count; i++) { var a = Json.A(pk[i]); if (a == null || a.Count < 4) continue; G.pickups[i].on = Json.B(a[0]); G.pickups[i].p = new V3(Json.F(a[1]), Json.F(a[2]), Json.F(a[3])); G.pickups[i].kind = a.Count >= 5 ? Json.I(a[4]) : 0; }
                }
            }
            var P = G.player; var me = Json.A(m.GetValueOrDefault("me"));
            if (P != null && me != null && me.Count >= 7)
            {
                P.stamina = Json.F(me[0]); P.slashCd = Json.F(me[1]); P.dashCd = Json.F(me[2]);
                P.lungeCd = Json.F(me[3]); P.roarCd = Json.F(me[4]); myAmmo = Json.I(me[5]); P.escapeBar = Json.F(me[6]);
                P.netFoe = me.Count >= 8 ? Json.F(me[7]) : -1;
                if (me.Count >= 11) { P.item = Json.I(me[8]); P.pingCd = Json.F(me[9]); P.hideT = Json.F(me[10]); }
                if (me.Count >= 12) P.skillCd = Json.F(me[11]);
                if (me.Count >= 13) P.stones = Json.I(me[12]);
            }
            var ev = Json.A(m.GetValueOrDefault("ev"));
            if (ev != null) foreach (var e in ev)
                {
                    var x = Proto.ReadEvent(e); G.ev.Add(x);
                    // bản 11: khói và cửa tủ cũng cần ở bản sao để vẽ và để bản đồ nhỏ biết bị che
                    if (x.type == "smoke" && x.p.HasValue) G.smokes.Add(new Smoke { p = x.p.Value, t = Tuning.SmokeT });
                    if (x.type == "locker" && x.idx != null && x.idx.Length > 0 && x.idx[0] >= 0 && x.idx[0] < G.lockers.Count) G.lockers[x.idx[0]].openT = 0.7f;
                    if (x.type == "lockhit" && x.idx != null && x.idx.Length > 0 && x.idx[0] >= 0 && x.idx[0] < G.lockers.Count) { G.lockers[x.idx[0]].hp = x.s; G.lockers[x.idx[0]].openT = 0.35f; }
                }
            if (m.GetValueOrDefault("over") is JObj ov && !G.over)
            {
                G.over = true; G.overWin = Json.S(ov.GetValueOrDefault("win")); G.overWhy = Json.S(ov.GetValueOrDefault("why")); G.overAt = Json.F(ov.GetValueOrDefault("at")); gotOver = true;
            }
            // trạng thái rời rạc lấy ngay từ gói mới nhất
            foreach (var a in cs) ApplyFlags(Json.A(a));
        }
        int myAmmo;
        static float At(List<object> a, int i) => i < a.Count ? Json.F(a[i]) : 0;
        void ApplyFlags(List<object> a)
        {
            if (a == null || a.Count < 2) return;
            int id = Json.I(a[0], -1); if (id < 0 || id >= G.chars.Count) return; var c = G.chars[id];
            int f = Json.I(a[1]);
            c.alive = (f & Proto.F_ALIVE) != 0; c.escaped = (f & Proto.F_ESCAPED) != 0;
            bool wasInf = c.infected; c.infected = (f & Proto.F_INFECTED) != 0;
            c.monster = (f & Proto.F_MONSTER) != 0;
            if (c.infected && !wasInf) { c.r = 0.56f; c.h = 1.03f; }
            c.netHide = (f & Proto.F_HIDE) != 0;
            if (!c.alive || c.escaped || c.netHide) { c.jail = false; c.turnT = 0; c.gift = -1; }
            if (a.Count <= 2) return;
            c.climbing = (f & Proto.F_CLIMBING) != 0; c.ground = (f & Proto.F_GROUND) != 0; c.bot = (f & Proto.F_BOT) != 0;
            if ((f & Proto.F_GUN) != 0) { c.gun = c.gun ?? new Gun(); if (c == G.player) c.gun.ammo = myAmmo; } else c.gun = null;
            c.inp.sprint = (f & Proto.F_SPRINT) != 0;
            int gr = (int)At(a, 11), ho = (int)At(a, 12);
            c.grabbedBy = gr > 0 && gr - 1 < G.chars.Count ? G.chars[gr - 1] : null; c.holding = ho > 0 && ho - 1 < G.chars.Count ? G.chars[ho - 1] : null;
            float wx = At(a, 13), wz = At(a, 14);
            c.lastN = new V3(wx, 0, wz); c.hasWall = (f & Proto.F_WALL) != 0; if (c.hasWall) c.wallN = new V3(wx, 0, wz);
            c.arms = 2 - (int)At(a, 15); c.carry = (int)At(a, 16);
            c.stunT = At(a, 17); c.landT = At(a, 18); c.landV = At(a, 19); c.lungeT = At(a, 20); c.slashT = At(a, 21); c.ripT = At(a, 22); c.flipT = At(a, 23);
            c.emoteT = At(a, 24); c.invulnT = At(a, 25); c.mantleT = At(a, 26); c.attackCd = At(a, 27);
            c.hand2 = (f & Proto.F_HAND2) != 0; c.thrown = (f & Proto.F_THROWN) != 0; c.swing = (f & Proto.F_SWING) != 0 ? 0 : -1; c.tired = (f & Proto.F_TIRED) != 0;
            c.killK = (int)At(a, 28); float ku = At(a, 29); c.killD = 1; c.killT = c.killK != 0 ? 1 - ku : 0; c.limb = (int)At(a, 30);
            c.fearT = At(a, 31); c.spotT = At(a, 32); c.dashT = At(a, 33); c.roarT = At(a, 34); c.workT = At(a, 35);
            c.hideIn = (int)At(a, 36) - 1; c.blindT = At(a, 37); c.invisT = At(a, 38); if (c != G.player) c.item = (int)At(a, 39); c.emoteId = (int)At(a, 40); c.senseT = At(a, 41);
            c.jailT = At(a, 42); c.jail = c.jailT > 0; c.turnT = At(a, 43); c.gift = (int)At(a, 44) - 1; c.caught = (int)At(a, 45); // bản 49
            c.vel = new V3(At(a, 5), At(a, 6), At(a, 7));
            c.card = (f & Proto26.F_CARD) != 0;
            c.radio = (f & Proto26.F_RADIO) != 0; c.carried = (f & Proto26.F_CARRIED) != 0; c.carrying = (f & Proto26.F_CARRYING) != 0; c.ceilT = (f & Proto26.F_CEIL) != 0 ? 1 : 0; // bản 27
        }

        static float Ang(float a, float b, float t) { float d = (b - a) % (Mathf.PI * 2); if (d > Mathf.PI) d -= Mathf.PI * 2; if (d < -Mathf.PI) d += Mathf.PI * 2; return a + d * t; }
        // mỗi khung hình: đặt nhân vật theo giờ máy chủ trừ độ trễ, nội suy giữa hai gói
        public void Tick()
        {
            if (snaps.Count == 0 || offset == null) return;
            float fdt = Time.deltaTime;
            foreach (var s in G.smokes) s.t -= fdt; G.smokes.RemoveAll(s => s.t <= 0);
            foreach (var l in G.lockers) if (l.openT > 0) l.openT -= fdt;
            double now = Now + offset.Value;
            G.t = Mathf.Max(G.t, (float)(now - DELAY_ME));
            foreach (var c in G.chars)
            {
                double t = now - (c == G.player ? Mathf.Max(DELAY_ME, delayNow - 0.025f) : delayNow);
                Snap s0 = null, s1 = null; List<object> a0 = null, a1 = null;
                for (int i = snaps.Count - 1; i >= 0; i--)
                {
                    var a = Find(snaps[i].c, c.id); if (a == null || a.Count <= 2) continue;
                    if (snaps[i].gt <= t) { s0 = snaps[i]; a0 = a; break; }
                    s1 = snaps[i]; a1 = a;
                }
                if (a0 == null && a1 == null) continue;
                float x, y, z, yaw, gait, stride;
                if (a0 != null && a1 != null)
                {
                    float k = Mathf.Clamp01((float)((t - s0.gt) / System.Math.Max(1e-3, s1.gt - s0.gt)));
                    bool far = Mathf.Sqrt(Sq(At(a1, 2) - At(a0, 2)) + Sq(At(a1, 4) - At(a0, 4))) > 6; // nhảy vọt (hồi sinh, bị kéo): không nội suy
                    float kk = far ? 1 : k;
                    x = Mathf.Lerp(At(a0, 2), At(a1, 2), kk); y = Mathf.Lerp(At(a0, 3), At(a1, 3), kk); z = Mathf.Lerp(At(a0, 4), At(a1, 4), kk);
                    yaw = Ang(At(a0, 8), At(a1, 8), kk); gait = Mathf.Lerp(At(a0, 9), At(a1, 9), kk); stride = Mathf.Lerp(At(a0, 10), At(a1, 10), kk);
                    if (Mathf.Abs(At(a1, 9) - At(a0, 9)) > 0.5f) gait = At(a1, 9);
                }
                else
                {
                    var a = a0 ?? a1; x = At(a, 2); y = At(a, 3); z = At(a, 4); yaw = At(a, 8); gait = At(a, 9); stride = At(a, 10);
                    // bản 21: gói sau chưa tới thì đi tiếp theo vận tốc gói trước (tối đa 0,12 giây) thay vì đứng chờ rồi nhảy
                    if (a0 != null) { float ex = Mathf.Clamp((float)(t - s0.gt), 0, 0.25f); x += At(a, 5) * ex; z += At(a, 7) * ex; y += Mathf.Max(-0.5f, At(a, 6) * ex); }
                }
                c.pos = new V3(x, y, z); c.yaw = yaw; c.gait = gait; c.stride = stride;
                c.prev = c.pos; c.pyaw = c.yaw; c.pgait = c.gait;
            }
        }
        static float Sq(float v) => v * v;
        static List<object> Find(List<object> cs, int id) { foreach (var o in cs) { var a = o as List<object>; if (a != null && a.Count > 0 && Json.I(a[0], -1) == id) return a; } return null; }
    }
}
