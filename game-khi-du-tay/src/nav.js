// Lưới dẫn đường nhiều tầng: bắn tia từ trên xuống, mỗi mặt đứng được có đủ khoảng trống là một nút.
// Cạnh: đi bộ (chênh <= 0.55), leo lên (khỉ còn tay và quái Mặt Cười, chênh <= 4.6), nhảy xuống.
import * as THREE from 'three';

export const AGENT = {
  monkey: { climb: true, drop: 6.5, head: 1.25 },
  monkeyNoArm: { climb: false, drop: 6.5, head: 1.25 },
  // Mặt Cười leo tường như khỉ, đứng được trên đỉnh tường, nhảy xuống từ cao
  monster: { climb: true, drop: 6.5, head: 2.35, clear: 0 },
};
const STEP = 0.55, CLIMB = 6.0;

export function buildNav(bvh, bounds, cell = 0.5, maxY = Infinity) {
  const x0 = bounds.min.x, z0 = bounds.min.z;
  const W = Math.ceil((bounds.max.x - x0) / cell), H = Math.ceil((bounds.max.z - z0) / cell);
  const top = bounds.max.y + 2;
  const ray = new THREE.Ray(new THREE.Vector3(), new THREE.Vector3(0, -1, 0));
  const X = [], Y = [], Z = [], HEAD = [], CI = [];
  const cellNodes = new Array(W * H);
  for (let j = 0; j < H; j++) for (let i = 0; i < W; i++) {
    const x = x0 + (i + 0.5) * cell, z = z0 + (j + 0.5) * cell;
    ray.origin.set(x, top, z);
    const hits = bvh.raycast(ray, THREE.DoubleSide).sort((a, b) => a.distance - b.distance);
    const list = [];
    for (const h of hits) {
      const y = h.point.y;
      if (h.face.normal.y <= 0.7 || y > maxY) continue;
      // khoảng trống phía trên: mặt gần nhất ở trên, hoặc một mặt úp xuống trùng độ cao (vật nằm đè lên)
      let head = Infinity;
      for (const h2 of hits) { if (h2 === h) continue; const d = h2.point.y - y; if (d > 0.02 || (d > -0.02 && h2.face.normal.y < -0.5)) head = Math.min(head, Math.max(0, d)); }
      if (head < 1.2) continue;
      if (list.some(k => Math.abs(Y[k] - y) < 0.05)) continue;
      const id = X.length; X.push(x); Y.push(y); Z.push(z); HEAD.push(Math.min(head, 99)); CI.push(j * W + i); list.push(id);
    }
    list.sort((p, q) => Y[q] - Y[p]);
    cellNodes[j * W + i] = list;
  }
  const N = X.length;
  const nodes = { x: Float32Array.from(X), y: Float32Array.from(Y), z: Float32Array.from(Z), head: Float32Array.from(HEAD), ci: Int32Array.from(CI) };
  // cạnh
  const adj = new Array(N), pen = new Float32Array(N), ok = new Uint8Array(N);
  const DIRS = [[1, 0], [-1, 0], [0, 1], [0, -1], [1, 1], [1, -1], [-1, 1], [-1, -1]];
  const near = (ci, y, tol) => { const l = cellNodes[ci]; if (!l) return -1; let b = -1, bd = tol; for (const k of l) { const d = Math.abs(nodes.y[k] - y); if (d <= bd) { bd = d; b = k; } } return b; };
  for (let a = 0; a < N; a++) {
    const ci = nodes.ci[a], i = ci % W, j = (ci / W) | 0, y = nodes.y[a];
    let flat = 0, walls = 0;
    for (let d = 0; d < 4; d++) {
      const ii = i + DIRS[d][0], jj = j + DIRS[d][1];
      if (ii < 0 || jj < 0 || ii >= W || jj >= H) continue;
      const nci = jj * W + ii;
      if (near(nci, y, STEP) >= 0) flat++;
      // tường: ô bên cạnh không có mặt nào ở độ cao này mà có mặt cao hơn hoặc trống
      if (near(nci, y, STEP) < 0) walls++;
    }
    ok[a] = flat >= 3 ? 1 : 0;
    pen[a] = walls;
  }
  // lan phạt gần tường thêm một ô
  const pen2 = pen.slice();
  for (let a = 0; a < N; a++) {
    if (!ok[a]) continue; const ci = nodes.ci[a], i = ci % W, j = (ci / W) | 0;
    let m = 0; for (const [dx, dz] of DIRS) { const ii = i + dx, jj = j + dz; if (ii < 0 || jj < 0 || ii >= W || jj >= H) continue; const b = near(jj * W + ii, nodes.y[a], STEP); if (b >= 0) m = Math.max(m, pen[b]); }
    pen2[a] = pen[a] * 1.2 + m * 0.4;
  }
  // có mặt tường đặc giữa a và b (để leo) ở cả chỗ thấp và chỗ cao?
  const hr = new THREE.Ray(new THREE.Vector3(), new THREE.Vector3());
  function solidBetween(a, b) {
    const dx = nodes.x[b] - nodes.x[a], dz = nodes.z[b] - nodes.z[a], l = Math.hypot(dx, dz);
    hr.direction.set(dx / l, 0, dz / l);
    for (const f of [0.35, 0.8]) {
      const hy = nodes.y[a] + Math.min(f * (nodes.y[b] - nodes.y[a]), nodes.y[b] - nodes.y[a] - 0.15);
      hr.origin.set(nodes.x[a], hy, nodes.z[a]);
      const h = bvh.raycastFirst(hr, THREE.DoubleSide);
      if (!h || h.distance > l + 0.05 || Math.abs(h.face.normal.y) > 0.5) return false;
    }
    return true;
  }
  for (let a = 0; a < N; a++) {
    const e = [];
    if (ok[a]) {
      const ci = nodes.ci[a], i = ci % W, j = (ci / W) | 0, y = nodes.y[a];
      for (let d = 0; d < 8; d++) {
        const ii = i + DIRS[d][0], jj = j + DIRS[d][1];
        if (ii < 0 || jj < 0 || ii >= W || jj >= H) continue;
        const l = cellNodes[jj * W + ii]; if (!l) continue;
        for (const b of l) {
          if (!ok[b]) continue;
          const dh = nodes.y[b] - y;
          let t = -1;
          if (Math.abs(dh) <= STEP) t = 0; else if (dh > 0 && dh <= CLIMB) t = 1; else if (dh < 0) t = 2;
          if (t < 0) continue;
          // leo chỉ khi có tường thật (ô bên kia không có sàn ở độ cao này); rơi chỉ khi ô này không có sàn ở độ cao kia
          if (t === 1 && (near(jj * W + ii, y, STEP) >= 0 || !solidBetween(a, b))) continue;
          if (d >= 4) {
            if (t !== 0) continue; // chéo chỉ đi bộ, và hai ô kề phải đi được
            if (near(j * W + ii, y, STEP) < 0 || near(jj * W + i, y, STEP) < 0) continue;
          }
          e.push(b, t);
        }
      }
    }
    adj[a] = e;
  }
  // khoảng trống tới mép (tính bằng ô) để quái to không đi sát tường
  const clear = new Uint8Array(N).fill(9); const qq = [];
  for (let a = 0; a < N; a++) if (!ok[a] || pen[a] > 0) { clear[a] = 0; qq.push(a); }
  for (let h = 0; h < qq.length; h++) {
    const a = qq[h]; if (clear[a] >= 3) continue; const e = adj[a];
    for (let q = 0; q < e.length; q += 2) { const b = e[q]; if (e[q + 1] === 0 && clear[b] > clear[a] + 1) { clear[b] = clear[a] + 1; qq.push(b); } }
  }
  // các nút ok không có cạnh (đảo nhỏ) cũng coi là mép
  const nav = { W, H, x0, z0, cell, nodes, adj, pen: pen2, ok, cellNodes, N, blocked: new Uint8Array(N), clear };
  return nav;
}

