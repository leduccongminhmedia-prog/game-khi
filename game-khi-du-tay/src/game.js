// Luật chơi, nhân vật, vật phẩm và trí khôn của bot. Không dùng DOM, chạy được trong Node để thử.
import * as THREE from 'three';
import { collide, stepUp, los, rayHit, insideSolid } from './phys.js';
import { AGENT, nearest, findPath, flood, pathFrom, reachSet } from './nav.js';
import { clamp, rnd, pick, angD, hyp2, TAU, lerp } from './util.js';

export const MODES = {
  song: { name: 'Sống sót', time: 210, door: 75, desc: 'Trốn Quái Khỉ cho tới khi cửa thoát mở, rồi chạy ra cửa. Bị bắt là bị loại.' },
  nhiem: { name: 'Lây nhiễm', time: 180, desc: 'Khỉ bị bắt hoá thành quái và đi săn cùng. Còn một con sống đến hết giờ là thắng.' },
  thoat: { name: 'Chạy trốn', time: 270, desc: 'Cùng nhau sửa 4 trạm điện để mở 2 cổng, rồi chạy ra ngoài.' },
};
export const MONSTER_NAME = 'Quái Khỉ';
// độ khó áp lên phe đối thủ của người chơi (walk/run/climb là tốc độ của quái)
export const DIFF = {
  de: { name: 'Dễ', walk: 6.8, run: 10.0, climb: 3.9, react: 0.45, lungeP: 0.25, atk: 1.5, vision: 22, hear: 7, mash: 5, aim: 0.13, flee: 10, think: 0.35 },
  vua: { name: 'Vừa', walk: 7.3, run: 10.7, climb: 4.4, react: 0.25, lungeP: 0.5, atk: 1.15, vision: 30, hear: 9, mash: 7, aim: 0.07, flee: 14, think: 0.25 },
  kho: { name: 'Khó', walk: 7.8, run: 11.4, climb: 4.9, react: 0.1, lungeP: 0.8, atk: 0.85, vision: 38, hear: 11, mash: 9, aim: 0.035, flee: 18, think: 0.18 },
};
// tốc độ khi người chơi làm quái: chạy nhanh hơn khỉ con (khỉ chạy tối đa 7.1), leo thì chậm hơn khỉ
export const HUNT = { walk: 7.4, run: 11.2, climb: 4.8, climbRun: 6.0 };
// khả năng của khỉ con: lướt (C) né được cú tóm và nhát chém, vỏ chuối (Z) làm quái trượt ngã
export const DASH = { v: 15, t: 0.26, cd: 5, safe: 0.35 };
export const PEEL = { max: 2, re: 16, stun: 1.8, imm: 4, life: 75, r: 1.15 };
// súng cao su: ít đạn, bắn chậm, choáng ngắn, sau khi choáng quái được miễn choáng một lúc
export const SLING = { ammo: 3, cd: 1.1, stun: 1.8, imm: 9, respawn: 60, max: 3 };
// chuối nhặt được phải đem tới thùng gom mới giữ được, bị giết là mất hết chuối đang mang
export const BIN = { n: 3, r: 1.7 };
// chuông: cứ 30 giây kêu một lần, lộ vị trí khỉ cho quái trong 5 giây
export const BELL = { every: 30, show: 5 };
export const NAMES = ['Mít', 'Ổi', 'Na', 'Sấu', 'Bưởi', 'Chôm', 'Vải', 'Nhãn', 'Dừa', 'Khế', 'Mận', 'Xoài', 'Cóc', 'Lựu'];
// lông khỉ con (ứng với các model cub-*.glb), thân quái (monster-*.glb) và vũ khí quái (weap-*.glb)
// Mọi thứ trong cửa hàng đều miễn phí.
export const FUR = [
  { id: 'cocoa', name: 'Nâu ca cao', c: 0x6b4a2e, price: 0 }, { id: 'black', name: 'Đen than', c: 0x2b2725, price: 0 },
  { id: 'honey', name: 'Vàng mật ong', c: 0xd9a23a, price: 0 }, { id: 'ivory', name: 'Trắng ngà', c: 0xe9e0cc, price: 0 },
  { id: 'lagoon', name: 'Xanh đầm', c: 0x3f8f8a, price: 0 },
];
export const SKIN = [
  { id: 'maw', name: 'Mõm Quỷ', c: 0x5a2a20, price: 0 },
  { id: 'hollow', name: 'Quỷ Rỗng', c: 0x1c1a1e, price: 0 },
  { id: 'black', name: 'Thợ Mỏ đen', c: 0x2b2725, price: 0 }, { id: 'umber', name: 'Thợ Mỏ nâu', c: 0x6b3f22, price: 0 },
  { id: 'sulfur', name: 'Thợ Mỏ lưu huỳnh', c: 0xc9b03a, price: 0 }, { id: 'ivory', name: 'Thợ Mỏ bạc', c: 0xddd4c0, price: 0 },
];
// vũ khí gắn vào tay quái (tay phải cầm món chính, tay trái đeo găng ba móng)
export const WEAP = [
  { id: 'saw', name: 'Cưa đĩa', parts: ['saw', 'talons'], c: 0x9a9a9a, price: 0 },
  { id: 'cleaver', name: 'Dao phay', parts: ['cleaver', 'talons'], c: 0x7d6a5a, price: 0 },
  { id: 'talons', name: 'Găng ba móng', parts: ['talons'], c: 0x5d4b3a, price: 0 },
  { id: 'none', name: 'Tay không', parts: [], c: 0x6b4a2e, price: 0 },
];
const BOTFUR = ['cocoa', 'black', 'honey', 'ivory', 'lagoon', 'cocoa', 'honey', 'black', 'lagoon', 'ivory', 'cocoa'];

const V3 = () => new THREE.Vector3();
const tA = V3(), tB = V3(), tC = V3(), tD = V3();
const tRay = new THREE.Ray();

export function setupWorld(src, collider, nav) {
  const world = { src, bvh: collider.bvh, nav, blockers: [], markers: src.markers, climbMax: src.climbMax ?? Infinity, play: src.play || src.bounds.clone().expandByScalar(1.5) };
  // cổng thoát: hộp chặn
  for (const e of src.markers.exit) {
    const tan = new THREE.Vector3(-e.out.z, 0, e.out.x);
    const half = new THREE.Vector3(Math.abs(tan.x) * e.w / 2 + Math.abs(e.out.x) * 0.45, 2.4, Math.abs(tan.z) * e.w / 2 + Math.abs(e.out.z) * 0.45);
    const c = e.p.clone(); c.y += 2.4;
    const box = new THREE.Box3(c.clone().sub(half), c.clone().add(half));
    world.blockers.push({ box, on: true, exit: e });
  }
  markGates(world);
  return world;
}
function markGates(world) {
  const nav = world.nav; nav.blocked.fill(0); nav.blockVer = (nav.blockVer || 0) + 1;
  const b = new THREE.Box3();
  for (const g of world.blockers) {
    if (!g.on) continue; b.copy(g.box).expandByScalar(0.35);
    for (let k = 0; k < nav.N; k++) { const x = nav.nodes.x[k], z = nav.nodes.z[k], y = nav.nodes.y[k]; if (x >= b.min.x && x <= b.max.x && z >= b.min.z && z <= b.max.z && y >= b.min.y - 1 && y <= b.max.y) nav.blocked[k] = 1; }
  }
}

// chọn các nút rải rác trong tập đến được
function spread(nav, set, n, minD, filt) {
  const ids = []; for (let k = 0; k < nav.N; k++) if (set[k] && (!filt || filt(k))) ids.push(k);
  for (let i = ids.length - 1; i > 0; i--) { const j = (Math.random() * (i + 1)) | 0; [ids[i], ids[j]] = [ids[j], ids[i]]; }
  const out = [];
  for (const k of ids) {
    if (out.length >= n) break;
    const x = nav.nodes.x[k], y = nav.nodes.y[k], z = nav.nodes.z[k];
    if (out.every(p => Math.hypot(p.x - x, p.z - z, (p.y - y) * 2) >= minD)) out.push(new THREE.Vector3(x, y, z));
  }
  return out;
}

export function createGame(world, opts) {
  const nav = world.nav, M = world.markers;
  const mode = opts.mode || 'song', D = DIFF[opts.diff || 'vua'], ND = DIFF.vua;
  const H = opts.humans || null, mi = H ? (opts.monsterIdx ?? -1) : -1;
  const role = H ? 'monkey' : opts.role === 'random' ? (Math.random() < 1 / Math.max(2, opts.players || 10) * 2 ? 'monster' : 'monkey') : (opts.role || 'monkey');
  const G = {
    world, mode, role, diff: opts.diff || 'vua', t: 0, left: MODES[mode].time, releaseT: 7, phase: 'play', over: null,
    chars: [], ev: [], peelsOut: [], peelId: 0, pickups: [], coins: [], tasks: [], bins: [], exitsOpen: false, openIdx: [], door: -1, escaped: 0, noise: [], reachUnion: new Uint8Array(nav.N), reachT: 0, player: null,
  };
  world.blockers.forEach(b => b.on = true); markGates(world);
  const n = clamp(opts.players || 10, 4, 12);
  // Sống sót: cửa thoát ở chỗ ngẫu nhiên, quái biết trước, khỉ chỉ thấy khi cửa mở
  if (mode === 'song' && M.exit.length) G.door = (Math.random() * M.exit.length) | 0;
  // quái
  const mSpawn = (M.monster[0] || M.monkey[0] || new THREE.Vector3()).clone();
  const monster = mkChar(G, 'monster', H ? mi >= 0 : role === 'monster', MONSTER_NAME);
  if (H && mi >= 0) { monster.uid = H[mi].uid; monster.name = H[mi].name; monster.skin = H[mi].skin || 'maw'; monster.weap = H[mi].weap || 'saw'; }
  const hm = H ? H.filter((_, i) => i !== mi) : null;
  monster.pos.copy(mSpawn); monster.yaw = Math.atan2(-mSpawn.x, -mSpawn.z);
  // khỉ
  const startNode = nearest(nav, (M.monkey[0] || new THREE.Vector3()).clone().setY(0.5), 8);
  const monkeyReach = reachSet(nav, startNode, AGENT.monkey);
  const spawns = M.monkey.length >= n - 1 ? M.monkey : M.monkey.concat(spread(nav, monkeyReach, n, 2, k => nav.nodes.y[k] < 0.5));
  // opts.bots: tên và lông của bot đã thấy ở sảnh chờ (theo thứ tự)
  const names = NAMES.slice().sort(() => Math.random() - 0.5);
  let bi = 0;
  for (let i = 0; i < n - 1; i++) {
    const hu = hm ? hm[i] : null, isP = hm ? !!hu : role === 'monkey' && i === 0;
    const lb = !isP && opts.bots ? opts.bots[bi++] : null;
    const c = mkChar(G, 'monkey', isP, hu ? hu.name : isP ? 'Bạn' : lb ? lb.name : names[i]);
    const o = hu || opts;
    c.fur = isP ? (o.fur || 'cocoa') : lb ? lb.fur : BOTFUR[(i + ((Math.random() * 5) | 0)) % BOTFUR.length];
    c.hat = isP ? o.hat !== false : Math.random() < 0.7; c.scarf = isP ? o.scarf !== false : Math.random() < 0.7;
    if (hu) c.uid = hu.uid;
    c.pos.copy(spawns[i % spawns.length]); c.pos.x += (i >= spawns.length ? rnd(-1, 1) : 0);
    c.yaw = rnd(TAU);
  }
  if (role === 'monster') { monster.name = 'Bạn'; }
  if (!(H && mi >= 0)) {
    monster.skin = role === 'monster' ? (opts.skin || 'maw') : pick(['maw', 'maw', 'hollow', 'hollow', 'black', 'umber', 'sulfur', 'ivory']);
    monster.weap = role === 'monster' ? (opts.weap || 'saw') : pick(['saw', 'saw', 'cleaver', 'cleaver', 'talons']);
  }
  G.player = H ? null : G.chars.find(c => c.isPlayer);
  if (opts.allBots) for (const c of G.chars) c.bot = true;
  // súng
  const guns = (M.gun.length ? M.gun : spread(nav, monkeyReach, SLING.max, 22)).slice(0, SLING.max);
  for (const p of guns) G.pickups.push({ p: p.clone(), on: true, ammo: SLING.ammo, t: 0, temp: false });
  // thùng gom chuối: chỗ dưới sàn, cách xa nhau
  for (const p of spread(nav, monkeyReach, BIN.n, 26, k => nav.nodes.y[k] < 0.5 && nav.nodes.head[k] > 2.4)) G.bins.push({ p: p.clone(), pulse: 0 });
  // chuối (map rộng thì rải nhiều hơn)
  const area = (world.play.max.x - world.play.min.x) * (world.play.max.z - world.play.min.z);
  const nCoin = clamp(Math.round(area / 95), 46, 120);
  const coins = M.coin.length >= 15 ? M.coin : M.coin.concat(spread(nav, monkeyReach, nCoin - M.coin.length, 3.2));
  for (const p of coins) G.coins.push({ p: p.clone().setY(p.y + 0.6), on: true, t: 0 });
  // trạm nhiệm vụ
  if (mode === 'thoat') {
    const mReach = reachSet(nav, nearest(nav, mSpawn.clone().setY(0.5), 8), AGENT.monster);
    let tp = M.task.slice(0, 4);
    if (tp.length < 4) tp = tp.concat(spread(nav, mReach, 4 - tp.length, 14, k => monkeyReach[k]));
    for (const p of tp) G.tasks.push({ p: p.clone(), prog: 0, done: false, who: 0 });
  }
  for (const c of G.chars) { const k = nearest(nav, c.pos.clone().setY(c.pos.y + 0.5), 6); if (k >= 0) c.pos.y = Math.max(c.pos.y, nav.nodes.y[k] + 0.02); }
  G.D = D; G.ND = ND;
  G.diffFor = c => (c.kind === 'monkey') === (role === 'monkey') ? ND : D;
  G.step = dt => step(G, dt);
  G.fire = (c, dir) => fire(G, c, dir);
  G.openExits = () => { for (const s of G.tasks) { s.done = true; s.prog = 1; } openExits(G, G.door >= 0 ? [G.door] : null); };
  G.feed = (text, cls) => G.ev.push({ t: 'feed', text, cls });
  G.feed(MODES[mode].name + ': ' + MODES[mode].desc, 'sys');
  updateReach(G);
  return G;
}

