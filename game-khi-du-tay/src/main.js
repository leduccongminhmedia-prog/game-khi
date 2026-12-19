// The Deadly Monkey: phần chạy trong trình hiển thị (hình, điều khiển, giao diện, âm thanh)
import * as THREE from 'three';
import { GLTFLoader } from 'three/examples/jsm/loaders/GLTFLoader.js';
import { fromGLTF, makeCollider } from './world.js';
import { buildLevel0 } from './level0.js';
import { buildNav } from './nav.js';
import { setLang, LANG } from './i18n.js';
import { MODES, DIFF, FUR, SKIN, WEAP, NAMES, MONSTER_NAME, BELL, DASH, PEEL, setupWorld, createGame, openExitList } from './game.js';
import { makeRigged, poseRigged, isRigGLB, gripWeapon } from './rig.js';
import { Gore } from './gore.js';
import { makeMonkey, makeMonster, makeSlingshot, wrapGLB, pose } from './actors.js';
import { addXray, setXray, xrayAll } from './xray.js';
import { makeMaterials, buildMapVisual, tickMapVisual, makeBlob, makeGates, makeStation, makePickupVis, makeBanana, makeBin } from './scene.js';
import { Audio } from './audio.js';
import { rayHit, los } from './phys.js';
import { clamp, lerp, mmss, angD, TAU } from './util.js';
import { computeReward } from './rewards.js';
import { Net } from './net/client.js';
import { Online, ONLINE_SCR } from './online.js';
import { makeRemoteGame, onSnapshot, tickRemote } from './net/remote.js';

const $ = id => document.getElementById(id);
const V = (x = 0, y = 0, z = 0) => new THREE.Vector3(x, y, z);

// ---------------- cài đặt và đồ
// Không lưu dữ liệu người chơi trên máy (localStorage). Đã đăng nhập thì cài đặt, đồ và chuối nằm trên máy chủ;
// chưa đăng nhập thì chỉ giữ trong lúc mở game. Bản cũ từng lưu trên máy: đọc một lần để giữ đồ đang mặc rồi xoá.
const save = Object.assign({ coins: 0, fur: 'cocoa', skin: 'maw', weap: 'saw', hat: true, scarf: true, fp: false, vol: 0.8, mus: 0.5, sens: 1, inv: false, qual: 1, lang: 'vi', mutes: [], last: { mode: 'song', role: 'random', diff: 'vua', pl: '10', map: 'tam' } }, takeOldSave());
function takeOldSave() {
  const out = {};
  try {
    const v = JSON.parse(localStorage.getItem('khiDuTay.v2') || 'null') || JSON.parse(localStorage.getItem('khiDuTay.v1') || 'null');
    if (v) {
      for (const k of ['fur', 'skin', 'weap', 'hat', 'scarf', 'fp', 'vol', 'mus', 'sens', 'inv', 'qual', 'lang']) if (v[k] != null) out[k] = v[k];
      if (v.hat == null && v.gear != null) out.hat = out.scarf = v.gear !== false;
    }
    localStorage.removeItem('khiDuTay.v2'); localStorage.removeItem('khiDuTay.v1');
  } catch (e) { }
  return out;
}
function fixSave() {
  save.owned = FUR.map(f => f.id); save.ownedSkin = SKIN.map(k => k.id); save.ownedWeap = WEAP.map(w => w.id);
  if (!FUR.some(f => f.id === save.fur)) save.fur = 'cocoa';
  if (!SKIN.some(k => k.id === save.skin)) save.skin = 'maw';
  if (!WEAP.some(w => w.id === save.weap)) save.weap = 'saw';
  if (!Array.isArray(save.mutes)) save.mutes = [];
}
fixSave();
const gearPic = () => save.hat && save.scarf ? 'gear' : save.hat ? 'hat' : save.scarf ? 'scarf' : 'plain';
function store() { Online.saveSoon(); }
// cài đặt từ máy chủ sau khi đăng nhập
function applySave(sv, user) {
  for (const k in sv) if (k in save) save[k] = sv[k];
  fixSave(); if (user) save.coins = user.coins;
  Audio.setVol(save.vol); Audio.setMusic(save.mus); setLang(save.lang); applyQuality();
  if (S.state === 'menu' && !S.G) refreshShow();
}
const furOf = id => (FUR.find(f => f.id === id) || FUR[0]).c;
const css = n => '#' + n.toString(16).padStart(6, '0');

// ---------------- hình
const canvas = $('c');
const renderer = new THREE.WebGLRenderer({ canvas, antialias: save.qual > 0, powerPreference: 'high-performance', stencil: true });
renderer.outputColorSpace = THREE.SRGBColorSpace;
renderer.toneMapping = THREE.NeutralToneMapping; renderer.toneMappingExposure = 1.0;
renderer.shadowMap.type = THREE.PCFSoftShadowMap;
const scene = new THREE.Scene();
const camera = new THREE.PerspectiveCamera(70, 1, 0.08, 220);
// máu me: xác xé đôi, máu bắn, vết máu trên sàn và tường
const gore = new Gore(scene);
gore.onSfx = (n, p) => Audio.sfx(n, p.x, p.y, p.z);
scene.background = skyTex(); scene.fog = new THREE.Fog(0x2b3047, 28, 95);
const hemi = new THREE.HemisphereLight(0x9fb0d8, 0x3b3128, 1.15); scene.add(hemi);
const sun = new THREE.DirectionalLight(0xffc596, 1.7); sun.position.set(26, 38, 14); sun.castShadow = true;
Object.assign(sun.shadow.camera, { left: -42, right: 42, top: 42, bottom: -42, near: 1, far: 120 }); sun.shadow.bias = -0.0006; sun.shadow.normalBias = 0.04;
scene.add(sun); scene.add(sun.target);
const amb = new THREE.AmbientLight(0x404858, 0.5); scene.add(amb);
const SKY = scene.background;
// ánh sáng theo kiểu map: Hành lang vàng sáng đều từ đèn trần, sương vàng; map của bạn dùng trời chiều như cũ
function setLook(look) {
  if (look === 'backrooms') {
    scene.background = new THREE.Color(0xb3a55f); scene.fog = new THREE.Fog(0xb3a55f, 9, 58);
    hemi.color.set(0xfff0c4); hemi.groundColor.set(0x8a7445); hemi.intensity = 2.3; amb.color.set(0xfff2cc); amb.intensity = 0.55;
    sun.visible = false; renderer.shadowMap.enabled = false;
    camera.far = 70; camera.updateProjectionMatrix(); // sương dày, xa hơn 58 m không thấy gì nên không cần vẽ
  } else {
    scene.background = SKY; scene.fog = new THREE.Fog(0x2b3047, 28, 95);
    hemi.color.set(0x9fb0d8); hemi.groundColor.set(0x3b3128); hemi.intensity = 1.15; amb.color.set(0x404858); amb.intensity = 0.5;
    sun.visible = true; renderer.shadowMap.enabled = save.qual > 0;
    camera.far = 220; camera.updateProjectionMatrix();
  }
  scene.traverse(o => { if (o.material && o.material.needsUpdate !== undefined) o.material.needsUpdate = true; });
}
function skyTex() {
  const c = document.createElement('canvas'); c.width = 4; c.height = 256; const x = c.getContext('2d');
  if (x && x.createLinearGradient) { try { const g = x.createLinearGradient(0, 0, 0, 256); g.addColorStop(0, '#141a33'); g.addColorStop(0.5, '#3d4466'); g.addColorStop(0.78, '#b0705a'); g.addColorStop(1, '#2b3047'); x.fillStyle = g; x.fillRect(0, 0, 4, 256); } catch (e) { } }
  const t = new THREE.CanvasTexture(c); t.colorSpace = THREE.SRGBColorSpace; return t;
}
const basePR = () => { const q = save.qual; return q === 0 ? 0.75 : q === 1 ? Math.min(1, window.devicePixelRatio || 1) : Math.min(1.5, window.devicePixelRatio || 1); };
// tự hạ độ phân giải khi máy không kịp (dưới ~50 khung hình mỗi giây), máy khoẻ lại thì nâng dần lên
const dynRes = { k: 1, t: 0, good: 0 };
function tickDynRes(dt, frameMs) {
  dynRes.ft = dynRes.ft == null ? frameMs : lerp(dynRes.ft, frameMs, 0.08);
  dynRes.t += dt; if (dynRes.t < 1) return; dynRes.t = 0;
  const fps = 1000 / Math.max(1, dynRes.ft);
  let k = dynRes.k;
  if (fps < 50 && k > 0.55) { k = Math.max(0.55, k - (fps < 35 ? 0.15 : 0.08)); dynRes.good = 0; }
  else if (fps > 58) { dynRes.good++; if (dynRes.good >= 3 && k < 1) { k = Math.min(1, k + 0.05); dynRes.good = 0; } }
  else dynRes.good = 0;
  if (Math.abs(k - dynRes.k) > 1e-3) { dynRes.k = k; renderer.setPixelRatio(basePR() * k); resize(); }
}
function applyQuality() {
  const q = save.qual;
  renderer.setPixelRatio(basePR() * dynRes.k);
  renderer.shadowMap.enabled = q > 0 && !(mapCur && mapCur.src.look === 'backrooms');
  const ms = q === 2 ? 2048 : 1024;
  if (sun.shadow.mapSize.x !== ms) { sun.shadow.mapSize.set(ms, ms); if (sun.shadow.map) { sun.shadow.map.dispose(); sun.shadow.map = null; } }
  scene.traverse(o => { if (o.material && o.material.needsUpdate !== undefined) o.material.needsUpdate = true; });
  resize();
}
function resize() {
  const w = window.innerWidth || 1280, h = window.innerHeight || 720;
  renderer.setSize(w, h, false); camera.aspect = w / h; camera.updateProjectionMatrix();
}
window.addEventListener('resize', resize);
const mats = makeMaterials();

// ---------------- model của bạn (thư mục models cạnh tệp .exe)
// models/monster.glb của bạn (nếu có) sẽ thay thân quái mặc định.
// Khỉ con (cub-*.glb) và Quái Khỉ (monster-*.glb) có sẵn xương, đóng gói trong game ở thư mục mdl.
const GLB = { monkey: null, monster: null, map: null, level0: null };
const MDL = {};
const glbNote = [];
async function loadModels(onProg) {
  const loader = new GLTFLoader();
  const get = (url, ms = 6000) => Promise.race([
    loader.loadAsync(url),
    new Promise((_, rej) => setTimeout(() => rej(new Error('timeout')), ms)),
  ]).then(g => g, () => null);
  const one = name => get('models/' + name + '.glb');
  let done = 0; const list = FUR.map(f => 'cub-' + f.id).concat(SKIN.map(k => 'monster-' + k.id), ['saw', 'talons', 'cleaver'].map(w => 'weap-' + w));
  const tick = x => { done++; if (onProg) onProg(done / (list.length + 4)); return x; };
  const mine = Promise.all([one('monkey'), one('monster'), one('map'), get('mdl/level0.glb', 30000)].map(p => p.then(tick)));
  const built = Promise.all(list.map(n => get('mdl/' + n + '.glb', 20000).then(tick)));
  const [[a, b, c, l0], bl] = await Promise.all([mine, built]);
  GLB.monkey = a; GLB.monster = b; GLB.map = c; GLB.level0 = l0;
  list.forEach((n, i) => { if (bl[i] && isRigGLB(bl[i])) MDL[n] = bl[i]; });
  if (a) glbNote.push('khỉ'); if (b) glbNote.push('quái'); if (c) glbNote.push('map');
}

// ---------------- map: dựng va chạm và đường đi cho bot (làm một lần, giữ lại)
const MAPS = {};
function getMap(id) {
  if (MAPS[id]) return MAPS[id];
  let src;
  if (id === 'glb' && GLB.map) src = fromGLTF(GLB.map.scene);
  else { id = 'tam'; if (MAPS.tam) return MAPS.tam; src = buildLevel0(); }
  const col = makeCollider(src);
  const nav = buildNav(col.bvh, src.bounds, 0.5, src.climbMax ?? Infinity);
  const world = setupWorld(src, col, nav);
  const group = new THREE.Group(); group.add(buildMapVisual(src, mats, GLB.level0 && GLB.level0.scene));
  const gates = makeGates(world); for (const g of gates) group.add(g.holder);
  const ctr = src.bounds.getCenter(V()), size = src.bounds.getSize(V());
  return (MAPS[id] = { id, src, world, group, gates, ctr, rad: Math.max(size.x, size.z) / 2 });
}
let mapCur = null;
function useMap(m) {
  if (mapCur === m) return;
  if (mapCur) scene.remove(mapCur.group);
  mapCur = m; scene.add(m.group);
  setLook(m.src.look);
  // Tầng 0 rộng và thoáng hơn: sương mỏng hơn để thấy xa
  if (m.src.l0) { scene.fog.near = 14; scene.fog.far = 78; camera.far = 92; camera.updateProjectionMatrix(); }
  sun.target.position.copy(m.ctr); sun.position.copy(m.ctr).add(V(26, 38, 14));
  const r = Math.max(42, m.rad + 4);
  Object.assign(sun.shadow.camera, { left: -r, right: r, top: r, bottom: -r, far: 140 + r }); sun.shadow.camera.updateProjectionMatrix();
  if (m.src.look !== 'backrooms') scene.fog.far = Math.max(95, m.rad * 2.4);
}

// ---------------- trạng thái chung
const S = {
  state: 'boot', G: null, demo: false, map: null, vis: null, opts: null,
  cam: { yaw: 0, pitch: -0.25, dist: 4.6, shake: 0, tp: V(), cd: 4.6, fov: 70, init: false }, spec: 0, endT: 0, flash: 0, t: 0, locked: false, fps: 0, fpsShow: false,
};
const pend = { jump: false, fire: false, grab: false, lunge: false, roar: false, drop: false, emote: false, slash: false, peel: false, mash: 0 };
const keys = {};

