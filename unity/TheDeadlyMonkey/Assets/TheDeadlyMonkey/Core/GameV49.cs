// Bản 49: lối chơi mới cho Noel (Sống sót) và Mất Điện (Trốn thoát). Vượt nước và đấu tay đôi không đổi.
// - Bị bắt lần đầu: khỉ con bị nhốt vào lồng. Đồng đội tới sát lồng, giữ nút Dùng 3 giây là cả lồng được thả.
// - Ngồi trong lồng quá lâu, hoặc bị bắt lần thứ hai: khỉ con hoá thành khỉ quái và đi săn tiếp cùng quái (không ai phải ngồi chờ hết ván).
// - Noel: nhặt quà rải trong map, mang về cây thông ở sảnh giữa; đủ quà thì cửa thoát mở.
// - Phe khỉ thắng khi ít nhất một phần ba số khỉ thoát được ra ngoài.
using System;
using System.Collections.Generic;
using System.Linq;
using static TDM.Core.MathX;

namespace TDM.Core
{
    public class Gift { public int id, st, by = -1; public V3 p; } // st: 0 nằm dưới sàn, 1 đang được mang, 2 đã đặt dưới cây

    public partial class Game
    {
        public const float FREE_T = 3, FREE_R = 1.5f, TURN_D = 2.6f, TURN_SWAP = 1.1f, RISE_T = 2.2f, CAMP_R = 8;
        public static float JAIL_T = 45, FREE_SAFE = 4, CATCH_CD = 7, CATCH_FEW = 6, INF_SPEED = 0.86f, INF_SPEED_AI = 0.7f, EXIT_RES = 18, REPAIR_K = 1;
        public const float GIFT_R = 1.4f, GIFT_SLOW = 0.88f, TREE_R = 4.2f, CAGE_H = 3.3f;
        public bool rules49;
        public List<Gift> gifts = new List<Gift>(); public int needGifts, gaveGifts; public V3 treeP;
        // lồng nhốt khỉ: tâm, nửa bề rộng bên trong, tiến độ mở (0..1)
        public bool hasCage, cageBuilt; public V3 cageP; public float cageHx, cageHz, cageProg; float cageSfx;

        public static bool Jailed(Char c) => c.jail;
        public int InCage() { int n = 0; foreach (var c in chars) if (c.alive && c.jail && c.turnT <= 0) n++; return n; }
        // số khỉ phải thoát để phe khỉ thắng: một phần ba (hai quái: một phần tư), ít nhất 1
        public int NeedEscape() => rules49 ? Math.Max(1, startCubs / (chars.Count - startCubs >= 2 ? 4 : 3)) : 1;
        // sàn chính của map: sảnh dưới (0 m) hoặc tầng chính (Noel 7,2 m, Mất Điện 6 m)
        static bool OnFloor(World w, float y, float tol = 0.5f) => y < tol || (w.src != null && w.src.floor > 0 && MathF.Abs(y - w.src.floor) < tol);

