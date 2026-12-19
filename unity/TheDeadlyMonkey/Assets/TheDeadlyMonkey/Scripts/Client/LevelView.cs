// Phần nhìn của map Tầng 0: tường, nẹp, thảm của mình (theo MapSource.vis) và mô hình level0.glb đặt hai bản,
// vách cắt còn 5,5 m để đứng được trên đỉnh, đồ trên trần nâng lên trần mới. Giống buildLevel0Visual của bản web.
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.Rendering;
using TDM.Core;
using TDM.Glb;
using TDM.Rig;

namespace TDM.Client
{
    public class LevelView
    {
        public static World BakeWorld; // bản 26: thế giới va chạm của map đang dựng (để đổ bóng góc tường)
        public GameObject root;
        class Flick { public Material m; public Vector4 baseC; public float ph, sp, k = 1; }
        // bản 14: vị trí các đèn trần (gom từ mặt tán đèn của level0.glb), f = số đèn hỏng chập chờn (-1 là đèn thường)
        public readonly List<(Vector3 p, int f)> lights = new List<(Vector3, int)>();
        readonly List<Flick> flick = new List<Flick>();
        const float L0_H = 11.6f, P = 4.8f;
        static readonly Regex CEIL_MAT = new Regex("^(Bezel|Diffuser.*|Louvre|Rim|Shadow|Trim|Unlit|tile)$");
        static readonly HashSet<string> HIDE = new HashSet<string> { "02_Perimeter", "Roof" };
        readonly Dictionary<string, Material> mats = new Dictionary<string, Material>();
        Texture2D paperTex;

        static Texture2D haloTex;
        // ảnh quầng sáng tròn mờ dần ra mép (64 x 64, không mipmap)
        public static Texture2D HaloTex()
        {
            if (haloTex) return haloTex;
            const int N = 64; var t = new Texture2D(N, N, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, name = "halo" }; var px = new Color32[N * N];
            for (int j = 0; j < N; j++) for (int i = 0; i < N; i++) { float x = (i + 0.5f) / N * 2 - 1, y = (j + 0.5f) / N * 2 - 1, r = Mathf.Sqrt(x * x + y * y); float a = Mathf.Clamp01(1 - r); a = a * a * (3 - 2 * a); px[j * N + i] = new Color32(255, 255, 255, (byte)(a * 255)); }
            t.SetPixels32(px); t.Apply(false, true); return haloTex = t;
        }
        Material Mat(string k)
        {
            if (mats.TryGetValue(k, out var m)) return m;
            switch (k)
            {
                case "l0paper": m = Mats.Unlit(Cv.Hex(0xe2dca8), paperTex ? (Texture)paperTex : Tex.Get("paper"), vcol: true); break;
                case "l0base": m = Mats.Lit(Cv.Hex(0x9a8a58)); break; // bản 16: nẹp đỉnh vách sáng màu, hết vệt đen
                case "exitWall": m = Mats.Lit(Cv.Hex(0xd9cfa0), Tex.Get("paper"), vcol: true); break;
                case "ceiling": m = Mats.Lit(Color.white, Tex.Get("ceiling")); break;
                case "exitLight": m = Mats.Unlit(Cv.Hex(0xd8f0ff)); break;
                case "rcarpet": m = Mats.Unlit(Cv.Hex(0xb9ad78), Tex.Get("carpet"), vcol: true); break; // bản 26: thảm map Mê cung, ánh sáng đổ sẵn vào màu đỉnh
                case "rceil": m = Mats.Unlit(Cv.Hex(0xe8e2c4), Tex.Get("ceiling"), vcol: true); break;
                case "panel": m = Mats.Unlit(Cv.Hex(0xfff6d8)); break;
                case "vent": m = Mats.Lit(Cv.Hex(0x5b6066), null, vcol: true); break;
                case "dark": m = Mats.Unlit(Cv.Hex(0x0c0c0c)); break;
                case "trim": m = Mats.Unlit(Cv.Hex(0x6a4c2c), null, vcol: true); break; // bản 27: nẹp chân tường
                case "halo": m = Mats.Transparent(Mats.Unlit(Cv.Hex(0xfff2c8, 0.55f), HaloTex(), false, false, false), true, false, 3000); break; // bản 27: quầng sáng quanh đèn trần (cộng màu, không cần đèn thật)
                case "wallTop": case "wallCap": case "partition": case "cardboard": case "carpet": case "concrete": case "shelf": case "shelfTop": case "hazard": m = Mats.Lit(Color.white, Tex.Get(k), vcol: true); break;
                default: m = Mats.Lit(Color.white, Tex.Get("paper"), vcol: true); break;
            }
            m.name = k; mats[k] = m; return m;
        }

