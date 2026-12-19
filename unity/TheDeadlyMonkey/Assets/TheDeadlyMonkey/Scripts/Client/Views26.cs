// Bản 26: phần nhìn của đồ mới: thùng gỗ, tường mỏng, thang máy, nắp cống, thẻ thang máy, vũng nước dột (giọt rơi), khói trong toà nhà,
// vệt mùi (chỉ quái thấy), khoá cửa thoát, nhãn kẻ phản bội.
// Máy yếu vẫn mượt: mọi thứ dựng một lần lúc vào ván rồi chỉ bật / tắt, dời chỗ; không tạo vật liệu mới trong lúc chơi
// (độ mờ từng vật đặt bằng MaterialPropertyBlock), số giọt nước, cụm khói, vệt mùi có giới hạn và giảm theo mức hình.
using System.Collections.Generic;
using TDM.Core;
using UnityEngine;
using UnityEngine.Rendering;
using V3 = TDM.Core.V3;
using Char = TDM.Core.Char;

namespace TDM.Client
{
    public class Views26
    {
        public GameObject root;
        class CrateV { public GameObject go; public Transform t; }
        class ElevV { public Transform doorL, doorR; public Renderer lamp; public GameObject lockTag; public float open; }
        class HatchV { public Transform lid; public GameObject ring; public Transform bar; public GameObject lockTag; public float open; }
        class DripV { public Transform drop, ripple; public float t, period, ceil; public Vector3 at; }
        readonly Dictionary<int, CrateV> crates = new Dictionary<int, CrateV>();
        readonly List<GameObject> thinV = new List<GameObject>(); readonly List<ElevV> elevV = new List<ElevV>(); readonly List<HatchV> hatchV = new List<HatchV>();
        readonly List<DripV> drips = new List<DripV>(); readonly List<Transform> hazeBalls = new List<Transform>(); readonly List<Renderer> hazeR = new List<Renderer>();
        readonly List<Transform> scentV = new List<Transform>(); readonly List<Renderer> scentR = new List<Renderer>(); readonly List<GameObject> exitLockV = new List<GameObject>();
        GameObject card, traitorTag; Transform cardSpin; int traitorFor = -1;
        static Material crateMat, panelMat, crackMat, metalM, doorM, lampRed, lampGreen, lampGray, lidM, holeM, waterM, dropM, hazeM, scentM, ringM, cardM;
        static Mesh cube, sphere, disc, quad;
        readonly MaterialPropertyBlock mpb = new MaterialPropertyBlock();
        static readonly int ColorId = Shader.PropertyToID("_Color");

