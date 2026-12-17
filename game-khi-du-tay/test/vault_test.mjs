// Thử khỉ chạy thẳng vào chồng thùng gỗ: phải tự phốc lên nóc, không phải leo chậm.
import { makeCollider } from '../src/world.js';
import { buildLevel0 } from '../src/level0.js';
import { buildNav } from '../src/nav.js';
import { setupWorld, createGame } from '../src/game.js';
const src = buildLevel0(), col = makeCollider(src), nav = buildNav(col.bvh, src.bounds, 0.5, src.climbMax);
const world = setupWorld(src, col, nav);
let bad = 0;
function run(kind, x0, z0, dx, secs, sprint) {
  const G = createGame(world, { mode: 'song', diff: 'vua', role: kind, players: 2, allBots: false });
  const P = G.player; P.pos.set(x0, 0.05, z0); P.vel.set(0, 0, 0);
  for (const c of G.chars) if (c !== P) c.pos.set(-40, 0.05, 60);
  G.releaseT = 0; let maxY = 0, climbF = 0, tTop = -1; const top = 1.85;
  for (let f = 0; f < secs * 60; f++) {
    Object.assign(P.inp, { x: dx, z: 0, sprint, jump: false });
    G.step(1 / 60); G.ev.length = 0;
    maxY = Math.max(maxY, P.pos.y); if (P.climbing) climbF++;
    if (tTop < 0 && P.pos.y > top) tTop = f / 60;
  }
  const ok = tTop > 0 && tTop < 1.6 && climbF < 12;
  if (!ok) bad++;
  console.log(kind, sprint ? 'chạy' : 'đi', 'maxY', maxY.toFixed(2), 'lên nóc lúc', tTop.toFixed(2) + 's', 'leo', (climbF / 60).toFixed(2) + 's', ok ? 'OK' : 'CHẬM');
}
// chồng thùng ở (14,-43): thùng 1.4 cao 1.1, trên có thùng cao tới 2.0
for (const k of ['monkey', 'monster']) for (const s of [false, true]) run(k, 10.5, -43, 1, 3, s);
console.log(bad ? 'FAIL ' + bad : 'VAULT OK');
