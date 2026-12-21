// Bản 26: chạy 50 ván toàn bot liên tiếp để kiểm tra độ ổn định của lõi game (không cần Unity).
// Cách chạy (cần .NET 8):  dotnet run -c Release            (50 ván)
//                          dotnet run -c Release -- 10      (số ván khác)
// Bản 36: lần lượt 5 map mới; mỗi ván đổi chế độ, độ khó, 1 hoặc 2 quái, có hoặc không khỉ phản bội, có ván ít máu.
// Kiểm tra: điểm xuất phát (bản 33), khỉ lún sàn / đứng im, ván có kết thúc, không có toạ độ hỏng (NaN), không ai rơi khỏi bản đồ, ít người kẹt trong tường, bản ghi xem lại nén / giải nén đúng,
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
        bool onlyVuot = a.Contains("vuot"); // bản 42: "dotnet run -c Release -- 10 vuot" chạy riêng chế độ Vượt nước (map Undertow)
        bool onlyThoat = a.Contains("thoat"); // bản 43: "-- 6 thoat" chạy riêng Trốn thoát (map Mất Điện)
        string[] modes = onlyVuot ? new[] { "vuot" } : onlyThoat ? new[] { "thoat" } : new[] { "song", "thoat", "song", "vuot" }; string[] diffs = { "de", "vua", "kho" };
        long mem0 = 0; var memAt = new List<long>(); double simMax = 0; int unstuck = 0, inWallAll = 0, esc = 0, monWins = 0, cubWins = 0;
        Console.WriteLine($"Chạy {n} ván toàn bot…");
        for (int i = 0; i < n; i++)
        {
            Rng.Seed(1000 + i * 7919);
            string mapKey; World w;
            // bản 36: lần lượt 5 map mới
            string mode = modes[i % modes.Length], diff = diffs[i % 3];
            var md = MapData.Find(MapData.ForMode(mode, "")); mapKey = md.name; w = W(md.id, () => MapData.Build(md.id)); bool small = false; bool lowGore = i % 7 == 3; // bản 43: mỗi chế độ một map
            int mons = !small && mode == "song" && i % 3 == 0 ? 2 : 1; bool traitor = mode != "nhiem" && i % 4 == 1;
            int players = small ? 5 : mons == 2 ? 11 : 10;
            string tag = $"#{i + 1,2} {mapKey} · {mode}/{diff} · {mons} quái{(traitor ? " · phản bội" : "")}{(lowGore ? " · ít máu" : "")}";
            try
            {
                var g = new Game(w, new GameOpts { mode = mode, diff = diff, role = "monkey", players = players, allBots = true, traitor = traitor, monsters = mons, events = true, lowGore = lowGore });
                var rec = new ReplayRec(g); var sw = Stopwatch.StartNew(); int frame = 0, nan = 0, fell = 0, inWall = 0, sunk = 0, frozen = 0; float overT = -1;
                // bản 33: điểm xuất phát của mọi nhân vật: không nằm trong vật cứng, có sàn ngay dưới chân
                foreach (var c in g.chars)
                {
                    if (w.InsideSolid(Game.Center(c))) errs.Add(tag + $": xuất phát trong tường ({c.name} {c.pos.x:F1},{c.pos.z:F1})");
                    if (!w.RayFirst(new V3(c.pos.x, c.pos.y + 0.5f, c.pos.z), V3.Down, 1.5f, out _)) errs.Add(tag + $": xuất phát không có sàn ({c.name} {c.pos.x:F1},{c.pos.z:F1})");
                }
                var still = new Dictionary<int, (V3 p, float t)>();
                while (frame < 60 * 420)
                {
                    g.Step(Game.DT); frame++; rec.Step(g); g.ev.Clear();
                    foreach (var c in g.chars)
                    {
                        if (!c.alive || c.escaped || c.grabbedBy != null || c.thrown) continue;
                        if (!c.pos.IsFinite) nan++; else if (c.pos.y < -2) fell++;
                    }
                    if (frame % 60 == 0) foreach (var c in g.chars) if (c.alive && !c.escaped && c.grabbedBy == null && !c.thrown && w.InsideSolid(Game.Center(c))) inWall++;
                    // bản 33: khỉ lún xuống sàn hoặc đứng im quá 40 giây (không trốn, không bị cầm, không cõng) là kẹt
                    if (frame % 30 == 0) foreach (var c in g.chars)
                    {
                        if (c.monster || !c.alive || c.escaped || c.grabbedBy != null || c.thrown || c.hideIn >= 0 || c.piggyBy != null || c.ai.mode == "idle") { still.Remove(c.id); continue; } // bản 36: bot chủ ý nấp yên ở chỗ an toàn (idle) không tính là kẹt
                        if (c.ground && c.pos.y < (mode == "vuot" ? -0.75f : -0.15f)) sunk++; // Vượt nước: đáy hồ −0,58 m
                        if (!still.TryGetValue(c.id, out var l) || V3.Dist(l.p, c.pos) > 0.6f) { still[c.id] = (c.pos, g.t); continue; }
                        if (g.t - l.t > 40) { frozen++; still[c.id] = (c.pos, g.t); }
                    }
                    if (g.over) { if (overT < 0) overT = g.t; else if (g.t - overT > 2.6f) break; }
                }
                double ms = sw.Elapsed.TotalMilliseconds, perStep = ms / Math.Max(1, frame); simMax = Math.Max(simMax, perStep);
                // bản ghi xem lại: nén rồi giải nén phải ra đúng chữ ban đầu
                var txt = rec.Text(); var gz = ReplayRec.Gzip(txt); bool repOk = ReplayRec.Gunzip(gz) == txt && rec.frames.Count > 10;
                unstuck += g.Unstuck; inWallAll += inWall; esc += g.escaped; if (g.overWin == "monster") monWins++; else if (g.overWin == "monkey") cubWins++;
                string res = g.over ? (g.overWin == "monster" ? "quái thắng" : g.overWin == "monkey" ? "khỉ thắng" : g.overWin) : "CHƯA XONG";
                if (mode == "vuot") Console.WriteLine($"   vượt nước: về đích {g.escaped}/{g.chars.Count(c => !c.monster)}, chết {g.chars.Count(c => !c.monster && !c.alive)}");
                Console.WriteLine($"{tag}: {res} sau {g.t:F0}s · thoát {g.escaped} · cứu kẹt {g.Unstuck} · trong tường {inWall} · bản ghi {rec.frames.Count} khung {gz.Length / 1024} KB · {perStep:F3} ms/bước");
                if (!g.over) errs.Add(tag + ": ván không kết thúc sau 7 phút");
                if (nan > 0) errs.Add(tag + ": toạ độ hỏng (NaN) " + nan + " lần");
                if (fell > 0) errs.Add(tag + ": rơi khỏi bản đồ " + fell + " lần");
                if (inWall > 30) errs.Add(tag + ": kẹt trong tường quá nhiều (" + inWall + ")");
                if (sunk > 0) errs.Add(tag + ": khỉ lún xuống sàn " + sunk + " lần");
                if (frozen > 2) errs.Add(tag + ": khỉ đứng im quá 40 giây " + frozen + " lần");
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