        static void InitMats()
        {
            if (cube) return;
            var b = new MeshB(); b.Box(0, -0.5f, 0, 1, 1, 1, Color.white, true, true); cube = b.Build("cube26");
            sphere = CharView.Sphere(1, 10, 7);
            var d = new MeshB(); var up = new V3(0, 1, 0); int c0 = d.V(V3.Zero, up, 0.5f, 0.5f);
            for (int i = 0; i <= 20; i++) { float a = i / 20f * Mathf.PI * 2; d.V(new V3(Mathf.Cos(a), 0, Mathf.Sin(a)), up, 0.5f + Mathf.Cos(a) * 0.5f, 0.5f + Mathf.Sin(a) * 0.5f); }
            for (int i = 0; i < 20; i++) d.Tri(c0, c0 + 1 + i, c0 + 2 + i); disc = d.Build("disc26");
            var q = new MeshB(); q.Quad(q.V(new V3(-0.5f, 0, -0.5f), up, 0, 0), q.V(new V3(0.5f, 0, -0.5f), up, 1, 0), q.V(new V3(0.5f, 0, 0.5f), up, 1, 1), q.V(new V3(-0.5f, 0, 0.5f), up, 0, 1)); quad = q.Build("quad26");
            crateMat = Mats.Lit(Cv.Hex(0x8a6236), Tex.Get("cardboard"), true);
            panelMat = Mats.Lit(Cv.Hex(0xd6cfa2), Tex.Get("paper"), true); crackMat = Mats.Unlit(Cv.Hex(0x3a3424));
            metalM = Mats.Lit(Cv.Hex(0x7d838a)); metalM.SetFloat("_Metallic", 0.6f); doorM = Mats.Lit(Cv.Hex(0xa9b0b6)); doorM.SetFloat("_Metallic", 0.7f);
            lampRed = Mats.Unlit(Cv.Hex(0xff3322)); lampGreen = Mats.Unlit(Cv.Hex(0x33ff66)); lampGray = Mats.Unlit(Cv.Hex(0x555555));
            lidM = Mats.Lit(Cv.Hex(0x4a4c4e)); lidM.SetFloat("_Metallic", 0.6f); holeM = Mats.Unlit(Cv.Hex(0x050505));
            waterM = Mats.Transparent(Mats.Unlit(new Color(0.16f, 0.22f, 0.26f, 0.55f)), false, false, 2990);
            dropM = Mats.Transparent(Mats.Unlit(new Color(0.75f, 0.85f, 0.95f, 0.7f)), false, false, 3000);
            hazeM = Mats.Transparent(Mats.Unlit(new Color(0.78f, 0.79f, 0.8f, 0.5f)), false, false, 3001); hazeM.SetFloat("_Cull", 0);
            scentM = Mats.Transparent(Mats.Unlit(new Color(0.85f, 0.55f, 0.3f, 0.5f)), true, false, 3002); scentM.SetFloat("_Cull", 0);
            ringM = Mats.Transparent(Mats.Unlit(new Color(1f, 0.82f, 0.25f, 0.85f)), false, false, 3000); ringM.SetFloat("_Cull", 0);
            cardM = Mats.Unlit(Cv.Hex(0x3fa9ff));
        }
        static GameObject Part(string n, Transform p, Mesh m, Material mat, Vector3 pos, Vector3 scale)
        {
            var go = new GameObject(n); go.transform.SetParent(p, false); go.transform.localPosition = pos; go.transform.localScale = scale;
            go.AddComponent<MeshFilter>().sharedMesh = m; var r = go.AddComponent<MeshRenderer>(); r.sharedMaterial = mat; r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false;
            return go;
        }

