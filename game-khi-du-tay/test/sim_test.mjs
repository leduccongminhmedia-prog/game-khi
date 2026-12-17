// Thử luật chơi không cần màn hình: chạy nhiều ván toàn bot, kiểm tra lỗi, kẹt, chồng nhau, kết quả.
import * as THREE from 'three';
import { buildPlaceholder, makeCollider } from '../src/world.js';
import { buildBackrooms } from '../src/backrooms.js';
import { buildLevel0 } from '../src/level0.js';
import { buildNav, nearest, AGENT, reachSet } from '../src/nav.js';
import { setupWorld, createGame } from '../src/game.js';

const t0 = Date.now();
const src = process.env.MAP === 'old' ? buildPlaceholder() : process.env.MAP === 'br' ? buildBackrooms() : buildLevel0();
const col = makeCollider(src);
const nav = buildNav(col.bvh, src.bounds, 0.5, src.climbMax ?? Infinity);
console.log('nav nodes', nav.N, 'ok', nav.ok.reduce((a, b) => a + b, 0), 'build ms', Date.now() - t0);
const world = setupWorld(src, col, nav);
// kiểm tra khỉ đến được trạm và lối ra, quái đến được chỗ khỉ
const mk = nearest(nav, src.markers.monkey[0].clone().setY(0.5));
const rM = reachSet(nav, mk, AGENT.monkey), rQ = reachSet(nav, nearest(nav, src.markers.monster[0].clone().setY(0.5)), AGENT.monster);
let cM = 0, cQ = 0, hiSafe = 0; for (let k = 0; k < nav.N; k++) { cM += rM[k]; cQ += rQ[k]; if (rM[k] && !rQ[k] && nav.nodes.y[k] > 1.5) hiSafe++; }
console.log('monkey reach', cM, 'monster reach', cQ, 'high safe spots', hiSafe);
for (const t of src.markers.task.concat(src.markers.exit.map(e => e.p.clone().addScaledVector(e.out, -1.5)))) { const k = nearest(nav, t.clone().setY(t.y + 0.4), 3); console.log('task', t.toArray().map(v => v.toFixed(1)).join(','), 'monkey', !!rM[k], 'monster', !!rQ[k]); }

const modes = (process.argv[2] || 'song,nhiem,thoat').split(',');
const diffs = (process.argv[3] || 'de,vua,kho').split(',');
let problems = 0;
for (const mode of modes) for (const diff of diffs) for (const role of ['monkey', 'monster']) {
  const G = createGame(world, { mode, diff, role, players: 10, allBots: true });
  const dt = 1 / 60; let shreds = 0, banks = 0, stuck = new Map(), maxOverlap = 0, overlapFrames = 0, nan = 0, fell = 0, grabs = 0, shots = 0, hits = 0, frees = 0, roars = 0, lunges = 0, climbF = 0, dashes = 0, peels = 0, slips = 0;
  const lastP = new Map(); let stuckCount = 0;
  const tStart = Date.now();
  let frame = 0;
  while (!G.over && frame < 60 * 300) {
    G.step(dt); frame++;
    for (const e of G.ev) { if (e.t === 'sfx') { if (e.n === 'grab') grabs++; if (e.n === 'roar') roars++; if (e.n === 'lunge') lunges++; } if (e.t === 'shot') { shots++; if (e.hit) hits++; } if (e.t === 'armlost') frees++; if (e.t === 'dash') dashes++; if (e.t === 'peel') peels++; if (e.t === 'slip') slips++; if (e.t === 'shred') shreds++; if (e.t === 'sfx' && e.n === 'bank') banks++; }
    G.ev.length = 0;
    const live = G.chars.filter(c => c.alive && !c.escaped && !c.grabbedBy);
    for (const c of live) {
      if (!isFinite(c.pos.x + c.pos.y + c.pos.z)) nan++;
      if (c.pos.y < -2) fell++;
      if (c.kind === 'monster' && c.climbing) climbF++;
    }
    if (frame % 30 === 0) {
      for (let i = 0; i < live.length; i++) for (let j = i + 1; j < live.length; j++) {
        const a = live[i], b = live[j]; if (a.holding === b || b.holding === a) continue;
        const d = Math.hypot(a.pos.x - b.pos.x, a.pos.z - b.pos.z), R = a.r + b.r;
        if (d < R * 0.7 && Math.abs(a.pos.y - b.pos.y) < 1) { overlapFrames++; maxOverlap = Math.max(maxOverlap, R - d); }
      }
    }
    if (frame % 300 === 0) { // 5 giây
      for (const c of live) {
        const lp = lastP.get(c.id);
        if (lp && lp.distanceTo(c.pos) < 0.4 && c.bot && !(c.kind === 'monster' && G.releaseT > 0) && c.stunT <= 0 && c.ai.mode !== 'idle' && c.ai.mode !== 'task' && c.ai.mode !== 'shoot') { stuckCount++; const s = stuck.get(c.name) || 0; stuck.set(c.name, s + 1); }
        lastP.set(c.id, c.pos.clone());
      }
    }
  }
  const ms = Date.now() - tStart;
  const out = G.over || { win: 'none', why: 'timeout' };
  const alive = G.chars.filter(c => c.kind === 'monkey' && c.alive && !c.escaped).length;
  const tasks = G.tasks.map(t => t.prog.toFixed(2)).join('/');
  console.log(`${mode}/${diff}/${role}: ${out.win} "${out.why}" t=${G.t.toFixed(0)}s alive=${alive} esc=${G.escaped} grabs=${grabs} shreds=${shreds} banks=${banks} shots=${shots}/${hits} roars=${roars} lunges=${lunges} dash=${dashes} peel=${peels} slip=${slips} monsterClimbS=${(climbF / 60).toFixed(0)} tasks=${tasks} overlapChecks=${overlapFrames} maxOv=${maxOverlap.toFixed(2)} nan=${nan} fell=${fell} stuck5s=${stuckCount} ${[...stuck].map(([n, v]) => n + ':' + v).join(' ')} simMs=${ms}`);
  if (nan || fell || out.win === 'none') problems++;
}
console.log(problems ? 'PROBLEMS ' + problems : 'ALL OK');
