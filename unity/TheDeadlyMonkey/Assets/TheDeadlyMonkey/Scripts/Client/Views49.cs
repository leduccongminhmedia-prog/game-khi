// Bản 49: phần nhìn của lối chơi mới: lồng nhốt khỉ (Noel), hộp quà, vòng sáng quanh cây thông, thanh tiến độ mở lồng,
// vũng sáng xanh và khói khi một con khỉ đang hoá quái. Mọi thứ dựng một lần lúc vào ván, trong lúc chơi chỉ bật / tắt và dời chỗ.
using System;
using System.Collections.Generic;
using TDM.Core;
using UnityEngine;
using UnityEngine.Rendering;
using V3 = TDM.Core.V3;
using Char = TDM.Core.Char;

namespace TDM.Client
{
    public class Views49
    {
        class GiftV { public Transform t; public GameObject glow; }
        class PoolV { public GameObject go; public Transform disc; public Material m; public float puffT; }
        public GameObject root;
        readonly List<GiftV> giftV = new List<GiftV>(); readonly Dictionary<int, PoolV> pools = new Dictionary<int, PoolV>();
        GameObject bar, cageSign, treeSign, treeRing; Transform barFill; UnityEngine.UI.Text[] treeTxt; int treeN = -1;
        static Mesh cube, disc, box; static Material metal, dark, fillM, ringM; static readonly Material[] wrapM = new Material[4], bowM = new Material[4];
        static readonly int[] WRAP = { 0xd8322f, 0x2f9e4f, 0x2f6fd0, 0xe8e2d4 }, BOW = { 0xffd24a, 0xf4f0e6, 0xffd24a, 0xd8322f };

        static void InitMats()
        {
            if (cube) return;
            var b = new MeshB(); b.Box(0, -0.5f, 0, 1, 1, 1, Color.white, true, true); cube = b.Build("cube49");
            var x = new MeshB(); x.Box(0, 0, 0, 1, 1, 1, Color.white, true, true); box = x.Build("box49");
            var d = new MeshB(); var up = new V3(0, 1, 0); int c0 = d.V(V3.Zero, up, 0.5f, 0.5f); const int N = 28;
            for (int i = 0; i <= N; i++) { float a = i / (float)N * Mathf.PI * 2; d.V(new V3(Mathf.Cos(a), 0, Mathf.Sin(a)), up); }
            for (int i = 0; i < N; i++) d.Tri(c0, c0 + 1 + i, c0 + 2 + i); disc = d.Build("disc49");
            metal = Mats.Lit(Cv.Hex(0x6d747c), null, true); metal.SetFloat("_Metallic", 0.6f); dark = Mats.Unlit(Cv.Hex(0x0b0b0d)); fillM = Mats.Unlit(Cv.Hex(0x54e07a));
            ringM = Mats.Transparent(Mats.Unlit(new Color(1f, 0.84f, 0.35f, 0.16f)), true, false, 3000); ringM.SetFloat("_Cull", 0);
            for (int i = 0; i < 4; i++) { wrapM[i] = Mats.Lit(Cv.Hex(WRAP[i])); wrapM[i].SetColor("_EmissionColor", Cv.Hex(WRAP[i]) * 0.25f); bowM[i] = Mats.Lit(Cv.Hex(BOW[i])); bowM[i].SetColor("_EmissionColor", Cv.Hex(BOW[i]) * 0.35f); }
        }
        static GameObject Part(string n, Transform p, Mesh m, Material mat, Vector3 pos, Vector3 scale)
        {
            var go = new GameObject(n); go.transform.SetParent(p, false); go.transform.localPosition = pos; go.transform.localScale = scale;
            go.AddComponent<MeshFilter>().sharedMesh = m; var r = go.AddComponent<MeshRenderer>(); r.sharedMaterial = mat; r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false;
            return go;
        }

