// Máy tính hay điện thoại, và mức hình ảnh theo từng loại máy.
// Cài đặt "Chất lượng" (Prefs.qual: 0 Thấp, 1 Vừa, 2 Cao) vẫn giữ nguyên ý nghĩa và vẫn chỉ nằm trong bộ nhớ
// (máy chủ giữ hộ khi có tài khoản); tệp này chỉ quyết định mỗi mức làm gì trên PC và trên điện thoại.
// Game không dùng đèn hay bóng đổ của Unity (shader TDM/Lit tự chiếu sáng), nên mọi mức đều tắt bóng và đèn điểm ảnh.
using UnityEngine;

namespace TDM.Client
{
    public static class Platform
    {
        // điện thoại / máy tính bảng (Android, iOS)
        public static bool forceMobile; // bản 37: chạy với -tdmmobile để chụp thử giao diện điện thoại trên PC
        public static bool Mobile => forceMobile || UnityEngine.Device.Application.isMobilePlatform || BuildIsMobile; // bản Device: cũng đúng khi thử bằng Device Simulator
        // bản 27: trong Unity (Editor) cửa sổ Game luôn là giao diện máy tính, kể cả khi dự án đang đặt nền tảng Android/iOS;
        // muốn thử giao diện điện thoại thì dùng Device Simulator hoặc bật menu The Deadly Monkey > Thử giao diện điện thoại trong Unity.
        // Bản build Windows không bao giờ có nút cảm ứng; chỉ bản build Android/iOS mới có.
        public const string EDITOR_MOBILE_KEY = "TDM_EditorMobileUi";
        static int edMob = -1;
        public static void SetEditorMobile(bool on) { edMob = on ? 1 : 0; }
#if UNITY_EDITOR
        static bool BuildIsMobile => edMob >= 0 ? edMob == 1 : (edMob = UnityEditor.EditorPrefs.GetBool(EDITOR_MOBILE_KEY, false) ? 1 : 0) == 1;
#elif UNITY_ANDROID || UNITY_IOS
        const bool BuildIsMobile = true;
#else
        const bool BuildIsMobile = false;
#endif
        // bật để thử nút cảm ứng trên PC không qua Device Simulator
        public static bool forceTouch;
        // điều khiển bằng cảm ứng: điện thoại, hoặc máy chỉ có màn cảm ứng mà không có chuột
        public static bool Touch => forceTouch || Mobile; // nút cảm ứng chỉ có ở bản điện thoại (Android, iOS); máy tính màn cảm ứng vẫn dùng phím chuột

        static int nativeW, nativeH;
        // rung ngắn (chỉ điện thoại thật)
        public static void Vibrate()
        {
#if UNITY_ANDROID || UNITY_IOS
            if (Mobile) Handheld.Vibrate();
#endif
        }
        // bản 27: rung ngắn có độ mạnh (Android 8 trở lên: ms 10–200, amp 1–255); máy khác rung thường, nhưng không quá 2 lần mỗi giây
        static float lastBuzz;
        public static void Buzz(int ms, int amp)
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            if (!Mobile) return;
            try
            {
                using (var up = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                using (var act = up.GetStatic<AndroidJavaObject>("currentActivity"))
                using (var vib = act.Call<AndroidJavaObject>("getSystemService", "vibrator"))
                using (var ver = new AndroidJavaClass("android.os.Build$VERSION"))
                {
                    if (vib == null) return;
                    if (ver.GetStatic<int>("SDK_INT") >= 26)
                        using (var ve = new AndroidJavaClass("android.os.VibrationEffect"))
                        using (var eff = ve.CallStatic<AndroidJavaObject>("createOneShot", (long)Mathf.Clamp(ms, 10, 200), Mathf.Clamp(amp, 1, 255)))
                            vib.Call("vibrate", eff);
                    else vib.Call("vibrate", (long)Mathf.Clamp(ms, 10, 200));
                }
            }
            catch { }
#elif UNITY_IOS && !UNITY_EDITOR
            if (Mobile && Time.unscaledTime - lastBuzz > 0.5f && amp > 150) { lastBuzz = Time.unscaledTime; Handheld.Vibrate(); }
#endif
        }
        // Unity 6 đổi tên velocity → linearVelocity, drag → linearDamping (gom ở đây cho dễ sửa khi Unity đổi tiếp)
        public static void SetVel(Rigidbody rb, Vector3 v) => rb.linearVelocity = v;
        public static Vector3 Vel(Rigidbody rb) => rb.linearVelocity;
        public static void SetDamping(Rigidbody rb, float lin, float ang) { rb.linearDamping = lin; rb.angularDamping = ang; }
        public static void ScriptPhysics() { if (Physics.simulationMode != SimulationMode.Script) Physics.simulationMode = SimulationMode.Script; }
        // gọi một lần lúc mở game
        public static void Init()
        {
            Physics.simulationMode = SimulationMode.Script; // nhân vật vẫn do World.RayHit tính; vật lý Unity chỉ chạy cho mảnh xác, do Phys.Step gọi (dừng theo game)
            if (Mobile)
            {
                Input.multiTouchEnabled = true; // bản 24: cần gạt + vuốt nhìn + nút cùng lúc
                Screen.sleepTimeout = SleepTimeout.NeverSleep; // màn hình không tự tắt giữa ván
                nativeW = Screen.currentResolution.width; nativeH = Screen.currentResolution.height;
                if (nativeW <= 0 || nativeH <= 0) { nativeW = Screen.width; nativeH = Screen.height; }
            }
        }

