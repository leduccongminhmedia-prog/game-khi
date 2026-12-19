// Giao diện chơi online: tài khoản, phòng chờ, bạn bè, chat chữ, voice, chặn, tắt tiếng, báo cáo.
// Máy chủ quyết định mọi thứ; phần này chỉ hiện và gửi yêu cầu.
import { Net } from './net/client.js';
import { QUICK, MODE_IDS } from './net/proto.js';
import { MODES } from './game.js';

const $ = id => document.getElementById(id);
function h(tag, cls, txt) { const e = document.createElement(tag); if (cls) e.className = cls; if (txt != null) e.textContent = txt; return e; }
function btn(txt, f, cls) { const b = h('button', cls || 'sm', txt); b.addEventListener('click', e => { e.stopPropagation(); f(e); }); return b; }
let A = null; // các hàm của main.js
const O = { room: null, friends: [], blocks: [], chat: [], dms: new Map(), dmWith: null, chatOpen: false, unread: 0 };
export const ONLINE_SCR = ['acct', 'onl', 'room'];

const CSS = `
.onl{max-width:760px}.onl.wide{max-width:980px}
.onl input,.onl select,#ochat input,#omodal input,#omodal select,#omodal textarea{background:rgba(0,0,0,.45);color:var(--ink,#f2efe6);border:1px solid rgba(255,255,255,.14);border-radius:10px;outline:none;transition:border-color .12s,box-shadow .12s;padding:8px 10px;font:inherit;font-size:15px;min-width:0}
.onl label{display:block;margin:10px 0 4px;font-size:12px;letter-spacing:1.2px;text-transform:uppercase;color:var(--mut,#a59a86)}
.onl form input{width:100%}
.otabs{display:flex;gap:6px;margin:6px 0 12px}.otabs .tab{flex:1;font-size:15px;padding:6px}
.orow{display:flex;gap:8px;align-items:center;margin:6px 0}.orow input{flex:1}
.omsg{min-height:20px;margin-top:8px;color:#ffd23a;font-size:14px}.omsg.bad{color:#ff6a5a}
.onote{font-size:13px;color:var(--mut,#a59a86);margin-top:8px;line-height:1.5}
.ohead{display:flex;align-items:center;gap:12px;margin-bottom:8px}.ohead b{font-size:20px;color:var(--ink,#f2efe6);letter-spacing:.5px}.ohead small{display:block;opacity:.7}
.ohead .coins{position:static;margin-left:auto}.ost{font-size:13px;opacity:.75}
.av{width:44px;height:44px;border-radius:50%;object-fit:cover;background:#1d1a1c;flex:none;border:2px solid rgba(255,210,58,.45);box-shadow:0 4px 12px rgba(0,0,0,.5)}
.av.big{width:96px;height:96px}
.olist{display:flex;flex-direction:column;gap:6px;max-height:44vh;overflow:auto}
.orow2{display:flex;align-items:center;gap:10px;background:rgba(255,255,255,.035);border:1px solid rgba(255,255,255,.07);border-radius:12px;padding:6px 10px;transition:background .12s}.orow2:hover{background:rgba(255,255,255,.06)}
.orow2 .nm{flex:1;min-width:0;overflow:hidden;text-overflow:ellipsis;white-space:nowrap}.orow2 .nm small{display:block;opacity:.65;font-size:12px}
.orow2.me{border-color:rgba(255,210,58,.6);box-shadow:inset 3px 0 0 #ffd23a}
button.sm{font-size:13px;padding:2px 2px;min-width:0}
.dot2{width:10px;height:10px;border-radius:50%;background:#666;flex:none}.dot2.on{background:#5ad06e}
.opane{display:none}.opane.show{display:block}
.rgrid{display:grid;grid-template-columns:1.2fr 1fr;gap:16px}
.rmodes{display:flex;flex-direction:column;gap:6px}.rmodes .opt{flex:none;text-align:left}
.rcount{font-size:24px;font-weight:900;color:#fff;margin:12px 0;text-align:center;text-shadow:0 0 18px rgba(226,52,60,.6)}
.spk{color:#5ad06e}
#ochat{position:fixed;left:14px;bottom:14px;width:min(420px,40vw);z-index:40;display:none;font-size:14px}
#ochat.show{display:block}
#ochat .log{max-height:30vh;overflow:auto;background:rgba(8,6,8,.66);border:1px solid rgba(255,255,255,.06);border-radius:12px;padding:6px 8px;display:flex;flex-direction:column;gap:2px}
#ochat.game .log{background:rgba(10,12,16,.35);pointer-events:none}
#ochat.game.open .log{pointer-events:auto;background:rgba(10,12,16,.7)}
#ochat .line b{color:#ffd23a;cursor:pointer}#ochat .line.sys{opacity:.7;font-style:italic}#ochat .line.gh b{color:#9aa}
#ochat .qk{display:flex;flex-wrap:wrap;gap:4px;margin-top:4px}#ochat .qk button{font-size:12px;padding:0 0}
#ochat .in{display:flex;gap:6px;margin-top:4px}#ochat .in input{flex:1}
#ochat.game .qk,#ochat.game .in{display:none}#ochat.game.open .qk,#ochat.game.open .in{display:flex}
#ochat .hint{font-size:12px;opacity:.7;margin-top:2px}
#ovoice{position:fixed;left:14px;top:120px;z-index:41;font-size:14px;pointer-events:none}
#ovoice div{background:rgba(10,12,16,.6);border-radius:8px;padding:2px 8px;margin-bottom:3px;color:#5ad06e}
#otoast{position:fixed;right:16px;top:16px;z-index:60;display:flex;flex-direction:column;gap:8px;max-width:340px}
#otoast .t{background:linear-gradient(180deg,rgba(26,21,21,.97),rgba(11,10,12,.97));border:1px solid rgba(255,255,255,.1);border-left:3px solid #e2343c;border-radius:12px;box-shadow:0 12px 30px rgba(0,0,0,.6);padding:10px 12px;font-size:14px}
#otoast .t .orow{margin:6px 0 0}
#omodal{position:fixed;inset:0;z-index:70;background:rgba(0,0,0,.72);backdrop-filter:blur(3px);display:none;align-items:center;justify-content:center}
#omodal.show{display:flex}#omodal .panel{max-width:440px}
.dm{margin-top:10px;background:rgba(0,0,0,.35);border:1px solid rgba(255,255,255,.08);border-radius:12px;padding:8px}.dm.hide{display:none}
.dm .log{max-height:24vh;overflow:auto;display:flex;flex-direction:column;gap:2px;font-size:14px}
.dmh{display:flex;align-items:center;justify-content:space-between}
.onl input:focus,#ochat input:focus,#omodal input:focus,#omodal textarea:focus{border-color:rgba(255,210,58,.7);box-shadow:0 0 0 3px rgba(255,210,58,.15)}
.otabs{background:rgba(0,0,0,.3);border-radius:12px;padding:4px}
.onl details summary{cursor:pointer;color:var(--mut,#a59a86);font-size:13px}
@media (max-width:820px){.rgrid{grid-template-columns:1fr}}
`;