function mkChar(G, kind, isPlayer, name) {
  const c = {
    id: G.chars.length, kind, infected: false, isPlayer, bot: !isPlayer, name, fur: 0x8a5a33,
    pos: V3(), vel: V3(), yaw: 0, r: kind === 'monkey' ? 0.38 : 0.48, h: kind === 'monkey' ? 0.45 : 1.35,
    ground: false, wallN: null, lastN: V3(), climbing: false, climbCd: 0, gait: 0, stride: 0, landT: 0, landV: 0, stamina: 100,
    arms: 2, health: 100, alive: true, escaped: false, grabbedBy: null, holding: null, escapeBar: 0, mashAcc: 0,
    stunT: 0, stunImm: 0, emoteT: 0, slashT: 0, slashCd: 0, slashPend: 0, ripT: 0, wallJumpT: 0, dashT: 0, dashCd: 0, peels: PEEL.max, peelRe: 0, carry: 0, lungeT: 0, lungeCd: 2, grabCd: 0, attackCd: 0, roarCd: 6, fireCd: 0, invulnT: 0, gun: null, leapT: 0,
    hand2: false, killK: 0, killT: 0, killD: 0, limb: 0, ripCd: 0, thrown: null,
    inp: { x: 0, z: 0, sprint: false, jump: false, fire: false, grab: false, lunge: false, roar: false, use: false, mash: 0, drop: false, aim: null, emote: false, slash: false, peel: false },
    ai: { bad: new Map(), unreach: new Map(), pBest: 1e9, pT: 0, pk: -1, t: rnd(0.3), path: null, pi: 0, mode: 'wander', goalP: null, stuckT: 0, lastP: V3(), chkT: 0, idleT: 0, target: null, mem: new Map(), grabT: 0, atkT: 0.6, reach: null, reachT: 0, fireT: 0.4, strafe: rnd() < 0.5 ? 1 : -1 },
    st: { alive: 0, coins: 0, freed: 0, catches: 0, hits: 0, tasks: 0 },
  };
  G.chars.push(c);
  return c;
}
const center = (c, out) => out.set(c.pos.x, c.pos.y + c.r + c.h * 0.5, c.pos.z);
const eye = (c, out) => out.set(c.pos.x, c.pos.y + c.r * 2 + c.h * 0.85, c.pos.z);
const fwd = (c, out) => out.set(Math.sin(c.yaw), 0, Math.cos(c.yaw));
const isHunter = c => c.alive && c.kind === 'monster';
const isPrey = c => c.alive && !c.escaped && c.kind === 'monkey' && !c.thrown;
const sfx = (G, n, p) => G.ev.push({ t: 'sfx', n, x: p ? p.x : null, y: p ? p.y : null, z: p ? p.z : null });

// vùng quái đến được. Nhiều quái (Lây nhiễm) đứng trong vùng của nhau thì dùng chung một kết quả:
// nút k nằm trong vùng đến được của quái trước thì vùng của k là tập con, không phải tính lại (đỡ giật).
// Kết quả được giữ lại giữa các lần cập nhật cho tới khi cửa đóng mở (lưới dẫn đường đổi).
function updateReach(G) {
  const nav = G.world.nav;
  if (!G.reachCache || G.reachCache.ver !== nav.blockVer) G.reachCache = { ver: nav.blockVer, sets: [] };
  const cache = G.reachCache.sets, used = [];
  for (const h of G.chars) {
    if (!isHunter(h)) continue;
    const k = nearest(nav, tA.copy(h.pos).setY(h.pos.y + 0.4), 4); if (k < 0) continue;
    let r = cache.find(x => x[k]);
    if (!r) { r = reachSet(nav, k, AGENT.monster); cache.push(r); if (cache.length > 6) cache.shift(); }
    h.ai.reach = r; if (!used.includes(r)) used.push(r);
  }
  if (used.length === 1) { G.reachUnion.set(used[0]); return; }
  G.reachUnion.fill(0);
  for (const r of used) for (let i = 0; i < nav.N; i++) if (r[i]) G.reachUnion[i] = 1;
}

// ---------------- vòng mô phỏng
function step(G, dt) {
  if (G.over) { G.t += dt; return; }
  G.t += dt; G.left -= dt; G.frame = (G.frame || 0) + 1;
  G.thinks = 0; G.pathIt = 0; // mỗi khung hình chỉ cho vài bot tính đường, tránh giật khi cả đàn cùng nghĩ một lúc
  for (const c of G.chars) { if (!c.prev) c.prev = V3(); c.prev.copy(c.pos); c.pyaw = c.yaw; c.pgait = c.gait; }
  if (G.mode === 'song' && !G.exitsOpen && G.door >= 0 && G.left <= MODES.song.door) openExits(G, [G.door]);
  if (G.releaseT > 0) { G.releaseT -= dt; if (G.releaseT <= 0) { G.ev.push({ t: 'banner', text: MONSTER_NAME.toUpperCase() + ' ĐÃ ĐƯỢC THẢ!' }); sfx(G, 'roar', G.chars[0].pos); } }
  G.reachT -= dt; if (G.reachT <= 0) { G.reachT = 1; updateReach(G); }
  if (G.bellT == null) G.bellT = BELL.every;
  if (G.revealT > 0) G.revealT -= dt;
  G.bellT -= dt;
  if (G.bellT <= 0) {
    G.bellT = BELL.every; G.revealT = BELL.show;
    sfx(G, 'bell'); G.ev.push({ t: 'bell' });
    for (const p of G.chars) if (p.isPlayer && p.alive && !p.escaped) G.ev.push({ t: 'banner', to: p.id, text: p.kind === 'monster' ? 'CHUÔNG! THẤY KHỈ XUYÊN TƯỜNG' : 'CHUÔNG! QUÁI ĐANG THẤY BẠN' });
  }
  idleRule(G, dt);
  for (const c of G.chars) {
    if (!c.alive || c.escaped || c.thrown) continue;
    if (c.bot) (c.kind === 'monkey' ? aiMonkey : aiHunter)(G, c, dt);
  }
  for (const c of G.chars) {
    if (!c.alive || c.escaped) continue;
    c.st.alive += dt;
    for (const k of ['stunT', 'stunImm', 'lungeT', 'lungeCd', 'grabCd', 'attackCd', 'roarCd', 'fireCd', 'invulnT', 'climbCd', 'leapT', 'mantleT', 'emoteT', 'ripT', 'slashT', 'slashCd', 'wallJumpT', 'vaultT', 'dashT', 'dashCd', 'flipT', 'tauntCd', 'climbBoostT', 'glideT', 'ripCd']) if (c[k] > 0) c[k] -= dt;
    if (c.grabbedBy || c.thrown) continue;
    if (c.kind === 'monkey') ctlMonkey(G, c, dt); else ctlHunter(G, c, dt);
    // chuột phải: quái chém (trúng khỉ là nát xác), khỉ đấm vào không khí
    if (c.inp.slash && c.slashCd <= 0 && !c.holding && c.stunT <= 0 && !(c.ripT > 0) && !(c.kind === 'monster' && !c.infected && G.releaseT > 0)) swing(G, c);
    if (c.slashPend > 0) { c.slashPend -= dt; if (c.slashPend <= 0) slashHit(G, c); }
    if (c.inp.fire) { if (c.gun) fire(G, c, c.inp.aim); }
    if (c.inp.drop && c.gun) dropGun(G, c);
    if (c.inp.emote && c.ground && !c.holding) { c.emoteT = c.emoteT > 0 ? 0 : 3; if (c.emoteT) sfx(G, 'emote', c.pos); }
    if (c.emoteT > 0 && (hyp2(c.vel.x, c.vel.z) > 1.2 || !c.ground)) c.emoteT = 0;
  }
  // vật lý: di chuyển, tách nhau, rồi mới va chạm tường (để không bị đẩy xuyên tường)
  for (const c of G.chars) {
    if (!c.alive || c.escaped || c.grabbedBy || c.thrown) continue;
    if (!c.climbing) c.vel.y -= 22 * dt * (c.glideT > 0 ? 0.35 : 1);
    if (c.vel.y < -20) c.vel.y = -20;
    // bay nhanh (cú phóng khỏi tường): chia nhỏ bước di chuyển để không xuyên qua tường mỏng
    const sub = Math.min(4, Math.ceil(c.vel.length() * dt / (c.r * 0.7)));
    if (sub > 1) for (let i = 1; i < sub; i++) { c.pos.addScaledVector(c.vel, dt / sub); collide(G.world, c); }
    c.pos.addScaledVector(c.vel, sub > 1 ? dt / sub : dt);
  }
  separate(G);
  for (const c of G.chars) {
    if (!c.alive || c.escaped || c.grabbedBy || c.thrown) continue;
    const wasG = c.ground, vy = c.vel.y;
    collide(G.world, c);
    if (!wasG && c.ground && vy < -3) { c.landT = 0.22; c.landV = Math.min(1, -vy / 14); if (c.kind === 'monster' && vy < -7) sfx(G, 'thud', c.pos); }
    if (c.ground) c.airCap = 0;
    if (c.landT > 0) c.landT -= dt;
    c.stride = (c.stride || 0) + hyp2(c.vel.x, c.vel.z) * dt;
    if (c.wallN && c.ground && !c.climbing && hyp2(c.vel.x, c.vel.z) > 0.3) stepUp(G.world, c, c.vel.x, c.vel.z, 0.6);
    if (((G.frame + c.id) % 20) === 0 && insideSolid(G.world, center(c, tA))) unstick(G, c);
    const pl = G.world.play;
    if (c.pos.y < pl.min.y - 6 || c.pos.x < pl.min.x || c.pos.x > pl.max.x || c.pos.z < pl.min.z || c.pos.z > pl.max.z) respawn(G, c);
  }
  grabs(G, dt);
  holdKills(G, dt);
  flights(G, dt);
  items(G, dt);
  peels(G, dt);
  for (const c of G.chars) { const I = c.inp; I.jump = I.fire = I.grab = I.lunge = I.roar = I.drop = I.emote = I.slash = I.peel = false; I.mash = 0; }
  checkEnd(G);
}

function unstick(G, c) {
  const nav = G.world.nav, k = nearest(nav, tB.copy(c.pos).setY(c.pos.y + 0.3), 6);
  if (k < 0) return respawn(G, c);
  c.pos.set(nav.nodes.x[k], nav.nodes.y[k] + 0.05, nav.nodes.z[k]); c.vel.set(0, 0, 0); c.climbing = false;
}
function respawn(G, c) {
  const nav = G.world.nav, M = G.world.markers;
  const p = c.kind === 'monkey' ? pick(M.monkey) : (M.monster[0] || M.monkey[0]);
  const k = nearest(nav, tA.copy(p).setY(p.y + 0.4), 10);
  if (k >= 0) c.pos.set(nav.nodes.x[k], nav.nodes.y[k] + 0.05, nav.nodes.z[k]); else c.pos.copy(p);
  c.vel.set(0, 0, 0); c.climbing = false; c.ai.path = null;
}
function separate(G) {
  const cs = G.chars;
  for (let i = 0; i < cs.length; i++) {
    const a = cs[i]; if (!a.alive || a.escaped || a.grabbedBy || a.thrown) continue;
    for (let j = i + 1; j < cs.length; j++) {
      const b = cs[j]; if (!b.alive || b.escaped || b.grabbedBy || b.thrown) continue;
      if (a.holding === b || b.holding === a) continue;
      const dx = b.pos.x - a.pos.x, dz = b.pos.z - a.pos.z, R = a.r + b.r;
      if (Math.abs(dx) > R || Math.abs(dz) > R) continue;
      const ya = a.pos.y + a.r * 2 + a.h, yb = b.pos.y + b.r * 2 + b.h;
      if (a.pos.y > yb - 0.2 || b.pos.y > ya - 0.2) continue;
      let d = Math.hypot(dx, dz); if (d >= R) continue;
      let nx, nz; if (d < 1e-4) { const an = rnd(TAU); nx = Math.cos(an); nz = Math.sin(an); d = 0; } else { nx = dx / d; nz = dz / d; }
      const ma = a.kind === 'monster' ? 3 : 1, mb = b.kind === 'monster' ? 3 : 1, over = R - d;
      const fa = mb / (ma + mb), fb = ma / (ma + mb);
      a.pos.x -= nx * over * fa; a.pos.z -= nz * over * fa; b.pos.x += nx * over * fb; b.pos.z += nz * over * fb;
    }
  }
}

