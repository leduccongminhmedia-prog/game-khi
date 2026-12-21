// bản 48: đo thời gian và bộ nhớ cấp phát từng phần của GameRunner.Update để tìm chỗ giật.
// Chỉ chạy khi mở game với tham số dòng lệnh -perf; bình thường mọi lời gọi chỉ là một phép so sánh.
// Ghi ra <persistentDataPath>/perf.txt mỗi 10 giây: trung bình, cao nhất từng phần và 10 khung hình chậm nhất.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using UnityEngine;

namespace TDM.Client
{
    public static class PerfProbe
    {
        public static readonly bool On = Array.IndexOf(Environment.GetCommandLineArgs(), "-perf") >= 0;
        const int MAX = 40;
        static readonly string[] names = new string[MAX]; static int count;
        static readonly double[] sum = new double[MAX], peak = new double[MAX], cur = new double[MAX];
        static readonly long[] asum = new long[MAX], acur = new long[MAX];
        static readonly Stopwatch sw = Stopwatch.StartNew();
        static double tMark, frameStart; static long aMark; static int frames, idx; static bool useHeap;
        static float writeT = 10; static int zeroAlloc;
        static readonly List<(double ms, string what)> worst = new List<(double, string)>();

        static long Alloc()
        {
            if (!useHeap) { long v = 0; try { v = GC.GetAllocatedBytesForCurrentThread(); } catch { } if (v > 0) return v; if (++zeroAlloc > 30) useHeap = true; return 0; }
            return UnityEngine.Profiling.Profiler.GetMonoUsedSizeLong();
        }
        static int Id(string n)
        {
            for (int i = 0; i < count; i++) if (ReferenceEquals(names[i], n) || names[i] == n) return i;
            if (count >= MAX) return MAX - 1; names[count] = n; return count++;
        }
        static void Add(string n, double ms, long a)
        {
            int i = Id(n); cur[i] += ms; acur[i] += Math.Max(0, a);
        }
        // đầu Update: phần từ cuối Update trước tới giờ (script khác, giao diện, vẽ, chờ vSync) tính vào "ngoài"
        public static string map;
        public static void Begin(string m)
        {
            if (!On) return; map = m;
            double now = sw.Elapsed.TotalMilliseconds; long a = Alloc();
            if (frames > 0) { Add("ngoai_update(script khac+ve+vsync)", now - tMark, a - aMark); EndFrame(now - frameStart); }
            frameStart = now; tMark = now; aMark = a; frames++;
        }
        public static void Mark(string n)
        {
            if (!On) return;
            double now = sw.Elapsed.TotalMilliseconds; long a = Alloc();
            Add(n, now - tMark, a - aMark); tMark = now; aMark = a;
        }
        static void EndFrame(double total)
        {
            double upd = 0;
            for (int i = 0; i < count; i++)
            {
                sum[i] += cur[i]; asum[i] += acur[i]; if (cur[i] > peak[i]) peak[i] = cur[i];
                if (!names[i].StartsWith("ngoai")) upd += cur[i];
            }
            if (worst.Count < 10 || total > worst[worst.Count - 1].ms)
            {
                var sb = new StringBuilder(); sb.Append($"khung {frames}: tong {total:0.0} ms, update {upd:0.0} ms |");
                for (int i = 0; i < count; i++) if (cur[i] >= 0.5) sb.Append($" {names[i]} {cur[i]:0.0}");
                sb.Append($" | GC lan {GC.CollectionCount(0)}");
                worst.Add((total, sb.ToString())); worst.Sort((x, y) => y.ms.CompareTo(x.ms)); if (worst.Count > 10) worst.RemoveAt(10);
            }
            for (int i = 0; i < count; i++) { cur[i] = 0; acur[i] = 0; }
            writeT -= Time.unscaledDeltaTime; if (writeT <= 0) { writeT = 10; Write(); }
        }
        static void Write()
        {
            try
            {
                int f = Math.Max(1, frames - 1); var sb = new StringBuilder();
                sb.AppendLine($"PerfProbe: {f} khung, cap phat do bang {(useHeap ? "heap" : "thread")}, GC gen0 {GC.CollectionCount(0)} lan, man {map}");
                sb.AppendLine("phan | tb ms | cao nhat ms | tb KB cap phat/khung");
                for (int i = 0; i < count; i++) sb.AppendLine($"{names[i]} | {sum[i] / f:0.000} | {peak[i]:0.0} | {asum[i] / 1024.0 / f:0.0}");
                sb.AppendLine("10 khung cham nhat:"); foreach (var w in worst) sb.AppendLine(w.what);
                System.IO.File.WriteAllText(System.IO.Path.Combine(Application.persistentDataPath, "perf.txt"), sb.ToString());
            }
            catch (Exception e) { UnityEngine.Debug.LogWarning("PerfProbe: " + e.Message); }
        }
    }
}