        public void Build(Game G, Transform parent)
        {
            root = new GameObject("v49"); if (parent) root.transform.SetParent(parent, false);
            if (!G.rules49 || !G.hasCage) return;
            InitMats();
            if (G.cageBuilt) BuildCage(G);
            // biển và thanh tiến độ mở lồng
            float top = G.cageP.y + (G.cageBuilt ? Game.CAGE_H : 3.6f);
            cageSign = PropsView.Label(UiKit.L("CỨU BẠN!", "RESCUE!"), Cv.Hex(0xffa040), root.transform, Cv.P(G.cageP.x, top + 0.55f, G.cageP.z), 2.2f, 0.5f); cageSign.AddComponent<Billboard>(); cageSign.SetActive(false);
            bar = new GameObject("bar"); bar.transform.SetParent(root.transform, false); bar.transform.localPosition = Cv.P(G.cageP.x, G.cageP.y + 2.3f, G.cageP.z); bar.AddComponent<Billboard>();
            Part("bg", bar.transform, cube, dark, Vector3.zero, new Vector3(2.1f, 0.2f, 0.02f));
            barFill = Part("fill", bar.transform, cube, fillM, new Vector3(0, 0, -0.02f), new Vector3(2f, 0.13f, 0.02f)).transform; bar.SetActive(false);
            if (G.mode != "song") return;
            // cây thông: vòng sáng dưới sàn chỉ chỗ đặt quà, biển đếm quà
            treeRing = Part("treeRing", root.transform, disc, ringM, Cv.P(G.treeP.x, G.treeP.y + 0.03f, G.treeP.z), new Vector3(Game.TREE_R, 1, Game.TREE_R));
            treeSign = PropsView.Label("0/0", Cv.Hex(0xffe08a), root.transform, Cv.P(G.treeP.x, G.treeP.y + 6.9f, G.treeP.z), 3f, 0.62f); treeSign.AddComponent<Billboard>();
            treeTxt = treeSign.GetComponentsInChildren<UnityEngine.UI.Text>(true);
        }
        void BuildCage(Game G)
        {
            var g = new GameObject("cage"); g.transform.SetParent(root.transform, false); g.transform.localPosition = Cv.P(G.cageP);
            float hx = G.cageHx, hz = G.cageHz, H = Game.CAGE_H; var m = new MeshB(); var bc = new Color(0.62f, 0.66f, 0.7f); var fc = new Color(0.3f, 0.32f, 0.36f); const float T = 0.07f;
            int nx = Mathf.RoundToInt(hx * 2 / 0.38f), nz = Mathf.RoundToInt(hz * 2 / 0.38f);
            for (int i = 0; i <= nx; i++) { float x = -hx + 2 * hx * i / nx; m.Box(x, 0, -hz, T, H, T, bc); m.Box(x, 0, hz, T, H, T, bc); m.Box(x, H - 0.06f, 0, T, 0.06f, hz * 2, bc, true, true); }
            for (int i = 1; i < nz; i++) { float z = -hz + 2 * hz * i / nz; m.Box(-hx, 0, z, T, H, T, bc); m.Box(hx, 0, z, T, H, T, bc); }
            foreach (var y in new[] { 0f, 1.35f, H - 0.12f })
            {
                float h = y == 1.35f ? 0.1f : 0.14f;
                m.Box(0, y, -hz, hx * 2 + 0.16f, h, 0.14f, fc, true, true); m.Box(0, y, hz, hx * 2 + 0.16f, h, 0.14f, fc, true, true);
                m.Box(-hx, y, 0, 0.14f, h, hz * 2 + 0.16f, fc, true, true); m.Box(hx, y, 0, 0.14f, h, hz * 2 + 0.16f, fc, true, true);
            }
            for (int sx = -1; sx <= 1; sx += 2) for (int sz = -1; sz <= 1; sz += 2) m.Box(sx * hx, 0, sz * hz, 0.18f, H + 0.08f, 0.18f, fc);
            var go = new GameObject("bars"); go.transform.SetParent(g.transform, false); go.AddComponent<MeshFilter>().sharedMesh = m.Build("cage49");
            var r = go.AddComponent<MeshRenderer>(); r.sharedMaterial = metal; r.shadowCastingMode = ShadowCastingMode.Off;
            // ổ khoá vàng nhỏ, treo hẳn phía ngoài song trước; vật liệu riêng (không phải kim loại) nên không bị tối thành màu đỏ sẫm
            var gold = Mats.Lit(Cv.Hex(0xf2c033)); gold.SetColor("_EmissionColor", Cv.Hex(0xf2c033) * 0.25f);
            Part("lock", g.transform, cube, gold, Cv.P(0, 1.28f, hz + 0.16f), new Vector3(0.24f, 0.26f, 0.1f)); Part("keyhole", g.transform, cube, dark, Cv.P(0, 1.27f, hz + 0.215f), new Vector3(0.05f, 0.1f, 0.01f));
        }
        GiftV MakeGift(int id)
        {
            var g = new GameObject("gift"); g.transform.SetParent(root.transform, false); int k = id % 4; float s = 0.5f + id % 3 * 0.06f, h = s * (id % 2 == 0 ? 0.8f : 1.05f);
            Part("box", g.transform, box, wrapM[k], Vector3.zero, new Vector3(s, h, s)); Part("lid", g.transform, box, wrapM[k], new Vector3(0, h * 0.82f, 0), new Vector3(s * 1.08f, h * 0.2f, s * 1.08f));
            Part("r1", g.transform, box, bowM[k], new Vector3(0, -0.005f, 0), new Vector3(s * 0.2f, h * 1.04f, s * 1.1f)); Part("r2", g.transform, box, bowM[k], new Vector3(0, -0.005f, 0), new Vector3(s * 1.1f, h * 1.04f, s * 0.2f));
            for (int i = -1; i <= 1; i += 2) Part("bow", g.transform, cube, bowM[k], new Vector3(i * s * 0.17f, h * 1.12f, 0), new Vector3(s * 0.34f, s * 0.17f, s * 0.15f)).transform.localRotation = Quaternion.Euler(0, 0, i * 28);
            var gl = Part("glow", g.transform, disc, ringM, new Vector3(0, 0.02f, 0), new Vector3(0.85f, 1, 0.85f));
            return new GiftV { t = g.transform, glow = gl };
        }

