// JSON nhỏ gọn dùng chung cho máy chủ .NET và Unity (Unity không có sẵn System.Text.Json).
// Đọc ra: null, bool, double, string, List<object>, Dictionary<string, object>.
// Ghi: các kiểu trên cùng int, long, float, mảng số, Raw (chuỗi JSON có sẵn).
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace TDM.Core
{
    public sealed class JRaw { public readonly string json; public JRaw(string j) { json = j; } }
    public class JObj : Dictionary<string, object>
    {
        public JObj() { }
        public JObj(string t) { this["t"] = t; }
        public JObj Set(string k, object v) { this[k] = v; return this; }
    }

    public static class Json
    {
        static readonly CultureInfo IC = CultureInfo.InvariantCulture;

        // ---------------- đọc
        public static object Parse(string s)
        {
            int i = 0; var v = Val(s, ref i); Ws(s, ref i);
            if (i != s.Length) throw new FormatException("json: dư ký tự");
            return v;
        }
        public static bool TryParse(string s, out object v)
        {
            try { v = Parse(s); return true; } catch { v = null; return false; }
        }
        static void Ws(string s, ref int i) { while (i < s.Length && (s[i] == ' ' || s[i] == '\t' || s[i] == '\n' || s[i] == '\r')) i++; }
        static object Val(string s, ref int i)
        {
            Ws(s, ref i); if (i >= s.Length) throw new FormatException("json: hết chuỗi");
            char c = s[i];
            if (c == '{')
            {
                var o = new JObj(); i++; Ws(s, ref i);
                if (i < s.Length && s[i] == '}') { i++; return o; }
                for (int guard = 0; guard < 100000; guard++)
                {
                    Ws(s, ref i); if (i >= s.Length || s[i] != '"') throw new FormatException("json: cần tên trường");
                    string k = Str(s, ref i); Ws(s, ref i);
                    if (i >= s.Length || s[i] != ':') throw new FormatException("json: cần :"); i++;
                    o[k] = Val(s, ref i); Ws(s, ref i);
                    if (i < s.Length && s[i] == ',') { i++; continue; }
                    if (i < s.Length && s[i] == '}') { i++; return o; }
                    throw new FormatException("json: cần , hoặc }");
                }
                throw new FormatException("json: quá dài");
            }
            if (c == '[')
            {
                var a = new List<object>(); i++; Ws(s, ref i);
                if (i < s.Length && s[i] == ']') { i++; return a; }
                for (int guard = 0; guard < 1000000; guard++)
                {
                    a.Add(Val(s, ref i)); Ws(s, ref i);
                    if (i < s.Length && s[i] == ',') { i++; continue; }
                    if (i < s.Length && s[i] == ']') { i++; return a; }
                    throw new FormatException("json: cần , hoặc ]");
                }
                throw new FormatException("json: quá dài");
            }
            if (c == '"') return Str(s, ref i);
            if (Lit(s, ref i, "true")) return true;
            if (Lit(s, ref i, "false")) return false;
            if (Lit(s, ref i, "null")) return null;
            int st = i;
            if (s[i] == '-') i++;
            while (i < s.Length && ((s[i] >= '0' && s[i] <= '9') || s[i] == '.' || s[i] == 'e' || s[i] == 'E' || s[i] == '+' || s[i] == '-')) i++;
            if (i == st) throw new FormatException("json: ký tự lạ");
            if (!double.TryParse(s.Substring(st, i - st), NumberStyles.Float, IC, out double d)) throw new FormatException("json: số sai");
            return d;
        }
        static bool Lit(string s, ref int i, string w)
        {
            if (string.CompareOrdinal(s, i, w, 0, w.Length) != 0) return false;
            i += w.Length; return true;
        }
        static string Str(string s, ref int i)
        {
            i++; var sb = new StringBuilder();
            while (i < s.Length)
            {
                char c = s[i++];
                if (c == '"') return sb.ToString();
                if (c != '\\') { sb.Append(c); continue; }
                if (i >= s.Length) break;
                char e = s[i++];
                switch (e)
                {
                    case '"': sb.Append('"'); break;
                    case '\\': sb.Append('\\'); break;
                    case '/': sb.Append('/'); break;
                    case 'b': sb.Append('\b'); break;
                    case 'f': sb.Append('\f'); break;
                    case 'n': sb.Append('\n'); break;
                    case 'r': sb.Append('\r'); break;
                    case 't': sb.Append('\t'); break;
                    case 'u':
                        if (i + 4 > s.Length) throw new FormatException("json: \\u sai");
                        if (i + 4 > s.Length) throw new FormatException("json: \\u cụt"); sb.Append((char)int.Parse(s.Substring(i, 4), NumberStyles.HexNumber, IC)); i += 4; break;
                    default: throw new FormatException("json: thoát sai");
                }
            }
            throw new FormatException("json: chuỗi chưa đóng");
        }

        // ---------------- ghi
        public static string Write(object v) { var sb = new StringBuilder(256); W(sb, v); return sb.ToString(); }
        public static void W(StringBuilder sb, object v)
        {
            switch (v)
            {
                case null: sb.Append("null"); return;
                case JRaw r: sb.Append(r.json); return;
                case string s: Q(sb, s); return;
                case bool b: sb.Append(b ? "true" : "false"); return;
                case int n: sb.Append(n.ToString(IC)); return;
                case long l: sb.Append(l.ToString(IC)); return;
                case uint u: sb.Append(u.ToString(IC)); return;
                case float f: Num(sb, f); return;
                case double d: Num(sb, d); return;
                case IDictionary<string, object> o:
                    {
                        sb.Append('{'); bool first = true;
                        foreach (var kv in o) { if (!first) sb.Append(','); first = false; Q(sb, kv.Key); sb.Append(':'); W(sb, kv.Value); }
                        sb.Append('}'); return;
                    }
                case IEnumerable e:
                    {
                        sb.Append('['); bool first = true;
                        foreach (var x in e) { if (!first) sb.Append(','); first = false; W(sb, x); }
                        sb.Append(']'); return;
                    }
                default: Q(sb, v.ToString()); return;
            }
        }
        public static void Num(StringBuilder sb, float f)
        {
            if (float.IsNaN(f) || float.IsInfinity(f)) { sb.Append("null"); return; }
            if (f == MathF.Round(f) && MathF.Abs(f) < 1e9f) { sb.Append(((long)f).ToString(IC)); return; }
            sb.Append(f.ToString("R", IC));
        }
        public static void Num(StringBuilder sb, double d)
        {
            if (double.IsNaN(d) || double.IsInfinity(d)) { sb.Append("null"); return; }
            if (d == Math.Round(d) && Math.Abs(d) < 1e15) { sb.Append(((long)d).ToString(IC)); return; }
            sb.Append(d.ToString("R", IC));
        }
        public static void Q(StringBuilder sb, string s)
        {
            sb.Append('"');
            foreach (char c in s)
            {
                switch (c)
                {
                    case '"': sb.Append("\\\""); break;
                    case '\\': sb.Append("\\\\"); break;
                    case '\n': sb.Append("\\n"); break;
                    case '\r': sb.Append("\\r"); break;
                    case '\t': sb.Append("\\t"); break;
                    default:
                        if (c < 0x20 || c == '\u2028' || c == '\u2029') sb.Append("\\u").Append(((int)c).ToString("x4", IC));
                        else sb.Append(c);
                        break;
                }
            }
            sb.Append('"');
        }

        // ---------------- đọc trường an toàn
        public static object Get(object o, string k) => o is IDictionary<string, object> d && d.TryGetValue(k, out var v) ? v : null;
        public static bool IsNum(object v) => v is double d && !double.IsNaN(d) && !double.IsInfinity(d);
        public static double Num(object v, double def = 0) => IsNum(v) ? (double)v : def;
        public static float F(object v, float def = 0) => IsNum(v) ? (float)(double)v : def;
        public static bool IsInt(object v) => v is double d && d == Math.Floor(d) && Math.Abs(d) < 9e15;
        public static int I(object v, int def = 0) => IsInt(v) && Math.Abs((double)v) < int.MaxValue ? (int)(double)v : def;
        public static string S(object v) => v as string;
        public static bool B(object v) => v is bool b ? b : IsNum(v) ? (double)v != 0 : v is string s ? s.Length > 0 : v != null;
        public static List<object> A(object v) => v as List<object>;
        public static JObj O(object v) => v as JObj;
    }
}
