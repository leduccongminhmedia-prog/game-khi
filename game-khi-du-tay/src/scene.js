// Phần nhìn của map: vân vẽ bằng canvas, gộp khối theo vật liệu, đèn, cổng, trạm điện, súng, chuối
import * as THREE from 'three';
import { mergeGeometries } from 'three/examples/jsm/utils/BufferGeometryUtils.js';
import { makeSlingshot } from './actors.js';
import { T } from './i18n.js';

function canvasTex(w, h, draw, rep = true) {
  const c = document.createElement('canvas'); c.width = w; c.height = h;
  const x = c.getContext('2d');
  if (x) { try { draw(x, w, h); } catch (e) { } }
  const t = new THREE.CanvasTexture(c);
  if (rep) { t.wrapS = t.wrapT = THREE.RepeatWrapping; }
  t.colorSpace = THREE.SRGBColorSpace; t.anisotropy = 4;
  return t;
}
function noise(x, w, h, base, amt, n = 2500) {
  x.fillStyle = base; x.fillRect(0, 0, w, h);
  for (let i = 0; i < n; i++) { const v = (Math.random() - 0.5) * amt; x.fillStyle = v > 0 ? `rgba(255,255,255,${v})` : `rgba(0,0,0,${-v})`; x.fillRect(Math.random() * w, Math.random() * h, 1 + Math.random() * 3, 1 + Math.random() * 3); }
}
function corrugated(col) {
  return canvasTex(128, 128, (x, w, h) => {
    noise(x, w, h, col, 0.12, 900);
    for (let i = 0; i < w; i += 8) { const g = x.createLinearGradient(i, 0, i + 8, 0); g.addColorStop(0, 'rgba(0,0,0,0.25)'); g.addColorStop(0.5, 'rgba(255,255,255,0.12)'); g.addColorStop(1, 'rgba(0,0,0,0.25)'); x.fillStyle = g; x.fillRect(i, 0, 8, h); }
    x.fillStyle = 'rgba(80,40,10,0.25)'; for (let i = 0; i < 12; i++) x.fillRect(Math.random() * w, Math.random() * h, 3 + Math.random() * 14, 2 + Math.random() * 30);
  });
}
export function makeMaterials() {
  const M = {};
  const S = (key, map, o = {}) => { M[key] = new THREE.MeshStandardMaterial(Object.assign({ map, roughness: 0.9, metalness: 0 }, o)); };
  S('asphalt', canvasTex(256, 256, (x, w, h) => { noise(x, w, h, '#3b3d40', 0.25, 6000); x.strokeStyle = 'rgba(0,0,0,0.35)'; x.lineWidth = 2; for (let i = 0; i < 6; i++) { x.beginPath(); let px = Math.random() * w, py = Math.random() * h; x.moveTo(px, py); for (let k = 0; k < 6; k++) { px += (Math.random() - 0.5) * 50; py += (Math.random() - 0.5) * 50; x.lineTo(px, py); } x.stroke(); } }));
  S('brick', canvasTex(256, 128, (x, w, h) => { x.fillStyle = '#6b6158'; x.fillRect(0, 0, w, h); for (let r = 0; r < 8; r++) for (let c = -1; c < 9; c++) { const ox = (r % 2) * 16; const v = 90 + Math.random() * 40 | 0; x.fillStyle = `rgb(${v + 50},${v - 30},${v - 50})`; x.fillRect(c * 32 + ox + 1, r * 16 + 1, 30, 14); } noise(x, w, h, 'rgba(0,0,0,0)', 0.15, 1500); }));
  S('concrete', canvasTex(256, 256, (x, w, h) => { noise(x, w, h, '#8f8c86', 0.18, 5000); x.strokeStyle = 'rgba(0,0,0,0.2)'; x.strokeRect(0, 0, w, h); }));
  S('metalWall', corrugated('#5d6b78'), { metalness: 0.3, roughness: 0.7 });
  S('shelf', canvasTex(128, 128, (x, w, h) => { x.fillStyle = '#2f3b4a'; x.fillRect(0, 0, w, h); x.fillStyle = '#d9822b'; x.fillRect(0, 0, w, 10); x.fillRect(0, 60, w, 10); x.fillRect(0, 118, w, 10); x.fillStyle = '#8a6a44'; for (let i = 0; i < 6; i++) x.fillRect(8 + i * 20, 14 + Math.random() * 10, 16, 44); for (let i = 0; i < 6; i++) x.fillRect(6 + i * 20, 74 + Math.random() * 10, 16, 42); }), { roughness: 0.8 });
  S('metal', canvasTex(128, 128, (x, w, h) => { noise(x, w, h, '#4a4e54', 0.2, 1500); x.strokeStyle = 'rgba(255,255,255,0.08)'; for (let i = 0; i < w; i += 16) { x.beginPath(); x.moveTo(i, 0); x.lineTo(i + 16, h); x.stroke(); } }), { metalness: 0.5, roughness: 0.6 });
  S('crate', canvasTex(128, 128, (x, w, h) => { noise(x, w, h, '#8a6237', 0.18, 1500); x.fillStyle = 'rgba(0,0,0,0.3)'; for (let i = 0; i < h; i += 21) x.fillRect(0, i, w, 2); x.fillStyle = '#6b4826'; x.fillRect(0, 0, w, 10); x.fillRect(0, h - 10, w, 10); x.fillRect(0, 0, 10, h); x.fillRect(w - 10, 0, 10, h); x.save(); x.translate(w / 2, h / 2); x.rotate(Math.PI / 4); x.fillRect(-90, -6, 180, 12); x.restore(); }));
  for (const [k, c] of [['contRed', '#9c3328'], ['contBlue', '#2d5a8c'], ['contGreen', '#3e7a46'], ['contYellow', '#c89a2a']]) S(k, corrugated(c), { metalness: 0.25, roughness: 0.75 });
  S('tile', canvasTex(128, 128, (x, w, h) => { for (let i = 0; i < 4; i++) for (let j = 0; j < 4; j++) { x.fillStyle = (i + j) % 2 ? '#b9b2a3' : '#a39b8c'; x.fillRect(i * 32, j * 32, 32, 32); } noise(x, w, h, 'rgba(0,0,0,0)', 0.1, 800); }));
  S('plaster', canvasTex(128, 128, (x, w, h) => { noise(x, w, h, '#c8bfa8', 0.1, 2000); x.fillStyle = '#7d6e58'; x.fillRect(0, h - 14, w, 14); x.fillStyle = 'rgba(60,50,30,0.2)'; for (let i = 0; i < 5; i++) x.fillRect(Math.random() * w, Math.random() * h * 0.7, 4, 20 + Math.random() * 40); }));
  S('wood', canvasTex(128, 64, (x, w, h) => { noise(x, w, h, '#6e4a2c', 0.15, 900); x.strokeStyle = 'rgba(0,0,0,0.2)'; for (let i = 0; i < h; i += 6) { x.beginPath(); x.moveTo(0, i); x.bezierCurveTo(w / 3, i + 3, 2 * w / 3, i - 3, w, i); x.stroke(); } }));
  S('truck', canvasTex(128, 128, (x, w, h) => { noise(x, w, h, '#d6d4ce', 0.12, 1200); x.fillStyle = '#2b6d9e'; x.fillRect(0, h * 0.55, w, 12); x.fillStyle = 'rgba(80,50,20,0.25)'; for (let i = 0; i < 10; i++) x.fillRect(Math.random() * w, h * 0.7 + Math.random() * 30, 10, 20); }), { roughness: 0.6 });
  S('truckCab', canvasTex(64, 64, (x, w, h) => { noise(x, w, h, '#a3332a', 0.12, 500); x.fillStyle = '#25313a'; x.fillRect(6, 6, w - 12, 22); }), { roughness: 0.5, metalness: 0.2 });
  backroomsMaterials(M);
  S('tank', canvasTex(128, 64, (x, w, h) => { noise(x, w, h, '#a9afb5', 0.12, 1000); x.fillStyle = '#c9a227'; x.fillRect(0, 26, w, 10); }), { metalness: 0.6, roughness: 0.45 });
  return M;
}

