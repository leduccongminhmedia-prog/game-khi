// Đồ vật trong ván: cổng lối ra, trạm điện, ná cao su để nhặt, thùng gom chuối, chuối, vỏ chuối, hiệu ứng nhỏ
// (khói lướt né, đường đạn). Giống scene.js và drawWorld() của bản web. Hình dựng bằng MeshB (toạ độ three).
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using TDM.Core;

namespace TDM.Client
{
    public class PropsView
    {
        public GameObject root;
        class Gate { public Transform gate; public Renderer lamp; public float open, w; public bool opening; }
        class Station { public Transform bar; public Renderer light; public GameObject icon; }
        class Pick { public GameObject go; public Transform s; public Material ring; }
        class BinV { public Material beam; public Transform ring; }
        class Fx { public GameObject go; public Material m; public float t, d, a; public bool puff; public Vector3 s0; }
        readonly List<Gate> gates = new List<Gate>(); readonly List<Station> stations = new List<Station>(); readonly List<Pick> picks = new List<Pick>();
        readonly List<BinV> bins = new List<BinV>(); readonly List<GameObject> coins = new List<GameObject>(); readonly Dictionary<int, GameObject> peels = new Dictionary<int, GameObject>();
        readonly List<Fx> fx = new List<Fx>();
        GameObject keyGo, keyBeamGo; Transform keySpin; Material keyBeam;
        static Material metal, red, green, gray, stripe, barMat, wood, band, banana, peelMat, standMat;
        static Mesh peelMesh, bananaMesh, sphere, puffMesh;

