// Thử máy chủ bằng bot: tài khoản, tuổi, bạn bè, chat, voice, báo cáo, ảnh đại diện, ván chơi và các kiểu gian lận.
// Chạy khi máy chủ đang bật: SERVER=http://127.0.0.1:8787 node test/bots.mjs
import WebSocket from 'ws';

const BASE = process.env.SERVER || 'http://127.0.0.1:8787';
const WS = BASE.replace(/^http/, 'ws') + '/ws';
let fails = 0, passes = 0;
const ok = (cond, name, extra) => { if (cond) passes++; else { fails++; console.log('FAIL', name, extra !== undefined ? JSON.stringify(extra).slice(0, 300) : ''); } };
const sleep = ms => new Promise(r => setTimeout(r, ms));
const uniq = Date.now().toString(36).slice(-5);

class Bot {
  constructor(name) { this.name = name; this.rid = 1; this.wait = new Map(); this.inbox = []; this.bins = []; this.raw = []; }
  open() {
    return new Promise((res, rej) => {
      this.ws = new WebSocket(WS);
      this.ws.on('open', res); this.ws.on('error', rej);
      this.ws.on('close', (code) => { this.closed = code; });
      this.ws.on('message', (d, bin) => {
        if (bin) { this.bins.push(Buffer.from(d)); return; }
        const s = d.toString(); this.raw.push(s); const m = JSON.parse(s);
        if (m.t === 'res' && this.wait.has(m.rid)) { this.wait.get(m.rid)(m); this.wait.delete(m.rid); }
        else this.inbox.push(m);
      });
    });
  }
  req(t, o = {}) { const rid = this.rid++; this.ws.send(JSON.stringify(Object.assign({ t, rid }, o))); return new Promise(r => { this.wait.set(rid, r); setTimeout(() => { if (this.wait.has(rid)) { this.wait.delete(rid); r({ ok: false, err: 'timeout' }); } }, 8000); }); }
  send(o) { this.ws.send(JSON.stringify(o)); }
  take(t) { const i = this.inbox.findIndex(m => m.t === t); return i < 0 ? null : this.inbox.splice(i, 1)[0]; }
  async next(t, ms = 4000) { const end = Date.now() + ms; for (;;) { const m = this.take(t); if (m) return m; if (Date.now() > end) return null; await sleep(20); } }
  last(t) { for (let i = this.inbox.length - 1; i >= 0; i--) if (this.inbox[i].t === t) return this.inbox[i]; return null; }
}
const adultDob = '1995-04-12', teenDob = (new Date().getUTCFullYear() - 15) + '-01-01', kidDob = (new Date().getUTCFullYear() - 9) + '-06-01';

const A = new Bot('alice'), B = new Bot('bob'), T = new Bot('teen'), K = new Bot('kid');
for (const b of [A, B, T, K]) { await b.open(); const h = await b.req('hello', { proto: 1 }); ok(h.ok && h.user === null, 'hello guest'); }
ok(!(await A.req('hello', { proto: 99 })).ok, 'old proto refused');

// ---------------- đăng ký
const un = n => (n + uniq).slice(0, 16);
let r = await A.req('register', { username: un('alice'), password: 'short', display: 'Alice', dob: adultDob });
ok(!r.ok && /8 ký tự/.test(r.err), 'weak password refused', r);
r = await A.req('register', { username: 'Bad Name!', password: 'longenough1', display: 'Alice', dob: adultDob });
ok(!r.ok, 'bad username refused', r);
r = await K.req('register', { username: un('kid'), password: 'longenough1', display: 'Kid', dob: kidDob });
ok(!r.ok && /13 tuổi/.test(r.err), 'under 13 refused', r);
r = await K.req('register', { username: un('kid2'), password: 'longenough1', display: 'Kid', dob: '2030-01-01' });
ok(!r.ok, 'future dob refused', r);
r = await A.req('register', { username: un('alice'), password: 'correct horse 1', display: 'Alice  Fun', dob: adultDob, save: { fur: 'honey', coins: 99999, hack: 1, skin: 'nope' } });
ok(r.ok && r.token && r.user.group === 'adult' && r.user.coins === 0, 'register alice', r);
ok(r.ok && r.save.fur === 'honey' && r.save.skin === 'maw' && !('coins' in r.save) && !('hack' in r.save), 'register save cleaned', r.save);
ok(r.ok && !JSON.stringify(r).includes(adultDob), 'dob not echoed to owner');
const tokA = r.token;
r = await B.req('register', { username: un('alice'), password: 'another pass', display: 'Bob', dob: adultDob });
ok(!r.ok && /đã có người/.test(r.err), 'duplicate username refused', r);
r = await B.req('register', { username: un('bob'), password: 'bobs password', display: 'Bob', dob: adultDob });
ok(r.ok, 'register bob', r); const tokB = r.token; const idB = r.user.id;
r = await T.req('register', { username: un('teen'), password: 'teen password', display: 'Tí', dob: teenDob });
ok(r.ok && r.user.group === 'teen', 'register teen', r); const idT = r.user.id;
const idA = (await A.req('me')).user.id;

