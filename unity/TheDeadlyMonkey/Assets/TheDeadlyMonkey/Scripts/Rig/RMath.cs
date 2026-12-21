// Toán xoay và ma trận theo đúng quy ước three.js (bản web), để phần cử động khung xương chuyển sang giữ nguyên kết quả.
// Toạ độ ở đây là toạ độ của luật chơi (giống three.js). Chỉ đổi sang toạ độ Unity ở bước cuối (xem GlbUnity).
// Không phụ thuộc UnityEngine.
using System;
using System.Collections.Generic;
using TDM.Core;

namespace TDM.Rig
{
    public struct Q
    {
        public float x, y, z, w;
        public Q(float x, float y, float z, float w) { this.x = x; this.y = y; this.z = z; this.w = w; }
        public static readonly Q Identity = new Q(0, 0, 0, 1);
        public static Q AxisAngle(V3 a, float ang) { float h = ang / 2, s = MathF.Sin(h); return new Q(a.x * s, a.y * s, a.z * s, MathF.Cos(h)); }
        public static Q AxisX(float a) => new Q(MathF.Sin(a / 2), 0, 0, MathF.Cos(a / 2));
        public static Q AxisY(float a) => new Q(0, MathF.Sin(a / 2), 0, MathF.Cos(a / 2));
        // Euler như three.js Quaternion.setFromEuler
        public static Q Euler(float x, float y, float z, string order = "XYZ")
        {
            float c1 = MathF.Cos(x / 2), c2 = MathF.Cos(y / 2), c3 = MathF.Cos(z / 2), s1 = MathF.Sin(x / 2), s2 = MathF.Sin(y / 2), s3 = MathF.Sin(z / 2);
            switch (order)
            {
                case "YXZ": return new Q(s1 * c2 * c3 + c1 * s2 * s3, c1 * s2 * c3 - s1 * c2 * s3, c1 * c2 * s3 - s1 * s2 * c3, c1 * c2 * c3 + s1 * s2 * s3);
                case "ZXY": return new Q(s1 * c2 * c3 - c1 * s2 * s3, c1 * s2 * c3 + s1 * c2 * s3, c1 * c2 * s3 + s1 * s2 * c3, c1 * c2 * c3 - s1 * s2 * s3);
                case "ZYX": return new Q(s1 * c2 * c3 - c1 * s2 * s3, c1 * s2 * c3 + s1 * c2 * s3, c1 * c2 * s3 - s1 * s2 * c3, c1 * c2 * c3 + s1 * s2 * s3);
                case "YZX": return new Q(s1 * c2 * c3 + c1 * s2 * s3, c1 * s2 * c3 + s1 * c2 * s3, c1 * c2 * s3 - s1 * s2 * c3, c1 * c2 * c3 - s1 * s2 * s3);
                case "XZY": return new Q(s1 * c2 * c3 - c1 * s2 * s3, c1 * s2 * c3 - s1 * c2 * s3, c1 * c2 * s3 + s1 * s2 * c3, c1 * c2 * c3 + s1 * s2 * s3);
                default: return new Q(s1 * c2 * c3 + c1 * s2 * s3, c1 * s2 * c3 - s1 * c2 * s3, c1 * c2 * s3 + s1 * s2 * c3, c1 * c2 * c3 - s1 * s2 * s3);
            }
        }
        // three: a.multiply(b) = a*b
        public static Q operator *(Q a, Q b) => new Q(
            a.x * b.w + a.w * b.x + a.y * b.z - a.z * b.y,
            a.y * b.w + a.w * b.y + a.z * b.x - a.x * b.z,
            a.z * b.w + a.w * b.z + a.x * b.y - a.y * b.x,
            a.w * b.w - a.x * b.x - a.y * b.y - a.z * b.z);
        public Q Inverse => new Q(-x, -y, -z, w);
        public Q Normalized { get { float l = MathF.Sqrt(x * x + y * y + z * z + w * w); return l < 1e-12f ? Identity : new Q(x / l, y / l, z / l, w / l); } }
        public V3 Rotate(V3 v)
        {
            float ix = w * v.x + y * v.z - z * v.y, iy = w * v.y + z * v.x - x * v.z, iz = w * v.z + x * v.y - y * v.x, iw = -x * v.x - y * v.y - z * v.z;
            return new V3(ix * w + iw * -x + iy * -z - iz * -y, iy * w + iw * -y + iz * -x - ix * -z, iz * w + iw * -z + ix * -y - iy * -x);
        }
        public static Q FromUnitVectors(V3 f, V3 t)
        {
            float r = V3.Dot(f, t) + 1; Q q;
            if (r < 1e-8f) { r = 0; q = MathF.Abs(f.x) > MathF.Abs(f.z) ? new Q(-f.y, f.x, 0, r) : new Q(0, -f.z, f.y, r); }
            else q = new Q(f.y * t.z - f.z * t.y, f.z * t.x - f.x * t.z, f.x * t.y - f.y * t.x, r);
            return q.Normalized;
        }
        public static Q FromRotationMatrix(M4 m)
        {
            var te = m.e; return FromRotation(te[0], te[4], te[8], te[1], te[5], te[9], te[2], te[6], te[10]);
        }
        // bản 48: ba trục (cột của ma trận xoay) → Q, không tạo M4 tạm (trước đây mỗi khớp tay chân mỗi khung tạo một M4 + mảng 16 số)
        public static Q FromBasis(V3 x, V3 y, V3 z) => FromRotation(x.x, y.x, z.x, x.y, y.y, z.y, x.z, y.z, z.z);
        public static Q FromRotation(float m11, float m12, float m13, float m21, float m22, float m23, float m31, float m32, float m33)
        {
            float tr = m11 + m22 + m33;
            if (tr > 0) { float s = 0.5f / MathF.Sqrt(tr + 1); return new Q((m32 - m23) * s, (m13 - m31) * s, (m21 - m12) * s, 0.25f / s); }
            if (m11 > m22 && m11 > m33) { float s = 2 * MathF.Sqrt(1 + m11 - m22 - m33); return new Q(0.25f * s, (m12 + m21) / s, (m13 + m31) / s, (m32 - m23) / s); }
            if (m22 > m33) { float s = 2 * MathF.Sqrt(1 + m22 - m11 - m33); return new Q((m12 + m21) / s, 0.25f * s, (m23 + m32) / s, (m13 - m31) / s); }
            { float s = 2 * MathF.Sqrt(1 + m33 - m11 - m22); return new Q((m13 + m31) / s, (m23 + m32) / s, 0.25f * s, (m21 - m12) / s); }
        }
        // như three.js Quaternion.slerp
        public static Q Slerp(Q a, Q b, float t)
        {
            if (t <= 0) return a; if (t >= 1) return b;
            float x = a.x, y = a.y, z = a.z, w = a.w;
            float cosH = w * b.w + x * b.x + y * b.y + z * b.z;
            Q r;
            if (cosH < 0) { r = new Q(-b.x, -b.y, -b.z, -b.w); cosH = -cosH; } else r = b;
            if (cosH >= 1) return a;
            float sqrSin = 1 - cosH * cosH;
            if (sqrSin <= 1.1920929e-7f)
            {
                float s = 1 - t;
                return new Q(s * x + t * r.x, s * y + t * r.y, s * z + t * r.z, s * w + t * r.w).Normalized;
            }
            float sinH = MathF.Sqrt(sqrSin), hT = MathF.Atan2(sinH, cosH), ra = MathF.Sin((1 - t) * hT) / sinH, rb = MathF.Sin(t * hT) / sinH;
            return new Q(x * ra + r.x * rb, y * ra + r.y * rb, z * ra + r.z * rb, w * ra + r.w * rb);
        }
        public override string ToString() => $"({x:0.000},{y:0.000},{z:0.000},{w:0.000})";
    }

