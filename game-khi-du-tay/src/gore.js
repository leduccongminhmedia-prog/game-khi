// Cảnh xé xác: chụp lại thân khỉ con đúng tư thế lúc bị giết, cắt đôi theo mặt phẳng đứng,
// hai nửa bị quái kéo ra rồi văng xuống sàn, máu phun từ vết cắt, bắn lên sàn và tường, thịt vụn rơi vãi.
// Mọi thứ nằm lại tới hết ván.
import * as THREE from 'three';

const V = (x = 0, y = 0, z = 0) => new THREE.Vector3(x, y, z);
const UP = new THREE.Vector3(0, 1, 0), ZP = new THREE.Vector3(0, 0, 1);
const ray = new THREE.Ray(V(), V());
const m4 = new THREE.Matrix4(), mA = new THREE.Matrix4(), mB = new THREE.Matrix4();
const v1 = V(), v2 = V(), v3 = V(), fA = V(), fB = V(), wD = V(), q1 = new THREE.Quaternion(), q2 = new THREE.Quaternion();
const rf = (a, b) => a + Math.random() * (b - a);

const MAXP = 900, MAXD = 1400, MAXC = 260, MAXHALF = 36;

// vết máu loang lổ (hình tròn có mép răng cưa), nằm trên mặt phẳng XY, quay mặt về +Z
function blotchGeo() {
  const g = new THREE.BufferGeometry(), n = 20, pos = [0, 0, 0], idx = [];
  for (let i = 0; i < n; i++) { const a = i / n * Math.PI * 2, r = 0.55 + Math.random() * 0.45 + (i % 3 === 0 ? 0.25 : 0); pos.push(Math.cos(a) * r, Math.sin(a) * r, 0); }
  for (let i = 0; i < n; i++) idx.push(0, 1 + i, 1 + (i + 1) % n);
  g.setAttribute('position', new THREE.Float32BufferAttribute(pos, 3)); g.setIndex(idx); g.computeVertexNormals();
  return g;
}

// giải nén thuộc tính đỉnh của model (có thể nén/xen kẽ) ra mảng số thường, giữ lại trên geometry
const BMV = new Float32Array(12);
function flat(geo) {
  if (geo.userData.goreFlat !== undefined) return geo.userData.goreFlat;
  const A = geo.attributes, P = A.position, SI = A.skinIndex, SW = A.skinWeight, N = A.normal, U = A.uv, C = A.color;
  if (!P || !SI || !SW) { geo.userData.goreFlat = null; return null; }
  const n = P.count, p = new Float32Array(n * 3), si = new Uint16Array(n * 4), sw = new Float32Array(n * 4);
  const nr = N ? new Float32Array(n * 3) : null, uv = U ? new Float32Array(n * 2) : null, col = C ? new Float32Array(n * 3) : null;
  for (let i = 0; i < n; i++) {
    p[i * 3] = P.getX(i); p[i * 3 + 1] = P.getY(i); p[i * 3 + 2] = P.getZ(i);
    let ws = 0;
    for (let k = 0; k < 4; k++) { si[i * 4 + k] = SI.getComponent(i, k); const w = SW.getComponent(i, k); sw[i * 4 + k] = w; ws += w; }
    if (ws > 0 && Math.abs(ws - 1) > 1e-3) for (let k = 0; k < 4; k++) sw[i * 4 + k] /= ws;
    if (nr) { nr[i * 3] = N.getX(i); nr[i * 3 + 1] = N.getY(i); nr[i * 3 + 2] = N.getZ(i); }
    if (uv) { uv[i * 2] = U.getX(i); uv[i * 2 + 1] = U.getY(i); }
    if (col) { col[i * 3] = C.getX(i); col[i * 3 + 1] = C.getY(i); col[i * 3 + 2] = C.getZ(i); }
  }
  const idx = geo.index ? geo.index.array : null;
  return (geo.userData.goreFlat = { n, p, si, sw, nr, uv, col, idx });
}

export class Gore {
  constructor(scene) {
    this.root = new THREE.Group(); scene.add(this.root);
    this.world = null; this.halves = []; this.parts = []; this.sprays = []; this.drips = []; this.t = 0;
    this.listener = null; this.onSfx = null;
    // máu bay
    this.pMat = new THREE.MeshStandardMaterial({ color: 0x7a0000, roughness: 0.25, metalness: 0.05, emissive: 0x1a0000 });
    this.pMesh = new THREE.InstancedMesh(new THREE.IcosahedronGeometry(1, 0), this.pMat, MAXP);
    this.pMesh.frustumCulled = false; this.pMesh.count = 0; this.root.add(this.pMesh);
    // vết máu trên sàn và tường
    this.dMat = new THREE.MeshStandardMaterial({ color: 0x4d0202, roughness: 0.18, metalness: 0.1, polygonOffset: true, polygonOffsetFactor: -2, polygonOffsetUnits: -2 });
    this.dMesh = new THREE.InstancedMesh(blotchGeo(), this.dMat, MAXD);
    this.dMesh.frustumCulled = false; this.dMesh.count = 0; this.root.add(this.dMesh);
    this.decals = []; this.dNext = 0;
    // thịt vụn
    this.cMat = new THREE.MeshStandardMaterial({ color: 0x8a1a14, roughness: 0.35, emissive: 0x160000 });
    this.cMesh = new THREE.InstancedMesh(new THREE.DodecahedronGeometry(1, 0), this.cMat, MAXC);
    this.cMesh.frustumCulled = false; this.cMesh.count = 0; this.root.add(this.cMesh);
    this.chunks = [];
    // bên trong thân (nhìn qua vết cắt) và mặt cắt
    this.inMat = new THREE.MeshStandardMaterial({ color: 0x5a0404, roughness: 0.3, side: THREE.BackSide, emissive: 0x120000 });
    this.capMat = new THREE.MeshStandardMaterial({ vertexColors: true, roughness: 0.28, metalness: 0.05, side: THREE.DoubleSide });
    this.boneMat = new THREE.MeshStandardMaterial({ color: 0xe8dcc4, roughness: 0.5 });
    this.gutMat = new THREE.MeshStandardMaterial({ color: 0x8c2a2a, roughness: 0.2, emissive: 0x1a0202 });
    this.poolMat = this.dMat;
  }
  setWorld(world) { this.world = world; }
  clear() {
    for (const h of this.halves) { this.root.remove(h.g); h.g.traverse(o => { if (o.geometry) o.geometry.dispose(); }); if (h.pool) { this.root.remove(h.pool); } }
    this.halves = []; this.parts = []; this.sprays = []; this.drips = []; this.decals = []; this.dNext = 0; this.chunks = [];
    this.pMesh.count = 0; this.dMesh.count = 0; this.cMesh.count = 0;
  }
  // ---- tia đụng map: khoảng cách và pháp tuyến
  cast(o, d, max) {
    if (!this.world) return null;
    ray.origin.copy(o); ray.direction.copy(d);
    const h = this.world.bvh.raycastFirst(ray, THREE.DoubleSide);
    if (!h || h.distance > max) return null;
    const n = h.face ? h.face.normal.clone() : d.clone().negate();
    if (n.dot(d) > 0) n.negate();
    return { d: h.distance, n, p: h.point.clone() };
  }
  floorAt(p) { fA.set(p.x, p.y + 0.4, p.z); const h = this.cast(fA, fB.set(0, -1, 0), 40); return h ? fA.y - h.d : p.y - 40; }