// ---------------- đăng nhập
const A2 = new Bot('alice2'); await A2.open(); await A2.req('hello', { proto: 1 });
r = await A2.req('login', { username: un('alice'), password: 'wrong password' });
ok(!r.ok && /Sai/.test(r.err), 'wrong password refused', r);
r = await A2.req('login', { username: 'nobody' + uniq, password: 'whatever12' });
ok(!r.ok && /Sai/.test(r.err), 'unknown user same message', r);
r = await A2.req('login', { username: un('alice'), password: 'correct horse 1' });
ok(r.ok && r.token && r.token !== tokA, 'login ok', r);
await sleep(200);
ok(A.last('kicked') || A.closed, 'old connection replaced on new login');
// đăng nhập lại bằng mã phiên cũ trên kết nối mới
const A3 = new Bot('alice3'); await A3.open();
r = await A3.req('hello', { proto: 1, token: tokA });
ok(r.ok && r.user && r.user.id === idA, 'session token resume', r);
r = await new Bot('x').open().then(() => null);
const X = new Bot('forge'); await X.open();
r = await X.req('hello', { proto: 1, token: 'forged-token-abc' });
ok(r.ok && r.user === null, 'forged token = guest');
r = await X.req('save', { save: { fur: 'black' } });
ok(!r.ok && /chưa đăng nhập/.test(r.err), 'guest cannot save', r);
const Al = A3; // alice từ đây dùng A3

// ---------------- lưu dữ liệu trên máy chủ
r = await Al.req('save', { save: { fur: 'lagoon', vol: 9, sens: -4, qual: 7, mutes: [1, 'x', 2.5], lang: 'en' } });
ok(r.ok && r.save.fur === 'lagoon' && r.save.vol === 1 && r.save.sens === 0.2 && r.save.qual === 1 && r.save.lang === 'en' && r.save.mutes.join() === '1', 'save clamps', r.save);
r = await Al.req('profile', { display: '   ' });
ok(!r.ok, 'empty display refused');
r = await Al.req('profile', { display: 'Alice fuck' });
ok(r.ok && r.user.display === 'Alice ****', 'display masked', r.user);

// ---------------- bạn bè
r = await Al.req('friend.add', { username: un('bob') });
ok(r.ok && r.list.some(f => f.id === idB && f.state === 'out'), 'friend request sent', r);
const fr = await B.next('friendReq'); ok(fr && fr.from === idA, 'bob got friend request', fr);
r = await B.req('friend.accept', { id: idA });
ok(r.ok && r.list.some(f => f.id === idA && f.state === 'ok' && f.online), 'friend accepted', r);
ok(!JSON.stringify(r).includes(adultDob), 'friend list has no dob');
r = await Al.req('dm', { to: idB, text: 'chào   bạn\u0000' });
ok(r.ok, 'dm friend', r);
const dm = await B.next('dm'); ok(dm && dm.text === 'chào bạn' && dm.from === idA, 'dm received clean', dm);
r = await Al.req('dm', { to: idT, text: 'hi' });
ok(!r.ok && /bạn bè/.test(r.err), 'dm non-friend refused', r);
r = await Al.req('dm', { to: idB, text: 'x'.repeat(1000) }); await B.next('dm');
let d2 = B.inbox.length; void d2;
// chat nhanh liên tục bị chặn
let refused = 0; for (let i = 0; i < 12; i++) { const x = await Al.req('dm', { to: idB, text: 'spam ' + i }); if (!x.ok) refused++; }
ok(refused >= 5, 'dm rate limited', refused);

