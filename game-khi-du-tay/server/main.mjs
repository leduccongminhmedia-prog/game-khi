// Máy chủ online của The Deadly Monkey.
// Chạy: node main.mjs  (Node 22.13 trở lên). Cấu hình bằng biến môi trường, không có mật khẩu hay khoá bí mật nào trong mã:
//   PORT (mặc định 8787), HOST (mặc định 0.0.0.0), DATA_DIR (mặc định ./data), WEB_DIR (thư mục game web để chơi bằng trình duyệt, tuỳ chọn),
//   TRUST_PROXY=1 khi chạy sau Caddy/nginx (lấy IP thật từ X-Forwarded-For).
import http from 'node:http';
import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { WebSocketServer } from 'ws';
import { openDb } from './db.mjs';
import { hashPassword, checkPassword, dummyCheck, newToken, tokenHash, SESSION_DAYS, Limiter } from './auth.mjs';
import { Room, DEAD, warmWorlds } from './room.mjs';
import { PROTO, QUICK, ageOf, ageGroup, okUsername, okPassword, cleanName, cleanChat, cleanSave, SAVE_DEFAULT, MODE_IDS } from '../src/net/proto.js';

const here = path.dirname(fileURLToPath(import.meta.url));
const PORT = +(process.env.PORT || 8787), HOST = process.env.HOST || '0.0.0.0';
const DATA_DIR = path.resolve(process.env.DATA_DIR || path.join(process.cwd(), 'data'));
const WEB_DIR = process.env.WEB_DIR ? path.resolve(process.env.WEB_DIR) : null;
const TRUST_PROXY = process.env.TRUST_PROXY === '1';
const log = (...a) => console.log(new Date().toISOString(), ...a);

const { q } = openDb(DATA_DIR);
const now = () => Date.now();

// ---------------- giới hạn tần suất
const L = {
  register: new Limiter(5, 5 / 3600),       // mỗi IP: 5 tài khoản tạo được mỗi giờ
  regTry: new Limiter(30, 30 / 3600),       // mỗi IP: 30 lần thử tạo mỗi giờ
  loginIp: new Limiter(20, 20 / 600),       // mỗi IP: 20 lần đăng nhập mỗi 10 phút
  loginUser: new Limiter(10, 10 / 900),     // mỗi tên: 10 lần sai mỗi 15 phút
  conn: new Limiter(20, 1),                 // mỗi IP: mở kết nối
  avatar: new Limiter(10, 10 / 3600),
};
setInterval(() => { for (const l of Object.values(L)) l.sweep(); q.cleanSessions.run(now()); }, 60_000).unref();

// ---------------- người chơi đang online
const hub = {
  rooms: new Map(),           // code -> Room
  online: new Map(),          // uid -> conn
  addCoins(uid, n, won) {
    q.addCoins.run(Math.max(0, n | 0), won ? 1 : 0, uid);
    const c = this.online.get(uid); const row = q.userById.get(uid);
    if (c && c.user) c.user.coins = row.coins;
    return row;
  },
};
function loadUser(row) { const u = Object.assign({}, row); delete u.pass; delete u.avatar; u.saveObj = cleanSave(safeJson(u.save)); return u; }
function safeJson(s) { try { return JSON.parse(s); } catch (e) { return {}; } }
// thông tin gửi cho chính chủ (không có ngày sinh)
const meInfo = u => ({ id: u.id, username: u.username, display: u.display, group: u.agegrp, coins: u.coins, av: u.avatar_ver, games: u.games, wins: u.wins });
const blocked = (a, b) => !!q.blockedEither.get(a, b, b, a);
const isFriend = (a, b) => { const r = q.friendRow.get(a, b, b, a); return !!(r && r.ok); };

