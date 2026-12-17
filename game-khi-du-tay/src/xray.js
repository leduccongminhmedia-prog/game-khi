// Nhìn xuyên tường: viền trắng quanh khỉ (cho quái lúc chuông kêu) và bóng đỏ mờ của quái (cho khỉ).
// Mỗi nhân vật có một bản thân gộp (lông, mặt, tay gộp làm một lưới, dùng chung khung xương), vẽ 3 lớp:
// lớp đánh dấu (không vẽ màu, chỉ ghi stencil), lớp viền (phồng ra một chút, chỉ vẽ ngoài vùng đã
// đánh dấu) và lớp bóng (chỉ vẽ phần bị tường che). Gộp lại nên mỗi lớp chỉ tốn 1 lần vẽ cho mỗi
// nhân vật thay vì vài chục: chuông kêu không làm giật máy nữa.
import * as THREE from 'three';

const W = 0.045; // độ dày viền, mét
let base = null;
function mats() {
  if (base) return base;
  const mask = new THREE.MeshBasicMaterial({ colorWrite: false, depthTest: false, depthWrite: false, fog: false, stencilWrite: true, stencilRef: 1, stencilFunc: THREE.AlwaysStencilFunc, stencilZPass: THREE.ReplaceStencilOp });
  const line = new THREE.MeshBasicMaterial({ color: 0xffffff, transparent: true, opacity: 0.95, depthTest: false, depthWrite: false, fog: false, toneMapped: false, stencilWrite: true, stencilRef: 1, stencilFunc: THREE.NotEqualStencilFunc });
  const ghost = new THREE.MeshBasicMaterial({ color: 0xff2414, transparent: true, opacity: 0.3, depthTest: true, depthWrite: false, depthFunc: THREE.GreaterDepth, fog: false, toneMapped: false });
  base = { mask, line, ghost };
  return base;
}
// lớp viền phồng theo pháp tuyến, tính trong hệ toạ độ của lưới trước khi uốn theo xương
function lineMat(k) {
  const m = mats().line.clone();
  m.onBeforeCompile = sh => {
    sh.uniforms.uInfl = { value: k };
    sh.vertexShader = 'uniform float uInfl;\n' + sh.vertexShader.replace('#include <begin_vertex>', '#include <begin_vertex>\ntransformed += normal * uInfl;');
  };
  m.customProgramCacheKey = () => 'xray-line';
  return m;
}
const SKIP = /hat|scarf|hair|nap|tuft/i;
const _m = new THREE.Matrix4(), _n = new THREE.Matrix3(), _v = new THREE.Vector3();
const near = (a, b) => !!a && !!b && a.elements.every((e, j) => Math.abs(e - b.elements[j]) < 1e-4);
// gộp các lưới có khung xương của nhân vật thành một lưới; trả về null nếu không gộp được
function mergeBody(list) {
  const skinned = list.filter(x => x.isSkinnedMesh && x.skeleton);
  if (!skinned.length) return null;
  let parts = skinned.filter(x => !SKIP.test(x.name) && !SKIP.test(x.parent ? x.parent.name : ''));
  if (!parts.length) parts = skinned;
  const b0 = parts.reduce((a, b) => (b.geometry.attributes.position.count > a.geometry.attributes.position.count ? b : a));
  const bones = b0.skeleton.bones, bi = new Map(bones.map((b, i) => [b, i]));
  const fits = x => x === b0 || x.skeleton.bones.every((b, i) => bi.has(b) && near(x.skeleton.boneInverses[i], b0.skeleton.boneInverses[bi.get(b)]));
  parts = parts.filter(fits);
  let nV = 0, nI = 0;
  for (const x of parts) { const g = x.geometry; if (!g.attributes.skinIndex || !g.attributes.normal) return null; nV += g.attributes.position.count; nI += g.index ? g.index.count : g.attributes.position.count; }
  const P = new Float32Array(nV * 3), Nn = new Float32Array(nV * 3), SI = new Uint16Array(nV * 4), SW = new Float32Array(nV * 4), I = new Uint32Array(nI);
  const inv0 = new THREE.Matrix4().copy(b0.bindMatrix).invert();
  let vo = 0, io = 0;
  for (const x of parts) {
    const g = x.geometry, pa = g.attributes.position, na = g.attributes.normal, sa = g.attributes.skinIndex, wa = g.attributes.skinWeight;
    _m.multiplyMatrices(inv0, x.bindMatrix); _n.getNormalMatrix(_m);
    const remap = x.skeleton.bones.map(b => bi.get(b));
    for (let i = 0; i < pa.count; i++) {
      _v.fromBufferAttribute(pa, i).applyMatrix4(_m); P[(vo + i) * 3] = _v.x; P[(vo + i) * 3 + 1] = _v.y; P[(vo + i) * 3 + 2] = _v.z;
      _v.fromBufferAttribute(na, i).applyMatrix3(_n).normalize(); Nn[(vo + i) * 3] = _v.x; Nn[(vo + i) * 3 + 1] = _v.y; Nn[(vo + i) * 3 + 2] = _v.z;
      for (let c = 0; c < 4; c++) { SI[(vo + i) * 4 + c] = remap[sa.getComponent(i, c)] || 0; SW[(vo + i) * 4 + c] = wa.getComponent(i, c); }
    }
    if (g.index) for (let i = 0; i < g.index.count; i++) I[io + i] = g.index.getX(i) + vo;
    else for (let i = 0; i < pa.count; i++) I[io + i] = vo + i;
    vo += pa.count; io += g.index ? g.index.count : pa.count;
  }
  const geo = new THREE.BufferGeometry();
  geo.setAttribute('position', new THREE.BufferAttribute(P, 3)); geo.setAttribute('normal', new THREE.BufferAttribute(Nn, 3));
  geo.setAttribute('skinIndex', new THREE.BufferAttribute(SI, 4)); geo.setAttribute('skinWeight', new THREE.BufferAttribute(SW, 4));
  geo.setIndex(new THREE.BufferAttribute(I, 1));
  geo.userData.keep = true;
  return { geo, b0 };
}
function layer(parent, geo, b0, mat, order) {
  const m = b0 ? new THREE.SkinnedMesh(geo, mat) : new THREE.Mesh(geo, mat);
  if (b0) { m.bindMode = 'attached'; m.bind(b0.skeleton, b0.bindMatrix); }
  m.renderOrder = order; m.frustumCulled = false; m.visible = false; m.userData.xray = true;
  parent.add(m);
  return m;
}
// gắn các lớp vào một nhân vật; skip: các vật đi kèm không cần (ná, sao choáng)
export function addXray(o, skip = []) {
  const no = new Set(); for (const s of skip) if (s) s.traverse(x => no.add(x));
  const list = [];
  o.updateMatrixWorld(true);
  o.traverse(x => { if ((x.isMesh || x.isSkinnedMesh) && !x.isInstancedMesh && !no.has(x) && !x.userData.xray && x.geometry && x.geometry.attributes.position) list.push(x); });
  const xr = { mask: [], line: [], ghost: [], mode: 'none', a: 0, body: list, hidden: null };
  const sc = new THREE.Vector3();
  const mb = mergeBody(list);
  if (mb) {
    // lưới gộp nằm thẳng dưới nhân vật (bindMode 'attached' tự bù vị trí), không phụ thuộc lưới gốc
    mb.b0.getWorldScale(sc); const s = Math.max(1e-4, (Math.abs(sc.x) + Math.abs(sc.y) + Math.abs(sc.z)) / 3);
    xr.mask.push(layer(o, mb.geo, mb.b0, mats().mask, 980));
    xr.line.push(layer(o, mb.geo, mb.b0, lineMat(W / s), 981));
    xr.ghost.push(layer(o, mb.geo, mb.b0, mats().ghost, 982));
  } else {
    for (const x of list) {
      x.getWorldScale(sc); const s = Math.max(1e-4, (Math.abs(sc.x) + Math.abs(sc.y) + Math.abs(sc.z)) / 3);
      for (const [k, mt, ord] of [['mask', mats().mask, 980], ['line', lineMat(W / s), 981], ['ghost', mats().ghost, 982]]) {
        const m = x.isSkinnedMesh ? new THREE.SkinnedMesh(x.geometry, mt) : new THREE.Mesh(x.geometry, mt);
        if (x.isSkinnedMesh) { m.bindMode = x.bindMode; m.bind(x.skeleton, x.bindMatrix); }
        m.renderOrder = ord; m.frustumCulled = false; m.visible = false; m.userData.xray = true;
        x.add(m); xr[k].push(m);
      }
    }
  }
  o.userData.xr = xr;
  return xr;
}
// mode: 'none' | 'line' (viền trắng) | 'ghost' (bóng đỏ); a: độ đậm 0..1
// far: nhân vật ở ngoài tầm sương, thân thật không cần vẽ (chỉ vẽ lớp xuyên tường)
export function setXray(o, mode, a = 1, far = false) {
  const xr = o.userData.xr; if (!xr) return;
  if (xr.mode !== mode) {
    xr.mode = mode;
    for (const m of xr.mask) m.visible = mode === 'line';
    for (const m of xr.line) m.visible = mode === 'line';
    for (const m of xr.ghost) m.visible = mode === 'ghost';
  }
  const hide = far && mode !== 'none' && xr.mask[0] && xr.mask[0].parent === o;
  if (hide && !xr.hidden) { xr.hidden = xr.body.filter(m => m.visible); for (const m of xr.hidden) m.visible = false; }
  else if (!hide && xr.hidden) { for (const m of xr.hidden) m.visible = true; xr.hidden = null; }
  if (mode === 'line' && Math.abs(xr.a - a) > 0.01) { xr.a = a; for (const m of xr.line) m.material.opacity = 0.95 * a; }
}
// cho máy dịch sẵn shader của các lớp (gọi lúc vào ván): bật tạm mọi lớp rồi tắt lại
export function xrayAll(o, on) {
  const xr = o.userData.xr; if (!xr) return;
  for (const k of ['mask', 'line', 'ghost']) for (const m of xr[k]) m.visible = on ? true : (k === 'ghost' ? xr.mode === 'ghost' : xr.mode === 'line');
}
