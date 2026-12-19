// Bản 26: map Mê cung / map tự làm, phát lại ván từ góc nhìn quái, gửi số đo FPS (bản chơi thử), biểu tượng mạng yếu.
using System.Collections;
using System.Collections.Generic;
using TDM.Core;
using UnityEngine;
using UnityEngine.Networking;
using V3 = TDM.Core.V3;
using Char = TDM.Core.Char;

namespace TDM.Client
{
    public partial class GameRunner
    {
        Views26 v26;
        // ---------------- map Mê cung (mỗi ván một kiểu) và map tự làm: dựng theo mã, giữ bản vừa dựng (cùng mã thì dùng lại)
        MapSource srcRand; World worldRand; LevelView levelRand; string randCode;
        public static int offTraitor, offMons = 1; // bảng chơi thử offline: có khỉ phản bội, số quái
        bool UseMap26(string id, string code)
        {
            if (id != "ngau" && id != "ma") { if (levelRand?.root) levelRand.root.SetActive(false); return false; }
            if (string.IsNullOrEmpty(code) || !Level2.Decode(code, out var cells, out var seed)) { seed = Level2.NewSeed(); cells = Level2.RandomLayout(seed, id == "ngau"); code = Level2.Encode(cells, seed); }
            if (randCode != code || levelRand == null)
            {
                if (levelRand?.root) Object.Destroy(levelRand.root);
                srcRand = Level2.Build(cells, seed, id == "ma"); worldRand = Game.SetupWorld(srcRand);
                LevelView.BakeWorld = worldRand; levelRand = LevelView.Build(srcRand, null, null, null, null); LevelView.BakeWorld = null; randCode = code;
            }
            src = srcRand; world = worldRand; level = levelRand;
            if (levelBig?.root) levelBig.root.SetActive(false); if (levelSmall?.root) levelSmall.root.SetActive(false); if (levelKho?.root) levelKho.root.SetActive(false);
            levelRand.root.SetActive(true);
            Mats.Backrooms(); if (camera) camera.backgroundColor = Cv.Hex(0xb3a55f);
            return true;
        }
        void BuildViews26() { v26?.Destroy(); v26 = new Views26(); v26.Build(G, world, null); }
        void TickViews26(float dt)
        {
            if (v26 == null || G == null) return;
            var viewer = G.player; if (replaying) viewer = G.chars.Find(c => c.monster);
            v26.Tick(G, dt, time, camera, viewer);
        }
        void ClearViews26() { v26?.Destroy(); v26 = null; }

        // ---------------- ghi ván offline để phát lại
        ReplayRec offRec; public string replayId;
        public bool ReplayReady => (offRec != null && offRec.frames.Count > 10) || (!string.IsNullOrEmpty(replayId) && Net.Http != null);
        void RecStep() { if (offRec != null && G != null && !demo && !replaying) offRec.Step(G); }

