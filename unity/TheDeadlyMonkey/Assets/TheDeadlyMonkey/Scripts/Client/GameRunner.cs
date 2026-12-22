// Vòng lặp chính của bản Unity: mở game, màn chờ có khỉ đứng trong hành lang, sảnh, ván chơi một mình.
// Luật chơi chạy trong TDM.Core (C# thuần, dùng chung với máy chủ); tệp này chỉ vẽ, phát tiếng và đọc phím.
using System.Collections;
using System.Collections.Generic;
using TDM.Core;
using TDM.Rig;
using UnityEngine;
using V3 = TDM.Core.V3;
using Char = TDM.Core.Char;

namespace TDM.Client
{
    public partial class GameRunner : MonoBehaviour
    {
        public enum St { Boot, Menu, Reveal, Play, Pause, End }
        public St state = St.Boot;
        public Ui ui; public CamRig cam; public Camera camera;
        public Game G; public bool demo;
        public MapSource src; public World world; LevelView level; PropsView props; Gore gore; readonly BodiesView bodiesV = new BodiesView();
        string mapNow; // bản 36: mã map đang dựng (chỉ giữ một map trong bộ nhớ)
        readonly Dictionary<int, CharView> views = new Dictionary<int, CharView>();
        readonly DrawCtx ctx = new DrawCtx();
        Transform charRoot;
        float acc, time, revealT, fpsAvg = 60, fpsT, ftWorst, slowT; int fpsShown = -1, worstShown = -1; bool showFps => Prefs.showFps;
        string role0 = "monkey", monName;
        public bool onlineAvailable => true;
        // chơi online: máy chủ chạy luật chơi, máy này chỉ gửi phím và vẽ lại ảnh chụp máy chủ gửi về
        public bool online; RemoteGame RG; float sendT, saveT; string saveSig; bool netWired;

        // ---------------- mở game
        void Awake()
        {
            ShotArgs(); // bản 37: -tdmshots <thư mục> [-tdmmobile]: tự chụp từng màn rồi thoát (để kiểm tra giao diện)
            Platform.Init();
            Prefs.Fix(); I18n.Set(Prefs.lang);
            camera = Camera.main;
            if (!camera) { var cg = new GameObject("Main Camera"); cg.tag = "MainCamera"; camera = cg.AddComponent<Camera>(); }
            camera.clearFlags = CameraClearFlags.SolidColor; camera.backgroundColor = Cv.Hex(0xd6c98e);
            camera.nearClipPlane = 0.08f; camera.farClipPlane = 92; camera.fieldOfView = 70;
            cam = new CamRig(camera);
            if (!camera.GetComponent<LookFx>()) camera.gameObject.AddComponent<LookFx>(); // bản 14: ánh đèn trần + hậu kỳ theo mức hình
            AudioMgr.Create(); ApplyAudio(); ApplyQuality(); ApplyFull();
            charRoot = new GameObject("chars").transform;
            ui = new Ui(this); LoadLocal(); ui.Build(); ui.Show("load");
            Net.LoadUrl(); Net.dev = CrashReport.DevHash();
        }
        IEnumerator Start()
        {
            // bản 43: ảnh chờ riêng ngay khung đầu (ảnh ghép 3 map + logo + thanh tiến độ thật); ảnh và mô hình đọc song song
            BootSplash.Show(); yield return null;
            float t0 = Time.realtimeSinceStartup;
            yield return UiArt.LoadAll(k => BootSplash.Set(k * 0.3f, L2("Đang nạp hình ảnh…", "Loading images…")));
            ui.Build(); ui.Show("load");
            BootSplash.Set(0.3f, L2("Đang nạp mô hình…", "Loading models…")); yield return null;
            yield return ModelLib.LoadAll(k => BootSplash.Set(0.3f + k * 0.6f, L2("Đang nạp mô hình…", "Loading models…")));
            BootSplash.Set(0.92f, L2("Đang dựng bản đồ…", "Building the map…")); yield return null; yield return null;
            gore = new Gore { onSfx = (n, p) => Sfx.Play(n, p) };
            UseMap(MapData.Default); // bản 43: màn chính đứng ở map Noel (chế độ chính), vào ván Sống sót không phải dựng lại
            EnterMenu();
            Debug.Log("Mở game xong sau " + (Time.realtimeSinceStartup - t0).ToString("0.0") + " s");
            // bản 15: mở game xong là tới màn đăng nhập / đăng ký / khách, rồi đồng ý điều khoản, rồi vào menu
            CrashReport.Init(); ui.gateToHub = false; OpenOnline();
            StartCoroutine(BootSplash.Hide());
            if (shotDir != null) StartCoroutine(ShotTour());
        }