const HTML = `
<div id="acct" class="scr"><div class="panel sp onl">
  <h2>Chơi online</h2>
  <div class="otabs" id="aTabs"><button class="tab on" data-a="login">Đăng nhập</button><button class="tab" data-a="reg">Tạo tài khoản</button></div>
  <form id="aLogin" autocomplete="on">
    <label>Tên đăng nhập</label><input id="lUser" autocomplete="username" maxlength="16">
    <label>Mật khẩu</label><input id="lPass" type="password" autocomplete="current-password" maxlength="128">
    <div class="mrow" style="margin-top:12px"><button id="lGo" type="submit">Đăng nhập</button></div>
  </form>
  <form id="aReg" style="display:none" autocomplete="off">
    <label>Tên đăng nhập (3-16 ký tự: chữ thường không dấu, số, dấu _)</label><input id="rUser" autocomplete="username" maxlength="16">
    <label>Tên hiển thị trong game</label><input id="rName" maxlength="20">
    <label>Mật khẩu (ít nhất 8 ký tự)</label><input id="rPass" type="password" autocomplete="new-password" maxlength="128">
    <label>Nhập lại mật khẩu</label><input id="rPass2" type="password" autocomplete="new-password" maxlength="128">
    <label>Ngày sinh</label><input id="rDob" type="date">
    <div class="onote">Ngày sinh chỉ dùng để xác nhận tuổi một lần và không ai khác thấy. Dưới 13 tuổi không tạo được tài khoản. Từ 13 đến 17 tuổi: không dùng voice, trong phòng chỉ dùng câu chat nhanh, nhắn chữ tự do với bạn bè.</div>
    <div class="mrow" style="margin-top:12px"><button id="rGo" type="submit">Tạo tài khoản</button></div>
  </form>
  <div class="omsg" id="aMsg"></div>
  <details style="margin-top:10px"><summary>Địa chỉ máy chủ</summary>
    <div class="orow"><input id="aSrv" placeholder="ws://127.0.0.1:8787"><button class="sm" id="aSrvSet">Lưu</button></div>
    <div class="onote" id="aSrvSt"></div>
  </details>
  <div class="mrow" style="margin-top:10px"><button class="sec" id="aBack">Về menu</button></div>
</div></div>

<div id="onl" class="scr"><div class="panel onl wide">
  <div class="ohead"><img class="av" id="oAv" alt=""><div><b id="oName"></b><small id="oUser"></small></div><span class="coins">🍌 <span id="oCoins">0</span></span></div>
  <div class="otabs" id="oTabs"><button class="tab on" data-t="play">Chơi</button><button class="tab" data-t="fr">Bạn bè <span id="oFrN"></span></button><button class="tab" data-t="me">Hồ sơ</button></div>
  <div class="opane show" id="pPlay">
    <div class="col" style="max-width:420px;margin:0 auto">
      <button id="oQuick">Vào nhanh</button>
      <button class="sec" id="oCreate">Tạo phòng riêng</button>
      <div class="orow"><input id="oCode" maxlength="5" placeholder="Mã phòng"><button class="sm" id="oJoin">Vào phòng</button></div>
    </div>
    <div class="onote">Mỗi phòng tối đa 10 người, thiếu thì máy tự thêm khỉ bot. Máy chủ chạy luật chơi và tính chuối, nên chuối kiếm được ở đây được cộng vào tài khoản của bạn.</div>
  </div>
  <div class="opane" id="pFr">
    <div class="orow"><input id="fAdd" maxlength="16" placeholder="Tên đăng nhập của người muốn kết bạn"><button class="sm" id="fAddB">Kết bạn</button></div>
    <div class="olist" id="fList"></div>
    <div class="dm hide" id="dmBox"><div class="dmh"><b id="dmName"></b><button class="sm" id="dmX">Đóng</button></div><div class="log" id="dmLog"></div>
      <div class="orow"><input id="dmIn" maxlength="200" placeholder="Nhắn tin"><button class="sm" id="dmSend">Gửi</button></div></div>
  </div>
  <div class="opane" id="pMe">
    <div class="orow"><img class="av big" id="mAv" alt=""><div class="col" style="gap:6px"><button class="sm" id="mAvB">Đổi ảnh đại diện</button><button class="sm sec" id="mAvX">Xoá ảnh</button><input type="file" id="mAvF" accept="image/png,image/jpeg,image/webp" style="display:none"></div></div>
    <label>Tên hiển thị</label><div class="orow"><input id="mName" maxlength="20"><button class="sm" id="mNameB">Lưu tên</button></div>
    <label>Đổi mật khẩu</label><div class="orow"><input id="mOld" type="password" placeholder="Mật khẩu cũ" autocomplete="current-password"><input id="mNew" type="password" placeholder="Mật khẩu mới" autocomplete="new-password"><button class="sm" id="mPassB">Đổi</button></div>
    <label>Người bạn đã chặn</label><div class="olist" id="mBlocks"></div>
    <div class="mrow" style="margin-top:12px"><button class="red" id="mOut">Đăng xuất</button></div>
  </div>
  <div class="omsg" id="oMsg"></div>
  <div class="mrow" style="margin-top:10px"><button class="sec" id="oBack">Về menu</button></div>
</div></div>

<div id="room" class="scr"><div class="panel onl wide">
  <div class="ohead"><b>Phòng <span id="rCode"></span></b><small id="rInfo"></small><span class="ost" id="rPing"></span></div>
  <div class="rgrid">
    <div><div class="olist" id="rPl"></div></div>
    <div><div class="rmodes" id="rModes"></div><div class="rcount" id="rCount"></div>
      <div class="col" style="gap:6px"><button id="rStart">Bắt đầu</button>
      <div class="orow"><select id="rInvSel" style="flex:1"></select><button class="sm" id="rInv">Mời bạn</button></div></div></div>
  </div>
  <div class="omsg" id="rMsg"></div>
  <div class="mrow" style="margin-top:10px"><button class="red" id="rLeave">Rời phòng</button></div>
</div></div>

<div id="ochat"><div class="log" id="cLog"></div><div class="qk" id="cQuick"></div>
  <div class="in"><input id="cIn" maxlength="200" placeholder="Nhập tin nhắn, Enter để gửi"><button class="sm" id="cSend">Gửi</button></div>
  <div class="hint" id="cHint"></div></div>
<div id="ovoice"></div>
<div id="otoast"></div>
<div id="omodal"><div class="panel onl" id="omBody"></div></div>
`;

