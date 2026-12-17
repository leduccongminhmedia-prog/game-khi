import { makeCollider } from '../src/world.js';
import { buildBackrooms } from '../src/backrooms.js';
import { buildNav } from '../src/nav.js';
import { setupWorld, createGame } from '../src/game.js';
const src = buildBackrooms(); const col = makeCollider(src);
const nav = buildNav(col.bvh, src.bounds, 0.5, src.climbMax ?? Infinity);
const world = setupWorld(src, col, nav);
const G = createGame(world, { mode: 'song', diff: 'vua', role: 'monkey', players: 4 });
const me = G.player; G.chars.forEach(c => { if (c !== me) { c.alive = false; } });
// hành lang hẹp: tường bao phía bắc z=-60 và một bức tường dựng thử? dùng ô xuất phát: đẩy vào tường bao tây
me.pos.set(-58.5, 0.1, -3); me.vel.set(0, 0, 0); me.yaw = -Math.PI / 2;
const log = [];
for (let f = 0; f < 240; f++) {
  me.inp.x = f < 120 ? -1 : 0; me.inp.z = 0; me.yaw = -Math.PI / 2; me.inp.aim = null;
  if (f === 120 || f === 200) me.inp.jump = true;
  G.step(1 / 60); G.ev.length = 0;
  if (f % 10 === 0 || f === 91) log.push(`${f}: p=${me.pos.toArray().map(v => v.toFixed(2)).join(',')} climb=${me.climbing} grip=${!!me.autoGrip} v=${Math.hypot(me.vel.x, me.vel.z).toFixed(1)}`);
}
console.log(log.join('\n'));