// bật lên bậc thấp (thùng, bục thấp): chạy tới là nhảy phắt lên mép, không phải leo chậm
const tDown = new THREE.Vector3(0, -1, 0);
function vault(G, c, n, maxH, fwd) {
  // dò ngay sau mép, từ thấp lên cao: chồng thùng bậc thang thì lấy bậc gần nhất
  const ox = c.pos.x - n.x * (c.r + 0.22), oz = c.pos.z - n.z * (c.r + 0.22);
  let dh = -1;
  for (const hh of [0.8, 1.3, maxH]) {
    tRay.origin.set(ox, c.pos.y + hh + 0.25, oz); tRay.direction.copy(tDown);
    const h = G.world.bvh.raycastFirst(tRay, THREE.DoubleSide);
    if (!h || h.face.normal.y < 0.7) continue;
    const d = h.point.y - c.pos.y; if (d < 0.25 || d > Math.min(hh + 0.05, maxH)) continue;
    // đủ chỗ đứng phía trên mép
    tRay.origin.set(ox, h.point.y + 0.05, oz); tRay.direction.set(0, 1, 0);
    const up = G.world.bvh.raycastFirst(tRay, THREE.DoubleSide); if (up && up.distance < 1.0) continue;
    dh = d; break;
  }
  if (dh < 0) return false;
  c.vel.y = Math.sqrt(2 * 22 * (dh + 0.35));
  const along = -(c.vel.x * n.x + c.vel.z * n.z), f = Math.max(along, fwd);
  c.vel.x = -n.x * f; c.vel.z = -n.z * f; c.climbing = false; c.ground = false;
  c.mantleT = 0.3; c.climbCd = 0.3; c.vaultT = 0.6; c.vaultX = -n.x; c.vaultZ = -n.z; c.vaultF = f; sfx(G, 'climb', c.pos);
  return true;
}
// trong cú phốc: va mép thùng không làm mất đà tiến, để người đáp gọn lên nóc
function vaultCarry(c) {
  if (!(c.vaultT > 0) || c.ground || c.climbing) return;
  const along = c.vel.x * c.vaultX + c.vel.z * c.vaultZ;
  if (along < c.vaultF) { c.vel.x += c.vaultX * (c.vaultF - along); c.vel.z += c.vaultZ * (c.vaultF - along); }
}
// ---------------- điều khiển khỉ: chống hai tay để đi, áp tường để leo, đạp tường để bật
// Tốc độ tăng giảm mượt theo gia tốc; nhịp tay (gait) chỉ thêm một cú dồn nhẹ mỗi lần chống tay.
export const MOVE = { walk: 5.6, sprint: 8.6, accel: 18, turnAccel: 30, brake: 12, airAccel: 9, airCap: 13, jump: 8.8, coyote: 0.14, buffer: 0.16, push: 1.1 };
function ctlMonkey(G, c, dt) {
  const I = c.inp;
  let mx = I.x, mz = I.z; const ml = hyp2(mx, mz); const mag = Math.min(1, ml); if (ml > 1e-3) { mx /= ml; mz /= ml; }
  const armsF = [0.55, 0.8, 1][c.arms];
  c.jumpBuf = Math.max(0, (c.jumpBuf || 0) - dt); c.coyote = Math.max(0, (c.coyote || 0) - dt); c.kickCd = Math.max(0, (c.kickCd || 0) - dt);
  if (I.jump) c.jumpBuf = MOVE.buffer;
  if (c.ground) c.coyote = MOVE.coyote;
  if (c.stunT > 0) { if (c.ground) { const f = Math.exp(-5 * dt); c.vel.x *= f; c.vel.z *= f; } c.climbing = false; return; }
  // vỏ chuối: hồi lại từng cái
  if (c.peels < PEEL.max) { c.peelRe += dt; if (c.peelRe >= PEEL.re) { c.peelRe = 0; c.peels++; } }
  if (I.peel && c.peels > 0 && !c.climbing) dropPeel(G, c);
  // lướt: phóng nhanh một đoạn ngắn theo hướng đang bấm, trong lúc lướt quái không tóm, không chém trúng
  if (I.lunge && c.dashCd <= 0 && !c.climbing) {
    let dx = mx, dz = mz; if (mag < 0.1) { fwd(c, tA); dx = tA.x; dz = tA.z; }
    c.dashT = DASH.t; c.dashCd = DASH.cd; c.invulnT = Math.max(c.invulnT, DASH.safe);
    c.vel.x = dx * DASH.v; c.vel.z = dz * DASH.v; if (!c.ground) c.vel.y = Math.max(c.vel.y, 1.5); c.airCap = DASH.v;
    c.emoteT = 0; sfx(G, 'leap', c.pos); G.ev.push({ t: 'dash', id: c.id });
  }
  if (c.dashT > 0) { c.stamina = Math.min(100, c.stamina + 10 * dt); return; }
  const spr = I.sprint && c.stamina > 4 && mag > 0.1;
  if (spr) c.stamina = Math.max(0, c.stamina - 22 * dt); else c.stamina = Math.min(100, c.stamina + (I.sprint ? 6 : 16) * dt);
  if (mag > 0.1 && !(c.isPlayer && I.face != null && (c.gun || I.fp))) c.yaw += angD(c.yaw, Math.atan2(mx, mz)) * Math.min(1, 12 * dt);
  if (c.isPlayer && (c.gun || I.fp) && I.face != null) c.yaw += angD(c.yaw, I.face) * Math.min(1, 16 * dt);
  const n = c.wallN;
  const into = n ? -(mx * n.x + mz * n.z) : 0;
  vaultCarry(c);
  if (n && c.arms > 0 && (c.ground || c.coyote > 0 || c.vaultT > 0) && !c.climbing && mag > 0.1 && into > 0.5 && c.climbCd <= 0 && vault(G, c, n, 1.75, 4.6)) return;
  let wantClimb = c.arms > 0 && n && mag > 0.1 && into > 0.5 && c.climbCd <= 0 && (!c.bot || I.climb) && c.pos.y < G.world.climbMax;
  // người chơi đã bám thì dính trên tường (xoay màn hình thoải mái), W trèo lên, S tụt xuống, Space bật đi
  const stick = c.climbing && c.isPlayer && I.kf != null && n && c.arms > 0;
  if (stick && !(I.kf < -0.1 && c.ground)) wantClimb = true;
  // vừa bật khỏi tường mà bay trúng tường khác thì tự bám luôn
  if (!wantClimb && c.wallJumpT > 0 && c.arms > 0 && n && !c.ground && c.climbCd <= 0 && c.bounceDir && -(c.bounceDir.x * n.x + c.bounceDir.z * n.z) > 0.45 && c.pos.y < G.world.climbMax) { wantClimb = true; if (!c.climbing) c.autoGrip = true; }
  // đã tự bám: giữ trên tường cho tới khi bấm nhảy hoặc kéo ra khỏi tường
  if (c.climbing && c.autoGrip && n && into > -0.5) wantClimb = true;
  if (wantClimb && !c.climbing) {
    // có phải tường thật (cao hơn bậc) không?
    let wall = false;
    for (const hy of [0.3, 0.75]) { tRay.origin.set(c.pos.x, c.pos.y + hy, c.pos.z); tRay.direction.set(-n.x, 0, -n.z); const h = G.world.bvh.raycastFirst(tRay, THREE.DoubleSide); if (h && h.distance < c.r + 0.35 && Math.abs(h.face.normal.y) < 0.5) wall = true; }
    if (wall) { c.climbing = true; c.vel.y = Math.max(c.vel.y, 0); }
  }
  if (c.climbing) {
    if (!n) {
      // lên tới mép: đu người qua mép
      c.vel.y = c.climbBoostT > 0 ? Math.min(Math.max(c.vel.y, 4.8), 5.2) : Math.max(c.vel.y, 4.8); c.climbBoostT = 0; c.vel.x = -c.lastN.x * 3.4; c.vel.z = -c.lastN.z * 3.4; c.climbing = false; c.climbCd = 0.25; c.mantleT = 0.35;
    } else if (c.pos.y >= G.world.climbMax) { c.climbing = false; c.climbCd = 1.2; c.vel.set(n.x * 2, 0, n.z * 2); }
    else if (!wantClimb && c.jumpBuf <= 0) { c.climbing = false; c.autoGrip = false; }
    else {
      c.lastN.copy(n);
      const prev = c.gait || 0; c.gait = prev + dt * (spr ? 2.5 : 1.9) * ((stick ? Math.abs(I.kf || 0) < 0.1 && Math.abs(I.ks || 0) < 0.1 : c.autoGrip && into <= 0.5) ? 0.15 : 1);
      if (Math.floor(c.gait * 2) !== Math.floor(prev * 2)) sfx(G, 'climb', c.pos);
      if (into > 0.5) c.autoGrip = false;
      const hang = stick ? Math.abs(I.kf) < 0.1 : c.autoGrip && into <= 0.5; // bám yên một chỗ, trượt xuống rất chậm
      let sp = hang ? -0.25 : (spr ? 4.7 : 3.5) * armsF * (0.82 + 0.18 * Math.cos(c.gait * TAU * 2));
      let along = -mx * n.z + mz * n.x;
      if (stick) { along = -(I.ks || 0); if (I.kf < -0.1) sp = -3.2; }
      if (c.climbBoostT > 0) sp = CLIMB_BOOST.cub * armsF; // vừa bấm nhảy khi nhìn vào tường: leo vọt lên
      const k = Math.min(1, 14 * dt);
      c.vel.x += (-n.x * 1.2 - n.z * along * 1.8 - c.vel.x) * k; c.vel.z += (-n.z * 1.2 + n.x * along * 1.8 - c.vel.z) * k; c.vel.y += (sp - c.vel.y) * k;
      if (c.jumpBuf > 0) { if (!lookLeap(G, c, n, I)) wallBounce(G, c, n, mx, mz, mag); return; }
      return;
    }
  }
  const top = (spr ? MOVE.sprint : MOVE.walk) * armsF;
  const sp0 = hyp2(c.vel.x, c.vel.z);
  if (c.ground) {
    if (mag > 0.1) {
      // nhịp chống tay: tần số tăng theo tốc độ; mỗi nửa nhịp là một lần tay chạm sàn
      const prev = c.gait || 0; c.gait = prev + dt * (1.2 + sp0 * 0.36);
      // mỗi lần tay chống xuống: một cú đẩy nhẹ, chạy càng đều càng giữ được đà
      // (cú đẩy không đưa quá 112% tốc độ tối đa, nếu không đà cứ cộng dồn mãi thành chạy nhanh vô hạn)
      if (Math.floor(c.gait * 2) !== Math.floor(prev * 2)) {
        sfx(G, 'push', c.pos);
        if (sp0 > 1.5 && sp0 < top * 1.12) {
          c.vel.x += mx * MOVE.push * mag; c.vel.z += mz * MOVE.push * mag;
          const s1 = hyp2(c.vel.x, c.vel.z), lim = top * 1.12; if (s1 > lim) { c.vel.x *= lim / s1; c.vel.z *= lim / s1; }
        }
      }
      const tx = mx * top * mag, tz = mz * top * mag;
      let dvx = tx - c.vel.x, dvz = tz - c.vel.z; const dl = hyp2(dvx, dvz);
      const dot = sp0 > 0.5 ? (c.vel.x * mx + c.vel.z * mz) / sp0 : 1;
      let acc = (dot < 0.3 ? MOVE.turnAccel : MOVE.accel) * dt;
      if (sp0 > top * 1.02 && dot > 0.7) acc = 4 * dt; // giữ đà khi đáp xuống từ cú nhảy hoặc sau cú đẩy
      if (dl > acc) { dvx *= acc / dl; dvz *= acc / dl; }
      c.vel.x += dvx; c.vel.z += dvz;
    } else {
      const acc = MOVE.brake * dt;
      if (sp0 <= acc) { c.vel.x = 0; c.vel.z = 0; } else { c.vel.x -= c.vel.x / sp0 * acc; c.vel.z -= c.vel.z / sp0 * acc; }
    }
  } else {
    // trên không: bẻ hướng nhẹ, giữ đà
    c.vel.x += mx * MOVE.airAccel * dt * mag; c.vel.z += mz * MOVE.airAccel * dt * mag;
    const sp = hyp2(c.vel.x, c.vel.z), cap = Math.max(MOVE.airCap, c.airCap || 0); if (sp > cap) { c.vel.x *= cap / sp; c.vel.z *= cap / sp; }
    // đạp tường để bật ngược ra
    if (c.jumpBuf > 0 && c.coyote <= 0 && n && c.arms > 0 && c.kickCd <= 0) { wallBounce(G, c, n, mx, mz, mag); c.kickCd = 0.35; }
  }
  // nhảy qua đầu quái: gần quái mà nhảy về phía nó thì bật cao lộn qua đầu (quái không tóm được khi khỉ đang bay qua đầu)
  if (c.jumpBuf > 0 && c.coyote > 0 && c.arms > 0) {
    const m = nearHunter(G, c, 3.4);
    if (m) {
      const dx = m.pos.x - c.pos.x, dz = m.pos.z - c.pos.z, d = Math.hypot(dx, dz) || 1;
      let ux = dx / d, uz = dz / d;
      const toward = mag > 0.1 ? mx * ux + mz * uz : 1;
      if (toward > 0.35) {
        if (mag > 0.1) { ux = ux * 0.6 + mx * 0.4; uz = uz * 0.6 + mz * 0.4; const l = Math.hypot(ux, uz) || 1; ux /= l; uz /= l; }
        const H = Math.max(9.5, hyp2(c.vel.x, c.vel.z)) * [0.8, 0.9, 1][c.arms];
        c.vel.set(ux * H, 11.6, uz * H); c.airCap = H + 0.3; c.yaw = Math.atan2(ux, uz);
        c.ground = false; c.coyote = 0; c.jumpBuf = 0; c.flipT = 0.75; c.leapT = 0.5; sfx(G, 'leap', c.pos);
        if (c.tauntCd <= 0) { c.tauntCd = 4; sfx(G, 'emote', c.pos); G.feed(c.name + ' lộn qua đầu ' + m.name + ', trêu tức quái!', 'good'); }
        return;
      }
    }
  }
  // rơi trúng đầu quái: nảy lên lại
  if (!c.ground && c.vel.y < 0 && c.arms > 0) {
    for (const m of G.chars) {
      if (m.kind !== 'monster' || !m.alive || m.escaped) continue;
      const top = m.pos.y + m.r * 2 + m.h, dx = c.pos.x - m.pos.x, dz = c.pos.z - m.pos.z;
      if (c.pos.y < top - 0.45 || c.pos.y > top + 0.35 || hyp2(dx, dz) > m.r + c.r + 0.15) continue;
      c.pos.y = Math.max(c.pos.y, top); c.vel.y = 9.6; c.flipT = 0.6; c.coyote = 0; c.jumpBuf = 0;
      const d = hyp2(dx, dz); if (d > 0.05) { c.vel.x += dx / d * 3; c.vel.z += dz / d * 3; c.airCap = Math.max(c.airCap || 0, hyp2(c.vel.x, c.vel.z)); }
      sfx(G, 'emote', c.pos);
      if (c.tauntCd <= 0) { c.tauntCd = 4; G.feed(c.name + ' nhảy lên đầu ' + m.name + ' rồi bật đi!', 'good'); }
      break;
    }
  }
  if (c.jumpBuf > 0 && c.coyote > 0) {
    c.vel.y = MOVE.jump; c.vel.x += mx * 3.0 * mag; c.vel.z += mz * 3.0 * mag;
    const sp = hyp2(c.vel.x, c.vel.z); c.airCap = sp;
    c.ground = false; c.coyote = 0; c.jumpBuf = 0; sfx(G, 'leap', c.pos); c.leapT = 0.5;
  }
}

