// Bản 11 và 12: vật phẩm (đèn pin, bom khói, băng gạc), tủ trốn, ping "Quái ở đây", cửa mở nhanh hơn khi còn ít khỉ,
// kỹ năng riêng của từng thân quái. Chạy trong Game.Step (cả máy chủ lẫn bản offline).
using System;
using System.Collections.Generic;
using System.Linq;
using static TDM.Core.MathX;

namespace TDM.Core
{
    public partial class Game
    {
        public List<Smoke> smokes = new List<Smoke>();
        public List<Locker> lockers = new List<Locker>();
        public int startCubs; float lastBotPing = -99, balT, lastDoorAt = -1; int lastNeed = 4;

        // ---------------- dựng ván: rải vật phẩm và tủ trốn
        void Init11(Nav nav, byte[] monkeyReach)
        {
            startCubs = Math.Max(1, chars.Count(c => !c.monster));
            var avoid = pickups.Select(p => p.p).ToList();
            int[] kinds = { ItemK.Light, ItemK.Smoke, ItemK.Band };
            var spots = Spread(nav, monkeyReach, Tuning.ItemEach * kinds.Length, 14, k => OnFloor(world, nav.Y[k]) && avoid.All(q => Hyp2(nav.X[k] - q.x, nav.Z[k] - q.z) > 8));
            for (int i = 0; i < spots.Count; i++) pickups.Add(new Pickup { p = spots[i], on = true, kind = kinds[i % kinds.Length] });
            // tủ: đứng sát tường, lưng áp tường, cửa quay ra lối đi
            var dirs = new[] { new V3(1, 0, 0), new V3(-1, 0, 0), new V3(0, 0, 1), new V3(0, 0, -1) };
            // bản 43: map có tủ đặt sẵn (Mất Điện: 12 tủ) thì dùng đúng chỗ đó
            foreach (var a in world.markers.lockers) lockers.Add(new Locker { p = new V3(a[0], a[1], a[2]), yaw = a[3] });
            var cand = lockers.Count > 0 ? new List<V3>() : Spread(nav, monkeyReach, Tuning.Lockers * 8, 9, k => OnFloor(world, nav.Y[k]) && nav.HEAD[k] > 2.3f);
            foreach (var p in cand)
            {
                if (lockers.Count >= Tuning.Lockers) break;
                var o = new V3(p.x, p.y + 1.0f, p.z);
                foreach (var d in dirs)
                {
                    float h = world.RayHit(o, d, 1.7f); if (h > 1.6f || h < 0.45f) continue;
                    // phía trước tủ phải trống ít nhất 2 m để còn lối ra
                    if (world.RayHit(o, d * -1, 1.8f) < 1.7f) continue;
                    // thân tủ (cao 2,1 m) phải nằm gọn, không cắm vào trần thấp
                    if (world.RayHit(new V3(p.x, p.y + 0.3f, p.z), V3.Up, 2.3f) < 2.2f) continue;
                    var c = new V3(p.x + d.x * (h - 0.42f), p.y, p.z + d.z * (h - 0.42f));
                    if (lockers.Any(l => V3.Dist(l.p, c) < 12)) break;
                    if (world.markers.exit.Any(e => Hyp2(e.p.x - c.x, e.p.z - c.z) < 6)) break;
                    lockers.Add(new Locker { p = c, yaw = MathF.Atan2(-d.x, -d.z) });
                    break;
                }
            }
        }
        public static V3 LockerFront(Locker l, float d = 0.75f) => new V3(l.p.x + MathF.Sin(l.yaw) * d, l.p.y, l.p.z + MathF.Cos(l.yaw) * d);