// ---------------- khởi động
export const Online = {
  init(api) {
    A = api;
    const st = document.createElement('style'); st.textContent = CSS; document.head.appendChild(st);
    const wrap = document.createElement('div'); wrap.innerHTML = HTML; while (wrap.firstChild) document.body.appendChild(wrap.firstChild);
    wire(); netEvents();
    setInterval(tickVoiceUI, 200);
    setInterval(() => { if (Net.ready) Net.ping(); const p = $('rPing'); if (p && Net.rtt) p.textContent = 'ping ' + Math.round(Net.rtt) + ' ms'; }, 3000);
    Net.loadUrl().then(u => { $('aSrv').value = u; });
  },
  get user() { return Net.user; },
  get inRoom() { return !!O.room; },
  // đang gõ chat hoặc mở bảng người chơi: không khoá chuột, không mở menu tạm dừng
  get busy() { return O.chatOpen || $('omodal').classList.contains('show'); },
  // mở từ menu chính
  open() {
    if (!Net.url) { Net.loadUrl().then(() => Online.open()); return; }
    if (!Net.ws) Net.connect();
    if (Net.user) showHub(); else showAcct();
  },
  // lưu cài đặt và đồ lên máy chủ (gộp nhiều lần đổi thành một lần gửi)
  saveSoon() {
    if (!Net.user) return;
    clearTimeout(O.saveT);
    O.saveT = setTimeout(() => { Net.req('save', { save: pickSave() }).catch(() => { }); }, 600);
  },
  // phím: trả về true nếu phần online đã dùng phím này
  key(e, down) {
    const code = e.code || '';
    const typing = e.target && /INPUT|TEXTAREA|SELECT/.test(e.target.tagName);
    if (typing) {
      if (down && e.target === $('cIn') && code === 'Escape') { closeChat(); return true; }
      return true;
    }
    if (!O.room) return false;
    const inGame = A.state() === 'play';
    if (code === 'KeyB') { if (down && !e.repeat) micStart(); else if (!down) micStop(); return inGame || A.state() !== 'pause'; }
    if (down && (code === 'KeyT' || code === 'Enter') && inGame) { e.preventDefault(); openChat(); return true; }
    return false;
  },
  playersModal: () => playersModal(),
  leaveRoom: () => leaveRoom(),
  backToRoom() { if (O.room) { A.setScreen('room'); renderRoom(); setChatMode(false); } else showHub(); },
  onGameStart() { setChatMode(true); },
  onGameEnd() { setChatMode(false); },
};

function pickSave() { const s = A.save, o = {}; for (const k of ['fur', 'skin', 'weap', 'hat', 'scarf', 'vol', 'mus', 'sens', 'inv', 'qual', 'fp', 'lang', 'mutes']) o[k] = s[k]; return o; }
const isAdult = () => Net.user && Net.user.group === 'adult';
const muted = id => (A.save.mutes || []).includes(id);
const blockedIds = () => new Set(O.blocks.map(b => b.id));
function msg(id, text, bad) { const e = $(id); if (!e) return; e.textContent = text || ''; e.classList.toggle('bad', !!bad); }
async function act(msgId, f) { msg(msgId, ''); try { const r = await f(); if (r && r.note) msg(msgId, r.note); return r; } catch (e) { msg(msgId, e.message, true); return null; } }

// ---------------- màn tài khoản
function showAcct() { A.setScreen('acct'); msg('aMsg', ''); const s = $('aSrvSt'); s.textContent = Net.ready ? 'Đã kết nối ' + Net.url : 'Đang kết nối ' + Net.url + '…'; }
function aTab(t) { $('aTabs').querySelectorAll('.tab').forEach(b => b.classList.toggle('on', b.dataset.a === t)); $('aLogin').style.display = t === 'login' ? '' : 'none'; $('aReg').style.display = t === 'reg' ? '' : 'none'; msg('aMsg', ''); }