        static GameObject Part(string n, Transform p, Mesh m, Material mat, Vector3? pos = null)
        {
            var go = new GameObject(n); go.transform.SetParent(p, false); if (pos.HasValue) go.transform.localPosition = pos.Value;
            go.AddComponent<MeshFilter>().sharedMesh = m; var r = go.AddComponent<MeshRenderer>(); r.sharedMaterial = mat; r.shadowCastingMode = ShadowCastingMode.Off; return go;
        }
        static Mesh BoxM(float w, float h, float d, Color c) { var b = new MeshB(); b.Box(0, -h / 2, 0, w, h, d, c, true, true); return b.Build("box"); }
        static Mesh CylM(float rt, float rb, float h, int seg, Color c) { var b = new MeshB(); CharView.Cyl(b, rt, rb, h, seg, V3.Zero, 0, c); return b.Build("cyl"); }
        // vòng tròn phẳng nằm ngang (RingGeometry xoay -90° quanh X)
        static Mesh Ring(float r0, float r1, int seg)
        {
            var b = new MeshB(); var up = new V3(0, 1, 0);
            for (int i = 0; i < seg; i++)
            {
                float a0 = i * Mathf.PI * 2 / seg, a1 = (i + 1) * Mathf.PI * 2 / seg; int q = b.Count;
                b.V(new V3(Mathf.Cos(a0) * r0, 0, Mathf.Sin(a0) * r0), up); b.V(new V3(Mathf.Cos(a1) * r0, 0, Mathf.Sin(a1) * r0), up);
                b.V(new V3(Mathf.Cos(a1) * r1, 0, Mathf.Sin(a1) * r1), up); b.V(new V3(Mathf.Cos(a0) * r1, 0, Mathf.Sin(a0) * r1), up);
                b.Quad(q, q + 3, q + 2, q + 1);
            }
            return b.Build("ring");
        }
        // ống hở hai đầu (thùng phễu, cột sáng)
        static Mesh Tube(float rt, float rb, float h, int seg)
        {
            var b = new MeshB();
            for (int i = 0; i < seg; i++)
            {
                float a0 = i * Mathf.PI * 2 / seg, a1 = (i + 1) * Mathf.PI * 2 / seg, s0 = Mathf.Sin(a0), c0 = Mathf.Cos(a0), s1 = Mathf.Sin(a1), c1 = Mathf.Cos(a1); int q = b.Count;
                b.V(new V3(rb * s0, -h / 2, rb * c0), new V3(s0, 0, c0)); b.V(new V3(rb * s1, -h / 2, rb * c1), new V3(s1, 0, c1));
                b.V(new V3(rt * s1, h / 2, rt * c1), new V3(s1, 0, c1)); b.V(new V3(rt * s0, h / 2, rt * c0), new V3(s0, 0, c0));
                b.Quad(q, q + 1, q + 2, q + 3);
            }
            return b.Build("tube");
        }
        static Material Glow(int hex, float a, bool add = false) { var m = Mats.Transparent(Mats.Unlit(Cv.Hex(hex, a)), add, false, 3000); m.SetFloat("_Cull", 0); return m; }
        static void InitMats()
        {
            if (metal) return;
            metal = Mats.Lit(Cv.Hex(0x5a5f66)); metal.SetFloat("_Metallic", 0.7f);
            red = Mats.Unlit(Cv.Hex(0xff3322)); green = Mats.Unlit(Cv.Hex(0x33ff66));
            gray = Mats.Lit(Cv.Hex(0x6d7377)); stripe = Mats.Lit(Cv.Hex(0xe0b020)); barMat = Mats.Unlit(Cv.Hex(0x33ff66));
            wood = Mats.Lit(Cv.Hex(0x6a4a2a)); band = Mats.Lit(Cv.Hex(0x3a3a3a)); band.SetFloat("_Cull", 0); standMat = Mats.Lit(Cv.Hex(0x55402a));
            banana = Mats.Lit(Cv.Hex(0xffd23a)); banana.SetColor("_EmissionColor", Cv.Hex(0x6a4a00));
            peelMat = Mats.Lit(Color.white, null, true); peelMat.SetColor("_EmissionColor", Cv.Hex(0x3a2a00) * 0.35f);
            sphere = CharView.Sphere(1, 12, 8);
        }
        // biển chữ: nền tối, chữ màu (TextMesh)
        public static GameObject Label(string text, Color col, Transform parent, Vector3 pos, float w, float h)
        {
            var g = new GameObject("label"); g.transform.SetParent(parent, false); g.transform.localPosition = pos;
            var bgM = Mats.Transparent(Mats.Unlit(new Color(10 / 255f, 10 / 255f, 14 / 255f, 0.85f), null, false, false, true), false, false, 3000); bgM.SetFloat("_Cull", 0);
            var q = GameObject.CreatePrimitive(PrimitiveType.Quad); Object.Destroy(q.GetComponent<Collider>()); q.transform.SetParent(g.transform, false); q.transform.localScale = new Vector3(w, h, 1);
            q.GetComponent<MeshRenderer>().sharedMaterial = bgM;
            var font = Resources.Load<Font>("fonts/DejaVuSans-Bold");
            for (int side = 0; side < 2; side++)
            {
                var t = new GameObject("text"); t.transform.SetParent(g.transform, false); t.transform.localPosition = new Vector3(0, 0, side == 0 ? -0.01f : 0.01f);
                if (side == 1) t.transform.localRotation = Quaternion.Euler(0, 180, 0);
                var tm = t.AddComponent<TextMesh>(); tm.text = I18n.T(text); tm.font = font; tm.fontSize = 64; tm.characterSize = h * 0.11f; tm.anchor = TextAnchor.MiddleCenter; tm.alignment = TextAlignment.Center; tm.color = col;
                var r = t.GetComponent<MeshRenderer>(); if (font) r.sharedMaterial = font.material; r.sharedMaterial.renderQueue = 3001;
            }
            return g;
        }

