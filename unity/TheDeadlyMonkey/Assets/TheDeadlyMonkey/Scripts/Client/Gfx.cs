// Đổi toạ độ và dựng lưới/vật liệu cho Unity.
// Luật chơi và khung xương dùng toạ độ như bản web (three.js, tay phải). Unity dùng tay trái, nên mọi thứ
// được lật theo trục X khi đưa sang Unity: vị trí (-x, y, z), quay (x, -y, -z, w), tam giác đảo chiều.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using TDM.Core;
using TDM.Rig;

namespace TDM.Client
{
    public static class Cv
    {
        public static Vector3 P(V3 v) => new Vector3(-v.x, v.y, v.z);
        public static Vector3 P(float x, float y, float z) => new Vector3(-x, y, z);
        public static V3 V(Vector3 v) => new V3(-v.x, v.y, v.z);
        public static Quaternion R(Q q) => new Quaternion(q.x, -q.y, -q.z, q.w);
        public static Quaternion Yaw(float yaw) => Quaternion.Euler(0, -yaw * Mathf.Rad2Deg, 0);
        // ma trận 4x4 kiểu three (cột chính) -> Unity, đã lật trục X hai phía
        public static Matrix4x4 M(float[] e)
        {
            var m = new Matrix4x4();
            for (int r = 0; r < 4; r++) for (int c = 0; c < 4; c++) { float s = (r == 0 ? -1 : 1) * (c == 0 ? -1 : 1); m[r, c] = e[c * 4 + r] * s; }
            return m;
        }
        public static Color Hex(int h, float a = 1) => new Color(((h >> 16) & 255) / 255f, ((h >> 8) & 255) / 255f, (h & 255) / 255f, a);
        public static void Apply(Transform t, RNode n)
        {
            // bản 48: một lời gọi cho vị trí + hướng; tỉ lệ chỉ đặt khi khác 1 (hoặc vừa trở về 1): đỡ ~1/3 số lời gọi vào Unity mỗi khung
            t.SetLocalPositionAndRotation(P(n.pos), R(n.rot));
            bool one = n.scale.x == 1 && n.scale.y == 1 && n.scale.z == 1;
            if (!one || n.scaled) { t.localScale = new Vector3(n.scale.x, n.scale.y, n.scale.z); n.scaled = !one; }
        }
    }

    // gom đỉnh theo toạ độ three rồi xuất ra Mesh của Unity (tự lật trục X và chiều tam giác)
    public class MeshB
    {
        public readonly List<Vector3> pos = new List<Vector3>(), nrm = new List<Vector3>();
        public readonly List<Vector2> uv = new List<Vector2>(); public readonly List<Color> col = new List<Color>();
        public readonly List<List<int>> subs = new List<List<int>> { new List<int>() };
        public int Count => pos.Count;
        public int V(V3 p, V3 n, float u = 0, float v = 0, Color? c = null)
        {
            pos.Add(new Vector3(-p.x, p.y, p.z)); nrm.Add(new Vector3(-n.x, n.y, n.z)); uv.Add(new Vector2(u, v)); col.Add(c ?? Color.white); return pos.Count - 1;
        }
        public void Tri(int a, int b, int c, int sub = 0) { while (subs.Count <= sub) subs.Add(new List<int>()); var l = subs[sub]; l.Add(a); l.Add(c); l.Add(b); }
        public void Quad(int a, int b, int c, int d, int sub = 0) { Tri(a, b, c, sub); Tri(a, c, d, sub); }
        public Mesh Build(string name = "mesh", bool bounds = true)
        {
            var m = new Mesh { name = name }; if (pos.Count > 65000) m.indexFormat = IndexFormat.UInt32;
            m.SetVertices(pos); m.SetNormals(nrm); m.SetUVs(0, uv); m.SetColors(col);
            m.subMeshCount = subs.Count; for (int i = 0; i < subs.Count; i++) m.SetTriangles(subs[i], i, false);
            if (bounds) m.RecalculateBounds(); return m;
        }
        // hộp: 4 mặt bên + mặt trên (+ mặt dưới), toạ độ three; x,z là tâm, y là đáy
        public void Box(float x, float y, float z, float w, float h, float d, Color c, bool top = true, bool bottom = false)
        {
            float x0 = x - w / 2, x1 = x + w / 2, z0 = z - d / 2, z1 = z + d / 2, y1 = y + h;
            void F(V3 a, V3 b, V3 cc, V3 dd, V3 n) { int i = V(a, n, 0, 0, c), j = V(b, n, 1, 0, c), k = V(cc, n, 1, 1, c), l = V(dd, n, 0, 1, c); Quad(i, j, k, l); }
            F(new V3(x1, y, z1), new V3(x1, y, z0), new V3(x1, y1, z0), new V3(x1, y1, z1), new V3(1, 0, 0));
            F(new V3(x0, y, z0), new V3(x0, y, z1), new V3(x0, y1, z1), new V3(x0, y1, z0), new V3(-1, 0, 0));
            F(new V3(x0, y, z1), new V3(x1, y, z1), new V3(x1, y1, z1), new V3(x0, y1, z1), new V3(0, 0, 1));
            F(new V3(x1, y, z0), new V3(x0, y, z0), new V3(x0, y1, z0), new V3(x1, y1, z0), new V3(0, 0, -1));
            if (top) F(new V3(x0, y1, z1), new V3(x1, y1, z1), new V3(x1, y1, z0), new V3(x0, y1, z0), new V3(0, 1, 0));
            if (bottom) F(new V3(x0, y, z0), new V3(x1, y, z0), new V3(x1, y, z1), new V3(x0, y, z1), new V3(0, -1, 0));
        }
    }