// ---------------- màn chính online
function showHub() { A.setScreen('onl'); renderHub(); loadFriends(); }
function hubTab(t) {
  $('oTabs').querySelectorAll('.tab').forEach(b => b.classList.toggle('on', b.dataset.t === t));
  for (const [k, id] of [['play', 'pPlay'], ['fr', 'pFr'], ['me', 'pMe']]) $(id).classList.toggle('show', k === t);
  if (t === 'me') { loadBlocks(); $('mName').value = Net.user ? Net.user.display : ''; }
  msg('oMsg', '');
}
function avImg(img, id, v) { const u = Net.avatar(id, v); if (u) img.src = u; else img.removeAttribute('src'); }
function renderHub() {
  const u = Net.user; if (!u) return;
  $('oName').textContent = u.display; $('oUser').textContent = '@' + u.username + (u.group === 'adult' ? '' : ' · tài khoản dưới 18 tuổi');
  $('oCoins').textContent = u.coins; avImg($('oAv'), u.id, u.av); avImg($('mAv'), u.id, u.av);
  const n = O.friends.filter(f => f.state === 'in').length; $('oFrN').textContent = n ? '(' + n + ')' : '';
}
async function loadFriends() { try { const r = await Net.req('friends'); O.friends = r.list; renderFriends(); } catch (e) { } }
async function loadBlocks() { try { const r = await Net.req('blocks'); O.blocks = r.blocks; renderBlocks(); } catch (e) { } }
function renderFriends() {
  const L = $('fList'); L.innerHTML = '';
  const order = { in: 0, ok: 1, out: 2 };
  const list = O.friends.slice().sort((a, b) => order[a.state] - order[b.state] || (b.online - a.online));
  if (!list.length) L.appendChild(h('div', 'onote', 'Chưa có bạn bè. Nhập tên đăng nhập của bạn ấy ở trên để gửi lời mời.'));
  for (const f of list) {
    const r = h('div', 'orow2'); const d = h('i', 'dot2' + (f.online ? ' on' : '')); r.appendChild(d);
    const img = h('img', 'av'); avImg(img, f.id, f.av); r.appendChild(img);
    const nm = h('div', 'nm', f.name); nm.appendChild(h('small', null, f.state === 'in' ? 'muốn kết bạn với bạn' : f.state === 'out' ? 'đã gửi lời mời' : f.online ? (f.room ? 'đang trong phòng' : 'đang online') : 'offline')); r.appendChild(nm);
    if (f.state === 'in') r.appendChild(btn('Đồng ý', () => act('oMsg', async () => { const x = await Net.req('friend.accept', { id: f.id }); O.friends = x.list; renderFriends(); renderHub(); })));
    if (f.state === 'ok') {
      const unread = O.dms.get(f.id) && O.dms.get(f.id).unread;
      r.appendChild(btn(unread ? 'Nhắn tin •' : 'Nhắn tin', () => openDm(f)));
      if (O.room && f.online) r.appendChild(btn('Mời', () => act('oMsg', async () => { await Net.req('room.invite', { to: f.id }); return { note: 'Đã mời ' + f.name + '.' }; })));
    }
    r.appendChild(btn('…', () => personModal(f.id, f.name, { friend: f.state })));
    L.appendChild(r);
  }
  renderHub(); renderInvSel();
}
function renderBlocks() {
  const L = $('mBlocks'); L.innerHTML = '';
  if (!O.blocks.length) L.appendChild(h('div', 'onote', 'Bạn chưa chặn ai.'));
  for (const b of O.blocks) { const r = h('div', 'orow2'); r.appendChild(h('div', 'nm', b.display)); r.appendChild(btn('Bỏ chặn', () => act('oMsg', async () => { const x = await Net.req('unblock', { id: b.id }); O.blocks = x.blocks; renderBlocks(); }))); L.appendChild(r); }
}
// nhắn riêng với bạn bè
function openDm(f) {
  O.dmWith = f; $('dmBox').classList.remove('hide'); $('dmName').textContent = f.name;
  const d = O.dms.get(f.id); if (d) d.unread = false; renderDm(); renderFriends(); $('dmIn').focus();
}
function renderDm() {
  const f = O.dmWith; if (!f) return; const L = $('dmLog'); L.innerHTML = '';
  for (const m of (O.dms.get(f.id) || { list: [] }).list) { const l = h('div', 'line'); l.appendChild(h('b', null, (m.mine ? 'Bạn' : f.name) + ': ')); l.appendChild(document.createTextNode(m.text)); L.appendChild(l); }
  L.scrollTop = L.scrollHeight;
}
function dmPush(id, m) { let d = O.dms.get(id); if (!d) O.dms.set(id, d = { list: [], unread: false }); d.list.push(m); if (d.list.length > 60) d.list.shift(); }
async function sendDm() {
  const f = O.dmWith, t = $('dmIn').value.trim(); if (!f || !t) return;
  const r = await act('oMsg', () => Net.req('dm', { to: f.id, text: t }));
  if (r) { dmPush(f.id, { mine: true, text: t }); $('dmIn').value = ''; renderDm(); }
}

