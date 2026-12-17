// Thử nhanh vòng 7: bám tường rồi nhảy theo hướng nhìn, và khỉ con nhảy lộn qua đầu quái.
import * as THREE from 'three';
import { makeCollider } from '../src/world.js';
import { buildLevel0 } from '../src/level0.js';
import { buildNav } from '../src/nav.js';
import { setupWorld, createGame } from '../src/game.js';
import { rayHit } from '../src/phys.js';

const src = buildLevel0(), col = makeCollider(src), nav = buildNav(col.bvh, src.bounds, 0.5, src.climbMax ?? Infinity);
const world = setupWorld(src, col, nav);
let bad = 0;
const dt = 1 / 60;
function clearInp(I) { Object.assign(I, { x: 0, z: 0, jump: false, sprint: false, kf: 0, ks: 0 }); }
function freeze(G, keep) { for (const c of G.chars) if (c !== keep) { c.alive = c === keep || c.kind === 'monster' ? c.alive : false; } }
for (const role of ['monkey', 'monster']) {
  // tìm chỗ có tường trước mặt 1.2 m và trống phía sau lưng ít nhất 8 m
  let got = null;
  for (let t = 0; t < 400 && !got; t++) {
    const x = (Math.random() - 0.5) * 80, z = (Math.random() - 0.5) * 120, a = Math.random() * Math.PI * 2;
    const o = new THREE.Vector3(x, 0.6, z), d = new THREE.Vector3(Math.sin(a), 0, Math.cos(a));
    const down = rayHit(world, new THREE.Vector3(x, 3, z), new THREE.Vector3(0, -1, 0), 5);
    if (Math.abs(3 - down) > 0.05) continue;
    const f = rayHit(world, o, d, 6), b = rayHit(world, o, d.clone().negate(), 30);
    if (f > 1.5 && f < 3 && b > 10 && b < 25) got = { x, z, a, f, b };
  }
  if (!got) { console.log('no spot'); bad++; continue; }
  const G = createGame(world, { mode: 'song', diff: 'vua', role, players: 2, allBots: false });
  const p = G.player; G.releaseT = 0; for (const c of G.chars) if (c !== p && role === 'monkey') { c.alive = false; c.pos.set(999, -50, 999); }
  p.pos.set(got.x, 0.05, got.z); p.vel.set(0, 0, 0);
  const fx = Math.sin(got.a), fz = Math.cos(got.a);
  let climbed = false;
  for (let i = 0; i < 180; i++) { clearInp(p.inp); p.inp.x = fx; p.inp.z = fz; p.inp.kf = 1; p.inp.lookYaw = got.a; p.inp.lookP = 0; G.step(dt); G.ev.length = 0; if (p.climbing && p.pos.y > 1.2) { climbed = true; break; } }
  // thả phím: vẫn bám
  for (let i = 0; i < 30; i++) { clearInp(p.inp); p.inp.lookYaw = got.a + Math.PI; G.step(dt); G.ev.length = 0; }
  const hang = p.climbing;
  const y0 = p.pos.clone();
  clearInp(p.inp); p.inp.jump = true; p.inp.lookYaw = got.a + Math.PI; p.inp.lookP = 0.15; G.step(dt); G.ev.length = 0;
  let maxD = 0, grip = false;
  for (let i = 0; i < 240; i++) { clearInp(p.inp); p.inp.lookYaw = got.a + Math.PI; G.step(dt); G.ev.length = 0; maxD = Math.max(maxD, Math.hypot(p.pos.x - y0.x, p.pos.z - y0.z)); if (p.climbing && i > 10) { grip = true; break; } if (p.ground && i > 10) break; }
  console.log(role, 'climbed', climbed, 'hang', hang, 'leap dist', maxD.toFixed(1), 'back space', got.b.toFixed(1), 'grip next wall', grip);
  if (!climbed || !hang || maxD < Math.min(8, got.b - 2)) bad++;
}
// nhảy qua đầu quái
{
  const G = createGame(world, { mode: 'song', diff: 'vua', role: 'monkey', players: 2, allBots: false });
  const p = G.player, m = G.chars.find(c => c.kind === 'monster');
  for (const c of G.chars) if (c !== p && c !== m) { c.alive = false; c.pos.set(999, -50, 999); }
  // tìm hành lang trống 14 m
  let got = null;
  for (let t = 0; t < 600 && !got; t++) {
    const x = (Math.random() - 0.5) * 80, z = (Math.random() - 0.5) * 120, a = Math.random() * Math.PI * 2;
    const d = new THREE.Vector3(Math.sin(a), 0, Math.cos(a));
    if (Math.abs(3 - rayHit(world, new THREE.Vector3(x, 3, z), new THREE.Vector3(0, -1, 0), 5)) > 0.05) continue;
    if (rayHit(world, new THREE.Vector3(x, 0.5, z), d, 16) > 15 && rayHit(world, new THREE.Vector3(x, 3.5, z), d, 16) > 15) got = { x, z, a, d };
  }
  p.pos.set(got.x, 0.05, got.z); m.pos.set(got.x + got.d.x * 2.6, 0.05, got.z + got.d.z * 2.6); m.stunT = 4; m.stunImm = 0;
  let over = false, grabbed = false;
  for (let i = 0; i < 150; i++) {
    clearInp(p.inp); p.inp.x = got.d.x; p.inp.z = got.d.z; p.inp.kf = 1; if (i === 5) p.inp.jump = true;
    G.step(dt); G.ev.length = 0; m.pos.set(got.x + got.d.x * 2.6, m.pos.y, got.z + got.d.z * 2.6);
    if (p.grabbedBy) grabbed = true;
    const along = (p.pos.x - got.x) * got.d.x + (p.pos.z - got.z) * got.d.z;
    if (along > 4.2 && p.ground) { over = true; break; }
  }
  console.log('vault over monster', over, 'grabbed', grabbed);
  if (!over || grabbed) bad++;
}
console.log(bad ? 'LEAP FAIL ' + bad : 'LEAP OK');