        // ---------------- ai đang bị che: khỉ trong tủ, khỉ trong khói (với quái), quái Quỷ Rỗng đang tàng hình (với khỉ)
        public bool Concealed(Char v, Char c)
        {
            if (v == null || c == null || v == c) return false;
            if (c.hideIn >= 0 && v.monster != c.monster) return true;
            float d = V3.Dist(v.pos, c.pos);
            if (v.monster && !c.monster && d > 2.5f && SmokeBlocks(Eye(v), Center(c))) return true;
            if (!v.monster && c.monster && c.invisT > 0 && d > 5 && v.grabbedBy != c) return true;
            if (v.monster && !c.monster && Blackout && d > 9 && v.senseT <= 0) return true; // bản 15: mất điện
            if (v.monster && !c.monster && d > 3.5f && hazes.Count > 0 && HazeBlocks(Eye(v), Center(c))) return true; // bản 26: khói trong toà nhà
            return false;
        }
        public bool SmokeBlocks(V3 a, V3 b)
        {
            foreach (var s in smokes)
            {
                if (s.t <= 0) continue;
                float R = Tuning.SmokeR * MathF.Min(1, (Tuning.SmokeT - s.t + 0.5f) * 1.5f) * MathF.Min(1, s.t * 0.6f + 0.2f);
                if (V3.Dist(b, s.p) < R || SegDist(a, b, s.p) < R * 0.8f) return true;
            }
            return false;
        }
        static float SegDist(V3 a, V3 b, V3 p)
        {
            var ab = b - a; float l2 = ab.x * ab.x + ab.y * ab.y + ab.z * ab.z; if (l2 < 1e-6f) return V3.Dist(a, p);
            float u = Clamp(((p.x - a.x) * ab.x + (p.y - a.y) * ab.y + (p.z - a.z) * ab.z) / l2, 0, 1);
            return V3.Dist(a + ab * u, p);
        }

        // ---------------- cửa thoát theo số khỉ còn lại
        public int CubsLeft() { int n = 0; foreach (var c in chars) if (IsPrey(c) && !c.infected && !c.traitor) n++; return n; }
        public float DoorAt()
        {
            float b = Catalog.Mode("song").door;
            float lost = 1 - Clamp(CubsLeft() / (float)Math.Max(1, startCubs), 0, 1);
            return b * (1 + Tuning.DoorLost * lost);
        }
        public int NeedStations() { int n = CubsLeft(); return Math.Min(tasks.Count, n <= 2 ? 2 : n == 3 || rules49 && startCubs <= 5 ? 3 : 4); }

        // ---------------- mỗi bước mô phỏng, trước bot và điều khiển
        void Step11(float dt)
        {
            foreach (var s in smokes) s.t -= dt; smokes.RemoveAll(s => s.t <= 0);
            for (int li = 0; li < lockers.Count; li++) { var lb = lockers[li]; if (lb.hitCd > 0) lb.hitCd -= dt; if (lb.Broken) { lb.brokeT -= dt; if (lb.brokeT <= 0) { lb.hp = Tuning.LockerHp; lb.cd = 1; Push(new Ev("lockhit") { idx = new[] { li }, s = lb.hp, p = lb.p }); } } }
            foreach (var l in lockers) { if (l.openT > 0) l.openT -= dt; if (l.cd > 0) l.cd -= dt; if (l.who >= 0 && (l.who >= chars.Count || chars[l.who].hideIn < 0)) l.who = -1; }
            foreach (var c in chars)
            {
                bool edge = c.inp.use && !c.usePrev; c.usePrev = c.inp.use;
                Tick(ref c.blindT, dt); Tick(ref c.blindImm, dt); Tick(ref c.invisT, dt); Tick(ref c.pingCd, dt); Tick(ref c.openCd, dt);
                if (!c.alive || c.escaped) { if (c.hideIn >= 0) LeaveLocker(c, false); continue; }
                if (c.hideIn >= 0)
                {
                    c.hideT += dt;
                    bool want = c.bot ? BotWantsOut(c) : edge && c.hideT > 0.4f;
                    if (want) LeaveLocker(c, false);
                    else if (c.hideT >= Tuning.HideMax) LeaveLocker(c, true);
                    continue;
                }
                if (c.grabbedBy != null && !c.monster && c.inp.ping && c.pingCd <= 0) HelpPing(c, c.pos); // bản 27: bị tóm vẫn kêu cứu được
                if (c.grabbedBy != null || c.thrown || c.jail || c.turnT > 0) continue;
                if (!c.monster)
                {
                    if (c.bot) BotCub11(c);
                    if (c.inp.item && c.item != 0) UseItem(c);
                    if (c.inp.ping && c.pingCd <= 0) Ping(c);
                    // bản 14: cạnh tủ thì trốn tủ, không thì đóng / mở cửa sập
                    if (edge && c.holding == null && !c.climbing && (c.crate >= 0 || c.mover >= 0 || !NearPickup(c)) && !CanFree(c) && !Use27(c) && !Use26(c)) { if (NearLocker(c, Tuning.LockerReach, true) >= 0 || !UseDoor(c)) TryHide(c); } // bản 26: Use26 = thùng gỗ, thẻ thang máy
                }
                else
                {
                    if (c.blindT > 0) { c.inp.grab = c.inp.slash = c.inp.lunge = c.inp.roar = false; }
                    if ((edge || (c.bot && BotOpens(c))) && c.holding == null && c.openCd <= 0 && c.stunT <= 0) TryOpen(c);
                }
            }
            balT -= dt;
            if (balT <= 0) { balT = 1; Balance(); }
        }
        // sau vật lý: khỉ trong tủ đứng yên trong tủ; người khác không đi xuyên qua tủ
        void Post11()
        {
            foreach (var c in chars)
            {
                if (c.hideIn >= 0 && c.hideIn < lockers.Count) { var l = lockers[c.hideIn]; c.pos = new V3(l.p.x, l.p.y + 0.05f, l.p.z); c.vel = V3.Zero; c.yaw = l.yaw; c.climbing = false; c.ground = true; continue; }
                if (!c.alive || c.escaped || c.grabbedBy != null || c.thrown) continue;
                foreach (var l in lockers)
                {
                    float dx = c.pos.x - l.p.x, dz = c.pos.z - l.p.z, R = 0.5f + c.r * 0.8f, d = Hyp2(dx, dz);
                    if (d >= R || c.pos.y > l.p.y + 2.1f) continue;
                    if (d < 1e-4f) { dx = MathF.Sin(l.yaw); dz = MathF.Cos(l.yaw); d = 1; }
                    c.pos.x = l.p.x + dx / d * R; c.pos.z = l.p.z + dz / d * R;
                }
            }
        }

