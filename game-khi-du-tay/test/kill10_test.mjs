// Thử vòng 10: đang cầm khỉ thì chuột phải đổi 1 tay / 2 tay, chuột trái giết (bóp nát, đập, ném, xé đôi), G nhổ tay rồi vứt tay.
import { makeCollider } from '../src/world.js';
import { buildLevel0 } from '../src/level0.js';
import { buildNav } from '../src/nav.js';
import { setupWorld, createGame, KILL } from '../src/game.js';
import { packChar, unpackChar, F } from '../src/net/proto.js';

const src = buildLevel0(), col = makeCollider(src), nav = buildNav(col.bvh, src.bounds, 0.5, src.climbMax ?? Infinity);
const world = setupWorld(src, col, nav);
const dt = 1 / 60;
let bad = 0;
const ok = (cond, msg) => { console.log((cond ? 'OK   ' : 'SAI  ') + msg); if (!cond) bad++; };
function clear(I) { Object.assign(I, { x: 0, z: 0, jump: false, sprint: false, kf: 0, ks: 0, grab: false, slash: false, drop: false }); }
// ván mới: người chơi là quái, đang cầm sẵn một khỉ con
function setup(lookP = 0) {
  const G = createGame(world, { mode: 'song', diff: 'vua', role: 'monster', players: 4, allBots: false });
  G.releaseT = 0;
  const p = G.player, cubs = G.chars.filter(c => c.kind === 'monkey');
  const m = cubs[0];
  for (const c of cubs.slice(1)) c.pos.set(c.pos.x, c.pos.y, c.pos.z); // các khỉ khác vẫn sống để ván không kết thúc
  p.holding = m; m.grabbedBy = p; p.attackCd = 0; m.health = 100;
  for (const c of G.chars) if (c.bot) c.bot = true;
  clear(p.inp); p.inp.lookP = lookP; p.inp.lookYaw = p.yaw;
  return { G, p, m };
}
function run(G, p, secs, each) { const ev = []; for (let i = 0; i < secs * 60; i++) { if (each) each(i); G.step(dt); ev.push(...G.ev); G.ev.length = 0; clear(p.inp); } return ev; }

{ // đổi tay
  const { G, p } = setup();
  p.inp.grab = true; run(G, p, 0.05);
  ok(p.hand2 === true, 'chuột phải lần 1: cầm 2 tay');
  const a = packChar(p), u = unpackChar(a);
  ok(!!(u.flags & F.hand2), 'ảnh chụp mạng có cờ cầm 2 tay');
  p.inp.grab = true; run(G, p, 0.05);
  ok(p.hand2 === false && !!p.holding, 'chuột phải lần 2: về 1 tay, vẫn cầm');
}
for (const [name, lp, k, evn] of [['bóp nát', 0.6, KILL.crush, 'crush'], ['đập xuống đất', -0.8, KILL.slam, 'slam']]) {
  const { G, p, m } = setup(lp);
  p.inp.slash = true; G.step(dt); G.ev.length = 0;
  ok(p.killK === k, name + ': bắt đầu đòn đúng kiểu (' + p.killK + ')');
  const u = unpackChar(packChar(p)); ok(u.killK === k, name + ': ảnh chụp mạng gửi kiểu đòn');
  const ev = run(G, p, 1, () => { p.inp.lookP = lp; });
  ok(!m.alive && ev.some(e => e.t === evn), name + ': khỉ chết, có sự kiện ' + evn);
  ok(!p.holding && !p.killK, name + ': tay quái trống lại');
}
{ // ném vào tường
  const { G, p, m } = setup(0);
  p.inp.slash = true;
  let thrownSeen = false, endedEarly = false;
  const ev = run(G, p, 3.5, () => { p.inp.lookP = 0; if (m.thrown) thrownSeen = true; if (G.over && m.alive) endedEarly = true; });
  ok(ev.some(e => e.t === 'throw') && thrownSeen, 'ném: khỉ bay ra khỏi tay');
  const sp = ev.find(e => e.t === 'splat');
  ok(!m.alive && !!sp && !m.thrown, 'ném: đập nát (sự kiện splat), hết bay');
  ok(!endedEarly, 'ném: ván không kết thúc trước khi khỉ đập');
  if (sp) console.log('     bay xa ' + Math.hypot(sp.p.x - p.pos.x, sp.p.z - p.pos.z).toFixed(1) + ' m');
}
{ // xé đôi bằng 2 tay
  const { G, p, m } = setup(0);
  p.inp.grab = true; run(G, p, 0.05);
  p.inp.slash = true; const ev = run(G, p, 1.2);
  ok(!m.alive && ev.some(e => e.t === 'kill'), 'cầm 2 tay + chuột trái: xé đôi');
}
{ // nhổ tay, cầm tay, vứt tay
  const { G, p, m } = setup(0);
  p.inp.drop = true; let ev = run(G, p, 0.05);
  ok(m.arms === 1 && p.limb === m.id + 1 && ev.some(e => e.t === 'limb' && e.side === 'L'), 'G: nhổ tay trái, quái cầm tay');
  ok(unpackChar(packChar(p)).limb === m.id + 1, 'ảnh chụp mạng gửi cánh tay đang cầm');
  p.inp.drop = true; ev = run(G, p, 0.05);
  ok(m.arms === 1, 'G bấm liền: chưa nhổ tiếp (chờ 0.7 s)');
  run(G, p, 0.8);
  p.inp.drop = true; ev = run(G, p, 0.05);
  ok(m.arms === 0 && ev.some(e => e.t === 'limb' && e.side === 'R'), 'G lần 2: nhổ nốt tay phải');
  run(G, p, 0.8); p.inp.drop = true; ev = run(G, p, 0.05);
  ok(m.arms === 0 && m.alive && !!p.holding, 'G lần 3: hết tay, khỉ vẫn sống và vẫn bị cầm');
  ok(unpackChar(packChar(m)).armsLost === 2, 'ảnh chụp mạng gửi số tay mất');
  // giết bằng đòn thường khi đang cầm tay khỉ rồi vứt tay
  p.attackCd = 0; p.inp.slash = true; run(G, p, 1.2);
  ok(!m.alive && !p.holding, 'cầm tay khỉ vẫn giết được');
  p.inp.drop = true; ev = run(G, p, 0.05);
  ok(p.limb === 0 && ev.some(e => e.t === 'limbDrop'), 'G khi tay trống: vứt cánh tay xuống');
}
{ // bot quái cũng dùng đủ đòn
  const seen = new Set(); let rips = 0;
  for (let r = 0; r < 12; r++) {
    const G = createGame(world, { mode: 'song', diff: 'kho', role: 'monkey', players: 4, allBots: true });
    const mon = G.chars.find(c => c.kind === 'monster');
    for (let i = 0; i < 60 * 70 && !G.over; i++) { G.step(dt); for (const e of G.ev) { if (['kill', 'crush', 'slam', 'splat'].includes(e.t)) seen.add(e.t); if (e.t === 'limb') rips++; } G.ev.length = 0; }
    void mon;
  }
  console.log('     bot dùng: ' + [...seen].join(', ') + ', nhổ tay ' + rips + ' lần');
  ok(seen.size >= 3, 'bot quái dùng ít nhất 3 kiểu giết');
}
console.log(bad ? 'KILL10 FAIL ' + bad : 'KILL10 OK');
process.exit(bad ? 1 : 0);
