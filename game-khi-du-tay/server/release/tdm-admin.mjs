import { createRequire as __cr } from 'node:module'; const require = __cr(import.meta.url);
import c from"node:path";import{DatabaseSync as R}from"node:sqlite";import g from"node:fs";import L from"node:path";function T(e){g.mkdirSync(e,{recursive:!0});let r=new R(L.join(e,"tdm.sqlite"));r.exec(`
    PRAGMA journal_mode = WAL;
    PRAGMA foreign_keys = ON;
    CREATE TABLE IF NOT EXISTS users (
      id INTEGER PRIMARY KEY AUTOINCREMENT,
      username TEXT NOT NULL UNIQUE,
      pass TEXT NOT NULL,                -- scrypt: N$r$p$salt$hash (hex)
      display TEXT NOT NULL,
      dob TEXT NOT NULL,                 -- ng\xE0y sinh: ch\u1EC9 m\xE1y ch\u1EE7 gi\u1EEF, kh\xF4ng g\u1EEDi cho ng\u01B0\u1EDDi ch\u01A1i kh\xE1c
      agegrp TEXT NOT NULL,              -- 'teen' (13-17 l\xFAc t\u1EA1o) ho\u1EB7c 'adult'
      coins INTEGER NOT NULL DEFAULT 0,
      save TEXT NOT NULL DEFAULT '{}',
      avatar BLOB, avatar_type TEXT, avatar_ver INTEGER NOT NULL DEFAULT 0,
      banned INTEGER NOT NULL DEFAULT 0, ban_reason TEXT,
      created INTEGER NOT NULL, last_seen INTEGER NOT NULL DEFAULT 0,
      games INTEGER NOT NULL DEFAULT 0, wins INTEGER NOT NULL DEFAULT 0
    );
    CREATE TABLE IF NOT EXISTS sessions (
      token TEXT PRIMARY KEY,            -- sha256 c\u1EE7a m\xE3 phi\xEAn, kh\xF4ng l\u01B0u m\xE3 g\u1ED1c
      user_id INTEGER NOT NULL REFERENCES users(id) ON DELETE CASCADE,
      expires INTEGER NOT NULL
    );
    CREATE INDEX IF NOT EXISTS sessions_user ON sessions(user_id);
    CREATE TABLE IF NOT EXISTS friends (
      a INTEGER NOT NULL REFERENCES users(id) ON DELETE CASCADE,   -- ng\u01B0\u1EDDi g\u1EEDi l\u1EDDi m\u1EDDi
      b INTEGER NOT NULL REFERENCES users(id) ON DELETE CASCADE,
      ok INTEGER NOT NULL DEFAULT 0,     -- 0 \u0111ang ch\u1EDD, 1 \u0111\xE3 l\xE0 b\u1EA1n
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
  `);let s={},n=(a,i)=>{s[a]=r.prepare(i)};return n("userByName","SELECT * FROM users WHERE username = ?"),n("userById","SELECT * FROM users WHERE id = ?"),n("addUser","INSERT INTO users (username, pass, display, dob, agegrp, save, created, last_seen) VALUES (?, ?, ?, ?, ?, ?, ?, ?)"),n("setSave","UPDATE users SET save = ? WHERE id = ?"),n("setDisplay","UPDATE users SET display = ? WHERE id = ?"),n("setPass","UPDATE users SET pass = ? WHERE id = ?"),n("addCoins","UPDATE users SET coins = coins + ?, games = games + 1, wins = wins + ? WHERE id = ?"),n("seen","UPDATE users SET last_seen = ? WHERE id = ?"),n("setAvatar","UPDATE users SET avatar = ?, avatar_type = ?, avatar_ver = avatar_ver + 1 WHERE id = ?"),n("clearAvatar","UPDATE users SET avatar = NULL, avatar_type = NULL, avatar_ver = avatar_ver + 1 WHERE id = ?"),n("getAvatar","SELECT avatar, avatar_type, avatar_ver FROM users WHERE id = ?"),n("ban","UPDATE users SET banned = 1, ban_reason = ? WHERE id = ?"),n("unban","UPDATE users SET banned = 0, ban_reason = NULL WHERE id = ?"),n("addSession","INSERT INTO sessions (token, user_id, expires) VALUES (?, ?, ?)"),n("session","SELECT * FROM sessions WHERE token = ?"),n("delSession","DELETE FROM sessions WHERE token = ?"),n("delSessionsOf","DELETE FROM sessions WHERE user_id = ?"),n("cleanSessions","DELETE FROM sessions WHERE expires < ?"),n("friendRow","SELECT * FROM friends WHERE (a = ? AND b = ?) OR (a = ? AND b = ?)"),n("addFriendReq","INSERT OR IGNORE INTO friends (a, b, ok, created) VALUES (?, ?, 0, ?)"),n("acceptFriend","UPDATE friends SET ok = 1 WHERE a = ? AND b = ?"),n("delFriend","DELETE FROM friends WHERE (a = ? AND b = ?) OR (a = ? AND b = ?)"),n("friendsOf","SELECT f.a, f.b, f.ok, u.id, u.display, u.avatar_ver FROM friends f JOIN users u ON u.id = CASE WHEN f.a = ? THEN f.b ELSE f.a END WHERE f.a = ? OR f.b = ?"),n("countFriends","SELECT COUNT(*) AS n FROM friends WHERE a = ? OR b = ?"),n("addBlock","INSERT OR IGNORE INTO blocks (user_id, blocked, created) VALUES (?, ?, ?)"),n("delBlock","DELETE FROM blocks WHERE user_id = ? AND blocked = ?"),n("blocksOf","SELECT b.blocked AS id, u.display FROM blocks b JOIN users u ON u.id = b.blocked WHERE b.user_id = ?"),n("blockedEither","SELECT 1 FROM blocks WHERE (user_id = ? AND blocked = ?) OR (user_id = ? AND blocked = ?)"),n("addReport","INSERT INTO reports (reporter, target, reason, note, context, created) VALUES (?, ?, ?, ?, ?, ?)"),n("reportsOpen","SELECT r.*, a.username AS reporter_name, b.username AS target_name, b.display AS target_display FROM reports r JOIN users a ON a.id = r.reporter JOIN users b ON b.id = r.target WHERE r.handled = 0 ORDER BY r.id"),n("handleReport","UPDATE reports SET handled = 1 WHERE id = ?"),n("reportsToday","SELECT COUNT(*) AS n FROM reports WHERE reporter = ? AND created > ?"),{db:r,q:s}}function d(e,r=new Date){let s=/^(\d{4})-(\d{2})-(\d{2})$/.exec(String(e||""));if(!s)return null;let n=+s[1],a=+s[2],i=+s[3],E=new Date(Date.UTC(n,a-1,i));if(E.getUTCFullYear()!==n||E.getUTCMonth()!==a-1||E.getUTCDate()!==i||n<1900||E>r)return null;let u=r.getUTCFullYear()-n;return(r.getUTCMonth()+1<a||r.getUTCMonth()+1===a&&r.getUTCDate()<i)&&u--,u}var p=e=>e==null?null:e<13?"child":e<18?"teen":"adult";var b=["\u0111m","dm","\u0111mm","dmm","vcl","vkl","vl","c\u1EB7c","cac","l\u1ED3n","lon","bu\u1ED3i","buoi","\u0111\xE9o","deo","\u0111\u1ECBt","dit","\u0111\u0129","ch\xF3 \u0111\u1EBB","cho de","\xF3c ch\xF3","oc cho","fuck","fucking","shit","bitch","cunt","dick","pussy","nigger","nigga","faggot","retard"],C=new RegExp("(^|[^\\p{L}\\p{N}])("+b.map(e=>e.replace(/[.*+?^${}()|[\]\\]/g,"\\$&")).join("|")+")(?=$|[^\\p{L}\\p{N}])","giu");var O=c.resolve(process.env.DATA_DIR||c.join(process.cwd(),"data")),{db:f,q:t}=T(O),[h,o,...A]=process.argv.slice(2),l=e=>{let r=t.userByName.get(String(e||"").toLowerCase());return r||(console.error("Kh\xF4ng c\xF3 t\xE0i kho\u1EA3n:",e),process.exit(1)),r},N=e=>new Date(e).toISOString().replace("T"," ").slice(0,16);switch(h){case"reports":{let e=t.reportsOpen.all();e.length||console.log("Kh\xF4ng c\xF3 b\xE1o c\xE1o m\u1EDBi.");for(let r of e)console.log(`#${r.id} ${N(r.created)} ${r.reporter_name} b\xE1o ${r.target_name} (${r.target_display}): ${r.reason}${r.note?" \u2013 "+r.note:""}${r.context?`
    `+r.context:""}`);break}case"done":t.handleReport.run(+o),console.log("\u0110\xE3 \u0111\xE1nh d\u1EA5u #"+o);break;case"user":{let e=l(o),r=d(e.dob);console.log({id:e.id,username:e.username,display:e.display,age:r,group:p(r),banned:!!e.banned,reason:e.ban_reason,created:N(e.created)});break}case"ban":{let e=l(o);t.ban.run(A.join(" ")||"vi ph\u1EA1m lu\u1EADt ch\u01A1i",e.id),t.delSessionsOf.run(e.id),console.log("\u0110\xE3 kho\xE1",e.username);break}case"unban":{let e=l(o);t.unban.run(e.id),console.log("\u0110\xE3 m\u1EDF kho\xE1",e.username);break}case"clear-avatar":{let e=l(o);t.clearAvatar.run(e.id),console.log("\u0110\xE3 xo\xE1 \u1EA3nh c\u1EE7a",e.username);break}case"stats":{let e=r=>f.prepare(r).get().n;console.log({users:e("SELECT COUNT(*) n FROM users"),banned:e("SELECT COUNT(*) n FROM users WHERE banned = 1"),sessions:e("SELECT COUNT(*) n FROM sessions"),openReports:e("SELECT COUNT(*) n FROM reports WHERE handled = 0")});break}default:console.log("L\u1EC7nh: reports | done <m\xE3> | user <t\xEAn> | ban <t\xEAn> [l\xFD do] | unban <t\xEAn> | clear-avatar <t\xEAn> | stats")}f.close();