// ---------------- điều khiển quái Mặt Cười: chạy nhanh, áp tường là bò lên như khỉ, tới mép thì đu qua
function ctlHunter(G, c, dt) {
  const I = c.inp;
  if (!c.infected && G.releaseT > 0) { c.vel.x = c.vel.z = 0; c.climbing = false; return; }
  if (c.stunT > 0) { const f = Math.exp(-6 * dt); c.vel.x *= f; c.vel.z *= f; c.climbing = false; return; }
  // đang xé xác: đứng tại chỗ một lúc
  if (c.ripT > 0) { const f = Math.exp(-10 * dt); c.vel.x *= f; c.vel.z *= f; c.climbing = false; return; }
  const P = G.diffFor(c);
  let mx = I.x, mz = I.z; const ml = hyp2(mx, mz); const mag = Math.min(1, ml); if (ml > 1e-3) { mx /= ml; mz /= ml; }
  const run = c.isPlayer ? HUNT.run : P.run, walk = c.isPlayer ? HUNT.walk : P.walk;
  let spd = (I.sprint ? run : walk) * (c.infected ? 0.94 : 1) * (c.holding ? (c.killK ? 0.15 : c.hand2 ? 0.55 : 0.7) : 1) * mag;
  // leo tường
  const n = c.wallN;
  const into = n ? -(mx * n.x + mz * n.z) : 0;
  vaultCarry(c);
  if (n && (c.ground || c.vaultT > 0) && !c.climbing && !c.holding && c.lungeT <= 0 && mag > 0.1 && into > 0.5 && c.climbCd <= 0 && vault(G, c, n, 2.0, 5.2)) return;
  let wantClimb = !c.holding && c.lungeT <= 0 && n && mag > 0.1 && into > 0.5 && c.climbCd <= 0 && (!c.bot || I.climb) && c.pos.y < G.world.climbMax;
  // người chơi làm quái: bám rồi thì dính trên tường như khỉ con; vừa bật khỏi tường mà bay trúng tường khác thì tự bám
  const stick = c.climbing && c.isPlayer && I.kf != null && n && !c.holding;
  if (stick && !(I.kf < -0.1 && c.ground)) wantClimb = true;
  if (!wantClimb && c.isPlayer && c.wallJumpT > 0 && n && !c.ground && !c.holding && c.climbCd <= 0 && c.bounceDir && -(c.bounceDir.x * n.x + c.bounceDir.z * n.z) > 0.45 && c.pos.y < G.world.climbMax) wantClimb = true;
  if (wantClimb && !c.climbing) {
    let wall = false;
    for (const hy of [0.35, 1.1]) { tRay.origin.set(c.pos.x, c.pos.y + hy, c.pos.z); tRay.direction.set(-n.x, 0, -n.z); const h = G.world.bvh.raycastFirst(tRay, THREE.DoubleSide); if (h && h.distance < c.r + 0.4 && Math.abs(h.face.normal.y) < 0.5) wall = true; }
    if (wall) { c.climbing = true; c.vel.y = Math.max(c.vel.y, 0); sfx(G, 'scrape', c.pos); }
  }
  if (c.climbing) {
    if (!n) {
      c.vel.y = c.climbBoostT > 0 ? Math.min(Math.max(c.vel.y, 5.0), 5.6) : Math.max(c.vel.y, 5.0); c.climbBoostT = 0; c.vel.x = -c.lastN.x * 3.8; c.vel.z = -c.lastN.z * 3.8; c.climbing = false; c.climbCd = 0.35; c.mantleT = 0.4;
    } else if (c.pos.y >= G.world.climbMax || c.holding) { c.climbing = false; c.climbCd = 1.2; c.vel.set(n.x * 2, 0, n.z * 2); }
    else if (!wantClimb && !I.jump) { c.climbing = false; c.climbCd = 0.2; }
    else {
      c.lastN.copy(n);
      const still = stick && Math.abs(I.kf) < 0.1 && Math.abs(I.ks || 0) < 0.1;
      const prev = c.gait || 0; c.gait = prev + dt * (I.sprint ? 2.6 : 2) * (still ? 0.15 : 1);
      if (Math.floor(c.gait * 2) !== Math.floor(prev * 2)) sfx(G, 'claw', c.pos);
      const base = c.isPlayer ? (I.sprint ? HUNT.climbRun : HUNT.climb) : P.climb * (I.sprint ? 1.2 : 1);
      let sp = base * (c.infected ? 0.9 : 1) * (0.85 + 0.15 * Math.cos(c.gait * TAU * 2));
      let along = -mx * n.z + mz * n.x;
      if (stick) { along = -(I.ks || 0); if (I.kf < -0.1) sp = -3.6; else if (Math.abs(I.kf) < 0.1) sp = -0.25; }
      if (c.climbBoostT > 0) sp = CLIMB_BOOST.mon;
      const k = Math.min(1, 12 * dt);
      c.vel.x += (-n.x * 1.2 - n.z * along * 1.6 - c.vel.x) * k; c.vel.z += (-n.z * 1.2 + n.x * along * 1.6 - c.vel.z) * k; c.vel.y += (sp - c.vel.y) * k;
      if (I.jump && !lookLeap(G, c, n, I)) { c.vel.set(n.x * 5.5 + mx * 1.5, 6.4, n.z * 5.5 + mz * 1.5); c.climbing = false; c.climbCd = 0.5; sfx(G, 'leap', c.pos); }
      c.yaw += angD(c.yaw, Math.atan2(-n.x, -n.z)) * Math.min(1, 10 * dt);
      if (I.roar && c.roarCd <= 0) roar(G, c);
      return;
    }
  }
  if (c.lungeT > 0) { /* đang lao: giữ đà */ }
  else if (c.ground) { const k = Math.min(1, 6.5 * dt); c.vel.x += (mx * spd - c.vel.x) * k; c.vel.z += (mz * spd - c.vel.z) * k; if (mag > 0.1) { const prev = c.gait || 0; c.gait = prev + dt * (1 + hyp2(c.vel.x, c.vel.z) * 0.3); if (Math.floor(c.gait * 2) !== Math.floor(prev * 2)) sfx(G, 'step', c.pos); } }
  else {
    c.vel.x += mx * 6 * dt; c.vel.z += mz * 6 * dt;
    const sp = hyp2(c.vel.x, c.vel.z), cap = Math.max(run, c.airCap || 0); if (sp > cap) { c.vel.x *= cap / sp; c.vel.z *= cap / sp; }
  }
  if (c.isPlayer && I.face != null) c.yaw += angD(c.yaw, I.face) * Math.min(1, 14 * dt);
  else if (mag > 0.1 && c.lungeT <= 0) c.yaw += angD(c.yaw, Math.atan2(mx, mz)) * Math.min(1, 8 * dt);
  if (I.jump && c.ground) {
    // nhảy xa: bật lên cao và lao theo hướng đang chạy
    c.vel.y = 9.0; c.ground = false;
    const b = mag > 0.1 ? 4.2 : 0; c.vel.x += mx * b; c.vel.z += mz * b; c.airCap = hyp2(c.vel.x, c.vel.z) + 0.5; sfx(G, 'leap', c.pos);
  }
  if (I.lunge && c.lungeCd <= 0 && c.ground && !c.holding) {
    fwd(c, tA); c.lungeT = 0.38; c.lungeCd = 5; c.vel.x = tA.x * 15; c.vel.z = tA.z * 15; c.vel.y = 2.4; sfx(G, 'lunge', c.pos);
  }
  // vòng 10: đang cầm khỉ thì chuột phải đổi cầm 1 tay / 2 tay, chuột trái ra đòn kết liễu, G nhổ tay khỉ.
  // Không cầm gì mà bấm G thì vứt cánh tay đang cầm.
  if (c.holding) {
    if (I.grab && !c.killK) { c.hand2 = !c.hand2; sfx(G, 'grab', c.holding.pos); }
    if (I.drop && !c.killK) ripArm(G, c);
    if (I.slash) startKill(G, c);
  } else {
    if (I.drop && c.limb) dropLimb(G, c);
    if ((I.grab && c.grabCd <= 0) || c.lungeT > 0) tryGrab(G, c, !I.grab);
  }
  if (I.roar && c.roarCd <= 0) roar(G, c);
}

