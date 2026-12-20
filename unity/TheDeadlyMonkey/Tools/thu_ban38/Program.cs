// Bản 38: thử nhanh lõi luật chơi (không cần Unity): trần cao hơn, phòng mới ở đầu cầu thang, đồ dời được.
// Chạy: dotnet run -c Release (trong thư mục này)
using System; using System.Linq; using System.Reflection; using TDM.Core;
class P { static int bad = 0; static void Ok(bool c, string m) { Console.WriteLine((c ? "OK   " : "LỖI ") + m); if (!c) bad++; }
static void Main(){
  foreach (var d in MapData.All) {
    Console.WriteLine("== " + d.id);
    var src = MapData.Build(d.id); var w = Game.SetupWorld(src); Rng.Seed(3);
    Ok(Math.Abs(src.ceil - 6.8f) < 0.01f, "trần thường " + src.ceil + " m");
    Ok(Math.Abs(d.Lift(1.0f) - 1.0f) < 1e-4f && Math.Abs(d.Lift(4.2f) - 6.8f) < 1e-3f && Math.Abs(d.Lift(7.2f) - 9.8f) < 1e-3f, "hàm nâng trần: 1→1, 4,2→6,8, 7,2→9,8");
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
    Func<Mover, bool> free = m => !w.InsideSolid(m.p + new V3(0, 0.3f, 0)) && w.Los(new V3(m.p.x - 1.2f, m.p.y + 0.5f, m.p.z), m.p + new V3(0, 0.4f, 0)); // bản 39b: món đứng trống (không lọt trong gầm bàn)
    var tall = g.movers.FirstOrDefault(m => m.kind == 0 && m.p.y < 0.2f && free(m)) ?? g.movers.FirstOrDefault(m => m.Tall && m.p.y < 0.2f && free(m)) ?? g.movers.First(m => free(m));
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
    // bản 39: đi lên cầu thang êm (độ cao tăng đều, không khựng lại)
    if (d.stairs.Length >= MapData.STAIR) {
      var st = d.stairs; float cx = (st[0] + st[2]) / 2, top = d.Lift(st[4]);
      bool lowA = st[5] > 0; float dz = lowA ? 1 : -1;
      cub.mover = -1; cub.pos = new V3(cx, 0.02f, lowA ? st[1] - 1.5f : st[3] + 1.5f); cub.vel = V3.Zero; cub.yaw = lowA ? 0 : MathF.PI; cub.climbing = false; cub.ground = true;
      float maxJump = 0, minV = 99, prevY = cub.pos.y; int stuck = 0; float len = st[3] - st[1];
      for (int fr = 0; fr < (int)((len + 4) / 2.5f / Game.DT); fr++) {
        cub.inp.x = 0; cub.inp.z = dz; cub.inp.sprint = false; cub.inp.lookYaw = cub.yaw; cub.inp.face = cub.yaw; g.Step(Game.DT); g.ev.Clear();
        float zin = lowA ? (cub.pos.z - st[1]) / len : (st[3] - cub.pos.z) / len; if (zin > 0.05f && zin < 0.95f) { maxJump = MathF.Max(maxJump, cub.pos.y - prevY); float hv = MathX.Hyp2(cub.vel.x, cub.vel.z); minV = MathF.Min(minV, hv); if (hv < 0.5f) stuck++; }
        prevY = cub.pos.y;
        if (Environment.GetEnvironmentVariable("DBG") == "2" && (fr % 20 == 0 || (d.id == "vault" && cub.pos.y > 3))) Console.WriteLine("   cub " + cub.pos + " v " + cub.vel + " g " + cub.ground + " climb " + cub.climbing);
      }
      Ok(cub.pos.y > top - 0.4f && stuck < 3 && maxJump < 0.12f, "đi bộ lên cầu thang: tới " + cub.pos.y.ToString("F2") + "/" + top.ToString("F2") + " m, bước nhảy lớn nhất " + maxJump.ToString("F3") + " m, tốc thấp nhất " + minV.ToString("F2") + ", khựng " + stuck + " khung");
    }
    // bản 39: đi vào tường không tự trèo; bấm Nhảy mới trèo
    {
      var b = w.boxes.Where(x => x.max.y - x.min.y > 4 && x.max.x - x.min.x > 3 && x.max.z - x.min.z > 0.1f && x.min.y < 0.1f).OrderBy(x => V3.Dist(x.Center, w.markers.monkey[0])).First();
      float zw = b.min.z - cub.r - 0.6f; cub.pos = new V3((b.min.x + b.max.x) / 2, b.min.y + 0.02f, zw); cub.vel = V3.Zero; cub.yaw = 0; cub.climbing = false; cub.climbCd = 0; cub.ground = true;
      for (int fr = 0; fr < 90; fr++) { cub.inp.x = 0; cub.inp.z = 1; cub.inp.jump = false; cub.inp.lookYaw = 0; cub.inp.face = 0; g.Step(Game.DT); g.ev.Clear(); }
      bool climbed = cub.climbing || cub.pos.y > b.min.y + 0.6f;
      Ok(!climbed, "đi vào tường 1,5 giây: không tự trèo (y " + (cub.pos.y - b.min.y).ToString("F2") + ")");
      cub.inp.jump = true; g.Step(Game.DT); g.ev.Clear(); for (int fr = 0; fr < 30; fr++) { cub.inp.x = 0; cub.inp.z = 1; g.Step(Game.DT); g.ev.Clear(); }
      Ok(cub.climbing || cub.pos.y > b.min.y + 1.0f, "bấm Nhảy hướng vào tường: trèo lên (y " + (cub.pos.y - b.min.y).ToString("F2") + ")");
    }
  }
  Console.WriteLine(bad == 0 ? "TẤT CẢ ĐẠT" : bad + " LỖI");
}}
