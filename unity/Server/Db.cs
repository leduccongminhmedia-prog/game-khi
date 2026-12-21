// Cơ sở dữ liệu của máy chủ: một tệp SQLite trong DATA_DIR (mặc định ./data). Chỉ dùng trong khoá chung của máy chủ.
using Microsoft.Data.Sqlite;

namespace TDM.Server;

public class UserRow
{
    public long id; public string username, pass, display, dob, agegrp, save, banReason, avatarType;
    public long coins, created, lastSeen, games, wins, bal, rescues, catches, escapes, monGames, rp = 1000, rpPeak = 1000; public int avatarVer; public bool banned;
    public string owned = "", role = "", email; public int terms; public bool guest; public long banUntil; public bool IsAdmin => role == "admin";
}
public record JObjRow(long id, string ver, string platform, string msg, string stack, long first, long last, long n, long users);
public record ReportRow(long id, long at, long reporter, string reporterName, long target, string targetName, string targetDisplay, string reason, string note, string context, bool handled, bool banned, long total);
public record FriendRow(long a, long b, bool ok, long id, string display, int avatarVer);

public class Db : IDisposable
{
    readonly SqliteConnection c;
    public readonly string Dir;
    public Db(string dir)
    {
        Dir = dir;
        Directory.CreateDirectory(dir);
        c = new SqliteConnection("Data Source=" + Path.Combine(dir, "tdm.sqlite"));
        c.Open();
        Exec(@"
PRAGMA journal_mode = WAL;
PRAGMA foreign_keys = ON;
CREATE TABLE IF NOT EXISTS users (
  id INTEGER PRIMARY KEY AUTOINCREMENT,
  username TEXT NOT NULL UNIQUE,
  pass TEXT NOT NULL,
  display TEXT NOT NULL,
  dob TEXT NOT NULL,
  agegrp TEXT NOT NULL,
  coins INTEGER NOT NULL DEFAULT 0,
  save TEXT NOT NULL DEFAULT '{}',
  avatar BLOB, avatar_type TEXT, avatar_ver INTEGER NOT NULL DEFAULT 0,
  banned INTEGER NOT NULL DEFAULT 0, ban_reason TEXT,
  created INTEGER NOT NULL, last_seen INTEGER NOT NULL DEFAULT 0,
  games INTEGER NOT NULL DEFAULT 0, wins INTEGER NOT NULL DEFAULT 0
);
CREATE TABLE IF NOT EXISTS sessions (
  token TEXT PRIMARY KEY,
  user_id INTEGER NOT NULL REFERENCES users(id) ON DELETE CASCADE,
  expires INTEGER NOT NULL
);
CREATE INDEX IF NOT EXISTS sessions_user ON sessions(user_id);
CREATE TABLE IF NOT EXISTS friends (
  a INTEGER NOT NULL REFERENCES users(id) ON DELETE CASCADE,
  b INTEGER NOT NULL REFERENCES users(id) ON DELETE CASCADE,
  ok INTEGER NOT NULL DEFAULT 0,
  created INTEGER NOT NULL,
  PRIMARY KEY (a, b)
);
CREATE INDEX IF NOT EXISTS friends_b ON friends(b);
CREATE TABLE IF NOT EXISTS blocks (
  user_id INTEGER NOT NULL REFERENCES users(id) ON DELETE CASCADE,
  blocked INTEGER NOT NULL REFERENCES users(id) ON DELETE CASCADE,
  created INTEGER NOT NULL,
  PRIMARY KEY (user_id, blocked)
);
CREATE TABLE IF NOT EXISTS reports (
  id INTEGER PRIMARY KEY AUTOINCREMENT,
  reporter INTEGER NOT NULL, target INTEGER NOT NULL,
  reason TEXT NOT NULL, note TEXT, context TEXT,
  created INTEGER NOT NULL, handled INTEGER NOT NULL DEFAULT 0
);");
        // bản 10: ví chuối tiêu được (bal), đồ đã mua (owned), vai trò (role). Thêm cột cho cơ sở dữ liệu cũ.
        var cols = new HashSet<string>();
        using (var k = Cmd("PRAGMA table_info(users)")) using (var rd = k.ExecuteReader()) while (rd.Read()) cols.Add(rd.GetString(1));
        if (!cols.Contains("bal")) Exec("ALTER TABLE users ADD COLUMN bal INTEGER NOT NULL DEFAULT 0");
        if (!cols.Contains("owned")) Exec("ALTER TABLE users ADD COLUMN owned TEXT NOT NULL DEFAULT ''");
        if (!cols.Contains("role")) Exec("ALTER TABLE users ADD COLUMN role TEXT NOT NULL DEFAULT ''");
        // bản 12: thống kê hồ sơ
        foreach (var col in new[] { "rescues", "catches", "escapes", "mon_games" })
            if (!cols.Contains(col)) Exec("ALTER TABLE users ADD COLUMN " + col + " INTEGER NOT NULL DEFAULT 0");
        if (!cols.Contains("bal")) Exec("UPDATE users SET bal = coins"); // người cũ: điểm đã kiếm thành chuối tiêu được
        // bản 14: điểm hạng theo mùa (rp), hạng cao nhất trong mùa (rp_peak)
        if (!cols.Contains("rp")) Exec("ALTER TABLE users ADD COLUMN rp INTEGER NOT NULL DEFAULT 1000");
        if (!cols.Contains("rp_peak")) Exec("ALTER TABLE users ADD COLUMN rp_peak INTEGER NOT NULL DEFAULT 1000");
        // bản 14: bảng cài đặt chung (thông báo, sự kiện, mùa, phiên bản cơ sở dữ liệu) và bảng xếp hạng tuần
        Exec(@"CREATE TABLE IF NOT EXISTS meta (key TEXT PRIMARY KEY, value TEXT NOT NULL);
CREATE TABLE IF NOT EXISTS weekly (week TEXT NOT NULL, uid INTEGER NOT NULL, catches INTEGER NOT NULL DEFAULT 0, rescues INTEGER NOT NULL DEFAULT 0, PRIMARY KEY (week, uid));");
        // bản 15: điều khoản đã đồng ý (số phiên bản), tài khoản khách, email để lấy lại mật khẩu, khoá có thời hạn
        if (!cols.Contains("terms")) Exec("ALTER TABLE users ADD COLUMN terms INTEGER NOT NULL DEFAULT 0");
        if (!cols.Contains("guest")) Exec("ALTER TABLE users ADD COLUMN guest INTEGER NOT NULL DEFAULT 0");
        if (!cols.Contains("email")) Exec("ALTER TABLE users ADD COLUMN email TEXT");
        if (!cols.Contains("ban_until")) Exec("ALTER TABLE users ADD COLUMN ban_until INTEGER NOT NULL DEFAULT 0");
        // bản 15: danh hiệu đang đeo, quà đăng nhập, giới thiệu bạn bè, mã thiết bị (băm) để chống lạm dụng mã quà / giới thiệu
        foreach (var (col, def) in new[] { ("title", "TEXT"), ("login_day", "TEXT"), ("login_streak", "INTEGER NOT NULL DEFAULT 0"), ("ref_by", "INTEGER NOT NULL DEFAULT 0"), ("ref_paid", "INTEGER NOT NULL DEFAULT 0"), ("dev", "TEXT") })
            if (!cols.Contains(col)) Exec("ALTER TABLE users ADD COLUMN " + col + " " + def);
        Exec(@"CREATE TABLE IF NOT EXISTS resets (uid INTEGER PRIMARY KEY REFERENCES users(id) ON DELETE CASCADE, code TEXT NOT NULL, expires INTEGER NOT NULL, tries INTEGER NOT NULL DEFAULT 0);
CREATE TABLE IF NOT EXISTS crashes (id INTEGER PRIMARY KEY AUTOINCREMENT, sig TEXT NOT NULL UNIQUE, ver TEXT, platform TEXT, msg TEXT NOT NULL, stack TEXT, first INTEGER NOT NULL, last INTEGER NOT NULL, n INTEGER NOT NULL DEFAULT 1, users INTEGER NOT NULL DEFAULT 0);
CREATE INDEX IF NOT EXISTS users_guest ON users(guest, last_seen);
CREATE TABLE IF NOT EXISTS quests (uid INTEGER NOT NULL REFERENCES users(id) ON DELETE CASCADE, day TEXT NOT NULL, qid TEXT NOT NULL, prog INTEGER NOT NULL DEFAULT 0, claimed INTEGER NOT NULL DEFAULT 0, PRIMARY KEY (uid, day, qid));
CREATE TABLE IF NOT EXISTS gift_codes (code TEXT PRIMARY KEY, bal INTEGER NOT NULL DEFAULT 0, item TEXT, max INTEGER NOT NULL DEFAULT 1, used INTEGER NOT NULL DEFAULT 0, until INTEGER NOT NULL DEFAULT 0, note TEXT, created INTEGER NOT NULL);
CREATE TABLE IF NOT EXISTS code_uses (code TEXT NOT NULL, uid INTEGER NOT NULL, dev TEXT, at INTEGER NOT NULL, PRIMARY KEY (code, uid));
CREATE TABLE IF NOT EXISTS adviews (uid INTEGER NOT NULL REFERENCES users(id) ON DELETE CASCADE, key TEXT NOT NULL, n INTEGER NOT NULL DEFAULT 0, PRIMARY KEY (uid, key));
CREATE TABLE IF NOT EXISTS playtime (uid INTEGER NOT NULL REFERENCES users(id) ON DELETE CASCADE, day TEXT NOT NULL, secs REAL NOT NULL DEFAULT 0, PRIMARY KEY (uid, day));");
        // bản 26: số đo FPS gửi từ bản chơi thử, mã mời cho bản chơi thử kín
        Exec(@"CREATE TABLE IF NOT EXISTS tele (id INTEGER PRIMARY KEY AUTOINCREMENT, at INTEGER NOT NULL, uid INTEGER NOT NULL, dev TEXT, os TEXT, gpu TEXT, q INTEGER, fps REAL, fmin REAL, ping REAL, mem INTEGER, ver TEXT, map TEXT);
CREATE TABLE IF NOT EXISTS beta (code TEXT PRIMARY KEY, max INTEGER NOT NULL DEFAULT 1, used INTEGER NOT NULL DEFAULT 0, note TEXT, created INTEGER NOT NULL);");
        SetMeta("schema", SCHEMA.ToString());
    }
    // phiên bản cấu trúc cơ sở dữ liệu: tăng mỗi lần thêm cột / bảng (các bước nâng cấp ở trên chạy lại được nhiều lần không hỏng)
    public const int SCHEMA = 15; // bản 15 thêm cả nhiệm vụ, mã quà, giới thiệu
    public string GetMeta(string key) { using var k = Cmd("SELECT value FROM meta WHERE key = $1", key); var v = k.ExecuteScalar(); return v as string; }
    public void SetMeta(string key, string value) { if (value == null) Exec("DELETE FROM meta WHERE key = $1", key); else Exec("INSERT INTO meta (key, value) VALUES ($1, $2) ON CONFLICT(key) DO UPDATE SET value = $2", key, value); }
    public void AddRp(long id, int d) => Exec("UPDATE users SET rp = MAX(0, rp + $1), rp_peak = MAX(rp_peak, MAX(0, rp + $1)) WHERE id = $2", d, id);
    public void AddWeekly(string week, long uid, int catches, int rescues)
    {
        if (catches <= 0 && rescues <= 0) return;
        Exec("INSERT INTO weekly (week, uid, catches, rescues) VALUES ($1, $2, $3, $4) ON CONFLICT(week, uid) DO UPDATE SET catches = catches + $3, rescues = rescues + $4", week, uid, catches, rescues);
    }
    public List<(string name, long n)> TopWeekly(string week, string col, int n)
    {
        var o = new List<(string, long)>(); if (col != "catches" && col != "rescues") return o;
        using var k = Cmd($"SELECT u.display, w.{col} FROM weekly w JOIN users u ON u.id = w.uid WHERE w.week = $1 AND w.{col} > 0 AND u.banned = 0 ORDER BY w.{col} DESC, w.uid LIMIT $2", week, n);
        using var r = k.ExecuteReader(); while (r.Read()) o.Add((r.GetString(0), r.GetInt64(1))); return o;
    }
    public List<(string name, long rp)> TopRp(int n)
    {
        var o = new List<(string, long)>();
        using var k = Cmd("SELECT display, rp FROM users WHERE banned = 0 AND games > 0 ORDER BY rp DESC, id LIMIT $1", n);
        using var r = k.ExecuteReader(); while (r.Read()) o.Add((r.GetString(0), r.GetInt64(1))); return o;
    }
    // hết mùa: trả danh sách (id, hạng cao nhất), rồi hạ điểm mềm về gần 1000 cho mùa mới
    public List<(long id, long peak)> EndSeason()
    {
        var o = new List<(long, long)>();
        using (var k = Cmd("SELECT id, rp_peak FROM users WHERE games > 0")) using (var r = k.ExecuteReader()) while (r.Read()) o.Add((r.GetInt64(0), r.GetInt64(1)));
        Exec("UPDATE users SET rp = 1000 + (rp - 1000) / 2, rp_peak = 1000 + (rp - 1000) / 2");
        return o;
    }
    public void AddOwned(long id, string key)
    {
        var row = UserById(id); if (row == null) return; var set = TDM.Core.Shop.Parse(row.owned); if (!set.Add(key)) return;
        Exec("UPDATE users SET owned = $1 WHERE id = $2", TDM.Core.Shop.Join(set), id);
    }
    public void Dispose() => c.Dispose();

    SqliteCommand Cmd(string sql, params object[] args)
    {
        var k = c.CreateCommand(); k.CommandText = sql;
        for (int i = 0; i < args.Length; i++) k.Parameters.AddWithValue("$" + (i + 1), args[i] ?? DBNull.Value);
        return k;
    }
    public int Exec(string sql, params object[] args) { using var k = Cmd(sql, args); return k.ExecuteNonQuery(); }
    public long Scalar(string sql, params object[] args) { using var k = Cmd(sql, args); var v = k.ExecuteScalar(); return v == null || v is DBNull ? 0 : Convert.ToInt64(v); }

    const string UCOLS = "id, username, pass, display, dob, agegrp, coins, save, avatar_type, avatar_ver, banned, ban_reason, created, last_seen, games, wins, bal, owned, role, rescues, catches, escapes, mon_games, rp, rp_peak, terms, guest, email, ban_until";
    static UserRow ReadUser(SqliteDataReader r) => new()
    {
        id = r.GetInt64(0), username = r.GetString(1), pass = r.GetString(2), display = r.GetString(3), dob = r.GetString(4), agegrp = r.GetString(5),
        coins = r.GetInt64(6), save = r.GetString(7), avatarType = r.IsDBNull(8) ? null : r.GetString(8), avatarVer = r.GetInt32(9),
        banned = r.GetInt64(10) != 0, banReason = r.IsDBNull(11) ? null : r.GetString(11), created = r.GetInt64(12), lastSeen = r.GetInt64(13), games = r.GetInt64(14), wins = r.GetInt64(15), bal = r.GetInt64(16), owned = r.GetString(17), role = r.GetString(18), rescues = r.GetInt64(19), catches = r.GetInt64(20), escapes = r.GetInt64(21), monGames = r.GetInt64(22), rp = r.GetInt64(23), rpPeak = r.GetInt64(24), terms = r.GetInt32(25), guest = r.GetInt64(26) != 0, email = r.IsDBNull(27) ? null : r.GetString(27), banUntil = r.GetInt64(28),
    };
    UserRow OneUser(string where, object arg)
    {
        using var k = Cmd($"SELECT {UCOLS} FROM users WHERE {where}", arg); using var r = k.ExecuteReader();
        return r.Read() ? ReadUser(r) : null;
    }
    public UserRow UserByName(string n) => OneUser("username = $1", n);
    public UserRow UserById(long id) => OneUser("id = $1", id);
    public long AddUser(string username, string pass, string display, string dob, string grp, string save, long now)
    {
        Exec("INSERT INTO users (username, pass, display, dob, agegrp, save, created, last_seen) VALUES ($1, $2, $3, $4, $5, $6, $7, $8)", username, pass, display, dob, grp, save, now, now);
        return Scalar("SELECT last_insert_rowid()");
    }
    public void SetSave(long id, string s) => Exec("UPDATE users SET save = $1 WHERE id = $2", s, id);
    public void SetDisplay(long id, string d) => Exec("UPDATE users SET display = $1 WHERE id = $2", d, id);
    public void SetPass(long id, string p) => Exec("UPDATE users SET pass = $1 WHERE id = $2", p, id);
    public void AddStats(long id, int rescues, int catches, bool escaped, bool mon) => Exec("UPDATE users SET rescues = rescues + $1, catches = catches + $2, escapes = escapes + $3, mon_games = mon_games + $4 WHERE id = $5", rescues, catches, escaped ? 1 : 0, mon ? 1 : 0, id);
    public void AddCoins(long id, long n, bool won) => Exec("UPDATE users SET coins = coins + $1, bal = bal + $1, games = games + 1, wins = wins + $2 WHERE id = $3", n, won ? 1 : 0, id);
    public void AddBal(long id, long n) => Exec("UPDATE users SET bal = MAX(0, bal + $1) WHERE id = $2", n, id);
    // trừ tiền + thêm đồ trong một câu: chỉ ăn khi đủ tiền (tránh mua trùng hai lần cùng lúc)
    public bool Buy(long id, long price, string owned) => Exec("UPDATE users SET bal = bal - $1, owned = $2 WHERE id = $3 AND bal >= $1", price, owned, id) == 1;
    public void SetRole(long id, string role) => Exec("UPDATE users SET role = $1 WHERE id = $2", role, id);
    public long CountAdmins() => Scalar("SELECT COUNT(*) FROM users WHERE role = 'admin'");
    // bản 43e: dòng "tên:mã băm" của mọi admin (cho tệp admin_offline.txt của game, đăng nhập khi máy chủ tắt)
    public List<string> AdminOfflineLines()
    {
        var o = new List<string>(); using var k = Cmd($"SELECT {UCOLS} FROM users WHERE role = 'admin' AND banned = 0 ORDER BY id");
        using var r = k.ExecuteReader(); while (r.Read()) { var u = ReadUser(r); if (!string.IsNullOrEmpty(u.pass) && u.pass.StartsWith("pbkdf2$")) o.Add(u.username + ":" + u.pass); }
        return o;
    }
    public long CountUsers() => Scalar("SELECT COUNT(*) FROM users");
    public long CountOpenReports() => Scalar("SELECT COUNT(*) FROM reports WHERE handled = 0");
    public void Seen(long id, long now) => Exec("UPDATE users SET last_seen = $1 WHERE id = $2", now, id);
    public void SetAvatar(long id, byte[] b, string type) => Exec("UPDATE users SET avatar = $1, avatar_type = $2, avatar_ver = avatar_ver + 1 WHERE id = $3", b, type, id);
    public void ClearAvatar(long id) => Exec("UPDATE users SET avatar = NULL, avatar_type = NULL, avatar_ver = avatar_ver + 1 WHERE id = $1", id);
    public (byte[] data, string type, int ver) GetAvatar(long id)
    {
        using var k = Cmd("SELECT avatar, avatar_type, avatar_ver FROM users WHERE id = $1", id); using var r = k.ExecuteReader();
        if (!r.Read() || r.IsDBNull(0)) return (null, null, 0);
        return ((byte[])r.GetValue(0), r.GetString(1), r.GetInt32(2));
    }
    // until = 0: khoá vĩnh viễn; > 0: tự mở khi tới giờ (ms)
    public void Ban(long id, string reason, long until = 0) => Exec("UPDATE users SET banned = 1, ban_reason = $1, ban_until = $3 WHERE id = $2", reason, id, until);
    public void Unban(long id) => Exec("UPDATE users SET banned = 0, ban_reason = NULL, ban_until = 0 WHERE id = $1", id);
    // khoá có hạn đã hết giờ thì mở; trả về true nếu vẫn đang bị khoá
    public bool StillBanned(UserRow r, long now) { if (!r.banned) return false; if (r.banUntil > 0 && r.banUntil <= now) { Unban(r.id); r.banned = false; return false; } return true; }
    // ---- bản 15: điều khoản, khách, email, xoá tài khoản, lấy lại mật khẩu
    public void SetTerms(long id, int v) => Exec("UPDATE users SET terms = $1 WHERE id = $2", v, id);
    public void SetEmail(long id, string e) => Exec("UPDATE users SET email = $1 WHERE id = $2", e, id);
    public long AddGuest(string username, string display, string dob, string grp, string save, long now)
    {
        Exec("INSERT INTO users (username, pass, display, dob, agegrp, save, created, last_seen, guest) VALUES ($1, '!', $2, $3, $4, $5, $6, $6, 1)", username, display, dob, grp, save, now);
        return Scalar("SELECT last_insert_rowid()");
    }
    public void Upgrade(long id, string username, string pass, string display, string email) => Exec("UPDATE users SET username = $1, pass = $2, display = $3, email = $4, guest = 0 WHERE id = $5", username, pass, display, email, id);
    public void DeleteUser(long id) { Exec("DELETE FROM weekly WHERE uid = $1", id); Exec("DELETE FROM users WHERE id = $1", id); }
    public List<long> StaleGuests(long before) { var o = new List<long>(); using var k = Cmd("SELECT id FROM users WHERE guest = 1 AND last_seen < $1 LIMIT 500", before); using var r = k.ExecuteReader(); while (r.Read()) o.Add(r.GetInt64(0)); return o; }
    public long CountGuests() => Scalar("SELECT COUNT(*) FROM users WHERE guest = 1");
    public void SetReset(long uid, string codeHash, long expires) => Exec("INSERT INTO resets (uid, code, expires, tries) VALUES ($1, $2, $3, 0) ON CONFLICT(uid) DO UPDATE SET code = $2, expires = $3, tries = 0", uid, codeHash, expires);
    public (string code, long expires, int tries)? GetReset(long uid) { using var k = Cmd("SELECT code, expires, tries FROM resets WHERE uid = $1", uid); using var r = k.ExecuteReader(); return r.Read() ? (r.GetString(0), r.GetInt64(1), r.GetInt32(2)) : null; }
    public void ResetTry(long uid) => Exec("UPDATE resets SET tries = tries + 1 WHERE uid = $1", uid);
    public void DelReset(long uid) => Exec("DELETE FROM resets WHERE uid = $1", uid);
    public void CleanResets(long now) => Exec("DELETE FROM resets WHERE expires < $1", now);
    // ---- bản 15: báo lỗi tự động. Lỗi giống nhau (cùng chữ ký) gộp thành một dòng và đếm số lần.
    public void AddCrash(string sig, string ver, string platform, string msg, string stack, bool newUser, long now)
    {
        Exec("INSERT INTO crashes (sig, ver, platform, msg, stack, first, last, n, users) VALUES ($1, $2, $3, $4, $5, $6, $6, 1, 1) ON CONFLICT(sig) DO UPDATE SET n = n + 1, last = $6, ver = $2, platform = $3, users = users + $7",
            sig, ver, platform, msg, stack, now, newUser ? 1 : 0);
        Exec("DELETE FROM crashes WHERE id NOT IN (SELECT id FROM crashes ORDER BY last DESC LIMIT 300)");
    }
    public List<JObjRow> Crashes(int n)
    {
        var o = new List<JObjRow>(); using var k = Cmd("SELECT id, ver, platform, msg, stack, first, last, n, users FROM crashes ORDER BY n DESC, last DESC LIMIT $1", n); using var r = k.ExecuteReader();
        while (r.Read()) o.Add(new JObjRow(r.GetInt64(0), r.IsDBNull(1) ? "" : r.GetString(1), r.IsDBNull(2) ? "" : r.GetString(2), r.GetString(3), r.IsDBNull(4) ? "" : r.GetString(4), r.GetInt64(5), r.GetInt64(6), r.GetInt64(7), r.GetInt64(8)));
        return o;
    }
    public double PlaySecs(long uid, string day) { using var k = Cmd("SELECT secs FROM playtime WHERE uid = $1 AND day = $2", uid, day); var v = k.ExecuteScalar(); return v == null || v is DBNull ? 0 : Convert.ToDouble(v); }
    public void AddPlay(long uid, string day, double s) { Exec("INSERT INTO playtime (uid, day, secs) VALUES ($1, $2, $3) ON CONFLICT(uid, day) DO UPDATE SET secs = secs + $3", uid, day, s); }
    public void CleanPlay(string beforeDay) => Exec("DELETE FROM playtime WHERE day < $1", beforeDay);
    // bản 15: quảng cáo có thưởng. key "day:YYYY-MM-DD" đếm số quảng cáo trong ngày, key "fur:lagoon" đếm lượt xem cho món đó.
    public int AdCount(long uid, string key) => (int)Scalar("SELECT n FROM adviews WHERE uid = $1 AND key = $2", uid, key);
    public void AdAdd(long uid, string key) => Exec("INSERT INTO adviews (uid, key, n) VALUES ($1, $2, 1) ON CONFLICT(uid, key) DO UPDATE SET n = n + 1", uid, key);
    public Dictionary<string, int> AdCounts(long uid) { var o = new Dictionary<string, int>(); using var k = Cmd("SELECT key, n FROM adviews WHERE uid = $1 AND key NOT LIKE 'day:%'", uid); using var r = k.ExecuteReader(); while (r.Read()) o[r.GetString(0)] = r.GetInt32(1); return o; }
    public void CleanAdDays(string beforeDay) => Exec("DELETE FROM adviews WHERE key LIKE 'day:%' AND key < $1", "day:" + beforeDay);
    // ---- bản 15: cột phụ của người chơi (chỉ các cột trong danh sách)
    static readonly HashSet<string> UX = new() { "title", "login_day", "login_streak", "ref_by", "ref_paid", "dev" };
    public string UStr(long id, string col) { if (!UX.Contains(col)) return null; using var k = Cmd($"SELECT {col} FROM users WHERE id = $1", id); var v = k.ExecuteScalar(); return v == null || v is DBNull ? null : Convert.ToString(v); }
    public long UInt(long id, string col) => UX.Contains(col) ? Scalar($"SELECT {col} FROM users WHERE id = $1", id) : 0;
    public void USet(long id, string col, object v) { if (UX.Contains(col)) Exec($"UPDATE users SET {col} = $1 WHERE id = $2", v, id); }
    public long CountRefPaid(long uid) => Scalar("SELECT COUNT(*) FROM users WHERE ref_by = $1 AND ref_paid = 1", uid);
    public long CountRefs(long uid) => Scalar("SELECT COUNT(*) FROM users WHERE ref_by = $1", uid);
    public int QuestProg(long uid, string day, string qid, out bool claimed)
    {
        using var k = Cmd("SELECT prog, claimed FROM quests WHERE uid = $1 AND day = $2 AND qid = $3", uid, day, qid); using var r = k.ExecuteReader();
        if (r.Read()) { claimed = r.GetInt64(1) != 0; return r.GetInt32(0); } claimed = false; return 0;
    }
    public void QuestAdd(long uid, string day, string qid, int n) => Exec("INSERT INTO quests (uid, day, qid, prog) VALUES ($1, $2, $3, $4) ON CONFLICT(uid, day, qid) DO UPDATE SET prog = prog + $4", uid, day, qid, n);
    public bool QuestClaim(long uid, string day, string qid) => Exec("UPDATE quests SET claimed = 1 WHERE uid = $1 AND day = $2 AND qid = $3 AND claimed = 0", uid, day, qid) == 1;
    public void CleanQuests(string beforeDay) => Exec("DELETE FROM quests WHERE day < $1", beforeDay);
    // mã quà tặng
    public bool AddCode(string code, long bal, string item, int max, long until, string note, long now) => Exec("INSERT OR IGNORE INTO gift_codes (code, bal, item, max, until, note, created) VALUES ($1, $2, $3, $4, $5, $6, $7)", code, bal, item, max, until, note, now) == 1;
    public (long bal, string item, int max, int used, long until)? Code(string code) { using var k = Cmd("SELECT bal, item, max, used, until FROM gift_codes WHERE code = $1", code); using var r = k.ExecuteReader(); return r.Read() ? (r.GetInt64(0), r.IsDBNull(1) ? null : r.GetString(1), r.GetInt32(2), r.GetInt32(3), r.GetInt64(4)) : null; }
    public bool CodeUsedBy(string code, long uid, string dev) => Scalar("SELECT COUNT(*) FROM code_uses WHERE code = $1 AND (uid = $2 OR (dev IS NOT NULL AND dev = $3))", code, uid, dev ?? "") > 0;
    public bool UseCode(string code, long uid, string dev, long now) { if (Exec("UPDATE gift_codes SET used = used + 1 WHERE code = $1 AND used < max", code) != 1) return false; Exec("INSERT INTO code_uses (code, uid, dev, at) VALUES ($1, $2, $3, $4)", code, uid, dev, now); return true; }
    public List<object> Codes() { var o = new List<object>(); using var k = Cmd("SELECT code, bal, item, max, used, until, note, created FROM gift_codes ORDER BY created DESC LIMIT 100"); using var r = k.ExecuteReader(); while (r.Read()) o.Add(new TDM.Core.JObj { ["code"] = r.GetString(0), ["bal"] = r.GetInt64(1), ["item"] = r.IsDBNull(2) ? null : r.GetString(2), ["max"] = r.GetInt64(3), ["used"] = r.GetInt64(4), ["until"] = r.GetInt64(5), ["note"] = r.IsDBNull(6) ? null : r.GetString(6), ["created"] = r.GetInt64(7) }); return o; }
    public void DelCode(string code) => Exec("DELETE FROM gift_codes WHERE code = $1", code);
    public long CountNewUsers(long since) => Scalar("SELECT COUNT(*) FROM users WHERE created >= $1 AND guest = 0", since);
    public long CountActive(long since) => Scalar("SELECT COUNT(*) FROM users WHERE last_seen >= $1", since);
    public long AdsOn(string day) => Scalar("SELECT COALESCE(SUM(n), 0) FROM adviews WHERE key = $1", "day:" + day);
    public void Bump(string key, long n = 1) => Exec("INSERT INTO meta (key, value) VALUES ($1, $2) ON CONFLICT(key) DO UPDATE SET value = CAST(value AS INTEGER) + $2", key, n.ToString());
    public void ClearCrashes() => Exec("DELETE FROM crashes");
    // ---- bản 15: sao lưu. VACUUM INTO ghi một bản sạch, nhất quán của cơ sở dữ liệu khi máy chủ vẫn chạy.
    public void BackupTo(string file) { if (File.Exists(file)) File.Delete(file); Exec("VACUUM INTO $1", file); }
    // ---- bản 15: danh sách báo cáo có cấu trúc cho trang quản trị
    public List<ReportRow> Reports(bool open, int n)
    {
        var o = new List<ReportRow>();
        using var k = Cmd("SELECT r.id, r.created, r.reporter, a.username, r.target, b.username, b.display, r.reason, r.note, r.context, r.handled, b.banned, (SELECT COUNT(*) FROM reports x WHERE x.target = r.target) FROM reports r LEFT JOIN users a ON a.id = r.reporter LEFT JOIN users b ON b.id = r.target WHERE r.handled = $1 ORDER BY r.id " + (open ? "ASC" : "DESC") + " LIMIT $2", open ? 0 : 1, n);
        using var r = k.ExecuteReader();
        while (r.Read()) o.Add(new ReportRow(r.GetInt64(0), r.GetInt64(1), r.GetInt64(2), r.IsDBNull(3) ? "(đã xoá)" : r.GetString(3), r.GetInt64(4), r.IsDBNull(5) ? "(đã xoá)" : r.GetString(5), r.IsDBNull(6) ? "" : r.GetString(6), r.GetString(7), r.IsDBNull(8) ? "" : r.GetString(8), r.IsDBNull(9) ? "[]" : r.GetString(9), r.GetInt64(10) != 0, !r.IsDBNull(11) && r.GetInt64(11) != 0, r.GetInt64(12)));
        return o;
    }
    public void HandleReportsOf(long target) => Exec("UPDATE reports SET handled = 1 WHERE target = $1", target);
    public List<UserRow> FindUsers(string q, int n)
    {
        var o = new List<UserRow>(); using var k = Cmd($"SELECT {UCOLS} FROM users WHERE username LIKE $1 OR display LIKE $1 ORDER BY last_seen DESC LIMIT $2", "%" + (q ?? "").Replace("%", "") + "%", n);
        using var r = k.ExecuteReader(); while (r.Read()) o.Add(ReadUser(r)); return o;
    }

    public void AddSession(string hash, long uid, long expires) => Exec("INSERT INTO sessions (token, user_id, expires) VALUES ($1, $2, $3)", hash, uid, expires);
    public (long uid, long expires)? Session(string hash)
    {
        using var k = Cmd("SELECT user_id, expires FROM sessions WHERE token = $1", hash); using var r = k.ExecuteReader();
        return r.Read() ? (r.GetInt64(0), r.GetInt64(1)) : null;
    }
    public void DelSession(string hash) => Exec("DELETE FROM sessions WHERE token = $1", hash);
    public void DelSessionsOf(long uid) => Exec("DELETE FROM sessions WHERE user_id = $1", uid);
    public void CleanSessions(long now) => Exec("DELETE FROM sessions WHERE expires < $1", now);

    public (long a, long b, bool ok)? FriendRowOf(long x, long y)
    {
        using var k = Cmd("SELECT a, b, ok FROM friends WHERE (a = $1 AND b = $2) OR (a = $2 AND b = $1)", x, y); using var r = k.ExecuteReader();
        return r.Read() ? (r.GetInt64(0), r.GetInt64(1), r.GetInt64(2) != 0) : null;
    }
    public void AddFriendReq(long a, long b, long now) => Exec("INSERT OR IGNORE INTO friends (a, b, ok, created) VALUES ($1, $2, 0, $3)", a, b, now);
    public void AcceptFriend(long a, long b) => Exec("UPDATE friends SET ok = 1 WHERE a = $1 AND b = $2", a, b);
    public void DelFriend(long x, long y) => Exec("DELETE FROM friends WHERE (a = $1 AND b = $2) OR (a = $2 AND b = $1)", x, y);
    public List<FriendRow> FriendsOf(long uid)
    {
        using var k = Cmd("SELECT f.a, f.b, f.ok, u.id, u.display, u.avatar_ver FROM friends f JOIN users u ON u.id = CASE WHEN f.a = $1 THEN f.b ELSE f.a END WHERE f.a = $1 OR f.b = $1", uid);
        using var r = k.ExecuteReader(); var o = new List<FriendRow>();
        while (r.Read()) o.Add(new FriendRow(r.GetInt64(0), r.GetInt64(1), r.GetInt64(2) != 0, r.GetInt64(3), r.GetString(4), r.GetInt32(5)));
        return o;
    }
    public long CountFriends(long uid) => Scalar("SELECT COUNT(*) FROM friends WHERE a = $1 OR b = $1", uid);
    public void AddBlock(long uid, long other, long now) => Exec("INSERT OR IGNORE INTO blocks (user_id, blocked, created) VALUES ($1, $2, $3)", uid, other, now);
    public void DelBlock(long uid, long other) => Exec("DELETE FROM blocks WHERE user_id = $1 AND blocked = $2", uid, other);
    public List<(long id, string display)> BlocksOf(long uid)
    {
        using var k = Cmd("SELECT b.blocked, u.display FROM blocks b JOIN users u ON u.id = b.blocked WHERE b.user_id = $1", uid);
        using var r = k.ExecuteReader(); var o = new List<(long, string)>();
        while (r.Read()) o.Add((r.GetInt64(0), r.GetString(1)));
        return o;
    }
    public bool BlockedEither(long a, long b) => Scalar("SELECT COUNT(*) FROM blocks WHERE (user_id = $1 AND blocked = $2) OR (user_id = $2 AND blocked = $1)", a, b) > 0;
    public void AddReport(long reporter, long target, string reason, string note, string context, long now) =>
        Exec("INSERT INTO reports (reporter, target, reason, note, context, created) VALUES ($1, $2, $3, $4, $5, $6)", reporter, target, reason, note, context, now);
    public List<string> ReportsOpen()
    {
        using var k = Cmd("SELECT r.id, r.created, a.username, b.username, b.display, r.reason, r.note, r.context FROM reports r JOIN users a ON a.id = r.reporter JOIN users b ON b.id = r.target WHERE r.handled = 0 ORDER BY r.id");
        using var r = k.ExecuteReader(); var o = new List<string>();
        while (r.Read())
            o.Add($"#{r.GetInt64(0)} {DateTimeOffset.FromUnixTimeMilliseconds(r.GetInt64(1)).UtcDateTime:yyyy-MM-dd HH:mm} {r.GetString(2)} báo {r.GetString(3)} ({r.GetString(4)}): {r.GetString(5)}"
                + (r.IsDBNull(6) ? "" : " – " + r.GetString(6)) + (r.IsDBNull(7) ? "" : "\n    " + r.GetString(7)));
        return o;
    }
    public void HandleReport(long id) => Exec("UPDATE reports SET handled = 1 WHERE id = $1", id);

    // ---------------- bản 26
    public void AddTele(long at, long uid, string dev, string os, string gpu, int q, double fps, double fmin, double ping, long mem, string ver, string map)
    {
        Exec("INSERT INTO tele (at, uid, dev, os, gpu, q, fps, fmin, ping, mem, ver, map) VALUES ($1,$2,$3,$4,$5,$6,$7,$8,$9,$10,$11,$12)", at, uid, dev, os, gpu, q, fps, fmin, ping, mem, ver, map);
    }
    public void PruneTele() => Exec("DELETE FROM tele WHERE id NOT IN (SELECT id FROM tele ORDER BY id DESC LIMIT 20000)");
    public List<object> TeleByDevice(long since)
    {
        var o = new List<object>();
        using var k = Cmd("SELECT dev, os, gpu, COUNT(*), AVG(fps), AVG(fmin), AVG(ping), MAX(q), MIN(q), COUNT(DISTINCT uid), MAX(at), AVG(mem) FROM tele WHERE at > $1 GROUP BY dev ORDER BY COUNT(*) DESC LIMIT 80", since);
        using var r = k.ExecuteReader();
        while (r.Read()) o.Add(new TDM.Core.JObj { ["dev"] = r.IsDBNull(0) ? "?" : r.GetString(0), ["os"] = r.IsDBNull(1) ? "" : r.GetString(1), ["gpu"] = r.IsDBNull(2) ? "" : r.GetString(2), ["n"] = r.GetInt64(3), ["fps"] = Math.Round(r.GetDouble(4), 1), ["fmin"] = Math.Round(r.GetDouble(5), 1), ["ping"] = Math.Round(r.GetDouble(6)), ["qmax"] = r.GetInt64(7), ["qmin"] = r.GetInt64(8), ["users"] = r.GetInt64(9), ["last"] = r.GetInt64(10), ["mem"] = Math.Round(r.GetDouble(11)) });
        return o;
    }
    public List<object> BetaCodes()
    {
        var o = new List<object>(); using var k = Cmd("SELECT code, max, used, note, created FROM beta ORDER BY created DESC LIMIT 200"); using var r = k.ExecuteReader();
        while (r.Read()) o.Add(new TDM.Core.JObj { ["code"] = r.GetString(0), ["max"] = r.GetInt64(1), ["used"] = r.GetInt64(2), ["note"] = r.IsDBNull(3) ? "" : r.GetString(3), ["created"] = r.GetInt64(4) });
        return o;
    }
    public void AddBeta(string code, int max, string note, long now) => Exec("INSERT INTO beta (code, max, used, note, created) VALUES ($1, $2, 0, $3, $4)", code, max, note, now);
    public void DelBeta(string code) => Exec("DELETE FROM beta WHERE code = $1", code);
    // dùng một lượt mã mời: true nếu còn lượt
    public bool UseBeta(string code) => Exec("UPDATE beta SET used = used + 1 WHERE code = $1 AND used < max", code) == 1;
}
