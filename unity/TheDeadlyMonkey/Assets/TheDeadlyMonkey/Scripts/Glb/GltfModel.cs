// Dữ liệu model đã giải nén từ .glb: cây nút, lưới, vật liệu, khung xương. Toạ độ giữ nguyên như glTF/three.js.
// Không phụ thuộc UnityEngine (kiểm thử bằng dotnet). Unity dựng lưới từ đây trong GlbUnity.
using System;
using System.Collections.Generic;
using System.Text;
using TDM.Core;
using TDM.Rig;

namespace TDM.Glb
{
    public class GPrim
    {
        public float[] pos, nrm, uv, col; public int colComps; // col: 3 hoặc 4 thành phần
        public int[] joints; public float[] weights; public int[] idx; public int mat = -1;
        public int VCount => pos.Length / 3;
    }
    public class GMesh { public string name; public List<GPrim> prims = new List<GPrim>(); }
    public class GMat
    {
        public string name = ""; public float[] color = { 1, 1, 1, 1 }; public float[] emissive = { 0, 0, 0 };
        public float metallic = 1, rough = 1; public bool doubleSided, unlit, blend, mask; public float cutoff = 0.5f;
        public int tex = -1; // chỉ số ảnh
    }
    public class GSkin { public int[] joints; public float[][] ibm; }
    public class GNode
    {
        public string name; public V3 t; public Q r = Q.Identity; public V3 s = new V3(1, 1, 1);
        public int mesh = -1, skin = -1; public List<int> kids = new List<int>(); public bool isJoint;
    }

    public class GltfModel
    {
        public string name; public List<GNode> nodes = new List<GNode>(); public List<GMesh> meshes = new List<GMesh>();
        public List<GMat> mats = new List<GMat>(); public List<GSkin> skins = new List<GSkin>(); public List<byte[]> images = new List<byte[]>();
        public List<int> roots = new List<int>();

        // như PropertyBinding.sanitizeNodeName của three.js: dấu cách thành '_', bỏ [ ] . : /
        public static string Sanitize(string n)
        {
            if (n == null) return "";
            var sb = new StringBuilder();
            foreach (var ch in n) { if (char.IsWhiteSpace(ch)) sb.Append('_'); else if ("[].:/".IndexOf(ch) < 0) sb.Append(ch); }
            return sb.ToString();
        }

        public static GltfModel Load(byte[] data, string name = "")
        {
            var d = GltfDoc.Load(data); var m = new GltfModel { name = name };
            // ảnh
            for (int i = 0; i < d.images.Count; i++) m.images.Add(d.ImageBytes(i));
            // vật liệu
            foreach (var mo in d.materials)
            {
                var g = new GMat { name = J.S(mo, "name", "") };
                var pbr = J.O(mo, "pbrMetallicRoughness");
                if (pbr != null)
                {
                    var bc = J.F(pbr, "baseColorFactor"); if (bc != null && bc.Length >= 4) g.color = bc;
                    g.metallic = (float)J.N(pbr, "metallicFactor", 1); g.rough = (float)J.N(pbr, "roughnessFactor", 1);
                    var bt = J.O(pbr, "baseColorTexture"); if (bt != null) { int ti = J.I(bt, "index"); if (ti >= 0 && ti < d.textures.Count) g.tex = J.I(d.textures[ti], "source"); }
                }
                var em = J.F(mo, "emissiveFactor"); if (em != null && em.Length >= 3) g.emissive = em;
                var ext = J.O(mo, "extensions");
                if (ext != null)
                {
                    var es = J.O(ext, "KHR_materials_emissive_strength"); if (es != null) { float k = (float)J.N(es, "emissiveStrength", 1); for (int i = 0; i < 3; i++) g.emissive[i] *= k; }
                    if (J.O(ext, "KHR_materials_unlit") != null) g.unlit = true;
                }
                g.doubleSided = J.B(mo, "doubleSided"); var am = J.S(mo, "alphaMode", "OPAQUE"); g.blend = am == "BLEND"; g.mask = am == "MASK";
                g.cutoff = (float)J.N(mo, "alphaCutoff", 0.5);
                m.mats.Add(g);
            }
            // lưới
            foreach (var mo in d.meshes)
            {
                var gm = new GMesh { name = J.S(mo, "name", "") };
                foreach (var po in J.A(mo, "primitives") ?? new List<object>())
                {
                    if (J.I(po, "mode", 4) != 4) continue;
                    var at = J.O(po, "attributes"); var p = new GPrim { mat = J.I(po, "material", -1) };
                    p.pos = d.Floats(J.I(at, "POSITION"), out _);
                    if (J.Has(at, "NORMAL")) p.nrm = d.Floats(J.I(at, "NORMAL"), out _);
                    if (J.Has(at, "TEXCOORD_0")) p.uv = d.Floats(J.I(at, "TEXCOORD_0"), out _);
                    if (J.Has(at, "COLOR_0")) p.col = d.Floats(J.I(at, "COLOR_0"), out p.colComps);
                    if (J.Has(at, "JOINTS_0")) p.joints = d.Ints(J.I(at, "JOINTS_0"));
                    if (J.Has(at, "WEIGHTS_0")) p.weights = d.Floats(J.I(at, "WEIGHTS_0"), out _);
                    if (J.Has(po, "indices")) p.idx = d.Ints(J.I(po, "indices"));
                    else { p.idx = new int[p.VCount]; for (int i = 0; i < p.idx.Length; i++) p.idx[i] = i; }
                    gm.prims.Add(p);
                }
                m.meshes.Add(gm);
            }
            // khung xương
            foreach (var so in d.skins)
            {
                var js = J.A(so, "joints"); var sk = new GSkin { joints = new int[js.Count] };
                for (int i = 0; i < js.Count; i++) sk.joints[i] = (int)(double)js[i];
                sk.ibm = new float[js.Count][];
                int ia = J.I(so, "inverseBindMatrices", -1);
                var all = ia >= 0 ? d.Floats(ia, out _) : null;
                for (int i = 0; i < js.Count; i++)
                {
                    var e = new float[16]; if (all != null) Array.Copy(all, i * 16, e, 0, 16); else { e[0] = e[5] = e[10] = e[15] = 1; }
                    sk.ibm[i] = e;
                }
                m.skins.Add(sk);
            }
            // nút
            var used = new HashSet<string>();
            for (int i = 0; i < d.nodes.Count; i++)
            {
                var no = d.nodes[i]; var g = new GNode { name = Sanitize(J.S(no, "name", "node" + i)), mesh = J.I(no, "mesh", -1), skin = J.I(no, "skin", -1) };
                var mt = J.F(no, "matrix");
                if (mt != null && mt.Length == 16) { new M4(mt).Decompose(out g.t, out g.r, out g.s); }
                else
                {
                    var t = J.F(no, "translation"); if (t != null) g.t = new V3(t[0], t[1], t[2]);
                    var r = J.F(no, "rotation"); if (r != null) g.r = new Q(r[0], r[1], r[2], r[3]);
                    var s = J.F(no, "scale"); if (s != null) g.s = new V3(s[0], s[1], s[2]);
                }
                foreach (var k in J.A(no, "children") ?? new List<object>()) g.kids.Add((int)(double)k);
                m.nodes.Add(g);
            }
            foreach (var sk in m.skins) foreach (var j in sk.joints) m.nodes[j].isJoint = true;
            var sc = d.scenes.Count > 0 ? d.scenes[Math.Min(d.RootScene, d.scenes.Count - 1)] : null;
            if (sc != null) foreach (var k in J.A(sc, "nodes") ?? new List<object>()) m.roots.Add((int)(double)k);
            else { var isKid = new bool[m.nodes.Count]; foreach (var n in m.nodes) foreach (var k in n.kids) isKid[k] = true; for (int i = 0; i < isKid.Length; i++) if (!isKid[i]) m.roots.Add(i); }
            return m;
        }

