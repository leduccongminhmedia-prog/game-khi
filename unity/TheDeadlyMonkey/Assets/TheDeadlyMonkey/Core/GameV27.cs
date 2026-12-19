// Bản 27: cõng bạn, đánh dấu đồ cho đồng đội, kêu cứu, quái giả giọng khỉ, bộ đàm, trang sổ tay, quái bò trên trần,
// thử thách tuần (luật lạ cả ván). Chạy giống nhau ở máy chủ và chơi thử offline.
using System;
using System.Collections.Generic;
using System.Linq;
using static TDM.Core.MathX;

namespace TDM.Core
{
    public static class PickK { public const int Radio = 10, Page = 11; } // đồ nhặt bằng cách đi qua (không chiếm ô vật phẩm)

    public partial class Game
    {
        public const float PIGGY_SLOW = 0.72f, PIGGY_MAX = 15, LURE_CD = 30, CEIL_MAX = 6, MARK_R = 1.6f;
        public string challenge;
        // luật thử thách tuần: tên và mô tả (máy chủ, sảnh và màn kết quả dùng chung)
        public static readonly string[] CHALLENGES = { "toi", "nhanh", "suong", "tay" };
        public static string ChallengeName(string k, bool en) => k == "toi" ? (en ? "Lights out" : "Không đèn") : k == "nhanh" ? (en ? "Turbo monster" : "Quái siêu tốc") : k == "suong" ? (en ? "Thick fog" : "Sương mù dày") : k == "tay" ? (en ? "Bare hands" : "Tay không") : "";
        public static string ChallengeDesc(string k, bool en) => k == "toi" ? (en ? "The power is out the whole match: the monster only sees cubs up close." : "Mất điện cả ván: quái chỉ thấy khỉ ở thật gần.")
            : k == "nhanh" ? (en ? "The monster runs 30% faster all match." : "Quái chạy nhanh hơn 30% suốt ván.")
            : k == "suong" ? (en ? "Thick fog all match: nobody sees far." : "Sương dày cả ván: không ai nhìn được xa.")
            : k == "tay" ? (en ? "No items and no slingshots on the map." : "Không có vật phẩm và ná cao su trên bản đồ.") : "";
        public static string ChallengeFur(string k) => "tt_" + k;

        void Init27(Nav nav, byte[] monkeyReach)
        {
            challenge = opts?.challenge;
            if (challenge == "tay") pickups.RemoveAll(p => p.kind < PickK.Radio);
            if (challenge == "toi" || challenge == "suong") { gevKind = challenge == "toi" ? "blackout" : "fog"; gevT = 1e6f; }
            // bộ đàm (2 cái) và trang sổ tay (2 trang khác nhau mỗi ván) rải chỗ khỉ tới được
            var avoid = pickups.Select(p => p.p).ToList();
            var spots = Spread(nav, monkeyReach, 4, 18, k => nav.Y[k] < 0.5f && avoid.All(q => Hyp2(nav.X[k] - q.x, nav.Z[k] - q.z) > 6));
            var pg = new List<int>(); for (int i = 0; i < Lore.Count; i++) pg.Add(i);
            for (int i = 0; i < spots.Count; i++)
            {
                if (i < 2) pickups.Add(new Pickup { p = spots[i], on = true, kind = PickK.Radio });
                else { int j = Rng.I(pg.Count); pickups.Add(new Pickup { p = spots[i], on = true, kind = PickK.Page, ammo = pg[j] }); pg.RemoveAt(j); }
            }
        }

