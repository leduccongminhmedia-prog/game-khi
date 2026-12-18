// Giao thức online của The Deadly Monkey: dùng chung cho máy chủ (Node) và máy người chơi (Windows, sau này điện thoại).
// Không phụ thuộc three.js. Mọi thứ máy người chơi gửi lên đều đi qua các hàm làm sạch ở đây; máy chủ không tin gì khác.
// Mô tả đầy đủ các tin nhắn: server/PROTOCOL.md

export const PROTO = 1;
export const TICK = 60;            // máy chủ chạy luật chơi 60 bước mỗi giây
export const SNAP_HZ = 20;         // gửi ảnh chụp trạng thái 20 lần mỗi giây
export const INPUT_HZ = 30;        // máy người chơi gửi phím 30 lần mỗi giây
export const ROOM_MAX = 10;        // tối đa người thật trong một phòng (thiếu thì bot vào cho đủ)
export const MAX_CHAT = 200;
export const VOICE_RANGE = 35;     // mét: trong ván chỉ nghe người ở gần
export const MIN_AGE = 13;         // dưới tuổi này không tạo được tài khoản
export const ADULT_AGE = 18;       // dưới tuổi này: không voice, chỉ nhắn chữ với bạn bè (và câu chat nhanh)

// id hợp lệ cho đồ trong tủ (giống game.js; máy chủ kiểm tra lại bằng danh sách này)
export const FUR_IDS = ['cocoa', 'black', 'honey', 'ivory', 'lagoon'];
export const SKIN_IDS = ['maw', 'hollow', 'black', 'umber', 'sulfur', 'ivory'];
export const WEAP_IDS = ['saw', 'cleaver', 'talons'];
export const MODE_IDS = ['song', 'nhiem', 'thoat'];

// câu chat nhanh: ai cũng dùng được, kể cả tài khoản dưới 18 tuổi
export const QUICK = ['Chạy đi!', 'Quái ở đây!', 'Theo tôi!', 'Cứu với!', 'Cảm ơn!', 'Hay lắm!', 'GG', 'Sửa trạm này đi!', 'Cửa mở rồi!', 'Xin lỗi!'];

// ---------------- tuổi
// dob: 'YYYY-MM-DD'. Trả về số tuổi tròn, hoặc null nếu ngày không hợp lệ.
export function ageOf(dob, now = new Date()) {
  const m = /^(\d{4})-(\d{2})-(\d{2})$/.exec(String(dob || ''));
  if (!m) return null;
  const y = +m[1], mo = +m[2], d = +m[3];
  const dt = new Date(Date.UTC(y, mo - 1, d));
  if (dt.getUTCFullYear() !== y || dt.getUTCMonth() !== mo - 1 || dt.getUTCDate() !== d) return null;
  if (y < 1900 || dt > now) return null;
  let a = now.getUTCFullYear() - y;
  if (now.getUTCMonth() + 1 < mo || (now.getUTCMonth() + 1 === mo && now.getUTCDate() < d)) a--;
  return a;
}
export const ageGroup = a => a == null ? null : a < MIN_AGE ? 'child' : a < ADULT_AGE ? 'teen' : 'adult';

// ---------------- kiểm tra chữ
export const okUsername = s => typeof s === 'string' && /^[a-z0-9_]{3,16}$/.test(s);
export const okPassword = s => typeof s === 'string' && s.length >= 8 && s.length <= 128;
// tên hiển thị: 2-20 ký tự, chữ (cả tiếng Việt), số, khoảng trắng, _ - .
export function cleanName(s) {
  if (typeof s !== 'string') return null;
  s = s.normalize('NFC').replace(/[\u0000-\u001f\u007f-\u009f\u200b-\u200f\u202a-\u202e\u2060-\u206f]/g, '').replace(/\s+/g, ' ').trim();
  if (s.length < 2 || s.length > 20) return null;
  if (!/^[\p{L}\p{N} _.\-]+$/u.test(s)) return null;
  return maskBad(s);
}
// lời nhắn chat: bỏ ký tự điều khiển, cắt 200 ký tự, che từ tục
export function cleanChat(s) {
  if (typeof s !== 'string') return null;
  s = s.normalize('NFC').replace(/[\u0000-\u001f\u007f-\u009f\u200b-\u200f\u202a-\u202e\u2060-\u206f]/g, ' ').replace(/\s+/g, ' ').trim();
  if (!s) return null;
  return maskBad(s.slice(0, MAX_CHAT));
}
// danh sách từ tục ngắn (tiếng Việt không dấu/có dấu và tiếng Anh). Thay bằng dấu *.
const BAD = ['đm', 'dm', 'đmm', 'dmm', 'vcl', 'vkl', 'vl', 'cặc', 'cac', 'lồn', 'lon', 'buồi', 'buoi', 'đéo', 'deo', 'địt', 'dit', 'đĩ', 'chó đẻ', 'cho de', 'óc chó', 'oc cho', 'fuck', 'fucking', 'shit', 'bitch', 'cunt', 'dick', 'pussy', 'nigger', 'nigga', 'faggot', 'retard'];
const BAD_RE = new RegExp('(^|[^\\p{L}\\p{N}])(' + BAD.map(w => w.replace(/[.*+?^${}()|[\]\\]/g, '\\$&')).join('|') + ')(?=$|[^\\p{L}\\p{N}])', 'giu');
export function maskBad(s) { return s.replace(BAD_RE, (m, pre, w) => pre + '*'.repeat(w.length)); }