export function buildMapVisual(src, M, glb) {
  const g = new THREE.Group();
  if (src.root) { g.add(src.root); return g; }
  if (src.l0) return buildLevel0Visual(src, M, glb);
  if (src.look === 'backrooms') return buildBackroomsVisual(src, M);
  for (const [k, geos] of Object.entries(src.parts)) {
    const geo = mergeGeometries(geos, false); const m = new THREE.Mesh(geo, M[k] || M.concrete);
    m.castShadow = k !== 'asphalt' && k !== 'tile'; m.receiveShadow = true; g.add(m);
  }
  const pole = new THREE.MeshStandardMaterial({ color: 0x2c2f33, metalness: 0.5, roughness: 0.5 }), bulb = new THREE.MeshBasicMaterial({ color: 0xffe2a8 });
  let lights = 0;
  for (const d of src.deco) if (d.type === 'lamp') {
    const p = new THREE.Mesh(new THREE.CylinderGeometry(0.08, 0.12, 6, 6), pole); p.position.set(d.p.x, 3, d.p.z); p.castShadow = true; g.add(p);
    const arm = new THREE.Mesh(new THREE.BoxGeometry(1.2, 0.1, 0.1), pole); arm.position.set(d.p.x + 0.5, 6, d.p.z); g.add(arm);
    const b = new THREE.Mesh(new THREE.BoxGeometry(0.5, 0.12, 0.3), bulb); b.position.set(d.p.x + 1, 5.92, d.p.z); g.add(b);
    if (lights++ < 6) { const L = new THREE.PointLight(0xffc98a, 18, 22, 1.6); L.position.set(d.p.x + 1, 5.6, d.p.z); g.add(L); }
  }
  return g;
}

