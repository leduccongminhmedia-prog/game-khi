// Giữ giao diện trong vùng an toàn của màn hình (tai thỏ, lỗ camera, thanh vuốt trên điện thoại).
// Trên PC vùng an toàn là cả màn hình nên không đổi gì. Chỉ tính lại khi kích thước / vùng an toàn thay đổi.
using UnityEngine;

namespace TDM.Client
{
    [DisallowMultipleComponent]
    public class SafeArea : MonoBehaviour
    {
        Rect last; Vector2Int lastSize;
        void OnEnable() { Apply(); }
        void Update()
        {
            if (Screen.safeArea != last || Screen.width != lastSize.x || Screen.height != lastSize.y) Apply();
        }
        void Apply()
        {
            var rt = transform as RectTransform; if (!rt) return;
            var sa = Screen.safeArea; last = sa; lastSize = new Vector2Int(Screen.width, Screen.height);
            if (Screen.width <= 0 || Screen.height <= 0) return;
            rt.anchorMin = new Vector2(sa.xMin / Screen.width, sa.yMin / Screen.height);
            rt.anchorMax = new Vector2(sa.xMax / Screen.width, sa.yMax / Screen.height);
            rt.offsetMin = rt.offsetMax = Vector2.zero;
        }
    }
}