// ---------------- kết nối
let nextConn = 1;
class Conn {
  constructor(ws, ip) {
    this.id = nextConn++; this.ws = ws; this.ip = ip; this.user = null; this.room = null; this.alive = true;
    this.lim = { msg: new Limiter(80, 60), input: new Limiter(45, 40), chat: new Limiter(5, 1 / 1.2), social: new Limiter(15, 15 / 60), voice: new Limiter(40, 30), report: new Limiter(5, 5 / 3600) };
    this.strikes = 0; this.dms = [];
  }
  sendRaw(s) { if (this.ws.readyState === 1 && this.ws.bufferedAmount < 2_000_000) this.ws.send(s); }
  send(o) { this.sendRaw(JSON.stringify(o)); }
  sendBin(b) { if (this.ws.readyState === 1 && this.ws.bufferedAmount < 2_000_000) this.ws.send(b, { binary: true }); }
  strike(n = 1) { this.strikes += n; if (this.strikes > 200) { this.send({ t: 'kicked', reason: 'Gửi quá nhiều dữ liệu.' }); this.ws.close(4008, 'spam'); } }
}
const ipCount = new Map();

function attach(conn, row) {
  const u = loadUser(row);
  const old = hub.online.get(u.id);
  if (old && old !== conn) { old.send({ t: 'kicked', reason: 'Tài khoản vừa đăng nhập ở nơi khác.' }); old.replaced = true; old.ws.close(4001, 'replaced'); }
  conn.user = u; hub.online.set(u.id, conn);
  q.seen.run(now(), u.id);
  // đang dở ván trong phòng nào thì vào lại phòng đó
  for (const r of hub.rooms.values()) if (r.members.has(u.id)) { r.join(u, conn); break; }
  notifyFriends(u.id);
  return u;
}
function detach(conn) {
  const u = conn.user; if (!u) return;
  if (hub.online.get(u.id) === conn) {
    hub.online.delete(u.id);
    if (conn.room) conn.room.disconnect(u.id);
    notifyFriends(u.id);
  }
  conn.user = null;
}
function newSession(uid) {
  const t = newToken(); q.addSession.run(tokenHash(t), uid, now() + SESSION_DAYS * 86400_000); return t;
}

// ---------------- bạn bè
function friendList(uid) {
  return q.friendsOf.all(uid, uid, uid).map(r => ({ id: r.id, name: r.display, av: r.avatar_ver, state: r.ok ? 'ok' : r.a === uid ? 'out' : 'in', online: r.ok ? hub.online.has(r.id) : false, room: r.ok && hub.online.get(r.id) && hub.online.get(r.id).room ? true : false }));
}
function pushFriends(uid) { const c = hub.online.get(uid); if (c) c.send({ t: 'friends', list: friendList(uid) }); }
function notifyFriends(uid) { for (const f of q.friendsOf.all(uid, uid, uid)) if (f.ok) pushFriends(f.id); }

// ---------------- các yêu cầu
const H = {};
class UserErr extends Error { }
const fail = s => { throw new UserErr(s); };
const need = c => { if (!c.user) fail('Bạn chưa đăng nhập.'); return c.user; };

