// Bản 26: phần giao thức cho đồ mới (thùng gỗ, tường mỏng, thang máy, nắp cống, thẻ, khoá cửa, khói, vệt mùi, kẻ phản bội)
// và bản ghi phát lại ván (máy chủ ghi, máy người chơi tải về xem từ góc nhìn quái). Dùng chung cho máy chủ và máy người chơi.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TDM.Core
{
    public static partial class Proto26
    {
        public const int F_CARD = 1 << 18, F_RADIO = 1 << 19, F_CARRIED = 1 << 20, F_CARRYING = 1 << 21, F_CEIL = 1 << 22; // bản 27: bộ đàm, được cõng, đang cõng, bò trên trần
        static void N(StringBuilder sb, float v) => Json.Num(sb, Proto.R2(v));
        // thùng gỗ [id, trạng thái, người bê, x, y, z, hướng]
        public static string Crates(Game G)
        {
            var sb = new StringBuilder(256); sb.Append('[');
            for (int i = 0; i < G.crates.Count; i++)
            {
                var c = G.crates[i]; if (i > 0) sb.Append(',');
                sb.Append('[').Append(c.id).Append(',').Append(c.st).Append(',').Append(c.by).Append(','); N(sb, c.p.x); sb.Append(','); N(sb, c.p.y); sb.Append(','); N(sb, c.p.z); sb.Append(','); N(sb, c.yaw); sb.Append(']');
            }
            return sb.Append(']').ToString();
        }
        // bản 38: đồ dời được đã rời chỗ cũ [id, trạng thái, người cầm, x, y, z, hướng, đổ (0/1), hướng đổ]; đồ không có tên là đang ở chỗ cũ
        public static string Movers(Game G)
        {
            var sb = new StringBuilder(64); sb.Append('['); bool first = true;
            foreach (var m in G.movers)
            {
                if (m.AtHome) continue; if (!first) sb.Append(','); first = false;
                sb.Append('[').Append(m.id).Append(',').Append(m.st).Append(',').Append(m.by).Append(','); N(sb, m.p.x); sb.Append(','); N(sb, m.p.y); sb.Append(','); N(sb, m.p.z); sb.Append(','); N(sb, m.yaw); sb.Append(',').Append(m.fallen ? 1 : 0).Append(','); N(sb, m.tipYaw); sb.Append(']');
            }
            return sb.Append(']').ToString();
        }
        // vệt mùi gần quái [x, z, tuổi] (tối đa 90 điểm trong 45 m)
        public static string Scents(Game G, V3 at, bool all = false)
        {
            var sb = new StringBuilder(512); sb.Append('['); bool first = true; int n = 0;
            for (int i = G.scents.Count - 1; i >= 0 && n < (all ? 260 : 90); i--)
            {
                var s = G.scents[i]; if (!all && MathX.Hyp2(s.p.x - at.x, s.p.z - at.z) > 45) continue;
                if (!first) sb.Append(','); first = false; n++;
                sb.Append('['); N(sb, s.p.x); sb.Append(','); N(sb, s.p.y); sb.Append(','); N(sb, s.p.z); sb.Append(','); Json.Num(sb, MathF.Round(G.t - s.t)); sb.Append(']');
            }
            return sb.Append(']').ToString();
        }
        // bản 49: quà Noel [cần, đã đặt, [id, trạng thái, người mang, x, y, z]...]; quà đang mang không gửi chỗ (không lộ người mang ở sau tường)
        public static string Gifts(Game G)
        {
            var sb = new StringBuilder(256); sb.Append('[').Append(G.needGifts).Append(',').Append(G.gaveGifts);
            foreach (var g in G.gifts)
            {
                sb.Append(",[").Append(g.id).Append(',').Append(g.st).Append(',').Append(g.by);
                if (g.st != 1) { sb.Append(','); N(sb, g.p.x); sb.Append(','); N(sb, g.p.y); sb.Append(','); N(sb, g.p.z); }
                sb.Append(']');
            }
            return sb.Append(']').ToString();
        }
        // phần trạng thái gửi mọi lượt (nhỏ): tường mỏng, thang máy, nắp cống, thẻ, khoá cửa, khói, kẻ phản bội
        public static void WriteG(StringBuilder sb, Game G, Char v, bool god)
        {
            var w = G.world;
            if (w.thin.Count > 0) { sb.Append(",\"tw\":\""); foreach (var b in w.thin) sb.Append(b.on ? '1' : '0'); sb.Append('"'); }
            if (G.elevs.Count > 0) { sb.Append(",\"el\":["); for (int i = 0; i < G.elevs.Count; i++) { var e = G.elevs[i]; if (i > 0) sb.Append(','); sb.Append('[').Append(e.st).Append(','); N(sb, e.t); sb.Append(','); N(sb, e.lockT); sb.Append(']'); } sb.Append(']'); }
            if (G.hatches.Count > 0) { sb.Append(",\"hh\":["); for (int i = 0; i < G.hatches.Count; i++) { var h = G.hatches[i]; if (i > 0) sb.Append(','); sb.Append('['); N(sb, h.prog); sb.Append(',').Append(h.open ? 1 : 0).Append(','); N(sb, h.lockT); sb.Append(']'); } sb.Append(']'); }
            if (G.elevs.Count > 0) { sb.Append(",\"cd\":[").Append(G.cardOn ? 1 : 0).Append(','); N(sb, G.cardP.x); sb.Append(','); N(sb, G.cardP.y); sb.Append(','); N(sb, G.cardP.z); sb.Append(',').Append(G.cardBy != null ? G.cardBy.id : -1).Append(']'); }
            if (G.exitLock.Any(x => x > 0)) { sb.Append(",\"xl\":["); for (int i = 0; i < G.exitLock.Length; i++) { if (i > 0) sb.Append(','); N(sb, MathF.Max(0, G.exitLock[i])); } sb.Append(']'); }
            if (G.hazes.Count > 0) { sb.Append(",\"hz\":["); for (int i = 0; i < G.hazes.Count; i++) { var h = G.hazes[i]; if (i > 0) sb.Append(','); sb.Append('['); N(sb, h.p.x); sb.Append(','); N(sb, h.p.z); sb.Append(','); N(sb, h.r); sb.Append(','); N(sb, h.t); sb.Append(','); N(sb, h.max); sb.Append(']'); } sb.Append(']'); }
            if (G.rules49) { sb.Append(",\"cg\":"); N(sb, G.cageProg); } // bản 49: tiến độ mở lồng
            if (G.traitorC != null && (god || (v != null && (v.monster || v == G.traitorC || G.over)))) sb.Append(",\"tt\":").Append(G.traitorC.id);
        }
        // thêm vào tin "init": mã map, vị trí thang máy, nắp cống, vũng nước
        public static void Init(JObj o, Game G)
        {
            var src = G.world.src;
            if (!string.IsNullOrEmpty(G.challenge)) o["chal"] = G.challenge; // bản 27: cho máy người chơi biết ván này là thử thách tuần
            if (G.elevs.Count > 0) o["el0"] = G.elevs.Select(e => (object)new List<object> { (double)Proto.R2(e.p.x), (double)Proto.R2(e.p.y), (double)Proto.R2(e.p.z), (double)Proto.R3(e.yaw) }).ToList();
            if (G.hatches.Count > 0) o["hc0"] = G.hatches.Select(h => (object)new List<object> { (double)Proto.R2(h.p.x), (double)Proto.R2(h.p.z) }).ToList();
            if (G.puddles.Count > 0) o["pd"] = G.puddles.Select(p => (object)new List<object> { (double)Proto.R2(p[0]), (double)Proto.R2(p[1]), (double)Proto.R2(p[2]) }).ToList();
            o["r49"] = G.rules49; if (G.gifts.Count > 0) o["gf0"] = Json.Parse(Gifts(G));
            o["cr0"] = Json.Parse(Crates(G));
        }
        // id map gửi trong init
        public static string MapId(MapSource s) => s != null && MapData.Has(s.id) ? s.id : MapData.Default; // bản 36: mã map mới (MapData)

        // ---------------- ảnh chụp "toàn cảnh" (thấy hết mọi người): dùng cho bản ghi phát lại
        public static string GodSnap(Game G, List<Ev> ev)
        {
            var sb = new StringBuilder(3000);
            sb.Append("{\"t\":\"s\",\"gt\":"); Json.Num(sb, Proto.R3(G.t));
            sb.Append(",\"c\":["); for (int i = 0; i < G.chars.Count; i++) { if (i > 0) sb.Append(','); Proto.WriteChar(sb, G.chars[i], false); }
            sb.Append("],\"g\":{\"l\":"); N(sb, G.left); sb.Append(",\"rl\":"); N(sb, G.releaseT); sb.Append(",\"rv\":"); N(sb, G.revealT);
            sb.Append(",\"eo\":").Append(G.exitsOpen ? 1 : 0).Append(",\"oi\":"); Json.W(sb, G.openIdx);
            sb.Append(",\"tk\":["); for (int i = 0; i < G.tasks.Count; i++) { var t = G.tasks[i]; if (i > 0) sb.Append(','); sb.Append('['); N(sb, t.prog); sb.Append(',').Append(t.done ? 1 : 0).Append(',').Append(t.who != 0 ? 1 : 0).Append(']'); }
            sb.Append("],\"esc\":").Append(G.escaped).Append(",\"d\":").Append(G.door);
            if (G.mode == "thoat") { sb.Append(",\"ky\":[").Append(G.keyOn ? 1 : 0).Append(','); N(sb, G.keyP.x); sb.Append(','); N(sb, G.keyP.y); sb.Append(','); N(sb, G.keyP.z); sb.Append(',').Append(G.keyBy != null ? G.keyBy.id : -1).Append(',').Append(G.powered ? 1 : 0).Append(']'); }
            if (G.world.doors.Count > 0) { sb.Append(",\"dr\":\""); foreach (var d in G.world.doors) sb.Append(d.st); sb.Append('"'); }
            if (G.gevKind != null) { sb.Append(",\"ge\":["); Json.Q(sb, G.gevKind); sb.Append(','); N(sb, G.gevT); sb.Append(']'); }
            sb.Append(",\"co\":"); Json.Q(sb, string.Concat(G.coins.Select(k => k.on ? '1' : '0')));
            sb.Append(",\"pk\":["); for (int i = 0; i < G.pickups.Count; i++) { var p = G.pickups[i]; if (i > 0) sb.Append(','); sb.Append('[').Append(p.on ? 1 : 0).Append(','); N(sb, p.p.x); sb.Append(','); N(sb, p.p.y); sb.Append(','); N(sb, p.p.z); if (p.kind != 0) sb.Append(',').Append(p.kind); sb.Append(']'); }
            sb.Append("],\"bd\":["); for (int i = 0; i < G.bodies.Count; i++) { var b = G.bodies[i]; if (i > 0) sb.Append(','); sb.Append('[').Append(b.id).Append(',').Append(b.kind).Append(',').Append(b.cub).Append(',').Append(b.side).Append(',').Append(b.off).Append(',').Append(b.by).Append(','); N(sb, b.p.x); sb.Append(','); N(sb, b.p.y); sb.Append(','); N(sb, b.p.z); sb.Append(','); N(sb, b.yaw); sb.Append(']'); }
            sb.Append("],\"cr\":").Append(Crates(G));
            if (G.scents.Count > 0) sb.Append(",\"sn\":").Append(Scents(G, V3.Zero, true));
            if (G.gifts.Count > 0) sb.Append(",\"gf\":").Append(Gifts(G));
            WriteG(sb, G, null, true);
            sb.Append('}');
            bool any = false;
            foreach (var e in ev)
            {
                if (e.to != -1 || e.type == "banner" || e.type == "feed" || e.type == "noise" || e.type == "idle") continue;
                sb.Append(any ? "," : ",\"ev\":["); any = true; Proto.WriteEvent(sb, e);
            }
            if (any) sb.Append(']');
            if (G.over) { sb.Append(",\"over\":{\"win\":"); Json.Q(sb, G.overWin ?? ""); sb.Append(",\"why\":"); Json.Q(sb, G.overWhy ?? ""); sb.Append(",\"at\":"); Json.Num(sb, G.overAt); sb.Append('}'); }
            return sb.Append('}').ToString();
        }
        // tin "init" cho bản ghi: người xem là quái đầu tiên
        public static JObj GodInit(Game G)
        {
            var mon = G.chars.FirstOrDefault(c => c.monster);
            static object V(V3 p) => new List<object> { (double)Proto.R3(p.x), (double)Proto.R3(p.y), (double)Proto.R3(p.z) };
            var o = new JObj("init")
            {
                ["me"] = (double)(mon != null ? mon.id : 0), ["mode"] = G.mode, ["map"] = MapId(G.world.src), ["diff"] = G.diff, ["n"] = (double)G.chars.Count, ["gameT"] = (double)G.t, ["replay"] = true,
                ["chars"] = G.chars.Select(c => (object)new JObj { ["id"] = (double)c.id, ["kind"] = c.Kind, ["name"] = c.name, ["uid"] = (double)0, ["fur"] = c.fur, ["hat"] = c.hat, ["scarf"] = c.scarf, ["acc"] = c.monster ? null : c.acc, ["sling"] = c.sling, ["skin"] = c.monster ? c.skin : null, ["weap"] = c.monster ? c.weap : null, ["fx"] = c.fx }).ToList(),
                ["coins"] = G.coins.Select(k => V(k.p)).ToList(), ["bins"] = G.bins.Select(b => V(b.p)).ToList(), ["tasks"] = G.tasks.Select(t => V(t.p)).ToList(), ["door"] = (double)G.door,
                ["lk"] = G.lockers.Select(l => (object)new List<object> { (double)Proto.R3(l.p.x), (double)Proto.R3(l.p.y), (double)Proto.R3(l.p.z), (double)Proto.R3(l.yaw), (double)l.hp }).ToList(), ["sc"] = (double)G.startCubs,
            };
            Init(o, G);
            return o;
        }
    }

    // bản ghi một ván: dòng đầu là tin init, mỗi dòng sau là một ảnh chụp (5 lần mỗi giây)
    public class ReplayRec
    {
        public string init; public readonly List<string> frames = new List<string>(); readonly List<Ev> pend = new List<Ev>();
        float next; public const float STEP = 0.2f; public const int MAX = 2400; public bool full;
        public ReplayRec(Game G) { init = Json.Write(Proto26.GodInit(G)); }
        // gọi sau mỗi bước mô phỏng, trước khi xoá G.ev
        public void Step(Game G)
        {
            if (full) return;
            pend.AddRange(G.ev);
            if (G.t < next && !G.over) return;
            next = G.t + STEP; frames.Add(Proto26.GodSnap(G, pend)); pend.Clear();
            if (frames.Count >= MAX || (G.over && G.t - G.overAt > 2.5f)) full = true;
        }
        public string Text() { var sb = new StringBuilder(init.Length + frames.Sum(f => f.Length + 1)); sb.Append(init).Append('\n'); foreach (var f in frames) sb.Append(f).Append('\n'); return sb.ToString(); }
        public static byte[] Gzip(string s)
        {
            using var ms = new System.IO.MemoryStream();
            using (var gz = new System.IO.Compression.GZipStream(ms, System.IO.Compression.CompressionLevel.Optimal)) { var b = Encoding.UTF8.GetBytes(s); gz.Write(b, 0, b.Length); }
            return ms.ToArray();
        }
        public static string Gunzip(byte[] b)
        {
            using var ms = new System.IO.MemoryStream(b); using var gz = new System.IO.Compression.GZipStream(ms, System.IO.Compression.CompressionMode.Decompress); using var o = new System.IO.MemoryStream();
            gz.CopyTo(o); return Encoding.UTF8.GetString(o.ToArray());
        }
    }
}