        // ---------------- dựng ván
        // chỗ đặt lồng và cây thông (máy người chơi cũng gọi để có cùng vị trí)
        public void Place49()
        {
            rules49 = (mode == "song" || mode == "thoat") && !(opts != null && opts.duel);
            if (!rules49) return;
            hasCage = true;
            if (world.src != null && world.src.id == "blackout") { cageP = V3.Zero; cageHx = 1.6f; cageHz = 1.34f; cageBuilt = false; }
            else
            {
                cageBuilt = true; cageHx = 2.6f; cageHz = 2.3f; cageP = new V3(0, 0, 9); treeP = new V3(-6, 0, -8);
                if (world.src == null || world.src.id != "xmas")
                {
                    // map khác: lồng ở giữa map, cây cách lồng một đoạn
                    int k = world.nav.Nearest(new V3(0, (world.src != null ? world.src.floor : 0) + 0.5f, 0), 12); if (k >= 0) cageP = new V3(world.nav.X[k], world.nav.Y[k], world.nav.Z[k]);
                    treeP = cageP + new V3(-8, 0, -8);
                }
            }
        }
        void Init49(Nav nav, byte[] monkeyReach)
        {
            if (!rules49) return; // Place49 đã chạy ở đầu lúc tạo trận
            if (mode == "song")
            {
                // quái xuất phát cách đàn khỉ 55–75 m (trước đứng tận góc map, cả ván gần như không gặp ai)
                var cub = chars.FirstOrDefault(c => !c.monster); int mk = nav.Nearest(chars[0].pos.WithY(chars[0].pos.y + 0.5f), 8);
                if (cub != null && mk >= 0)
                {
                    var reach = nav.ReachSet(mk, Agent.Monster);
                    var at = Spread(nav, reach, 1, 1, k => OnFloor(world, nav.Y[k]) && nav.Y[k] > cub.pos.y - 1 && nav.HEAD[k] > 3.6f && nav.ok[k] == 1 && nav.pen[k] < 0.5f && Hyp2(nav.X[k] - cub.pos.x, nav.Z[k] - cub.pos.z) is float d && d > 55 && d < 75);
                    if (at.Count > 0) { int i = 0; foreach (var m in chars) if (m.monster) { m.pos = at[0] + new V3(i * 1.6f, 0.05f, 0); m.yaw = MathF.Atan2(cub.pos.x - m.pos.x, cub.pos.z - m.pos.z); i++; } }
                }
                int cubs = Math.Max(1, chars.Count(c => !c.monster));
                needGifts = Clamp(cubs - 1 - 3 * (chars.Count(c => c.monster) - 1), 3, 8); // hai quái thì bớt quà
                // quà rải quanh sảnh giữa, đủ xa cây để phải chạy, không xa tới mức cả ván chỉ đi bộ
                var gp = Spread(nav, monkeyReach, needGifts + 3, 13, k => OnFloor(world, nav.Y[k]) && nav.HEAD[k] > 2.2f && nav.ok[k] == 1 && Hyp2(nav.X[k] - treeP.x, nav.Z[k] - treeP.z) is float d && d > 24 && d < 66);
                foreach (var p in gp) gifts.Add(new Gift { id = gifts.Count, p = p });
                needGifts = Math.Min(needGifts, gifts.Count);
            }
            Regate();
        }
        // lồng dựng thêm (Noel): lưới dẫn đường tránh ra (lồng Mất Điện đã có vách thật trong map)
        void NavCage()
        {
            if (!hasCage || !cageBuilt) return; var nav = world.nav;
            for (int k = 0; k < nav.N; k++)
                if (MathF.Abs(nav.X[k] - cageP.x) < cageHx + 0.75f && MathF.Abs(nav.Z[k] - cageP.z) < cageHz + 0.75f && nav.Y[k] > cageP.y - 0.5f && nav.Y[k] < cageP.y + CAGE_H) nav.blocked[k] = 1;
        }
        // trong lồng dựng thêm hoặc sát song: không rải đồ, thùng, tủ vào đây
        bool InCageZone(float x, float z) => hasCage && cageBuilt && MathF.Abs(x - cageP.x) < cageHx + 1.2f && MathF.Abs(z - cageP.z) < cageHz + 1.2f;
        // khoảng cách từ điểm tới mép ngoài của lồng (0 = sát lồng)
        public float CageDist(V3 p) { if (!hasCage || p.y > cageP.y + 2.5f || p.y < cageP.y - 1.5f) return 1e9f; return Hyp2(MathF.Max(0, MathF.Abs(p.x - cageP.x) - cageHx - 0.2f), MathF.Max(0, MathF.Abs(p.z - cageP.z) - cageHz - 0.2f)); }
        public bool CanFree(Char c) => hasCage && IsPrey(c) && !c.traitor && c.grabbedBy == null && c.hideIn < 0 && c.piggyBy == null && CageDist(c.pos) < FREE_R && InCage() > 0;