        bool NearPickup(Char c)
        {
            foreach (var p in pickups) if (p.on && p.kind < PickK.Radio && Hyp2(c.pos.x - p.p.x, c.pos.z - p.p.z) < 1.5f && MathF.Abs(c.pos.y - p.p.y) < 1.3f) return true;
            return false;
        }
        public int NearLocker(Char c, float reach, bool free)
        {
            int best = -1; float bd = reach;
            for (int i = 0; i < lockers.Count; i++)
            {
                var l = lockers[i]; if (l.Broken || (free && (l.who >= 0 || l.cd > 0))) continue;
                var f = LockerFront(l); float d = Hyp2(c.pos.x - f.x, c.pos.z - f.z);
                if (d < bd && MathF.Abs(c.pos.y - l.p.y) < 1.2f) { bd = d; best = i; }
            }
            return best;
        }
        void TryHide(Char c)
        {
            if (!IsPrey(c) || !c.ground) return;
            int i = NearLocker(c, Tuning.LockerReach, true); if (i < 0) return;
            var l = lockers[i]; l.who = c.id; c.hideIn = i; c.hideT = 0; c.vel = V3.Zero; c.emoteT = 0; c.st.hides++;
            // có quái đang nhìn thấy lúc chui vào: quái biết tủ này có người
            foreach (var h in chars) if (IsHunter(h) && Sees(h, c, 4, 40)) { l.seenT = t; if (h.bot) { h.ai.noiseP = l.p; h.ai.hasNoise = true; } }
            Sfx("locker", l.p); Push(new Ev("locker") { id = c.id, idx = new[] { i }, s = 1 });
            if (c.isPlayer) Banner(c.id, "ĐANG TRỐN TRONG TỦ (TỐI ĐA " + (int)Tuning.HideMax + " GIÂY)");
        }
        void LeaveLocker(Char c, bool forced)
        {
            int i = c.hideIn; c.hideIn = -1; c.hideT = 0;
            if (i < 0 || i >= lockers.Count) return;
            var l = lockers[i]; if (l.who == c.id) l.who = -1; l.cd = Tuning.HideCd; l.openT = 0.5f;
            if (!c.alive || c.escaped) return;
            var f = LockerFront(l, 0.95f); c.pos = new V3(f.x, l.p.y + 0.05f, f.z); c.yaw = l.yaw; c.vel = new V3(MathF.Sin(l.yaw) * 2, 0, MathF.Cos(l.yaw) * 2);
            Sfx("locker", l.p); Push(new Ev("locker") { id = c.id, idx = new[] { i }, s = 2 });
            if (forced && c.isPlayer) Banner(c.id, "TRONG TỦ NGỘT NGẠT QUÁ, PHẢI RA THÔI");
        }
        void TryOpen(Char h)
        {
            int i = NearLocker(h, Tuning.OpenReach, false); if (i < 0) return;
            var l = lockers[i]; if (l.openT > 0.2f) return;
            h.openCd = 1.0f; l.openT = 0.7f; Sfx("locker", l.p);
            h.yaw = MathF.Atan2(l.p.x - h.pos.x, l.p.z - h.pos.z);
            if (l.who >= 0 && l.who < chars.Count)
            {
                var m = chars[l.who]; LeaveLocker(m, false);
                var fw = new V3(MathF.Sin(l.yaw), 0, MathF.Cos(l.yaw));
                m.vel = new V3(fw.x * 3.5f, 3, fw.z * 3.5f); m.stunT = MathF.Max(m.stunT, 0.8f); m.ground = false;
                Push(new Ev("locker") { id = m.id, by = h.id, idx = new[] { i }, s = 3, hit = true });
                Feed(h.name + " mở tủ và lôi " + m.name + " ra!", "bad");
                if (m.isPlayer) Banner(m.id, "QUÁI MỞ TỦ! CHẠY ĐI");
            }
            else { Push(new Ev("locker") { by = h.id, idx = new[] { i }, s = 3 }); l.cd = MathF.Max(l.cd, 1.5f); }
        }