// ---------------- dựng phần nhìn cho một ván
function tintGLB(obj, color, infected) {
  obj.traverse(o => {
    if (!o.isMesh) return;
    const ms = Array.isArray(o.material) ? o.material : [o.material];
    const nm = ms.map(m => {
      const n = (m.name || '').toLowerCase();
      if (infected) { const c = m.clone(); if (c.color) c.color.multiply(new THREE.Color(0x9fd070)); if (c.emissive) c.emissive.set(0x0c1a04); return c; }
      if (color != null && /fur|long|lông/.test(n)) { const c = m.clone(); if (c.color) c.color.set(color); return c; }
      return m;
    });
    o.material = Array.isArray(o.material) ? nm : nm[0];
  });
  return obj;
}
// tô lại vật liệu của model có xương: mắt đỏ phát sáng cho quái, xanh bệnh cho khỉ bị nhiễm, ẩn mũ khi không đội
function dressRig(o, { redEyes, infected, hat, scarf }) {
  if (hat === false || scarf === false) o.traverse(m => { if ((hat === false && /hard.?hat/i.test(m.name)) || (scarf === false && /star.?scarf/i.test(m.name))) m.visible = false; });
  o.traverse(m => {
    if (!m.isMesh) return;
    const mats = Array.isArray(m.material) ? m.material : [m.material];
    const nm = mats.map(x => {
      const n = (x.name || '').toLowerCase();
      if ((redEyes || infected) && /eye/.test(n)) { const c = x.clone(); c.color = new THREE.Color(0x330000); c.emissive = new THREE.Color(infected ? 0x9cff40 : 0xff2a10); c.emissiveIntensity = 2.2; return c; }
      if (infected && /fur|nap|tuft|pelt|guard|leather/.test(n)) { const c = x.clone(); c.color.multiply(new THREE.Color(0x8fd060)); return c; }
      return x;
    });
    m.material = Array.isArray(m.material) ? nm : nm[0];
  });
  return o;
}
// cách cầm từng vũ khí: dao phay và cưa nắm chặt trong tay phải (cán trong lòng bàn tay, chống tay bằng nắm đấm),
// găng ba móng đeo ở tay trái; vũ khí chính quyết định tay nào vung chém
const WGRIP = {
  saw: () => ({ rot: [Math.PI, 0, 0], main: true }),
  cleaver: () => ({ rot: [Math.PI, 0, 0], main: true }),
  talons: only => ({ fist: 0, knuckle: 0, main: only }),
};
function makeCharObj(c) {
  let o;
  const big = c.kind === 'monster' && !c.infected;
  if (big) {
    const sk = c.skin || 'maw', rig = MDL['monster-' + sk] || MDL['monster-maw'] || MDL['monster-black'];
    if (GLB.monster) o = isRigGLB(GLB.monster) ? dressRig(makeRigged(GLB.monster, 2.5), { redEyes: true }) : wrapGLB(GLB.monster, 2.5);
    else if (rig) {
      o = dressRig(makeRigged(rig, 2.4), { redEyes: true });
      // vũ khí: model riêng có cùng bộ xương, gắn theo xương tay của quái
      const w = WEAP.find(x => x.id === c.weap) || WEAP[0];
      for (const part of w.parts) if (MDL['weap-' + part]) gripWeapon(o, MDL['weap-' + part], WGRIP[part](w.parts.length === 1));
    }
    else o = makeMonster();
  } else if (GLB.monkey && isRigGLB(GLB.monkey)) o = dressRig(makeRigged(GLB.monkey, c.infected ? 1.45 : 1.2), { infected: c.infected, hat: c.hat, scarf: c.scarf });
  else if (GLB.monkey) o = tintGLB(wrapGLB(GLB.monkey, c.infected ? 1.35 : 1.2), furOf(c.fur), c.infected);
  else {
    const rig = MDL['cub-' + (c.fur || 'cocoa')] || MDL['cub-cocoa'];
    if (rig) o = dressRig(makeRigged(rig, c.infected ? 1.45 : 1.2), { infected: c.infected, hat: c.hat, scarf: c.scarf });
    else { o = makeMonkey(furOf(c.fur), c.infected); if (c.infected) o.scale.setScalar(1.12); }
  }
  const u = o.userData;
  if (u.rigged) o.traverse(m => { if (m.geometry) m.geometry.userData.keep = true; });
  if (c.kind === 'monkey' || c.infected) {
    const sl = makeSlingshot(); sl.visible = false;
    const el = !u.glb && !u.rigged && u.arms ? u.arms[1].children.find(k => k.isGroup) : null;
    if (el) { sl.position.set(0, -0.62, 0.1); sl.rotation.x = -1.4; el.add(sl); } else { sl.position.set(-0.32, 0.8, 0.35); o.add(sl); }
    u.sling = sl;
  }
  // sao quay khi bị choáng
  const stars = new THREE.Group(); const sm = new THREE.MeshBasicMaterial({ color: 0xffe066 });
  for (let i = 0; i < 4; i++) { const s = new THREE.Mesh(new THREE.OctahedronGeometry(0.08), sm); s.position.set(Math.cos(i / 4 * TAU) * 0.4, 0, Math.sin(i / 4 * TAU) * 0.4); stars.add(s); }
  stars.position.y = (c.kind === 'monster' && !c.infected) ? 2.75 : c.infected ? 1.6 : 1.35; stars.visible = false; o.add(stars); u.stars = stars;
  u.key = c.kind + (c.infected ? 'i' : '');
  addXray(o, [u.sling, stars]);
  return o;
}
function buildVis(G) {
  clearVis();
  const root = new THREE.Group(); scene.add(root);
  const vis = { root, objs: [], tags: [], stations: [], picks: [], coins: [], bins: [], fx: [], prevHold: [], peels: new Map() };
  const tags = $('tags');
  for (const c of G.chars) {
    const o = makeCharObj(c); root.add(o); vis.objs.push(o);
    const bl = makeBlob(c.kind === 'monster' ? 1.6 : 1.0); root.add(bl); vis.blobs = vis.blobs || []; vis.blobs.push(bl);
    const tg = document.createElement('div'); tg.className = 'tag' + (c.kind === 'monster' ? ' q' : ''); tg.textContent = c.name; tags.appendChild(tg); vis.tags.push(tg);
  }
  for (const s of G.tasks) {
    const st = makeStation(); st.position.copy(s.p);
    const ctr = S.map.ctr; st.rotation.y = Math.atan2(ctr.x - s.p.x, ctr.z - s.p.z);
    root.add(st); vis.stations.push(st);
  }
  for (const k of G.coins) { const b = makeBanana(); b.position.copy(k.p); root.add(b); vis.coins.push(b); }
  for (const b of G.bins || []) { const o = makeBin(); o.position.copy(b.p); root.add(o); vis.bins.push(o); }
  for (const g of S.map.gates) { g.open = 0; g.opening = false; g.gate.position.x = 0; g.lamp.material = g.red; }
  return vis;
}
function clearVis() {
  const v = S.vis; if (!v) return;
  scene.remove(v.root);
  v.root.traverse(o => { if (o.geometry && !o.geometry.userData.keep) o.geometry.dispose(); });
  $('tags').innerHTML = '';
  S.vis = null;
}
function syncPicks(G, vis) {
  while (vis.picks.length < G.pickups.length) { const p = makePickupVis(); vis.root.add(p); vis.picks.push(p); }
  vis.picks.forEach((o, i) => { const p = G.pickups[i]; o.visible = !!(p && p.on); if (p) o.position.copy(p.p); });
}

// ---------------- bắt đầu ván
function startGame(opts, demo, init) {
  const m = getMap(init ? 'tam' : opts.map); useMap(m); S.map = m;
  const G = init ? makeRemoteGame(m.world, init) : createGame(m.world, { mode: opts.mode, diff: opts.diff, role: opts.role, players: +opts.pl, fur: save.fur, hat: save.hat, scarf: save.scarf, skin: save.skin, weap: save.weap, allBots: demo });
  S.monName = !demo && opts.bots && opts.bots.length && G.player && G.player.kind === 'monkey' ? opts.bots[opts.bots.length - 1].name : null;
  S.G = G; S.demo = demo; S.opts = opts; S.acc = 0; S.endT = 0; S.flash = 0;
  S.vis = buildVis(G); domC.clear();
  gore.setWorld(m.world); gore.clear(); S.deathT = 0; S.blood = 0;
  if (!demo) warmGore(G);
  const me = G.player || G.chars[0];
  S.cam.yaw = me.yaw; S.cam.pitch = -0.22; S.cam.dist = me.kind === 'monster' ? 5.6 : 4.6; S.spec = me.id; S.cam.init = false; S.demoT = 0;
  for (const k in pend) pend[k] = k === 'mash' ? 0 : false;
  $('hFeed').innerHTML = '';
  if (SHOW.root) SHOW.root.visible = false;
  if (!demo) {
    Audio.init(); Audio.sfx('start');
    S.role0 = G.player ? G.player.kind : 'monkey';
    setScreen(null); $('hud').classList.remove('show');
    S.state = 'reveal'; S.revealT = 3.2; S.cam.dist = 3.8; S.cam.yaw = me.yaw + Math.PI * 0.85;
    reveal(G);
  }
  updateList(true);
}
// chạy thử hiệu ứng xé xác một lần lúc vào ván (rồi xoá ngay) để máy dịch sẵn mã và shader:
// nếu không, nhát chém trúng đầu tiên trong ván làm game khựng lại
function warmGore(G) {
  const c = G.chars.find(x => x.kind === 'monkey'), o = c && S.vis.objs[c.id];
  if (!o) return;
  const was = o.visible, snd = gore.onSfx; gore.onSfx = null; o.visible = true; setXray(o, 'none');
  // bật tạm mọi nhân vật và mọi lớp nhìn xuyên tường để dịch sẵn shader (chuông kêu lần đầu không giật)
  const vis = Object.values(S.vis.objs).map(x => [x, x.visible]);
  for (const [x] of vis) { x.visible = true; xrayAll(x, true); }
  try { o.updateMatrixWorld(true); gore.shred(o, V(0, 0, 1)); gore.kill(o, V(1, 0, 0), [null, null], V(0, 0, 1)); renderer.compile(scene, camera); } catch (err) { console.error(err); }
  for (const [x, v] of vis) { x.visible = v; xrayAll(x, false); }
  o.visible = was; gore.clear(); gore.onSfx = snd;
}
// màn giới thiệu: chế độ và vai của bạn, máy quay lượn quanh nhân vật
function reveal(G) {
  const p = G.player, mon = p.kind === 'monster', m = G.mode, who = S.monName ? S.monName + ' được chọn làm ' + MONSTER_NAME + '. ' : '';
  $('rvMode').textContent = 'CHẾ ĐỘ ' + MODES[m].name.toUpperCase(); $('rvIc').src = MODE_IC[m]; $('hModeIc').src = MODE_IC[m];
  const r = $('rvRole'); r.textContent = mon ? 'BẠN LÀ ' + MONSTER_NAME.toUpperCase() : 'BẠN LÀ KHỈ'; r.style.color = mon ? '#ff4a32' : '#ffd23a';
  const sub = mon
    ? { song: 'Bắt hết khỉ trước khi chúng chạy ra. Mũi tên chỉ chỗ cửa thoát sẽ mở, hãy canh nó.', nhiem: 'Bắt khỉ để biến chúng thành quái đi săn cùng bạn.', thoat: 'Canh 4 trạm điện. Đừng để khỉ sửa xong và chạy ra cổng.' }[m]
    : who + { song: 'Trốn đi. Khi còn 75 giây, cửa thoát mở, chạy ra theo mũi tên xanh.', nhiem: 'Đừng để bị bắt, khỉ bị bắt sẽ hoá quái.', thoat: 'Cùng bạn bè sửa 4 trạm điện (giữ E) để mở cổng.' }[m];
  $('rvSub').textContent = sub;
  for (const id of ['rvIc', 'rvMode', 'rvRole', 'rvSub']) { const e = $(id); e.style.animation = 'none'; void e.offsetWidth; e.style.animation = ''; }
  $('reveal').classList.add('show');
}
function beginPlay() {
  const G = S.G; $('reveal').classList.remove('show');
  $('hud').classList.add('show'); S.state = 'play'; last = 0; S.cam.dist = G.player.kind === 'monster' ? 5.6 : 4.6; S.cam.yaw = G.player.yaw;
  banner(G.role === 'monster' ? 'KHỈ ĐANG TRỐN… ĐI SĂN THÔI!' : 'TRỐN ĐI, ' + MONSTER_NAME.toUpperCase() + ' SẮP ĐƯỢC THẢ', 2.8);
  lock();
}