        // ---------------- bị bắt
        // lần đầu thì vào lồng, trả về true; lần sau trả về false để đòn đánh chạy như cũ (rồi khỉ hoá quái)
        bool Jail(Char m, Char by)
        {
            if (!rules49 || !hasCage || m.caught > 0) return false;
            var from = m.pos;
            if (m.grabbedBy != null) Detach(m);
            if (by != null && by.holding == m) { by.holding = null; by.hand2 = false; by.killK = 0; by.killT = 0; }
            Strip49(m); LoseCarry(m); if (m.gun != null) DropGun(m);
            m.caught++; m.jail = true; m.jailT = JAIL_T; m.thrown = false; m.thrownBy = -1; m.vel = V3.Zero; m.climbing = false; m.health = 100; m.stamina = 100; m.tired = false; m.fearT = 0; m.stunT = 0.6f; m.flipT = 0;
            int n = InCage() - 1; m.pos = cageP + new V3((n % 3 - 1) * cageHx * 0.55f, 0.06f, (n / 3 % 2 == 0 ? 0.35f : -0.35f) * cageHz); m.prev = m.pos; m.yaw = 0;
            m.ai.path = null; m.ai.mode = "idle"; m.ai.target = null; m.ai.task = null;
            foreach (var h in chars) h.ai.mem.Remove(m.id);
            // vừa nhốt xong một con thì quái phải nghỉ tay một lúc: những con đứng cạnh kịp chạy (ít khỉ, hoặc Noel có hai quái: nghỉ lâu hơn)
            if (by != null) { float cd = CATCH_CD + (startCubs <= 5 || mode == "song" && opts.monsters >= 2 ? CATCH_FEW : 0); by.grabCd = MathF.Max(by.grabCd, cd); by.slashCd = MathF.Max(by.slashCd, cd); by.lungeCd = MathF.Max(by.lungeCd, cd); }
            CageDoor49();
            Sfx("cage", cageP); Push(new Ev("jail") { id = m.id, by = by != null ? by.id : -1, p = from, a = m.pos });
            Feed((by != null ? by.name : "Quái") + " nhốt " + m.name + " vào lồng! Tới lồng cứu bạn.", "bad");
            if (m.isPlayer) Banner(m.id, "BỊ NHỐT VÀO LỒNG! CHỜ BẠN TỚI CỨU");
            foreach (var o in chars) if (o != m && o.isPlayer && IsPrey(o) && !o.traitor) Banner(o.id, m.name.ToUpperInvariant() + " BỊ NHỐT! TỚI LỒNG CỨU BẠN");
            return true;
        }
        // bỏ mọi thứ đang mang / đang dính vào người
        void Strip49(Char m)
        {
            DropGift(m); if (m.crate >= 0) DropCrate(m); if (m.mover >= 0) DropMover(m); if (m.card) DropCard(m.pos);
            if (m.piggy != null) Unpiggy(m); if (m.piggyBy != null) Unpiggy(m.piggyBy);
            m.swing = -1; m.ceilT = 0; m.dashT = 0; m.emoteT = 0; m.workT = 0; if (m.hideIn >= 0) LeaveLocker(m, false);
        }
        public bool CageShut { get { foreach (var c in chars) if (c.alive && c.jail) return true; return false; } }
        // cửa lồng Mất Điện: đóng khi có khỉ bên trong
        void CageDoor49() { bool on = releaseT > 0 || CageShut; foreach (var b in world.blockers) if (b.kind == 5) b.on = on; }
        V3 CageOut(int i)
        {
            // Mất Điện: ra bằng cửa phía +z; Noel: toả quanh lồng
            if (!cageBuilt) return cageP + new V3((i % 3 - 1) * 1.1f, 0.06f, cageHz + 1.2f + i / 3 * 1.1f);
            float s = i % 2 == 0 ? 1 : -1; return cageP + new V3((i / 2 % 3 - 1) * 1.5f, 0.06f, s * (cageHz + 1.1f));
        }
        void FreeAll(Char by)
        {
            int i = 0; cageProg = 0;
            foreach (var m in chars)
            {
                if (!m.alive || !m.jail || m.turnT > 0) continue;
                m.jail = false; m.jailT = 0; m.pos = CageOut(i++); m.prev = m.pos; m.vel = V3.Zero; m.invulnT = FREE_SAFE; m.stamina = 100; m.stunT = 0; m.st.rescued++; by.st.rescues++;
                m.ai.path = null; m.ai.t = 0; m.ai.mode = "idle"; m.ai.idleT = 0;
                if (m.isPlayer) Banner(m.id, "ĐƯỢC " + by.name.ToUpperInvariant() + " CỨU! BỊ BẮT LẦN NỮA LÀ HOÁ QUÁI");
            }
            CageDoor49(); Sfx("gate", cageP); Sfx("rescue", cageP); Push(new Ev("free") { id = by.id, s = i, p = cageP });
            Feed(by.name + " mở lồng, cứu được " + i + " khỉ!", "good"); if (by.isPlayer) Banner(by.id, "BẠN ĐÃ CỨU " + i + " KHỈ! CHẠY NGAY");
            foreach (var h in chars) if (IsHunter(h) && h.turnT <= 0)
                { if (h.isPlayer) Banner(h.id, "LỒNG BỊ MỞ! KHỈ ĐANG CHẠY"); else if (h.ai.target == null && V3.Dist(h.pos, cageP) < 45) { h.ai.noiseP = cageP; h.ai.hasNoise = true; } }
        }