H.hello = (c, m) => {
  if (m.proto !== PROTO) fail('Bản game cũ, hãy tải bản mới.');
  if (m.token) {
    const s = q.session.get(tokenHash(m.token));
    if (s && s.expires > now()) {
      const row = q.userById.get(s.user_id);
      if (row && !row.banned) { const u = attach(c, row); return { user: meInfo(u), save: u.saveObj }; }
      if (row && row.banned) return { banned: row.ban_reason || 'Tài khoản đã bị khoá.' };
    }
  }
  return { user: null };
};
H.register = async (c, m) => {
  if (c.user) fail('Bạn đã đăng nhập.');
  if (!L.regTry.take(c.ip) || !L.register.can(c.ip)) fail('Tạo tài khoản quá nhiều lần, hãy thử lại sau.');
  const username = String(m.username || '').toLowerCase();
  if (!okUsername(username)) fail('Tên đăng nhập 3-16 ký tự: chữ thường không dấu, số, dấu _.');
  if (!okPassword(m.password)) fail('Mật khẩu cần ít nhất 8 ký tự.');
  if (String(m.password).toLowerCase().includes(username)) fail('Mật khẩu không được chứa tên đăng nhập.');
  const display = cleanName(m.display); if (!display) fail('Tên hiển thị 2-20 ký tự.');
  const age = ageOf(m.dob); if (age == null || age > 120) fail('Ngày sinh không hợp lệ.');
  const grp = ageGroup(age);
  if (grp === 'child') fail('Bạn cần từ 13 tuổi trở lên để tạo tài khoản chơi online. Bạn vẫn chơi offline với máy được.');
  if (q.userByName.get(username)) fail('Tên đăng nhập này đã có người dùng.');
  const pass = await hashPassword(m.password);
  if (q.userByName.get(username)) fail('Tên đăng nhập này đã có người dùng.');
  L.register.take(c.ip);
  const save = JSON.stringify(cleanSave(m.save || {}));
  const r = q.addUser.run(username, pass, display, m.dob, grp, save, now(), now());
  const row = q.userById.get(Number(r.lastInsertRowid));
  log('register', row.id, username, grp);
  const u = attach(c, row);
  return { token: newSession(row.id), user: meInfo(u), save: u.saveObj };
};
H.login = async (c, m) => {
  if (c.user) fail('Bạn đã đăng nhập.');
  const username = String(m.username || '').toLowerCase();
  if (!L.loginIp.take(c.ip)) fail('Đăng nhập quá nhiều lần, hãy đợi vài phút.');
  if (!okUsername(username) || typeof m.password !== 'string') fail('Sai tên đăng nhập hoặc mật khẩu.');
  if (!L.loginUser.can(username)) fail('Sai quá nhiều lần, hãy đợi 15 phút.');
  const row = q.userByName.get(username);
  const ok = row ? await checkPassword(m.password, row.pass) : await dummyCheck(m.password);
  if (!ok) { L.loginUser.take(username); fail('Sai tên đăng nhập hoặc mật khẩu.'); }
  if (row.banned) fail('Tài khoản đã bị khoá: ' + (row.ban_reason || 'vi phạm luật chơi') + '.');
  const u = attach(c, row);
  return { token: newSession(row.id), user: meInfo(u), save: u.saveObj };
};
H.logout = (c, m) => {
  if (m.token) q.delSession.run(tokenHash(m.token));
  if (c.room && c.user) c.room.leave(c.user.id);
  detach(c); return {};
};
H.password = async (c, m) => {
  const u = need(c); const row = q.userById.get(u.id);
  if (!okPassword(m.newPassword)) fail('Mật khẩu mới cần ít nhất 8 ký tự.');
  if (!await checkPassword(String(m.oldPassword || ''), row.pass)) fail('Mật khẩu cũ không đúng.');
  q.setPass.run(await hashPassword(m.newPassword), u.id); q.delSessionsOf.run(u.id);
  return { token: newSession(u.id) };
};
H.save = (c, m) => {
  const u = need(c);
  u.saveObj = cleanSave(m.save, u.saveObj);
  q.setSave.run(JSON.stringify(u.saveObj), u.id);
  return { save: u.saveObj };
};
H.profile = (c, m) => {
  const u = need(c);
  const d = cleanName(m.display); if (!d) fail('Tên hiển thị 2-20 ký tự.');
  q.setDisplay.run(d, u.id); u.display = d; notifyFriends(u.id); if (c.room) c.room.sync();
  return { user: meInfo(u) };
};
H.me = c => { const u = need(c); const row = q.userById.get(u.id); u.coins = row.coins; u.avatar_ver = row.avatar_ver; return { user: meInfo(u), save: u.saveObj }; };

