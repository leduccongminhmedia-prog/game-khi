// Bản 26: luật mới dùng được trên mọi map.
// - Thùng gỗ dời được: khỉ con bê lên (nút Dùng), đặt chặn cửa, chồng lên nhau để trèo, ném (nút Đánh) trúng quái thì quái choáng.
//   Quái chém hoặc vồ trúng thùng là thùng vỡ (45 giây sau có thùng mới ở chỗ cũ).
// - Tường mỏng: quái chém / vồ là sập, mở đường tắt. Lỗ thông gió thấp: chỉ khỉ con chui lọt (do hình khối của map).
// - Thêm lối thoát: thang máy cần thẻ riêng (mở 15 giây rồi đi mất), nắp cống phải cạy 8 giây (vừa cạy vừa gây tiếng động).
// - Vệt mùi: khỉ con đi qua để lại vệt, quái nhìn thấy mờ mờ; lội nước hay trốn trong tủ thì mất dấu.
// - Khỉ phản bội (tuỳ chọn phòng): một khỉ con theo phe quái, khoá cửa thoát 15 giây hoặc phá tường mỏng mở đường cho quái.
// - Thời tiết trong toà nhà: vũng nước dột làm sàn trơn, phòng khói thỉnh thoảng phun khói che tầm nhìn.
// - Chống kẹt: nhân vật lọt vào khối hoặc kẹt cứng quá 3 giây thì tự được đẩy ra chỗ trống gần nhất.
using System;
using System.Collections.Generic;
using System.Linq;
using static TDM.Core.MathX;

namespace TDM.Core
{
    public class Crate { public int id, by = -1, st, thrower = -1; public V3 p, v, home; public float yaw, spin, t; public Blocker b; } // st: 0 nằm yên, 1 đang bê, 2 đang bay, 3 vỡ
    public class Elev { public V3 p; public float yaw, t, lockT; public int st, rode; public List<Blocker> walls = new List<Blocker>(); public Blocker door; } // st: 0 đóng (cần thẻ), 1 mở, 2 đã đi
    public class Hatch { public V3 p; public float prog, lockT; public bool open; public int who; }
    public class Scent { public V3 p; public float t; }
    public class Haze { public V3 p; public float r, t, max; }

    public partial class Game
    {
        public List<Crate> crates = new List<Crate>(); public List<Elev> elevs = new List<Elev>(); public List<Hatch> hatches = new List<Hatch>();
        public List<Scent> scents = new List<Scent>(); public List<Haze> hazes = new List<Haze>(); public List<float[]> puddles = new List<float[]>();
        public bool cardOn; public V3 cardP; public Char cardBy; public Char traitorC;
        public float[] exitLock = new float[0]; // khoá cửa thoát (giây còn lại) theo chỉ số cửa
        float[] hazeNext = new float[0]; int crateNext;
        public const float CRATE = 1.0f, ELEV_OPEN = 15, HATCH_PRY = 10, ELEV_CAP = 2, LOCK_T = 15, BETRAY_CD = 40, BETRAY_HOLD = 2.5f, STUCK_T = 3;