        public void Build(Game G, World w, Transform parent)
        {
            InitMats(); root = new GameObject("props"); root.transform.SetParent(parent, false);
            // cổng lối ra: song sắt trượt sang bên, đèn đỏ đổi xanh khi mở
            var barM = CylM(0.05f, 0.05f, 4.8f, 6, Color.white);
            foreach (var b in w.blockers)
            {
                var e = b.exit; var tan = new V3(-e.outDir.z, 0, e.outDir.x);
                var holder = new GameObject("gate"); holder.transform.SetParent(root.transform, false); holder.transform.localPosition = Cv.P(e.p);
                holder.transform.localRotation = Cv.Yaw(Mathf.Atan2(-tan.z, tan.x));
                var gate = new GameObject("bars"); gate.transform.SetParent(holder.transform, false);
                int n = Mathf.RoundToInt(e.w / 0.35f);
                for (int i = 0; i <= n; i++) Part("bar", gate.transform, barM, metal, Cv.P((i / (float)n - 0.5f) * e.w, 2.4f, 0));
                var rail = BoxM(e.w, 0.14f, 0.12f, Color.white);
                foreach (var y in new[] { 0.3f, 2.4f, 4.6f }) Part("rail", gate.transform, rail, metal, new Vector3(0, y, 0));
                var lamp = Part("lamp", holder.transform, sphere, red, Cv.P(0, 5.2f, 0.6f)); lamp.transform.localScale = Vector3.one * 0.22f;
                var lb = Label("LỐI RA", Cv.Hex(0xffdf6b), holder.transform, Cv.P(0, 5.75f, 0.62f), 2.2f, 0.55f); lb.transform.localRotation = Quaternion.Euler(0, 180, 0);
                gates.Add(new Gate { gate = gate.transform, lamp = lamp.GetComponent<Renderer>(), w = e.w });
            }
            // trạm điện
            var ctr = (w.play.min + w.play.max) * 0.5f;
            var boxM = BoxM(1.1f, 1.6f, 0.6f, Color.white); var strM = BoxM(1.12f, 0.14f, 0.62f, Color.white); var barM2 = BoxM(0.8f, 0.08f, 0.02f, Color.white);
            foreach (var s in G.tasks)
            {
                var g = new GameObject("station"); g.transform.SetParent(root.transform, false); g.transform.localPosition = Cv.P(s.p);
                g.transform.localRotation = Cv.Yaw(Mathf.Atan2(ctr.x - s.p.x, ctr.z - s.p.z));
                Part("box", g.transform, boxM, gray, new Vector3(0, 0.8f, 0)); Part("stripe", g.transform, strM, stripe, new Vector3(0, 1.45f, 0));
                var li = Part("light", g.transform, sphere, Object.Instantiate(red), Cv.P(0, 1.25f, 0.32f)); li.transform.localScale = Vector3.one * 0.1f;
                var bar = Part("bar", g.transform, barM2, barMat, Cv.P(0, 1.0f, 0.31f)); bar.transform.localScale = new Vector3(0.001f, 1, 1);
                bool brk = G.mode == "song"; // chế độ Sống sót: cầu dao (bật để cửa thoát mở sớm hơn)
                if (brk) { var lv = Part("lever", g.transform, BoxM(0.12f, 0.5f, 0.12f, Color.white), stripe, Cv.P(0.3f, 1.2f, 0.35f)); lv.transform.localRotation = Quaternion.Euler(-30, 0, 0); }
                var ic = Label(brk ? UiKit.L("CẦU DAO", "BREAKER") : UiKit.L("⚡ TRẠM ĐIỆN", "⚡ POWER"), Cv.Hex(brk ? 0x58c8ff : 0xffd23a), g.transform, new Vector3(0, 2.2f, 0), 1.6f, 0.4f);
                ic.AddComponent<Billboard>();
                stations.Add(new Station { bar = bar.transform, light = li.GetComponent<Renderer>(), icon = ic });
            }
            if (!bananaMesh) bananaMesh = BananaMesh();
            // chìa khoá (chế độ Chạy trốn): vàng, xoay, có cột sáng khi cổng đã có điện
            if (G.mode == "thoat")
            {
                keyGo = new GameObject("key"); keyGo.transform.SetParent(root.transform, false);
                var km = Mats.Lit(Cv.Hex(0xffd23a)); km.SetColor("_EmissionColor", Cv.Hex(0x8a6a00)); km.SetFloat("_Metallic", 0.6f);
                keySpin = new GameObject("spin").transform; keySpin.SetParent(keyGo.transform, false); keySpin.localScale = Vector3.one * 1.5f;
                var bow = Part("bow", keySpin, Ring(0.1f, 0.2f, 20), km); bow.transform.localRotation = Quaternion.Euler(90, 0, 0);
                Part("shaft", keySpin, BoxM(0.06f, 0.5f, 0.06f, Color.white), km, new Vector3(0, -0.45f, 0));
                Part("t1", keySpin, BoxM(0.13f, 0.06f, 0.06f, Color.white), km, new Vector3(0.08f, -0.6f, 0));
                Part("t2", keySpin, BoxM(0.1f, 0.06f, 0.06f, Color.white), km, new Vector3(0.07f, -0.7f, 0));
                keyBeam = Glow(0xffd23a, 0.2f); keyBeamGo = Part("beam", keyGo.transform, Tube(0.35f, 0.35f, 8, 16), keyBeam, new Vector3(0, 4, 0));
                keyGo.SetActive(false);
            }
            foreach (var k in G.coins) { var b = Part("banana", root.transform, bananaMesh, banana, Cv.P(k.p)); coins.Add(b); }
            var binBox = BoxM(1, 0.8f, 1, Color.white); var bandM = BoxM(1.04f, 0.07f, 1.04f, Color.white); var fun = Tube(0.55f, 0.3f, 0.3f, 12); var beamM = Tube(0.5f, 0.5f, 6, 16); var ringM = Ring(1.2f, 1.45f, 28);
            foreach (var b in G.bins)
            {
                var g = new GameObject("bin"); g.transform.SetParent(root.transform, false); g.transform.localPosition = Cv.P(b.p);
                Part("box", g.transform, binBox, wood, new Vector3(0, 0.4f, 0));
                foreach (var y in new[] { 0.15f, 0.65f }) Part("band", g.transform, bandM, band, new Vector3(0, y, 0));
                Part("funnel", g.transform, fun, band, new Vector3(0, 0.95f, 0));
                var bm = Glow(0x5ad06e, 0.18f); Part("beam", g.transform, beamM, bm, new Vector3(0, 3.1f, 0));
                var rm = Glow(0x5ad06e, 0.55f); var ring = Part("ring", g.transform, ringM, rm, new Vector3(0, 0.03f, 0));
                bins.Add(new BinV { beam = bm, ring = ring.transform });
            }
        }
        Pick MakePick()
        {
            var g = new GameObject("pickup"); g.transform.SetParent(root.transform, false);
            Part("stand", g.transform, CylM(0.3f, 0.36f, 0.5f, 10, Color.white), standMat, new Vector3(0, 0.25f, 0));
            var s = Part("sling", g.transform, CharView.SlingMesh(), CharView.VcolMat, new Vector3(0, 0.85f, 0)); s.transform.localScale = Vector3.one * 1.8f;
            var rm = Glow(0xffcc33, 0.6f); Part("ring", g.transform, Ring(0.45f, 0.6f, 24), rm, new Vector3(0, 0.03f, 0));
            return new Pick { go = g, s = s.transform, ring = rm };
        }
        static Mesh BananaMesh()
        {
            // ống cong bậc hai từ (-0.22,0.1) qua (0,-0.12) tới (0.22,0.1), bán kính 0.06
            var b = new MeshB(); int seg = 10, rs = 6; var pts = new List<V3>();
            for (int i = 0; i <= seg; i++) { float t = i / (float)seg, u = 1 - t; pts.Add(new V3(u * u * -0.22f + 2 * u * t * 0 + t * t * 0.22f, u * u * 0.1f + 2 * u * t * -0.12f + t * t * 0.1f, 0)); }
            for (int i = 0; i <= seg; i++)
            {
                var T = (pts[Mathf.Min(seg, i + 1)] - pts[Mathf.Max(0, i - 1)]).Normalized; var N = V3.Cross(T, new V3(0, 0, 1)).Normalized; var B = new V3(0, 0, 1);
                for (int j = 0; j <= rs; j++) { float a = j / (float)rs * Mathf.PI * 2; var d = N * Mathf.Cos(a) + B * Mathf.Sin(a); b.V(pts[i] + d * 0.06f, d); }
            }
            for (int i = 0; i < seg; i++) for (int j = 0; j < rs; j++) { int a = i * (rs + 1) + j, c = a + rs + 1; b.Quad(a, c, c + 1, a + 1); }
            return b.Build("banana");
        }
        // vỏ chuối: ba cánh vỏ dài ngắn khác nhau, cong vểnh lên, đầu cánh thâm nâu, cuống nâu.
        // (trước đây bốn cánh đều nhau nhìn từ trên xuống giống ngôi sao bốn cánh, nên đổi cho ra hình vỏ chuối)
        static Mesh PeelMesh()
        {
            var b = new MeshB();
            float[] RY = { 0.25f, 2.35f, 4.05f }, LEN = { 2.2f, 1.65f, 1.95f }, CURL = { -0.42f, -0.3f, -0.5f };
            for (int k = 0; k < 3; k++)
            {
                float ry = RY[k], len = LEN[k]; int ws = 8, hs = 5; int s0 = b.Count;
                for (int y = 0; y <= hs; y++) for (int x = 0; x <= ws; x++)
                    {
                        float th = y / (float)hs * Mathf.PI, ph = x / (float)ws * Mathf.PI * 2;
                        var p = new V3(-0.1f * Mathf.Cos(ph) * Mathf.Sin(th), 0.1f * Mathf.Cos(th), 0.1f * Mathf.Sin(ph) * Mathf.Sin(th));
                        var n = new V3(p.x / 1, p.y / 0.22f, p.z / len).Normalized; p = new V3(p.x, p.y * 0.22f + 0.025f, p.z * len + 0.18f);
                        // cánh cong vểnh dần về phía đầu (nghiêng nhiều hơn khi xa cuống)
                        float u = Mathf.Clamp01((p.z - 0.05f) / 0.35f), a = CURL[k] * u;
                        float cx = Mathf.Cos(a), sx = Mathf.Sin(a); p = new V3(p.x, p.y * cx - p.z * sx, p.y * sx + p.z * cx); n = new V3(n.x, n.y * cx - n.z * sx, n.y * sx + n.z * cx);
                        float cy = Mathf.Cos(ry), sy = Mathf.Sin(ry); p = new V3(p.x * cy + p.z * sy, p.y, -p.x * sy + p.z * cy); n = new V3(n.x * cy + n.z * sy, n.y, -n.x * sy + n.z * cy);
                        float r = Mathf.Sqrt(p.x * p.x + p.z * p.z), tip = Mathf.Clamp01((r - 0.26f) / 0.14f);
                        float spot = ((x * 7 + y * 13 + k * 5) % 9 == 0) ? 0.45f : 0; // vài đốm thâm
                        float d = Mathf.Max(tip, spot);
                        b.V(p, n, 0, 0, new Color(Mathf.Lerp(0.93f, 0.33f, d), Mathf.Lerp(0.8f, 0.21f, d), Mathf.Lerp(0.2f, 0.07f, d)).gamma);
                    }
                for (int y = 0; y < hs; y++) for (int x = 0; x < ws; x++) { int a = s0 + y * (ws + 1) + x, c = a + ws + 1; b.Quad(a, a + 1, c + 1, c); }
            }
            CharView.Cyl(b, 0.05f, 0.065f, 0.16f, 7, new V3(0, 0.07f, 0), 0, new Color(0.33f, 0.22f, 0.1f).gamma);
            return b.Build("peel");
        }