// ---------------- dữ liệu lưu của người chơi (chỉ lưu trên máy chủ)
export const SAVE_DEFAULT = { fur: 'cocoa', skin: 'maw', weap: 'saw', hat: true, scarf: true, vol: 0.8, mus: 0.5, sens: 1, inv: false, qual: 1, fp: false, lang: 'vi', mutes: [] };
const num = (v, a, b, d) => typeof v === 'number' && isFinite(v) ? Math.min(b, Math.max(a, v)) : d;
const pickId = (v, list, d) => list.includes(v) ? v : d;
// làm sạch bản lưu gửi lên: chỉ nhận các trường biết, đúng kiểu, đúng danh sách
export function cleanSave(o, base = SAVE_DEFAULT) {
  o = o && typeof o === 'object' ? o : {};
  const b = Object.assign({}, SAVE_DEFAULT, base);
  return {
    fur: pickId(o.fur, FUR_IDS, b.fur), skin: pickId(o.skin, SKIN_IDS, b.skin), weap: pickId(o.weap, WEAP_IDS, b.weap),
    hat: typeof o.hat === 'boolean' ? o.hat : b.hat, scarf: typeof o.scarf === 'boolean' ? o.scarf : b.scarf,
    vol: num(o.vol, 0, 1, b.vol), mus: num(o.mus, 0, 1, b.mus), sens: num(o.sens, 0.2, 3, b.sens), inv: typeof o.inv === 'boolean' ? o.inv : b.inv,
    qual: [0, 1, 2].includes(o.qual) ? o.qual : b.qual, fp: typeof o.fp === 'boolean' ? o.fp : b.fp, lang: o.lang === 'en' ? 'en' : o.lang === 'vi' ? 'vi' : b.lang,
    mutes: Array.isArray(o.mutes) ? [...new Set(o.mutes.filter(x => Number.isInteger(x) && x > 0))].slice(0, 200) : (b.mutes || []),
  };
}

// ---------------- phím bấm (thứ duy nhất máy chủ nhận để điều khiển nhân vật)
const fin = v => typeof v === 'number' && isFinite(v);
const sgn = v => v > 0.5 ? 1 : v < -0.5 ? -1 : 0;
// Trả về phím đã làm sạch: hướng đi có độ dài tối đa 1, góc nhìn trong giới hạn, nút bấm chỉ đúng/sai.
// 'face' (hướng quay mặt) không lấy từ máy người chơi: máy chủ tự tính từ lookYaw.
export function sanitizeInput(m) {
  m = m && typeof m === 'object' ? m : {};
  let x = fin(m.x) ? m.x : 0, z = fin(m.z) ? m.z : 0;
  const L = Math.hypot(x, z); if (L > 1) { x /= L; z /= L; }
  const out = {
    x, z,
    lookYaw: fin(m.ly) ? ((m.ly % (Math.PI * 2)) + Math.PI * 2) % (Math.PI * 2) : 0,
    lookP: fin(m.lp) ? Math.min(1.45, Math.max(-1.45, m.lp)) : 0,
    kf: sgn(m.kf), ks: sgn(m.ks), sprint: !!m.sp, use: !!m.use, fp: !!m.fp,
    // nút bấm một lần (gộp lại cho tới bước mô phỏng kế tiếp)
    jump: !!m.j, lunge: !!m.lu, roar: !!m.ro, drop: !!m.dr, emote: !!m.em, grab: !!m.gr, slash: !!m.sl, peel: !!m.pe, fire: !!m.fi,
    mash: Number.isInteger(m.ma) ? Math.min(10, Math.max(0, m.ma)) : 0,
    aim: null,
  };
  if (out.fire && Array.isArray(m.aim) && m.aim.length === 3 && m.aim.every(fin)) {
    const [a, b, c] = m.aim, l = Math.hypot(a, b, c);
    if (l > 0.01) out.aim = [a / l, b / l, c / l]; else out.fire = false;
  } else out.fire = false;
  return out;
}