const canEdge = (t, dh, ag) => t === 0 || (t === 1 && ag.climb) || (t === 2 && -dh <= ag.drop);

// nút gần vị trí nhất (ưu tiên mặt ngay dưới chân)
export function nearest(nav, p, maxR = 4) {
  const { W, H, x0, z0, cell, cellNodes, nodes, ok } = nav;
  const ci = Math.floor((p.x - x0) / cell), cj = Math.floor((p.z - z0) / cell);
  let best = -1, bd = Infinity;
  const R = Math.ceil(maxR / cell);
  for (let r = 0; r <= R; r++) {
    for (let j = cj - r; j <= cj + r; j++) for (let i = ci - r; i <= ci + r; i++) {
      if (Math.max(Math.abs(i - ci), Math.abs(j - cj)) !== r) continue;
      if (i < 0 || j < 0 || i >= W || j >= H) continue;
      const l = cellNodes[j * W + i]; if (!l) continue;
      for (const k of l) {
        if (!ok[k] || nav.blocked[k]) continue;
        const dy = nodes.y[k] - p.y; if (dy > 1.0) continue;
        const dx = nodes.x[k] - p.x, dz = nodes.z[k] - p.z;
        const d = dx * dx + dz * dz + (dy < 0 ? dy * dy * 4 : 0);
        if (d < bd) { bd = d; best = k; }
      }
    }
    if (best >= 0 && r * cell > Math.sqrt(bd) + cell) break;
  }
  return best;
}

