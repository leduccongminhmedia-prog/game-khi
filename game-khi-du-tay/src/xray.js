// Nhìn xuyên tường: viền trắng quanh khỉ (cho quái lúc chuông kêu) và bóng đỏ mờ của quái (cho khỉ).
// Mỗi phần thân có thêm 3 lớp dùng chung khung xương: lớp đánh dấu (không vẽ màu, chỉ ghi stencil),
// lớp viền (phồng ra một chút, chỉ vẽ ngoài vùng đã đánh dấu) và lớp bóng (chỉ vẽ phần bị tường che).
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
function layer(src, mat, order) {
  const m = src.isSkinnedMesh ? new THREE.SkinnedMesh(src.geometry, mat) : new THREE.Mesh(src.geometry, mat);
  if (src.isSkinnedMesh) { m.bindMode = src.bindMode; m.bind(src.skeleton, src.bindMatrix); }
  m.renderOrder = order; m.frustumCulled = false; m.visible = false; m.userData.xray = true;
  src.add(m);
  return m;
}
// gắn các lớp vào một nhân vật; skip: các vật đi kèm không cần (ná, sao choáng)
export function addXray(o, skip = []) {
  const no = new Set(); for (const s of skip) if (s) s.traverse(x => no.add(x));
  const list = [];
  o.updateMatrixWorld(true);
  o.traverse(x => { if ((x.isMesh || x.isSkinnedMesh) && !x.isInstancedMesh && !no.has(x) && !x.userData.xray && x.geometry && x.geometry.attributes.position) list.push(x); });
  const xr = { mask: [], line: [], ghost: [], mode: 'none', a: 0 };
  const sc = new THREE.Vector3();
  for (const x of list) {
    x.getWorldScale(sc); const s = Math.max(1e-4, (Math.abs(sc.x) + Math.abs(sc.y) + Math.abs(sc.z)) / 3);
    xr.mask.push(layer(x, mats().mask, 980));
    xr.line.push(layer(x, lineMat(W / s), 981));
    xr.ghost.push(layer(x, mats().ghost, 982));
  }
  o.userData.xr = xr;
  return xr;
}
// mode: 'none' | 'line' (viền trắng) | 'ghost' (bóng đỏ); a: độ đậm 0..1
export function setXray(o, mode, a = 1) {
  const xr = o.userData.xr; if (!xr) return;
  if (xr.mode !== mode) {
    xr.mode = mode;
    for (const m of xr.mask) m.visible = mode === 'line';
    for (const m of xr.line) m.visible = mode === 'line';
    for (const m of xr.ghost) m.visible = mode === 'ghost';
  }
  if (mode === 'line' && Math.abs(xr.a - a) > 0.01) { xr.a = a; for (const m of xr.line) m.material.opacity = 0.95 * a; }
}