        // ---- sự kiện
        public void OpenGates(int[] idx) { for (int i = 0; i < gates.Count; i++) if (idx == null || System.Array.IndexOf(idx, i) >= 0) { gates[i].opening = true; gates[i].lamp.sharedMaterial = green; } }
        public void AddPeel(int id, V3 p) { if (!peelMesh) peelMesh = PeelMesh(); var m = Part("peel", root.transform, peelMesh, peelMat, Cv.P(p)); m.transform.localRotation = Quaternion.Euler(0, Random.value * 360, 0); peels[id] = m; }
        public void RemovePeel(int id) { if (peels.TryGetValue(id, out var m)) { Object.Destroy(m); peels.Remove(id); } }
        public void Puff(V3 p, int color, float r = 0.5f, float sy = 1, float d = 0.6f, float a = 0.7f, float dy = 0.6f)
        {
            var m = Mats.Transparent(Mats.Unlit(Cv.Hex(color, a)), false, false, 3000);
            var go = Part("puff", root.transform, sphere, m, Cv.P(p.x, p.y + dy, p.z)); go.transform.localScale = new Vector3(r, r * sy, r);
            fx.Add(new Fx { go = go, m = m, d = d, a = a, puff = true, s0 = go.transform.localScale });
        }
        public void Dash(V3 p) => Puff(p, 0xd8cfb8, 0.45f, 0.5f, 0.45f, 0.45f, 0.35f);
        public void Tracer(V3 a, V3 b, bool hit)
        {
            var go = new GameObject("tracer"); go.transform.SetParent(root.transform, false);
            var lr = go.AddComponent<LineRenderer>(); lr.useWorldSpace = true; lr.positionCount = 2; lr.SetPosition(0, Cv.P(a)); lr.SetPosition(1, Cv.P(b)); lr.widthMultiplier = 0.02f;
            var m = Mats.Transparent(Mats.Unlit(Cv.Hex(hit ? 0xffe066 : 0xffffff, 0.9f)), false, false, 3000); lr.sharedMaterial = m;
            fx.Add(new Fx { go = go, m = m, d = 0.18f, a = 0.9f });
            var s = Part("pebble", root.transform, sphere, Mats.Unlit(Cv.Hex(0x9a8f80)), Cv.P(b)); s.transform.localScale = Vector3.one * 0.06f;
            fx.Add(new Fx { go = s, d = 0.5f });
        }

