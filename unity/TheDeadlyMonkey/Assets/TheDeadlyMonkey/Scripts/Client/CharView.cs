// Phần nhìn của một nhân vật: model có xương + tư thế từ Rig, vũ khí, ná cao su, sao choáng, bóng chân,
// lớp nhìn xuyên tường. Giống makeCharObj / drawChars của bản web.
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.Rendering;
using TDM.Core;
using TDM.Glb;
using TDM.Rig;
using Char = TDM.Core.Char;

namespace TDM.Client
{
    public class DrawCtx
    {
        public float dt, time, al = 1, fogFar = 1e9f; public Vector3 camPos, camFwd; // bản 47: camFwd để bớt dựng tư thế nhân vật sau lưng máy quay
        public Char player; public bool demo, fp; public float camYaw, camPitch; public float revealT;
        public World world; public Game G;
    }

    public partial class CharView
    {
        public Char c; public string key; public Rigged rig; public RigView view; public GameObject root;
        public GameObject sling, stars, blob; Material blobMat;
        public float vyaw; bool vyawInit; public float wallOff, wallNx, wallNz; bool hasWallN;
        float flipD, flipLeft; float headS = -1, armS = -1; public float grabFx, sawT; float ceilK;
        float spin, rollT, rollD = 1; TrailRenderer trail; static Material trailMat; // lộn vòng khi bị ném / lăn khi rơi xuống; vệt chém của vũ khí
        readonly GameObject[] stumps = new GameObject[2];
        public GameObject limbObj; public Transform limbPalm; // tay khỉ quái đang cầm (Gore gắn vào)
        public string weapSide => rig != null && rig.weapSide == 0 ? "L" : "R";
        // nhìn xuyên tường
        readonly List<Renderer> body = new List<Renderer>();
        readonly List<Renderer> xMask = new List<Renderer>(), xLine = new List<Renderer>(), xGhost = new List<Renderer>();
        Material lineMat; string xMode = "none"; float xA = 1; bool hidden;
        static Material ghostMat, maskMat, stumpMat, starMat, woodMat, bandMat;
        static readonly Dictionary<(Material, int), Material> dressed = new Dictionary<(Material, int), Material>();
        static readonly Regex SKIP = new Regex("hat|scarf|hair|nap|tuft", RegexOptions.IgnoreCase);
        static readonly Regex EYE = new Regex("eye", RegexOptions.IgnoreCase), FUR = new Regex("fur|nap|tuft|pelt|guard|leather", RegexOptions.IgnoreCase);
        static readonly Regex HAT = new Regex("hard.?hat", RegexOptions.IgnoreCase), SCARF = new Regex("star.?scarf", RegexOptions.IgnoreCase);

        public static string KeyOf(Char c) => c.Kind + (c.infected ? "i" : "");
        // so với lúc dựng mà không tạo chuỗi (gọi mỗi khung hình cho mọi nhân vật)
        bool kMon, kInf;
        public bool Matches(Char c) => c.monster == kMon && c.infected == kInf;
        readonly PoseOpts pose = new PoseOpts(); // dùng lại mỗi khung, không cấp phát
        public Transform Bone(string n) => view != null ? view.T(n) : null;

