// Bản 40: đổi biểu tượng SVG trắng của bộ Phòng chờ (Phong-Cho/icon) sang PNG 96x96 nền trong suốt.
// Chạy: node svg_sang_png.js <thư mục icon> <thư mục ra>
const { chromium } = require('playwright'); const fs = require('fs'); const path = require('path');
(async () => {
  const [src, out] = process.argv.slice(2); const b = await chromium.launch(); const p = await b.newPage({ viewport: { width: 96, height: 96 } });
  for (const f of fs.readdirSync(src).filter(x => x.endsWith('.svg'))) {
    const svg = fs.readFileSync(path.join(src, f), 'utf8').replace('<svg ', '<svg width="96" height="96" style="color:#fff" ');
    await p.setContent('<html><body style="margin:0;background:transparent">' + svg + '</body></html>');
    await p.screenshot({ path: path.join(out, 'ic_' + f.replace('.svg', '.png')), omitBackground: true, clip: { x: 0, y: 0, width: 96, height: 96 } });
  }
  await b.close();
})();