// ---------------- màn chờ: khỉ của bạn đứng trong hành lang, Quái Khỉ rình phía sau
const SHOW = { root: null, cub: null, mon: null, cc: null, mc: null, p: V(), d: V(0, 0, 1), back: 5, key: '', focus: 'menu', camP: V(), camT: V(), init: false, roarT: 8 };
function fakeChar(kind, id) { return { id, kind, vel: V(), pos: V(), ground: true, climbing: false, grabbedBy: null, holding: null, stunT: 0, gait: 0, landT: 0, lungeT: 0, attackCd: 0, r: kind === 'monster' ? 0.7 : 0.4, infected: false, emoteT: 0, arms: 2 }; }
function showSpot(m) {
  const w = m.world, p0 = (m.src.markers.monkey[0] || m.ctr).clone();
  const o = V(p0.x, p0.y + 0.7, p0.z), d = V(), nd = V(); let best = -1;
  for (let i = 0; i < 16; i++) {
    const a = i / 16 * TAU; d.set(Math.sin(a), 0, Math.cos(a)); nd.copy(d).negate();
    const f1 = Math.min(rayHit(w, o, d, 14), 14), f2 = Math.min(rayHit(w, o, nd, 14), 14);
    const sc = Math.min(f1, 4.5) * 2 + Math.min(f2, 8);
    if (sc > best) { best = sc; SHOW.d.copy(d); SHOW.back = clamp(f2 - 1.8, 2.6, 6.5); }
  }
  SHOW.p.copy(p0);
}
function refreshShow() {
  const key = save.fur + '|' + save.hat + save.scarf + '|' + save.skin + '|' + save.weap + '|' + (S.map && S.map.id);
  if (key === SHOW.key && SHOW.root) return; SHOW.key = key;
  if (!SHOW.root) { SHOW.root = new THREE.Group(); scene.add(SHOW.root); }
  for (const o of SHOW.root.children.slice()) SHOW.root.remove(o);
  SHOW.cc = SHOW.cc || fakeChar('monkey', 3); SHOW.mc = SHOW.mc || fakeChar('monster', 7);
  const yaw = Math.atan2(SHOW.d.x, SHOW.d.z);
  SHOW.cub = makeCharObj(Object.assign(SHOW.cc, { fur: save.fur, hat: save.hat, scarf: save.scarf }));
  SHOW.cub.position.copy(SHOW.p); SHOW.cub.rotation.y = yaw; SHOW.root.add(SHOW.cub);
  SHOW.mon = makeCharObj(Object.assign(SHOW.mc, { skin: save.skin, weap: save.weap }));
  SHOW.mon.position.copy(SHOW.p).addScaledVector(SHOW.d, -SHOW.back); SHOW.mon.rotation.y = yaw; SHOW.root.add(SHOW.mon);
  for (const o of [SHOW.cub, SHOW.mon]) { const u = o.userData; if (u.sling) u.sling.visible = false; if (u.stars) u.stars.visible = false; }
}
function enterMenu() {
  clearVis(); S.vis = null; S.G = null; S.demo = false; gore.clear();
  const m = getMap(GLB.map && save.last.map === 'glb' ? 'glb' : 'tam'); useMap(m);
  if (S.map !== m || !SHOW.root) { S.map = m; showSpot(m); SHOW.key = ''; }
  refreshShow(); SHOW.root.visible = true; SHOW.init = false;
  $('reveal').classList.remove('show'); $('hud').classList.remove('show'); $('tags').innerHTML = '';
  S.state = 'menu';
}
const _sv = V(), _sw = V();
function tickShow(dt) {
  if (!SHOW.root || !SHOW.root.visible) return;
  const cc = SHOW.cc, mc = SHOW.mc, cub = SHOW.cub, mon = SHOW.mon;
  // khỉ vẫy tay chào thỉnh thoảng, quái gầm lên
  cc.emoteT -= dt; if (cc.emoteT < -6 - Math.random() * 4) cc.emoteT = 2.4;
  SHOW.roarT -= dt; if (SHOW.roarT <= 0) { SHOW.roarT = 9 + Math.random() * 6; mon.userData.roarFx = 1.1; }
  if (mon.userData.roarFx > 0) mon.userData.roarFx -= dt;
  cub.visible = SHOW.focus !== 'quai';
  const look = Math.atan2(camera.position.x - cub.position.x, camera.position.z - cub.position.z);
  if (cub.userData.rigged) poseRigged(cub, cc, null, dt, S.t, { emote: cc.emoteT > 0, look });
  if (mon.userData.rigged) poseRigged(mon, mc, null, dt, S.t, {});
  // máy quay
  const d = SHOW.d, sd = _sv.set(d.z, 0, -d.x), P = SHOW.p, t = S.t;
  const T = _sw, C = camP;
  if (SHOW.focus === 'khi') { T.copy(P).setY(P.y + 0.62); C.copy(P).addScaledVector(d, 2.3).addScaledVector(sd, 0.9).setY(P.y + 0.95); }
  else if (SHOW.focus === 'quai') { T.copy(mon.position).setY(mon.position.y + 1.35); C.copy(mon.position).addScaledVector(d, 4.4).addScaledVector(sd, 1.1).setY(mon.position.y + 1.7); }
  else { T.copy(P).addScaledVector(d, -SHOW.back * 0.35).setY(P.y + 0.9); C.copy(P).addScaledVector(d, 3.5).addScaledVector(sd, -1.4 + Math.sin(t * 0.17) * 0.9).setY(P.y + 1.25 + Math.sin(t * 0.23) * 0.15); }
  const ceil = S.map.src.ceil; if (ceil != null) C.y = Math.min(C.y, ceil - 0.3);
  if (!SHOW.init) { SHOW.camP.copy(C); SHOW.camT.copy(T); SHOW.init = true; }
  const k = 1 - Math.exp(-dt * 2.6);
  SHOW.camP.lerp(C, k); SHOW.camT.lerp(T, k);
  camera.position.copy(SHOW.camP); camera.lookAt(SHOW.camT);
}

// ---------------- sảnh chờ: cả sảnh bỏ phiếu chọn chế độ
const LB = { bots: [], me: null, t: 12, iv: 0, done: false };
// biểu tượng chế độ (ảnh của bạn trong ui/art): Sống sót = cánh cửa, Lây nhiễm = dấu sinh học, Chạy trốn = tia sét
const MODE_IC = { song: 'ui/art/icon_song_sot.webp', nhiem: 'ui/art/icon_lay_nhiem.webp', thoat: 'ui/art/icon_chay_tron.webp' };
function modeImg(k, cls) { const i = document.createElement('img'); i.src = MODE_IC[k]; i.alt = ''; if (cls) i.className = cls; return i; }
function makeLobbyBots() {
  const n = +save.last.pl, names = NAMES.slice().sort(() => Math.random() - 0.5);
  LB.bots = [];
  for (let i = 0; i < n - 1; i++) LB.bots.push({ name: names[i], fur: FUR[(Math.random() * FUR.length) | 0].id, vote: null, at: 0.8 + Math.random() * 8 });
}
function botVote() { const r = Math.random(); return r < 0.45 ? 'song' : r < 0.75 ? 'nhiem' : 'thoat'; }
function openLobby() {
  setScreen('setup'); SHOW.focus = 'menu';
  LB.me = null; LB.t = 12; LB.done = false; makeLobbyBots(); renderLobby();
  clearInterval(LB.iv); LB.iv = setInterval(lobbyTick, 100);
}
function leaveLobby() { clearInterval(LB.iv); LB.done = true; }
function lobbyTick() {
  if (LB.done) return;
  LB.t -= 0.1; const el = 12 - LB.t; let ch = false;
  for (const b of LB.bots) if (!b.vote && el >= b.at) { b.vote = botVote(); ch = true; }
  if (ch) { Audio.sfx('vote'); renderLobby(); }
  // ai cũng đã bỏ phiếu thì rút ngắn thời gian chờ
  if (LB.me && LB.bots.every(b => b.vote) && LB.t > 3) LB.t = 3;
  $('lTimer').textContent = Math.max(0, Math.ceil(LB.t));
  if (LB.t <= 0) finishLobby();
}
function tally() { const n = {}; for (const k in MODES) n[k] = 0; for (const b of LB.bots) if (b.vote) n[b.vote]++; if (LB.me) n[LB.me]++; return n; }
function renderLobby() {
  const n = tally(), PL = $('lPlayers'); PL.innerHTML = '';
  $('lCount').textContent = 'Người chơi ' + (LB.bots.length + 1) + '/' + save.last.pl;
  const row = (name, fur, vote, me) => {
    const d = document.createElement('div'); d.className = 'pl' + (me ? ' me' : '');
    const i = document.createElement('i'); i.className = 'dot'; i.style.background = css(furOf(fur)); d.appendChild(i);
    const b = document.createElement('span'); b.textContent = name; d.appendChild(b);
    const e = document.createElement('em'); if (vote) e.appendChild(modeImg(vote)); e.appendChild(document.createTextNode(vote ? MODES[vote].name : 'đang chọn…')); d.appendChild(e);
    PL.appendChild(d);
  };
  row('Bạn', save.fur, LB.me, true);
  for (const b of LB.bots) row(b.name, b.fur, b.vote, false);
  const C = $('lCards'); C.innerHTML = '';
  for (const k in MODES) {
    const m = MODES[k], c = document.createElement('div'); c.className = 'mcard' + (LB.me === k ? ' on' : ''); c.dataset.v = k;
    const ic = document.createElement('div'); ic.className = 'ic'; ic.appendChild(modeImg(k)); c.appendChild(ic);
    const b = document.createElement('b'); b.textContent = m.name; c.appendChild(b);
    const p = document.createElement('p'); p.textContent = m.desc + ' ' + Math.round(m.time / 60 * 10) / 10 + ' phút.'; c.appendChild(p);
    const v = document.createElement('div'); v.className = 'votes';
    if (LB.me === k) { const i = document.createElement('i'); i.className = 'dot'; i.style.background = css(furOf(save.fur)); i.style.outline = '2px solid #ffd23a'; v.appendChild(i); }
    for (const bt of LB.bots) if (bt.vote === k) { const i = document.createElement('i'); i.className = 'dot'; i.style.background = css(furOf(bt.fur)); v.appendChild(i); }
    const sp = document.createElement('span'); sp.textContent = n[k] + ' phiếu'; v.appendChild(sp); c.appendChild(v);
    c.addEventListener('click', () => { if (LB.done) return; Audio.init(); Audio.sfx('vote'); LB.me = k; renderLobby(); });
    C.appendChild(c);
  }
}
function finishLobby() {
  if (LB.done) return; leaveLobby();
  const n = tally(); let top = -1, win = [];
  for (const k in n) { if (n[k] > top) { top = n[k]; win = [k]; } else if (n[k] === top) win.push(k); }
  const mode = win.length > 1 && LB.me && win.includes(LB.me) && Math.random() < 0.5 ? LB.me : win[(Math.random() * win.length) | 0];
  $('lCards').querySelectorAll('.mcard').forEach(c => c.classList.toggle('win', c.dataset.v === mode));
  Audio.sfx('gate');
  save.last.mode = mode; store();
  setTimeout(() => go(mode), 900);
}

// ---------------- nhập liệu
function lock() { if (canvas.requestPointerLock && !document.pointerLockElement) { try { const p = canvas.requestPointerLock(); if (p && p.catch) p.catch(() => { }); } catch (e) { } } }
document.addEventListener('pointerlockchange', () => {
  S.locked = document.pointerLockElement === canvas;
  if (!S.locked && S.state === 'play' && !Online.busy) pause(true);
});
canvas.addEventListener('mousedown', e => {
  if (S.state !== 'play' || Online.busy) return;
  if (!S.locked && document.pointerLockElement !== undefined && canvas.requestPointerLock) { lock(); return; }
  // chuột trái: chém hoặc đấm vào không khí (quái đang cầm khỉ thì xé xác luôn)
  if (e.button === 0) attackKey();
  // chuột phải: khỉ bắn ná, quái tóm khỉ (khi chuột chưa khoá thì giữ chuột phải để xoay máy quay)
  if (e.button === 2) { if (S.locked) primary(); else S.rmb = true; }
});
window.addEventListener('mouseup', e => { if (e.button === 2) S.rmb = false; });
canvas.addEventListener('contextmenu', e => e.preventDefault());
window.addEventListener('mousemove', e => {
  if (S.state !== 'play') return;
  if (!S.locked && !S.rmb) return;
  const k = 0.0024 * save.sens;
  S.cam.yaw -= (e.movementX || 0) * k;
  S.cam.pitch = clamp(S.cam.pitch - (e.movementY || 0) * k * (save.inv ? -1 : 1), save.fp ? -1.45 : -1.25, save.fp ? 1.4 : 0.75);
});
window.addEventListener('wheel', e => { if (S.state === 'play' && !save.fp) S.cam.dist = clamp(S.cam.dist + Math.sign(e.deltaY) * 0.5, 2.2, 10); }, { passive: true });
function attackKey() {
  const p = S.G && S.G.player; if (!p) return;
  if (!p.alive || p.escaped) { cycleSpec(1); return; }
  if (p.kind === 'monster' && p.holding) { pend.slash = true; return; }
  slashKey();
}
function slashKey() { const p = S.G && S.G.player; if (p && p.alive && !p.escaped && !p.grabbedBy) pend.slash = true; }
function primary() {
  const G = S.G, p = G && G.player; if (!p) return;
  if (!p.alive || p.escaped) { cycleSpec(1); return; }
  if (p.grabbedBy) return;
  if (p.kind === 'monkey') pend.fire = true; else pend.grab = true;
}
const CODE = { KeyW: 'f', ArrowUp: 'f', KeyS: 'b', ArrowDown: 'b', KeyA: 'l', KeyD: 'r' };
window.addEventListener('keydown', e => {
  if (Online.key(e, true)) return; // đang gõ chữ, mở chat, giữ B để nói
  const code = e.code || '', k = (e.key || '').toLowerCase();
  if (code === 'F11' || k === 'f11') { e.preventDefault(); toggleFull(); return; }
  if (code === 'F3' || k === 'f3') { e.preventDefault(); S.fpsShow = !S.fpsShow; const f = $('fps'); if (f) f.style.display = S.fpsShow ? 'block' : 'none'; return; }
  if (code === 'Escape' || k === 'escape') { if (S.state === 'reveal') return; if (S.state === 'play') pause(true); else if (S.state === 'pause' && performance.now() - S.pauseAt > 400) pause(false); else if (S.state === 'menu') backToMenuScreen(); return; }
  if (code === 'KeyM' && S.state !== 'play') { toggleMusic(); return; }
  if (S.state !== 'play') return;
  if (['Space', 'ArrowUp', 'ArrowDown', 'ArrowLeft', 'ArrowRight', 'Tab'].includes(code)) e.preventDefault();
  if (e.repeat) return;
  keys[code] = true;
  if (code === 'ShiftLeft' || code === 'ShiftRight') keys.Shift = true;
  const p = S.G.player;
  if (code === 'Space' && !(p && p.grabbedBy)) pend.jump = true;
  if (code === 'KeyX') slashKey();
  if (code === 'KeyC') pend.lunge = true;
  if (code === 'KeyZ') pend.peel = true;
  if (code === 'KeyR') pend.roar = true;
  if (code === 'KeyG') pend.drop = true;
  if (code === 'KeyQ') pend.emote = true;
  if (code === 'KeyF') primary();
  if (code === 'KeyV') toggleView();
  if (code === 'KeyM') toggleMusic();
});
window.addEventListener('keyup', e => { Online.key(e, false); const code = e.code || ''; keys[code] = false; if (code === 'ShiftLeft' || code === 'ShiftRight') keys.Shift = keys.ShiftLeft || keys.ShiftRight; });
window.addEventListener('blur', () => { for (const k in keys) keys[k] = false; });
function toggleView() {
  save.fp = !save.fp; store();
  if (!save.fp) S.cam.pitch = clamp(S.cam.pitch, -1.25, 0.75);
  const r = $('oFp'); if (r) r.checked = save.fp;
  banner(save.fp ? 'Góc nhìn thứ nhất (V để đổi)' : 'Góc nhìn thứ ba (V để đổi)', 1.2);
}
function toggleMusic() {
  save.mus = save.mus > 0 ? 0 : 0.5; Audio.init(); Audio.setMusic(save.mus); store();
  const r = $('oMus'); if (r) r.value = save.mus;
  banner(save.mus > 0 ? 'Nhạc: bật (M để tắt)' : 'Nhạc: tắt (M để bật)', 1.2);
}

