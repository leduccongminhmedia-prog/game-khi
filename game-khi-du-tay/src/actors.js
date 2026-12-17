// Hình nhân vật: mẫu tạm dựng bằng khối (khỉ, quái dự phòng, khỉ nhiễm), hoặc model .glb của bạn.
// Quái mặc định là model Mặt Cười (smiler.glb): các khúc thân cứng có khớp, nên động tác (chạy, trèo tường,
// lao tới, tóm, cười rú, bị choáng) được tính bằng code bằng cách xoay các khớp, không cần hoạt ảnh sẵn.
import * as THREE from 'three';
import { clone as skClone } from 'three/examples/jsm/utils/SkeletonUtils.js';
import { lerp, clamp } from './util.js';

const std = (c, o = {}) => new THREE.MeshStandardMaterial(Object.assign({ color: c, roughness: 0.85, metalness: 0 }, o));
const Box = (w, h, d) => new THREE.BoxGeometry(w, h, d);
const Sph = (r, s = 14) => new THREE.SphereGeometry(r, s, Math.max(8, s * 0.7 | 0));
const Cyl = (a, b, h, s = 10) => new THREE.CylinderGeometry(a, b, h, s);
const Cap = (r, l, s = 8) => new THREE.CapsuleGeometry(r, l, 4, s);

function mesh(g, m, x = 0, y = 0, z = 0, parent) { const o = new THREE.Mesh(g, m); o.position.set(x, y, z); o.castShadow = true; o.receiveShadow = false; if (parent) parent.add(o); return o; }
function pivot(parent, x, y, z) { const g = new THREE.Group(); g.position.set(x, y, z); parent.add(g); return g; }

// ---------------- Khỉ (mẫu tạm): đầu tròn to, mặt sáng, tai to, tay dài chống xuống đất
export function makeMonkey(fur = 0x8a5a33, infected = false) {
  const root = new THREE.Group();
  const furM = std(infected ? 0x6f8f4a : fur), skin = std(infected ? 0xb9c98a : 0xe8c49c), dark = std(0x1d1714);
  const eyeM = infected ? new THREE.MeshBasicMaterial({ color: 0xff3020 }) : std(0xffffff, { roughness: 0.3 });
  const body = pivot(root, 0, 0.55, 0);
  const torso = mesh(Sph(0.36, 16), furM, 0, 0, 0, body); torso.scale.set(1, 1.05, 0.9);
  mesh(Sph(0.24, 12), skin, 0, -0.02, 0.2, body).scale.set(1, 1.1, 0.6); // bụng
  const head = pivot(body, 0, 0.42, 0.06);
  mesh(Sph(0.3, 16), furM, 0, 0, 0, head);
  const face = mesh(Sph(0.24, 14), skin, 0, -0.03, 0.14, head); face.scale.set(1.08, 0.9, 0.7);
  const snout = mesh(Sph(0.13, 12), skin, 0, -0.1, 0.27, head); snout.scale.set(1.3, 0.8, 0.8);
  for (const s of [-1, 1]) {
    mesh(Sph(0.06, 8), eyeM, s * 0.09, 0.05, 0.3, head);
    if (!infected) mesh(Sph(0.03, 6), dark, s * 0.09, 0.05, 0.355, head);
    const ear = mesh(Sph(0.11, 10), furM, s * 0.29, 0.04, 0, head); ear.scale.set(0.5, 1, 1);
    mesh(Sph(0.07, 8), skin, s * 0.31, 0.04, 0.02, head).scale.set(0.4, 1, 1);
  }
  mesh(Box(0.12, 0.02, 0.02), dark, 0, -0.16, 0.37, head); // miệng
  // tay dài: vai -> khuỷu -> bàn tay to
  const arms = [], elbows = [];
  for (const s of [-1, 1]) {
    const sh = pivot(body, s * 0.36, 0.14, 0.02);
    mesh(Cap(0.09, 0.42), furM, 0, -0.28, 0, sh);
    const el = pivot(sh, 0, -0.52, 0);
    mesh(Cap(0.08, 0.38), furM, 0, -0.24, 0, el);
    mesh(Sph(0.13, 10), skin, 0, -0.5, 0.02, el).scale.set(1, 0.7, 1.2);
    sh.name = s < 0 ? 'armL' : 'armR'; arms.push(sh); elbows.push(el);
  }
  const legs = [];
  for (const s of [-1, 1]) { const hip = pivot(body, s * 0.17, -0.3, 0); mesh(Cap(0.08, 0.14), furM, 0, -0.12, 0, hip); mesh(Sph(0.1, 8), skin, 0, -0.24, 0.06, hip).scale.set(1, 0.6, 1.4); legs.push(hip); }
  const tail = pivot(body, 0, -0.2, -0.32); const tm = mesh(Cap(0.04, 0.5), furM, 0, 0.2, -0.12, tail); tm.rotation.x = -0.6;
  root.userData = { kind: 'monkey', body, head, arms, elbows, legs, tail, torso, h: 1.2, furM };
  return root;
}