        // ---------------- nút trên giao diện gọi vào đây
        public void OpenOnline()
        {
            if (!netWired)
            {
                netWired = true; ui.WireNet();
                Net.onVoice = Voice.OnBin; Voice.IsMuted = id => ui.mutes.Contains(id);
            }
            if (!Net.want) Net.Connect();
            if (ui.room != null) ui.ShowRoom(); else if (Net.LoggedIn) ui.OpenHub(); else ui.OpenAcct();
        }
        // ---------------- dữ liệu lưu: chỉ giữ trong bộ nhớ, có tài khoản thì máy chủ giữ hộ
        public JObj SaveJ()
        {
            var mu = new List<object>(); foreach (var m in ui.mutes) mu.Add((double)m);
            return new JObj { ["fur"] = Prefs.fur, ["skin"] = Prefs.skin, ["weap"] = Prefs.weap, ["fx"] = Prefs.fx, ["hat"] = Prefs.hat, ["scarf"] = Prefs.scarf, ["acc"] = Prefs.acc, ["sling"] = Prefs.sling, ["vol"] = (double)Prefs.vol, ["mus"] = (double)Prefs.mus, ["sens"] = (double)Prefs.sens, ["inv"] = Prefs.inv, ["qual"] = (double)Prefs.qual, ["fps"] = (double)Prefs.fps, ["fp"] = Prefs.fp, ["lang"] = Prefs.lang, ["mutes"] = mu, ["vib"] = Prefs.vib, ["tut"] = Prefs.tut, ["aim"] = Prefs.aim, ["gore2"] = Prefs.lowGore, ["tsens"] = (double)Prefs.tsens, ["hud"] = (double)Prefs.hud, ["lay"] = Prefs.lay, ["sfps"] = Prefs.showFps };
        }
        public void ApplySave(JObj sv)
        {
            var d = Proto.CleanSave(sv);
            Prefs.fur = d.fur; Prefs.skin = d.skin; Prefs.weap = d.weap; Prefs.fx = d.fx; Prefs.hat = d.hat; Prefs.scarf = d.scarf; Prefs.acc = d.acc; Prefs.sling = d.sling;
            Prefs.vol = (float)d.vol; Prefs.mus = (float)d.mus; Prefs.sens = (float)d.sens; Prefs.inv = d.inv; Prefs.qual = d.qual; Prefs.fps = d.fps; Prefs.fp = d.fp;
            // máy chủ chưa có vị trí nút (tài khoản mới, khách) mà máy này đã chỉnh: giữ bản trên máy rồi gửi lên
            string lay = d.lay.Length == 0 && Prefs.lay.Length > 0 ? Prefs.lay : d.lay;
            Prefs.vib = d.vib; Prefs.aim = d.aim; Prefs.lowGore = d.gore; Prefs.tut = d.tut; Prefs.tsens = (float)d.tsens; Prefs.hud = (float)d.hud; Prefs.lay = lay; Prefs.showFps = d.sfps; ui?.ApplyLayout();
            ui.mutes.Clear(); foreach (var m in d.mutes) ui.mutes.Add(m);
            Prefs.Fix(); ApplyAudio(); ApplyQuality();
            saveSig = Json.Write(SaveJ());
            if (d.lang != Prefs.lang) SetLang(d.lang);
            saveSig = Json.Write(SaveJ());
            if (lay != d.lay) saveSig = "";
            if (state == St.Menu) BuildShow();
        }
        public void PushSaveSoon() { saveT = Mathf.Min(saveT, 0.3f); }
        void SyncSave(float dt)
        {
            saveT -= dt; if (saveT > 0) return; saveT = 1.5f;
            var sig = Json.Write(SaveJ()); if (sig == saveSig) return;
            saveSig = sig; SaveLocal(sig);
            if (Net.LoggedIn && Net.ready) Net.Req("save", new JObj { ["save"] = SaveJ() }, null);
        }
        // bản 35: cài đặt (vị trí / cỡ nút, máu me, âm lượng...) lưu cả trên máy để thoát game vào lại không mất, kể cả khi chơi offline.
        // Có tài khoản thì máy chủ vẫn giữ bản chính; bản trên máy chỉ để nạp lúc mở game.
        const string LOCAL_KEY = "tdm_save";
        static void SaveLocal(string json) { PlayerPrefs.SetString(LOCAL_KEY, json); PlayerPrefs.Save(); }
        void LoadLocal()
        {
            var js = PlayerPrefs.GetString(LOCAL_KEY, ""); if (js.Length == 0) return;
            try { if (Json.Parse(js) is JObj o) { if (o.GetValueOrDefault("lang") is string lg && (lg == "vi" || lg == "en")) { Prefs.lang = lg; I18n.Set(lg); } ApplySave(o); } } catch { }
        }
        public void Quit() { Application.Quit(); }
        public void ApplyAudio() { if (AudioMgr.I) { AudioMgr.I.SetVol(Prefs.vol); AudioMgr.I.SetMusic(Prefs.mus); } }
        public void ApplyQuality() { Platform.ApplyQuality(Prefs.qual, camera, Prefs.fps); }
        static string QualName(int q) => q <= 0 ? UiKit.L("Thấp", "Low") : q == 1 ? UiKit.L("Vừa", "Medium") : q == 2 ? UiKit.L("Cao", "High") : UiKit.L("Rất cao", "Ultra");
        // bản 24: điện thoại ở mức hình "tự chọn" mà trong ván khung hình tụt dưới 80% mục tiêu suốt 6 giây thì tự hạ một mức (không lưu, chỉ trong lần chơi này)
        void AutoQualityDrop(float dt)
        {
            if (!Platform.Mobile || Prefs.qual >= 0 || state != St.Play || Platform.CurQ <= 0) { slowT = 0; return; }
            int target = Application.targetFrameRate > 0 ? Application.targetFrameRate : 60;
            slowT = fpsAvg < target * 0.8f ? slowT + dt : Mathf.Max(0, slowT - dt * 2);
            if (slowT < 6) return;
            slowT = 0; Platform.AutoDrop++; ApplyQuality();
            ui.Toast(UiKit.L("Máy đang hơi nặng: đã tự hạ mức hình xuống ", "Your device is struggling: graphics lowered to ") + QualName(Platform.CurQ));
        }
        public void ApplyFull()
        {
            if (Application.isEditor || Platform.Mobile) return; // điện thoại luôn toàn màn hình
            if (Prefs.full) { Screen.fullScreenMode = FullScreenMode.FullScreenWindow; Screen.fullScreen = true; }
            else { Screen.fullScreenMode = FullScreenMode.Windowed; Screen.fullScreen = false; }
        }
        public void SetLang(string l)
        {
            Prefs.lang = l == "en" ? "en" : "vi"; I18n.Set(Prefs.lang);
            string cur = ui.cur; ui.Build(); ui.Show(cur ?? "menu");
        }
        public void Resume() { if (state != St.Pause) return; state = St.Play; ui.Show("hud"); Controls.Lock(true); }
        public void PauseGame() => Pause(); // nút tạm dừng trên điện thoại
        void Pause()
        {
            if (state != St.Play) return;
            state = St.Pause; ui.from = "pause"; ui.Show("pause"); Controls.Lock(false); Controls.ClearPend();
        }
        public void ToMenu() { Controls.Lock(false); if (online || ui.room != null) { online = false; ui.LeaveRoomNow(); Voice.StopAll(); } EnterMenu(); show.focus = "menu"; ui.Show("menu"); }
        public void PlayAgain() { if (online) { BackToRoom(); return; } ToMenu(); }
        // hết ván online: về lại phòng chờ (máy chủ giữ phòng, có thể bỏ phiếu ván mới)
        public void BackToRoom()
        {
            Controls.Lock(false); online = false; ui.CloseChat(); EnterMenu(); show.focus = "menu";
            if (ui.room != null) ui.ShowRoom(); else if (Net.LoggedIn) ui.OpenHub(); else ui.Show("menu");
        }
        public void SetFocus(string f) { show.focus = f; }
        public void RefreshShow() { BuildShow(); }

        // ---------------- bản 15: ánh sáng theo sự kiện trong ván (mất điện, sương dày) và hình bẫy kẹp
        string lookNow = ""; readonly List<GameObject> trapViews = new List<GameObject>();
        void TickV15(float dt)
        {
            string want = "l0:" + (G != null && (state == St.Play || state == St.Pause) ? G.gevKind ?? "" : "");
            if (want != lookNow)
            {
                lookNow = want; string ev = want.Substring(want.IndexOf(':') + 1);
                bool bk = level != null && level.baked, bo = mapNow == "blackout"; if (bo) Mats.Blackout(); else if (bk) Mats.Noel(); else Mats.Backrooms(); // bản 49: hết sự kiện thì Mất Điện về đúng màu của nó
                Shader.SetGlobalFloat("_TDM_BakeDim", bk && ev == "blackout" ? 0.82f : bk && ev == "fog" ? 0.4f : 0);
                if (ev == "blackout") Mats.SetLook(new Vector4(0.14f, 0.14f, 0.18f, 1), new Vector4(0.06f, 0.055f, 0.05f, 1), Cv.Hex(0x0b0c10), 7, 38); // bản 16: tối nhưng vẫn nhìn được
                else if (ev == "fog") Mats.SetLook(new Vector4(0.35f, 0.35f, 0.33f, 1), new Vector4(0.15f, 0.15f, 0.14f, 1), Cv.Hex(0x8f8f88), 2, 16);
                LookFx.lamp = ev == "blackout" ? 1.1f : 0.32f; // bản 19: thường 0,18 → 0,32 // bản 16: mất điện vẫn nhìn rõ nhân vật gần mình
                if (camera) camera.backgroundColor = ev == "blackout" ? Cv.Hex(0x0b0c10) : ev == "fog" ? Cv.Hex(0x8f8f88) : bo ? Cv.Hex(0x4a4230) : bk ? Cv.Hex(0x8a7c5e) : Cv.Hex(0xd6c98e);
            }
            int n = G != null && (state == St.Play || state == St.Pause) ? G.traps.Count : 0;
            while (trapViews.Count < n)
            {
                var t = GameObject.CreatePrimitive(PrimitiveType.Cylinder); Object.Destroy(t.GetComponent<Collider>()); t.name = "trap";
                t.transform.localScale = new Vector3(0.7f, 0.04f, 0.7f); var mr = t.GetComponent<MeshRenderer>(); mr.sharedMaterial = Mats.Lit(Cv.Hex(0x4a4640)); mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                for (int k = 0; k < 8; k++) { var th = GameObject.CreatePrimitive(PrimitiveType.Cube); Object.Destroy(th.GetComponent<Collider>()); th.transform.SetParent(t.transform, false); float a = k * Mathf.PI / 4; th.transform.localPosition = new Vector3(Mathf.Cos(a) * 0.45f, 2.5f, Mathf.Sin(a) * 0.45f); th.transform.localScale = new Vector3(0.08f, 5f, 0.08f); th.GetComponent<MeshRenderer>().sharedMaterial = mr.sharedMaterial; }
                trapViews.Add(t);
            }
            for (int i = 0; i < trapViews.Count; i++) { bool on = i < n; if (trapViews[i].activeSelf != on) trapViews[i].SetActive(on); if (on) trapViews[i].transform.position = Cv.P(G.traps[i].p.x, G.traps[i].p.y + 0.03f, G.traps[i].p.z); }
        }
        // bản 36: 5 map mới (MapData); "" hoặc mã lạ = ngẫu nhiên. Đổi map thì bỏ map cũ, nạp mô hình map mới.
        public static string PickMap(string id) => MapData.Pick(id, n => UnityEngine.Random.Range(0, n));
        void UseMap(string id)
        {
            id = MapData.Get(id).id;
            if (id == mapNow && level != null) return;
            if (I18n.En) ui.SetLoad("Building map…"); else ui.SetLoad("Đang dựng bản đồ…");
            level?.Destroy(); level = null;
            src = MapData.Build(id); world = Game.SetupWorld(src);
            var (m, g) = ModelLib.Map(id);
            level = LevelView.Build(src, m, g, null); ModelLib.DropMapModel(); mapNow = id; LookFx.level = level;
            if (gore != null) gore.world = world;
            AudioMgr.Bo = id == "blackout";
            AudioMgr.I?.SetAmbient(id == "relay" ? "relay_hum" : id == "undertow" ? "tide" : id == "blackout" ? "hum" : "level0_loop"); // bản 36: tiếng nền của gói map
            if (id == "undertow") Mats.Undertow(); else if (id == "blackout") Mats.Blackout(); else if (level.baked) Mats.Noel(); else Mats.Backrooms();
            if (camera) camera.backgroundColor = id == "undertow" ? Cv.Hex(0x1a3438) : id == "blackout" ? Cv.Hex(0x4a4230) : level.baked ? Cv.Hex(0x8a7c5e) : Cv.Hex(0xd6c98e);
            ShowSpot(); show.init = false;
        }

