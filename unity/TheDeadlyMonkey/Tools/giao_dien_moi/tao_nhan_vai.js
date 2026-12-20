// Bản 42: cắt bộ Nhận Vai + Quái Khỉ + Người Chơi thành ảnh không chữ (chữ do game vẽ theo ngôn ngữ, chế độ, phím).
// Chạy: node tao_nhan_vai.js <thư mục Nhan-Vai> <thư mục Quai-Khi> <thư mục Nguoi-Choi> <thư mục ra (StreamingAssets/ui/r42)>
// Ảnh ra ở 2x (mã dùng pixelsPerUnitMultiplier 2 cho ảnh cắt 9 mảnh).
const { chromium } = require('playwright'); const fs = require('fs'); const path = require('path');
const [nv, qk, nc, out] = process.argv.slice(2);
fs.mkdirSync(out, { recursive: true });
const defsOf = s => (s.match(/<defs>[\s\S]*?<\/defs>/) || [''])[0];
// bỏ ảnh nền, lớp tối, chữ, các bước nhiệm vụ và dòng gợi ý: chỉ giữ dải tiêu đề + khung
function bare(svg) {
  return svg.replace(/<clipPath[\s\S]*?<\/clipPath>/g, '').replace(/<image[^>]*\/>/g, '')
    .replace(/<rect x="0" y="0" width="1600" height="800"[^>]*\/>/g, '')
    .replace(/<text[\s\S]*?<\/text>/g, '')
    .replace(/<g id="step\d">[\s\S]*?(?=<g id="step\d">|<\/g><g id="hint">|<\/g><\/svg>)/g, '')
    .replace(/<g id="hint">[\s\S]*?<\/g>/g, '');
}
// lấy nhóm biểu tượng của từng bước (đổi màu nét / màu tô sang trắng để game tô lại)
function icons(svg) {
  const r = {};
  for (const id of ['step1', 'step2', 'step3']) {
    const i = svg.indexOf('<g id="' + id + '">'); if (i < 0) continue;
    const j = svg.indexOf('<text', i); r[id] = svg.slice(i + ('<g id="' + id + '">').length, j);
  }
  return r;
}
const white = s => s.replace(/#(ffcc55|ff6250|ff8071|7de3b2|93d6ff|fff1d9)/gi, '#ffffff');
(async () => {
  const b = await chromium.launch(); const p = await b.newPage({ viewport: { width: 1600, height: 800 }, deviceScaleFactor: 2 });
  async function shot(svg, name, clip) {
    await p.setViewportSize({ width: Math.ceil(clip.x + clip.width) + 2, height: Math.ceil(clip.y + clip.height) + 2 });
    await p.setContent('<html><body style="margin:0;background:transparent">' + svg + '</body></html>');
    await p.screenshot({ path: path.join(out, name), omitBackground: true, clip });
  }
  // một hình nhỏ: tự đo khung bao rồi chụp sát (thêm lề cho nét vẽ)
  async function snip(inner, defs, name, pad = 3) {
    const svg = '<svg xmlns="http://www.w3.org/2000/svg" width="1600" height="800" style="position:absolute;left:0;top:0">' + defs + '<g id="x">' + inner + '</g></svg>';
    await p.setViewportSize({ width: 1600, height: 800 });
    await p.setContent('<html><body style="margin:0;background:transparent">' + svg + '</body></html>');
    const bb = await p.evaluate(() => { const r = document.getElementById('x').getBBox(); return { x: r.x, y: r.y, w: r.width, h: r.height }; });
    const s2 = '<svg xmlns="http://www.w3.org/2000/svg" width="' + (bb.w + pad * 2) + '" height="' + (bb.h + pad * 2) + '" viewBox="' + (bb.x - pad) + ' ' + (bb.y - pad) + ' ' + (bb.w + pad * 2) + ' ' + (bb.h + pad * 2) + '">' + defs + inner + '</svg>';
    await shot(s2, name, { x: 0, y: 0, width: bb.w + pad * 2, height: bb.h + pad * 2 });
  }
  // --- màn nhận vai: khỉ (vàng) và quái (đỏ)
  const cub = fs.readFileSync(path.join(nv, 'Nhan-Vai.svg'), 'utf8'), mon = fs.readFileSync(path.join(qk, 'Quai-Khi.svg'), 'utf8');
  const cb = bare(cub), mb = bare(mon);
  const only = (s, keep) => s.replace(keep === 'role' ? /<g id="missions">[\s\S]*<\/svg>/ : /<g id="role">[\s\S]*?<\/g><g id="missions">/, keep === 'role' ? '</svg>' : '<g id="missions">');
  await shot(only(cb, 'role'), 'band_cub.png', { x: 156, y: 111, width: 1288, height: 318 });
  await shot(only(mb, 'role'), 'band_mon.png', { x: 96, y: 102, width: 1408, height: 326 });
  await shot(only(cb, 'frame'), 'frame_cub.png', { x: 212, y: 492, width: 1176, height: 164 });
  await shot(only(mb, 'frame'), 'frame_mon.png', { x: 206, y: 488, width: 1188, height: 168 });
  const dc = defsOf(cub);
  await shot('<svg xmlns="http://www.w3.org/2000/svg" width="840" height="55">' + dc + '<rect width="840" height="55" fill="url(#fade)"/></svg>', 'fade.png', { x: 0, y: 0, width: 840, height: 55 });
  const ic = icons(cub), im = icons(mon);
  const strip = g => g.replace(/^\s*<g transform="translate\([^)]*\)( scale\(([\d.]+)\))?">/, (m, a, k) => '<g transform="scale(' + (k || 1) + ')">');
  await snip(white(strip(ic.step1)), '', 'ic_tram.png'); await snip(white(strip(ic.step2)), '', 'ic_key.png'); await snip(white(strip(ic.step3)), '', 'ic_gate.png');
  const unwrap = g => g.replace(/^<g id="\w+">/, '').replace(/<\/g>\s*$/, '');
  await snip(white(strip(unwrap(im.step1))), '', 'ic_hunt.png'); await snip(white(strip(unwrap(im.step2))), '', 'ic_guard.png'); await snip(white(strip(unwrap(im.step3))), '', 'ic_pounce.png');
  // --- bảng người chơi
  for (const f of ['Gon-trong', 'Mo-trong']) fs.copyFileSync(path.join(nc, f + '.png'), path.join(out, f === 'Gon-trong' ? 'list_chip.png' : 'list_panel.png'));
  const ln = (d, w = 2.4) => '<path d="' + d + '" fill="none" stroke="#ffffff" stroke-width="' + w + '" stroke-linejoin="round" stroke-linecap="round"/>';
  await snip(ln('M2 12h8l4-8 6 15 4-7h9'), '', 'ic_pulse.png');
  await snip(ln('M244 30l7 7 7 -7', 2.5), '', 'ic_chev.png');
  await snip('<path d="M26 15l5-5h9l5 5v10l-5 5h-9l-5-5z" fill="#ffffff"/>', '', 'oct.png', 1);
  await snip('<path d="M26 15l5-5h9l5 5v10l-5 5h-9l-5-5z" fill="none" stroke="#ffffff" stroke-opacity=".35"/>', '', 'oct_ring.png', 1);
  const dn = defsOf(fs.readFileSync(path.join(nc, 'Mo.svg'), 'utf8'));
  await shot('<svg xmlns="http://www.w3.org/2000/svg" width="330" height="42">' + dn + '<rect x="1" y="1" width="328" height="40" rx="3" fill="url(#red)" stroke="#904339" stroke-width="1"/></svg>', 'row_me.png', { x: 0, y: 0, width: 330, height: 42 });
  await shot('<svg xmlns="http://www.w3.org/2000/svg" width="326" height="39"><rect width="326" height="39" rx="2" fill="#312d24"/></svg>', 'row.png', { x: 0, y: 0, width: 326, height: 39 });
  const ic24 = (f, name) => { const s = fs.readFileSync(path.join(nc, f + '.svg'), 'utf8'); const inner = s.replace(/^<svg[^>]*>/, '').replace(/<\/svg>\s*$/, ''); return snip('<g fill="none" stroke="#ffffff" stroke-width="1.9" stroke-linecap="round" stroke-linejoin="round">' + inner.replace(/currentColor/g, '#ffffff') + '</g>', '', name, 2); };
  // biểu tượng 24 ô: phóng 4 lần cho nét nhỏ không vỡ
  await p.setViewportSize({ width: 1600, height: 800 });
  for (const [f, n] of [['users', 'ic_users.png'], ['claw', 'ic_claw.png'], ['lock', 'ic_lock.png'], ['door', 'ic_door.png']]) {
    const s = fs.readFileSync(path.join(nc, f + '.svg'), 'utf8').replace(/currentColor/g, '#ffffff').replace('<svg ', '<svg width="96" height="96" ');
    await shot(s, n, { x: 0, y: 0, width: 96, height: 96 });
  }
  await b.close();
})();