        public static CharView Make(Char c)
        {
            var v = new CharView { c = c, key = KeyOf(c), kMon = c.monster, kInf = c.infected };
            bool big = c.monster && !c.infected;
            GltfModel m; float H;
            if (big)
            {
                if (ModelLib.userMonster != null) { m = ModelLib.userMonster; H = 3.45f; }
                else { m = ModelLib.Get("monster-" + (c.skin ?? "maw")) ?? ModelLib.Get("monster-maw") ?? ModelLib.Get("monster-black"); H = 3.35f; }
            }
            else
            {
                // bản 14: lông thưởng mùa giải chưa có model riêng: dùng model lông trắng ngà rồi phủ màu bóng
                var fi = Catalog.Find(Catalog.Fur, c.fur ?? "cocoa"); string fm = ModelLib.Get("cub-" + fi.id) == null ? "ivory" : fi.id; // lông mới thêm trong content.json chưa có model: phủ màu lên model trắng ngà
                m = ModelLib.userMonkey ?? ModelLib.Get("cub-" + fm) ?? ModelLib.Get("cub-cocoa"); H = c.infected ? 2.25f : 1.8f; // khỉ con to hơn một chút (trước 1,2 m); bản 33: 2,0 → 1,8 cho rõ nhỏ hơn quái (3,35)
                // bản 34: Thắng thấy khỉ con lông ngoài (thân tròn, to ngang) to bằng quái: các lông này nhỏ thêm
                if (!c.infected && ModelLib.userMonkey == null && (fm == "lost" || fm == "deadape" || fm.StartsWith("gtag"))) H *= 0.84f;
            }
            if (m == null) { v.root = GameObject.CreatePrimitive(PrimitiveType.Capsule); Object.Destroy(v.root.GetComponent<Collider>()); return v; }
            v.rig = new Rigged(m, H);
            if (big && ModelLib.userMonster == null && !Catalog.OwnWeapon(c.skin))
            {
                // bản 35: vũ khí và găng là hai món riêng ("vũ khí+găng"); găng đeo ở tay còn lại, tay không thì găng là tay chính
                var parts = new List<string>();
                foreach (var pt in Catalog.Find(Catalog.Weap, Catalog.WMain(c.weap)).parts ?? new string[0]) if (pt != "talons") parts.Add(pt);
                foreach (var pt in Catalog.Find(Catalog.Glove, Catalog.WGlove(c.weap)).parts ?? new string[0]) parts.Add(pt);
                bool only = parts.Count == 1;
                foreach (var part in parts)
                {
                    var wm = ModelLib.Get("weap-" + part); if (wm == null) continue;
                    if (part == "talons") v.rig.GripWeapon(wm, fist: 0, knuckle: 0, main: only);
                    else if (wm.skins.Count == 0) v.rig.GripStatic(wm); // bản 36: vũ khí tĩnh (10 món mới)
                    else if (Rigged.OldGrip) v.rig.GripWeapon(wm, rot: new[] { Mathf.PI, 0, 0 }, main: true);
                    else v.rig.GripWeapon(wm, rot: new[] { 0, 0, Mathf.PI }, main: true, remap: true); // bản 39c: đầu vũ khí ló ra phía ngón cái (trước ló phía ngón út, cán như cắm vào cổ tay)
                }
            }
            v.view = new RigView(v.rig, ModelLib.Gfx(m), ModelLib.WeaponGfx());
            v.root = v.view.root; v.root.name = c.name ?? "char";
            // bản 20: viền sáng cho nhân vật (vật liệu dùng chung theo model nên đặt một lần là đủ)
            // bản 21: quái lông đen (Mõm Quỷ, đen) có màu lông gần như 0 nên dưới đèn vẫn đen thui: nâng lông lên nâu sẫm (chỉ một lần cho vật liệu dùng chung)
            string skinId = big && ModelLib.userMonster == null ? (ModelLib.Get("monster-" + (c.skin ?? "maw")) != null ? c.skin ?? "maw" : "maw") : null;
            bool darkFur = skinId == "maw" || skinId == "black";
            bool lake = skinId == "underhollow" || skinId == "mako"; // bản 43b: hai quái Vượt nước đứng dưới hồ tối: sáng thêm cho rõ dáng
            foreach (var r in v.root.GetComponentsInChildren<Renderer>(true)) foreach (var mt in r.sharedMaterials)
            {
                if (!mt || !mt.HasProperty("_Rim") || mt.GetFloat("_Rim") > 0) continue;
                mt.SetFloat("_Rim", big ? 0.55f : 0.22f);
                string mn = mt.name.ToLowerInvariant();
                if (lake) { float lk = skinId == "mako" ? 2.2f : 1.0f; var lc = mt.GetVector("_Color"); mt.SetVector("_Color", new Vector4(lc.x * lk, lc.y * lk, lc.z * lk, lc.w)); mt.SetFloat("_Rim", skinId == "mako" ? 0.8f : 0.6f); } // bản 43c: Underhollow giữ màu gốc (nhân 2,2 thì trắng bệch)
                if (darkFur && (mn.StartsWith("tufts") || mn.StartsWith("fur") || mn.StartsWith("leather"))) { var col = mt.GetVector("_Color"); mt.SetVector("_Color", new Vector4(col.x * 2.6f, col.y * 2.1f, col.z * 1.7f, col.w)); }
            }
            // bản 33: đeo phụ kiện trên đỉnh đầu thì cất mũ thợ mỏ, phụ kiện ở cổ thì cất khăn sao (không đè lên nhau)
            // bản 33: đeo nhiều phụ kiện (mỗi nhóm một món)
            var accL = big ? new List<string>() : AccSlots.List(c.acc);
            bool accHead = accL.Exists(a => AccFit.ACC.TryGetValue(a, out var aa) && aa.slot == 0), accNeck = accL.Exists(a => AccFit.ACC.TryGetValue(a, out var aa) && aa.slot == 2);
            v.Dress(big, c.infected, big ? (bool?)null : c.hat && !accHead, big ? (bool?)null : c.scarf && !accNeck);
            if (!big && !c.infected && ModelLib.userMonkey == null) { var fi2 = Catalog.Find(Catalog.Fur, c.fur ?? "cocoa"); if (ModelLib.Get("cub-" + fi2.id) == null && ModelLib.Get("cub-ivory") != null) v.TintFur(fi2); }
            foreach (var r in v.view.renderers) v.body.Add(r);
            if (!c.monster || c.infected) v.MakeSling(c.sling);
            if (!big && ModelLib.userMonkey == null) foreach (var a in accL) v.WearAcc(a, m);
            v.MakeStars(big ? 3.8f : c.infected ? 2.25f : 1.9f);
            v.MakeXray();
            v.MakeBlob(c.monster ? 2.2f : 1.4f);
            if (big) v.MakeTrail();
            return v;
        }

        // mắt đỏ phát sáng cho quái, xanh bệnh cho khỉ bị nhiễm; ẩn mũ / khăn khi không đội
        void Dress(bool redEyes, bool infected, bool? hat, bool? scarf)
        {
            foreach (var kv in view.tf)
            {
                string n = kv.Key.name;
                if ((hat == false && HAT.IsMatch(n)) || (scarf == false && SCARF.IsMatch(n))) foreach (var r in kv.Value.GetComponents<Renderer>()) r.enabled = false;
            }
            if (!redEyes && !infected) return;
            int mode = infected ? 2 : 1;
            foreach (var r in view.renderers)
            {
                var ms = r.sharedMaterials; bool ch = false;
                for (int i = 0; i < ms.Length; i++)
                {
                    var x = ms[i]; if (!x) continue; string n = x.name.ToLowerInvariant();
                    bool eye = EYE.IsMatch(n), fur = infected && FUR.IsMatch(n);
                    if (!eye && !fur) continue;
                    if (!dressed.TryGetValue((x, mode * 10 + (eye ? 1 : 0)), out var d))
                    {
                        d = new Material(x) { name = x.name + (eye ? "-eye" : "-sick") };
                        if (eye) { d.SetColor("_Color", Cv.Hex(0x330000)); var e = Cv.Hex(infected ? 0x9cff40 : 0xff2a10).linear * 2.2f; d.SetVector("_EmissionColor", new Vector4(e.r, e.g, e.b, 1)); }
                        else { var b = x.GetVector("_Color"); var k = Cv.Hex(0x8fd060).linear; d.SetVector("_Color", new Vector4(b.x * k.r, b.y * k.g, b.z * k.b, b.w)); }
                        dressed[(x, mode * 10 + (eye ? 1 : 0))] = d;
                    }
                    ms[i] = d; ch = true;
                }
                if (ch) r.sharedMaterials = ms;
            }
        }

