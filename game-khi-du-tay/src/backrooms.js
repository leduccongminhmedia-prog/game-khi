// Map "Hành lang vàng": mê cung phòng vàng kiểu Backrooms, tự sinh theo hạt giống.
// Bản rộng và thoáng: 10 x 10 phòng 12 m (120 m mỗi cạnh), nhiều chỗ bỏ hẳn tường, cửa rộng 5 m.
// Bốn sảnh lớn có tháp và cầu dầm trên cao để đu nhảy, bục và chồng thùng trong phòng để bật nhảy.
// Tường trong cao 4.2 m, dày 1 m (khỉ và quái leo lên và chạy trên đỉnh tường được), trần cao 10 m có đèn tuýp,
// tường bao cao tới trần nên không trèo ra ngoài được. Hai lối ra ở tường bao.
import * as THREE from 'three';
import { seeded } from './util.js';

const V = (x, y, z) => new THREE.Vector3(x, y, z);
export const BR = { N: 10, C: 12, H: 4.2, T: 1, CEIL: 10, OUTER: 1, P: 4.8 };

// tách hộp thành mặt bên và mặt trên (bỏ mặt đáy), gán UV và màu đỉnh giả bóng
export function boxParts(x, y, z, w, h, d) {
  const g = new THREE.BoxGeometry(w, h, d); g.translate(x, y + h / 2, z);
  const idx = g.index.array, side = [], top = [];
  for (const gr of g.groups) { if (gr.materialIndex === 3) continue; const arr = gr.materialIndex === 2 ? top : side; for (let i = gr.start; i < gr.start + gr.count; i++) arr.push(idx[i]); }
  const mk = arr => { const n = g.clone(); n.setIndex(arr); n.clearGroups(); return n.toNonIndexed(); };
  const s = mk(side), t = mk(top);
  g.dispose();
  return { side: s, top: t };
}
export function finish(geo, kind) {
  const p = geo.attributes.position, n = geo.attributes.normal, uv = geo.attributes.uv;
  const col = new Float32Array(p.count * 3);
  for (let i = 0; i < p.count; i++) {
    const x = p.getX(i), y = p.getY(i), z = p.getZ(i), ax = Math.abs(n.getX(i)), az = Math.abs(n.getZ(i));
    let c = 1;
    if (kind === 'side') {
      uv.setXY(i, (ax > az ? z : x) / 2.25, y / 2.25);
      const k = Math.min(1, Math.max(0, y / 3.4)); c = 0.62 + 0.38 * k * k * (3 - 2 * k);
    } else if (kind === 'paper') {
      // giấy dán tường của map Tầng 0: một ô hoa văn rộng 3.7 m, cao 3.48 m
      uv.setXY(i, (ax > az ? z : x) / 3.7, y / 3.48);
      const k = Math.min(1, Math.max(0, y / 4)); c = 0.7 + 0.3 * k * k * (3 - 2 * k);
    } else if (kind === 'top') { uv.setXY(i, x / 2, z / 2); c = 0.9; }
    else if (kind === 'floor') { uv.setXY(i, (x - BR.P / 2) / BR.P + 0.5, (z - BR.P / 2) / BR.P + 0.5); }
    else { uv.setXY(i, (ax > az ? z : x) / 1.2, y / 1.2); c = 0.8 + 0.2 * Math.min(1, y / 2); }
    col[i * 3] = col[i * 3 + 1] = col[i * 3 + 2] = c;
  }
  geo.setAttribute('color', new THREE.BufferAttribute(col, 3));
  return geo;
}