        // ---------------- đặt đồ lúc vào ván
        void Init26(Nav nav, byte[] monkeyReach)
        {
            var M = world.markers;
            V3 start = M.monkey.Count > 0 ? M.monkey[0] : V3.Zero;
            var keepOff = new List<V3>(); keepOff.AddRange(M.exit.Select(e => e.p)); keepOff.AddRange(tasks.Select(s => s.p)); keepOff.AddRange(lockers.Select(l => l.p));
            bool Clear(int k, float d) => keepOff.All(q => Hyp2(nav.X[k] - q.x, nav.Z[k] - q.z) > d);
            // bản 43: Sống sót không còn lối thoát phụ (thang máy, thẻ, nắp cống); Trốn thoát chỉ thoát qua cổng; map tự có đồ (Mất Điện) không rải thêm thùng / vũng nước
            bool side = mode != "song" && mode != "thoat", own = world.src != null && world.src.own;
            // thùng gỗ
            var cp = own ? new List<V3>() : M.crates.Count > 0 ? M.crates.ToList() : Spread(nav, monkeyReach, 9, 12, k => OnFloor(world, nav.Y[k]) && nav.HEAD[k] > 3 && nav.ok[k] == 1 && nav.pen[k] < 0.5f && Clear(k, 5));
            foreach (var p in cp) AddCrate(p);
            // thang máy: map có chỗ đặt sẵn, Tầng 0 thì tìm chỗ trống 6 x 6 m
            if (!side) { }
            else if (M.elev.Count > 0) foreach (var e in M.elev) AddElev(e.p, e.yaw);
            else
            {
                var cand = Spread(nav, monkeyReach, 40, 6, k => OnFloor(world, nav.Y[k], 0.3f) && nav.HEAD[k] > 5 && nav.ok[k] == 1 && Clear(k, 12) && Hyp2(nav.X[k] - start.x, nav.Z[k] - start.z) > 30);
                foreach (var p in cand)
                {
                    var o = new V3(p.x, p.y + 1.2f, p.z); float bestF = -1, yaw = 0; bool ok = true;
                    for (int d = 0; d < 4; d++)
                    {
                        var dir = new V3(MathF.Sin(d * MathF.PI / 2), 0, MathF.Cos(d * MathF.PI / 2));
                        float h = world.RayHit(o, dir, 8); if (h < 3.2f) { ok = false; break; }
                        if (h > bestF) { bestF = h; yaw = d * MathF.PI / 2; }
                    }
                    if (!ok || world.RayHit(o, V3.Up, 6) < 4.5f) continue;
                    AddElev(new V3(p.x, p.y, p.z), yaw); break;
                }
            }
            if (elevs.Count > 0)
            {
                var e0 = elevs[0];
                var kp = Spread(nav, monkeyReach, 1, 1, k => OnFloor(world, nav.Y[k]) && Hyp2(nav.X[k] - e0.p.x, nav.Z[k] - e0.p.z) > 30 && Hyp2(nav.X[k] - start.x, nav.Z[k] - start.z) > 14 && Clear(k, 4));
                if (kp.Count == 0) kp = Spread(nav, monkeyReach, 1, 1, k => OnFloor(world, nav.Y[k]) && Hyp2(nav.X[k] - e0.p.x, nav.Z[k] - e0.p.z) > 16);
                if (kp.Count > 0) { cardP = kp[0]; cardOn = true; }
            }
            // nắp cống
            var hp = !side ? new List<V3>() : M.hatch.Count > 0 ? M.hatch.ToList() : Spread(nav, monkeyReach, 2, 30, k => OnFloor(world, nav.Y[k], 0.3f) && nav.HEAD[k] > 3 && nav.ok[k] == 1 && Clear(k, 10) && Hyp2(nav.X[k] - start.x, nav.Z[k] - start.z) > 26);
            foreach (var p in hp) hatches.Add(new Hatch { p = new V3(p.x, 0, p.z) });
            // vũng nước dột
            if (own) { }
            else if (M.puddles.Count > 0) puddles.AddRange(M.puddles.Select(a => (float[])a.Clone()));
            else foreach (var p in Spread(nav, monkeyReach, 4, 18, k => OnFloor(world, nav.Y[k], 0.3f) && nav.HEAD[k] > 3 && Clear(k, 6))) puddles.Add(new[] { p.x, p.z, 1.4f + Rng.F(0.6f) });
            hazeNext = M.haze.Select(_ => t + Rng.F(25, 45)).ToArray();
            exitLock = new float[M.exit.Count];
            // khỉ phản bội
            if (opts != null && opts.traitor && mode != "nhiem" && mode != "vuot")
            {
                var cubs = chars.Where(c => !c.monster).ToList();
                if (cubs.Count >= 4)
                {
                    var tc = cubs[Rng.I(cubs.Count)]; tc.traitor = true; traitorC = tc; tc.betrayCd = 20;
                    Banner(tc.id, "BẠN LÀ KẺ PHẢN BỘI: GIÚP QUÁI, ĐỪNG ĐỂ LỘ");
                    foreach (var m in chars) if (m.monster) Banner(m.id, "KẺ PHẢN BỘI LÀ " + tc.name.ToUpperInvariant());
                }
            }
            Regate();
        }
        void Regate() { MarkGates(world); NavCrates(); NavCage(); }
        public Crate AddCrate(V3 p, int id = -1)
        {
            var cr = new Crate { id = id >= 0 ? id : crateNext++, p = p, home = p, yaw = Rng.F(TAU) }; if (id >= crateNext) crateNext = id + 1;
            cr.b = new Blocker { kind = 2, tag = cr, on = true }; SetCrateBox(cr); world.blockers.Add(cr.b); crates.Add(cr); return cr;
        }
        // thùng nằm yên chặn lưới dẫn đường ở đúng chỗ nó (chỉ đánh dấu vài ô quanh thùng, không dựng lại cả lưới)
        void NavCrate(Crate cr, bool on)
        {
            var nav = world.nav; var b = cr.b.box.Expand(0.4f);
            int i0 = Math.Max(0, (int)((b.min.x - nav.x0) / nav.cell)), i1 = Math.Min(nav.W - 1, (int)((b.max.x - nav.x0) / nav.cell)), j0 = Math.Max(0, (int)((b.min.z - nav.z0) / nav.cell)), j1 = Math.Min(nav.H - 1, (int)((b.max.z - nav.z0) / nav.cell));
            for (int j = j0; j <= j1; j++) for (int i = i0; i <= i1; i++)
                {
                    var l = nav.cellNodes[j * nav.W + i]; if (l == null) continue;
                    foreach (int k in l)
                    {
                        float y = nav.Y[k]; if (y < b.min.y - 1 || y > b.max.y) continue;
                        if (on) { nav.blocked[k] = 1; continue; }
                        // gỡ: chỉ mở lại nếu không có cổng / tường mỏng / thùng khác chặn ở đó
                        bool keep = false; float x = nav.X[k], z = nav.Z[k];
                        foreach (var g in world.blockers)
                        {
                            if (!g.on || g.door != null || g.tag == cr) continue; var gb = g.box.Expand(g.kind == 2 ? 0.4f : 0.35f);
                            if (x >= gb.min.x && x <= gb.max.x && z >= gb.min.z && z <= gb.max.z && y >= gb.min.y - 1 && y <= gb.max.y) { keep = true; break; }
                        }
                        nav.blocked[k] = (byte)(keep ? 1 : 0);
                    }
                }
        }
        // sau MarkGates (dựng lại chỗ chặn) thì đánh dấu lại các thùng đang nằm
        void NavCrates() { foreach (var cr in crates) if (cr.st == 0 && cr.b.on) NavCrate(cr, true); }
        public static void SetCrateBox(Crate cr) { float h = CRATE / 2; cr.b.box = new Box(new V3(cr.p.x - h, cr.p.y, cr.p.z - h), new V3(cr.p.x + h, cr.p.y + CRATE, cr.p.z + h)); }
        public void AddElev(V3 p, float yaw)
        {
            // buồng 2,6 x 2,6 m, vách 0,3 m, cao 3,4 m, cửa quay theo hướng yaw (bội số 90 độ)
            var e = new Elev { p = p, yaw = yaw };
            var f = new V3(MathF.Round(MathF.Sin(yaw)), 0, MathF.Round(MathF.Cos(yaw))); var rt = new V3(f.z, 0, -f.x);
            Box B(V3 c, float along, float across, float y0, float h)
            {
                float hx = MathF.Abs(rt.x) * along / 2 + MathF.Abs(f.x) * across / 2, hz = MathF.Abs(rt.z) * along / 2 + MathF.Abs(f.z) * across / 2;
                return new Box(new V3(c.x - hx, p.y + y0, c.z - hz), new V3(c.x + hx, p.y + y0 + h, c.z + hz));
            }
            const float W = 2.6f, Hh = 3.4f, TT = 0.3f;
            void wall(Box b) { var bl = new Blocker { box = b, kind = 4, tag = e, on = true }; e.walls.Add(bl); world.blockers.Add(bl); }
            wall(B(p - f * (W / 2 + TT / 2), W + 2 * TT, TT, 0, Hh));
            wall(B(p + rt * (W / 2 + TT / 2), TT, W, 0, Hh)); // B(along=rt, across=f): vách hai bên nằm dọc f
            wall(B(p - rt * (W / 2 + TT / 2), TT, W, 0, Hh));
            wall(B(p, W + 2 * TT, W + 2 * TT, Hh, TT));
            e.door = new Blocker { box = B(p + f * (W / 2 + TT / 2), W, TT, 0, Hh), kind = 4, tag = e, on = true }; world.blockers.Add(e.door);
            elevs.Add(e);
        }
        public static bool InCabin(Elev e, V3 q) { var d = q - e.p; float fx = MathF.Sin(e.yaw), fz = MathF.Cos(e.yaw); float a = d.x * fx + d.z * fz, b = -d.x * fz + d.z * fx; return MathF.Abs(a) < 1.25f && MathF.Abs(b) < 1.25f && q.y < e.p.y + 2.5f && q.y > e.p.y - 0.5f; }
        public static V3 CabinFront(Elev e, float d = 2.4f) => new V3(e.p.x + MathF.Sin(e.yaw) * d, e.p.y, e.p.z + MathF.Cos(e.yaw) * d);
        public bool OnPuddle(V3 p) { foreach (var q in puddles) if (Hyp2(p.x - q[0], p.z - q[1]) < q[2] && p.y < 0.4f) return true; return false; }
        public bool InHaze(V3 p) { foreach (var h in hazes) if (V3.Dist(p, h.p.WithY(MathF.Min(p.y, 2))) < h.r * Clamp(MathF.Min(h.max - h.t, h.t) * 0.5f, 0, 1)) return true; return false; }
        public bool HazeBlocks(V3 a, V3 b)
        {
            foreach (var h in hazes)
            {
                float R = h.r * Clamp(MathF.Min(h.max - h.t, h.t) * 0.5f, 0, 1); if (R < 0.5f) continue;
                var c = h.p.WithY(1.6f); if (V3.Dist(b, c) < R || V3.Dist(a, c) < R * 0.8f || SegDist(a, b, c) < R * 0.7f) return true;
            }
            return false;
        }
        public Crate NearCrate(Char c, float reach)
        {
            Crate best = null; float bd = reach;
            foreach (var cr in crates)
            {
                if (cr.st != 0) continue; float d = Hyp2(c.pos.x - cr.p.x, c.pos.z - cr.p.z);
                if (d < bd && cr.p.y < c.pos.y + 1.2f && cr.p.y + CRATE > c.pos.y - 0.3f && !CrateBelow(c, cr)) { bd = d; best = cr; }
            }
            return best;
        }
        // đang đứng trên đúng thùng này
        static bool CrateBelow(Char c, Crate cr) => MathF.Abs(c.pos.x - cr.p.x) < CRATE / 2 + 0.1f && MathF.Abs(c.pos.z - cr.p.z) < CRATE / 2 + 0.1f && c.pos.y >= cr.p.y + CRATE - 0.15f;
        public bool CrateOnTop(Crate cr) { foreach (var o in crates) if (o != cr && o.st == 0 && MathF.Abs(o.p.x - cr.p.x) < CRATE * 0.9f && MathF.Abs(o.p.z - cr.p.z) < CRATE * 0.9f && MathF.Abs(o.p.y - (cr.p.y + CRATE)) < 0.1f) return true; return false; }
        public bool SomeoneOn(Crate cr) { foreach (var c in chars) if (c.alive && !c.escaped && CrateBelow(c, cr)) return true; return false; }

