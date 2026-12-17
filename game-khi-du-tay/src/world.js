// Thế giới: map tạm (dựng bằng khối) hoặc map .glb của người chơi, va chạm BVH, các điểm đánh dấu
import * as THREE from 'three';
import { MeshBVH } from 'three-mesh-bvh';
import { mergeGeometries } from 'three/examples/jsm/utils/BufferGeometryUtils.js';

const V = (x, y, z) => new THREE.Vector3(x, y, z);

// UV theo toạ độ thế giới để vân lặp đều trên khối đã gộp
function worldUV(geo, scale = 2) {
  const p = geo.attributes.position, n = geo.attributes.normal, uv = geo.attributes.uv;
  for (let i = 0; i < p.count; i++) {
    const ax = Math.abs(n.getX(i)), ay = Math.abs(n.getY(i)), az = Math.abs(n.getZ(i));
    const x = p.getX(i), y = p.getY(i), z = p.getZ(i);
    if (ay >= ax && ay >= az) uv.setXY(i, x / scale, z / scale);
    else if (ax >= az) uv.setXY(i, z / scale, y / scale);
    else uv.setXY(i, x / scale, y / scale);
  }
}

// ---------------- Map tạm: "Bãi xưởng bỏ hoang"
export function buildPlaceholder() {
  const parts = {}, coll = [], deco = [];
  const markers = { monkey: [], monster: [], gun: [], coin: [], task: [], exit: [] };
  // x,z = tâm; y = đáy
  function box(x, y, z, w, h, d, mat, o = {}) {
    const g = new THREE.BoxGeometry(w, h, d);
    if (o.rz) g.rotateZ(o.rz); if (o.rx) g.rotateX(o.rx); if (o.ry) g.rotateY(o.ry);
    g.translate(x, y + h / 2, z);
    if (o.collide !== false) { const c = g.clone(); c.deleteAttribute('normal'); c.deleteAttribute('uv'); coll.push(c.toNonIndexed()); }
    if (o.visual !== false) { worldUV(g, o.uvs || 2); (parts[mat] = parts[mat] || []).push(g); }
  }
  // tường dọc trục x (z cố định) có chừa cửa
  function wallX(x0, x1, z, h, t, mat, gaps = []) {
    let cur = x0; const gs = gaps.slice().sort((a, b) => a[0] - b[0]);
    for (const [a, b] of gs) { if (a > cur) box((cur + a) / 2, 0, z, a - cur, h, t, mat); box((a + b) / 2, h - 0.6, z, b - a, 0.6, t, mat); cur = b; }
    if (x1 > cur) box((cur + x1) / 2, 0, z, x1 - cur, h, t, mat);
  }
  function wallZ(z0, z1, x, h, t, mat, gaps = []) {
    let cur = z0; const gs = gaps.slice().sort((a, b) => a[0] - b[0]);
    for (const [a, b] of gs) { if (a > cur) box(x, 0, (cur + a) / 2, t, h, a - cur, mat); box(x, h - 0.6, (a + b) / 2, t, 0.6, b - a, mat); cur = b; }
    if (z1 > cur) box(x, 0, (cur + z1) / 2, t, h, z1 - cur, mat);
  }
  // nền
  box(0, -1, 0, 66, 1, 66, 'asphalt', { uvs: 4 });
  // tường rào ngoài (cao 6), hai cổng thoát
  wallX(-30.5, 30.5, -30, 6, 1, 'brick');
  wallX(-30.5, 30.5, 30, 6, 1, 'brick', [[-2.2, 2.2]]);
  wallZ(-29.5, 29.5, -30, 6, 1, 'brick');
  wallZ(-29.5, 29.5, 30, 6, 1, 'brick', [[-22.2, -17.8]]);
  // cột cổng
  for (const [x, z] of [[-2.6, 30], [2.6, 30], [30, -22.6], [30, -17.4]]) box(x, 0, z, 1.4, 6.8, 1.4, 'concrete');
  // tường vô hình phía trên rào để không ai trèo ra ngoài
  box(0, 6, -30, 62, 10, 1, 'brick', { visual: false }); box(0, 5.4, 30, 62, 10.6, 1, 'brick', { visual: false });
  box(-30, 6, 0, 1, 10, 60, 'brick', { visual: false }); box(30, 5.4, 0, 1, 10.6, 60, 'brick', { visual: false });
  markers.exit.push({ p: V(0, 0, 30), out: V(0, 0, 1), w: 4.4 }, { p: V(30, 0, -20), out: V(1, 0, 0), w: 4.4 });

  // ---- Nhà kho phía bắc (không mái, tường 4.5)
  box(0, 0, -20.75, 52, 0.03, 17.5, 'concrete', { collide: false, uvs: 4 });
  wallX(-26.5, 26.5, -12, 4.5, 0.6, 'metalWall', [[-18, -15.5], [-2, 2], [14, 16.5]]);
  wallZ(-29.5, -12, -26.2, 4.5, 0.6, 'metalWall', [[-24, -21.5]]);
  wallZ(-29.5, -12, 26.2, 4.5, 0.6, 'metalWall', [[-22, -18.5]]);
  // kệ hàng (leo được, cao 3)
  for (const z of [-24.6, -20.6, -16.6]) for (const [a, b] of [[-23, -7], [5, 21]]) box((a + b) / 2, 0, z, b - a, 3, 1.3, 'shelf', { uvs: 1.5 });
  // gác lửng dọc tường bắc, có dốc lên (quái đi lên được)
  box(-14, 3, -28.3, 22, 0.4, 2.4, 'metal');
  for (let x = -24; x <= -4; x += 4) box(x, 0, -27.3, 0.3, 3, 0.3, 'metal', { collide: false });
  { const ang = Math.atan2(3.4, 8), L = Math.hypot(8, 3.4); box(1 - 0.2 * Math.sin(ang), 1.7 - 0.2 * Math.cos(ang) - 0.2, -28.3, L + 0.1, 0.4, 2.4, 'metal', { rz: -ang }); }
  box(-25, 0, -27.5, 2.4, 1.2, 2.4, 'crate'); box(-25, 1.2, -27.5, 1.6, 1.2, 1.6, 'crate');
  box(10, 0, -28, 2, 2, 2, 'crate'); box(12.3, 0, -28.2, 2.4, 2.4, 2.4, 'crate'); box(12.3, 2.4, -28.2, 1.8, 1.4, 1.8, 'crate');
  box(23, 0, -14, 1.6, 1.6, 1.6, 'crate'); box(-10, 0, -14.4, 1.2, 1.2, 1.2, 'crate');
  markers.task.push(V(-1, 0, -22.5));
  markers.gun.push(V(-13, 0, -18.6), V(9, 0, -22.6), V(-14, 3.4, -28.3));

  // ---- Bến bốc hàng trước kho: bục cao 1.2 có dốc hai đầu
  box(0, 0, -10, 12, 1.2, 3, 'concrete');
  { const ang = Math.atan2(1.2, 3.4), L = Math.hypot(3.4, 1.2), cx = 7.7 - 0.2 * Math.sin(ang), cy = 0.6 - 0.2 * Math.cos(ang) - 0.2; box(-cx, cy, -10, L + 0.05, 0.4, 3, 'concrete', { rz: ang }); box(cx, cy, -10, L + 0.05, 0.4, 3, 'concrete', { rz: -ang }); }

  // ---- Bãi container phía đông
  const cont = (x, z, lvl, mat, rot) => box(x, lvl * 2.6, z, rot ? 6 : 2.4, 2.6, rot ? 2.4 : 6, mat, { uvs: 1.3 });
  cont(14.5, -4, 0, 'contRed'); cont(14.5, -4, 1, 'contBlue');
  cont(14.5, 5, 0, 'contGreen');
  cont(14.5, 14, 0, 'contYellow');
  cont(19.5, 0, 0, 'contBlue');
  cont(19.5, 10, 0, 'contRed'); cont(19.5, 10, 1, 'contGreen');
  cont(19.5, 21, 0, 'contGreen');
  cont(25, -5, 0, 'contYellow');
  cont(25, 6, 0, 'contRed');
  cont(25, 16, 0, 'contBlue'); cont(25, 16, 1, 'contYellow');
  cont(16, 26.6, 0, 'contRed', true);
  markers.task.push(V(22.2, 0, 26.2));
  markers.gun.push(V(22.2, 0, 1), V(17, 0, 18.5));

  // ---- Văn phòng phía tây (tường 3.2, nhiều phòng, có vòng chạy)
  box(-20.75, 0, 10, 17.5, 0.03, 32, 'tile', { collide: false, uvs: 1.5 });
  wallZ(-6, 26, -12, 3.2, 0.4, 'plaster', [[-0.5, 1.7], [13.5, 15.7]]);
  wallX(-29.5, -12, -6, 3.2, 0.4, 'plaster', [[-23, -20.8]]);
  wallX(-29.5, -12, 26, 3.2, 0.4, 'plaster', [[-18.5, -16.3]]);
  wallX(-29.5, -12, 10, 3.2, 0.4, 'plaster', [[-27, -24.8], [-17, -14.8]]);
  wallZ(-6, 26, -21, 3.2, 0.4, 'plaster', [[1.5, 3.7], [18, 20.2]]);
  for (const [x, z] of [[-25, -2], [-16, -1], [-26, 5], [-15, 6], [-25.5, 15], [-16, 22], [-25, 22]]) box(x, 0, z, 1.8, 0.85, 0.9, 'wood');
  box(-28.6, 0, 0, 1, 2.2, 3, 'metal'); box(-13, 0, 19, 1, 2.2, 3, 'metal'); box(-20.2, 0, 13, 1, 2.2, 1.8, 'metal');
  markers.task.push(V(-25, 0, 19));
  markers.gun.push(V(-24.5, 0, 3), V(-15.5, 0, 23.5));

  // ---- Khu phía nam: xe tải, bồn dầu, tháp pallet
  box(-5, 0, 19, 3, 2.9, 7.5, 'truck', { uvs: 1.5 }); box(-5, 0, 13.8, 3, 2.2, 2.8, 'truckCab', { uvs: 1.5 });
  box(6, 0, 18, 2.6, 2.6, 6, 'tank', { uvs: 1.5 }); box(9.4, 0, 18, 2.6, 2.6, 6, 'tank', { uvs: 1.5 });
  box(3, 0, 25.5, 2.4, 1, 2.4, 'crate'); box(4.2, 0, 27.3, 2.4, 2, 2.4, 'crate'); box(6.4, 0, 27.6, 2.2, 3, 2.2, 'crate'); box(8.4, 0, 27.6, 1.8, 4, 1.8, 'crate');
  markers.task.push(V(-9.5, 0, 22.5));
  markers.gun.push(V(1, 0, 15));

  // ---- Sân giữa: thùng che chắn
  for (const [x, z, s, h] of [[-7, 2, 1.4, 1.4], [-8.2, 3.6, 1.2, 1.2], [7, -2, 1.6, 2.4], [6, 6, 1.3, 1.3], [-4, 8, 2.6, 1], [9, 9, 1.2, 1.2], [-9, -4, 1.4, 2.6]]) box(x, 0, z, s, h, s, 'crate');
  // cột đèn (chỉ hình)
  for (const [x, z] of [[-10, -6], [10, -6], [-10, 11], [10, 11], [0, -26], [-20, 18], [-20, -2], [21, 8], [0, 26], [21, -12]]) deco.push({ type: 'lamp', p: V(x, 0, z) });
  // điểm xuất phát
  for (let i = 0; i < 10; i++) { const a = i / 10 * Math.PI * 2; markers.monkey.push(V(Math.cos(a) * 3.2, 0.2, 1.5 + Math.sin(a) * 3.2)); }
  markers.monster.push(V(0, 0.2, 25));
  return { parts, coll, markers, deco, name: 'Bãi xưởng bỏ hoang', climbMax: 5.6, play: new THREE.Box3(V(-32.8, -1, -32.8), V(32.8, 20, 32.8)), bounds: new THREE.Box3(V(-33, -1, -33), V(33, 9, 33)) };
}