        // bản 34: quái chém / vồ trúng tủ: tủ móp, khỉ bên trong bị dọa; đủ 3 đòn thì tủ vỡ, khỉ bị hất ra ngoài
        public void HitLocker(int i, Char h)
        {
            if (i < 0 || i >= lockers.Count) return; var l = lockers[i];
            if (l.Broken || l.hitCd > 0) return;
            l.hitCd = 0.45f; l.hp--; l.openT = 0.35f; l.seenT = t; MakeNoise(h, 22);
            if (l.hp > 0)
            {
                Sfx("thump", l.p); Push(new Ev("lockhit") { idx = new[] { i }, s = l.hp, p = l.p, by = h.id });
                if (l.who >= 0 && l.who < chars.Count && chars[l.who].isPlayer) Banner(l.who, "QUÁI ĐANG ĐẬP TỦ! RA HAY Ở?");
                return;
            }
            l.brokeT = Tuning.LockerFix; Sfx("crash", l.p);
            Push(new Ev("lockhit") { idx = new[] { i }, s = 0, p = l.p, by = h.id });
            Feed(h.name + " đập vỡ một tủ trốn!", "bad");
            if (l.who >= 0 && l.who < chars.Count)
            {
                var m = chars[l.who]; LeaveLocker(m, false); l.cd = Tuning.LockerFix;
                var fw = new V3(MathF.Sin(l.yaw), 0, MathF.Cos(l.yaw));
                m.vel = new V3(fw.x * 4.5f, 3.5f, fw.z * 4.5f); m.stunT = MathF.Max(m.stunT, 1.0f); m.ground = false;
                Push(new Ev("locker") { id = m.id, by = h.id, idx = new[] { i }, s = 3, hit = true });
                if (m.isPlayer) Banner(m.id, "TỦ VỠ RỒI! CHẠY ĐI");
            }
        }

