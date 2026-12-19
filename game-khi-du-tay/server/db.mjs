// Cơ sở dữ liệu của máy chủ: một tệp SQLite trong DATA_DIR (mặc định ./data). Dùng node:sqlite có sẵn trong Node 22.13 trở lên.
import { DatabaseSync } from 'node:sqlite';
import fs from 'node:fs';
import path from 'node:path';

export function openDb(dir) {
  fs.mkdirSync(dir, { recursive: true });
  const db = new DatabaseSync(path.join(dir, 'tdm.sqlite'));
  db.exec(`
    PRAGMA journal_mode = WAL;
    PRAGMA foreign_keys = ON;
    CREATE TABLE IF NOT EXISTS users (
      id INTEGER PRIMARY KEY AUTOINCREMENT,
      username TEXT NOT NULL UNIQUE,
      pass TEXT NOT NULL,                -- scrypt: N$r$p$salt$hash (hex)
      display TEXT NOT NULL,
      dob TEXT NOT NULL,                 -- ngày sinh: chỉ máy chủ giữ, không gửi cho người chơi khác
      agegrp TEXT NOT NULL,              -- 'teen' (13-17 lúc tạo) hoặc 'adult'
      coins INTEGER NOT NULL DEFAULT 0,
      save TEXT NOT NULL DEFAULT '{}',
      avatar BLOB, avatar_type TEXT, avatar_ver INTEGER NOT NULL DEFAULT 0,
      banned INTEGER NOT NULL DEFAULT 0, ban_reason TEXT,
      created INTEGER NOT NULL, last_seen INTEGER NOT NULL DEFAULT 0,
      games INTEGER NOT NULL DEFAULT 0, wins INTEGER NOT NULL DEFAULT 0
    );
    CREATE TABLE IF NOT EXISTS sessions (
      token TEXT PRIMARY KEY,            -- sha256 của mã phiên, không lưu mã gốc
      user_id INTEGER NOT NULL REFERENCES users(id) ON DELETE CASCADE,
      expires INTEGER NOT NULL
    );
    CREATE INDEX IF NOT EXISTS sessions_user ON sessions(user_id);
    CREATE TABLE IF NOT EXISTS friends (
      a INTEGER NOT NULL REFERENCES users(id) ON DELETE CASCADE,   -- người gửi lời mời
      b INTEGER NOT NULL REFERENCES users(id) ON DELETE CASCADE,
      ok INTEGER NOT NULL DEFAULT 0,     -- 0 đang chờ, 1 đã là bạn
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
    );
  `);
  const q = {};
  const prep = (k, sql) => { q[k] = db.prepare(sql); };
  prep('userByName', 'SELECT * FROM users WHERE username = ?');
  prep('userById', 'SELECT * FROM users WHERE id = ?');
  prep('addUser', 'INSERT INTO users (username, pass, display, dob, agegrp, save, created, last_seen) VALUES (?, ?, ?, ?, ?, ?, ?, ?)');
  prep('setSave', 'UPDATE users SET save = ? WHERE id = ?');
  prep('setDisplay', 'UPDATE users SET display = ? WHERE id = ?');
  prep('setPass', 'UPDATE users SET pass = ? WHERE id = ?');
  prep('addCoins', 'UPDATE users SET coins = coins + ?, games = games + 1, wins = wins + ? WHERE id = ?');
  prep('seen', 'UPDATE users SET last_seen = ? WHERE id = ?');
  prep('setAvatar', 'UPDATE users SET avatar = ?, avatar_type = ?, avatar_ver = avatar_ver + 1 WHERE id = ?');
  prep('clearAvatar', 'UPDATE users SET avatar = NULL, avatar_type = NULL, avatar_ver = avatar_ver + 1 WHERE id = ?');
  prep('getAvatar', 'SELECT avatar, avatar_type, avatar_ver FROM users WHERE id = ?');
  prep('ban', 'UPDATE users SET banned = 1, ban_reason = ? WHERE id = ?');
  prep('unban', 'UPDATE users SET banned = 0, ban_reason = NULL WHERE id = ?');
  prep('addSession', 'INSERT INTO sessions (token, user_id, expires) VALUES (?, ?, ?)');
  prep('session', 'SELECT * FROM sessions WHERE token = ?');
  prep('delSession', 'DELETE FROM sessions WHERE token = ?');
  prep('delSessionsOf', 'DELETE FROM sessions WHERE user_id = ?');
  prep('cleanSessions', 'DELETE FROM sessions WHERE expires < ?');
  prep('friendRow', 'SELECT * FROM friends WHERE (a = ? AND b = ?) OR (a = ? AND b = ?)');
  prep('addFriendReq', 'INSERT OR IGNORE INTO friends (a, b, ok, created) VALUES (?, ?, 0, ?)');
  prep('acceptFriend', 'UPDATE friends SET ok = 1 WHERE a = ? AND b = ?');
  prep('delFriend', 'DELETE FROM friends WHERE (a = ? AND b = ?) OR (a = ? AND b = ?)');
  prep('friendsOf', `SELECT f.a, f.b, f.ok, u.id, u.display, u.avatar_ver FROM friends f JOIN users u ON u.id = CASE WHEN f.a = ? THEN f.b ELSE f.a END WHERE f.a = ? OR f.b = ?`);
  prep('countFriends', 'SELECT COUNT(*) AS n FROM friends WHERE a = ? OR b = ?');
  prep('addBlock', 'INSERT OR IGNORE INTO blocks (user_id, blocked, created) VALUES (?, ?, ?)');
  prep('delBlock', 'DELETE FROM blocks WHERE user_id = ? AND blocked = ?');
  prep('blocksOf', 'SELECT b.blocked AS id, u.display FROM blocks b JOIN users u ON u.id = b.blocked WHERE b.user_id = ?');
  prep('blockedEither', 'SELECT 1 FROM blocks WHERE (user_id = ? AND blocked = ?) OR (user_id = ? AND blocked = ?)');
  prep('addReport', 'INSERT INTO reports (reporter, target, reason, note, context, created) VALUES (?, ?, ?, ?, ?, ?)');
  prep('reportsOpen', 'SELECT r.*, a.username AS reporter_name, b.username AS target_name, b.display AS target_display FROM reports r JOIN users a ON a.id = r.reporter JOIN users b ON b.id = r.target WHERE r.handled = 0 ORDER BY r.id');
  prep('handleReport', 'UPDATE reports SET handled = 1 WHERE id = ?');
  prep('reportsToday', 'SELECT COUNT(*) AS n FROM reports WHERE reporter = ? AND created > ?');
  return { db, q };
}