        public void Build(Game G, World w, Transform parent)
        {
            InitMats(); root = new GameObject("v26"); if (parent) root.transform.SetParent(parent, false);
            int q = Platform.CurQ;
            // tường mỏng: tấm thạch cao có vết nứt (quái húc là sập)
            foreach (var b in w.thin)
            {
                var tm = (ThinMarker)b.tag; var g = new GameObject("thin"); g.transform.SetParent(root.transform, false);
                g.transform.localPosition = Cv.P(tm.p); g.transform.localRotation = Cv.Yaw(Mathf.Atan2(-tm.tan.z, tm.tan.x));
                Part("panel", g.transform, cube, panelMat, new Vector3(0, tm.h, 0), new Vector3(tm.w, tm.h, 0.2f));
                for (int k = 0; k < 4; k++) Part("crack", g.transform, cube, crackMat, new Vector3(Random.Range(-tm.w * 0.35f, tm.w * 0.35f), Random.Range(0.8f, tm.h - 0.4f), 0), new Vector3(Random.Range(0.4f, 1.1f), 0.04f, 0.22f)).transform.localRotation = Quaternion.Euler(0, 0, Random.Range(-60, 60));
                thinV.Add(g);
            }
            // thang máy: buồng kim loại, hai cánh cửa trượt, đèn đỏ / xanh, biển chữ
            foreach (var e in G.elevs)
            {
                var g = new GameObject("elev"); g.transform.SetParent(root.transform, false); g.transform.localPosition = Cv.P(e.p); g.transform.localRotation = Cv.Yaw(e.yaw);
                const float W = 2.6f, H = 3.4f, T = 0.3f;
                Part("back", g.transform, cube, metalM, new Vector3(0, H, -(W / 2 + T / 2)), new Vector3(W + 2 * T, H, T));
                Part("side", g.transform, cube, metalM, new Vector3(-(W / 2 + T / 2), H, 0), new Vector3(T, H, W));
                Part("side", g.transform, cube, metalM, new Vector3(W / 2 + T / 2, H, 0), new Vector3(T, H, W));
                Part("roof", g.transform, cube, metalM, new Vector3(0, H + T, 0), new Vector3(W + 2 * T, T, W + 2 * T));
                Part("floor", g.transform, cube, lidM, new Vector3(0, 0.03f, 0), new Vector3(W, 0.03f, W));
                var dl = Part("doorL", g.transform, cube, doorM, new Vector3(-W / 4, H, W / 2 + T / 2), new Vector3(W / 2, H, 0.1f)).transform;
                var dr = Part("doorR", g.transform, cube, doorM, new Vector3(W / 4, H, W / 2 + T / 2), new Vector3(W / 2, H, 0.1f)).transform;
                var lamp = Part("lamp", g.transform, sphere, lampRed, new Vector3(0, H + 0.25f, W / 2 + T / 2 + 0.08f), Vector3.one * 0.16f).GetComponent<Renderer>();
                var lb = PropsView.Label("THANG MÁY", Cv.Hex(0x9fd8ff), g.transform, new Vector3(0, H + 0.65f, W / 2 + T + 0.02f), 2.2f, 0.45f); lb.transform.localRotation = Quaternion.Euler(0, 180, 0);
                var lk = PropsView.Label("ĐÃ BỊ KHOÁ", Cv.Hex(0xff5a4a), g.transform, new Vector3(0, 1.6f, W / 2 + T + 0.3f), 1.8f, 0.42f); lk.transform.localRotation = Quaternion.Euler(0, 180, 0); lk.SetActive(false);
                elevV.Add(new ElevV { doorL = dl, doorR = dr, lamp = lamp, lockTag = lk });
            }
            // nắp cống: nắp tròn trượt sang bên khi mở, lỗ đen bên dưới, vòng tiến độ khi đang cạy
            foreach (var h in G.hatches)
            {
                var g = new GameObject("hatch"); g.transform.SetParent(root.transform, false); g.transform.localPosition = Cv.P(h.p.x, 0.01f, h.p.z);
                Part("hole", g.transform, disc, holeM, new Vector3(0, 0.005f, 0), new Vector3(0.75f, 1, 0.75f));
                var lid = Part("lid", g.transform, sphere, lidM, new Vector3(0, 0.02f, 0), new Vector3(0.82f, 0.05f, 0.82f)).transform;
                var ring = Part("ring", g.transform, disc, ringM, new Vector3(0, 0.04f, 0), new Vector3(1.05f, 1, 1.05f));
                var barRoot = new GameObject("bar"); barRoot.transform.SetParent(g.transform, false); barRoot.transform.localPosition = new Vector3(0, 1.6f, 0); barRoot.AddComponent<Billboard>();
                Part("bg", barRoot.transform, cube, holeM, Vector3.zero, new Vector3(1.2f, 0.08f, 0.02f));
                var fill = Part("fill", barRoot.transform, cube, lampGreen, new Vector3(0, 0.0f, -0.012f), new Vector3(1.16f, 0.06f, 0.02f)).transform;
                var lk = PropsView.Label("ĐÃ BỊ KHOÁ", Cv.Hex(0xff5a4a), g.transform, new Vector3(0, 1.2f, 0), 1.8f, 0.42f); lk.AddComponent<Billboard>(); lk.SetActive(false);
                ring.SetActive(false); barRoot.SetActive(false);
                hatchV.Add(new HatchV { lid = lid, ring = ring, bar = fill, lockTag = lk });
            }
            // vũng nước: mặt nước mờ; vài giọt rơi từ trần (máy yếu: ít giọt hơn)
            int maxDrip = q <= 0 ? 4 : q == 1 ? 8 : 14;
            foreach (var p in G.puddles)
            {
                Part("water", root.transform, disc, waterM, Cv.P(p[0], 0.012f, p[1]), new Vector3(p[2], 1, p[2] * 0.85f)).transform.localRotation = Quaternion.Euler(0, Random.Range(0, 180), 0);
                if (drips.Count >= maxDrip) continue;
                float ceil = w.src.ceil > 0 ? w.src.ceil : 6;
                var drop = Part("drop", root.transform, cube, dropM, Vector3.zero, new Vector3(0.03f, 0.16f, 0.03f)).transform;
                var rip = Part("ripple", root.transform, disc, dropM, Vector3.zero, Vector3.one * 0.1f).transform;
                drips.Add(new DripV { drop = drop, ripple = rip, period = Random.Range(0.9f, 1.7f), t = Random.value, ceil = ceil, at = Cv.P(p[0] + Random.Range(-p[2] * 0.4f, p[2] * 0.4f), 0, p[1] + Random.Range(-p[2] * 0.4f, p[2] * 0.4f)) });
            }
            // thẻ thang máy
            if (G.elevs.Count > 0)
            {
                card = new GameObject("card"); card.transform.SetParent(root.transform, false); cardSpin = new GameObject("spin").transform; cardSpin.SetParent(card.transform, false);
                Part("c", cardSpin, cube, cardM, new Vector3(0, 0.15f, 0), new Vector3(0.42f, 0.3f, 0.04f)); Part("stripe", cardSpin, cube, lampGray, new Vector3(0, 0.2f, -0.025f), new Vector3(0.42f, 0.06f, 0.01f));
                card.SetActive(false);
            }
            // khoá cửa thoát
            foreach (var e in w.markers.exit) { var lk = PropsView.Label("ĐÃ BỊ KHOÁ", Cv.Hex(0xff5a4a), root.transform, Cv.P(e.p.x - e.outDir.x * 1.2f, 3.2f, e.p.z - e.outDir.z * 1.2f), 2.2f, 0.5f); lk.AddComponent<Billboard>(); lk.SetActive(false); exitLockV.Add(lk); }
        }