        // ---------------- trước khi điều khiển: cõng bạn, nhặt bộ đàm / trang sổ tay, giả giọng, bò trần
        void Step27(float dt)
        {
            foreach (var c in chars)
            {
                Tick(ref c.lureCd, dt); Tick(ref c.dropT, dt);
                if (c.piggy != null)
                {
                    var m = c.piggy; c.piggyT += dt;
                    bool bad = !c.alive || c.escaped || c.grabbedBy != null || c.thrown || c.hideIn >= 0 || c.climbing || c.stunT > 0
                        || !m.alive || m.escaped || m.grabbedBy != null || m.thrown || m.piggyBy != c || c.piggyT > PIGGY_MAX;
                    if (bad || m.inp.jump || (m.bot && m.stamina > 80 && m.fearT <= 0 && c.piggyT > 4)) Unpiggy(c);
                    else { m.stamina = MathF.Min(100, m.stamina + 18 * dt); Tick(ref m.fearT, dt); m.tired = m.stamina < 20 && m.tired; c.dashCd = MathF.Max(c.dashCd, 0.3f); }
                }
                if (!c.alive || c.escaped || c.grabbedBy != null || c.hideIn >= 0) continue;
                if (!c.monster)
                {
                    // đi qua bộ đàm / trang sổ tay là nhặt
                    foreach (var p in pickups)
                    {
                        if (!p.on || p.kind < PickK.Radio || Hyp2(c.pos.x - p.p.x, c.pos.z - p.p.z) > 1.3f || MathF.Abs(c.pos.y - p.p.y) > 1.4f) continue;
                        if (p.kind == PickK.Radio && !c.radio)
                        {
                            p.on = false; p.t = 1e9f; c.radio = true; Sfx("pick", c.pos); Push(new Ev("radio") { id = c.id });
                            if (c.isPlayer) Banner(c.id, "NHẶT BỘ ĐÀM: NÓI ĐƯỢC VỚI ĐỒNG ĐỘI Ở XA CÓ BỘ ĐÀM");
                        }
                        else if (p.kind == PickK.Page)
                        {
                            p.on = false; p.t = 1e9f; if (!c.pages.Contains(p.ammo)) c.pages.Add(p.ammo); Sfx("keypick", c.pos);
                            Push(new Ev("lore") { id = c.id, s = p.ammo, to = c.id });
                            if (c.isPlayer) Banner(c.id, "NHẶT TRANG SỔ TAY: " + Lore.Title(p.ammo, false).ToUpperInvariant());
                        }
                    }
                    if (c.bot) BotCub27(c, dt);
                }
                else
                {
                    if (c.inp.ping && c.lureCd <= 0 && c.holding == null && (!c.infected || mode != "nhiem")) Lure(c);
                    if (c.bot && !c.infected && c.lureCd <= 0 && c.ai.target == null && releaseT <= 0 && t > 40 && Rng.F() < dt * 0.02f) Lure(c);
                    Ceil27(c, dt);
                }
            }
            foreach (var m in chars) { m.carried = m.piggyBy != null; m.carrying = m.piggy != null; }
        }

        // ---------------- sau va chạm: người được cõng nằm trên lưng người cõng; quái trên trần dính sát trần
        void Post27(float dt)
        {
            foreach (var c in chars)
            {
                if (c.piggy != null)
                {
                    var m = c.piggy; var f = Fwd(c);
                    m.pos = new V3(c.pos.x - f.x * 0.32f, c.pos.y + 0.95f, c.pos.z - f.z * 0.32f); m.vel = c.vel; m.yaw = c.yaw; m.ground = c.ground; m.climbing = false;
                }
                if (c.ceilT > 0)
                {
                    float hgt = c.r * 2 + c.h;
                    float up = world.RayHit(new V3(c.pos.x, c.pos.y + hgt - 0.2f, c.pos.z), V3.Up, 1.4f);
                    if (up >= 1.4f) { CeilDrop(c); continue; } // hết trần (lỗ trần, khoảng trống cao): rơi xuống
                    c.ceilY = c.pos.y + hgt - 0.2f + up; c.pos.y = c.ceilY - hgt - 0.03f; c.vel.y = 0; c.ground = false; c.climbing = false;
                }
                // vừa từ trần rơi xuống mà chạm đất cạnh khỉ: tóm luôn
                if (c.dropT > 0 && c.monster && c.ground && c.holding == null && c.alive)
                {
                    c.dropT = 0; c.grabCd = 0;
                    if (TryGrab(c, false, true) && TryGrab(c, false)) { var h = c.holding; if (h != null) Feed(c.name + " từ trên trần rơi xuống tóm gọn " + h.name + "!", "bad"); Push(new Ev("ceilgrab") { id = c.id, p = c.pos }); }
                }
            }
        }