        // ---------------- vào ván
        // bản 16: CHƠI THỬ OFFLINE tạm thời (Thắng: "cứ thêm tạm tính năng chơi off vào đi vì bây giờ đang test").
        // Không cần máy chủ, bot lấp chỗ, chọn vai và bản đồ. Không cộng chuối/điểm, không lưu gì.
        // Muốn tắt khi phát hành: đặt OFFLINE_TEST = false (nút trong menu tự ẩn).
        public const bool OFFLINE_TEST = true;
        // bản 35: tài khoản admin luôn chơi offline với bot được (kể cả khi máy chủ tắt / bảo trì và khi OFFLINE_TEST đã tắt lúc phát hành)
        public static bool OfflineOk => OFFLINE_TEST || Prefs.admin;
        static string L2(string vi, string en) => I18n.En ? en : vi; string gevLast;
        public void StartTest(string mode, string map, string role)
        {
            if (!OfflineOk) return;
            ui.CloseModal();
            // bản 37: dựng map mất một lúc: hiện màn "Đang vào trận" (ảnh map, vòng quay) trước, đợi màn vẽ xong rồi mới dựng
            string id = PickMap(MapData.ForMode(mode, map ?? Prefs.map));
            ui.ShowLoading(id); StartCoroutine(StartSoon(mode, id, role));
        }
        IEnumerator StartSoon(string mode, string id, string role)
        {
            yield return null; yield return new WaitForEndOfFrame(); yield return null;
            StartMatch(mode, null, id, role);
        }
        public void StartMatch(string mode, List<BotLook> bots, string map = null, string role = null)
        {
            ClearMatch();
            UseMap(PickMap(MapData.ForMode(mode, map ?? Prefs.map)));
            var opts = new GameOpts
            {
                mode = mode, diff = Prefs.diff, role = mode == "vuot" ? "monkey" : role ?? Prefs.role, players = map != null ? Prefs.players : Prefs.PlayersEff, events = map != null,
                fur = Prefs.fur, skin = Prefs.skin, weap = Prefs.weap, fx = Prefs.fx, hat = Prefs.hat, scarf = Prefs.scarf, acc = Prefs.acc, sling = Prefs.sling, bots = bots,
                traitor = map != null && offTraitor == 1 && mode != "nhiem" && mode != "vuot", monsters = map != null && mode == "song" ? offMons : 1,
            };
            if (opts.monsters >= 2) opts.players = Mathf.Max(opts.players, 11);
            if (map != null && !string.IsNullOrEmpty(offChal)) opts.challenge = offChal; // bản 27: thử luật thử thách tuần offline
            G = new Game(world, opts); demo = false;
            AudioMgr.I?.Preload(mapNow, System.Linq.Enumerable.Select(G.chars, c => Catalog.WSound(c.weap))); // bản 48
            monName = bots != null && bots.Count > 0 && G.player != null && !G.player.monster ? bots[bots.Count - 1].name : null;
            acc = 0; HideShow();
            foreach (var c in G.chars) AddView(c);
            props = new PropsView(); props.Build(G, world, null); BuildViews26();
            offRec = new ReplayRec(G); replayId = null; // bản 26: ghi để xem lại
            gore.world = world; gore.Clear(); bodiesV.Clear(); WarmGore(); gore.SetLow(Prefs.LowGore);
            var me = G.player ?? G.chars[0];
            cam.yaw = me.yaw; cam.pitch = -0.22f; cam.dist = me.monster ? 5.0f : 4.6f; cam.spec = me.id; cam.init = false; cam.deathT = 0; cam.demoT = 0;
            Controls.ClearPend();
            ui.ResetHud(); ui.ForceList(G); ChalToast();
            Sfx.Play("start");
            role0 = G.player != null && G.player.monster ? "monster" : "monkey";
            state = St.Reveal; revealT = 3.2f; cam.dist = 3.8f; cam.yaw = me.yaw + Mathf.PI * 0.85f;
            ui.ShowReveal(G, monName); ui.Show("reveal");
        }
        // ---------------- vào ván online (máy chủ gửi "init")
        public void StartOnline(JObj init)
        {
            ClearMatch();
            UseMap(Json.S(init.GetValueOrDefault("map"))); // máy chủ chọn map
            RG = new RemoteGame(world, init); G = RG.G; demo = false; online = true;
            AudioMgr.I?.Preload(mapNow, System.Linq.Enumerable.Select(G.chars, c => Catalog.WSound(c.weap))); // bản 48
            monName = null; acc = 0; sendT = 0; HideShow();
            foreach (var c in G.chars) AddView(c);
            props = new PropsView(); props.Build(G, world, null); BuildViews26();
            offRec = null; replayId = null;
            gore.world = world; gore.Clear(); bodiesV.Clear(); WarmGore(); gore.SetLow(Prefs.LowGore);
            var me = G.player ?? G.chars[0];
            if (G.player != null && !G.player.monster) { var m = G.chars.Find(c => c.monster); monName = m?.name; }
            cam.yaw = me.yaw; cam.pitch = -0.22f; cam.dist = me.monster ? 5.0f : 4.6f; cam.spec = me.id; cam.init = false; cam.deathT = 0; cam.demoT = 0;
            Controls.ClearPend();
            ui.ResetHud(); ui.ForceList(G); ChalToast();
            Sfx.Play("start");
            role0 = G.player != null && G.player.monster ? "monster" : "monkey";
            state = St.Reveal; revealT = 3.2f; cam.dist = 3.8f; cam.yaw = me.yaw + Mathf.PI * 0.85f;
            ui.ShowReveal(G, monName); ui.Show("reveal");
        }
        public void OnSnap(JObj m) { if (online && RG != null) RG.OnSnapshot(m); }
        public void OnEnd(JObj m)
        {
            if (!online || RG == null) return;
            RG.end = m; replayId = Json.S(m.GetValueOrDefault("replay"));
            state = St.End; Controls.Lock(false); ui.CloseChat();
            ui.ShowEndOnline(m);
        }
        // gửi phím lên máy chủ 30 lần mỗi giây
        void SendInput(float dt, bool playing)
        {
            sendT -= dt; if (sendT > 0 || G?.player == null) return;
            sendT = 1f / Proto.INPUT_HZ;
            Controls.Feed(G, cam, playing);
            Net.Send(Proto.PackInput(G.player.inp, Prefs.fp && playing));
            G.player.inp.ClearEdges(); G.player.inp.aim = null;
        }
        void BeginPlay()
        {
            state = St.Play; ui.Show("hud");
            cam.dist = G.player.monster ? 5.0f : 4.6f; cam.yaw = G.player.yaw;
            ui.Banner(G.role == "monster" ? "KHỈ ĐANG TRỐN… ĐI SĂN THÔI!" : "TRỐN ĐI, " + Catalog.MonsterName.ToUpperInvariant() + " SẮP ĐƯỢC THẢ", 2.8f);
            Controls.Lock(true);
            ui.StartTut(G, cam);
        }
        void AddView(Char c)
        {
            var v = CharView.Make(c);
            if (v.root) v.root.transform.SetParent(charRoot, true);
            views[c.id] = v;
        }
        // bản 38: trần cho máy quay theo độ cao người đang xem (phòng mới nằm trên trần phòng dưới)
        float CeilFor(float x, float z) => src.CeilAt(x, G != null && G.player != null ? G.player.pos.y : 0, z);
        CharView View(int id) => views.TryGetValue(id, out var v) ? v : null;
        void ClearMatch()
        {
            foreach (var v in views.Values) v.Destroy(); views.Clear();
            if (props != null) { props.Destroy(); props = null; }
            ClearViews26();
            gore?.Clear(); G = null; RG = null; cam.deathT = 0;
        }
        // chạy thử hiệu ứng xé xác một lần lúc vào ván (rồi xoá ngay) để máy dịch sẵn shader: nhát chém đầu tiên không giật
        void WarmGore()
        {
            var c = G.chars.Find(x => !x.monster); var v = c != null ? View(c.id) : null; if (v == null || v.rig == null) return;
            var snd = gore.onSfx; gore.onSfx = null;
            try
            {
                v.SetVisible(true); v.SetXray("none");
                ctx.dt = 0.016f; ctx.time = 0; ctx.al = 1; ctx.player = null; ctx.demo = true; ctx.world = world; ctx.G = G; ctx.camPos = camera.transform.position; ctx.camFwd = Vector3.zero;
                v.Draw(ctx, views);
                gore.Shred(v, new V3(0, 0, 1)); gore.Kill(v, new V3(1, 0, 0), new Transform[] { null, null }, new V3(0, 0, 1));
            }
            catch (System.Exception e) { Debug.LogException(e); }
            gore.Clear(); bodiesV.Clear(); gore.onSfx = snd;
        }