    // ma trận 4x4 cột chính như three.js (e[0..3] là cột 1)
    public class M4
    {
        public readonly float[] e = new float[16];
        public M4() { e[0] = e[5] = e[10] = e[15] = 1; }
        public M4(float[] src) { Array.Copy(src, e, 16); }
        public M4 Copy(M4 o) { Array.Copy(o.e, e, 16); return this; }
        public M4 Clone() => new M4(e);
        public M4 Identity() { Array.Clear(e, 0, 16); e[0] = e[5] = e[10] = e[15] = 1; return this; }
        public M4 Compose(V3 p, Q q, V3 s)
        {
            float x = q.x, y = q.y, z = q.z, w = q.w, x2 = x + x, y2 = y + y, z2 = z + z;
            float xx = x * x2, xy = x * y2, xz = x * z2, yy = y * y2, yz = y * z2, zz = z * z2, wx = w * x2, wy = w * y2, wz = w * z2;
            e[0] = (1 - (yy + zz)) * s.x; e[1] = (xy + wz) * s.x; e[2] = (xz - wy) * s.x; e[3] = 0;
            e[4] = (xy - wz) * s.y; e[5] = (1 - (xx + zz)) * s.y; e[6] = (yz + wx) * s.y; e[7] = 0;
            e[8] = (xz + wy) * s.z; e[9] = (yz - wx) * s.z; e[10] = (1 - (xx + yy)) * s.z; e[11] = 0;
            e[12] = p.x; e[13] = p.y; e[14] = p.z; e[15] = 1; return this;
        }
        public void Decompose(out V3 p, out Q q, out V3 s)
        {
            float sx = new V3(e[0], e[1], e[2]).Length, sy = new V3(e[4], e[5], e[6]).Length, sz = new V3(e[8], e[9], e[10]).Length;
            if (Det() < 0) sx = -sx;
            p = new V3(e[12], e[13], e[14]);
            float ix = 1 / sx, iy = 1 / sy, iz = 1 / sz; // bản 48: không Clone() ma trận (đỡ rác mỗi khung)
            q = Q.FromRotation(e[0] * ix, e[4] * iy, e[8] * iz, e[1] * ix, e[5] * iy, e[9] * iz, e[2] * ix, e[6] * iy, e[10] * iz); s = new V3(sx, sy, sz);
        }
        public float Det()
        {
            float n11 = e[0], n12 = e[4], n13 = e[8], n14 = e[12], n21 = e[1], n22 = e[5], n23 = e[9], n24 = e[13], n31 = e[2], n32 = e[6], n33 = e[10], n34 = e[14], n41 = e[3], n42 = e[7], n43 = e[11], n44 = e[15];
            return n41 * (+n14 * n23 * n32 - n13 * n24 * n32 - n14 * n22 * n33 + n12 * n24 * n33 + n13 * n22 * n34 - n12 * n23 * n34)
                + n42 * (+n11 * n23 * n34 - n11 * n24 * n33 + n14 * n21 * n33 - n13 * n21 * n34 + n13 * n24 * n31 - n14 * n23 * n31)
                + n43 * (+n11 * n24 * n32 - n11 * n22 * n34 - n14 * n21 * n32 + n12 * n21 * n34 + n14 * n22 * n31 - n12 * n24 * n31)
                + n44 * (-n13 * n22 * n31 - n11 * n23 * n32 + n11 * n22 * n33 + n13 * n21 * n32 - n12 * n21 * n33 + n12 * n23 * n31);
        }
        public static M4 Mul(M4 a, M4 b, M4 r = null)
        {
            r ??= new M4(); var ae = a.e; var be = b.e; var t = mulTmp ??= new float[16]; // bản 48: mảng tạm dùng lại (trước đây mỗi phép nhân tạo một mảng: hàng nghìn lần mỗi khung)
            for (int i = 0; i < 4; i++) for (int j = 0; j < 4; j++)
                {
                    float s = 0; for (int k = 0; k < 4; k++) s += ae[k * 4 + i] * be[j * 4 + k];
                    t[j * 4 + i] = s;
                }
            Array.Copy(t, r.e, 16); return r;
        }
        [ThreadStatic] static float[] mulTmp;
        public M4 Inverse() => InverseTo(new M4());
        public M4 InverseTo(M4 r)
        {
            var te = e; var me = r.e;
            float n11 = te[0], n21 = te[1], n31 = te[2], n41 = te[3], n12 = te[4], n22 = te[5], n32 = te[6], n42 = te[7], n13 = te[8], n23 = te[9], n33 = te[10], n43 = te[11], n14 = te[12], n24 = te[13], n34 = te[14], n44 = te[15];
            float t11 = n23 * n34 * n42 - n24 * n33 * n42 + n24 * n32 * n43 - n22 * n34 * n43 - n23 * n32 * n44 + n22 * n33 * n44;
            float t12 = n14 * n33 * n42 - n13 * n34 * n42 - n14 * n32 * n43 + n12 * n34 * n43 + n13 * n32 * n44 - n12 * n33 * n44;
            float t13 = n13 * n24 * n42 - n14 * n23 * n42 + n14 * n22 * n43 - n12 * n24 * n43 - n13 * n22 * n44 + n12 * n23 * n44;
            float t14 = n14 * n23 * n32 - n13 * n24 * n32 - n14 * n22 * n33 + n12 * n24 * n33 + n13 * n22 * n34 - n12 * n23 * n34;
            float det = n11 * t11 + n21 * t12 + n31 * t13 + n41 * t14;
            if (det == 0) { Array.Clear(me, 0, 16); return r; }
            float di = 1 / det;
            me[0] = t11 * di; me[1] = (n24 * n33 * n41 - n23 * n34 * n41 - n24 * n31 * n43 + n21 * n34 * n43 + n23 * n31 * n44 - n21 * n33 * n44) * di;
            me[2] = (n22 * n34 * n41 - n24 * n32 * n41 + n24 * n31 * n42 - n21 * n34 * n42 - n22 * n31 * n44 + n21 * n32 * n44) * di;
            me[3] = (n23 * n32 * n41 - n22 * n33 * n41 - n23 * n31 * n42 + n21 * n33 * n42 + n22 * n31 * n43 - n21 * n32 * n43) * di;
            me[4] = t12 * di; me[5] = (n13 * n34 * n41 - n14 * n33 * n41 + n14 * n31 * n43 - n11 * n34 * n43 - n13 * n31 * n44 + n11 * n33 * n44) * di;
            me[6] = (n14 * n32 * n41 - n12 * n34 * n41 - n14 * n31 * n42 + n11 * n34 * n42 + n12 * n31 * n44 - n11 * n32 * n44) * di;
            me[7] = (n12 * n33 * n41 - n13 * n32 * n41 + n13 * n31 * n42 - n11 * n33 * n42 - n12 * n31 * n43 + n11 * n32 * n43) * di;
            me[8] = t13 * di; me[9] = (n14 * n23 * n41 - n13 * n24 * n41 - n14 * n21 * n43 + n11 * n24 * n43 + n13 * n21 * n44 - n11 * n23 * n44) * di;
            me[10] = (n12 * n24 * n41 - n14 * n22 * n41 + n14 * n21 * n42 - n11 * n24 * n42 - n12 * n21 * n44 + n11 * n22 * n44) * di;
            me[11] = (n13 * n22 * n41 - n12 * n23 * n41 - n13 * n21 * n42 + n11 * n23 * n42 + n12 * n21 * n43 - n11 * n22 * n43) * di;
            me[12] = t14 * di; me[13] = (n13 * n24 * n31 - n14 * n23 * n31 + n14 * n21 * n33 - n11 * n24 * n33 - n13 * n21 * n34 + n11 * n23 * n34) * di;
            me[14] = (n14 * n22 * n31 - n12 * n24 * n31 - n14 * n21 * n32 + n11 * n24 * n32 + n12 * n21 * n34 - n11 * n22 * n34) * di;
            me[15] = (n12 * n23 * n31 - n13 * n22 * n31 + n13 * n21 * n32 - n11 * n23 * n32 - n12 * n21 * n33 + n11 * n22 * n33) * di;
            return r;
        }
        public V3 Point(V3 v) { float w = 1 / (e[3] * v.x + e[7] * v.y + e[11] * v.z + e[15]); return new V3((e[0] * v.x + e[4] * v.y + e[8] * v.z + e[12]) * w, (e[1] * v.x + e[5] * v.y + e[9] * v.z + e[13]) * w, (e[2] * v.x + e[6] * v.y + e[10] * v.z + e[14]) * w); }
        public V3 Dir(V3 v) => new V3(e[0] * v.x + e[4] * v.y + e[8] * v.z, e[1] * v.x + e[5] * v.y + e[9] * v.z, e[2] * v.x + e[6] * v.y + e[10] * v.z);
        public static M4 Basis(V3 x, V3 y, V3 z) { var m = new M4(); var t = m.e; t[0] = x.x; t[1] = x.y; t[2] = x.z; t[4] = y.x; t[5] = y.y; t[6] = y.z; t[8] = z.x; t[9] = z.y; t[10] = z.z; return m; }
        public static M4 RotY(float a) { var m = new M4(); float c = MathF.Cos(a), s = MathF.Sin(a); m.e[0] = c; m.e[2] = -s; m.e[8] = s; m.e[10] = c; return m; }
        public M4 SetPosition(float x, float y, float z) { e[12] = x; e[13] = y; e[14] = z; return this; }
        public V3 Position => new V3(e[12], e[13], e[14]);
    }

