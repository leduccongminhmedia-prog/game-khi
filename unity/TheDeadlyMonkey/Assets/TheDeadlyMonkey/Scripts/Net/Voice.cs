// Voice trong phòng online: giữ B để nói (chỉ tài khoản từ 18 tuổi). Micro được thu, hạ xuống 8 kHz, nén μ-law
// thành gói 320 byte (40 ms) gửi lên máy chủ; máy chủ chỉ chuyển cho người được nghe (ở gần, không tắt tiếng, không chặn).
// Mỗi người nói có một AudioSource phát từ bộ đệm vòng.
using System.Collections.Generic;
using UnityEngine;

namespace TDM.Client
{
    public static class Voice
    {
        const int RATE = 8000, FRAME = 320;
        public static bool Talking;
        public static System.Func<long, bool> IsMuted = _ => false;
        static AudioClip mic; static string dev; static int micPos; static float frac; static readonly List<float> pend = new List<float>(); static float[] tmp = new float[4096];
        static GameObject host;

        class Spk
        {
            public AudioSource src; public float last;
            readonly float[] ring = new float[RATE * 2]; int w, r, n; bool started; readonly object L = new object();
            public void Push(byte[] b, int off)
            {
                lock (L) for (int i = off; i < b.Length; i++) { if (n >= ring.Length) { r = (r + 1) % ring.Length; n--; } ring[w] = Ulaw(b[i]); w = (w + 1) % ring.Length; n++; }
            }
            public void Read(float[] data)
            {
                lock (L)
                {
                    if (!started && n >= 960) started = true;
                    for (int i = 0; i < data.Length; i++)
                    {
                        if (started && n > 0) { data[i] = ring[r]; r = (r + 1) % ring.Length; n--; }
                        else { data[i] = 0; if (n == 0) started = false; }
                    }
                }
            }
        }
        static readonly Dictionary<long, Spk> spk = new Dictionary<long, Spk>();

        public static bool Speaking(long id) => spk.TryGetValue(id, out var s) && Time.unscaledTime - s.last < 0.35f;
        public static string SpeakKey() { var sb = new System.Text.StringBuilder(); foreach (var kv in spk) if (Time.unscaledTime - kv.Value.last < 0.35f) sb.Append(kv.Key).Append(','); return sb.ToString(); }

        // gói từ máy chủ: [1][uid u32 LE][320 byte μ-law]
        public static void OnBin(byte[] b)
        {
            if (b == null || b.Length < 6 || b[0] != 1) return;
            long uid = System.BitConverter.ToUInt32(b, 1);
            if (IsMuted(uid)) return;
            if (!spk.TryGetValue(uid, out var s))
            {
                if (!host) { host = new GameObject("voice"); Object.DontDestroyOnLoad(host); }
                s = new Spk();
                var go = new GameObject("spk" + uid); go.transform.SetParent(host.transform, false);
                var src = go.AddComponent<AudioSource>(); src.spatialBlend = 0; src.loop = true;
                var sp = s; src.clip = AudioClip.Create("v" + uid, RATE, 1, RATE, true, data => sp.Read(data)); src.Play();
                s.src = src; spk[uid] = s;
            }
            s.src.volume = Mathf.Clamp01(Prefs.vol * 1.25f);
            s.Push(b, 5); s.last = Time.unscaledTime;
        }
        public static void StopAll()
        {
            foreach (var s in spk.Values) if (s.src) Object.Destroy(s.src.gameObject);
            spk.Clear(); StopMic();
        }

        // gọi mỗi khung hình; can = đang ở trong phòng và đủ 18 tuổi; held = đang giữ B
        public static void Tick(bool can, bool held)
        {
            bool want = can && held && Microphone.devices.Length > 0;
            if (want && mic == null)
            {
                dev = Microphone.devices[0]; mic = Microphone.Start(dev, true, 1, 16000); micPos = 0; frac = 0; pend.Clear();
            }
            if (!want) { if (mic != null) StopMic(); Talking = false; return; }
            Talking = true;
            int pos = Microphone.GetPosition(dev); if (pos < 0) return;
            int total = mic.samples, avail = pos - micPos; if (avail < 0) avail += total; if (avail == 0) return;
            if (tmp.Length < avail) tmp = new float[avail];
            // đọc có thể vòng qua cuối clip
            int first = Mathf.Min(avail, total - micPos);
            var a = new float[first]; mic.GetData(a, micPos); System.Array.Copy(a, 0, tmp, 0, first);
            if (avail > first) { var b2 = new float[avail - first]; mic.GetData(b2, 0); System.Array.Copy(b2, 0, tmp, first, avail - first); }
            micPos = (micPos + avail) % total;
            // hạ tần số: lấy trung bình từng nhóm mẫu
            float step = mic.frequency / (float)RATE;
            for (int i = 0; i < avail; i++)
            {
                frac += 1; if (frac >= step) { frac -= step; float s = 0; int k = Mathf.Max(1, Mathf.RoundToInt(step)); for (int j = 0; j < k && i - j >= 0; j++) s += tmp[i - j]; pend.Add(s / k); }
            }
            while (pend.Count >= FRAME)
            {
                var pkt = new byte[1 + FRAME]; pkt[0] = 1;
                for (int i = 0; i < FRAME; i++) pkt[1 + i] = Mulaw(pend[i]);
                pend.RemoveRange(0, FRAME);
                Net.SendBin(pkt);
            }
        }
        static void StopMic() { if (mic != null) { Microphone.End(dev); Object.Destroy(mic); mic = null; } pend.Clear(); }

        // G.711 μ-law
        static byte Mulaw(float f)
        {
            int s = Mathf.Clamp(Mathf.RoundToInt(f * 32767), -32768, 32767);
            int sign = (s >> 8) & 0x80; if (sign != 0) s = -s; if (s > 32635) s = 32635; s += 0x84;
            int exp = 7; for (int m = 0x4000; (s & m) == 0 && exp > 0; m >>= 1) exp--;
            int man = (s >> (exp + 3)) & 0x0F;
            return (byte)~(sign | (exp << 4) | man);
        }
        static float Ulaw(byte u)
        {
            int x = ~u & 0xFF; int sign = x & 0x80, exp = (x >> 4) & 7, man = x & 0x0F;
            int s = ((man << 3) + 0x84) << exp; s -= 0x84;
            return (sign != 0 ? -s : s) / 32768f;
        }
    }
}
