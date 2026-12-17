// Kiểm tra lỗi map: điểm đặt đồ lọt trong khối, khe hẹp dễ kẹt, vùng đi được mà không tới được
import * as THREE from 'three';
import { makeCollider } from '../src/world.js';
import { buildBackrooms } from '../src/backrooms.js';
import { buildLevel0 } from '../src/level0.js';
import { buildNav, nearest, AGENT, reachSet } from '../src/nav.js';
import { insideSolid } from '../src/phys.js';
const seed = +(process.argv[2] || 20261217);
const src = process.env.MAP === 'br' ? buildBackrooms(seed) : buildLevel0();
if (src.l0) console.log('skipped props', src.l0.skipped.join(' '));
const LX = src.l0 ? 47.9 : 59.5, LZ = src.l0 ? 73.9 : 59.5;
const col = makeCollider(src);
const nav = buildNav(col.bvh, src.bounds, 0.5, src.climbMax ?? Infinity);
const w = { bvh: col.bvh };
const boxes = src.coll.map(g => { g.computeBoundingBox(); return g.boundingBox.clone(); });
let bad = 0;
for (const [k, list] of Object.entries(src.markers)) for (const m of list) {
  const p = (m.p || m).clone(); p.y += 0.4;
  const hit = boxes.find(b => b.containsPoint(p));
  if (hit && k !== 'exit') { bad++; console.log('MARKER IN SOLID', k, p.toArray().map(v => v.toFixed(1)).join(','), 'box', hit.min.toArray().map(v=>v.toFixed(1)).join(','), hit.max.toArray().map(v=>v.toFixed(1)).join(',')); }
}
// khe hẹp giữa hai khối (0.05-0.7 m) mà cả hai cao > 0.8: dễ kẹt
let slots = 0;
for (let i = 0; i < boxes.length; i++) for (let j = i + 1; j < boxes.length; j++) {
  const a = boxes[i], b = boxes[j];
  if (a.max.y - a.min.y > 40 || b.max.y - b.min.y > 40) continue; // sàn
  if (a.min.y > 0.5 || b.min.y > 0.5) continue;
  const gx = Math.max(a.min.x - b.max.x, b.min.x - a.max.x), gz = Math.max(a.min.z - b.max.z, b.min.z - a.max.z);
  const ox = gx < 0, oz = gz < 0;
  const gap = ox ? gz : oz ? gx : -1;
  if (gap > 0.04 && gap < 0.7 && Math.min(a.max.y, b.max.y) > 0.8) { slots++; if (!(a.min.z<-LZ||b.min.z<-LZ||a.min.x<-LX||b.min.x<-LX||a.max.z>LZ||a.max.x>LX||b.max.z>LZ||b.max.x>LX)) console.log('NARROW SLOT', gap.toFixed(2), a.min.toArray().map(v=>v.toFixed(1)).join(','), '|', b.min.toArray().map(v=>v.toFixed(1)).join(',')); }
  // hai khối chồng lên nhau cùng độ cao đỉnh: mặt trên nhấp nháy
  if (ox && oz && Math.abs(a.max.y - b.max.y) < 0.02 && a.min.y < 0.5 && a.max.y < 9) { bad++; console.log('ZFIGHT top', a.max.y.toFixed(2), JSON.stringify([a.min,a.max,b.min,b.max].map(v=>v.toArray().map(x=>+x.toFixed(2))))); }
}
const mk = nearest(nav, src.markers.monkey[0].clone().setY(0.5));
const rM = reachSet(nav, mk, AGENT.monkey);
let ok = 0, reach = 0, lowUnreach = 0; const pockets = [];
for (let k = 0; k < nav.N; k++) { if (!nav.ok[k]) continue; ok++; if (rM[k]) reach++; else if (Math.abs(nav.nodes.x[k]) < LX && Math.abs(nav.nodes.z[k]) < LZ && nav.nodes.y[k] < 0.5 && nav.nodes.head[k] > 1.2) { lowUnreach++; if (pockets.length < 40 && !pockets.some(q=>Math.hypot(q[0]-nav.nodes.x[k],q[1]-nav.nodes.z[k])<3)) pockets.push([nav.nodes.x[k], nav.nodes.z[k]]); } }
console.log('nav ok', ok, 'monkey reach', reach, 'floor unreachable', lowUnreach, pockets.map(q=>q.map(v=>v.toFixed(1)).join(',')).join('  '));
console.log('slots', slots, 'bad', bad, 'boxes', boxes.length);