        // ---------------- hoá quái: co giật trong hình khỉ con, rồi đổi thành khỉ quái, rồi đứng dậy đi săn
        void StartTurn(Char m)
        {
            Strip49(m); m.alive = true; m.riseT = 0; m.turnT = TURN_D; m.stunT = TURN_D; m.vel = V3.Zero; m.climbing = false; m.arms = 2; m.health = 100; m.invulnT = 0; m.jailT = 0; m.gun = null; m.item = 0;
            m.st.catches = 0; Sfx("infect", m.pos); Push(new Ev("turn") { id = m.id, s = 1, p = m.pos });
            Feed(m.name + " đang hoá thành khỉ quái!", "bad");
            if (m.isPlayer) Banner(m.id, "BẠN ĐANG HOÁ QUÁI...");
        }
        void SwapTurn(Char m)
        {
            m.monster = true; m.infected = true; m.r = 0.56f; m.h = 1.03f; m.stamina = 100; m.lungeCd = 3; m.roarCd = 10; m.grabCd = 0.5f; m.slashCd = 0.5f; m.carry = 0;
            m.ai = new AiState { t = 0.2f, mode = "patrol" };
            Sfx("roar", m.pos); Push(new Ev("turn") { id = m.id, s = 2, p = m.pos }); Push(new Ev("caught") { id = m.id });
        }
        void EndTurn(Char m)
        {
            m.stunT = 0;
            if (m.jail) { m.jail = false; m.pos = CageOut(m.id % 6); m.prev = m.pos; m.vel = V3.Zero; CageDoor49(); Sfx("crash", cageP); }
            Push(new Ev("turn") { id = m.id, s = 3, p = m.pos });
            if (m.isPlayer) Banner(m.id, "BẠN ĐÃ THÀNH KHỈ QUÁI! ĐI BẮT KHỈ CON");
        }

        // ---------------- quà Noel
        void DropGift(Char c)
        {
            if (c.gift < 0) return; var g = c.gift < gifts.Count ? gifts[c.gift] : null; c.gift = -1; if (g == null || g.st != 1) return;
            var o = new V3(c.pos.x, c.pos.y + 0.6f, c.pos.z); float dd = world.RayHit(o, V3.Down, 20);
            g.st = 0; g.by = -1; g.p = new V3(c.pos.x, dd < 20 ? o.y - dd : c.pos.y, c.pos.z); Push(new Ev("gift") { id = c.id, s = 0, p = g.p, idx = new[] { g.id } });
        }
        void StepGifts()
        {
            foreach (var g in gifts)
            {
                if (g.st == 2) continue;
                if (g.st == 1)
                {
                    var c = chars[g.by]; if (!IsPrey(c) || c.grabbedBy != null || c.gift != g.id) { if (c.gift == g.id) DropGift(c); else { g.st = 0; g.by = -1; } continue; }
                    g.p = c.pos;
                    if (c.traitor || exitsOpen || Hyp2(c.pos.x - treeP.x, c.pos.z - treeP.z) > TREE_R || MathF.Abs(c.pos.y - treeP.y) > 2) continue;
                    g.st = 2; g.by = -1; c.gift = -1; gaveGifts++; c.st.fixes++; c.st.coins += 3; float a = gaveGifts * 0.9f + 0.6f; g.p = new V3(treeP.x + MathF.Cos(a) * 2.75f, treeP.y, treeP.z + MathF.Sin(a) * 2.75f);
                    Sfx("task", treeP); Push(new Ev("gift") { id = c.id, s = 2, p = g.p, idx = new[] { g.id } });
                    int left = Math.Max(0, needGifts - gaveGifts);
                    Feed(c.name + " đặt một món quà dưới cây thông. " + (left > 0 ? "Còn " + left + " món." : "Đủ quà rồi!"), "good");
                    if (c.isPlayer && left > 0) Banner(c.id, "ĐÃ ĐẶT QUÀ! CÒN " + left + " MÓN");
                    if (left == 0) { Sfx("alarm", null); OpenExits(null); }
                    continue;
                }
                if (exitsOpen) continue;
                foreach (var c in chars)
                {
                    if (c.gift >= 0 || !IsPrey(c) || c.grabbedBy != null || c.hideIn >= 0 || c.piggyBy != null || c.crate >= 0 || c.mover >= 0) continue;
                    if (Hyp2(c.pos.x - g.p.x, c.pos.z - g.p.z) > GIFT_R || MathF.Abs(c.pos.y - g.p.y) > 1.4f) continue;
                    g.st = 1; g.by = c.id; c.gift = g.id; Sfx("keypick", c.pos); Push(new Ev("gift") { id = c.id, s = 1, p = g.p, idx = new[] { g.id } });
                    if (c.isPlayer) Banner(c.id, "ĐANG MANG QUÀ: ĐEM VỀ CÂY THÔNG Ở SẢNH GIỮA");
                    break;
                }
            }
        }

