// Phòng chơi và ván online. Máy chủ chạy chính luật chơi src/game.js (60 bước mỗi giây) và chỉ nhận phím bấm từ người chơi.
import * as THREE from 'three';
import { buildLevel0 } from '../src/level0.js';
import { makeCollider } from '../src/world.js';
import { buildNav } from '../src/nav.js';
import { setupWorld, createGame, MODES, MONSTER_NAME } from '../src/game.js';
import { los } from '../src/phys.js';
import { computeReward } from '../src/rewards.js';
import { mmss } from '../src/util.js';
import { ROOM_MAX, TICK, SNAP_HZ, MODE_IDS, VOICE_RANGE, packChar, packMe, packEvent, sanitizeInput } from '../src/net/proto.js';

// ---------------- bản đồ: mỗi ván cần một bản riêng (cổng, vách chặn thay đổi trong ván). Giữ lại vài bản để dùng lại.
const pool = [];
function takeWorld() {
  if (pool.length) return pool.pop();
  const src = buildLevel0(), col = makeCollider(src);
  const nav = buildNav(col.bvh, src.bounds, 0.5, src.climbMax ?? Infinity);
  return setupWorld(src, col, nav);
}
function giveWorld(w) { if (pool.length < 2) pool.push(w); }
export function warmWorlds() { giveWorld(takeWorld()); }

const PLAYERS = 10, DIFF = 'vua', LOBBY_WAIT = 25, LOBBY_FAST = 5, END_WAIT = 9;
const SEE_NEAR = 18, SEE_FAR = 95, SEE_KEEP = 0.75; // quái chỉ nhận vị trí khỉ nó có thể nhìn thấy
const CODE_CH = 'ABCDEFGHJKLMNPQRSTUVWXYZ23456789';
const V3 = () => new THREE.Vector3();
const _a = V3(), _b = V3();

export class Room {
  constructor(hub, priv) {
    this.hub = hub; this.priv = !!priv;
    do { this.code = Array.from({ length: 5 }, () => CODE_CH[(Math.random() * CODE_CH.length) | 0]).join(''); } while (hub.rooms.has(this.code));
    this.members = new Map();   // uid -> { user, conn, vote, ready }
    this.host = null; this.state = 'lobby'; this.count = -1; this.G = null; this.chat = [];
    this.endT = 0; this.acc = 0; this.snapK = 0;
  }
  get size() { return this.members.size; }
  info() {
    const pl = [...this.members.values()].map(m => ({ id: m.user.id, name: m.user.display, av: m.user.avatar_ver, vote: m.vote || null, voice: m.user.agegrp === 'adult', inGame: !!(this.G && this.G.byUid.has(m.user.id)) }));
    return { t: 'room', code: this.code, priv: this.priv, host: this.host, state: this.state, count: this.count < 0 ? null : Math.ceil(this.count), players: pl, max: ROOM_MAX };
  }
  broadcast(msg, filter) { const s = JSON.stringify(msg); for (const m of this.members.values()) if (!filter || filter(m)) m.conn.sendRaw(s); }
  sync() { this.broadcast(this.info()); }

  join(user, conn) {
    if (this.members.size >= ROOM_MAX && !this.members.has(user.id)) return 'Phòng đã đủ ' + ROOM_MAX + ' người.';
    const old = this.members.get(user.id);
    this.members.set(user.id, { user, conn, vote: old ? old.vote : null });
    conn.room = this;
    if (!this.host) this.host = user.id;
    // đang có ván mà người này vốn có nhân vật (mất mạng rồi vào lại): trả lại quyền điều khiển
    if (this.G && this.G.byUid.has(user.id)) { this.takeBack(user.id, conn); }
    else if (this.state === 'lobby' && !this.priv && this.count < 0) this.count = LOBBY_WAIT;
    this.sync();
    this.sys(user.display + ' đã vào phòng.');
    return null;
  }
  leave(uid) {
    const m = this.members.get(uid); if (!m) return;
    this.members.delete(uid); if (m.conn.room === this) m.conn.room = null;
    if (this.G) this.dropChar(uid);
    if (this.host === uid) this.host = this.members.size ? this.members.keys().next().value : null;
    if (!this.members.size) { this.close(); return; }
    this.sys(m.user.display + ' đã rời phòng.');
    this.sync();
  }
  // mất kết nối giữa ván: nhân vật chuyển cho máy tự chơi, vào lại thì lấy lại
  disconnect(uid) {
    const m = this.members.get(uid); if (!m) return;
    if (this.G && this.G.byUid.has(uid)) { this.dropChar(uid); m.conn = DEAD; this.sync(); return; }
    this.leave(uid);
  }
  close() { if (this.G) { giveWorld(this.G.world); this.G = null; } this.hub.rooms.delete(this.code); }
  sys(text) { this.broadcast({ t: 'chat', sys: true, text }); }