// ---------------- Quái dự phòng (chỉ dùng khi không đọc được smiler.glb): cao, gù, áo choàng dài, mũ rộng vành, mắt sáng
export function makeMonster() {
  const root = new THREE.Group();
  const coat = std(0x2c2a33), coat2 = std(0x3a3542), skin = std(0x8b8f7a), hat = std(0x1c1a1f), sack = std(0x8a7350, { roughness: 1 }), glove = std(0x4a3a2a);
  const eyeM = new THREE.MeshBasicMaterial({ color: 0xffd23a });
  const body = pivot(root, 0, 1.25, 0);
  const torso = mesh(Cyl(0.32, 0.5, 1.2, 10), coat, 0, 0, 0, body);
  mesh(Cyl(0.5, 0.62, 0.7, 10), coat2, 0, -0.75, 0, body); // vạt áo
  const chest = pivot(body, 0, 0.55, 0);
  mesh(Sph(0.42, 12), coat, 0, 0, -0.05, chest).scale.set(1.1, 0.7, 0.9); // vai gù
  const head = pivot(chest, 0, 0.32, 0.22);
  const hd = mesh(Sph(0.24, 12), skin, 0, 0, 0, head); hd.scale.set(0.9, 1.15, 1);
  mesh(Cyl(0.55, 0.55, 0.04, 16), hat, 0, 0.2, 0, head); mesh(Cyl(0.22, 0.26, 0.3, 12), hat, 0, 0.36, 0, head);
  for (const s of [-1, 1]) mesh(Sph(0.05, 8), eyeM, s * 0.09, 0.03, 0.2, head);
  mesh(Box(0.22, 0.03, 0.02), std(0x2a1a14), 0, -0.12, 0.22, head);
  // bao tải
  const sk = mesh(Sph(0.42, 10), sack, 0.1, 0.05, -0.45, chest); sk.scale.set(1, 1.15, 0.85);
  mesh(Cyl(0.06, 0.1, 0.18, 6), sack, 0.1, 0.55, -0.45, chest);
  const arms = [];
  for (const s of [-1, 1]) {
    const sh = pivot(chest, s * 0.46, 0.05, 0.05);
    mesh(Cap(0.1, 0.55), coat, 0, -0.35, 0, sh);
    const el = pivot(sh, 0, -0.72, 0);
    mesh(Cap(0.08, 0.5), coat2, 0, -0.32, 0, el);
    const hand = mesh(Sph(0.13, 8), glove, 0, -0.68, 0.03, el); hand.scale.set(1, 1.3, 0.8);
    for (let f = 0; f < 3; f++) { const fg = mesh(Cap(0.025, 0.14, 4), glove, (f - 1) * 0.06, -0.85, 0.05, el); fg.rotation.x = 0.2; }
    arms.push(sh);
  }
  const legs = [];
  for (const s of [-1, 1]) { const hip = pivot(root, s * 0.2, 0.55, 0); mesh(Cap(0.11, 0.35), std(0x231f22), 0, -0.25, 0, hip); mesh(Box(0.22, 0.12, 0.36), std(0x161214), 0, -0.52, 0.06, hip); legs.push(hip); }
  root.userData = { kind: 'monster', body, chest, head, arms, legs, h: 2.5 };
  return root;
}

// ---------------- Súng cao su (mẫu tạm)
export function makeSlingshot() {
  const g = new THREE.Group(), wood = std(0x8a5a2b), band = std(0xc0392b);
  mesh(Cyl(0.03, 0.035, 0.22, 6), wood, 0, 0, 0, g);
  for (const s of [-1, 1]) { const p = mesh(Cyl(0.025, 0.03, 0.18, 6), wood, s * 0.06, 0.17, 0, g); p.rotation.z = -s * 0.35; }
  mesh(Box(0.16, 0.02, 0.02), band, 0, 0.23, -0.02, g);
  return g;
}