    // một nút trong cây (như Object3D của three.js)
    public class RNode
    {
        public string name; public RNode parent; public readonly List<RNode> children = new List<RNode>();
        public V3 pos; public Q rot = Q.Identity; public V3 scale = new V3(1, 1, 1);
        public readonly M4 world = new M4(); readonly M4 local = new M4();
        public bool visible = true, isBone, scaled; public int index = -1; public object tag;
        public RNode(string n) { name = n; }
        public void Add(RNode c) { if (c.parent != null) c.parent.children.Remove(c); c.parent = this; children.Add(c); }
        public M4 Local() => local.Compose(pos, rot, scale);
        // cập nhật ma trận thế giới của nút này và mọi nút con (như updateMatrixWorld(true))
        public void UpdateWorld()
        {
            if (parent == null) world.Copy(Local()); else M4.Mul(parent.world, Local(), world);
            foreach (var c in children) c.UpdateWorld();
        }
        // cập nhật từ gốc xuống nút này, không đụng nút con (như updateWorldMatrix(true, false))
        public void UpdateUp()
        {
            if (parent != null) parent.UpdateUp();
            if (parent == null) world.Copy(Local()); else M4.Mul(parent.world, Local(), world);
        }
        public V3 WorldPos() { UpdateUp(); return world.Position; }
        public Q WorldQuat() { UpdateUp(); world.Decompose(out _, out var q, out _); return q; }
        public V3 WorldScale() { UpdateUp(); world.Decompose(out _, out _, out var s); return s; }
        [ThreadStatic] static M4 invTmp;
        public V3 WorldToLocal(V3 p) { UpdateUp(); return world.InverseTo(invTmp ??= new M4()).Point(p); } // bản 48: không tạo ma trận mới mỗi lần
        public V3 LocalToWorld(V3 p) { UpdateUp(); return world.Point(p); }
        public void Traverse(Action<RNode> f) { f(this); foreach (var c in children) c.Traverse(f); }
        public RNode Find(string n) { if (name == n) return this; foreach (var c in children) { var r = c.Find(n); if (r != null) return r; } return null; }
    }
}