        public void Tick(Game G, float dt, float time, Func<int, CharView> view, PropsView props, bool fp)
        {
            if (!root) return;
            TickTurn(G, dt, time, view, props);
            if (!G.rules49 || !cageSign) return;
            int inside = G.InCage(); if (cageSign.activeSelf != inside > 0) cageSign.SetActive(inside > 0);
            bool prog = G.cageProg > 0.01f; if (bar.activeSelf != prog) bar.SetActive(prog);
            if (prog) { float k = Mathf.Clamp01(G.cageProg); barFill.localScale = new Vector3(2f * k, 0.13f, 0.02f); barFill.localPosition = new Vector3(-1 + k, 0, -0.02f); }
            if (G.mode != "song") return;
            if (treeTxt != null && treeN != G.gaveGifts * 100 + G.needGifts)
            {
                treeN = G.gaveGifts * 100 + G.needGifts; string s = G.gaveGifts >= G.needGifts ? UiKit.L("ĐỦ QUÀ! CHẠY RA CỬA", "ALL GIFTS! RUN TO THE EXIT") : UiKit.L("QUÀ ", "GIFTS ") + G.gaveGifts + "/" + G.needGifts;
                foreach (var t in treeTxt) if (t) t.text = s;
            }
            if (treeRing) { if (treeRing.activeSelf == G.exitsOpen) treeRing.SetActive(!G.exitsOpen); float p = Game.TREE_R * (1 + 0.03f * Mathf.Sin(time * 2.4f)); treeRing.transform.localScale = new Vector3(p, 1, p); }
            for (int i = 0; i < G.gifts.Count; i++)
            {
                while (giftV.Count <= i) giftV.Add(MakeGift(giftV.Count));
                var g = G.gifts[i]; var v = giftV[i]; bool on = true;
                if (g.st == 1)
                {
                    // đang mang: đội trên đầu, đi theo hình (đã làm mượt) của khỉ
                    var c = g.by >= 0 && g.by < G.chars.Count ? G.chars[g.by] : null; var cv = c != null ? view(c.id) : null;
                    on = c != null && c.alive && !c.escaped && !c.netHide && c.hideIn < 0 && !(fp && c == G.player) && cv != null && cv.rig != null;
                    if (on) { var p = cv.rig.wrap.pos; v.t.localPosition = Cv.P(p.x, p.y + cv.rig.H * 0.98f + 0.03f * Mathf.Sin(time * 9), p.z); v.t.localRotation = Cv.Yaw(cv.vyaw); }
                }
                else if (g.st == 0) { on = !G.exitsOpen; v.t.localPosition = Cv.P(g.p.x, g.p.y + 0.1f + 0.06f * Mathf.Sin(time * 2.2f + i), g.p.z); v.t.localRotation = Quaternion.Euler(0, time * 45 + i * 40, 0); }
                else { v.t.localPosition = Cv.P(g.p); v.t.localRotation = Quaternion.Euler(0, i * 53, 0); }
                if (v.t.gameObject.activeSelf != on) v.t.gameObject.SetActive(on);
                if (v.glow.activeSelf != (g.st == 0)) v.glow.SetActive(g.st == 0);
            }
        }