        // ---- mỗi khung hình
        public void Tick(Game G, float dt, float t)
        {
            for (int i = 0; i < stations.Count && i < G.tasks.Count; i++)
            {
                var s = G.tasks[i]; var u = stations[i];
                u.bar.localScale = new Vector3(Mathf.Max(0.001f, s.prog), 1, 1);
                u.light.sharedMaterial.SetColor("_Color", Cv.Hex(s.done ? 0x33ff66 : s.who > 0 ? 0xffcc33 : 0xff3322));
                if (u.icon.activeSelf == s.done) u.icon.SetActive(!s.done);
            }
            while (picks.Count < G.pickups.Count) picks.Add(MakePick());
            for (int i = 0; i < picks.Count; i++)
            {
                var o = picks[i]; var p = i < G.pickups.Count ? G.pickups[i] : null; bool on = p != null && p.on;
                if (o.go.activeSelf != on) o.go.SetActive(on); if (!on) continue;
                o.go.transform.localPosition = Cv.P(p.p); o.s.Rotate(0, -dt * 1.5f * Mathf.Rad2Deg, 0);
                var c = Cv.Hex(0xffcc33, 0.4f + 0.25f * Mathf.Sin(t * 4)); o.ring.SetColor("_Color", c);
            }
            for (int i = 0; i < bins.Count && i < G.bins.Count; i++)
            {
                var b = G.bins[i]; float k = b.pulse > 0 ? b.pulse / 0.6f : 0;
                bins[i].beam.SetColor("_Color", Cv.Hex(0x5ad06e, 0.14f + 0.06f * Mathf.Sin(t * 2 + i) + k * 0.5f)); bins[i].ring.localScale = Vector3.one * (1 + k * 0.6f);
            }
            for (int i = 0; i < coins.Count && i < G.coins.Count; i++)
            {
                var k = G.coins[i]; var b = coins[i]; if (b.activeSelf != k.on) b.SetActive(k.on); if (!k.on) continue;
                b.transform.Rotate(0, -dt * 2 * Mathf.Rad2Deg, 0, Space.World); b.transform.localPosition = Cv.P(k.p.x, k.p.y + Mathf.Sin(t * 3 + i) * 0.08f, k.p.z);
            }
            if (keyGo)
            {
                bool show = !G.exitsOpen && (G.keyOn || (G.keyBy != null && G.keyBy.alive && !G.keyBy.escaped));
                if (keyGo.activeSelf != show) keyGo.SetActive(show);
                if (show)
                {
                    var kb = G.keyBy;
                    keyGo.transform.localPosition = kb != null ? Cv.P(kb.pos.x, kb.pos.y + kb.h + 0.7f, kb.pos.z) : Cv.P(G.keyP.x, G.keyP.y + 0.9f + Mathf.Sin(t * 2.5f) * 0.12f, G.keyP.z);
                    keySpin.Rotate(0, dt * 120, 0, Space.Self);
                    bool beam = kb == null && G.powered; if (keyBeamGo.activeSelf != beam) keyBeamGo.SetActive(beam);
                    if (beam) keyBeam.SetColor("_Color", Cv.Hex(0xffd23a, 0.16f + 0.08f * Mathf.Sin(t * 3)));
                }
            }
            foreach (var g in gates) if (g.opening && g.open < 1) { g.open = Mathf.Min(1, g.open + dt * 0.6f); g.gate.localPosition = new Vector3(-g.open * g.w, 0, 0); }
            for (int i = fx.Count - 1; i >= 0; i--)
            {
                var f = fx[i]; f.t += dt; float k = f.t / f.d;
                if (k >= 1) { Object.Destroy(f.go); if (f.m) Object.Destroy(f.m); fx.RemoveAt(i); continue; }
                if (f.puff) f.go.transform.localScale = f.s0 * (1 + k * 2);
                if (f.m) { var c = f.m.GetColor("_Color"); c.a = f.a * (1 - k); f.m.SetColor("_Color", c); }
            }
        }
        public void Destroy() { if (root) Object.Destroy(root); }
    }

    // biển chữ luôn quay về máy quay
    public class Billboard : MonoBehaviour
    {
        void LateUpdate() { var c = Camera.main; if (c) transform.rotation = Quaternion.LookRotation(transform.position - c.transform.position, Vector3.up); }
    }
}