// người chơi bám tường mà bấm nhảy:
// - nhìn vào tường: leo vọt lên (mỗi lần bấm là một cú vươn tay leo nhanh)
// - nhìn ra chỗ khác: phóng rất nhanh theo hướng màn hình, lướt một đoạn rồi bám tường phía trước
// Ngẩng lên thì bay cao hơn, cúi xuống thì bay thấp.
const CLIMB_BOOST = { cub: 8.6, mon: 9.4, t: 0.34 }; // vòng 9: hãm lại, mỗi lần bấm leo vọt khoảng 2,5 m
function lookLeap(G, c, n, I) {
  if (!c.isPlayer || I.lookYaw == null) return false;
  let lx = Math.sin(I.lookYaw), lz = Math.cos(I.lookYaw);
  const away = lx * n.x + lz * n.z;
  const mon = c.kind === 'monster';
  if (away < -0.35) {
    if (c.pos.y >= G.world.climbMax - 0.5) return false;
    c.climbBoostT = CLIMB_BOOST.t; c.climbing = true; c.jumpBuf = 0;
    c.vel.y = mon ? CLIMB_BOOST.mon : CLIMB_BOOST.cub * [0.7, 0.85, 1][c.arms];
    c.gait = (c.gait || 0) + 0.25; c.boostN = (c.boostN || 0) + 1;
    sfx(G, mon ? 'claw' : 'climb', c.pos); c.leapT = 0.3;
    return true;
  }
  if (away < 0.3) { lx += n.x * (0.3 - away); lz += n.z * (0.3 - away); }
  const l = Math.hypot(lx, lz) || 1; lx /= l; lz /= l;
  const p = clamp(I.lookP || 0, -0.6, 0.9);
  // vòng 9: hãm lại, ở giữa bản 7 (17,5 m/s) và bản 8 (25,5 m/s)
  const H = (mon ? 23 : 21 * [0.7, 0.85, 1][c.arms]) * (1 - Math.max(0, p) * 0.3);
  const vy = clamp(6.2 + Math.sin(p) * 8, 3.4, 12);
  c.vel.set(lx * H, vy, lz * H); c.airCap = H + 0.3; c.glideT = 0.18;
  c.climbing = false; c.autoGrip = false; c.climbCd = 0.22; c.jumpBuf = 0; c.wallJumpT = 1.8; c.ground = false; c.climbBoostT = 0;
  c.yaw = Math.atan2(lx, lz); c.bounceDir = { x: lx, z: lz };
  sfx(G, 'leap', c.pos); c.leapT = 0.5;
  return true;
}
function nearHunter(G, c, R) {
  let best = null, bd = R;
  for (const m of G.chars) {
    if (m === c || m.kind !== 'monster' || !m.alive || m.escaped || Math.abs(m.pos.y - c.pos.y) > 1.3) continue;
    const d = hyp2(m.pos.x - c.pos.x, m.pos.z - c.pos.z); if (d < bd) { bd = d; best = m; }
  }
  return best;
}
// bám tường mà bấm nhảy: bật mạnh ra xa (theo hướng phím đang bấm, mặc định thẳng ra sau lưng) để bay sang tường bên cạnh
function wallBounce(G, c, n, mx, mz, mag) {
  let dx = n.x, dz = n.z;
  if (mag > 0.1) { const along = mx * -n.z + mz * n.x, away = mx * n.x + mz * n.z; dx = n.x * (0.75 + Math.max(0, away) * 0.25) + -n.z * along * 0.95; dz = n.z * (0.75 + Math.max(0, away) * 0.25) + n.x * along * 0.95; }
  const l = Math.hypot(dx, dz) || 1, H = 13 * [0.7, 0.85, 1][c.arms]; // đủ xa để bay sang tường bên kia (13 m)
  c.vel.set(dx / l * H, 8.4, dz / l * H); c.airCap = H + 0.3;
  c.climbing = false; c.autoGrip = false; c.climbCd = 0.28; c.jumpBuf = 0; c.wallJumpT = 1.4; c.ground = false;
  c.yaw = Math.atan2(dx, dz); c.bounceDir = { x: dx / l, z: dz / l }; // nhớ hướng bật: va vào tường phía trước thì bám (va chạm đã triệt vận tốc)
  sfx(G, 'leap', c.pos); c.leapT = 0.5;
}
// vung tay: quái chém bằng vũ khí (hoặc đấm), khỉ đấm vào không khí
function swing(G, c) {
  const mon = c.kind === 'monster';
  c.slashT = mon ? 0.5 : 0.32; c.slashCd = mon ? 1.25 : 0.55;
  if (mon) c.slashPend = 0.16;
  const blade = mon && (c.weap === 'saw' || c.weap === 'cleaver');
  sfx(G, blade ? 'slash' : 'swipe', c.pos);
  G.ev.push({ t: 'swing', id: c.id });
}
function slashHit(G, c) {
  if (!c.alive || c.kind !== 'monster' || c.stunT > 0) return;
  center(c, tA); fwd(c, tB);
  let best = null, bd = 1e9;
  for (const m of G.chars) {
    if (!isPrey(m) || m.grabbedBy || m.invulnT > 0) continue;
    center(m, tC); const dx = tC.x - tA.x, dz = tC.z - tA.z, dy = tC.y - tA.y, d = Math.hypot(dx, dz);
    if (d > c.r + m.r + 1.45 || dy > 2.2 || dy < -1.7) continue;
    if (d > 0.8 && (dx * tB.x + dz * tB.z) / d < 0.4) continue;
    if (!los(G.world, eye(c, tD), tC)) continue;
    if (d < bd) { bd = d; best = m; }
  }
  if (!best) return;
  const m = best; c.st.catches++;
  if (m.gun) dropGun(G, m);
  if (G.mode === 'nhiem') { c.holding = m; m.grabbedBy = c; caught(G, m, c); return; }
  m.alive = false; m.carry = 0; c.ripT = 0.35;
  sfx(G, 'hitcub', m.pos); sfx(G, 'split', m.pos);
  G.ev.push({ t: 'shred', id: m.id, by: c.id, p: m.pos.clone(), dir: tB.clone() });
  G.feed(c.name + ' chém nát ' + m.name + '!', 'bad');
  if (m.isPlayer) G.ev.push({ t: 'banner', to: m.id, text: 'BẠN ĐÃ BỊ CHÉM NÁT' });
  G.ev.push({ t: 'caught', id: m.id });
}
// thả vỏ chuối ngay sau lưng; quái giẫm phải là trượt ngã (khỉ không trượt)
function dropPeel(G, c) {
  fwd(c, tA);
  const p = V3().set(c.pos.x - tA.x * (c.r + 0.35), c.pos.y + 0.05, c.pos.z - tA.z * (c.r + 0.35));
  if (rayHit(G.world, center(c, tB), tC.set(-tA.x, 0, -tA.z), c.r + 0.4) < c.r + 0.35) p.set(c.pos.x, c.pos.y + 0.05, c.pos.z);
  // vỏ rơi xuống mặt sàn ngay dưới chỗ thả (đang bay hay bám tường cũng vậy)
  tB.set(p.x, p.y + 0.4, p.z); const dd = rayHit(G.world, tB, tC.set(0, -1, 0), 12); if (dd < 12) p.y = tB.y - dd + 0.02;
  c.peels--; c.peelRe = c.peels < PEEL.max ? c.peelRe : 0;
  const pe = { id: G.peelId++, p, by: c.id, life: PEEL.life, arm: 0.12 };
  G.peelsOut.push(pe); G.ev.push({ t: 'peel', id: pe.id, p: p.clone() }); sfx(G, 'emote', c.pos);
  if (G.peelsOut.length > 24) { const o = G.peelsOut.shift(); G.ev.push({ t: 'peelGone', id: o.id }); }
}
function peels(G, dt) {
  if (!G.peelsOut.length) return;
  for (const pe of G.peelsOut) {
    pe.life -= dt; if (pe.arm > 0) pe.arm -= dt;
    if (pe.life <= 0 || pe.used || pe.arm > 0) continue;
    for (const h of G.chars) {
      if (!isHunter(h) || h.holding || h.stunImm > 0 || !h.alive) continue;
      const dx = h.pos.x - pe.p.x, dz = h.pos.z - pe.p.z, dy = h.pos.y - pe.p.y;
      if (dx * dx + dz * dz > PEEL.r * PEEL.r || dy > 0.7 || dy < -0.5) continue;
      pe.used = true;
      h.stunT = Math.max(h.stunT, PEEL.stun); h.stunImm = PEEL.imm; h.climbing = false; h.lungeT = 0;
      const sp = hyp2(h.vel.x, h.vel.z) || 1; h.vel.set(h.vel.x / sp * 4, 3.2, h.vel.z / sp * 4);
      sfx(G, 'thud', h.pos); G.ev.push({ t: 'slip', id: h.id, p: pe.p.clone() });
      const by = G.chars[pe.by]; if (by) by.st.slips = (by.st.slips || 0) + 1;
      G.feed(h.name + ' giẫm vỏ chuối' + (by ? ' của ' + by.name : '') + ', trượt ngã!', 'good');
      break;
    }
  }
  G.peelsOut = G.peelsOut.filter(pe => { const keep = pe.life > 0 && !pe.used; if (!keep) G.ev.push({ t: 'peelGone', id: pe.id }); return keep; });
}
function tryGrab(G, c, auto) {
  center(c, tA); fwd(c, tB);
  let best = null, bd = 1e9;
  for (const m of G.chars) {
    if (!isPrey(m) || m.grabbedBy || m.invulnT > 0) continue;
    if (m.flipT > 0 && m.pos.y > c.pos.y + 1.1) continue; // khỉ đang lộn qua đầu quái
    center(m, tC); const dx = tC.x - tA.x, dz = tC.z - tA.z, dy = tC.y - tA.y, d = Math.hypot(dx, dz);
    const reach = auto ? c.r + m.r + 0.45 : 1.55 + c.r;
    if (d > reach || dy > 2.5 || dy < -1.6) continue;
    if (d > 0.9 && (dx * tB.x + dz * tB.z) / d < 0.35) continue;
    if (!los(G.world, eye(c, tD), tC)) continue;
    if (d < bd) { bd = d; best = m; }
  }
  if (!auto) c.grabCd = best ? 0.9 : 0.55;
  if (!best) { if (!auto) sfx(G, 'swipe', c.pos); return; }
  c.holding = best; best.grabbedBy = c; best.health = 100; best.escapeBar = 0; best.climbing = false; best.mashAcc = 0;
  // bot giữ khỉ một lúc trước khi ra đòn (khỉ còn kịp giãy thoát); người chơi làm quái thì đánh gần như ngay
  c.lungeT = 0; c.vel.x *= 0.2; c.vel.z *= 0.2; c.attackCd = c.isPlayer ? 0.3 : G.diffFor(c).atk * rnd(0.9, 1.2); c.climbing = false;
  if (best.gun) dropGun(G, best);
  sfx(G, 'grab', best.pos);
  G.feed(c.name + ' tóm được ' + best.name + '!', 'bad');
  if (best.isPlayer) G.ev.push({ t: 'banner', to: best.id, text: 'BỊ TÓM RỒI, KHÔNG THOÁT ĐƯỢC NỮA!' });
}
// ---------------- vòng 10: các đòn kết liễu khi đang cầm khỉ
// 1 bóp nát trong nắm tay, 2 đập xuống đất, 3 ném vào tường, 4 xé đôi (cầm 2 tay).
// Cầm 1 tay: đòn chọn theo hướng nhìn của người chơi (ngẩng lên: bóp nát, nhìn xuống: đập, nhìn thẳng: ném).
export const KILL = { crush: 1, slam: 2, throw: 3, tear: 4 };
const KILL_T = [0, 0.55, 0.46, 0.34, 0.3];
export function killChoice(c) {
  if (c.hand2) return KILL.tear;
  if (c.bot || !c.inp || c.inp.lookP == null) return c.ai.killPick || KILL.crush;
  const lp = c.inp.lookP;
  return lp < -0.4 ? KILL.slam : lp > 0.3 ? KILL.crush : KILL.throw;
}
function startKill(G, c) {
  if (c.attackCd > 0 || c.killK || !c.holding) return;
  const m = c.holding;
  if (G.mode === 'nhiem') { c.attackCd = 1.2; G.ev.push({ t: 'hit', id: m.id }); caught(G, m, c); return; }
  const k = killChoice(c);
  c.killK = k; c.killT = c.killD = KILL_T[k]; c.attackCd = 1.2;
  if (k === KILL.crush) sfx(G, 'grab', m.pos);
  else if (k === KILL.throw) sfx(G, 'lunge', c.pos);
  else sfx(G, 'swipe', c.pos);
}
function holdKills(G, dt) {
  for (const c of G.chars) {
    if (!c.killK) continue;
    const m = c.holding;
    if (!c.alive || !m || m.grabbedBy !== c) { c.killK = 0; c.killT = 0; continue; }
    c.killT -= dt; if (c.killT > 0) continue;
    const k = c.killK; c.killK = 0; c.killT = 0;
    m.health = 0; G.ev.push({ t: 'hit', id: m.id });
    if (k === KILL.throw) throwCub(G, c, m);
    else caught(G, m, c, k);
  }
}
// ném khỉ: khỉ bay theo hướng nhìn, đập vào tường (hoặc rơi xuống sàn) là nát
const THROW = { v: 24, up: 2.2, max: 2.2 };
function throwCub(G, c, m) {
  c.holding = null; m.grabbedBy = null; c.hand2 = false; c.st.catches++;
  holdPoint(G, c, tB);
  const I = c.inp || {};
  const yw = c.isPlayer && I.lookYaw != null ? I.lookYaw : c.yaw, pt = clamp(c.isPlayer && I.lookP != null ? I.lookP : 0.05, -0.5, 0.9);
  tA.set(Math.sin(yw) * Math.cos(pt), Math.sin(pt), Math.cos(yw) * Math.cos(pt));
  m.thrown = { by: c.id, t: 0 };
  m.pos.set(tB.x, tB.y - 0.45, tB.z);
  m.vel.copy(tA).multiplyScalar(THROW.v); m.vel.y += THROW.up;
  m.climbing = false; m.ground = false; c.ripT = 0.5;
  if (m.carry) { if (m.isPlayer) G.ev.push({ t: 'feed', to: m.id, text: 'Mất ' + m.carry + ' chuối đang mang vì chưa kịp cất vào thùng.', cls: 'bad' }); m.carry = 0; }
  if (m.gun) dropGun(G, m);
  G.ev.push({ t: 'throw', id: m.id, by: c.id });
  sfx(G, 'scream', m.pos); sfx(G, 'whoosh', c.pos);
}
function flights(G, dt) {
  for (const m of G.chars) {
    const f = m.thrown; if (!f || !m.alive) continue;
    f.t += dt;
    m.vel.y -= 11 * dt;
    center(m, tA);
    const sp = m.vel.length(), step = sp * dt;
    tC.copy(m.vel).divideScalar(sp || 1);
    const d = rayHit(G.world, tA, tC, step + m.r);
    if (d < step + m.r || f.t > THROW.max) {
      const go = Math.max(0, d - m.r * 0.6);
      m.pos.addScaledVector(tC, Math.min(go, step));
      const by = G.chars[f.by] || m; m.thrown = null;
      splatKill(G, m, by, tA.copy(m.pos).addScaledVector(tC, m.r).setY(m.pos.y + m.r + m.h * 0.5), tC);
      continue;
    }
    m.pos.addScaledVector(m.vel, dt);
    m.yaw += dt * 9;
  }
}
function splatKill(G, m, by, p, dir) {
  m.alive = false; m.vel.set(0, 0, 0);
  sfx(G, 'wallsplat', p);
  G.ev.push({ t: 'splat', id: m.id, by: by.id, p: p.clone(), dir: dir.clone() });
  G.feed(by.name + ' ném ' + m.name + ' nát bét vào tường!', 'bad');
  if (m.isPlayer) G.ev.push({ t: 'banner', to: m.id, text: 'BẠN BỊ NÉM NÁT VÀO TƯỜNG' });
  G.ev.push({ t: 'caught', id: m.id });
}
// G: nhổ một tay khỉ đang cầm (tay trái trước, rồi tay phải). Quái cầm luôn cánh tay đó thay vũ khí.
function ripArm(G, c) {
  const m = c.holding; if (!m || c.ripCd > 0) return;
  c.ripCd = 0.7;
  if (m.arms <= 0) { if (c.isPlayer) G.ev.push({ t: 'banner', to: c.id, text: 'KHỈ NÀY HẾT TAY ĐỂ NHỔ RỒI' }); return; }
  m.arms--; c.limb = m.id + 1;
  const side = m.arms === 1 ? 'L' : 'R';
  sfx(G, 'armrip', m.pos);
  G.ev.push({ t: 'limb', id: m.id, by: c.id, side });
  G.feed(c.name + ' nhổ phăng ' + (side === 'L' ? 'tay trái' : 'tay phải') + ' của ' + m.name + '!', 'bad');
  if (m.isPlayer) G.ev.push({ t: 'banner', to: m.id, text: side === 'L' ? 'BỊ NHỔ MẤT TAY TRÁI' : 'BỊ NHỔ MẤT CẢ HAI TAY' });
}
function dropLimb(G, c) {
  c.limb = 0;
  G.ev.push({ t: 'limbDrop', by: c.id });
  sfx(G, 'thump', c.pos);
}
function release(G, m, escaped) {
  const c = m.grabbedBy; if (!c) return;
  c.holding = null; m.grabbedBy = null; c.hand2 = false; c.killK = 0; c.killT = 0; fwd(c, tA);
  // đặt khỉ trước mặt quái nhưng không lọt vào tường
  const want = c.r + m.r + 0.2, hit = rayHit(G.world, center(c, tB), tA, want + m.r);
  const d = Math.max(0, Math.min(want, hit - m.r - 0.05));
  m.pos.set(c.pos.x + tA.x * d, c.pos.y + 0.3, c.pos.z + tA.z * d);
  m.vel.set(tA.x * 5, 4.5, tA.z * 5); m.invulnT = escaped ? 2.4 : 1.6;
  if (escaped) {
    m.arms = Math.max(0, m.arms - 1); m.st.freed++; c.stunT = Math.max(c.stunT, 1.1);
    sfx(G, 'free', m.pos);
    G.feed(m.name + ' thoát được! ' + (m.arms === 1 ? 'Mất tay trái!' : 'Mất cả hai tay!'), 'good');
    G.ev.push({ t: 'armlost', id: m.id });
    if (m.isPlayer) G.ev.push({ t: 'banner', to: m.id, text: m.arms === 1 ? 'THOÁT! MẤT TAY TRÁI' : 'THOÁT! HẾT TAY RỒI' });
  }
}
// đặt khỉ vừa hoá quái cạnh quái nhưng không lọt vào tường: thử 8 hướng, chọn hướng thoáng nhất
function safeSpot(G, by, m) {
  center(by, tB); let best = -1, bx = 0, bz = 0;
  for (let i = 0; i < 8; i++) {
    const a = i * Math.PI / 4 + by.yaw;
    tA.set(Math.sin(a), 0, Math.cos(a));
    const d = Math.min(rayHit(G.world, tB, tA, 3), rayHit(G.world, tD.set(by.pos.x, by.pos.y + 0.25, by.pos.z), tA, 3));
    if (d > best) { best = d; bx = tA.x; bz = tA.z; }
    if (d >= 2.5) break;
  }
  const want = by.r + m.r + 0.25, d = Math.max(0, Math.min(want, best - m.r - 0.1));
  m.pos.set(by.pos.x + bx * d, by.pos.y + 0.2, by.pos.z + bz * d);
}
function caught(G, m, by, how = KILL.tear) {
  by.holding = null; m.grabbedBy = null; by.st.catches++; by.hand2 = false;
  if (m.carry) { if (m.isPlayer) G.ev.push({ t: 'feed', to: m.id, text: 'Mất ' + m.carry + ' chuối đang mang vì chưa kịp cất vào thùng.', cls: 'bad' }); m.carry = 0; }
  if (m.gun) dropGun(G, m);
  if (G.mode === 'nhiem') {
    m.kind = 'monster'; m.infected = true; m.r = 0.42; m.h = 0.75; m.health = 100; m.climbing = false; m.stamina = 100; m.arms = 2;
    safeSpot(G, by, m); m.vel.set(0, 3, 0); m.invulnT = 0; m.stunT = 1.5; m.lungeCd = 3; m.roarCd = 10;
    m.ai.path = null; m.ai.mode = 'patrol'; m.ai.t = 0;
    G.feed(by.name + ' cắn ' + m.name + ', ' + m.name + ' bị nhiễm và thành quái!', 'bad'); sfx(G, 'infect', m.pos); sfx(G, 'bite', m.pos);
    if (m.isPlayer) G.ev.push({ t: 'banner', to: m.id, text: 'BẠN BỊ NHIỄM! GIỜ ĐI BẮT KHỈ' });
    G.ev.push({ t: 'gore', id: m.id, by: by.id });
  } else {
    // vị trí lúc chết (để cảnh xé xác bắt đầu đúng chỗ) và hướng ngang của quái (hai nửa văng sang hai bên)
    m.alive = false; fwd(by, tA);
    if (how === KILL.crush) {
      by.ripT = 0.6; sfx(G, 'crush', m.pos);
      G.ev.push({ t: 'crush', id: m.id, by: by.id, p: m.pos.clone() });
      G.feed(by.name + ' bóp nát ' + m.name + ' trong tay!', 'bad');
      if (m.isPlayer) G.ev.push({ t: 'banner', to: m.id, text: 'BẠN BỊ BÓP NÁT' });
    } else if (how === KILL.slam) {
      by.ripT = 0.6; sfx(G, 'thump', m.pos); sfx(G, 'crack', m.pos);
      G.ev.push({ t: 'slam', id: m.id, by: by.id, p: m.pos.clone(), dir: tA.clone() });
      G.feed(by.name + ' đập ' + m.name + ' xuống sàn nát bấy!', 'bad');
      if (m.isPlayer) G.ev.push({ t: 'banner', to: m.id, text: 'BẠN BỊ ĐẬP NÁT XUỐNG SÀN' });
    } else {
      by.ripT = 1.1; sfx(G, 'rip', m.pos);
      G.ev.push({ t: 'kill', id: m.id, by: by.id, p: m.pos.clone(), right: new THREE.Vector3(tA.z, 0, -tA.x) });
      G.feed(by.name + ' đã xé xác ' + m.name + '!', 'bad');
      if (m.isPlayer) G.ev.push({ t: 'banner', to: m.id, text: 'BẠN ĐÃ BỊ XÉ XÁC' });
    }
  }
  G.ev.push({ t: 'caught', id: m.id });
}
function roar(G, c) {
  c.roarCd = c.isPlayer ? 12 : 14; sfx(G, 'roar', c.pos); G.ev.push({ t: 'roar', id: c.id });
  eye(c, tA); let n = 0;
  for (const m of G.chars) {
    if (!isPrey(m) || m.grabbedBy) continue;
    center(m, tB); const d = tA.distanceTo(tB); if (d > 8) continue;
    if (!los(G.world, tA, tB)) continue;
    const high = m.climbing || m.pos.y - c.pos.y > 1.1;
    const dx = m.pos.x - c.pos.x, dz = m.pos.z - c.pos.z, l = Math.hypot(dx, dz) || 1;
    if (high) { m.climbing = false; m.climbCd = 1.5; m.stunT = 0.9; m.vel.set(-dx / l * 3.5, 2.5, -dz / l * 3.5); n++; }
    else if (d < 5) { m.stunT = 0.5; m.vel.x += dx / l * 3; m.vel.z += dz / l * 3; n++; }
  }
  if (n) G.feed(c.name + ' gầm lên, khỉ trên cao rơi xuống!', 'bad');
}