        // ---------------- nút Dùng của khỉ con (gọi từ Step11 trước khi xét tủ / cửa): true = đã dùng nút
        bool Use26(Char c)
        {
            if (c.crate >= 0) { PlaceCrate(c); return true; }
            if (c.mover >= 0 && Use38(c)) return true;
            if (c.card) { foreach (var e in elevs) if (e.st == 0 && Hyp2(c.pos.x - CabinFront(e).x, c.pos.z - CabinFront(e).z) < 2.4f) { if (!SideReady) { if (c.isPlayer) Banner(c.id, "THANG MÁY CHƯA CÓ ĐIỆN: BẬT THÊM CẦU DAO"); return true; } OpenElev(e, c); return true; } }
            if (NearLocker(c, Tuning.LockerReach, true) >= 0) return false;
            var cr = NearCrate(c, 1.45f);
            if (cr != null && !CrateOnTop(cr) && !SomeoneOn(cr) && c.ground && c.gun == null && (NearMover(c, 1.25f) is not Mover nm || Hyp2(nm.p.x - c.pos.x, nm.p.z - c.pos.z) > Hyp2(cr.p.x - c.pos.x, cr.p.z - c.pos.z)))
            {
                int di = NearDoor(c, Tuning.DoorReach); if (di >= 0 && V3.Dist(world.doors[di].p.WithY(c.pos.y), c.pos) < Hyp2(c.pos.x - cr.p.x, c.pos.z - cr.p.z) - 0.2f) return false;
                NavCrate(cr, false); cr.st = 1; cr.by = c.id; cr.b.on = false; c.crate = cr.id; c.emoteT = 0; Sfx("pick", c.pos); Push(new Ev("crate") { id = c.id, s = 1, idx = new[] { cr.id } });
                if (c.isPlayer) Banner(c.id, "ĐANG BÊ THÙNG: DÙNG ĐỂ ĐẶT, ĐÁNH ĐỂ NÉM");
                return true;
            }
            return Use38(c); // bản 38: ghế, thùng rác, hộp... của map
        }
        Crate CrateOf(Char c) { if (c.crate < 0) return null; foreach (var cr in crates) if (cr.id == c.crate) return cr; c.crate = -1; return null; }
        void PlaceCrate(Char c)
        {
            var cr = CrateOf(c); c.crate = -1; if (cr == null) return;
            var f = Fwd(c); var p = new V3(c.pos.x + f.x * (c.r + 0.75f), c.pos.y + 0.2f, c.pos.z + f.z * (c.r + 0.75f));
            // phía trước bị tường chắn thì đặt ngay dưới chân phía trước một chút
            float h = world.RayHit(new V3(c.pos.x, c.pos.y + 0.6f, c.pos.z), f, c.r + 1.3f); if (h < c.r + 1.3f) p = new V3(c.pos.x + f.x * MathF.Max(0, h - 0.65f), c.pos.y + 0.2f, c.pos.z + f.z * MathF.Max(0, h - 0.65f));
            cr.p = p; cr.v = V3.Zero; cr.st = 2; cr.by = -1; cr.thrower = -1; cr.t = 0; cr.yaw = c.yaw; Sfx("thud", p);
            Push(new Ev("crate") { id = c.id, s = 2, idx = new[] { cr.id } });
        }
        void ThrowCrate(Char c)
        {
            var cr = CrateOf(c); c.crate = -1; if (cr == null) return;
            var f = Fwd(c); cr.p = new V3(c.pos.x + f.x * (c.r + 0.6f), c.pos.y + 1.3f, c.pos.z + f.z * (c.r + 0.6f));
            cr.v = new V3(f.x * 11.5f + c.vel.x * 0.5f, 4.2f, f.z * 11.5f + c.vel.z * 0.5f); cr.st = 2; cr.by = -1; cr.thrower = c.id; cr.t = 0; cr.spin = 6;
            c.attackCd = 0.5f; Sfx("throw", c.pos); Push(new Ev("crate") { id = c.id, s = 3, idx = new[] { cr.id } }); MakeNoise(c, 14);
        }
        void DropCrate(Char c) { if (c.crate < 0) return; var cr = CrateOf(c); c.crate = -1; if (cr == null) return; cr.p = new V3(c.pos.x, c.pos.y + 1.2f, c.pos.z); cr.v = new V3(Rng.F(-1, 1), 1, Rng.F(-1, 1)); cr.st = 2; cr.by = -1; cr.thrower = -1; cr.t = 0; }
        void SmashCrate(Crate cr, Char by)
        {
            if (cr.st == 3) return;
            if (cr.by >= 0 && cr.by < chars.Count) chars[cr.by].crate = -1;
            if (cr.st == 0) NavCrate(cr, false);
            cr.st = 3; cr.by = -1; cr.b.on = false; cr.t = 45; Sfx("crash", cr.p); Push(new Ev("crate") { id = by != null ? by.id : -1, s = 4, idx = new[] { cr.id }, p = cr.p.WithY(cr.p.y + 0.5f) });
        }
        void OpenElev(Elev e, Char c)
        {
            if (e.st != 0) return; e.st = 1; e.t = ELEV_OPEN; e.door.on = false; c.card = false; cardBy = null; Regate();
            Sfx("gate", e.p); Push(new Ev("elev") { s = 1, p = e.p, id = c.id });
            Feed(c.name + " gọi thang máy! Chở được 2 khỉ, đóng sau 15 giây.", "good"); Banner(-1, "THANG MÁY ĐÃ MỞ: CHỞ 2 KHỈ");
        }
        void Escape26(Char c, string how)
        {
            c.escaped = true; escaped++; c.st.coins += c.carry; c.carry = 0; if (c.crate >= 0) DropCrate(c); if (c.card) DropCard(c.pos);
            Sfx("escape", c.pos); Feed(c.name + how, "good"); if (c.isPlayer) Banner(c.id, "BẠN ĐÃ THOÁT!");
        }
        void DropCard(V3 at)
        {
            var o = new V3(at.x, at.y + 0.6f, at.z); float dd = world.RayHit(o, V3.Down, 20);
            cardP = new V3(at.x, dd < 20 ? o.y - dd : at.y, at.z); cardOn = true;
            if (cardBy != null) { cardBy.card = false; Feed(cardBy.name + " đánh rơi thẻ thang máy!", "bad"); }
            cardBy = null; Push(new Ev("card") { s = 0, p = cardP });
        }
        // bản 26: lối thoát phụ (thang máy, nắp cống) chỉ dùng được khi còn thiếu 1 cầu dao / trạm điện (ít nhất đã xong 2), hoặc cửa chính đã mở, hoặc còn dưới 60 giây;
        // chế độ Nhiễm không có lối thoát phụ. Tránh khỉ thoát hết ngay 10 giây đầu.
        public bool SideReady => mode != "nhiem" && (exitsOpen || powered || left < 60 || TasksDone() >= Math.Max(2, tasks.Count - 1));
        int TasksDone() { int n = 0; foreach (var k in tasks) if (k.done) n++; return n; }
        public bool ExitLocked(int i) => i >= 0 && i < exitLock.Length && exitLock[i] > 0;

