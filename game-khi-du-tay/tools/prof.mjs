import { makeCollider } from '../src/world.js';
import { buildBackrooms } from '../src/backrooms.js';
import { buildNav } from '../src/nav.js';
import { setupWorld, createGame } from '../src/game.js';
const src = buildBackrooms(); const col = makeCollider(src);
const nav = buildNav(col.bvh, src.bounds, 0.5, src.climbMax ?? Infinity);
const world = setupWorld(src, col, nav);
for (const mode of ['song', 'nhiem']) {
  const G = createGame(world, { mode, diff: 'vua', role: 'monkey', players: 12, allBots: true });
  const t0 = performance.now(); let worst = 0, f = 0; const spikes = [];
  while (!G.over && f < 60 * 120) { const a = performance.now(); G.step(1 / 60); const d = performance.now() - a; if (d > 8) spikes.push(d); worst = Math.max(worst, d); G.ev.length = 0; f++; }
  console.log(mode, 'frames', f, 'avg ms', ((performance.now() - t0) / f).toFixed(3), 'worst', worst.toFixed(1), 'spikes>8ms', spikes.length);
}
