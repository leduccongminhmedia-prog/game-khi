// Bản 26: chạy 50 ván toàn bot liên tiếp để kiểm tra độ ổn định của lõi game (không cần Unity).
// Cách chạy (cần .NET 8):  dotnet run -c Release            (50 ván)
//                          dotnet run -c Release -- 10      (số ván khác)
// Mỗi ván đổi bản đồ (Tầng 0, Tầng 0 nhỏ, Mê cung ngẫu nhiên, map theo mã), chế độ, độ khó, 1 hoặc 2 quái, có hoặc không khỉ phản bội.
// Kiểm tra: ván có kết thúc, không có toạ độ hỏng (NaN), không ai rơi khỏi bản đồ, ít người kẹt trong tường, bản ghi xem lại nén / giải nén đúng,
// bộ nhớ không tăng mãi, không có lỗi văng ra. Cuối cùng in "ỔN ĐỊNH" hoặc danh sách lỗi; mã thoát 0 = ổn.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using TDM.Core;

static class P
{
    static int Main(string[] a)
    {
        int n = a.Length > 0 && int.TryParse(a[0], out var x) ? Math.Clamp(x, 1, 500) : 50;
        var errs = new List<string>(); var total = Stopwatch.StartNew();
        var worlds = new Dictionary<string, World>();
        World W(string key, Func<MapSource> mk) { if (!worlds.TryGetValue(key, out var w)) worlds[key] = w = Game.SetupWorld(mk()); return w; }
        string[] modes = { "song", "song", "thoat", "nhiem" }; string[] diffs = { "de", "vua", "kho" };
        long mem0 = 0; var memAt = new List<long>(); double simMax = 0; int unstuck = 0, inWallAll = 0, esc = 0, monWins = 0, cubWins = 0;
        Console.WriteLine($"Chạy {n} ván toàn bot…");
        for (int i = 0; i < n; i++)
        {
            Rng.Seed(1000 + i * 7919);
            string mapKey; World w;
            switch (i % 5)
            {
                case 0: mapKey = "Tầng 0"; w = W("tam", () => Level0.Build(false)); break;
                case 1: mapKey = "Tầng 0 nhỏ"; w = W("nho", () => Level0.Build(true)); break;
                case 4: { uint sd = (uint)(4242 + i); var code = Level2.Encode(Level2.RandomLayout(sd), sd); Level2.Decode(code, out var cc, out var s2); mapKey = "Map mã " + code.Substring(0, 9); w = Game.SetupWorld(Level2.Build(cc, s2, true)); break; }
                default: { uint sd = (uint)(777 + i * 31); mapKey = "Mê cung #" + sd; w = Game.SetupWorld(Level2.BuildRandom(sd)); break; }
            }
            string mode = modes[i % modes.Length], diff = diffs[i % 3]; bool small = mapKey == "Tầng 0 nhỏ";
            int mons = !small && mode == "song" && i % 3 == 0 ? 2 : 1; bool traitor = mode != "nhiem" && i % 4 == 1;
            int players = small ? 5 : mons == 2 ? 11 : 10;
            string tag = $"#{i + 1,2} {mapKey} · {mode}/{diff} · {mons} quái{(traitor ? " · phản bội" : "")}";
            try
            {
                var g = new Game(w, new GameOpts { mode = mode, diff = diff, role = "monkey", players = players, allBots = true, traitor = traitor, monsters = mons, events = true });
                var rec = new ReplayRec(g); var sw = Stopwatch.StartNew(); int frame = 0, nan = 0, fell = 0, inWall = 0; float overT = -1;
                while (frame < 60 * 420)
                {
                    g.Step(Game.DT); frame++; rec.Step(g); g.ev.Clear();
                    foreach (var c in g.chars)
                    {
                        if (!c.alive || c.escaped || c.grabbedBy != null || c.thrown) continue;
                        if (!c.pos.IsFinite) nan++; else if (c.pos.y < -2) fell++;
                    }
                    if (frame % 60 == 0) foreach (var c in g.chars) if (c.alive && !c.escaped && c.grabbedBy == null && !c.thrown && w.InsideSolid(Game.Center(c))) inWall++;
                    if (g.over) { if (overT < 0) overT = g.t; else if (g.t - overT > 2.6f) break; }
                }
                double ms = sw.Elapsed.TotalMilliseconds, perStep = ms / Math.Max(1, frame); simMax = Math.Max(simMax, perStep);
                // bản ghi xem lại: nén rồi giải nén phải ra đúng chữ ban đầu
                var txt = rec.Text(); var gz = ReplayRec.Gzip(txt); bool repOk = ReplayRec.Gunzip(gz) == txt && rec.frames.Count > 10;
                unstuck += g.Unstuck; inWallAll += inWall; esc += g.escaped; if (g.overWin == "monster") monWins++; else if (g.overWin == "monkey") cubWins++;
                string res = g.over ? (g.overWin == "monster" ? "quái thắng" : g.overWin == "monkey" ? "khỉ thắng" : g.overWin) : "CHƯA XONG";
                Console.WriteLine($"{tag}: {res} sau {g.t:F0}s · thoát {g.escaped} · cứu kẹt {g.Unstuck} · trong tường {inWall} · bản ghi {rec.frames.Count} khung {gz.Length / 1024} KB · {perStep:F3} ms/bước");
                if (!g.over) errs.Add(tag + ": ván không kết thúc sau 7 phút");
                if (nan > 0) errs.Add(tag + ": toạ độ hỏng (NaN) " + nan + " lần");
                if (fell > 0) errs.Add(tag + ": rơi khỏi bản đồ " + fell + " lần");
                if (inWall > 30) errs.Add(tag + ": kẹt trong tường quá nhiều (" + inWall + ")");
                if (!repOk) errs.Add(tag + ": bản ghi xem lại hỏng");
                if (perStep > 4) errs.Add(tag + $": mô phỏng chậm ({perStep:F2} ms/bước)");
            }
            catch (Exception e) { errs.Add(tag + ": LỖI " + e.GetType().Name + ": " + e.Message); Console.WriteLine(tag + ": LỖI " + e); }
            if (i % 5 == 4)
            {
                GC.Collect(); GC.WaitForPendingFinalizers(); GC.Collect(); long m = GC.GetTotalMemory(true); memAt.Add(m); if (mem0 == 0) mem0 = m;
                Console.WriteLine($"   bộ nhớ sau {i + 1} ván: {m / 1048576.0:F1} MB");
            }
        }
        // bộ nhớ: so 5 ván cuối với lần đo đầu (bỏ qua bản đồ đã lưu trong bộ đệm)
        if (memAt.Count >= 3) { long last = memAt[^1]; if (last > mem0 * 2 + 64L * 1048576) errs.Add($"bộ nhớ tăng mãi: {mem0 / 1048576} MB → {last / 1048576} MB"); }
        Console.WriteLine();
        Console.WriteLine($"Tổng: {n} ván trong {total.Elapsed.TotalSeconds:F0} giây · quái thắng {monWins}, khỉ thắng {cubWins} · khỉ thoát {esc} · cứu kẹt {unstuck} · chậm nhất {simMax:F3} ms/bước (khung 60 Hz có 16,7 ms)");
        if (errs.Count == 0) { Console.WriteLine("ỔN ĐỊNH: không có lỗi."); return 0; }
        Console.WriteLine("CÓ LỖI (" + errs.Count + "):"); foreach (var e in errs) Console.WriteLine("  - " + e); return 1;
    }
}
