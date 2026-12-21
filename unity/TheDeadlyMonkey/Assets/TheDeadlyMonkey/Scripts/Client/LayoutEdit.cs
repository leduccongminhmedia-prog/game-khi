// Màn chỉnh nút cảm ứng (chỉ bản điện thoại): kéo từng nút tới chỗ muốn, chạm một nút rồi kéo thanh để đổi cỡ.
// Lưu vào Prefs.lay (chỉ trong bộ nhớ; có tài khoản thì máy chủ giữ hộ, không ghi xuống máy).
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using static TDM.Client.UiKit;

namespace TDM.Client
{
    public class LayDrag : MonoBehaviour, IPointerDownHandler, IDragHandler
    {
        public System.Action<Vector2> drag; public System.Action pick;
        public void OnPointerDown(PointerEventData e) => pick?.Invoke();
        public void OnDrag(PointerEventData e) => drag?.Invoke(e.delta);
    }

    public partial class Ui
    {
        Dictionary<string, Vector3> layEdit; string laySel; Slider laySize; Text layName;
        readonly Dictionary<string, Image> layPics = new Dictionary<string, Image>();

        static readonly Dictionary<string, string> LayLabel = new Dictionary<string, string>
        {
            ["stick"] = "Cần gạt", ["attack"] = "Tấn công", ["jump"] = "Nhảy", ["grab"] = "Tóm / Bắn", ["lunge"] = "Lao / Lướt",
            ["roar"] = "Gầm", ["release"] = "Thả", ["use"] = "Nhặt / Sửa",
            ["pause"] = "Tạm dừng", ["view"] = "Góc nhìn", ["wave"] = "Vẫy", ["chat"] = "Trò chuyện", ["voice"] = "Nói",
            ["light"] = "Vật phẩm", ["ping"] = "Quái ở đây", ["skill"] = "Kỹ năng", ["age"] = "Nhãn tuổi",
        };