        // ---------------- màn chờ: khỉ của bạn đứng trong hành lang, Quái Khỉ rình phía sau
        class Show
        {
            public Char cc, mc; public CharView cub, mon; public V3 p, d = new V3(0, 0, 1); public float back = 5;
            public string key = "", focus = "menu"; public Vector3 camP, camT; public bool init, on; public float roarT = 8;
            public string tryK, tryId; public float yaw0, spin, spinV, lastX; public bool drag;
            public string fx; public float dashT = -1; // bản 46: lướt thử vệt trong tủ đồ // bản 33: mặc thử trong tủ đồ, kéo xoay 360 độ
        }
        // bản 33: mặc thử một món chưa có (chỉ trên mô hình xem trước, không lưu)
        // bản 46: tủ đồ: bấm biểu cảm thì khỉ xem trước làm động tác đó; bấm vệt lướt thì khỉ lướt qua lại với màu vệt đó
        public void PreviewEmote(int id) { if (id < 0 || show.cc == null) return; show.cc.emoteId = id; show.cc.emoteT = 3f; }
        public void PreviewFx(string id) { show.fx = id; if (show.cc != null) { show.cc.fx = id; show.cc.emoteT = -1; } show.dashT = 0; }
        public void TryOn(string kind, string id) { if (show.tryK == kind && show.tryId == id) return; show.tryK = kind; show.tryId = id; BuildShow(); }
        // bản 33: nút xoay trong tủ đồ (dir ±1 quay khoảng 60 độ); reset = về hướng nhìn thẳng
        public void SpinShow(int dir, bool reset = false) { if (reset) { show.spin = 0; show.spinV = 0; show.drag = false; return; } show.spinV = dir * 4.2f; }
        string ShowW(string kind, string cur)
        {
            // bản 35: mặc thử vũ khí / găng chỉ thay nửa của nó trong chuỗi "vũ khí+găng"
            if (kind == "weap" && show.tryId != null && show.tryK == "weap") return Catalog.WJoin(show.tryId, Catalog.WGlove(cur));
            if (kind == "weap" && show.tryId != null && show.tryK == "glove") return Catalog.WJoin(Catalog.WMain(cur), show.tryId);
            return show.tryK == kind && show.tryId != null ? (kind == "acc" ? AccSlots.With(cur, show.tryId) : show.tryId) : cur;
        }
        readonly Show show = new Show();
        static Char Fake(bool monster, int id) => new Char { id = id, monster = monster, ground = true, r = monster ? 0.48f : 0.38f, h = monster ? 1.35f : 0.45f, isPlayer = false };
        void ShowSpot()
        {
            V3 p0 = src.markers.monkey.Count > 0 ? src.markers.monkey[0] : new V3(0, 0, 0);
            var o = new V3(p0.x, p0.y + 0.7f, p0.z); float best = -1;
            for (int i = 0; i < 16; i++)
            {
                float a = i / 16f * Mathf.PI * 2; var d = new V3(Mathf.Sin(a), 0, Mathf.Cos(a)); var nd = new V3(-d.x, 0, -d.z);
                float f1 = Mathf.Min(world.RayHit(o, d, 14), 14), f2 = Mathf.Min(world.RayHit(o, nd, 14), 14);
                float sc = Mathf.Min(f1, 4.5f) * 2 + Mathf.Min(f2, 8);
                if (sc > best) { best = sc; show.d = d; show.back = Mathf.Clamp(f2 - 1.8f, 2.6f, 6.5f); }
            }
            show.p = p0;
            // bản 39b: chỗ quái đứng phải là sàn phẳng cùng độ cao, trống người (trước có map quái đứng lọt dưới cầu thang / sau quầy: chỉ thấy nửa thân trên)
            bool Free(float bk)
            {
                var q = p0 - show.d * bk; float hit = world.RayHit(new V3(q.x, p0.y + 2.6f, q.z), new V3(0, -1, 0), 3.2f);
                if (Mathf.Abs(p0.y + 2.6f - hit - p0.y) > 0.12f) return false;
                for (float y = 0.4f; y < 2.6f; y += 0.55f) if (world.InsideSolid(new V3(q.x, p0.y + y, q.z))) return false;
                return world.Los(new V3(p0.x, p0.y + 1.0f, p0.z), new V3(q.x, p0.y + 1.0f, q.z));
            }
            if (!Free(show.back)) { for (float bk = show.back - 0.3f; bk >= 2.0f; bk -= 0.3f) if (Free(bk)) { show.back = bk; break; } }
        }
        void BuildShow()
        {
            if (src == null) return;
            string key = ShowW("fur", Prefs.fur) + "|" + Prefs.hat + Prefs.scarf + "|" + ShowW("acc", Prefs.acc) + "|" + ShowW("sling", Prefs.sling) + "|" + ShowW("skin", Prefs.skin) + "|" + ShowW("weap", Prefs.weap);
            if (key == show.key && show.cub != null) { SetShowVisible(true); return; }
            show.key = key;
            show.cub?.Destroy(); show.mon?.Destroy();
            float yaw = Mathf.Atan2(show.d.x, show.d.z); show.yaw0 = yaw;
            show.cc = Fake(false, 3); show.cc.fur = ShowW("fur", Prefs.fur); show.cc.hat = Prefs.hat; show.cc.scarf = Prefs.scarf; show.cc.acc = ShowW("acc", Prefs.acc); show.cc.sling = ShowW("sling", Prefs.sling);
            show.cc.pos = show.cc.prev = show.p; show.cc.yaw = show.cc.pyaw = yaw + show.spin; show.cc.fx = show.fx ?? Prefs.fx;
            show.mc = Fake(true, 7); show.mc.skin = ShowW("skin", Prefs.skin); show.mc.weap = ShowW("weap", Prefs.weap);
            show.mc.pos = show.mc.prev = show.p - show.d * show.back; show.mc.yaw = show.mc.pyaw = yaw + show.spin;
            show.cub = CharView.Make(show.cc); show.mon = CharView.Make(show.mc); if (show.mon.rig != null) show.mon.rig.noBeat = true;
            SetShowVisible(true);
        }
        void SetShowVisible(bool on) { show.on = on; show.cub?.SetVisible(on); show.mon?.SetVisible(on); }
        void HideShow() => SetShowVisible(false);
        void EnterMenu()
        {
            ClearMatch(); demo = false;
            replaying = false;
            BuildShow(); show.init = false;
            state = St.Menu;
        }
        readonly Dictionary<int, CharView> showAll = new Dictionary<int, CharView>();
        // bản 46: lướt thử: khỉ lùi sang trái, lướt vụt sang phải (có vệt), đứng một nhịp rồi lướt về chỗ cũ
        void ShowDash(float dt, bool inShop)
        {
            var cc = show.cc;
            if (show.dashT < 0 || !inShop) { if (show.dashT >= 0) { show.dashT = -1; cc.pos = cc.prev = show.p; cc.dashT = 0; } if (!inShop) { show.fx = null; if (cc.fx != Prefs.fx) cc.fx = Prefs.fx; } return; }
            show.dashT += dt; float t = show.dashT;
            var sd = new V3(show.d.z, 0, -show.d.x); const float A = 1.1f;
            float off; bool dash;
            if (t < 0.3f) { off = -A * Mathf.SmoothStep(0, 1, t / 0.3f); dash = false; }
            else if (t < 0.62f) { off = Mathf.Lerp(-A, A, (t - 0.3f) / 0.32f); dash = true; }
            else if (t < 1.3f) { off = A; dash = false; }
            else if (t < 1.55f) { off = Mathf.Lerp(A, 0, (t - 1.3f) / 0.25f); dash = true; }
            else { off = 0; dash = false; show.dashT = -1; }
            cc.pos = cc.prev = show.p + sd * off; cc.dashT = dash ? 0.1f : 0;
            if (dash) { float dir = t < 1 ? 1 : -1; cc.yaw = cc.pyaw = Mathf.Atan2(sd.x * dir, sd.z * dir); }
        }
        void TickShow(float dt)
        {
            if (!show.on || show.cub == null) return;
            var cc = show.cc; var mc = show.mc;
            // bản 33: rời tủ đồ thì bỏ đồ mặc thử, mô hình quay dần về hướng cũ; trong tủ đồ kéo ngang (chuột / ngón tay) để xoay 360 độ, thả tay còn trôi nhẹ
            bool inShop = ui.cur == "shop";
            if (!inShop)
            {
                if (show.tryK != null) { show.tryK = show.tryId = null; BuildShow(); return; }
                show.drag = false; show.spinV = 0; show.spin = Mathf.DeltaAngle(0, show.spin * Mathf.Rad2Deg) * Mathf.Deg2Rad * Mathf.Exp(-dt * 3f);
            }
            else
            {
                if (Input.GetMouseButtonDown(0) && ui.ShopDragOk(Input.mousePosition)) { show.drag = true; show.lastX = Input.mousePosition.x; show.spinV = 0; }
                if (!Input.GetMouseButton(0)) show.drag = false;
                if (show.drag)
                {
                    float dx = Input.mousePosition.x - show.lastX; show.lastX = Input.mousePosition.x;
                    float ds = dx / Mathf.Max(1, Screen.width) * Mathf.PI * 2.4f; show.spin += ds; show.spinV = dt > 0 ? Mathf.Lerp(show.spinV, ds / dt, 0.5f) : 0;
                }
                else { show.spin += show.spinV * dt; show.spinV *= Mathf.Exp(-dt * 3.2f); }
            }
            // bản 37: chỉ xoay con đang xem (đang chọn đồ khỉ con thì quái đứng sau giữ nguyên hướng, và ngược lại)
            bool spinMon = show.focus == "quai";
            cc.yaw = cc.pyaw = show.yaw0 + (spinMon ? 0 : show.spin); mc.yaw = mc.pyaw = show.yaw0 + (spinMon ? show.spin : 0);
            if (show.dashT < 0) { cc.emoteT -= dt; if (cc.emoteT < -6 - Random.value * 4) cc.emoteT = 2.4f; }
            ShowDash(dt, inShop);
            show.roarT -= dt; if (show.roarT <= 0) { show.roarT = 9 + Random.value * 6; if (show.mon.rig != null && ui.cur != "onl" && ui.cur != "room") show.mon.rig.roarFx = Rigged.ROAR_D; } // bản 42: sảnh online không gầm (đứng thẳng lên trông như lơ lửng)
            var cp = camera.transform.position; var cubP = Cv.P(cc.pos);
            float look = Mathf.Atan2(-(cp.x - cubP.x), cp.z - cubP.z); // về toạ độ three
            ctx.dt = dt; ctx.time = time; ctx.al = 1; ctx.fogFar = 1e9f; ctx.camPos = cp; ctx.camFwd = Vector3.zero; ctx.world = world; ctx.G = null; ctx.revealT = 0; ctx.fp = false;
            ctx.player = cc; ctx.demo = false; ctx.camYaw = look; ctx.camPitch = 0;
            // bản 38: trong tủ đồ chỉ hiện con đang xem (xem đồ khỉ con thì ẩn quái đứng sau, và ngược lại)
            bool hideMon = inShop && show.focus == "khi", hideCub = inShop && show.focus == "quai";
            if (show.mon.root && show.mon.root.activeSelf == hideMon) show.mon.root.SetActive(!hideMon);
            if (show.cub.root && show.cub.root.activeSelf == hideCub) show.cub.root.SetActive(!hideCub);
            if (!hideCub) show.cub.Draw(ctx, showAll);
            ctx.player = null; ctx.demo = true;
            if (!hideMon) show.mon.Draw(ctx, showAll);
            show.cub.SetVisible(show.focus != "quai");
            // máy quay
            V3 d = show.d, sd = new V3(d.z, 0, -d.x), P = show.p; V3 T, C;
            V3 mp = mc.pos;
            // bản 33: tủ đồ nhìn xa hơn (mô hình nhỏ lại, thấy trọn người khi xoay); máy quay không lùi xuyên tường: gặp tường thì đứng trước tường và mở góc rộng hơn
            float want = 0, fovK = 1;
            if (show.focus == "khi") { T = new V3(P.x, P.y + 0.85f, P.z); want = 4.1f; C = P + d * want + sd * (want * 0.26f); C.y = P.y + 1.45f; }
            else if (show.focus == "quai") { T = new V3(mp.x, mp.y + 1.55f, mp.z); want = 6.6f; C = mp + d * want + sd * (want * 0.22f); C.y = mp.y + 2.35f; }
            else { T = P - d * (show.back * 0.35f); T.y = P.y + 0.9f; C = P + d * 3.5f + sd * (-1.4f + Mathf.Sin(time * 0.17f) * 0.9f); C.y = P.y + 1.25f + Mathf.Sin(time * 0.23f) * 0.15f; }
            C.y = Mathf.Min(C.y, src.CeilAt(C.x, C.z) - 0.3f);
            if (want > 0)
            {
                var v = C - T; float len = v.Length;
                if (len > 0.01f) { var dir = v * (1 / len); float hit = world.RayHit(T, dir, len); if (hit < len) { float nl = Mathf.Max(1.4f, hit - 0.35f); C = T + dir * nl; fovK = Mathf.Min(1.6f, len / nl); } }
            }
            Vector3 Cu = Cv.P(C), Tu = Cv.P(T);
            // bản 13: ở cửa hàng, đẩy nhân vật sang nửa phải màn hình (bảng đồ nằm nửa trái)
            if (ui.cur == "shop" || ui.cur == "topup")
            {
                var fw = Tu - Cu; float dist = fw.magnitude; if (dist > 0.01f) { fw /= dist; var right = Vector3.Cross(Vector3.up, fw).normalized; Tu -= right * dist * Mathf.Tan(35 * Mathf.Deg2Rad) * camera.aspect * 0.42f; }
            }
            if (!show.init) { show.camP = Cu; show.camT = Tu; show.init = true; }
            float k = 1 - Mathf.Exp(-dt * 2.6f);
            show.camP = Vector3.Lerp(show.camP, Cu, k); show.camT = Vector3.Lerp(show.camT, Tu, k);
            camera.transform.position = show.camP; camera.transform.LookAt(show.camT);
            camera.fieldOfView = Mathf.Min(100, 2 * Mathf.Atan(Mathf.Tan(35 * Mathf.Deg2Rad) * fovK) * Mathf.Rad2Deg);
            TickPortrait(dt); // bản 40
        }