// ---------------- phòng, chat, tuổi
r = await Al.req('room.create');
ok(r.ok && /^[A-Z0-9]{5}$/.test(r.code), 'private room created', r); const code = r.code;
r = await B.req('room.join', { code }); ok(r.ok, 'bob joins room', r);
r = await T.req('room.join', { code }); ok(r.ok, 'teen joins room', r);
await sleep(300);
const roomMsg = T.last('room'); ok(roomMsg && roomMsg.players.length === 3 && roomMsg.host === idA, 'room info', roomMsg);
ok(!T.raw.some(s => s.includes(adultDob) || s.includes(teenDob)), 'no dob in any message to teen');
for (const b of [Al, B, T]) b.inbox.length = 0;
await sleep(1300);
r = await Al.req('chat', { text: 'xin chào cả phòng' }); ok(r.ok, 'adult room chat', r);
await sleep(300);
ok(B.inbox.some(m => m.t === 'chat' && m.text === 'xin chào cả phòng'), 'adult sees adult chat');
ok(!T.inbox.some(m => m.t === 'chat' && m.text === 'xin chào cả phòng'), 'teen does not see stranger free text');
r = await T.req('chat', { text: 'hello' }); ok(!r.ok && /18 tuổi/.test(r.err), 'teen free text refused', r);
r = await T.req('chat', { quick: 0 }); ok(r.ok, 'teen quick chat', r);
await sleep(300); ok(Al.inbox.some(m => m.t === 'chat' && m.quick && m.from === idT), 'adult sees teen quick chat');
r = await B.req('room.start'); ok(!r.ok && /chủ phòng/.test(r.err), 'non-host cannot start', r);
r = await B.req('room.vote', { mode: 'hack' }); ok(!r.ok, 'bad vote refused');
r = await B.req('room.vote', { mode: 'thoat' }); ok(r.ok, 'vote ok');

// ---------------- voice
for (const b of [Al, B, T]) b.bins.length = 0;
const frame = Buffer.alloc(321); frame[0] = 1; for (let i = 1; i < frame.length; i++) frame[i] = (i * 7) & 255;
Al.ws.send(frame); await sleep(300);
ok(B.bins.length === 1 && B.bins[0].readUInt32LE(1) === idA && B.bins[0].length === 325, 'bob hears alice', B.bins.length);
ok(T.bins.length === 0, 'teen gets no voice');
T.ws.send(frame); await sleep(200);
ok(Al.bins.length === 0, 'teen cannot send voice');
const big = Buffer.alloc(5000); big[0] = 1; Al.ws.send(big); await sleep(200);
ok(B.bins.length === 1, 'oversize voice dropped');
// tắt tiếng (lưu trên máy chủ) rồi chặn
r = await B.req('save', { save: { mutes: [idA] } }); ok(r.ok, 'bob mutes alice');
Al.ws.send(frame); await sleep(250); ok(B.bins.length === 1, 'muted voice not delivered');
r = await B.req('save', { save: { mutes: [] } });
Al.ws.send(frame); await sleep(250); ok(B.bins.length === 2, 'unmuted voice delivered');

// ---------------- báo cáo
r = await B.req('report', { id: idA, reason: 'chat', note: 'test report' }); ok(r.ok, 'report saved', r);
r = await B.req('report', { id: idA, reason: 'nope' }); ok(!r.ok, 'report bad reason refused');

// ---------------- ảnh đại diện
const png = Buffer.from('89504e470d0a1a0a0000000d49484452000000010000000108060000001f15c4890000000d4944415478da63f8ffffff7f0009fb03fd2a86e38a0000000049454e44ae426082', 'hex');
let hr = await fetch(BASE + '/avatar', { method: 'POST', headers: { Authorization: 'Bearer ' + tokB, 'Content-Type': 'image/png' }, body: png });
ok(hr.status === 200, 'avatar upload', hr.status);
hr = await fetch(BASE + '/avatar/' + idB); ok(hr.status === 200 && hr.headers.get('content-type') === 'image/png', 'avatar get');
hr = await fetch(BASE + '/avatar', { method: 'POST', headers: { Authorization: 'Bearer ' + tokB }, body: Buffer.from('<svg onload=alert(1)>') });
ok(hr.status === 415, 'non-image avatar refused', hr.status);
hr = await fetch(BASE + '/avatar', { method: 'POST', headers: { Authorization: 'Bearer ' + tokB }, body: Buffer.alloc(300 * 1024) }).catch(() => ({ status: 'closed' }));
ok(hr.status !== 200, 'oversize avatar refused', hr.status);
hr = await fetch(BASE + '/avatar', { method: 'POST', headers: { Authorization: 'Bearer nope' }, body: png });
ok(hr.status === 401, 'avatar needs login', hr.status);

// ---------------- chặn
r = await B.req('block', { id: idA }); ok(r.ok && r.blocks.some(b => b.id === idA), 'bob blocks alice');
r = await Al.req('dm', { to: idB, text: 'still there?' }); ok(!r.ok, 'blocked dm refused');
B.bins.length = 0; Al.ws.send(frame); await sleep(250); ok(B.bins.length === 0, 'blocked voice not delivered');
B.inbox.length = 0; await sleep(1300); await Al.req('chat', { text: 'are you blocked' }); await sleep(250);
ok(!B.inbox.some(m => m.t === 'chat' && m.text === 'are you blocked'), 'blocked chat not delivered');
r = await B.req('unblock', { id: idA }); ok(r.ok, 'unblock');