// ---------------- Map .glb của người chơi
// Quy ước tên vật thể (không phân biệt hoa thường, bỏ dấu):
//  SpawnKhi / SpawnMonkey, SpawnQuai / SpawnMonster, Sung / Gun, Chuoi / Coin, NhiemVu / Task, LoiRa / Exit
//  NoCollide (chỉ để nhìn), Collider (chỉ để va chạm, ẩn đi)
const MK = [['monkey', ['spawnkhi', 'spawnmonkey']], ['monster', ['spawnquai', 'spawnmonster']], ['gun', ['sung', 'gun']], ['coin', ['chuoi', 'coin', 'banana']], ['task', ['nhiemvu', 'task']], ['exit', ['loira', 'exit']]];
const plain = s => (s || '').normalize('NFD').replace(/[\u0300-\u036f]/g, '').replace(/đ/gi, 'd').toLowerCase().replace(/[^a-z0-9]/g, '');
export function fromGLTF(root) {
  root.updateMatrixWorld(true);
  const coll = [], markers = { monkey: [], monster: [], gun: [], coin: [], task: [], exit: [] };
  const hide = [];
  root.traverse(o => {
    const n = plain(o.name);
    const mk = MK.find(([, keys]) => keys.some(k => n.startsWith(k)));
    if (mk) {
      const p = new THREE.Vector3().setFromMatrixPosition(o.matrixWorld);
      if (mk[0] === 'exit') {
        const out = new THREE.Vector3(0, 0, 1).transformDirection(o.matrixWorld); out.y = 0; if (out.lengthSq() < 1e-4) out.set(0, 0, 1); out.normalize();
        const s = new THREE.Vector3().setFromMatrixScale(o.matrixWorld);
        markers.exit.push({ p, out, w: o.isMesh ? 4.4 : Math.max(2, 4.4 * Math.max(s.x, s.z)) });
      } else markers[mk[0]].push(p);
      if (o.isMesh) hide.push(o);
      return;
    }
    if (!o.isMesh) return;
    let skip = false; for (let a = o; a; a = a.parent) if (plain(a.name).startsWith('nocollide')) skip = true;
    if (!skip) {
      const g = o.geometry.clone(); g.applyMatrix4(o.matrixWorld);
      const c = new THREE.BufferGeometry(); c.setAttribute('position', g.attributes.position); if (g.index) c.setIndex(g.index);
      coll.push(c.index ? c.toNonIndexed() : c);
    }
    if (plain(o.name).startsWith('collider')) hide.push(o);
    o.castShadow = o.receiveShadow = true;
  });
  for (const o of hide) o.visible = false;
  const bounds = new THREE.Box3().setFromObject(root);
  return { root, coll, markers, deco: [], name: 'Map của bạn', bounds };
}

// ---------------- Gộp va chạm thành BVH
export function makeCollider(src) {
  const geo = mergeGeometries(src.coll.map(g => { const c = new THREE.BufferGeometry(); c.setAttribute('position', g.attributes.position); return c; }), false);
  const bvh = new MeshBVH(geo, { maxLeafTris: 8 });
  geo.boundsTree = bvh;
  return { geo, bvh };
}
