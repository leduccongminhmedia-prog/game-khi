// Cơ sở dữ liệu của máy chủ: một tệp SQLite trong DATA_DIR (mặc định ./data). Chỉ dùng trong khoá chung của máy chủ.
using Microsoft.Data.Sqlite;

namespace TDM.Server;

public class UserRow
{
    public long id; public string username, pass, display, dob, agegrp, save, banReason, avatarType;
    public long coins, created, lastSeen, games, wins, bal, rescues, catches, escapes, monGames, rp = 1000, rpPeak = 1000; public int avatarVer; public bool banned;
    public string owned = "", role = ""; public bool IsAdmin => role == "admin";
}
public record FriendRow(long a, long b, bool ok, long id, string display, int avatarVer);

public class Db : IDisposable
{
    readonly SqliteConnection c;
    public Db(string dir)
    {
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
        SetMeta("schema", SCHEMA.ToString());
    }
    // phiên bản cấu trúc cơ sở dữ liệu: tăng mỗi lần thêm cột / bảng (các bước nâng cấp ở trên chạy lại được nhiều lần không hỏng)
    public const int SCHEMA = 14;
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

    const string UCOLS = "id, username, pass, display, dob, agegrp, coins, save, avatar_type, avatar_ver, banned, ban_reason, created, last_seen, games, wins, bal, owned, role, rescues, catches, escapes, mon_games, rp, rp_peak";
    static UserRow ReadUser(SqliteDataReader r) => new()
    {
        id = r.GetInt64(0), username = r.GetString(1), pass = r.GetString(2), display = r.GetString(3), dob = r.GetString(4), agegrp = r.GetString(5),
        coins = r.GetInt64(6), save = r.GetString(7), avatarType = r.IsDBNull(8) ? null : r.GetString(8), avatarVer = r.GetInt32(9),
        banned = r.GetInt64(10) != 0, banReason = r.IsDBNull(11) ? null : r.GetString(11), created = r.GetInt64(12), lastSeen = r.GetInt64(13), games = r.GetInt64(14), wins = r.GetInt64(15), bal = r.GetInt64(16), owned = r.GetString(17), role = r.GetString(18), rescues = r.GetInt64(19), catches = r.GetInt64(20), escapes = r.GetInt64(21), monGames = r.GetInt64(22), rp = r.GetInt64(23), rpPeak = r.GetInt64(24),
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
    public void Ban(long id, string reason) => Exec("UPDATE users SET banned = 1, ban_reason = $1 WHERE id = $2", reason, id);
    public void Unban(long id) => Exec("UPDATE users SET banned = 0, ban_reason = NULL WHERE id = $1", id);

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
}
