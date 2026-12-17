// Map "Tầng 0": dựng từ mô hình Backrooms Level 0 của bạn (phòng 96 x 72 m, tường cao 11.6 m).
// Để rộng bằng map cũ, ghép hai bản: bản A giữ nguyên, bản B quay 180 độ, nối nhau bằng một vách có 4 cửa rộng.
// Toàn map 98 x 148 m (khoảng 14.500 m², map cũ khoảng 14.400 m²). Hai lối ra ở hai đầu.
// Phần nhìn của phòng lấy thẳng từ mô hình (ánh sáng đã vẽ sẵn); va chạm là các hộp theo khung bao của từng vách.
// Thêm bục, gác cao và chồng thùng ở chỗ trống để khỉ nhảy nhót, vì tường của mô hình cao tới trần.
import * as THREE from 'three';
import { boxParts, finish } from './backrooms.js';

const V = (x = 0, y = 0, z = 0) => new THREE.Vector3(x, y, z);
export const L0 = { W: 96, D: 72, H: 11.6, OFF: 37, T: 1, WALL: 5.5, CEIL: 14.5 };
// Vách trong cắt xuống còn WALL (5,5 m) để leo lên đứng trên đỉnh; trần (đèn của mô hình) nâng lên CEIL (14,5 m)
// vách trong của mô hình (x0, z0, x1, z1), toạ độ của bản gốc
export const L0_WALLS = [
  [-48, 19.8, -35, 21], [-24, 18.5, -22.8, 36], [-12, 22.8, -1, 24], [-4, 13.5, -1.3, 22.8], [10, 21, 11.3, 36],
  [24, 22.75, 36, 24], [34.75, 13.5, 36, 22.75], [-36, 7.7, -22, 9], [-36, -7.5, -34.65, 7.7], [-23, 0.3, -22, 7.7],
  [-11, 0.9, -7.4, 4.5], [6, -0.3, 9.6, 3.3], [19.5, -1.5, 22.5, 12], [22.5, -1.5, 35.5, 1.5], [-48, -19.4, -33, -18],
  [-22.5, -14.25, -19.75, -11.5], [-21.1, -25, -19.75, -14.25], [-9.5, -13.5, 6, -11.5], [-9.5, -24, -7.5, -13.5],
  [15.75, -24, 18.75, -11.5], [18.75, -13, 24, -11.5], [35.25, -14.25, 48, -13], [35.25, -26, 36.5, -14.25],
  [-35.5, -36, -34, -29.5], [2, -36, 3.25, -25],
];
// hai bản ghép: bản A dời về phía bắc, bản B quay 180 độ dời về phía nam
export const L0_COPIES = [{ x: 0, z: -L0.OFF, rot: 0 }, { x: 0, z: L0.OFF, rot: Math.PI }];
const toWorld = (cp, x, z) => cp.rot ? [cp.x - x, cp.z - z] : [cp.x + x, cp.z + z];

// đồ thêm vào chỗ trống (toạ độ bản gốc, đặt ở cả hai bản)
// pod: bục cao có bậc thùng; loft: gác vuông 5 m cao 3.5 m; stack: chồng thùng; tower: tháp cao 5 m có bậc
const PROPS = [
  ['pod', -27, -5, 2.8], ['stack', 14, -6], ['pod', -8, 30, 3.0], ['stack', 3, 31], ['loft', 22, 30],
  ['stack', -42, -27], ['pod', -28, -28, 2.7], ['stack', 9, -30], ['pod', 42, 5, 3.1], ['loft', 27, -20],
  ['stack', -30, 14], ['stack', -42, 8], ['tower', -14, -30], ['stack', 42, 30], ['pod', -42, -6, 2.9],
];
const SPAWN = [-0.7, 2.2]; // giữa sảnh hai cột
const TASKS = [[-44, 30], [44, -32]];
const GUNS = [[-30, -32], [31, 5], [-16, 12], [14, 16], [40, -20]];

