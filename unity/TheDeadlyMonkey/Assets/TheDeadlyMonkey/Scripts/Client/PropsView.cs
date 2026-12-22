// Đồ vật trong ván: cổng lối ra, trạm điện, ná cao su để nhặt, thùng gom chuối, chuối, hiệu ứng nhỏ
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
        class Gate { public Transform gate; public Renderer lamp; public float open, w; public bool opening, lift; public Vector3 p0; } // bản 43: lift = cổng của map nâng thẳng lên 3,25 m
        float cageK; // bản 43: cánh lồng quái của map Mất Điện mở ra khi quái được thả
        class Station { public Transform bar; public Renderer light; public GameObject icon; }
        class Pick { public GameObject go; public Transform s; public Material ring; public int kind; }
        class LockV { public Transform door, g; public float ang, hitT; public bool model; public int hp = Tuning.LockerHp; public Quaternion r0; public Vector3 p0; }
        class DoorV { public Transform hinge, hinge2, leaf; public float ang, shake; public int st; }
        readonly List<DoorV> doorV = new List<DoorV>();
        class SmokeV { public GameObject go; public Material m; public Transform[] balls; }
        class BinV { public Material beam; public Transform ring; }
        class Fx { public GameObject go; public Material m; public float t, d, a; public bool puff, pooled; public Vector3 s0; }
        // bản 27: khói bụi dùng lại (không tạo vật thể và vật liệu mới mỗi lần, đỡ giật do dọn rác trên điện thoại)
        readonly Stack<Fx> puffPool = new Stack<Fx>();
        // bản 44: sỏi khỉ ném (Vượt nước): chỉ để nhìn, máy chủ / mô phỏng quyết định chỗ rơi
        class Pebble { public Transform t; public V3 p, v; public float life; }
        readonly List<Pebble> pebbles = new List<Pebble>(); Material pebbleMat;
        readonly List<Gate> gates = new List<Gate>(); readonly List<Station> stations = new List<Station>(); readonly List<Pick> picks = new List<Pick>();
        readonly List<BinV> bins = new List<BinV>(); readonly List<GameObject> coins = new List<GameObject>();
        readonly List<Fx> fx = new List<Fx>();
        readonly List<LockV> lockV = new List<LockV>(); readonly List<SmokeV> smokeV = new List<SmokeV>();
        GameObject keyGo, keyBeamGo; Transform keySpin; Material keyBeam;
        static Material metal, red, green, gray, stripe, barMat, wood, band, banana, standMat, lockMat, lockDark, white, crossM, yellowM, blackM;
        static Mesh bananaMesh, sphere, puffMesh;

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
            sphere = CharView.Sphere(1, 12, 8);
            lockMat = Mats.Lit(Cv.Hex(0x6f7a5e)); lockMat.SetFloat("_Metallic", 0.5f); lockDark = Mats.Lit(Cv.Hex(0x1c1f18));
            white = Mats.Lit(Cv.Hex(0xeeeeee)); crossM = Mats.Unlit(Cv.Hex(0xdd2233)); yellowM = Mats.Lit(Cv.Hex(0xe8c020)); blackM = Mats.Lit(Cv.Hex(0x222222));
        }
        // biển chữ: nền tối, chữ màu (bản 20: Text giao diện trong thế giới)
        static Material labelBg;
        public static GameObject Label(string text, Color col, Transform parent, Vector3 pos, float w, float h)
        {
            var g = new GameObject("label"); g.transform.SetParent(parent, false); g.transform.localPosition = pos;
            // bản 27: nền biển đặc và ghi chiều sâu, nên chữ mặt sau bị che hẳn; trước đây nền trong mờ không ghi chiều sâu
            // nên chữ mặt sau (bị lật ngược) hiện xuyên qua đè lên chữ mặt trước, nhìn như chữ lỗi ("THANG MÁY" thành chữ loằng ngoằng)
            var bgM = Mats.Unlit(new Color(10 / 255f, 10 / 255f, 14 / 255f, 1), null, false, false, true); bgM.SetFloat("_Cull", 0);
            if (labelBg == null) labelBg = bgM; else { Object.Destroy(bgM); bgM = labelBg; }
            var q = GameObject.CreatePrimitive(PrimitiveType.Quad); Object.Destroy(q.GetComponent<Collider>()); q.transform.SetParent(g.transform, false); q.transform.localScale = new Vector3(w, h, 1);
            q.GetComponent<MeshRenderer>().sharedMaterial = bgM;
            var font = Resources.Load<Font>("fonts/DejaVuSans-Bold");
            string txt = I18n.T(text);
            // bản 20: chữ trên biển vẽ bằng Text của giao diện (canvas trong thế giới) thay cho TextMesh.
            // TextMesh trên máy bạn vẫn vẽ sai dấu ("CẦU DAO" thành "OẦU DẦO") vì bảng ký tự của font động đổi mà lưới chữ không dựng lại;
            // Text của giao diện tự dựng lại khi bảng ký tự đổi (giống mọi chữ tiếng Việt trong menu).
            for (int side = 0; side < 2; side++)
            {
                var cg = new GameObject("text", typeof(RectTransform)); cg.transform.SetParent(g.transform, false);
                cg.transform.localPosition = new Vector3(0, 0, side == 0 ? -0.012f : 0.012f);
                if (side == 1) cg.transform.localRotation = Quaternion.Euler(0, 180, 0);
                var cv = cg.AddComponent<Canvas>(); cv.renderMode = RenderMode.WorldSpace; cv.sortingOrder = 1;
                var crt = (RectTransform)cg.transform; crt.sizeDelta = new Vector2(w * 250, h * 250); crt.localScale = Vector3.one * 0.004f; // chữ dựng ở cỡ lớn rồi thu nhỏ cho nét
                var tg = new GameObject("t", typeof(RectTransform)); tg.transform.SetParent(cg.transform, false);
                var trt = (RectTransform)tg.transform; trt.anchorMin = Vector2.zero; trt.anchorMax = Vector2.one; trt.offsetMin = new Vector2(10, 4); trt.offsetMax = new Vector2(-10, -4);
                var tx = tg.AddComponent<UnityEngine.UI.Text>(); tx.font = font ? font : UiKit.FB; tx.text = txt; tx.color = col; tx.alignment = TextAnchor.MiddleCenter;
                tx.fontSize = Mathf.RoundToInt(h * 250 * 0.62f); tx.resizeTextForBestFit = true; tx.resizeTextMinSize = 8; tx.resizeTextMaxSize = tx.fontSize;
                tx.horizontalOverflow = HorizontalWrapMode.Wrap; tx.verticalOverflow = VerticalWrapMode.Truncate; tx.raycastTarget = false;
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
                if (b.exit == null) continue; // bản 14: cửa sập vẽ riêng
                var e = b.exit; var tan = new V3(-e.outDir.z, 0, e.outDir.x);
                if (LevelView.Dyn.TryGetValue("Gate" + gates.Count, out var dg) && dg)
                {
                    // bản 43: cổng có sẵn trong map: dùng tấm cửa của map, chỉ thêm đèn đỏ / xanh phía trên
                    var lamp2 = Part("lamp", root.transform, sphere, red, Cv.P(e.p.x, e.p.y + 3.4f, e.p.z)); lamp2.transform.localScale = Vector3.one * 0.22f;
                    gates.Add(new Gate { gate = dg, lamp = lamp2.GetComponent<Renderer>(), w = e.w, lift = true, p0 = dg.localPosition });
                    continue;
                }
                var holder = new GameObject("gate"); holder.transform.SetParent(root.transform, false); holder.transform.localPosition = Cv.P(e.p);
                holder.transform.localRotation = Cv.Yaw(Mathf.Atan2(-tan.z, tan.x));
                var gate = new GameObject("bars"); gate.transform.SetParent(holder.transform, false);
                int n = Mathf.RoundToInt(e.w / 0.35f);
                for (int i = 0; i <= n; i++) Part("bar", gate.transform, barM, metal, Cv.P((i / (float)n - 0.5f) * e.w, 2.4f, 0));
                var rail = BoxM(e.w, 0.14f, 0.12f, Color.white);
                foreach (var y in new[] { 0.3f, 2.4f, 4.6f }) Part("rail", gate.transform, rail, metal, new Vector3(0, y, 0));
                var lamp = Part("lamp", holder.transform, sphere, red, Cv.P(0, 5.2f, 0.6f)); lamp.transform.localScale = Vector3.one * 0.22f;
                var lb = Label("LỐI RA", Cv.Hex(0xffdf6b), holder.transform, Cv.P(0, 5.75f, 0.62f), 2.2f, 0.55f); lb.transform.localRotation = Quaternion.Euler(0, 180, 0);
                float gk = w.src != null && w.src.ceil > 0 ? Mathf.Min(1, (w.src.ceil - 0.15f) / 6.05f) : 1; holder.transform.localScale = new Vector3(1, gk, 1); // bản 36: trần thấp 4,2 m thì cổng thấp lại cho vừa
                gates.Add(new Gate { gate = gate.transform, lamp = lamp.GetComponent<Renderer>(), w = e.w });
            }
            // bản 14: cửa sập (cánh gỗ quay quanh bản lề) và giàn xà để đu
            doorV.Clear();
            foreach (var d in w.doors)
            {
                var hold = new GameObject("door"); hold.transform.SetParent(root.transform, false);
                hold.transform.localPosition = Cv.P(d.p - d.tan * (d.w / 2)); hold.transform.localRotation = Cv.Yaw(Mathf.Atan2(-d.tan.z, d.tan.x));
                var hinge = new GameObject("hinge").transform; hinge.SetParent(hold.transform, false);
                // bản 14: cửa hai cánh từ mô hình Sketchfab (Wooden Door), thiếu tệp thì một tấm gỗ tự vẽ
                float hw = (d.w - 0.06f) / 2;
                var l1 = GlbProp.Make("prop-door", hinge, new Vector3(hw, d.h - 0.05f, 0.14f), 0, 0, true);
                Transform hinge2 = null, leaf;
                if (l1)
                {
                    l1.transform.localPosition = new Vector3(hw / 2, 0, 0); leaf = l1.transform;
                    hinge2 = new GameObject("hinge2").transform; hinge2.SetParent(hold.transform, false); hinge2.localPosition = new Vector3(d.w, 0, 0);
                    var l2 = GlbProp.Make("prop-door", hinge2, new Vector3(hw, d.h - 0.05f, 0.14f), 0, 180, true); if (l2) l2.transform.localPosition = new Vector3(-hw / 2, 0, 0);
                }
                else
                {
                    var lf = Part("leaf", hinge, BoxM(d.w - 0.06f, d.h - 0.05f, 0.14f, Color.white), wood, new Vector3((d.w - 0.06f) / 2, (d.h - 0.05f) / 2, 0));
                    Part("bar", lf.transform, BoxM(d.w * 0.8f, 0.12f, 0.2f, Color.white), metal, new Vector3(0, -d.h * 0.3f, 0));
                    Part("bar", lf.transform, BoxM(d.w * 0.8f, 0.12f, 0.2f, Color.white), metal, new Vector3(0, d.h * 0.2f, 0));
                    leaf = lf.transform;
                }
                doorV.Add(new DoorV { hinge = hinge, hinge2 = hinge2, leaf = leaf, ang = 95, st = 0 });
            }
            if (w.markers.bars.Count > 0)
            {
                var pipe = new MeshB();
                foreach (var bar in w.markers.bars)
                {
                    var a = bar.a; var b2 = bar.b; float L = V3.Dist(a, b2); bool ax = Mathf.Abs(b2.x - a.x) > Mathf.Abs(b2.z - a.z);
                    var c = (a + b2) * 0.5f;
                    pipe.Box(c.x, c.y - 0.07f, c.z, ax ? L + 0.3f : 0.14f, 0.14f, ax ? 0.14f : L + 0.3f, Color.white, true, true);
                    // tay nắm quấn băng vàng đen ở hai đầu cho dễ thấy
                    pipe.Box(a.x, a.y - 0.09f, a.z, 0.36f, 0.18f, 0.36f, new Color(0.9f, 0.75f, 0.2f), true, true); pipe.Box(b2.x, b2.y - 0.09f, b2.z, 0.36f, 0.18f, 0.36f, new Color(0.9f, 0.75f, 0.2f), true, true);
                }
                var pg = new GameObject("bars"); pg.transform.SetParent(root.transform, false);
                pg.AddComponent<MeshFilter>().sharedMesh = pipe.Build("bars"); var pr = pg.AddComponent<MeshRenderer>(); pr.sharedMaterial = metal; pr.shadowCastingMode = ShadowCastingMode.Off;
            }
            // trạm điện
            var ctr = (w.play.min + w.play.max) * 0.5f;
            var boxM = BoxM(1.1f, 1.6f, 0.6f, Color.white); var strM = BoxM(1.12f, 0.14f, 0.62f, Color.white); var barM2 = BoxM(0.8f, 0.08f, 0.02f, Color.white);
            foreach (var s in G.tasks)
            {
                var g = new GameObject("station"); g.transform.SetParent(root.transform, false); g.transform.localPosition = Cv.P(s.p);
                g.transform.localRotation = Cv.Yaw(Mathf.Atan2(ctr.x - s.p.x, ctr.z - s.p.z));
                // bản 14: tủ điện từ mô hình Sketchfab (Distribution_Box), thiếu tệp thì vẽ hộp như cũ
                bool own = w.src != null && w.src.own; // bản 43: trạm điện có sẵn trong map: không đặt thêm tủ điện
                var dbox = own ? null : GlbProp.Make("prop-breaker", g.transform, new Vector3(0, 2.1f, 0), 19, 90);
                if (own) { g.transform.localPosition = Cv.P(s.p.x, s.p.y + 1.4f, s.p.z); }
                else if (!dbox) { Part("box", g.transform, boxM, gray, new Vector3(0, 0.8f, 0)); Part("stripe", g.transform, strM, stripe, new Vector3(0, 1.45f, 0)); }
                var li = Part("light", g.transform, sphere, Object.Instantiate(red), Cv.P(0, 1.25f, 0.32f)); li.transform.localScale = Vector3.one * 0.1f;
                var bar = Part("bar", g.transform, barM2, barMat, Cv.P(0, 1.0f, 0.31f)); bar.transform.localScale = new Vector3(0.001f, 1, 1);
                bool brk = G.mode == "song"; // chế độ Sống sót: cầu dao (bật để cửa thoát mở sớm hơn)
                if (brk) { var lv = Part("lever", g.transform, BoxM(0.12f, 0.5f, 0.12f, Color.white), stripe, Cv.P(0.3f, 1.2f, 0.35f)); lv.transform.localRotation = Quaternion.Euler(-30, 0, 0); }
                var ic = Label(brk ? UiKit.L("CẦU DAO", "BREAKER") : UiKit.L("TRẠM ĐIỆN", "POWER"), Cv.Hex(brk ? 0x58c8ff : 0xffd23a), g.transform, new Vector3(0, 2.2f, 0), 1.6f, 0.4f);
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
                var kmod = GlbProp.Make("prop-key", keySpin, new Vector3(0, 0.62f, 0));
                if (kmod) kmod.transform.localPosition = new Vector3(0, -0.75f, 0);
                if (!kmod) {
                var bow = Part("bow", keySpin, Ring(0.1f, 0.2f, 20), km); bow.transform.localRotation = Quaternion.Euler(90, 0, 0);
                Part("shaft", keySpin, BoxM(0.06f, 0.5f, 0.06f, Color.white), km, new Vector3(0, -0.45f, 0));
                Part("t1", keySpin, BoxM(0.13f, 0.06f, 0.06f, Color.white), km, new Vector3(0.08f, -0.6f, 0));
                Part("t2", keySpin, BoxM(0.1f, 0.06f, 0.06f, Color.white), km, new Vector3(0.07f, -0.7f, 0)); }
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
            // bản 11: tủ trốn (tủ sắt cũ dựa tường, cửa bản lề bên trái, có khe thông gió)
            var bodyM = BoxM(1.0f, 2.1f, 0.62f, Color.white); var doorM = BoxM(0.92f, 1.96f, 0.05f, Color.white); var slotM = BoxM(0.6f, 0.04f, 0.02f, Color.white);
            var innerM = BoxM(0.9f, 1.95f, 0.02f, Color.white);
            foreach (var l in G.lockers)
            {
                var g = new GameObject("locker"); g.transform.SetParent(root.transform, false);
                g.transform.localPosition = Cv.P(l.p); g.transform.localRotation = Cv.Yaw(l.yaw);
                // bản 14: tủ sắt từ mô hình Sketchfab (Game Locker), mặt tủ quay ra trước; mở tủ thì cả tủ rung lên
                var lm = GlbProp.Make("prop-locker", g.transform, new Vector3(0, 2.15f, 0.75f), -1, 90);
                if (lm) { if (LookFx.level != null && LookFx.level.baked) BrightLocker(lm); lockV.Add(new LockV { door = lm.transform, model = true, g = g.transform, r0 = g.transform.localRotation, p0 = g.transform.localPosition }); continue; }
                Part("body", g.transform, bodyM, lockMat, new Vector3(0, 1.05f, 0));
                Part("inner", g.transform, innerM, lockDark, new Vector3(0, 1.05f, 0.32f));
                var hinge = new GameObject("hinge").transform; hinge.SetParent(g.transform, false); hinge.localPosition = new Vector3(0.46f, 0, 0.34f); // x lật: +x Unity = bên trái nhìn từ trước
                Part("door", hinge, doorM, lockMat, new Vector3(-0.46f, 1.05f, 0));
                for (int k = 0; k < 4; k++) Part("slot", hinge, slotM, lockDark, new Vector3(-0.46f, 1.75f - k * 0.09f, 0.03f));
                Part("handle", hinge, BoxM(0.04f, 0.18f, 0.05f, Color.white), metal, new Vector3(-0.82f, 1.05f, 0.05f));
                lockV.Add(new LockV { door = hinge, g = g.transform, r0 = g.transform.localRotation, p0 = g.transform.localPosition });
            }
        }
        // bản 49: mô hình tủ khai là kim loại hoàn toàn nên gần như đen; ở map nướng sáng dùng bản sơn thường (Vượt nước giữ nguyên)
        static Material lockPaint;
        static void BrightLocker(GameObject g)
        {
            foreach (var r in g.GetComponentsInChildren<Renderer>(true))
            {
                if (!r.sharedMaterial) continue;
                if (!lockPaint) { lockPaint = new Material(r.sharedMaterial) { name = "locker49" }; lockPaint.SetFloat("_Metallic", 0.45f); }
                r.sharedMaterial = lockPaint;
            }
        }
        public void LockHit(int i, int hp) { if (i >= 0 && i < lockV.Count) { lockV[i].hitT = hp <= 0 ? 0.6f : 0.4f; lockV[i].hp = hp; } }
        static readonly int[] RingCol = { 0xffcc33, 0xfff1a0, 0x9fb4c0, 0xff5566 };
        static int RingC(int kind) => kind == PickK.Radio ? 0x58c8ff : kind == PickK.Page ? 0xe9dfb8 : RingCol[Mathf.Clamp(kind, 0, 3)];
        Pick MakePick(int kind)
        {
            var g = new GameObject("pickup"); g.transform.SetParent(root.transform, false);
            Part("stand", g.transform, CylM(0.3f, 0.36f, 0.5f, 10, Color.white), standMat, new Vector3(0, 0.25f, 0));
            GameObject s;
            var pm = kind == ItemK.Light ? GlbProp.Make("prop-flashlight", g.transform, new Vector3(0.44f, 0, 0)) : kind == ItemK.Smoke ? GlbProp.Make("prop-smoke", g.transform, new Vector3(0, 0.34f, 0)) : kind == 0 ? GlbProp.Make("prop-sling", g.transform, new Vector3(0, 0.5f, 0)) : null;
            if (pm)
            {
                // bản 14: mô hình Sketchfab cho đèn pin, bom khói, ná cao su
                s = new GameObject("model"); s.transform.SetParent(g.transform, false); s.transform.localPosition = new Vector3(0, 0.72f, 0); pm.transform.SetParent(s.transform, false);
                if (kind == ItemK.Light) pm.transform.localPosition = new Vector3(0, 0.04f, 0);
            }
            else if (kind == ItemK.Light)
            {
                // đèn pin: thân vàng, đầu đen, mặt kính sáng
                s = new GameObject("light"); s.transform.SetParent(g.transform, false); s.transform.localPosition = new Vector3(0, 0.85f, 0);
                var t = Part("body", s.transform, CylM(0.06f, 0.06f, 0.36f, 10, Color.white), yellowM, Vector3.zero); t.transform.localRotation = Quaternion.Euler(90, 0, 0);
                var h = Part("head", s.transform, CylM(0.1f, 0.07f, 0.12f, 12, Color.white), blackM, new Vector3(0, 0, 0.22f)); h.transform.localRotation = Quaternion.Euler(90, 0, 0);
                Part("lens", s.transform, sphere, Glow(0xfff6c0, 0.95f, true), new Vector3(0, 0, 0.28f)).transform.localScale = new Vector3(0.09f, 0.09f, 0.02f);
            }
            else if (kind == ItemK.Smoke)
            {
                // bom khói: lon xám, đai xanh, chốt trên nắp
                s = new GameObject("smoke"); s.transform.SetParent(g.transform, false); s.transform.localPosition = new Vector3(0, 0.82f, 0);
                Part("can", s.transform, CylM(0.1f, 0.1f, 0.3f, 12, Color.white), gray, Vector3.zero);
                Part("band", s.transform, CylM(0.105f, 0.105f, 0.06f, 12, Color.white), Mats.Lit(Cv.Hex(0x3a8a4a)), new Vector3(0, 0.04f, 0));
                Part("pin", s.transform, Ring(0.03f, 0.045f, 12), metal, new Vector3(0.05f, 0.17f, 0)).transform.localRotation = Quaternion.Euler(0, 0, 90);
            }
            else if (kind == ItemK.Band)
            {
                // cuộn băng: cuộn trắng nằm ngang, dấu chữ thập đỏ
                s = new GameObject("band"); s.transform.SetParent(g.transform, false); s.transform.localPosition = new Vector3(0, 0.8f, 0);
                var r = Part("roll", s.transform, CylM(0.13f, 0.13f, 0.16f, 14, Color.white), white, Vector3.zero); r.transform.localRotation = Quaternion.Euler(0, 0, 90);
                Part("c1", s.transform, BoxM(0.02f, 0.14f, 0.04f, Color.white), crossM, new Vector3(0.085f, 0.07f, 0));
                Part("c2", s.transform, BoxM(0.02f, 0.04f, 0.14f, Color.white), crossM, new Vector3(0.085f, 0.07f, 0));
            }
            else if (kind == PickK.Radio)
            {
                // bản 27: bộ đàm: thân đen, ăng ten, đèn đỏ, loa xám
                s = new GameObject("radio"); s.transform.SetParent(g.transform, false); s.transform.localPosition = new Vector3(0, 0.85f, 0);
                Part("body", s.transform, BoxM(0.16f, 0.28f, 0.07f, Color.white), blackM, Vector3.zero);
                Part("ant", s.transform, CylM(0.012f, 0.012f, 0.22f, 6, Color.white), blackM, new Vector3(0.05f, 0.24f, 0));
                Part("led", s.transform, sphere, Glow(0xff3030, 0.95f, true), new Vector3(-0.04f, 0.12f, 0.04f)).transform.localScale = Vector3.one * 0.025f;
                Part("spk", s.transform, BoxM(0.11f, 0.09f, 0.01f, Color.white), gray, new Vector3(0, 0.02f, 0.037f));
            }
            else if (kind == PickK.Page)
            {
                // bản 27: trang sổ tay: tờ giấy ngả vàng, vài dòng chữ mờ
                s = new GameObject("page"); s.transform.SetParent(g.transform, false); s.transform.localPosition = new Vector3(0, 0.9f, 0);
                Part("paper", s.transform, BoxM(0.26f, 0.34f, 0.006f, Color.white), Mats.Lit(Cv.Hex(0xe9dfb8), null, false, true, true, true, true), Vector3.zero);
                for (int i = 0; i < 5; i++) Part("line", s.transform, BoxM(0.18f - (i % 2) * 0.05f, 0.012f, 0.008f, Color.white), blackM, new Vector3(-0.01f, 0.11f - i * 0.05f, 0.002f));
            }
            else { s = Part("sling", g.transform, CharView.SlingMesh(), CharView.VcolMat, new Vector3(0, 0.85f, 0)); s.transform.localScale = Vector3.one * 1.8f; }
            var rm = Glow(RingC(kind), 0.6f); Part("ring", g.transform, Ring(0.45f, 0.6f, 24), rm, new Vector3(0, 0.03f, 0));
            return new Pick { go = g, s = s.transform, ring = rm, kind = kind };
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
        // ---- sự kiện
        // st: trạng thái mới của cửa (0 mở, 1 đóng, 2 vỡ), -1 là bị quái đập (rung cánh cửa)
        public void DoorAnim(int i, int st)
        {
            if (i < 0 || i >= doorV.Count) return; var v = doorV[i];
            if (st < 0) { v.shake = 1; return; }
            if (st == v.st) return;
            if (st == 2) Puff(Cv.V(v.leaf.position), 0x8a6a44, 1.4f, 1, 0.9f, 0.9f, 0.4f);
            v.st = st;
        }
        public void OpenGates(int[] idx) { for (int i = 0; i < gates.Count; i++) if (idx == null || System.Array.IndexOf(idx, i) >= 0) { gates[i].opening = true; gates[i].lamp.sharedMaterial = green; } }
        public void Puff(V3 p, int color, float r = 0.5f, float sy = 1, float d = 0.6f, float a = 0.7f, float dy = 0.6f)
        {
            if (fx.Count > 60) return; // quá nhiều khói cùng lúc thì bỏ bớt
            Fx f;
            if (puffPool.Count > 0) { f = puffPool.Pop(); f.go.SetActive(true); f.go.transform.localPosition = Cv.P(p.x, p.y + dy, p.z); f.m.SetColor("_Color", Cv.Hex(color, a)); }
            else { var m = Mats.Transparent(Mats.Unlit(Cv.Hex(color, a)), false, false, 3000); var go = Part("puff", root.transform, sphere, m, Cv.P(p.x, p.y + dy, p.z)); f = new Fx { go = go, m = m, pooled = true }; }
            f.go.transform.localScale = new Vector3(r, r * sy, r); f.t = 0; f.d = d; f.a = a; f.puff = true; f.s0 = f.go.transform.localScale;
            fx.Add(f);
        }
        SmokeV MakeSmoke()
        {
            var m = Mats.Transparent(Mats.Lit(Cv.Hex(0xb8bcc0, 0.82f)), false, false, 3000);
            var go = new GameObject("smoke"); go.transform.SetParent(root.transform, false);
            var balls = new Transform[7];
            for (int k = 0; k < balls.Length; k++) balls[k] = Part("ball", go.transform, sphere, m).transform;
            return new SmokeV { go = go, m = m, balls = balls };
        }
        // đèn pin chớp: luồng sáng hình nón trắng ngắn
        public void Flash(V3 p, V3 dir)
        {
            var m = Glow(0xfff6d0, 0.55f, true);
            var go = Part("flash", root.transform, Tube(0.15f, 1.8f, 7, 16), m);
            var d = Cv.P(dir); if (d.sqrMagnitude < 1e-4f) d = Vector3.forward;
            go.transform.position = root.transform.TransformPoint(Cv.P(p)) + d.normalized * 3.5f;
            go.transform.rotation = Quaternion.FromToRotation(Vector3.down, d.normalized);
            fx.Add(new Fx { go = go, m = m, d = 0.35f, a = 0.55f });
            var s = Part("bulb", root.transform, sphere, Glow(0xffffff, 0.9f, true), Cv.P(p)); s.transform.localScale = Vector3.one * 0.35f;
            fx.Add(new Fx { go = s, m = s.GetComponent<MeshRenderer>().sharedMaterial, d = 0.25f, a = 0.9f, puff = true, s0 = s.transform.localScale });
        }
        public void ThrowPebble(V3 p, V3 v)
        {
            if (pebbles.Count > 24) return;
            if (!pebbleMat) pebbleMat = Mats.Lit(Cv.Hex(0x8c8478));
            var go = Part("pebble", root.transform, sphere, pebbleMat, Cv.P(p)); go.transform.localScale = new Vector3(0.13f, 0.1f, 0.12f);
            pebbles.Add(new Pebble { t = go.transform, p = p, v = v });
        }
        void TickPebbles(Game G, float dt)
        {
            float wy = G.Water;
            for (int i = pebbles.Count - 1; i >= 0; i--)
            {
                var b = pebbles[i]; b.life += dt;
                var np = b.p + b.v * dt; b.v.y -= Tuning.Gravity * dt;
                var seg = np - b.p; float L = seg.Length; bool end = b.life > 5 || np.y <= wy;
                if (!end && L > 1e-5f && G.world.RayHit(b.p, seg * (1 / L), L) < L) end = true;
                if (end) { Object.Destroy(b.t.gameObject); pebbles.RemoveAt(i); continue; }
                b.p = np; b.t.localPosition = Cv.P(np); b.t.Rotate(400 * dt, 260 * dt, 0, Space.Self);
            }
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
            while (picks.Count < G.pickups.Count) picks.Add(MakePick(G.pickups[picks.Count].kind));
            for (int i = 0; i < picks.Count; i++)
            {
                var o = picks[i]; var p = i < G.pickups.Count ? G.pickups[i] : null; bool on = p != null && p.on;
                if (p != null && p.kind != o.kind) { Object.Destroy(o.go); picks[i] = o = MakePick(p.kind); }
                if (o.go.activeSelf != on) o.go.SetActive(on); if (!on) continue;
                o.go.transform.localPosition = Cv.P(p.p); o.s.Rotate(0, -dt * 1.5f * Mathf.Rad2Deg, 0);
                var c = Cv.Hex(RingC(o.kind), 0.4f + 0.25f * Mathf.Sin(t * 4)); o.ring.SetColor("_Color", c);
            }
            for (int i = 0; i < bins.Count && i < G.bins.Count; i++)
            {
                var b = G.bins[i]; float k = b.pulse > 0 ? b.pulse / 0.6f : 0;
                // bản 44d: cột sáng mờ dần khi máy quay tới gần (đứng trong cột thì không phủ xanh nửa màn)
                float near = 1; var mc = Camera.main; if (mc) { var cp = Cv.V(mc.transform.position); near = Mathf.Clamp01((Mathf.Sqrt((cp.x - b.p.x) * (cp.x - b.p.x) + (cp.z - b.p.z) * (cp.z - b.p.z)) - 1.2f) / 5f); }
                bins[i].beam.SetColor("_Color", Cv.Hex(0x5ad06e, (0.14f + 0.06f * Mathf.Sin(t * 2 + i) + k * 0.5f) * near)); bins[i].ring.localScale = Vector3.one * (1 + k * 0.6f);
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
            // tủ: cửa bật ra rồi đóng lại theo openT (0,7 s); không cho biết bên trong có ai
            for (int i = 0; i < lockV.Count && i < G.lockers.Count; i++)
            {
                float ot = G.lockers[i].openT, want = ot > 0 ? 105 * Mathf.Clamp01((0.7f - ot) / 0.12f) * Mathf.Clamp01(ot / 0.3f) : 0;
                var v = lockV[i]; v.ang = Mathf.Lerp(v.ang, want, 1 - Mathf.Exp(-dt * 22));
                if (v.model) v.door.localRotation = Quaternion.Euler(Mathf.Sin(t * 47) * v.ang * 0.03f, Mathf.Sin(t * 31) * v.ang * 0.02f, Mathf.Sin(t * 53) * v.ang * 0.03f);
                else v.door.localRotation = Quaternion.Euler(0, v.ang, 0);
                // bản 34: tủ bị đập: rung mạnh; vỡ thì đổ nghiêng, móp xuống, cửa lệch; dựng lại khi hồi
                int hp = G.lockers[i].hp; if (v.hitT > 0) v.hitT -= dt;
                if (v.g)
                {
                    float sh = v.hitT > 0 ? v.hitT * 9 : 0, dent = 1 - Mathf.Clamp01(hp / (float)Tuning.LockerHp);
                    var tilt = hp <= 0 ? Quaternion.Euler(-16, 0, 7) : Quaternion.Euler(Mathf.Sin(t * 61) * sh, 0, Mathf.Sin(t * 43) * sh + dent * 2.5f);
                    v.g.localRotation = v.r0 * tilt; v.g.localPosition = v.p0 + (hp <= 0 ? new Vector3(0, -0.12f, 0) : Vector3.zero);
                    v.g.localScale = hp <= 0 ? new Vector3(1.04f, 0.86f, 0.8f) : new Vector3(1, 1 - dent * 0.05f, 1 - dent * 0.08f);
                    if (hp <= 0 && v.model) v.door.localRotation = Quaternion.Euler(0, 0, -9);
                }
            }
            // đám khói: phình ra trong 1 s, nhạt dần ở 1,5 s cuối
            while (smokeV.Count < G.smokes.Count) smokeV.Add(MakeSmoke());
            for (int i = 0; i < smokeV.Count; i++)
            {
                var v = smokeV[i]; var sm = i < G.smokes.Count ? G.smokes[i] : null;
                if (v.go.activeSelf != (sm != null)) v.go.SetActive(sm != null); if (sm == null) continue;
                float age = Tuning.SmokeT - sm.t, grow = Mathf.Clamp01(age / 1f), fade = Mathf.Clamp01(sm.t / 1.5f);
                v.go.transform.localPosition = Cv.P(sm.p.x, sm.p.y - 0.6f, sm.p.z);
                for (int k = 0; k < v.balls.Length; k++)
                {
                    float a = k * 1.256f + t * 0.15f, rr = Tuning.SmokeR * 0.45f * grow;
                    v.balls[k].localPosition = new Vector3(Mathf.Cos(a) * rr, 0.9f + (k % 2) * 0.9f * grow + Mathf.Sin(t * 0.7f + k) * 0.15f, Mathf.Sin(a) * rr);
                    v.balls[k].localScale = Vector3.one * Tuning.SmokeR * (0.55f + 0.1f * (k % 3)) * (0.3f + 0.7f * grow);
                }
                v.m.SetColor("_Color", Cv.Hex(0xb8bcc0, 0.82f * fade));
            }
            // cửa sập: đóng thì đập nhanh, mở thì quay từ từ; bị phá thì tung mất
            for (int i = 0; i < doorV.Count && i < G.world.doors.Count; i++)
            {
                var v = doorV[i]; int st = G.world.doors[i].st; if (st != v.st) DoorAnim(i, st);
                float target = v.st == 1 ? 0 : 95; v.ang = Mathf.MoveTowards(v.ang, target, dt * (v.st == 1 ? 900 : 220));
                v.shake = Mathf.Max(0, v.shake - dt * 4);
                v.hinge.localRotation = Quaternion.Euler(0, -v.ang + Mathf.Sin(t * 60) * 4 * v.shake, 0);
                if (v.hinge2) v.hinge2.localRotation = Quaternion.Euler(0, v.ang - Mathf.Sin(t * 60) * 4 * v.shake, 0);
                bool show = v.st != 2;
                if (v.hinge.gameObject.activeSelf != show) { v.hinge.gameObject.SetActive(show); if (v.hinge2) v.hinge2.gameObject.SetActive(show); }
            }
            foreach (var g in gates) if (g.opening && g.open < 1) { g.open = Mathf.Min(1, g.open + dt * 0.6f); g.gate.localPosition = g.lift ? g.p0 + Vector3.up * (Mathf.SmoothStep(0, 1, g.open) * 3.25f) : new Vector3(-g.open * g.w, 0, 0); }
            if (LevelView.Dyn.Count > 0)
            {
                float want = G.releaseT <= 0 && !G.CageShut ? 1 : 0; if (cageK != want) cageK = Mathf.MoveTowards(cageK, want, dt);
                if (LevelView.Dyn.TryGetValue("Cell_LockBar", out var lb) && lb && lb.gameObject.activeSelf != (cageK <= 0)) lb.gameObject.SetActive(cageK <= 0);
                // hai cánh lồng quay ra hai bên quanh bản lề (Unity lật trục x nên chiều quay đảo dấu)
                if (LevelView.Dyn.TryGetValue("Cell_CageL", out var cl) && cl) cl.localRotation = Quaternion.Euler(0, 98 * cageK, 0);
                if (LevelView.Dyn.TryGetValue("Cell_CageR", out var cr) && cr) cr.localRotation = Quaternion.Euler(0, -98 * cageK, 0);
            }
            if (pebbles.Count > 0) TickPebbles(G, dt);
            for (int i = fx.Count - 1; i >= 0; i--)
            {
                var f = fx[i]; f.t += dt; float k = f.t / f.d;
                if (k >= 1) { fx.RemoveAt(i); if (f.pooled && puffPool.Count < 40) { f.go.SetActive(false); puffPool.Push(f); continue; } Object.Destroy(f.go); if (f.m) Object.Destroy(f.m); continue; }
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