  vote(uid, mode) {
    const m = this.members.get(uid); if (!m || this.state !== 'lobby' || !MODE_IDS.includes(mode)) return;
    m.vote = mode;
    if (!this.priv && [...this.members.values()].every(x => x.vote) && this.count > LOBBY_FAST) this.count = LOBBY_FAST;
    this.sync();
  }
  start(uid) {
    if (this.state !== 'lobby') return 'Ván đang chơi.';
    if (this.priv && uid !== this.host) return 'Chỉ chủ phòng mới bắt đầu được.';
    this.count = 0.01; return null;
  }

  // ---------------- ván
  begin() {
    const ms = [...this.members.values()].filter(m => m.conn !== DEAD);
    if (!ms.length) { this.count = -1; return; }
    const tally = {}; for (const k of MODE_IDS) tally[k] = 0;
    for (const m of ms) if (m.vote) tally[m.vote]++;
    const top = Math.max(...Object.values(tally)), win = MODE_IDS.filter(k => tally[k] === top);
    const mode = win[(Math.random() * win.length) | 0];
    const humans = ms.map(m => { const s = m.user.saveObj; return { uid: m.user.id, name: m.user.display, fur: s.fur, hat: s.hat, scarf: s.scarf, skin: s.skin, weap: s.weap }; });
    // chọn quái: nhiều người thật thì một người ngẫu nhiên; một mình thì như "ngẫu nhiên" ở bản offline
    const mi = humans.length >= 2 ? (Math.random() * humans.length) | 0 : (Math.random() < 0.25 ? 0 : -1);
    const G = createGame(takeWorld(), { mode, diff: DIFF, players: Math.max(PLAYERS, humans.length + 1), humans, monsterIdx: mi });
    G.byUid = new Map(); G.inputs = new Map(); G.role0 = new Map(); G.seen = new Map(); G.last = new Map();
    for (const c of G.chars) if (c.uid) { G.byUid.set(c.uid, c); G.role0.set(c.uid, c.kind); G.inputs.set(c.uid, { cur: sanitizeInput({}), one: {}, mash: 0, mashT: 0 }); }
    this.G = G; this.state = 'play'; this.count = -1; this.acc = 0; this.snapK = 0; this.endT = 0; this.rewarded = false;
    for (const m of ms) m.vote = null;
    for (const m of ms) this.sendInit(m);
    this.sync();
  }
  sendInit(m) {
    const G = this.G, me = G.byUid.get(m.user.id);
    const v = p => [+p.x.toFixed(3), +p.y.toFixed(3), +p.z.toFixed(3)];
    m.conn.send({
      t: 'init', me: me ? me.id : -1, mode: G.mode, diff: G.diff, n: G.chars.length, gameT: G.t,
      chars: G.chars.map(c => ({ id: c.id, kind: c.kind, name: c.name, uid: c.uid || 0, fur: c.fur, hat: c.hat, scarf: c.scarf, skin: c.skin || null, weap: c.weap || null })),
      coins: G.coins.map(k => v(k.p)), bins: G.bins.map(b => v(b.p)), tasks: G.tasks.map(t => v(t.p)),
      door: me && me.kind === 'monster' ? G.door : -1,
    });
    G.last.delete(m.user.id);
  }
  takeBack(uid, conn) {
    const c = this.G.byUid.get(uid);
    if (c && c.alive && !c.escaped) { c.bot = false; c.isPlayer = true; }
    const m = this.members.get(uid); m.conn = conn;
    this.sendInit(m);
  }
  dropChar(uid) {
    const c = this.G && this.G.byUid.get(uid); if (!c) return;
    c.bot = true; c.isPlayer = false;
    const I = c.inp; I.x = I.z = 0; I.sprint = I.use = false; I.lookYaw = I.lookP = I.kf = I.ks = I.face = null;
  }
  // phím từ người chơi: đã qua sanitizeInput. Nút bấm một lần được gộp lại tới bước mô phỏng kế tiếp.
  input(uid, msg) {
    const G = this.G; if (!G) return;
    const box = G.inputs.get(uid); if (!box) return;
    const I = sanitizeInput(msg);
    box.cur = I;
    for (const k of ['jump', 'lunge', 'roar', 'drop', 'emote', 'grab', 'slash', 'peel']) if (I[k]) box.one[k] = true;
    if (I.fire) { box.one.fire = true; box.one.aim = I.aim; }
    // giãy thoát: tối đa 14 lần bấm mỗi giây, nhiều hơn là dùng phần mềm bấm hộ
    if (I.mash) { const now = G.t; if (now - box.mashT > 1) { box.mashT = now; box.mash = 0; } const ok = Math.max(0, Math.min(I.mash, 14 - box.mash)); box.mash += ok; box.one.mash = (box.one.mash || 0) + ok; }
  }
  applyInputs() {
    const G = this.G;
    for (const [uid, box] of G.inputs) {
      const c = G.byUid.get(uid); if (!c || !c.isPlayer) continue;
      const I = c.inp, s = box.cur;
      I.x = s.x; I.z = s.z; I.lookYaw = s.lookYaw; I.lookP = s.lookP; I.kf = s.kf; I.ks = s.ks; I.sprint = s.sprint; I.use = s.use; I.fp = s.fp;
      // hướng quay mặt do máy chủ tính (máy người chơi không gửi)
      I.face = (c.kind === 'monster' || c.gun || s.fp) ? s.lookYaw : null;
      const o = box.one;
      for (const k of ['jump', 'lunge', 'roar', 'drop', 'emote', 'grab', 'slash', 'peel']) if (o[k]) I[k] = true;
      if (o.fire && o.aim) { I.fire = true; I.aim = new THREE.Vector3(o.aim[0], o.aim[1], o.aim[2]); }
      if (o.mash) I.mash = o.mash;
      box.one = {};
    }
  }

