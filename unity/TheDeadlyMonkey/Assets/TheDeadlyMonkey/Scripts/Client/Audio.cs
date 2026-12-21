// Âm thanh: tệp thật trong Resources/snd (gầm, hét, chém, xé, tim đập, nhạc nền, bước chân, cửa, chuông)
// và các tiếng tự tổng hợp như bản web (audio.js): thịt rách, xương gãy, máu bắn, tiếng thét, gầm gừ, tiếng vọng hành lang.
// Tiếng tổng hợp được "vẽ" ra mảng mẫu rồi phát bằng AudioClip. Âm lượng theo khoảng cách giống bản web.
using System.Collections.Generic;
using UnityEngine;
using TDM.Core;

namespace TDM.Client
{
    public static class Sfx
    {
        public static void Play(string n) => AudioMgr.I?.Play(n, null);
        public static void Play(string n, V3 p) => AudioMgr.I?.Play(n, p);
        public static void Play(string n, Vector3 unityPos) => AudioMgr.I?.Play(n, Cv.V(unityPos));
    }

    public class AudioMgr : MonoBehaviour
    {
        public static AudioMgr I;
        public V3 listener; public float listenerYaw, vol = 0.8f, music = 0.5f;
        // bản 12: âm thanh 3D. Blocked(nguồn, tai) = có tường chắn giữa: tiếng bị bóp nghẹt (lọc trầm) và nhỏ đi.
        public static System.Func<V3, V3, bool> Blocked;
        float nextPan; bool nextMuff; GameObject muffGo; readonly Stack<AudioSource> poolM = new Stack<AudioSource>();
        const int SR = 44100;
        readonly Dictionary<string, AudioClip> snd = new Dictionary<string, AudioClip>();
        static readonly string[] LIST = { "roar", "scream", "hit", "draw", "split", "heart", "music", "steps", "door", "bell0", "bell1",
            // tiếng Thắng gửi ngày 18/12: ném đập tường/sàn, khỉ con hét lúc bị cầm (đã nối dài), quái gầm, tan xác, chém
            "thrown", "cubheld", "roar2", "gore", "chop" };
        const int STEP_SOFT = 6, STEP_ALL = 9;
        class Voice { public AudioSource src; public double start, end; public float v, fo; public bool music, muff; }
        readonly List<Voice> voices = new List<Voice>(); readonly Stack<AudioSource> pool = new Stack<AudioSource>();
        AudioSource track, heartSrc, hum, drone, wind; float lvlS, heart, nextAmb, nextGrowl, droneV, humV; bool lastMenu = true;

        // bản 36: tiếng nền của map (vòng lặp 20 giây từ gói vũ khí): thay tiếng ù đèn tự tạo; null = tiếng ù tự tạo
        AudioClip humSynth; string ambNow; float humGain = 1;
        public static bool Bo; // bản 43: đang ở map Mất Điện
        public void SetAmbient(string name)
        {
            if (name == ambNow || hum == null) return; ambNow = name;
            if (!humSynth) humSynth = hum.clip;
            var c = string.IsNullOrEmpty(name) ? null : Resources.Load<AudioClip>("snd/amb/" + name);
            hum.clip = c ? c : humSynth; humGain = c ? 0.35f : 1; hum.loop = true; hum.Play();
        }
        public static AudioMgr Create()
        {
            if (I) return I; var go = new GameObject("audio"); DontDestroyOnLoad(go); I = go.AddComponent<AudioMgr>(); I.Init(); return I;
        }
        void Init()
        {
            foreach (var n in LIST) { var c = Resources.Load<AudioClip>("snd/" + n); if (c) snd[n] = c; }
            if (snd.TryGetValue("music", out var m)) { track = Loop(m, 0); }
            if (snd.TryGetValue("heart", out var h)) { heartSrc = Loop(h, 0); }
            // tiếng ù đèn tuýp, nền trầm căng thẳng, gió lùa (vòng lặp 4 giây)
            hum = Loop(Clip("hum", Render(4, o => { foreach (var (f, a) in new[] { (120f, 1f), (240f, 0.5f), (360f, 0.22f), (600f, 0.08f) }) Osc(o, 0, 4, f, f, W.Sine, a * 0.05f); })), 0);
            drone = Loop(Clip("drone", Render(4, o =>
            {
                var tmp = new float[o.Length]; foreach (var f in new[] { 55f, 55.75f, 82.5f }) Osc(tmp, 0, 4, f, f, W.Saw, 1);
                var bq = new Biquad(); bq.Set(FT.Low, 240, 0.7f); for (int i = 0; i < o.Length; i++) o[i] = bq.Run(tmp[i]);
            })), 0);
            wind = Loop(Clip("wind", Render(4, o => { var bq = new Biquad(); bq.Set(FT.Low, 380, 0.7f); for (int i = 0; i < o.Length; i++) o[i] = bq.Run(Random.value * 2 - 1) * 0.035f; })), 0);
            // bản 48: tiếng rùng rợn nền và tiếng gừ của quái tổng hợp sẵn vài bản lúc mở game; trước đây tổng hợp ngay trong ván (giật 22–37 ms mỗi lần)
            for (int i = 0; i < 6; i++) { var d = Ambient(1f); if (d.Length > 0) ambCache.Add(Clip("ambc", d)); }
            for (int i = 0; i < 4; i++) { var d = Render(2, o => Growl(o, 0, GROWL_A)); if (d.Length > 0) growlCache.Add(Clip("ambc", d)); }
        }
        const float GROWL_A = 0.24f; readonly List<AudioClip> ambCache = new List<AudioClip>(), growlCache = new List<AudioClip>();
        void PlayCached(List<AudioClip> l, float g)
        {
            if (l.Count == 0) return; var c = l[Random.Range(0, l.Count)];
            var s = Src(); s.clip = c; s.volume = g; s.pitch = 1; s.time = 0; s.Play();
            voices.Add(new Voice { src = s, start = AudioSettings.dspTime, end = AudioSettings.dspTime + c.samples / (double)SR + 0.02, v = g, fo = 0, muff = nextMuff });
        }
        AudioSource Loop(AudioClip c, float v) { var s = gameObject.AddComponent<AudioSource>(); s.clip = c; s.loop = true; s.volume = v; s.playOnAwake = false; s.spatialBlend = 0; s.Play(); return s; }
        // bản 27: tiếng tự tổng hợp được giữ lại theo (tên, độ to làm tròn 1/8, 2 biến thể) thay vì tổng hợp lại mỗi bước chân
        readonly Dictionary<string, AudioClip> synthCache = new Dictionary<string, AudioClip>();
        // bản 48: giữ theo (tên, 2 biến thể) ở độ to tối đa, độ to thật chỉnh bằng âm lượng nguồn: ít bản phải tổng hợp hơn 8 lần,
        // và các tiếng hay gặp trong ván được tổng hợp sẵn dần dần lúc ở menu (trước đây tổng hợp ngay lúc có sự kiện: giật)
        void PlaySynth(string n, float v)
        {
            int q = Mathf.Clamp(Mathf.RoundToInt(v * 8), 1, 8);
            var clip = SynthClip(n, Random.Range(0, 2)); if (!clip) return;
            float g = 0.8f * q / 8f;
            var s = Src(); s.clip = clip; s.volume = g; s.pitch = 1; s.time = 0; s.Play();
            voices.Add(new Voice { src = s, start = AudioSettings.dspTime, end = AudioSettings.dspTime + clip.samples / (double)SR + 0.02, v = g, fo = 0, muff = nextMuff });
        }
        AudioClip SynthClip(string n, int variant)
        {
            string key = n + "#" + variant;
            if (synthCache.TryGetValue(key, out var clip)) return clip;
            var data = Synth(n, 1f); if (data == null || data.Length == 0) { synthCache[key] = null; return null; }
            clip = Clip("sfxc", data); synthCache[key] = clip; return clip;
        }
        static readonly string[] WARM = { "hit", "grab", "free", "leap", "push", "climb", "swipe", "slash", "lunge", "roar", "stun", "hitcub", "thump", "split", "bite",
            "pick", "coin", "bank", "work", "task", "locker", "break", "shoot", "out", "emote", "flash", "smoke", "bandage", "infect", "escape", "gate", "bell" };
        int warmI;
        void WarmSynth()
        {
            if (!lastMenu || warmI >= WARM.Length * 2) return; // chỉ làm lúc ở menu, mỗi khung một tiếng
            int i = warmI++; SynthClip(WARM[i / 2], i % 2);
        }
        // bản 48: nạp sẵn tiếng tệp của map (Mất Điện, Vượt nước) và tiếng vũ khí của các nhân vật lúc dựng ván; trước đây nạp + giải nén lần đầu phát (giật tới ~40 ms)
        public void Preload(string mapId, IEnumerable<string> weapSounds)
        {
            void Load(string key, string path) { if (snd.ContainsKey(key)) return; var c = Resources.Load<AudioClip>(path); if (!c) return; snd[key] = c; if (c.loadState != AudioDataLoadState.Loaded) c.LoadAudioData(); }
            if (mapId == "blackout") foreach (var f in new[] { "lift", "cage", "alarm", "gate", "escape", "power", "open", "close", "check" }) Load("bo_" + f, "snd/bo/" + f);
            else foreach (var f in new[] { "lift", "cage", "alarm", "check" }) Load("bo_" + f, "snd/bo/" + f);
            if (mapId == "undertow") foreach (var f in new[] { "splash1", "splash2", "splash3", "wade1", "wade2", "wade3", "finish" }) Load("uw_" + f, "snd/uw/" + f);
            if (weapSounds != null) foreach (var w in weapSounds) if (!string.IsNullOrEmpty(w)) foreach (var sfx in new[] { "_atk", "_hit", "_equip" }) Load("w_" + w + sfx, "snd/weap/" + w + sfx);
        }
        static AudioClip Clip(string n, float[] d) { var c = AudioClip.Create(n, Mathf.Max(1, d.Length), 1, SR, false); c.SetData(d, 0); return c; }
        public void SetVol(float v) { vol = v; AudioListener.volume = v; }
        // khỉ con đang bị cầm: hét liên tục (lặp tiếng đã nối dài), to nhỏ theo khoảng cách; v = 0 thì tắt dần
        // bản 39: mỗi lần bị tóm chỉ hét một lần (không lặp lại suốt lúc bị cầm); thả ra rồi bị tóm lại mới hét tiếp
        AudioSource heldSrc; float heldV; bool heldOn;
        public void Held(float v)
        {
            if (heldSrc == null) { if (v <= 0 || !snd.TryGetValue("cubheld", out var c)) return; heldSrc = Loop(c, 0); heldSrc.loop = false; }
            heldV = Mathf.MoveTowards(heldV, v, Time.unscaledDeltaTime * (v > heldV ? 6 : 2.5f));
            heldSrc.volume = heldV * 0.85f;
            if (v <= 0.001f) { heldOn = false; if (heldV <= 0.001f && heldSrc.isPlaying) heldSrc.Stop(); }
            else if (!heldOn) { heldOn = true; heldSrc.time = 0; heldSrc.Play(); }
        }
        public void SetMusic(float v) { music = v; }

