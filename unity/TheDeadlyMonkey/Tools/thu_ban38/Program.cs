// Bản 38: thử nhanh lõi luật chơi (không cần Unity): trần cao hơn, phòng mới ở đầu cầu thang, đồ dời được.
// Chạy: dotnet run -c Release (trong thư mục này)
using System; using System.Linq; using System.Reflection; using TDM.Core;
class P { static int bad = 0; static void Ok(bool c, string m) { Console.WriteLine((c ? "OK   " : "LỖI ") + m); if (!c) bad++; }
static void Main(){
  foreach (var d in MapData.All) {
    Console.WriteLine("== " + d.id);
    var src = MapData.Build(d.id); var w = Game.SetupWorld(src); Rng.Seed(3);
    Ok(Math.Abs(src.ceil - 5.4f) < 0.01f, "trần thường " + src.ceil + " m");
    Ok(Math.Abs(d.Lift(1.0f) - 1.0f) < 1e-4f && Math.Abs(d.Lift(4.2f) - 5.4f) < 1e-3f && Math.Abs(d.Lift(7.2f) - 8.4f) < 1e-3f, "hàm nâng trần: 1→1, 4,2→5,4, 7,2→8,4");
    var g = new Game(w, new GameOpts{ mode="song", diff="vua", role="monkey", players=6, allBots=false });
    Ok(g.movers.Count == src.movers.Count && g.movers.Count > 10, g.movers.Count + " đồ dời được");
    // phòng mới: đứng được, có nút dẫn đường, đi tới được từ chỗ xuất phát của khỉ
    var nav = w.nav; var reach = nav.ReachSet(nav.Nearest(w.markers.monkey[0].WithY(0.5f), 8), Agent.Monkey);
    foreach (var r in src.rooms) {
      var c = r.Center; int k = nav.Nearest(new V3(c.x, r.min.y + 0.5f, c.z), 3);
      Ok(k >= 0 && Math.Abs(nav.Y[k] - r.min.y) < 0.2f, "phòng " + c + ": có chỗ đứng trên sàn " + r.min.y);
      Ok(k >= 0 && reach[k] != 0, "  khỉ con đi tới được phòng này");
      Ok(Math.Abs(src.CeilAt(c.x, r.min.y + 0.1f, c.z) - r.max.y) < 0.01f && src.CeilAt(c.x, 0.1f, c.z) < r.min.y, "  máy quay: trần trong phòng " + r.max.y + ", tầng dưới " + src.CeilAt(c.x, 0.1f, c.z));
    }
    Ok(w.doors.Count >= src.rooms.Count, w.doors.Count + " cửa (phòng " + src.rooms.Count + ")");
    while (g.releaseT > 0) { g.Step(Game.DT); g.ev.Clear(); }
    var cub = g.chars.First(c => c.isPlayer && !c.monster); foreach (var mo in g.chars.Where(c => c.monster)) { mo.stunT = 1e6f; mo.pos = w.markers.monster[0]; }
    // 1. chạy va vào ghế (hoặc đồ cao) -> đổ, trượt đi
    var tall = g.movers.FirstOrDefault(m => m.kind == 0 && m.p.y < 0.2f) ?? g.movers.FirstOrDefault(m => m.Tall && m.p.y < 0.2f) ?? g.movers[0];
    var home = tall.p; cub.pos = new V3(home.x - 1.2f, home.y + 0.02f, home.z); cub.vel = V3.Zero; cub.yaw = MathF.PI / 2; cub.bot = false;
    for (int fr = 0; fr < 60; fr++) { cub.inp.x = 1; cub.inp.z = 0; cub.inp.sprint = true; cub.inp.lookYaw = cub.yaw; cub.inp.face = cub.yaw; g.Step(Game.DT); g.ev.Clear(); if (fr % 10 == 0 && Environment.GetEnvironmentVariable("DBG") == "1") Console.WriteLine("   cub " + cub.pos + " v " + cub.vel + " chair " + tall.p + " st " + tall.st); }
    for (int fr = 0; fr < 240; fr++) { cub.inp.x = 0; cub.inp.z = 0; cub.inp.sprint = false; g.Step(Game.DT); g.ev.Clear(); }
    float moved = MathX.Hyp2(tall.p.x - home.x, tall.p.z - home.z);
    Ok(moved > 0.3f, "va vào đồ (loại " + tall.kind + "): đồ trượt " + moved.ToString("F2") + " m" + (tall.Tall ? ", đổ=" + tall.fallen : ""));
    Ok(tall.st == 0 && tall.p.y > -0.1f && tall.p.y < 1.5f, "  đồ nằm yên lại trên sàn (y " + tall.p.y.ToString("F2") + ")");
    // 2. nhặt lên rồi ném
    var mv = g.movers.First(m => m.st == 0 && m.p.y < 0.2f && m != tall);
    cub.pos = new V3(mv.p.x - 0.9f, mv.p.y + 0.02f, mv.p.z); cub.vel = V3.Zero; cub.ground = true; cub.yaw = MathF.PI / 2; cub.inp.x = cub.inp.z = 0;
    g.Step(Game.DT); g.ev.Clear(); cub.pos = new V3(mv.p.x - 0.9f, mv.p.y + 0.02f, mv.p.z); cub.ground = true;
    bool used = (bool)typeof(Game).GetMethod("Use38", BindingFlags.NonPublic|BindingFlags.Instance).Invoke(g, new object[]{ cub });
    if (used && cub.mover >= 0) mv = g.movers[cub.mover];
    Ok(used && cub.mover == mv.id && mv.st == 1, "bấm Dùng cạnh đồ: nhặt lên (loại " + mv.kind + ")");
    for (int fr = 0; fr < 10; fr++) { g.Step(Game.DT); g.ev.Clear(); }
    Ok(mv.p.y > cub.pos.y + 1.2f, "  đồ ở trên đầu khỉ (st " + mv.st + ", mover " + cub.mover + ", alive " + cub.alive + ", crate " + cub.crate + ", hide " + cub.hideIn + ")");
    cub.attackCd = 0; cub.inp.slash = true; g.Step(Game.DT); g.ev.Clear();
    Ok(cub.mover < 0 && mv.st == 2 && mv.thrower == cub.id, "bấm Đánh: ném đi");
    var p0 = mv.p; for (int fr = 0; fr < 300 && mv.st != 0; fr++) { g.Step(Game.DT); g.ev.Clear(); }
    Ok(mv.st == 0 && MathX.Hyp2(mv.p.x - p0.x, mv.p.z - p0.z) > 1.0f, "  đồ bay " + MathX.Hyp2(mv.p.x - p0.x, mv.p.z - p0.z).ToString("F1") + " m rồi nằm yên");
    var s = Proto26.Movers(g); Ok(s.Length > 2 && s.StartsWith("[["), "gói tin đồ đã rời chỗ: " + s.Length + " ký tự");
  }
  Console.WriteLine(bad == 0 ? "TẤT CẢ ĐẠT" : bad + " LỖI");
}}