// cổng thoát: song sắt trượt sang bên khi mở
export function makeGates(world) {
  const out = [];
  const bar = new THREE.MeshStandardMaterial({ color: 0x5a5f66, metalness: 0.7, roughness: 0.4 });
  const red = new THREE.MeshBasicMaterial({ color: 0xff3322 }), green = new THREE.MeshBasicMaterial({ color: 0x33ff66 });
  for (const b of world.blockers) {
    const e = b.exit, gate = new THREE.Group(), tan = new THREE.Vector3(-e.out.z, 0, e.out.x);
    const n = Math.round(e.w / 0.35);
    for (let i = 0; i <= n; i++) { const m = new THREE.Mesh(new THREE.CylinderGeometry(0.05, 0.05, 4.8, 6), bar); m.position.set((i / n - 0.5) * e.w, 2.4, 0); m.castShadow = true; gate.add(m); }
    for (const y of [0.3, 2.4, 4.6]) { const m = new THREE.Mesh(new THREE.BoxGeometry(e.w, 0.14, 0.12), bar); m.position.set(0, y, 0); gate.add(m); }
    const holder = new THREE.Group(); holder.position.copy(e.p); holder.rotation.y = Math.atan2(-tan.z, tan.x); holder.add(gate);
    const lamp = new THREE.Mesh(new THREE.SphereGeometry(0.22, 10, 8), red); lamp.position.set(0, 5.2, 0.6); holder.add(lamp);
    const sign = makeLabel(T('LỐI RA'), '#ffdf6b', 256, 64); sign.position.set(0, 5.75, 0.62); sign.scale.set(2.2, 0.55, 1); holder.add(sign);
    out.push({ holder, gate, lamp, red, green, open: 0, w: e.w });
  }
  return out;
}
export function makeLabel(text, color, w = 256, h = 64) {
  const t = canvasTex(w, h, (x) => { x.fillStyle = 'rgba(10,10,14,0.85)'; x.fillRect(0, 0, w, h); x.fillStyle = color; x.font = 'bold 40px Segoe UI, Arial, sans-serif'; x.textAlign = 'center'; x.textBaseline = 'middle'; x.fillText(text, w / 2, h / 2 + 2); }, false);
  return new THREE.Mesh(new THREE.PlaneGeometry(1, 1), new THREE.MeshBasicMaterial({ map: t, transparent: true, side: THREE.DoubleSide }));
}

// trạm điện cần sửa
export function makeStation() {
  const g = new THREE.Group();
  const box = new THREE.Mesh(new THREE.BoxGeometry(1.1, 1.6, 0.6), new THREE.MeshStandardMaterial({ color: 0x6d7377, metalness: 0.4, roughness: 0.6 }));
  box.position.y = 0.8; box.castShadow = true; g.add(box);
  const stripe = new THREE.Mesh(new THREE.BoxGeometry(1.12, 0.14, 0.62), new THREE.MeshStandardMaterial({ color: 0xe0b020 })); stripe.position.y = 1.45; g.add(stripe);
  const light = new THREE.Mesh(new THREE.SphereGeometry(0.1, 8, 6), new THREE.MeshBasicMaterial({ color: 0xff3322 })); light.position.set(0, 1.25, 0.32); g.add(light);
  const bar = new THREE.Mesh(new THREE.BoxGeometry(0.8, 0.08, 0.02), new THREE.MeshBasicMaterial({ color: 0x33ff66 })); bar.position.set(0, 1.0, 0.31); bar.scale.x = 0.001; g.add(bar);
  const icon = makeLabel(T('⚡ TRẠM ĐIỆN'), '#ffd23a', 256, 64); icon.position.y = 2.2; icon.scale.set(1.6, 0.4, 1); g.add(icon);
  g.userData = { light, bar, icon };
  return g;
}

