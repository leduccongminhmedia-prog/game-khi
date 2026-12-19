// Bản 14: dựng đồ vật tĩnh từ .glb (mô hình Sketchfab bạn gửi) rồi co giãn cho vừa kích thước trong game.
// Mô hình nằm ở StreamingAssets/models/prop-*.glb; thiếu tệp nào thì game dùng lại hình tự vẽ như cũ.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using TDM.Glb;

namespace TDM.Client
{
    public static class GlbProp
    {
        public static readonly string[] Names = { "prop-flashlight", "prop-smoke", "prop-locker", "prop-breaker", "prop-crate", "prop-door", "prop-light", "prop-key", "prop-sling" };
        static readonly Dictionary<string, GameObject> templates = new Dictionary<string, GameObject>();

        // mesh: chỉ lấy lưới số này (-1 là tất cả). fit: kích thước muốn có (x, y, z, 0 = bỏ qua trục đó), giữ tỉ lệ theo trục bị bó chặt nhất.
        // stretch: true thì co giãn từng trục cho đúng fit. Gốc toạ độ: giữa đáy. yawDeg: xoay thêm quanh trục đứng (trước khi đo).
        public static GameObject Make(string name, Transform parent, Vector3 fit, int mesh = -1, float yawDeg = 0, bool stretch = false, Vector3? rotDeg = null)
        {
            var m = ModelLib.Get(name); if (m == null) return null;
            string key = name + "|" + mesh + "|" + fit + "|" + yawDeg + "|" + stretch + "|" + rotDeg;
            if (!templates.TryGetValue(key, out var tpl) || !tpl)
            {
                tpl = Build(m, mesh, fit, yawDeg, stretch, rotDeg ?? Vector3.zero); if (!tpl) return null;
                tpl.SetActive(false); Object.DontDestroyOnLoad(tpl); templates[key] = tpl;
            }
            var go = Object.Instantiate(tpl, parent, false); go.SetActive(true); go.name = name; return go;
        }
        // bản 31: dựng nguyên mô hình (không co giãn, không dời gốc): phụ kiện và ná đã chuẩn hoá sẵn trong tệp
        static readonly Dictionary<string, GameObject> raws = new Dictionary<string, GameObject>();
        public static GameObject Raw(string name, Transform parent)
        {
            var m = ModelLib.Get(name); if (m == null) return null;
            if (!raws.TryGetValue(name, out var tpl) || !tpl)
            {
                var gfx = ModelLib.Gfx(m); tpl = new GameObject(name); int nr = 0;
                void Walk(int ni, Transform p)
                {
                    var n = m.nodes[ni]; var t = new GameObject(n.name ?? "n").transform; t.SetParent(p, false);
                    t.localPosition = Cv.P(n.t); t.localRotation = Cv.R(n.r); t.localScale = new Vector3(n.s.x, n.s.y, n.s.z);
                    if (n.mesh >= 0)
                    {
                        t.gameObject.AddComponent<MeshFilter>().sharedMesh = gfx.meshes[n.mesh];
                        var r = t.gameObject.AddComponent<MeshRenderer>(); r.sharedMaterials = gfx.MatsFor(n.mesh);
                        r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false; nr++;
                    }
                    foreach (var k in n.kids) Walk(k, t);
                }
                foreach (var r in m.roots) Walk(r, tpl.transform);
                if (nr == 0) { Object.Destroy(tpl); return null; }
                tpl.SetActive(false); Object.DontDestroyOnLoad(tpl); raws[name] = tpl;
            }
            var go = Object.Instantiate(tpl, parent, false); go.SetActive(true); go.name = name; return go;
        }
        static GameObject Build(GltfModel m, int meshIdx, Vector3 fit, float yawDeg, bool stretch, Vector3 rotDeg)
        {
            var gfx = ModelLib.Gfx(m);
            var root = new GameObject("prop"); var turn = new GameObject("turn").transform; turn.SetParent(root.transform, false);
            turn.localRotation = Quaternion.Euler(0, yawDeg, 0) * Quaternion.Euler(rotDeg);
            var inner = new GameObject("model").transform; inner.SetParent(turn, false);
            var rends = new List<Renderer>();
            void Walk(int ni, Transform p)
            {
                var n = m.nodes[ni]; var t = new GameObject(n.name ?? "n").transform; t.SetParent(p, false);
                t.localPosition = Cv.P(n.t); t.localRotation = Cv.R(n.r); t.localScale = new Vector3(n.s.x, n.s.y, n.s.z);
                if (n.mesh >= 0 && (meshIdx < 0 || n.mesh == meshIdx))
                {
                    t.gameObject.AddComponent<MeshFilter>().sharedMesh = gfx.meshes[n.mesh];
                    var r = t.gameObject.AddComponent<MeshRenderer>(); r.sharedMaterials = gfx.MatsFor(n.mesh);
                    r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false; rends.Add(r);
                }
                foreach (var k in n.kids) Walk(k, t);
            }
            foreach (var r in m.roots) Walk(r, inner);
            if (rends.Count == 0) { Object.Destroy(root); return null; }
            var b = rends[0].bounds; foreach (var r in rends) b.Encapsulate(r.bounds);
            var sz = b.size; float k = float.MaxValue; var ks = Vector3.one;
            for (int a = 0; a < 3; a++) if (fit[a] > 0 && sz[a] > 1e-5f) { ks[a] = fit[a] / sz[a]; k = Mathf.Min(k, ks[a]); }
            if (k == float.MaxValue) k = 1;
            var sc = stretch ? new Vector3(fit.x > 0 ? ks.x : k, fit.y > 0 ? ks.y : k, fit.z > 0 ? ks.z : k) : Vector3.one * k;
            root.transform.localScale = sc;
            // đưa giữa đáy về gốc toạ độ
            inner.localPosition = Quaternion.Inverse(turn.localRotation) * new Vector3(-b.center.x, -b.min.y, -b.center.z);
            return root;
        }
        // sau khi mức hình đổi / đổi bản đồ không cần dọn; giữ mẫu suốt phiên
        public static void SetEmission(GameObject go, Color c)
        {
            if (!go) return; var mpb = new MaterialPropertyBlock();
            foreach (var r in go.GetComponentsInChildren<Renderer>()) { r.GetPropertyBlock(mpb); mpb.SetColor("_EmissionColor", c); r.SetPropertyBlock(mpb); }
        }
    }
}
