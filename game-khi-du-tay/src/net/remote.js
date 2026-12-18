// Ván online ở máy người chơi: không chạy luật chơi, chỉ dựng "bản sao" từ ảnh chụp máy chủ gửi về rồi vẽ.
// Nhân vật người khác được nội suy chậm 100 ms để mượt; nhân vật của mình chậm 50 ms.
import * as THREE from 'three';
import { createGame } from '../game.js';
import { F, ME, unpackChar } from './proto.js';

const V = (x = 0, y = 0, z = 0) => new THREE.Vector3(x, y, z);
const DELAY = 0.1, DELAY_ME = 0.05;
const lerp = (a, b, t) => a + (b - a) * t;
const angLerp = (a, b, t) => { let d = (b - a) % (Math.PI * 2); if (d > Math.PI) d -= Math.PI * 2; if (d < -Math.PI) d += Math.PI * 2; return a + d * t; };

export function makeRemoteGame(world, init) {
  const G = createGame(world, { mode: init.mode, diff: init.diff, players: init.n, role: 'monkey' });
  G.ev.length = 0;
  for (const d of init.chars) {
    const c = G.chars[d.id]; if (!c) continue;
    c.name = d.name; c.uid = d.uid; c.fur = d.fur; c.hat = d.hat; c.scarf = d.scarf; if (d.skin) c.skin = d.skin; if (d.weap) c.weap = d.weap;
    c.isPlayer = d.id === init.me; c.bot = !d.uid; c.netHide = false;
    c.prev = c.pos.clone(); c.pyaw = c.yaw; c.pgait = 0;
  }
  G.player = init.me >= 0 ? G.chars[init.me] : null;
  G.role = G.player ? G.player.kind : 'monkey';
  G.coins = init.coins.map(p => ({ p: V(...p), on: true, t: 0 }));
  G.bins = init.bins.map(p => ({ p: V(...p), pulse: 0 }));
  G.tasks = init.tasks.map(p => ({ p: V(...p), prog: 0, done: false, who: 0 }));
  G.pickups = []; G.door = init.door; G.t = init.gameT;
  G.step = () => { };
  G.online = { snaps: [], result: null, init, lastRecv: 0, serverT: init.gameT };
  return G;
}