        // ---------------- mỗi bước
        void Step49(float dt)
        {
            if (!rules49) return;
            StepGifts();
            // quái đứng canh sát lồng thì đồng hồ hoá quái dừng lại: canh lồng không được lợi gì
            bool camp = false; foreach (var h in chars) if (IsHunter(h) && h.turnT <= 0 && !h.jail && V3.Dist(h.pos, cageP) < CAMP_R) { camp = true; break; }
            foreach (var c in chars)
            {
                if (c.riseT > 0) { c.riseT -= dt; if (c.riseT <= 0) { RiseFromBody(c); StartTurn(c); } continue; }
                if (!c.alive || c.escaped) continue;
                if (c.turnT > 0)
                {
                    float was = c.turnT; c.turnT -= dt; c.stunT = MathF.Max(c.stunT, 0.1f);
                    if (was > TURN_SWAP && c.turnT <= TURN_SWAP) SwapTurn(c);
                    if (c.turnT <= 0) { c.turnT = 0; EndTurn(c); }
                    continue;
                }
                if (c.jail)
                {
                    if (!camp) c.jailT -= dt;
                    if (c.isPlayer && c.jailT < 10 && (int)c.jailT != (int)(c.jailT + dt) && !camp && c.jailT > 0 && (int)c.jailT % 3 == 0) Banner(c.id, "CÒN " + (int)MathF.Ceiling(c.jailT) + " GIÂY LÀ HOÁ QUÁI");
                    if (c.jailT <= 0) StartTurn(c);
                }
            }
            // mở lồng
            int helpers = 0; Char who = null; int inside = InCage();
            if (inside > 0) foreach (var c in chars) if (c.inp.use && c.stunT <= 0 && CanFree(c)) { helpers++; who = c; c.workT = 0.2f; }
            if (helpers > 0)
            {
                cageProg += dt / FREE_T * (1 + 0.5f * (helpers - 1)); cageSfx -= dt; if (cageSfx <= 0) { cageSfx = 0.6f; Sfx("pry", cageP); MakeNoise(who, 26); }
                if (cageProg >= 1) FreeAll(who);
            }
            else cageProg = inside > 0 ? MathF.Max(0, cageProg - dt * 0.35f) : 0;
        }
        void RiseFromBody(Char c)
        {
            var b = bodies.Find(x => x.cub == c.id && x.kind == 0);
            if (b != null) { if (b.by >= 0 && b.by < chars.Count) DropBody(chars[b.by], false); c.pos = b.p; }
            bodies.RemoveAll(x => x.cub == c.id);
            int k = world.nav.Nearest(c.pos.WithY(c.pos.y + 0.4f), 5); if (k >= 0) c.pos = new V3(world.nav.X[k], world.nav.Y[k] + 0.05f, world.nav.Z[k]); c.prev = c.pos; c.vel = V3.Zero;
        }
        // sau va chạm: khỉ trong lồng không ra được, người ngoài không đi xuyên lồng
        void Post49()
        {
            if (!hasCage) return;
            foreach (var c in chars)
            {
                if (!c.alive || c.escaped) continue;
                if (c.jail)
                {
                    // đang hoá quái thì lùi dần vào giữa lồng, vì khỉ quái to, tay dang ra lúc gầm sẽ thò qua song
                    float pad = c.r + 0.05f; if (c.turnT > 0) pad = MathF.Max(pad, pad + (1.3f - pad) * Clamp((TURN_D - c.turnT) / (TURN_D - TURN_SWAP), 0f, 1f));
                    float hx = MathF.Max(0.2f, cageHx - pad), hz = MathF.Max(0.2f, cageHz - pad); c.climbing = false; c.climbCd = 0.3f;
                    c.pos.x = Clamp(c.pos.x, cageP.x - hx, cageP.x + hx); c.pos.z = Clamp(c.pos.z, cageP.z - hz, cageP.z + hz); c.pos.y = Clamp(c.pos.y, cageP.y, cageP.y + 1.2f);
                    continue;
                }
                if (c.grabbedBy != null || c.thrown || c.hideIn >= 0 || releaseT > 0 && !cageBuilt) continue;
                float dx = c.pos.x - cageP.x, dz = c.pos.z - cageP.z;
                if (!cageBuilt) { if (MathF.Abs(dx) < cageHx && MathF.Abs(dz) < cageHz && c.pos.y < cageP.y + 3 && c.pos.y > cageP.y - 1 && chars.Any(o => o.alive && o.jail)) { c.pos = CageOut(c.id % 6); c.prev = c.pos; c.ai.path = null; } continue; }
                float lx = cageHx + 0.15f + c.r, lz = cageHz + 0.15f + c.r;
                if (MathF.Abs(dx) >= lx || MathF.Abs(dz) >= lz || c.pos.y > cageP.y + CAGE_H || c.pos.y < cageP.y - 1) continue;
                if (lx - MathF.Abs(dx) < lz - MathF.Abs(dz)) c.pos.x = cageP.x + (dx < 0 ? -lx : lx); else c.pos.z = cageP.z + (dz < 0 ? -lz : lz);
            }
        }
        // hết ván theo luật mới; true = đã xét xong
        bool End49(List<Char> live, ref string win, ref string why)
        {
            if (!rules49) return false;
            if (live.Count > 0 && left > 0) return true;
            int need = NeedEscape(); bool ok = escaped >= need;
            win = ok ? "monkey" : "monster";
            why = ok ? escaped + " khỉ đã thoát ra ngoài" : (live.Count == 0 && escaped == 0 ? "Tất cả khỉ đã bị bắt" : (live.Count > 0 ? "Hết giờ, " : "") + "mới có " + escaped + " khỉ thoát, cần " + need);
            return true;
        }