  tick(dt) {
    if (this.state === 'lobby') {
      if (this.count > 0) {
        const before = Math.ceil(this.count); this.count -= dt;
        if (this.count <= 0) this.begin(); else if (Math.ceil(this.count) !== before) this.sync();
      }
      return;
    }
    const G = this.G; if (!G) return;
    this.acc += dt; let n = 0;
    while (this.acc >= 1 / TICK && n < 4) {
      this.applyInputs(); G.step(1 / TICK); this.acc -= 1 / TICK; n++;
      this.pendingEv = (this.pendingEv || []).concat(G.ev); G.ev.length = 0;
      if (++this.snapK >= TICK / SNAP_HZ) { this.snapK = 0; this.snapshot(); }
    }
    if (n === 4) this.acc = 0;
    if (G.over && !this.rewarded && G.t - G.over.at > 2.6) this.finish();
    if (this.rewarded) { this.endT += dt; if (this.endT > END_WAIT) this.toLobby(); }
  }

  // ---------------- gửi trạng thái: mỗi người nhận bản riêng (quái chỉ thấy khỉ trong tầm nhìn)
  visibleTo(v, c) {
    const G = this.G;
    if (!v || !v.alive || v.escaped || v.kind !== 'monster' || c.kind === 'monster' || c === v) return true;
    if (!c.alive || c.escaped) return true;
    if (v.holding === c || c.grabbedBy === v) return true;
    if (G.revealT > 0) return true; // chuông: quái được thấy khỉ xuyên tường (đúng luật)
    const dx = c.pos.x - v.pos.x, dy = c.pos.y - v.pos.y, dz = c.pos.z - v.pos.z, d = Math.hypot(dx, dy, dz);
    if (d < SEE_NEAR) return true;
    const key = v.id * 64 + c.id, seen = G.seen.get(key) || -9;
    if (G.t - seen < SEE_KEEP) return true;
    if (d > SEE_FAR) return false;
    const w = G.world;
    _a.set(v.pos.x, v.pos.y + v.r * 2 + v.h * 0.85, v.pos.z);
    _b.set(c.pos.x, c.pos.y + c.r + c.h, c.pos.z);
    let ok = los(w, _a, _b);
    if (!ok) { _a.y += 2.6; ok = los(w, _a, _b); } // máy quay góc nhìn thứ ba đặt cao hơn đầu
    if (!ok) { _b.y = c.pos.y + 0.2; ok = los(w, _a, _b); }
    if (ok) G.seen.set(key, G.t);
    return ok;
  }
  snapshot() {
    const G = this.G, ev = this.pendingEv || []; this.pendingEv = [];
    const tasks = G.tasks.map(t => [Math.round(t.prog * 100) / 100, t.done ? 1 : 0, t.who ? 1 : 0]);
    const coins = G.coins.map(k => k.on ? 1 : 0).join('');
    const picks = JSON.stringify(G.pickups.map(p => [p.on ? 1 : 0, +p.p.x.toFixed(2), +p.p.y.toFixed(2), +p.p.z.toFixed(2)]));
    const bins = G.bins.map(b => Math.round(b.pulse * 100) / 100);
    for (const m of this.members.values()) {
      if (m.conn === DEAD) continue;
      const v = G.byUid.get(m.user.id); if (!v) continue;
      const L = G.last.get(m.user.id) || {}; G.last.set(m.user.id, L);
      const msg = { t: 's', gt: +G.t.toFixed(3), c: G.chars.map(c => packChar(c, !this.visibleTo(v, c))), me: packMe(v),
        g: { l: +G.left.toFixed(2), rl: +G.releaseT.toFixed(2), rv: +(G.revealT || 0).toFixed(2), eo: G.exitsOpen ? 1 : 0, oi: G.openIdx, tk: tasks, bp: bins, esc: G.escaped } };
      if (v.kind === 'monster' || G.exitsOpen) msg.g.d = G.door;
      if (L.coins !== coins) { msg.g.co = coins; L.coins = coins; }
      if (L.picks !== picks) { msg.g.pk = JSON.parse(picks); L.picks = picks; }
      const mine = [];
      for (const e of ev) if (e.to == null || e.to === v.id) mine.push(packEvent(e));
      if (mine.length) msg.ev = mine;
      if (G.over) msg.over = { win: G.over.win, why: G.over.why, at: G.over.at };
      m.conn.send(msg);
    }
  }