        const float AGE_MIN = 80; // bản 23: nhãn tuổi dời được, đổi cỡ được nhưng không nhỏ quá và không tắt được (luật dán nhãn tuổi)
        public void OpenLayoutEditor()
        {
            if (tDef.Count == 0) { Toast(T("Chỉ bản điện thoại mới có nút trên màn hình.")); return; }
            if (scr.TryGetValue("layout", out var old)) { scr.Remove("layout"); Object.Destroy(old.gameObject); }
            var s = Scr("layout", false);
            var bg = Img(s, new Color(0.05f, 0.045f, 0.03f, 0.92f), null, "bg", true); Fill(bg.rectTransform);
            layEdit = ParseLay(Prefs.lay); layPics.Clear(); laySel = null;
            float sf = (canvas ? canvas.scaleFactor : 1) * s.localScale.x; // bản 20: màn chỉnh nút nằm trong khung thu 1600/1920 trên điện thoại
            foreach (var n in LayNames)
            {
                if (!tDef.TryGetValue(n, out var d)) continue;
                string name = n;
                var im = Img(s, Color.white, n == "stick" ? (UiArt.Get("touch2/stick_base.png") ?? Circle) : n == "age" ? (UiArt.Get("lobby/m_18.png") ?? Round) : n == "skill" ? TS("skill_sense") : TS(d.art), "e-" + n, true); // bản 46: nút Kỹ năng không có ảnh "skill" riêng, dùng ảnh Đánh hơi im.preserveAspect = true;
                if (!im.sprite) im.sprite = Circle;
                At(im.rectTransform, d.ax, d.ay, d.size, d.size, 0, 0, 0.5f, 0.5f);
                var lb = Txt(im.transform, LayLabel.TryGetValue(n, out var ll) ? ll : n, 18, Theme.Ink, TextAnchor.UpperCenter, true);
                At(lb.rectTransform, 0.5f, 0, 220, 28, 0, -30); Outline(lb, 2);
                var dr = im.gameObject.AddComponent<LayDrag>();
                dr.pick = () => SelLay(name);
                dr.drag = dl => { var v = Get(name); v.x += dl.x / (sf * Prefs.hud); v.y += dl.y / (sf * Prefs.hud); layEdit[name] = v; PlaceLay(name); };
                layPics[n] = im; PlaceLay(n);
            }
            // thanh công cụ ở giữa phía trên, nằm trên cùng
            var bar = Panel(s, "panel"); At(bar.rectTransform, 0.5f, 1, 860, 286, 0, -24, 0.5f, 1); VList(bar, 8, 18);
            var tip = Txt(bar.transform, "Kéo nút để dời chỗ. Chạm một nút rồi kéo thanh để đổi cỡ.", 19, Theme.Mut, TextAnchor.MiddleCenter); LE(tip, -1, 30);
            var r1 = New("r1", bar.transform); HList(r1, 12, 0, TextAnchor.MiddleLeft); LE(r1, -1, 56);
            layName = Txt(r1, "", 21, Theme.Gold, TextAnchor.MiddleLeft, true, "n", false); LE(layName, 240, 50);
            var box = New("sz", r1); HList(box, 6, 0, TextAnchor.MiddleLeft); LE(box, -1, 54, 1);
            laySize = Slider(box, 50, 200, 100, v => { if (laySel == null) return; var g = Get(laySel); g.z = Mathf.Round(v / 5) * 5; if (laySel == "age") g.z = Mathf.Max(AGE_MIN, g.z); layEdit[laySel] = g; PlaceLay(laySel); if (layName) layName.text = T(LayLabel.TryGetValue(laySel, out var l2) ? l2 : laySel) + "  " + Mathf.RoundToInt(Get(laySel).z) + "%"; }); // bản 46b: số % chạy theo thanh kéo
            var r2 = New("r2", bar.transform); HList(r2, 12, 0, TextAnchor.MiddleCenter); LE(r2, -1, 64);
            Btn(r2, "Về mặc định", () => { layEdit.Clear(); foreach (var k in layPics.Keys) PlaceLay(k); SelLay(laySel); }, "sec", 19, 220, 56);
            Btn(r2, "Huỷ", () => Show("settings"), "sec", 19, 160, 56);
            Btn(r2, "Lưu", () => { Prefs.lay = WriteLay(layEdit); ApplyLayout(); R.PushSaveSoon(); Show("settings"); Toast(T("Đã lưu vị trí nút.")); }, "main", 21, 200, 56);
            SelLay("attack");
            Show("layout");
        }
        Vector3 Get(string n) => layEdit.TryGetValue(n, out var v) ? v : new Vector3(0, 0, 100);
        void PlaceLay(string n)
        {
            if (!layPics.TryGetValue(n, out var im) || !tDef.TryGetValue(n, out var d)) return;
            var v = Get(n);
            // giữ nút trong màn hình (khung thật, màn dài hơn 16:9 thì rộng hơn 1920)
            var sz = ((RectTransform)im.transform.parent).rect.size; if (sz.x < 100 || sz.y < 100) sz = new Vector2(1920, 1080);
            float hk = Prefs.hud; // bản 23: cùng cỡ với trong ván
            var p = (d.pos + new Vector2(v.x, v.y)) * hk;
            float half = d.size * v.z / 200f * hk;
            float bx = d.ax * sz.x, by = d.ay * sz.y; // điểm neo tính từ góc trái dưới
            p.x = Mathf.Clamp(p.x, half - bx, sz.x - half - bx); p.y = Mathf.Clamp(p.y, half - by, sz.y - half - by);
            v.x = p.x / hk - d.pos.x; v.y = p.y / hk - d.pos.y; layEdit[n] = v;
            im.rectTransform.anchoredPosition = p; im.rectTransform.sizeDelta = Vector2.one * d.size * v.z / 100f * hk;
        }
        void SelLay(string n)
        {
            if (n == null || !layPics.ContainsKey(n)) return;
            laySel = n;
            foreach (var kv in layPics) kv.Value.color = kv.Key == n ? new Color(1f, 0.78f, 0.45f, 1) : new Color(1, 1, 1, 0.85f);
            if (layName) layName.text = T(LayLabel.TryGetValue(n, out var l) ? l : n) + "  " + Mathf.RoundToInt(Get(n).z) + "%";
            if (laySize) laySize.SetValueWithoutNotify(Get(n).z);
        }
    }
}