        // ---------------- phát lại: dựng bản sao ván, đưa ảnh chụp vào theo đồng hồ riêng (tạm dừng, tua x2 / x4), máy quay theo quái
        public bool replaying; public bool repPause; public float repSpeed = 1; double repT, repT0, repT1; List<string> repFrames; int repI; bool repLoading;
        public float RepProgress => repT1 > repT0 ? Mathf.Clamp01((float)((repT - repT0) / (repT1 - repT0))) : 0;
        public string RepTime => MathX.MMSS((float)(repT - repT0)) + " / " + MathX.MMSS((float)(repT1 - repT0));
        public void StartReplay()
        {
            if (repLoading) return;
            if (!online && offRec != null && offRec.frames.Count > 10) { PlayReplay(offRec.Text()); return; }
            if (string.IsNullOrEmpty(replayId) || Net.Http == null) { ui.Toast(UiKit.L("Bản ghi ván này không còn.", "This match's replay is gone.")); return; }
            StartCoroutine(Download(Net.Http + "/replay/" + replayId));
        }
        IEnumerator Download(string url)
        {
            repLoading = true; ui.Toast(UiKit.L("Đang tải bản ghi…", "Loading replay…"));
            byte[] data = null;
            for (int tries = 0; tries < 4 && data == null; tries++)
            {
                if (tries > 0) yield return new WaitForSecondsRealtime(1.2f); // máy chủ nén xong bản ghi sau vài trăm mili giây
                using (var r = UnityWebRequest.Get(url)) { r.timeout = 20; yield return r.SendWebRequest(); if (r.result == UnityWebRequest.Result.Success) data = r.downloadHandler.data; }
            }
            repLoading = false;
            if (data == null) { ui.Toast(UiKit.L("Không tải được bản ghi (chỉ giữ 30 phút sau ván).", "Couldn't load the replay (kept 30 minutes).")); yield break; }
            string text = null; try { text = ReplayRec.Gunzip(data); } catch (System.Exception e) { Debug.LogException(e); }
            if (text != null) PlayReplay(text); else ui.Toast(UiKit.L("Bản ghi bị hỏng.", "The replay is damaged."));
        }
        void PlayReplay(string text)
        {
            var lines = text.Split('\n'); if (lines.Length < 3 || !Json.TryParse(lines[0], out var io) || !(io is JObj init)) { ui.Toast(UiKit.L("Bản ghi bị hỏng.", "The replay is damaged.")); return; }
            repFrames = new List<string>(lines.Length); for (int i = 1; i < lines.Length; i++) if (lines[i].Length > 2) repFrames.Add(lines[i]);
            if (repFrames.Count < 2) return;
            double Gt(string f) { int k = f.IndexOf("\"gt\":"); if (k < 0) return 0; int e = f.IndexOf(',', k); double.TryParse(f.Substring(k + 5, e - k - 5), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var v); return v; }
            repT0 = Gt(repFrames[0]); repT1 = Gt(repFrames[repFrames.Count - 1]); repT = repT0; repI = 0; repPause = false; repSpeed = 1;
            bool wasOnline = online; Controls.Lock(false); ui.CloseChat();
            ClearMatch(); online = false; replayBack = wasOnline;
            if (!UseMap26(Json.S(init.GetValueOrDefault("map")), Json.S(init.GetValueOrDefault("code")))) UseMap(Json.S(init.GetValueOrDefault("map")) ?? "tam");
            RG = new RemoteGame(world, init) { replay = true, clock = () => repT }; G = RG.G; demo = false; replaying = true;
            foreach (var c in G.chars) AddView(c);
            props = new PropsView(); props.Build(G, world, null); BuildViews26();
            gore.world = world; gore.Clear(); bodiesV.Clear(); gore.SetLow(Prefs.LowGore);
            var mon = G.player ?? G.chars[0]; cam.spec = mon.id; cam.yaw = mon.yaw; cam.pitch = -0.25f; cam.dist = 5.2f; cam.init = false; cam.deathT = 0;
            FeedReplay(); state = St.Play; ui.Show("replay"); ui.RefreshReplay();
        }
        bool replayBack;
        void FeedReplay()
        {
            while (repI < repFrames.Count)
            {
                var f = repFrames[repI]; int k = f.IndexOf("\"gt\":"); int e = k >= 0 ? f.IndexOf(',', k) : -1; double gt = 0;
                if (k >= 0 && e > k) double.TryParse(f.Substring(k + 5, e - k - 5), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out gt);
                if (gt > repT + 0.3 && repI > 1) break;
                if (Json.TryParse(f, out var o) && o is JObj m) RG.OnSnapshot(m);
                repI++;
            }
        }
        void TickReplay(float dt)
        {
            if (!replaying || RG == null) return;
            if (!repPause) { repT += dt * repSpeed; if (repT >= repT1) { repT = repT1; repPause = true; } }
            FeedReplay(); RG.Tick(); Events();
            ui.TickReplay();
        }
        public void ReplayToggle() { if (repT >= repT1 - 0.05) { RestartReplay(); return; } repPause = !repPause; ui.RefreshReplay(); }
        public void ReplaySpeed() { repSpeed = repSpeed >= 4 ? 1 : repSpeed * 2; ui.RefreshReplay(); }
        void RestartReplay()
        {
            if (repFrames == null) return; var txt = new System.Text.StringBuilder(Json.Write(RG.init)).Append('\n'); foreach (var f in repFrames) txt.Append(f).Append('\n');
            PlayReplay(txt.ToString());
        }
        public void ExitReplay()
        {
            replaying = false; repFrames = null; RG = null;
            if (replayBack && ui.room != null) { BackToRoom(); return; }
            ToMenu();
        }

