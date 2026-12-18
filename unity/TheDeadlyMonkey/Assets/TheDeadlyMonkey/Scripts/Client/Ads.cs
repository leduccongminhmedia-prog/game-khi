// Bản 15: quảng cáo có thưởng (xem hết thì được tính một lượt mở skin). Chỉ chạy trên bản điện thoại.
// CHƯA gắn SDK thật (AdMob / Unity Ads) vì chưa có tài khoản: Ads.Impl = null nên nút xem quảng cáo không hiện trên bản phát hành.
// Trong Unity Editor và bản Development Build có quảng cáo thử (đếm ngược 15 giây) để kiểm tra luồng với máy chủ.
// Gắn SDK sau này: viết một lớp thực thi IRewardedAds (gọi SDK, báo done(true) khi SDK báo đã thưởng) rồi đặt Ads.Impl = new LopCuaBan()
// lúc mở game. childSafe = true với tài khoản 13–17 tuổi: phải bật chế độ quảng cáo phù hợp trẻ em của SDK
// (AdMob: TagForUnderAgeOfConsent / MaxAdContentRating G, không cá nhân hoá). Máy chủ vẫn kiểm tra vé, thời gian xem và giới hạn mỗi ngày.
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace TDM.Client
{
    public interface IRewardedAds { bool Ready { get; } void Show(bool childSafe, Action<bool> done); }

    public static class Ads
    {
        public static IRewardedAds Impl; // đặt lớp SDK thật vào đây
        static IRewardedAds test;
        static IRewardedAds Cur => Impl ?? ((Application.isEditor || Debug.isDebugBuild) ? (test ??= new TestAds()) : null);
        public static bool Available => (Platform.Mobile || Application.isEditor) && Cur != null && Cur.Ready;
        public static void Show(bool childSafe, Action<bool> done) { var c = Cur; if (c == null) { done(false); return; } c.Show(childSafe, done); }
    }

    // quảng cáo thử: màn đen đếm ngược 15 giây, bấm Bỏ qua thì không được tính
    class TestAds : IRewardedAds
    {
        public bool Ready => true;
        public void Show(bool childSafe, Action<bool> done)
        {
            var go = new GameObject("test-ad"); var cv = go.AddComponent<Canvas>(); cv.renderMode = RenderMode.ScreenSpaceOverlay; cv.sortingOrder = 32000;
            go.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; go.AddComponent<GraphicRaycaster>();
            var bg = UiKit.Img(go.transform, new Color(0, 0, 0, 0.97f), null, "bg", true); UiKit.Fill(bg.rectTransform);
            var t = UiKit.Txt(go.transform, "", 34, Color.white, TextAnchor.MiddleCenter, true, "t", false); UiKit.At(t.rectTransform, 0.5f, 0.5f, 1200, 200);
            bool fin = false;
            UiKit.At(UiKit.Btn(go.transform, "Bỏ qua", () => { if (fin) return; fin = true; UnityEngine.Object.Destroy(go); done(false); }, "sec", 22, 200, 56).GetComponent<RectTransform>(), 1, 1, 200, 56, -30, -30, 1, 1);
            go.AddComponent<Runner>().StartCoroutine(Run());
            IEnumerator Run()
            {
                float end = Time.unscaledTime + 15;
                while (!fin && Time.unscaledTime < end) { t.text = "QUẢNG CÁO THỬ" + (childSafe ? " (phù hợp trẻ em)" : "") + "\n" + Mathf.CeilToInt(end - Time.unscaledTime) + " giây"; yield return null; }
                if (fin) yield break; fin = true; UnityEngine.Object.Destroy(go); done(true);
            }
        }
        class Runner : MonoBehaviour { }
    }
}
