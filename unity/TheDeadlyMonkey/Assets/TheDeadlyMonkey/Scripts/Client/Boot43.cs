// Bản 43: mở game nhanh hơn và có ảnh chờ.
// - BootSplash: màn chờ riêng hiện ngay khung hình đầu (ảnh ghép 3 map + logo, thanh tiến độ thật, chữ trạng thái), tắt dần khi vào menu.
// - BulkRead: đọc nhiều tệp cùng lúc (máy tính: luồng nền; điện thoại: tối đa 8 yêu cầu song song), thay cho đọc lần lượt mỗi khung một tệp.
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

namespace TDM.Client
{
    public sealed class BulkRead
    {
        public readonly string[] paths; public readonly byte[][] data; readonly int[] done;
        readonly bool web; readonly Action<int, byte[]> after;
        readonly List<(int i, UnityWebRequest r)> live = new List<(int, UnityWebRequest)>(); int nextWeb;
        // after: chạy trên luồng nền ngay khi đọc xong một tệp (ví dụ phân tích GLB); điện thoại thì chạy bằng Task sau khi tải xong
        public BulkRead(IList<string> paths, Action<int, byte[]> after = null)
        {
            this.paths = new string[paths.Count]; for (int i = 0; i < paths.Count; i++) this.paths[i] = paths[i];
            data = new byte[this.paths.Length][]; done = new int[this.paths.Length]; this.after = after;
            web = this.paths.Length > 0 && this.paths[0].Contains("://");
            if (!web)
            {
                var ps = this.paths;
                Task.Run(() => Parallel.For(0, ps.Length, new ParallelOptions { MaxDegreeOfParallelism = Math.Max(2, Math.Min(6, Environment.ProcessorCount - 1)) }, i =>
                {
                    byte[] b = null;
                    try { if (File.Exists(ps[i])) b = File.ReadAllBytes(ps[i]); } catch (Exception e) { Debug.LogWarning("Không đọc được " + ps[i] + ": " + e.Message); }
                    data[i] = after == null ? b : null; // có bước xử lý sau thì không giữ bản đọc thô (đỡ ~240 MB RAM lúc mở game)
                    try { after?.Invoke(i, b); } catch (Exception e) { Debug.LogWarning(e.Message); }
                    Volatile.Write(ref done[i], 1);
                }));
            }
        }
        public bool Ready(int i) => Volatile.Read(ref done[i]) != 0;
        // gọi mỗi khung (điện thoại): giữ tối đa 8 yêu cầu đang tải
        public void Pump()
        {
            if (!web) return;
            for (int k = live.Count - 1; k >= 0; k--)
            {
                var (i, r) = live[k]; if (!r.isDone) continue;
                var b = r.result == UnityWebRequest.Result.Success ? r.downloadHandler.data : null; r.Dispose(); live.RemoveAt(k);
                data[i] = after == null ? b : null;
                if (after == null) Volatile.Write(ref done[i], 1);
                else { int ii = i; Task.Run(() => { try { after(ii, b); } catch (Exception e) { Debug.LogWarning(e.Message); } Volatile.Write(ref done[ii], 1); }); }
            }
            while (live.Count < 8 && nextWeb < paths.Length) { var r = UnityWebRequest.Get(paths[nextWeb]); r.SendWebRequest(); live.Add((nextWeb, r)); nextWeb++; }
        }
        public int Count { get { int n = 0; for (int i = 0; i < done.Length; i++) if (Ready(i)) n++; return n; } }
    }