        // ---------------- số đo FPS gửi máy chủ (bản chơi thử): mỗi phút trong ván, kèm tên máy, hệ điều hành, chip đồ hoạ, RAM, mức hình, ping
        float teleT = 40, teleMin = 999, teleSum; int teleN;
        void TickTele(float dt)
        {
            if (!online || state != St.Play || !Net.LoggedIn || !Net.ready) return;
            float f = 1 / Mathf.Max(1e-4f, Time.unscaledDeltaTime); teleSum += f; teleN++;
            if (fpsAvg < teleMin) teleMin = fpsAvg;
            teleT -= dt; if (teleT > 0) return; teleT = 60;
            float avg = teleN > 0 ? teleSum / teleN : fpsAvg; teleSum = 0; teleN = 0;
            Net.Req("tele", new JObj { ["fps"] = (double)Mathf.Round(avg), ["fmin"] = (double)Mathf.Round(teleMin), ["ping"] = (double)Mathf.Round(Net.rtt), ["q"] = (double)Platform.CurQ, ["dev"] = SystemInfo.deviceModel, ["os"] = SystemInfo.operatingSystem, ["gpu"] = SystemInfo.graphicsDeviceName, ["mem"] = (double)SystemInfo.systemMemorySize, ["ver"] = Ui.Version, ["map"] = src?.id }, null, null);
            teleMin = 999;
        }
        // ---------------- mạng yếu: ping cao hoặc gói tới không đều thì hiện biểu tượng (hình vẫn mượt nhờ độ trễ tự nới)
        float weakT;
        void TickWeak(float dt)
        {
            bool weak = online && RG != null && state == St.Play && (Net.rtt > 220 || RG.jitter > 0.05f || RG.gapMax > 0.35f);
            weakT = weak ? Mathf.Min(3, weakT + dt) : Mathf.Max(0, weakT - dt * 0.5f);
            ui.SetWeakNet(weakT > 1.2f, Net.rtt);
        }
        // bản 26: hiệu ứng cho sự kiện mới (bụi gỗ, gạch vụn, khói, nước bắn); trả về true khi đã xử lý xong
        bool One26(Ev e, Char P)
        {
            if (One27(e, P)) return true;
            switch (e.type)
            {
                case "crate":
                    if (e.s == 4 && e.p.HasValue) { props?.Puff(e.p.Value, 0x9a7a52, 0.7f, 0.8f, 0.5f, 0.8f, 0.6f); if (P != null && V3.Dist(P.pos, e.p.Value) < 6) cam.shake = Mathf.Max(cam.shake, 0.15f); }
                    else if (e.s == 3 && P != null && e.id == P.id) cam.shake = Mathf.Max(cam.shake, 0.1f);
                    return true;
                case "thin":
                    if (e.p.HasValue) { props?.Puff(e.p.Value, 0xb8ad8a, 1.4f, 1.6f, 0.9f, 0.8f, 0.3f); Sfx.Play("wallbreak", e.p.Value); if (P != null && V3.Dist(P.pos, e.p.Value) < 9) cam.shake = Mathf.Max(cam.shake, 0.3f); }
                    return true;
                case "elev": if (e.p.HasValue) Sfx.Play("elev", e.p.Value); return true;
                case "hatch": if (e.p.HasValue) props?.Puff(e.p.Value, 0x6b6b5a, 0.6f, 0.6f, 0.5f, 0.6f, 0.8f); return true;
                case "card": return true;
                case "lock": if (e.p.HasValue) props?.Puff(e.p.Value.WithY(e.p.Value.y + 1.5f), 0xff3030, 0.4f, 0.4f, 0.5f, 0.7f, 0.4f); return true;
                case "haze": if (e.p.HasValue) Sfx.Play("hiss", e.p.Value); return true;
                case "splash": if (e.p.HasValue) { props?.Puff(e.p.Value, 0x8fb0c0, 0.35f, 0.25f, 0.35f, 0.5f, 0.5f); Sfx.Play("splash", e.p.Value); } return true;
                case "unstuck": if (e.p.HasValue) props?.Puff(e.p.Value, 0xffffff, 0.6f, 1.2f, 0.5f, 0.5f, 0.8f); return true;
            }
            return false;
        }
    }
}
