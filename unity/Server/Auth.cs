// Mật khẩu và phiên đăng nhập. Mật khẩu băm bằng PBKDF2-SHA256 có muối; mã phiên là 32 byte ngẫu nhiên,
// máy chủ chỉ lưu sha256 của mã. Máy người chơi chỉ giữ mã phiên trong bộ nhớ (không lưu gì xuống đĩa).
using System.Security.Cryptography;
using System.Text;

namespace TDM.Server;

public static class Auth
{
    const int ITER = 210_000, SALT = 16, LEN = 32;
    public const int SESSION_DAYS = 30;

    public static string HashPassword(string pw)
    {
        var salt = RandomNumberGenerator.GetBytes(SALT);
        var k = Rfc2898DeriveBytes.Pbkdf2(Encoding.UTF8.GetBytes(Norm(pw)), salt, ITER, HashAlgorithmName.SHA256, LEN);
        return $"pbkdf2${ITER}${Convert.ToHexString(salt).ToLowerInvariant()}${Convert.ToHexString(k).ToLowerInvariant()}";
    }
    public static bool CheckPassword(string pw, string stored)
    {
        var p = (stored ?? "").Split('$');
        if (p.Length != 4 || p[0] != "pbkdf2" || !int.TryParse(p[1], out int it)) return false;
        var want = Convert.FromHexString(p[3]);
        var k = Rfc2898DeriveBytes.Pbkdf2(Encoding.UTF8.GetBytes(Norm(pw)), Convert.FromHexString(p[2]), it, HashAlgorithmName.SHA256, want.Length);
        return CryptographicOperations.FixedTimeEquals(k, want);
    }
    static string Norm(string s) { try { return s.Normalize(NormalizationForm.FormKC); } catch { return s; } }
    // băm giả để thời gian trả lời giống nhau khi tên đăng nhập không tồn tại
    static string dummy;
    public static bool DummyCheck(string pw) { dummy ??= HashPassword("khong-co-tai-khoan-nay"); CheckPassword(pw, dummy); return false; }

    public static string NewToken() => Convert.ToBase64String(RandomNumberGenerator.GetBytes(32)).TrimEnd('=').Replace('+', '-').Replace('/', '_');
    public static string TokenHash(string t) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(t ?? ""))).ToLowerInvariant();
}

// giới hạn tần suất kiểu "xô token": mỗi khoá tối đa cap lượt, hồi perSec lượt mỗi giây
public class Limiter
{
    readonly double cap, rate; readonly Dictionary<string, (double v, double t)> m = new();
    public Limiter(double cap, double perSec) { this.cap = cap; rate = perSec; }
    static double Now => Environment.TickCount64 / 1000.0;
    public bool Take(string key, double n = 1)
    {
        lock (m)
        {
            double now = Now; if (!m.TryGetValue(key, out var b)) b = (cap, now);
            b.v = Math.Min(cap, b.v + (now - b.t) * rate); b.t = now;
            if (b.v < n) { m[key] = b; return false; }
            b.v -= n; m[key] = b; return true;
        }
    }
    public bool Can(string key, double n = 1)
    {
        lock (m) { double now = Now; return !m.TryGetValue(key, out var b) || Math.Min(cap, b.v + (now - b.t) * rate) >= n; }
    }
    public void Sweep()
    {
        lock (m) { double now = Now; foreach (var k in m.Where(kv => kv.Value.v + (now - kv.Value.t) * rate >= cap).Select(kv => kv.Key).ToList()) m.Remove(k); }
    }
}
// một xô cho một kết nối (không cần khoá chuỗi)
public class Bucket
{
    readonly double cap, rate; double v, t;
    public Bucket(double cap, double perSec) { this.cap = cap; rate = perSec; v = cap; t = Environment.TickCount64 / 1000.0; }
    public bool Take(double n = 1)
    {
        double now = Environment.TickCount64 / 1000.0; v = Math.Min(cap, v + (now - t) * rate); t = now;
        if (v < n) return false; v -= n; return true;
    }
}