H.friends = c => ({ list: friendList(need(c).id) });
H['friend.add'] = (c, m) => {
  const u = need(c); if (!c.lim.social.take(1)) fail('Chậm lại một chút.');
  const name = String(m.username || '').toLowerCase();
  // theo tên đăng nhập, hoặc theo id khi bấm vào người cùng phòng
  const row = Number.isInteger(m.id) ? q.userById.get(m.id) : okUsername(name) && q.userByName.get(name);
  if (!row || row.banned) fail('Không tìm thấy người chơi này.');
  if (row.id === u.id) fail('Đây là tài khoản của bạn.');
  if (blocked(u.id, row.id)) fail('Không gửi được lời mời.');
  if (q.countFriends.get(u.id, u.id).n >= 200) fail('Danh sách bạn bè đã đầy.');
  const ex = q.friendRow.get(u.id, row.id, row.id, u.id);
  if (ex && ex.ok) fail('Hai bạn đã là bạn bè.');
  if (ex && ex.a === row.id) { q.acceptFriend.run(row.id, u.id); pushFriends(row.id); return { list: friendList(u.id), note: 'Đã kết bạn.' }; }
  q.addFriendReq.run(u.id, row.id, now());
  const o = hub.online.get(row.id); if (o) o.send({ t: 'friendReq', from: u.id, name: u.display });
  pushFriends(row.id);
  return { list: friendList(u.id), note: 'Đã gửi lời mời kết bạn.' };
};
H['friend.accept'] = (c, m) => {
  const u = need(c); const id = +m.id; const ex = q.friendRow.get(u.id, id, id, u.id);
  if (!ex || ex.ok || ex.b !== u.id) fail('Không có lời mời này.');
  q.acceptFriend.run(id, u.id); pushFriends(id); return { list: friendList(u.id) };
};
H['friend.remove'] = (c, m) => { const u = need(c); const id = +m.id; q.delFriend.run(u.id, id, id, u.id); pushFriends(id); return { list: friendList(u.id) }; };

H.block = (c, m) => {
  const u = need(c); const id = +m.id; if (!Number.isInteger(id) || id === u.id || !q.userById.get(id)) fail('Không tìm thấy người chơi này.');
  q.addBlock.run(u.id, id, now()); q.delFriend.run(u.id, id, id, u.id); pushFriends(id);
  return { blocks: q.blocksOf.all(u.id), list: friendList(u.id) };
};
H.unblock = (c, m) => { const u = need(c); q.delBlock.run(u.id, +m.id); return { blocks: q.blocksOf.all(u.id) }; };
H.blocks = c => ({ blocks: q.blocksOf.all(need(c).id) });
const REASONS = ['chat', 'voice', 'name', 'avatar', 'cheat', 'other'];
H.report = (c, m) => {
  const u = need(c); const id = +m.id; const t = q.userById.get(id);
  if (!t || id === u.id) fail('Không tìm thấy người chơi này.');
  if (!REASONS.includes(m.reason)) fail('Hãy chọn lý do.');
  if (!c.lim.report.take(1)) fail('Bạn đã báo cáo nhiều lần, hãy thử lại sau.');
  // lưu kèm vài tin nhắn gần đây của người bị báo cáo để người quản lý xem
  const ctx = [];
  if (c.room) for (const x of c.room.chat) if (x.from === id || x.from === u.id) ctx.push(x);
  for (const x of c.dms) if (x.from === id || x.to === id) ctx.push(x);
  q.addReport.run(u.id, id, m.reason, cleanChat(String(m.note || '')) || null, JSON.stringify(ctx.slice(-40)), now());
  log('report', u.id, '->', id, m.reason);
  return { note: 'Đã gửi báo cáo. Cảm ơn bạn.' };
};

// nhắn riêng: chỉ giữa hai người đã là bạn bè và không chặn nhau
H.dm = (c, m) => {
  const u = need(c); if (!c.lim.chat.take(1)) fail('Bạn nhắn nhanh quá.');
  const to = +m.to, text = cleanChat(m.text); if (!text) fail('Tin nhắn trống.');
  if (!isFriend(u.id, to) || blocked(u.id, to)) fail('Chỉ nhắn được cho bạn bè.');
  const msg = { t: 'dm', from: u.id, to, name: u.display, text, at: now() };
  const rec = { from: u.id, to, text, at: msg.at };
  c.dms.push(rec); if (c.dms.length > 60) c.dms.shift();
  const o = hub.online.get(to); if (!o) fail('Bạn ấy đang offline.');
  o.dms.push(rec); if (o.dms.length > 60) o.dms.shift();
  o.send(msg); return { at: msg.at };
};
// chat trong phòng. Tài khoản dưới 18 tuổi chỉ dùng và chỉ thấy câu chat nhanh (trừ tin của bạn bè).
H.chat = (c, m) => {
  const u = need(c); const r = c.room; if (!r) fail('Bạn chưa ở trong phòng nào.');
  if (!c.lim.chat.take(1)) fail('Bạn nhắn nhanh quá.');
  let text, quick = false;
  if (Number.isInteger(m.quick) && QUICK[m.quick]) { text = QUICK[m.quick]; quick = true; }
  else { if (u.agegrp !== 'adult') fail('Tài khoản dưới 18 tuổi chỉ dùng được câu chat nhanh trong phòng.'); text = cleanChat(m.text); if (!text) fail('Tin nhắn trống.'); }
  const rec = { from: u.id, text, at: now() }; r.chat.push(rec); if (r.chat.length > 80) r.chat.shift();
  const msg = JSON.stringify({ t: 'chat', from: u.id, name: u.display, text, quick, ghost: r.side(u.id) === 'ghost' });
  for (const x of r.members.values()) {
    if (x.conn === DEAD) continue;
    const to = x.user.id;
    if (to !== u.id) {
      if (blocked(u.id, to) || !r.canHear(u.id, to)) continue;
      if (!quick && x.user.agegrp !== 'adult' && !isFriend(u.id, to)) continue;
    }
    x.conn.sendRaw(msg);
  }
  return {};
};

