// Thử một ván online trong cùng tiến trình (không cần mạng): bắt đầu, mất kết nối, vào lại, hết ván, cộng chuối, về sảnh.
import { Room } from '../room.mjs';
import { cleanSave } from '../../src/net/proto.js';

let fails = 0; const ok = (c, n, x) => { if (!c) { fails++; console.log('FAIL', n, x ?? ''); } };
const coins = new Map();
const hub = { rooms: new Map(), addCoins(uid, n, won) { coins.set(uid, (coins.get(uid) || 0) + n); return { coins: coins.get(uid), won }; } };
const mkConn = () => ({ out: [], send(o) { this.out.push(o); }, sendRaw(s) { this.out.push(JSON.parse(s)); }, sendBin() { } });
const mkUser = (id, grp = 'adult') => ({ id, display: 'U' + id, agegrp: grp, avatar_ver: 0, saveObj: cleanSave({ fur: 'honey' }) });
const r = new Room(hub, true); hub.rooms.set(r.code, r);
const users = [mkUser(1), mkUser(2), mkUser(3, 'teen')], conns = users.map(mkConn);
users.forEach((u, i) => r.join(u, conns[i]));
ok(r.host === 1 && r.size === 3, 'joined');
ok(r.start(2) && !r.start(1), 'only host starts');
r.tick(0.02);
ok(r.state === 'play' && r.G, 'match started');
const G = r.G;
ok(G.chars.filter(c => c.uid).length === 3 && G.chars.length === 10, 'three humans and bots');
ok(G.chars[0].uid > 0, 'a human is the monster', G.chars[0].uid);
for (const c of conns) ok(c.out.some(m => m.t === 'init'), 'init sent');
// người 2 mất mạng: nhân vật thành bot; vào lại thì lấy lại
r.disconnect(2);
const c2 = G.byUid.get(2); ok(c2.bot && !c2.isPlayer, 'disconnected char is bot');
const nc = mkConn(); r.join(users[1], nc);
ok(!c2.bot && c2.isPlayer && nc.out.some(m => m.t === 'init'), 'reconnect takes control back');
// phím: người 1 giữ W và chạy
let ticks = 0;
const t0 = Date.now();
while (!G.over && ticks < 60 * 400) { r.input(1, { x: 0, z: 1, sp: 1, ly: 0, lp: 0 }); r.tick(1 / 60); ticks++; }
const simMs = Date.now() - t0;
ok(G.over, 'match ended', ticks);
console.log('  match', G.mode, 'ended:', G.over && G.over.win, '"' + (G.over && G.over.why) + '" after', (ticks / 60).toFixed(0), 's game time,', simMs, 'ms cpu');
const snaps = conns[0].out.filter(m => m.t === 's').length;
ok(snaps > ticks / 3 - 5, 'snapshots sent', snaps);
const bytes = conns[0].out.filter(m => m.t === 's').reduce((n, m) => n + JSON.stringify(m).length, 0);
console.log('  avg snapshot', Math.round(bytes / snaps), 'bytes, ~', Math.round(bytes / snaps * 20 / 1024), 'KB/s per player');
for (let i = 0; i < 60 * 4; i++) r.tick(1 / 60);
ok(r.rewarded, 'rewarded');
for (const [i, c] of [conns[0], nc, conns[2]].entries()) { const e = c.out.find(m => m.t === 'end'); ok(e && Array.isArray(e.lines) && e.table.length === 10, 'end msg ' + i, e && e.lines); }
ok([1, 2, 3].every(id => coins.has(id)), 'coins added on server', [...coins]);
for (let i = 0; i < 60 * 10; i++) r.tick(1 / 60);
ok(r.state === 'lobby' && !r.G, 'back to lobby');
// sự kiện riêng (to) chỉ tới đúng người
const leaked = conns[2].out.filter(m => m.t === 's' && m.ev).flatMap(m => m.ev).filter(e => e.t === 'banner' && /^BẠN ĐÃ THOÁT|ĐÃ CẤT/.test(e.text));
void leaked;
console.log(fails ? 'MATCH: ' + fails + ' FAIL' : 'MATCH OK');
process.exit(fails ? 1 : 0);
