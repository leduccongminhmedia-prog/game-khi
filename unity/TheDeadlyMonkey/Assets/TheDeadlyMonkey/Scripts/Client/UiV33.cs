// Bản 33: vòng chọn hành động trong ván (Q trên máy tính, nút Vẫy tay trên điện thoại): chọn một trong các biểu cảm đã có.
using UnityEngine;
using UnityEngine.UI;
using TDM.Core;
using static TDM.Client.UiKit;

namespace TDM.Client
{
    public partial class Ui
    {
        RectTransform emoWheel; RectTransform emoRing;
        public bool EmoWheelOpen => emoWheel && emoWheel.gameObject.activeSelf;
        public void ToggleEmoWheel() { if (EmoWheelOpen) CloseEmoWheel(); else OpenEmoWheel(); }
        public void OpenEmoWheel()
        {
            if (cur != "hud" && cur != "HUD") { var h = scr.ContainsKey("hud") ? "hud" : "HUD"; if (cur != h) return; }
            if (!emoWheel) BuildEmoWheel();
            RenderEmoWheel();
            emoWheel.gameObject.SetActive(true); emoWheel.SetAsLastSibling();
            if (!Platform.Touch) Controls.Lock(false);
        }
        public void CloseEmoWheel(bool relock = true)
        {
            if (!EmoWheelOpen) return;
            emoWheel.gameObject.SetActive(false);
            if (relock && !Platform.Touch && (cur == "hud" || cur == "HUD")) Controls.Lock(true);
        }
        void BuildEmoWheel()
        {
            emoWheel = New("emoWheel", root); Fill(emoWheel);
            var dim = Img(emoWheel, new Color(0, 0, 0, 0.5f), null, "dim", true); Fill(dim.rectTransform);
            var db = dim.gameObject.AddComponent<Button>(); db.targetGraphic = dim; db.transition = Selectable.Transition.None; db.onClick.AddListener(() => CloseEmoWheel());
            emoRing = New("ring", emoWheel); At(emoRing, 0.5f, 0.5f, 640, 640);
            // vòng nền mờ và tâm
            var halo = Img(emoRing, new Color(0.05f, 0.035f, 0.02f, 0.78f), Circle, "bg"); At(halo.rectTransform, 0.5f, 0.5f, 600, 600);
            var ol = halo.gameObject.AddComponent<UnityEngine.UI.Outline>(); ol.effectColor = new Color(1f, 0.78f, 0.3f, 0.5f); ol.effectDistance = new Vector2(3, -3);
            var mid = Img(emoRing, new Color(0.13f, 0.09f, 0.05f, 0.95f), Circle, "mid", true); At(mid.rectTransform, 0.5f, 0.5f, 210, 210);
            var mb = mid.gameObject.AddComponent<Button>(); mb.targetGraphic = mid; mb.onClick.AddListener(() => { OnClickSfx?.Invoke(); CloseEmoWheel(); });
            var t1 = HeadTxt(mid.transform, L("CHỌN HÀNH ĐỘNG", "PICK AN ACTION"), 22, Theme.Gold); At(t1.rectTransform, 0.5f, 0.5f, 190, 60, 0, 22);
            var t2 = Txt(mid.transform, Platform.Touch ? L("Chạm ngoài để đóng", "Tap outside to close") : L("Q hoặc bấm ra ngoài để đóng", "Q or click outside to close"), 16, Theme.Mut, TextAnchor.MiddleCenter, false, "hint", false); At(t2.rectTransform, 0.5f, 0.5f, 180, 50, 0, -36);
            emoWheel.gameObject.SetActive(false);
        }
        void RenderEmoWheel()
        {
            for (int i = emoRing.childCount - 1; i >= 0; i--) { var ch = emoRing.GetChild(i); if (ch.name.StartsWith("slot")) Object.Destroy(ch.gameObject); }
            int n = Catalog.Emote.Length; float R = 205;
            for (int k = 0; k < n; k++)
            {
                var it = Catalog.Emote[k]; bool own = Controls.EmoteOwned(k); int kk = k;
                float a = Mathf.PI / 2 - k * Mathf.PI * 2 / n; // bắt đầu ở trên, đi theo chiều kim đồng hồ
                var slot = Img(emoRing, own ? new Color(0.2f, 0.13f, 0.07f, 0.97f) : new Color(0.1f, 0.09f, 0.08f, 0.92f), Circle, "slot" + k, true);
                At(slot.rectTransform, 0.5f, 0.5f, 150, 150, Mathf.Cos(a) * R, Mathf.Sin(a) * R);
                var so = slot.gameObject.AddComponent<UnityEngine.UI.Outline>(); so.effectColor = own ? Theme.Gold : new Color(0.4f, 0.38f, 0.34f, 0.8f); so.effectDistance = new Vector2(3, -3);
                var bt = slot.gameObject.AddComponent<Button>(); bt.targetGraphic = slot; slot.gameObject.AddComponent<PressPop>();
                var cs = bt.colors; cs.highlightedColor = new Color(1.3f, 1.2f, 1.05f, 1); cs.pressedColor = new Color(0.75f, 0.7f, 0.65f, 1); cs.colorMultiplier = 1.3f; bt.colors = cs;
                bt.onClick.AddListener(() =>
                {
                    OnClickSfx?.Invoke();
                    if (!Controls.EmoteOwned(kk)) { Toast(L("Mua hành động này trong Tủ đồ (tab Biểu cảm) trước.", "Buy this action in the Wardrobe (Emotes tab) first.")); return; }
                    Controls.emote = true; Controls.emoteId = kk; CloseEmoWheel();
                });
                var dot = Img(slot.transform, own ? Cv.Hex((int)it.c) : new Color(0.3f, 0.28f, 0.26f, 1), Circle, "dot"); At(dot.rectTransform, 0.5f, 0.5f, 58, 58, 0, 22);
                var nm = HeadTxt(slot.transform, I18n.En && it.nameEn != null ? it.nameEn : it.name, 20, own ? Theme.Ink : Theme.Mut); At(nm.rectTransform, 0.5f, 0.5f, 140, 30, 0, -24);
                string sub = own ? (Platform.Touch ? "" : L("phím " + (k + 1), "key " + (k + 1))) : L("Khoá · " + it.price, "Locked · " + it.price);
                if (sub != "") { var st = Txt(slot.transform, sub, 15, own ? Theme.Mut : Theme.Blood2, TextAnchor.MiddleCenter, false, "sub", false); At(st.rectTransform, 0.5f, 0.5f, 140, 24, 0, -48); }
            }
        }
    }
}
