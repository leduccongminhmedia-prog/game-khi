// Bản 15: sự kiện ngẫu nhiên trong ván (mất điện, sương dày, quái nổi điên), kỹ năng riêng của từng mặt quái
// (phím K: đánh hơi / tàng hình / đặt bẫy), bẫy kẹp, biểu cảm có số (0 vẫy tay … 4 chỉ tay).
using System;
using System.Collections.Generic;
using static TDM.Core.MathX;

namespace TDM.Core
{
    public class Trap { public V3 p; public int owner; public float t; public bool on = true; }

    public partial class Game
    {
        // ---------------- sự kiện ngẫu nhiên
        public string gevKind; public float gevT; float gevNext = -1; int gevCount;
        public static readonly string[] GEV = { "blackout", "fog", "frenzy", "haze" }; // bản 26: khói tràn
        public static string GevName(string k, bool en) => k == "blackout" ? (en ? "BLACKOUT" : "MẤT ĐIỆN") : k == "fog" ? (en ? "THICK FOG" : "SƯƠNG DÀY") : k == "frenzy" ? (en ? "MONSTER FRENZY" : "QUÁI NỔI ĐIÊN") : k == "haze" ? (en ? "SMOKE SPREADING" : "KHÓI TRÀN") : "";
        public float FrenzyK(Char c) => (gevKind == "frenzy" && c.monster && !c.infected ? 1.22f : 1) * (challenge == "nhanh" && c.monster && !c.infected ? 1.3f : 1); // bản 27: thử thách tuần "Quái siêu tốc"
        // quái chỉ thấy khỉ ở gần khi mất điện (máy chủ dùng để giấu vị trí khỉ ở xa)
        public bool Blackout => gevKind == "blackout";
        public List<Trap> traps = new List<Trap>();

        void Step15(float dt)
        {
            if (opts != null && opts.events && !over && opts.humans != null)
            {
                if (gevNext < 0) gevNext = t + Rng.F(55, 85);
                if (gevKind != null) { gevT -= dt; if (gevT <= 0) { Push(new Ev("gevent") { side = "", n = gevKind }); gevKind = null; } }
                else if (t >= gevNext && gevCount < 3 && left > 35)
                {
                    gevKind = GEV[Rng.I(GEV.Length)]; gevT = gevKind == "frenzy" ? 18 : gevKind == "fog" ? 26 : gevKind == "haze" ? 24 : 22; gevCount++; gevNext = t + Rng.F(60, 90);
                    Push(new Ev("gevent") { side = gevKind, s = (int)gevT });
                    if (gevKind == "haze") HazeEvent();
                    Feed(gevKind == "blackout" ? "Mất điện toàn kho! Quái chỉ thấy khỉ ở thật gần." : gevKind == "fog" ? "Sương dày tràn vào, nhìn xa không thấy gì." : gevKind == "haze" ? "Khói tràn vào vài nơi trong toà nhà: trốn vào khói thì quái khó thấy." : "Quái nổi điên, chạy nhanh hơn trong 18 giây!", gevKind == "frenzy" ? "bad" : "good");
                    Sfx(gevKind == "blackout" ? "power" : "horn", null);
                }
            }
            // kỹ năng và bẫy
            foreach (var c in chars)
            {
                Tick(ref c.skillCd, dt); Tick(ref c.senseT, dt);
                if (c.isPlayer && c.inp.skill) UseSkill(c);
                if (c.bot && c.monster && !c.infected && c.skillCd <= 0 && c.alive && Rng.F() < dt * 0.08f) UseSkill(c);
            }
            for (int i = traps.Count - 1; i >= 0; i--)
            {
                var tr = traps[i]; tr.t -= dt; if (tr.t <= 0 || !tr.on) { traps.RemoveAt(i); continue; }
                foreach (var c in chars)
                {
                    if (c.monster || !c.alive || c.escaped || c.grabbedBy != null || c.hideIn >= 0 || !c.ground) continue;
                    if (Hyp2(c.pos.x - tr.p.x, c.pos.z - tr.p.z) > 0.85f || MathF.Abs(c.pos.y - tr.p.y) > 0.8f) continue;
                    // bản 27: bẫy dán: dính chặt 2 giây, khỉ hét to (mọi quái nghe thấy trong 45 m), quái thấy vị trí 4 giây
                    tr.on = false; c.stunT = MathF.Max(c.stunT, 2f); c.vel = V3.Zero; c.spotT = MathF.Max(c.spotT, 4);
                    if (c.piggy != null) Unpiggy(c); if (c.piggyBy != null) Unpiggy(c.piggyBy);
                    Sfx("trap", tr.p); Sfx("scream", c.pos); MakeNoise(c, 45); Push(new Ev("trap") { id = c.id, p = tr.p, by = tr.owner });
                    Feed(c.name + " dính bẫy dán, hét toáng lên!", "bad"); if (c.isPlayer) Banner(c.id, "DÍNH BẪY DÁN! ĐỨNG IM 2 GIÂY");
                    break;
                }
            }
        }
        // mặt quái nào dùng kỹ năng nào
        public static string SkillOf(Char c) => !c.monster || c.infected ? null : c.skin == "hollow" ? "invis" : c.skin == "black" || c.skin == "umber" ? "trap" : "sense";
        public static string SkillName(string k, bool en) => k == "invis" ? (en ? "Vanish" : "Tàng hình") : k == "trap" ? (en ? "Glue trap" : "Bẫy dán") : k == "sense" ? (en ? "Sniff" : "Đánh hơi") : "";
        public static string SkillDesc(string k, bool en) => k == "invis" ? (en ? "Invisible for 5 s (K)" : "Tàng hình 5 giây (K)") : k == "trap" ? (en ? "Drop a hidden glue trap, max 2: a cub that steps in is stuck 2 s and screams (K)" : "Đặt bẫy dán giấu, tối đa 2 cái: khỉ giẫm vào dính 2 giây và hét to (K)") : k == "sense" ? (en ? "See cubs within 35 m through walls for 5 s (K)" : "Thấy khỉ trong 35 m xuyên tường 5 giây (K)") : "";
        public static float SkillCdOf(string k) => k == "invis" ? 30 : k == "trap" ? 20 : 26;
        void UseSkill(Char c)
        {
            var k = SkillOf(c); if (k == null || c.skillCd > 0 || !c.alive || c.stunT > 0 || c.holding != null) return;
            if (k == "trap")
            {
                if (!c.ground) return;
                var mine = traps.FindAll(x => x.owner == c.id); if (mine.Count >= 2) traps.Remove(mine[0]);
                traps.Add(new Trap { p = c.pos, owner = c.id, t = 90 }); Sfx("trapset", c.pos);
                if (c.isPlayer) Banner(c.id, "ĐÃ ĐẶT BẪY");
            }
            else if (k == "invis") { c.invisT = 5; Sfx("vanish", c.pos); Push(new Ev("invis") { id = c.id }); }
            else { c.senseT = 5; Sfx("sniff", c.pos); Push(new Ev("sense") { id = c.id, to = c.isPlayer ? c.id : -1 }); }
            c.skillCd = SkillCdOf(k);
        }
        // quái đang đánh hơi thấy khỉ này không (máy chủ dùng khi chọn ai được gửi vị trí)
        public bool Senses(Char v, Char c) => v.monster && v.senseT > 0 && !c.monster && c.alive && V3.Dist(v.pos, c.pos) < 35;
    }
}
