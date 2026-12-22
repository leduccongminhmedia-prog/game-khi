// Bản 14: phần nhìn hiện đại hơn nhưng vẫn nhẹ, gắn theo mức hình Thấp / Vừa / Cao / Rất cao.
// - Vũng sáng dưới đèn trần (shader TDM/Lit tự tính, không dùng đèn Unity): Thấp tắt, Vừa 6 đèn, Cao 9, Rất cao 12 đèn gần nhất (bản 48: bớt từ 10/16).
// - Hậu kỳ (shader Hidden/TDM/Post): Thấp tắt; Vừa chỉnh màu + viền tối + hạt; Cao thêm bloom; Rất cao bloom kỹ hơn.
// - Bụi lơ lửng quanh máy quay ở Vừa (ít) / Cao / Rất cao. Cuối ván (căng thẳng) màu nhạt đi, viền đỏ, khu mất điện.
using System.Collections.Generic;
using UnityEngine;
using TDM.Core;

namespace TDM.Client
{
    [RequireComponent(typeof(Camera))]
    public class LookFx : MonoBehaviour
    {
        public static LevelView level; public static float tense; public static bool inGame; public static float lamp = 0.18f; // bản 16: độ sáng đèn quanh máy quay
        Material post; ParticleSystem dust; int dustQ = -1; float sortT; readonly List<int> near = new List<int>(); LevelView nearFor; int nearCount;
        // bản 14: đèn huỳnh quang (mô hình Sketchfab) treo ở các đèn trần gần máy quay, mức Cao / Rất cao
        readonly List<GameObject> fix = new List<GameObject>(); LevelView fixFor; Transform fixRoot;
        readonly Vector4[] arr = new Vector4[16];
        static readonly int idLamp = Shader.PropertyToID("_TDM_Lamp"), idLights = Shader.PropertyToID("_TDM_Lights"), idN = Shader.PropertyToID("_TDM_LightN"), idPool = Shader.PropertyToID("_TDM_Pool");

        void Start()
        {
            var sh = Resources.Load<Shader>("shaders/TDMPost") ?? Shader.Find("Hidden/TDM/Post");
            if (sh && sh.isSupported) post = new Material(sh) { hideFlags = HideFlags.DontSave };
            postC = gameObject.AddComponent<LookPost>(); postC.fx = this; postC.enabled = false;
            Shader.SetGlobalVectorArray(idLights, arr);
        }

        static readonly List<(float d, int i)> sortTmp = new List<(float d, int i)>(256);
        static readonly System.Comparison<(float d, int i)> ByD = (a, b) => a.d.CompareTo(b.d);
        LookPost postC;
        void LateUpdate()
        {
            int q = Platform.CurQ;
            // bản 24: lớp hậu kỳ là thành phần riêng, tắt hẳn khi không dùng (còn OnRenderImage là máy quay luôn vẽ qua một ảnh trung gian)
            bool wantPost = post && q > 0 && !(Platform.Mobile && q < 2);
            if (postC && postC.enabled != wantPost) postC.enabled = wantPost;
            int n = !inGame || level == null || level.lights.Count == 0 ? 0 : q == 0 ? 0 : q == 1 ? 6 : q == 2 ? 9 : 12; // bản 48: bớt đèn tính trên từng điểm ảnh (Noel nghẽn ở GPU)
            Shader.SetGlobalFloat(idN, n);
            { var cp0 = transform.position; Shader.SetGlobalVector(idLamp, new Vector4(cp0.x, cp0.y + 0.3f, cp0.z, inGame ? lamp : 0.12f)); }
            // bản 16: đổi map (Tầng 0 ↔ Kho tối ↔ map nhỏ) thì bỏ danh sách đèn cũ, tránh chỉ số đèn của map trước (lỗi LookFx.cs:73)
            if (nearFor != level || (level != null && nearCount != level.lights.Count)) { near.Clear(); sortT = 0; nearFor = level; nearCount = level != null ? level.lights.Count : 0; }
            if (n > 0)
            {
                var cp = Cv.V(transform.position);
                sortT -= Time.deltaTime;
                if (sortT <= 0)
                {
                    sortT = 0.25f; near.Clear();
                    var L = level.lights; var tmp = sortTmp; tmp.Clear(); // bản 24: dùng lại danh sách, không tạo rác mỗi lần
                    for (int i = 0; i < L.Count; i++) { var d = L[i].p - transform.position; tmp.Add((d.sqrMagnitude, i)); }
                    tmp.Sort(ByD);
                    for (int i = 0; i < tmp.Count && i < 16; i++) near.Add(tmp[i].i);
                }
                float t = Time.time;
                for (int i = 0; i < 16; i++)
                {
                    if (i < near.Count && i < n && near[i] < level.lights.Count) { var (p, _) = level.lights[near[i]]; arr[i] = new Vector4(p.x, p.y, p.z, level.LightK(near[i], t, tense)); }
                    else arr[i] = Vector4.zero;
                }
                Shader.SetGlobalVectorArray(idLights, arr);
                // bản 38: map mới đã có sẵn ánh sáng trong màu đỉnh, đèn trần dày: cộng thẳng 6-16 đèn làm màn hình trắng xoá
                // (và mức hình cao nhiều đèn hơn nên chỉ sáng hơn). Chia theo số đèn: mức nào cũng sáng như nhau, chỉ chỗ gần đèn sáng hơn chút.
                Shader.SetGlobalVector(idPool, new Vector4(0.82f, 0.55f / Mathf.Max(1, n), 1f / 160f, 0));
            }
            Fixtures(q);
            // bụi lơ lửng trong ánh đèn
            // bản 27: mức Vừa cũng có bụi (ít hạt), số hạt theo mức hình đang dùng
            bool wantDust = inGame && q >= 1;
            if (wantDust && !dust) MakeDust();
            if (dust && dustQ != q && q >= 1) { dustQ = q; var dm = dust.main; dm.maxParticles = q >= 3 ? 160 : q == 2 ? 80 : 36; var de = dust.emission; de.rateOverTime = q >= 3 ? 10 : q == 2 ? 5 : 2.5f; }
            if (dust && dust.gameObject.activeSelf != wantDust) dust.gameObject.SetActive(wantDust);
        }

