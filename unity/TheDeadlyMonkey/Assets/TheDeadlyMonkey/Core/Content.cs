// Bản 14: nội dung chỉnh bằng tệp dữ liệu, không cần sửa mã: giá đồ, tên, màu, thêm lông / thân quái / vũ khí / hiệu ứng mới,
// thời gian từng chế độ, chữ mô tả kỹ năng, tên bot. Máy chủ đọc data/content.json (chưa có thì tự ghi bản mẫu),
// rồi gửi cho mọi người chơi khi vào (máy chủ là nơi quyết định, máy người chơi chỉ hiện theo).
// Xem HUONG_DAN_MO_RONG.md ở thư mục gốc dự án.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace TDM.Core
{
    public static class Content
    {
        public const int VERSION = 2; // bản 44g: 2 = ba chế độ mới của bản 43 (tên, mô tả, thời gian của bản 1 đã cũ)
        public static string Raw; // nội dung đang dùng (máy chủ gửi đi)

        public static string Apply(string json)
        {
            if (!Json.TryParse(json, out var o) || !(o is JObj root)) return "content.json không đọc được (sai cú pháp JSON).";
            ApplyObj(root); Raw = Json.Write(root); return null;
        }
        public static void ApplyObj(object root)
        {
            if (!(root is JObj r)) return;
            var modes = Json.A(r.GetValueOrDefault("modes"));
            if (FileVersion(r) < 2) modes = null; // bản 44g: phần chế độ của tệp cũ (Chạy trốn, Bật đủ 3 cầu dao, 210 giây) bỏ qua, dùng của mã
            if (modes != null) foreach (var x in modes)
                {
                    if (!(x is JObj m)) continue; var id = Json.S(m.GetValueOrDefault("id")); var d = Array.Find(Catalog.Modes, k => k.id == id); if (d == null) continue; // chế độ mới cần thêm luật trong mã
                    if (Json.IsNum(m.GetValueOrDefault("time"))) d.time = MathX.Clamp(Json.F(m["time"]), 60, 600);
                    if (Json.IsNum(m.GetValueOrDefault("door"))) d.door = MathX.Clamp(Json.F(m["door"]), 0, 300);
                    d.name = Json.S(m.GetValueOrDefault("name")) ?? d.name; d.nameEn = Json.S(m.GetValueOrDefault("nameEn")) ?? d.nameEn;
                    d.desc = Json.S(m.GetValueOrDefault("desc")) ?? d.desc; d.descEn = Json.S(m.GetValueOrDefault("descEn")) ?? d.descEn;
                }
            Catalog.Fur = Items(r, "fur", Catalog.Fur); Catalog.Skin = Items(r, "skin", Catalog.Skin); Catalog.Weap = Items(r, "weap", Catalog.Weap); Catalog.Fx = Items(r, "fx", Catalog.Fx);
            if (r.GetValueOrDefault("perks") is JObj pk) foreach (var kv in pk) { var a = Json.A(kv.Value); if (a != null && a.Count >= 2) Catalog.PerkText[kv.Key] = new[] { Json.S(a[0]) ?? "", Json.S(a[1]) ?? "" }; }
            var names = Json.A(r.GetValueOrDefault("botNames"));
            if (names != null && names.Count >= 4) { var l = new List<string>(); foreach (var n in names) if (n is string s && s.Length > 0 && s.Length <= 16) l.Add(s); if (l.Count >= 4) Catalog.Names = l.ToArray(); }
        }
        public static int FileVersion(object root) => root is JObj r && Json.IsNum(r.GetValueOrDefault("version")) ? Json.I(r["version"]) : 1;
        static Item[] Items(JObj r, string key, Item[] cur)
        {
            var a = Json.A(r.GetValueOrDefault(key)); if (a == null) return cur;
            var list = new List<Item>(cur);
            foreach (var x in a)
            {
                if (!(x is JObj j)) continue; var id = Json.S(j.GetValueOrDefault("id")); if (string.IsNullOrEmpty(id) || id.Length > 24 || id.Contains("+")) continue;
                if (key == "weap" && id == "talons") continue; // bản 35: găng ba móng đã thành món găng riêng (content.json cũ vẫn có dòng này)
                var it = list.Find(k => k.id == id); bool add = it == null; if (add) it = new Item { id = id, name = id, nameEn = id };
                it.name = Json.S(j.GetValueOrDefault("name")) ?? it.name; it.nameEn = Json.S(j.GetValueOrDefault("nameEn")) ?? it.nameEn;
                if (Json.S(j.GetValueOrDefault("color")) is string c && c.StartsWith("#") && uint.TryParse(c.Substring(1), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var cv)) it.c = cv;
                if (Json.IsNum(j.GetValueOrDefault("price"))) it.price = Math.Max(0, Json.I(j["price"]));
                if (j.ContainsKey("award")) it.award = Json.S(j["award"]);
                if (Json.IsNum(j.GetValueOrDefault("ads"))) it.ads = Math.Max(0, Math.Min(50, Json.I(j["ads"])));
                var parts = Json.A(j.GetValueOrDefault("parts")); if (parts != null && key == "weap") { var ps = new List<string>(); foreach (var p in parts) if (p is string s && s != "talons") ps.Add(s); it.parts = ps.ToArray(); }
                if (it.parts == null && key == "weap") it.parts = new string[0];
                if (Json.B(j.GetValueOrDefault("remove")) && list.Count > 1 && list[0] != it) { list.Remove(it); continue; }
                if (add) list.Add(it);
            }
            return list.ToArray();
        }

        // bản mẫu (dễ đọc, mỗi món một dòng) để người làm game sửa
        public static string Export()
        {
            var sb = new StringBuilder();
            sb.Append("{\n  \"version\": ").Append(VERSION).Append(",\n");
            sb.Append("  \"note\": \"Sửa xong khởi động lại máy chủ. Giá bằng chuối, màu dạng #rrggbb. award: bac / vang / kc = quà cuối mùa, không bán. ads: số quảng cáo cần xem để mở (đặt price 0 nếu chỉ mở bằng quảng cáo). Thêm món mới: thêm một dòng với id mới.\",\n");
            sb.Append("  \"modes\": [\n");
            for (int i = 0; i < Catalog.Modes.Length; i++)
            {
                var m = Catalog.Modes[i]; sb.Append("    {\"id\": "); Q(sb, m.id); sb.Append(", \"time\": ").Append(m.time.ToString(CultureInfo.InvariantCulture)).Append(", \"door\": ").Append(m.door.ToString(CultureInfo.InvariantCulture));
                sb.Append(", \"name\": "); Q(sb, m.name); sb.Append(", \"nameEn\": "); Q(sb, m.nameEn); sb.Append(", \"desc\": "); Q(sb, m.desc); sb.Append(", \"descEn\": "); Q(sb, m.descEn); sb.Append('}');
                sb.Append(i < Catalog.Modes.Length - 1 ? ",\n" : "\n");
            }
            sb.Append("  ],\n");
            foreach (var (key, list) in new[] { ("fur", Catalog.Fur), ("skin", Catalog.Skin), ("weap", Catalog.Weap), ("fx", Catalog.Fx) })
            {
                sb.Append("  \"").Append(key).Append("\": [\n");
                for (int i = 0; i < list.Length; i++)
                {
                    var it = list[i]; sb.Append("    {\"id\": "); Q(sb, it.id); sb.Append(", \"name\": "); Q(sb, it.name); sb.Append(", \"nameEn\": "); Q(sb, it.nameEn);
                    sb.Append(", \"color\": \"#").Append(it.c.ToString("x6")).Append("\", \"price\": ").Append(it.price);
                    if (it.award != null) { sb.Append(", \"award\": "); Q(sb, it.award); }
                    if (it.ads > 0) sb.Append(", \"ads\": ").Append(it.ads);
                    if (it.parts != null) { sb.Append(", \"parts\": ["); for (int k = 0; k < it.parts.Length; k++) { if (k > 0) sb.Append(", "); Q(sb, it.parts[k]); } sb.Append(']'); }
                    sb.Append('}').Append(i < list.Length - 1 ? ",\n" : "\n");
                }
                sb.Append("  ],\n");
            }
            sb.Append("  \"perks\": {\n");
            var skins = Catalog.Skin;
            for (int i = 0; i < skins.Length; i++) { sb.Append("    "); Q(sb, skins[i].id); sb.Append(": ["); Q(sb, Catalog.Perk(skins[i].id, false)); sb.Append(", "); Q(sb, Catalog.Perk(skins[i].id, true)); sb.Append(']').Append(i < skins.Length - 1 ? ",\n" : "\n"); }
            sb.Append("  },\n  \"botNames\": [");
            for (int i = 0; i < Catalog.Names.Length; i++) { if (i > 0) sb.Append(", "); Q(sb, Catalog.Names[i]); }
            sb.Append("]\n}\n");
            return sb.ToString();
        }
        static void Q(StringBuilder sb, string s) => Json.Q(sb, s ?? "");
    }
}