// ---------------- Model của bạn: chuẩn hoá cỡ, hướng, hoạt ảnh theo tên
const ANIM = {
  idle: ['idle', 'dung', 'stand'], move: ['push', 'move', 'walk', 'di', 'run'], run: ['run', 'sprint', 'chay'], climb: ['climb', 'leo'], air: ['jump', 'leap', 'nhay', 'fall', 'air'],
  grabbed: ['grabbed', 'struggle', 'vungvay', 'bitom'], grab: ['grab', 'tom'], attack: ['attack', 'hit', 'danh'], stunned: ['stun', 'dazed', 'cho'], hold: ['hold', 'carry', 'giu'],
};
const plain = s => (s || '').normalize('NFD').replace(/[\u0300-\u036f]/g, '').replace(/đ/gi, 'd').toLowerCase().replace(/[^a-z0-9]/g, '');
// Khớp kiểu người (Torso, Head, Left Arm, Left Forearm, Left Leg, Left Shin, ...): dùng để tự tạo động tác khi model không có hoạt ảnh.
const RIG = {
  torso: /^(torso|body|than|chest|spine|hips?)$/, head: /^(head|dau)$/,
  armL: /^(leftarm|arml|leftupperarm|upperarml|taytrai)$/, armR: /^(rightarm|armr|rightupperarm|upperarmr|tayphai)$/,
  foreL: /^(leftforearm|forearml|leftlowerarm|lowerarml)$/, foreR: /^(rightforearm|forearmr|rightlowerarm|lowerarmr)$/,
  handL: /^(lefthand|handl)$/, handR: /^(righthand|handr)$/,
  legL: /^(leftleg|legl|leftthigh|leftupperleg|thighl|chantrai)$/, legR: /^(rightleg|legr|rightthigh|rightupperleg|thighr|chanphai)$/,
  shinL: /^(leftshin|shinl|leftcalf|leftlowerleg|calfl)$/, shinR: /^(rightshin|shinr|rightcalf|rightlowerleg|calfr)$/,
};
function findRig(inst) {
  const r = {};
  inst.traverse(o => { const n = plain(o.name); for (const [k, re] of Object.entries(RIG)) if (!r[k] && re.test(n)) r[k] = o; });
  if (!(r.torso && r.armL && r.armR && r.legL && r.legR)) return null;
  for (const o of Object.values(r)) o.userData.base = o.rotation.clone();
  return r;
}
export function wrapGLB(gltf, height) {
  const src = gltf.scene;
  const inst = skClone(src);
  const box = new THREE.Box3().setFromObject(inst), size = box.getSize(new THREE.Vector3());
  const s = height / Math.max(0.01, size.y);
  inst.scale.setScalar(s);
  inst.position.set(-(box.min.x + box.max.x) / 2 * s, -box.min.y * s, -(box.min.z + box.max.z) / 2 * s);
  const root = new THREE.Group(); root.add(inst);
  inst.traverse(o => { if (o.isMesh) { o.castShadow = true; o.frustumCulled = false; } });
  const mixer = gltf.animations.length ? new THREE.AnimationMixer(inst) : null;
  const acts = {};
  if (mixer) for (const [k, keys] of Object.entries(ANIM)) {
    const clip = gltf.animations.find(a => keys.some(w => plain(a.name).includes(w)));
    if (clip) acts[k] = mixer.clipAction(clip);
  }
  const arms = [];
  inst.traverse(o => { const n = plain(o.name); if (/^(arml|armleft|leftarm|taytrai)/.test(n)) arms[0] = o; if (/^(armr|armright|rightarm|tayphai)/.test(n)) arms[1] = o; });
  const rig = Object.keys(acts).length ? null : findRig(inst);
  root.userData = { glb: true, mixer, acts, cur: null, armNodes: arms, h: height, inst, rig, y0: inst.position.y };
  return root;
}