        // bản 13: mức hình tự chọn theo máy khi người chơi chưa chọn (-1)
        public static int AutoDrop; // bản 24: số mức đã tự hạ vì khung hình thấp (trong lần chơi này)
        public static int AutoQuality()
        {
            int mem = SystemInfo.systemMemorySize, gmem = SystemInfo.graphicsMemorySize, cores = SystemInfo.processorCount;
            if (Mobile) return Mathf.Max(0, (mem < 3500 || cores < 6 ? 0 : mem < 6500 ? 1 : 2) - AutoDrop);
            return gmem < 1500 ? 1 : gmem < 8000 ? 2 : 3; // bản 48: đo map Noel: mức Rất cao (khử răng cưa 8x, 16 đèn) làm GPU mất ~16 ms/khung trên card 4-6 GB, nên tự chọn chỉ lên Cao
        }
        // q: 0 Thấp, 1 Vừa, 2 Cao, 3 Rất cao (-1 = tự chọn). fps: 0 tự động, -1 không giới hạn, hoặc 30/60/90/120
        public static int CurQ = 2; // bản 14: mức hình đang dùng (để LookFx bật / tắt hiệu ứng)
        public static void ApplyQuality(int q, Camera cam, int fps = 0)
        {
            if (q < 0) q = AutoQuality();
            q = Mathf.Clamp(q, 0, 3); CurQ = q;
            QualitySettings.shadows = ShadowQuality.Disable;
            QualitySettings.pixelLightCount = 0;
            QualitySettings.realtimeReflectionProbes = false;
            QualitySettings.softParticles = false;
            QualitySettings.lodBias = q == 0 ? 0.6f : q == 1 ? 0.9f : q == 2 ? 1.2f : 1.6f;
            QualitySettings.maximumLODLevel = 0;
            if (Mobile)
            {
                // điện thoại: không có vSync điều khiển được, đặt khung hình cố định để đỡ nóng máy và tốn pin
                QualitySettings.vSyncCount = 0;
                int maxHz = Mathf.Max(30, Mathf.RoundToInt((float)Screen.currentResolution.refreshRateRatio.value));
                Application.targetFrameRate = fps > 0 ? Mathf.Min(fps, maxHz) : fps < 0 ? maxHz : (q == 0 ? 30 : 60);
                QualitySettings.antiAliasing = q >= 3 ? 4 : q == 2 ? 2 : 0;
                QualitySettings.anisotropicFiltering = q >= 3 ? AnisotropicFiltering.ForceEnable : q == 2 ? AnisotropicFiltering.Enable : AnisotropicFiltering.Disable; // bản 37: sàn, trần xa nét hơn ở mức Cao / Rất cao
                QualitySettings.globalTextureMipmapLimit = q == 0 ? 1 : 0; // Thấp: ảnh nửa độ phân giải, đỡ bộ nhớ
                QualitySettings.skinWeights = q >= 2 ? SkinWeights.FourBones : SkinWeights.TwoBones;
                // vẽ ở độ phân giải thấp hơn màn hình (màn điện thoại rất dày điểm ảnh, giảm tải GPU nhiều nhất)
                float k = q == 0 ? 0.6f : q == 1 ? 0.75f : q == 2 ? 0.9f : 1f;
                if (nativeW > 0) Screen.SetResolution(Mathf.RoundToInt(nativeW * k), Mathf.RoundToInt(nativeH * k), FullScreenMode.FullScreenWindow);
            }
            else
            {
                // PC: tự động = theo tần số màn hình (vSync); chọn số cụ thể hoặc không giới hạn thì tắt vSync
                if (fps == 0) { QualitySettings.vSyncCount = 1; Application.targetFrameRate = -1; }
                else { QualitySettings.vSyncCount = 0; Application.targetFrameRate = fps; }
                QualitySettings.antiAliasing = q == 0 ? 0 : q == 1 ? 2 : 4; // bản 48: Rất cao dùng 4x thay 8x (8x tốn GPU gấp đôi mà nhìn gần như không khác)
                QualitySettings.anisotropicFiltering = q == 0 ? AnisotropicFiltering.Disable : q >= 2 ? AnisotropicFiltering.ForceEnable : AnisotropicFiltering.Enable;
                QualitySettings.globalTextureMipmapLimit = q == 0 ? 1 : 0; // bản 37: PC mức Thấp cũng dùng ảnh nửa độ phân giải (thấy rõ khác biệt, nhẹ máy hơn)
                QualitySettings.skinWeights = q == 0 ? SkinWeights.TwoBones : SkinWeights.FourBones;
            }
            if (cam)
            {
                cam.allowHDR = false; // shader tự nén màu rồi xuất LDR: bộ đệm HDR chỉ tốn băng thông
                cam.allowMSAA = QualitySettings.antiAliasing > 0;
                cam.useOcclusionCulling = false; // không có dữ liệu che khuất nướng sẵn
                cam.farClipPlane = q == 0 ? 70 : q == 1 ? 92 : q == 2 ? 110 : 130; // tầm nhìn xa theo mức hình
            }
        }
    }
}
