// Cử động cho model khỉ có xương (Root, Spine, Head, Arm, Forearm, Palm, ngón tay).
// Khỉ không có chân, đi bằng hai tay dài: mỗi tay có một điểm bám (sàn hoặc tường),
// tay đặt xuống rồi đứng yên trên sàn trong lúc thân lao qua, sau đó vung lên phía trước để chống tiếp.
// Khuỷu và vai tự gập bằng IK hai đoạn, cổ tay úp sát mặt bám, ngón tay co khi bay và duỗi khi chống.
import * as THREE from 'three';
import { clone as skClone } from 'three/examples/jsm/utils/SkeletonUtils.js';
import { clamp, lerp, angD, TAU } from './util.js';

const V = () => new THREE.Vector3(), Q = () => new THREE.Quaternion();
const a = V(), b = V(), c = V(), t = V(), d = V(), p = V(), e = V(), u = V(), n = V(), w = V(), tmp = V(), tmp2 = V();
const q1 = Q(), q2 = Q(), q3 = Q(), qW = Q(), qI = Q();
const m1 = new THREE.Matrix4(), m2 = new THREE.Matrix4();
const X = new THREE.Vector3(1, 0, 0), Y = new THREE.Vector3(0, 1, 0), Z = new THREE.Vector3(0, 0, 1);
const qWall = new THREE.Quaternion().setFromAxisAngle(X, -Math.PI / 2);
const smooth = x => x * x * (3 - 2 * x);
const frac = x => x - Math.floor(x);
const kexp = (r, dt) => 1 - Math.exp(-r * dt);

const SIDES = ['L', 'R'];
const FINGERS = ['Thumb', 'Index', 'Middle', 'Outer'];

// Có phải model có bộ xương khỉ này không?
export function isRigGLB(gltf) {
  let ok = 0; gltf.scene.traverse(o => { if (o.isBone && /^(ArmL|ForearmL|PalmL|ArmR|Spine|Head)$/.test(o.name)) ok++; });
  return ok >= 6;
}

// Bọc một model khỉ có xương; height là chiều cao mong muốn (mét)
export function makeRigged(gltf, height) {
  const scene = skClone(gltf.scene);
  const wrap = new THREE.Group();
  wrap.add(scene);
  const bones = {};
  scene.traverse(o => {
    if (o.isBone) bones[o.name] = o;
    if (o.isMesh) {
      o.castShadow = true; o.receiveShadow = false; o.frustumCulled = false;
      const ms = Array.isArray(o.material) ? o.material : [o.material];
      for (const m of ms) if (m && m.isMeshStandardMaterial && m.roughness < 0.3 && !/eye|lens|diode/i.test(m.name || '')) m.roughness = 0.5;
    }
  });
  scene.updateMatrixWorld(true);
  const box = new THREE.Box3().setFromObject(scene);
  const s = height / Math.max(0.1, box.max.y - Math.min(0, box.min.y));
  scene.scale.setScalar(s);
  wrap.updateMatrixWorld(true);
  const rest = new Map();
  for (const k in bones) rest.set(bones[k], { q: bones[k].quaternion.clone(), p: bones[k].position.clone() });
  // số đo lúc đứng nghỉ (mét, trong khung của wrap)
  const wp = o => wrap.worldToLocal(o.getWorldPosition(V()));
  const R = {
    s, H: height,
    shoulder: { L: wp(bones.ArmL), R: wp(bones.ArmR) },
    palm: { L: wp(bones.PalmL), R: wp(bones.PalmR) },
    palmQ: {}, l1: 0, l2: 0,
    spineY: wp(bones.Spine).y,
  };
  R.l1 = wp(bones.ForearmL).distanceTo(R.shoulder.L); R.l2 = wp(bones.PalmL).distanceTo(wp(bones.ForearmL));
  R.L = R.l1 + R.l2;
  for (const sd of SIDES) R.palmQ[sd] = bones['Palm' + sd].getWorldQuaternion(Q());
  // hướng khuỷu lúc nghỉ (để tay gập đúng chiều)
  for (const sd of SIDES) {
    const sh = R.shoulder[sd], pm = R.palm[sd], el = wp(bones['Forearm' + sd]);
    const dd = pm.clone().sub(sh).normalize(); const pe = el.sub(sh); pe.addScaledVector(dd, -pe.dot(dd)).normalize();
    R['pole' + sd] = pe;
  }
  const hands = {};
  for (const sd of SIDES) hands[sd] = { cur: R.palm[sd].clone(), plant: 1, wall: 0, init: false, lock: new THREE.Vector3(), locked: false, dip: 0 };
  wrap.userData = { rigged: true, bones, rest, R, hands, scene, ph: 0, bodyY: 0, pitch: 0, roll: 0, twist: 0, headY: 0, headP: 0, curl: 0, lastYaw: null, turn: 0, h: height };
  return wrap;
}