        // ---- hộp của mình: mặt bên và mặt trên tách vật liệu, toạ độ ảnh và độ tối theo độ cao như finish()
        static string Kind(string mat) => mat == "carpet" || mat == "hazard" || mat == "rcarpet" ? "floor" : mat == "concrete" ? "side" : mat == "cardboard" ? "prop" : mat == "l0paper" ? "paper" : mat == "l0base" ? "prop" : "side";
        static void Finish(MeshB b, V3 p, V3 n, string kind)
        {
            float x = p.x, y = p.y, z = p.z, ax = System.Math.Abs(n.x), az = System.Math.Abs(n.z), u, v, c = 1;
            switch (kind)
            {
                case "side": u = (ax > az ? z : x) / 2.25f; v = y / 2.25f; { float k = Mathf.Clamp01(y / 3.4f); c = 0.62f + 0.38f * k * k * (3 - 2 * k); } break;
                case "paper": u = (ax > az ? z : x) / 3.7f; v = y / 3.48f; { float k = Mathf.Clamp01(y / 4f); c = 0.7f + 0.3f * k * k * (3 - 2 * k); } break;
                case "top": u = x / 2; v = z / 2; c = 0.9f; break;
                case "floor": u = (x - P / 2) / P + 0.5f; v = (z - P / 2) / P + 0.5f; break;
                default: u = (ax > az ? z : x) / 1.2f; v = y / 1.2f; c = 0.8f + 0.2f * Mathf.Min(1, y / 2); break;
            }
            if (bakeL != null) { float k = BakeAt(p, n); b.V(p, n, u, v, new Color(c * k, c * k * 0.985f, c * k * 0.93f, 1)); return; }
            b.V(p, n, u, v, new Color(c, c, c, 1));
        }
        // bản 26: đổ sáng sẵn (máy yếu vẫn đẹp): độ sáng mỗi đỉnh theo khoảng cách tới các tấm đèn trần, tối dần sát chân tường và góc phòng.
        // Không cần đèn thật hay bóng đổ lúc chơi, nên mọi mức hình đều có cùng ánh sáng.
        static List<Vector2> bakeL; static float bakeCeil; static World bakeW;
        static float BakeAt(V3 p, V3 n)
        {
            float sum = 0;
            foreach (var l in bakeL)
            {
                float dx = p.x - l.x, dz = p.z - l.y, dy = bakeCeil - p.y, d2 = dx * dx + dz * dz + dy * dy * 0.6f;
                if (d2 > 160) continue; sum += 26f / (d2 + 18f);
            }
            float k = 0.42f + Mathf.Min(0.75f, sum);
            // sàn sát tường tối hơn (giả bóng tối góc)
            if (bakeW != null && n.y > 0.5f)
            {
                float occ = 0; var o = new V3(p.x, p.y + 0.3f, p.z);
                foreach (var dv in AO) { float h = bakeW.RayHit(o, dv, 1.2f); if (h < 1.2f) occ += (1.2f - h) / 1.2f; }
                k *= 1 - Mathf.Min(0.45f, occ * 0.22f);
            }
            else if (n.y < 0.5f && n.y > -0.5f) k *= 0.78f + 0.22f * Mathf.Clamp01(p.y / 1.2f);
            return Mathf.Min(1.18f, k);
        }
        static readonly V3[] AO = { new V3(1, 0, 0), new V3(-1, 0, 0), new V3(0, 0, 1), new V3(0, 0, -1) };
        static void Face(MeshB b, V3 o, V3 du, V3 dv, V3 n, string kind)
        {
            if (bakeL != null && (du.Length > 2.2f || dv.Length > 2.2f))
            {
                int nu = Mathf.Clamp(Mathf.CeilToInt(du.Length / 2f), 1, 16), nv = Mathf.Clamp(Mathf.CeilToInt(dv.Length / 2f), 1, 8);
                for (int a = 0; a < nu; a++) for (int c = 0; c < nv; c++) Face1(b, o + du * (a / (float)nu) + dv * (c / (float)nv), du / nu, dv / nv, n, kind);
                return;
            }
            Face1(b, o, du, dv, n, kind);
        }
        static void Face1(MeshB b, V3 o, V3 du, V3 dv, V3 n, string kind)
        {
            int i = b.Count;
            Finish(b, o, n, kind); Finish(b, o + du, n, kind); Finish(b, o + du + dv, n, kind); Finish(b, o + dv, n, kind);
            // mặt nhìn từ phía pháp tuyến: (du x dv) cùng chiều n
            if (V3.Dot(V3.Cross(du, dv), n) > 0) b.Quad(i, i + 1, i + 2, i + 3); else b.Quad(i, i + 3, i + 2, i + 1);
        }
        void AddBox(Dictionary<string, MeshB> bag, VisBox o)
        {
            MeshB B(string k) { if (!bag.TryGetValue(k, out var mb)) bag[k] = mb = new MeshB(); return mb; }
            float x0 = o.x - o.w / 2, x1 = o.x + o.w / 2, y0 = o.y, y1 = o.y + o.h, z0 = o.z - o.d / 2, z1 = o.z + o.d / 2;
            var side = B(o.mat); string k = Kind(o.mat);
            Face(side, new V3(x1, y0, z1), new V3(0, 0, -o.d), new V3(0, o.h, 0), new V3(1, 0, 0), k);
            Face(side, new V3(x0, y0, z0), new V3(0, 0, o.d), new V3(0, o.h, 0), new V3(-1, 0, 0), k);
            Face(side, new V3(x0, y0, z1), new V3(o.w, 0, 0), new V3(0, o.h, 0), new V3(0, 0, 1), k);
            Face(side, new V3(x1, y0, z0), new V3(-o.w, 0, 0), new V3(0, o.h, 0), new V3(0, 0, -1), k);
            if (o.noTop) return;
            string tm = o.top ?? (o.mat == "carpet" || o.mat == "concrete" || o.mat == "hazard" ? o.mat : o.mat == "cardboard" ? "cardboard" : "wallTop");
            Face(B(tm), new V3(x0, y1, z1), new V3(o.w, 0, 0), new V3(0, 0, -o.d), new V3(0, 1, 0), tm == "carpet" || tm == "concrete" || tm == "hazard" ? "floor" : tm == "cardboard" ? "prop" : "top");
        }
        GameObject Add(string name, Mesh mesh, Material m)
        {
            var go = new GameObject(name); go.transform.SetParent(root.transform, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var r = go.AddComponent<MeshRenderer>(); r.sharedMaterial = m; r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false;
            go.isStatic = true; return go;
        }

        public static LevelView Build(MapSource src, GltfModel glb, ModelGfx gfx, Texture2D paper, Transform parent)
        {
            var L = new LevelView { paperTex = paper, root = new GameObject("map") };
            // bản 26: map có tấm đèn trần (Mê cung) thì đổ sáng sẵn vào màu đỉnh
            bakeL = null; bakeW = null;
            if (src.bake) { bakeL = new List<Vector2>(); foreach (var d in src.deco) if (d.type == "panel") bakeL.Add(new Vector2(d.p.x, d.p.z)); bakeCeil = src.ceil; bakeW = BakeWorld; }
            if (parent) L.root.transform.SetParent(parent, false);
            var bag = new Dictionary<string, MeshB>();
            // bản 14: thùng gỗ từ mô hình Sketchfab thay cho hộp các-tông tự vẽ (giữ nguyên kích thước va chạm)
            bool crates = ModelLib.Get("prop-crate") != null; int ci = 0;
            foreach (var v in src.vis)
            {
                if (v.fallback && glb != null) continue;
                if (crates && v.mat == "cardboard")
                {
                    var cg = GlbProp.Make("prop-crate", L.root.transform, new Vector3(v.w, v.h, v.d), -1, (ci++ % 4) * 90 * (Mathf.Abs(v.w - v.d) < 0.05f ? 1 : 0), true);
                    if (cg) { cg.transform.localPosition = Cv.P(v.x, v.y, v.z); cg.isStatic = true; continue; }
                }
                L.AddBox(bag, v);
            }
            foreach (var kv in bag) L.Add("map-" + kv.Key, kv.Value.Build(kv.Key), L.Mat(kv.Key));
            if (glb != null && src.id == Level1.Id) L.AddGlbRaw(glb, gfx);
            else if (glb != null) L.AddGlb(src, glb, gfx);
            else if (src.bake)
            {
                // trần chia ô 2 m để đổ sáng, tấm đèn trần, khung lỗ thông gió, lưới thoát khói
                var c = new MeshB(); var b0 = src.bounds;
                Face(c, new V3(b0.min.x, src.ceil, b0.min.z), new V3(b0.max.x - b0.min.x, 0, 0), new V3(0, 0, b0.max.z - b0.min.z), new V3(0, -1, 0), "top");
                L.Add("ceiling", c.Build("ceiling"), L.Mat("rceil"));
                var pn = new MeshB(); var vb = new MeshB(); var dk = new MeshB();
                foreach (var d in src.deco)
                {
                    if (d.type == "panel") { pn.Box(d.p.x, d.p.y - 0.04f, d.p.z, 1.3f, 0.05f, 0.65f, Color.white, false, true); L.lights.Add((Cv.P(d.p.x, d.p.y - 0.5f, d.p.z), d.q.x > 0.5f ? -2 : -1)); }
                    else if (d.type == "vent")
                    {
                        bool ax = d.q.x > 0.5f; float VW = 1.4f, VH = 1.9f, fr = 0.12f, dep = 0.7f;
                        if (ax) { vb.Box(d.p.x - VW / 2 - fr / 2, 0, d.p.z, fr, VH + fr, dep, Color.white); vb.Box(d.p.x + VW / 2 + fr / 2, 0, d.p.z, fr, VH + fr, dep, Color.white); vb.Box(d.p.x, VH, d.p.z, VW + 2 * fr, fr, dep, Color.white); }
                        else { vb.Box(d.p.x, 0, d.p.z - VW / 2 - fr / 2, dep, VH + fr, fr, Color.white); vb.Box(d.p.x, 0, d.p.z + VW / 2 + fr / 2, dep, VH + fr, fr, Color.white); vb.Box(d.p.x, VH, d.p.z, dep, fr, VW + 2 * fr, Color.white); }
                    }
                    else if (d.type == "hazeVent") { dk.Box(d.p.x, 0.005f, d.p.z, 1.4f, 0.02f, 1.4f, Color.white); for (int k = -2; k <= 2; k++) vb.Box(d.p.x + k * 0.28f, 0.01f, d.p.z, 0.06f, 0.03f, 1.4f, Color.white); }
                }
                if (pn.Count > 0) L.Add("panels", pn.Build("panels"), L.Mat("panel"));
                // bản 27: quầng sáng mềm trên trần quanh mỗi tấm đèn: một lưới, một lệnh vẽ; máy yếu nhất bỏ qua cho đỡ tốn điểm ảnh
                if (Platform.CurQ >= 1)
                {
                    var hm = new MeshB(); var dn = new V3(0, -1, 0);
                    foreach (var d in src.deco)
                    {
                        if (d.type != "panel" || d.q.x > 0.5f) continue;
                        float y = src.ceil - 0.02f, hx = 1.7f, hz = 1.3f;
                        hm.Quad(hm.V(new V3(d.p.x - hx, y, d.p.z - hz), dn, 0, 0), hm.V(new V3(d.p.x + hx, y, d.p.z - hz), dn, 1, 0), hm.V(new V3(d.p.x + hx, y, d.p.z + hz), dn, 1, 1), hm.V(new V3(d.p.x - hx, y, d.p.z + hz), dn, 0, 1));
                    }
                    if (hm.Count > 0) L.Add("halos", hm.Build("halos"), L.Mat("halo"));
                }
                if (vb.Count > 0) L.Add("vents", vb.Build("vents"), L.Mat("vent"));
                if (dk.Count > 0) L.Add("grates", dk.Build("grates"), L.Mat("dark"));
            }
            else if (src.bounds.max.x > src.bounds.min.x)
            {
                var c = new MeshB(); var b = src.bounds;
                float w = b.max.x - b.min.x, d = b.max.z - b.min.z;
                c.Quad(c.V(new V3(b.min.x, src.ceil, b.min.z), new V3(0, -1, 0), 0, 0), c.V(new V3(b.max.x, src.ceil, b.min.z), new V3(0, -1, 0), w / 1.5f, 0),
                       c.V(new V3(b.max.x, src.ceil, b.max.z), new V3(0, -1, 0), w / 1.5f, d / 1.5f), c.V(new V3(b.min.x, src.ceil, b.max.z), new V3(0, -1, 0), 0, d / 1.5f));
                L.Add("ceiling", c.Build("ceiling"), L.Mat("ceiling"));
            }
            // trần ở chỗ nối hai bản và phòng chờ ngoài cổng (mặt úp xuống)
            var cr = new MeshB();
            foreach (var r in src.ceilRects)
            {
                float x0 = r[0], z0 = r[1], x1 = r[2], z1 = r[3], y = r[4], n0 = (x1 - x0) / 1.5f, n1 = (z1 - z0) / 1.5f; var dn = new V3(0, -1, 0);
                cr.Quad(cr.V(new V3(x0, y, z0), dn, 0, 0), cr.V(new V3(x1, y, z0), dn, n0, 0), cr.V(new V3(x1, y, z1), dn, n0, n1), cr.V(new V3(x0, y, z1), dn, 0, n1));
            }
            if (cr.Count > 0) L.Add("ceil-rects", cr.Build("ceilRects"), L.Mat("ceiling"));
            var ex = new MeshB();
            foreach (var d in src.deco) if (d.type == "exitLight") { if (d.q.z > 0.5f) ex.Box(d.p.x, d.p.y - 0.03f, d.p.z, 1.2f, 0.06f, 3.2f, Color.white, true, true); else ex.Box(d.p.x, d.p.y - 0.03f, d.p.z, 3.2f, 0.06f, 1.2f, Color.white, true, true); }
            if (ex.Count > 0) L.Add("exit-lights", ex.Build("exitLights"), L.Mat("exitLight"));
            // bản 15: đèn treo của map Kho tối (vừa là hình, vừa là vũng sáng cho LookFx)
            var lp = new MeshB();
            foreach (var d in src.deco) if (d.type == "lamp") { lp.Box(d.p.x, d.p.y, d.p.z, 1.6f, 0.12f, 0.5f, Color.white, true, true); lp.Box(d.p.x, d.p.y + 0.6f, d.p.z, 0.05f, 1.2f, 0.05f, Color.gray, true, true); L.lights.Add((Cv.P(d.p.x, d.p.y - 0.4f, d.p.z), -1)); }
            if (lp.Count > 0) L.Add("lamps", lp.Build("lamps"), L.Mat("exitLight"));
            // bản 31: đèn trần map Kho Chứa: tấm đèn sáng ốp trần, quầng sáng mềm, vũng sáng cho LookFx
            var cl = new MeshB(); var chm = new MeshB(); var dn2 = new V3(0, -1, 0);
            foreach (var d in src.deco)
            {
                if (d.type != "ceilLamp") continue;
                cl.Box(d.p.x, d.p.y - 0.07f, d.p.z, 2.2f, 0.07f, 0.55f, Color.white, true, true);
                L.lights.Add((Cv.P(d.p.x, d.p.y - 0.6f, d.p.z), -1));
                float y = d.p.y - 0.075f, hx = 2.4f, hz = 1.4f;
                chm.Quad(chm.V(new V3(d.p.x - hx, y, d.p.z - hz), dn2, 0, 0), chm.V(new V3(d.p.x + hx, y, d.p.z - hz), dn2, 1, 0), chm.V(new V3(d.p.x + hx, y, d.p.z + hz), dn2, 1, 1), chm.V(new V3(d.p.x - hx, y, d.p.z + hz), dn2, 0, 1));
            }
            if (cl.Count > 0) L.Add("ceil-lamps", cl.Build("ceilLamps"), L.Mat("panel"));
            if (chm.Count > 0 && Platform.CurQ >= 1) L.Add("ceil-halos", chm.Build("ceilHalos"), L.Mat("halo"));
            // bản 24: gộp tĩnh mọi vật không bao giờ di chuyển của map (nhất là các thùng gỗ, mỗi thùng một mô hình) thành ít lệnh vẽ hơn
            try { StaticBatchingUtility.Combine(L.root); } catch (System.Exception ex2) { Debug.LogWarning("Static batching: " + ex2.Message); }
            bakeL = null; bakeW = null;
            return L;
        }

        // ---- mô hình level0.glb: gom theo vật liệu (vài chục lệnh vẽ cho cả map)
        class Bucket { public int mat; public bool fail; public List<(GPrim p, M4 w)> list = new List<(GPrim, M4)>(); }
        void AddGlb(MapSource src, GltfModel glb, ModelGfx gfx)
        {
            var sceneRoot = glb.Instantiate(out var map); sceneRoot.UpdateWorld();
            var buckets = new Dictionary<string, Bucket>(); var order = new List<string>(); int li = 0;
            void Walk(RNode o, int light)
            {
                if (HIDE.Contains(o.name)) return;
                if (o.name.StartsWith("Light_")) light = li++;
                if (o.index >= 0 && glb.nodes[o.index].mesh >= 0)
                    foreach (var p in glb.meshes[glb.nodes[o.index].mesh].prims)
                    {
                        string mname = p.mat >= 0 && p.mat < glb.mats.Count ? glb.mats[p.mat].name : "";
                        // bản 33: bỏ tấm nền "Slab"/"Border" (gần như đen) nằm ngay dưới thảm 3 cm và mặt đáy chân tường. Ở xa (nhất là góc nhìn thứ nhất,
                        // mặt phẳng cắt gần 0,02 m) độ sâu không đủ phân biệt 3 cm nên tấm đen đè lên thảm: cả mảng sàn xa / chéo màn hình thành đen, chớp nháy
                        if (mname == "Slab" || mname == "Border") continue;
                        string key = mname == "Diffuser_Failing" ? "fail" + (((light % 3) + 3) % 3) : "m" + p.mat;
                        if (!buckets.TryGetValue(key, out var bk)) { buckets[key] = bk = new Bucket { mat = p.mat, fail = key.StartsWith("fail") }; order.Add(key); }
                        bk.list.Add((p, o.world));
                    }
                foreach (var c in o.children) Walk(c, light);
            }
            Walk(sceneRoot, -1);
            float wall = src.wallH, dy = src.ceil - L0_H;
            var T = new M4(); var W = new M4();
            var rnd = new System.Random(3);
            foreach (var key in order)
            {
                var b = buckets[key];
                string mname = b.mat >= 0 && b.mat < glb.mats.Count ? glb.mats[b.mat].name : "";
                bool isCeil = CEIL_MAT.IsMatch(mname);
                var pos = new List<Vector3>(); var uv = new List<Vector2>(); var tris = new List<int>();
                foreach (var cp in src.copies)
                {
                    T.Copy(M4.RotY(cp.rot)); float k = src.copyK; T.e[0] *= k; T.e[4] *= k; T.e[8] *= k; T.e[2] *= k; T.e[6] *= k; T.e[10] *= k; T.SetPosition(cp.x, 0, cp.z);
                    foreach (var (p, mw) in b.list)
                    {
                        M4.Mul(T, mw, W);
                        Cut(p, W, isCeil, wall, dy, pos, uv, tris);
                    }
                }
                if (tris.Count == 0) continue;
                var me = new Mesh { name = "l0-" + mname }; if (pos.Count > 65000) me.indexFormat = IndexFormat.UInt32;
                // bản 34: ảnh giấy dán tường của mô hình là ảnh đã "nướng" sẵn bóng tối theo cách xếp phòng gốc (mỗi mặt vách một ô sáng / tối riêng).
                // Map đã ghép lại 2 x 2 nên nhiều mặt vách bị đen kịt. Thay bằng giấy dán tường lát lặp, toạ độ ảnh theo thế giới, sáng đều
                // (chân tường tối nhẹ bằng màu đỉnh), cùng vật liệu với các vách giữa.
                bool paper = mname == "paper0" || mname == "paper1";
                List<Color> cols = null; if (paper) PaperUV(pos, uv, tris, out cols);
                me.SetVertices(pos); me.SetUVs(0, uv); if (cols != null) me.SetColors(cols); me.SetTriangles(tris, 0); me.RecalculateNormals(); me.RecalculateBounds();
                var m = paper ? Mat("l0paper") : gfx.Mat(b.mat, false);
                if (b.fail) { m = new Material(m); flick.Add(new Flick { m = m, baseC = m.GetVector("_Color"), ph = (float)rnd.NextDouble() * 10, sp = 0.6f + (float)rnd.NextDouble() }); }
                if (mname.StartsWith("Diffuser") || mname == "Ceiling_Lights") GatherLights(pos, tris, b.fail ? flick.Count - 1 : -1); // bản 29: đèn trần của map Original Backrooms
                Add("l0-" + key, me, m);
            }
        }
        // bản 31: mô hình map đã đúng toạ độ thế giới (mét), không cắt vách, không nhân bản: dựng nguyên, mỗi vật liệu một lưới
        void AddGlbRaw(GltfModel glb, ModelGfx gfx)
        {
            var sceneRoot = glb.Instantiate(out _); sceneRoot.UpdateWorld();
            var buckets = new Dictionary<int, List<(GPrim p, M4 w)>>(); var order = new List<int>();
            void Walk(RNode o)
            {
                if (o.index >= 0 && glb.nodes[o.index].mesh >= 0)
                    foreach (var p in glb.meshes[glb.nodes[o.index].mesh].prims)
                    {
                        if (!buckets.TryGetValue(p.mat, out var l)) { buckets[p.mat] = l = new List<(GPrim, M4)>(); order.Add(p.mat); }
                        l.Add((p, o.world));
                    }
                foreach (var c in o.children) Walk(c);
            }
            Walk(sceneRoot);
            foreach (var mi in order)
            {
                var pos = new List<Vector3>(); var uv = new List<Vector2>(); var tris = new List<int>();
                foreach (var (prim, W) in buckets[mi])
                {
                    int b0 = pos.Count, n = prim.VCount;
                    for (int v = 0; v < n; v++)
                    {
                        pos.Add(Cv.P(W.Point(new V3(prim.pos[v * 3], prim.pos[v * 3 + 1], prim.pos[v * 3 + 2]))));
                        uv.Add(prim.uv != null ? new Vector2(prim.uv[v * 2], 1 - prim.uv[v * 2 + 1]) : Vector2.zero);
                    }
                    var idx = prim.idx; int nt = idx != null ? idx.Length / 3 : n / 3;
                    for (int t = 0; t < nt; t++)
                    {
                        int a = idx != null ? idx[t * 3] : t * 3, b = idx != null ? idx[t * 3 + 1] : t * 3 + 1, c = idx != null ? idx[t * 3 + 2] : t * 3 + 2;
                        tris.Add(b0 + a); tris.Add(b0 + c); tris.Add(b0 + b);
                    }
                }
                if (tris.Count == 0) continue;
                var me = new Mesh { name = "l1-" + mi }; if (pos.Count > 65000) me.indexFormat = IndexFormat.UInt32;
                me.SetVertices(pos); me.SetUVs(0, uv); me.SetTriangles(tris, 0); me.RecalculateNormals(); me.RecalculateBounds();
                Add("l1-" + mi, me, gfx.Mat(mi, false));
            }
        }
        // bản 34: toạ độ ảnh lát lặp theo thế giới cho mặt vách (như Finish "paper") và độ sáng đỉnh: sáng đều, chỉ tối nhẹ sát chân tường
        static void PaperUV(List<Vector3> pos, List<Vector2> uv, List<int> tris, out List<Color> cols)
        {
            cols = new List<Color>(pos.Count); for (int i = 0; i < pos.Count; i++) cols.Add(Color.white);
            for (int t = 0; t + 2 < tris.Count; t += 3)
            {
                Vector3 a = pos[tris[t]], b = pos[tris[t + 1]], c = pos[tris[t + 2]];
                var n = Vector3.Cross(b - a, c - a); float ax = Mathf.Abs(n.x), az = Mathf.Abs(n.z);
                for (int k = 0; k < 3; k++)
                {
                    int vi = tris[t + k]; var p = pos[vi];
                    uv[vi] = new Vector2((ax > az ? p.z : p.x) / 3.7f, p.y / 3.48f);
                    float kk = Mathf.Clamp01(p.y / 3.2f); float lum = 0.8f + 0.2f * kk * kk * (3 - 2 * kk);
                    cols[vi] = new Color(lum, lum * 0.99f, lum * 0.95f, 1);
                }
            }
        }
        void GatherLights(List<Vector3> pos, List<int> tris, int f)
        {
            var cells = new Dictionary<(int, int), (Vector3 s, int n)>();
            for (int i = 0; i + 2 < tris.Count; i += 3)
            {
                var c = (pos[tris[i]] + pos[tris[i + 1]] + pos[tris[i + 2]]) / 3f;
                var key = (Mathf.RoundToInt(c.x / 1.6f), Mathf.RoundToInt(c.z / 1.6f));
                cells.TryGetValue(key, out var a); cells[key] = (a.s + c, a.n + 1);
            }
            foreach (var kv in cells) if (kv.Value.n >= 2) lights.Add((kv.Value.s / kv.Value.n - new Vector3(0, 0.4f, 0), f));
        }
        // độ sáng hiện tại của đèn số i (đèn hỏng chập chờn theo vật liệu; 60 giây cuối có khu mất điện từng lúc)
        public float LightK(int i, float t, float tense)
        {
            var (p, f) = lights[i]; float k = f >= 0 && f < flick.Count ? flick[f].k : 1;
            if (f == -2) k = Mathf.Sin(t * 7.3f + i * 1.7f) + Mathf.Sin(t * 19.1f + i) > -0.7f ? 1 : 0.5f; // bản 26: tấm đèn hỏng chập chờn (bản 31: chớp nhẹ, không tắt hẳn)
            if (tense > 0)
            {
                int zx = Mathf.FloorToInt(p.x / 24), zz = Mathf.FloorToInt(p.z / 24); float h = Mathf.Abs(Mathf.Sin(zx * 12.9898f + zz * 78.233f) * 43758.5453f) % 1;
                if (h < tense * 0.55f && Mathf.Sin(t * (0.8f + h) + h * 30) > 0.2f) k *= 0.4f; // bản 31: khu mất điện chỉ tối bớt (0,08 → 0,4), không đen hẳn
            }
            return k;
        }
        // như cutL0: tam giác dưới chỗ cắt giữ nguyên; đồ trần chỉ giữ khi nằm hẳn trên và nâng lên dy;
        // tam giác vắt qua chỗ cắt hạ đỉnh trên xuống, tính lại toạ độ ảnh trong mặt phẳng tam giác
        static readonly V3[] pp = new V3[3]; static readonly float[] uu = new float[6];
        static void Cut(GPrim prim, M4 W, bool isCeil, float wall, float dy, List<Vector3> pos, List<Vector2> uv, List<int> tris)
        {
            float e = wall + 0.01f; var idx = prim.idx; int n = idx != null ? idx.Length / 3 : prim.VCount / 3;
            for (int t = 0; t < n; t++)
            {
                int above = 0;
                for (int k = 0; k < 3; k++)
                {
                    int vi = idx != null ? idx[t * 3 + k] : t * 3 + k;
                    pp[k] = W.Point(new V3(prim.pos[vi * 3], prim.pos[vi * 3 + 1], prim.pos[vi * 3 + 2]));
                    if (prim.uv != null) { uu[k * 2] = prim.uv[vi * 2]; uu[k * 2 + 1] = prim.uv[vi * 2 + 1]; } else { uu[k * 2] = 0; uu[k * 2 + 1] = 0; }
                    if (pp[k].y > e) above++;
                }
                if (above > 0)
                {
                    if (isCeil) { if (above < 3) continue; for (int k = 0; k < 3; k++) pp[k].y += dy; }
                    else
                    {
                        if (above == 3) continue;
                        V3 a = pp[1] - pp[0], bb = pp[2] - pp[0];
                        float d00 = V3.Dot(a, a), d01 = V3.Dot(a, bb), d11 = V3.Dot(bb, bb), den = d00 * d11 - d01 * d01;
                        float u0 = uu[0], v0 = uu[1], u1 = uu[2], v1 = uu[3], u2 = uu[4], v2 = uu[5]; var p0 = pp[0];
                        for (int k = 0; k < 3; k++)
                        {
                            if (pp[k].y <= e) continue;
                            pp[k].y = wall;
                            if (System.Math.Abs(den) > 1e-12f)
                            {
                                var c = pp[k] - p0; float d20 = V3.Dot(c, a), d21 = V3.Dot(c, bb);
                                float w1 = (d11 * d20 - d01 * d21) / den, w2 = (d00 * d21 - d01 * d20) / den, w0 = 1 - w1 - w2;
                                uu[k * 2] = w0 * u0 + w1 * u1 + w2 * u2; uu[k * 2 + 1] = w0 * v0 + w1 * v1 + w2 * v2;
                            }
                        }
                    }
                }
                int i0 = pos.Count;
                for (int k = 0; k < 3; k++) { pos.Add(Cv.P(pp[k])); uv.Add(new Vector2(uu[k * 2], 1 - uu[k * 2 + 1])); }
                tris.Add(i0); tris.Add(i0 + 2); tris.Add(i0 + 1);
            }
        }

        // đèn chập chờn (gọi mỗi khung hình)
        // tense: bản 14, 60 giây cuối ván đèn hỏng chập chờn dày hơn, có lúc tắt hẳn
        public void Tick(float t, float tense = 0)
        {
            foreach (var f in flick)
            {
                float x = Mathf.Sin(t * 13 * f.sp * (1 + tense) + f.ph) + Mathf.Sin(t * 7.3f + f.ph * 2) + (Mathf.Sin(t * 0.7f * (1 + 2 * tense) + f.ph) > 0.6f - tense * 0.9f ? -2 : 0);
                float k = x > -0.6f ? 1 : 0.12f; f.k = k;
                f.m.SetVector("_Color", new Vector4(f.baseC.x * k, f.baseC.y * k, f.baseC.z * k, f.baseC.w));
            }
        }
        public void Destroy() { if (root) Object.Destroy(root); }
    }
}