// ---------------- phòng
function leaveRoom(c) { if (c.room && c.user) c.room.leave(c.user.id); c.room = null; }
H['room.quick'] = c => {
  const u = need(c); leaveRoom(c);
  let best = null;
  for (const r of hub.rooms.values()) if (!r.priv && r.state === 'lobby' && r.size < 10 && ![...r.members.keys()].some(id => blocked(id, u.id)) && (!best || r.size > best.size)) best = r;
  if (!best) { best = new Room(hub, false); hub.rooms.set(best.code, best); }
  const e = best.join(u, c); if (e) fail(e);
  return { code: best.code };
};
H['room.create'] = c => { const u = need(c); leaveRoom(c); const r = new Room(hub, true); hub.rooms.set(r.code, r); r.join(u, c); return { code: r.code }; };
H['room.join'] = (c, m) => {
  const u = need(c); const r = hub.rooms.get(String(m.code || '').toUpperCase().trim());
  if (!r) fail('Không có phòng với mã này.');
  if ([...r.members.keys()].some(id => blocked(id, u.id))) fail('Không vào được phòng này.');
  if (c.room !== r) leaveRoom(c);
  const e = r.join(u, c); if (e) fail(e);
  return { code: r.code };
};
H['room.leave'] = c => { need(c); leaveRoom(c); return {}; };
H['room.vote'] = (c, m) => { const u = need(c); if (!c.room) fail('Bạn chưa ở trong phòng.'); if (!MODE_IDS.includes(m.mode)) fail('Chế độ không có.'); c.room.vote(u.id, m.mode); return {}; };
H['room.start'] = c => { const u = need(c); if (!c.room) fail('Bạn chưa ở trong phòng.'); const e = c.room.start(u.id); if (e) fail(e); return {}; };
H['room.invite'] = (c, m) => {
  const u = need(c); if (!c.room) fail('Bạn chưa ở trong phòng.');
  if (!c.lim.social.take(1)) fail('Chậm lại một chút.');
  const to = +m.to; if (!isFriend(u.id, to)) fail('Chỉ mời được bạn bè.');
  const o = hub.online.get(to); if (!o) fail('Bạn ấy đang offline.');
  o.send({ t: 'invite', from: u.id, name: u.display, code: c.room.code }); return {};
};

// phím bấm trong ván (không có rid, gửi 30 lần mỗi giây)
function onInput(c, m) {
  if (!c.user || !c.room) return;
  if (!c.lim.input.take(1)) { c.strike(); return; }
  c.room.input(c.user.id, m);
}

