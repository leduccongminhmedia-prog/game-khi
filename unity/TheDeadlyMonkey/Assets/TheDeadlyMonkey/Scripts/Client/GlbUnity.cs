// Dựng lưới, vật liệu, ảnh của Unity từ GltfModel (đọc lúc chạy, không cần nhập model vào Editor:
// thay file trong thư mục models cạnh file .exe là game dùng model mới).
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using TDM.Core;
using TDM.Glb;
using TDM.Rig;

namespace TDM.Client
{
    public class ModelGfx
    {
        public GltfModel m; public Mesh[] meshes; public Texture2D[] tex;
        readonly Dictionary<(int, bool), Material> mats = new Dictionary<(int, bool), Material>();
        public bool unlitMap; // map Tầng 0: giữ nguyên màu đã vẽ sẵn, không nén màu
        public ModelGfx(GltfModel m, bool buildMeshes = true) // bản 36: map tự gộp lưới theo vật liệu nên không cần dựng lưới từng node
        {
            this.m = m; tex = new Texture2D[m.images.Count];
            for (int i = 0; i < tex.Length; i++)
            {
                if (m.images[i] == null) continue;
                var t = new Texture2D(2, 2, TextureFormat.RGBA32, true);
                if (t.LoadImage(m.images[i]))
                {
                    t.wrapMode = TextureWrapMode.Repeat; t.anisoLevel = Platform.Mobile ? 2 : 4; // bản 37: điện thoại mức Cao cũng lọc dị hướng được
                    // bản 24: điện thoại nén ảnh vân mô hình (ETC2/ASTC tuỳ máy) và bỏ bản sao trong RAM: ít bộ nhớ, đỡ băng thông GPU
                    // bản 27: chỉ nén khi hai cạnh là luỹ thừa của 2 (mọi tầng mipmap đều chia hết cho 4); ảnh 2048x1536 có tầng 8x6 làm ETC báo lỗi đỏ
                    if (Platform.Mobile) { if (CanCompress(t)) t.Compress(false); t.Apply(false, true); }
                    tex[i] = t;
                }
            }
            meshes = new Mesh[m.meshes.Count];
            if (buildMeshes) for (int i = 0; i < meshes.Length; i++) meshes[i] = BuildMesh(m.meshes[i]);
        }
        static bool Pow2(int n) => n >= 4 && (n & (n - 1)) == 0;
        public static bool CanCompress(Texture2D t) => Pow2(t.width) && Pow2(t.height);
        // một GMesh -> một Mesh, mỗi primitive là một submesh
        Mesh BuildMesh(GMesh gm)
        {
            var pos = new List<Vector3>(); var nrm = new List<Vector3>(); var uv = new List<Vector2>(); var col = new List<Color>();
            var bw = new List<BoneWeight>(); bool anyN = false, anyUv = false, anyC = false, anyW = false;
            foreach (var p in gm.prims) { anyN |= p.nrm != null; anyUv |= p.uv != null; anyC |= p.col != null; anyW |= p.weights != null; }
            var subs = new List<int[]>();
            foreach (var p in gm.prims)
            {
                int b = pos.Count, n = p.VCount;
                for (int v = 0; v < n; v++)
                {
                    pos.Add(new Vector3(-p.pos[v * 3], p.pos[v * 3 + 1], p.pos[v * 3 + 2]));
                    if (anyN) nrm.Add(p.nrm != null ? new Vector3(-p.nrm[v * 3], p.nrm[v * 3 + 1], p.nrm[v * 3 + 2]) : Vector3.up);
                    if (anyUv) uv.Add(p.uv != null ? new Vector2(p.uv[v * 2], 1 - p.uv[v * 2 + 1]) : Vector2.zero);
                    if (anyC) { if (p.col != null) { int k = p.colComps; col.Add(new Color(p.col[v * k], p.col[v * k + 1], p.col[v * k + 2], k == 4 ? p.col[v * k + 3] : 1)); } else col.Add(Color.white); }
                    if (anyW)
                    {
                        var w = new BoneWeight();
                        if (p.weights != null && p.joints != null)
                        {
                            float w0 = p.weights[v * 4], w1 = p.weights[v * 4 + 1], w2 = p.weights[v * 4 + 2], w3 = p.weights[v * 4 + 3], s = w0 + w1 + w2 + w3; if (s <= 0) { s = 1; w0 = 1; }
                            w.boneIndex0 = p.joints[v * 4]; w.weight0 = w0 / s; w.boneIndex1 = p.joints[v * 4 + 1]; w.weight1 = w1 / s;
                            w.boneIndex2 = p.joints[v * 4 + 2]; w.weight2 = w2 / s; w.boneIndex3 = p.joints[v * 4 + 3]; w.weight3 = w3 / s;
                        }
                        else w.weight0 = 1;
                        bw.Add(w);
                    }
                }
                var idx = new int[p.idx.Length];
                for (int t = 0; t + 2 < p.idx.Length; t += 3) { idx[t] = b + p.idx[t]; idx[t + 1] = b + p.idx[t + 2]; idx[t + 2] = b + p.idx[t + 1]; }
                subs.Add(idx);
            }
            var me = new Mesh { name = gm.name }; if (pos.Count > 65000) me.indexFormat = IndexFormat.UInt32;
            me.SetVertices(pos); if (anyN) me.SetNormals(nrm); if (anyUv) me.SetUVs(0, uv); if (anyC) me.SetColors(col);
            if (anyW) me.boneWeights = bw.ToArray();
            me.subMeshCount = subs.Count; for (int i = 0; i < subs.Count; i++) me.SetTriangles(subs[i], i, false);
            if (!anyN) me.RecalculateNormals();
            me.RecalculateBounds();
            return me;
        }
        // vật liệu kiểu MeshStandardMaterial / MeshBasicMaterial của three, tuỳ glTF
        public Material Mat(int mi, bool vcol)
        {
            if (mats.TryGetValue((mi, vcol), out var r)) return r;
            var g = mi >= 0 && mi < m.mats.Count ? m.mats[mi] : new GMat();
            var mat = new Material(Mats.LitShader) { name = g.name };
            Mats.SetColorLinear(mat, "_Color", g.color[0], g.color[1], g.color[2], g.color[3]);
            if (g.tex >= 0 && g.tex < tex.Length && tex[g.tex]) mat.SetTexture("_MainTex", tex[g.tex]);
            Mats.SetColorLinear(mat, "_EmissionColor", g.emissive[0], g.emissive[1], g.emissive[2]);
            mat.SetFloat("_Metallic", g.unlit ? 0 : g.metallic); mat.SetFloat("_VCol", vcol ? 1 : 0);
            mat.SetFloat("_Lit", g.unlit ? 0 : 1); mat.SetFloat("_ToneMap", unlitMap ? 0 : 1);
            mat.SetFloat("_Cull", g.doubleSided ? 0 : 2);
            if (g.mask) mat.SetFloat("_Cutoff", g.cutoff);
            if (g.blend) Mats.Transparent(mat);
            mat.enableInstancing = true;
            mats[(mi, vcol)] = mat; return mat;
        }
        readonly Dictionary<(int, int), Mesh> skinMeshes = new Dictionary<(int, int), Mesh>();
        // lưới có bindposes theo khung xương (dùng chung cho mọi nhân vật cùng model)
        public Mesh SkinMesh(int mi, int si, Matrix4x4[] bp)
        {
            if (skinMeshes.TryGetValue((mi, si), out var r)) return r;
            r = Object.Instantiate(meshes[mi]); r.name = meshes[mi].name; r.bindposes = bp; skinMeshes[(mi, si)] = r; return r;
        }
        public Material[] MatsFor(int meshIdx)
        {
            var gm = m.meshes[meshIdx]; var r = new Material[gm.prims.Count];
            for (int i = 0; i < r.Length; i++) r[i] = Mat(gm.prims[i].mat, gm.prims[i].col != null);
            return r;
        }
    }