  // ---------------- hết ván: máy chủ tính chuối và cộng vào tài khoản
  finish() {
    const G = this.G; this.rewarded = true; this.endT = 0;
    const rank = c => c.escaped ? 0 : (c.kind === 'monkey' && c.alive) ? 1 : (c.kind === 'monster' && !c.infected) ? 3 : 2;
    const table = G.chars.slice().sort((a, b) => rank(a) - rank(b) || b.st.alive - a.st.alive).map(c => {
      const big = c.kind === 'monster' && !c.infected;
      const res = c.escaped ? ['Đã thoát', 'g'] : big ? ['Bắt ' + c.st.catches + ' con', 'y'] : c.infected ? ['Bị nhiễm', 'b'] : !c.alive ? ['Bị bắt', 'b'] : ['Còn sống', 'g'];
      return { id: c.id, uid: c.uid || 0, name: c.name, role: big ? MONSTER_NAME : c.infected ? 'Khỉ nhiễm' : 'Khỉ', res: res[0], cls: res[1], alive: big ? '' : mmss(c.st.alive) };
    });
    for (const [uid, c] of G.byUid) {
      const r = computeReward(G, c, G.role0.get(uid));
      const user = this.hub.addCoins(uid, r.earn, r.won);
      const m = this.members.get(uid);
      if (m && m.conn !== DEAD) m.conn.send({ t: 'end', won: r.won, lines: r.lines, earn: r.earn, coins: user ? user.coins : null, why: G.over.why, table });
    }
  }
  toLobby() {
    if (this.G) { giveWorld(this.G.world); this.G = null; }
    for (const [uid, m] of [...this.members]) if (m.conn === DEAD) this.members.delete(uid);
    if (!this.members.size) { this.close(); return; }
    if (this.host == null || !this.members.has(this.host)) this.host = this.members.keys().next().value;
    this.state = 'lobby'; this.count = this.priv ? -1 : LOBBY_WAIT; this.rewarded = false;
    this.sync();
  }

  // ---------------- chat và voice: ai được nghe ai
  // trong ván, người đã chết hoặc đã thoát chỉ nói với nhau (không mách nước cho người đang chơi)
  side(uid) { const c = this.G && this.G.byUid.get(uid); return c && this.state === 'play' && (!c.alive || c.escaped) ? 'ghost' : 'live'; }
  canHear(fromUid, toUid) {
    if (!this.G || this.state !== 'play') return true;
    const a = this.side(fromUid), b = this.side(toUid);
    return a === 'live' ? true : b === 'ghost';
  }
  voiceTargets(fromUid) {
    const out = [], G = this.G, ca = G && G.byUid.get(fromUid);
    for (const m of this.members.values()) {
      if (m.user.id === fromUid || m.conn === DEAD || m.user.agegrp !== 'adult') continue;
      if (!this.canHear(fromUid, m.user.id)) continue;
      if (G && this.state === 'play' && ca && this.side(fromUid) === 'live') {
        const cb = G.byUid.get(m.user.id);
        if (cb && this.side(m.user.id) === 'live' && cb.pos.distanceTo(ca.pos) > VOICE_RANGE) continue;
      }
      out.push(m);
    }
    return out;
  }
}
export const DEAD = { send() { }, sendRaw() { }, sendBin() { }, dead: true };