        CrateV MakeCrate()
        {
            var g = new GameObject("crate"); g.transform.SetParent(root.transform, false); var t = new GameObject("m").transform; t.SetParent(g.transform, false);
            var m = GlbProp.Make("prop-crate", t, new Vector3(Game.CRATE, Game.CRATE, Game.CRATE), -1, 0, true);
            if (m) m.transform.localPosition = Vector3.zero; else Part("box", t, cube, crateMat, new Vector3(0, Game.CRATE, 0), Vector3.one * Game.CRATE);
            return new CrateV { go = g, t = t };
        }
        public void Tick(Game G, float dt, float time, Camera cam, Char viewer)
        {
            if (!root) return;
            // thùng gỗ
            foreach (var cr in G.crates)
            {
                if (!crates.TryGetValue(cr.id, out var v)) crates[cr.id] = v = MakeCrate();
                bool on = cr.st != 3; if (v.go.activeSelf != on) v.go.SetActive(on); if (!on) continue;
                var target = Cv.P(cr.p); var cur = v.go.transform.localPosition;
                v.go.transform.localPosition = (cur - target).sqrMagnitude > 9 || cr.st == 0 ? target : Vector3.Lerp(cur, target, 1 - Mathf.Exp(-dt * 20));
                v.go.transform.localRotation = Quaternion.Slerp(v.go.transform.localRotation, Cv.Yaw(cr.yaw), 1 - Mathf.Exp(-dt * 14));
            }
            // tường mỏng
            for (int i = 0; i < thinV.Count && i < G.world.thin.Count; i++) { bool on = G.world.thin[i].on; if (thinV[i].activeSelf != on) thinV[i].SetActive(on); }
            // thang máy
            for (int i = 0; i < elevV.Count && i < G.elevs.Count; i++)
            {
                var e = G.elevs[i]; var v = elevV[i];
                v.open = Mathf.MoveTowards(v.open, e.st == 1 ? 1 : 0, dt * 1.4f);
                v.doorL.localPosition = new Vector3(-0.65f - v.open * 1.2f, v.doorL.localPosition.y, v.doorL.localPosition.z);
                v.doorR.localPosition = new Vector3(0.65f + v.open * 1.2f, v.doorR.localPosition.y, v.doorR.localPosition.z);
                var want = e.st == 1 ? (Mathf.Sin(time * 8) > -0.3f || e.t > 4 ? lampGreen : lampGray) : e.st == 2 ? lampGray : lampRed; if (v.lamp.sharedMaterial != want) v.lamp.sharedMaterial = want;
                bool lk = e.lockT > 0; if (v.lockTag.activeSelf != lk) v.lockTag.SetActive(lk);
            }
            // nắp cống
            for (int i = 0; i < hatchV.Count && i < G.hatches.Count; i++)
            {
                var h = G.hatches[i]; var v = hatchV[i];
                v.open = Mathf.MoveTowards(v.open, h.open ? 1 : 0, dt * 2);
                v.lid.localPosition = new Vector3(v.open * 1.3f, 0.02f + v.open * 0.03f, 0); v.lid.localRotation = Quaternion.Euler(0, v.open * 70, 0);
                bool pry = !h.open && h.prog > 0.001f;
                if (v.bar.parent.gameObject.activeSelf != pry) v.bar.parent.gameObject.SetActive(pry);
                if (pry) { v.bar.localScale = new Vector3(1.16f * Mathf.Clamp01(h.prog), 0.06f, 0.02f); v.bar.localPosition = new Vector3(-0.58f * (1 - Mathf.Clamp01(h.prog)), 0, -0.012f); }
                bool ring = h.open || pry; if (v.ring.activeSelf != ring) v.ring.SetActive(ring);
                if (ring) { mpb.SetColor(ColorId, new Color(1f, h.open ? 0.95f : 0.82f, h.open ? 0.5f : 0.25f, 0.35f + 0.3f * Mathf.Sin(time * 5))); v.ring.GetComponent<Renderer>().SetPropertyBlock(mpb); }
                bool lk = h.lockT > 0; if (v.lockTag.activeSelf != lk) v.lockTag.SetActive(lk);
            }
            for (int i = 0; i < exitLockV.Count; i++) { bool lk = G.ExitLocked(i); if (exitLockV[i].activeSelf != lk) exitLockV[i].SetActive(lk); }
            // thẻ thang máy: nằm dưới sàn xoay tròn, hoặc nổi trên đầu người cầm
            if (card)
            {
                var by = G.cardBy; bool show = G.cardOn || (by != null && by.alive && !by.escaped);
                if (card.activeSelf != show) card.SetActive(show);
                if (show) { card.transform.localPosition = by != null ? Cv.P(by.pos.x, by.pos.y + by.r * 2 + by.h + 0.35f, by.pos.z) : Cv.P(G.cardP.x, G.cardP.y + 0.6f + Mathf.Sin(time * 2.5f) * 0.1f, G.cardP.z); cardSpin.Rotate(0, dt * 140, 0, Space.Self); }
            }
            // giọt nước
            foreach (var d in drips)
            {
                d.t += dt / d.period; if (d.t >= 1) d.t -= 1;
                float fall = Mathf.Clamp01(d.t / 0.55f);
                d.drop.gameObject.SetActive(fall < 1); d.drop.localPosition = d.at + new Vector3(0, Mathf.Lerp(d.ceil - 0.1f, 0.05f, fall * fall), 0);
                float rk = Mathf.Clamp01((d.t - 0.55f) / 0.45f); bool rip = rk > 0; if (d.ripple.gameObject.activeSelf != rip) d.ripple.gameObject.SetActive(rip);
                if (rip) { d.ripple.localPosition = d.at + new Vector3(0, 0.02f, 0); d.ripple.localScale = Vector3.one * (0.06f + rk * 0.45f); }
            }
            // khói trong toà nhà: mỗi cụm 4 quả cầu mờ (máy yếu 2), dùng lại
            int per = Platform.CurQ <= 0 ? 2 : 4, need = G.hazes.Count * per;
            while (hazeBalls.Count < need) { var b = Part("haze", root.transform, sphere, hazeM, Vector3.zero, Vector3.one); hazeBalls.Add(b.transform); hazeR.Add(b.GetComponent<Renderer>()); }
            for (int i = 0; i < hazeBalls.Count; i++)
            {
                bool on = i < need; if (hazeBalls[i].gameObject.activeSelf != on) hazeBalls[i].gameObject.SetActive(on); if (!on) continue;
                var h = G.hazes[i / per]; int k = i % per; float grow = Mathf.Clamp01((h.max - h.t) / 2.5f), fade = Mathf.Clamp01(h.t / 3f);
                float a = k * 2.1f + time * 0.12f, rr = h.r * 0.42f * grow;
                hazeBalls[i].localPosition = Cv.P(h.p.x + Mathf.Cos(a) * rr, 1.1f + (k % 2) * 1.3f, h.p.z + Mathf.Sin(a) * rr);
                hazeBalls[i].localScale = Vector3.one * h.r * (0.62f + 0.08f * k) * (0.35f + 0.65f * grow);
                mpb.SetColor(ColorId, new Color(0.78f, 0.79f, 0.8f, 0.55f * fade)); hazeR[i].SetPropertyBlock(mpb);
            }
            // vệt mùi: chỉ quái (và bản phát lại) thấy; mờ dần theo tuổi
            bool smell = viewer != null && viewer.monster;
            int ns = smell ? Mathf.Min(G.scents.Count, Platform.CurQ <= 0 ? 40 : 90) : 0;
            while (scentV.Count < ns) { var s = Part("scent", root.transform, quad, scentM, Vector3.zero, Vector3.one * 0.5f); scentV.Add(s.transform); scentR.Add(s.GetComponent<Renderer>()); }
            for (int i = 0; i < scentV.Count; i++)
            {
                bool on = i < ns; if (scentV[i].gameObject.activeSelf != on) scentV[i].gameObject.SetActive(on); if (!on) continue;
                var s = G.scents[G.scents.Count - 1 - i]; float age = Mathf.Max(0, G.t - s.t), k = Mathf.Clamp01(1 - age / 25f);
                scentV[i].localPosition = Cv.P(s.p.x, s.p.y + 0.08f + Mathf.Sin(time * 2 + i) * 0.04f, s.p.z); scentV[i].localRotation = Quaternion.Euler(0, (i * 47 + time * 20) % 360, 0);
                scentV[i].localScale = Vector3.one * (0.45f + 0.25f * (1 - k));
                mpb.SetColor(ColorId, new Color(0.9f, 0.55f, 0.28f, 0.42f * k)); scentR[i].SetPropertyBlock(mpb);
            }
            // nhãn kẻ phản bội trên đầu (quái và chính kẻ phản bội thấy; hết ván ai cũng thấy)
            var tr = G.traitorC; bool showT = tr != null && tr.alive && !tr.escaped && (G.over || (viewer != null && (viewer.monster || viewer == tr)));
            if (showT && (traitorTag == null || traitorFor != tr.id))
            {
                if (traitorTag) Object.Destroy(traitorTag);
                traitorTag = PropsView.Label(I18n.En ? "TRAITOR" : "PHẢN BỘI", Cv.Hex(0xff7a3a), root.transform, Vector3.zero, 1.5f, 0.36f); traitorTag.AddComponent<Billboard>(); traitorFor = tr.id;
            }
            if (traitorTag) { if (traitorTag.activeSelf != showT) traitorTag.SetActive(showT); if (showT) traitorTag.transform.localPosition = Cv.P(tr.pos.x, tr.pos.y + tr.r * 2 + tr.h + 0.75f, tr.pos.z); }
        }
        public void Destroy() { if (root) Object.Destroy(root); crates.Clear(); }
    }
}