export function makePickupVis() {
  const g = new THREE.Group();
  const stand = new THREE.Mesh(new THREE.CylinderGeometry(0.3, 0.36, 0.5, 10), new THREE.MeshStandardMaterial({ color: 0x55402a })); stand.position.y = 0.25; stand.castShadow = true; g.add(stand);
  const s = makeSlingshot(); s.scale.setScalar(1.8); s.position.y = 0.85; g.add(s);
  const ring = new THREE.Mesh(new THREE.RingGeometry(0.45, 0.6, 24), new THREE.MeshBasicMaterial({ color: 0xffcc33, transparent: true, opacity: 0.6, side: THREE.DoubleSide })); ring.rotation.x = -Math.PI / 2; ring.position.y = 0.03; g.add(ring);
  g.userData = { s, ring };
  return g;
}

// thùng gom chuối: thùng gỗ có miệng phễu, cột sáng xanh lá để thấy từ xa
export function makeBin() {
  const g = new THREE.Group();
  const wood = new THREE.MeshStandardMaterial({ color: 0x6a4a2a, roughness: 0.8 }), band = new THREE.MeshStandardMaterial({ color: 0x3a3a3a, metalness: 0.6, roughness: 0.4 });
  const box = new THREE.Mesh(new THREE.BoxGeometry(1.0, 0.8, 1.0), wood); box.position.y = 0.4; box.castShadow = true; g.add(box);
  for (const y of [0.15, 0.65]) { const b = new THREE.Mesh(new THREE.BoxGeometry(1.04, 0.07, 1.04), band); b.position.y = y; g.add(b); }
  const fun = new THREE.Mesh(new THREE.CylinderGeometry(0.55, 0.3, 0.3, 12, 1, true), band); fun.position.y = 0.95; g.add(fun);
  const glow = new THREE.MeshBasicMaterial({ color: 0x5ad06e, transparent: true, opacity: 0.18, depthWrite: false, side: THREE.DoubleSide });
  const beam = new THREE.Mesh(new THREE.CylinderGeometry(0.5, 0.5, 6, 16, 1, true), glow); beam.position.y = 3.1; g.add(beam);
  const ring = new THREE.Mesh(new THREE.RingGeometry(1.2, 1.45, 28), new THREE.MeshBasicMaterial({ color: 0x5ad06e, transparent: true, opacity: 0.55, side: THREE.DoubleSide })); ring.rotation.x = -Math.PI / 2; ring.position.y = 0.03; g.add(ring);
  g.userData = { beam, ring };
  return g;
}

let bananaGeo = null;
export function makeBanana() {
  if (!bananaGeo) {
    const curve = new THREE.QuadraticBezierCurve3(new THREE.Vector3(-0.22, 0.1, 0), new THREE.Vector3(0, -0.12, 0), new THREE.Vector3(0.22, 0.1, 0));
    bananaGeo = new THREE.TubeGeometry(curve, 10, 0.06, 6, false);
  }
  const m = new THREE.Mesh(bananaGeo, new THREE.MeshStandardMaterial({ color: 0xffd23a, emissive: 0x6a4a00, roughness: 0.5 }));
  m.castShadow = true;
  // quầng sáng để thấy chuối từ xa
  if (!glowTex) {
    const c = document.createElement('canvas'); c.width = c.height = 64; const x = c.getContext('2d');
    if (x && x.createRadialGradient) { const g = x.createRadialGradient(32, 32, 0, 32, 32, 32); g.addColorStop(0, 'rgba(255,230,120,0.9)'); g.addColorStop(0.4, 'rgba(255,200,60,0.35)'); g.addColorStop(1, 'rgba(255,200,60,0)'); x.fillStyle = g; x.fillRect(0, 0, 64, 64); }
    glowTex = new THREE.CanvasTexture(c);
  }
  const gl = new THREE.Sprite(new THREE.SpriteMaterial({ map: glowTex, transparent: true, depthWrite: false, blending: THREE.AdditiveBlending }));
  gl.scale.set(0.9, 0.9, 1);
  const g = new THREE.Group(); g.add(m); g.add(gl);
  return g;
}
let glowTex = null;