        // ---------------- mỗi khung hình
        void Update()
        {
            float dt = Mathf.Min(0.1f, Time.unscaledDeltaTime); time += dt;
            float rdt = Time.unscaledDeltaTime; PerfProbe.Begin(mapNow);
            if (dt > 0) fpsAvg = Mathf.Lerp(fpsAvg, 1 / Mathf.Max(1e-4f, rdt), 0.05f);
            ftWorst = Mathf.Max(ftWorst, rdt);
            Keys();
            if (ui != null && ui.fps)
            {
                UiKit.Show(ui.fps, showFps);
                // bản 24: FPS + thời gian khung hình trung bình và chậm nhất trong nửa giây (4 lần/giây, chỉ tạo chuỗi khi số đổi)
                fpsT -= dt; if (fpsT <= 0) { fpsT = 0.5f; if (showFps) { int f = Mathf.RoundToInt(fpsAvg), w = Mathf.RoundToInt(ftWorst * 1000); if (f != fpsShown || w != worstShown) { fpsShown = f; worstShown = w; ui.fps.text = f + " FPS · " + (1000f / Mathf.Max(1, fpsAvg)).ToString("0.0") + " ms · " + UiKit.L("chậm nhất ", "worst ") + w + " ms · " + QualName(Platform.CurQ); } } ftWorst = 0; }
            }
            AutoQualityDrop(dt);
            if (state == St.Boot) return;
            PerfProbe.Mark("dau");
            SyncSave(dt);
            Net.Pump();
            if (netWired)
            {
                ui.TickOnline(dt); ui.TickV15();
                bool canTalk = ui.room != null && Net.Adult && !ui.chatOpen && !TypingField();
                Voice.Tick(canTalk, canTalk && (Input.GetKey(KeyCode.B) || Controls.voiceHeld));
            }
            if (ui.cur == "lobby") ui.TickLobby(dt);
            PerfProbe.Mark("mang+sanh");
            if (replaying) TickReplay(dt);
            else if (online && RG != null && G != null)
            {
                bool playing = state == St.Play && !ui.chatOpen;
                if (playing) Controls.Poll(G, cam, dt, ToggleView, ToggleMusic);
                if (state == St.Play || state == St.Pause || state == St.Reveal) SendInput(dt, playing);
                RG.Tick();
                Events();
            }
            else if (G != null && (state == St.Play || state == St.End))
            {
                if (state == St.Play) Controls.Poll(G, cam, dt, ToggleView, ToggleMusic);
                acc += dt; int n = 0;
                while (acc >= Game.DT && n < 4) { if (state == St.Play) Controls.Feed(G, cam, true); G.Step(Game.DT); acc -= Game.DT; n++; }
                if (n == 4) acc = 0;
                PerfProbe.Mark("mo_phong");
                if (n > 0) RecStep();
                Events();
                if (!demo && G.over && state == St.Play && G.t - G.overAt > 2.6f) EndScreen();
            }
            if (state == St.Reveal && G != null)
            {
                { float r0 = revealT; revealT -= dt; cam.yaw += dt * 0.5f; ui.TickReveal(dt);
                  // bản 19: tiếng đếm ngược 3-2-1 và tiếng bắt đầu
                  if (Mathf.Ceil(r0) != Mathf.Ceil(revealT) && revealT > 0 && revealT < 3) Sfx.Play("count");
                  if (revealT <= 0) { Sfx.Play("go"); BeginPlay(); } }
            }
            PerfProbe.Mark("su_kien");
            if (G != null)
            {
                if (online) acc = Game.DT; // ván online: vị trí đã nội suy sẵn
                DrawChars(dt); PerfProbe.Mark("nhan_vat");
                props?.Tick(G, dt, time); PerfProbe.Mark("do_vat"); TickViews26(dt); PerfProbe.Mark("views26"); level?.TickMovers(G, dt); PerfProbe.Mark("movers");
                if (state != St.Pause) gore.Tick(dt);
                PerfProbe.Mark("gore"); bodiesV.Tick(G, gore, View, dt); PerfProbe.Mark("xac");
                bool fpWanted = Prefs.fp && !demo && !replaying && (state == St.Play || state == St.Pause) && G.player != null && G.player.alive && !G.player.escaped && !(cam.deathT > 0) && G.player.turnT <= 0; // bản 49: đang hoá quái thì lùi ra ngoài để xem mình biến hình
                cam.Place(G, dt, time, demo, fpWanted, world, CeilFor, View, bodiesV.CorpseOf(G.player != null ? G.player.id : -1) ?? gore.LastCenter());
                PerfProbe.Mark("camera");
            }
            else if (state == St.Menu) TickShow(dt);
            level?.Tick(time, G != null ? G.Tension : 0); PerfProbe.Mark("map_tick");
            LookFx.level = level; LookFx.inGame = G != null; LookFx.tense = G != null ? G.Tension : 0;
            if (G != null && state == St.Play && !replaying) ui.TickHud(G, cam, dt, Danger(), Controls.Locked || ui.chatOpen);
            PerfProbe.Mark("hud");
            TickTele(dt); TickWeak(dt); TickFear(dt);
            TickV15(dt); PerfProbe.Mark("tele+v15");
            if (G != null) ui.Tags(G, cam, state == St.Play && !replaying);
            PerfProbe.Mark("tags");
            if (AudioMgr.I)
            {
                AudioMgr.I.listener = Cv.V(camera.transform.position);
                AudioMgr.I.listenerYaw = cam.yaw;
                if (AudioMgr.Blocked == null) AudioMgr.Blocked = (src, ear) => { var g = G; if (g == null) return false; var d = ear - src; float L = d.Length; if (L < 0.01f) return false; var o = new V3(src.x, src.y + 1.0f, src.z); return g.world.RayHit(o, d * (1 / L), L) < L - 0.5f; };
                float hl = G != null && state == St.Play ? HeldLoud() : 0;
                AudioMgr.I.Tension(G != null ? Danger() : 0, G == null || state != St.Play, hl > 0.15f || (G?.player != null && G.player.monster)); // bản 39: mình là quái thì không có tiếng gầm nền (giết khỉ không nghe gầm)
                AudioMgr.I.Held(hl);
            }
            PerfProbe.Mark("am_thanh");
        }
        // tiếng khỉ con hét khi đang bị cầm: lấy con gần tai nhất
        float HeldLoud()
        {
            float best = 0; var L = AudioMgr.I.listener;
            foreach (var c in G.chars)
            {
                if (!c.alive || c.grabbedBy == null) continue;
                if (G.player != null && (c == G.player || c.grabbedBy == G.player)) return 1;
                float dx = c.pos.x - L.x, dy = (c.pos.y - L.y) * 0.5f, dz = c.pos.z - L.z;
                best = Mathf.Max(best, Mathf.Clamp01(1.15f - Mathf.Sqrt(dx * dx + dy * dy + dz * dz) / 30));
            }
            return best;
        }
        void DrawChars(float dt)
        {
            ctx.dt = dt; ctx.time = time; ctx.al = Mathf.Clamp01(acc / Game.DT);
            ctx.fogFar = 78; ctx.camPos = camera.transform.position; ctx.camFwd = camera.transform.forward; ctx.player = G.player; ctx.demo = demo;
            ctx.fp = cam.fpNow; ctx.camYaw = cam.yaw; ctx.camPitch = cam.pitch; ctx.revealT = G.revealT; ctx.world = world; ctx.G = G;
            foreach (var c in G.chars)
            {
                var v = View(c.id);
                if (v == null || !v.Matches(c)) { SwapView(c); v = View(c.id); }
                v.Draw(ctx, views);
            }
        }
        void SwapView(Char c)
        {
            if (views.TryGetValue(c.id, out var old)) old.Destroy();
            AddView(c);
        }
        float Danger()
        {
            if (demo || state != St.Play) return 0.15f;
            var p = G.player; if (p == null || !p.alive || p.escaped) return 0.2f;
            if (p.grabbedBy != null) return 1;
            float best = 1e9f; bool chase = false;
            if (online) { best = p.netFoe < 0 ? 1e9f : p.netFoe; } // vị trí quái sau tường không được gửi về: dùng khoảng cách máy chủ tính
            else foreach (var c in G.chars)
            {
                if (!c.alive || c.escaped || c == p || c.monster == p.monster) continue;
                float d = V3.Dist(c.pos, p.pos); if (d < best) best = d;
                if (!p.monster && c.ai != null && c.ai.target == p && c.ai.mode == "chase") chase = true;
            }
            float lv = Mathf.Clamp01(1 - (best - 4) / 26); if (chase) lv = Mathf.Max(lv, 0.7f);
            return p.monster ? lv * 0.6f : lv;
        }
        void EndScreen()
        {
            state = St.End; Controls.Lock(false);
            ui.ShowEnd(G, role0); ui.Show("end");
        }