function feedInput(G) {
  const p = G.player; if (!p || S.demo) return;
  const I = p.inp, y = S.cam.yaw;
  const fw = (keys.KeyW || keys.ArrowUp ? 1 : 0) - (keys.KeyS || keys.ArrowDown ? 1 : 0);
  const st = (keys.KeyD ? 1 : 0) - (keys.KeyA ? 1 : 0);
  const fx = Math.sin(y), fz = Math.cos(y), rx = -Math.cos(y), rz = Math.sin(y);
  I.x = fx * fw + rx * st; I.z = fz * fw + rz * st;
  // hướng màn hình đang nhìn (bám tường mà nhảy thì bay theo hướng này) và phím trèo thô (W/S lên xuống, A/D sang ngang)
  I.lookYaw = y; I.lookP = S.cam.pitch; I.kf = fw; I.ks = st;
  I.sprint = !!keys.Shift; I.use = !!keys.KeyE;
  I.face = (p.kind === 'monster' || p.gun || save.fp) ? y : null; I.fp = !!save.fp;
  if (pend.jump) I.jump = true; if (pend.lunge) I.lunge = true; if (pend.roar) I.roar = true; if (pend.drop) I.drop = true; if (pend.emote) I.emote = true; if (pend.grab) I.grab = true; if (pend.slash) I.slash = true; if (pend.peel) I.peel = true;
  if (pend.mash) I.mash = pend.mash;
  if (pend.fire) { I.fire = true; I.aim = aimDir(p); }
  for (const k in pend) pend[k] = k === 'mash' ? 0 : false;
}
const _a = V(), _b = V(), _c = V();
function aimDir(p) {
  camera.getWorldDirection(_a);
  const d = rayHit(S.map.world, camera.position, _a, 80);
  _b.copy(camera.position).addScaledVector(_a, Math.max(d, 4));
  _c.set(p.pos.x, p.pos.y + p.r + p.h + 0.15, p.pos.z);
  return _b.sub(_c).normalize().clone();
}
// mũi tên trái phải xoay máy quay
function keyTurn(dt) { const t = (keys.ArrowLeft ? 1 : 0) - (keys.ArrowRight ? 1 : 0); if (t) S.cam.yaw += t * 2.4 * dt; }

// ---------------- vòng lặp
let last = 0;
function frame(now) {
  requestAnimationFrame(frame);
  const dt = Math.min(0.1, Math.max(0, (now - (last || now)) / 1000)); last = now; S.t += dt;
  if (dt > 0) S.fps = lerp(S.fps || 60, 1 / dt, 0.05);
  if (S.state === 'play' && dt > 0) tickDynRes(dt, dt * 1000);
  if (S.fpsShow && Math.floor(S.t * 4) !== S.fpsT) { S.fpsT = Math.floor(S.t * 4); const f = $('fps'); if (f) f.textContent = Math.round(S.fps) + ' FPS' + (dynRes.k < 1 ? ' · ' + Math.round(dynRes.k * 100) + '%' : ''); }
  const G = S.G;
  if (G && G.online) onlineFrame(G, dt);
  else if (G && (S.state === 'play' || S.state === 'menu' || S.state === 'end')) {
    if (S.state === 'play') keyTurn(dt);
    S.acc += dt; let n = 0;
    while (S.acc >= 1 / 60 && n < 4) { if (S.state === 'play') feedInput(G); G.step(1 / 60); S.acc -= 1 / 60; n++; }
    if (n === 4) S.acc = 0;
    events(G);
    if (!S.demo && G.over && S.state === 'play' && G.t - G.over.at > 2.6) endScreen(G);
  }
  if (S.state === 'reveal' && G) { S.revealT -= dt; S.cam.yaw += dt * 0.5; if (S.revealT <= 0) beginPlay(); }
  if (G && S.vis) { drawChars(G, dt); drawWorld(G, dt); if (S.state !== 'pause') gore.tick(dt); placeCamera(G, dt); }
  else if (!G) tickShow(dt);
  if (mapCur) tickMapVisual(mapCur.group, S.t);
  if (G && S.state === 'play') hud(G, dt);
  Audio.listener = camera.position;
  if (G) Audio.tension(danger(G), S.state !== 'play'); else Audio.tension(0, true);
  renderer.render(scene, camera);
  if (G && S.vis) tagsUpdate(G);
}

// ---------------- ván online: máy chủ chạy luật chơi, máy này gửi phím 30 lần mỗi giây và vẽ theo ảnh chụp
function onlineFrame(G, dt) {
  if (S.state === 'play') keyTurn(dt);
  S.netT = (S.netT || 0) + dt;
  if (S.netT >= 1 / 30) { S.netT = Math.min(S.netT - 1 / 30, 1 / 30); sendInput(G); }
  tickRemote(G); events(G);
}
const r3 = v => Math.round((v || 0) * 1000) / 1000;
function sendInput(G) {
  const p = G.player; if (!p || !p.inp) return;
  const I = p.inp;
  if (S.state === 'play' && !Online.busy) feedInput(G);
  else { I.x = I.z = 0; I.kf = I.ks = 0; I.sprint = I.use = false; for (const k in pend) pend[k] = k === 'mash' ? 0 : false; }
  const m = { t: 'in', x: r3(I.x), z: r3(I.z), ly: r3(I.lookYaw), lp: r3(I.lookP), kf: I.kf || 0, ks: I.ks || 0 };
  if (I.sprint) m.sp = 1; if (I.use) m.use = 1; if (I.fp) m.fp = 1;
  const one = { jump: 'j', lunge: 'lu', roar: 'ro', drop: 'dr', emote: 'em', grab: 'gr', slash: 'sl', peel: 'pe' };
  for (const k in one) if (I[k]) { m[one[k]] = 1; I[k] = false; }
  if (I.fire && I.aim) { m.fi = 1; m.aim = [r3(I.aim.x), r3(I.aim.y), r3(I.aim.z)]; }
  I.fire = false; I.aim = null;
  if (I.mash) { m.ma = Math.min(10, I.mash | 0); I.mash = 0; }
  Net.send(m);
}
function startOnline(init) {
  if (init.me < 0) return;
  closeOverlays();
  try { startGame({ mode: init.mode, diff: init.diff }, false, init); }
  catch (e) { console.error(e); return; }
  S.netT = 0;
}
function onSnap(m) { if (S.G && S.G.online) onSnapshot(S.G, m); }
function onEnd(m) {
  const G = S.G; if (!G || !G.online) return;
  G.online.result = m; if (!G.over) G.over = { why: m.why, at: G.t };
  if (S.state === 'play' || S.state === 'pause' || S.state === 'reveal') { $('reveal').classList.remove('show'); endScreen(G); }
}
function closeOverlays() { $('reveal').classList.remove('show'); leaveLobby(); }

// ---------------- sự kiện từ luật chơi
function events(G) {
  const P = G.player;
  for (const e of G.ev) {
    if (e.to != null && (!P || e.to !== P.id)) continue; // sự kiện riêng của người khác
    if (S.demo && !['gates', 'shot', 'stun', 'roar', 'kill', 'gore', 'shred', 'crush', 'slam', 'splat', 'throw', 'limb', 'limbDrop'].includes(e.t)) continue;
    switch (e.t) {
      case 'feed': addFeed(e.text, e.cls); break;
      case 'sfx': Audio.sfx(e.n, e.x, e.y, e.z); break;
      case 'banner': banner(e.text); break;
      case 'hit': if (P && e.id === P.id) S.flash = 0.5; else if (P && P.holding && P.holding.id === e.id) S.cam.shake = Math.max(S.cam.shake, 0.12); break;
      case 'kill': killFx(G, e); break;
      case 'shred': shredFx(G, e); break;
      case 'crush': case 'slam': case 'splat': smashFx(G, e); break;
      case 'throw': { const P2 = G.player; if (P2 && e.id === P2.id) { S.cam.shake = Math.max(S.cam.shake, 0.35); S.flash = 0.25; } break; }
      case 'limb': limbFx(G, e); break;
      case 'limbDrop': dropLimbObj(e.by); break;
      case 'gore': { const c = G.chars[e.id]; gore.burst(V(c.pos.x, c.pos.y + 0.9, c.pos.z), V(0, 1, 0), 140); nearBlood(c.pos, 0.7); break; }
      case 'caught': { const c = G.chars[e.id]; if (c.infected) puff(c.pos, 0x8fd05a); if (c.infected) swapObj(G, c); if (P && c === P) { S.cam.shake = 0.3; Audio.sfx(c.infected ? 'infect' : 'lose'); } updateList(true); break; }
      case 'roar': { const c = G.chars[e.id], o = S.vis.objs[e.id]; o.userData.roarFx = 1.1; if (camera.position.distanceTo(c.pos) < 14) S.cam.shake = Math.max(S.cam.shake, 0.35); break; }
      case 'shot': tracer(e.a, e.b, e.hit); break;
      case 'stun': puff(G.chars[e.id].pos.clone().setY(G.chars[e.id].pos.y + 2), 0xffe066); break;
      case 'dash': { const c = G.chars[e.id]; dashFx(c); if (P && c === P) S.cam.shake = Math.max(S.cam.shake, 0.08); break; }
      case 'peel': { const m = makePeel(); m.position.copy(e.p); m.rotation.y = Math.random() * TAU; S.vis.root.add(m); S.vis.peels.set(e.id, m); break; }
      case 'peelGone': { const m = S.vis.peels.get(e.id); if (m) { S.vis.root.remove(m); S.vis.peels.delete(e.id); } break; }
      case 'slip': { const c = G.chars[e.id]; puff(e.p, 0xf2d13a); puff(c.pos.clone().setY(c.pos.y + 2), 0xffe066); if (P && c === P) { S.cam.shake = Math.max(S.cam.shake, 0.4); S.flash = 0.3; } break; }
      case 'gates': { const ids = e.idx || S.map.gates.map((_, i) => i); for (const i of ids) { const g = S.map.gates[i]; if (g) { g.opening = true; g.lamp.material = g.green; } } break; }
      case 'armlost': updateList(true); break;
      case 'idle': if (e.s < 0) banner(MONSTER_NAME + ' đã di chuyển trở lại', 1.2); else { const meMon = P && P.kind === 'monster' && !P.infected; banner((meMon ? 'HÃY DI CHUYỂN, KHÔNG VÁN SẼ KẾT THÚC! ' : MONSTER_NAME + ' đứng yên quá lâu… ') + e.s, 1.1); if (meMon) Audio.sfx('click'); } break;
      case 'over': if (!S.demo) Audio.sfx(playerWon(G) ? 'win' : 'lose'); break;
    }
  }
  G.ev.length = 0;
}
// quái xé đôi khỉ: chụp tư thế khỉ lúc này rồi tách làm hai nửa, máu phun
function killFx(G, e) {
  const P = G.player, o = S.vis.objs[e.id], k = S.vis.objs[e.by], kb = k && k.userData.bones;
  const fw = V(-e.right.z, 0, e.right.x);
  if (o) {
    const was = o.visible; o.visible = true; setXray(o, 'none');
    try { gore.kill(o, e.right, kb ? [kb.PalmL || null, kb.PalmR || null] : [null, null], fw); } catch (err) { console.error(err); }
    o.visible = was && G.chars[e.id].alive;
  }
  nearBlood(e.p, 1);
  if (P && e.id === P.id) { S.deathT = 3.8; S.blood = 1; S.cam.shake = 0.6; Audio.sfx('lose'); }
  if (P && e.by === P.id) { S.blood = Math.max(S.blood, 0.85); S.cam.shake = Math.max(S.cam.shake, 0.5); }
}
// quái chém trúng khỉ: xác tan rã thành nhiều mảnh, máu bắn tung toé
function shredFx(G, e) {
  const P = G.player, o = S.vis.objs[e.id];
  if (o) {
    const was = o.visible; o.visible = true; setXray(o, 'none');
    try { gore.shred(o, e.dir); } catch (err) { console.error(err); }
    o.visible = was && G.chars[e.id].alive;
  }
  nearBlood(e.p, 1.1);
  if (P && e.id === P.id) { S.deathT = 3.8; S.blood = 1; S.cam.shake = 0.7; Audio.sfx('lose'); }
  if (P && e.by === P.id) { S.blood = Math.max(S.blood, 0.9); S.cam.shake = Math.max(S.cam.shake, 0.55); }
}
// vòng 10: bóp nát / đập xuống sàn / ném nát vào tường
function smashFx(G, e) {
  const P = G.player, o = S.vis.objs[e.id], k = S.vis.objs[e.by], kb = k && k.userData.bones;
  if (o) {
    const was = o.visible; o.visible = true; setXray(o, 'none');
    // ném: chụp xác tại đúng chỗ đập vào tường
    if (e.t === 'splat' && e.p) { o.position.set(e.p.x, e.p.y - 0.45, e.p.z); o.updateMatrixWorld(true); }
    try {
      if (e.t === 'crush') { const ws = k && k.userData.weapSide === 'L' ? 'R' : 'L'; gore.crush(o, kb ? kb['Palm' + ws] || kb.PalmL : null); }
      else if (e.t === 'slam') gore.slam(o, e.dir);
      else gore.splat(o, e.p, e.dir);
    } catch (err) { console.error(err); }
    o.visible = was && G.chars[e.id].alive;
  }
  const p = e.p || G.chars[e.id].pos;
  nearBlood(p, e.t === 'crush' ? 1 : 1.2);
  if (P && e.id === P.id) { S.deathT = 3.8; S.blood = 1; S.cam.shake = 0.7; Audio.sfx('lose'); }
  if (P && e.by === P.id) { S.blood = Math.max(S.blood, 0.9); S.cam.shake = Math.max(S.cam.shake, e.t === 'slam' ? 0.7 : 0.5); }
  else if (camera.position.distanceTo(p) < 18) S.cam.shake = Math.max(S.cam.shake, e.t === 'slam' ? 0.35 : 0.2);
}
// vòng 10: nhổ tay khỉ: tạo cánh tay rời từ thân khỉ, gắn vào bàn tay cầm vũ khí của quái (thay vũ khí)
const _lq = new THREE.Quaternion(), _ls = V();
function limbFx(G, e) {
  const o = S.vis.objs[e.id], k = S.vis.objs[e.by];
  if (!o || !k || !k.userData.bones) return;
  dropLimbObj(e.by);
  let g = null;
  try { const was = o.visible; o.visible = true; g = gore.limb(o, e.side || 'L'); o.visible = was; } catch (err) { console.error(err); }
  nearBlood(G.chars[e.id].pos, 0.6);
  const P = G.player; if (P && e.id === P.id) { S.blood = Math.max(S.blood, 0.8); S.cam.shake = Math.max(S.cam.shake, 0.45); S.flash = 0.4; }
  if (!g) return;
  const U = k.userData, ws = U.weapSide || 'R', palm = U.bones['Palm' + ws]; if (!palm) return;
  // bàn tay quái nắm cổ tay khỉ; cánh tay chĩa theo hướng lưỡi vũ khí
  palm.updateMatrixWorld(true); palm.getWorldScale(_ls);
  g.scale.setScalar(1 / Math.max(1e-4, _ls.x));
  g.position.set(0.01, 0.2, 0.08);
  // hướng cánh tay = hướng từ chỗ nắm tới giữa lưỡi vũ khí (cầm như cầm chuỳ)
  const wp = palm.children.find(x => x.name === 'weapon');
  let dirW = null;
  if (wp) { const box = new THREE.Box3().setFromObject(wp); if (!box.isEmpty()) { dirW = box.getCenter(V()).sub(palm.localToWorld(V(0.01, 0.2, 0.08))); if (dirW.lengthSq() < 1e-6) dirW = null; else dirW.normalize(); } }
  if (!dirW) dirW = V(Math.sin(k.rotation.y), 0.6, Math.cos(k.rotation.y)).normalize();
  palm.getWorldQuaternion(_lq).invert();
  g.quaternion.setFromUnitVectors(V(0, 1, 0), dirW).premultiply(_lq);
  palm.add(g);
  if (wp) wp.visible = false;
  U.limbObj = g; U.limbPalm = palm;
  gore.drips.push({ bone: g, obj: g, t: 6, rate: 0.5, off: null });
}
// quái vứt cánh tay xuống (hoặc vòng mới): rơi xuống sàn thành mảnh xác, vũ khí hiện lại
function dropLimbObj(id) {
  const k = S.vis.objs[id]; if (!k) return;
  const U = k.userData; if (!U.limbObj) return;
  const g = U.limbObj; U.limbObj = null;
  if (U.limbPalm) { const wp = U.limbPalm.children.find(x => x.name === 'weapon'); if (wp) wp.visible = true; }
  try { gore.dropLimb(g, V(Math.sin(k.rotation.y) * 1.5, 1.2, Math.cos(k.rotation.y) * 1.5)); } catch (err) { console.error(err); }
}
// khỉ đã mất tay: thu nhỏ xương cánh tay về 0, đặt mỏm vai đỏ máu
function stumpArms(o, c) {
  const U = o.userData, B = U.bones; if (!B || c.kind !== 'monkey') return;
  for (const sd of ['L', 'R']) {
    const A = B['Arm' + sd]; if (!A) continue;
    const lost = sd === 'L' ? c.arms < 2 : c.arms < 1;
    if (U.armS == null) U.armS = A.scale.x;
    A.scale.setScalar(lost ? 0.001 : U.armS);
    U.stumps = U.stumps || {};
    if (lost && !U.stumps[sd] && A.parent) {
      const m = new THREE.Mesh(new THREE.SphereGeometry(0.05, 8, 6), gore.gutMat);
      A.parent.updateMatrixWorld(true); A.parent.getWorldScale(_ls); m.scale.set(1, 0.7, 1).divideScalar(Math.max(1e-4, _ls.x));
      m.position.copy(A.position); A.parent.add(m); U.stumps[sd] = m;
      if (c.alive) gore.drips.push({ bone: m, t: 5, rate: 0.6 });
    }
    if (U.stumps[sd]) U.stumps[sd].visible = lost;
  }
}
// máu bắn lên màn hình khi giết ở gần
function nearBlood(p, k) {
  const d = camera.position.distanceTo(p);
  if (d < 14) { S.blood = Math.max(S.blood || 0, k * (d < 4 ? 0.9 : 0.9 * (1 - (d - 4) / 10))); S.cam.shake = Math.max(S.cam.shake, 0.4 * k * (1 - d / 14)); }
}
function swapObj(G, c) {
  const v = S.vis, old = v.objs[c.id];
  const o = makeCharObj(c); o.position.copy(old.position); o.rotation.y = old.rotation.y;
  v.root.remove(old); v.root.add(o); v.objs[c.id] = o;
  v.tags[c.id].className = 'tag q';
}
// vỏ chuối khỉ con thả xuống sàn: bốn cánh vỏ vàng xoè ra, đầu nâu (dùng chung hình và chất liệu)
let PEEL_G = null, PEEL_M = null;
function makePeel() {
  if (!PEEL_G) {
    const parts = [], col = [];
    for (let i = 0; i < 4; i++) {
      const g = new THREE.SphereGeometry(0.11, 8, 5); g.scale(1, 0.22, 2.1); g.translate(0, 0.025, 0.2); g.rotateX(-0.18); g.rotateY(i * TAU / 4 + 0.35 * (i % 2));
      parts.push(g);
    }
    const stem = new THREE.CylinderGeometry(0.05, 0.065, 0.16, 7); stem.rotateX(Math.PI / 2 - 0.5); stem.translate(0, 0.07, 0); parts.push(stem);
    const n = parts.reduce((a, g) => a + g.attributes.position.count, 0), P3 = new Float32Array(n * 3), N3 = new Float32Array(n * 3), C3 = new Float32Array(n * 3), I = [];
    let o = 0;
    parts.forEach((g, gi) => {
      const pa = g.attributes.position, na = g.attributes.normal;
      for (let i = 0; i < pa.count; i++) {
        P3.set([pa.getX(i), pa.getY(i), pa.getZ(i)], (o + i) * 3); N3.set([na.getX(i), na.getY(i), na.getZ(i)], (o + i) * 3);
        const r = Math.hypot(pa.getX(i), pa.getZ(i)), tip = gi < 4 ? clamp((r - 0.32) / 0.12, 0, 1) : 1;
        C3.set(gi < 4 ? [lerp(0.95, 0.35, tip), lerp(0.78, 0.22, tip), lerp(0.16, 0.08, tip)] : [0.33, 0.22, 0.1], (o + i) * 3);
      }
      for (let i = 0; i < g.index.count; i++) I.push(g.index.getX(i) + o);
      o += pa.count;
    });
    PEEL_G = new THREE.BufferGeometry(); PEEL_G.setAttribute('position', new THREE.BufferAttribute(P3, 3)); PEEL_G.setAttribute('normal', new THREE.BufferAttribute(N3, 3)); PEEL_G.setAttribute('color', new THREE.BufferAttribute(C3, 3)); PEEL_G.setIndex(I);
    PEEL_M = new THREE.MeshStandardMaterial({ vertexColors: true, roughness: 0.6, emissive: 0x3a2a00, emissiveIntensity: 0.35 });
  }
  const m = new THREE.Mesh(PEEL_G, PEEL_M); m.castShadow = false;
  return m;
}
// khỉ con lướt né: vệt bụi mờ ở chỗ vừa rời đi
function dashFx(c) {
  const m = new THREE.Mesh(new THREE.SphereGeometry(0.45, 10, 6), new THREE.MeshBasicMaterial({ color: 0xd8cfb8, transparent: true, opacity: 0.45, depthWrite: false }));
  m.scale.set(1, 0.5, 1); m.position.copy(c.pos); m.position.y += 0.35; S.vis.root.add(m); S.vis.fx.push({ o: m, t: 0, d: 0.45, k: 'puff' });
}
function puff(p, color) {
  const m = new THREE.Mesh(new THREE.SphereGeometry(0.5, 12, 8), new THREE.MeshBasicMaterial({ color, transparent: true, opacity: 0.7, depthWrite: false }));
  m.position.copy(p); m.position.y += 0.6; S.vis.root.add(m); S.vis.fx.push({ o: m, t: 0, d: 0.6, k: 'puff' });
}
function tracer(a, b, hit) {
  const g = new THREE.BufferGeometry().setFromPoints([a, b]);
  const l = new THREE.Line(g, new THREE.LineBasicMaterial({ color: hit ? 0xffe066 : 0xffffff, transparent: true, opacity: 0.9 }));
  S.vis.root.add(l); S.vis.fx.push({ o: l, t: 0, d: 0.18, k: 'line' });
  const s = new THREE.Mesh(new THREE.SphereGeometry(0.06, 6, 4), new THREE.MeshBasicMaterial({ color: 0x9a8f80 }));
  s.position.copy(b); S.vis.root.add(s); S.vis.fx.push({ o: s, t: 0, d: 0.5, k: 'puff' });
}

