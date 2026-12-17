// Va chạm hình viên thuốc (capsule) với map BVH và các khối động (cổng)
import * as THREE from 'three';

const seg = new THREE.Line3(), box = new THREE.Box3(), triPt = new THREE.Vector3(), capPt = new THREE.Vector3(), dir = new THREE.Vector3();
const ray = new THREE.Ray(new THREE.Vector3(), new THREE.Vector3());
const q = new THREE.Vector3(), pp = new THREE.Vector3();

// c: {pos, vel, r, h}; trả về c.ground, c.wallN (Vector3 hoặc null), c.groundN
export function collide(world, c) {
  const bvh = world.bvh;
  seg.start.set(c.pos.x, c.pos.y + c.r, c.pos.z); seg.end.set(c.pos.x, c.pos.y + c.r + c.h, c.pos.z);
  let ground = false, gy = 0, wx = 0, wz = 0, nw = 0, ceil = false;
  for (let it = 0; it < 3; it++) {
    let moved = false;
    box.makeEmpty(); box.expandByPoint(seg.start); box.expandByPoint(seg.end);
    box.min.addScalar(-c.r); box.max.addScalar(c.r);
    bvh.shapecast({
      intersectsBounds: b => b.intersectsBox(box),
      intersectsTriangle: tri => {
        const d = tri.closestPointToSegment(seg, triPt, capPt);
        if (d < c.r) {
          if (d < 1e-5) { dir.copy(tri.getNormal(q)); if (dir.y < 0 && Math.abs(dir.y) > 0.7) dir.negate(); } else dir.copy(capPt).sub(triPt).divideScalar(d);
          const depth = c.r - d;
          seg.start.addScaledVector(dir, depth); seg.end.addScaledVector(dir, depth);
          if (dir.y > 0.45) { ground = true; gy = Math.max(gy, dir.y); }
          else if (dir.y < -0.6) ceil = true;
          else if (Math.abs(dir.y) < 0.45) { wx += dir.x; wz += dir.z; nw++; }
          moved = true;
        }
      }
    });
    // cổng đóng (hộp AABB)
    for (const g of world.blockers) {
      if (!g.on) continue;
      const cy = THREE.MathUtils.clamp((g.box.min.y + g.box.max.y) / 2, seg.start.y, seg.end.y);
      pp.set(seg.start.x, cy, seg.start.z); g.box.clampPoint(pp, q);
      const d = pp.distanceTo(q);
      if (d < c.r && d > 1e-5) { dir.copy(pp).sub(q).divideScalar(d); const depth = c.r - d; seg.start.addScaledVector(dir, depth); seg.end.addScaledVector(dir, depth); if (Math.abs(dir.y) < 0.5) { wx += dir.x; wz += dir.z; nw++; } else if (dir.y > 0.55) ground = true; moved = true; }
    }
    if (!moved) break;
  }
  c.pos.set(seg.start.x, seg.start.y - c.r, seg.start.z);
  c.ground = ground;
  if (ground && c.vel.y < 0) c.vel.y = 0;
  if (ceil && c.vel.y > 0) c.vel.y = 0;
  if (nw) {
    const l = Math.hypot(wx, wz) || 1; wx /= l; wz /= l;
    c.wallN = c.wallN || new THREE.Vector3(); c.wallN.set(wx, 0, wz);
    const vn = c.vel.x * wx + c.vel.z * wz;
    if (vn < 0) { c.vel.x -= wx * vn; c.vel.z -= wz * vn; }
  } else c.wallN = null;
}

// bước lên bậc thấp
export function stepUp(world, c, dx, dz, maxStep) {
  const l = Math.hypot(dx, dz); if (l < 0.01) return false;
  ray.origin.set(c.pos.x + dx / l * (c.r + 0.18), c.pos.y + maxStep + 0.05, c.pos.z + dz / l * (c.r + 0.18));
  ray.direction.set(0, -1, 0);
  const h = world.bvh.raycastFirst(ray, THREE.DoubleSide);
  if (!h || h.distance > maxStep + 0.04 || h.face.normal.y < 0.7) return false;
  const top = h.point.y; if (top - c.pos.y < 0.06) return false;
  // đủ chỗ trống phía trên?
  ray.origin.set(ray.origin.x, top + 0.05, ray.origin.z); ray.direction.set(0, 1, 0);
  const up = world.bvh.raycastFirst(ray, THREE.DoubleSide);
  if (up && up.distance < c.h + c.r * 2) return false;
  c.pos.y = top + 0.02; if (c.vel.y < 0) c.vel.y = 0;
  return true;
}

// tia nhìn thấy (không bị map che)
export function los(world, a, b) {
  dir.subVectors(b, a); const d = dir.length(); if (d < 0.01) return true;
  ray.origin.copy(a); ray.direction.copy(dir).divideScalar(d);
  const h = world.bvh.raycastFirst(ray, THREE.DoubleSide);
  if (h && h.distance < d - 0.05) return false;
  for (const g of world.blockers) if (g.on && ray.intersectsBox(g.box) && ray.origin.distanceTo(ray.intersectBox(g.box, q)) < d) return false;
  return true;
}
export function rayHit(world, o, dv, maxD) {
  ray.origin.copy(o); ray.direction.copy(dv);
  const h = world.bvh.raycastFirst(ray, THREE.DoubleSide);
  let d = h && h.distance < maxD ? h.distance : maxD;
  for (const g of world.blockers) if (g.on) { const p = ray.intersectBox(g.box, q); if (p) d = Math.min(d, o.distanceTo(p)); }
  return d;
}

// có đang nằm lọt trong khối đặc không (tia lên trên chạm mặt trong của khối)
export function insideSolid(world, p) {
  ray.origin.copy(p); ray.direction.set(0, 1, 0);
  const h = world.bvh.raycastFirst(ray, THREE.DoubleSide);
  if (!h || h.face.normal.y <= 0.5) return false;
  ray.direction.set(0, -1, 0);
  const g = world.bvh.raycastFirst(ray, THREE.DoubleSide);
  return !!g && g.face.normal.y < -0.5;
}