// ---------------- phòng chờ
async function joinRoom(kind, code) {
  const r = await act('oMsg', () => kind === 'quick' ? Net.req('room.quick') : kind === 'create' ? Net.req('room.create') : Net.req('room.join', { code }));
  if (r) { O.chat = []; renderChat(); }
}
async function leaveRoom() {
  micStop();
  try { await Net.req('room.leave'); } catch (e) { }
  O.room = null; setChatMode(false); $('ochat').classList.remove('show');
  if (A.inOnlineGame()) A.toMenu();
  showHub();
}
function renderRoom() {
  const R = O.room; if (!R) return;
  $('rCode').textContent = R.code; $('rInfo').textContent = (R.priv ? 'Phòng riêng · ' : 'Phòng công khai · ') + R.players.length + '/' + R.max + ' người' + (R.state === 'play' ? ' · ván đang diễn ra, đợi ván sau' : '');
  const L = $('rPl'); L.innerHTML = '';
  const meId = Net.user && Net.user.id, sp = speakingSet();
  for (const p of R.players) {
    const r = h('div', 'orow2' + (p.id === meId ? ' me' : ''));
    const img = h('img', 'av'); avImg(img, p.id, p.av); r.appendChild(img);
    const nm = h('div', 'nm', p.name + (p.id === R.host ? ' 👑' : '')); nm.appendChild(h('small', sp.has(p.id) ? 'spk' : null, (p.vote ? 'Chọn: ' + MODES[p.vote].name : 'đang chọn…') + (sp.has(p.id) ? ' · đang nói' : '') + (muted(p.id) ? ' · đã tắt tiếng' : ''))); r.appendChild(nm);
    if (p.id !== meId) { r.appendChild(btn(muted(p.id) ? 'Bật tiếng' : 'Tắt tiếng', () => toggleMute(p.id))); r.appendChild(btn('…', () => personModal(p.id, p.name, {}))); }
    L.appendChild(r);
  }
  const me = R.players.find(p => p.id === meId), M = $('rModes'); M.innerHTML = '';
  for (const k of MODE_IDS) {
    const n = R.players.filter(p => p.vote === k).length;
    const b = h('button', 'opt' + (me && me.vote === k ? ' on' : ''));
    b.appendChild(document.createTextNode(MODES[k].name + ' · ' + n + ' phiếu')); b.appendChild(h('small', null, MODES[k].desc));
    b.addEventListener('click', () => { if (R.state === 'lobby') act('rMsg', () => Net.req('room.vote', { mode: k })); });
    M.appendChild(b);
  }
  $('rCount').textContent = R.state === 'play' ? 'Ván đang chơi' : R.count != null ? 'Bắt đầu sau ' + R.count + ' giây' : R.priv ? (R.host === meId ? 'Bấm Bắt đầu khi đủ người' : 'Đợi chủ phòng bắt đầu') : '';
  $('rStart').style.display = R.state === 'lobby' && (!R.priv || R.host === meId) ? '' : 'none';
  renderInvSel();
}
function renderInvSel() {
  const s = $('rInvSel'); if (!s) return; s.innerHTML = '';
  const fr = O.friends.filter(f => f.state === 'ok' && f.online);
  for (const f of fr) { const o = h('option', null, f.name); o.value = f.id; s.appendChild(o); }
  if (!fr.length) { const o = h('option', null, 'Chưa có bạn bè online'); o.value = ''; s.appendChild(o); }
}

// ---------------- chat trong phòng (ở phòng chờ và trong ván)
function setChatMode(game) {
  const c = $('ochat'); c.classList.toggle('show', !!O.room); c.classList.toggle('game', !!game); c.classList.remove('open'); O.chatOpen = false;
  const adult = isAdult();
  $('cIn').style.display = adult ? '' : 'none'; $('cSend').style.display = adult ? '' : 'none';
  $('cHint').textContent = (game ? 'T: chat' : '') + (adult ? (game ? ' · ' : '') + 'giữ B: nói' : (game ? ' · ' : '') + 'tài khoản dưới 18 tuổi: chỉ câu chat nhanh, không voice');
}
function openChat() { const c = $('ochat'); c.classList.add('open'); O.chatOpen = true; A.unlock(); if (isAdult()) setTimeout(() => $('cIn').focus(), 0); }
function closeChat() { const c = $('ochat'); c.classList.remove('open'); O.chatOpen = false; $('cIn').blur(); if (A.state() === 'play') A.lock(); }
function chatLine(m) {
  if (m.from && (muted(m.from) || blockedIds().has(m.from))) return;
  O.chat.push(m); if (O.chat.length > 80) O.chat.shift(); renderChat();
}
function renderChat() {
  const L = $('cLog'); L.innerHTML = '';
  for (const m of O.chat.slice(-40)) {
    const l = h('div', 'line' + (m.sys ? ' sys' : '') + (m.ghost ? ' gh' : ''));
    if (m.sys) l.textContent = m.text;
    else { const b = h('b', null, (m.ghost ? '(đã ra khỏi ván) ' : '') + m.name + ': '); if (m.from !== (Net.user && Net.user.id)) b.addEventListener('click', () => personModal(m.from, m.name, {})); l.appendChild(b); l.appendChild(document.createTextNode(m.text)); }
    L.appendChild(l);
  }
  L.scrollTop = L.scrollHeight;
}
async function sendChat(quick) {
  try { await Net.req('chat', { quick }); } catch (e) { chatLine({ sys: true, text: e.message }); }
}