// ---------------- Cập nhật tư thế mỗi khung hình
export function pose(obj, c, G, dt, t) {
  const u = obj.userData;
  if (u.glb) return poseGLB(obj, c, dt, t);
  const sp = Math.hypot(c.vel.x, c.vel.z);
  if (u.kind === 'monkey') {
    const { body, head, arms, elbows, legs, tail } = u;
    const K = 1 - Math.exp(-dt * 18), Kf = 1 - Math.exp(-dt * 30);
    // tốc độ xoay để nghiêng người khi rẽ
    const dyaw = u.lastYaw == null ? 0 : Math.atan2(Math.sin(c.yaw - u.lastYaw), Math.cos(c.yaw - u.lastYaw));
    u.lastYaw = c.yaw; u.turn = lerp(u.turn || 0, dt > 0 ? dyaw / dt : 0, 1 - Math.exp(-dt * 8));
    arms.forEach((a, i) => a.visible = i === 0 ? c.arms >= 2 : c.arms >= 1);
    const ph = (c.gait || 0) * Math.PI * 2, spr = c.inp.sprint && sp > 5;
    let bodyY = 0.55, lean = 0.1, roll = 0, ax = [-0.3, -0.3], az = [0.15, -0.15], el = [-0.15, -0.15], legX = [0, 0], sq = 0, k = K;
    if (c.grabbedBy) {
      const w = Math.sin(t * 22); ax = [-2.4 + w * 0.6, -2.4 - w * 0.6]; az = [0.6, -0.6]; el = [-0.6, -0.6]; lean = 0.2; k = Kf;
      legX = [Math.sin(t * 20) * 0.8, Math.sin(t * 20 + 3) * 0.8];
    } else if (c.climbing) {
      // với tay luân phiên lên trên đầu
      const w = Math.sin(ph * 2); ax = [-2.75 + w * 0.5, -2.75 - w * 0.5]; az = [0.25, -0.25]; el = [-0.2 - Math.max(0, -w) * 0.9, -0.2 - Math.max(0, w) * 0.9];
      lean = -0.35; bodyY = 0.6 + w * 0.04; roll = w * 0.12; legX = [-0.9 + w * 0.4, -0.9 - w * 0.4];
    } else if (!c.ground) {
      // bay lên: tay hất ra sau; rơi xuống: tay vươn trước để đón đất
      const up = clamp(c.vel.y / 6, -1, 1);
      const a0 = up > 0 ? lerp(-1.2, 0.5, up) : lerp(-1.2, -2.1, -up);
      ax = [a0, a0]; az = [0.55, -0.55]; el = [-0.4, -0.4]; lean = 0.3 - up * 0.15; legX = [0.6, 0.6];
      if (c.mantleT > 0) { ax = [-1.0, -1.0]; lean = 0.6; }
    } else if (sp > 0.35) {
      const sw = Math.min(1, sp / 4.5);
      if (spr) {
        // phi nước đại: hai tay chống gần như cùng lúc
        const g = Math.sin(ph * 2), g2 = Math.sin(ph * 2 - 0.35);
        ax = [-0.7 - 1.05 * g, -0.7 - 1.05 * g2]; el = [-0.1 - Math.max(0, g) * 0.6, -0.1 - Math.max(0, g2) * 0.6];
        bodyY = 0.55 + Math.max(0, -Math.cos(ph * 2)) * 0.16; lean = 0.42 + 0.14 * Math.cos(ph * 2);
        legX = [0.4 + g * 0.7, 0.4 + g2 * 0.7];
      } else {
        // đi bằng khớp ngón tay, hai tay luân phiên
        const l = Math.sin(ph), r = Math.sin(ph + Math.PI);
        ax = [-0.45 - 0.85 * sw * l, -0.45 - 0.85 * sw * r]; el = [-0.1 - Math.max(0, l) * 0.5, -0.1 - Math.max(0, r) * 0.5];
        bodyY = 0.55 + Math.abs(Math.cos(ph)) * 0.07 * sw; lean = 0.26 + 0.05 * sw; roll = Math.sin(ph) * 0.06 * sw;
        legX = [r * 0.45 * sw, l * 0.45 * sw];
      }
      roll += clamp(-u.turn * 0.05, -0.3, 0.3);
    } else {
      // đứng thở, đảo mắt
      const b = Math.sin(t * 2.1 + c.id);
      ax = [-0.28 + b * 0.04, -0.28 - b * 0.04]; el = [-0.2, -0.2]; bodyY = 0.55 + b * 0.012; lean = 0.08;
      head.rotation.y = lerp(head.rotation.y, Math.sin(t * 0.5 + c.id * 2) * 0.45, 1 - Math.exp(-dt * 2));
    }
    if (sp > 0.35 || !c.ground) head.rotation.y = lerp(head.rotation.y, 0, K);
    if (c.landT > 0) sq = (c.landV || 0.4) * (c.landT / 0.22);
    if (c.stunT > 0) { lean = -0.2; head.rotation.z = Math.sin(t * 10) * 0.3; } else head.rotation.z *= 0.8;
    if (c.gun && !c.grabbedBy && !c.climbing) { ax[1] = -1.5; az[1] = -0.05; el[1] = 0; }
    for (let i = 0; i < 2; i++) {
      arms[i].rotation.x = lerp(arms[i].rotation.x, ax[i], k); arms[i].rotation.z = lerp(arms[i].rotation.z, az[i], k);
      if (elbows) elbows[i].rotation.x = lerp(elbows[i].rotation.x, el[i], k);
      legs[i].rotation.x = lerp(legs[i].rotation.x, legX[i], k);
    }
    body.position.y = lerp(body.position.y, bodyY - sq * 0.16, Kf); body.rotation.x = lerp(body.rotation.x, lean + sq * 0.3, k); body.rotation.z = lerp(body.rotation.z, roll, k);
    body.scale.set(1 + sq * 0.18, 1 - sq * 0.22, 1 + sq * 0.18);
    tail.rotation.x = -0.4 + Math.sin(t * 3 + c.id) * 0.2 - Math.min(0.5, sp * 0.06);
    tail.rotation.z = Math.sin(t * 2.3 + c.id) * 0.25;
    head.rotation.x = lerp(head.rotation.x, -lean * 0.6, k);
  } else {
    const { body, chest, head, arms, legs } = u;
    const k = 1 - Math.exp(-dt * 14);
    u.walk = (c.stride || 0) * 2.0;
    const w = Math.sin(u.walk), moving = sp > 0.3;
    legs.forEach((l, i) => l.rotation.x = lerp(l.rotation.x, moving ? (i ? -w : w) * Math.min(0.8, sp * 0.15) : 0, k));
    let a0 = moving ? w * 0.5 : Math.sin(t * 1.5) * 0.05, a1 = moving ? -w * 0.5 : Math.sin(t * 1.5 + 1) * 0.05, hunch = 0.35;
    if (c.climbing) { const cw = Math.sin((c.gait || 0) * Math.PI * 4); a0 = -2.7 + cw * 0.5; a1 = -2.7 - cw * 0.5; hunch = 0.1; }
    if (c.lungeT > 0) { a0 = a1 = -1.6; hunch = 0.7; }
    if (c.holding) { a0 = -1.5; a1 = c.attackCd > (c.isPlayer ? 0.4 : 0.5) ? -2.6 : -0.9; }
    if (u.grabFx > 0) { u.grabFx -= dt; a0 = a1 = -1.7; }
    if (u.roarFx > 0) { u.roarFx -= dt; hunch = -0.25; a0 = a1 = -0.8; }
    if (c.stunT > 0) { hunch = 0.1; a0 = a1 = 0.2; head.rotation.z = Math.sin(t * 8) * 0.35; } else head.rotation.z *= 0.85;
    arms[0].rotation.x = lerp(arms[0].rotation.x, a0, k); arms[1].rotation.x = lerp(arms[1].rotation.x, a1, k);
    arms[0].rotation.z = 0.15; arms[1].rotation.z = -0.15;
    chest.rotation.x = lerp(chest.rotation.x, hunch, k);
    body.position.y = lerp(body.position.y, 1.25 + (moving ? Math.abs(Math.cos(u.walk)) * 0.07 : Math.sin(t * 1.7) * 0.015), k);
    body.rotation.z = lerp(body.rotation.z, moving ? Math.sin(u.walk) * 0.05 : 0, k);
    head.rotation.y = lerp(head.rotation.y, moving ? -Math.sin(u.walk) * 0.08 : Math.sin(t * 0.6) * 0.35, 1 - Math.exp(-dt * 4));
    // khỉ nhiễm dùng hình khỉ nên không vào nhánh này
  }
}
function poseGLB(obj, c, dt, t = performance.now() / 1000) {
  const u = obj.userData;
  if (u.rig) return poseRig(u, c, dt, t);
  if (u.armNodes[0]) u.armNodes[0].visible = c.arms >= 2;
  if (u.armNodes[1]) u.armNodes[1].visible = c.arms >= 1;
  const sp = Math.hypot(c.vel.x, c.vel.z);
  let want = 'idle';
  if (c.grabbedBy) want = 'grabbed';
  else if (c.stunT > 0) want = 'stunned';
  else if (c.holding) want = c.attackCd > 0.45 ? 'attack' : 'hold';
  else if (c.climbing) want = 'climb';
  else if (!c.ground) want = 'air';
  else if (sp > 0.5) want = sp > (c.kind === 'monkey' ? 5.6 : 5) ? 'run' : 'move';
  const A = u.acts;
  let a = A[want] || (want === 'run' ? A.move : want === 'hold' || want === 'attack' ? A.grab : null) || A.idle;
  if (u.mixer) {
    if (a !== u.cur) { if (u.cur) u.cur.fadeOut(0.15); if (a) a.reset().fadeIn(0.15).play(); u.cur = a; }
    if (a && (want === 'move' || want === 'run')) a.timeScale = clamp(sp / (c.kind === 'monkey' ? 4 : 4.5), 0.5, 2);
    u.mixer.update(dt);
  } else {
    // không có hoạt ảnh: nhún nhẹ và nghiêng
    u.inst.rotation.x = lerp(u.inst.rotation.x, c.climbing ? -0.3 : sp > 0.5 ? 0.15 : 0, Math.min(1, dt * 10));
    u.inst.position.y = u.inst.userData.y0 ?? (u.inst.userData.y0 = u.inst.position.y);
    u.inst.position.y += sp > 0.5 ? Math.abs(Math.sin(performance.now() / 120)) * 0.08 : 0;
  }
}

