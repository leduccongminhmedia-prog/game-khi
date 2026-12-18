// Mật khẩu và phiên đăng nhập. Mật khẩu băm bằng scrypt có muối; mã phiên là 32 byte ngẫu nhiên,
// máy chủ chỉ lưu sha256 của mã. Máy người chơi chỉ giữ mã phiên (không giữ mật khẩu hay dữ liệu nào khác).
import crypto from 'node:crypto';

const SCRYPT = { N: 16384, r: 8, p: 1, len: 32 };
const scrypt = (pw, salt, o) => new Promise((ok, no) => crypto.scrypt(pw, salt, o.len, { N: o.N, r: o.r, p: o.p, maxmem: 64 * 1024 * 1024 }, (e, k) => e ? no(e) : ok(k)));

export async function hashPassword(pw) {
  const salt = crypto.randomBytes(16);
  const k = await scrypt(pw.normalize('NFKC'), salt, SCRYPT);
  return [SCRYPT.N, SCRYPT.r, SCRYPT.p, salt.toString('hex'), k.toString('hex')].join('$');
}
export async function checkPassword(pw, stored) {
  const [N, r, p, salt, hash] = String(stored).split('$');
  if (!hash) return false;
  const want = Buffer.from(hash, 'hex');
  const k = await scrypt(pw.normalize('NFKC'), Buffer.from(salt, 'hex'), { N: +N, r: +r, p: +p, len: want.length });
  return k.length === want.length && crypto.timingSafeEqual(k, want);
}
// băm giả để thời gian trả lời giống nhau khi tên đăng nhập không tồn tại
let dummy = null;
export async function dummyCheck(pw) { dummy ||= await hashPassword('khong-co-tai-khoan-nay'); await checkPassword(pw, dummy); return false; }

export const SESSION_DAYS = 30;
export const newToken = () => crypto.randomBytes(32).toString('base64url');
export const tokenHash = t => crypto.createHash('sha256').update(String(t)).digest('hex');

// giới hạn tần suất kiểu "xô token": mỗi khoá có tối đa cap lượt, hồi per giây mỗi lượt
export class Limiter {
  constructor(cap, perSec) { this.cap = cap; this.rate = perSec; this.m = new Map(); }
  take(key, n = 1) {
    const now = Date.now() / 1000; let b = this.m.get(key);
    if (!b) { b = { v: this.cap, t: now }; this.m.set(key, b); }
    b.v = Math.min(this.cap, b.v + (now - b.t) * this.rate); b.t = now;
    if (b.v < n) return false;
    b.v -= n; return true;
  }
  can(key, n = 1) { const now = Date.now() / 1000, b = this.m.get(key); return !b || Math.min(this.cap, b.v + (now - b.t) * this.rate) >= n; }
  sweep() { const now = Date.now() / 1000; for (const [k, b] of this.m) if (b.v + (now - b.t) * this.rate >= this.cap) this.m.delete(k); }
}