        // ---------------- phím chung
        void Keys()
        {
            if (Input.GetKeyDown(KeyCode.F3)) { Prefs.showFps = !Prefs.showFps; ui.RefreshSettingsIfOpen(); }
            if (Input.GetKeyDown(KeyCode.F11)) { Prefs.full = !Prefs.full; ApplyFull(); }
            if (online && ui.chatOpen)
            {
                if (Input.GetKeyDown(KeyCode.Escape)) ui.CloseChat();
                return;
            }
            if (online && (state == St.Play || state == St.End) && (Input.GetKeyDown(KeyCode.T) || Input.GetKeyDown(KeyCode.Return)) && !TypingField()) { ui.OpenChat(); return; }
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (ui.CloseModalIfOpen()) return;
                if (replaying) { ExitReplay(); return; }
                if (state == St.Play) Pause();
                else if (state == St.Pause && ui.cur == "pause") Resume();
                else if (ui.cur == "settings" || ui.cur == "help") ui.Show(ui.from == "pause" && state == St.Pause ? "pause" : "menu");
                else if (ui.cur == "shop") { show.focus = "menu"; ui.Show("menu"); }
                else if (ui.cur == "offline") ui.CloseOffline();
            }
        }
        void OnApplicationFocus(bool f) { if (!f && state == St.Play && !replaying) Pause(); }
        void OnApplicationPause(bool p) { if (p && state == St.Play && !replaying) Pause(); } // điện thoại: bị đưa xuống nền (cuộc gọi, về màn hình chính)
        void OnApplicationQuit() { Voice.StopAll(); Net.Close(); }
        void OnDestroy() { Net.Off(); } // bản 37: thoát Play thì gỡ hàm nghe tin, lần Play sau không gọi vào đồ đã huỷ
        static bool TypingField()
        {
            var es = UnityEngine.EventSystems.EventSystem.current; var go = es ? es.currentSelectedGameObject : null;
            var f = go ? go.GetComponent<UnityEngine.UI.InputField>() : null; return f && f.isFocused;
        }
        void ToggleView()
        {
            Prefs.fp = !Prefs.fp;
            if (!Prefs.fp) cam.pitch = Mathf.Clamp(cam.pitch, -1.25f, 0.75f);
            ui.Banner(Prefs.fp ? "Góc nhìn thứ nhất (V để đổi)" : "Góc nhìn thứ ba (V để đổi)", 1.2f);
        }
        void ToggleMusic()
        {
            Prefs.mus = Prefs.mus > 0 ? 0 : 0.5f; ApplyAudio();
            ui.Banner(Prefs.mus > 0 ? "Nhạc: bật (M để tắt)" : "Nhạc: tắt (M để bật)", 1.2f);
        }