  // chụp lại các đỉnh của model có xương đúng tư thế hiện tại (toạ độ thế giới)
  bake(cub, skip) {
    cub.updateMatrixWorld(true);
    const meshes = [];
    cub.traverse(o => { if (o.isSkinnedMesh && o.visible && !o.userData.xray && !(skip && skip.test(o.name))) meshes.push(o); });
    if (!meshes.length) return null;
    // 1) chụp lại các đỉnh đúng tư thế hiện tại (toạ độ thế giới).
    // Gộp sẵn mọi ma trận vào từng xương, mỗi đỉnh chỉ còn cộng 4 ma trận rồi nhân một lần;
    // dữ liệu đỉnh (nén trong file) được giải nén một lần rồi giữ lại cho các lần sau.
    const baked = [];
    let x0 = Infinity, y0 = Infinity, z0 = Infinity, x1 = -Infinity, y1 = -Infinity, z1 = -Infinity;
    for (const mesh of meshes) {
      const F = flat(mesh.geometry); if (!F) continue;
      const sk = mesh.skeleton, n = F.n, wp = new Float32Array(n * 3), wn = new Float32Array(n * 3);
      mB.multiplyMatrices(mesh.matrixWorld, mesh.bindMatrixInverse);
      const nb = sk.bones.length, BM = new Float32Array(nb * 12);
      for (let bi = 0; bi < nb; bi++) {
        mA.multiplyMatrices(sk.bones[bi].matrixWorld, sk.boneInverses[bi]); m4.multiplyMatrices(mB, mA).multiply(mesh.bindMatrix);
        const e = m4.elements, o = bi * 12;
        BM[o] = e[0]; BM[o + 1] = e[1]; BM[o + 2] = e[2]; BM[o + 3] = e[4]; BM[o + 4] = e[5]; BM[o + 5] = e[6];
        BM[o + 6] = e[8]; BM[o + 7] = e[9]; BM[o + 8] = e[10]; BM[o + 9] = e[12]; BM[o + 10] = e[13]; BM[o + 11] = e[14];
      }
      const pa = F.p, na = F.nr, ia = F.si, wa = F.sw, M = BMV;
      for (let i = 0; i < n; i++) {
        M.fill(0);
        for (let k = 0; k < 4; k++) {
          const w = wa[i * 4 + k]; if (w === 0) continue;
          const o = ia[i * 4 + k] * 12;
          for (let e = 0; e < 12; e++) M[e] += BM[o + e] * w;
        }
        const x = pa[i * 3], y = pa[i * 3 + 1], z = pa[i * 3 + 2];
        const X = M[0] * x + M[3] * y + M[6] * z + M[9], Y = M[1] * x + M[4] * y + M[7] * z + M[10], Z = M[2] * x + M[5] * y + M[8] * z + M[11];
        wp[i * 3] = X; wp[i * 3 + 1] = Y; wp[i * 3 + 2] = Z;
        if (X < x0) x0 = X; if (X > x1) x1 = X; if (Y < y0) y0 = Y; if (Y > y1) y1 = Y; if (Z < z0) z0 = Z; if (Z > z1) z1 = Z;
        if (na) {
          const a = na[i * 3], b = na[i * 3 + 1], c = na[i * 3 + 2];
          const nx = M[0] * a + M[3] * b + M[6] * c, ny = M[1] * a + M[4] * b + M[7] * c, nz = M[2] * a + M[5] * b + M[8] * c;
          const l = Math.hypot(nx, ny, nz) || 1; wn[i * 3] = nx / l; wn[i * 3 + 1] = ny / l; wn[i * 3 + 2] = nz / l;
        }
      }
      baked.push({ mesh, wp, wn, uv: F.uv, col: F.col, idx: F.idx, n });
    }
    if (!baked.length) return null;
    return { baked, box: new THREE.Box3(V(x0, y0, z0), V(x1, y1, z1)) };
  }
  // chia tam giác của các khối đã chụp vào nhiều mảnh theo own(cx,cy,cz) → số mảnh; ghi thẳng vào mảng số
  split(baked, K, own) {
    const parts = []; for (let k = 0; k < K; k++) parts.push([]);
    for (const b of baked) {
      const tri = b.idx ? b.idx.length / 3 : b.n / 3, ow = new Uint8Array(tri), cnt = new Int32Array(K), wp = b.wp, I = b.idx;
      for (let t = 0; t < tri; t++) {
        const ia = I ? I[t * 3] : t * 3, ib = I ? I[t * 3 + 1] : t * 3 + 1, ic = I ? I[t * 3 + 2] : t * 3 + 2;
        const k = own((wp[ia * 3] + wp[ib * 3] + wp[ic * 3]) / 3, (wp[ia * 3 + 1] + wp[ib * 3 + 1] + wp[ic * 3 + 1]) / 3, (wp[ia * 3 + 2] + wp[ib * 3 + 2] + wp[ic * 3 + 2]) / 3);
        ow[t] = k; cnt[k]++;
      }
      const out = [];
      for (let k = 0; k < K; k++) out.push(cnt[k] ? { mesh: b.mesh, pos: new Float32Array(cnt[k] * 9), nor: new Float32Array(cnt[k] * 9), uv: b.uv ? new Float32Array(cnt[k] * 6) : null, col: b.col ? new Float32Array(cnt[k] * 9) : null, o: 0 } : null);
      for (let t = 0; t < tri; t++) {
        const P = out[ow[t]];
        for (let j = 0; j < 3; j++) {
          const v = I ? I[t * 3 + j] : t * 3 + j, o = P.o++;
          P.pos[o * 3] = wp[v * 3]; P.pos[o * 3 + 1] = wp[v * 3 + 1]; P.pos[o * 3 + 2] = wp[v * 3 + 2];
          P.nor[o * 3] = b.wn[v * 3]; P.nor[o * 3 + 1] = b.wn[v * 3 + 1]; P.nor[o * 3 + 2] = b.wn[v * 3 + 2];
          if (P.uv) { P.uv[o * 2] = b.uv[v * 2]; P.uv[o * 2 + 1] = b.uv[v * 2 + 1]; }
          if (P.col) { P.col[o * 3] = b.col[v * 3]; P.col[o * 3 + 1] = b.col[v * 3 + 1]; P.col[o * 3 + 2] = b.col[v * 3 + 2]; }
        }
      }
      for (let k = 0; k < K; k++) if (out[k]) parts[k].push(out[k]);
    }
    return parts;
  }
  // ---- khỉ bị xé đôi. cub: model khỉ (có xương), right: hướng ngang của quái, hands: [PalmL, PalmR] của quái (có thể null)
  kill(cub, right, hands, fwd) {
    this.lastN = 2;
    const bk = this.bake(cub); if (!bk) return;
    const { baked, box } = bk;
    const c0 = box.getCenter(V());
    const R = right.clone().setY(0).normalize();
    // 2) cắt đôi: tam giác theo trọng tâm, mép cắt lởm chởm
    const near = []; // đỉnh sát mặt cắt (để dựng mặt cắt)
    const w2 = V().crossVectors(R, UP).normalize();
    const sides = this.split(baked, 2, (x, y, z) => {
      const cx = x - c0.x, cy = y - c0.y, cz = z - c0.z;
      const d = cx * R.x + cz * R.z + 0.035 * Math.sin(cy * 38) + 0.02 * Math.sin((cx * w2.x + cz * w2.z) * 51);
      if (Math.abs(d) < 0.04 && near.length < 4000) near.push(cx * w2.x + cz * w2.z, cy);
      return d >= 0 ? 0 : 1;
    });
    // 3) đường viền mặt cắt: bán kính theo từng góc
    const NA = 28, rad = new Float32Array(NA);
    for (let i = 0; i < near.length; i += 2) { const a = Math.atan2(near[i + 1], near[i]), r = Math.hypot(near[i], near[i + 1]); const k = ((a / (Math.PI * 2) + 1) % 1 * NA) | 0; rad[k] = Math.max(rad[k], r); }
    let avg = 0, cnt = 0; for (const r of rad) if (r > 0) { avg += r; cnt++; } avg = cnt ? avg / cnt : 0.25;
    for (let i = 0; i < NA; i++) if (rad[i] <= 0) rad[i] = avg * 0.8;
    // 4) dựng hai nửa
    const handP = hands ? hands.map(h => h ? h.getWorldPosition(V()) : null) : [null, null];
    while (this.halves.length + 2 > MAXHALF) { const h = this.halves.shift(); this.root.remove(h.g); if (h.pool) this.root.remove(h.pool); h.g.traverse(o => { if (o.geometry) o.geometry.dispose(); }); }
    for (let s = 0; s < 2; s++) {
      const sg = s === 0 ? 1 : -1;
      const g = new THREE.Group(); g.position.copy(c0);
      const { samples } = this.piece(sides[s], c0, 37, g);
      // mặt cắt đỏ thịt, mép hồng, giữa sẫm; xương sống trắng và ruột lòi ra
      const cap = this.capGeo(rad, NA, sg);
      const capM = new THREE.Mesh(cap, this.capMat);
      // trục của mặt cắt: z quay ra ngoài vết cắt, y lên trên (nửa bên kia lật x trong capGeo để viền khớp thân)
      v1.copy(R).multiplyScalar(-sg); v2.crossVectors(UP, v1); mA.makeBasis(v2, UP, v1); capM.quaternion.setFromRotationMatrix(mA);
      g.add(capM);
      const spine = new THREE.Mesh(new THREE.CylinderGeometry(0.035, 0.03, 0.7 * (avg * 2.2), 6), this.boneMat);
      spine.position.copy(w2).multiplyScalar(-avg * 0.35).addScaledVector(R, -sg * 0.015); g.add(spine);
      for (let k = 0; k < 4; k++) { // xương sườn gãy chĩa ra
        const rb = new THREE.Mesh(new THREE.CylinderGeometry(0.012, 0.008, rf(0.08, 0.16), 4), this.boneMat);
        rb.position.copy(w2).multiplyScalar(rf(-0.2, 0.2) * avg * 2).setY(rf(-0.1, 0.25) * avg * 2).addScaledVector(R, -sg * rf(0.02, 0.06));
        rb.quaternion.setFromUnitVectors(UP, v2.copy(R).multiplyScalar(-sg).addScaledVector(UP, rf(-0.5, 0.5)).normalize()); g.add(rb);
      }
      for (let k = 0; k < 2 + ((Math.random() * 2) | 0); k++) { // ruột
        const pts = [V().set(rf(-0.3, 0.3) * avg, rf(-0.4, 0.2) * avg, 0)];
        for (let j = 1; j < 5; j++) { const p = pts[j - 1].clone(); p.x += rf(-0.06, 0.06); p.y -= rf(0.03, 0.08); p.z += sg * rf(0.02, 0.07) * (j < 3 ? 1 : 0.3); pts.push(p); }
        const wpts = pts.map(p => V().copy(w2).multiplyScalar(p.x).setY(p.y).addScaledVector(R, -sg * Math.abs(p.z) - (sg * 0.0)));
        const tube = new THREE.Mesh(new THREE.TubeGeometry(new THREE.CatmullRomCurve3(wpts), 16, rf(0.018, 0.03), 6, false), this.gutMat); g.add(tube);
      }
      this.root.add(g);
      // nửa này đi theo bàn tay quái gần nhất trong lúc bị kéo
      const side = V().copy(R).multiplyScalar(sg);
      let hi = -1, hd = 1e9;
      handP.forEach((hp, i) => { if (!hp) return; const d = v1.copy(hp).sub(c0).dot(side); if (-d < hd) { hd = -d; hi = i; } });
      const h = {
        g, s: sg, side, hand: hi >= 0 ? hands[hi] : null, held: 0.32, off: hi >= 0 ? c0.clone().sub(handP[hi]) : V(),
        vel: V(), ang: V(), samples, rad: avg, rest: false, restT: 0, pool: null, poolS: 0, sprayT: 2.2, ground: false, fy: null, ty: 0, cap: capM,
      };
      // tốc độ lúc buông tay: văng sang hai bên, lên cao, ra trước mặt quái
      h.vel.copy(side).multiplyScalar(rf(2.2, 3.2)).addScaledVector(UP, rf(1.8, 3)).addScaledVector(fwd || ZP, rf(0.6, 1.8));
      h.ang.copy(fwd || ZP).multiplyScalar(sg * rf(5, 8)).add(V(rf(-2, 2), rf(-3, 3), rf(-2, 2)));
      this.halves.push(h);
    }
    // 5) máu nổ tung tại chỗ xé, thịt vụn
    const fy = this.floorAt(c0);
    for (let i = 0; i < 160; i++) {
      const sgn = Math.random() < 0.5 ? 1 : -1;
      v1.copy(R).multiplyScalar(sgn * rf(1, 5)).addScaledVector(UP, rf(0.5, 5.5)).add(v2.set(rf(-1.8, 1.8), 0, rf(-1.8, 1.8)));
      this.particle(v3.copy(c0).addScaledVector(R, sgn * rf(0, 0.12)), v1, rf(0.014, 0.05), fy, 0.3);
    }
    for (let i = 0; i < 9; i++) this.chunk(c0, V().copy(R).multiplyScalar((Math.random() < 0.5 ? 1 : -1) * rf(1, 3.5)).addScaledVector(UP, rf(1.5, 4)).add(v2.set(rf(-1, 1), 0, rf(-1, 1))), rf(0.03, 0.07), fy);
    for (let i = 0; i < 6; i++) this.decal(v1.set(c0.x + rf(-0.6, 0.6), fy, c0.z + rf(-0.6, 0.6)), UP, rf(0.18, 0.45), 1);
  }
  // ---- khỉ bị chém nát: thân vỡ thành nhiều mảnh văng tung toé, máu bắn khắp nơi. dir: hướng nhát chém
  shred(cub, dir) { this.smash(cub, { dir, K: 9 }); }
  // vòng 10: bóp nát trong nắm tay quái. Xác vỡ vụn, mảnh rơi lả tả từ nắm tay, máu ứa ra và chảy ròng ròng
  crush(cub, hand) {
    this.smash(cub, { K: 14, out: [0.2, 1.3], fwd: [0, 0], up: [-0.6, 1.2], nP: 170, pOut: [0.4, 2.4], pUp: [-1, 2.2], nC: 26, nD: 8, dR: 0.5, hand, held: 0.16, spin: 6 });
    if (hand) this.drips.push({ bone: hand, t: 2.2 });
  }
  // vòng 10: đập xuống sàn. Xác bẹp dí, mảnh trượt ra xung quanh sát sàn, vũng máu lớn hình sao
  slam(cub, dir) {
    const c0 = this.smash(cub, { dir, K: 11, out: [2, 5.5], fwd: [0.5, 2], up: [0.3, 2.2], nP: 320, pOut: [1.5, 7], pUp: [0.2, 2.5], nC: 30, nD: 16, dR: 1.2, wallP: 0.55 });
    if (!c0) return;
    const fy = this.floorAt(c0);
    this.decal(v1.set(c0.x, fy, c0.z), UP, rf(0.7, 0.95), 0.3);
    for (let i = 0; i < 10; i++) { const a = rf(0, Math.PI * 2), r = rf(0.5, 1.6); this.decal(v1.set(c0.x + Math.cos(a) * r, fy, c0.z + Math.sin(a) * r), UP, rf(0.12, 0.35), 0.2, 1); }
  }
  // vòng 10: bị ném vào tường. p: chỗ đập, dir: hướng bay. Máu loang lên tường thành mảng lớn, chảy xuống; mảnh xác bật ra rơi xuống chân tường
  splat(cub, p, dir) {
    const D = V().copy(dir || ZP); if (D.lengthSq() < 1e-6) D.copy(ZP); D.normalize();
    const h = this.cast(v1.copy(p).addScaledVector(D, -0.6), D, 2.2);
    const n = h ? h.n.clone() : D.clone().negate(), wp = h ? h.p.clone() : p.clone();
    // mặt phẳng tường: hai trục u (ngang) và w (dọc)
    const u = V().crossVectors(UP, n); if (u.lengthSq() < 1e-4) u.set(1, 0, 0); u.normalize(); const w = V().crossVectors(n, u).normalize();
    this.smash(cub, { dir: n, K: 12, out: [0.8, 2.8], fwd: [1, 3], up: [0.2, 2.5], nP: 200, pOut: [0.5, 3], pUp: [0, 3], nC: 24, nD: 6, dR: 0.7, wallP: 0.15 });
    this.decal(wp, n, rf(0.75, 1.0), 0.25);
    for (let i = 0; i < 16; i++) {
      const a = rf(0, Math.PI * 2), r = rf(0.25, 1.3) * (i < 6 ? 0.6 : 1);
      v2.copy(wp).addScaledVector(u, Math.cos(a) * r).addScaledVector(w, Math.sin(a) * r * 0.8);
      this.decal(v2, n, rf(0.12, 0.38), 0.15, i % 3 === 0 ? rf(2.2, 4.5) : 1);
    }
    // giọt bắn toé ra từ chỗ đập theo mặt tường
    for (let i = 0; i < 120; i++) {
      const a = rf(0, Math.PI * 2);
      v1.copy(u).multiplyScalar(Math.cos(a) * rf(1, 6)).addScaledVector(w, Math.sin(a) * rf(1, 5)).addScaledVector(n, rf(0.5, 3.5));
      this.particle(v3.copy(wp).addScaledVector(n, 0.08), v1, rf(0.012, 0.045), null, 0.1);
    }
  }
  // chung cho các kiểu nát xác: chụp thân, chia K mảnh (Voronoi), cho mảnh bay theo tham số
  smash(cub, o = {}) {
    const K = o.K || 9;
    this.lastN = K;
    const bk = this.bake(cub, /guard|hair/i); if (!bk) return null;
    const { baked, box } = bk;
    const c0 = box.getCenter(V()), size = box.getSize(V());
    const D = V().copy(o.dir || ZP).setY(0); if (D.lengthSq() < 1e-6) D.set(rf(-1, 1), 0, rf(-1, 1)); D.normalize();
    const OUT = o.out || [2.2, 5.5], FWD = o.fwd || [1.5, 4.5], UPV = o.up || [2, 5.5];
    const seeds = [];
    for (let i = 0; i < K; i++) seeds.push(V().set(c0.x + rf(-0.5, 0.5) * size.x, c0.y + rf(-0.5, 0.5) * size.y, c0.z + rf(-0.5, 0.5) * size.z));
    const SX = new Float32Array(K * 3); seeds.forEach((sd, k) => { SX[k * 3] = sd.x; SX[k * 3 + 1] = sd.y; SX[k * 3 + 2] = sd.z; });
    const parts = this.split(baked, K, (x, y, z) => {
      let best = 0, bd = 1e9;
      for (let k = 0; k < K; k++) { const dx = SX[k * 3] - x, dy = SX[k * 3 + 1] - y, dz = SX[k * 3 + 2] - z, d = dx * dx + dy * dy + dz * dz; if (d < bd) { bd = d; best = k; } }
      return best;
    });
    while (this.halves.length + K > MAXHALF) { const h = this.halves.shift(); this.root.remove(h.g); if (h.pool) this.root.remove(h.pool); h.g.traverse(m => { if (m.geometry) m.geometry.dispose(); }); }
    const handP = o.hand ? o.hand.getWorldPosition(V()) : null;
    for (let k = 0; k < K; k++) {
      if (!parts[k].length) continue;
      const sc = seeds[k], g = new THREE.Group(); g.position.copy(sc);
      const { samples, rad } = this.piece(parts[k], sc, 23, g);
      const meat = new THREE.Mesh(new THREE.DodecahedronGeometry(Math.min(0.12, rad * 0.45), 0), this.gutMat); meat.scale.set(1, 0.7, 1.2); g.add(meat);
      if (Math.random() < 0.5) { const bn = new THREE.Mesh(new THREE.CylinderGeometry(0.014, 0.01, rf(0.08, 0.18), 4), this.boneMat); bn.rotation.set(rf(0, 3), rf(0, 3), rf(0, 3)); g.add(bn); }
      this.root.add(g);
      const out = V().subVectors(sc, c0); out.y *= 0.4; if (out.lengthSq() < 1e-4) out.set(rf(-1, 1), 0, rf(-1, 1)); out.normalize();
      const h = {
        g, s: 1, side: out.clone(), hand: o.held && o.hand ? o.hand : null, held: o.held || 0, off: handP ? sc.clone().sub(handP).multiplyScalar(0.5) : V(), vel: V(), ang: V(), samples, rad: Math.max(0.05, rad * 0.6), rest: false, restT: 0,
        pool: null, poolS: k < 3 ? 0 : 1, sprayT: rf(1, 2.4), ground: false, fy: null, ty: 0, cap: null,
      };
      h.vel.copy(out).multiplyScalar(rf(OUT[0], OUT[1])).addScaledVector(D, rf(FWD[0], FWD[1])).addScaledVector(UP, rf(UPV[0], UPV[1]));
      const sp = o.spin || 14; h.ang.set(rf(-sp, sp), rf(-sp, sp), rf(-sp, sp));
      this.halves.push(h);
    }
    const fy = this.floorAt(c0), PO = o.pOut || [1, 6], PU = o.pUp || [0.3, 6.5];
    for (let i = 0; i < (o.nP || 280); i++) {
      v1.set(rf(-1, 1), 0, rf(-1, 1)).normalize().multiplyScalar(rf(PO[0], PO[1])).addScaledVector(D, rf(0, FWD[1])).addScaledVector(UP, rf(PU[0], PU[1]));
      this.particle(v3.set(c0.x + rf(-0.15, 0.15), c0.y + rf(-0.2, 0.2), c0.z + rf(-0.15, 0.15)), v1, rf(0.014, 0.055), fy, o.wallP ?? 0.2);
    }
    for (let i = 0; i < (o.nC || 22); i++) this.chunk(c0, V(rf(-1, 1), 0, rf(-1, 1)).normalize().multiplyScalar(rf(1, 4.5) * (OUT[1] / 5.5)).addScaledVector(D, rf(0, FWD[1] * 0.7)).addScaledVector(UP, rf(Math.max(0, UPV[0]), Math.max(0.6, UPV[1]))), rf(0.025, 0.07), fy);
    const dR = o.dR || 0.9;
    for (let i = 0; i < (o.nD ?? 10); i++) this.decal(v1.set(c0.x + rf(-dR, dR) + D.x * rf(0, 1.2), fy, c0.z + rf(-dR, dR) + D.z * rf(0, 1.2)), UP, rf(0.2, 0.55), 1);
    return c0;
  }
  // vòng 10: nhổ một cánh tay khỉ (side 'L' hoặc 'R'). Trả về khối cánh tay (gốc ở bàn tay, trục +Y chỉ về vai) để quái cầm.
  limb(cub, side) {
    const bk = this.bake(cub, /guard|hair|hard.?hat|star.?scarf/i); if (!bk) return null;
    const re = new RegExp('^(Arm|Forearm|Palm|Thumb|ThumbTip|Index|IndexTip|Middle|MiddleTip|Outer|OuterTip)' + side + '$');
    const B = cub.userData.bones || {};
    const sh = B['Arm' + side] ? B['Arm' + side].getWorldPosition(V()) : null, pa = B['Palm' + side] ? B['Palm' + side].getWorldPosition(V()) : null;
    if (!sh || !pa) return null;
    const parts = [];
    for (const b of bk.baked) {
      const F = flat(b.mesh.geometry); if (!F) continue;
      const bones = b.mesh.skeleton.bones, isArm = bones.map(x => re.test(x.name));
      const tri = b.idx ? b.idx.length / 3 : b.n / 3, I = b.idx, keep = [];
      for (let t = 0; t < tri; t++) {
        let wsum = 0;
        for (let j = 0; j < 3; j++) { const v = I ? I[t * 3 + j] : t * 3 + j; for (let q = 0; q < 4; q++) { const wq = F.sw[v * 4 + q]; if (wq > 0 && isArm[F.si[v * 4 + q]]) wsum += wq; } }
        if (wsum > 1.5) keep.push(t);
      }
      if (!keep.length) continue;
      const P = { mesh: b.mesh, pos: new Float32Array(keep.length * 9), nor: new Float32Array(keep.length * 9), uv: b.uv ? new Float32Array(keep.length * 6) : null, col: b.col ? new Float32Array(keep.length * 9) : null };
      let o = 0;
      for (const t of keep) for (let j = 0; j < 3; j++, o++) {
        const v = I ? I[t * 3 + j] : t * 3 + j;
        P.pos.set([b.wp[v * 3], b.wp[v * 3 + 1], b.wp[v * 3 + 2]], o * 3); P.nor.set([b.wn[v * 3], b.wn[v * 3 + 1], b.wn[v * 3 + 2]], o * 3);
        if (P.uv) P.uv.set([b.uv[v * 2], b.uv[v * 2 + 1]], o * 2);
        if (P.col) P.col.set([b.col[v * 3], b.col[v * 3 + 1], b.col[v * 3 + 2]], o * 3);
      }
      parts.push(P);
    }
    if (!parts.length) return null;
    // xoay khối để trục từ bàn tay tới vai là +Y
    const g = new THREE.Group(), inner = new THREE.Group(); g.add(inner);
    const { samples, rad } = this.piece(parts, pa, 7, inner);
    const ax = V().subVectors(sh, pa); const len = ax.length() || 0.3; ax.divideScalar(len);
    inner.quaternion.setFromUnitVectors(ax, UP);
    // đầu vai: mặt rách đỏ thịt, xương trắng chĩa ra
    const stump = new THREE.Mesh(new THREE.SphereGeometry(0.055, 8, 6), this.gutMat); stump.position.set(0, len, 0); stump.scale.set(1, 0.6, 1); g.add(stump);
    const bone = new THREE.Mesh(new THREE.CylinderGeometry(0.016, 0.012, 0.12, 5), this.boneMat); bone.position.set(0.01, len + 0.05, 0); g.add(bone);
    for (let i = 0; i < 2; i++) { const t = new THREE.Mesh(new THREE.TubeGeometry(new THREE.CatmullRomCurve3([V(rf(-0.02, 0.02), len, 0), V(rf(-0.05, 0.05), len + 0.06, rf(-0.04, 0.04)), V(rf(-0.07, 0.07), len + rf(0.08, 0.13), rf(-0.06, 0.06))]), 6, 0.01, 4, false), this.gutMat); g.add(t); }
    g.userData.len = len; g.userData.samples = samples.map(sv => sv.clone().applyQuaternion(inner.quaternion)); g.userData.rad = Math.max(0.06, rad * 0.4);
    // máu phụt ở vai khỉ
    this.burst(sh, V(rf(-0.5, 0.5), 0.6, rf(-0.5, 0.5)).normalize(), 70);
    return g;
  }
  // vòng 10: vứt cánh tay xuống sàn: rơi và nằm lại như các mảnh xác khác
  dropLimb(g, vel) {
    g.updateMatrixWorld(true);
    const p = g.getWorldPosition(V()), q = g.getWorldQuaternion(new THREE.Quaternion());
    if (g.parent) g.parent.remove(g);
    g.position.copy(p); g.quaternion.copy(q); g.scale.setScalar(1); this.root.add(g);
    while (this.halves.length + 1 > MAXHALF) { const h = this.halves.shift(); this.root.remove(h.g); if (h.pool) this.root.remove(h.pool); }
    const samples = (g.userData.samples || []).map(sv => sv.clone());
    this.halves.push({ g, s: 1, side: V(1, 0, 0), hand: null, held: 0, off: V(), vel: vel ? vel.clone() : V(rf(-1, 1), 1.5, rf(-1, 1)), ang: V(rf(-6, 6), rf(-6, 6), rf(-6, 6)), samples, rad: g.userData.rad || 0.08, rest: false, restT: 0, pool: null, poolS: 0.6, sprayT: 0.6, ground: false, fy: null, ty: 0, cap: null });
  }
  // gộp các phần của một mảnh xác thành MỘT khối (mỗi vật liệu một nhóm) + một khối mặt trong:
  // trước đây mỗi mảnh tạo hàng chục khối riêng nên mỗi nhát chém làm game khựng lại
  piece(list, off, every, g) {
    const byMat = new Map(); let nV = 0;
    for (const part of list) {
      if (!part.pos.length) continue;
      const m0 = Array.isArray(part.mesh.material) ? part.mesh.material[0] : part.mesh.material;
      const op = !(m0.transparent || m0.alphaTest > 0);
      let e = byMat.get(m0); if (!e) { e = { m: m0, op, parts: [] }; byMat.set(m0, e); }
      e.parts.push(part); nV += part.pos.length / 3;
    }
    if (!nV) return { samples: [], rad: 0 };
    const ents = [...byMat.values()].sort((a, b) => (b.op ? 1 : 0) - (a.op ? 1 : 0));
    const hasUV = list.some(p => p.uv), hasC = list.some(p => p.col);
    const pa = new Float32Array(nV * 3), na = new Float32Array(nV * 3), ua = hasUV ? new Float32Array(nV * 2) : null, ca = hasC ? new Float32Array(nV * 3).fill(1) : null;
    const geo = new THREE.BufferGeometry(), mats = [], samples = [];
    let v = 0, opN = 0, rad = 0;
    for (const e of ents) {
      const st = v;
      for (const part of e.parts) {
        const P = part.pos, N = part.nor, U = part.uv, C = part.col, n = P.length / 3;
        if (U && ua) ua.set(U, v * 2);
        if (C && ca) ca.set(C, v * 3);
        na.set(N, v * 3);
        for (let i = 0; i < n; i++, v++) {
          const x = P[i * 3] - off.x, y = P[i * 3 + 1] - off.y, z = P[i * 3 + 2] - off.z;
          pa[v * 3] = x; pa[v * 3 + 1] = y; pa[v * 3 + 2] = z;
          const r = x * x + y * y + z * z; if (r > rad) rad = r;
          if (v % every === 0) samples.push(new THREE.Vector3(x, y, z));
        }
      }
      geo.addGroup(st, v - st, mats.length); mats.push(e.m);
      if (e.op) opN = v;
    }
    const pA = new THREE.BufferAttribute(pa, 3), nA = new THREE.BufferAttribute(na, 3);
    geo.setAttribute('position', pA); geo.setAttribute('normal', nA);
    if (ua) geo.setAttribute('uv', new THREE.BufferAttribute(ua, 2));
    if (ca) geo.setAttribute('color', new THREE.BufferAttribute(ca, 3));
    geo.boundingSphere = new THREE.Sphere(new THREE.Vector3(), Math.sqrt(rad) + 0.01);
    g.add(new THREE.Mesh(geo, mats));
    if (opN > 0) { // mặt trong đỏ thịt: dùng chung đỉnh, chỉ vẽ phần không trong suốt
      const ig = new THREE.BufferGeometry(); ig.setAttribute('position', pA); ig.setAttribute('normal', nA); ig.setDrawRange(0, opN); ig.boundingSphere = geo.boundingSphere;
      g.add(new THREE.Mesh(ig, this.inMat));
    }
    return { samples, rad: Math.sqrt(rad) };
  }
  // mặt cắt: hình quạt theo đường viền, màu thịt từ giữa ra mép
  capGeo(rad, NA, sg) {
    const pos = [0, 0, 0], col = [0.18, 0.0, 0.0], idx = [];
    for (let i = 0; i < NA; i++) {
      const a = (i + 0.5) / NA * Math.PI * 2, r = rad[i] * rf(0.82, 0.98), cx = Math.cos(a) * sg, sy = Math.sin(a);
      const mid = 0.55 * r;
      pos.push(cx * mid, sy * mid, rf(0, 0.02));
      col.push(0.42, 0.03, 0.03);
      pos.push(cx * r, sy * r, rf(-0.01, 0.01));
      col.push(0.75, 0.3, 0.26);
    }
    for (let i = 0; i < NA; i++) {
      const a = 1 + i * 2, b = 1 + ((i + 1) % NA) * 2;
      idx.push(0, a, b, a, a + 1, b + 1, a, b + 1, b);
    }
    const g = new THREE.BufferGeometry();
    g.setAttribute('position', new THREE.Float32BufferAttribute(pos, 3)); g.setAttribute('color', new THREE.Float32BufferAttribute(col, 3)); g.setIndex(idx); g.computeVertexNormals();
    return g;
  }
  // máu phun ở cổ khi bị cắn (chế độ Lây nhiễm), hoặc vết thương bất kỳ
  burst(p, dir, n = 90) {
    for (let i = 0; i < n; i++) { v1.copy(dir).multiplyScalar(rf(1, 4)).add(v2.set(rf(-2, 2), rf(0.5, 4), rf(-2, 2))); this.particle(p, v1, rf(0.012, 0.04)); }
    const fy = this.floorAt(p);
    for (let i = 0; i < 3; i++) this.decal(v1.set(p.x + rf(-0.5, 0.5), fy, p.z + rf(-0.5, 0.5)), UP, rf(0.12, 0.3), 1);
  }
  particle(p, vel, size, fy, wallP = 0.45) {
    if (this.parts.length >= MAXP) this.parts.shift();
    const q = { p: p.clone(), v: vel.clone(), s: size, fy: 0, wall: null, trav: 0 };
    q.fy = fy != null ? fy : this.floorAt(p);
    // một số giọt bay về phía tường thì dính lên tường
    if (Math.random() < wallP) { wD.set(q.v.x, 0, q.v.z); const l = wD.length(); if (l > 0.5) { wD.divideScalar(l); const h = this.cast(q.p, wD, 6); if (h) q.wall = { d: h.d, n: h.n }; } }
    this.parts.push(q);
  }
  chunk(p, vel, size, fy) {
    if (this.chunks.length >= MAXC) this.chunks.shift();
    this.chunks.push({ p: p.clone(), v: vel.clone(), s: size, rot: new THREE.Euler(rf(0, 6), rf(0, 6), rf(0, 6)), av: V().set(rf(-9, 9), rf(-9, 9), rf(-9, 9)), fy: fy != null ? fy : this.floorAt(p), rest: false });
  }
  decal(p, n, size, grow = 0, stretch = 1) {
    const i = this.dNext; this.dNext = (this.dNext + 1) % MAXD;
    const d = this.decals[i] || (this.decals[i] = { p: V(), q: new THREE.Quaternion(), s: 0, t: 0, grow: 0, st: 1 });
    d.p.copy(p).addScaledVector(n, 0.012 + Math.random() * 0.006);
    q1.setFromUnitVectors(ZP, n); q2.setFromAxisAngle(ZP, Math.random() * Math.PI * 2); d.q.copy(q1).multiply(q2);
    if (stretch !== 1) { // vệt chảy dọc tường: kéo dài theo chiều xuống
      q1.setFromUnitVectors(ZP, n); v1.set(0, -1, 0).applyQuaternion(q1.clone().invert()); const a = Math.atan2(v1.y, v1.x) - Math.PI / 2; q2.setFromAxisAngle(ZP, a); d.q.copy(q1).multiply(q2);
      d.p.y -= size * (stretch - 1) * 0.5;
    }
    d.s = size; d.st = stretch; d.t = 0; d.grow = grow;
    if (this.dMesh.count < MAXD) this.dMesh.count = Math.max(this.dMesh.count, i + 1);
    this.setDecal(i);
  }
  setDecal(i) {
    const d = this.decals[i], k = d.grow ? Math.min(1, 0.25 + d.t / d.grow * 0.75) : 1;
    v1.set(d.s * k, d.s * k * d.st, 1);
    m4.compose(d.p, d.q, v1); this.dMesh.setMatrixAt(i, m4); this.dMesh.instanceMatrix.needsUpdate = true;
  }