// Gắn thêm một model có cùng bộ xương (vũ khí, đồ đeo) vào model đã bọc: mỗi khung hình chép tư thế xương sang
export function attachRigged(o, gltf) {
  const U = o.userData; if (!U.rigged || !gltf) return null;
  const sc = skClone(gltf.scene); sc.scale.copy(U.scene.scale); sc.position.copy(U.scene.position);
  const links = U.links || (U.links = []);
  sc.traverse(m => {
    if (m.isBone && U.bones[m.name]) links.push([U.bones[m.name], m]);
    if (m.isMesh) { m.castShadow = true; m.frustumCulled = false; }
  });
  o.add(sc);
  return sc;
}
// Vũ khí cầm tay: model vũ khí có cùng bộ xương nhưng mọi đỉnh chỉ theo một xương bàn tay.
// Chuyển thành khối cứng gắn thẳng vào xương bàn tay của quái (cán nằm trong lòng bàn tay),
// rồi đánh dấu bàn tay đó để ngón tay luôn nắm chặt cán. opt.rot: xoay quanh tâm cán (Euler), opt.off: dịch.
const toF = a => { const f = new Float32Array(a.count * a.itemSize); for (let i = 0; i < a.count; i++) for (let k = 0; k < a.itemSize; k++) f[i * a.itemSize + k] = a.getComponent(i, k); return new THREE.BufferAttribute(f, a.itemSize); };
export function gripWeapon(o, gltf, opt = {}) {
  const U = o.userData; if (!U.rigged || !gltf) return null;
  gltf.scene.updateMatrixWorld(true);
  const parts = []; let side = null;
  gltf.scene.traverse(m => {
    if (!m.isSkinnedMesh || !m.skeleton) return;
    const g = m.geometry, si = g.attributes.skinIndex, sw = g.attributes.skinWeight;
    // xương chiếm nhiều trọng số nhất
    const cnt = new Map();
    for (let i = 0; i < si.count; i += 7) for (let k = 0; k < 4; k++) { const w = sw.getComponent(i, k); if (w > 0.01) { const j = si.getComponent(i, k); cnt.set(j, (cnt.get(j) || 0) + w); } }
    let bi = 0, best = -1; for (const [j, w] of cnt) if (w > best) { best = w; bi = j; }
    const bn = m.skeleton.bones[bi]; if (!bn) return;
    const sd = /L$/.test(bn.name) ? 'L' : 'R'; side = side || sd;
    if (opt.drop && opt.drop.test(m.material && m.material.name || '')) return;
    const geo = new THREE.BufferGeometry();
    geo.setAttribute('position', toF(g.attributes.position));
    if (g.attributes.normal) geo.setAttribute('normal', toF(g.attributes.normal));
    for (const k of ['uv', 'color']) if (g.attributes[k]) geo.setAttribute(k, toF(g.attributes[k]));
    if (g.index) geo.setIndex(g.index);
    geo.applyMatrix4(new THREE.Matrix4().multiplyMatrices(m.skeleton.boneInverses[bi], m.bindMatrix));
    parts.push({ geo, mat: m.material, name: m.name });
  });
  if (!side || !U.bones['Palm' + side]) return null;
  const grp = new THREE.Group(); grp.name = 'weapon';
  const piv = new THREE.Group(); grp.add(piv);
  const c0 = opt.pivot || new THREE.Vector3(0.01, 0.205, 0.077);
  for (const p of parts) { p.geo.translate(-c0.x, -c0.y, -c0.z); p.geo.computeBoundingSphere(); const m = new THREE.Mesh(p.geo, p.mat); m.name = p.name; m.castShadow = true; piv.add(m); }
  piv.position.copy(c0); if (opt.off) piv.position.add(opt.off);
  if (opt.rot) piv.rotation.set(opt.rot[0], opt.rot[1], opt.rot[2], 'XYZ');
  U.bones['Palm' + side].add(grp);
  if (opt.main) U.weapSide = side;
  U.grip = U.grip || {}; U.grip[side] = opt.fist ?? 1; U.gripKnuckle = U.gripKnuckle || {}; U.gripKnuckle[side] = opt.knuckle ?? 1;
  return grp;
}
function syncLinks(U) { if (U.links) for (const [a, b] of U.links) { b.position.copy(a.position); b.quaternion.copy(a.quaternion); b.scale.copy(a.scale); } }