        // vũng sáng xanh loang dưới chân và khói bốc lên quanh con đang hoá quái
        void TickTurn(Game G, float dt, float time, Func<int, CharView> view, PropsView props)
        {
            foreach (var c in G.chars)
            {
                bool on = c.turnT > 0 && c.alive && !c.escaped; pools.TryGetValue(c.id, out var p);
                if (!on) { if (p != null && p.go.activeSelf) p.go.SetActive(false); continue; }
                if (p == null)
                {
                    InitMats(); var m = Mats.Transparent(Mats.Unlit(new Color(0.45f, 1f, 0.3f, 0.4f)), true, false, 3001); m.SetFloat("_Cull", 0);
                    var go = Part("turnPool", root.transform, disc, m, Vector3.zero, Vector3.one); pools[c.id] = p = new PoolV { go = go, disc = go.transform, m = m };
                }
                if (!p.go.activeSelf) { p.go.SetActive(true); p.puffT = 0; }
                float u = Mathf.Clamp01(1 - c.turnT / Game.TURN_D), fade = Mathf.Clamp01(c.turnT / 0.5f), r = Mathf.Lerp(0.3f, 2.3f, Mathf.Sqrt(u)) * (1 + 0.06f * Mathf.Sin(time * 22));
                p.disc.localPosition = Cv.P(c.pos.x, c.pos.y + 0.05f, c.pos.z); p.disc.localScale = new Vector3(r, 1, r); p.m.SetColor("_Color", new Color(0.45f, 1f, 0.3f, (0.25f + 0.2f * Mathf.Sin(time * 30)) * fade + 0.05f));
                p.puffT -= dt; if (p.puffT > 0 || props == null) continue;
                p.puffT = Mathf.Lerp(0.16f, 0.07f, u); float a = UnityEngine.Random.value * 6.283f, d = 0.35f + UnityEngine.Random.value * 0.4f;
                props.Puff(new V3(c.pos.x + Mathf.Cos(a) * d, c.pos.y + UnityEngine.Random.value * 1.2f, c.pos.z + Mathf.Sin(a) * d), UnityEngine.Random.value < 0.55f ? 0x7fe04a : 0x1c2416, 0.16f + 0.16f * u, 1.3f, 0.6f, 0.6f, 0.2f);
            }
        }
        public void Destroy() { foreach (var p in pools.Values) if (p.m) UnityEngine.Object.Destroy(p.m); if (root) UnityEngine.Object.Destroy(root); }
    }
}