  // ---- mỗi khung hình
  tick(dt) {
    dt = Math.min(dt, 0.05); this.t += dt;
    const G = 18;
    // hai nửa xác
    for (const h of this.halves) {
      if (h.held > 0 && h.hand) {
        // còn trong tay quái: bị kéo giãn ra hai bên
        h.held -= dt; h.hand.getWorldPosition(v1);
        const k = 1 - Math.exp(-dt * 18); v1.add(h.off).addScaledVector(h.side, 0.15 * (1 - h.held / 0.32)); h.g.position.lerp(v1, k);
        h.g.rotateOnWorldAxis(v2.copy(h.side).cross(UP).normalize(), -h.s * dt * 1.6);
        if (Math.random() < 0.7) this.spray(h, 3);
        continue;
      }
      if (h.rest) { this.growPool(h, dt); if (h.sprayT > 0) { h.sprayT -= dt; if (Math.random() < h.sprayT * 0.2) this.spray(h, 1); } continue; }
      h.vel.y -= G * dt;
      // đụng tường thì bật lại
      v1.set(h.vel.x, 0, h.vel.z); const sp = v1.length();
      if (sp > 0.2) { v1.divideScalar(sp); const hit = this.cast(h.g.position, v1, h.rad + sp * dt + 0.05); if (hit) { const vn = h.vel.dot(hit.n); if (vn < 0) { h.vel.addScaledVector(hit.n, -1.4 * vn); h.vel.multiplyScalar(0.6); this.decal(hit.p, hit.n, rf(0.25, 0.45), 0, rf(1.6, 2.6)); this.sfx('splat', h.g.position); } } }
      h.g.position.addScaledVector(h.vel, dt);
      const al = h.ang.length(); if (al > 1e-3) h.g.rotateOnWorldAxis(v2.copy(h.ang).divideScalar(al), al * dt);
      // điểm thấp nhất của nửa xác
      if (h.fy == null || Math.random() < 0.2) h.fy = this.floorAt(h.g.position);
      h.g.updateMatrixWorld(true);
      let minY = 1e9; for (const s of h.samples) { v3.copy(s).applyMatrix4(h.g.matrixWorld); if (v3.y < minY) minY = v3.y; }
      if (!h.samples.length) minY = h.g.position.y - h.rad;
      if (minY < h.fy) {
        h.g.position.y += h.fy - minY;
        if (h.vel.y < -1.5) { this.sfx(h.ground ? 'splat' : 'thump', h.g.position); for (let i = 0; i < 18; i++) this.particle(h.g.position, v1.set(rf(-2, 2), rf(0.5, 2.5), rf(-2, 2)), rf(0.012, 0.03)); this.decal(v1.set(h.g.position.x, h.fy, h.g.position.z), UP, rf(0.3, 0.55), 0.4); }
        h.vel.y = -h.vel.y * 0.25; h.vel.x *= 0.55; h.vel.z *= 0.55; h.ang.multiplyScalar(0.5); h.ground = true;
        if (Math.abs(h.vel.y) < 0.6 && Math.hypot(h.vel.x, h.vel.z) < 0.4) { h.restT += dt; if (h.restT > 0.25) { h.rest = true; h.vel.set(0, 0, 0); h.ty = h.fy; } }
      } else h.restT = 0;
      if (h.g.position.y < h.fy - 5) h.rest = true;
      // vệt máu nhỏ giọt theo đường bay
      if (Math.random() < 0.6) this.spray(h, 1);
    }
    // máu ứa ra từ nắm tay / cánh tay đang cầm
    for (let i = this.drips.length - 1; i >= 0; i--) {
      const d = this.drips[i]; d.t -= dt; if (d.t <= 0 || !d.bone || !d.bone.parent) { this.drips.splice(i, 1); continue; }
      if (Math.random() < Math.min(1, d.t) * (d.rate || 0.9)) { (d.obj || d.bone).getWorldPosition(v3); if (d.off) v3.add(d.off); this.particle(v3, v1.set(rf(-0.4, 0.4), rf(-1.5, 0.3), rf(-0.4, 0.4)), rf(0.01, 0.026), null, 0); }
    }
    // giọt máu
    let n = 0;
    for (let i = this.parts.length - 1; i >= 0; i--) {
      const q = this.parts[i];
      q.v.y -= G * dt; const dx = q.v.x * dt, dz = q.v.z * dt;
      q.p.x += dx; q.p.y += q.v.y * dt; q.p.z += dz; q.trav += Math.hypot(dx, dz);
      if (q.wall && q.trav >= q.wall.d - 0.02 && q.p.y > q.fy + 0.05) {
        this.decal(q.p, q.wall.n, q.s * rf(3, 6), 0, Math.random() < 0.5 ? rf(2, 4) : 1); this.parts.splice(i, 1); continue;
      }
      if (q.p.y <= q.fy) { q.p.y = q.fy; if (Math.random() < 0.75) this.decal(q.p, UP, q.s * rf(2.5, 5.5), 0.15); this.parts.splice(i, 1); continue; }
    }
    for (const q of this.parts) { if (n >= MAXP) break; v1.setScalar(q.s); v2.copy(q.v).normalize(); q1.setFromUnitVectors(UP, v2); v1.y *= 1.8; m4.compose(q.p, q1, v1); this.pMesh.setMatrixAt(n++, m4); }
    this.pMesh.count = n; this.pMesh.instanceMatrix.needsUpdate = true;
    // thịt vụn
    let c = 0;
    for (const k of this.chunks) {
      if (!k.rest) {
        k.v.y -= G * dt; k.p.addScaledVector(k.v, dt); k.rot.x += k.av.x * dt; k.rot.y += k.av.y * dt; k.rot.z += k.av.z * dt;
        if (k.p.y - k.s <= k.fy) { k.p.y = k.fy + k.s * 0.6; if (k.v.y < -2) { k.v.y *= -0.3; k.v.x *= 0.5; k.v.z *= 0.5; this.decal(v1.set(k.p.x, k.fy, k.p.z), UP, k.s * rf(3, 5), 0.2); } else { k.rest = true; } }
      }
      q1.setFromEuler(k.rot); v1.set(k.s, k.s * 0.7, k.s * 1.2); m4.compose(k.p, q1, v1); this.cMesh.setMatrixAt(c++, m4);
    }
    this.cMesh.count = c; this.cMesh.instanceMatrix.needsUpdate = true;
    // vết loang đang lan
    for (let i = 0; i < this.decals.length; i++) { const d = this.decals[i]; if (d && d.grow && d.t < d.grow) { d.t += dt; this.setDecal(i); } }
  }
  // máu phụt từ vết cắt của một nửa
  spray(h, n) {
    h.g.updateMatrixWorld(true);
    v3.set(0, 0, 0).applyMatrix4(h.g.matrixWorld);
    if (h.cap) v2.set(0, 0, 1).applyQuaternion(h.cap.quaternion).applyQuaternion(h.g.quaternion); else v2.set(rf(-1, 1), rf(0.2, 1), rf(-1, 1)).normalize();
    const pulse = 0.6 + 0.4 * Math.max(0, Math.sin(this.t * 9));
    for (let i = 0; i < n; i++) { v1.copy(v2).multiplyScalar(rf(1.2, 3.2) * pulse).add(v3.clone().set(rf(-0.6, 0.6), rf(0, 1.2), rf(-0.6, 0.6))).add(h.vel.clone().multiplyScalar(0.5)); this.particle(v3, v1, rf(0.01, 0.028)); }
  }
  // vũng máu loang dần dưới nửa xác
  growPool(h, dt) {
    if (h.poolS >= 1) return;
    if (!h.pool) {
      h.pool = new THREE.Mesh(blotchGeo(), this.poolMat); h.pool.rotation.x = -Math.PI / 2; h.pool.rotation.z = Math.random() * 6;
      h.pool.position.set(h.g.position.x, h.ty + 0.016, h.g.position.z); h.pool.scale.setScalar(0.01); this.root.add(h.pool);
    }
    h.poolS = Math.min(1, h.poolS + dt / 5);
    const s = 0.15 + (1 - Math.pow(1 - h.poolS, 2)) * (0.55 + h.rad);
    h.pool.scale.setScalar(s);
  }
  sfx(n, p) { if (this.onSfx) this.onSfx(n, p); }
  // cho góc quay khi chết: điểm giữa hai nửa xác mới nhất
  lastCenter(out) { const hs = this.halves.slice(-(this.lastN || 2)); if (!hs.length) return null; out.set(0, 0, 0); for (const h of hs) out.add(h.g.position); return out.divideScalar(hs.length); }
}
