using System; using System.Linq; using System.Reflection; using TDM.Core;
class P { static int bad = 0; static void Ok(bool c, string m) { Console.WriteLine((c ? "OK   " : "LỖI ") + m); if (!c) bad++; }
static void Main(){
  var w = Game.SetupWorld(MapData.Build(MapData.Default)); Rng.Seed(7);
  var g = new Game(w, new GameOpts{ mode="song", diff="vua", role="monster", players=6, allBots=false });
  var m = g.chars.First(c => c.isPlayer); Ok(m.monster, "người chơi là quái");
  while (g.releaseT > 0) { g.Step(Game.DT); g.ev.Clear(); }
  // ---- 1. phá tủ bằng đòn chém thật
  var cub = g.chars.First(c => !c.monster); var L = g.lockers[0];
  var f = Game.LockerFront(L, 0.75f); cub.pos = new V3(f.x, L.p.y + 0.05f, f.z); cub.vel = V3.Zero; cub.ground = true; cub.bot = false;
  typeof(Game).GetMethod("TryHide", BindingFlags.NonPublic|BindingFlags.Instance).Invoke(g, new object[]{ cub });
  Ok(cub.hideIn == 0, "khỉ vào tủ 0 (hideIn=" + cub.hideIn + ")");
  var mf = Game.LockerFront(L, 1.7f); int hits = 0, broke = 0; bool sawWarn = false;
  for (int fr = 0; fr < 60 * 6 && !L.Broken; fr++) {
    m.pos = new V3(mf.x, L.p.y + 0.05f, mf.z); m.vel = V3.Zero; m.yaw = MathF.Atan2(L.p.x - mf.x, L.p.z - mf.z); m.inp.face = m.yaw; m.inp.lookYaw = m.yaw;
    if (fr % 40 == 0) m.inp.slash = true; cub.inp.use = false;
    g.Step(Game.DT);
    foreach (var e in g.ev) { if (e.type == "lockhit") { hits++; if (e.s == 0) broke++; } if (e.type == "banner" && e.text != null && e.text.Contains("ĐẬP TỦ")) sawWarn = true; }
    g.ev.Clear();
  }
  Ok(L.Broken, "tủ vỡ sau " + hits + " đòn (máu " + L.hp + ")"); Ok(hits == Tuning.LockerHp && broke == 1, "đủ 3 sự kiện lockhit, 1 lần vỡ");
  Ok(cub.hideIn < 0, "khỉ bị hất ra khỏi tủ vỡ"); Ok(g.NearLocker(cub, 5, true) != 0, "tủ vỡ không trốn vào được");
  for (int fr = 0; fr < (int)(60 * (Tuning.LockerFix + 1)); fr++) { g.Step(Game.DT); g.ev.Clear(); if (g.over) break; }
  Ok(g.over || !L.Broken, "tủ được dựng lại sau " + Tuning.LockerFix + " giây");
  // ---- 2. cầm cánh tay: chuột trái (slash) không ném, nhấn nhanh (toss) mới ném
  var g2 = new Game(w, new GameOpts{ mode="song", diff="vua", role="monster", players=6, allBots=false });
  var m2 = g2.chars.First(c => c.isPlayer); while (g2.releaseT > 0) { g2.Step(Game.DT); g2.ev.Clear(); }
  var b = new Body { id = g2.bodyNext++, kind = 1, cub = 1, p = m2.pos + new V3(0, 1, 0), by = m2.id }; g2.bodies.Add(b); m2.limb = b.id + 1;
  for (int fr = 0; fr < 120; fr++) { m2.inp.slash = true; m2.inp.hold = fr > 30; g2.Step(Game.DT); g2.ev.Clear(); }
  Ok(m2.limb == b.id + 1, "giữ / chuột trái 2 giây: vẫn cầm tay, không ném");
  m2.attackCd = 0; m2.inp.toss = true; g2.Step(Game.DT); g2.ev.Clear();
  Ok(m2.limb == 0 && b.by < 0, "nhấn nhanh: ném đi");
  float sp = MathF.Sqrt(b.v.x*b.v.x + b.v.z*b.v.z); Ok(sp > 3, "tay bay đi với tốc " + sp.ToString("F1"));
  // ---- 3. sức: chạy liên tục 10 giây vẫn còn sức (tốn 22/3,5 mỗi giây)
  var g3 = new Game(w, new GameOpts{ mode="song", diff="vua", role="monkey", players=6, allBots=false });
  var p3 = g3.chars.First(c => c.isPlayer); float s0 = p3.stamina; int frames = 0;
  for (; frames < 600; frames++) { p3.inp.x = 0; p3.inp.z = 1; p3.inp.sprint = true; p3.inp.lookYaw = p3.yaw; g3.Step(Game.DT); g3.ev.Clear(); if (!p3.alive) break; }
  Ok(p3.stamina > 20, "chạy 10 giây còn " + p3.stamina.ToString("F0") + " sức (trước bản 34 hết sau ~4,5 giây)");
  Console.WriteLine(bad == 0 ? "TẤT CẢ ĐẠT" : bad + " LỖI");
}}