// hàng đợi ưu tiên dùng mảng số (không tạo đối tượng mới mỗi lần tìm đường)
class FHeap {
  constructor(n = 1024) { this.k = new Float64Array(n); this.v = new Int32Array(n); this.size = 0; }
  clear() { this.size = 0; }
  push(key, val) {
    if (this.size >= this.k.length) { const k = new Float64Array(this.k.length * 2), v = new Int32Array(this.k.length * 2); k.set(this.k); v.set(this.v); this.k = k; this.v = v; }
    const K = this.k, Vv = this.v; let i = this.size++;
    while (i > 0) { const p = (i - 1) >> 1; if (K[p] <= key) break; K[i] = K[p]; Vv[i] = Vv[p]; i = p; }
    K[i] = key; Vv[i] = val;
  }
  pop() {
    const K = this.k, Vv = this.v, top = Vv[0], n = --this.size;
    if (n > 0) {
      const lk = K[n], lv = Vv[n]; let i = 0;
      for (;;) { let c = 2 * i + 1; if (c >= n) break; if (c + 1 < n && K[c + 1] < K[c]) c++; if (K[c] >= lk) break; K[i] = K[c]; Vv[i] = Vv[c]; i = c; }
      K[i] = lk; Vv[i] = lv;
    }
    return top;
  }
}
const edgeCost = (nodes, a, b, t, pen) => {
  const dx = nodes.x[b] - nodes.x[a], dz = nodes.z[b] - nodes.z[a], dh = nodes.y[b] - nodes.y[a];
  return Math.sqrt(dx * dx + dz * dz) + (t === 1 ? 1.5 + dh * 0.6 : t === 2 ? 0.6 : 0) + pen[b] * 0.35;
};