        // ---------------- cõng bạn: khỉ yếu (hụt hơi, vừa thoát tay quái, choáng, dính bẫy) thì đồng đội cõng đi, cả hai đi chậm
        public static bool Weak(Char m) => IsPrey(m) && m.grabbedBy == null && m.hideIn < 0 && m.piggyBy == null && m.piggy == null && !m.traitor
            && (m.stamina < 30 || m.tired || m.fearT > 0 || m.stunT > 0.3f);
        public Char WeakMate(Char c)
        {
            if (c.monster || c.piggy != null || c.piggyBy != null || c.crate >= 0 || c.holding != null) return null;
            Char best = null; float bd = 1.9f;
            foreach (var m in chars) if (m != c && Weak(m)) { float d = V3.Dist(m.pos, c.pos); if (d < bd) { bd = d; best = m; } }
            return best;
        }
        bool Use27(Char c)
        {
            if (c.monster || c.crate >= 0) return false;
            if (c.piggy != null) { Unpiggy(c); return true; }
            var m = WeakMate(c); if (m == null || !c.ground) return false;
            c.piggy = m; m.piggyBy = c; c.piggyT = 0; m.vel = V3.Zero; m.stunT = 0; m.climbing = false; c.emoteT = 0;
            Sfx("pick", c.pos); Push(new Ev("piggy") { id = c.id, by = m.id, s = 1 });
            Feed(c.name + " cõng " + m.name + " chạy!", "good");
            if (c.isPlayer) Banner(c.id, "ĐANG CÕNG " + m.name.ToUpperInvariant() + ": DÙNG ĐỂ ĐẶT XUỐNG");
            if (m.isPlayer) Banner(m.id, "ĐƯỢC " + c.name.ToUpperInvariant() + " CÕNG: NHẢY ĐỂ XUỐNG");
            return true;
        }
        void Unpiggy(Char c)
        {
            var m = c.piggy; c.piggy = null; c.carrying = false; if (m == null) return;
            if (m.piggyBy == c) { m.piggyBy = null; m.carried = false; }
            if (m.alive && !m.escaped && m.grabbedBy == null)
            {
                var f = Fwd(c); float back = world.RayHit(Center(c), f * -1, 1.2f);
                m.pos = new V3(c.pos.x - f.x * MathF.Min(0.9f, back - 0.3f), c.pos.y + 0.2f, c.pos.z - f.z * MathF.Min(0.9f, back - 0.3f)); m.vel = new V3(0, 2, 0);
            }
            Push(new Ev("piggy") { id = c.id, by = m.id, s = 0 });
        }
        void BotCub27(Char c, float dt)
        {
            // bot cõng bạn yếu khi quái không ở quá gần (cố chạy tới cửa, chỗ trốn như mọi khi)
            if (c.piggy == null && c.crate < 0 && Rng.F() < dt * 0.8f)
            {
                float hd = 1e9f; foreach (var h in chars) if (IsHunter(h)) hd = MathF.Min(hd, V3.Dist(h.pos, c.pos));
                if (hd > 9 && WeakMate(c) != null) Use27(c);
            }
            else if (c.piggy != null && c.piggyT > 6 && Rng.F() < dt * 0.3f) Unpiggy(c);
        }

        // ---------------- đánh dấu đồ cho đồng đội (bấm ping nhắm vào đồ) và kêu cứu (bị tóm, dính bẫy, đang yếu)
        // trả về nhãn và vị trí đồ gần đường nhắm nhất; null nếu không nhắm vào đồ nào
        (string vi, string en, V3 p)? MarkAt(V3 eye, V3 dir, float dist)
        {
            (string, string, V3)? best = null; float bs = 1e9f;
            void Try(V3 q, string vi, string en)
            {
                var d = q - eye; float along = d.x * dir.x + d.y * dir.y + d.z * dir.z; if (along < 0.5f || along > dist + 2.5f) return;
                var cl = eye + dir * along; float off = V3.Dist(cl, q); if (off > MARK_R + along * 0.03f) return;
                float sc = off + along * 0.02f; if (sc < bs) { bs = sc; best = (vi, en, q); }
            }
            if (keyOn) Try(keyP.WithY(keyP.y + 0.4f), "Chìa ở đây", "Key here");
            if (cardOn) Try(cardP.WithY(cardP.y + 0.4f), "Thẻ thang máy ở đây", "Elevator card here");
            foreach (var p in pickups) if (p.on) Try(p.p.WithY(p.p.y + 0.6f), p.kind == 0 ? "Ná cao su" : p.kind == ItemK.Light ? "Đèn pin" : p.kind == ItemK.Smoke ? "Bom khói" : p.kind == ItemK.Band ? "Băng gạc" : p.kind == PickK.Radio ? "Bộ đàm" : "Trang sổ tay",
                p.kind == 0 ? "Slingshot" : p.kind == ItemK.Light ? "Flashlight" : p.kind == ItemK.Smoke ? "Smoke bomb" : p.kind == ItemK.Band ? "Bandage" : p.kind == PickK.Radio ? "Walkie-talkie" : "Notebook page");
            foreach (var l in lockers) Try(l.p.WithY(l.p.y + 1), l.who < 0 ? "Tủ trống" : "Tủ có người", l.who < 0 ? "Empty locker" : "Locker taken");
            foreach (var s in tasks) if (!s.done) Try(s.p.WithY(s.p.y + 1.2f), mode == "thoat" ? "Trạm điện" : "Cầu dao", mode == "thoat" ? "Power station" : "Breaker");
            foreach (var h in hatches) Try(h.p.WithY(h.p.y + 0.3f), "Nắp cống", "Sewer hatch");
            foreach (var e in elevs) Try(e.p.WithY(e.p.y + 1.5f), "Thang máy", "Elevator");
            foreach (var cr in crates) if (cr.st == 0) Try(cr.p.WithY(cr.p.y + 0.5f), "Thùng gỗ", "Crate");
            foreach (var e in world.markers.exit) Try(e.p.WithY(1.5f), "Cửa thoát", "Exit");
            return best;
        }
        // gọi từ Ping khi không thấy quái: nhắm vào đồ thì đánh dấu đồ
        bool MarkPing(Char c, V3 eye, V3 dir, float dist)
        {
            var m = MarkAt(eye, dir, dist); if (m == null) return false;
            var (vi, en, p) = m.Value;
            foreach (var o in chars) if (!o.monster && o.alive && !o.escaped && !(o.traitor && o != c)) Push(new Ev("ping") { to = o.id, id = c.id, p = p, s = 1, text = vi, side = en });
            return true;
        }
        void HelpPing(Char c, V3 at)
        {
            c.pingCd = c.bot ? 12 : Tuning.PingCd;
            foreach (var o in chars) if (!o.monster && o.alive && !o.escaped) Push(new Ev("ping") { to = o.id, id = c.id, p = at, s = 2, text = "Cứu tôi!", side = "Help me!" });
            Feed(c.name + ": Cứu tôi!", "warn");
        }
        // quái giả giọng một khỉ kêu cứu ở chỗ mình đứng (khỉ thật kêu cứu cũng hiện y hệt)
        void Lure(Char c)
        {
            var cubs = chars.Where(m => !m.monster && !m.infected).ToList(); if (cubs.Count == 0) return;
            var who = cubs[Rng.I(cubs.Count)]; c.lureCd = LURE_CD;
            foreach (var o in chars) if (!o.monster && o.alive && !o.escaped) Push(new Ev("ping") { to = o.id, id = who.id, p = c.pos, s = 2, text = "Cứu tôi!", side = "Help me!" });
            Feed(who.name + ": Cứu tôi!", "warn");
            Push(new Ev("lure") { id = c.id, to = c.id, by = who.id });
            if (c.isPlayer) Banner(c.id, "ĐÃ GIẢ GIỌNG " + who.name.ToUpperInvariant() + " KÊU CỨU");
        }