// ---------------- bắn súng cao su
function fire(G, c, dir) {
  if (!c.gun || c.fireCd > 0 || c.grabbedBy || c.kind !== 'monkey') return;
  c.fireCd = SLING.cd;
  const o = tA.set(c.pos.x, c.pos.y + c.r + c.h + 0.15, c.pos.z);
  fwd(c, tB); o.addScaledVector(tB, 0.35);
  const dv = (dir ? tC.copy(dir) : tC.copy(tB)).normalize();
  const mapD = rayHit(G.world, o, dv, 45);
  tRay.origin.copy(o); tRay.direction.copy(dv);
  let hit = null, hd = mapD;
  for (const h of G.chars) {
    if (!isHunter(h)) continue;
    tD.set(h.pos.x, h.pos.y + h.r, h.pos.z); const top = new THREE.Vector3(h.pos.x, h.pos.y + h.r + h.h, h.pos.z);
    const pr = new THREE.Vector3();
    const d2 = tRay.distanceSqToSegment(tD, top, pr);
    if (d2 < (h.r + 0.18) ** 2) { const t = pr.distanceTo(o); if (t < hd) { hd = t; hit = h; } }
  }
  const end = o.clone().addScaledVector(dv, hd);
  G.ev.push({ t: 'shot', a: o.clone(), b: end, hit: !!hit });
  sfx(G, 'shoot', c.pos);
  G.noise.push({ p: c.pos.clone(), t: G.t });
  c.gun.ammo--;
  if (hit) {
    c.st.hits++;
    // quái đang cầm khỉ, hoặc vừa bị choáng xong, thì không choáng nữa (bắn liên tục không làm quái thua được)
    if (hit.stunImm > 0 || hit.holding) { sfx(G, 'hit', hit.pos); if (c.isPlayer) G.ev.push({ t: 'banner', to: c.id, text: hit.holding ? 'QUÁI ĐANG CẦM KHỈ, BẮN KHÔNG ĂN THUA' : 'QUÁI CÒN ĐANG LỲ ĐÒN' }); }
    else {
      hit.stunT = SLING.stun; hit.stunImm = SLING.imm; G.feed(c.name + ' bắn trúng ' + hit.name + ', quái khựng lại!', 'good');
      sfx(G, 'stun', hit.pos); G.ev.push({ t: 'stun', id: hit.id });
      hit.lungeT = 0; hit.climbing = false;
    }
  }
  if (c.gun.ammo <= 0) { c.gun = null; sfx(G, 'break', c.pos); if (c.isPlayer) G.ev.push({ t: 'banner', to: c.id, text: 'SÚNG HẾT ĐẠN, GÃY RỒI' }); }
}
function dropGun(G, c) {
  if (!c.gun) return;
  G.pickups.push({ p: c.pos.clone(), on: true, ammo: c.gun.ammo, t: 0, temp: true });
  c.gun = null;
}

// ---------------- tóm, thoát, vật phẩm
function grabs(G, dt) {
  for (const m of G.chars) {
    const c = m.grabbedBy; if (!c) continue;
    if (!c.alive || c.kind !== 'monster') { release(G, m, false); continue; }
    holdPoint(G, c, tB);
    m.pos.set(tB.x, tB.y - (c.infected ? 0.75 : 0.6), tB.z); // điểm tay nắm là cổ / ngực khỉ con
    m.vel.set(0, 0, 0); m.yaw = c.yaw + Math.PI;
    // đã bị cầm lên thì không thoát được nữa
    m.escapeBar = 0;
  }
}
// quái cầm khỉ con bằng một tay (tay trái, tay kia giữ vũ khí): giơ cao và đưa ra xa theo hướng nhìn.
// Người chơi: tay theo máy quay (ngẩng lên thì giơ cao hơn). Bot: giơ ra trước mặt, hơi cao.
// Vòng 10: cầm 2 tay thì khỉ ở giữa ngực, gần người. Lúc ra đòn kết liễu, điểm cầm di chuyển theo đòn:
// bóp nát (kéo lại gần mặt, rung), đập (giơ lên cao rồi nện xuống sàn trước mặt), ném (vung ra sau rồi ra trước).
const HOLD = { sh: 1.63, side: 0.31, reach: 1.08, lift: 0.35, out: 0.5 };
const hRay = new THREE.Vector3(), hSh = new THREE.Vector3();
const smooth = x => x * x * (3 - 2 * x);
function holdPoint(G, c, out) {
  const k = c.infected ? 0.62 : 1, cy = Math.cos(c.yaw), sy = Math.sin(c.yaw);
  const two = c.hand2 || c.killK === KILL.tear;
  const side = two ? 0 : HOLD.side;
  hSh.set(c.pos.x + cy * side * k, c.pos.y + (two ? 1.42 : HOLD.sh) * k, c.pos.z - sy * side * k);
  const I = c.inp || {};
  let yw = c.isPlayer && I.lookYaw != null ? I.lookYaw : c.yaw;
  yw = c.yaw + clamp(angD(c.yaw, yw), -0.9, 0.9) + (two ? 0 : HOLD.out); // lệch sang bên tay trái để không che tầm nhìn
  let pt = clamp((c.isPlayer && I.lookP != null ? I.lookP : 0) + (two ? 0.05 : HOLD.lift), -0.35, two ? 0.5 : 1.15);
  let reach = (two ? 0.78 : HOLD.reach) * k, drop = 0;
  if (c.killK && c.killD > 0) {
    const u = 1 - c.killT / c.killD;
    if (c.killK === KILL.crush) { reach *= 1 - 0.3 * smooth(Math.min(1, u * 2)); pt = lerp(pt, 0.55, smooth(Math.min(1, u * 2))); yw += Math.sin(u * 60) * 0.03; }
    else if (c.killK === KILL.slam) {
      // giơ lên (0-0.4) rồi nện xuống (0.4-1)
      if (u < 0.4) { const a = smooth(u / 0.4); pt = lerp(pt, 1.15, a); reach *= lerp(1, 0.75, a); }
      else { const a = smooth((u - 0.4) / 0.6); pt = lerp(1.15, -1.25, a); reach = lerp(reach * 0.75, 1.35 * k, a); drop = a; }
      yw = lerp(yw, c.yaw, 0.6);
    } else if (c.killK === KILL.throw) {
      // vung ra sau vai rồi lẳng ra trước
      if (u < 0.6) { const a = smooth(u / 0.6); yw += a * 1.6; pt = lerp(pt, 0.6, a); reach *= lerp(1, 0.7, a); }
      else { const a = smooth((u - 0.6) / 0.4); yw += (1 - a) * 1.6; pt = lerp(0.6, 0.15, a); reach *= lerp(0.7, 1.15, a); }
    }
  }
  hRay.set(Math.sin(yw) * Math.cos(pt), Math.sin(pt), Math.cos(yw) * Math.cos(pt));
  const hit = rayHit(G.world, hSh, hRay, reach + 0.4);
  if (hit < reach + 0.4) reach = Math.max(0.35 * k, hit - 0.4); // không đưa khỉ xuyên vào tường
  out.copy(hSh).addScaledVector(hRay, reach);
  if (drop > 0) { // đập: không cho khỉ lún dưới sàn
    const fd = rayHit(G.world, tD.set(out.x, out.y + 0.6, out.z), tDown, 3);
    const floorY = out.y + 0.6 - fd + 0.62 * k;
    if (out.y < floorY) out.y = floorY;
  }
  return out;
}
function items(G, dt) {
  const cs = G.chars;
  for (const p of G.pickups) {
    if (!p.on) { if (!p.temp) { p.t -= dt; if (p.t <= 0) { p.on = true; p.ammo = SLING.ammo; } } continue; }
    for (const c of cs) {
      if (!isPrey(c) || c.grabbedBy || c.gun) continue;
      if (!(c.inp.use || c.bot)) continue;
      if (Math.hypot(c.pos.x - p.p.x, c.pos.z - p.p.z) < 1.5 && Math.abs(c.pos.y - p.p.y) < 1.3) {
        c.gun = { ammo: p.ammo }; p.on = false; p.t = SLING.respawn; sfx(G, 'pick', c.pos);
        if (c.isPlayer) G.ev.push({ t: 'banner', to: c.id, text: 'NHẶT SÚNG CAO SU (' + p.ammo + ' VIÊN)' });
        break;
      }
    }
  }
  G.pickups = G.pickups.filter(p => p.on || !p.temp);
  for (const k of G.coins) {
    if (!k.on) { k.t -= dt; if (k.t <= 0) k.on = true; continue; }
    for (const c of cs) {
      if (!isPrey(c) || c.grabbedBy) continue;
      const dx = c.pos.x - k.p.x, dz = c.pos.z - k.p.z, dy = c.pos.y + 0.5 - k.p.y;
      if (dx * dx + dz * dz < 1.1 && Math.abs(dy) < 1.2) { k.on = false; k.t = 30; c.carry++; if (c.isPlayer) G.ev.push({ t: 'sfx', n: 'coin', to: c.id, x: null, y: null, z: null }); break; }
    }
  }
  // cất chuối vào thùng gom
  for (const b of G.bins) {
    if (b.pulse > 0) b.pulse -= dt;
    for (const c of cs) {
      if (!isPrey(c) || c.grabbedBy || !c.carry) continue;
      if (Math.hypot(c.pos.x - b.p.x, c.pos.z - b.p.z) < BIN.r && Math.abs(c.pos.y - b.p.y) < 1.4) {
        c.st.coins += c.carry; if (c.isPlayer) { sfx(G, 'bank', b.p); G.ev.push({ t: 'banner', to: c.id, text: 'ĐÃ CẤT ' + c.carry + ' CHUỐI VÀO THÙNG' }); }
        c.carry = 0; b.pulse = 0.6;
      }
    }
  }
  if (G.mode === 'thoat') {
    for (const s of G.tasks) {
      if (s.done) continue; s.who = 0;
      for (const c of cs) {
        if (!isPrey(c) || c.grabbedBy || !c.inp.use) continue;
        if (Math.hypot(c.pos.x - s.p.x, c.pos.z - s.p.z) < 1.9 && Math.abs(c.pos.y - s.p.y) < 1.5) { s.prog += dt / 9; s.who++; c.st.tasks += dt; }
      }
      if (s.who && Math.random() < dt * 3) sfx(G, 'work', s.p);
      if (s.prog >= 1) {
        s.done = true; s.prog = 1; sfx(G, 'task', s.p);
        const left = G.tasks.filter(t => !t.done).length;
        G.feed('Sửa xong một trạm điện. Còn ' + left + ' trạm.', 'good');
        if (!left) openExits(G);
      }
    }
  }
  if (G.exitsOpen) {
    for (const c of cs) {
      if (!isPrey(c) || c.grabbedBy) continue;
      for (const e of openExitList(G)) {
        const ex = e.p.x + e.out.x * 2.4, ez = e.p.z + e.out.z * 2.4;
        if (Math.hypot(c.pos.x - ex, c.pos.z - ez) < 2.1 && Math.abs(c.pos.y - e.p.y) < 2) {
          c.escaped = true; G.escaped++; c.st.coins += c.carry; c.carry = 0; sfx(G, 'escape', c.pos); G.feed(c.name + ' đã chạy thoát ra ngoài!', 'good');
          if (c.isPlayer) G.ev.push({ t: 'banner', to: c.id, text: 'BẠN ĐÃ THOÁT!' });
          break;
        }
      }
    }
  }
  G.noise = G.noise.filter(n => G.t - n.t < 6);
}
export function openExitList(G) { const ex = G.world.markers.exit; return G.openIdx.length ? G.openIdx.map(i => ex[i]) : ex; }
function openExits(G, idx) {
  G.exitsOpen = true;
  const ex = G.world.markers.exit;
  G.openIdx = idx || ex.map((e, i) => i);
  G.world.blockers.forEach((b, i) => { if (G.openIdx.includes(ex.indexOf(b.exit))) b.on = false; });
  markGates(G.world);
  G.ev.push({ t: 'banner', text: G.openIdx.length > 1 ? 'CỔNG ĐÃ MỞ! CHẠY RA NGOÀI!' : 'CỬA THOÁT ĐÃ MỞ! CHẠY RA CỬA!' }); G.ev.push({ t: 'gates', idx: G.openIdx.slice() }); sfx(G, 'gate');
  G.feed(G.openIdx.length > 1 ? 'Hai cổng đã mở.' : 'Cửa thoát đã mở. Theo mũi tên xanh để chạy ra.', 'good');
}