        // ---------------- sự kiện từ luật chơi: chữ, tiếng, máu
        void Events()
        {
            var P = G.player;
            foreach (var e in G.ev)
            {
                if (e.to >= 0 && (P == null || e.to != P.id)) continue;
                if (PerfProbe.On) PerfProbe.Mark("su_kien");
                try { One(e, P); } catch (System.Exception ex) { Debug.LogException(ex); }
                if (PerfProbe.On) PerfProbe.Mark("ev_" + e.type); // bản 48: đo từng loại sự kiện
            }
            G.ev.Clear();
        }
        Char Ch(int id) => id >= 0 && id < G.chars.Count ? G.chars[id] : null;
        void One(Ev e, Char P)
        {
            if (One26(e, P)) return;
            switch (e.type)
            {
                case "feed": ui.Feed(e.text, e.cls); break;
                case "sfx": if (e.p.HasValue) Sfx.Play(e.n, e.p.Value); else Sfx.Play(e.n); break;
                case "banner": ui.Banner(e.text); break;
                case "key": if (e.s == 0 && e.p.HasValue) Sfx.Play("thud", e.p.Value); else if (e.s == 1) { var kv = View(e.id); if (kv?.rig != null) kv.rig.pickT = Rigged.PICK_D; } break;
                case "grabTry": { var gv = View(e.id); if (gv?.rig != null) gv.rig.reachT = Rigged.REACH_D; break; }
                case "grabbed": { var gv = View(e.id); if (gv?.rig != null) gv.rig.snatchT = Rigged.SNATCH_D; if (P != null && e.id == P.id) cam.shake = Mathf.Max(cam.shake, 0.3f); break; }
                case "release": { var gv = View(e.by); if (gv?.rig != null) gv.rig.openT = Rigged.OPEN_D; break; }
                case "fear": if (P != null && e.id == P.id) { cam.shake = Mathf.Max(cam.shake, 0.45f); ui.flash = Mathf.Max(ui.flash, 0.3f); if (Prefs.vib) Platform.Vibrate(); } break;
                case "hit": { var hc = Ch(e.id); if (hc != null && hc.monster && views.TryGetValue(hc.id, out var hv) && hv.rig != null) hv.rig.flinch = Mathf.Max(hv.rig.flinch, 0.6f); }
                    if (P != null && e.id == P.id) { ui.flash = 0.5f; if (Prefs.vib) Platform.Vibrate(); } else if (P != null && P.holding != null && P.holding.id == e.id) cam.shake = Mathf.Max(cam.shake, 0.12f); break;
                case "kill": KillFx(e, P); break;
                case "shred": ShredFx(e, P); break;
                case "crush": case "slam": case "splat": SmashFx(e, P); break;
                case "throw": if (P != null && e.id == P.id) { cam.shake = Mathf.Max(cam.shake, 0.35f); ui.flash = 0.25f; } break;
                case "bodyPick": case "bodyDrop": { var mv = View(e.id); if (mv?.rig != null) { if (e.type == "bodyPick") mv.rig.snatchT = Rigged.SNATCH_D; else mv.rig.openT = Rigged.OPEN_D; } break; }
                case "bodyThrow": { var mv = View(e.id); if (mv?.rig != null) mv.rig.openT = Rigged.OPEN_D; if (P != null && e.id == P.id) cam.shake = Mathf.Max(cam.shake, 0.15f); break; }
                case "gore": { var c = Ch(e.id); if (c == null) break; gore.Burst(Cv.P(c.pos.x, c.pos.y + 0.9f, c.pos.z), Vector3.up, 140); NearBlood(c.pos, 0.7f); break; }
                case "caught":
                    {
                        var c = Ch(e.id); if (c == null) break;
                        if (c.infected) { props?.Puff(c.pos, 0x8fd05a); SwapView(c); }
                        if (P != null && c == P) { cam.shake = 0.3f; Sfx.Play(c.infected ? "infect" : "lose"); }
                        ui.ForceList(G); break;
                    }
                case "face": if (P != null && e.id == P.id && e.by >= 0) { cam.Face(e.by, Game.VuotFace); cam.shake = Mathf.Max(cam.shake, 0.5f); ui.flash = 0.35f; Sfx.Play("scream"); } break; // bản 43d: cận mặt quái
                case "roar":
                    {
                        var c = Ch(e.id); var v = View(e.id); if (c == null) break;
                        if (v != null && v.rig != null) v.rig.roarFx = Rigged.ROAR_D;
                        if ((camera.transform.position - Cv.P(c.pos)).magnitude < 14) cam.shake = Mathf.Max(cam.shake, 0.35f);
                        break;
                    }
                case "shot": if (e.a.HasValue && e.b.HasValue) props?.Tracer(e.a.Value, e.b.Value, e.hit); break;
                case "stun": { var c = Ch(e.id); if (c != null) { props?.Puff(new V3(c.pos.x, c.pos.y + 2, c.pos.z), 0xffe066); if (views.TryGetValue(c.id, out var sv)) sv.Flinch(); } break; }
                case "land":
                    {
                        // khỉ con bị ném rơi xuống sàn (không đập tường): sống, lăn một vòng, nằm choáng rồi dậy
                        var c = Ch(e.id); if (c == null) break;
                        if (views.TryGetValue(c.id, out var lv)) lv.OnLand();
                        props?.Dash(c.pos); props?.Puff(c.pos, 0xd8cfb8, 0.8f, 0.35f, 0.5f, 0.4f, 0.15f);
                        if (P != null && c == P) cam.shake = Mathf.Max(cam.shake, 0.3f);
                        break;
                    }
                case "hand": { var c = Ch(e.id); if (c != null && P != null && c == P) { Sfx.Play("hand"); ui.Banner(c.hand2 ? L2("Cầm 2 tay: đi chậm hơn, Tấn công thành xé đôi", "Two hands: slower, Attack tears in half") : L2("Cầm 1 tay: đi nhanh hơn", "One hand: faster"), 1.2f); } break; } // bản 28
                case "dash": { var c = Ch(e.id); if (c == null) break; props?.Dash(c.pos); View(e.id)?.DashFx(); if (P != null && c == P) { cam.shake = Mathf.Max(cam.shake, 0.08f); cam.kick = 1; } break; }
                case "gates": props?.OpenGates(e.idx); break;
                case "armlost": ui.ForceList(G); break;
                case "idle":
                    if (e.s < 0) ui.Banner(Catalog.MonsterName + " đã di chuyển trở lại", 1.2f);
                    else
                    {
                        bool meMon = P != null && P.monster && !P.infected;
                        ui.Banner((meMon ? "HÃY DI CHUYỂN, KHÔNG VÁN SẼ KẾT THÚC! " : Catalog.MonsterName + " đứng yên quá lâu… ") + e.s, 1.1f);
                        if (meMon) Sfx.Play("click");
                    }
                    break;
                // ---- bản 11
                case "flash": if (e.p.HasValue) props?.Flash(e.p.Value, e.dir ?? new V3(0, 0, 1)); break;
                case "blind": if (P != null && e.id == P.id) { ui.Glare(); Sfx.Play("blinded"); cam.shake = Mathf.Max(cam.shake, 0.25f); if (Prefs.vib) Platform.Vibrate(); } else { var bv = View(e.id); if (bv?.rig != null) bv.rig.flinch = Mathf.Max(bv.rig.flinch, 0.8f); } break;
                case "smoke": if (e.p.HasValue) props?.Puff(e.p.Value, 0xc8ccd0, 1.2f, 1, 0.8f, 0.6f, -0.4f); break;
                case "item": { var c = Ch(e.id); if (c != null && e.s == ItemK.Band) props?.Puff(c.pos, 0xffffff, 0.5f, 1, 0.5f, 0.5f, 1.1f); break; }
                case "ping": if (e.p.HasValue) { ui.Ping(e.p.Value, e.hit, e.s != 0 ? (I18n.En ? e.side ?? e.text : e.text) : null, e.s); Sfx.Play("ping"); } break;
                // ---- bản 14
                case "noise": if (e.p.HasValue && P != null && P.monster) ui.Noise(e.p.Value, e.s); break;
                case "door": props?.DoorAnim(e.id, e.s); break;
                // bản 15: sự kiện trong ván, bẫy, đánh hơi
                case "gevent": if (!string.IsNullOrEmpty(e.side)) { ui.Banner(Game.GevName(e.side, I18n.En) + "!", 3.5f); Sfx.Play(e.side == "blackout" ? "outage" : e.side == "fog" ? "fog" : e.side == "frenzy" ? "frenzy" : e.side == "haze" ? "hiss" : "bell"); gevLast = e.side; } else if (gevLast == "blackout") { Sfx.Play("power"); gevLast = null; } else gevLast = null; break;
                case "trap": if (e.p.HasValue) { props?.Puff(e.p.Value, 0x777777, 0.4f, 0.5f, 0.4f, 0.6f, 0.3f); Sfx.Play("thump", e.p.Value); } break;
                case "sense": if (G?.player != null && e.id == G.player.id) ui.Banner(I18n.En ? "SNIFFING: cubs nearby show through walls" : "ĐANG ĐÁNH HƠI: thấy khỉ gần xuyên tường", 2.5f); break;
                case "doorhit": props?.DoorAnim(e.id, -1); if (P != null && e.p.HasValue && V3.Dist(P.pos, e.p.Value) < 8) cam.shake = Mathf.Max(cam.shake, 0.12f); break;
                case "locker":
                    {
                        if (e.s == 3 && e.hit && P != null && e.id == P.id) { cam.shake = Mathf.Max(cam.shake, 0.4f); ui.flash = Mathf.Max(ui.flash, 0.4f); }
                        if (e.s == 3 && e.hit && P != null && e.by == P.id) cam.shake = Mathf.Max(cam.shake, 0.15f);
                        var lv = View(e.id); if (lv != null && e.s == 2) lv.Flinch();
                        break;
                    }
                case "lockhit":
                    {
                        if (e.idx != null && e.idx.Length > 0) props?.LockHit(e.idx[0], e.s);
                        if (e.p.HasValue && e.s < Tuning.LockerHp)
                        {
                            props?.Puff(e.p.Value + new V3(0, 1.1f, 0), e.s <= 0 ? 0x4a4f55 : 0x8a8f95, e.s <= 0 ? 1.1f : 0.45f, e.s <= 0 ? 1.4f : 0.6f, 0.5f, 0.6f, 0.4f);
                            if (P != null && V3.Dist(P.pos, e.p.Value) < 9) cam.shake = Mathf.Max(cam.shake, e.s <= 0 ? 0.35f : 0.14f);
                            if (P != null && P.hideIn >= 0 && P.hideIn == e.idx?[0]) { cam.shake = Mathf.Max(cam.shake, 0.3f); if (Prefs.vib) Platform.Vibrate(); }
                        }
                        break;
                    }
                case "invis": { var c = Ch(e.id); if (c != null) props?.Puff(c.pos, 0x8a7aa8, 0.9f, 1.2f, 0.5f, 0.5f, 1.2f); break; }
                case "over": if (!demo) Sfx.Play(PlayerWon() ? "win" : "lose"); break;
            }
        }
        bool PlayerWon()
        {
            var p = G.player; if (p == null) return false;
            if (G.overWin == "monster") return p.monster;
            return !p.monster && (p.alive || p.escaped);
        }
        // giữ nhân vật hiện lên trong lúc cắt xác (Gore đọc hình từ lưới đang hiện), rồi ẩn đi nếu đã chết
        void WithVisible(int id, System.Action<CharView> f)
        {
            var v = View(id); if (v == null || v.rig == null) return;
            bool was = v.root && v.root.activeSelf; v.SetVisible(true); v.SetXray("none");
            try { f(v); } catch (System.Exception ex) { Debug.LogException(ex); }
            var c = Ch(id); v.SetVisible(was && c != null && c.alive);
        }
        void MeDied(float shake) { cam.deathT = 3.8f; ui.blood = 1; cam.shake = shake; Sfx.Play("lose"); }
        // bản 24: cú giết không cắt nhân vật thành mảnh nữa: chỉ máu, thịt vụn; xác nguyên vẹn do BodiesView vẽ (nhặt lên được)
        Vector3 CubCenter(int id) { var c = Ch(id); return c != null ? Cv.P(c.pos.x, c.pos.y + c.r + c.h * 0.5f, c.pos.z) : Vector3.zero; }
        void KillFx(Ev e, Char P)
        {
            var right = e.right ?? new V3(1, 0, 0); var fw = new V3(-right.z, 0, right.x);
            gore.BloodAt(CubCenter(e.id), Cv.P(fw), 1.1f);
            if (e.p.HasValue) NearBlood(e.p.Value, 1);
            if (P != null && e.id == P.id) MeDied(0.6f);
            if (P != null && e.by == P.id) { ui.blood = Mathf.Max(ui.blood, 0.85f); cam.shake = Mathf.Max(cam.shake, 0.5f); }
        }
        void ShredFx(Ev e, Char P)
        {
            gore.BloodAt(CubCenter(e.id), Cv.P(e.dir ?? new V3(0, 0, 1)), 1.2f);
            if (e.p.HasValue) NearBlood(e.p.Value, 1.1f);
            if (P != null && e.id == P.id) MeDied(0.7f);
            if (P != null && e.by == P.id) { ui.blood = Mathf.Max(ui.blood, 0.9f); cam.shake = Mathf.Max(cam.shake, 0.55f); }
        }
        void SmashFx(Ev e, Char P)
        {
            var p = e.p ?? Ch(e.id).pos;
            if (e.type == "crush") { var k = View(e.by); var hand = k != null ? (k.Bone(k.weapSide == "L" ? "PalmR" : "PalmL") ?? k.Bone("PalmL")) : null; gore.BloodAt(hand ? hand.position : CubCenter(e.id), Vector3.zero, 0.7f); if (hand) Gore.Drip(hand, 2.2f); }
            else if (e.type == "slam") gore.BloodAt(Cv.P(p.x, p.y + 0.3f, p.z), Cv.P(e.dir ?? new V3(0, 0, 1)), 1.3f);
            else gore.BloodAt(Cv.P(p), Cv.P(e.dir ?? new V3(0, 0, 1)) * -1, 1.1f);
            NearBlood(p, e.type == "crush" ? 1 : 1.2f);
            if (P != null && e.id == P.id) MeDied(0.7f);
            if (P != null && e.by == P.id) { ui.blood = Mathf.Max(ui.blood, 0.9f); cam.shake = Mathf.Max(cam.shake, e.type == "slam" ? 0.7f : 0.5f); }
            else if ((camera.transform.position - Cv.P(p)).magnitude < 18) cam.shake = Mathf.Max(cam.shake, e.type == "slam" ? 0.35f : 0.2f);
        }
        void NearBlood(V3 p, float k)
        {
            float d = (camera.transform.position - Cv.P(p)).magnitude;
            if (d < 14) { ui.blood = Mathf.Max(ui.blood, k * (d < 4 ? 0.9f : 0.9f * (1 - (d - 4) / 10))); cam.shake = Mathf.Max(cam.shake, 0.4f * k * (1 - d / 14)); }
        }
    }
}