// ---------------- voice: chỉ người từ 18 tuổi, bấm giữ B để nói. Gói nhỏ μ-law 8 kHz, máy chủ chuyển tiếp cho người ở gần.
function onVoice(c, buf) {
  const u = c.user; if (!u || !c.room || u.agegrp !== 'adult') return;
  if (buf.length < 2 || buf.length > 700 || buf[0] !== 1) { c.strike(); return; }
  if (!c.lim.voice.take(1)) return;
  const out = Buffer.allocUnsafe(buf.length + 4); out[0] = 1; out.writeUInt32LE(u.id, 1); buf.copy(out, 5, 1);
  for (const m of c.room.voiceTargets(u.id)) {
    const mutes = m.user.saveObj.mutes; if (mutes && mutes.includes(u.id)) continue;
    if (blocked(u.id, m.user.id)) continue;
    m.conn.sendBin(out);
  }
}

// ---------------- HTTP: ảnh đại diện, kiểm tra máy chủ, (tuỳ chọn) game web
const AV_MAX = 256 * 1024;
function sniff(b) {
  if (b.length > 8 && b[0] === 0x89 && b[1] === 0x50 && b[2] === 0x4e && b[3] === 0x47) return 'image/png';
  if (b.length > 3 && b[0] === 0xff && b[1] === 0xd8 && b[2] === 0xff) return 'image/jpeg';
  if (b.length > 12 && b.toString('ascii', 0, 4) === 'RIFF' && b.toString('ascii', 8, 12) === 'WEBP') return 'image/webp';
  return null;
}
const ipOf = req => (TRUST_PROXY && String(req.headers['x-forwarded-for'] || '').split(',')[0].trim()) || req.socket.remoteAddress || '?';
function cors(res) { res.setHeader('Access-Control-Allow-Origin', '*'); res.setHeader('Access-Control-Allow-Headers', 'Authorization, Content-Type'); res.setHeader('Access-Control-Allow-Methods', 'GET, POST, DELETE, OPTIONS'); }
function userFromAuth(req) {
  const m = /^Bearer (.+)$/.exec(req.headers.authorization || ''); if (!m) return null;
  const s = q.session.get(tokenHash(m[1])); if (!s || s.expires < now()) return null;
  const row = q.userById.get(s.user_id); return row && !row.banned ? row : null;
}
const TYPES = { '.html': 'text/html; charset=utf-8', '.js': 'text/javascript; charset=utf-8', '.css': 'text/css', '.webp': 'image/webp', '.png': 'image/png', '.jpg': 'image/jpeg', '.glb': 'model/gltf-binary', '.mp3': 'audio/mpeg', '.ogg': 'audio/ogg', '.wav': 'audio/wav', '.json': 'application/json', '.txt': 'text/plain; charset=utf-8', '.ico': 'image/x-icon' };
const server = http.createServer((req, res) => {
  cors(res); res.setHeader('X-Content-Type-Options', 'nosniff');
  const url = new URL(req.url, 'http://x');
  if (req.method === 'OPTIONS') { res.writeHead(204); res.end(); return; }
  if (url.pathname === '/health') { res.writeHead(200, { 'Content-Type': 'application/json' }); res.end(JSON.stringify({ ok: true, proto: PROTO, online: hub.online.size, rooms: hub.rooms.size })); return; }
  let mm;
  if ((mm = /^\/avatar\/(\d+)$/.exec(url.pathname)) && req.method === 'GET') {
    const a = q.getAvatar.get(+mm[1]);
    if (!a || !a.avatar) { res.writeHead(404); res.end(); return; }
    res.writeHead(200, { 'Content-Type': a.avatar_type, 'Cache-Control': 'public, max-age=86400', 'Content-Security-Policy': "default-src 'none'" }); res.end(Buffer.from(a.avatar)); return;
  }
  if (url.pathname === '/avatar' && (req.method === 'POST' || req.method === 'DELETE')) {
    const row = userFromAuth(req); if (!row) { res.writeHead(401); res.end(); return; }
    if (req.method === 'DELETE') { q.clearAvatar.run(row.id); afterAvatar(row.id); res.writeHead(200, { 'Content-Type': 'application/json' }); res.end('{"ok":true}'); return; }
    if (!L.avatar.take(row.id)) { res.writeHead(429); res.end(); return; }
    const parts = []; let n = 0, bad = false;
    req.on('data', d => { n += d.length; if (n > AV_MAX) { bad = true; req.destroy(); } else parts.push(d); });
    req.on('end', () => {
      if (bad) return;
      const b = Buffer.concat(parts), type = sniff(b);
      if (!type) { res.writeHead(415); res.end(); return; }
      q.setAvatar.run(b, type, row.id); afterAvatar(row.id);
      res.writeHead(200, { 'Content-Type': 'application/json' }); res.end(JSON.stringify({ ok: true, av: q.getAvatar.get(row.id).avatar_ver }));
    });
    req.on('error', () => { });
    return;
  }
  // game web (tuỳ chọn): để chơi bằng trình duyệt và sau này cho điện thoại
  if (WEB_DIR && req.method === 'GET') {
    let p = decodeURIComponent(url.pathname); if (p.endsWith('/')) p += 'index.html';
    const f = path.join(WEB_DIR, path.normalize(p).replace(/^(\.\.[/\\])+/, ''));
    if (f.startsWith(WEB_DIR) && fs.existsSync(f) && fs.statSync(f).isFile()) {
      res.writeHead(200, { 'Content-Type': TYPES[path.extname(f)] || 'application/octet-stream' });
      fs.createReadStream(f).pipe(res); return;
    }
  }
  res.writeHead(404); res.end();
});
function afterAvatar(uid) {
  const row = q.userById.get(uid), c = hub.online.get(uid);
  if (c && c.user) { c.user.avatar_ver = row.avatar_ver; c.send({ t: 'me', user: meInfo(c.user) }); if (c.room) c.room.sync(); }
  notifyFriends(uid);
}