// Sống sót: quái đứng một chỗ quá lâu thì bị cảnh báo, rồi ngủ gật và khỉ thắng
export const IDLE = { warn: 15, end: 25 };
function idleRule(G, dt) {
  if (G.mode !== 'song' || G.releaseT > 0) return;
  const m = G.chars.find(c => c.kind === 'monster' && !c.infected && c.alive); if (!m || !m.isPlayer) return;
  if (!G.idleP) G.idleP = m.pos.clone();
  if (m.pos.distanceTo(G.idleP) > 2.5 || m.holding || m.lungeT > 0) { G.idleP.copy(m.pos); if (G.idleT > IDLE.warn) G.ev.push({ t: 'idle', s: -1 }); G.idleT = 0; return; }
  const was = G.idleT || 0; G.idleT = was + dt;
  if (G.idleT > IDLE.warn && Math.ceil(IDLE.end - G.idleT) !== Math.ceil(IDLE.end - was)) G.ev.push({ t: 'idle', s: Math.ceil(IDLE.end - G.idleT) });
}
function checkEnd(G) {
  if (G.chars.some(c => c.thrown && c.alive)) return; // khỉ đang bay sau cú ném: đợi đập tường rồi mới tính
  const live = G.chars.filter(isPrey);
  let win = null, why = '';
  if (G.idleT > IDLE.end && live.length) { win = 'monkey'; why = 'Quái đứng yên quá lâu nên ngủ gật'; }
  if (!live.length) { if (G.escaped > 0) { win = 'monkey'; why = G.escaped + ' khỉ đã thoát ra ngoài'; } else { win = 'monster'; why = 'Tất cả khỉ đã bị bắt'; } }
  else if (!win && G.left <= 0) {
    if (G.mode === 'thoat') { win = G.escaped > 0 ? 'monkey' : 'monster'; why = G.escaped > 0 ? 'Hết giờ, ' + G.escaped + ' khỉ đã thoát' : 'Hết giờ mà chưa con khỉ nào thoát được'; }
    else { win = 'monkey'; why = 'Hết giờ, còn ' + live.length + ' khỉ sống sót' + (G.escaped ? ', ' + G.escaped + ' khỉ đã thoát' : ''); }
  }
  if (win) {
    G.over = { win, why, at: G.t };
    G.ev.push({ t: 'over', win, why });
  }
}

// ---------------- trí khôn: đi theo đường
function goTo(G, c, node, mode) {
  const nav = G.world.nav; const s = nearest(nav, tA.copy(c.pos).setY(c.pos.y + 0.4), 4);
  // lối ra không bao giờ bị bỏ qua, và được tìm đường xa hơn
  const far = mode === 'exit';
  if (s < 0 || node < 0 || (!far && (c.ai.bad.get(node) || 0) > G.t)) { c.ai.path = null; return false; }
  // ngân sách tìm đường mỗi khung hình: hết thì để lượt sau (giữ nguyên đường cũ), không làm giật
  if (G.pathIt > 7000) return true;
  // tìm đường xa tốn công: mỗi bước mô phỏng chỉ một bot được tìm, các bot khác đợi lượt sau
  if (far) { if (G.farStep === G.t) { c.ai.path = null; return false; } G.farStep = G.t; }
  const ag = c.kind === 'monster' ? AGENT.monster : c.arms > 0 ? AGENT.monkey : AGENT.monkeyNoArm;
  const p = findPath(nav, s, node, ag, far ? 60000 : 14000, far ? 1.9 : 1);
  G.pathIt += nav.lastIters;
  if (!p && !far) c.ai.bad.set(node, G.t + 4); // đích không tới được: thôi thử lại đích này một lúc
  c.ai.path = p; c.ai.pi = 0; c.ai.mode = mode; c.ai.goal = node; c.ai.stuckT = 0; c.ai.lastP.copy(c.pos); c.ai.chkT = 0; c.ai.pk = -1;
  return !!p;
}
function follow(G, c, dt, sprint) {
  const I = c.inp, ai = c.ai, nav = G.world.nav, N = nav.nodes;
  if (!ai.path) return false;
  let k = ai.path[ai.pi];
  for (;;) {
    const dx = N.x[k] - c.pos.x, dz = N.z[k] - c.pos.z, dy = N.y[k] - c.pos.y;
    const d = Math.hypot(dx, dz);
    if ((d < 0.55 && dy < 0.7 && dy > -1.5) || (d < 1.0 && ai.pi < ai.path.length - 1 && Math.abs(dy) < 0.5 && c.ground)) {
      ai.pi++; if (ai.pi >= ai.path.length) { ai.path = null; return false; } k = ai.path[ai.pi]; continue;
    }
    break;
  }
  // nhìn trước: nếu nút sau cùng độ cao và gần, nhắm luôn nút đó cho mượt
  let tk = k;
  for (let q = ai.pi + 1; q < Math.min(ai.path.length, ai.pi + 4); q++) { const kk = ai.path[q]; if (Math.abs(N.y[kk] - N.y[k]) > 0.4) break; tk = kk; }
  let ix = N.x[tk] - c.pos.x, iz = N.z[tk] - c.pos.z; const l = Math.hypot(ix, iz) || 1; ix /= l; iz /= l;
  // tách đám đông
  let sx = 0, sz = 0;
  for (const o of G.chars) {
    if (o === c || !o.alive || o.escaped || o.grabbedBy) continue;
    if (c.kind === 'monster' && o.kind === 'monkey') continue;
    if (c.kind === 'monkey' && o.kind === 'monster') continue;
    const dx = c.pos.x - o.pos.x, dz = c.pos.z - o.pos.z, d = Math.hypot(dx, dz), R = c.r + o.r + 0.6;
    if (d < R && d > 1e-3 && Math.abs(c.pos.y - o.pos.y) < 1.5) { const w = (R - d) / R; sx += dx / d * w; sz += dz / d * w; }
  }
  I.x = ix + sx * 1.4; I.z = iz + sz * 1.4;
  const nl = Math.hypot(I.x, I.z) || 1; I.x /= nl; I.z /= nl;
  I.sprint = sprint;
  I.climb = N.y[k] - c.pos.y > 0.45;
  // kẹt
  // leo: nút đích ở cao và ngay sát tường thì áp thẳng vào tường
  if (I.climb && c.wallN && Math.hypot(N.x[k] - c.pos.x, N.z[k] - c.pos.z) < 1.2) { I.x = -c.wallN.x; I.z = -c.wallN.z; }
  // kẹt: không tiến gần nút đang nhắm
  const dk = Math.hypot(N.x[k] - c.pos.x, N.z[k] - c.pos.z) + Math.abs(N.y[k] - c.pos.y) * 0.7;
  if (ai.pk !== k || dk < ai.pBest - 0.3) { if (ai.pk !== k) ai.pk = k; ai.pBest = dk; ai.pT = 0; }
  else ai.pT += dt;
  if (ai.pT > 1.1 && c.ground && !c.climbing && ai.pT % 1 < dt * 1.5) I.jump = true;
  if (ai.pT > 3.2) {
    ai.bad.set(ai.goal, G.t + 25); ai.path = null; ai.t = 0; ai.pT = 0; ai.pk = -1; c.climbing = false; c.climbCd = 0.6;
    ai.fails = (ai.fails || 0) + 1;
    if (ai.fails >= 3) { // vẫn kẹt sau nhiều lần đổi đường: đưa về nút gần nhất
      ai.fails = 0; const kk = nearest(nav, tA.copy(c.pos).setY(c.pos.y + 0.4), 3);
      if (kk >= 0) { c.pos.set(N.x[kk], N.y[kk] + 0.05, N.z[kk]); c.vel.set(0, 0, 0); }
    }
  }
  if (ai.pT === 0 && dk < 0.6) ai.fails = 0;
  return true;
}

// ---------------- trí khôn của khỉ bot
function aiMonkey(G, c, dt) {
  const I = c.inp, ai = c.ai, P = G.diffFor(c);
  I.use = false; I.x = I.z = 0; I.sprint = false;
  if (c.grabbedBy) return;
  ai.t -= dt;
  if (ai.t <= 0 && G.thinks < 2) { G.thinks++; ai.t = P.think * rnd(0.8, 1.2); thinkMonkey(G, c, P); }
  if (ai.mode === 'shoot' && ai.target) {
    const h = ai.target;
    center(h, tA); const dx = tA.x - c.pos.x, dz = tA.z - c.pos.z;
    c.yaw += angD(c.yaw, Math.atan2(dx, dz)) * Math.min(1, 10 * dt);
    // vừa lùi vừa bắn
    const d = Math.hypot(dx, dz);
    if (d < 6) { I.x = -dx / d + -dz / d * 0.4 * ai.strafe; I.z = -dz / d + dx / d * 0.4 * ai.strafe; }
    ai.fireT -= dt;
    if (ai.fireT <= 0 && Math.abs(angD(c.yaw, Math.atan2(dx, dz))) < 0.3 && c.gun) {
      ai.fireT = rnd(1.2, 1.8);
      const o = tB.set(c.pos.x, c.pos.y + c.r + c.h + 0.15, c.pos.z);
      const dir = tC.subVectors(tA, o).normalize();
      const e = P.aim; dir.x += rnd(-e, e); dir.y += rnd(-e, e) * 0.6; dir.z += rnd(-e, e);
      I.fire = true; I.aim = dir.normalize().clone();
    }
    return;
  }
  const sprint = ai.mode === 'flee' || ai.mode === 'exit' || (ai.mode === 'gun' && c.stamina > 60);
  const moving = follow(G, c, dt, sprint && c.stamina > 8);
  // dùng khả năng: quái sát nút thì lướt né, quái bám đuôi thì thả vỏ chuối
  if (c.ground && !c.climbing && (c.dashCd <= 0 || c.peels > 0)) {
    let th = null, td = 1e9;
    for (const h of G.chars) { if (!isHunter(h) || h.stunT > 0) continue; const d = hyp2(h.pos.x - c.pos.x, h.pos.z - c.pos.z); if (d < td && Math.abs(h.pos.y - c.pos.y) < 1.5) { td = d; th = h; } }
    if (th) {
      const qx = th.pos.x - c.pos.x, qz = th.pos.z - c.pos.z, ml = hyp2(I.x, I.z) || 1;
      const behind = (qx * I.x + qz * I.z) / (ml * (td || 1)) < -0.3; // quái ở sau lưng hướng đang chạy
      if (td < 3.2 && c.dashCd <= 0 && Math.random() < dt * (3 - P.react * 4)) {
        if (ml < 0.1 || !behind) { I.x = -qz; I.z = qx; if (Math.random() < 0.5) { I.x = -I.x; I.z = -I.z; } }
        I.lunge = true;
      } else if (td > 2.2 && td < 6 && behind && c.peels > 0 && th.stunImm <= 0 && Math.random() < dt * 2.5) I.peel = true;
    }
  }
  if (!moving) {
    if (ai.mode === 'task' && ai.task && !ai.task.done) {
      const s = ai.task; const d = Math.hypot(c.pos.x - s.p.x, c.pos.z - s.p.z);
      if (d < 1.7) { I.use = true; c.yaw += angD(c.yaw, Math.atan2(s.p.x - c.pos.x, s.p.z - c.pos.z)) * 0.2; }
      else { I.x = (s.p.x - c.pos.x) / d; I.z = (s.p.z - c.pos.z) / d; }
    } else if (ai.mode !== 'idle') { ai.mode = 'idle'; ai.idleT = rnd(1, 4); }
    else if (c.ground && c.emoteT <= 0 && Math.random() < dt * 0.06) I.emote = true;
  }
  if (ai.mode === 'gun') I.use = true;
}
function threatInfo(G, c, P) {
  let th = null, td = 1e9, vis = false;
  eye(c, tA);
  for (const h of G.chars) {
    if (!isHunter(h)) continue;
    if (!h.infected && G.releaseT > 1.5) continue;
    const d = h.pos.distanceTo(c.pos);
    if (d < td) { const v = d < P.flee + 6 && los(G.world, tA, eye(h, tB)); if (d < 6 || v) { td = d; th = h; vis = v; } }
  }
  return { th, td, vis };
}
function thinkMonkey(G, c, P) {
  const ai = c.ai, nav = G.world.nav, N = nav.nodes;
  const { th, td, vis } = threatInfo(G, c, P);
  const node = nearest(nav, tA.copy(c.pos).setY(c.pos.y + 0.4), 4);
  // bắn cứu bạn / tự vệ
  if (c.gun && th && vis && td < 9 && th.stunT <= 0 && th.stunImm <= 0 && !th.holding && td < 7.5 && th.lungeT <= 0) { ai.mode = 'shoot'; ai.target = th; ai.path = null; return; }
  if (ai.mode === 'shoot') ai.mode = 'idle';
  const safeHere = node >= 0 && !G.reachUnion[node] && N.y[node] > 1;
  const danger = th && th.stunT <= 0 && (td < 5.5 || (vis && td < P.flee));
  if (danger && !(safeHere && td > 4 && th.roarCd > 2)) {
    if (ai.mode !== 'flee' || !ai.path || (ai.fleeT = (ai.fleeT || 0) + 1) > 3) { ai.fleeT = 0; chooseFlee(G, c, th, node); }
    return;
  }
  // cổng đã mở: chạy ra
  if (G.exitsOpen) {
    if (ai.mode !== 'exit' || !ai.path) {
      let best = -1, bd = 1e9;
      for (const e of openExitList(G)) { const k = nearest(nav, tB.set(e.p.x + e.out.x * 2.4, e.p.y + 0.4, e.p.z + e.out.z * 2.4), 3); if (k < 0) continue; const d = Math.hypot(N.x[k] - c.pos.x, N.z[k] - c.pos.z); if (d < bd) { bd = d; best = k; } }
      if (best >= 0) goTo(G, c, best, 'exit');
    }
    return;
  }
  if (ai.mode === 'flee' && ai.path) return;
  if (ai.mode === 'idle' && ai.idleT > 0) { ai.idleT -= P.think; if (safeHere && Math.random() < 0.9) return; if (ai.idleT > 0) return; }
  // nhiệm vụ
  if (G.mode === 'thoat') {
    const open = G.tasks.filter(s => !s.done);
    if (open.length) {
      if (ai.mode === 'task' && ai.task && !ai.task.done && (ai.path || Math.hypot(c.pos.x - ai.task.p.x, c.pos.z - ai.task.p.z) < 2)) return;
      // chia việc: chọn trạm gần, ít người
      let best = null, bs = 1e9;
      for (const s of open) {
        const busy = G.chars.filter(o => o !== c && isPrey(o) && o.ai.task === s && o.ai.mode === 'task').length;
        const sc = Math.hypot(s.p.x - c.pos.x, s.p.z - c.pos.z) + busy * 12 + (s.p.distanceTo(G.chars[0].pos) < 10 ? 25 : 0);
        if (sc < bs) { bs = sc; best = s; }
      }
      if (best && (Math.random() < 0.8 || !c.gun)) { ai.task = best; const k = nearest(nav, tB.copy(best.p).setY(best.p.y + 0.4), 3); if (goTo(G, c, k, 'task')) return; }
    }
  }
  // nhặt súng
  if (!c.gun) {
    let best = null, bd = 22;
    for (const p of G.pickups) if (p.on) { const d = p.p.distanceTo(c.pos); if (d < bd && !G.chars.some(o => o !== c && o.ai.gunP === p && isPrey(o))) { bd = d; best = p; } }
    if (best) { ai.gunP = best; if (ai.mode === 'gun' && ai.path) return; if (goTo(G, c, nearest(nav, tB.copy(best.p).setY(best.p.y + 0.4), 3), 'gun')) return; }
  }
  if (ai.mode === 'gun' && ai.path) return;
  // nhặt chuối
  if (ai.mode !== 'coin' || !ai.path) {
    let best = null, bd = 13;
    for (const k of G.coins) if (k.on) { const d = k.p.distanceTo(c.pos); if (d < bd) { bd = d; best = k; } }
    if (best && Math.random() < 0.6) { if (goTo(G, c, nearest(nav, tB.copy(best.p).setY(best.p.y), 3), 'coin')) return; }
  } else return;
  if (ai.path) return;
  // đi dạo / tìm chỗ cao để trốn
  const fl = flood(nav, node, c.arms ? AGENT.monkey : AGENT.monkeyNoArm, 28, 2200);
  const cand = fl.list.slice();
  if (!cand.length) return;
  let goal = pick(cand);
  if (Math.random() < 0.45) { const hi = cand.filter(k => N.y[k] > 1.5 && !G.reachUnion[k]); if (hi.length) goal = pick(hi); else { const hi2 = cand.filter(k => N.y[k] > 1.5); if (hi2.length && Math.random() < 0.5) goal = pick(hi2); } }
  ai.path = pathFrom(fl, goal); ai.goal = goal; ai.pi = 0; ai.mode = 'wander'; ai.stuckT = 0; ai.lastP.copy(c.pos); ai.chkT = 0; ai.pk = -1;
}
function chooseFlee(G, c, th, node) {
  const ai = c.ai, nav = G.world.nav, N = nav.nodes;
  const ag = c.arms ? AGENT.monkey : AGENT.monkeyNoArm;
  const fl = flood(nav, node, ag, 24, 2600);
  const dNow = Math.hypot(th.pos.x - c.pos.x, th.pos.z - c.pos.z);
  const others = G.chars.filter(o => o !== c && isPrey(o) && o.ai.goalP);
  let best = -1, bs = -1e9;
  for (const k of fl.list) {
    const cost = fl.d[k];
    if (cost < 3) continue;
    const dx = N.x[k] - th.pos.x, dz = N.z[k] - th.pos.z, dTh = Math.hypot(dx, dz);
    let s = dTh * 1.2 - cost * 0.28 + Math.min(N.y[k], 5) * 0.4;
    if (!G.reachUnion[k]) s += 9 + N.y[k];
    if (dTh < dNow + 1.5) s -= 12;
    // Mặt Cười cũng leo được: đổi tầng ngược với quái (quái dưới thì lên, quái trên thì xuống)
    if (Math.abs(N.y[k] - th.pos.y) > 2) s += 3;
    // đừng chạy ngang qua quái: hướng đi so với hướng tới quái
    const mx = N.x[k] - c.pos.x, mz = N.z[k] - c.pos.z, ml = Math.hypot(mx, mz) || 1;
    const cos = (mx * (th.pos.x - c.pos.x) + mz * (th.pos.z - c.pos.z)) / (ml * (dNow || 1));
    if (cos > 0.4) s -= 15 * cos;
    for (const o of others) if (Math.hypot(o.ai.goalP.x - N.x[k], o.ai.goalP.z - N.z[k]) < 3) s -= 5;
    s += rnd(2);
    if (s > bs) { bs = s; best = k; }
  }
  if (best < 0) { ai.path = null; ai.mode = 'flee'; c.inp.x = c.pos.x - th.pos.x; c.inp.z = c.pos.z - th.pos.z; return; }
  ai.path = pathFrom(fl, best); ai.goal = best; ai.pi = 0; ai.mode = 'flee'; ai.stuckT = 0; ai.lastP.copy(c.pos); ai.chkT = 0; ai.pk = -1;
  ai.goalP = (ai.goalP || V3()).set(N.x[best], N.y[best], N.z[best]);
}