// ---------------- Động tác tự tạo cho model có khớp kiểu người (Mặt Cười)
// Quy ước: xoay x âm = đưa tay/chân ra trước (lên trên nếu lớn); thân xoay x dương = cúi về trước.
function poseRig(u, c, dt, t) {
  const R = u.rig, k = 1 - Math.exp(-dt * 14), kf = 1 - Math.exp(-dt * 26);
  const sp = Math.hypot(c.vel.x, c.vel.z);
  if (R.armL) R.armL.visible = c.kind === 'monster' || c.arms >= 2;
  if (R.armR) R.armR.visible = c.kind === 'monster' || c.arms >= 1;
  // góc mặc định
  let lean = 0.12, roll = 0, headX = 0, headZ = 0, headY = 0, drop = 0;
  let aX = [0, 0], aZ = [0.12, -0.12], fX = [-0.15, -0.15], lX = [0, 0], sX = [0.05, 0.05];
  const run = sp > 5.2, moving = sp > 0.35;
  if (c.stunT > 0) {
    // choáng: lảo đảo, tay buông thõng, đầu ngoẹo
    lean = -0.05; headZ = Math.sin(t * 7) * 0.4; headX = 0.25; roll = Math.sin(t * 5) * 0.08;
    aX = [0.15, 0.1]; aZ = [0.3, -0.3]; fX = [0, 0]; lX = [0.15, -0.1]; sX = [0.3, 0.2]; drop = 0.01;
  } else if (c.climbing) {
    // trèo tường như khỉ: hai tay thay nhau vươn lên cao, chân đạp tường
    const ph = (c.gait || 0) * Math.PI * 4, w = Math.sin(ph);
    lean = 0.18; roll = w * 0.1; headX = -0.35;
    aX = [-2.85 + w * 0.45, -2.85 - w * 0.45]; aZ = [0.2, -0.2]; fX = [-0.15 - Math.max(0, -w) * 1.0, -0.15 - Math.max(0, w) * 1.0];
    lX = [-0.9 - w * 0.45, -0.9 + w * 0.45]; sX = [1.2 + w * 0.3, 1.2 - w * 0.3];
  } else if (c.holding) {
    // giữ khỉ bằng một tay, tay kia vung đánh
    const hit = c.attackCd > (c.isPlayer ? 0.4 : 0.5);
    lean = 0.25; headX = 0.15;
    aX = [-1.45, hit ? -2.6 : -0.8]; aZ = [0.05, -0.25]; fX = [-0.6, hit ? -0.2 : -0.9];
  } else if (c.lungeT > 0) {
    // lao tới: cúi rạp, hai tay vươn thẳng
    lean = 0.75; headX = -0.55; aX = [-1.7, -1.7]; aZ = [0.25, -0.25]; fX = [0, 0]; lX = [-0.8, 0.7]; sX = [0.9, 0.2]; drop = 0.03;
  } else if (!c.ground) {
    const up = clamp(c.vel.y / 6, -1, 1);
    lean = 0.25 - up * 0.1; aX = [-1.1 - up * 0.6, -1.1 - up * 0.6]; aZ = [0.7, -0.7]; fX = [-0.5, -0.5];
    lX = [-0.7, -0.4]; sX = [1.0, 0.8];
  } else if (moving) {
    const ph = (c.stride || 0) * (run ? 1.45 : 1.9), w = Math.sin(ph), sw = Math.min(1, sp / 4.5);
    if (run) {
      // chạy nước rút: người đổ về trước, tay dài vung mạnh như cào đất
      lean = 0.5; headX = -0.45; drop = Math.abs(Math.cos(ph)) * 0.025;
      aX = [-0.3 + w * 1.25, -0.3 - w * 1.25]; aZ = [0.3, -0.3]; fX = [-0.5 - Math.max(0, w) * 0.6, -0.5 - Math.max(0, -w) * 0.6];
      lX = [-w * 1.0, w * 1.0]; sX = [0.25 + Math.max(0, w) * 1.2, 0.25 + Math.max(0, -w) * 1.2];
    } else {
      lean = 0.22 + 0.06 * sw; headX = -0.15; drop = Math.abs(Math.cos(ph)) * 0.03 * sw;
      aX = [w * 0.55 * sw, -w * 0.55 * sw]; aZ = [0.15, -0.15]; fX = [-0.25, -0.25];
      lX = [-w * 0.65 * sw, w * 0.65 * sw]; sX = [0.1 + Math.max(0, w) * 0.7 * sw, 0.1 + Math.max(0, -w) * 0.7 * sw];
    }
    roll = Math.sin(ph) * 0.05;
  } else {
    // đứng rình: thở nặng, đầu nghiêng kiểu rợn người
    const b = Math.sin(t * 1.6 + c.id);
    lean = 0.14 + b * 0.02; headZ = Math.sin(t * 0.45 + c.id) * 0.28; headY = Math.sin(t * 0.3) * 0.3;
    aX = [b * 0.05, -b * 0.05]; fX = [-0.2, -0.2];
  }
  if (u.grabFx > 0) { u.grabFx -= dt; aX = [-1.75, -1.75]; fX = [-0.1, -0.1]; lean = Math.max(lean, 0.45); }
  if (u.roarFx > 0) { u.roarFx -= dt; lean = -0.2; headX = -0.6; aX = [-0.9, -0.9]; aZ = [1.1, -1.1]; fX = [-0.6, -0.6]; }
  if (c.landT > 0) drop += (c.landV || 0.4) * (c.landT / 0.22) * 0.07;
  const set = (o, x, y, z, kk = k) => { if (!o) return; const b = o.userData.base; o.rotation.x = lerp(o.rotation.x, b.x + x, kk); o.rotation.y = lerp(o.rotation.y, b.y + y, kk); o.rotation.z = lerp(o.rotation.z, b.z + z, kk); };
  set(R.torso, lean, 0, roll);
  set(R.head, headX, headY, headZ, 1 - Math.exp(-dt * 6));
  set(R.armL, aX[0], 0, aZ[0], kf); set(R.armR, aX[1], 0, aZ[1], kf);
  set(R.foreL, fX[0], 0, 0, kf); set(R.foreR, fX[1], 0, 0, kf);
  // chân bù lại độ cúi của thân để bàn chân vẫn chạm đất
  set(R.legL, lX[0] - lean, 0, -roll, kf); set(R.legR, lX[1] - lean, 0, -roll, kf);
  set(R.shinL, sX[0], 0, 0, kf); set(R.shinR, sX[1], 0, 0, kf);
  u.inst.position.y = lerp(u.inst.position.y, u.y0 - drop * u.h, kf);
}