        // ---------------- bot
        // khỉ trong lồng: đi qua đi lại chờ cứu
        void AiJail(Char c, float dt)
        {
            var I = c.inp; I.sprint = I.use = false; c.ai.t -= dt;
            if (c.ai.t <= 0) { c.ai.t = Rng.F(0.6f, 1.8f); if (Rng.F() < 0.5f) { float a = Rng.F(TAU); c.ai.goalP = new V3(MathF.Sin(a), 0, MathF.Cos(a)); } else c.ai.goalP = V3.Zero; }
            I.x = c.ai.goalP.x * 0.5f; I.z = c.ai.goalP.z * 0.5f;
        }
        // việc của khỉ máy theo luật mới; true = đã có việc
        bool Think49(Char c, Char th, float td)
        {
            if (!rules49 || c.traitor) return false;
            var ai = c.ai; var nav = world.nav;
            // cứu bạn: con gần lồng nhất đi (hai con nếu lồng có từ 3 khỉ), không đi khi quái đang canh lồng ngay trước mắt
            int inside = InCage();
            if (inside > 0 && t > ai.noRescueT)
            {
                float dc = V3.Dist(c.pos, cageP); int closer = 0, want = inside >= 3 ? 3 : 2;
                foreach (var o in chars) if (o != c && IsPrey(o) && !o.traitor && o.grabbedBy == null && (o.ai.mode == "cage" ? V3.Dist(o.pos, cageP) < dc + 12 : V3.Dist(o.pos, cageP) < dc - 6)) closer++;
                bool guarded = false; foreach (var h in chars) if (IsHunter(h) && h.turnT <= 0 && V3.Dist(h.pos, cageP) < 7 && dc < 30) guarded = true;
                if (guarded) { if (ai.mode == "cage") { ai.mode = "idle"; ai.path = null; ai.noRescueT = t + 5; } }
                else if (closer < want && (!exitsOpen || dc < EXIT_RES))
                {
                    if (ai.mode == "cage" && (ai.path != null || CageDist(c.pos) < FREE_R)) return true;
                    int cn = CageNode(c); if (cn >= 0) { ai.bad.Remove(cn); if (GoTo(c, cn, "cage")) return true; }
                }
            }
            else if (ai.mode == "cage") { ai.mode = "idle"; ai.path = null; ai.idleT = 0; }
            if (mode != "song" || exitsOpen) return false;
            if (c.gift >= 0)
            {
                if (ai.mode == "tree" && ai.path != null) return true;
                int best = -1; float bd = 1e9f;
                for (int i = 0; i < 8; i++) { float a = i * TAU / 8; int k = nav.Nearest(new V3(treeP.x + MathF.Cos(a) * 3.4f, treeP.y + 0.4f, treeP.z + MathF.Sin(a) * 3.4f), 1.5f); if (k < 0 || nav.blocked[k] != 0) continue; float d = Hyp2(nav.X[k] - c.pos.x, nav.Z[k] - c.pos.z) + (Bad(c, k) ? 40 : 0); if (d < bd) { bd = d; best = k; } }
                if (best >= 0) ai.bad.Remove(best); return best >= 0 && GoTo(c, best, "tree");
            }
            if (c.id % 4 == 3 && gaveGifts < needGifts - 1 && Rng.F() < 0.25f) return false; // vài con thỉnh thoảng đi nhặt đồ, chuối
            if (ai.mode == "gift" && ai.path != null && ai.giftI >= 0 && ai.giftI < gifts.Count && gifts[ai.giftI].st == 0) return true;
            Gift bg = null; float bs = 1e9f;
            foreach (var g in gifts)
            {
                if (g.st != 0) continue; float d = Hyp2(g.p.x - c.pos.x, g.p.z - c.pos.z) + MathF.Abs(g.p.y - c.pos.y) * 1.5f; if (Bad(c, nav.Nearest(g.p.WithY(g.p.y + 0.4f), 3))) d += 60;
                foreach (var o in chars) if (o != c && IsPrey(o) && o.ai.mode == "gift" && o.ai.giftI == g.id) d += 45;
                if (d < bs) { bs = d; bg = g; }
            }
            if (bg == null) return false;
            ai.giftI = bg.id; int gn = nav.Nearest(bg.p.WithY(bg.p.y + 0.4f), 3); ai.bad.Remove(gn); return GoTo(c, gn, "gift");
        }
        bool Bad(Char c, int k) => c.ai.bad.TryGetValue(k, out float bt) && bt > t;
        int CageNode(Char c)
        {
            var nav = world.nav; int best = -1; float bd = 1e9f;
            for (int i = 0; i < 12; i++)
            {
                float a = i * TAU / 12, s = MathF.Sin(a), q = MathF.Cos(a); if (!cageBuilt && q < 0.3f) continue; // Mất Điện: đứng phía cửa lồng
                int k = nav.Nearest(new V3(cageP.x + s * (cageHx + 1.15f), cageP.y + 0.4f, cageP.z + q * (cageHz + 1.15f)), 1.2f); if (k < 0 || nav.blocked[k] != 0 || CageDist(new V3(nav.X[k], nav.Y[k], nav.Z[k])) > FREE_R - 0.2f) continue;
                float d = Hyp2(nav.X[k] - c.pos.x, nav.Z[k] - c.pos.z) + ((i + c.id) % 3) * 0.6f + (Bad(c, k) ? 20 : 0); if (d < bd) { bd = d; best = k; }
            }
            return best;
        }
        // tới lồng rồi thì đứng giữ nút Dùng
        void Bot49(Char c)
        {
            if (rules49 && c.ai.mode == "cage" && CanFree(c)) { c.inp.use = true; c.inp.x = c.inp.z = 0; c.inp.sprint = false; c.yaw += AngD(c.yaw, MathF.Atan2(cageP.x - c.pos.x, cageP.z - c.pos.z)) * 0.2f; }
        }
        // quái máy đi tuần: thỉnh thoảng ghé qua cây thông, quà, lồng
        int Patrol49(Char c)
        {
            if (!rules49 || exitsOpen) return -1; float r = Rng.F();
            if (InCage() > 0 && r < 0.2f) return world.nav.NearReachable(c.ai.reach, cageP + new V3(6, 0, 6));
            if (mode == "song" && r < 0.55f) { var g = gifts.Where(x => x.st != 2).ToList(); if (r < 0.3f || g.Count == 0) return world.nav.NearReachable(c.ai.reach, treeP + new V3(4, 0, 0)); return world.nav.NearReachable(c.ai.reach, Rng.Pick(g).p); }
            return -1;
        }
    }
}