// ---------------- trí khôn của quái bot
function aiHunter(G, c, dt) {
  const I = c.inp, ai = c.ai, P = G.diffFor(c), nav = G.world.nav, N = nav.nodes;
  I.x = I.z = 0; I.sprint = false;
  if (!c.infected && G.releaseT > 0) return;
  if (c.stunT > 0) { ai.path = null; return; }
  if (c.holding) {
    // bot: đôi khi nhổ tay khỉ trước, đôi khi chuyển sang cầm 2 tay để xé đôi, rồi ra đòn
    if (ai.holdPlan == null) { ai.holdPlan = { rip: Math.random() < 0.3, two: Math.random() < 0.3 }; ai.killPick = 1 + ((Math.random() * 3) | 0); }
    ai.atkT -= dt;
    if (ai.atkT <= 0) {
      ai.atkT = 0.35;
      if (ai.holdPlan.rip && c.holding.arms > 0) { I.drop = true; ai.holdPlan.rip = false; }
      else if (ai.holdPlan.two && !c.hand2) { I.grab = true; ai.holdPlan.two = false; }
      else I.slash = true;
    }
    return;
  }
  ai.holdPlan = null;
  ai.t -= dt;
  if (ai.t <= 0 && G.thinks < 3) {
    G.thinks++;
    ai.t = P.think * rnd(0.8, 1.2);
    eye(c, tA); fwd(c, tD);
    // nhìn và nghe
    for (const m of G.chars) {
      if (!isPrey(m) || m.grabbedBy) continue;
      // lúc chuông kêu: quái biết chỗ mọi con khỉ
      if (G.revealT > 0) { ai.mem.set(m.id, { p: m.pos.clone(), t: G.t, m }); continue; }
      const d = m.pos.distanceTo(c.pos);
      if (d > P.vision) continue;
      const dx = m.pos.x - c.pos.x, dz = m.pos.z - c.pos.z, dl = Math.hypot(dx, dz) || 1;
      const inFov = (dx * tD.x + dz * tD.z) / dl > -0.2;
      const heard = d < P.hear * (m.inp.sprint ? 1.6 : 1);
      if (heard || (inFov && los(G.world, tA, center(m, tB)))) ai.mem.set(m.id, { p: m.pos.clone(), t: G.t, m });
    }
    for (const n of G.noise) if (n.p.distanceTo(c.pos) < 30 && G.t - n.t < 1) ai.noiseP = n.p.clone();
    // chọn mục tiêu
    let tgt = null, ts = 1e9;
    for (const [id, mm] of ai.mem) {
      const m = mm.m;
      if (!isPrey(m) || m.grabbedBy || G.t - mm.t > 5) { ai.mem.delete(id); continue; }
      const k = nearest(nav, tB.copy(mm.p).setY(mm.p.y + 0.4), 3);
      const reach = k >= 0 && ai.reach && ai.reach[k];
      let s = Math.hypot(mm.p.x - c.pos.x, mm.p.z - c.pos.z) + Math.abs(mm.p.y - c.pos.y) * 2 + (reach ? 0 : 14) + (m.invulnT > 0 ? 6 : 0) + ((ai.unreach.get(id) || 0) > G.t ? 25 : 0);
      if (ai.target === m) s -= 4;
      // các quái chia nhau mục tiêu
      s += G.chars.filter(o => o !== c && isHunter(o) && o.ai.target === m).length * 5;
      if (s < ts) { ts = s; tgt = m; }
    }
    ai.target = tgt;
    if (tgt) {
      const mm = ai.mem.get(tgt.id);
      let k = nearest(nav, tB.copy(mm.p).setY(mm.p.y + 0.4), 3);
      if (k >= 0 && ai.reach && !ai.reach[k]) k = nearReachable(nav, ai.reach, mm.p);
      if (k >= 0 && (ai.goal !== k || !ai.path || ai.mode !== 'chase')) { if (!goTo(G, c, k, 'chase')) { ai.mode = 'chase'; ai.unreach.set(tgt.id, G.t + 3); } }
      const d = Math.hypot(tgt.pos.x - c.pos.x, tgt.pos.z - c.pos.z), dy = tgt.pos.y - c.pos.y;
      const seen = G.t - mm.t < 0.4;
      if (seen && d < 5.8 && d > 2.2 && Math.abs(dy) < 0.8 && c.lungeCd <= 0 && c.ground && Math.random() < P.lungeP) {
        c.yaw = Math.atan2(tgt.pos.x - c.pos.x, tgt.pos.z - c.pos.z); I.lunge = true;
      }
      if (seen && d < 7 && (dy > 1.1 || tgt.climbing) && c.roarCd <= 0 && Math.random() < 0.35) I.roar = true;
    } else {
      // tuần tra
      if (ai.noiseP) { const k = nearReachable(nav, ai.reach, ai.noiseP); ai.noiseP = null; if (k >= 0) goTo(G, c, k, 'patrol'); }
      else if (!ai.path || ai.mode === 'chase') {
        let goal = -1;
        if (G.mode === 'thoat') {
          const pts = G.exitsOpen ? openExitList(G).map(e => e.p) : G.tasks.filter(s => !s.done && s.prog > 0.05).map(s => s.p);
          if (pts.length && Math.random() < 0.6) goal = nearReachable(nav, ai.reach, pick(pts));
        }
        // map rộng: tuần tra quanh chỗ khỉ hay tụ tập (khoảng 35 m), có lúc trèo lên đỉnh tường để nhìn
        if (goal < 0 && ai.reach) {
          const live = G.chars.filter(isPrey); const hint = live.length && Math.random() < 0.55 ? pick(live).pos : null;
          for (let tries = 0; tries < 60; tries++) {
            const k = (Math.random() * nav.N) | 0;
            if (!ai.reach[k] || !nav.ok[k] || N.head[k] < 2.4) continue;
            if (hint && Math.hypot(N.x[k] - hint.x, N.z[k] - hint.z) > 18) continue;
            if (!hint && Math.hypot(N.x[k] - c.pos.x, N.z[k] - c.pos.z) > 40) continue;
            goal = k; break;
          }
        }
        if (goal >= 0) goTo(G, c, goal, 'patrol');
      }
    }
  }
  // đứng canh một chỗ quá lâu (khỉ ở chỗ không với tới) thì bỏ, đi tìm con khác
  if (!ai.campP) ai.campP = c.pos.clone();
  if (c.pos.distanceTo(ai.campP) > 2.5) { ai.campP.copy(c.pos); ai.campT = 0; }
  else if ((ai.campT = (ai.campT || 0) + dt) > 8) {
    ai.campT = 0; ai.campP.copy(c.pos);
    if (ai.target) { ai.unreach.set(ai.target.id, G.t + 10); ai.mem.delete(ai.target.id); ai.target = null; }
    ai.path = null; ai.mode = 'patrol'; ai.t = 0;
  }
  const chasing = ai.mode === 'chase' && ai.target;
  const moving = follow(G, c, dt, chasing);
  if (chasing) {
    const t = ai.target; const d = Math.hypot(t.pos.x - c.pos.x, t.pos.z - c.pos.z), dy = t.pos.y - c.pos.y;
    if (!moving || d < 2.5) {
      if (d > 0.6 && dy < 2) { I.x = (t.pos.x - c.pos.x) / d; I.z = (t.pos.z - c.pos.z) / d; I.sprint = true; }
    }
    // đôi khi chém thẳng khi khỉ ở sát
    if (d < 2.1 && dy < 2 && dy > -1.4 && c.slashCd <= 0 && c.grabCd > 0 && Math.random() < dt * 2.5) { c.yaw = Math.atan2(t.pos.x - c.pos.x, t.pos.z - c.pos.z); I.slash = true; }
    if (d < 2.1 && dy < 2.5 && dy > -1.5) {
      // mỗi lần áp sát, khoảng 1/3 số lần bot quái chém nát luôn thay vì tóm
      if (ai.grabT === 0) ai.slashPick = G.mode !== 'nhiem' && Math.random() < 0.33;
      ai.grabT += dt;
      if (ai.grabT > P.react && ai.slashPick && c.slashCd <= 0 && dy < 2 && dy > -1.4) { c.yaw = Math.atan2(t.pos.x - c.pos.x, t.pos.z - c.pos.z); I.slash = true; ai.grabT = 0; }
      else if (ai.grabT > P.react && c.grabCd <= 0) { c.yaw = Math.atan2(t.pos.x - c.pos.x, t.pos.z - c.pos.z); I.grab = true; ai.grabT = 0; }
    } else ai.grabT = 0;
  }
  if (!moving && ai.mode === 'patrol') ai.path = null;
}
function nearReachable(nav, reach, p) {
  if (!reach) return nearest(nav, tC.copy(p).setY(p.y + 0.4), 3);
  const { W, H, x0, z0, cell, cellNodes, nodes } = nav;
  const ci = Math.floor((p.x - x0) / cell), cj = Math.floor((p.z - z0) / cell);
  let best = -1, bd = 1e9;
  for (let r = 0; r <= 14; r++) {
    for (let j = cj - r; j <= cj + r; j++) for (let i = ci - r; i <= ci + r; i++) {
      if (Math.max(Math.abs(i - ci), Math.abs(j - cj)) !== r || i < 0 || j < 0 || i >= W || j >= H) continue;
      const l = cellNodes[j * W + i]; if (!l) continue;
      for (const k of l) { if (!reach[k] || nav.blocked[k]) continue; const d = Math.hypot(nodes.x[k] - p.x, nodes.z[k] - p.z) + Math.abs(nodes.y[k] - p.y) * 0.3; if (d < bd) { bd = d; best = k; } }
    }
    if (best >= 0) break;
  }
  return best;
}