function resetBones(U) { for (const [bn, r] of U.rest) { bn.quaternion.copy(r.q); bn.position.copy(r.p); } }

// Giải IK hai đoạn: vai -> khuỷu -> cổ tay chạm điểm tw (toạ độ thế giới). pole là hướng khuỷu (thế giới).
function solveArm(U, sd, tw, poleW) {
  const A = U.bones['Arm' + sd], B = U.bones['Forearm' + sd], C = U.bones['Palm' + sd];
  A.getWorldPosition(a); B.getWorldPosition(b); C.getWorldPosition(c);
  const l1 = a.distanceTo(b), l2 = b.distanceTo(c);
  // khung nghỉ: hướng cánh tay trên và pháp tuyến mặt phẳng gập
  u.subVectors(b, a).normalize(); tmp.subVectors(c, b); n.crossVectors(u, tmp);
  if (n.lengthSq() < 1e-10) return; n.normalize();
  w.crossVectors(u, n); m1.makeBasis(u, n, w); q1.setFromRotationMatrix(m1);
  // vị trí khuỷu mong muốn
  d.subVectors(tw, a); let dist = d.length(); if (dist < 1e-5) return; d.divideScalar(dist);
  dist = clamp(dist, Math.abs(l1 - l2) + 1e-3, (l1 + l2) * 0.999);
  const along = (l1 * l1 - l2 * l2 + dist * dist) / (2 * dist), h = Math.sqrt(Math.max(0, l1 * l1 - along * along));
  p.copy(poleW).addScaledVector(d, -poleW.dot(d)); if (p.lengthSq() < 1e-8) p.set(0, -1, 0).addScaledVector(d, d.y); p.normalize();
  e.copy(a).addScaledVector(d, along).addScaledVector(p, h);
  u.subVectors(e, a).normalize(); n.crossVectors(p, d).normalize();
  // giữ đúng chiều gập như lúc nghỉ
  w.crossVectors(u, n); m2.makeBasis(u, n, w); q2.setFromRotationMatrix(m2);
  q3.copy(q2).multiply(q1.invert());
  A.getWorldQuaternion(qW); qW.premultiply(q3);
  A.parent.getWorldQuaternion(qI).invert(); A.quaternion.copy(qI.multiply(qW));
  A.updateMatrixWorld(true);
  // cẳng tay: xoay cho cổ tay trùng điểm đích
  B.getWorldPosition(b); C.getWorldPosition(c);
  u.subVectors(c, b).normalize(); tmp.subVectors(tw, b); if (tmp.lengthSq() < 1e-10) return; tmp.normalize();
  q3.setFromUnitVectors(u, tmp);
  B.getWorldQuaternion(qW); qW.premultiply(q3);
  B.parent.getWorldQuaternion(qI).invert(); B.quaternion.copy(qI.multiply(qW));
  B.updateMatrixWorld(true);
}

