import { makeCollider } from '../src/world.js';
import { buildBackrooms } from '../src/backrooms.js';
import { buildNav } from '../src/nav.js';
import { setupWorld, createGame } from '../src/game.js';
const src = buildBackrooms(); const col = makeCollider(src);
const nav = buildNav(col.bvh, src.bounds, 0.5, src.climbMax ?? Infinity);
const world = setupWorld(src, col, nav);
const G = createGame(world, { mode: 'song', diff: 'vua', role: 'monster', players: 6 });
const me = G.player; G.releaseT = 0;
const cub = G.chars.find(c => c.kind === 'monkey');
for (let i = 0; i < 30; i++) G.step(1 / 60);
cub.pos.copy(me.pos); cub.pos.x += Math.sin(me.yaw) * 1.6; cub.pos.z += Math.cos(me.yaw) * 1.6; cub.vel.set(0, 0, 0);
cub.ai.t = 99;
let ev = [];
console.log('me', me.kind, me.bot, me.slashCd, me.holding, me.stunT, me.ripT, G.releaseT); me.inp.slash = true; G.step(1 / 60); console.log('after', me.slashT, me.slashPend);
for (let i = 0; i < 40; i++) { G.step(1 / 60); ev.push(...G.ev.map(e => e.t + (e.n ? ':' + e.n : ''))); G.ev.length = 0; }
console.log('slashT', me.slashT, 'cub alive', cub.alive, 'events', [...new Set(ev)].join(' '));
// tóm rồi bắn: khỉ không thoát
const G2 = createGame(world, { mode: 'song', diff: 'vua', role: 'monkey', players: 6 });
const m2 = G2.chars.find(c => c.kind === 'monster'), p2 = G2.player; G2.releaseT = 0;
for (let i = 0; i < 10; i++) G2.step(1/60);
console.log('player kind', p2.kind, 'grab test monster near', !!m2);