        // ---------------- vật phẩm
        void UseItem(Char c)
        {
            int it = c.item;
            if (it == ItemK.Band)
            {
                // bản 24: khỉ không mất tay nữa, băng gạc hồi đầy thể lực
                if (c.stamina >= 95 && !c.tired) { if (c.isPlayer) Banner(c.id, "THỂ LỰC VẪN CÒN ĐẦY"); return; }
                c.stamina = MathF.Min(100, c.stamina + 50); c.tired = false; c.item = 0; c.st.items++; Sfx("bandage", c.pos); Push(new Ev("item") { id = c.id, s = it, p = c.pos });
                Feed(c.name + " băng bó lại, hồi thể lực.", "good");
                if (c.isPlayer) Banner(c.id, "ĐÃ BĂNG BÓ: HỒI NỬA THỂ LỰC");
                return;
            }
            c.item = 0; c.st.items++;
            if (it == ItemK.Smoke)
            {
                var p = c.pos; smokes.Add(new Smoke { p = new V3(p.x, p.y + 1, p.z), t = Tuning.SmokeT });
                Sfx("smoke", p); Push(new Ev("smoke") { id = c.id, p = new V3(p.x, p.y + 1, p.z) });
                if (c.isPlayer) Banner(c.id, "NÉM BOM KHÓI: QUÁI KHÔNG NHÌN XUYÊN KHÓI ĐƯỢC");
                return;
            }
            // đèn pin: rọi theo hướng nhìn
            float yw = c.isPlayer && c.inp.lookYaw.HasValue ? c.inp.lookYaw.Value : c.yaw;
            var fw = new V3(MathF.Sin(yw), 0, MathF.Cos(yw)); var eye = Eye(c);
            int n = 0;
            foreach (var h in chars)
            {
                if (!IsHunter(h)) continue;
                var hc = Center(h); float dx = hc.x - eye.x, dz = hc.z - eye.z, d = Hyp2(dx, dz);
                if (d > Tuning.LightR || (d > 1.2f && (dx * fw.x + dz * fw.z) / d < Tuning.LightCone)) continue;
                if (!world.Los(eye, new V3(h.pos.x, h.pos.y + h.r * 2 + h.h * 0.85f, h.pos.z)) && !world.Los(eye, hc)) continue;
                if (h.blindImm > 0) { if (c.isPlayer) Banner(c.id, "QUÁI VỪA BỊ LOÁ, CHƯA LOÁ LẠI ĐƯỢC"); continue; }
                h.blindT = Tuning.LightBlind; h.blindImm = Tuning.LightImm; h.lungeT = 0; h.slashPend = 0; n++;
                Push(new Ev("blind") { id = h.id, by = c.id });
                if (h.isPlayer) Banner(h.id, "BỊ ĐÈN PIN LÀM LOÁ MẮT!");
            }
            Sfx("flash", c.pos); Push(new Ev("flash") { id = c.id, p = eye, dir = fw, hit = n > 0 });
            if (n > 0) Feed(c.name + " rọi đèn pin làm quái loá mắt!", "good");
            else if (c.isPlayer) Banner(c.id, "RỌI TRƯỢT RỒI");
        }
        bool PickItem(Char c, Pickup p)
        {
            if (p.kind == 0 || p.kind >= PickK.Radio || c.item != 0) return false;
            if (p.kind == ItemK.Band && c.bot && c.stamina > 30 && Rng.F() < 0.9f) return false; // bot còn khoẻ ít khi nhặt băng
            c.item = p.kind; p.on = false; p.t = Tuning.ItemRespawn; Sfx("pick", c.pos);
            if (c.isPlayer) Banner(c.id, p.kind == ItemK.Light ? "NHẶT ĐÈN PIN: BẤM DÙNG ĐỂ LÀM QUÁI LOÁ" : p.kind == ItemK.Smoke ? "NHẶT BOM KHÓI: BẤM DÙNG ĐỂ CHE MẮT QUÁI" : "NHẶT BĂNG GẠC: BẤM DÙNG ĐỂ HỒI NỬA THỂ LỰC");
            return true;
        }

        // ---------------- ping "Quái ở đây": hiện trên bản đồ nhỏ của đồng đội 6 giây
        void Ping(Char c)
        {
            c.pingCd = c.bot ? 12 : Tuning.PingCd;
            V3 at; bool seen = false; Char mon = null; float bd = 70;
            foreach (var h in chars) if (IsHunter(h) && !Concealed(c, h)) { float d = V3.Dist(h.pos, c.pos); if (d < bd && Sees(c, h, 3, 70)) { bd = d; mon = h; } }
            if (mon != null) { at = mon.pos; seen = true; }
            else
            {
                float yw = c.inp.lookYaw ?? c.yaw, pt = c.inp.lookP ?? 0;
                var dir = new V3(MathF.Sin(yw) * MathF.Cos(pt), MathF.Sin(pt), MathF.Cos(yw) * MathF.Cos(pt)); var e = Eye(c);
                float d = world.RayHit(e, dir, 40); at = e + dir * MathF.Max(1, d - 0.3f);
                // bản 27: nhắm vào đồ thì đánh dấu đồ cho đồng đội; đang yếu hoặc dính bẫy thì kêu cứu
                if (MarkPing(c, e, dir, d)) return;
                if (Weak(c) || c.stunT > 0.3f) { HelpPing(c, c.pos); return; }
            }
            foreach (var o in chars)
                if (!o.monster && o.alive && !o.escaped) Push(new Ev("ping") { to = o.id, id = c.id, p = at, hit = seen });
            if (seen) Feed(c.name + ": Quái ở đây!", "warn");
        }