// ---------------- người chơi khác: kết bạn, tắt tiếng, chặn, báo cáo
function modal(build) { const m = $('omodal'), b = $('omBody'); b.innerHTML = ''; build(b); m.classList.add('show'); A.unlock(); }
function closeModal() { $('omodal').classList.remove('show'); }
function personModal(id, name, o) {
  modal(b => {
    b.appendChild(h('h2', null, name));
    const col = h('div', 'col'); col.style.gap = '8px'; b.appendChild(col);
    const fr = O.friends.find(f => f.id === id);
    if (!fr) col.appendChild(btn('Kết bạn', () => act('omMsg', () => addFriendById(id, name)), ''));
    else if (fr.state === 'ok') col.appendChild(btn('Xoá bạn', () => act('omMsg', async () => { const x = await Net.req('friend.remove', { id }); O.friends = x.list; renderFriends(); return { note: 'Đã xoá khỏi danh sách bạn bè.' }; }), 'sec'));
    col.appendChild(btn(muted(id) ? 'Bật tiếng (chat và voice)' : 'Tắt tiếng (chat và voice)', () => { toggleMute(id); closeModal(); }, 'sec'));
    col.appendChild(btn('Chặn người này', () => act('omMsg', async () => { const x = await Net.req('block', { id }); O.blocks = x.blocks; O.friends = x.list; renderFriends(); O.chat = O.chat.filter(m => m.from !== id); renderChat(); closeModal(); }), 'red'));
    col.appendChild(btn('Báo cáo', () => reportModal(id, name), 'red'));
    col.appendChild(btn('Đóng', closeModal, 'sec'));
    b.appendChild(h('div', 'omsg', '')).id = 'omMsg';
  });
}
// kết bạn từ phòng: máy chủ tìm theo tên đăng nhập, nên ở đây gửi theo id
async function addFriendById(id, name) { const x = await Net.req('friend.add', { id }); O.friends = x.list; renderFriends(); return { note: x.note || 'Đã gửi lời mời tới ' + name + '.' }; }
function reportModal(id, name) {
  modal(b => {
    b.appendChild(h('h2', null, 'Báo cáo ' + name));
    const s = h('select'); s.style.width = '100%';
    for (const [v, t] of [['chat', 'Tin nhắn xúc phạm hoặc quấy rối'], ['voice', 'Nói xúc phạm qua voice'], ['name', 'Tên không phù hợp'], ['avatar', 'Ảnh đại diện không phù hợp'], ['cheat', 'Gian lận'], ['other', 'Lý do khác']]) { const o = h('option', null, t); o.value = v; s.appendChild(o); }
    b.appendChild(s);
    const n = h('textarea'); n.maxLength = 200; n.rows = 3; n.placeholder = 'Ghi chú thêm (không bắt buộc)'; n.style.width = '100%'; n.style.marginTop = '8px'; b.appendChild(n);
    b.appendChild(h('div', 'onote', 'Máy chủ lưu kèm vài tin nhắn gần đây giữa hai bạn để người quản lý xem lại.'));
    const r = h('div', 'mrow'); r.style.marginTop = '10px';
    r.appendChild(btn('Huỷ', closeModal, 'sec'));
    r.appendChild(btn('Gửi báo cáo', () => act('omMsg', async () => { const x = await Net.req('report', { id, reason: s.value, note: n.value }); setTimeout(closeModal, 1200); return x; }), 'red'));
    b.appendChild(r); b.appendChild(h('div', 'omsg', '')).id = 'omMsg';
  });
}
function toggleMute(id) {
  const m = A.save.mutes || (A.save.mutes = []);
  const i = m.indexOf(id); if (i >= 0) m.splice(i, 1); else { m.push(id); if (m.length > 200) m.shift(); }
  A.store(); renderRoom();
}
function playersModal() {
  modal(b => {
    b.appendChild(h('h2', null, 'Người chơi trong phòng'));
    const L = h('div', 'olist'); b.appendChild(L);
    const meId = Net.user && Net.user.id;
    for (const p of (O.room ? O.room.players : [])) {
      if (p.id === meId) continue;
      const r = h('div', 'orow2'); const img = h('img', 'av'); avImg(img, p.id, p.av); r.appendChild(img); r.appendChild(h('div', 'nm', p.name));
      r.appendChild(btn(muted(p.id) ? 'Bật tiếng' : 'Tắt tiếng', () => { toggleMute(p.id); playersModal(); }));
      r.appendChild(btn('…', () => personModal(p.id, p.name, {}))); L.appendChild(r);
    }
    if (!L.children.length) L.appendChild(h('div', 'onote', 'Chỉ có bạn và bot.'));
    const r = h('div', 'mrow'); r.style.marginTop = '10px'; r.appendChild(btn('Đóng', closeModal, 'sec')); b.appendChild(r);
  });
}

// ---------------- thông báo nhỏ góc màn hình
function toast(text, actions, sec = 7) {
  const t = h('div', 't', text);
  if (actions) { const r = h('div', 'orow'); for (const [l, f] of actions) r.appendChild(btn(l, () => { t.remove(); f(); })); t.appendChild(r); }
  $('otoast').appendChild(t); setTimeout(() => t.remove(), sec * 1000);
}