        // mức nguy hiểm 0..1: quái càng gần càng to tiếng tim đập
        public void Tension(float level, bool inMenu, bool holdQuiet = false)
        {
            float t = Time.unscaledTime;
            if (inMenu != lastMenu) lastMenu = inMenu;
            lvlS += ((inMenu ? 0 : level) - lvlS) * 0.04f;
            droneV = Mathf.Lerp(droneV, inMenu ? 0.006f : 0.012f + level * 0.04f, 0.04f); humV = Mathf.Lerp(humV, inMenu ? 0 : 0.5f, 0.02f);
            float mus = music * 0.5f;
            drone.volume = droneV * 6 * mus; hum.volume = humV * mus * humGain; wind.volume = mus;
            if (track) track.volume = Mathf.Min(1, mus * 1.5f);
            heart = inMenu ? 0 : level;
            if (heartSrc) { heartSrc.volume = Mathf.Lerp(heartSrc.volume, heart > 0.3f ? (0.25f + (heart - 0.3f) / 0.7f * 0.85f) * 0.8f : 0, 0.08f); heartSrc.pitch = Mathf.Lerp(heartSrc.pitch, 0.9f + heart * 0.45f, 0.05f); }
            if (!inMenu)
            {
                if (nextAmb == 0) nextAmb = t + 4 + Random.value * 5;
                if (t > nextAmb) { nextAmb = t + 7 + Random.value * 11; nextMuff = false; nextPan = 0; PlayCached(ambCache, 0.5f + Random.value * 0.5f); }
                if (level > 0.55f && t > nextGrowl && !holdQuiet) // đang có khỉ bị cầm gần tai: không gầm, chỉ nghe tiếng hét
                {
                    nextGrowl = t + 3.5f + Random.value * 4;
                    if (snd.ContainsKey("roar") && Random.value < 0.6f) Sample("roar", 0.18f + level * 0.25f, at: Random.value * 3, dur: 1.6f + Random.value, rate: 0.9f + Random.value * 0.15f);
                    else { nextMuff = false; nextPan = 0; PlayCached(growlCache, 0.8f * (0.12f + level * 0.12f) / GROWL_A); }
                }
            }
            else nextAmb = 0;
        }

