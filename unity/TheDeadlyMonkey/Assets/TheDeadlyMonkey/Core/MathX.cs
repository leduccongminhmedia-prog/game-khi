// Toán cơ bản cho lõi luật chơi. Không dùng UnityEngine để chạy được cả trong Unity lẫn máy chủ .NET.
using System;

namespace TDM.Core
{
    [Serializable]
    public struct V3
    {
        public float x, y, z;
        public V3(float x, float y, float z) { this.x = x; this.y = y; this.z = z; }
        public static readonly V3 Zero = new V3(0, 0, 0);
        public static readonly V3 Up = new V3(0, 1, 0);
        public static readonly V3 Down = new V3(0, -1, 0);
        public static V3 operator +(V3 a, V3 b) => new V3(a.x + b.x, a.y + b.y, a.z + b.z);
        public static V3 operator -(V3 a, V3 b) => new V3(a.x - b.x, a.y - b.y, a.z - b.z);
        public static V3 operator -(V3 a) => new V3(-a.x, -a.y, -a.z);
        public static V3 operator *(V3 a, float s) => new V3(a.x * s, a.y * s, a.z * s);
        public static V3 operator *(float s, V3 a) => new V3(a.x * s, a.y * s, a.z * s);
        public static V3 operator /(V3 a, float s) => new V3(a.x / s, a.y / s, a.z / s);
        public float Length => MathF.Sqrt(x * x + y * y + z * z);
        public float LengthSq => x * x + y * y + z * z;
        public V3 Normalized { get { float l = Length; return l > 1e-9f ? this / l : Zero; } }
        public static float Dot(V3 a, V3 b) => a.x * b.x + a.y * b.y + a.z * b.z;
        public static V3 Cross(V3 a, V3 b) => new V3(a.y * b.z - a.z * b.y, a.z * b.x - a.x * b.z, a.x * b.y - a.y * b.x);
        public static float Dist(V3 a, V3 b) => (a - b).Length;
        public static V3 Lerp(V3 a, V3 b, float t) => a + (b - a) * t;
        public V3 WithY(float ny) => new V3(x, ny, z);
        public bool IsFinite => float.IsFinite(x) && float.IsFinite(y) && float.IsFinite(z);
        public override string ToString() => $"({x:0.00},{y:0.00},{z:0.00})";
    }

    public struct Box
    {
        public V3 min, max;
        public Box(V3 min, V3 max) { this.min = min; this.max = max; }
        public static Box FromCenter(float x, float y, float z, float w, float h, float d) => new Box(new V3(x - w / 2, y, z - d / 2), new V3(x + w / 2, y + h, z + d / 2));
        public V3 Center => (min + max) * 0.5f;
        public V3 Size => max - min;
        public Box Expand(float s) => new Box(min - new V3(s, s, s), max + new V3(s, s, s));
        public bool Contains(V3 p) => p.x >= min.x && p.x <= max.x && p.y >= min.y && p.y <= max.y && p.z >= min.z && p.z <= max.z;
        public V3 Clamp(V3 p) => new V3(MathX.Clamp(p.x, min.x, max.x), MathX.Clamp(p.y, min.y, max.y), MathX.Clamp(p.z, min.z, max.z));
        // tia vào hộp: trả về khoảng cách vào (hoặc 0 nếu gốc nằm trong); -1 nếu trượt
        public float RayEnter(V3 o, V3 d)
        {
            float t0 = 0, t1 = float.MaxValue;
            if (!Slab(o.x, d.x, min.x, max.x, ref t0, ref t1)) return -1;
            if (!Slab(o.y, d.y, min.y, max.y, ref t0, ref t1)) return -1;
            if (!Slab(o.z, d.z, min.z, max.z, ref t0, ref t1)) return -1;
            return t0;
        }
        static bool Slab(float o, float d, float a, float b, ref float t0, ref float t1)
        {
            if (MathF.Abs(d) < 1e-9f) return o >= a && o <= b;
            float ta = (a - o) / d, tb = (b - o) / d;
            if (ta > tb) { float t = ta; ta = tb; tb = t; }
            if (ta > t0) t0 = ta;
            if (tb < t1) t1 = tb;
            return t0 <= t1;
        }
    }

    public static class MathX
    {
        public const float PI = MathF.PI;
        public const float TAU = MathF.PI * 2f;
        public static float Clamp(float v, float a, float b) => v < a ? a : v > b ? b : v;
        public static int Clamp(int v, int a, int b) => v < a ? a : v > b ? b : v;
        public static float Lerp(float a, float b, float t) => a + (b - a) * t;
        public static float Hyp2(float x, float z) => MathF.Sqrt(x * x + z * z);
        public static float Hypot(float x, float y, float z) => MathF.Sqrt(x * x + y * y + z * z);
        public static float Smooth(float x) => x * x * (3 - 2 * x);
        // hiệu góc b - a trong khoảng [-PI, PI]
        public static float AngD(float a, float b)
        {
            float d = (b - a) % TAU;
            if (d > MathF.PI) d -= TAU;
            if (d < -MathF.PI) d += TAU;
            return d;
        }
        public static string MMSS(float t)
        {
            int s = Math.Max(0, (int)MathF.Ceiling(t));
            return (s / 60) + ":" + (s % 60).ToString("00");
        }
    }

    // Số ngẫu nhiên: mỗi luồng một bộ sinh (máy chủ có thể chạy nhiều phòng song song)
    public static class Rng
    {
        [ThreadStatic] static Random r;
        static Random R => r ??= new Random();
        public static void Seed(int s) { r = new Random(s); }
        public static float F() => (float)R.NextDouble();
        public static float F(float a) => F() * a;
        public static float F(float a, float b) => a + F() * (b - a);
        public static int I(int n) => n <= 0 ? 0 : R.Next(n);
        public static T Pick<T>(System.Collections.Generic.IList<T> a) => a[I(a.Count)];
        public static void Shuffle<T>(System.Collections.Generic.IList<T> a)
        {
            for (int i = a.Count - 1; i > 0; i--) { int j = I(i + 1); (a[i], a[j]) = (a[j], a[i]); }
        }
    }
}