        // ---------------- mỗi bước, trước điều khiển nhân vật
        void Step26(float dt)
        {
            // khói bốc lên từ phòng khói, rồi tan
            for (int i = hazes.Count - 1; i >= 0; i--) { hazes[i].t -= dt; if (hazes[i].t <= 0) hazes.RemoveAt(i); }
            for (int i = 0; i < hazeNext.Length && i < world.markers.haze.Count; i++)
                if (t >= hazeNext[i]) { hazeNext[i] = t + Rng.F(40, 60); var hp = world.markers.haze[i]; hazes.Add(new Haze { p = hp, r = 6, t = 20, max = 20 }); Sfx("hiss", hp); Push(new Ev("haze") { p = hp, s = 20 }); }
            for (int i = 0; i < exitLock.Length; i++) if (exitLock[i] > 0) exitLock[i] -= dt;
            foreach (var e in elevs)
            {
                if (e.lockT > 0) e.lockT -= dt;
                if (e.st == 1) { e.t -= dt; if (e.t <= 0) { e.st = 2; e.door.on = true; Regate(); Sfx("gate", e.p); Push(new Ev("elev") { s = 2, p = e.p }); Feed("Thang máy đã đi.", "bad"); } }
            }
            foreach (var h in hatches) if (h.lockT > 0) h.lockT -= dt;
            // vệt mùi tan sau 25 giây
            scents.RemoveAll(s => t - s.t > 25);
            foreach (var c in chars)
            {
                Tick(ref c.betrayCd, dt); Tick(ref c.splashT, dt);
                if (!c.alive || c.escaped) { if (c.crate >= 0) DropCrate(c); if (c.card) DropCard(c.pos); c.holdT = 0; continue; }
                // quái húc vào thùng đang nằm yên quá 0,35 giây thì thùng vỡ (thùng chỉ cản quái một chút)
                if (c.monster && !c.infected && c.ground && Hyp2(c.inp.x, c.inp.z) > 0.3f)
                {
                    Crate hit = null; foreach (var cr in crates) if (cr.st == 0 && MathF.Abs(cr.p.y - c.pos.y) < 1.2f && Hyp2(cr.p.x - c.pos.x, cr.p.z - c.pos.z) < c.r + CRATE * 0.5f + 0.3f) { hit = cr; break; }
                    if (hit != null) { c.bumpT += dt; if (c.bumpT > 0.35f) { c.bumpT = 0; SmashCrate(hit, c); } } else c.bumpT = 0;
                }
                // nước dột: trơn, lội nước thì mất mùi
                bool wet = c.ground && c.hideIn < 0 && OnPuddle(c.pos);
                c.slipK = wet ? (c.monster ? 0.75f : 0.35f) : 1; // quái nặng, ít trượt hơn khỉ
                if (wet) { c.wetT = 3; if (Hyp2(c.vel.x, c.vel.z) > 2.5f && c.splashT <= 0) { c.splashT = 0.35f; Push(new Ev("splash") { p = c.pos }); } }
                else Tick(ref c.wetT, dt);
                if (!c.monster && wet) scents.RemoveAll(s => Hyp2(s.p.x - c.pos.x, s.p.z - c.pos.z) < 3.5f);
                if (!c.monster && !c.traitor && !c.jail && c.wetT <= 0 && c.hideIn < 0 && c.grabbedBy == null && !c.thrown && c.ground)
                {
                    c.scentT -= dt;
                    if (c.scentT <= 0) { c.scentT = 0.6f; var last = LastScent(c); if (last == null || Hyp2(last.p.x - c.pos.x, last.p.z - c.pos.z) > 1.4f) { scents.Add(new Scent { p = c.pos }); scents[scents.Count - 1].t = t; if (scents.Count > 260) scents.RemoveAt(0); } }
                }
                if (c.grabbedBy != null || c.hideIn >= 0) { if (c.crate >= 0) DropCrate(c); c.holdT = 0; }
                if (c.grabbedBy != null && c.card) DropCard(c.pos);
            }
            // thẻ thang máy
            if (cardOn)
                foreach (var c in chars)
                {
                    if (!IsPrey(c) || c.grabbedBy != null || c.hideIn >= 0) continue;
                    if (Hyp2(c.pos.x - cardP.x, c.pos.z - cardP.z) < 1.3f && MathF.Abs(c.pos.y - cardP.y) < 1.4f)
                    { cardOn = false; cardBy = c; c.card = true; Sfx("keypick", c.pos); Push(new Ev("card") { s = 1, id = c.id }); Feed(c.name + " nhặt được thẻ thang máy!", "good"); if (c.isPlayer) Banner(c.id, "CÓ THẺ THANG MÁY! TỚI THANG MÁY VÀ BẤM DÙNG"); break; }
                }
            foreach (var c in chars)
            {
                if (!c.alive || c.escaped || c.grabbedBy != null || c.thrown || c.hideIn >= 0 || c.jail || c.turnT > 0) continue;
                if (c.bot) Bot26(c, dt);
                if (!c.monster)
                {
                    // đang bê thùng: không leo, không lướt; nút Đánh là ném
                    if (c.crate >= 0)
                    {
                        c.climbing = false; c.climbCd = MathF.Max(c.climbCd, 0.2f); c.inp.lunge = false;
                        if (c.inp.slash && c.attackCd <= 0) { ThrowCrate(c); c.inp.slash = false; }
                        else c.inp.slash = false;
                    }
                    Hold26(c, dt);
                }
                else
                {
                    // quái chém / vồ: trúng thùng thì vỡ, trúng tường mỏng thì sập
                    bool hit = (c.inp.slash && c.slashCd <= 0 && c.stunT <= 0 && c.holding == null) || c.lungeT > 0;
                    if (hit && !(releaseT > 0 && !c.infected))
                    {
                        var f = Fwd(c); float reach = c.lungeT > 0 ? 1.6f : 2.4f;
                        foreach (var cr in crates) if (cr.st == 0 || cr.st == 2) { var d = cr.p + new V3(0, 0.5f, 0) - Center(c); float along = d.x * f.x + d.z * f.z; if (along > -0.3f && along < reach + 0.5f && MathF.Abs(-d.x * f.z + d.z * f.x) < 1.2f && MathF.Abs(d.y) < 2) SmashCrate(cr, c); }
                        for (int li = 0; li < lockers.Count; li++) { var lk = lockers[li]; if (lk.Broken) continue; var d = lk.p + new V3(0, 1, 0) - Center(c); float along = d.x * f.x + d.z * f.z; if (along > -0.3f && along < reach + 0.6f && MathF.Abs(-d.x * f.z + d.z * f.x) < 1.0f && MathF.Abs(d.y) < 2) HitLocker(li, c); }
                        foreach (var b in world.thin) if (b.on) { var cc = b.box.Center; var q = b.box.Clamp(Center(c)); float dd = Hyp2(q.x - c.pos.x, q.z - c.pos.z); float along = (cc.x - c.pos.x) * f.x + (cc.z - c.pos.z) * f.z; if (dd < reach && along > 0) BreakThin(b, c); }
                    }
                }
            }
        }
        void HazeEvent()
        {
            foreach (var p in Spread(world.nav, reachUnion, 5, 20, k => OnFloor(world, world.nav.Y[k]) && world.nav.HEAD[k] > 3)) { hazes.Add(new Haze { p = p.WithY(0), r = 6, t = 24, max = 24 }); Push(new Ev("haze") { p = p, s = 24 }); }
        }
        Scent LastScent(Char c) { for (int i = scents.Count - 1; i >= 0 && i > scents.Count - 30; i--) if (Hyp2(scents[i].p.x - c.pos.x, scents[i].p.z - c.pos.z) < 3) return scents[i]; return null; }
        void BreakThin(Blocker b, Char by)
        {
            if (!b.on) return; b.on = false; Regate(); var p = b.box.Center;
            Sfx("crash", p); Push(new Ev("thin") { idx = new[] { world.thin.IndexOf(b) }, p = p, id = by != null ? by.id : -1 });
            if (by != null && by.monster) Feed(by.name + " húc sập một bức tường mỏng!", "bad");
        }
        // giữ nút Dùng: cạy nắp cống; khỉ phản bội giữ để khoá cửa thoát hoặc phá tường mỏng
        void Hold26(Char c, float dt)
        {
            bool hold = c.inp.use && c.ground && c.crate < 0;
            if (!hold) { c.holdT = 0; c.holdWhat = -1; return; }
            // nắp cống
            for (int i = 0; i < hatches.Count; i++)
            {
                var h = hatches[i]; if (h.open || Hyp2(c.pos.x - h.p.x, c.pos.z - h.p.z) > 1.7f || MathF.Abs(c.pos.y - h.p.y) > 1) continue;
                if (c.traitor || !SideReady) break; // kẻ phản bội làm bộ cạy nhưng không ăn thua; chưa đủ điện thì nắp kẹt cứng
                h.prog += dt / HATCH_PRY; h.who = 2; c.workT = 0.2f; c.st.tasks += dt;
                if (((int)(h.prog * 8)) != ((int)((h.prog - dt / HATCH_PRY) * 8))) { Sfx("pry", h.p); MakeNoise(c, 20); }
                if (h.prog >= 1) { h.open = true; h.prog = 1; Sfx("gate", h.p); Push(new Ev("hatch") { s = 1, p = h.p }); Feed(c.name + " cạy được nắp cống! Nhảy xuống để thoát.", "good"); Banner(-1, "NẮP CỐNG ĐÃ MỞ!"); }
                return;
            }
            if (!c.traitor || c.betrayCd > 0) return;
            int what = -1; // 0-99 cửa thoát, 100+ thang máy, 200+ nắp cống, 300+ tường mỏng
            if (exitsOpen) foreach (var e in OpenExitList()) { int ei = world.markers.exit.IndexOf(e); if (Hyp2(c.pos.x - e.p.x, c.pos.z - e.p.z) < 3.5f && !ExitLocked(ei)) { what = ei; break; } }
            if (what < 0) for (int i = 0; i < elevs.Count; i++) if (elevs[i].st == 1 && elevs[i].lockT <= 0 && V3.Dist(CabinFront(elevs[i], 1.6f), c.pos) < 2.5f) { what = 100 + i; break; }
            if (what < 0) for (int i = 0; i < hatches.Count; i++) if (hatches[i].open && hatches[i].lockT <= 0 && Hyp2(c.pos.x - hatches[i].p.x, c.pos.z - hatches[i].p.z) < 2.5f) { what = 200 + i; break; }
            if (what < 0) for (int i = 0; i < world.thin.Count; i++) if (world.thin[i].on) { var q = world.thin[i].box.Clamp(c.pos.WithY(1)); if (Hyp2(q.x - c.pos.x, q.z - c.pos.z) < 1.6f) { what = 300 + i; break; } }
            if (what < 0) { c.holdT = 0; c.holdWhat = -1; return; }
            if (what != c.holdWhat) { c.holdWhat = what; c.holdT = 0; }
            c.holdT += dt; c.workT = 0.2f;
            if (c.holdT < BETRAY_HOLD) return;
            c.holdT = 0; c.holdWhat = -1; c.betrayCd = BETRAY_CD;
            V3 at;
            if (what < 100) { exitLock[what] = LOCK_T; at = world.markers.exit[what].p; }
            else if (what < 200) { elevs[what - 100].lockT = LOCK_T; at = elevs[what - 100].p; }
            else if (what < 300) { hatches[what - 200].lockT = LOCK_T; at = hatches[what - 200].p; }
            else { BreakThin(world.thin[what - 300], c); at = c.pos; }
            if (what < 300) { Sfx("lock", at); Push(new Ev("lock") { p = at, s = (int)LOCK_T }); Feed("Có kẻ đã khoá lối thoát! Mở lại sau 15 giây.", "bad"); }
            if (c.isPlayer) Banner(c.id, what < 300 ? "ĐÃ KHOÁ LỐI THOÁT 15 GIÂY" : "ĐÃ PHÁ TƯỜNG MỞ ĐƯỜNG CHO QUÁI");
        }

