// Tính chuối nhận được cuối ván cho một người chơi. Dùng chung cho game offline và máy chủ online
// (online: chỉ máy chủ tính và cộng vào tài khoản, máy người chơi chỉ hiện kết quả máy chủ gửi về).
import { MONSTER_NAME } from './game.js';
import { mmss } from './util.js';

export function sideWon(G, p) { return !!(p && G.over && G.over.win === (p.kind === 'monster' ? 'monster' : 'monkey')); }

// role0: vai lúc đầu ván ('monkey' hoặc 'monster'). Hàm cộng chuối đang mang vào p.st.coins (như cũ).
export function computeReward(G, p, role0) {
  const won = sideWon(G, p), st = p.st;
  // chuối đang mang mà còn sống hoặc đã thoát thì vẫn giữ được
  const kept = p.alive && p.kind === 'monkey' && p.carry ? p.carry : 0;
  st.coins += kept; p.carry = 0;
  let earn = st.coins;
  const lines = [];
  if (role0 === 'monkey') {
    lines.push('Sống được: ' + mmss(st.alive));
    if (p.escaped) { earn += 15; lines.push('Chạy thoát ra ngoài: +15 🍌'); }
    else if (p.alive && p.kind === 'monkey') { earn += 10; lines.push('Sống sót đến cuối: +10 🍌'); }
    if (st.freed) { earn += st.freed * 2; lines.push('Giãy thoát khỏi ' + MONSTER_NAME + ': ' + st.freed + ' lần, +' + st.freed * 2 + ' 🍌'); }
    if (st.hits) { earn += st.hits; lines.push('Bắn trúng ' + MONSTER_NAME + ': ' + st.hits + ' lần, +' + st.hits + ' 🍌'); }
    const mk = G.chars.filter(c => c.kind === 'monkey' || c.infected);
    if (G.chars.some(c => !c.alive || c.infected) && mk.every(c => c === p || c.st.alive <= st.alive + 0.01)) { earn += 3; lines.push('SỐNG LÂU NHẤT! +3 🍌'); }
    if (st.tasks > 1) lines.push('Thời gian sửa trạm: ' + Math.round(st.tasks) + ' giây');
  }
  if (st.catches) { earn += st.catches * 3; lines.push('Bắt được khỉ: ' + st.catches + ' con, +' + st.catches * 3 + ' 🍌'); }
  if (won) { earn += 5; lines.push('Phe bạn thắng: +5 🍌'); }
  lines.unshift('Chuối giữ được trong ván: ' + st.coins + ' 🍌');
  lines.push('Tổng chuối nhận: ' + earn + ' 🍌');
  return { earn, lines, won };
}