        // bản 49: map nướng sáng đã có đèn trong mô hình; đèn treo thêm (21 nghìn tam giác mỗi cái) vừa nặng vừa lòi thành tấm trắng trên tường
        void Fixtures(int q)
        {
            int want = inGame && level != null && !level.baked && q >= 2 && ModelLib.Get("prop-light") != null ? (q >= 3 ? 28 : 16) : 0;
            if (fixFor != level) { foreach (var f in fix) if (f) Destroy(f); fix.Clear(); fixFor = level; }
            if (want == 0) { foreach (var f in fix) if (f && f.activeSelf) f.SetActive(false); return; }
            if (!fixRoot) { fixRoot = new GameObject("fixtures").transform; }
            while (fix.Count < want) { var f = GlbProp.Make("prop-light", fixRoot, new Vector3(0, 0, 1.45f), 1); if (!f) return; fix.Add(f); }
            float t = Time.time;
            for (int i = 0; i < fix.Count; i++)
            {
                var f = fix[i]; bool on = i < want && i < near.Count && near[i] < level.lights.Count;
                if (f.activeSelf != on) f.SetActive(on); if (!on) continue;
                var (p, _) = level.lights[near[i]]; f.transform.position = p + new Vector3(0, 0.25f, 0);
                float k = level.LightK(near[i], t, tense); GlbProp.SetEmission(f, new Color(1f, 0.95f, 0.8f) * (0.15f + 0.85f * k));
            }
        }
        void MakeDust()
        {
            var g = new GameObject("dust"); g.transform.SetParent(transform, false); g.transform.localPosition = new Vector3(0, 0, 6);
            dust = g.AddComponent<ParticleSystem>(); dust.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var m = dust.main; m.loop = true; m.startLifetime = 7; m.startSpeed = 0.05f; m.startSize = new ParticleSystem.MinMaxCurve(0.02f, 0.05f);
            m.startColor = new Color(1, 0.95f, 0.75f, 0.18f); m.maxParticles = Platform.CurQ >= 3 ? 160 : 80; m.simulationSpace = ParticleSystemSimulationSpace.World;
            var e = dust.emission; e.rateOverTime = Platform.CurQ >= 3 ? 10 : 5;
            var s = dust.shape; s.shapeType = ParticleSystemShapeType.Box; s.scale = new Vector3(14, 7, 12);
            var no = dust.noise; no.enabled = true; no.strength = 0.08f; no.frequency = 0.3f;
            var col = dust.colorOverLifetime; col.enabled = true;
            var gr = new Gradient(); gr.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) }, new[] { new GradientAlphaKey(0, 0), new GradientAlphaKey(1, 0.3f), new GradientAlphaKey(0, 1) });
            col.color = gr;
            var r = g.GetComponent<ParticleSystemRenderer>();
            r.material = Mats.Transparent(Mats.Unlit(Color.white, Tex.Get("blob"), fog: true), true, false, 3050);
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false;
            dust.Play();
        }

        public void Post(RenderTexture src, RenderTexture dst)
        {
            int q = Platform.CurQ;
            // bản 24: điện thoại chỉ chạy lớp hậu kỳ ở mức Cao trở lên (Thấp / Vừa bỏ hẳn: đỡ một lượt vẽ cả màn hình)
            if (!post || q == 0 || (Platform.Mobile && q < 2)) { Graphics.Blit(src, dst); return; }
            float k = tense;
            // bản 37: mức hình cao hơn không được sáng hơn: phơi sáng hạ bù cho phần loá sáng cộng thêm, chỉ đèn mới loá
            post.SetVector("_Grade", new Vector4(q >= 2 ? 0.95f : 0.98f, 1.12f, 1.08f, q >= 2 ? 0.012f : 0.008f));
            post.SetVector("_Tint", new Vector4(0.86f, 0.92f, 1.04f, 1));   // vùng tối hơi lạnh
            post.SetVector("_Gain", new Vector4(1.06f, 1.0f, 0.86f, 1));    // vùng sáng vàng ấm kiểu Backrooms
            if (level != null && level.baked) // bản 49: map đã nướng sáng có sẵn tương phản và màu đèn: bớt vàng gắt, vùng tối hơi lạnh nhẹ
            {
                post.SetVector("_Grade", new Vector4(q >= 2 ? 1.02f : 1.04f, 1.04f, 0.86f, q >= 2 ? 0.010f : 0.007f));
                post.SetVector("_Tint", new Vector4(0.95f, 0.99f, 1.04f, 1)); post.SetVector("_Gain", new Vector4(1.01f, 1.0f, 0.97f, 1));
            }
            post.SetVector("_Vig", new Vector4(0.30f, 1.05f, k, Time.time));
            RenderTexture bloom = null;
            if (q >= 2)
            {
                post.SetVector("_Threshold", new Vector4(0.88f, 0.5f, q >= 3 ? 0.32f : 0.26f, 0));
                int iters = Platform.Mobile ? (q >= 3 ? 4 : 3) : q >= 3 ? 5 : 4, w = src.width / (Platform.Mobile ? 4 : 2), h = src.height / (Platform.Mobile ? 4 : 2); // điện thoại: loá sáng ở 1/4 độ phân giải, ít lượt hơn
                var mips = new RenderTexture[iters];
                var cur = RenderTexture.GetTemporary(w, h, 0, src.format); Graphics.Blit(src, cur, post, 0); mips[0] = cur;
                for (int i = 1; i < iters; i++) { w = Mathf.Max(1, w / 2); h = Mathf.Max(1, h / 2); var nx = RenderTexture.GetTemporary(w, h, 0, src.format); Graphics.Blit(cur, nx, post, 1); mips[i] = nx; cur = nx; }
                for (int i = iters - 2; i >= 0; i--) { Graphics.Blit(cur, mips[i], post, 2); cur = mips[i]; }
                for (int i = 1; i < iters; i++) RenderTexture.ReleaseTemporary(mips[i]);
                bloom = mips[0];
                post.SetTexture("_BloomTex", bloom);
            }
            else { post.SetVector("_Threshold", new Vector4(1, 0.5f, 0, 0)); post.SetTexture("_BloomTex", Texture2D.blackTexture); }
            Graphics.Blit(src, dst, post, 3);
            if (bloom) RenderTexture.ReleaseTemporary(bloom);
        }
    }
    // bản 24: chỉ làm một việc: gọi hậu kỳ của LookFx. Tắt component này là máy quay vẽ thẳng ra màn hình.
    public class LookPost : MonoBehaviour
    {
        public LookFx fx;
        void OnRenderImage(RenderTexture src, RenderTexture dst) { if (fx) fx.Post(src, dst); else Graphics.Blit(src, dst); }
    }
}