        // ---------------- sau va chạm: thùng gỗ bay / rơi / đi theo người bê, thoát qua thang máy và nắp cống, chống kẹt
        void TickCrates(float dt)
        {
            foreach (var cr in crates)
            {
                if (cr.st == 3) { cr.t -= dt; if (cr.t <= 0 && !chars.Any(c => c.alive && Hyp2(c.pos.x - cr.home.x, c.pos.z - cr.home.z) < 1.4f) && !crates.Any(o => o != cr && o.st != 3 && Hyp2(o.p.x - cr.home.x, o.p.z - cr.home.z) < 1.1f)) { cr.st = 0; cr.p = cr.home; cr.b.on = true; SetCrateBox(cr); NavCrate(cr, true); Push(new Ev("crate") { s = 5, idx = new[] { cr.id } }); } continue; }
                if (cr.st == 1)
                {
                    var h = cr.by >= 0 && cr.by < chars.Count ? chars[cr.by] : null;
                    if (h == null || !h.alive || h.escaped || h.crate != cr.id) { cr.st = 2; cr.v = V3.Zero; cr.by = -1; continue; }
                    cr.p = new V3(h.pos.x + MathF.Sin(h.yaw) * 0.15f, h.pos.y + 1.45f, h.pos.z + MathF.Cos(h.yaw) * 0.15f); cr.yaw = h.yaw; continue;
                }
                if (cr.st == 0)
                {
                    // chỗ đỡ bên dưới mất (thùng dưới vỡ / bị bê đi) thì rơi
                    if ((frame + cr.id) % 12 == 0 && !Supported(cr)) { NavCrate(cr, false); cr.st = 2; cr.v = V3.Zero; cr.b.on = false; }
                    continue;
                }
                // đang bay
                cr.t += dt; cr.v.y -= Tuning.Gravity * dt; if (cr.v.y < -20) cr.v.y = -20; cr.yaw += cr.spin * dt;
                var c0 = cr.p + new V3(0, CRATE / 2, 0); var mv = cr.v * dt; float L = mv.Length;
                if (cr.thrower >= 0 && L > 0)
                    foreach (var c in chars)
                    {
                        if (!c.alive || c.escaped || c.id == cr.thrower || c.hideIn >= 0 || c.grabbedBy != null) continue;
                        if (V3.Dist(Center(c), c0) > c.r + 0.75f + L) continue;
                        if (c.monster && !c.traitor)
                        {
                            c.stunT = MathF.Max(c.stunT, 1.3f); c.vel = c.vel * 0.2f; if (c.holding != null) LetGo(c);
                            Push(new Ev("stun") { id = c.id }); Push(new Ev("hit") { id = c.id }); Sfx("hit", c.pos);
                            var th = chars[cr.thrower]; th.st.hits++; Feed(th.name + " ném thùng trúng quái! Quái choáng.", "good");
                            SmashCrate(cr, th);
                        }
                        else if (!c.monster) { c.stunT = MathF.Max(c.stunT, 0.35f); c.vel.x += cr.v.x * 0.3f; c.vel.z += cr.v.z * 0.3f; cr.v = cr.v * 0.3f; }
                        break;
                    }
                if (cr.st == 3) continue;
                if (L > 0 && world.SweepSphere(c0, mv / L, L, 0.48f, out var hit, out _, out _))
                {
                    var n = hit.n; c0 = c0 + mv / L * MathF.Max(0, hit.dist - 0.01f);
                    float vn = V3.Dot(cr.v, n); cr.v = cr.v - n * vn * 1.35f; cr.v = cr.v * 0.55f; cr.spin *= 0.5f;
                    if (n.y > 0.6f && MathF.Abs(cr.v.y) < 2.5f) cr.v.y = 0;
                    if (vn < -6) Sfx("thud", c0);
                }
                else c0 = c0 + mv;
                cr.p = c0 - new V3(0, CRATE / 2, 0);
                // rơi xuống mặt sàn / thùng khác: đứng yên khi chậm lại
                float floorY = SurfaceBelow(cr);
                if (cr.p.y <= floorY + 0.01f && cr.v.y <= 0.01f)
                {
                    cr.p.y = floorY;
                    float sp = Hyp2(cr.v.x, cr.v.z); cr.v.y = 0;
                    if (sp < 1.2f || cr.t > 3) { cr.st = 0; cr.v = V3.Zero; cr.thrower = -1; cr.spin = 0; cr.yaw = MathF.Round(cr.yaw / (MathF.PI / 2)) * (MathF.PI / 2); cr.b.on = true; SetCrateBox(cr); PushOutOfCrate(cr); NavCrate(cr, true); Sfx("thud", cr.p); }
                    else { cr.v.x *= 0.8f; cr.v.z *= 0.8f; }
                }
                if (cr.p.y < world.play.min.y - 3 || !cr.p.IsFinite) { cr.p = cr.home; cr.v = V3.Zero; cr.st = 0; cr.b.on = true; SetCrateBox(cr); NavCrate(cr, true); }
            }
        }
        float SurfaceBelow(Crate cr)
        {
            float best = -10;
            foreach (var (ox, oz) in new[] { (0f, 0f), (0.35f, 0.35f), (-0.35f, 0.35f), (0.35f, -0.35f), (-0.35f, -0.35f) })
            {
                var o = new V3(cr.p.x + ox, cr.p.y + 0.6f, cr.p.z + oz);
                if (world.RayFirst(o, V3.Down, 30, out var h) && h.n.y > 0.6f) best = MathF.Max(best, o.y - h.dist);
            }
            foreach (var o in crates)
                if (o != cr && o.st == 0 && MathF.Abs(o.p.x - cr.p.x) < CRATE * 0.85f && MathF.Abs(o.p.z - cr.p.z) < CRATE * 0.85f && o.p.y + CRATE <= cr.p.y + 0.6f) best = MathF.Max(best, o.p.y + CRATE);
            foreach (var g in world.blockers) if (g.on && g.kind == 4 && cr.p.x > g.box.min.x - 0.3f && cr.p.x < g.box.max.x + 0.3f && cr.p.z > g.box.min.z - 0.3f && cr.p.z < g.box.max.z + 0.3f && g.box.max.y <= cr.p.y + 0.6f) best = MathF.Max(best, g.box.max.y);
            return best;
        }
        bool Supported(Crate cr) => MathF.Abs(SurfaceBelow(cr) - cr.p.y) < 0.12f;
        // thùng vừa rơi xuống chỗ có người đứng: đẩy người ra cạnh thùng (không ai bị kẹt trong thùng)
        void PushOutOfCrate(Crate cr)
        {
            foreach (var c in chars)
            {
                if (!c.alive || c.escaped || c.hideIn >= 0 || c.grabbedBy != null) continue;
                var b = cr.b.box; if (c.pos.y > b.max.y - 0.2f || c.pos.y + c.r * 2 + c.h < b.min.y) continue;
                float dx = c.pos.x - cr.p.x, dz = c.pos.z - cr.p.z, lim = CRATE / 2 + c.r;
                if (MathF.Abs(dx) >= lim || MathF.Abs(dz) >= lim) continue;
                if (lim - MathF.Abs(dx) < lim - MathF.Abs(dz)) c.pos.x = cr.p.x + MathF.Sign(dx == 0 ? 1 : dx) * (lim + 0.02f); else c.pos.z = cr.p.z + MathF.Sign(dz == 0 ? 1 : dz) * (lim + 0.02f);
            }
        }
        void Post26(float dt)
        {
            // thoát qua thang máy đang mở (đứng hẳn trong buồng) và nắp cống đã mở
            foreach (var c in chars)
            {
                if (!IsPrey(c) || c.grabbedBy != null || c.hideIn >= 0 || c.traitor) continue;
                foreach (var e in elevs) if (e.st == 1 && e.lockT <= 0 && InCabin(e, c.pos))
                {
                    // thang máy chở tối đa 2 khỉ rồi đi luôn
                    Escape26(c, " đã thoát bằng thang máy!"); e.rode++;
                    if (e.rode >= ELEV_CAP) e.t = 0.01f;
                    break;
                }
                if (c.escaped) continue;
                foreach (var h in hatches) if (h.open && h.lockT <= 0 && c.ground && Hyp2(c.pos.x - h.p.x, c.pos.z - h.p.z) < 0.75f && MathF.Abs(c.pos.y - h.p.y) < 0.6f)
                {
                    // mỗi lần mở chỉ lọt được 1 khỉ: nắp đóng sập lại, cạy lần sau nhanh hơn
                    Escape26(c, " đã chui xuống cống thoát ra ngoài!"); h.open = false; h.prog = 0.4f; Sfx("thud", h.p); Push(new Ev("hatch") { s = 0, p = h.p }); break;
                }
            }
            // chống kẹt: lọt vào khối, hoặc muốn đi mà đứng im ở chỗ không có lối đi quá 3 giây
            var nav = world.nav;
            foreach (var c in chars)
            {
                if (!c.alive || c.escaped || c.grabbedBy != null || c.thrown || c.hideIn >= 0 || c.climbing || c.swing >= 0 || c.holding != null || c.jail || c.turnT > 0) { c.stuckT = 0; c.stuckP = c.pos; continue; }
                if (((frame + c.id) % 6) != 0) continue;
                float sdt = dt * 6;
                bool inBlock = world.InsideSolid(Center(c)) || InsideBlocker(c);
                bool want = c.bot ? c.ai.path != null : MathF.Abs(c.inp.x) + MathF.Abs(c.inp.z) > 0.3f;
                bool still = Hyp2(c.pos.x - c.stuckP.x, c.pos.z - c.stuckP.z) < 0.15f * sdt && MathF.Abs(c.pos.y - c.stuckP.y) < 0.15f * sdt;
                bool lost = still && want && !OnBlockerTop(c) && nav.Nearest(c.pos.WithY(c.pos.y + 0.3f), 1.3f) < 0;
                c.stuckP = c.pos;
                if (inBlock || lost) c.stuckT += sdt; else c.stuckT = MathF.Max(0, c.stuckT - sdt * 2);
                if (c.stuckT >= STUCK_T)
                {
                    c.stuckT = 0; int k = FreeNode(c);
                    if (k >= 0) { c.pos = new V3(nav.X[k], nav.Y[k] + 0.05f, nav.Z[k]); c.vel = V3.Zero; c.climbing = false; c.ai.path = null; }
                    else Respawn(c);
                    c.stuckP = c.pos; Push(new Ev("unstuck") { id = c.id, p = c.pos }); if (c.isPlayer) Banner(c.id, "BẠN BỊ KẸT: ĐÃ ĐƯA RA CHỖ TRỐNG");
                    Unstuck++;
                }
            }
        }
        public int Unstuck; // đếm số lần cứu kẹt (để chạy thử 50 ván)
        bool InsideBlocker(Char c)
        {
            var p = Center(c);
            foreach (var g in world.blockers) { if (!g.on) continue; var b = g.box.Expand(-0.12f); if (b.Contains(p)) return true; }
            return false;
        }
        bool OnBlockerTop(Char c)
        {
            if (!c.ground) return false;
            foreach (var g in world.blockers) { if (!g.on) continue; var b = g.box; if (c.pos.x > b.min.x - c.r && c.pos.x < b.max.x + c.r && c.pos.z > b.min.z - c.r && c.pos.z < b.max.z + c.r && MathF.Abs(c.pos.y - b.max.y) < 0.25f) return true; }
            return false;
        }
        int FreeNode(Char c)
        {
            var nav = world.nav; int best = -1; float bd = 1e9f; int ci = (int)((c.pos.x - nav.x0) / nav.cell), cj = (int)((c.pos.z - nav.z0) / nav.cell);
            for (int r = 1; r < 24 && best < 0; r += 2)
                for (int j = cj - r; j <= cj + r; j++) for (int i = ci - r; i <= ci + r; i++)
                    {
                        if (i < 0 || j < 0 || i >= nav.W || j >= nav.H) continue; var l = nav.cellNodes[j * nav.W + i]; if (l == null) continue;
                        foreach (int k in l)
                        {
                            if (nav.blocked[k] != 0 || nav.ok[k] == 0 || nav.HEAD[k] < c.h + c.r * 2 + 0.1f) continue;
                            var q = new V3(nav.X[k], nav.Y[k] + c.r + c.h * 0.5f, nav.Z[k]); bool inB = false;
                            foreach (var g in world.blockers) if (g.on && g.box.Expand(c.r).Contains(q)) { inB = true; break; }
                            if (inB) continue;
                            float d = Hyp2(nav.X[k] - c.pos.x, nav.Z[k] - c.pos.z) + MathF.Abs(nav.Y[k] - c.pos.y);
                            if (d < bd) { bd = d; best = k; }
                        }
                    }
            return best;
        }