// ---------------- ảnh chụp trạng thái
// Mỗi nhân vật gửi một mảng số ngắn. Cờ (bit):
export const F = { alive: 1, escaped: 2, infected: 4, climbing: 8, ground: 16, gun: 32, monster: 64, hide: 128, flip: 256, emote: 512, bot: 1024, wall: 2048, sprint: 4096, hand2: 8192, thrown: 16384 };
// thứ tự trường của một nhân vật trong ảnh chụp. Trường hay bằng 0 để cuối và số 0 ở cuối mảng được cắt bớt cho nhẹ.
// grab/hold: id + 1 (0 là không có); armsLost: số tay đã mất.
// killK: đòn kết liễu đang ra (1 bóp nát, 2 đập, 3 ném, 4 xé đôi), killU: tiến độ 0..1; limb: id + 1 của khỉ có cánh tay quái đang cầm.
export const CH = ['id', 'flags', 'x', 'y', 'z', 'vx', 'vy', 'vz', 'yaw', 'gait', 'stride', 'grab', 'hold', 'wx', 'wz', 'armsLost', 'carry', 'stunT', 'landT', 'landV', 'lungeT', 'slashT', 'ripT', 'flipT', 'emoteT', 'invulnT', 'mantleT', 'attackCd', 'killK', 'killU', 'limb'];
// phần riêng chỉ gửi cho chính chủ (đồng hồ hồi chiêu và sức)
export const ME = ['stamina', 'slashCd', 'dashCd', 'peels', 'peelRe', 'lungeCd', 'roarCd', 'ammo', 'escapeBar'];
const r2 = v => Math.round(v * 100) / 100, r3 = v => Math.round(v * 1000) / 1000;
export function packChar(c, hide) {
  let f = 0;
  if (c.alive) f |= F.alive; if (c.escaped) f |= F.escaped; if (c.infected) f |= F.infected; if (c.climbing) f |= F.climbing; if (c.ground) f |= F.ground;
  if (c.gun) f |= F.gun; if (c.kind === 'monster') f |= F.monster; if (c.bot) f |= F.bot; if (c.wallN) f |= F.wall; if (c.inp && c.inp.sprint) f |= F.sprint; if (c.hand2) f |= F.hand2; if (c.thrown) f |= F.thrown;
  if (hide || !c.alive || c.escaped) return [c.id, hide ? f | F.hide : f];
  const w = c.wallN || c.lastN;
  const a = [c.id, f, r2(c.pos.x), r2(c.pos.y), r2(c.pos.z), r2(c.vel.x), r2(c.vel.y), r2(c.vel.z), r2(c.yaw), r3(c.gait || 0), r3(c.stride || 0),
    c.grabbedBy ? c.grabbedBy.id + 1 : 0, c.holding ? c.holding.id + 1 : 0, r2(w ? w.x : 0), r2(w ? w.z : 0), 2 - c.arms, c.carry,
    r2(c.stunT), r2(c.landT), r2(c.landV), r2(c.lungeT), r2(c.slashT), r2(c.ripT), r2(c.flipT || 0), r2(c.emoteT), r2(c.invulnT), r2(c.mantleT || 0), r2(c.attackCd),
    c.killK || 0, c.killK && c.killD ? r2(1 - c.killT / c.killD) : 0, c.limb || 0];
  let n = a.length; while (n > 2 && !a[n - 1]) n--;
  a.length = n; return a;
}
// mảng ảnh chụp -> đối tượng có tên trường (trường bị cắt là 0)
export function unpackChar(a) { const o = {}; for (let i = 0; i < CH.length; i++) o[CH[i]] = a[i] || 0; o.short = a.length <= 2; return o; }
export function packMe(c) { return [Math.round(c.stamina), r2(c.slashCd), r2(c.dashCd), c.peels, r2(c.peelRe), r2(c.lungeCd), r2(c.roarCd), c.gun ? c.gun.ammo : 0, r2(c.escapeBar || 0)]; }

// sự kiện: Vector3 -> {x,y,z,_v:1}; máy người chơi đổi ngược lại
export function packEvent(e) {
  const o = {};
  for (const k in e) {
    if (k === 'to') continue;
    const v = e[k];
    if (v && typeof v === 'object' && 'x' in v && 'y' in v && 'z' in v && typeof v.x === 'number') o[k] = { x: r3(v.x), y: r3(v.y), z: r3(v.z), _v: 1 };
    else if (Array.isArray(v)) o[k] = v.slice(0, 16);
    else if (v === null || ['number', 'string', 'boolean'].includes(typeof v)) o[k] = v;
  }
  return o;
}