// ---------------- vẽ nhân vật và đồ vật
const _r = V(), _dn = V(0, -1, 0), _h = V();
function drawChars(G, dt) {
  const v = S.vis;
  // nội suy giữa hai bước mô phỏng để chuyển động mượt ở mọi tốc độ khung hình
  const al = S.state === 'play' || S.state === 'menu' || S.state === 'end' ? clamp(S.acc * 60, 0, 1) : 1;
  for (const c of G.chars) {
    let o = v.objs[c.id];
    if (o.userData.key !== c.kind + (c.infected ? 'i' : '')) { swapObj(G, c); o = v.objs[c.id]; }
    o.visible = c.alive && !c.escaped && !c.netHide;
    // nhìn xuyên tường: khỉ luôn thấy bóng đỏ của quái; quái thấy viền trắng của khỉ lúc chuông kêu
    const P = G.player; let xm = 'none', xa = 1;
    if (o.visible && P && c !== P && P.alive && !P.escaped && !S.demo) {
      if (P.kind === 'monkey' && c.kind === 'monster') xm = 'ghost';
      else if (P.kind === 'monster' && c.kind === 'monkey' && G.revealT > 0) xm = 'line', xa = clamp(Math.min(G.revealT / 0.6, (BELL.show - G.revealT) / 0.25 + 0.2), 0, 1);
    }
    // nhân vật khuất hẳn trong sương thì không vẽ, không tính khung xương (đỡ nặng máy);
    // đang nhìn xuyên tường thì chỉ vẽ lớp viền/bóng, không vẽ thân thật
    const farAway = o.visible && scene.fog && c !== G.player && c.pos.distanceToSquared(camera.position) > (scene.fog.far + 4) ** 2;
    setXray(o, xm, xa, farAway);
    if (farAway && xm === 'none') o.visible = false;
    const bl = v.blobs[c.id]; bl.visible = o.visible && !renderer.shadowMap.enabled;
    if (!o.visible) continue;
    const u = o.userData;
    if (c.prev && c.prev.distanceToSquared(c.pos) < 4) o.position.lerpVectors(c.prev, c.pos, al); else o.position.copy(c.pos);
    const y0 = c.pyaw ?? c.yaw, yaw = y0 + angD(y0, c.yaw) * al;
    // khi đang leo: quay mặt vào tường
    const tY = c.climbing && c.wallN ? Math.atan2(-c.wallN.x, -c.wallN.z) : yaw;
    if (u.vyaw == null) u.vyaw = tY;
    u.vyaw += angD(u.vyaw, tY) * (c.climbing ? 1 - Math.exp(-dt * 16) : 1 - Math.exp(-dt * 30));
    o.rotation.y = u.vyaw;
    // đang bám/chạm tường: lùi phần hình ra khỏi mặt tường một chút để thân không lún vào vách
    const wn = c.climbing ? (c.wallN || c.lastN) : c.wallN;
    const offW = c.alive && !c.grabbedBy && wn ? (c.climbing ? (c.kind === 'monster' ? 0.2 : 0.16) : 0.07) : 0;
    u.wallOff = (u.wallOff || 0) + (offW - (u.wallOff || 0)) * Math.min(1, dt * 14);
    if (wn) { u.wallNx = wn.x; u.wallNz = wn.z; }
    if (u.wallOff > 0.002 && u.wallNx != null) { o.position.x += u.wallNx * u.wallOff; o.position.z += u.wallNz * u.wallOff; }
    // lộn nhào khi nhảy qua đầu quái: xoay quanh giữa thân
    if (c.flipT > 0) {
      if (!u.flipD || c.flipT > u.flipLeft) u.flipD = c.flipT;
      u.flipLeft = c.flipT; o.rotation.order = 'YXZ';
      const k = clamp(1 - c.flipT / u.flipD, 0, 1), a = TAU * k * k * (3 - 2 * k), hc = c.r + c.h * 0.5;
      o.rotation.x = a;
      const ly = hc - hc * Math.cos(a), lz = -hc * Math.sin(a), sy = Math.sin(u.vyaw), cy = Math.cos(u.vyaw);
      o.position.x += lz * sy; o.position.z += lz * cy; o.position.y += ly;
    } else if (u.flipLeft) { u.flipLeft = 0; u.flipD = 0; o.rotation.x = 0; }
    if (c.holding && !v.prevHold[c.id]) u.grabFx = 0.3;
    v.prevHold[c.id] = !!c.holding;
    if (u.sling) u.sling.visible = !!c.gun;
    u.stars.visible = c.stunT > 0; if (c.stunT > 0) u.stars.rotation.y += dt * 5;
    if (u.rigged) {
      const me = c === G.player && !S.demo;
      let held = null;
      if (c.holding) { const ho = v.objs[c.holding.id]; if (ho) held = _h.copy(ho.position).setY(ho.position.y + (c.holding.infected ? 0.75 : 0.6)); }
      const kU = c.killU != null ? c.killU : c.killK && c.killD ? 1 - c.killT / c.killD : 0;
      poseRigged(o, c, G, dt, S.t, { look: me ? S.cam.yaw : null, lookP: me ? S.cam.pitch : null, held, two: !!c.hand2, killK: c.killK || 0, killU: kU, gun: c.gun ? (me && fpView(G) ? 'fp' : true) : false, emote: c.emoteT > 0, al, rip: c.ripT > 0 && !c.slashT ? c.ripT / 1.1 : 0, slash: c.slashT > 0 ? 1 - c.slashT / (c.kind === 'monster' ? 0.5 : 0.32) : 0 });
      stumpArms(o, c);
      if (u.limbObj && !c.limb) dropLimbObj(c.id);
      // góc nhìn thứ nhất: thu nhỏ đầu của chính mình để máy quay đặt ở mắt không bị che
      const hb = u.bones.Head; if (hb) { if (u.headS == null) u.headS = hb.scale.x; hb.scale.setScalar(me && fpView(G) ? 0.001 : u.headS); }
      // cưa đĩa rít lên khi quái đang tóm khỉ
      if (c.holding && c.weap === 'saw') { u.sawT = (u.sawT || 0) - dt; if (u.sawT <= 0) { u.sawT = 0.9 + Math.random() * 0.6; Audio.sfx('saw', c.pos.x, c.pos.y + 1.5, c.pos.z); } }
      if (u.roarFx > 0) u.roarFx -= dt;
      // ná cao su đi theo lòng bàn tay phải
      if (u.sling && u.sling.visible && u.bones.PalmR) { u.bones.PalmR.getWorldPosition(_h); o.worldToLocal(_h); u.sling.position.copy(_h); u.sling.position.y += 0.05; u.sling.rotation.set(0, 0, 0); }
    } else pose(o, c, G, dt, S.t);
    // bóng dưới chân: chiếu xuống mặt gần nhất
    let gy = o.position.y;
    if (!c.ground || c.grabbedBy) { _r.set(o.position.x, o.position.y + 0.3, o.position.z); const d = rayHit(S.map.world, _r, _dn, 12); gy = d < 12 ? _r.y - d : -50; }
    bl.position.set(o.position.x, gy + 0.03, o.position.z);
    const hgt = Math.max(0, o.position.y - gy); bl.material.opacity = clamp(1 - hgt / 6, 0.15, 1); bl.scale.setScalar(1 + hgt * 0.08);
    // nhấp nháy khi vừa thoát
    if (c.invulnT > 0) o.visible = Math.floor(S.t * 12) % 2 === 0;
  }
}
function drawWorld(G, dt) {
  const v = S.vis;
  G.tasks.forEach((s, i) => { const u = v.stations[i].userData; u.bar.scale.x = Math.max(0.001, s.prog); u.light.material.color.set(s.done ? 0x33ff66 : s.who ? 0xffcc33 : 0xff3322); u.icon.visible = !s.done; });
  syncPicks(G, v);
  v.picks.forEach(o => { o.userData.s.rotation.y += dt * 1.5; o.userData.ring.material.opacity = 0.4 + 0.25 * Math.sin(S.t * 4); });
  (G.bins || []).forEach((b, i) => { const u = v.bins[i].userData; const k = b.pulse > 0 ? b.pulse / 0.6 : 0; u.beam.material.opacity = 0.14 + 0.06 * Math.sin(S.t * 2 + i) + k * 0.5; u.ring.scale.setScalar(1 + k * 0.6); });
  G.coins.forEach((k, i) => { const b = v.coins[i]; b.visible = k.on; b.rotation.y += dt * 2; b.position.y = k.p.y + Math.sin(S.t * 3 + i) * 0.08; });
  for (const g of S.map.gates) if (g.opening && g.open < 1) { g.open = Math.min(1, g.open + dt * 0.6); g.gate.position.x = g.open * g.w; }
  for (let i = v.fx.length - 1; i >= 0; i--) {
    const f = v.fx[i]; f.t += dt; const k = f.t / f.d;
    if (k >= 1) { v.root.remove(f.o); f.o.geometry.dispose(); v.fx.splice(i, 1); continue; }
    if (f.k === 'puff') { f.o.scale.setScalar(1 + k * 2); f.o.material.opacity = 0.7 * (1 - k); }
    else f.o.material.opacity = 0.9 * (1 - k);
  }
}