        // ---------------- bot: dùng đồ mới
        void Bot26(Char c, float dt)
        {
            var I = c.inp; var ai = c.ai;
            if (c.monster)
            {
                if (releaseT > 0 && !c.infected) return;
                var f = Fwd(c);
                // thùng chắn trước mặt hoặc tường mỏng ngăn giữa mình và khỉ đang đuổi: chém
                if (c.slashCd <= 0 && c.holding == null)
                {
                    foreach (var cr in crates) if (cr.st == 0 && Hyp2(cr.p.x - c.pos.x, cr.p.z - c.pos.z) < 2.0f && (cr.p.x - c.pos.x) * f.x + (cr.p.z - c.pos.z) * f.z > 0 && Hyp2(c.vel.x, c.vel.z) < 1.5f && ai.path != null) { I.slash = true; break; }
                    V3? goal = ai.target != null ? ai.target.pos : ai.hasGoalP ? ai.goalP : (V3?)null;
                    if (goal.HasValue)
                        foreach (var b in world.thin)
                        {
                            if (!b.on) continue; var cc = b.box.Center; float d = Hyp2(cc.x - c.pos.x, cc.z - c.pos.z); if (d > 3.2f) continue;
                            var tm = (ThinMarker)b.tag; var n = new V3(-tm.tan.z, 0, tm.tan.x);
                            float s1 = (c.pos.x - cc.x) * n.x + (c.pos.z - cc.z) * n.z, s2 = (goal.Value.x - cc.x) * n.x + (goal.Value.z - cc.z) * n.z;
                            if (MathF.Sign(s1) == MathF.Sign(s2) || Hyp2(goal.Value.x - c.pos.x, goal.Value.z - c.pos.z) > 30) continue;
                            c.yaw = MathF.Atan2(cc.x - c.pos.x, cc.z - c.pos.z); I.x = (cc.x - c.pos.x) / MathF.Max(d, 0.1f); I.z = (cc.z - c.pos.z) / MathF.Max(d, 0.1f);
                            if (d < 2.3f) I.slash = true; break;
                        }
                }
                // không thấy ai: lần theo vệt mùi mới nhất trong 25 m
                if (ai.target == null && !ai.hasNoise && (frame + c.id) % 90 == 0 && scents.Count > 0)
                {
                    Scent best = null; float bs = 1e9f;
                    foreach (var s in scents) { float d = V3.Dist(s.p, c.pos); if (d > 25 || d < 4) continue; float sc = d * 0.5f + (t - s.t) * 2; if (sc < bs) { bs = sc; best = s; } }
                    if (best != null) { ai.noiseP = best.p; ai.hasNoise = true; ai.t = 0; }
                }
                return;
            }
            // khỉ con bot
            Char th = null; float td = 1e9f;
            foreach (var h in chars) if (IsHunter(h) && !(h.traitor)) { float d = V3.Dist(h.pos, c.pos); if (d < td) { td = d; th = h; } }
            if (c.crate >= 0)
            {
                if (th != null && td < 6 && th.stunT <= 0 && world.Los(Eye(c), Center(th))) { c.yaw = MathF.Atan2(th.pos.x - c.pos.x, th.pos.z - c.pos.z); I.slash = true; }
                else if (th == null || td > 16) { if (Rng.F() < dt * 0.5f) I.use = true; }
                else if (Rng.F() < dt * 0.15f) I.use = true;
            }
            else if (th != null && td < 8 && td > 3 && th.stunT <= 0 && c.gun == null && Rng.F() < dt * 1.5f && c.id % 3 != 1)
            {
                var cr = NearCrate(c, 1.3f); if (cr != null && !CrateOnTop(cr) && !SomeoneOn(cr)) Use26(c);
            }
            // cạy nắp cống, gọi thang máy, nhặt thẻ
            if (ai.mode == "pry") { foreach (var h in hatches) if (!h.open && Hyp2(c.pos.x - h.p.x, c.pos.z - h.p.z) < 1.5f) { I.use = true; I.x = I.z = 0; } }
            if (c.card) foreach (var e in elevs) if (e.st == 0 && V3.Dist(CabinFront(e), c.pos) < 2.2f) OpenElev(e, c);
            // kẻ phản bội bot: tới gần cửa thoát / buồng thang / nắp cống đang mở thì đứng khoá
            if (c.traitor && c.betrayCd <= 0)
            {
                bool near = false;
                if (exitsOpen) foreach (var e in OpenExitList()) if (Hyp2(c.pos.x - e.p.x, c.pos.z - e.p.z) < 3.2f) near = true;
                foreach (var e in elevs) if (e.st == 1 && V3.Dist(CabinFront(e, 1.6f), c.pos) < 2.3f) near = true;
                foreach (var h in hatches) if (h.open && Hyp2(c.pos.x - h.p.x, c.pos.z - h.p.z) < 2.3f) near = true;
                foreach (var b in world.thin) if (b.on) { var q = b.box.Clamp(c.pos.WithY(1)); if (Hyp2(q.x - c.pos.x, q.z - c.pos.z) < 1.4f && chars.Any(m => IsHunter(m) && V3.Dist(m.pos, c.pos) < 30)) near = true; }
                if (near) { I.use = true; I.x = I.z = 0; I.sprint = false; }
            }
        }
        // ThinkMonkey gọi trước khi chọn việc khác: true = đã có việc
        bool Think26(Char c, Char th, float td)
        {
            var ai = c.ai; var nav = world.nav;
            if (c.traitor) return false;
            foreach (var e in elevs)
                if (e.st == 1 && e.lockT <= 0 && V3.Dist(e.p, c.pos) < 50)
                { if (ai.mode == "elev" && ai.path != null) return true; int k = nav.Nearest(e.p.WithY(e.p.y + 0.4f), 2); if (k >= 0 && GoTo(c, k, "elev")) return true; }
            foreach (var h in hatches)
                if (h.open && h.lockT <= 0 && V3.Dist(h.p, c.pos) < 50)
                { if (ai.mode == "hatch" && ai.path != null) return true; int k = nav.Nearest(h.p.WithY(h.p.y + 0.4f), 2); if (k >= 0 && GoTo(c, k, "hatch")) return true; }
            if (th != null && td < 9) return false;
            if (!SideReady) return false;
            if (c.card)
                foreach (var e in elevs) if (e.st == 0) { if (ai.mode == "card" && ai.path != null) return true; int k = nav.Nearest(CabinFront(e, 1.8f).WithY(e.p.y + 0.4f), 3); if (k >= 0 && GoTo(c, k, "card")) return true; }
            if (cardOn && V3.Dist(cardP, c.pos) < 30 && !chars.Any(o => o != c && o.ai.mode == "cardp" && IsPrey(o)) && elevs.Any(e => e.st == 0))
            { if (ai.mode == "cardp" && ai.path != null) return true; int k = nav.Nearest(cardP.WithY(cardP.y + 0.4f), 3); if (k >= 0 && GoTo(c, k, "cardp")) return true; }
            if (ai.mode == "pry" && ai.path != null && hatches.Any(h => !h.open)) return true;
            foreach (var h in hatches)
            {
                if (h.open || V3.Dist(h.p, c.pos) > 36 || c.id % 3 == 0) continue;
                if (ai.mode == "pry" && Hyp2(c.pos.x - h.p.x, c.pos.z - h.p.z) < 1.5f) return true;
                int k = nav.Nearest(h.p.WithY(h.p.y + 0.4f), 2); if (k >= 0 && GoTo(c, k, "pry")) return true;
            }
            return false;
        }
    }
}