// đặt hướng bàn tay: úp lên sàn hoặc tường (khối lượng k), còn lại để thả theo cẳng tay
function orientPalm(U, sd, wrapQ, k, wall, extraQ) {
  if (k <= 0.001 && !extraQ) return;
  const C = U.bones['Palm' + sd];
  q1.copy(U.R.palmQ[sd]); if (wall > 0) { q2.copy(qWall).multiply(U.R.palmQ[sd]); q1.slerp(q2, wall); }
  if (extraQ) q1.premultiply(extraQ);
  q1.premultiply(wrapQ); // thế giới
  C.getWorldQuaternion(qW); qW.slerp(q1, clamp(k, 0, 1));
  C.parent.getWorldQuaternion(qI).invert(); C.quaternion.copy(qI.multiply(qW));
}
const KNUCKLE_LIFT = -0.17, KNUCKLE_ROT = Math.PI / 2;
const FIST = { Thumb: [0.75, 0.9], Index: [1.45, 1.35], Middle: [1.45, 1.35], Outer: [1.45, 1.35] };
function curlFingers(U, sd, k) {
  const g = U.grip && U.grip[sd] || 0;
  for (const f of FINGERS) {
    const b0 = U.bones[f + sd], b1 = U.bones[f + 'Tip' + sd]; if (!b0) continue;
    const r0 = U.rest.get(b0).q, r1 = b1 && U.rest.get(b1).q;
    let a0 = (f === 'Thumb' ? 0.5 : 0.9) * k, a1 = a0 * 1.1;
    // bàn tay đang cầm vũ khí: ngón tay quặp chặt quanh cán, không duỗi ra
    if (g > 0) { a0 = lerp(a0, FIST[f][0], g); a1 = lerp(a1, FIST[f][1], g); }
    b0.quaternion.copy(r0).multiply(q1.setFromAxisAngle(X, a0));
    if (b1) b1.quaternion.copy(r1).multiply(q1.setFromAxisAngle(X, a1));
  }
}