export function buildBackrooms(seed = 20261217) {
  const R = seeded(seed), ri = (a, b) => a + Math.floor(R() * (b - a + 1)), rf = (a, b) => a + R() * (b - a);
  const { N, C, H, T, CEIL } = BR, HALF = N * C / 2;
  const parts = {}, coll = [], deco = [];
  const markers = { monkey: [], monster: [], gun: [], coin: [], task: [], exit: [] };
  const add = (mat, g) => (parts[mat] = parts[mat] || []).push(g);
  // mat: vật liệu mặt bên; top: vật liệu mặt trên (null = như mặt bên)
  function box(x, y, z, w, h, d, mat = 'wallpaper', o = {}) {
    if (w <= 0.01 || d <= 0.01 || h <= 0.01) return;
    const { side, top } = boxParts(x, y, z, w, h, d);
    // va chạm: đủ 6 mặt (mặt đáy giúp lưới dẫn đường không đặt nút bên trong tường)
    if (o.collide !== false) { const b = new THREE.BoxGeometry(w, h, d).toNonIndexed(); b.translate(x, y + h / 2, z); const c = new THREE.BufferGeometry(); c.setAttribute('position', b.attributes.position); coll.push(c); }
    if (o.visual === false) return;
    const kind = mat === 'carpet' ? 'floor' : mat === 'cardboard' ? 'prop' : 'side';
    add(mat, finish(side, kind));
    if (o.noTop) return;
    const tm = o.top || (mat === 'carpet' ? 'carpet' : mat === 'cardboard' ? 'cardboard' : 'wallTop');
    add(tm, finish(top, tm === 'carpet' ? 'floor' : tm === 'cardboard' ? 'prop' : 'top'));
  }
  const cx = i => -HALF + C * (i + 0.5);

  // ô đặc biệt (tính theo kích thước lưới)
  const L = N - 1, MID = N >> 1;
  const startCell = [MID, MID];
  const mSpawnCell = [L, 0];
  const halls = [[1, 1], [L - 3, 1], [1, L - 3], [L - 3, L - 3]];
  const taskCells = [[0, 0], [L, L], [0, L], [L, MID - 1]];
  const gunCells = [[3, 0], [MID, 1], [0, MID - 1], [L, MID + 1], [MID - 1, L], [L - 1, L - 1], [3, 3], [L - 2, MID], [MID, L - 2], [1, MID - 1]];
  const loftCells = [[MID - 1, 1], [MID, L - 1]]; // gác đi bộ trên cao (bậc thang bằng thùng)

  // ---- sinh mê cung: cây khung DFS rồi mở thêm cạnh để có vòng chạy
  const id = (i, j) => j * N + i;
  const open = new Map(); // khoá cạnh "a-b" -> loại lối: 'door' | 'open'
  const ek = (a, b) => a < b ? a + '-' + b : b + '-' + a;
  const seen = new Uint8Array(N * N), stack = [id(...startCell)]; seen[id(...startCell)] = 1;
  while (stack.length) {
    const a = stack[stack.length - 1], i = a % N, j = (a / N) | 0;
    const nb = [[1, 0], [-1, 0], [0, 1], [0, -1]].map(([dx, dz]) => [i + dx, j + dz]).filter(([x, z]) => x >= 0 && z >= 0 && x < N && z < N && !seen[id(x, z)]);
    if (!nb.length) { stack.pop(); continue; }
    const [x, z] = nb[Math.floor(R() * nb.length)], b = id(x, z);
    seen[b] = 1; open.set(ek(a, b), 'door'); stack.push(b);
  }
  for (let j = 0; j < N; j++) for (let i = 0; i < N; i++) {
    if (i < N - 1 && !open.has(ek(id(i, j), id(i + 1, j))) && R() < 0.55) open.set(ek(id(i, j), id(i + 1, j)), 'door');
    if (j < N - 1 && !open.has(ek(id(i, j), id(i, j + 1))) && R() < 0.55) open.set(ek(id(i, j), id(i, j + 1)), 'door');
  }
  // thoáng hơn: nhiều chỗ bỏ hẳn tường, nhiều chỗ chỉ còn hai mẩu tường ở đầu
  for (const k of open.keys()) { const r = R(); if (r < 0.3) open.set(k, 'none'); else if (r < 0.62) open.set(k, 'open'); }
  // các sảnh lớn có hàng cột
  const inHall = (i, j) => halls.some(([a, b]) => i >= a && i <= a + 1 && j >= b && j <= b + 1);
  for (const [a, b] of halls) {
    open.set(ek(id(a, b), id(a + 1, b)), 'hall'); open.set(ek(id(a, b + 1), id(a + 1, b + 1)), 'hall');
    open.set(ek(id(a, b), id(a, b + 1)), 'hall'); open.set(ek(id(a + 1, b), id(a + 1, b + 1)), 'hall');
  }
  // giữa ô xuất phát của khỉ luôn thông thoáng bốn phía
  { const [s0, s1] = startCell; for (const [x, z] of [[s0 + 1, s1], [s0, s1 + 1], [s0 - 1, s1], [s0, s1 - 1]]) open.set(ek(id(s0, s1), id(x, z)), 'open'); }

  // ---- tường trong: chạy dọc cạnh ô, chừa lối cửa
  const GAP = 5;
  function edgeWall(x0, z0, x1, z1, kind) {
    // ở mép map không có cột: kéo tường sát vào tường bao, không để khe hở 0.5 m (khỉ bị kẹt, nhìn thấy hở)
    const horiz = z0 === z1, L = horiz ? x1 - x0 : z1 - z0, st = horiz ? x0 : z0;
    const a0 = st <= -HALF + 0.01 ? 0 : T / 2, a1 = st + L >= HALF - 0.01 ? L : L - T / 2;
    const seg = (s, e) => { if (e - s < 0.05) return; const m = (s + e) / 2; if (horiz) box(x0 + m, 0, z0, e - s, H, T); else box(x0, 0, z0 + m, T, H, e - s); };
    if (kind === 'hall' || kind === 'none') return;
    if (kind === 'open') { const w = 1.6; seg(a0, a0 + w); seg(a1 - w, a1); return; }
    if (kind === 'door') { const c = L / 2 + rf(-2.2, 2.2); seg(a0, c - GAP / 2); seg(c + GAP / 2, a1); return; }
    seg(a0, a1);
  }
  for (let j = 0; j < N; j++) for (let i = 0; i < N; i++) {
    const x = -HALF + C * i, z = -HALF + C * j;
    if (i < N - 1) edgeWall(x + C, z, x + C, z + C, open.get(ek(id(i, j), id(i + 1, j))));
    if (j < N - 1) edgeWall(x, z + C, x + C, z + C, open.get(ek(id(i, j), id(i, j + 1))));
  }
  // cột ở các giao điểm bên trong (bỏ nút nằm giữa sảnh)
  for (let j = 1; j < N; j++) for (let i = 1; i < N; i++) {
    if (halls.some(([a, b]) => i === a + 1 && j === b + 1)) { box(-HALF + C * i, 0, -HALF + C * j, 1.2, CEIL + 0.5, 1.2, 'wallpaper', { noTop: true }); continue; }
    box(-HALF + C * i, 0, -HALF + C * j, T, H, T);
  }
  // ---- tường bao cao tới trần, hai lối ra
  const O = BR.OUTER, W2 = HALF + O / 2, EH = 4.8, EW = 4.4;
  const exits = [{ side: 'n', i: L - 3 }, { side: 's', i: 3 }];
  for (const sd of ['n', 's', 'w', 'e']) {
    const ex = exits.find(e => e.side === sd), horiz = sd === 'n' || sd === 's';
    const fixed = sd === 'n' ? -W2 : sd === 's' ? W2 : sd === 'w' ? -W2 : W2;
    const len = 2 * HALF + 2 * O;
    const piece = (s, e, y, h) => { const m = (s + e) / 2; if (horiz) box(m, y, fixed, e - s, h, O, 'wallpaper', { noTop: true }); else box(fixed, y, m, O, h, e - s, 'wallpaper', { noTop: true }); };
    if (!ex) { piece(-len / 2, len / 2, 0, CEIL + 0.5); continue; }
    const c = cx(ex.i);
    piece(-len / 2, c - EW / 2, 0, CEIL + 0.5); piece(c + EW / 2, len / 2, 0, CEIL + 0.5); piece(c - EW / 2, c + EW / 2, EH, CEIL + 0.5 - EH);
    const out = sd === 'n' ? V(0, 0, -1) : V(0, 0, 1);
    markers.exit.push({ p: V(c, 0, fixed), out, w: EW });
    // phòng chờ bên ngoài cổng, sáng đèn
    const zz = fixed + out.z * (O / 2 + 3);
    box(c - EW / 2 - 0.5, 0, zz, 1, CEIL, 6, 'exitWall', { noTop: true }); box(c + EW / 2 + 0.5, 0, zz, 1, CEIL, 6, 'exitWall', { noTop: true });
    box(c, 0, fixed + out.z * (O / 2 + 6.5), EW + 2, CEIL, 1, 'exitWall', { noTop: true });
    deco.push({ type: 'exitLight', p: V(c, CEIL - 0.05, zz) });
  }
  // sàn trải thảm (cả phòng chờ ngoài cổng)
  box(0, -1, 0, 2 * HALF + 16, 1, 2 * HALF + 16, 'carpet');

  // ---- đồ trong phòng: vách ngăn thấp (leo lên được), cột, thùng các-tông
  const special = new Set([id(...startCell)]);
  special.add(id(...mSpawnCell)); for (const c of taskCells) special.add(id(...c));
  for (const c of loftCells) special.add(id(...c));
  // ô sát hai cổng ra để trống, không đồ đạc chắn lối
  for (const e of exits) special.add(e.side === 'n' ? id(e.i, 0) : id(e.i, L));
  // sảnh: mỗi ô có một tháp vuông (leo lên được), bốn tháp nối nhau bằng cầu dầm trên cao
  const hallTop = halls.map(() => rf(4.6, 5.6));
  for (let h = 0; h < halls.length; h++) {
    const [a, b] = halls[h], hT = hallTop[h], TW = 3;
    const xs = [cx(a), cx(a + 1)], zs = [cx(b), cx(b + 1)];
    for (const x of xs) for (const z of zs) {
      box(x, 0, z, TW, hT, TW, 'partition');
      // bậc thùng ở một góc để trèo dần lên
      const sx = x < xs[1] ? 1 : -1, sz = z < zs[1] ? 1 : -1;
      box(x + sx * 2.2, 0, z - sz * 0.6, 1.4, 1.2, 1.4, 'cardboard'); box(x + sx * 2.1, 1.2, z - sz * 0.6, 1.2, 1.1, 1.2, 'cardboard');
    }
    // cầu dầm: rộng 1 m, nối mép các tháp
    const bw = 1, bt = 0.3, gx = xs[1] - xs[0] - TW;
    for (const z of zs) box((xs[0] + xs[1]) / 2, hT - bt, z, gx, bt, bw, 'partition');
    for (const x of xs) box(x, hT - bt, (zs[0] + zs[1]) / 2, bw, bt, gx, 'partition');
  }
  // đồ trong một phòng: hoặc áp sát nhau, hoặc cách nhau ít nhất 0.9 m; khe hẹp ở giữa làm khỉ mắc kẹt
  let foot = [];
  const fits = (x, z, w, d) => foot.every(f => {
    const gx = Math.max(f.x0 - (x + w / 2), (x - w / 2) - f.x1), gz = Math.max(f.z0 - (z + d / 2), (z - d / 2) - f.z1);
    return Math.max(gx, gz) >= 0.9;
  });
  const prop = (x, y, z, w, h, d, mat, flush) => {
    if (!flush && y < 0.1 && !fits(x, z, w, d)) return false;
    box(x, y, z, w, h, d, mat); if (y < 0.1) foot.push({ x0: x - w / 2, x1: x + w / 2, z0: z - d / 2, z1: z + d / 2 }); return true;
  };
  for (let j = 0; j < N; j++) for (let i = 0; i < N; i++) {
    const x = cx(i), z = cx(j);
    if (inHall(i, j)) continue;
    if (special.has(id(i, j))) continue;
    foot = [];
    // chừa chỗ nhặt ná ở góc phòng có ná
    if (gunCells.some(([a, b]) => a === i && b === j)) foot.push({ x0: x - 3.4, x1: x - 1.4, z0: z + 1.4, z1: z + 3.4 });
    const r = R();
    if (r < 0.28) {
      // vách ngăn thấp dày 1 m, cao 2-2.4 m
      const n = ri(1, 2);
      for (let k = 0; k < n; k++) {
        const along = R() < 0.5, l = rf(2.4, 4), off = (k ? 1 : -1) * rf(1, 2.4) * (n > 1 ? 1 : 0);
        const h = rf(2, 2.4);
        if (along) prop(x + rf(-1, 1), 0, z + off, l, h, 1, 'partition'); else prop(x + off, 0, z + rf(-1, 1), 1, h, l, 'partition');
      }
    } else if (r < 0.55) {
      // chồng thùng: bậc thấp rồi bậc cao để khỉ trèo, thêm vài thùng rải để bật nhảy
      const bx = x + rf(-2, 2), bz = z + rf(-2, 2), s = rf(1.1, 1.5);
      const ok = prop(bx, 0, bz, s, 1.1, s, 'cardboard'), a = R() < 0.7, dx = rf(-0.15, 0.15), dz = rf(-0.15, 0.15);
      if (ok && a) box(bx + dx, 1.1, bz + dz, s * 0.8, 0.9, s * 0.8, 'cardboard');
      // bậc thấp áp sát chồng thùng
      const b = R() < 0.6, oz = rf(-0.3, 0.3); if (ok && b) prop(bx + s / 2 + 0.4, 0, bz + oz, 0.8, 0.8, 0.8, 'cardboard', true);
      const c = R() < 0.6, sx = rf(-3.5, 3.5), sz = rf(-3.5, 3.5); if (c) prop(x + sx, 0, z + sz, 1, 1, 1, 'cardboard');
    } else if (r < 0.75) {
      // bục vuông cao 2.6-3.2 m có bậc thùng, đứng trên đó nhảy sang đỉnh tường
      const bx = x + rf(-1.5, 1.5), bz = z + rf(-1.5, 1.5), h = rf(2.6, 3.2);
      const oz = rf(-0.6, 0.6);
      if (prop(bx, 0, bz, 2.6, h, 2.6, 'partition')) prop(bx - 1.95, 0, bz + oz, 1.3, 1.3, 1.3, 'cardboard', true);
    } else if (r < 0.85) {
      const px = rf(-2, 2), pz = rf(-2, 2);
      if (fits(x + px, z + pz, 1, 1)) box(x + px, 0, z + pz, 1, CEIL + 0.5, 1, 'wallpaper', { noTop: true });
    }
  }
  // ---- bục cao 3.5 m giữa phòng (đứng trên nhìn xuống), bậc thùng để trèo lên
  for (const [i, j] of loftCells) {
    const x = cx(i), z = cx(j);
    box(x, 0, z, 5, 3.5, 5, 'partition');
    box(x - 3.15, 0, z, 1.3, 1.2, 1.3, 'cardboard'); box(x - 3.05, 1.2, z, 1.1, 0.9, 1.1, 'cardboard');
  }
  // ---- điểm đánh dấu
  for (let k = 0; k < 10; k++) { const a = k / 10 * Math.PI * 2; markers.monkey.push(V(cx(startCell[0]) + Math.cos(a) * 2.6, 0.1, cx(startCell[1]) + Math.sin(a) * 2.6)); }
  markers.monster.push(V(cx(mSpawnCell[0]), 0.1, cx(mSpawnCell[1])));
  for (const [i, j] of taskCells) markers.task.push(V(cx(i) + 1.5, 0, cx(j) - 1.2));
  for (const [i, j] of gunCells) markers.gun.push(V(cx(i) - 2.4, 0, cx(j) + 2.4));
  for (const [i, j] of loftCells) markers.gun.push(V(cx(i), 3.55, cx(j)));
  // đèn tuýp trên trần: lưới 4.5 m, vài bóng chập chờn, vài chỗ tắt hẳn
  const panels = [];
  for (let z = -HALF + BR.P / 2; z < HALF; z += BR.P) for (let x = -HALF + BR.P / 2; x < HALF; x += BR.P) {
    const r = R(); panels.push({ x, z, s: r < 0.05 ? 'off' : r < 0.12 ? 'flick' : 'on' });
  }
  const ext = HALF + 8;
  return {
    parts, coll, markers, deco, panels, ceil: CEIL, look: 'backrooms', name: 'Hành lang vàng',
    climbMax: 6.2, play: new THREE.Box3(V(-ext, -1, -ext), V(ext, 14, ext)), bounds: new THREE.Box3(V(-ext, -1, -ext), V(ext, CEIL + 0.5, ext)),
  };
}