        // ---------------- bot khỉ: trốn tủ, dùng vật phẩm, ping
        void BotCub11(Char c)
        {
            Char h = null; float hd = 1e9f;
            foreach (var x in chars) if (IsHunter(x)) { float d = V3.Dist(x.pos, c.pos); if (d < hd) { hd = d; h = x; } }
            if (h == null) return;
            bool sees = hd < 30 && (frame + c.id) % 6 == 0 && Sees(c, h, 4, 30);
            if (c.item == ItemK.Band && (c.tired || c.stamina < 25)) c.inp.item = true;
            else if (c.item == ItemK.Light && hd < 6.5f && h.blindImm <= 0 && h.holding == null && sees) { c.yaw = MathF.Atan2(h.pos.x - c.pos.x, h.pos.z - c.pos.z); c.inp.item = true; }
            else if (c.item == ItemK.Smoke && hd < 9 && sees && Rng.F() < 0.5f) c.inp.item = true;
            if (sees && c.pingCd <= 0 && hd < 25 && t - lastBotPing > 8 && Rng.F() < 0.08f) { c.inp.ping = true; lastBotPing = t; } // bản 13: bot báo hiệu thưa thôi, không làm rối màn hình người chơi
            // đang bị đuổi gần mà có tủ trống ngay cạnh: chui vào
            if (hd < 12 && c.holding == null && c.grabbedBy == null && keyBy != c && (frame + c.id) % 10 == 0 && NearLocker(c, 3.2f, true) is int li && li >= 0 && Rng.F() < (sees || hd < 7 ? 0.8f : 0.3f))
            {
                var f = LockerFront(lockers[li]); if (Hyp2(c.pos.x - f.x, c.pos.z - f.z) < Tuning.LockerReach) TryHide(c);
                else { c.inp.x = f.x - c.pos.x; c.inp.z = f.z - c.pos.z; float l = Hyp2(c.inp.x, c.inp.z); if (l > 1e-3f) { c.inp.x /= l; c.inp.z /= l; } }
            }
        }
        bool BotWantsOut(Char c)
        {
            if (c.hideT < 4) return false;
            foreach (var h in chars) if (IsHunter(h) && V3.Dist(h.pos, c.pos) < 11) return false;
            return Rng.F() < 0.02f || c.hideT > 9;
        }
        // bot quái đi ngang tủ thì thỉnh thoảng mở; thấy khỉ chui vào thì chắc chắn mở
        bool BotOpens(Char h)
        {
            if (h.blindT > 0 || (frame + h.id) % 6 != 0) return false;
            int i = NearLocker(h, Tuning.OpenReach, false); if (i < 0) return false;
            var l = lockers[i]; if (l.openT > 0 || l.cd > 0.5f) return false;
            if (l.who >= 0 && t - l.seenT < 10) return true;
            return Rng.F() < 0.08f;
        }

        // ---------------- cân bằng cửa thoát theo số khỉ còn lại (mỗi giây xét một lần)
        void Balance()
        {
            if (mode == "song" && !exitsOpen)
            {
                float d = DoorAt();
                if (lastDoorAt >= 0 && d > lastDoorAt + 9 && left > d + 3) Feed("Còn ít khỉ: cửa thoát sẽ mở sớm hơn.", "good");
                lastDoorAt = d;
            }
            else if (mode == "thoat" && !powered)
            {
                int need = NeedStations(), done = tasks.Count(x => x.done);
                if (need < lastNeed && done < need) Feed("Còn ít khỉ: chỉ cần sửa " + need + " trạm điện.", "good");
                lastNeed = need;
                if (done >= need && done > 0) PowerOn();
            }
        }

        // ---------------- bản 12: kỹ năng thân quái
        static bool Skin(Char c, string s) => c.monster && !c.infected && c.skin == s;
        public static float LungeV(Char c) => Tuning.Lunge * (Skin(c, "maw") ? Tuning.MawLunge : 1);
        public static float LungeT(Char c) => Skin(c, "maw") ? Tuning.MawLungeT : 0.38f;
        public static float LungeCd(Char c) => Skin(c, "hollow") ? Tuning.HollowLungeCd : 5;
        public static float RoarCdOf(Char c) => Skin(c, "black") ? Tuning.BlackRoarCd : c.isPlayer ? 12 : 14;
        public static float ClimbK(Char c) => Skin(c, "umber") ? Tuning.UmberClimb : 1;
        public static float StunK(Char c) => Skin(c, "sulfur") ? Tuning.SulfurStun : 1;
        public static float ReachK(Char c) => Skin(c, "ivory") ? Tuning.IvoryReach : 0;
        void OnLunge(Char c) { if (Skin(c, "hollow")) { c.invisT = Tuning.HollowInvis; Push(new Ev("invis") { id = c.id }); } }
    }
}