// ---------------- chọn tư thế mỗi khung hình
// c: nhân vật trong luật chơi; o: wrap; opts.look: góc nhìn (thế giới), opts.held: vị trí khỉ đang bị cầm (thế giới)
export function poseRigged(o, c, G, dt, time, opts = {}) {
  const U = o.userData, R = U.R, H = R.H, L = R.L;
  dt = Math.min(dt, 0.05);
  resetBones(U);
  const monster = c.kind === 'monster';
  const yaw = o.rotation.y;
  // vận tốc trong khung thân
  const cy = Math.cos(yaw), sy = Math.sin(yaw);
  const vf = c.vel.x * sy + c.vel.z * cy, vs = c.vel.x * cy - c.vel.z * sy; // vs > 0: sang trái của model (+x)
  const sp = Math.hypot(c.vel.x, c.vel.z);
  const ground = c.ground && !c.climbing && !c.grabbedBy;
  const air = !c.ground && !c.climbing && !c.grabbedBy && !c.holding;
  const stun = c.stunT > 0;
  // quay người: nghiêng vào khúc cua
  if (U.lastYaw == null) U.lastYaw = yaw;
  const yr = angD(U.lastYaw, yaw) / Math.max(dt, 1e-3); U.lastYaw = yaw;
  U.turn = lerp(U.turn, clamp(yr * sp * 0.012, -0.35, 0.35), kexp(8, dt));
  // pha nhịp tay (đồng bộ với tiếng chống tay trong luật chơi)
  const gait = c.pgait != null ? lerp(c.pgait, c.gait || 0, opts.al ?? 1) : (c.gait || 0);
  const runK = clamp((sp - 2.2) / 3.6, 0, 1) * (ground ? 1 : 0);
  const climbK = c.climbing ? 1 : 0;
  // ---- thân
  let bodyY = 0, pitch = 0, roll = 0, twist = 0, headP = 0, headY = 0;
  const moving = sp > 0.4;
  if (ground && moving) {
    const D = lerp(0.62, 0.45, runK);
    // nhịp nhún: đi = 2 lần mỗi chu kỳ (hai tay lần lượt), chạy = 1 cú phóng lớn
    const walkB = 0.5 - 0.5 * Math.cos(TAU * 2 * gait), runB = Math.max(0, Math.sin(TAU * (gait - D * 0.6)));
    bodyY = lerp(walkB * 0.03 - 0.03, runB * 0.1 - 0.07, runK) * H;
    // tay vừa chạm sàn: thân hơi khựng xuống theo sức nặng
    bodyY -= Math.max(U.hands.L.dip, U.hands.R.dip) * 0.018 * H;
    pitch = lerp(0.28, 0.6, runK) + clamp(vf, -3, 8) * 0.012 + runB * 0.1 * runK;
    roll = (1 - runK) * 0.07 * Math.sin(TAU * gait) + U.turn;
    twist = (1 - runK) * 0.16 * Math.sin(TAU * gait);
    headP = -pitch * 0.6;
  } else if (ground) {
    // thở
    bodyY = Math.sin(time * 2.1 + c.id) * 0.006 * H;
    pitch = 0.05 + Math.sin(time * 2.1 + c.id) * 0.02;
    headY = Math.sin(time * 0.37 + c.id * 2) * 0.35; headP = Math.sin(time * 0.53 + c.id) * 0.08;
  }
  if (c.climbing) { pitch = -0.12; bodyY = 0; headP = -0.35; twist = 0.12 * Math.sin(TAU * gait); roll = 0.06 * Math.sin(TAU * gait); }
  if (air) { pitch = c.vel.y > 0 ? 0.3 : 0.12; headP = -0.25; }
  if (c.landT > 0) bodyY -= (c.landT / 0.22) * (c.landV || 0.5) * 0.1 * H;
  if (stun) { pitch = 0.5 + Math.sin(time * 3) * 0.05; headP = 0.35; headY = Math.sin(time * 4) * 0.4; roll = Math.sin(time * 3.3) * 0.08; bodyY = -0.06 * H; }
  const flail = !!(c.grabbedBy || c.thrown);
  if (flail) { pitch = -0.2 + Math.sin(time * 9) * 0.15; roll = Math.sin(time * 13) * 0.25; headY = Math.sin(time * 11) * 0.5; }
  if (c.thrown) { pitch = Math.sin(time * 7) * 0.8; roll = Math.sin(time * 5) * 0.6; }
  if (c.holding) { pitch = opts.two ? 0.12 : 0.05; roll = opts.two ? 0 : -0.1; }
  // vòng 10: các kiểu giết khi đang cầm khỉ (u: tiến độ 0..1)
  const kk = c.holding ? (opts.killK || 0) : 0, ku = opts.killU || 0;
  if (kk === 1) { pitch = 0.18 + Math.sin(time * 40) * 0.03 * ku; headP = -0.3; roll = Math.sin(time * 33) * 0.05 * ku; }
  else if (kk === 2) { const k = ku < 0.4 ? -smooth(ku / 0.4) : -1 + 1.9 * smooth(clamp((ku - 0.4) / 0.35, 0, 1)); pitch = 0.1 + Math.max(0, k) * 0.8 - Math.max(0, -k) * 0.35; headP = -0.2 - Math.max(0, k) * 0.3; bodyY = -Math.max(0, k) * 0.08 * H; }
  else if (kk === 3) { const k = ku < 0.55 ? smooth(ku / 0.55) : 1 - 1.8 * smooth(clamp((ku - 0.55) / 0.3, 0, 1)); twist = k * 0.7; pitch = 0.08 + Math.max(0, -k) * 0.25; }
  else if (kk === 4) { pitch = 0.15; headP = -0.3; }
  if (c.lungeT > 0) { pitch = 0.6; headP = -0.5; bodyY = 0.05 * H; }
  const roarK = clamp(U.roarFx || 0, 0, 1);
  if (roarK > 0) { pitch = lerp(pitch, -0.35, roarK); headP = lerp(headP, -0.6, roarK); }
  if (opts.emote) { headY = Math.sin(time * 3) * 0.25; roll += Math.sin(time * 6) * 0.06; }
  // vung tay chém / đấm: vặn người theo nhát chém
  const sl = opts.slash || 0, slK = sl > 0 ? (sl < 0.3 ? -smooth(sl / 0.3) : -1 + 2 * smooth(clamp((sl - 0.3) / 0.35, 0, 1))) : 0;
  if (sl > 0) { twist = slK * 0.45; pitch += 0.12 * Math.max(0, slK); headP -= 0.1; }
  // xé xác: ưỡn người ra sau, ngửa đầu gầm
  const rip = opts.rip || 0, ripK = rip > 0 ? smooth(clamp((1 - rip - 0.05) / 0.3, 0, 1)) : 0;
  if (rip > 0) { pitch = lerp(0.15, -0.3, ripK); headP = lerp(0.2, -0.6, ripK); roll = Math.sin(time * 17) * 0.05 * ripK; bodyY = 0.02 * H * ripK; }
  // đầu nhìn theo hướng nhìn (máy quay / mục tiêu)
  if (opts.look != null && !stun && !flail) { headY = clamp(angD(yaw, opts.look), -1.0, 1.0) * 0.85; if (opts.lookP != null) headP += clamp(-opts.lookP, -0.5, 0.6) * 0.6; }
  const kb = kexp(12, dt);
  U.bodyY = lerp(U.bodyY, bodyY, kexp(18, dt)); U.pitch = lerp(U.pitch, pitch, kb); U.roll = lerp(U.roll, roll, kb); U.twist = lerp(U.twist, twist, kb);
  U.headY = lerp(U.headY, headY, kexp(8, dt)); U.headP = lerp(U.headP, headP, kexp(8, dt));
  const Bn = U.bones;
  Bn.Root.position.y += U.bodyY / R.s;
  Bn.Spine.quaternion.multiply(q1.setFromEuler(new THREE.Euler(U.pitch, U.twist, U.roll, 'YXZ')));
  if (Bn.Head) Bn.Head.quaternion.multiply(q1.setFromEuler(new THREE.Euler(U.headP - U.pitch * 0.4, U.headY - U.twist, -U.roll * 0.5, 'YXZ')));
  o.updateMatrixWorld(true);
  // ---- tay: tính điểm đích trong khung wrap (mét)
  o.getWorldQuaternion(qW); const wrapQ = qW.clone();
  const vlx = sp > 0.05 ? vs / sp : 0, vlz = sp > 0.05 ? vf / sp : 1;
  // tay vung vũ khí (mặc định tay phải); wm lật trái phải khi vũ khí ở tay trái
  const ws = U.weapSide === 'L' ? 0 : 1, wm = ws === 1 ? 1 : -1;
  for (let i = 0; i < 2; i++) {
    const sd = SIDES[i], sgn = i === 0 ? 1 : -1, hd = U.hands[sd];
    const base = R.palm[sd];
    let tx = base.x, ty = base.y, tz = base.z, plant = 1, wall = 0, curl = 0, poleUp = 0, extraQ = null, snap = false, locked = false;
    if (!(ground && moving)) hd.locked = false;
    if (flail) {
      // giãy giụa: hai tay quờ quạng
      const f = time * (14 + i * 3) + i * 1.7;
      tx = sgn * (0.6 + 0.15 * Math.sin(f * 0.7)) * L; ty = R.shoulder[sd].y + (0.35 + 0.25 * Math.sin(f)) * L; tz = (0.15 + 0.3 * Math.cos(f * 1.1)) * L;
      plant = 0; curl = 0.5 + 0.5 * Math.sin(f * 2); poleUp = 1;
    } else if (c.climbing) {
      // trèo tường: tay bám lên mặt tường, lần lượt kéo người lên
      const ph = frac(gait + i * 0.5), Dc = 0.55;
      const top = R.shoulder[sd].y + 0.62 * L, bot = R.shoulder[sd].y - 0.05 * L, wz = c.r + 0.04 + (U.wallOff || 0);
      if (ph < Dc) { const k = ph / Dc; ty = lerp(top, bot, k); tz = wz; plant = 1; }
      else { const k = smooth((ph - Dc) / (1 - Dc)); ty = lerp(bot, top, k); tz = wz - Math.sin(Math.PI * k) * 0.18 * L; plant = 1 - Math.sin(Math.PI * k); curl = Math.sin(Math.PI * k) * 0.8; }
      tx = sgn * 0.42 * L; wall = 1; poleUp = 0.6;
    } else if (rip > 0) {
      // hai tay giật mạnh ra hai bên, xé đôi con khỉ đang cầm
      tx = sgn * lerp(0.13, 0.88, ripK) * L; ty = R.shoulder[sd].y + lerp(0.12, 0.42, ripK) * L; tz = lerp(0.6, 0.28, ripK) * L;
      plant = 0; curl = 1; poleUp = 0.8; snap = true;
    } else if (c.holding && opts.held && opts.two) {
      // cầm bằng hai tay: hai bàn tay ôm hai bên thân khỉ trước ngực; lúc xé thì giật dần ra
      t.copy(opts.held); o.worldToLocal(t);
      const pull = kk === 4 ? smooth(ku) * 0.12 : 0, sh = Math.sin(time * 27 + i) * (0.006 + pull * 0.08);
      tx = t.x + sgn * (0.16 + pull); ty = t.y - 0.04 + sh; tz = t.z - 0.02; plant = 0; curl = 0.95; snap = true; poleUp = 0.35;
    } else if (c.holding && opts.held && i !== ws) {
      // một tay bóp cổ con khỉ, giơ cao đưa ra xa (tay kia vẫn cầm vũ khí)
      t.copy(opts.held); o.worldToLocal(t);
      const sh = Math.sin(time * 31) * 0.012 * L;
      tx = t.x + sh; ty = t.y + sh; tz = t.z; plant = 0; curl = 0.95; snap = true; poleUp = 0.15;
    } else if (c.holding && opts.held) {
      // tay cầm vũ khí thủ sẵn bên hông, chờ đâm / xé
      tx = sgn * 0.5 * L; ty = R.shoulder[sd].y - 0.3 * L; tz = 0.38 * L; plant = 0; curl = 0.9; poleUp = 0.5;
    } else if (sl > 0 && (i === ws || !monster)) {
      // tay cầm vũ khí vung chéo từ trên vai xuống trước mặt (khỉ: đấm thẳng tay ra trước)
      if (monster) {
        const k1 = smooth(clamp(sl / 0.3, 0, 1)), k2 = smooth(clamp((sl - 0.3) / 0.3, 0, 1)), k3 = smooth(clamp((sl - 0.6) / 0.4, 0, 1));
        tx = lerp(lerp(lerp(base.x, -0.78 * L * wm, k1), 0.38 * L * wm, k2), base.x, k3);
        ty = lerp(lerp(lerp(base.y, R.shoulder[sd].y + 0.55 * L, k1), R.shoulder[sd].y - 0.2 * L, k2), base.y, k3);
        tz = lerp(lerp(lerp(base.z, 0.0, k1), 0.85 * L, k2), base.z, k3);
        curl = 0.9; poleUp = 0.7 * (1 - k3);
      } else {
        const k = sl < 0.35 ? smooth(sl / 0.35) : 1 - smooth((sl - 0.35) / 0.65), side = i === 1 ? 1 : 0.35;
        tx = lerp(base.x, sgn * 0.12 * L, k * side); ty = lerp(base.y, R.shoulder[sd].y + 0.05 * L, k * side); tz = lerp(base.z, 0.95 * L, k * side); curl = 1;
        if (i === 0) { tz = lerp(base.z, 0.35 * L, k); }
      }
      plant = 0; snap = true;
    } else if (sl > 0 && monster && i !== ws) {
      // tay kia co lên che ngực trong lúc chém
      tx = 0.45 * L * wm; ty = R.shoulder[sd].y + 0.1 * L; tz = 0.45 * L; plant = 0; curl = 0.7; poleUp = 0.4;
    } else if (c.lungeT > 0) {
      tx = sgn * 0.3 * L; ty = R.shoulder[sd].y + 0.05 * L; tz = 0.95 * L; plant = 0; curl = 0.2;
    } else if (roarK > 0.05) {
      tx = sgn * 0.75 * L; ty = R.shoulder[sd].y + 0.45 * L; tz = 0.25 * L; plant = 0; curl = 0.6 + 0.3 * Math.sin(time * 20 + i); poleUp = 1;
    } else if (opts.emote && i === 1) {
      // vẫy tay chào
      tx = -0.38 * L + Math.sin(time * 11) * 0.16 * L; ty = R.shoulder[sd].y + 0.55 * L; tz = 0.3 * L; plant = 0; poleUp = 1;
    } else if (opts.gun && i === 1 && (!air || opts.gun === 'fp')) {
      // cầm súng cao su đưa ra trước
      tx = -0.12 * L; ty = R.shoulder[sd].y - 0.05 * L; tz = 0.78 * L; plant = 0; curl = 0.8; extraQ = null;
      // góc nhìn thứ nhất: hạ tay xuống góc dưới bên phải để ná không che tầm nhìn
      if (opts.gun === 'fp') { tx = -0.3 * L; ty = R.shoulder[sd].y - 0.3 * L; tz = 0.62 * L; }
    } else if (air) {
      // trên không: vươn tay ra trước khi bay lên, đưa xuống đỡ khi rơi
      const up = clamp(c.vel.y / 6, -1, 1), fl = Math.sin(time * 9 + i * 2) * 0.06 * L;
      tx = sgn * lerp(0.45, 0.38, up) * L; ty = lerp(base.y + 0.25 * L, R.shoulder[sd].y + 0.15 * L, (up + 1) / 2) + fl; tz = lerp(0.55, 0.8, (up + 1) / 2) * L;
      plant = 0; curl = 0.7; poleUp = 0.4;
    } else if (stun) {
      tx = sgn * (Math.abs(base.x) + 0.2 * L); tz = base.z + 0.15 * L; plant = 1;
    } else if (ground && moving) {
      // đi bằng tay: tay chống, đứng yên trên sàn trong lúc thân lao qua, rồi vung lên trước
      const off = lerp(0.5, 0.12, runK);
      const ph = frac(gait + i * off);
      const D = lerp(0.62, 0.45, runK);
      const f = 1.2 + sp * (monster ? 0.3 : 0.36);
      const Amax = (monster ? 0.42 : 0.46) * L;
      const A = Math.min(Amax, sp * D / (2 * f));
      const reach = R.shoulder[sd].y * 0.2;
      let s;
      if (ph < D) { s = 1 - 2 * ph / D; plant = 1; }
      else { const k = smooth((ph - D) / (1 - D)); s = -1 + 2 * k; plant = 0; const lift = Math.sin(Math.PI * k); ty += lift * lerp(0.12, 0.2, runK) * L; curl = lift * 0.6; }
      // đặt tay theo hướng đang chạy (đi ngang thì tay chống ngang)
      const fwdBias = lerp(0.12, 0.28, runK) * L;
      tx = base.x + vlx * (A * s) + sgn * runK * 0.04 * L; tz = base.z + vlz * (A * s) + fwdBias * vlz;
      void reach;
      // bàn tay đã chống xuống thì đứng yên trên sàn (không trượt), thân đi qua rồi mới nhấc lên
      if (plant >= 1) {
        if (!hd.locked) { hd.lock.set(tx, ty, tz); o.localToWorld(hd.lock); hd.locked = true; U.tap = (U.tap || 0) + 1; hd.dip = 1; }
        t.copy(hd.lock); o.worldToLocal(t);
        const dx = t.x - R.shoulder[sd].x, dz = t.z - R.shoulder[sd].z;
        if (Math.hypot(dx, dz) > 0.95 * L || t.z < base.z - 1.1 * L) hd.locked = false; else { tx = t.x; tz = t.z; locked = true; }
      } else hd.locked = false;
      if (plant >= 1) curl = -0.12;
    } else {
      // đứng: tay chống nhẹ, ngón nhấp nhổm
      tz = base.z + 0.05 * L; tx = base.x * 1.05;
      curl = Math.max(0, Math.sin(time * 1.3 + i * 2 + c.id)) * 0.25;
    }
    // tay cầm vũ khí chống xuống bằng nắm đấm (đốt ngón chạm sàn) nên cổ tay nâng cao hơn
    const kn = U.gripKnuckle && U.gripKnuckle[sd] || 0;
    if (kn > 0) ty += KNUCKLE_LIFT * R.s * kn * clamp(plant, 0, 1);
    // làm mượt điểm đích (đổi tư thế không bị giật)
    t.set(tx, ty, tz);
    if (!hd.init) { hd.cur.copy(t); hd.init = true; }
    const rate = snap ? 40 : plant > 0.5 && ground ? 30 : 18;
    if (locked) hd.cur.copy(t); else hd.cur.lerp(t, kexp(rate, dt));
    hd.plant = lerp(hd.plant, plant, kexp(14, dt)); hd.wall = lerp(hd.wall, wall, kexp(10, dt));
    hd.curl = lerp(hd.curl || 0, curl, kexp(12, dt));
    hd.dip = Math.max(0, hd.dip - dt * 7);
    // hướng khuỷu: ra ngoài và ra sau; khi giơ tay lên thì chĩa xuống
    tmp2.copy(R['pole' + sd]); tmp2.y -= poleUp * 0.8; tmp2.normalize();
    tmp2.applyQuaternion(wrapQ);
    t.copy(hd.cur); o.localToWorld(t);
    solveArm(U, sd, t, tmp2);
    orientPalm(U, sd, wrapQ, hd.plant, hd.wall, extraQ);
    // nắm đấm cầm vũ khí: lật bàn tay để mặt lưng ngón tay úp xuống sàn, lòng bàn tay quay vào thân
    if (kn > 0 && hd.plant > 0.01) { U.bones['Palm' + sd].quaternion.multiply(q1.setFromAxisAngle(X, KNUCKLE_ROT * kn * hd.plant * (1 - hd.wall))); }
    curlFingers(U, sd, hd.curl);
  }
  syncLinks(U);
}

// điểm gắn đồ vào bàn tay phải (cho súng cao su)
export function rigHand(o, sd = 'R') { return o.userData.bones && o.userData.bones['Palm' + sd]; }