// ---------------- máy quay
const camT = V(), camD = V(), camP = V();
// máy quay không chui vào tường: bắn 5 tia (giữa + 4 góc như một quả cầu nhỏ) và lấy chỗ chạm gần nhất
const _cr = V(), _cu = V(), _co = V(), _cb = V(), _cdir = V();
function camCast(w, o, dir, max, rad) {
  _cr.set(dir.z, 0, -dir.x); if (_cr.lengthSq() < 1e-6) _cr.set(1, 0, 0); _cr.normalize();
  _cu.crossVectors(dir, _cr).normalize();
  let d = rayHit(w, o, dir, max);
  for (const [a, b] of [[1, 0], [-1, 0], [0, 1], [0, -1]]) { _co.copy(o).addScaledVector(_cr, a * rad).addScaledVector(_cu, b * rad); if (rayHit(w, o, _cdir.copy(_co).sub(o).normalize(), rad + 0.01) <= rad) continue; d = Math.min(d, rayHit(w, _co, dir, max)); }
  return d;
}
// đẩy điểm p ra khỏi mặt tường gần đó (4 hướng ngang + lên xuống)
const PUSH = [[1, 0, 0], [-1, 0, 0], [0, 0, 1], [0, 0, -1], [0, 1, 0], [0, -1, 0]].map(a => V(...a));
function pushOut(w, p, r) {
  for (const n of PUSH) { const h = rayHit(w, p, n, r); if (h < r) p.addScaledVector(n, h - r); }
}
// giữ đoạn từ thân nhân vật tới điểm p không xuyên tường (kéo p về phía thân)
function clampFrom(w, from, p, pad) {
  _cdir.copy(p).sub(from); const L = _cdir.length(); if (L < 1e-4) return; _cdir.divideScalar(L);
  const h = rayHit(w, from, _cdir, L + pad);
  if (h < L + pad) p.copy(from).addScaledVector(_cdir, Math.max(0, h - pad));
}
function fpView(G) { const p = G.player; return !!save.fp && !S.demo && (S.state === 'play' || S.state === 'pause') && p && p.alive && !p.escaped && !(S.deathT > 0); }
function setNear(n) { if (camera.near !== n) { camera.near = n; camera.updateProjectionMatrix(); } }
function viewChar(G) {
  const p = G.player;
  if (!S.demo && p && p.alive && !p.escaped) return p;
  let c = G.chars[S.spec];
  if (!c || !c.alive || c.escaped) { c = G.chars.find(x => x.alive && !x.escaped) || p || G.chars[0]; S.spec = c.id; }
  return c;
}
function cycleSpec(d) {
  const G = S.G, live = G.chars.filter(x => x.alive && !x.escaped); if (!live.length) return;
  const i = live.findIndex(x => x.id === S.spec); S.spec = live[(i + d + live.length) % live.length].id;
}
function placeCamera(G, dt) {
  // màn chờ: máy quay bám theo một chú khỉ chạy trong hành lang, đổi người mỗi 12 giây
  if (S.demo) {
    S.demoT = (S.demoT || 0) - dt;
    let c = G.chars[S.spec];
    if (S.demoT <= 0 || !c || !c.alive || c.escaped || c.kind !== 'monkey') {
      const live = G.chars.filter(x => x.alive && !x.escaped && x.kind === 'monkey');
      c = live.length ? live[(Math.random() * live.length) | 0] : G.chars[0]; S.spec = c.id; S.demoT = 12; S.cam.init = false;
    }
    const sp = Math.hypot(c.vel.x, c.vel.z);
    if (sp > 1) S.cam.yaw += angD(S.cam.yaw, Math.atan2(c.vel.x, c.vel.z)) * (1 - Math.exp(-dt * 1.6));
    S.cam.pitch = -0.3; S.cam.dist = 5.2;
  }
  // vừa bị xé xác: máy quay lượn quanh hai nửa xác vài giây
  if (S.deathT > 0 && !S.demo) {
    S.deathT -= dt;
    const ctr = gore.lastCenter(_h) || G.player.pos;
    const a = S.t * 0.45;
    _c.set(ctr.x, ctr.y + 0.5, ctr.z); _a.set(Math.cos(a), 0.55, Math.sin(a)).normalize();
    const dd = Math.min(3.4, rayHit(S.map.world, _c, _a, 3.7) - 0.3);
    camP.copy(_c).addScaledVector(_a, Math.max(0.3, dd)); pushOut(S.map.world, camP, 0.2);
    if (S.cam.shake > 0) { S.cam.shake = Math.max(0, S.cam.shake - dt); const s = S.cam.shake * 0.4; camP.x += (Math.random() - 0.5) * s; camP.y += (Math.random() - 0.5) * s; }
    camera.position.copy(camP); camera.lookAt(ctr.x, ctr.y + 0.25, ctr.z); setNear(0.08);
    if (S.deathT <= 0) S.cam.init = false;
    return;
  }
  const c = viewChar(G), o = S.vis.objs[c.id];
  const mon = c.kind === 'monster' && !c.infected;
  const h = mon ? 2.2 : c.infected ? 1.2 : 1.0;
  const P = o.position;
  // góc nhìn thứ nhất: máy quay ở mắt nhân vật
  if (c === G.player && fpView(G)) {
    const hb = o.userData.bones && o.userData.bones.Head, ht = o.userData.h || (mon ? 2.4 : 1.2);
    if (hb) hb.getWorldPosition(_c); else _c.set(P.x, P.y + ht * 0.8, P.z);
    const y = S.cam.yaw, pi = S.cam.pitch;
    camD.set(Math.sin(y) * Math.cos(pi), Math.sin(pi), Math.cos(y) * Math.cos(pi));
    _c.y += ht * 0.11; _c.x += Math.sin(y) * ht * 0.05; _c.z += Math.cos(y) * ht * 0.05;
    const ceil = S.map.src.ceil; if (ceil != null) _c.y = Math.min(_c.y, ceil - 0.12);
    // mắt không được thò qua tường (lúc bám tường, áp sát góc)
    _cb.set(P.x, P.y + ht * 0.45, P.z); clampFrom(S.map.world, _cb, _c, 0.14); pushOut(S.map.world, _c, 0.12);
    if (S.cam.shake > 0) { S.cam.shake = Math.max(0, S.cam.shake - dt); const s = S.cam.shake * 0.3; _c.x += (Math.random() - 0.5) * s; _c.y += (Math.random() - 0.5) * s; _c.z += (Math.random() - 0.5) * s; }
    camera.position.copy(_c); camera.lookAt(_b.copy(_c).add(camD)); setNear(0.03);
    S.cam.init = false;
    const fast = Math.hypot(c.vel.x, c.vel.z) > (mon ? 5.4 : 5.6) && c.ground, fov = 78 + (fast ? 8 : 0);
    if (Math.abs(S.cam.fov - fov) > 0.05) { S.cam.fov += (fov - S.cam.fov) * (1 - Math.exp(-dt * 6)); camera.fov = S.cam.fov; camera.updateProjectionMatrix(); }
    return;
  }
  setNear(0.08);
  _c.set(P.x, (c.grabbedBy ? c.grabbedBy.pos.y + 0.6 : P.y) + h, P.z);
  // điểm nhìn đuổi theo nhân vật: ngang nhanh, dọc chậm hơn để bớt giật khi nhảy
  if (!S.cam.init || S.cam.tp.distanceToSquared(_c) > 64) { S.cam.tp.copy(_c); S.cam.init = true; S.cam.cd = S.cam.dist; }
  const kx = 1 - Math.exp(-dt * 14), ky = 1 - Math.exp(-dt * 7);
  S.cam.tp.x += (_c.x - S.cam.tp.x) * kx; S.cam.tp.z += (_c.z - S.cam.tp.z) * kx; S.cam.tp.y += (_c.y - S.cam.tp.y) * ky;
  camT.copy(S.cam.tp);
  const y = S.cam.yaw, pi = S.cam.pitch;
  camD.set(Math.sin(y) * Math.cos(pi), Math.sin(pi), Math.cos(y) * Math.cos(pi));
  const aiming = c === G.player && (c.gun || mon);
  if (aiming) camT.addScaledVector(V(-Math.cos(y), 0, Math.sin(y)), mon ? 0.7 : 0.55);
  // điểm nhìn (đã lệch vai, đã trễ theo nhân vật) không được nằm bên kia tường
  _cb.set(P.x, (c.grabbedBy ? c.grabbedBy.pos.y + 0.6 : P.y) + h * 0.6, P.z);
  clampFrom(S.map.world, _cb, camT, 0.3); pushOut(S.map.world, camT, 0.25);
  const want = S.cam.dist * (aiming && !mon ? 0.8 : 1);
  _a.copy(camD).negate();
  const hit = camCast(S.map.world, camT, _a, want + 0.3, 0.2);
  const lim = Math.max(0.12, Math.min(want, hit - 0.3));
  // chạm tường: kéo vào ngay; hết vướng: lùi ra từ từ
  if (lim < S.cam.cd) S.cam.cd = lim; else S.cam.cd += (lim - S.cam.cd) * (1 - Math.exp(-dt * 5));
  const d = S.cam.cd;
  camP.copy(camT).addScaledVector(_a, d);
  pushOut(S.map.world, camP, 0.22);
  if (d < 1.2) setNear(0.04);
  const ceil = S.map.src.ceil; if (ceil != null) camP.y = Math.min(camP.y, ceil - 0.35);
  if (S.cam.shake > 0) { S.cam.shake = Math.max(0, S.cam.shake - dt); const s = S.cam.shake * 0.4; camP.x += (Math.random() - 0.5) * s; camP.y += (Math.random() - 0.5) * s; camP.z += (Math.random() - 0.5) * s; }
  camera.position.copy(camP);
  camera.lookAt(_b.copy(camT).addScaledVector(camD, 6));
  // chạy nhanh thì góc nhìn rộng ra một chút
  const fast = Math.hypot(c.vel.x, c.vel.z) > (mon ? 5.4 : 5.6) && c.ground;
  const fov = 70 + (fast ? 7 : 0);
  if (Math.abs(S.cam.fov - fov) > 0.05) { S.cam.fov += (fov - S.cam.fov) * (1 - Math.exp(-dt * 6)); camera.fov = S.cam.fov; camera.updateProjectionMatrix(); }
  // làm mờ chính mình khi máy quay quá sát
  o.visible = o.visible && d > 0.9;
}

// ---------------- âm thanh căng thẳng
function danger(G) {
  if (S.demo || S.state !== 'play') return 0.15;
  const p = G.player; if (!p || !p.alive || p.escaped) return 0.2;
  if (p.grabbedBy) return 1;
  let best = 1e9, chase = false;
  for (const c of G.chars) if (c.alive && !c.escaped && c !== p && (c.kind === 'monster') !== (p.kind === 'monster')) { const d = c.pos.distanceTo(p.pos); if (d < best) best = d; if (p.kind === 'monkey' && c.ai && c.ai.target === p && c.ai.mode === 'chase') chase = true; }
  // Mặt Cười chạy nhanh nên báo động từ xa hơn; đang bị nó đuổi thì nhạc rượt nổi lên
  let lv = clamp(1 - (best - 4) / 26, 0, 1);
  if (chase) lv = Math.max(lv, 0.7);
  return p.kind === 'monster' ? lv * 0.6 : lv;
}