        public void Play(string n, V3? p, float gain = 1)
        {
            float v = gain; nextPan = 0; nextMuff = false;
            if (p.HasValue)
            {
                var q = p.Value; float range = n == "mstep" ? 46 : 30;
                float dx = q.x - listener.x, dz = q.z - listener.z, d = Mathf.Sqrt(Sq(dx) + Sq((q.y - listener.y) * 0.5f) + Sq(dz)); v = gain * Mathf.Clamp01(1.15f - d / range); if (v < 0.03f) return;
                // trái / phải theo hướng máy quay (toạ độ luật chơi: phải = (-cos yaw, sin yaw))
                if (d > 1.2f)
                {
                    // bản 27: trái / phải rõ hơn (tới 100%), tiếng sau lưng nhỏ hơn một chút để phân biệt trước / sau khi đeo tai nghe
                    float hl = Mathf.Max(0.001f, Mathf.Sqrt(dx * dx + dz * dz)), rx = -Mathf.Cos(listenerYaw), rz = Mathf.Sin(listenerYaw);
                    nextPan = Mathf.Clamp((dx * rx + dz * rz) / hl, -1, 1) * Mathf.Clamp01(d / 5);
                    float fwd = (dx * Mathf.Sin(listenerYaw) + dz * Mathf.Cos(listenerYaw)) / hl; if (fwd < -0.3f) v *= 0.8f;
                }
                if (d > 2.5f && Blocked != null && Blocked(q, listener)) { nextMuff = true; v *= 0.55f; }
            }
            if (!SampleSfx(n, v)) PlaySynth(n, v);
            nextPan = 0; nextMuff = false;
        }
        static float Sq(float x) => x * x;
        static float rnd(float a, float b) => a + Random.value * (b - a);
        void PlayData(float[] d, float g) { if (d.Length == 0) return; var c = Clip("sfx", d); var s = Src(); s.clip = c; s.volume = g; s.pitch = 1; s.time = 0; s.Play(); voices.Add(new Voice { src = s, start = AudioSettings.dspTime, end = AudioSettings.dspTime + d.Length / (double)SR + 0.02, v = g, fo = 0, muff = nextMuff }); }
        AudioSource Src()
        {
            AudioSource s;
            if (nextMuff)
            {
                // nguồn bị tường chắn: mỗi nguồn nằm trên một vật con riêng có bộ lọc trầm.
                // Unity chỉ cho gắn bộ lọc sau khi vật đã có AudioSource, nên thêm nguồn trước rồi mới thêm bộ lọc.
                if (poolM.Count > 0) s = poolM.Pop();
                else
                {
                    if (!muffGo) { muffGo = new GameObject("muffled"); muffGo.transform.SetParent(transform, false); }
                    var go = new GameObject("m"); go.transform.SetParent(muffGo.transform, false);
                    s = go.AddComponent<AudioSource>();
                    var lp = go.AddComponent<AudioLowPassFilter>(); if (lp) { lp.cutoffFrequency = 750; lp.lowpassResonanceQ = 1; }
                }
            }
            else s = pool.Count > 0 ? pool.Pop() : gameObject.AddComponent<AudioSource>();
            s.loop = false; s.playOnAwake = false; s.spatialBlend = 0; s.panStereo = nextPan; return s;
        }

        // phát một tệp: at = giây bắt đầu, dur = độ dài (tự nhỏ dần ở cuối), rate = tốc độ phát
        bool Sample(string n, float v, float at = 0, float dur = -1, float rate = 1, float delay = 0)
        {
            if (!snd.TryGetValue(n, out var c)) return false;
            at = Mathf.Min(at, Mathf.Max(0, c.length - 0.05f)); float len = Mathf.Min(dur < 0 ? c.length - at : dur, c.length - at) / rate;
            var s = Src(); s.clip = c; s.pitch = rate; s.volume = 0; s.time = at;
            double st = AudioSettings.dspTime + delay; s.PlayScheduled(st);
            voices.Add(new Voice { src = s, start = st, end = st + len, v = v * 0.8f, fo = Mathf.Min(0.4f, len * 0.3f), muff = nextMuff });
            return true;
        }
        void Update()
        {
            WarmSynth();
            double now = AudioSettings.dspTime;
            for (int i = voices.Count - 1; i >= 0; i--)
            {
                var w = voices[i];
                if (now >= w.end || !w.src) { if (w.src) { w.src.Stop(); if (w.src.clip && w.src.clip.name == "sfx") Destroy(w.src.clip); w.src.clip = null; w.src.panStereo = 0; (w.muff ? poolM : pool).Push(w.src); } voices.RemoveAt(i); continue; }
                if (w.fo <= 0) continue;
                float g = (float)Mathf.Clamp01((float)((now - w.start) / 0.012)); if (now > w.end - w.fo) g = Mathf.Min(g, (float)((w.end - now) / w.fo));
                w.src.volume = w.v * g;
            }
        }
        // các tiếng có tệp thật; trả về false để dùng tiếng tự tổng hợp
        bool SampleSfx(string n, float v)
        {
            // bản 36: tiếng riêng của vũ khí mới (w_<mã>_atk / _hit / _equip), nạp lần đầu dùng
            if (n.StartsWith("w_"))
            {
                if (!snd.ContainsKey(n)) { var wc = Resources.Load<AudioClip>("snd/weap/" + n.Substring(2)); if (!wc) return false; snd[n] = wc; }
                return Sample(n, Mathf.Max(v, 0.3f));
            }
            // bản 42: tiếng nước của gói Undertow MAX (Resources/snd/uw, 3 biến thể)
            if (n == "splash" || n == "wade" || n == "finish")
            {
                string f = n == "finish" ? "finish" : n + Random.Range(1, 4), key = "uw_" + f;
                if (!snd.ContainsKey(key)) { var uc = Resources.Load<AudioClip>("snd/uw/" + f); if (!uc) return false; snd[key] = uc; }
                return Sample(key, Mathf.Max(v, n == "wade" ? 0.2f : 0.35f));
            }
            // bản 43: tiếng của gói map Mất Điện (Resources/snd/bo): lối tắt của quái, lồng, cổng, trạm điện, tủ, thoát
            if (Bo || n == "lift" || n == "liftgo" || n == "cage" || n == "alarm")
            {
                string f = n == "lift" ? "lift" : n == "cage" ? "cage" : n == "alarm" ? "alarm" : n == "gate" ? "gate" : n == "escape" ? "escape" : n == "task" ? "power" : n == "locker" ? (Random.value < 0.5f ? "open" : "close") : n == "liftgo" ? "check" : null;
                if (f != null)
                {
                    string key = "bo_" + f;
                    if (!snd.ContainsKey(key)) { var bc = Resources.Load<AudioClip>("snd/bo/" + f); if (!bc) return false; snd[key] = bc; }
                    return Sample(key, Mathf.Max(v, 0.35f));
                }
            }
            switch (n)
            {
                case "roar": return snd.ContainsKey("roar2") ? Sample("roar2", Mathf.Max(v, 0.3f)) : Sample("roar", Mathf.Max(v, 0.25f));
                // khỉ bị ném rơi xuống sàn (còn sống)
                case "throwland": return Sample("thrown", 0.85f * Mathf.Max(v, 0.3f));
                // đập nát vào tường / xuống sàn: tiếng va đập + tiếng tan xác
                case "wallsplat": case "floorsplat":
                    if (!snd.ContainsKey("thrown")) return false;
                    Sample("thrown", Mathf.Max(v, 0.4f)); Sample("gore", 0.85f * Mathf.Max(v, 0.35f), delay: 0.04f); return true;
                case "crush":
                    if (!snd.ContainsKey("gore")) return false;
                    Sample("gore", Mathf.Max(v, 0.4f)); Sample("scream", 0.45f * Mathf.Max(v, 0.3f), at: rnd(0, 3), dur: 1.2f); return true;
                case "rip":
                    if (snd.ContainsKey("gore")) { Sample("gore", Mathf.Max(v, 0.45f)); Sample("split", 0.6f * Mathf.Max(v, 0.4f), delay: 0.1f); Sample("scream", 0.6f * Mathf.Max(v, 0.3f), dur: 2.6f, delay: 0.3f); return true; }
                    if (!snd.ContainsKey("split")) return false;
                    Sample("split", Mathf.Max(v, 0.4f)); Sample("hit", 0.7f * Mathf.Max(v, 0.3f), dur: 1.2f, delay: 0.05f);
                    Sample("scream", 0.75f * Mathf.Max(v, 0.3f), dur: 3.2f, delay: 0.35f);
                    PlayData(Render(1.2f, o => Splat(o, 0.5f, 0.35f * Mathf.Max(v, 0.3f))), 0.8f); return true;
                case "hitcub": return snd.ContainsKey("chop") ? Sample("chop", Mathf.Max(v, 0.4f)) : Sample("hit", Mathf.Max(v, 0.35f), dur: 1.6f);
                case "split":
                    if (snd.ContainsKey("gore")) { Sample("gore", Mathf.Max(v, 0.45f), delay: 0.05f); Sample("scream", 0.5f * Mathf.Max(v, 0.3f), dur: 2.2f, delay: 0.35f); return true; }
                    if (!snd.ContainsKey("split")) return false; Sample("split", Mathf.Max(v, 0.4f)); Sample("scream", 0.6f * Mathf.Max(v, 0.3f), dur: 2.6f, delay: 0.3f); return true;
                case "slash": return Sample("draw", 0.9f * v, rate: rnd(1, 1.15f));
                case "gate": return Sample("door", 1);
                case "bell":
                    {
                        var ok = new List<string>(); if (snd.ContainsKey("bell0")) ok.Add("bell0"); if (snd.ContainsKey("bell1")) ok.Add("bell1");
                        if (ok.Count == 0) return false; return Sample(ok[Random.Range(0, ok.Count)], 0.95f, dur: 5);
                    }
                case "push": return Sample("steps", 0.42f * v, at: Random.Range(0, STEP_SOFT) * 0.5f, dur: 0.32f, rate: rnd(0.95f, 1.12f));
                case "mstep": return Sample("steps", 1.0f * Mathf.Max(v, 0.2f), at: Random.Range(STEP_SOFT, STEP_ALL) * 0.5f, dur: 0.42f, rate: rnd(0.5f, 0.58f));
                case "step": return Sample("steps", 0.75f * v, at: Random.Range(STEP_SOFT, STEP_ALL) * 0.5f, dur: 0.34f, rate: rnd(0.68f, 0.8f));
                case "scream": return Sample("scream", 0.6f * v, at: rnd(0, 4), dur: 2.4f);
            }
            return false;
        }