    public static class BootSplash
    {
        static GameObject root; static RectTransform fill; static Text status, pct; static CanvasGroup cg; static float shown;
        public static bool On => root;
        static Texture2D Tex(string rel)
        {
            // đọc thẳng (máy tính) để có ảnh ngay khung đầu; điện thoại đọc qua yêu cầu chờ ngắn
            string p = Path.Combine(Application.streamingAssetsPath, "ui", rel); byte[] b = null;
            try
            {
                if (p.Contains("://")) { using (var r = UnityWebRequest.Get(p)) { var op = r.SendWebRequest(); var t0 = DateTime.Now; while (!op.isDone && (DateTime.Now - t0).TotalSeconds < 3) Thread.Sleep(2); if (r.result == UnityWebRequest.Result.Success) b = r.downloadHandler.data; } }
                else if (File.Exists(p)) b = File.ReadAllBytes(p);
            }
            catch (Exception e) { Debug.LogWarning("Ảnh chờ: " + e.Message); }
            if (b == null) return null;
            var t = new Texture2D(2, 2, TextureFormat.RGBA32, false); if (!t.LoadImage(b)) return null; t.wrapMode = TextureWrapMode.Clamp; return t;
        }
        public static void Show()
        {
            if (root) return;
            root = new GameObject("bootSplash"); UnityEngine.Object.DontDestroyOnLoad(root);
            var cv = root.AddComponent<Canvas>(); cv.renderMode = RenderMode.ScreenSpaceOverlay; cv.sortingOrder = 32000;
            var sc = root.AddComponent<CanvasScaler>(); sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; sc.referenceResolution = new Vector2(1920, 1080); sc.matchWidthOrHeight = 0.5f;
            cg = root.AddComponent<CanvasGroup>(); cg.blocksRaycasts = true;
            RectTransform R(string n, Transform p) { var g = new GameObject(n, typeof(RectTransform)); g.transform.SetParent(p, false); return (RectTransform)g.transform; }
            void Full(RectTransform r, float pad = 0) { r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = new Vector2(-pad, -pad); r.offsetMax = new Vector2(pad, pad); }
            var bg = R("bg", root.transform).gameObject.AddComponent<Image>(); bg.color = new Color(0.07f, 0.06f, 0.05f, 1); Full(bg.rectTransform, 600);
            var st = Tex("splash.jpg");
            if (st)
            {
                var hold = R("hold", root.transform); Full(hold); hold.gameObject.AddComponent<RectMask2D>();
                var pic = R("pic", hold).gameObject.AddComponent<RawImage>(); pic.texture = st; Full(pic.rectTransform);
                var af = pic.gameObject.AddComponent<AspectRatioFitter>(); af.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent; af.aspectRatio = st.width / (float)st.height;
            }
            // dải tối phía dưới cho chữ dễ đọc
            var shade = R("shade", root.transform).gameObject.AddComponent<RawImage>(); var gt = new Texture2D(1, 64, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            for (int y = 0; y < 64; y++) { float u = y / 63f; gt.SetPixel(0, y, new Color(0.05f, 0.04f, 0.03f, 0.95f * (1 - u) * (1 - u))); }
            gt.Apply(); shade.texture = gt; var sr = shade.rectTransform; sr.anchorMin = Vector2.zero; sr.anchorMax = new Vector2(1, 0.55f); sr.offsetMin = new Vector2(-600, -600); sr.offsetMax = new Vector2(600, 0);
            var lt = Tex("logo.png");
            if (lt)
            {
                var logo = R("logo", root.transform).gameObject.AddComponent<RawImage>(); logo.texture = lt; var lr = logo.rectTransform;
                lr.anchorMin = lr.anchorMax = new Vector2(0.5f, 0.5f); lr.pivot = new Vector2(0.5f, 0.5f); lr.sizeDelta = new Vector2(lt.width * 1.1f, lt.height * 1.1f); lr.anchoredPosition = new Vector2(0, 70);
            }
            var fb = Resources.Load<Font>("fonts/Barlow-Bold") ?? Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            Text T(string n, int size, TextAnchor a, Color c) { var t = R(n, root.transform).gameObject.AddComponent<Text>(); t.font = fb; t.fontSize = size; t.alignment = a; t.color = c; t.horizontalOverflow = HorizontalWrapMode.Overflow; t.raycastTarget = false; var o = t.gameObject.AddComponent<Outline>(); o.effectColor = new Color(0, 0, 0, 0.7f); o.effectDistance = new Vector2(2, -2); return t; }
            var track = R("track", root.transform).gameObject.AddComponent<Image>(); track.color = new Color(1, 1, 1, 0.14f);
            var tr = track.rectTransform; tr.anchorMin = new Vector2(0.5f, 0); tr.anchorMax = new Vector2(0.5f, 0); tr.pivot = new Vector2(0.5f, 0); tr.sizeDelta = new Vector2(1100, 12); tr.anchoredPosition = new Vector2(0, 110);
            var fi = R("fill", track.transform).gameObject.AddComponent<Image>(); fi.color = new Color(1, 0.8f, 0.26f, 1); fill = fi.rectTransform;
            fill.anchorMin = Vector2.zero; fill.anchorMax = new Vector2(0, 1); fill.offsetMin = fill.offsetMax = Vector2.zero;
            status = T("status", 26, TextAnchor.MiddleLeft, new Color(0.95f, 0.92f, 0.85f)); var s2 = status.rectTransform; s2.anchorMin = s2.anchorMax = new Vector2(0.5f, 0); s2.pivot = new Vector2(0, 0); s2.sizeDelta = new Vector2(900, 40); s2.anchoredPosition = new Vector2(-550, 132);
            pct = T("pct", 26, TextAnchor.MiddleRight, new Color(1, 0.8f, 0.26f)); var p2 = pct.rectTransform; p2.anchorMin = p2.anchorMax = new Vector2(0.5f, 0); p2.pivot = new Vector2(1, 0); p2.sizeDelta = new Vector2(300, 40); p2.anchoredPosition = new Vector2(550, 132);
            var tip = T("tip", 22, TextAnchor.MiddleCenter, new Color(0.85f, 0.8f, 0.7f, 0.85f)); var t2 = tip.rectTransform; t2.anchorMin = t2.anchorMax = new Vector2(0.5f, 0); t2.sizeDelta = new Vector2(1400, 34); t2.anchoredPosition = new Vector2(0, 60);
            tip.text = UiKit.L("3 chế độ: Sống sót · Trốn thoát · Vượt nước", "3 modes: Survival · Escape · Undertow");
            Set(0, UiKit.L("Đang mở game…", "Starting…")); shown = Time.realtimeSinceStartup;
        }
        public static void Set(float k, string text)
        {
            if (!root) return; k = Mathf.Clamp01(k);
            if (fill) fill.anchorMax = new Vector2(k, 1);
            if (pct) pct.text = Mathf.RoundToInt(k * 100) + "%";
            if (status && text != null) status.text = text;
        }
        // tắt dần (gọi khi menu đã dựng xong)
        public static IEnumerator Hide()
        {
            if (!root) yield break;
            Set(1, null);
            for (float a = 1; a > 0; a -= Time.unscaledDeltaTime * 3.5f) { if (cg) cg.alpha = a; yield return null; }
            UnityEngine.Object.Destroy(root); root = null;
        }
    }
}