    // một nhân vật (hoặc vật có xương) trong Unity: mỗi RNode một Transform, mỗi khung hình chép tư thế sang
    public class RigView
    {
        public GameObject root; public Rigged rig; public ModelGfx gfx;
        readonly List<(RNode n, Transform t)> links = new List<(RNode, Transform)>();
        public readonly Dictionary<RNode, Transform> tf = new Dictionary<RNode, Transform>();
        public readonly List<Renderer> renderers = new List<Renderer>();
        public readonly List<(SkinnedMeshRenderer smr, string name)> skinned = new List<(SkinnedMeshRenderer, string)>();
        public RigView(Rigged rig, ModelGfx gfx, Dictionary<GltfModel, ModelGfx> weaponGfx = null)
        {
            this.rig = rig; this.gfx = gfx;
            root = new GameObject("char");
            Make(rig.wrap, root.transform, true);
            // gắn lưới sau khi đủ Transform (xương có thể đứng sau lưới trong cây)
            for (int i = 0; i < rig.map.Length; i++)
            {
                var g = rig.model.nodes[i]; if (g.mesh < 0) continue;
                var go = tf[rig.map[i]].gameObject; var mesh = gfx.meshes[g.mesh];
                if (g.skin >= 0)
                {
                    var sk = rig.model.skins[g.skin];
                    var smr = go.AddComponent<SkinnedMeshRenderer>();
                    var bones = new Transform[sk.joints.Length]; var bp = new Matrix4x4[sk.joints.Length];
                    for (int j = 0; j < bones.Length; j++) { bones[j] = tf[rig.map[sk.joints[j]]]; bp[j] = Cv.M(sk.ibm[j]); }
                    smr.sharedMesh = gfx.SkinMesh(g.mesh, g.skin, bp); smr.bones = bones; smr.sharedMaterials = gfx.MatsFor(g.mesh);
                    smr.rootBone = tf[rig.map[sk.joints[0]]];
                    smr.localBounds = new Bounds(Vector3.zero, Vector3.one * (6f / Mathf.Max(0.01f, rig.s)));
                    smr.updateWhenOffscreen = false; smr.shadowCastingMode = ShadowCastingMode.Off; smr.receiveShadows = false;
                    smr.skinnedMotionVectors = false; smr.quality = SkinQuality.Auto; // theo QualitySettings.skinWeights (Platform.ApplyQuality)
                    renderers.Add(smr); skinned.Add((smr, g.name));
                }
                else
                {
                    go.AddComponent<MeshFilter>().sharedMesh = mesh; var mr = go.AddComponent<MeshRenderer>(); mr.sharedMaterials = gfx.MatsFor(g.mesh);
                    mr.shadowCastingMode = ShadowCastingMode.Off; renderers.Add(mr);
                }
            }
            foreach (var w in rig.weapons) AddWeapon(w, weaponGfx);
            Sync();
        }
        void Make(RNode n, Transform parent, bool isRoot = false)
        {
            Transform t;
            if (isRoot) t = parent; else { t = new GameObject(n.name).transform; t.SetParent(parent, false); }
            tf[n] = t; links.Add((n, t));
            foreach (var c in n.children) Make(c, t);
        }
        // vũ khí (khối cứng đã dựng trong Rigged.GripWeapon)
        public void AddWeapon(RNode grp, Dictionary<GltfModel, ModelGfx> wg)
        {
            var palm = grp.parent; if (palm == null || !tf.ContainsKey(palm)) return;
            if (!tf.ContainsKey(grp)) Make(grp, tf[palm]);
            grp.Traverse(n =>
            {
                if (!(n.tag is WeaponPart p)) return;
                ModelGfx g = null; if (wg != null) wg.TryGetValue(p.model, out g);
                var mb = new MeshB(); int cnt = p.pos.Length / 3;
                for (int v = 0; v < cnt; v++)
                {
                    var c = Color.white; if (p.col != null) { int k = p.colComps; c = new Color(p.col[v * k], p.col[v * k + 1], p.col[v * k + 2], 1); }
                    mb.V(new V3(p.pos[v * 3], p.pos[v * 3 + 1], p.pos[v * 3 + 2]), p.nrm != null ? new V3(p.nrm[v * 3], p.nrm[v * 3 + 1], p.nrm[v * 3 + 2]) : V3.Up, p.uv != null ? p.uv[v * 2] : 0, p.uv != null ? 1 - p.uv[v * 2 + 1] : 0, c);
                }
                for (int t = 0; t + 2 < p.idx.Length; t += 3) mb.Tri(p.idx[t], p.idx[t + 1], p.idx[t + 2]);
                var go = tf[n].gameObject; go.AddComponent<MeshFilter>().sharedMesh = mb.Build(p.name);
                var mr = go.AddComponent<MeshRenderer>(); mr.shadowCastingMode = ShadowCastingMode.Off;
                mr.sharedMaterial = g != null ? g.Mat(p.mat, p.col != null) : Mats.Lit(Color.gray);
                renderers.Add(mr);
            });
        }
        public void Sync() { foreach (var (n, t) in links) Cv.Apply(t, n); }
        public Transform T(string bone) { var b = rig.Bone(bone); return b != null && tf.TryGetValue(b, out var t) ? t : null; }
        public void Destroy() { if (root) Object.Destroy(root); }
    }
}