// ---------------- giao diện trong ván
let feedN = 0;
function addFeed(text, cls) {
  const box = $('hFeed'), d = document.createElement('div'); d.textContent = text; d.className = cls || 'sys';
  box.appendChild(d); feedN++;
  while (box.children.length > 6) box.removeChild(box.firstChild);
  setTimeout(() => { if (d.parentNode) d.parentNode.removeChild(d); }, 7200);
}
let banT = null;
function banner(text, sec = 2.4) {
  const b = $('hBanner'); b.textContent = text; b.style.opacity = '1';
  clearTimeout(banT); banT = setTimeout(() => { b.style.opacity = '0'; }, sec * 1000);
}
let listT = 0;
function status(c) {
  if (c.escaped) return ['đã thoát', 'esc'];
  if (!c.alive) return ['bị bắt', 'out'];
  if (c.kind === 'monster') return [c.infected ? 'nhiễm' : 'quái', 'q'];
  if (c.grabbedBy) return ['bị tóm!', 'q'];
  return [c.arms === 2 ? 'sống' : c.arms === 1 ? 'một tay' : 'hết tay', ''];
}
function updateList(force) {
  const G = S.G; if (!G || S.demo) return;
  if (!force && S.t - listT < 0.5) return; listT = S.t;
  const el = $('hList'); el.innerHTML = '';
  const order = G.chars.slice().sort((a, b) => (a.kind === 'monster') - (b.kind === 'monster') || (b.alive && !b.escaped) - (a.alive && !a.escaped));
  for (const c of order) {
    const [s, cls] = status(c), d = document.createElement('div');
    d.className = cls + (c.isPlayer ? ' me' : '');
    const a = document.createElement('span');
    const dt = document.createElement('i'); dt.className = 'dot'; dt.style.background = c.kind === 'monster' ? (c.infected ? '#8fd05a' : '#e5533d') : css(furOf(c.fur)); a.appendChild(dt);
    a.appendChild(document.createTextNode(c.name)); const b = document.createElement('span'); b.textContent = s;
    d.appendChild(a); d.appendChild(b); el.appendChild(d);
  }
}
function near(c, p, r, dy = 1.5) { return Math.hypot(c.pos.x - p.x, c.pos.z - p.z) < r && Math.abs(c.pos.y - p.y) < dy; }
// ghi DOM chỉ khi giá trị đổi (đỡ tốn công trình duyệt vẽ lại mỗi khung hình)
const domC = new Map();
function el(key) { const id = key.replace(/[\^>]$/, ''), e = $(id); return key.endsWith('^') ? e.firstChild : key.endsWith('>') ? e.lastChild : e; }
function txt(key, v) { v = String(v); if (domC.get(key) === v) return; domC.set(key, v); el(key).textContent = v; }
function sty(key, prop, v) { v = String(v); const k = key + '|' + prop; if (domC.get(k) === v) return; domC.set(k, v); el(key).style[prop] = v; }
function hud(G, dt) {
  const p = G.player, live = G.chars.filter(c => c.alive && !c.escaped && c.kind === 'monkey').length;
  const hunters = G.chars.filter(c => c.alive && c.kind === 'monster').length;
  txt('hMode', MODES[G.mode].name + ' · ' + DIFF[G.diff].name);
  txt('hListN', '🐒 ' + live + '  ☠ ' + hunters);
  txt('hTime', G.releaseT > 0 ? MONSTER_NAME + ' ra sau ' + Math.ceil(G.releaseT) : mmss(G.left));
  let obj = '';
  const meMon = p.kind === 'monster';
  if (!p.alive) obj = 'Bạn đã bị bắt. Đang xem người khác chơi.';
  else if (p.escaped) obj = 'Bạn đã thoát! Đang xem người khác chơi.';
  else if (G.mode === 'thoat') {
    const done = G.tasks.filter(t => t.done).length;
    obj = meMon ? (G.exitsOpen ? 'Cổng đã mở! Chặn khỉ ở lối ra.' : 'Canh trạm điện, bắt khỉ trước khi cổng mở. Đã sửa ' + done + '/4.') : (G.exitsOpen ? 'Cổng đã mở! Chạy ra lối ra có đèn xanh.' : 'Sửa trạm điện: ' + done + '/4 xong. Còn ' + live + ' khỉ.');
  } else if (G.mode === 'nhiem') obj = meMon ? 'Bắt khỉ để lây nhiễm. Còn ' + live + ' khỉ.' : 'Đừng để bị bắt. ' + live + ' khỉ, ' + hunters + ' quái.';
  else if (meMon) obj = G.exitsOpen ? 'Cửa thoát đã mở! Chặn khỉ ở cửa. Còn ' + live + ' khỉ.' : 'Bắt khỉ trước khi cửa thoát mở. Còn ' + live + ' khỉ.';
  else obj = G.exitsOpen ? 'Cửa thoát đã mở! Chạy theo mũi tên xanh.' : 'Trốn đi. Cửa thoát mở sau ' + mmss(Math.max(0, G.left - MODES.song.door)) + '. Còn ' + live + ' khỉ.';
  txt('hObj', obj);
  exitArrow(G);
  updateList(false);
  const alive = p.alive && !p.escaped;
  sty('hBot', 'display', alive ? 'flex' : 'none');
  sty('hArms', 'display', meMon ? 'none' : '');
  txt('hArms^', p.arms === 2 ? '🤚🤚' : p.arms === 1 ? '🤚' : '✖');
  txt('hStamT', meMon ? 'Quái' : 'Sức');
  sty('hStam', 'width', (meMon ? 100 : Math.round(p.stamina)) + '%');
  sty('hStam', 'background', p.stamina < 25 ? '#e5533d' : '#5ad06e');
  sty('hAmmo', 'display', p.gun ? '' : 'none'); if (p.gun) txt('hAmmo^', '🎯 ' + p.gun.ammo);
  sty('hLunge', 'display', meMon ? '' : 'none'); sty('hRoar', 'display', meMon ? '' : 'none');
  sty('hDash', 'display', meMon ? 'none' : ''); sty('hPeel', 'display', meMon ? 'none' : '');
  if (!meMon) { sty('hDash>', 'height', clamp((p.dashCd || 0) / DASH.cd, 0, 1) * 100 + '%'); txt('hPeel^', '🍌×' + (p.peels || 0)); sty('hPeel>', 'height', (p.peels || 0) < PEEL.max ? clamp(1 - (p.peelRe || 0) / PEEL.re, 0, 1) * 100 + '%' : '0%'); }
  if (meMon) { sty('hLunge>', 'height', clamp(p.lungeCd / 5, 0, 1) * 100 + '%'); sty('hRoar>', 'height', clamp(p.roarCd / 12, 0, 1) * 100 + '%'); }
  txt('hCoins^', meMon || !p.carry ? '🍌 ' + p.st.coins : '🍌 ' + p.st.coins + ' + ' + p.carry);
  sty('hCross', 'display', alive && (meMon || p.gun || save.fp) ? 'block' : 'none');
  S.blood = Math.max(0, (S.blood || 0) - dt * 0.28); sty('hBlood', 'opacity', S.blood.toFixed(2));
  // gợi ý thao tác
  let pr = '';
  if (alive && !p.grabbedBy) {
    if (!meMon) {
      if (!p.gun && G.pickups.some(k => k.on && near(p, k.p, 1.6, 1.3))) pr = 'Giữ E để nhặt súng cao su';
      const s = G.mode === 'thoat' && G.tasks.find(t => !t.done && near(p, t.p, 1.9));
      if (s) pr = (p.inp.use ? 'Đang sửa… ' : 'Giữ E để sửa trạm điện ') + Math.floor(s.prog * 100) + '%';
      if (p.arms === 0 && !pr && p.wallN) pr = 'Hết tay nên không leo được';
      if (!pr && p.climbing) pr = 'Xoay màn hình về hướng muốn bay rồi Space: bay thật xa, trúng tường khác sẽ tự bám';
      if (!pr && p.carry >= 3 && G.bins.length) pr = 'Đang mang ' + p.carry + ' chuối: đem tới thùng gom (cột sáng xanh lá) để giữ, bị giết là mất hết';
    } else {
      if (p.holding && G.mode === 'nhiem') pr = 'Chuột trái để cắn lây nhiễm! · G: nhổ tay';
      else if (p.holding && p.killK) pr = '';
      else if (p.holding) pr = '';
      else if (p.limb && !p.slashCd) pr = 'Đang cầm tay khỉ làm vũ khí · G: vứt xuống';
      if (!pr && !p.holding && p.slashCd <= 0 && G.chars.some(m => m.kind === 'monkey' && m.alive && !m.escaped && near(p, m.pos, 2.3, 2))) pr = 'Chuột trái để chém!';
      else if (pr) { /* đã có gợi ý */ }
      else if (G.releaseT > 0) pr = 'Đợi được thả…';
      else if (p.climbing) pr = 'Đang bám tường. Xoay màn hình về hướng muốn bay rồi Space để phóng tới tường khác';
      else if (p.wallN && p.ground) pr = 'Đi thẳng vào tường để trèo lên như khỉ';
    }
  }
  txt('hPrompt', pr); sty('hPrompt', 'display', pr ? 'block' : 'none');
  // bảng chọn kiểu giết khi đang cầm khỉ (đọc hướng nhìn giống luật trên máy chủ)
  const hold = alive && meMon && p.holding && G.mode !== 'nhiem';
  sty('hHold', 'display', hold ? 'block' : 'none');
  if (hold) {
    const m = p.hand2 ? 't' : S.cam.pitch > 0.3 ? 'c' : S.cam.pitch < -0.4 ? 's' : 'w';
    const busyK = p.killK ? ' k' : '', noArm = (p.holding.arms || 0) <= 0 ? ' na' : '';
    const k = 'hHold|cls', v = 'glass m-' + m + busyK + noArm;
    if (domC.get(k) !== v) { domC.set(k, v); el('hHold').className = v; }
    txt('hHoldN', p.hand2 ? '2 tay' : '1 tay');
    txt('hHoldS', p.hand2 ? 'cầm 1 tay' : 'cầm 2 tay');
  }
  const gr = p.grabbedBy && p.alive;
  sty('hEscW', 'display', gr ? 'block' : 'none');
  // cảnh báo màu đỏ
  S.flash = Math.max(0, S.flash - dt);
  const dg = p.kind === 'monkey' && alive ? danger(G) : 0;
  sty('hVig', 'boxShadow', 'inset 0 0 160px 40px rgba(200,0,0,' + Math.max(S.flash, dg > 0.6 ? (dg - 0.6) * 0.8 : 0).toFixed(2) + ')');
  sty('lock', 'display', !S.locked && canvas.requestPointerLock && document.pointerLockElement !== undefined && alive ? 'block' : 'none');
  if (!alive) { const c = viewChar(G); sty('hSpec', 'display', 'block'); txt('hSpec', 'Đang xem: ' + c.name + '. Bấm chuột để đổi người.'); }
  else sty('hSpec', 'display', 'none');
}
// mũi tên chỉ cửa thoát: khỉ thấy khi cửa đã mở, Quái Khỉ (chế độ Sống sót) thấy từ đầu ván
function exitArrow(G) {
  const p = G.player; let tgt = null, col = '#5ad06e';
  if (p.alive && !p.escaped) {
    const ex = G.world.markers.exit;
    if (p.kind === 'monster' && !p.infected && G.mode === 'song' && G.door >= 0) { tgt = ex[G.door]; col = '#ff5a3c'; }
    else if (p.kind === 'monkey' && G.exitsOpen) { let bd = 1e9; for (const e of openExitList(G)) { const d = Math.hypot(e.p.x - p.pos.x, e.p.z - p.pos.z); if (d < bd) { bd = d; tgt = e; } } }
  }
  if (!tgt) { sty('hArrow', 'display', 'none'); return; }
  const tx = tgt.p.x + tgt.out.x * 2.4 - p.pos.x, tz = tgt.p.z + tgt.out.z * 2.4 - p.pos.z, y = S.cam.yaw;
  const f = tx * Math.sin(y) + tz * Math.cos(y), r = -tx * Math.cos(y) + tz * Math.sin(y);
  sty('hArrow', 'display', 'flex');
  sty('hArrowI', 'transform', 'rotate(' + Math.atan2(r, f).toFixed(2) + 'rad)'); sty('hArrowI', 'borderBottomColor', col);
  txt('hArrowT', (p.kind === 'monster' ? 'Cửa thoát ' : 'Cửa ra ') + Math.round(Math.hypot(tx, tz)) + ' m'); sty('hArrowT', 'color', col);
}
const _p = V();
function tagsUpdate(G) {
  const v = S.vis, W = window.innerWidth || 1280, H = window.innerHeight || 720;
  const me = S.demo ? null : viewChar(G);
  G.chars.forEach((c, i) => {
    const t = v.tags[i];
    const show = !S.demo && S.state === 'play' && c.alive && !c.escaped && c !== me && c.pos.distanceTo(camera.position) < 32;
    if (!show) { if (t.style.display !== 'none') t.style.display = 'none'; return; }
    const top = c.kind === 'monster' && !c.infected ? 2.75 : c.infected ? 1.55 : 1.4;
    // chỉ hiện tên khi nhìn thấy nhân vật (không hiện xuyên tường), kiểm tra thưa để nhẹ
    const tNow = performance.now();
    if (!c._tagT || tNow - c._tagT > 220 + i * 17 % 90) {
      c._tagT = tNow;
      _p.set(c.pos.x, c.pos.y + top * 0.7, c.pos.z);
      c._tagVis = los(S.map.world, camera.position, _p);
    }
    if (!c._tagVis) { if (t.style.display !== 'none') t.style.display = 'none'; return; }
    _p.set(c.pos.x, c.pos.y + top, c.pos.z).project(camera);
    if (_p.z > 1 || _p.z < -1) { t.style.display = 'none'; return; }
    t.style.display = 'block';
    t.style.left = ((_p.x + 1) / 2 * W).toFixed(0) + 'px'; t.style.top = ((1 - _p.y) / 2 * H).toFixed(0) + 'px';
    const txt = c.name + (c.grabbedBy ? ' ‼' : c.gun ? ' 🎯' : '');
    if (t.textContent !== txt) t.textContent = txt;
  });
}

// ---------------- kết thúc ván
function playerWon(G) {
  const p = G.player; if (!p || !G.over) return false;
  return G.over.win === (p.kind === 'monster' ? 'monster' : 'monkey');
}
function endScreen(G) {
  S.state = 'end'; if (document.exitPointerLock && document.pointerLockElement) document.exitPointerLock();
  const p = G.player;
  let won, lines;
  if (G.online) ({ won, lines } = G.online.result || { won: playerWon(G), lines: [] }); // online: máy chủ tính và cộng chuối
  else { const r = computeReward(G, p, S.role0); won = r.won; lines = r.lines.concat(['Chơi offline nên chuối không được cộng vào tài khoản.']); }
  // tiêu đề bằng ảnh của bạn theo ngôn ngữ; cặp nào chưa có ảnh (VICTORY tiếng Anh, THẤT BẠI tiếng Việt) thì dùng chữ cùng kiểu
  const et = $('eTitle'), en = LANG === 'en'; et.textContent = ''; et.style.color = '';
  if (won && !en) { const i = document.createElement('img'); i.className = 'ttlimg'; i.src = 'ui/art/chien_thang.webp'; i.alt = 'CHIẾN THẮNG'; et.appendChild(i); }
  else if (!won && en) { const i = document.createElement('img'); i.className = 'ttlimg'; i.src = 'ui/art/defeat.webp'; i.alt = 'DEFEAT'; et.appendChild(i); }
  else { const t = document.createElement('span'); t.className = 'ttxt' + (won ? '' : ' red'); t.textContent = won ? 'VICTORY' : 'THẤT BẠI'; et.appendChild(t); }
  $('eWhy').textContent = G.over.why + '.';
  const es = $('eStats'); es.innerHTML = ''; for (const l of lines) { const d = document.createElement('div'); d.textContent = l; es.appendChild(d); }
  $('eAgain').textContent = G.online ? 'Về phòng chờ' : 'Chơi lại'; $('eMenu').textContent = G.online ? 'Rời phòng' : 'Về menu';
  const tb = $('eTable'); tb.innerHTML = '';
  const tr = (cells, cls, tag = 'td') => { const r = document.createElement('tr'); if (cls) r.className = cls; for (const [t, c] of cells) { const e = document.createElement(tag); e.textContent = t; if (c) e.className = c; r.appendChild(e); } tb.appendChild(r); };
  tr([['Tên'], ['Vai'], ['Kết quả'], ['Thời gian sống']], '', 'th');
  const R = G.online && G.online.result;
  if (R && R.table) for (const r of R.table) tr([[r.name], [r.role], [r.res, r.cls], [r.alive]], G.player && r.id === G.player.id ? 'me' : '');
  const rank = c => c.escaped ? 0 : (c.kind === 'monkey' && c.alive) ? 1 : (c.kind === 'monster' && !c.infected) ? 3 : 2;
  if (!(R && R.table)) for (const c of G.chars.slice().sort((a, b) => rank(a) - rank(b) || b.st.alive - a.st.alive)) {
    const big = c.kind === 'monster' && !c.infected;
    const res = c.escaped ? ['Đã thoát', 'g'] : big ? ['Bắt ' + c.st.catches + ' con', 'y'] : c.infected ? ['Bị nhiễm', 'b'] : !c.alive ? ['Bị bắt', 'b'] : ['Còn sống', 'g'];
    tr([[c.name], [big ? MONSTER_NAME : c.infected ? 'Khỉ nhiễm' : 'Khỉ'], res, [big ? '' : mmss(c.st.alive)]], c.isPlayer ? 'me' : '');
  }
  $('hud').classList.remove('show'); $('tags').innerHTML = ''; S.vis.tags.forEach(t => t.style.display = 'none');
  setScreen('end');
}

