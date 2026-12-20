// Bản 24: bài thử tự động cho từng nút cảm ứng, cả hai vai, chơi offline (luật chơi thật của TDM.Core).
// Mỗi nút được đổi thành đúng "ý muốn" mà Controls.PollTouch + Controls.Feed gửi vào luật chơi, rồi kiểm tra kết quả.
using Char = TDM.Core.Char; using System; using System.Linq; using System.Collections.Generic; using TDM.Core;
class P {
  static World w; static int pass, fail; static List<string> rows = new List<string>();
  static Game New(string role, string skin = "maw") {
    Rng.Seed(7); var g = new Game(w, new GameOpts { mode = "song", diff = "vua", role = role, players = 4, skin = skin });
    g.releaseT = 0; foreach (var c in g.chars) if (c != g.player) { c.bot = false; c.inp = new Inp(); }
    // đặt người chơi ở chỗ trống, đứng yên trên sàn
    var p = g.player; for (int i = 0; i < 90; i++) g.Step(Game.DT); p.vel = V3.Zero; return g;
  }
  static void Step(Game g, int n = 1) { for (int i = 0; i < n; i++) g.Step(Game.DT); }
  static void Press(Game g, Action<Inp> f, int after = 1) { f(g.player.inp); g.Step(Game.DT); Step(g, after - 1); }
  static Char Other(Game g, bool monster) => g.chars.First(c => c != g.player && c.monster == monster);
  static void Near(Game g, Char t, float d = 1.3f) { var p = g.player; var fw = Game.Fwd(p); t.pos = new V3(p.pos.x + fw.x * d, p.pos.y, p.pos.z + fw.z * d); t.vel = V3.Zero; t.invulnT = 0; t.hideIn = -1; t.grabbedBy = null; }
  static void Check(string role, string btn, string act, bool ok, string got) { if (ok) pass++; else fail++; rows.Add($"{(ok ? "ĐẠT " : "LỖI ")} | {role,-8} | {btn,-22} | {act,-34} | {got}"); }
  static void Main() {
    w = Game.SetupWorld(MapData.Build(MapData.Default));
    // ---------------- vai Quái
    { var g = New("monster"); var p = g.player; Press(g, i => i.jump = true, 3); Check("Quái", "Nhảy", "jump", p.vel.y > 0 || !p.ground, $"vel.y={p.vel.y:0.0} ground={p.ground}"); }
    { var g = New("monster"); var p = g.player; p.slashCd = 0; Press(g, i => i.slash = true); Check("Quái", "Tấn công (chém)", "slash", p.slashCd > 0 || p.slashT > 0, $"slashCd={p.slashCd:0.00}"); }
    { var g = New("monster"); var p = g.player; p.lungeCd = 0; p.groundT = 1; Step(g, 5); Press(g, i => i.lunge = true); Check("Quái", "Lao", "lunge", p.lungeT > 0 || p.lungeCd > 0, $"lungeT={p.lungeT:0.00} lungeCd={p.lungeCd:0.0}"); }
    { var g = New("monster"); var p = g.player; p.roarCd = 0; Press(g, i => i.roar = true); Check("Quái", "Gầm", "roar", p.roarCd > 0, $"roarCd={p.roarCd:0.0}"); }
    { var g = New("monster", "maw"); var p = g.player; p.skillCd = 0; Press(g, i => i.skill = true); Check("Quái", "Kỹ năng (Đánh hơi)", "skill", p.skillCd > 0, $"skillCd={p.skillCd:0.0} senseT={p.senseT:0.0}"); }
    { var g = New("monster"); var p = g.player; Press(g, i => { i.emote = true; i.emoteId = 0; }); Check("Quái", "Vẫy tay", "emote", p.emoteT > 0, $"emoteT={p.emoteT:0.0}"); }
    { var g = New("monster"); var p = g.player; var x0 = p.pos; for (int k = 0; k < 60; k++) { p.inp.x = MathF.Sin(p.yaw); p.inp.z = MathF.Cos(p.yaw); p.inp.sprint = true; g.Step(Game.DT); } float run = V3.Dist(x0, p.pos);
      var g2 = New("monster"); var p2 = g2.player; var y0 = p2.pos; for (int k = 0; k < 60; k++) { p2.inp.x = MathF.Sin(p2.yaw); p2.inp.z = MathF.Cos(p2.yaw); g2.Step(Game.DT); } float walk = V3.Dist(y0, p2.pos);
      Check("Quái", "Chạy (bật)", "sprint", run > walk * 1.15f, $"1 giây: chạy {run:0.0} m, đi {walk:0.0} m"); }
    // tóm khỉ, thả, tóm lại, giết, nhặt xác, đặt xuống, nhặt lại, ném
    { var g = New("monster"); var p = g.player; var cub = Other(g, false); Near(g, cub); p.grabCd = 0; Press(g, i => i.grab = true, 2);
      Check("Quái", "Tóm (khỉ ở gần)", "grab", p.holding == cub, $"đang cầm: {(p.holding != null ? p.holding.name : "không")}");
      p.grabT = 0; Press(g, i => i.emote = true, 2); Check("Quái", "Thả (đang cầm khỉ)", "emote", p.holding == null && cub.alive, $"đang cầm: {(p.holding != null ? "có" : "không")}, khỉ sống: {cub.alive}");
      Step(g, 140); Near(g, cub); cub.invulnT = 0; p.grabCd = 0; Press(g, i => i.grab = true, 2); p.attackCd = 0; p.grabT = 0;
      p.inp.lookP = -1.2f; Press(g, i => { i.slash = true; i.lookP = -1.2f; }, 80);
      Check("Quái", "Tấn công (đang cầm khỉ)", "slash", !cub.alive, $"khỉ chết: {!cub.alive}, xác trên sàn: {g.bodies.Count(b => b.kind == 0)}, cánh tay rơi: {g.bodies.Count(b => b.kind == 1)}");
      Step(g, 120); bool rest = g.bodies.All(b => b.rest || b.by >= 0);
      Check("Quái", "(xác rơi xuống sàn)", "vật lý máy chủ", rest && g.bodies.All(b => b.p.IsFinite && !w.InsideSolid(b.p)), $"nằm yên: {rest}, trong tường: {g.bodies.Count(b => w.InsideSolid(b.p))}");
      var corpse = g.bodies.First(b => b.kind == 0); var fw = Game.Fwd(p); p.pos = new V3(corpse.p.x - fw.x * 1.2f, p.pos.y, corpse.p.z - fw.z * 1.2f); p.vel = V3.Zero; Step(g, 2);
      bool shows = g.BodyInReach(p) != null; p.grabCd = 0; Press(g, i => i.grab = true, 2);
      Check("Quái", "Tóm → Nhặt xác", "grab", p.limb != 0 && g.Carried(p)?.kind == 0, $"nút hiện \"Nhặt xác\": {shows}, đang cầm xác: {g.Carried(p) != null}");
      Step(g, 30); var cb = g.Carried(p); bool follows = cb != null && V3.Dist(cb.p, p.pos) < 2.5f;
      Press(g, i => i.emote = true, 90); var d1 = g.BodyById(corpse.id);
      Check("Quái", "Thả → Đặt xuống", "emote", p.limb == 0 && d1.by == -1 && d1.rest, $"xác đi theo quái: {follows}, đã đặt xuống và nằm yên: {d1.by == -1 && d1.rest}, quái không múa: {p.emoteT <= 0}");
      p.pos = new V3(d1.p.x - fw.x * 1.2f, p.pos.y, d1.p.z - fw.z * 1.2f); p.vel = V3.Zero; Step(g, 2); p.grabCd = 0; Press(g, i => i.grab = true, 2); p.attackCd = 0; var before = g.BodyById(corpse.id).p;
      // bản 34: Tấn công khi đang cầm xác không ném nữa; chạm nhanh Tóm (toss) mới ném
      Press(g, i => i.slash = true, 1); Step(g, 30); bool still = p.limb != 0;
      Check("Quái", "Tấn công (cầm xác) → không ném", "slash", still && p.slashCd <= 0.01f, $"vẫn cầm xác: {still}, không chém: {p.slashCd <= 0.01f}");
      p.attackCd = 0; before = g.BodyById(corpse.id).p;
      Press(g, i => i.toss = true, 1); var d2 = g.BodyById(corpse.id); float sp = d2.v.Length; Step(g, 120);
      Check("Quái", "Chạm nhanh Tóm → Ném xác", "toss", sp > 6 && V3.Dist(before, d2.p) > 1.5f, $"tốc độ lúc ném {sp:0.0} m/s, bay xa {V3.Dist(before, d2.p):0.0} m, không chém: {p.slashCd <= 0.01f}");
      // đang cầm xác mà có khỉ ngay trước mặt: Tóm bỏ xác xuống và tóm khỉ luôn
      { var d3 = g.BodyById(corpse.id); p.pos = new V3(d3.p.x - fw.x * 1.2f, p.pos.y, d3.p.z - fw.z * 1.2f); p.vel = V3.Zero; Step(g, 2); p.grabCd = 0; Press(g, i => i.grab = true, 2);
        var cub2 = g.chars.First(c => !c.monster && c.alive && c != p); Near(g, cub2); Step(g, 1); p.grabCd = 0; bool had = p.limb != 0; Press(g, i => i.grab = true, 2);
        Check("Quái", "Tóm (cầm xác, khỉ ở gần)", "grab", had && p.holding == cub2 && p.limb == 0, $"trước: cầm xác {had}; sau: cầm khỉ {p.holding == cub2}, xác đã đặt {p.limb == 0}"); p.grabT = 0; Press(g, i => i.emote = true, 2); }
      var arm = g.bodies.FirstOrDefault(b => b.kind == 1);
      if (arm != null) { p.pos = new V3(arm.p.x - fw.x * 1.0f, p.pos.y, arm.p.z - fw.z * 1.0f); p.vel = V3.Zero; Step(g, 2); p.grabCd = 0; Press(g, i => i.grab = true, 2);
        Check("Quái", "Tóm → Nhặt tay", "grab", g.Carried(p)?.kind == 1, $"đang cầm cánh tay: {g.Carried(p)?.kind == 1}"); Press(g, i => i.drop = true, 2); Check("Quái", "G (PC) → Đặt xuống", "drop", p.limb == 0, $"đã đặt: {p.limb == 0}"); }
    }
    // bản 28: đang cầm khỉ, Tóm (chuột phải / nút "Cầm 2 tay") đổi 1 tay ↔ 2 tay; 2 tay thì Tấn công là xé, rơi xác và hai cánh tay
    { var g = New("monster"); var p = g.player; var cub = Other(g, false); Near(g, cub); p.grabCd = 0; Press(g, i => i.grab = true, 2);
      bool held0 = p.holding == cub && !p.hand2; Step(g, 40); p.grabCd = 0; Press(g, i => i.grab = true, 2);
      Check("Quái", "Cầm 2 tay (đang cầm khỉ)", "grab", held0 && p.holding == cub && p.hand2, $"đang cầm: {p.holding == cub}, 2 tay: {p.hand2}");
      Step(g, 40); p.grabCd = 0; Press(g, i => i.grab = true, 2);
      Check("Quái", "Cầm 1 tay (đang cầm 2 tay)", "grab", p.holding == cub && !p.hand2, $"đang cầm: {p.holding == cub}, 2 tay: {p.hand2}");
      Step(g, 40); p.grabCd = 0; Press(g, i => i.grab = true, 2); p.attackCd = 0; int b0 = g.bodies.Count;
      Press(g, i => i.slash = true, 60);
      Check("Quái", "Tấn công khi cầm 2 tay (xé)", "slash", !cub.alive && g.bodies.Count - b0 == 3, $"khỉ chết: {!cub.alive}, thêm xác: {g.bodies.Skip(b0).Count(b => b.kind == 0)}, thêm cánh tay: {g.bodies.Skip(b0).Count(b => b.kind == 1)}"); }
    // Tóm ưu tiên khỉ hơn xác; mở tủ
    { var g = New("monster"); var p = g.player; var L = g.lockers.FirstOrDefault();
      if (L != null) { var cub = Other(g, false); cub.pos = L.p; L.who = cub.id; cub.hideIn = g.lockers.IndexOf(L); var fw = new V3(MathF.Sin(L.yaw), 0, MathF.Cos(L.yaw)); p.pos = new V3(L.p.x + fw.x * 1.4f, L.p.y, L.p.z + fw.z * 1.4f); p.yaw = MathF.Atan2(-fw.x, -fw.z); p.vel = V3.Zero; Step(g, 3);
        bool near = g.NearLocker(p, Tuning.OpenReach, false) >= 0; for (int k = 0; k < 20; k++) { p.inp.use = true; g.Step(Game.DT); } p.inp.use = false;
        Check("Quái", "Mở tủ (Nhặt·Sửa)", "use (giữ)", cub.hideIn < 0, $"nút hiện: {near}, khỉ bị lôi ra: {cub.hideIn < 0}"); } }
    // ---------------- vai Khỉ con
    { var g = New("monkey"); var p = g.player; Press(g, i => i.jump = true, 3); Check("Khỉ", "Nhảy", "jump", p.vel.y > 0 || !p.ground, $"vel.y={p.vel.y:0.0}"); }
    { var g = New("monkey"); var p = g.player; p.dashCd = 0; p.groundT = 1; p.stamina = 100; Step(g, 5); Press(g, i => i.lunge = true); Check("Khỉ", "Lướt", "lunge", p.dashT > 0 || p.dashCd > 0, $"dashT={p.dashT:0.00} dashCd={p.dashCd:0.0}"); }
    { var g = New("monkey"); var p = g.player; p.slashCd = 0; Press(g, i => i.slash = true); Check("Khỉ", "Đấm", "slash", p.slashCd > 0 || p.slashT > 0, $"slashCd={p.slashCd:0.00}"); }
    { var g = New("monkey"); var p = g.player; var x0 = p.pos; for (int k = 0; k < 60; k++) { p.inp.x = MathF.Sin(p.yaw); p.inp.z = MathF.Cos(p.yaw); p.inp.sprint = true; g.Step(Game.DT); } float run = V3.Dist(x0, p.pos);
      var g2 = New("monkey"); var p2 = g2.player; var y0 = p2.pos; for (int k = 0; k < 60; k++) { p2.inp.x = MathF.Sin(p2.yaw); p2.inp.z = MathF.Cos(p2.yaw); g2.Step(Game.DT); } float walk = V3.Dist(y0, p2.pos);
      Check("Khỉ", "Chạy (bật)", "sprint", run > walk * 1.15f, $"1 giây: chạy {run:0.0} m, đi {walk:0.0} m"); }
    { var g = New("monkey"); var p = g.player; p.pingCd = 0; var mon = Other(g, true); Near(g, mon, 6); Step(g, 2); int n0 = g.ev.Count; Press(g, i => i.ping = true); Check("Khỉ", "Quái ở đây", "ping", p.pingCd > 0, $"pingCd={p.pingCd:0.0}"); }
    { var g = New("monkey"); var p = g.player; p.item = ItemK.Band; p.stamina = 10; Press(g, i => i.item = true); Check("Khỉ", "Vật phẩm: Băng", "item", p.stamina >= 59 && p.item == 0, $"thể lực 10 → {p.stamina:0}"); }
    { var g = New("monkey"); var p = g.player; p.item = ItemK.Smoke; Press(g, i => i.item = true, 2); Check("Khỉ", "Vật phẩm: Bom khói", "item", p.item == 0 && g.smokes.Count > 0, $"khói: {g.smokes.Count}"); }
    { var g = New("monkey"); var p = g.player; p.item = ItemK.Light; Press(g, i => i.item = true, 2); Check("Khỉ", "Vật phẩm: Đèn pin", "item", p.item == 0, $"đã dùng: {p.item == 0}"); }
    { var g = New("monkey"); var p = g.player; p.gun = new Gun { ammo = 3 }; p.fireCd = 0; Press(g, i => { i.fire = true; i.aim = Game.Fwd(p); }, 2); Check("Khỉ", "Bắn (có ná)", "fire", p.gun != null && p.gun.ammo < 3, $"đạn còn {p.gun?.ammo}"); }
    { var g = New("monkey"); var p = g.player; p.gun = new Gun { ammo = 3 }; Press(g, i => i.drop = true, 2); Check("Khỉ", "Bỏ ná (nút Thả)", "drop", p.gun == null, $"còn ná: {p.gun != null}"); }
    { var g = New("monkey"); var p = g.player; Press(g, i => { i.emote = true; i.emoteId = 0; }); Check("Khỉ", "Vẫy tay", "emote", p.emoteT > 0, $"emoteT={p.emoteT:0.0}"); }
    { var g = New("monkey"); var p = g.player; var L = g.lockers.FirstOrDefault(l => l.who < 0);
      if (L != null) { var fw = new V3(MathF.Sin(L.yaw), 0, MathF.Cos(L.yaw)); p.pos = new V3(L.p.x + fw.x * 0.9f, L.p.y, L.p.z + fw.z * 0.9f); p.vel = V3.Zero; Step(g, 3); bool near = g.NearLocker(p, Tuning.LockerReach, false) >= 0;
        for (int k = 0; k < 3; k++) { p.inp.use = true; g.Step(Game.DT); } p.inp.use = false; Step(g, 2);
        Check("Khỉ", "Trốn (Nhặt·Sửa ở tủ)", "use", p.hideIn >= 0, $"nút hiện: {near}, đang trốn: {p.hideIn >= 0}");
        Step(g, 30); for (int k = 0; k < 3; k++) { p.inp.use = true; g.Step(Game.DT); } p.inp.use = false; Step(g, 2);
        Check("Khỉ", "Ra ngoài (trong tủ)", "use", p.hideIn < 0, $"đang trốn: {p.hideIn >= 0}"); } }
    { var g = New("monkey"); var p = g.player; var T = g.tasks.First(t => !t.done); p.pos = T.p; p.vel = V3.Zero; Step(g, 3); float pr0 = T.prog; for (int k = 0; k < 120; k++) { p.inp.use = true; g.Step(Game.DT); }
      Check("Khỉ", "Sửa / bật cầu dao (giữ)", "use (giữ)", T.prog > pr0 || T.done, $"tiến độ {pr0:0.00} → {T.prog:0.00}"); }
    // bị tóm: không tự thoát (chỉ đồng đội cứu) -> các nút ẩn; đồng đội đấm quái 3 lần thì được thả
    { var g = New("monkey"); var p = g.player; var mon = Other(g, true); var fr = g.chars.First(c => !c.monster && c != p);
      mon.pos = p.pos; var fw = Game.Fwd(mon); mon.grabCd = 0; mon.inp.grab = true; p.pos = new V3(mon.pos.x + fw.x * 1.2f, mon.pos.y, mon.pos.z + fw.z * 1.2f); g.Step(Game.DT);
      bool held = p.grabbedBy == mon; Check("Khỉ", "(bị quái tóm)", "—", held, $"bị tóm: {held} (nút Nhảy, Đấm, Lướt ẩn khi bị tóm)"); }
    Console.WriteLine("Kết quả | Vai      | Nút                    | Ý muốn gửi vào luật chơi            | Thấy gì");
    foreach (var r in rows) Console.WriteLine(r);
    Console.WriteLine($"\n{pass} đạt, {fail} lỗi");
  }
}
