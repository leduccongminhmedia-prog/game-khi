// Bản 35: tài khoản admin đăng nhập được khi máy chủ tắt (chỉ để thử game offline: mở mọi món, không có tính năng online).
// Máy không biết mật khẩu admin, chỉ giữ mã băm PBKDF2 có muối, lấy từ một trong hai chỗ:
//  1. Lần đăng nhập admin thành công gần nhất trên chính máy này (tự lưu, PlayerPrefs "tdm_admin").
//  2. Tệp Resources/admin_offline.txt, dòng "tên:mã băm" tạo bằng lệnh trên máy chủ:  TdmServer admin offline-hash <tên> <mật khẩu>
using System;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

namespace TDM.Client
{
    public static class OfflineAdmin
    {
        const string KEY = "tdm_admin"; const int ITER = 60_000;
        public static bool Active;
        static string Norm(string s) { try { return s.Normalize(NormalizationForm.FormKC); } catch { return s; } }
        static byte[] Derive(string pw, byte[] salt, int it, int len)
        {
            using (var k = new Rfc2898DeriveBytes(Encoding.UTF8.GetBytes(Norm(pw)), salt, it, HashAlgorithmName.SHA256)) return k.GetBytes(len);
        }
        static string Hex(byte[] b) { var sb = new StringBuilder(b.Length * 2); foreach (var x in b) sb.Append(x.ToString("x2")); return sb.ToString(); }
        static byte[] Unhex(string h) { var b = new byte[h.Length / 2]; for (int i = 0; i < b.Length; i++) b[i] = Convert.ToByte(h.Substring(i * 2, 2), 16); return b; }
        // định dạng giống máy chủ: pbkdf2$vòng$muối$băm
        static bool Check(string pw, string stored)
        {
            var p = (stored ?? "").Split('$');
            if (p.Length != 4 || p[0] != "pbkdf2" || !int.TryParse(p[1], out int it) || it < 1000 || it > 1_000_000) return false;
            try
            {
                var want = Unhex(p[3]); var got = Derive(pw, Unhex(p[2]), it, want.Length);
                int diff = 0; for (int i = 0; i < want.Length; i++) diff |= want[i] ^ got[i]; return diff == 0 && want.Length > 0;
            }
            catch { return false; }
        }
        // gọi sau khi đăng nhập online thành công bằng tài khoản admin
        public static void Remember(string user, string pw)
        {
            var salt = new byte[16]; using (var r = RandomNumberGenerator.Create()) r.GetBytes(salt);
            PlayerPrefs.SetString(KEY, user + ":pbkdf2$" + ITER + "$" + Hex(salt) + "$" + Hex(Derive(pw, salt, ITER, 32))); PlayerPrefs.Save();
        }
        public static void Forget() { PlayerPrefs.DeleteKey(KEY); }
        public static bool Try(string user, string pw)
        {
            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pw)) return false;
            foreach (var line in Lines())
            {
                int i = line.IndexOf(':'); if (i <= 0) continue;
                if (line.Substring(0, i).Trim().ToLowerInvariant() == user && Check(pw, line.Substring(i + 1).Trim())) return true;
            }
            return false;
        }
        static System.Collections.Generic.IEnumerable<string> Lines()
        {
            var c = PlayerPrefs.GetString(KEY, ""); if (c.Length > 0) yield return c;
            var ta = Resources.Load<TextAsset>("admin_offline");
            if (ta) foreach (var t in Clean(ta.text)) yield return t;
            // bản 43e: thêm tệp admin_offline.txt đặt cạnh game (thư mục project hoặc cạnh .exe), trong dữ liệu máy, hoặc trong data của máy chủ cạnh project
            foreach (var f in Files())
            {
                string txt = null; try { if (System.IO.File.Exists(f)) txt = System.IO.File.ReadAllText(f); } catch { }
                if (txt != null) foreach (var t in Clean(txt)) yield return t;
            }
        }
        static System.Collections.Generic.IEnumerable<string> Clean(string txt)
        {
            foreach (var l in txt.Split('\n')) { var t = l.Trim(); if (t.Length > 0 && !t.StartsWith("#")) yield return t; }
        }
        static System.Collections.Generic.IEnumerable<string> Files()
        {
            const string N = "admin_offline.txt"; string root = null;
            try { root = System.IO.Path.GetDirectoryName(Application.dataPath); } catch { }
            if (!string.IsNullOrEmpty(root))
            {
                yield return System.IO.Path.Combine(root, N);
                yield return System.IO.Path.Combine(root, "data", N);
                var up = System.IO.Path.GetDirectoryName(root);
                if (!string.IsNullOrEmpty(up)) { yield return System.IO.Path.Combine(up, "Server", "data", N); yield return System.IO.Path.Combine(up, "MayChu_Windows", "data", N); }
            }
            string pd = null; try { pd = Application.persistentDataPath; } catch { }
            if (!string.IsNullOrEmpty(pd)) yield return System.IO.Path.Combine(pd, N);
        }
        // bản 43e: máy này đã có mã admin nào chưa (để báo rõ khi đăng nhập offline thất bại)
        public static bool HasAny()
        {
            foreach (var _ in Lines()) return true;
            return false;
        }
    }
}