        // phủ màu lông thưởng: màu của món đồ, bóng như kim loại; Kim cương có ánh sáng nhẹ
        void TintFur(Item it)
        {
            int key = 100 + System.Array.IndexOf(Catalog.Fur, it);
            foreach (var r in view.renderers)
            {
                var ms = r.sharedMaterials; bool ch = false;
                for (int i = 0; i < ms.Length; i++)
                {
                    var x = ms[i]; if (!x || !FUR.IsMatch(x.name)) continue;
                    if (!dressed.TryGetValue((x, key), out var d))
                    {
                        d = new Material(x) { name = x.name + "-" + it.id }; var k = Cv.Hex((int)it.c);
                        d.SetColor("_Color", k); if (it.award != null && d.HasProperty("_Glossiness")) d.SetFloat("_Glossiness", 0.72f); if (it.award != null && d.HasProperty("_Metallic")) d.SetFloat("_Metallic", it.award == "bac" ? 0.55f : 0.4f);
                        if (it.award == "kc") { d.EnableKeyword("_EMISSION"); var e = k.linear * 0.35f; d.SetVector("_EmissionColor", new Vector4(e.r, e.g, e.b, 1)); }
                        dressed[(x, key)] = d;
                    }
                    ms[i] = d; ch = true;
                }
                if (ch) r.sharedMaterials = ms;
            }
        }
        static GameObject Part(string name, Transform parent, Mesh mesh, Material m)
        {
            var go = new GameObject(name); go.transform.SetParent(parent, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh; var r = go.AddComponent<MeshRenderer>(); r.sharedMaterial = m; r.shadowCastingMode = ShadowCastingMode.Off;
            return go;
        }
        // hình trụ kiểu CylinderGeometry của three (tâm ở giữa, trục y), toạ độ three
        public static void Cyl(MeshB b, float rt, float rb, float h, int seg, V3 at, float rotZ, Color c)
        {
            float cz = Mathf.Cos(rotZ), sz = Mathf.Sin(rotZ);
            V3 T(float x, float y, float z) => new V3(x * cz - y * sz + at.x, x * sz + y * cz + at.y, z + at.z);
            V3 N(float x, float y, float z) => new V3(x * cz - y * sz, x * sz + y * cz, z);
            for (int i = 0; i < seg; i++)
            {
                float a0 = i * Mathf.PI * 2 / seg, a1 = (i + 1) * Mathf.PI * 2 / seg;
                float s0 = Mathf.Sin(a0), c0 = Mathf.Cos(a0), s1 = Mathf.Sin(a1), c1 = Mathf.Cos(a1);
                int q = b.Count;
                b.V(T(rb * s0, -h / 2, rb * c0), N(s0, 0, c0), 0, 0, c); b.V(T(rb * s1, -h / 2, rb * c1), N(s1, 0, c1), 0, 0, c);
                b.V(T(rt * s1, h / 2, rt * c1), N(s1, 0, c1), 0, 0, c); b.V(T(rt * s0, h / 2, rt * c0), N(s0, 0, c0), 0, 0, c);
                b.Quad(q, q + 1, q + 2, q + 3);
                int t0 = b.V(T(0, h / 2, 0), N(0, 1, 0), 0, 0, c), t1 = b.V(T(rt * s0, h / 2, rt * c0), N(0, 1, 0), 0, 0, c), t2 = b.V(T(rt * s1, h / 2, rt * c1), N(0, 1, 0), 0, 0, c);
                b.Tri(t0, t1, t2);
                int u0 = b.V(T(0, -h / 2, 0), N(0, -1, 0), 0, 0, c), u1 = b.V(T(rb * s1, -h / 2, rb * c1), N(0, -1, 0), 0, 0, c), u2 = b.V(T(rb * s0, -h / 2, rb * c0), N(0, -1, 0), 0, 0, c);
                b.Tri(u0, u1, u2);
            }
        }
        static Mesh slingMesh, starMesh, stumpMesh, blobMesh;
        public static Mesh SlingMesh()
        {
            if (!slingMesh)
            {
                var b = new MeshB();
                Cyl(b, 0.03f, 0.035f, 0.22f, 6, V3.Zero, 0, Cv.Hex(0x8a5a2b));
                for (int s = -1; s <= 1; s += 2) Cyl(b, 0.025f, 0.03f, 0.18f, 6, new V3(s * 0.06f, 0.17f, 0), -s * 0.35f, Cv.Hex(0x8a5a2b));
                b.Box(0, 0.23f - 0.01f, -0.02f, 0.16f, 0.02f, 0.02f, Cv.Hex(0xc0392b), true, true);
                slingMesh = b.Build("slingshot");
            }
            return slingMesh;
        }
        public static Material VcolMat => woodMat ? woodMat : (woodMat = Mats.Lit(Color.white, null, vcol: true));
        void MakeSling(string id = "base")
        {
            // bản 31: ná mua trong cửa hàng (mô hình tĩnh, gốc ở giữa đáy cán, cao khoảng 0,42 m như ná vẽ bằng mã)
            if (!string.IsNullOrEmpty(id) && id != "base" && ModelLib.Get("sling-" + id) != null)
            {
                sling = new GameObject("slingshot"); sling.transform.SetParent(root.transform, false);
                var g = GlbProp.Raw("sling-" + id, sling.transform);
                if (g) { foreach (var r in g.GetComponentsInChildren<Renderer>()) body.Add(r); sling.SetActive(false); return; }
                Object.Destroy(sling);
            }
            sling = Part("slingshot", root.transform, SlingMesh(), VcolMat); sling.SetActive(false);
        }
        public readonly List<GameObject> accs = new List<GameObject>(); bool accShown = true;
        // bản 31: phụ kiện trên khỉ con. Mô hình phụ kiện đã chuẩn hoá (gốc = điểm gắn, bề ngang = 1);
        // điểm gắn và cỡ tính từ số đo đầu / thân của bộ lông ở tư thế nghỉ (AccFit, giống hệt Tools/phu_kien/build_acc.py),
        // rồi gắn vào xương Head hoặc Spine để đi theo dáng.
        void WearAcc(string id, GltfModel model)
        {
            if (string.IsNullOrEmpty(id) || id == "none" || !AccFit.ACC.TryGetValue(id, out var a) || ModelLib.Get("acc-" + id) == null) return;
            string mn = model != null ? model.name ?? "" : ""; if (mn.StartsWith("cub-")) mn = mn.Substring(4);
            if (!AccFit.FIT.TryGetValue(mn, out var f) && !AccFit.FIT.TryGetValue("ivory", out f)) return;
            float hx = f[0], hw = f[1], htop = f[2], hbot = f[3], hcz = f[4], hfront = f[5], hd = f[6], bback = f[7], chest = f[8], bw = f[9], bh = f[10], bfront = f[11];
            float hh = htop - hbot, k = a.k, sk = a.a; V3 p; float size;
            switch (a.slot)
            {
                case 0: p = new V3(hx, htop - sk * hh, hcz); size = hw * k; break;
                case 1: p = new V3(hx, hbot + (0.55f + sk) * hh, hfront + 0.03f * hd); size = hw * k; break;
                case 4: p = new V3(hx, hbot + (0.55f + sk) * hh, hfront - 0.04f * hd); size = hw * k; break;
                case 5: p = new V3(hx, hbot + 0.05f * hh, Mathf.Max(hfront - 0.3f * hd, bfront - 0.03f * hd)); size = hw * k; break;
                case 2: p = new V3(hx, hbot + 0.1f * hh, hcz + 0.12f * hd); size = hw * k; break;
                case 3: p = new V3(hx, chest, bback + sk * bw * k); size = bw * k; break;
                default: p = new V3(hx, chest - 0.1f * bh, bback + sk * bw); size = bh * k; break;
            }
            string bone = a.slot == 0 || a.slot == 1 || a.slot == 4 ? "Head" : "Spine";
            var bn = rig.Bone(bone); var tf = view.T(bone); if (bn == null || !tf) return;
            rig.wrap.UpdateWorld();
            var wp = rig.scene.world.Point(p);
            var lp = bn.WorldToLocal(wp);
            var lq = (bn.WorldQuat().Inverse * rig.scene.WorldQuat()).Normalized;
            float Sc(M4 m) => Mathf.Sqrt(m.e[0] * m.e[0] + m.e[1] * m.e[1] + m.e[2] * m.e[2]);
            float ls = size * Sc(rig.scene.world) / Mathf.Max(1e-6f, Sc(bn.world));
            var acc = GlbProp.Raw("acc-" + id, tf); if (!acc) return; accs.Add(acc);
            acc.transform.localPosition = Cv.P(lp); acc.transform.localRotation = Cv.R(lq); acc.transform.localScale = Vector3.one * ls;
            foreach (var r in acc.GetComponentsInChildren<Renderer>()) body.Add(r);
        }
        // khối tám mặt (OctahedronGeometry)
        public static Mesh Octa(float r)
        {
            var b = new MeshB(); V3[] v = { new V3(r, 0, 0), new V3(-r, 0, 0), new V3(0, r, 0), new V3(0, -r, 0), new V3(0, 0, r), new V3(0, 0, -r) };
            int[] f = { 0, 2, 4, 0, 4, 3, 0, 3, 5, 0, 5, 2, 1, 2, 5, 1, 5, 3, 1, 3, 4, 1, 4, 2 };
            for (int i = 0; i < f.Length; i += 3) { var n = V3.Cross(v[f[i + 1]] - v[f[i]], v[f[i + 2]] - v[f[i]]).Normalized; b.Tri(b.V(v[f[i]], n), b.V(v[f[i + 1]], n), b.V(v[f[i + 2]], n)); }
            return b.Build("octa");
        }
        void MakeStars(float y)
        {
            if (!starMesh) starMesh = Octa(0.08f);
            if (!starMat) starMat = Mats.Unlit(Cv.Hex(0xffe066), tone: true);
            stars = new GameObject("stars"); stars.transform.SetParent(root.transform, false); stars.transform.localPosition = new Vector3(0, y, 0);
            for (int i = 0; i < 4; i++) Part("star", stars.transform, starMesh, starMat).transform.localPosition = Cv.P(Mathf.Cos(i / 4f * Mathf.PI * 2) * 0.4f, 0, Mathf.Sin(i / 4f * Mathf.PI * 2) * 0.4f);
            stars.SetActive(false);
        }
        void MakeBlob(float size)
        {
            if (!blobMesh) { var b = new MeshB(); var up = V3.Up; b.Quad(b.V(new V3(-0.5f, 0, 0.5f), up, 0, 0), b.V(new V3(0.5f, 0, 0.5f), up, 1, 0), b.V(new V3(0.5f, 0, -0.5f), up, 1, 1), b.V(new V3(-0.5f, 0, -0.5f), up, 0, 1)); blobMesh = b.Build("blob"); }
            blobMat = Mats.Transparent(Mats.Unlit(Color.white, Tex.Get("blob"), fog: true), false, false, 2990);
            blobMat.SetFloat("_OffsetF", -2); blobMat.SetFloat("_OffsetU", -2);
            blob = new GameObject("blob"); blob.AddComponent<MeshFilter>().sharedMesh = blobMesh; var r = blob.AddComponent<MeshRenderer>(); r.sharedMaterial = blobMat; r.shadowCastingMode = ShadowCastingMode.Off;
            blob.transform.localScale = new Vector3(size, 1, size); blobBase = size;
        }
        float blobBase = 1;
        // vệt chém: gắn vào điểm xa bàn tay nhất của vũ khí (mũi dao / răng cưa / đầu móng)
        void MakeTrail()
        {
            if (rig == null || rig.weapons.Count == 0) return;
            var palm = view.T("Palm" + weapSide); if (!palm) return;
            Transform best = null; Vector3 tip = Vector3.zero; float bd = -1;
            foreach (var w in rig.weapons)
            {
                if (!view.tf.TryGetValue(w, out var wt)) continue;
                foreach (var mf in wt.GetComponentsInChildren<MeshFilter>())
                {
                    var me = mf.sharedMesh; if (!me) continue; var vs = me.vertices;
                    for (int i = 0; i < vs.Length; i += 3) { var p = mf.transform.TransformPoint(vs[i]); float d = (p - palm.position).sqrMagnitude; if (d > bd) { bd = d; tip = p; best = wt; } }
                }
            }
            if (!best || bd < 0.01f) return;
            if (!trailMat) { trailMat = Mats.Transparent(Mats.Lit(Color.white, null, vcol: true, lit: false, tone: false, fog: false, doubleSided: true), additive: true, depthWrite: false, queue: 3100); }
            var go = new GameObject("slash-trail"); go.transform.SetParent(best, false); go.transform.position = tip;
            trail = go.AddComponent<TrailRenderer>(); trail.sharedMaterial = trailMat; trail.time = 0.16f; trail.minVertexDistance = 0.04f;
            trail.widthMultiplier = 0.35f; trail.widthCurve = AnimationCurve.Linear(0, 1, 1, 0); trail.shadowCastingMode = ShadowCastingMode.Off; trail.receiveShadows = false;
            var g = new Gradient(); g.SetKeys(new[] { new GradientColorKey(new Color(1f, 0.55f, 0.45f), 0), new GradientColorKey(new Color(0.6f, 0.05f, 0.03f), 0.5f), new GradientColorKey(Color.black, 1) }, new[] { new GradientAlphaKey(1, 0), new GradientAlphaKey(1, 1) });
            trail.colorGradient = g; trail.emitting = false;
        }
        // rơi xuống sàn sau khi bị ném mà không đập tường: lăn một vòng rồi nằm, ngóc dậy
        public void OnLand()
        {
            if (rig == null) return; rig.downD = rig.downT = Tuning.Throw.stun; rollD = rollT = 0.42f; spin = 0;
        }
        public void Flinch() { if (rig != null) rig.flinch = 1; }
        // ---- lướt / vồ: bóng mờ nối đuôi (chụp lưới đúng tư thế) + vệt gió ở ngực, quái đỏ sẫm, khỉ con trắng
        class Ghost { public GameObject go; public Mesh[] meshes; public Material mat; public float t, d; }
        readonly List<Ghost> ghosts = new List<Ghost>(); float ghostT, dashFxT; TrailRenderer dashTrail; string trailFx; static Material dashTrailMat;
        public void DashFx() { dashFxT = 0.4f; ghostT = 0; }
        void DashTick(float dt, bool dashing)
        {
            if (dashing) dashFxT = Mathf.Max(dashFxT, 0.08f);
            dashFxT -= dt;
            bool on = dashFxT > 0 && root.activeSelf;
            if (dashTrail && trailFx != c.fx) { Object.Destroy(dashTrail.gameObject); dashTrail = null; } // bản 46: đổi màu vệt (lướt thử trong tủ đồ)
            if (on && !dashTrail)
            {
                if (!dashTrailMat) dashTrailMat = Mats.Transparent(Mats.Lit(Color.white, null, vcol: true, lit: false, tone: false, fog: false, doubleSided: true), additive: true, depthWrite: false, queue: 3100);
                var go = new GameObject("dash-trail"); go.transform.SetParent(root.transform, false);
                trailFx = c.fx; dashTrail = go.AddComponent<TrailRenderer>(); dashTrail.sharedMaterial = dashTrailMat; dashTrail.time = 0.22f; dashTrail.minVertexDistance = 0.05f;
                dashTrail.widthMultiplier = c.monster ? 1.1f : 0.6f; dashTrail.widthCurve = AnimationCurve.EaseInOut(0, 1, 1, 0); dashTrail.shadowCastingMode = ShadowCastingMode.Off; dashTrail.receiveShadows = false;
                var col = c.fx != null && c.fx != "base" ? Cv.Hex((int)Catalog.Find(Catalog.Fx, c.fx).c) : c.monster ? new Color(0.75f, 0.08f, 0.06f) : new Color(0.85f, 0.92f, 1f); // màu vệt mua ở cửa hàng
                var g = new Gradient(); g.SetKeys(new[] { new GradientColorKey(col, 0), new GradientColorKey(col, 1) }, new[] { new GradientAlphaKey(0.55f, 0), new GradientAlphaKey(0, 1) });
                dashTrail.colorGradient = g;
            }
            if (dashTrail) { dashTrail.transform.position = root.transform.position + Vector3.up * (rig != null ? rig.H * 0.55f : 1); dashTrail.emitting = on; }
            if (on) { ghostT -= dt; if (ghostT <= 0) { ghostT = 0.055f; SpawnGhost(); } }
            for (int i = ghosts.Count - 1; i >= 0; i--)
            {
                var gh = ghosts[i]; gh.t += dt; float k = 1 - gh.t / gh.d;
                if (k <= 0) { Object.Destroy(gh.go); foreach (var m in gh.meshes) Object.Destroy(m); Object.Destroy(gh.mat); ghosts.RemoveAt(i); continue; }
                gh.mat.SetColor("_Color", new Color(gh.mat.color.r, gh.mat.color.g, gh.mat.color.b, 0.35f * k));
            }
        }
        void SpawnGhost()
        {
            if (view == null || ghosts.Count > 8) return;
            var col = c.fx != null && c.fx != "base" ? Cv.Hex((int)Catalog.Find(Catalog.Fx, c.fx).c) : c.monster ? new Color(0.9f, 0.1f, 0.08f) : new Color(0.8f, 0.9f, 1f); col.a = 0.35f;
            var mat = Mats.Transparent(Mats.Unlit(col), additive: true, depthWrite: false, queue: 3050);
            var root_ = new GameObject("dash-ghost"); var meshes = new List<Mesh>();
            foreach (var (smr, name) in view.skinned)
            {
                if (!smr || !smr.enabled || SKIP.IsMatch(name)) continue;
                var m = new Mesh(); smr.BakeMesh(m, true); meshes.Add(m);
                var g = new GameObject("g"); g.transform.SetParent(root_.transform, false); g.transform.SetPositionAndRotation(smr.transform.position, smr.transform.rotation);
                g.AddComponent<MeshFilter>().sharedMesh = m; var r = g.AddComponent<MeshRenderer>();
                var ms = new Material[m.subMeshCount]; for (int i = 0; i < ms.Length; i++) ms[i] = mat; r.sharedMaterials = ms; r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false;
            }
            ghosts.Add(new Ghost { go = root_, meshes = meshes.ToArray(), mat = mat, d = 0.26f });
        }
        // xoay cả người quanh tâm thân (lộn nhào): giữ tâm đứng yên
        static void Tumble(ref V3 pos, ref Q rot, float yaw, float a, float hc)
        {
            rot = rot * Q.AxisX(a);
            float ly = hc - hc * Mathf.Cos(a), lz = -hc * Mathf.Sin(a);
            pos.x += lz * Mathf.Sin(yaw); pos.z += lz * Mathf.Cos(yaw); pos.y += ly;
        }
        void MakeXray()
        {
            if (!ghostMat) { ghostMat = Mats.XRay(0); maskMat = Mats.XRay(1); }
            lineMat = Mats.XRay(2);
            foreach (var (smr, name) in view.skinned)
            {
                var parent = smr.transform.parent;
                if (SKIP.IsMatch(name) || (parent && SKIP.IsMatch(parent.name)) || !smr.enabled) continue;
                foreach (var (list, mat) in new[] { (xMask, maskMat), (xLine, lineMat), (xGhost, ghostMat) })
                {
                    var go = new GameObject("xray"); go.transform.SetParent(smr.transform, false);
                    var x = go.AddComponent<SkinnedMeshRenderer>(); x.sharedMesh = smr.sharedMesh; x.bones = smr.bones; x.rootBone = smr.rootBone; x.localBounds = smr.localBounds;
                    var ms = new Material[smr.sharedMesh.subMeshCount]; for (int i = 0; i < ms.Length; i++) ms[i] = mat; x.sharedMaterials = ms;
                    x.shadowCastingMode = ShadowCastingMode.Off; x.receiveShadows = false; x.enabled = false; x.quality = SkinQuality.Auto;
                    list.Add(x);
                }
            }
        }
        // mode: none | line (viền trắng) | ghost (bóng đỏ); far: thân thật ngoài tầm sương thì chỉ vẽ lớp xuyên tường
        static readonly Color XWhite = new Color(1, 1, 1, 1), XRed = new Color(1, 0.12f, 0.08f, 1); Color xCol = XWhite;
        public void SetXray(string mode, float a = 1, bool far = false) => SetXray(mode, a, far, XWhite);
        public void SetXray(string mode, float a, bool far, Color col)
        {
            if (xMode != mode)
            {
                xMode = mode;
                foreach (var r in xMask) r.enabled = mode == "line"; foreach (var r in xLine) r.enabled = mode == "line"; foreach (var r in xGhost) r.enabled = mode == "ghost";
            }
            bool hide = far && mode != "none";
            if (hide != hidden) { hidden = hide; foreach (var r in body) if (r) r.forceRenderingOff = hide; }
            if (mode == "line" && (Mathf.Abs(xA - a) > 0.01f || xCol != col)) { xA = a; xCol = col; lineMat.SetColor("_Color", new Color(col.r, col.g, col.b, 0.95f * a)); }
        }
        // bản 34: góc nhìn thứ nhất: mọi phần lưới của chính mình trong bán kính quanh mắt không vẽ (đầu, cổ, lưng, bướu của lông ngoài);
        // tay vươn xa hơn bán kính vẫn thấy. Đặt bằng MaterialPropertyBlock nên không đụng vật liệu dùng chung.
        const float FP_CLIP = 0.42f; float fpClip; static MaterialPropertyBlock fpMpb; static readonly int FP_ID = Shader.PropertyToID("_FpClip");
        void SetFpClip(float r)
        {
            fpClip = r; if (fpMpb == null) fpMpb = new MaterialPropertyBlock();
            foreach (var rd in body) { if (!rd) continue; rd.GetPropertyBlock(fpMpb); fpMpb.SetFloat(FP_ID, r); rd.SetPropertyBlock(fpMpb); }
        }
        public void SetVisible(bool on) { if (root && root.activeSelf != on) root.SetActive(on); }

        // tư thế mỗi khung hình (như drawChars)
        static readonly V3 DOWN = new V3(0, -1, 0);
        public void Draw(DrawCtx x, Dictionary<int, CharView> all)
        {
            var c = this.c; float dt = x.dt;
            bool vis = c.alive && !c.escaped && !c.netHide && c.hideIn < 0; // bản 11: khỉ trong tủ không hiện
            var P = x.player;
            // Quỷ Rỗng vừa lao xong: tàng hình với khỉ ở xa hơn 5 m (trừ khỉ đang bị nó cầm)
            if (vis && c.monster && c.invisT > 0 && P != null && !P.monster && P.alive && P.grabbedBy != c && MathX.Hyp2(c.pos.x - P.pos.x, c.pos.z - P.pos.z) > 5) vis = false; string xm = "none"; float xa = 1; Color xc = XWhite;
            if (vis && P != null && c != P && P.alive && !P.escaped && !x.demo)
            {
                float bellA = MathX.Clamp(Mathf.Min(x.revealT / 0.6f, (Tuning.BellShow - x.revealT) / 0.25f + 0.2f), 0, 1);
                if (P.monster && !c.monster && c.spotT > 0 && x.revealT <= 0) { xm = "line"; xa = MathX.Clamp(Mathf.Min(c.spotT / 0.6f, (Tuning.RoarSpot - c.spotT) / 0.25f + 0.2f), 0, 1); }
                else if (P.monster && !c.monster && x.revealT > 0) { xm = "line"; xa = bellA; }
                // bản 35: quái đánh hơi: khỉ trong tầm hiện bóng trắng xuyên tường
                else if (P.monster && !c.monster && P.senseT > 0 && MathX.Hyp2(c.pos.x - P.pos.x, c.pos.z - P.pos.z) < 35) { xm = "line"; xa = MathX.Clamp(Mathf.Min(P.senseT / 0.6f, 1), 0, 1); }
                // bản 35: chuông kêu thì khỉ con cũng thấy quái màu đỏ xuyên tường
                else if (!P.monster && c.monster && x.revealT > 0) { xm = "line"; xa = bellA; xc = XRed; }
            }
            var cp = Cv.P(c.pos); bool far = vis && c != P && (cp - x.camPos).sqrMagnitude > (x.fogFar + 4) * (x.fogFar + 4);
            if (far && xm == "none") vis = false;
            SetVisible(vis); if (blob) blob.SetActive(vis);
            if (!vis || rig == null) { if (vis && rig == null) root.transform.position = cp; return; }
            SetXray(xm, xa, far, xc);
            var w = rig.wrap; float al = x.al;
            V3 pos = c.prev.IsFinite && V3.Dist(c.prev, c.pos) < 2 ? V3.Lerp(c.prev, c.pos, al) : c.pos;
            float y0 = c.pyaw, yaw = y0 + MathX.AngD(y0, c.yaw) * al;
            float tY = c.climbing && c.hasWall ? Mathf.Atan2(-c.wallN.x, -c.wallN.z) : yaw;
            if (c.thrown && MathX.Hyp2(c.vel.x, c.vel.z) > 1) tY = Mathf.Atan2(c.vel.x, c.vel.z); // bay theo hướng bị ném
            if (!vyawInit) { vyaw = tY; vyawInit = true; }
            vyaw += MathX.AngD(vyaw, tY) * (c.climbing ? 1 - Mathf.Exp(-dt * 16) : 1 - Mathf.Exp(-dt * 30));
            // bám tường: lùi phần hình ra khỏi mặt tường
            bool hasWn = c.climbing ? (c.hasWall || c.lastN.LengthSq > 0) : c.hasWall;
            V3 wn = c.climbing && !c.hasWall ? c.lastN : c.wallN;
            float offW = c.alive && c.grabbedBy == null && hasWn ? (c.climbing ? (c.monster ? 0.2f : 0.16f) : 0.07f) : 0;
            wallOff += (offW - wallOff) * Mathf.Min(1, dt * 14);
            if (hasWn) { wallNx = wn.x; wallNz = wn.z; hasWallN = true; }
            if (wallOff > 0.002f && hasWallN) { pos.x += wallNx * wallOff; pos.z += wallNz * wallOff; }
            // bản 33: góc nhìn thứ nhất của quái đang cầm khỉ: vẽ khỉ xa hơn và thấp hơn (trước đây sát máy quay, che nửa màn hình). Chỉ là hình, vị trí thật không đổi
            if (x.fp && c.grabbedBy != null && c.grabbedBy == x.player)
            {
                float hy = c.grabbedBy.yaw, fk = c.grabbedBy.hand2 ? 0.75f : 0.6f;
                pos.x += Mathf.Sin(hy) * fk; pos.z += Mathf.Cos(hy) * fk; pos.y -= c.grabbedBy.hand2 ? 0.62f : 0.5f;
            }
            Q rot = Q.AxisY(vyaw);
            // lộn nhào qua đầu quái
            if (c.flipT > 0)
            {
                if (flipD <= 0 || c.flipT > flipLeft) flipD = c.flipT;
                flipLeft = c.flipT;
                float k = MathX.Clamp(1 - c.flipT / flipD, 0, 1), a = Mathf.PI * 2 * k * k * (3 - 2 * k), hc = c.r + c.h * 0.5f;
                rot = rot * Q.AxisX(a);
                float ly = hc - hc * Mathf.Cos(a), lz = -hc * Mathf.Sin(a);
                pos.x += lz * Mathf.Sin(vyaw); pos.z += lz * Mathf.Cos(vyaw); pos.y += ly;
            }
            else if (flipLeft > 0) { flipLeft = 0; flipD = 0; }
            // bị ném: lộn vòng liên tục; rơi xuống sàn: lăn nốt một vòng
            if (c.thrown) { spin += dt * 13; Tumble(ref pos, ref rot, vyaw, spin, c.r + c.h * 0.5f); }
            else
            {
                spin = 0;
                if (rollT > 0) { rollT -= dt; float k = MathX.Clamp(1 - rollT / rollD, 0, 1); Tumble(ref pos, ref rot, vyaw, Mathf.PI * 2 * k * (2 - k), (c.r + c.h * 0.5f) * 0.6f); }
            }
            // bản 27: quái bò trên trần thì lộn ngược, chân bám trần; khỉ được cõng thì ngả người ra trước bám vai bạn
            ceilK += ((c.monster && c.ceilT > 0 ? 1 : 0) - ceilK) * Mathf.Min(1, dt * 10);
            if (ceilK > 0.01f) { rot = rot * Q.AxisAngle(new V3(0, 0, 1), Mathf.PI * ceilK); pos.y += (c.r * 2 + c.h) * ceilK; }
            if (c.carried) rot = rot * Q.AxisX(0.5f);
            w.pos = pos; w.rot = rot;
            if (sling) sling.SetActive(c.gun != null);
            if (stars) { bool st = c.stunT > 0 && c.turnT <= 0; stars.SetActive(st); if (st) stars.transform.Rotate(0, -dt * 5 * Mathf.Rad2Deg, 0, Space.Self); }
            bool me = c == P && !x.demo;
            V3? held = null;
            if (c.holding != null && all.TryGetValue(c.holding.id, out var ho) && ho.rig != null) { var hp = ho.rig.wrap.pos; held = new V3(hp.x, hp.y + (c.holding.infected ? 0.9f : 0.72f), hp.z); }
            float kU = c.killK != 0 && c.killD > 0 ? 1 - c.killT / c.killD : 0;
            var po = pose; // gán lại mọi trường mỗi khung (giống tạo mới, nhưng không cấp phát)
            po.look = me ? x.camYaw : (float?)null; po.lookP = me ? x.camPitch : (float?)null; po.held = held; po.two = c.hand2; po.killK = c.killK; po.killU = kU;
            po.gun = c.gun != null ? (me && x.fp ? 2 : 1) : 0; po.emote = c.emoteT > 0; po.emoteId = c.emoteId; po.al = al;
            po.rip = c.ripT > 0 && c.slashT <= 0 ? c.ripT / 1.1f : 0; po.slash = c.slashT > 0 ? 1 - c.slashT / (c.monster ? 0.5f : 0.32f) : 0;
            po.lookAt = me ? (V3?)null : Watch(all);
            if (trail) trail.emitting = po.slash > 0.22f && po.slash < 0.72f;
            // bản 47: nhân vật sau lưng máy quay (hoặc rất xa) thì 2-4 khung mới dựng tư thế một lần (IK tay chân là phần tốn nhất), vẫn di chuyển mỗi khung
            poseAcc += dt; bool skipPose = false;
            if (c.turnT <= 0) TurnEnd(); else w.scale = new V3(1, 1, 1);
            if (c != P && c.turnT <= 0 && c.holding == null && c.grabbedBy == null && x.camFwd.sqrMagnitude > 0.5f)
            {
                var dv = cp - x.camPos; float d2 = dv.sqrMagnitude; int every = Vector3.Dot(dv, x.camFwd) < 0 && d2 > 25 ? 4 : d2 > 900 ? 2 : 1;
                skipPose = every > 1 && (++poseTick % every) != 0;
            }
            if (!skipPose) { rig.Pose(c, vyaw, poseAcc, x.time, po); poseAcc = 0; }
            if (c.turnT > 0) TurnPose(x.time); // bản 49: hoá quái
            StumpArms();
            // góc nhìn thứ nhất: thu nhỏ đầu của chính mình
            var hb = rig.Bone("Head"); if (hb != null) { if (headS < 0) headS = hb.scale.x; float hs = me && x.fp ? 0.001f : headS; hb.scale = new V3(hs, hs, hs); }
            { bool fpMe = me && x.fp; if (accShown == fpMe) { accShown = !fpMe; foreach (var a in accs) if (a) a.SetActive(!fpMe); } } // bản 31: góc nhìn thứ nhất thì giấu phụ kiện của mình
            { bool fpMe = me && x.fp; float want = fpMe ? FP_CLIP * rig.H : 0; if (Mathf.Abs(want - fpClip) > 1e-3f) SetFpClip(want); } // bản 34: thân / đầu của chính mình không che màn hình ở góc nhìn thứ nhất
            if (c.holding != null && (Catalog.WMain(c.weap) == "saw" || Catalog.WMain(c.weap) == "auger") && c.monster && !c.infected) { sawT -= dt; if (sawT <= 0) { sawT = 0.9f + Random.value * 0.6f; Sfx.Play("saw", c.pos + new V3(0, 1.5f, 0)); } }
            if (rig.roarFx > 0) rig.roarFx -= dt;
            DashTick(dt, c.dashT > 0 || (c.lungeT > 0 && c.skin != "underhollow" && c.skin != "mako")); // bản 45: quái Vượt nước lao không để vệt bóng đỏ
            if (grabFx > 0) grabFx -= dt;
            rig.wrap.UpdateWorld();
            view.Sync();
            if (sling && sling.activeSelf) { var pr = rig.Bone("PalmR"); if (pr != null) { var lp = rig.wrap.WorldToLocal(pr.WorldPos()); lp.y += 0.05f; sling.transform.localPosition = Cv.P(lp); sling.transform.localRotation = Quaternion.identity; } }
            // bóng dưới chân: chiếu xuống mặt gần nhất
            float gy = pos.y;
            if ((!c.ground || c.grabbedBy != null) && x.world != null) { var o = new V3(pos.x, pos.y + 0.3f, pos.z); float d = x.world.RayHit(o, DOWN, 12); gy = d < 12 ? o.y - d : -50; }
            blob.transform.position = Cv.P(pos.x, gy + 0.03f, pos.z);
            float hgt = Mathf.Max(0, pos.y - gy), sc = blobBase * (1 + hgt * 0.08f);
            blob.transform.localScale = new Vector3(sc, 1, sc); blobMat.SetColor("_Color", new Color(1, 1, 1, MathX.Clamp(1 - hgt / 6, 0.15f, 1)));
            // nhấp nháy khi vừa thoát
            if (c.invulnT > 0) SetVisible(Mathf.FloorToInt(x.time * 12) % 2 == 0);
        }
        // ai đáng để mắt tới: khỉ con nhìn quái gần (14 m), quái nhìn khỉ gần nhất (12 m)
        V3? Watch(Dictionary<int, CharView> all)
        {
            bool big = c.monster && !c.infected; float best = big ? 144 : 196; V3? r = null;
            foreach (var v in all.Values)
            {
                var o = v.c; if (o == c || !o.alive || o.escaped || o.netHide) continue;
                bool oBig = o.monster && !o.infected; if (big == oBig) continue;
                float dx = o.pos.x - c.pos.x, dz = o.pos.z - c.pos.z, d = dx * dx + dz * dz;
                if (d < best) { best = d; r = new V3(o.pos.x, o.pos.y + o.h * 0.6f, o.pos.z); }
            }
            return r;
        }
        // khỉ mất tay: thu nhỏ xương cánh tay, đặt mỏm vai đỏ máu
        float poseAcc; int poseTick;
        static readonly string[] ARM_N = { "ArmL", "ArmR" };
        void StumpArms()
        {
            if (c.monster) return;
            for (int i = 0; i < 2; i++)
            {
                var A = rig.Bone(ARM_N[i]); if (A == null) continue; // bản 47: không ghép chuỗi mỗi khung
                bool lost = i == 0 ? c.arms < 2 : c.arms < 1;
                if (armS < 0) armS = A.scale.x;
                float s = lost ? 0.001f : armS; A.scale = new V3(s, s, s);
                if (lost && stumps[i] == null && A.parent != null && view.tf.TryGetValue(A.parent, out var pt))
                {
                    if (!stumpMesh) stumpMesh = Sphere(0.05f, 8, 6);
                    if (!stumpMat) stumpMat = Mats.Lit(Cv.Hex(0x8c2a2a));
                    var g = Part("stump", pt, stumpMesh, stumpMat);
                    A.parent.UpdateUp(); var ws = A.parent.WorldScale(); float k = 1 / Mathf.Max(1e-4f, ws.x);
                    g.transform.localScale = new Vector3(k, 0.7f * k, k); g.transform.localPosition = Cv.P(A.pos); stumps[i] = g;
                    if (c.alive) Gore.Drip(g.transform, 5, 0.6f);
                }
                if (stumps[i] != null) stumps[i].SetActive(lost);
            }
        }
        public static Mesh Sphere(float r, int ws, int hs)
        {
            var b = new MeshB(); int[,] id = new int[ws + 1, hs + 1];
            for (int j = 0; j <= hs; j++) for (int i = 0; i <= ws; i++)
                {
                    float u = i / (float)ws, v = j / (float)hs, ph = u * Mathf.PI * 2, th = v * Mathf.PI;
                    var n = new V3(-Mathf.Cos(ph) * Mathf.Sin(th), Mathf.Cos(th), Mathf.Sin(ph) * Mathf.Sin(th));
                    id[i, j] = b.V(n * r, n, u, 1 - v);
                }
            for (int j = 0; j < hs; j++) for (int i = 0; i < ws; i++)
                {
                    int a = id[i, j], bb = id[i, j + 1], cc = id[i + 1, j + 1], d = id[i + 1, j];
                    if (j != 0) b.Tri(a, bb, d); if (j != hs - 1) b.Tri(bb, cc, d);
                }
            return b.Build("sphere");
        }
        public void Destroy()
        {
            if (root) Object.Destroy(root); if (blob) Object.Destroy(blob); if (lineMat) Object.Destroy(lineMat); if (blobMat) Object.Destroy(blobMat);
        }
    }
}
