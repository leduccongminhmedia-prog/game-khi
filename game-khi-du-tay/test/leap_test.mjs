// Thử nhanh vòng 7–8: bám tường rồi nhảy theo hướng nhìn (nhìn vào tường thì leo vọt lên), và khỉ con nhảy lộn qua đầu quái.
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
  for (let t = 0; t < 4000 && !got; t++) {
    const x = (Math.random() - 0.5) * 80, z = (Math.random() - 0.5) * 120, a = Math.random() * Math.PI * 2;
    const o = new THREE.Vector3(x, 0.6, z), d = new THREE.Vector3(Math.sin(a), 0, Math.cos(a));
    const down = rayHit(world, new THREE.Vector3(x, 3, z), new THREE.Vector3(0, -1, 0), 5);
    if (Math.abs(3 - down) > 0.05) continue;
    const f = rayHit(world, o, d, 6), b = rayHit(world, o, d.clone().negate(), 30);
    const f2 = rayHit(world, new THREE.Vector3(x, 2.6, z), d, 6);
    // tường phải vuông góc với hướng chạy (hai tia lệch sang hai bên cùng chạm một khoảng)
    const sx = -d.z * 0.5, sz = d.x * 0.5;
    const fl = rayHit(world, new THREE.Vector3(x + sx, 0.6, z + sz), d, 6), fr = rayHit(world, new THREE.Vector3(x - sx, 0.6, z - sz), d, 6);
    if (f > 1.5 && f < 3 && Math.abs(f2 - f) < 0.2 && Math.abs(fl - f) < 0.12 && Math.abs(fr - f) < 0.12 && b > 10 && b < 25) got = { x, z, a, f, b };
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
  // nhìn thẳng vào tường mà bấm nhảy: phải leo vọt lên, không văng ra sau
  const yb = p.pos.y, xb = p.pos.clone();
  clearInp(p.inp); p.inp.jump = true; p.inp.lookYaw = got.a; p.inp.kf = 0; G.step(dt); G.ev.length = 0;
  let rise = 0, back = 0;
  for (let i = 0; i < 15; i++) { clearInp(p.inp); p.inp.lookYaw = got.a; G.step(dt); G.ev.length = 0; rise = Math.max(rise, p.pos.y - yb); back = Math.max(back, Math.hypot(p.pos.x - xb.x, p.pos.z - xb.z)); }
  const boostOK = rise > 1.6 && back < 1.5;
  // vòng 9: bấm nhảy liên tục cho tới mép trên: qua mép không được vọt quá cao
  let my = -1, ym = 0;
  for (let i = 0; i < 400; i++) { clearInp(p.inp); p.inp.jump = i % 18 === 0; p.inp.lookYaw = got.a; p.inp.kf = 0.3; G.step(dt); G.ev.length = 0; if (my < 0 && p.mantleT > 0) { my = p.pos.y; ym = my; } if (my >= 0) { ym = Math.max(ym, p.pos.y); if (p.ground) break; } }
  const over = my >= 0 ? ym - my : 0;
  // tụt xuống lại để thử phóng
  p.pos.set(got.x, 0.05, got.z); p.vel.set(0, 0, 0); p.climbing = false; p.climbBoostT = 0; p.climbCd = 0;
  for (let i = 0; i < 20; i++) { clearInp(p.inp); p.inp.lookYaw = got.a; G.step(dt); G.ev.length = 0; }
  for (let i = 0; i < 180; i++) { clearInp(p.inp); p.inp.x = fx; p.inp.z = fz; p.inp.kf = 1; p.inp.lookYaw = got.a; G.step(dt); G.ev.length = 0; if (p.climbing && p.pos.y > 1.2) break; }
  for (let i = 0; i < 20; i++) { clearInp(p.inp); p.inp.lookYaw = got.a + Math.PI; G.step(dt); G.ev.length = 0; }
  const y0 = p.pos.clone();
  clearInp(p.inp); p.inp.jump = true; p.inp.lookYaw = got.a + Math.PI; p.inp.lookP = 0.15; G.step(dt); G.ev.length = 0;
  let maxD = 0, grip = false, d05 = 0;
  for (let i = 0; i < 240; i++) { clearInp(p.inp); p.inp.lookYaw = got.a + Math.PI; G.step(dt); G.ev.length = 0; maxD = Math.max(maxD, Math.hypot(p.pos.x - y0.x, p.pos.z - y0.z)); if (i === 29) d05 = maxD; if (p.climbing && i > 10) { grip = true; break; } if (p.ground && i > 10) break; }
  if (!d05) d05 = maxD;
  console.log(role, 'climbed', climbed, 'hang', hang, 'boost rise', rise.toFixed(1), 'over top', over.toFixed(2), 'back', back.toFixed(2), 'leap dist', maxD.toFixed(1), 'in 0.5s', d05.toFixed(1), 'back space', got.b.toFixed(1), 'grip next wall', grip);
  const why = [!climbed && 'climb', !hang && 'hang', !boostOK && 'boost', maxD < Math.min(8, got.b - 2) && 'dist', d05 < Math.min(8.5, got.b - 2) && 'speed', d05 > 13 && 'too fast', over > 1.3 && 'overshoot'].filter(Boolean);
  if (why.length) { bad++; console.log('  fail:', why.join(',')); }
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
