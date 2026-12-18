// Nút cảm ứng cho bản điện thoại (Android / iOS, kể cả khi thử bằng Device Simulator của Unity).
// Bản PC không dựng lớp này: vẫn chơi bằng phím và chuột như cũ.
// Bên trái: cần gạt di chuyển (chạm chỗ nào trong nửa trái thì cần gạt hiện ở đó). Bên phải: kéo để xoay máy quay.
// Các nút chỉ ghi "ý muốn" vào Controls (giống bấm phím); luật chơi / máy chủ vẫn tự quyết định mọi thứ.
// Ảnh nút: StreamingAssets/ui/touch (Tấn công, Nhảy, Gầm, Tạm dừng, cần gạt là ảnh của Thắng; các nút còn lại vẽ cùng kiểu).
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TDM.Core;
using static TDM.Client.UiKit;
using Char = TDM.Core.Char;

namespace TDM.Client
{
    // một nút cảm ứng: bấm xuống / thả ra, nhiều ngón cùng lúc được
    public class TouchBtn : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        public System.Action down, up;
        public bool held, on;
        Image img; int pid = int.MinValue;
        public Image cd; public Text count; // vòng hồi chiêu, số còn lại
        static readonly Color OnCol = new Color(1f, 0.72f, 0.38f, 1), Press = new Color(0.78f, 0.78f, 0.78f, 1);
        void Awake() { img = GetComponent<Image>(); }
        public void OnPointerDown(PointerEventData e)
        {
            if (held) return;
            held = true; pid = e.pointerId; transform.localScale = Vector3.one * 0.9f; if (img) img.color = Press;
            down?.Invoke();
        }
        public void OnPointerUp(PointerEventData e) { if (e.pointerId == pid) Release(); }
        void OnDisable() { if (held) Release(); }
        void Release()
        {
            held = false; pid = int.MinValue; transform.localScale = Vector3.one; Tint();
            up?.Invoke();
        }
        public void SetOn(bool v) { if (on == v) return; on = v; if (!held) Tint(); }
        void Tint() { if (img) img.color = on ? OnCol : Color.white; }
        public void SetSprite(Sprite s) { if (img && s && img.sprite != s) img.sprite = s; }
        public void Cd(float f) { if (cd) { f = Mathf.Clamp01(f); cd.fillAmount = f; if (cd.enabled != f > 0.001f) cd.enabled = f > 0.001f; } }
        public void Count(string t) { if (count && count.text != t) count.text = t; }
    }

    // vùng chạm cả màn hình: cần gạt ở nửa trái, kéo xoay máy quay ở phần còn lại
    public class TouchPad : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        public RectTransform area, stickBase, knob;
        public float radius = 120;
        public Vector2 home = new Vector2(250, 250);
        int stickId = int.MinValue; Vector2 origin;
        readonly HashSet<int> lookIds = new HashSet<int>();
        bool Local(PointerEventData e, out Vector2 lp) => RectTransformUtility.ScreenPointToLocalPointInRectangle(area, e.position, e.pressEventCamera, out lp);
        public void OnPointerDown(PointerEventData e)
        {
            if (!Local(e, out var lp)) return;
            var r = area.rect;
            bool left = lp.x < r.xMin + r.width * 0.42f && lp.y < r.yMin + r.height * 0.75f;
            if (left && stickId == int.MinValue)
            {
                stickId = e.pointerId;
                // cần gạt hiện ngay dưới ngón tay (giữ trong màn hình)
                var p = lp - r.min; float m = radius + 30;
                p.x = Mathf.Clamp(p.x, m, r.width * 0.42f); p.y = Mathf.Clamp(p.y, m, r.height - m);
                stickBase.anchoredPosition = p; origin = r.min + p;
                Move(lp);
            }
            else lookIds.Add(e.pointerId);
        }
        public void OnDrag(PointerEventData e)
        {
            if (e.pointerId == stickId) { if (Local(e, out var lp)) Move(lp); }
            else if (lookIds.Contains(e.pointerId)) Controls.lookDelta += e.delta;
        }
        public void OnPointerUp(PointerEventData e)
        {
            if (e.pointerId == stickId) ResetStick();
            lookIds.Remove(e.pointerId);
        }
        void Move(Vector2 lp)
        {
            var d = (lp - origin) / radius; if (d.sqrMagnitude > 1) d.Normalize();
            knob.anchoredPosition = d * radius;
            float m = d.magnitude; // vùng chết nhỏ, sau đó tăng đều tới 1
            Controls.stick = m < 0.12f ? Vector2.zero : d / m * Mathf.InverseLerp(0.12f, 1f, m);
        }
        public void ResetStick()
        {
            stickId = int.MinValue; Controls.stick = Vector2.zero;
            if (knob) knob.anchoredPosition = Vector2.zero;
            if (stickBase) stickBase.anchoredPosition = home;
        }
        void OnDisable() { ResetStick(); lookIds.Clear(); }
    }

    // khung con phóng to k lần mà vẫn phủ đúng khung cha (điện thoại: chữ và bảng HUD to hơn)
    public class UiZoom : MonoBehaviour
    {
        public float k = 1.3f; Vector2 last;
        public static RectTransform Make(RectTransform parent, float k)
        {
            var rt = New("zoom", parent); rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f); rt.anchoredPosition = Vector2.zero;
            var z = rt.gameObject.AddComponent<UiZoom>(); z.k = k; z.Fit();
            return rt;
        }
        void Fit()
        {
            var rt = (RectTransform)transform; var pr = (RectTransform)transform.parent; var sz = pr.rect.size;
            last = sz; rt.sizeDelta = sz / k; rt.localScale = new Vector3(k, k, 1);
        }
        void LateUpdate() { var pr = (RectTransform)transform.parent; if (pr.rect.size != last) Fit(); }
    }

    public partial class Ui
    {
        RectTransform tLayer; TouchPad tPad;
        TouchBtn tAttack, tJump, tPrim, tLunge, tDash, tRoar, tPeel, tRip, tRelease, tRun, tUse, tWave, tView, tPause, tChat, tVoice, tSpec;
        public bool nearUse; // có thứ để nhặt / sửa ngay cạnh (HUD tính)
        static Sprite TS(string n)
        {
            var s = I18n.En ? UiArt.Get("touch/en_" + n + ".png") : null;
            return s ? s : UiArt.Get("touch/" + n + ".png");
        }
        TouchBtn TBtn(string art, float size, float x, float y, float ax = 1, float ay = 0)
        {
            var im = Img(tLayer, Color.white, TS(art), "t-" + art, true); im.preserveAspect = true;
            At(im.rectTransform, ax, ay, size, size, x, y, 0.5f, 0.5f);
            tDef[art] = new TDef { rt = im.rectTransform, pos = new Vector2(x, y), size = size, ax = ax, ay = ay, art = art };
            if (!im.sprite) { im.sprite = Circle; im.color = new Color(0.25f, 0.2f, 0.12f, 0.85f); var t = Txt(im.transform, art, 18, Theme.Ink, TextAnchor.MiddleCenter, true, "l", false); Fill(t.rectTransform); }
            return im.gameObject.AddComponent<TouchBtn>();
        }
        // phủ tối hình quạt lúc đang hồi chiêu (đầy = vừa dùng xong)
        static void AddCd(TouchBtn b)
        {
            var c = Img(b.transform, new Color(0, 0, 0, 0.6f), Circle, "cd"); Fill(c.rectTransform, 10, 10, 10, 10);
            c.type = Image.Type.Filled; c.fillMethod = Image.FillMethod.Radial360; c.fillOrigin = (int)Image.Origin360.Top; c.fillClockwise = false; c.fillAmount = 0; c.enabled = false;
            b.cd = c;
        }
        static void AddCount(TouchBtn b)
        {
            var t = Txt(b.transform, "", 30, Theme.Gold, TextAnchor.UpperRight, true, "n", false); Fill(t.rectTransform, 0, 0, 6, 2); Outline(t, 2); b.count = t;
        }
        // dựng lớp nút cảm ứng (chỉ gọi trên điện thoại). parent: màn HUD, toạ độ theo khung 1920x1080 không phóng to.
        void BuildTouch(RectTransform parent)
        {
            tLayer = Fill(New("touch", parent));
            // vùng kéo cả màn hình nằm dưới cùng, các nút đè lên trên
            var padImg = Img(tLayer, new Color(0, 0, 0, 0), null, "pad", true); Fill(padImg.rectTransform);
            tPad = padImg.gameObject.AddComponent<TouchPad>(); tPad.area = tLayer;
            var sb = Img(tLayer, new Color(1, 1, 1, 0.82f), UiArt.Get("touch/stick_base.png") ?? Circle, "stick"); sb.preserveAspect = true;
            tPad.stickBase = sb.rectTransform; At(tPad.stickBase, 0, 0, 300, 300, 0, 0, 0.5f, 0.5f); tPad.stickBase.anchoredPosition = tPad.home = new Vector2(260, 250);
            var kn = Img(sb.transform, Color.white, UiArt.Get("touch/stick_knob.png") ?? Circle, "knob"); kn.preserveAspect = true;
            tPad.knob = kn.rectTransform; At(tPad.knob, 0.5f, 0.5f, 140, 140, 0, 0, 0.5f, 0.5f); tPad.radius = 115;
            tDef.Clear(); tDef["stick"] = new TDef { rt = tPad.stickBase, pos = tPad.home, size = 300, ax = 0, ay = 0, art = "stick_base" };

            // cụm nút góc phải dưới (toạ độ là tâm nút tính từ góc phải dưới)
            tAttack = TBtn("attack", 235, -205, 205); tAttack.down = () => Controls.Press(Controls.Act.Attack);
            tJump = TBtn("jump", 175, -455, 130); tJump.down = () => Controls.Press(Controls.Act.Jump);
            tPrim = TBtn("grab", 160, -430, 345); tPrim.down = () => Controls.Press(Controls.Act.Primary);
            tLunge = TBtn("lunge", 150, -215, 455); tLunge.down = () => Controls.Press(Controls.Act.Lunge);
            tDash = TBtn("dash", 150, -215, 455); tDash.down = () => Controls.Press(Controls.Act.Lunge);
            tRoar = TBtn("roar", 140, -640, 120); tRoar.down = () => Controls.Press(Controls.Act.Roar);
            tPeel = TBtn("peel", 140, -640, 120); tPeel.down = () => Controls.Press(Controls.Act.Peel);
            tRip = TBtn("rip", 140, -620, 300); tRip.down = () => Controls.Press(Controls.Act.Drop); AddCount(tRip);
            tRelease = TBtn("release", 140, -800, 240); tRelease.down = () => Controls.Press(Controls.Act.Emote); // thả khỉ đang cầm
            tSpec = TBtn("spec", 200, -205, 205); tSpec.down = () => Controls.Press(Controls.Act.Attack);
            // bên trái, trên cần gạt: chạy (bấm bật / tắt để khỏi phải giữ thêm một ngón), nhặt / sửa (giữ)
            AddCd(tLunge); AddCd(tDash); AddCd(tRoar); AddCd(tPeel); AddCount(tPeel);
            tRun = TBtn("run", 150, 130, 560, 0, 0); tRun.down = () => { Controls.sprintHeld = !Controls.sprintHeld; };
            tUse = TBtn("use", 150, 300, 600, 0, 0); tUse.down = () => Controls.useHeld = true; tUse.up = () => Controls.useHeld = false;
            // hàng nút nhỏ trên cùng bên phải
            tPause = TBtn("pause", 110, -75, -75, 1, 1); tPause.down = () => R.PauseGame();
            tView = TBtn("view", 100, -190, -75, 1, 1); tView.down = () => Controls.Press(Controls.Act.ToggleView);
            tWave = TBtn("wave", 100, -300, -75, 1, 1); tWave.down = () => Controls.Press(Controls.Act.Emote);
            tChat = TBtn("chat", 100, -410, -75, 1, 1); tChat.down = () => { if (R.online) OpenChat(); };
            tVoice = TBtn("voice", 100, -520, -75, 1, 1); tVoice.down = () => Controls.voiceHeld = true; tVoice.up = () => Controls.voiceHeld = false;
            ApplyLayout();
        }

        // ---------------- vị trí / cỡ nút do người chơi chỉnh (Prefs.lay = "tên:dx:dy:phần trăm cỡ;")
        public class TDef { public RectTransform rt; public Vector2 pos; public float size, ax, ay; public string art; }
        readonly Dictionary<string, TDef> tDef = new Dictionary<string, TDef>();
        // tên nút hiện trong màn chỉnh (nút chỉ thấy khi trực tuyến vẫn chỉnh được)
        static readonly string[] LayNames = { "stick", "attack", "jump", "grab", "lunge", "roar", "rip", "release", "run", "use", "pause", "view", "wave", "chat", "voice" };
        public static Dictionary<string, Vector3> ParseLay(string s)
        {
            var d = new Dictionary<string, Vector3>();
            if (string.IsNullOrEmpty(s)) return d;
            foreach (var part in s.Split(';'))
            {
                var f = part.Split(':'); if (f.Length != 4) continue;
                if (int.TryParse(f[1], out int x) && int.TryParse(f[2], out int y) && int.TryParse(f[3], out int k)) d[f[0]] = new Vector3(x, y, Mathf.Clamp(k, 50, 200));
            }
            return d;
        }
        public static string WriteLay(Dictionary<string, Vector3> d)
        {
            var sb = new System.Text.StringBuilder();
            foreach (var kv in d)
            {
                var v = kv.Value; int x = Mathf.Clamp(Mathf.RoundToInt(v.x), -1900, 1900), y = Mathf.Clamp(Mathf.RoundToInt(v.y), -1000, 1000), k = Mathf.Clamp(Mathf.RoundToInt(v.z), 50, 200);
                if (x == 0 && y == 0 && k == 100) continue;
                sb.Append(kv.Key).Append(':').Append(x).Append(':').Append(y).Append(':').Append(k).Append(';');
            }
            return sb.ToString();
        }
        // dời / đổi cỡ các nút theo Prefs.lay; nút "dash" và "peel" đi theo "lunge" và "roar" (cùng chỗ, khác vai)
        public void ApplyLayout()
        {
            if (!tLayer) return;
            var d = ParseLay(Prefs.lay);
            foreach (var kv in tDef)
            {
                string key = kv.Key == "dash" ? "lunge" : kv.Key == "peel" ? "roar" : kv.Key == "spec" ? "attack" : kv.Key;
                var v = d.TryGetValue(key, out var o) ? o : new Vector3(0, 0, 100);
                var t = kv.Value; t.rt.anchoredPosition = t.pos + new Vector2(v.x, v.y); t.rt.sizeDelta = Vector2.one * t.size * v.z / 100f;
                if (kv.Key == "stick") { tPad.home = t.pos + new Vector2(v.x, v.y); tPad.radius = 115 * v.z / 100f; tPad.knob.sizeDelta = Vector2.one * 140 * v.z / 100f; }
            }
        }
        // hiện / ẩn từng nút theo vai và tình huống (gọi mỗi khung lúc đang chơi)
        void TickTouch(Game G)
        {
            if (!tLayer) return;
            var p = G.player; if (p == null) return;
            bool alive = p.alive && !p.escaped, mon = p.monster, held = p.grabbedBy != null;
            bool hold = mon && p.holding != null;
            Show(tPad, true);
            Show(tPad.stickBase, alive);
            Show(tAttack, alive); Show(tSpec, !alive);
            Show(tJump, alive);
            // nút phụ: quái tóm / đổi cầm 1-2 tay; khỉ có súng cao su thì bắn
            bool prim = alive && !held && (mon || p.gun != null);
            Show(tPrim, prim);
            if (prim) tPrim.SetSprite(TS(!mon ? "fire" : hold && G.mode != "nhiem" ? (p.hand2 ? "hand1" : "hand2") : "grab"));
            Show(tLunge, alive && mon); Show(tRoar, alive && mon && !p.infected);
            // cầm 1 tay: nút này nhổ tay khỉ; cầm 2 tay: nút này xé đôi (chữ XÉ hiện trên nút)
            Show(tRip, alive && mon && ((hold && (p.holding.arms > 0 || (p.hand2 && G.mode != "nhiem"))) || (!hold && p.limb > 0)));
            tRip.Count(hold && p.hand2 && G.mode != "nhiem" ? (I18n.En ? "TEAR" : "XÉ") : "");
            Show(tRelease, alive && hold && p.killK == 0);
            Show(tDash, alive && !mon); Show(tPeel, alive && !mon);
            if (mon) { tLunge.Cd(p.lungeCd / 5); tRoar.Cd(p.roarCd / 12); }
            else
            {
                tDash.Cd(p.dashCd / Tuning.Dash.cd);
                tPeel.Cd(p.peels < Tuning.Peel.max ? 1 - p.peelRe / Tuning.Peel.re : 0);
                tPeel.Count(p.peels > 0 ? "x" + p.peels : "");
            }
            Show(tRun, alive && !held);
            if (!alive && Controls.sprintHeld) Controls.sprintHeld = false;
            tRun.SetOn(Controls.sprintHeld);
            Show(tUse, alive && !mon && (nearUse || tUse.held));
            Show(tWave, alive && !held && !hold); Show(tView, alive);
            Show(tChat, R.online); Show(tVoice, R.online && room != null && Net.Adult);
            tVoice.SetOn(tVoice.held);
        }
    }
}