// ---------------- voice: giữ B để nói. Âm thanh 8 kHz μ-law, gói 40 ms, máy chủ chuyển cho người ở gần.
const VC = { ctx: null, stream: null, proc: null, on: false, buf: new Uint8Array(320), n: 0, ph: 0, sum: 0, cnt: 0, players: new Map(), speak: new Map() };
function vctx() { if (!VC.ctx) VC.ctx = new (window.AudioContext || window.webkitAudioContext)(); if (VC.ctx.state === 'suspended') VC.ctx.resume(); return VC.ctx; }
async function micStart() {
  if (!O.room) return;
  if (!isAdult()) { toast('Tài khoản dưới 18 tuổi không dùng được voice.'); return; }
  if (VC.on) return;
  VC.on = true;
  if (!VC.stream) {
    try { VC.stream = await navigator.mediaDevices.getUserMedia({ audio: { echoCancellation: true, noiseSuppression: true, autoGainControl: true } }); }
    catch (e) { VC.on = false; toast('Không mở được micro. Hãy cho phép game dùng micro rồi thử lại.'); return; }
    const ctx = vctx(), src = ctx.createMediaStreamSource(VC.stream);
    VC.proc = ctx.createScriptProcessor(2048, 1, 1); VC.proc.onaudioprocess = onMic;
    const z = ctx.createGain(); z.gain.value = 0; src.connect(VC.proc); VC.proc.connect(z); z.connect(ctx.destination);
  }
  for (const t of VC.stream.getAudioTracks()) t.enabled = true;
}
function micStop() { VC.on = false; VC.n = 0; if (VC.stream) for (const t of VC.stream.getAudioTracks()) t.enabled = false; }
function onMic(e) {
  if (!VC.on) return;
  const d = e.inputBuffer.getChannelData(0), r = VC.ctx.sampleRate / 8000;
  // lọc trung bình rồi giảm mẫu xuống 8 kHz
  for (let i = 0; i < d.length; i++) {
    VC.sum += d[i]; VC.cnt++; VC.ph += 1;
    if (VC.ph >= r) {
      VC.ph -= r; VC.buf[VC.n++] = lin2mu(VC.sum / VC.cnt * 1.6); VC.sum = 0; VC.cnt = 0;
      if (VC.n === 320) { const out = new Uint8Array(321); out[0] = 1; out.set(VC.buf, 1); Net.sendBin(out); VC.n = 0; }
    }
  }
}
function lin2mu(x) {
  let s = Math.round(Math.max(-1, Math.min(1, x)) * 32635); const sign = s < 0 ? 0x80 : 0; if (s < 0) s = -s; s += 0x84;
  let exp = 7; for (let m = 0x4000; (s & m) === 0 && exp > 0; m >>= 1) exp--;
  return ~(sign | (exp << 4) | ((s >> (exp + 3)) & 0x0f)) & 0xff;
}
const MU = new Float32Array(256);
for (let u = 0; u < 256; u++) { const v = ~u & 0xff, sign = v & 0x80, exp = (v >> 4) & 7, man = v & 0x0f; const s = (((man << 3) + 0x84) << exp) - 0x84; MU[u] = (sign ? -s : s) / 32768; }
function onVoice(buf) {
  if (!O.room || !(buf instanceof ArrayBuffer) || buf.byteLength < 6) return;
  const dv = new DataView(buf); if (dv.getUint8(0) !== 1) return;
  const uid = dv.getUint32(1, true); if (muted(uid) || blockedIds().has(uid)) return;
  const u8 = new Uint8Array(buf, 5), ctx = vctx(), ab = ctx.createBuffer(1, u8.length, 8000), ch = ab.getChannelData(0);
  for (let i = 0; i < u8.length; i++) ch[i] = MU[u8[i]];
  let p = VC.players.get(uid);
  if (!p) { p = { g: ctx.createGain(), t: 0 }; p.g.connect(ctx.destination); VC.players.set(uid, p); }
  p.g.gain.value = (A.save.vol ?? 0.8) * voiceGain(uid);
  const s = ctx.createBufferSource(); s.buffer = ab; s.connect(p.g);
  const now = ctx.currentTime; if (p.t < now + 0.02 || p.t > now + 0.6) p.t = now + 0.08;
  s.start(p.t); p.t += ab.duration; VC.speak.set(uid, performance.now());
}
// trong ván: càng xa càng nhỏ (máy chủ đã bỏ người ở xa quá 35 m)
function voiceGain(uid) {
  const G = A.getG(); if (!G || !G.online || !G.player) return 1;
  const c = G.chars.find(x => x.uid === uid); if (!c || !c.alive || c.escaped || !G.player.alive) return 1;
  const d = c.pos.distanceTo(G.player.pos); return Math.max(0.15, Math.min(1, 1.15 - d / 35));
}
function speakingSet() { const s = new Set(), t = performance.now(); for (const [id, at] of VC.speak) if (t - at < 400) s.add(id); return s; }
function tickVoiceUI() {
  const box = $('ovoice'); if (!box) return;
  const sp = speakingSet(), names = [];
  if (VC.on) names.push('🎙 Bạn đang nói');
  if (O.room) for (const p of O.room.players) if (sp.has(p.id)) names.push('🔊 ' + p.name);
  const key = names.join('|'); if (box.dataset.k !== key) { box.dataset.k = key; box.innerHTML = ''; for (const n of names) box.appendChild(h('div', null, n)); if (O.room && $('room').classList.contains('show')) renderRoom(); }
}