    public static class Mats
    {
        static Shader lit, xray;
        public static Shader LitShader => lit ? lit : (lit = Resources.Load<Shader>("shaders/TDMLit") ?? Shader.Find("TDM/Lit"));
        static Shader water; static Material waterM;
        // bản 42: vật liệu mặt nước (TDM/Water); không nạp được shader thì trả null (dùng vật liệu gốc)
        public static Material Water()
        {
            if (waterM) return waterM;
            if (!water) water = Resources.Load<Shader>("shaders/TDMWater") ?? Shader.Find("TDM/Water");
            if (!water || !water.isSupported) return null;
            waterM = new Material(water) { name = "water42" }; return waterM;
        }
        public static Shader XRayShader => xray ? xray : (xray = Resources.Load<Shader>("shaders/TDMXRay") ?? Shader.Find("TDM/XRay"));
        // màu c là sRGB (như số hex của bản web)
        public static Material Lit(Color c, Texture tex = null, bool vcol = false, bool lit = true, bool tone = true, bool fog = true, bool doubleSided = false)
        {
            var m = new Material(LitShader); m.SetColor("_Color", c); if (tex) m.SetTexture("_MainTex", tex);
            m.SetFloat("_VCol", vcol ? 1 : 0); m.SetFloat("_Lit", lit ? 1 : 0); m.SetFloat("_ToneMap", tone ? 1 : 0); m.SetFloat("_Fog", fog ? 1 : 0);
            m.SetFloat("_Cull", doubleSided ? 0 : 2);
            m.enableInstancing = true; // shader có multi_compile_instancing: nhiều vật cùng lưới + vật liệu (chuối, sao, đồ nhặt) gộp một lệnh vẽ
            return m;
        }
        public static Material Unlit(Color c, Texture tex = null, bool vcol = false, bool tone = false, bool fog = true) => Lit(c, tex, vcol, false, tone, fog);
        public static Material Transparent(Material m, bool additive = false, bool depthWrite = false, int queue = 3000)
        {
            m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha); m.SetFloat("_DstBlend", (float)(additive ? BlendMode.One : BlendMode.OneMinusSrcAlpha));
            m.SetFloat("_ZWrite", depthWrite ? 1 : 0); m.renderQueue = queue; return m;
        }
        public static void SetColorLinear(Material m, string k, float r, float g, float b, float a = 1) => m.SetVector(k, new Vector4(r, g, b, a));
        public static Material XRay(int mode)
        {
            var m = new Material(XRayShader);
            if (mode == 0) { m.SetColor("_Color", new Color(1, 0.14f, 0.08f, 0.3f)); m.SetFloat("_ZTest", (float)CompareFunction.Greater); m.SetFloat("_StencilComp", (float)CompareFunction.Always); m.renderQueue = 3010; }
            else if (mode == 1) { m.SetFloat("_ZTest", (float)CompareFunction.Always); m.SetFloat("_ColorMask", 0); m.SetFloat("_StencilComp", (float)CompareFunction.Always); m.SetFloat("_StencilPass", (float)StencilOp.Replace); m.renderQueue = 3020; }
            else { m.SetColor("_Color", new Color(1, 1, 1, 0.95f)); m.SetFloat("_Inflate", 0.045f); m.SetFloat("_ZTest", (float)CompareFunction.Always); m.SetFloat("_StencilComp", (float)CompareFunction.NotEqual); m.renderQueue = 3021; }
            return m;
        }
        // ánh sáng bán cầu (đã chia π như three.js) và sương. Giá trị tuyến tính.
        public static void SetLook(Vector4 sky, Vector4 ground, Color fogSrgb, float near, float far)
        {
            Shader.SetGlobalVector("_TDM_Sky", sky); Shader.SetGlobalVector("_TDM_Ground", ground);
            Shader.SetGlobalVector("_TDM_FogColor", fogSrgb.linear); Shader.SetGlobalVector("_TDM_FogParams", new Vector4(near, far, 1, 0));
        }
        public static void Backrooms()
        {
            // HemisphereLight(0xfff0c4, 0x8a7445, 2.3) + AmbientLight(0xfff2cc, 0.55), chia π
            // bản 31: Thắng muốn map "thật đẹp và sáng, không được tối": ánh sáng nền mạnh hơn (2,3 → 2,9; nền đều 0,55 → 0,95),
            // sàn hắt sáng hơn, sương vàng nhạt hơn và xa hơn (14–78 m → 26–140 m) nên góc xa không chìm vào màu tối
            Color s = Cv.Hex(0xfff0c4).linear, g = Cv.Hex(0xa8905a).linear, a = Cv.Hex(0xfff2cc).linear;
            float k = 2.9f / Mathf.PI, ka = 0.95f / Mathf.PI;
            SetLook(new Vector4(s.r * k + a.r * ka, s.g * k + a.g * ka, s.b * k + a.b * ka, 1), new Vector4(g.r * k + a.r * ka, g.g * k + a.g * ka, g.b * k + a.b * ka, 1), Cv.Hex(0xd6c98e), 26, 140);
        }
        // bản 42: hồ Undertow là đường hầm ngập nước, ánh đèn tuýp lạnh, sương xanh đậm (như ảnh MAX-Water của bản thiết kế)
        // bản 43: Mất Điện: ánh đèn vàng ấm, đủ sáng để thấy đường (mô hình chưa nướng sáng nên dùng ánh sáng bán cầu như Undertow)
        public static void Blackout()
        {
            Color s = Cv.Hex(0xfff0d2).linear, g = Cv.Hex(0x7a6648).linear, a = Cv.Hex(0xffe8c8).linear;
            float k = 3.1f / Mathf.PI, ka = 1.05f / Mathf.PI;
            SetLook(new Vector4(s.r * k + a.r * ka, s.g * k + a.g * ka, s.b * k + a.b * ka, 1), new Vector4(g.r * k + a.r * ka, g.g * k + a.g * ka, g.b * k + a.b * ka, 1), Cv.Hex(0x4a4230), 30, 130);
        }
        // bản 49: Noel nướng sáng: giữ ánh sáng nhân vật như Backrooms, sương nâu ấm dịu hơn để hành lang xa có chiều sâu
        public static void Noel() { Backrooms(); Shader.SetGlobalVector("_TDM_FogColor", Cv.Hex(0x8a7c5e).linear); Shader.SetGlobalVector("_TDM_FogParams", new Vector4(30, 135, 1, 0)); }
        public static void Undertow()
        {
            Color s = Cv.Hex(0xdff4ff).linear, g = Cv.Hex(0x3a5a5e).linear, a = Cv.Hex(0xcfe8ea).linear;
            float k = 3.4f / Mathf.PI, ka = 1.1f / Mathf.PI; // bản 42e: còn tối, sáng thêm
            SetLook(new Vector4(s.r * k + a.r * ka, s.g * k + a.g * ka, s.b * k + a.b * ka, 1), new Vector4(g.r * k + a.r * ka, g.g * k + a.g * ka, g.b * k + a.b * ka, 1), Cv.Hex(0x1a3438), 34, 150);
        }
    }

    // ảnh vẽ bằng code (thay cho canvas của bản web)
    public static class Tex
    {
        static readonly System.Random R = new System.Random(7);
        static float Rf => (float)R.NextDouble();
        public class Pix
        {
            public int w, h; public Color[] c;
            public Pix(int w, int h, Color fill) { this.w = w; this.h = h; c = new Color[w * h]; for (int i = 0; i < c.Length; i++) c[i] = fill; }
            // y = 0 là hàng trên cùng (như canvas)
            public void Blend(int x, int y, Color k) { if (x < 0 || y < 0 || x >= w || y >= h) return; int i = (h - 1 - y) * w + x; var d = c[i]; c[i] = new Color(Mathf.Lerp(d.r, k.r, k.a), Mathf.Lerp(d.g, k.g, k.a), Mathf.Lerp(d.b, k.b, k.a), 1); }
            public void Rect(float x, float y, float rw, float rh, Color k) { int x0 = Mathf.FloorToInt(x), y0 = Mathf.FloorToInt(y), x1 = Mathf.CeilToInt(x + rw), y1 = Mathf.CeilToInt(y + rh); for (int j = y0; j < y1; j++) for (int i = x0; i < x1; i++) Blend(((i % w) + w) % w, ((j % h) + h) % h, k); }
            public void Noise(float amt, int n) { for (int k = 0; k < n; k++) { float v = (Rf - 0.5f) * amt; var col = v > 0 ? new Color(1, 1, 1, v) : new Color(0, 0, 0, -v); Rect(Rf * w, Rf * h, 1 + Rf * 3, 1 + Rf * 3, col); } }
            public void Radial(float cx, float cy, float r0, float r1, Color a, Color b) { for (int j = 0; j < h; j++) for (int i = 0; i < w; i++) { float d = Mathf.Sqrt((i - cx) * (i - cx) + (j - cy) * (j - cy)); float t = Mathf.Clamp01((d - r0) / (r1 - r0)); Blend(i, j, Color.Lerp(a, b, t)); } }
            public void Blob(float cx, float cy, float sx, float sy, Color a) { for (int j = (int)(cy - sy); j < cy + sy; j++) for (int i = (int)(cx - sx); i < cx + sx; i++) { float dx = (i - cx) / sx, dy = (j - cy) / sy, d = Mathf.Sqrt(dx * dx + dy * dy); if (d < 1) Blend(((i % w) + w) % w, ((j % h) + h) % h, new Color(a.r, a.g, a.b, a.a * (1 - d))); } }
            public Texture2D Make(bool repeat = true)
            {
                var t = new Texture2D(w, h, TextureFormat.RGBA32, true); t.SetPixels(c); t.Apply(true);
                t.wrapMode = repeat ? TextureWrapMode.Repeat : TextureWrapMode.Clamp; t.anisoLevel = 4; t.filterMode = FilterMode.Trilinear; return t;
            }
        }
        public static Color C(int hex, float a = 1) => Cv.Hex(hex, a);
        public static Color A(float r, float g, float b, float a) => new Color(r / 255f, g / 255f, b / 255f, a);
        static readonly Dictionary<string, Texture2D> cache = new Dictionary<string, Texture2D>();
        public static Texture2D Get(string k)
        {
            if (cache.TryGetValue(k, out var t) && t) return t;
            Pix p;
            switch (k)
            {
                case "wallTop": p = new Pix(64, 64, C(0xb3a46a)); p.Noise(0.06f, 300); break;
                case "wallCap": // bản 16: mặt trên vách cùng màu giấy tường, bớt sọc tối (trước đây trông như tấm gỗ đỏ sẫm, rối mắt)
                    p = new Pix(128, 128, C(0xb3a46a)); p.Noise(0.06f, 1200);
                    p.Rect(0, 0, 128, 3, A(90, 75, 40, 0.35f)); p.Rect(0, 125, 128, 3, A(90, 75, 40, 0.35f)); break;
                case "partition":
                    p = new Pix(128, 128, C(0xa39a7c)); p.Noise(0.12f, 1500); for (int i = 0; i < 128; i += 4) p.Rect(0, i, 128, 2, A(0, 0, 0, 0.05f));
                    p.Rect(0, 0, 4, 128, C(0x6e6656)); p.Rect(124, 0, 4, 128, C(0x6e6656)); break;
                case "cardboard":
                    p = new Pix(128, 128, C(0xb08a55)); p.Noise(0.14f, 1200); p.Rect(0, 58, 128, 12, A(200, 180, 140, 0.55f));
                    p.Rect(0, 0, 128, 3, A(60, 40, 20, 0.35f)); p.Rect(0, 0, 3, 128, A(60, 40, 20, 0.35f));
                    for (int i = 0; i < 2; i++) { p.Rect(92 + i * 12, 14, 2, 16, A(0, 0, 0, 0.8f)); p.Rect(89 + i * 12, 14, 8, 2, A(0, 0, 0, 0.8f)); }
                    break;
                case "carpet":
                    p = new Pix(256, 256, C(0x8d7a45)); p.Noise(0.08f, 3000); // bản 16: thảm bớt lấm tấm
                    p.Radial(128, 128, 5, 160, A(255, 240, 180, 0.28f), A(40, 30, 10, 0.18f));
                    for (int i = 0; i < 3; i++) p.Blob(Rf * 256, Rf * 256, 15 + Rf * 30, 10 + Rf * 20, A(70, 55, 25, 0.22f)); break;
                // bản 15: vật liệu map Kho tối
                case "concrete":
                    p = new Pix(256, 256, C(0x5b5a55)); p.Noise(0.14f, 7000);
                    for (int i = 0; i < 4; i++) p.Blob(Rf * 256, Rf * 256, 20 + Rf * 40, 12 + Rf * 30, A(30, 28, 24, 0.25f));
                    p.Rect(0, 0, 256, 2, A(20, 20, 20, 0.5f)); p.Rect(0, 0, 2, 256, A(20, 20, 20, 0.5f)); break;
                case "shelf":
                    p = new Pix(128, 128, C(0x2f3a4a)); p.Noise(0.1f, 900);
                    for (int i = 0; i < 128; i += 32) p.Rect(0, i, 128, 6, C(0xd07a1e)); // xà ngang cam
                    p.Rect(0, 0, 8, 128, C(0x23476e)); p.Rect(120, 0, 8, 128, C(0x23476e));
                    for (int i = 8; i < 128; i += 32) for (int j = 12; j < 120; j += 28) p.Rect(j, i, 18, 16, A(150, 110, 70, 0.7f)); break; // hàng trên kệ
                case "shelfTop": p = new Pix(64, 64, C(0x6b5a3a)); p.Noise(0.18f, 600); for (int i = 0; i < 64; i += 8) p.Rect(0, i, 64, 1, A(0, 0, 0, 0.3f)); break;
                case "hazard":
                    p = new Pix(128, 128, C(0x2a2a2a)); for (int i = -128; i < 128; i += 32) for (int j = 0; j < 128; j++) p.Rect(i + j, j, 14, 1, C(0xe0b020)); break;
                case "ceiling":
                    p = new Pix(128, 128, C(0xcfc7a8)); p.Noise(0.08f, 1500); p.Rect(0, 0, 128, 3, A(80, 70, 40, 0.5f)); p.Rect(0, 0, 3, 128, A(80, 70, 40, 0.5f));
                    for (int i = 0; i < 60; i++) p.Rect(Rf * 128, Rf * 128, 2, 2, A(90, 80, 50, 0.25f)); break;
                case "paper":
                    p = new Pix(256, 256, C(0xcdbb6a));
                    for (int i = 0; i < 256; i += 16) p.Rect(i, 0, 8, 256, i % 32 != 0 ? A(255, 240, 170, 0.1f) : A(120, 100, 30, 0.1f));
                    p.Noise(0.07f, 2500); break;
                case "blob":
                    p = new Pix(64, 64, new Color(0, 0, 0, 0));
                    for (int j = 0; j < 64; j++) for (int i = 0; i < 64; i++) { float d = Mathf.Sqrt((i - 32) * (i - 32) + (j - 32) * (j - 32)), a = d < 2 ? 0.55f : d < 18.8f ? Mathf.Lerp(0.55f, 0.25f, (d - 2) / 16.8f) : d < 31 ? Mathf.Lerp(0.25f, 0, (d - 18.8f) / 12.2f) : 0; p.c[j * 64 + i] = new Color(0, 0, 0, a); }
                    break;
                case "glow":
                    p = new Pix(64, 64, new Color(0, 0, 0, 0));
                    for (int j = 0; j < 64; j++) for (int i = 0; i < 64; i++) { float d = Mathf.Sqrt((i - 32) * (i - 32) + (j - 32) * (j - 32)) / 32f; p.c[j * 64 + i] = new Color(1, 1, 1, Mathf.Clamp01(1 - d) * Mathf.Clamp01(1 - d)); }
                    break;
                default: p = new Pix(4, 4, Color.white); break;
            }
            t = p.Make(k != "blob" && k != "glow"); t.name = k; cache[k] = t; return t;
        }
    }
}
