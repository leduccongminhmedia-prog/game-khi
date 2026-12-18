// Công cụ quản trị chạy trên máy chủ (không mở ra mạng). Dùng cùng DATA_DIR với máy chủ.
//   node server/admin.mjs reports            xem các báo cáo chưa xử lý
//   node server/admin.mjs done <mã báo cáo>   đánh dấu đã xử lý
//   node server/admin.mjs user <tên>          xem một tài khoản
//   node server/admin.mjs ban <tên> [lý do]   khoá tài khoản (đăng xuất mọi nơi, lần kết nối sau bị chặn)
//   node server/admin.mjs unban <tên>         mở khoá
//   node server/admin.mjs clear-avatar <tên>  xoá ảnh đại diện
//   node server/admin.mjs stats               số tài khoản, phiên, báo cáo
import path from 'node:path';
import { openDb } from './db.mjs';
import { ageOf, ageGroup } from '../src/net/proto.js';

const DATA_DIR = path.resolve(process.env.DATA_DIR || path.join(process.cwd(), 'data'));
const { db, q } = openDb(DATA_DIR);
const [cmd, arg, ...rest] = process.argv.slice(2);
const user = n => { const r = q.userByName.get(String(n || '').toLowerCase()); if (!r) { console.error('Không có tài khoản:', n); process.exit(1); } return r; };
const when = t => new Date(t).toISOString().replace('T', ' ').slice(0, 16);

switch (cmd) {
  case 'reports': {
    const rows = q.reportsOpen.all();
    if (!rows.length) console.log('Không có báo cáo mới.');
    for (const r of rows) console.log(`#${r.id} ${when(r.created)} ${r.reporter_name} báo ${r.target_name} (${r.target_display}): ${r.reason}${r.note ? ' – ' + r.note : ''}${r.context ? '\n    ' + r.context : ''}`);
    break;
  }
  case 'done': q.handleReport.run(+arg); console.log('Đã đánh dấu #' + arg); break;
  case 'user': {
    const r = user(arg), age = ageOf(r.dob);
    console.log({ id: r.id, username: r.username, display: r.display, age, group: ageGroup(age), banned: !!r.banned, reason: r.ban_reason, created: when(r.created) });
    break;
  }
  case 'ban': { const r = user(arg); q.ban.run(rest.join(' ') || 'vi phạm luật chơi', r.id); q.delSessionsOf.run(r.id); console.log('Đã khoá', r.username); break; }
  case 'unban': { const r = user(arg); q.unban.run(r.id); console.log('Đã mở khoá', r.username); break; }
  case 'clear-avatar': { const r = user(arg); q.clearAvatar.run(r.id); console.log('Đã xoá ảnh của', r.username); break; }
  case 'stats': {
    const one = s => db.prepare(s).get().n;
    console.log({ users: one('SELECT COUNT(*) n FROM users'), banned: one('SELECT COUNT(*) n FROM users WHERE banned = 1'), sessions: one('SELECT COUNT(*) n FROM sessions'), openReports: one('SELECT COUNT(*) n FROM reports WHERE handled = 0') });
    break;
  }
  default: console.log('Lệnh: reports | done <mã> | user <tên> | ban <tên> [lý do] | unban <tên> | clear-avatar <tên> | stats');
}
db.close();