        // ================= bộ tổng hợp
        enum W { Sine, Saw, Square, Tri }
        enum FT { Low, High, Band }
        class Biquad
        {
            float b0, b1, b2, a1, a2, x1, x2, y1, y2;
            public void Set(FT t, float f, float q)
            {
                f = Mathf.Clamp(f, 10, SR * 0.45f); float w = 2 * Mathf.PI * f / SR, cs = Mathf.Cos(w), al = Mathf.Sin(w) / (2 * Mathf.Max(0.0001f, q)), a0 = 1 + al;
                switch (t)
                {
                    case FT.Low: b0 = (1 - cs) / 2; b1 = 1 - cs; b2 = b0; break;
                    case FT.High: b0 = (1 + cs) / 2; b1 = -(1 + cs); b2 = b0; break;
                    default: b0 = al; b1 = 0; b2 = -al; break;
                }
                a1 = -2 * cs; a2 = 1 - al; b0 /= a0; b1 /= a0; b2 /= a0; a1 /= a0; a2 /= a0;
            }
            public float Run(float x) { float y = b0 * x + b1 * x1 + b2 * x2 - a1 * y1 - a2 * y2; x2 = x1; x1 = x; y2 = y1; y1 = y; return y; }
        }
        static float[] Render(float secs, System.Action<float[]> f) { var o = new float[(int)(secs * SR)]; f(o); return Trim(o); }
        static float[] Trim(float[] o) { int n = o.Length; while (n > 0 && Mathf.Abs(o[n - 1]) < 1e-5f) n--; if (n == o.Length) return o; var r = new float[n]; System.Array.Copy(o, r, n); return r; }
        static float Wave(W w, float ph)
        {
            ph -= Mathf.Floor(ph);
            switch (w) { case W.Saw: return 2 * ph - 1; case W.Square: return ph < 0.5f ? 1 : -1; case W.Tri: return 4 * Mathf.Abs(ph - 0.5f) - 1; default: return Mathf.Sin(ph * Mathf.PI * 2); }
        }
        static float ExpR(float v0, float v1, float u) => v0 * Mathf.Pow(v1 / v0, Mathf.Clamp01(u));
        // dao động: f trượt mũ tới f2, tiếng lên trong 10 ms rồi tắt dần theo hàm mũ (như tone() bản web)
        static void Osc(float[] o, float t, float d, float f, float f2, W w, float a, bool envelope = false)
        {
            int s0 = (int)(t * SR), n = (int)(d * SR); float ph = Random.value;
            for (int i = 0; i < n && s0 + i < o.Length; i++)
            {
                float u = i / (float)SR, fr = f2 > 0 && f2 != f ? ExpR(f, Mathf.Max(20, f2), u / d) : f; ph += fr / SR;
                float g = a; if (envelope) g = u < 0.01f ? ExpR(0.0001f, Mathf.Max(0.0002f, a), u / 0.01f) : ExpR(Mathf.Max(0.0002f, a), 0.0001f, (u - 0.01f) / (d - 0.01f));
                if (s0 + i >= 0) o[s0 + i] += Wave(w, ph) * g;
            }
        }
        static void Tone(float[] o, float t, float d, W w, float a, float f, float f2 = 0) => Osc(o, t, d, f, f2, w, a, true);
        // tiếng ồn lọc: tần số lọc trượt mũ tới f2, tiếng to a rồi tắt dần theo hàm mũ
        static void Nz(float[] o, float t, float d, float a, float f, float q, FT type = FT.Band, float f2 = 0)
        {
            int s0 = (int)(t * SR), n = (int)(d * SR); var bq = new Biquad(); bq.Set(type, f, q);
            for (int i = 0; i < n && s0 + i < o.Length; i++)
            {
                float u = i / (float)SR; if (f2 > 0 && (i & 63) == 0) bq.Set(type, ExpR(f, f2, u / d), q);
                o[s0 + i] += bq.Run(Random.value * 2 - 1) * ExpR(Mathf.Max(0.0001f, a), 0.0001f, u / d);
            }
        }
        // thịt bị xé: tiếng ồn lọc dải quét lên, nhịp rách lởm chởm
        static void Tear(float[] o, float t, float d, float a)
        {
            int s0 = (int)(t * SR), n = (int)((d + 0.05f) * SR); var bp = new Biquad(); var lp = new Biquad(); lp.Set(FT.Low, 300, 0.7f);
            var ks = new List<(float t, float g)> { (0, 0.0001f) }; float k = 0; while (k < d) { float st = 0.02f + Random.value * 0.045f; ks.Add((k + st * 0.3f, a * (0.35f + Random.value * 0.65f))); ks.Add((k + st, a * 0.08f)); k += st; }
            int ki = 0;
            for (int i = 0; i < n && s0 + i < o.Length; i++)
            {
                float u = i / (float)SR;
                if ((i & 63) == 0) bp.Set(FT.Band, u < d * 0.7f ? ExpR(450, 2600, u / (d * 0.7f)) : ExpR(2600, 900, (u - d * 0.7f) / (d * 0.3f)), 2.2f);
                while (ki < ks.Count - 2 && u > ks[ki + 1].t) ki++;
                float g; if (u >= k) g = ExpR(Mathf.Max(0.0001f, ks[ks.Count - 1].g), 0.0001f, (u - k) / 0.05f);
                else { var A = ks[ki]; var B = ks[Mathf.Min(ki + 1, ks.Count - 1)]; g = Mathf.Lerp(A.g, B.g, B.t > A.t ? (u - A.t) / (B.t - A.t) : 1); }
                float x = Random.value * 2 - 1; o[s0 + i] += (bp.Run(x) + lp.Run(x) * 1.2f) * g;
            }
        }
        // xương gãy: tiếng tách ngắn, khô
        static void Crack(float[] o, float t, float a) { Nz(o, t, 0.03f + Random.value * 0.03f, a, 1800 + Random.value * 1500, 0.7f, FT.High); Tone(o, t, 0.05f, W.Square, a * 0.3f, 180 + Random.value * 120, 80); }
        // máu bắn tung toé: tiếng ướt trầm
        static void Splat(float[] o, float t, float a) { Nz(o, t, 0.3f, a, 1600, 4, FT.Low, 220); for (int i = 0; i < 5; i++) Tone(o, t + 0.05f + Random.value * 0.3f, 0.05f, W.Sine, a * 0.12f, 900 + Random.value * 900, 300); }
        // tiếng thét: răng cưa rung, lọc qua ba khoang miệng "aaa"
        static void Scream(float[] o, float t, float a, float f0, float d)
        {
            int s0 = (int)(t * SR), n = (int)(d * SR); float ph = 0, lf = 7 + Random.value * 3, lp = 0;
            var bs = new[] { new Biquad(), new Biquad(), new Biquad() }; bs[0].Set(FT.Band, 950, 6); bs[1].Set(FT.Band, 1500, 8); bs[2].Set(FT.Band, 2900, 10); var ks = new[] { 1f, 0.6f, 0.25f };
            for (int i = 0; i < n && s0 + i < o.Length; i++)
            {
                float u = i / (float)SR; float fr = u < d * 0.25f ? Mathf.Lerp(f0 * 0.8f, f0 * 1.15f, u / (d * 0.25f)) : Mathf.Lerp(f0 * 1.15f, f0 * 0.7f, (u - d * 0.25f) / (d * 0.75f));
                lp += lf / SR; fr += Mathf.Sin(lp * Mathf.PI * 2) * f0 * 0.04f; ph += fr / SR; float x = Wave(W.Saw, ph), y = 0;
                for (int j = 0; j < 3; j++) y += bs[j].Run(x) * ks[j] * 2.2f;
                float g = u < 0.04f ? ExpR(0.0001f, a, u / 0.04f) : u < d * 0.7f ? a : ExpR(a, 0.0001f, (u - d * 0.7f) / (d * 0.3f));
                o[s0 + i] += y * g;
            }
        }
        // quái gầm gừ trong cổ họng
        static void Growl(float[] o, float t, float a)
        {
            float d = 0.9f + Random.value * 0.8f, f0 = 62 + Random.value * 14, am = 22 + Random.value * 10, ph = 0; int s0 = (int)(t * SR), n = (int)(d * SR);
            var lp = new Biquad(); lp.Set(FT.Low, 520, 3);
            for (int i = 0; i < n && s0 + i < o.Length; i++)
            {
                float u = i / (float)SR; ph += Mathf.Lerp(f0, 50, u / d) / SR;
                float g = (u < 0.15f ? a * u / 0.15f : a * (1 - (u - 0.15f) / (d - 0.15f))) + Mathf.Sin(u * am * Mathf.PI * 2) * a * 0.6f;
                o[s0 + i] += lp.Run(Wave(W.Saw, ph)) * g;
            }
            Nz(o, t, d, a * 0.35f, 420, 2, FT.Band, 260);
        }
        static void Saw(float[] o, float t, float v)
        {
            int n = (int)(0.75f * SR); var bp = new Biquad(); bp.Set(FT.Band, 2200, 1.2f); float ph = 0;
            for (int i = 0; i < n; i++)
            {
                float u = i / (float)SR, f = u < 0.25f ? Mathf.Lerp(520, 980, u / 0.25f) : Mathf.Lerp(980, 860, (u - 0.25f) / 0.45f); ph += f / SR;
                float env = u < 0.05f ? 0.09f * v * u / 0.05f : ExpR(0.09f * v, 0.0001f, (u - 0.05f) / 0.7f);
                float g = env + Wave(W.Square, u * 37) * 0.4f * env;
                o[i] += bp.Run(Wave(W.Saw, ph)) * g;
            }
            Nz(o, t, 0.6f, 0.06f * v, 5000, 2);
        }
        // tiếng động văng vẳng: thét xa, thì thầm, sắt kẽo kẹt, gõ tường, tiếng khóc (đi qua lọc trầm và tiếng vọng)
        static float[] Ambient(float a)
        {
            var o = new float[SR * 5]; float r = Random.value;
            if (r < 0.22f) Scream(o, 0, 0.07f, 600 + Random.value * 300, 1.4f);
            else if (r < 0.42f) { float t0 = 0; for (int i = 0; i < 9; i++) { t0 += 0.13f + Random.value * 0.12f; var bq = new Biquad(); bq.Set(FT.Band, 1800 + Random.value * 1800, 5); int s0 = (int)(t0 * SR); for (int j = 0; j < 0.2f * SR; j++) { float u = j / (float)SR; float g = u < 0.04f ? 0.06f * u / 0.04f : ExpR(0.06f, 0.0001f, (u - 0.04f) / 0.11f); o[s0 + j] += bq.Run(Random.value * 2 - 1) * g; } } }
            else if (r < 0.62f)
            {
                float f0 = 160 + Random.value * 80, f1 = 110 + Random.value * 60, ph = 0; var bq = new Biquad(); bq.Set(FT.Band, 900, 9);
                for (int i = 0; i < 2.3f * SR; i++) { float u = i / (float)SR; ph += (Mathf.Lerp(f0, f1, u / 2.2f) + Mathf.Sin(u * 13 * Mathf.PI * 2) * 25) / SR; float g = u < 0.5f ? 0.09f * u / 0.5f : 0.09f * (1 - (u - 0.5f) / 1.8f); o[i] += bq.Run(Wave(W.Saw, ph)) * Mathf.Max(0, g); }
            }
            else if (r < 0.8f) for (int i = 0; i < 3; i++) { Tone(o, i * 0.42f, 0.18f, W.Sine, 0.35f, 90, 55); Nz(o, i * 0.42f, 0.12f, 0.25f, 500, 0.7f, FT.Low); }
            else for (int i = 0; i < 4; i++) Scream(o, i * 0.55f, 0.035f, 520 + Random.value * 60, 0.35f);
            var lp = new Biquad(); lp.Set(FT.Low, 1300, 0.7f); int dl = (int)(0.36f * SR); var e = new Biquad(); e.Set(FT.Low, 1800, 0.7f);
            for (int i = 0; i < o.Length; i++) o[i] = lp.Run(o[i]) * a;
            for (int i = dl; i < o.Length; i++) o[i] += e.Run(o[i - dl]) * 0.32f;
            return Trim(o);
        }
        static float[] Synth(string n, float v)
        {
            switch (n)
            {
                // bản 11
                case "flash": return Render(0.35f, o => { Tone(o, 0, 0.05f, W.Square, 0.06f * v, 2400, 1800); Nz(o, 0, 0.12f, 0.12f * v, 5000, 1, FT.High); Tone(o, 0.02f, 0.25f, W.Sine, 0.08f * v, 1600, 3200); });
                case "smoke": return Render(1.6f, o => { Tone(o, 0, 0.06f, W.Square, 0.06f * v, 900, 600); Nz(o, 0.05f, 1.4f, 0.16f * v, 1200, 0.7f, FT.Band, 1800); });
                case "bandage": return Render(0.7f, o => { for (int i = 0; i < 4; i++) Nz(o, i * 0.14f, 0.1f, 0.08f * v, 3500, 2, FT.Band, 1500); Tone(o, 0.55f, 0.12f, W.Tri, 0.08f * v, 660, 880); });
                case "locker": return Render(0.6f, o => { Tone(o, 0, 0.35f, W.Saw, 0.05f * v, 420, 260); Nz(o, 0, 0.25f, 0.14f * v, 900, 2, FT.Band, 700); Tone(o, 0.3f, 0.2f, W.Square, 0.09f * v, 140, 90); Nz(o, 0.3f, 0.12f, 0.2f * v, 600, 1, FT.Low); });
                case "ping": return Render(0.5f, o => { Tone(o, 0, 0.12f, W.Tri, 0.12f, 1175); Tone(o, 0.13f, 0.25f, W.Tri, 0.12f, 1568); });
                case "push": return Render(0.2f, o => { Nz(o, 0, 0.06f, 0.12f * v, 300, 1, FT.Low); Tone(o, 0, 0.07f, W.Sine, 0.12f * v, 90, 60); });
                case "climb": return Render(0.1f, o => Nz(o, 0, 0.05f, 0.07f * v, 1800, 2));
                case "bell": return Render(4.5f, o => { for (int i = 0; i < 3; i++) foreach (var (f, a) in new[] { (880f, 0.12f), (2211f, 0.05f), (1320f, 0.04f) }) Tone(o, i * 1.4f, 1.6f, W.Sine, a, f, f * 0.995f); });
                case "leap": return Render(0.3f, o => { Nz(o, 0, 0.2f, 0.12f * v, 1400, 1.2f, FT.Band, 2400); Tone(o, 0, 0.15f, W.Tri, 0.06f * v, 320, 620); });
                case "grab": return Render(0.4f, o => { Tone(o, 0, 0.2f, W.Sine, 0.2f * v, 120, 70); Nz(o, 0, 0.1f, 0.25f * v, 900, 1); Tone(o, 0.02f, 0.2f, W.Square, 0.05f * v, 600, 300); });
                case "hit": return Render(0.2f, o => { Tone(o, 0, 0.12f, W.Sine, 0.35f * v, 160, 60); Nz(o, 0, 0.06f, 0.25f * v, 1200, 1); });
                case "free": return Render(0.4f, o => { var f = new[] { 392f, 523, 659 }; for (int i = 0; i < 3; i++) Tone(o, i * 0.05f, 0.14f, W.Tri, 0.13f * v, f[i]); Nz(o, 0, 0.15f, 0.15f * v, 2000, 1, FT.High); });
                case "roar": return Render(1.3f, o => { for (int i = 0; i < 7; i++) { float t0 = i * 0.12f; Tone(o, t0, 0.1f, W.Saw, 0.09f * v, 420 - i * 28, 330 - i * 26); Nz(o, t0, 0.08f, 0.1f * v, 1300 - i * 60, 3); } foreach (var f in new[] { 70f, 74 }) Tone(o, 0, 1.1f, W.Saw, 0.1f * v, f, f * 0.7f); });
                case "lunge": return Render(0.4f, o => { Nz(o, 0, 0.3f, 0.22f * v, 700, 1, FT.Band, 2000); Tone(o, 0, 0.3f, W.Saw, 0.08f * v, 110, 180); });
                case "swipe": return Render(0.2f, o => Nz(o, 0, 0.16f, 0.14f * v, 2200, 1.5f, FT.Band, 900));
                case "slash": return Render(0.25f, o => Nz(o, 0, 0.2f, 0.18f * v, 2800, 1.5f, FT.Band, 900));
                case "shoot": return Render(0.2f, o => { Tone(o, 0, 0.12f, W.Tri, 0.12f * v, 900, 260); Nz(o, 0, 0.05f, 0.1f * v, 3000, 1, FT.High); });
                case "stun": return Render(0.6f, o => { Tone(o, 0, 0.5f, W.Sine, 0.13f * v, 800, 300); Tone(o, 0.05f, 0.45f, W.Sine, 0.08f * v, 1200, 500); });
                case "pick": return Render(0.4f, o => { var f = new[] { 660f, 880, 1320 }; for (int i = 0; i < 3; i++) Tone(o, i * 0.06f, 0.16f, W.Tri, 0.12f, f[i]); });
                case "bank": return Render(0.5f, o => { var f = new[] { 784f, 988, 1175, 1568 }; for (int i = 0; i < 4; i++) Tone(o, i * 0.06f, 0.22f, W.Tri, 0.12f * Mathf.Max(v, 0.6f), f[i]); Nz(o, 0, 0.08f, 0.08f, 5000, 1, FT.High); });
                case "hitcub": case "thump": return Render(0.7f, o => { Tone(o, 0, 0.25f, W.Sine, 0.45f * v, 70, 35); Splat(o, 0, 0.35f * v); });
                case "split": case "bite": return Render(0.8f, o => { Tear(o, 0, 0.35f, 0.35f * v); Crack(o, 0.1f, 0.3f * v); if (n == "bite") Scream(o, 0, 0.15f * v, 900, 0.35f); });
                case "coin": return Render(0.3f, o => { Tone(o, 0, 0.08f, W.Square, 0.06f, 1320); Tone(o, 0.07f, 0.16f, W.Square, 0.06f, 1760); });
                case "work": return Render(0.1f, o => Nz(o, 0, 0.05f, 0.05f * v, 4000, 3));
                case "task": return Render(0.8f, o => { var f = new[] { 523f, 659, 784, 1047 }; for (int i = 0; i < 4; i++) Tone(o, i * 0.1f, 0.4f, W.Tri, 0.14f, f[i]); });
                case "gate": return Render(2.1f, o => { for (int i = 0; i < 4; i++) Tone(o, i * 0.5f, 0.45f, W.Saw, 0.07f, 620, 880); });
                case "escape": return Render(1, o => { var f = new[] { 523f, 659, 784, 1047, 1319 }; for (int i = 0; i < 5; i++) Tone(o, i * 0.09f, 0.5f, W.Tri, 0.14f * Mathf.Max(v, 0.5f), f[i]); });
                case "out": return Render(1, o => { Tone(o, 0, 0.4f, W.Saw, 0.08f * v, 330, 160); Tone(o, 0.3f, 0.6f, W.Saw, 0.08f * v, 220, 110); });
                case "infect": return Render(0.7f, o => { Tone(o, 0, 0.6f, W.Saw, 0.1f * v, 200, 400); Tone(o, 0, 0.6f, W.Saw, 0.1f * v, 207, 90); });
                case "break": return Render(0.2f, o => { Nz(o, 0, 0.12f, 0.25f * v, 1500, 1); Tone(o, 0, 0.1f, W.Square, 0.08f * v, 240, 120); });
                case "click": return Render(0.06f, o => Tone(o, 0, 0.04f, W.Square, 0.05f, 700));
                case "emote": return Render(0.4f, o => { var f = new[] { 520f, 700, 600, 820 }; for (int i = 0; i < 4; i++) Tone(o, i * 0.07f, 0.1f, W.Tri, 0.09f * v, f[i], f[i] * 1.15f); });
                case "vote": return Render(0.2f, o => { Tone(o, 0, 0.06f, W.Tri, 0.08f, 880); Tone(o, 0.05f, 0.1f, W.Tri, 0.07f, 1175); });
                case "start": return Render(0.8f, o => { var f = new[] { 262f, 330, 392, 523 }; for (int i = 0; i < 4; i++) Tone(o, i * 0.12f, 0.35f, W.Tri, 0.13f, f[i]); });
                case "win": return Render(1.2f, o => { var f = new[] { 523f, 659, 784, 1047, 784, 1047 }; for (int i = 0; i < 6; i++) Tone(o, i * 0.13f, 0.45f, W.Tri, 0.15f, f[i]); });
                case "lose": return Render(1.2f, o => { var f = new[] { 392f, 349, 311, 262 }; for (int i = 0; i < 4; i++) Tone(o, i * 0.2f, 0.5f, W.Saw, 0.07f, f[i]); });
                case "mstep": return Render(0.35f, o => { Tone(o, 0, 0.25f, W.Sine, 0.4f * v, 48, 28); Nz(o, 0, 0.12f, 0.18f * v, 180, 1, FT.Low); });
                case "step": return Render(0.2f, o => { Tone(o, 0, 0.14f, W.Sine, 0.22f * v, 65, 40); Nz(o, 0, 0.07f, 0.1f * v, 260, 1, FT.Low); });
                case "thud": return Render(0.4f, o => { Tone(o, 0, 0.35f, W.Sine, 0.4f * v, 55, 30); Nz(o, 0, 0.25f, 0.3f * v, 220, 0.8f, FT.Low); });
                case "scrape": return Render(0.4f, o => { Nz(o, 0, 0.35f, 0.16f * v, 3000, 4, FT.Band, 1400); Tone(o, 0, 0.25f, W.Saw, 0.025f * v, 1900, 1100); });
                case "claw": return Render(0.1f, o => { Nz(o, 0, 0.08f, 0.12f * v, 2600, 5, FT.Band, 1800); Tone(o, 0, 0.08f, W.Sine, 0.1f * v, 70, 50); });
                case "rip": return Render(1.4f, o => { float w = Mathf.Max(v, 0.3f); Scream(o, 0, 0.22f * Mathf.Max(v, 0.35f), 820, 0.55f); Tear(o, 0.12f, 0.95f, 0.5f * w); for (int i = 0; i < 6; i++) Crack(o, 0.25f + i * 0.07f + Random.value * 0.04f, 0.35f * w); Splat(o, 0.5f, 0.55f * w); Splat(o, 0.75f, 0.35f * w); Tone(o, 0.45f, 0.6f, W.Sine, 0.5f * v, 48, 30); });
                case "splat": return Render(0.4f, o => Splat(o, 0, 0.4f * v));
                case "crush": return Render(0.8f, o => { float w = Mathf.Max(v, 0.3f); Scream(o, 0, 0.2f * w, 900, 0.3f); for (int i = 0; i < 9; i++) Crack(o, 0.05f + i * 0.035f + Random.value * 0.02f, 0.32f * w); Splat(o, 0.15f, 0.6f * w); Splat(o, 0.32f, 0.4f * w); Tone(o, 0.1f, 0.4f, W.Sine, 0.4f * v, 55, 30); });
                case "armrip": return Render(1, o => { float w = Mathf.Max(v, 0.3f); Scream(o, 0, 0.22f * w, 880, 0.6f); Tear(o, 0.05f, 0.45f, 0.5f * w); Crack(o, 0.3f, 0.45f * w); Crack(o, 0.36f, 0.3f * w); Splat(o, 0.4f, 0.4f * w); });
                case "whoosh": return Render(0.4f, o => Nz(o, 0, 0.35f, 0.18f * v, 500, 1.2f, FT.Band, 1800));
                case "wallsplat": case "floorsplat": return Render(0.6f, o => { float w = Mathf.Max(v, 0.3f); Tone(o, 0, 0.3f, W.Sine, 0.55f * v, 60, 30); Splat(o, 0, 0.7f * w); Crack(o, 0.02f, 0.4f * w); Crack(o, 0.06f, 0.3f * w); Splat(o, 0.12f, 0.4f * w); });
                case "drip": return Render(0.08f, o => Tone(o, 0, 0.06f, W.Sine, 0.05f * v, 1500 + Random.value * 500, 500));
                case "crack": return Render(0.1f, o => Crack(o, 0, 0.3f * v));
                case "scream": return Render(0.9f, o => Scream(o, 0, 0.2f * v, 760 + Random.value * 160, 0.8f));
                case "throwland": return Render(0.7f, o => { Tone(o, 0, 0.25f, W.Sine, 0.45f * v, 70, 35); Splat(o, 0, 0.35f * v); });
                case "growl": return Render(1.8f, o => Growl(o, 0, 0.3f * v));
                // bản 19: âm thanh còn thiếu (tự tạo bằng mã, không dùng tệp ngoài)
                case "dash": return Render(0.35f, o => { Nz(o, 0, 0.28f, 0.2f * v, 900, 1.1f, FT.Band, 2600); Tone(o, 0, 0.18f, W.Tri, 0.05f * v, 260, 520); });
                case "land": return Render(0.3f, o => { Tone(o, 0, 0.16f, W.Sine, 0.3f * v, 90, 45); Nz(o, 0, 0.08f, 0.14f * v, 400, 1, FT.Low); });
                case "trapset": return Render(0.5f, o => { Tone(o, 0, 0.05f, W.Square, 0.1f * v, 1400, 900); Nz(o, 0.04f, 0.08f, 0.2f * v, 2500, 3, FT.Band, 1800); Tone(o, 0.12f, 0.06f, W.Square, 0.1f * v, 1700, 1100); });
                case "trap": return Render(0.6f, o => { Nz(o, 0, 0.05f, 0.5f * v, 3000, 2, FT.Band, 2000); Tone(o, 0, 0.08f, W.Square, 0.2f * v, 900, 300); Crack(o, 0.03f, 0.3f * v); Scream(o, 0.05f, 0.12f * v, 900, 0.35f); });
                case "sniff": return Render(0.9f, o => { for (int i = 0; i < 3; i++) Nz(o, i * 0.22f, 0.16f, 0.16f * v, 3200, 2, FT.Band, 2200); Tone(o, 0.6f, 0.25f, W.Sine, 0.08f * v, 220, 180); });
                case "vanish": return Render(0.9f, o => { Nz(o, 0, 0.8f, 0.12f * v, 4000, 1, FT.High); Tone(o, 0, 0.8f, W.Sine, 0.08f * v, 900, 180); Tone(o, 0, 0.8f, W.Sine, 0.05f * v, 1350, 270); });
                case "blinded": return Render(1.1f, o => { Nz(o, 0, 0.12f, 0.25f * v, 6000, 1, FT.High); Tone(o, 0, 1f, W.Sine, 0.06f, 3200, 3100); Growl(o, 0.05f, 0.2f * v); });
                // bản 26: thùng, tường mỏng, nắp cống, khoá, khói, nước
                // bản 27: tim đập (hai nhịp trầm)
                case "heart": return Render(0.45f, o => { Tone(o, 0, 0.11f, W.Sine, 0.5f * v, 62, 40); Nz(o, 0, 0.05f, 0.1f * v, 140, 1, FT.Low); Tone(o, 0.17f, 0.13f, W.Sine, 0.38f * v, 55, 36); });
                case "clack": return Render(0.18f, o => { Tone(o, 0, 0.05f, W.Square, 0.09f * v, 1900, 1200); Tone(o, 0.045f, 0.04f, W.Square, 0.05f * v, 1500, 1000); Nz(o, 0, 0.08f, 0.08f * v, 3000, 1, FT.Band, 2500); });
                case "throw": return Render(0.35f, o => { Nz(o, 0, 0.25f, 0.18f * v, 900, 1, FT.Band, 1400); Tone(o, 0, 0.2f, W.Sine, 0.08f * v, 260, 140); });
                case "crash": return Render(0.9f, o => { for (int i = 0; i < 5; i++) Crack(o, i * 0.05f + Random.value * 0.03f, 0.3f * Mathf.Max(v, 0.3f)); Nz(o, 0, 0.5f, 0.3f * v, 800, 0.8f, FT.Low); Tone(o, 0, 0.3f, W.Sine, 0.35f * v, 80, 40); });
                case "wallbreak": return Render(1.3f, o => { for (int i = 0; i < 8; i++) Crack(o, i * 0.06f + Random.value * 0.05f, 0.32f * Mathf.Max(v, 0.3f)); Nz(o, 0, 1.1f, 0.3f * v, 500, 0.7f, FT.Low); Tone(o, 0, 0.6f, W.Sine, 0.45f * v, 55, 28); });
                case "pry": return Render(0.45f, o => { Nz(o, 0, 0.4f, 0.16f * v, 2600, 6, FT.Band, 1600); Tone(o, 0, 0.35f, W.Saw, 0.04f * v, 1500, 900); Tone(o, 0.3f, 0.1f, W.Square, 0.06f * v, 300, 180); });
                case "lock": return Render(0.5f, o => { Tone(o, 0, 0.06f, W.Square, 0.12f * v, 520, 300); Nz(o, 0, 0.08f, 0.2f * v, 1200, 1); Tone(o, 0.12f, 0.08f, W.Square, 0.12f * v, 380, 200); Nz(o, 0.12f, 0.1f, 0.22f * v, 800, 1); });
                case "hiss": return Render(1.8f, o => { Nz(o, 0, 1.7f, 0.14f * v, 5200, 0.6f, FT.High); Nz(o, 0, 1.2f, 0.06f * v, 1500, 1, FT.Band, 1000); });
                case "splash": return Render(0.5f, o => { Nz(o, 0, 0.35f, 0.2f * v, 1800, 1.2f, FT.Band, 1200); for (int i = 0; i < 4; i++) Tone(o, 0.04f + i * 0.05f, 0.06f, W.Sine, 0.06f * v, 900 + Random.value * 600, 400); });
                case "elev": return Render(1.2f, o => { Tone(o, 0, 0.5f, W.Sine, 0.12f, 1175); Tone(o, 0.05f, 0.5f, W.Sine, 0.08f, 1760); Nz(o, 0.4f, 0.8f, 0.1f * v, 400, 0.7f, FT.Low); });
                case "keypick": return Render(0.5f, o => { Tone(o, 0, 0.05f, W.Square, 0.06f, 2600); Tone(o, 0.06f, 0.05f, W.Square, 0.05f, 3100); var f = new[] { 784f, 1175 }; for (int i = 0; i < 2; i++) Tone(o, 0.12f + i * 0.08f, 0.2f, W.Tri, 0.12f, f[i]); });
                case "rescue": return Render(0.9f, o => { var f = new[] { 440f, 554, 659, 880 }; for (int i = 0; i < 4; i++) Tone(o, i * 0.08f, 0.35f, W.Tri, 0.12f, f[i]); });
                case "outage": return Render(2.2f, o => { Tone(o, 0, 0.15f, W.Square, 0.15f, 120, 60); Nz(o, 0, 0.2f, 0.3f, 2000, 1, FT.Band); Tone(o, 0.1f, 2f, W.Saw, 0.06f, 110, 40); });
                case "power": return Render(1.6f, o => { Tone(o, 0, 1.4f, W.Saw, 0.05f, 50, 120); for (int i = 0; i < 4; i++) Nz(o, 0.2f + i * 0.18f, 0.06f, 0.15f, 3000, 2, FT.Band); });
                case "fog": return Render(2.5f, o => { Nz(o, 0, 2.3f, 0.12f, 400, 0.7f, FT.Low, 900); Tone(o, 0, 2.3f, W.Sine, 0.05f, 140, 110); });
                case "frenzy": return Render(1.4f, o => { Growl(o, 0, 0.35f); for (int i = 0; i < 4; i++) Tone(o, i * 0.15f, 0.12f, W.Saw, 0.08f, 300 + i * 60, 200 + i * 60); });
                case "count": return Render(0.15f, o => Tone(o, 0, 0.1f, W.Tri, 0.12f, 988));
                case "go": return Render(0.5f, o => { Tone(o, 0, 0.4f, W.Tri, 0.15f, 1319); Tone(o, 0, 0.4f, W.Tri, 0.08f, 1976); });
                case "error": return Render(0.3f, o => { Tone(o, 0, 0.1f, W.Square, 0.06f, 220); Tone(o, 0.12f, 0.12f, W.Square, 0.06f, 180); });
                case "toggle": return Render(0.08f, o => { Tone(o, 0, 0.03f, W.Square, 0.05f, 1200); Nz(o, 0, 0.03f, 0.05f, 3000, 2); });
                case "hand": return Render(0.3f, o => { Nz(o, 0, 0.12f, 0.18f * v, 700, 1.2f); Tone(o, 0, 0.15f, W.Sine, 0.15f * v, 140, 90); });
                case "unhide": return Render(0.5f, o => { Tone(o, 0, 0.3f, W.Saw, 0.05f * v, 260, 420); Nz(o, 0, 0.2f, 0.12f * v, 900, 2, FT.Band, 700); });
                case "saw": return Render(0.8f, o => Saw(o, 0, v));
            }
            return null;
        }
    }
}