// A* trả về danh sách nút. Đích xa thì dùng trọng số lớn hơn cho heuristic: đường gần tối ưu
// nhưng chỉ phải xét ít nút hơn hẳn (đỡ giật khi bot tìm đường qua cả map).
// nav.lastIters: số nút đã xét ở lần tìm gần nhất (để chia ngân sách theo khung hình).
export function findPath(nav, s, g, ag, maxIter = 24000, w = 1) {
  nav.lastIters = 0;
  if (s < 0 || g < 0) return null;
  if (s === g) return [g];
  const { nodes, adj, pen } = nav;
  const N = nav.N;
  const gs = nav._g || (nav._g = new Float32Array(N)), from = nav._f || (nav._f = new Int32Array(N)), seen = nav._s || (nav._s = new Uint32Array(N)), closed = nav._c || (nav._c = new Uint32Array(N));
  nav._stamp = (nav._stamp || 0) + 1; const st = nav._stamp;
  const gx = nodes.x[g], gy = nodes.y[g], gz = nodes.z[g];
  const d0 = Math.hypot(nodes.x[s] - gx, nodes.z[s] - gz);
  if (d0 > 18) w = Math.max(w, d0 > 45 ? 1.9 : 1.5);
  const X = nodes.x, Y = nodes.y, Z = nodes.z, HD = nodes.head, blocked = nav.blocked, clr = nav.clear, needC = ag.clear || 0, needH = ag.head;
  const h = k => { const dx = X[k] - gx, dz = Z[k] - gz, dy = Y[k] - gy; return (Math.sqrt(dx * dx + dz * dz) + (dy < 0 ? -dy : dy) * 0.5) * w; };
  const open = nav._heap || (nav._heap = new FHeap(4096)); open.clear();
  seen[s] = st; gs[s] = 0; from[s] = -1; open.push(h(s), s);
  let it = 0;
  while (open.size && it < maxIter) {
    const a = open.pop();
    if (closed[a] === st) continue;
    closed[a] = st; it++;
    if (a === g) break;
    const e = adj[a], ga = gs[a];
    for (let q = 0; q < e.length; q += 2) {
      const b = e[q], t = e[q + 1];
      if (closed[b] === st || blocked[b] || HD[b] < needH || clr[b] < needC) continue;
      const dh = Y[b] - Y[a];
      if (!canEdge(t, dh, ag)) continue;
      const c = ga + edgeCost(nodes, a, b, t, pen);
      if (seen[b] !== st || c < gs[b]) { seen[b] = st; gs[b] = c; from[b] = a; open.push(c + h(b), b); }
    }
  }
  nav.lastIters = it;
  if (closed[g] !== st) return null;
  const path = []; for (let k = g; k >= 0; k = from[k]) path.push(k);
  return path.reverse();
}

// Dijkstra giới hạn: trả về { list: các nút đến được, d: chi phí theo nút, f: nút trước }.
// Kết quả dùng mảng chung, phải dùng ngay trước lần flood sau.
export function flood(nav, s, ag, maxCost = 40, maxNodes = 4000) {
  const { nodes, adj, pen } = nav, N = nav.N;
  const d = nav._fd || (nav._fd = new Float32Array(N)), f = nav._ff || (nav._ff = new Int32Array(N)), seen = nav._fs || (nav._fs = new Uint32Array(N)), done = nav._fc || (nav._fc = new Uint32Array(N));
  nav._fstamp = (nav._fstamp || 0) + 1; const st = nav._fstamp;
  const list = [];
  const out = { list, d, f, st, seen };
  if (s < 0) return out;
  const open = nav._fheap || (nav._fheap = new FHeap(4096)); open.clear();
  seen[s] = st; d[s] = 0; f[s] = -1; open.push(0, s);
  const Y = nodes.y, HD = nodes.head, blocked = nav.blocked, clr = nav.clear, needC = ag.clear || 0, needH = ag.head;
  while (open.size && list.length < maxNodes) {
    const a = open.pop();
    if (done[a] === st) continue;
    const da = d[a];
    if (da > maxCost) break;
    done[a] = st; list.push(a);
    const e = adj[a];
    for (let q = 0; q < e.length; q += 2) {
      const b = e[q], t = e[q + 1];
      if (done[b] === st || blocked[b] || HD[b] < needH || clr[b] < needC) continue;
      if (!canEdge(t, Y[b] - Y[a], ag)) continue;
      const c = da + edgeCost(nodes, a, b, t, pen);
      if (seen[b] !== st || c < d[b]) { seen[b] = st; d[b] = c; f[b] = a; open.push(c, b); }
    }
  }
  return out;
}
export function pathFrom(fl, g) { const p = []; if (fl.seen[g] !== fl.st) return p; for (let k = g; k >= 0; k = fl.f[k]) p.push(k); return p.reverse(); }

// tập nút quái đến được (BFS có hướng)
export function reachSet(nav, s, ag, out) {
  out = out || new Uint8Array(nav.N); out.fill(0);
  if (s < 0) return out;
  const { nodes, adj } = nav; const q = [s]; out[s] = 1;
  while (q.length) {
    const a = q.pop(), e = adj[a];
    for (let k = 0; k < e.length; k += 2) {
      const b = e[k], t = e[k + 1];
      if (out[b] || nav.blocked[b] || nodes.head[b] < ag.head || nav.clear[b] < (ag.clear || 0)) continue;
      if (!canEdge(t, nodes.y[b] - nodes.y[a], ag)) continue;
      out[b] = 1; q.push(b);
    }
  }
  return out;
}
