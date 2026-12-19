// Kết nối tới máy chủ online. Máy người chơi chỉ giữ mã phiên đăng nhập (và địa chỉ máy chủ);
// mọi dữ liệu người chơi (chuối, đồ, cài đặt) nằm trên máy chủ.
import { PROTO } from './proto.js';

const TOKEN_KEY = 'tdm.token', SERVER_KEY = 'tdm.server';
const ls = { get(k) { try { return localStorage.getItem(k); } catch (e) { return null; } }, set(k, v) { try { if (v == null) localStorage.removeItem(k); else localStorage.setItem(k, v); } catch (e) { } } };

export const Net = {
  url: null, ws: null, ready: false, user: null, save: null, rid: 1, wait: new Map(), hs: {}, rtt: 0, want: false, tries: 0, pingT: 0,
  on(t, f) { (this.hs[t] ||= []).push(f); },
  emit(t, m) { for (const f of this.hs[t] || []) try { f(m); } catch (e) { console.error(e); } },
  get token() { return ls.get(TOKEN_KEY); },
  set token(v) { ls.set(TOKEN_KEY, v); },
  // địa chỉ máy chủ: đã đặt trong game > tệp server.txt cạnh game > máy này
  async loadUrl() {
    let u = ls.get(SERVER_KEY);
    if (!u) { try { const r = await fetch('server.txt', { cache: 'no-store' }); if (r.ok) u = (await r.text()).split('\n').map(s => s.trim()).find(s => s && !s.startsWith('#')); } catch (e) { } }
    this.url = normUrl(u || 'ws://127.0.0.1:8787');
    return this.url;
  },
  setUrl(u) { this.url = normUrl(u); ls.set(SERVER_KEY, this.url); if (this.ws) { this.close(); this.connect(); } },
  get http() { return this.url.replace(/^ws/, 'http').replace(/\/ws$/, ''); },
  avatar(id, v) { return v ? this.http + '/avatar/' + id + '?v=' + v : ''; },
  connect() {
    this.want = true;
    if (this.ws && this.ws.readyState <= 1) return;
    let ws;
    try { ws = new WebSocket(this.url); } catch (e) { this.emit('status', { ok: false, err: 'Địa chỉ máy chủ không hợp lệ.' }); return; }
    ws.binaryType = 'arraybuffer'; this.ws = ws; this.ready = false;
    this.emit('status', { ok: false, connecting: true });
    ws.onopen = async () => {
      this.tries = 0;
      const r = await this.req('hello', { proto: PROTO, token: this.token || undefined }).catch(e => ({ err: e.message }));
      if (r.err) { this.emit('status', { ok: false, err: r.err }); return; }
      if (r.banned) { this.token = null; this.emit('status', { ok: false, err: r.banned }); }
      this.ready = true; this.user = r.user || null; this.save = r.save || null;
      if (!r.user && this.token) this.token = null;
      this.emit('status', { ok: true }); this.emit('me', { user: this.user, save: this.save, hello: true });
    };
    ws.onmessage = e => {
      if (typeof e.data !== 'string') { this.emit('voice', e.data); return; }
      let m; try { m = JSON.parse(e.data); } catch (er) { return; }
      if (m.t === 'res') { const w = this.wait.get(m.rid); if (w) { this.wait.delete(m.rid); m.ok ? w.ok(m) : w.no(new Error(m.err || 'Lỗi')); } return; }
      if (m.t === 'pong') { this.rtt = performance.now() - m.c; return; }
      if (m.t === 'me') { this.user = m.user; }
      if (m.t === 'kicked') { this.want = false; }
      this.emit(m.t, m);
    };
    ws.onclose = () => {
      this.ready = false; for (const w of this.wait.values()) w.no(new Error('Mất kết nối tới máy chủ.')); this.wait.clear();
      if (this.ws === ws) this.ws = null;
      this.emit('status', { ok: false, err: 'Mất kết nối tới máy chủ.' }); this.emit('closed', {});
      if (this.want) { const d = Math.min(15000, 1000 * 2 ** this.tries++); setTimeout(() => { if (this.want && !this.ws) this.connect(); }, d); }
    };
    ws.onerror = () => { };
  },
  close() { this.want = false; if (this.ws) { try { this.ws.close(); } catch (e) { } this.ws = null; } this.ready = false; },
  req(t, o = {}) {
    return new Promise((ok, no) => {
      if (!this.ws || this.ws.readyState !== 1) { no(new Error('Chưa kết nối được máy chủ.')); return; }
      const rid = this.rid++; this.wait.set(rid, { ok, no });
      this.ws.send(JSON.stringify(Object.assign({ t, rid }, o)));
      setTimeout(() => { const w = this.wait.get(rid); if (w) { this.wait.delete(rid); w.no(new Error('Máy chủ không trả lời.')); } }, 10000);
    });
  },
  send(o) { if (this.ws && this.ws.readyState === 1 && this.ws.bufferedAmount < 256 * 1024) this.ws.send(JSON.stringify(o)); },
  sendBin(b) { if (this.ws && this.ws.readyState === 1 && this.ws.bufferedAmount < 256 * 1024) this.ws.send(b); },
  ping() { this.send({ t: 'ping', c: performance.now() }); },
  async login(username, password) { const r = await this.req('login', { username, password }); this.token = r.token; this.user = r.user; this.save = r.save; this.emit('me', r); return r; },
  async register(o) { const r = await this.req('register', o); this.token = r.token; this.user = r.user; this.save = r.save; this.emit('me', r); return r; },
  async logout() { try { await this.req('logout', { token: this.token }); } catch (e) { } this.token = null; this.user = null; this.save = null; this.emit('me', { user: null }); },
  async uploadAvatar(blob) {
    const r = await fetch(this.http + '/avatar', { method: 'POST', headers: { Authorization: 'Bearer ' + this.token, 'Content-Type': blob.type || 'image/webp' }, body: blob });
    if (!r.ok) throw new Error(r.status === 415 ? 'Chỉ nhận ảnh PNG, JPG hoặc WEBP.' : r.status === 429 ? 'Đổi ảnh nhiều quá, hãy thử lại sau.' : 'Không tải ảnh lên được.');
    return r.json();
  },
  async clearAvatar() { await fetch(this.http + '/avatar', { method: 'DELETE', headers: { Authorization: 'Bearer ' + this.token } }); },
};
function normUrl(u) {
  u = String(u || '').trim();
  if (!/^wss?:\/\//.test(u)) u = (u.startsWith('https://') ? 'wss://' + u.slice(8) : u.startsWith('http://') ? 'ws://' + u.slice(7) : 'ws://' + u);
  u = u.replace(/\/+$/, '');
  if (!/\/ws$/.test(u)) u += '/ws';
  return u;
}