// ---------------- màn hình và menu
const SCR = ['menu', 'setup', 'shop', 'help', 'settings', 'pause', 'end', ...ONLINE_SCR];
let setFrom = 'menu';
function setScreen(id) { domC.clear(); for (const s of SCR) $(s).classList.toggle('show', s === id); $('lock').style.display = 'none'; }
function click(id, f) { $(id).addEventListener('click', () => { Audio.init(); Audio.sfx('click'); f(); }); }
function backToMenuScreen() { if (['setup', 'shop', 'help', 'settings'].some(s => $(s).classList.contains('show'))) { leaveLobby(); SHOW.focus = 'menu'; setScreen(setFrom === 'pause' ? 'pause' : 'menu'); if (setFrom !== 'pause') refreshMenu(); } }
function refreshMenu() { save.coins = Net.user ? Net.user.coins : 0; $('mCoins').textContent = Net.user ? save.coins : '–'; $('mFoot').textContent = glbNote.length ? 'Đã nạp model của bạn: ' + glbNote.join(', ') + '.' : 'Chơi một mình với máy, không cần mạng. Bấm M để bật hoặc tắt nhạc. Bỏ model của bạn vào thư mục models để thay hình.'; }
function pause(on) {
  if (on && S.state === 'play') {
    S.state = 'pause'; S.pauseAt = performance.now(); setScreen('pause');
    const onl = !!(S.G && S.G.online); $('pMenu').textContent = onl ? 'Rời phòng' : 'Về menu'; $('pPl').style.display = onl ? '' : 'none';
    $('pNote').textContent = onl ? 'Ván online vẫn đang chạy trong lúc bạn mở menu này.' : ''; for (const k in keys) keys[k] = false; if (document.exitPointerLock && document.pointerLockElement) document.exitPointerLock(); }
  else if (!on && S.state === 'pause') { S.state = 'play'; setScreen(null); last = 0; lock(); }
}
function toMenu() {
  if (document.exitPointerLock && document.pointerLockElement) document.exitPointerLock();
  enterMenu(); SHOW.focus = 'menu'; setScreen('menu'); refreshMenu();
}
function opts(rowId, key) {
  const row = $(rowId);
  const mark = () => row.querySelectorAll('.opt').forEach(b => b.classList.toggle('on', b.dataset.v === save.last[key]));
  row.addEventListener('click', e => { const b = e.target.closest('.opt'); if (!b || b.disabled) return; Audio.init(); Audio.sfx('click'); save.last[key] = b.dataset.v; store(); mark(); });
  mark();
}
let shTab = 'khi';
// ảnh minh họa trong tủ đồ (thư mục ui/shop); món nào chưa có ảnh thì dùng ô màu
const SHOP_PIC = { fur: ['cocoa', 'black', 'honey', 'ivory', 'lagoon'], skin: ['maw', 'hollow', 'black', 'umber', 'sulfur', 'ivory'], weap: ['saw', 'cleaver', 'talons'] };
function shopPic(key, id) {
  if (!SHOP_PIC[key].includes(id)) return null;
  return key === 'fur' ? `ui/shop/fur_${id}_${gearPic()}.webp` : `ui/shop/${key}_${id}.webp`;
}
// thanh trượt kiểu Level 0: phần đã kéo tô vàng
function rangeFill(el) { const a = +el.min || 0, b = +el.max || 1; el.style.setProperty('--p', ((+el.value - a) / (b - a) * 100).toFixed(1) + '%'); }
function shop() {
  $('shCoins').textContent = save.coins;
  $('shTabs').querySelectorAll('.tab').forEach(b => b.classList.toggle('on', b.dataset.t === shTab));
  SHOW.focus = shTab === 'vk' ? 'quai' : shTab === 'tp' ? 'khi' : shTab; refreshShow();
  if (shTab === 'tp') return outfitShop();
  const khi = shTab === 'khi', vk = shTab === 'vk';
  const list = (khi ? FUR : vk ? WEAP : SKIN);
  const owned = khi ? save.owned : vk ? save.ownedWeap : save.ownedSkin, key = khi ? 'fur' : vk ? 'weap' : 'skin';
  const L = $('shList'); L.innerHTML = '';
  for (const f of list) {
    const own = owned.includes(f.id) || f.price === 0, d = document.createElement('div');
    d.className = 'fur' + (save[key] === f.id ? ' on' : '');
    const pic = shopPic(key, f.id);
    if (pic) { const im = document.createElement('img'); im.src = pic; im.alt = f.name; im.draggable = false; d.appendChild(im); }
    else { const i = document.createElement('i'); i.style.background = css(f.c); d.appendChild(i); }
    const b = document.createElement('b'); b.textContent = f.name; d.appendChild(b);
    const sp = document.createElement('span'); sp.textContent = save[key] === f.id ? 'Đang dùng' : own ? 'Miễn phí · bấm để dùng' : f.price + ' 🍌'; d.appendChild(sp);
    d.addEventListener('click', () => {
      Audio.init();
      if (own) { save[key] = f.id; Audio.sfx('click'); }
      else if (save.coins >= f.price) { save.coins -= f.price; owned.push(f.id); save[key] = f.id; Audio.sfx('coin'); }
      else { Audio.sfx('swipe'); sp.textContent = 'Thiếu ' + (f.price - save.coins) + ' 🍌'; return; }
      store(); shop();
    });
    L.appendChild(d);
  }
}
// ô Trang phục: mũ thợ mỏ và khăn quàng sao bật / tắt riêng từng món
const OUTFIT = [{ id: 'hat', name: 'Mũ thợ mỏ', on: 'Đang đội · bấm để tháo', off: 'Không đội · bấm để đội' }, { id: 'scarf', name: 'Khăn quàng sao', on: 'Đang quàng · bấm để tháo', off: 'Không quàng · bấm để quàng' }];
function outfitShop() {
  const L = $('shList'); L.innerHTML = '';
  for (const f of OUTFIT) {
    const d = document.createElement('div'), on = !!save[f.id];
    d.className = 'fur outfit' + (on ? ' on' : '');
    const im = document.createElement('img'); im.src = `ui/shop/fur_${save.fur}_${f.id}.webp`; im.alt = f.name; im.draggable = false; d.appendChild(im);
    const b = document.createElement('b'); b.textContent = f.name; d.appendChild(b);
    const sp = document.createElement('span'); sp.textContent = on ? f.on : f.off; d.appendChild(sp);
    d.addEventListener('click', () => { Audio.init(); Audio.sfx('click'); save[f.id] = !save[f.id]; save.gear = save.hat || save.scarf; store(); shop(); });
    L.appendChild(d);
  }
}
function settingsUI() {
  $('oVol').value = save.vol; $('oMus').value = save.mus; $('oSens').value = save.sens; ['oVol', 'oMus', 'oSens'].forEach(k => rangeFill($(k))); $('oInv').checked = !!save.inv; $('oFp').checked = !!save.fp; $('oFull').checked = isFull();
  $('oQual').querySelectorAll('.opt').forEach(b => b.classList.toggle('on', +b.dataset.v === save.qual));
  $('oLang').querySelectorAll('.opt').forEach(b => b.classList.toggle('on', b.dataset.v === save.lang));
}
function isFull() { return !!(document.fullscreenElement || S.full); }
function toggleFull() {
  if (window.toggleFullscreen) { window.toggleFullscreen(); S.full = !S.full; return; }
  try { if (document.fullscreenElement) document.exitFullscreen(); else document.documentElement.requestFullscreen(); } catch (e) { }
}
function wireUI() {
  click('mPlay', () => { setFrom = 'menu'; openLobby(); });
  click('mShop', () => { shTab = 'khi'; shop(); setScreen('shop'); });
  click('mHelp', () => { setFrom = 'menu'; setScreen('help'); });
  click('mSet', () => { setFrom = 'menu'; settingsUI(); setScreen('settings'); });
  click('mQuit', () => { if (window.quitGame) window.quitGame(); else window.close(); });
  click('sBack', () => { leaveLobby(); setScreen('menu'); refreshMenu(); });
  click('sGo', () => finishLobby());
  click('shBack', () => { SHOW.focus = 'menu'; setScreen('menu'); refreshMenu(); });
  $('shTabs').addEventListener('click', e => { const b = e.target.closest('.tab'); if (!b) return; Audio.init(); Audio.sfx('click'); shTab = b.dataset.t; shop(); });
  ['oVol', 'oMus', 'oSens'].forEach(k => $(k).addEventListener('input', e => rangeFill(e.target)));
  click('hBack', () => { setScreen(setFrom === 'pause' ? 'pause' : 'menu'); });
  click('oBack', () => { setScreen(setFrom === 'pause' ? 'pause' : 'menu'); });
  click('pResume', () => pause(false));
  click('pSet', () => { setFrom = 'pause'; settingsUI(); setScreen('settings'); });
  click('pMenu', () => { if (S.G && S.G.online) Online.leaveRoom(); else toMenu(); });
  click('pPl', () => Online.playersModal());
  click('mOnline', () => { leaveLobby(); Online.open(); });
  click('eMenu', () => { if (S.G && S.G.online) Online.leaveRoom(); else toMenu(); });
  click('eAgain', () => { if (S.G && S.G.online) { enterMenu(); Online.backToRoom(); } else { enterMenu(); openLobby(); } });
  for (const [r, k] of [['sRole', 'role'], ['sDiff', 'diff'], ['sPl', 'pl'], ['sMap', 'map']]) opts(r, k);
  $('sPl').addEventListener('click', () => { if (!LB.done) { const old = LB.bots; makeLobbyBots(); LB.bots.forEach((b, i) => { if (old[i]) Object.assign(b, old[i]); }); renderLobby(); } });
  $('oVol').addEventListener('input', e => { save.vol = +e.target.value; Audio.setVol(save.vol); store(); });
  $('oMus').addEventListener('input', e => { save.mus = +e.target.value; Audio.setMusic(save.mus); store(); });
  $('oSens').addEventListener('input', e => { save.sens = +e.target.value; store(); });
  $('oInv').addEventListener('change', e => { save.inv = e.target.checked; store(); });
  $('oFp').addEventListener('change', e => { save.fp = e.target.checked; store(); });
  $('oFull').addEventListener('change', () => toggleFull());
  $('oLang').addEventListener('click', e => { const b = e.target.closest('.opt'); if (!b) return; Audio.init(); Audio.sfx('click'); save.lang = b.dataset.v; store(); setLang(save.lang); settingsUI(); });
  $('oQual').addEventListener('click', e => { const b = e.target.closest('.opt'); if (!b) return; save.qual = +b.dataset.v; store(); applyQuality(); settingsUI(); });
  if (!GLB.map) { $('sMapGlb').disabled = true; $('sMapGlb').style.opacity = 0.45; if (save.last.map === 'glb') save.last.map = 'tam'; }
  else $('sMapNote').textContent = 'Đã thấy models/map.glb';
  $('sMap').querySelectorAll('.opt').forEach(b => b.classList.toggle('on', b.dataset.v === save.last.map));
  // trình duyệt chỉ cho phát tiếng sau lần bấm đầu tiên: bấm bất cứ đâu ở menu là nhạc menu chạy
  window.addEventListener('pointerdown', () => Audio.init(), { once: true });
  window.addEventListener('keydown', () => Audio.init(), { once: true });
}
function go(mode) {
  const o = Object.assign({}, save.last, { mode: mode || save.last.mode });
  o.bots = LB.bots.map(b => ({ name: b.name, fur: b.fur }));
  const first = !MAPS[o.map === 'glb' ? 'glb' : 'tam'];
  if (first) { const l = $('load') || mkLoad(); l.textContent = o.map === 'glb' ? 'Đang dựng map của bạn và đường đi cho bot…' : 'Đang dựng hành lang…'; document.body.appendChild(l); }
  setTimeout(() => {
    try { S.monName = null; startGame(o, false); }
    catch (e) { console.error(e); if (o.map === 'glb') { o.map = 'tam'; save.last.map = 'tam'; startGame(o, false); addFeed('Không dựng được map của bạn, đang dùng map tạm.', 'bad'); } else throw e; }
    const l = $('load'); if (l) l.remove();
  }, 30);
}
function mkLoad() { const d = document.createElement('div'); d.id = 'load'; return d; }

// ---------------- khởi động
async function boot() {
  resize(); applyQuality();
  Audio.setVol(save.vol); Audio.setMusic(save.mus);
  try { await loadModels(); } catch (e) { }
  Online.init({
    save, store, applySave, setScreen, refreshMenu, startOnline, onSnap, onEnd, lock,
    toMenu: () => { if (S.G && S.G.online) S.G = null; toMenu(); },
    getG: () => S.G, state: () => S.state, inOnlineGame: () => !!(S.G && S.G.online),
    unlock: () => { if (document.exitPointerLock && document.pointerLockElement) document.exitPointerLock(); },
  });
  Net.loadUrl().then(() => { if (Net.token) Net.connect(); });
  wireUI(); refreshMenu(); setLang(save.lang);
  try { enterMenu(); } catch (e) { console.error(e); }
  const l = $('load'); if (l) l.remove();
  setScreen('menu'); S.state = 'menu';
  requestAnimationFrame(frame);
}
window.__khi = { S, save, Net, Online, get G() { return S.G; }, startGame, toMenu, pause, keys, pend, GLB, MDL, MAPS, SHOW, gore };
boot();