        // dựng một bản cây nút mới (mỗi nhân vật một bản). Trả về nút gốc 'scene' và bảng chỉ số nút -> RNode
        public RNode Instantiate(out RNode[] map)
        {
            var root = new RNode("scene"); map = new RNode[nodes.Count];
            for (int i = 0; i < nodes.Count; i++)
            {
                var g = nodes[i]; var r = new RNode(g.name) { pos = g.t, rot = g.r, scale = g.s, isBone = g.isJoint, index = i };
                map[i] = r;
            }
            for (int i = 0; i < nodes.Count; i++) foreach (var k in nodes[i].kids) map[i].Add(map[k]);
            foreach (var k in roots) root.Add(map[k]);
            return root;
        }

        // hộp bao của lưới (đã áp khung xương ở tư thế nghỉ), trong khung của nút gốc 'scene'
        public void RestBounds(RNode sceneRoot, RNode[] map, out V3 mn, out V3 mx)
        {
            sceneRoot.UpdateWorld(); var inv = sceneRoot.world.Inverse();
            mn = new V3(1e9f, 1e9f, 1e9f); mx = new V3(-1e9f, -1e9f, -1e9f);
            for (int ni = 0; ni < nodes.Count; ni++)
            {
                var g = nodes[ni]; if (g.mesh < 0) continue;
                M4[] bm = null;
                if (g.skin >= 0)
                {
                    var sk = skins[g.skin]; bm = new M4[sk.joints.Length];
                    for (int j = 0; j < bm.Length; j++) bm[j] = M4.Mul(inv, M4.Mul(map[sk.joints[j]].world, new M4(sk.ibm[j])));
                }
                var mw = M4.Mul(inv, map[ni].world);
                foreach (var p in meshes[g.mesh].prims)
                {
                    int n = p.VCount;
                    for (int v = 0; v < n; v++)
                    {
                        var x = new V3(p.pos[v * 3], p.pos[v * 3 + 1], p.pos[v * 3 + 2]); V3 w;
                        if (bm != null && p.joints != null && p.weights != null)
                        {
                            w = default; float ws = 0;
                            for (int k = 0; k < 4; k++) { float wt = p.weights[v * 4 + k]; if (wt <= 0) continue; int j = p.joints[v * 4 + k]; if (j >= bm.Length) continue; w = w + bm[j].Point(x) * wt; ws += wt; }
                            if (ws > 0) w = w * (1 / ws); else w = mw.Point(x);
                        }
                        else w = mw.Point(x);
                        mn = new V3(MathF.Min(mn.x, w.x), MathF.Min(mn.y, w.y), MathF.Min(mn.z, w.z)); mx = new V3(MathF.Max(mx.x, w.x), MathF.Max(mx.y, w.y), MathF.Max(mx.z, w.z));
                    }
                }
            }
        }
    }
}