// ---------------- nối nút
function wire() {
  $('aTabs').addEventListener('click', e => { const b = e.target.closest('.tab'); if (b) aTab(b.dataset.a); });
  $('aLogin').addEventListener('submit', async e => {
    e.preventDefault(); if (!Net.ready) { msg('aMsg', 'Chưa kết nối được máy chủ.', true); return; }
    const r = await act('aMsg', () => Net.login($('lUser').value.trim().toLowerCase(), $('lPass').value));
    if (r) { $('lPass').value = ''; showHub(); }
  });
  $('aReg').addEventListener('submit', async e => {
    e.preventDefault(); if (!Net.ready) { msg('aMsg', 'Chưa kết nối được máy chủ.', true); return; }
    if ($('rPass').value !== $('rPass2').value) { msg('aMsg', 'Hai lần nhập mật khẩu không khớp.', true); return; }
    if (!$('rDob').value) { msg('aMsg', 'Hãy nhập ngày sinh.', true); return; }
    const r = await act('aMsg', () => Net.register({ username: $('rUser').value.trim().toLowerCase(), display: $('rName').value.trim(), password: $('rPass').value, dob: $('rDob').value, save: pickSave() }));
    if (r) { $('rPass').value = $('rPass2').value = ''; showHub(); }
  });
  $('aSrvSet').addEventListener('click', () => { Net.setUrl($('aSrv').value.trim()); $('aSrv').value = Net.url; Net.connect(); showAcct(); });
  $('aBack').addEventListener('click', () => A.toMenu());
  $('oTabs').addEventListener('click', e => { const b = e.target.closest('.tab'); if (b) hubTab(b.dataset.t); });
  $('oQuick').addEventListener('click', () => joinRoom('quick'));
  $('oCreate').addEventListener('click', () => joinRoom('create'));
  $('oJoin').addEventListener('click', () => { const c = $('oCode').value.trim(); if (c) joinRoom('join', c); });
  $('oBack').addEventListener('click', () => A.toMenu());
  $('fAddB').addEventListener('click', () => act('oMsg', async () => { const n = $('fAdd').value.trim().toLowerCase(); if (!n) return null; const x = await Net.req('friend.add', { username: n }); O.friends = x.list; renderFriends(); $('fAdd').value = ''; return x; }));
  $('dmX').addEventListener('click', () => { O.dmWith = null; $('dmBox').classList.add('hide'); });
  $('dmSend').addEventListener('click', sendDm);
  $('dmIn').addEventListener('keydown', e => { if (e.key === 'Enter') sendDm(); });
  $('mAvB').addEventListener('click', () => $('mAvF').click());
  $('mAvF').addEventListener('change', async e => { const f = e.target.files[0]; e.target.value = ''; if (!f) return; await act('oMsg', async () => { const blob = await shrink(f); await Net.uploadAvatar(blob); return { note: 'Đã đổi ảnh đại diện.' }; }); });
  $('mAvX').addEventListener('click', () => act('oMsg', async () => { await Net.clearAvatar(); return { note: 'Đã xoá ảnh đại diện.' }; }));
  $('mNameB').addEventListener('click', () => act('oMsg', async () => { const r = await Net.req('profile', { display: $('mName').value }); Net.user = r.user; renderHub(); return { note: 'Đã đổi tên.' }; }));
  $('mPassB').addEventListener('click', () => act('oMsg', async () => { const r = await Net.req('password', { oldPassword: $('mOld').value, newPassword: $('mNew').value }); Net.token = r.token; $('mOld').value = $('mNew').value = ''; return { note: 'Đã đổi mật khẩu. Các máy khác đã bị đăng xuất.' }; }));
  $('mOut').addEventListener('click', async () => { if (O.room) await leaveRoom(); await Net.logout(); showAcct(); });
  $('rStart').addEventListener('click', () => act('rMsg', () => Net.req('room.start')));
  $('rInv').addEventListener('click', () => { const id = +$('rInvSel').value; if (id) act('rMsg', async () => { await Net.req('room.invite', { to: id }); return { note: 'Đã gửi lời mời.' }; }); });
  $('rLeave').addEventListener('click', () => leaveRoom());
  for (let i = 0; i < QUICK.length; i++) $('cQuick').appendChild(btn(QUICK[i], () => { sendChat(i); if (A.state() === 'play') closeChat(); }));
  $('cSend').addEventListener('click', () => sendChatText());
  $('cIn').addEventListener('keydown', e => { if (e.key === 'Enter') { e.preventDefault(); sendChatText(); } });
  $('omodal').addEventListener('click', e => { if (e.target.id === 'omodal') closeModal(); });
}
async function sendChatText() {
  const t = $('cIn').value.trim(); $('cIn').value = '';
  if (t) { try { await Net.req('chat', { text: t }); } catch (e) { chatLine({ sys: true, text: e.message }); } }
  if (A.state() === 'play') closeChat();
}
// ảnh đại diện: cắt vuông giữa ảnh, thu về 128 px, nén webp (máy chủ nhận tối đa 256 KB)
async function shrink(file) {
  if (file.size > 12 * 1024 * 1024) throw new Error('Ảnh quá lớn.');
  const url = URL.createObjectURL(file);
  try {
    const img = await new Promise((ok, no) => { const i = new Image(); i.onload = () => ok(i); i.onerror = () => no(new Error('Không đọc được ảnh này.')); i.src = url; });
    const s = Math.min(img.width, img.height), c = document.createElement('canvas'); c.width = c.height = 128;
    c.getContext('2d').drawImage(img, (img.width - s) / 2, (img.height - s) / 2, s, s, 0, 0, 128, 128);
    return await new Promise((ok, no) => c.toBlob(b => b ? ok(b) : no(new Error('Không nén được ảnh.')), 'image/webp', 0.85));
  } finally { URL.revokeObjectURL(url); }
}

// ---------------- tin từ máy chủ
function netEvents() {
  Net.on('status', s => {
    const e = $('aSrvSt'); if (e) e.textContent = s.ok ? 'Đã kết nối ' + Net.url : s.connecting ? 'Đang kết nối ' + Net.url + '…' : (s.err || 'Mất kết nối') + ' (' + Net.url + ')';
    if (!s.ok && !s.connecting && $('onl').classList.contains('show')) msg('oMsg', 'Mất kết nối tới máy chủ, đang thử lại…', true);
  });
  Net.on('me', m => {
    if (m.save) A.applySave(m.save, m.user);
    if (m.user && Net.user) Net.user.coins = m.user.coins;
    A.refreshMenu(); renderHub();
    // mất mạng giữa chừng rồi vào lại: máy chủ đã giữ phòng, chỉ cần vào lại bằng mã cũ
    if (m.hello && m.user && O.room) { const code = O.room.code; Net.req('room.join', { code }).catch(() => { O.room = null; setChatMode(false); }); }
    if (m.hello && !m.user && ONLINE_SCR.some(id => $(id).classList.contains('show'))) showAcct();
  });
  Net.on('kicked', m => { O.room = null; setChatMode(false); toast(m.reason || 'Bạn đã bị ngắt kết nối.'); if (A.inOnlineGame()) A.toMenu(); });
  Net.on('room', m => {
    const first = !O.room; O.room = m;
    if (first) { setChatMode(false); }
    if (!A.inOnlineGame() && !$('end').classList.contains('show')) { A.setScreen('room'); }
    renderRoom();
  });
  Net.on('chat', m => chatLine(m));
  Net.on('init', m => { closeModal(); A.startOnline(m); setChatMode(true); });
  Net.on('s', m => A.onSnap(m));
  Net.on('end', m => { if (Net.user && m.coins != null) Net.user.coins = m.coins; A.onEnd(m); setChatMode(false); });
  Net.on('friends', m => { O.friends = m.list; renderFriends(); });
  Net.on('friendReq', m => { toast(m.name + ' muốn kết bạn với bạn.', [['Đồng ý', () => Net.req('friend.accept', { id: m.from }).then(x => { O.friends = x.list; renderFriends(); }).catch(() => { })]]); });
  Net.on('invite', m => { toast(m.name + ' mời bạn vào phòng ' + m.code + '.', [['Vào', () => joinRoom('join', m.code)]], 15); });
  Net.on('dm', m => {
    dmPush(m.from, { text: m.text });
    if (O.dmWith && O.dmWith.id === m.from && $('onl').classList.contains('show')) renderDm();
    else { O.dms.get(m.from).unread = true; toast(m.name + ': ' + m.text, null, 6); renderFriends(); }
  });
  Net.on('voice', onVoice);
}