// ---------------- ván chơi
T.inbox.length = 0; Al.inbox.length = 0; B.inbox.length = 0;
r = await Al.req('room.start'); ok(r.ok, 'host starts', r);
const inits = await Promise.all([Al, B, T].map(b => b.next('init', 6000)));
ok(inits.every(i => i && i.me >= 0 && i.chars.length === 10), 'all got init', inits.map(i => i && i.me));
const mon = inits.filter(i => i.chars[0].uid && i.me === 0).length;
ok(mon === 1, 'exactly one human monster', inits.map(i => i.me));
ok(inits.every(i => (i.me === 0) === (i.door >= 0) || i.mode !== 'song'), 'door only to monster');
const snaps = async (b, ms) => { b.inbox = b.inbox.filter(m => m.t !== 's'); await sleep(ms); return b.inbox.filter(m => m.t === 's'); };
// người lái thử phải là khỉ: quái bị giữ ở chỗ cũ trong 7 giây đầu nên không đi được
const di = inits.findIndex(i => i.me !== 0), D = [Al, B, T][di];
let s1 = await snaps(D, 1000);
ok(s1.length >= 15 && s1.length <= 25, 'snapshot rate ~20/s', s1.length);
// gian lận: nhập số vô lý, phím đi dài 1000, góc NaN, mã gửi 'face' và 'pos' tự chế
const iB = inits[di].me; const before = s1[s1.length - 1].c.find(c => c[0] === iB);
const t0 = Date.now(); let maxSp = 0, prev = null;
const cheatIn = { t: 'in', x: 1000, z: 0, ly: NaN, lp: 1e9, sp: 1, face: 3, pos: [999, 0, 999], vel: [500, 0, 0], kf: 7 };
const moveLoop = setInterval(() => D.send(cheatIn), 33);
for (let k = 0; k < 4; k++) {
  const ss = await snaps(D, 1000);
  for (const s of ss) { const c = s.c.find(x => x[0] === iB); if (c.length > 2 && prev) { const dt = s.gt - prev.gt; if (dt > 0) maxSp = Math.max(maxSp, Math.hypot(c[2] - prev.c[2], c[4] - prev.c[4]) / dt); } if (c.length > 2) prev = { gt: s.gt, c }; }
}
clearInterval(moveLoop);
const after = prev && prev.c;
ok(after && before && Math.hypot(after[2] - before[2], after[4] - before[4]) > 3, 'inputs move the character', [before && before.slice(2, 5), after && after.slice(2, 5)]);
ok(maxSp < 26, 'speed stays within game limits (m/s)', maxSp.toFixed(1));
ok(after && Math.abs(after[2]) < 200 && Math.abs(after[4]) < 200, 'position not taken from client', after && after.slice(2, 5));
void t0;
// tràn phím: 600 tin trong chớp mắt -> phần lớn bị bỏ, không làm sập máy chủ
const flood = new Bot('flood'); await flood.open(); await flood.req('hello', { proto: 1, token: tokB });
await sleep(200);
for (let i = 0; i < 600; i++) flood.send({ t: 'in', x: 0, z: 1, j: 1 });
await sleep(800);
const health = await (await fetch(BASE + '/health')).json(); ok(health.ok, 'server alive after flood');
await sleep(300);
ok(flood.closed === 4008 || flood.inbox.some(m => m.t === 'kicked'), 'flooder kicked', flood.closed);
// bob đã bị thay kết nối bởi flood rồi bị đá: nhân vật chuyển cho máy; bob vào lại thì lấy lại
const B2 = new Bot('bob2'); await B2.open(); r = await B2.req('hello', { proto: 1, token: tokB });
ok(r.ok && r.user, 'bob reconnects');
const reinit = await B2.next('init', 3000); ok(reinit && reinit.me === inits[1].me, 'bob gets his character back', reinit && reinit.me);
// quái chỉ nhận vị trí khỉ trong tầm nhìn
const monBot = [Al, B2, T].find(b => (b === B2 ? reinit : inits[[Al, B, T].indexOf(b)]).me === 0);
if (monBot) {
  const ss = await snaps(monBot, 1500);
  const hidden = ss.reduce((n, s) => n + s.c.filter(c => c[1] & 128).length, 0);
  console.log('  monster view: hidden monkey entries in 1.5 s =', hidden, '(depends on spawn and bell)');
}
// tin không hợp lệ
X.ws.send('not json'); X.ws.send(JSON.stringify({ t: 'nope' })); X.ws.send(JSON.stringify([1, 2]));
await sleep(200); ok((await (await fetch(BASE + '/health')).json()).ok, 'server alive after junk');

// ---------------- tổng kết
for (const b of [Al, B2, T, X, A2]) try { b.ws.close(); } catch (e) { }
console.log(fails ? `BOTS: ${fails} FAIL, ${passes} pass` : `BOTS OK (${passes} checks)`);
process.exit(fails ? 1 : 0);
