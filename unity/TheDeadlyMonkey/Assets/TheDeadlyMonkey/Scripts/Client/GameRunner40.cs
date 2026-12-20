// Bản 40: màn Chơi offline bỏ ảnh poster Quái Khỉ / Khỉ con, thay bằng mô hình 3D của chính con bạn đang mặc
// (lông, mũ, khăn, phụ kiện, ná của khỉ con; da và vũ khí của quái). Dùng lại hai mô hình đứng ở màn menu,
// chụp riêng bằng một máy quay phụ vào ảnh nền trong suốt rồi đặt lên giao diện, nên nền ảnh map vẫn thấy phía sau.
using UnityEngine;
using TDM.Core;
using V3 = TDM.Core.V3;

namespace TDM.Client
{
    public partial class GameRunner
    {
        const int PORTRAIT_LAYER = 31;
        Camera portCam; RenderTexture portRT; GameObject portLayerCub, portLayerMon; float portCycle; bool portMon;
        public RenderTexture OffPortrait => portRT;

        static void SetLayerDeep(GameObject g, int layer) { if (!g) return; foreach (var t in g.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = layer; }

        void EnsurePortrait()
        {
            if (portRT == null) { portRT = new RenderTexture(Platform.Mobile ? 640 : 880, Platform.Mobile ? 800 : 1100, 24, RenderTextureFormat.ARGB32) { name = "off-portrait", antiAliasing = Platform.Mobile ? 2 : 4 }; portRT.Create(); }
            if (!portCam)
            {
                var go = new GameObject("portrait-cam"); portCam = go.AddComponent<Camera>(); portCam.enabled = false;
                portCam.clearFlags = CameraClearFlags.SolidColor; portCam.backgroundColor = new Color(0, 0, 0, 0); portCam.cullingMask = 1 << PORTRAIT_LAYER;
                portCam.fieldOfView = 26; portCam.nearClipPlane = 0.1f; portCam.farClipPlane = 60; portCam.allowHDR = false; portCam.allowMSAA = true; portCam.targetTexture = portRT;
            }
        }

        // gọi cuối TickShow: đang mở màn Chơi offline thì chụp con theo vai đang chọn (ngẫu nhiên: đổi qua lại mỗi 4 giây)
        void TickPortrait(float dt)
        {
            if (ui == null || ui.cur != "offline" || show.cub == null || show.mon == null) return;
            EnsurePortrait(); ui.SetOffPortrait(portRT);
            if (show.focus != "menu") show.focus = "menu"; // từ tủ đồ sang: hiện lại cả hai con
            string role = Ui.OffRoleNow; portCycle += dt;
            bool mon = role == "mon" || (role != "cub" && Mathf.Repeat(portCycle, 8f) < 4f);
            var c = mon ? show.mc : show.cc; var v = mon ? show.mon : show.cub;
            // chỉ con đang xem nằm ở lớp máy quay phụ (con kia đứng gần không lọt vào khung)
            if (show.cub.root != portLayerCub || show.mon.root != portLayerMon || mon != portMon)
            {
                portLayerCub = show.cub.root; portLayerMon = show.mon.root; portMon = mon;
                SetLayerDeep(portLayerCub, mon ? 0 : PORTRAIT_LAYER); SetLayerDeep(portLayerMon, mon ? PORTRAIT_LAYER : 0);
            }
            if (!v.root || !v.root.activeInHierarchy) return;
            float H = mon ? 3.8f : 1.8f; // bản 42: quái giơ cưa dựng đứng cao hơn đầu: chừa thêm khoảng trên
            var fw = new V3(Mathf.Sin(c.yaw), 0, Mathf.Cos(c.yaw)); var rt = new V3(fw.z, 0, -fw.x);
            var T = new V3(c.pos.x, c.pos.y + H * 0.5f, c.pos.z);
            float dist = H * 0.6f / Mathf.Tan(13 * Mathf.Deg2Rad);
            var C = T + fw * dist + rt * (dist * 0.22f) + new V3(0, H * 0.06f, 0);
            portCam.transform.position = Cv.P(C); portCam.transform.LookAt(Cv.P(T));
            portCam.Render();
        }

        void DropPortrait()
        {
            if (portCam) Destroy(portCam.gameObject); portCam = null;
            if (portRT != null) { portRT.Release(); Destroy(portRT); portRT = null; }
        }
    }
}