        // ---------------- quái bò trên trần: đang bò tường lên sát trần thì bấm Nhảy để bám trần; bấm Đánh / Nhảy để rơi xuống tóm khỉ bên dưới
        // bản 32: Thắng "bỏ tính năng bò trên trần đi": tắt hẳn (CEIL_ON = false), quái không bám trần được nữa
        public const bool CEIL_ON = false;
        public const bool BARS_ON = false; // bản 33: bỏ giàn xà đu
        void Ceil27(Char c, float dt)
        {
            if (!CEIL_ON) { if (c.ceilT > 0) CeilDrop(c); return; }
            if (c.infected || c.holding != null || c.stunT > 0) { if (c.ceilT > 0) CeilDrop(c); return; }
            if (c.ceilT > 0)
            {
                c.ceilT -= dt;
                if (c.ceilT <= 0 || c.inp.slash || (c.inp.jump && c.ceilT < CEIL_MAX - 0.3f)) { c.inp.slash = false; c.inp.jump = false; CeilDrop(c); }
                return;
            }
            if (!c.climbing || !c.inp.jump || !c.isPlayer) return;
            float hgt = c.r * 2 + c.h, up = world.RayHit(new V3(c.pos.x, c.pos.y + hgt - 0.2f, c.pos.z), V3.Up, 2);
            if (up > 0.9f) return;
            c.ceilT = CEIL_MAX; c.climbing = false; c.vel = V3.Zero; c.inp.jump = false; c.ceilY = c.pos.y + hgt - 0.2f + up;
            if (c.hasWall) { c.pos.x += c.wallN.x * 0.6f; c.pos.z += c.wallN.z * 0.6f; }
            Sfx("claw", c.pos); Push(new Ev("ceil") { id = c.id, s = 1 });
            if (c.isPlayer) Banner(c.id, "ĐANG BÒ TRÊN TRẦN: ĐÁNH HOẶC NHẢY ĐỂ RƠI XUỐNG TÓM KHỈ");
        }
        void CeilDrop(Char c)
        {
            if (c.ceilT <= 0) return;
            c.ceilT = 0; c.dropT = 1.4f; c.vel = new V3(c.vel.x * 0.5f, -2, c.vel.z * 0.5f); Push(new Ev("ceil") { id = c.id, s = 0 });
        }
        // bò trên trần: đi theo hướng bấm, chậm hơn đi bộ
        void CeilMove(Char c, float dt)
        {
            float mx = c.inp.x, mz = c.inp.z, ml = Hyp2(mx, mz); float mag = MathF.Min(1, ml); if (ml > 1e-3f) { mx /= ml; mz /= ml; }
            float sp = Tuning.Hunt.walk * 0.8f * mag, a = 1 - MathF.Exp(-dt * 8);
            c.vel.x += (mx * sp - c.vel.x) * a; c.vel.z += (mz * sp - c.vel.z) * a; c.vel.y = 0;
        }
    }
}