const wss = new WebSocketServer({ server, path: '/ws', maxPayload: 64 * 1024, perMessageDeflate: false });
wss.on('connection', (ws, req) => {
  const ip = ipOf(req);
  if (!L.conn.take(ip) || (ipCount.get(ip) || 0) >= 8) { ws.close(4029, 'too many'); return; }
  ipCount.set(ip, (ipCount.get(ip) || 0) + 1);
  const c = new Conn(ws, ip);
  ws.on('pong', () => { ws._dead = false; });
  ws.on('message', async (data, isBin) => {
    ws._dead = false;
    if (!c.lim.msg.take(1)) { c.strike(); return; }
    if (isBin) { onVoice(c, data); return; }
    let m; try { m = JSON.parse(data.toString('utf8')); } catch (e) { c.strike(5); return; }
    if (!m || typeof m !== 'object' || typeof m.t !== 'string') { c.strike(5); return; }
    if (m.t === 'in') { onInput(c, m); return; }
    if (m.t === 'ping') { c.send({ t: 'pong', c: m.c }); return; }
    const h = H[m.t], rid = m.rid;
    if (!h) { c.strike(5); return; }
    try { const r = await h(c, m); if (rid != null) c.send(Object.assign({ t: 'res', rid, ok: true }, r)); }
    catch (e) { if (rid != null) c.send({ t: 'res', rid, ok: false, err: e.message || 'Lỗi máy chủ.' }); if (!(e instanceof UserErr)) log('error', m.t, e); }
  });
  ws.on('close', () => { ipCount.set(ip, (ipCount.get(ip) || 1) - 1); if (ipCount.get(ip) <= 0) ipCount.delete(ip); if (!c.replaced) detach(c); else c.user = null; });
  ws.on('error', () => { });
});
// giữ kết nối: 15 giây không trả lời ping thì ngắt
setInterval(() => { for (const ws of wss.clients) { if (ws._dead) { ws.terminate(); continue; } ws._dead = true; ws.ping(); } }, 15_000).unref();

// vòng lặp các phòng: 60 lần mỗi giây
let lastT = performance.now();
setInterval(() => {
  const t = performance.now(), dt = Math.min(0.1, (t - lastT) / 1000); lastT = t;
  for (const r of [...hub.rooms.values()]) { try { r.tick(dt); } catch (e) { log('room error', r.code, e); r.close(); } }
}, 1000 / 60);

warmWorlds();
server.listen(PORT, HOST, () => log(`The Deadly Monkey server: http://${HOST}:${PORT}  ws path /ws  data ${DATA_DIR}${WEB_DIR ? '  web ' + WEB_DIR : ''}`));
export { server, hub };
void SAVE_DEFAULT; void here;