export function buildLevel0() {
  const { T } = L0, HX = L0.W / 2, HZ = L0.OFF * 2, CEIL = L0.CEIL, WH = L0.WALL;
  const parts = {}, fallback = {}, coll = [], deco = [], ceilRects = [];
  const markers = { monkey: [], monster: [], gun: [], coin: [], task: [], exit: [] };
  const add = (bag, mat, g) => (bag[mat] = bag[mat] || []).push(g);
  function box(x, y, z, w, h, d, mat = 'l0paper', o = {}) {
    if (w <= 0.01 || d <= 0.01 || h <= 0.01) return;
    if (o.collide !== false) { const b = new THREE.BoxGeometry(w, h, d).toNonIndexed(); b.translate(x, y + h / 2, z); const c = new THREE.BufferGeometry(); c.setAttribute('position', b.attributes.position); coll.push(c); }
    if (o.visual === false) return;
    const bag = o.bag || parts;
    const { side, top } = boxParts(x, y, z, w, h, d);
    const kind = mat === 'carpet' ? 'floor' : mat === 'cardboard' ? 'prop' : mat === 'l0paper' ? 'paper' : mat === 'l0base' ? 'prop' : 'side';
    add(bag, mat, finish(side, kind));
    if (o.noTop) { top.dispose(); return; }
    const tm = o.top || (mat === 'carpet' ? 'carpet' : mat === 'cardboard' ? 'cardboard' : 'wallTop');
    add(bag, tm, finish(top, tm === 'carpet' ? 'floor' : tm === 'cardboard' ? 'prop' : 'top'));
  }
  // tường giấy dán của mình, có nẹp chân tường màu nâu như trong mô hình
  const wall = (x, z, w, d, y = 0, h = CEIL) => {
    box(x, y, z, w, h, d, 'l0paper', { noTop: true });
    if (y < 0.01) box(x, 0, z, w + 0.06, 0.16, d + 0.06, 'l0base', { collide: false, noTop: true });
  };

  // ---- vách trong của mô hình: chỉ va chạm (phần nhìn lấy từ mô hình, có bản dự phòng nếu không tải được)
  const solids = [];
  for (const cp of L0_COPIES) for (const [x0, z0, x1, z1] of L0_WALLS) {
    const [ax, az] = toWorld(cp, x0, z0), [bx, bz] = toWorld(cp, x1, z1);
    const mx = Math.min(ax, bx), Mx = Math.max(ax, bx), mz = Math.min(az, bz), Mz = Math.max(az, bz);
    box((mx + Mx) / 2, 0, (mz + Mz) / 2, Mx - mx, WH, Mz - mz, 'l0paper', { bag: fallback, noTop: true });
    // mặt trên của vách (mô hình bị cắt ngang ở độ cao này): đứng được
    box((mx + Mx) / 2, WH - 0.04, (mz + Mz) / 2, Mx - mx + 0.04, 0.04, Mz - mz + 0.04, 'l0base', { collide: false, top: 'wallTop' });
    solids.push([mx, mz, Mx, Mz]);
  }
  // ---- tường bao (thay vỏ ngoài của mô hình): cao tới trần, hai lối ra ở hai đầu
  const EH = 4.8, EW = 4.4, O = T;
  const exits = [{ side: 'n', x: 20 }, { side: 's', x: -20 }];
  wall(-HX - O / 2, 0, O, 2 * HZ + 2 * O); wall(HX + O / 2, 0, O, 2 * HZ + 2 * O);
  for (const ex of exits) {
    const sg = ex.side === 'n' ? -1 : 1, fz = sg * (HZ + O / 2), c = ex.x;
    const seg = (a, b, y = 0, h = CEIL) => wall((a + b) / 2, fz, b - a, O, y, h);
    seg(-HX, c - EW / 2); seg(c + EW / 2, HX); seg(c - EW / 2, c + EW / 2, EH, CEIL - EH);
    const out = V(0, 0, sg);
    markers.exit.push({ p: V(c, 0, fz), out, w: EW });
    // phòng chờ bên ngoài cổng, sáng đèn trắng
    const zz = fz + sg * (O / 2 + 3);
    box(c - EW / 2 - 0.5, 0, zz, 1, CEIL, 6, 'exitWall', { noTop: true }); box(c + EW / 2 + 0.5, 0, zz, 1, CEIL, 6, 'exitWall', { noTop: true });
    box(c, 0, fz + sg * (O / 2 + 6.5), EW + 2, CEIL, 1, 'exitWall', { noTop: true });
    box(c, -1, zz, EW + 2, 1, 7, 'carpet', { collide: false });
    deco.push({ type: 'exitLight', p: V(c, CEIL - 0.05, zz) });
    ceilRects.push([c - EW / 2 - 1, zz - 3.5, c + EW / 2 + 1, zz + 3.5, CEIL]);
  }
  // ---- vách giữa hai bản: dày 2 m, cao bằng vách trong (đứng được trên đỉnh), 4 cửa rộng 7 m
  const DOORS = [-38, -17, 3, 30], DW = 7;
  const mid = (x, w) => { wall(x, 0, w, 2, 0, WH); box(x, WH - 0.04, 0, w + 0.04, 0.04, 2.04, 'l0base', { collide: false, top: 'wallTop' }); };
  let s = -HX;
  for (const d of DOORS) { mid((s + d - DW / 2) / 2, d - DW / 2 - s); s = d + DW / 2; }
  mid((s + HX) / 2, HX - s);
  // dải thảm và trần ở chỗ nối hai bản (mô hình chỉ phủ phần trong của mỗi bản)
  box(0, -1, 0, 2 * HX, 1, 2, 'carpet', { collide: false });
  ceilRects.push([-HX, -1, HX, 1, CEIL]);
  // trần: chỉ va chạm (không cho trèo ra ngoài qua mép tường bao)
  box(0, CEIL, 0, 2 * HX + 2 * O, 0.5, 2 * HZ + 2 * O, 'carpet', { visual: false });
  // sàn: va chạm cho cả map; bản dự phòng có thảm nhìn thấy
  box(0, -1, 0, 2 * HX + 2 * O, 1, 2 * HZ + 2 * O, 'carpet', { visual: false });
  box(0, -1, 0, 2 * HX, 1, 2 * HZ, 'carpet', { collide: false, bag: fallback });

  // ---- đồ thêm: luôn cách vách ít nhất 1 m (khe hẹp làm khỉ mắc kẹt)
  const clear = (x, z, w, d, gap = 1) => solids.every(([a, b, c, e]) => Math.max(a - (x + w / 2), (x - w / 2) - c, b - (z + d / 2), (z - d / 2) - e) >= gap)
    && Math.abs(x) + w / 2 <= HX - gap && Math.abs(z) + d / 2 <= HZ - gap && Math.abs(z) - d / 2 >= 1 + gap;
  const put = (x, y, z, w, h, d, mat) => { box(x, y, z, w, h, d, mat); if (y < 0.1) solids.push([x - w / 2, z - d / 2, x + w / 2, z + d / 2]); };
  const skipped = [];
  for (const cp of L0_COPIES) for (const [type, lx, lz, hh] of PROPS) {
    const [x, z] = toWorld(cp, lx, lz), sg = cp.rot ? -1 : 1; // bậc thùng luôn nằm phía tây của bản gốc
    if (type === 'pod') {
      if (!clear(x - sg * 0.65, z, 4.0, 2.6)) { skipped.push(type + '@' + lx + ',' + lz); continue; }
      put(x, 0, z, 2.6, hh, 2.6, 'partition'); put(x - sg * 1.95, 0, z, 1.3, 1.3, 1.3, 'cardboard');
    } else if (type === 'loft') {
      if (!clear(x - sg * 0.6, z, 6.2, 5)) { skipped.push(type + '@' + lx + ',' + lz); continue; }
      put(x, 0, z, 5, 3.5, 5, 'partition');
      put(x - sg * 3.15, 0, z, 1.3, 1.2, 1.3, 'cardboard'); box(x - sg * 3.05, 1.2, z, 1.1, 0.9, 1.1, 'cardboard');
      markers.gun.push(V(x, 3.55, z));
    } else if (type === 'tower') {
      if (!clear(x - sg * 0.7, z, 4.4, 3)) { skipped.push(type + '@' + lx + ',' + lz); continue; }
      put(x, 0, z, 3, 5.2, 3, 'partition');
      put(x - sg * 2.2, 0, z, 1.4, 1.6, 1.4, 'cardboard'); box(x - sg * 2.1, 1.6, z, 1.2, 1.4, 1.2, 'cardboard');
    } else {
      if (!clear(x + sg * 0.4, z, 3.0, 1.6)) { skipped.push(type + '@' + lx + ',' + lz); continue; }
      put(x, 0, z, 1.4, 1.1, 1.4, 'cardboard'); box(x + 0.08, 1.1, z - 0.06, 1.1, 0.9, 1.1, 'cardboard');
      put(x + sg * 1.1, 0, z, 0.8, 0.8, 0.8, 'cardboard');
    }
  }
  // ---- điểm đánh dấu
  const [sx, sz] = toWorld(L0_COPIES[0], ...SPAWN);
  for (let k = 0; k < 10; k++) { const a = k / 10 * Math.PI * 2; markers.monkey.push(V(sx + Math.cos(a) * 2.6, 0.1, sz + Math.sin(a) * 2.6)); }
  const [mx, mz] = toWorld(L0_COPIES[1], ...SPAWN); markers.monster.push(V(mx, 0.1, mz));
  for (const cp of L0_COPIES) for (const [x, z] of TASKS) { const [wx, wz] = toWorld(cp, x, z); markers.task.push(V(wx, 0, wz)); }
  for (const cp of L0_COPIES) for (const [x, z] of GUNS) { const [wx, wz] = toWorld(cp, x, z); markers.gun.push(V(wx, 0, wz)); }

  const ext = HZ + 8, exX = HX + 8;
  return {
    parts, fallback, coll, markers, deco, panels: [], ceilRects, ceil: CEIL, look: 'backrooms', name: 'Tầng 0', l0: { copies: L0_COPIES, skipped, wall: WH },
    climbMax: 8, play: new THREE.Box3(V(-exX, -1, -ext), V(exX, CEIL + 1, ext)), bounds: new THREE.Box3(V(-exX, -1, -ext), V(exX, CEIL + 0.5, ext)),
  };
}