// ---------------- Hành lang vàng (kiểu Backrooms): giấy dán tường vàng, thảm ẩm, trần ô vuông, đèn tuýp
function rnd(a, b) { return a + Math.random() * (b - a); }
function backroomsMaterials(M) {
  const L = (key, map, o = {}) => { M[key] = new THREE.MeshLambertMaterial(Object.assign({ map, vertexColors: true }, o)); };
  const paper = canvasTex(256, 256, (x, w, h) => {
    x.fillStyle = '#cdbb6a'; x.fillRect(0, 0, w, h);
    // sọc dọc mờ và hoạ tiết lặp nhỏ
    for (let i = 0; i < w; i += 16) { x.fillStyle = i % 32 ? 'rgba(255,240,170,0.10)' : 'rgba(120,100,30,0.10)'; x.fillRect(i, 0, 8, h); }
    x.fillStyle = 'rgba(140,115,40,0.16)';
    for (let j = 0; j < h; j += 32) for (let i = (j / 32 % 2) * 8; i < w; i += 16) { x.beginPath(); x.moveTo(i + 4, j + 8); x.lineTo(i + 7, j + 14); x.lineTo(i + 4, j + 20); x.lineTo(i + 1, j + 14); x.closePath(); x.fill(); }
    noise(x, w, h, 'rgba(0,0,0,0)', 0.07, 2500);
    for (let k = 0; k < 4; k++) { const g = x.createRadialGradient(0, 0, 0, 0, 0, 1); g.addColorStop(0, 'rgba(110,85,30,0.18)'); g.addColorStop(1, 'rgba(110,85,30,0)'); x.save(); x.translate(rnd(0, w), rnd(0, h)); x.scale(rnd(15, 45), rnd(30, 90)); x.fillStyle = g; x.fillRect(-1, -1, 2, 2); x.restore(); }
  });
  L('wallpaper', paper);
  // chân tường gỗ sẫm ở 13 cm dưới cùng, tính theo độ cao thật nên không lặp theo vân
  M.wallpaper.onBeforeCompile = sh => {
    sh.vertexShader = sh.vertexShader.replace('#include <common>', '#include <common>\nvarying float vWY;').replace('#include <begin_vertex>', '#include <begin_vertex>\nvWY = (modelMatrix * vec4(transformed, 1.0)).y;');
    sh.fragmentShader = sh.fragmentShader.replace('#include <common>', '#include <common>\nvarying float vWY;').replace('#include <map_fragment>', '#include <map_fragment>\nif (vWY < 0.13) diffuseColor.rgb = vec3(0.36, 0.28, 0.16) * (0.85 + 0.15 * step(0.11, vWY));');
  };
  L('exitWall', paper, { color: 0xd9cfa0 });
  L('wallTop', canvasTex(64, 64, (x, w, h) => noise(x, w, h, '#a8975a', 0.12, 500)));
  // nẹp gỗ sẫm phủ đỉnh vách Tầng 0 (đứng được), vân gỗ chạy dọc để không còn là dải vàng trơn
  L('wallCap', canvasTex(128, 128, (x, w, h) => {
    noise(x, w, h, '#5a4428', 0.14, 2600);
    for (let i = 0; i < h; i += 2) { x.fillStyle = 'rgba(' + (i % 6 ? '30,20,8,0.10' : '160,120,70,0.10') + ')'; x.fillRect(0, i + Math.sin(i * 0.7) * 1.5, w, 1); }
    for (let i = 0; i < h; i += 32) { x.fillStyle = 'rgba(20,12,4,0.55)'; x.fillRect(0, i, w, 2); }
  }));
  L('partition', canvasTex(128, 128, (x, w, h) => { noise(x, w, h, '#a39a7c', 0.12, 1500); for (let i = 0; i < h; i += 4) { x.fillStyle = 'rgba(0,0,0,0.05)'; x.fillRect(0, i, w, 2); } x.fillStyle = '#6e6656'; x.fillRect(0, 0, 4, h); x.fillRect(w - 4, 0, 4, h); }));
  L('cardboard', canvasTex(128, 128, (x, w, h) => { noise(x, w, h, '#b08a55', 0.14, 1200); x.fillStyle = 'rgba(200,180,140,0.55)'; x.fillRect(0, 58, w, 12); x.fillStyle = 'rgba(60,40,20,0.35)'; x.fillRect(0, 0, w, 3); x.fillRect(0, 0, 3, h); x.font = 'bold 18px Arial'; x.fillText('↑↑', 90, 30); }));
  // thảm: mỗi ô 4.5 m có vũng sáng ở giữa (ngay dưới đèn), vệt ẩm loang
  L('carpet', canvasTex(512, 512, (x, w, h) => {
    noise(x, w, h, '#8d7a45', 0.16, 26000);
    const g = x.createRadialGradient(w / 2, h / 2, 10, w / 2, h / 2, w * 0.62); g.addColorStop(0, 'rgba(255,240,180,0.28)'); g.addColorStop(0.5, 'rgba(255,240,180,0.08)'); g.addColorStop(1, 'rgba(40,30,10,0.18)');
    x.fillStyle = g; x.fillRect(0, 0, w, h);
    for (let k = 0; k < 3; k++) { const s = x.createRadialGradient(0, 0, 0, 0, 0, 1); s.addColorStop(0, 'rgba(70,55,25,0.22)'); s.addColorStop(1, 'rgba(70,55,25,0)'); x.save(); x.translate(rnd(0, w), rnd(0, h)); x.rotate(rnd(0, 3)); x.scale(rnd(30, 90), rnd(20, 60)); x.fillStyle = s; x.fillRect(-1, -1, 2, 2); x.restore(); }
  }));
  M.ceiling = new THREE.MeshLambertMaterial({ map: canvasTex(128, 128, (x, w, h) => { noise(x, w, h, '#cfc7a8', 0.08, 1500); x.fillStyle = 'rgba(80,70,40,0.5)'; x.fillRect(0, 0, w, 3); x.fillRect(0, 0, 3, h); for (let i = 0; i < 60; i++) { x.fillStyle = 'rgba(90,80,50,0.25)'; x.fillRect(rnd(0, w), rnd(0, h), 2, 2); } }) });
  M.panelOn = new THREE.MeshBasicMaterial({ color: 0xfff6d8, toneMapped: false });
  M.panelOff = new THREE.MeshLambertMaterial({ color: 0x8a8676 });
}
function buildBackroomsVisual(src, M) {
  const g = new THREE.Group();
  for (const [k, geos] of Object.entries(src.parts)) {
    const geo = mergeGeometries(geos, false); const m = new THREE.Mesh(geo, M[k] || M.wallpaper);
    m.matrixAutoUpdate = false; g.add(m);
  }
  const b = src.bounds, W = b.max.x - b.min.x, D = b.max.z - b.min.z;
  // trần: một mặt phẳng úp xuống, ô vuông 1.5 m
  const cg = new THREE.PlaneGeometry(W, D); cg.rotateX(Math.PI / 2); cg.translate((b.min.x + b.max.x) / 2, src.ceil, (b.min.z + b.max.z) / 2);
  M.ceiling.map.repeat.set(W / 1.5, D / 1.5);
  const ceil = new THREE.Mesh(cg, M.ceiling); ceil.matrixAutoUpdate = false; g.add(ceil);
  // đèn tuýp: gộp bằng instancing (một lệnh vẽ cho cả trăm bóng)
  const pg = new THREE.BoxGeometry(1.25, 0.05, 0.62);
  const on = src.panels.filter(p => p.s === 'on'), off = src.panels.filter(p => p.s === 'off'), fl = src.panels.filter(p => p.s === 'flick');
  const mat4 = new THREE.Matrix4();
  const inst = (list, mat) => { const im = new THREE.InstancedMesh(pg, mat, Math.max(1, list.length)); list.forEach((p, i) => { mat4.makeTranslation(p.x, src.ceil - 0.02, p.z); im.setMatrixAt(i, mat4); }); im.count = list.length; g.add(im); return im; };
  inst(on, M.panelOn); inst(off, M.panelOff);
  const flick = [];
  for (const p of fl) { const m = new THREE.Mesh(pg, new THREE.MeshBasicMaterial({ color: 0xfff6d8, toneMapped: false })); m.position.set(p.x, src.ceil - 0.02, p.z); g.add(m); flick.push({ m, ph: Math.random() * 10, sp: rnd(0.6, 1.6) }); }
  // phòng chờ ngoài cổng: ánh trắng lạnh hơn để nhìn ra lối thoát từ xa
  for (const d of src.deco) if (d.type === 'exitLight') {
    const m = new THREE.Mesh(new THREE.BoxGeometry(3.2, 0.06, 1.2), new THREE.MeshBasicMaterial({ color: 0xd8f0ff, toneMapped: false })); m.position.copy(d.p); g.add(m);
  }
  g.userData.flick = flick;
  return g;
}
// Mô hình Tầng 0 cao 11,6 m tới trần. Cắt vách xuống còn `wall` m để đứng được trên đỉnh,
// đồ trên trần (đèn, viền, tấm trần) nâng lên thêm `dy` m; phần vách nằm trên chỗ cắt bỏ đi.
const L0_H = 11.6, CEIL_MAT = /^(Bezel|Diffuser.*|Louvre|Rim|Shadow|Trim|Unlit|tile)$/;
function cutL0(geo, isCeil, wall, dy) {
  if (!wall) return geo;
  const P = geo.attributes.position.array, U = geo.attributes.uv.array, n = P.length / 9;
  const op = [], ou = [], e = wall + 0.01;
  const p = [0, 0, 0, 0, 0, 0, 0, 0, 0], u = [0, 0, 0, 0, 0, 0];
  for (let t = 0; t < n; t++) {
    let above = 0;
    for (let k = 0; k < 3; k++) { if (P[t * 9 + k * 3 + 1] > e) above++; }
    if (above === 0) { for (let k = 0; k < 9; k++) op.push(P[t * 9 + k]); for (let k = 0; k < 6; k++) ou.push(U[t * 6 + k]); continue; }
    if (isCeil) { if (above < 3) continue; for (let k = 0; k < 9; k++) op.push(P[t * 9 + k] + (k % 3 === 1 ? dy : 0)); for (let k = 0; k < 6; k++) ou.push(U[t * 6 + k]); continue; }
    if (above === 3) continue;
    // tam giác vắt qua chỗ cắt: hạ các đỉnh phía trên xuống, tính lại toạ độ ảnh theo vị trí mới trong mặt phẳng tam giác
    for (let k = 0; k < 9; k++) p[k] = P[t * 9 + k];
    for (let k = 0; k < 6; k++) u[k] = U[t * 6 + k];
    const ax = p[3] - p[0], ay = p[4] - p[1], az = p[5] - p[2], bx = p[6] - p[0], by = p[7] - p[1], bz = p[8] - p[2];
    const d00 = ax * ax + ay * ay + az * az, d01 = ax * bx + ay * by + az * bz, d11 = bx * bx + by * by + bz * bz, den = d00 * d11 - d01 * d01;
    for (let k = 0; k < 3; k++) {
      let x = p[k * 3], y = p[k * 3 + 1], z = p[k * 3 + 2], uu = u[k * 2], vv = u[k * 2 + 1];
      if (y > e && Math.abs(den) > 1e-12) {
        y = wall;
        const cx = x - p[0], cy = y - p[1], cz = z - p[2], d20 = cx * ax + cy * ay + cz * az, d21 = cx * bx + cy * by + cz * bz;
        const w1 = (d11 * d20 - d01 * d21) / den, w2 = (d00 * d21 - d01 * d20) / den, w0 = 1 - w1 - w2;
        uu = w0 * u[0] + w1 * u[2] + w2 * u[4]; vv = w0 * u[1] + w1 * u[3] + w2 * u[5];
      } else if (y > e) y = wall;
      op.push(x, y, z); ou.push(uu, vv);
    }
  }
  if (!op.length) return null;
  const g = new THREE.BufferGeometry();
  g.setAttribute('position', new THREE.Float32BufferAttribute(op, 3)); g.setAttribute('uv', new THREE.Float32BufferAttribute(ou, 2));
  return g;
}
// Map Tầng 0: hai bản của mô hình gộp theo vật liệu (chừng hai chục lệnh vẽ cho cả map), cộng tường và đồ của mình
const L0_HIDE = new Set(['02_Perimeter', 'Roof']);
let l0Paper = null;
function buildLevel0Visual(src, M, glb) {
  const g = new THREE.Group();
  if (!l0Paper) {
    const t = new THREE.TextureLoader().load('mdl/l0-wallpaper.jpg');
    t.wrapS = t.wrapT = THREE.RepeatWrapping; t.colorSpace = THREE.SRGBColorSpace; t.anisotropy = 4;
    l0Paper = { paper: new THREE.MeshBasicMaterial({ map: t, vertexColors: true, color: 0xe2dca8, toneMapped: false }), base: new THREE.MeshBasicMaterial({ color: 0x3a2a14, toneMapped: false }) };
  }
  const mat = k => k === 'l0paper' ? l0Paper.paper : k === 'l0base' ? l0Paper.base : (M[k] || M.wallpaper);
  const addParts = bag => { for (const [k, geos] of Object.entries(bag)) { const m = new THREE.Mesh(mergeGeometries(geos, false), mat(k)); m.matrixAutoUpdate = false; g.add(m); } };
  addParts(src.parts);
  const flick = [];
  if (glb) {
    glb.updateMatrixWorld(true);
    const buckets = new Map(), T = new THREE.Matrix4(), W = new THREE.Matrix4();
    let li = 0;
    const walk = (o, light) => {
      if (L0_HIDE.has(o.name)) return;
      if (/^Light_/.test(o.name)) light = li++;
      if (o.isMesh) {
        const ms = Array.isArray(o.material) ? o.material : [o.material];
        const groups = o.geometry.groups.length ? o.geometry.groups : [{ start: 0, count: o.geometry.index ? o.geometry.index.count : o.geometry.attributes.position.count, materialIndex: 0 }];
        for (const gr of groups) {
          const m0 = ms[gr.materialIndex] || ms[0];
          let key = m0.uuid, m = m0;
          if (m0.name === 'Diffuser_Failing') { key = 'fail' + (light % 3); }
          if (!buckets.has(key)) buckets.set(key, { m: key.startsWith('fail') ? m0.clone() : m, list: [] });
          let geo = o.geometry; if (groups.length > 1) { geo = geo.clone(); geo.setDrawRange(0, Infinity); const idx = geo.index; if (idx) { geo.setIndex(Array.from(idx.array.slice(gr.start, gr.start + gr.count))); } }
          buckets.get(key).list.push({ geo, mw: o.matrixWorld });
        }
      }
      for (const c of o.children) walk(c, light);
    };
    walk(glb, -1);
    for (const [key, b] of buckets) {
      const geos = [];
      for (const cp of src.l0.copies) {
        T.makeRotationY(cp.rot).setPosition(cp.x, 0, cp.z);
        for (const it of b.list) {
          const src0 = it.geo.index ? it.geo.toNonIndexed() : it.geo;
          const out = new THREE.BufferGeometry();
          out.setAttribute('position', src0.attributes.position.clone());
          const uv = src0.attributes.uv; out.setAttribute('uv', uv ? uv.clone() : new THREE.BufferAttribute(new Float32Array(src0.attributes.position.count * 2), 2));
          W.multiplyMatrices(T, it.mw); out.applyMatrix4(W);
          const cut = cutL0(out, CEIL_MAT.test(b.m.name || ''), src.l0.wall, src.ceil - L0_H); if (cut) geos.push(cut);
        }
      }
      b.m.toneMapped = false; // ánh sáng đã vẽ sẵn vào ảnh, giữ nguyên màu
      if (!geos.length) continue;
      const mesh = new THREE.Mesh(mergeGeometries(geos, false), b.m); mesh.matrixAutoUpdate = false; g.add(mesh);
      if (key.startsWith('fail')) flick.push({ m: mesh, ph: Math.random() * 10, sp: 0.6 + Math.random(), base: b.m.color.clone() });
    }
  } else {
    addParts(src.fallback);
    const b = src.bounds, cg = new THREE.PlaneGeometry(b.max.x - b.min.x, b.max.z - b.min.z); cg.rotateX(Math.PI / 2); cg.translate(0, src.ceil, 0);
    g.add(new THREE.Mesh(cg, M.ceiling));
  }
  // trần ở chỗ nối hai bản và phòng chờ ngoài cổng
  for (const [x0, z0, x1, z1, y] of src.ceilRects) { const cg = new THREE.PlaneGeometry(x1 - x0, z1 - z0); cg.rotateX(Math.PI / 2); cg.translate((x0 + x1) / 2, y, (z0 + z1) / 2); const m = new THREE.Mesh(cg, M.ceiling); m.matrixAutoUpdate = false; g.add(m); }
  for (const d of src.deco) if (d.type === 'exitLight') {
    const m = new THREE.Mesh(new THREE.BoxGeometry(3.2, 0.06, 1.2), new THREE.MeshBasicMaterial({ color: 0xd8f0ff, toneMapped: false })); m.position.copy(d.p); g.add(m);
  }
  g.userData.flick = flick;
  return g;
}
// cập nhật đèn chập chờn (gọi mỗi khung hình)
export function tickMapVisual(group, t) {
  const v = group && group.children[0] && group.children[0].userData.flick; if (!v) return;
  for (const f of v) {
    const x = Math.sin(t * 13 * f.sp + f.ph) + Math.sin(t * 7.3 + f.ph * 2) + (Math.sin(t * 0.7 + f.ph) > 0.6 ? -2 : 0);
    const k = x > -0.6 ? 1 : 0.12;
    if (f.base) f.m.material.color.copy(f.base).multiplyScalar(k); else f.m.material.color.setRGB(k, k * 0.965, k * 0.85);
  }
}
// bóng tròn mờ dưới chân (rẻ hơn nhiều so với bản đồ bóng)
let blobTex = null;
export function makeBlob(size) {
  if (!blobTex) blobTex = canvasTex(64, 64, (x, w, h) => { const g = x.createRadialGradient(32, 32, 2, 32, 32, 31); g.addColorStop(0, 'rgba(0,0,0,0.55)'); g.addColorStop(0.6, 'rgba(0,0,0,0.25)'); g.addColorStop(1, 'rgba(0,0,0,0)'); x.fillStyle = g; x.fillRect(0, 0, w, h); }, false);
  const geo = new THREE.PlaneGeometry(size, size); geo.rotateX(-Math.PI / 2); geo.userData.keep = false;
  const m = new THREE.Mesh(geo, new THREE.MeshBasicMaterial({ map: blobTex, transparent: true, depthWrite: false, polygonOffset: true, polygonOffsetFactor: -2 }));
  m.renderOrder = 1; return m;
}