const toV = o => o && o._v ? V(o.x, o.y, o.z) : o;
// nhận một ảnh chụp: phần chung áp ngay, vị trí nhân vật đợi nội suy
export function onSnapshot(G, m) {
  const O = G.online, now = performance.now() / 1000;
  // ước lượng giờ máy chủ (làm mượt để không giật khi gói tới không đều)
  const est = m.gt - (now - now);
  O.offset = O.offset == null ? m.gt - now : lerp(O.offset, m.gt - now, 0.1);
  if (m.gt - now > O.offset + 0.25) O.offset = m.gt - now; // gói tới sớm hơn hẳn: bắt kịp
  void est;
  O.snaps.push({ gt: m.gt, c: m.c }); if (O.snaps.length > 40) O.snaps.shift();
  const g = m.g;
  G.left = g.l; G.releaseT = g.rl; G.revealT = g.rv; G.exitsOpen = !!g.eo; G.openIdx = g.oi || []; G.escaped = g.esc || 0;
  if (g.d != null) G.door = g.d;
  g.tk.forEach((t, i) => { const s = G.tasks[i]; if (s) { s.prog = t[0]; s.done = !!t[1]; s.who = t[2]; } });
  g.bp.forEach((p, i) => { if (G.bins[i]) G.bins[i].pulse = p; });
  if (g.co) for (let i = 0; i < G.coins.length; i++) G.coins[i].on = g.co[i] === '1';
  if (g.pk) G.pickups = g.pk.map(p => ({ on: !!p[0], p: V(p[1], p[2], p[3]) }));
  const P = G.player;
  if (P && m.me) { const me = {}; ME.forEach((k, i) => { me[k] = m.me[i]; }); P.stamina = me.stamina; P.slashCd = me.slashCd; P.dashCd = me.dashCd; P.peels = me.peels; P.peelRe = me.peelRe; P.lungeCd = me.lungeCd; P.roarCd = me.roarCd; P.escapeBar = me.escapeBar; P.ammo = me.ammo; }
  if (m.ev) for (const e of m.ev) { const o = {}; for (const k in e) o[k] = toV(e[k]); G.ev.push(o); }
  if (m.over && !G.over) G.over = m.over;
  // trạng thái rời rạc lấy ngay từ gói mới nhất
  for (const a of m.c) applyFlags(G, a);
}
function applyFlags(G, a) {
  const c = G.chars[a[0]]; if (!c) return;
  const f = a[1], u = unpackChar(a);
  c.alive = !!(f & F.alive); c.escaped = !!(f & F.escaped);
  const wasInf = c.infected; c.infected = !!(f & F.infected);
  c.kind = f & F.monster ? 'monster' : 'monkey';
  if (c.infected && !wasInf) { c.r = 0.42; c.h = 0.75; }
  c.netHide = !!(f & F.hide);
  if (u.short) return;
  c.climbing = !!(f & F.climbing); c.ground = !!(f & F.ground); c.bot = !!(f & F.bot);
  c.gun = f & F.gun ? (c.gun || { ammo: 0 }) : null; if (c.gun && c === G.player) c.gun.ammo = c.ammo || 0;
  c.inp.sprint = !!(f & F.sprint);
  c.grabbedBy = u.grab ? G.chars[u.grab - 1] : null; c.holding = u.hold ? G.chars[u.hold - 1] : null;
  c.lastN.set(u.wx, 0, u.wz); c.wallN = f & F.wall ? (c.wallN || V()).set(u.wx, 0, u.wz) : null;
  c.arms = 2 - u.armsLost; c.carry = u.carry;
  c.stunT = u.stunT; c.landT = u.landT; c.landV = u.landV; c.lungeT = u.lungeT; c.slashT = u.slashT; c.ripT = u.ripT; c.flipT = u.flipT;
  c.emoteT = u.emoteT; c.invulnT = u.invulnT; c.mantleT = u.mantleT; c.attackCd = u.attackCd;
  c.hand2 = !!(f & F.hand2); c.thrown = f & F.thrown ? (c.thrown || { t: 0 }) : null; c.killK = u.killK; c.killU = u.killU; c.limb = u.limb;
  c.vel.set(u.vx, u.vy, u.vz);
}
// mỗi khung hình: đặt vị trí nhân vật theo giờ máy chủ trừ độ trễ, nội suy giữa hai gói
export function tickRemote(G) {
  const O = G.online, S = O.snaps; if (!S.length || O.offset == null) return;
  const now = performance.now() / 1000 + O.offset;
  G.t = Math.max(G.t, now - DELAY_ME);
  for (const c of G.chars) {
    const t = now - (c === G.player ? DELAY_ME : DELAY);
    let s0 = null, s1 = null, a0 = null, a1 = null;
    for (let i = S.length - 1; i >= 0; i--) {
      const a = S[i].c.find(x => x[0] === c.id); if (!a || a.length <= 2) continue;
      if (S[i].gt <= t) { s0 = S[i]; a0 = a; break; }
      s1 = S[i]; a1 = a;
    }
    if (!a0 && !a1) continue;
    let x, y, z, yaw, gait, stride;
    if (a0 && a1) {
      const k = Math.min(1, Math.max(0, (t - s0.gt) / Math.max(1e-3, s1.gt - s0.gt)));
      // nhảy vọt (hồi sinh, bị kéo) thì không nội suy
      const far = Math.hypot(a1[2] - a0[2], a1[4] - a0[4]) > 6;
      const kk = far ? 1 : k;
      x = lerp(a0[2], a1[2], kk); y = lerp(a0[3], a1[3], kk); z = lerp(a0[4], a1[4], kk); yaw = angLerp(a0[8], a1[8], kk);
      gait = lerp(a0[9] || 0, a1[9] || 0, kk); stride = lerp(a0[10] || 0, a1[10] || 0, kk);
      if (Math.abs((a1[9] || 0) - (a0[9] || 0)) > 0.5) gait = a1[9] || 0;
    } else {
      const a = a0 || a1; x = a[2]; y = a[3]; z = a[4]; yaw = a[8]; gait = a[9] || 0; stride = a[10] || 0;
    }
    c.pos.set(x, y, z); c.yaw = yaw; c.gait = gait; c.stride = stride;
    c.prev.copy(c.pos); c.pyaw = c.yaw; c.pgait = c.gait;
  }
}
