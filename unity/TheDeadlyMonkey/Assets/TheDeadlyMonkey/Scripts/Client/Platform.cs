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
        public static bool Mobile => UnityEngine.Device.Application.isMobilePlatform; // bản Device: cũng đúng khi thử bằng Device Simulator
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
                Screen.sleepTimeout = SleepTimeout.NeverSleep; // màn hình không tự tắt giữa ván
                nativeW = Screen.currentResolution.width; nativeH = Screen.currentResolution.height;
                if (nativeW <= 0 || nativeH <= 0) { nativeW = Screen.width; nativeH = Screen.height; }
            }
        }

        // q: 0 Thấp, 1 Vừa, 2 Cao
        public static void ApplyQuality(int q, Camera cam)
        {
            q = Mathf.Clamp(q, 0, 2);
            QualitySettings.shadows = ShadowQuality.Disable;
            QualitySettings.pixelLightCount = 0;
            QualitySettings.realtimeReflectionProbes = false;
            QualitySettings.softParticles = false;
            if (Mobile)
            {
                // điện thoại: không có vSync điều khiển được, đặt khung hình cố định để đỡ nóng máy và tốn pin
                QualitySettings.vSyncCount = 0;
                Application.targetFrameRate = q == 0 ? 30 : 60;
                QualitySettings.antiAliasing = q == 2 ? 2 : 0;
                QualitySettings.anisotropicFiltering = AnisotropicFiltering.Disable;
                QualitySettings.globalTextureMipmapLimit = q == 0 ? 1 : 0; // Thấp: ảnh nửa độ phân giải, đỡ bộ nhớ
                QualitySettings.skinWeights = q == 2 ? SkinWeights.FourBones : SkinWeights.TwoBones;
                // vẽ ở độ phân giải thấp hơn màn hình (màn điện thoại rất dày điểm ảnh, giảm tải GPU nhiều nhất)
                float k = q == 0 ? 0.6f : q == 1 ? 0.75f : 0.9f;
                if (nativeW > 0) Screen.SetResolution(Mathf.RoundToInt(nativeW * k), Mathf.RoundToInt(nativeH * k), FullScreenMode.FullScreenWindow);
            }
            else
            {
                QualitySettings.vSyncCount = 1; Application.targetFrameRate = -1; // PC: theo tần số màn hình
                QualitySettings.antiAliasing = q == 0 ? 0 : q == 1 ? 2 : 4;
                QualitySettings.anisotropicFiltering = q == 0 ? AnisotropicFiltering.Disable : AnisotropicFiltering.Enable;
                QualitySettings.globalTextureMipmapLimit = 0;
                QualitySettings.skinWeights = q == 0 ? SkinWeights.TwoBones : SkinWeights.FourBones;
            }
            if (cam)
            {
                cam.allowHDR = false; // shader tự nén màu rồi xuất LDR: bộ đệm HDR chỉ tốn băng thông
                cam.allowMSAA = QualitySettings.antiAliasing > 0;
                cam.useOcclusionCulling = false; // không có dữ liệu che khuất nướng sẵn
            }
        }
    }
}
