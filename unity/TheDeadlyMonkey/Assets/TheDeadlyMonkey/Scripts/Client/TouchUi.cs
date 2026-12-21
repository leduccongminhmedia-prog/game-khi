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
    public class TouchBtn : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler
    {
        public System.Action down, up;
        public bool held, on, look = true; // look: kéo ngón đang giữ nút thì vẫn xoay được máy quay (bản 24)
        public int presses; // số lần bấm (bài thử tự động đếm)
        Image img; int pid = int.MinValue;
        public Image cd; public Text count; // vòng hồi chiêu, số còn lại
        static readonly Color OnCol = new Color(1f, 0.72f, 0.38f, 1), Press = new Color(0.78f, 0.78f, 0.78f, 1);
        void Awake() { img = GetComponent<Image>(); }
        public void OnPointerDown(PointerEventData e)
        {
            if (held) return;
            held = true; pid = e.pointerId; transform.localScale = Vector3.one * 0.9f; if (img) img.color = Press;
            presses++; down?.Invoke();
        }
        public void OnDrag(PointerEventData e) { if (look && e.pointerId == pid) Controls.lookDelta += e.delta; }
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

    // bản 35: kéo thẳng nhãn tuổi 18+ trong ván để dời chỗ (không cần vào Cài đặt > Chỉnh nút); thả tay là lưu
    public class DragMove : MonoBehaviour, IDragHandler, IEndDragHandler
    {
        public System.Action<Vector2> moved; public System.Action done;
        public void OnDrag(PointerEventData e)
        {
            var rt = (RectTransform)transform; var pr = rt.parent as RectTransform; if (!pr) return;
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(pr, e.position, e.pressEventCamera, out var a) &&
                RectTransformUtility.ScreenPointToLocalPointInRectangle(pr, e.position - e.delta, e.pressEventCamera, out var b))
            { rt.anchoredPosition += a - b; moved?.Invoke(rt.anchoredPosition); }
        }
        public void OnEndDrag(PointerEventData e) => done?.Invoke();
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
        public void SetK(float nk) { if (Mathf.Abs(k - nk) < 1e-4f) return; k = nk; Fit(); }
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
        TouchBtn tAttack, tJump, tPrim, tLunge, tDash, tRoar, tRelease, tUse, tWave, tView, tPause, tChat, tVoice, tSpec, tItem, tPing, tSkill;
        public bool nearUse; // có thứ để nhặt / sửa ngay cạnh (HUD tính)
        static Sprite TS(string n) => UiArt.Get("touch2/" + n + ".png");
        // chữ dưới nút (ảnh nút chỉ có biểu tượng, chữ theo ngôn ngữ do mã vẽ)
        static readonly Dictionary<string, string[]> TLAB = new Dictionary<string, string[]>
        {
            ["attack"] = new[] { "Tấn công", "Attack" }, ["punch"] = new[] { "Đấm", "Punch" }, ["jump"] = new[] { "Nhảy", "Jump" }, ["grab"] = new[] { "Tóm", "Grab" },
            ["pickbody"] = new[] { "Nhặt xác", "Pick body" }, ["hand1"] = new[] { "Cầm 1 tay", "1 hand" }, ["hand2"] = new[] { "Cầm 2 tay", "2 hands" }, ["pickarm"] = new[] { "Nhặt tay", "Pick arm" }, ["throw"] = new[] { "Ném", "Throw" }, ["stone"] = new[] { "Ném sỏi", "Throw stone" }, ["putdown"] = new[] { "Đặt xuống", "Put down" }, ["fire"] = new[] { "Bắn", "Shoot" }, ["lunge"] = new[] { "Lao", "Lunge" },
            ["dash"] = new[] { "Lướt", "Dash" }, ["roar"] = new[] { "Gầm", "Roar" }, ["release"] = new[] { "Thả", "Release" },
            ["drop"] = new[] { "Bỏ ná", "Drop" }, ["spec"] = new[] { "Đổi người", "Switch" }, ["use"] = new[] { "Nhặt · Sửa", "Use" },
            ["wave"] = new[] { "Vẫy tay", "Wave" }, ["view"] = new[] { "Góc nhìn", "View" }, ["pause"] = new[] { "", "" }, ["chat"] = new[] { "Chat", "Chat" }, ["voice"] = new[] { "Nói", "Talk" },
            ["light"] = new[] { "Đèn pin", "Flashlight" }, ["smoke"] = new[] { "Bom khói", "Smoke" }, ["bandage"] = new[] { "Băng", "Bandage" }, ["hide"] = new[] { "Trốn", "Hide" },
            ["unhide"] = new[] { "Ra ngoài", "Get out" }, ["open"] = new[] { "Mở tủ", "Open" }, ["ping"] = new[] { "Báo hiệu", "Ping" }, ["lure"] = new[] { "Giả giọng", "Fake call" }, ["help"] = new[] { "Kêu cứu", "Call help" }, ["carry"] = new[] { "Cõng bạn", "Carry" }, ["putdown"] = new[] { "Đặt xuống", "Put down" }, ["skill"] = new[] { "Kỹ năng", "Skill" }, ["skill_sense"] = new[] { "Đánh hơi", "Sniff" }, ["skill_invis"] = new[] { "Tàng hình", "Vanish" }, ["skill_trap"] = new[] { "Bẫy dán", "Glue trap" }, ["emo"] = new[] { "Biểu cảm", "Emote" },
            // bản 26
            ["crate"] = new[] { "Bê thùng", "Lift crate" }, ["place"] = new[] { "Đặt thùng", "Put down" }, ["pry"] = new[] { "Cạy nắp", "Pry open" }, ["freecage"] = new[] { "Mở lồng", "Open cage" }, ["call"] = new[] { "Gọi thang", "Call lift" }, ["lockx"] = new[] { "Khoá lối", "Lock exit" }, ["breakw"] = new[] { "Phá tường", "Break wall" },
        };
        static string TL(string key) => TLAB.TryGetValue(key, out var v) ? v[I18n.En ? 1 : 0] : key;
        readonly Dictionary<TouchBtn, Text> tLab = new Dictionary<TouchBtn, Text>();
        // bản 35: nút trong ván to hơn 20% (cụm dưới) và hàng nút nhỏ trên cùng to hơn
        const float BTN_K = 1.2f;
        TouchBtn TBtn(string art, float size, float x, float y, float ax = 1, float ay = 0)
        {
            if (ay == 0) { size *= BTN_K; x *= BTN_K; y *= BTN_K; }
            var im = Img(tLayer, Color.white, TS(art), "t-" + art, true); im.preserveAspect = true;
            At(im.rectTransform, ax, ay, size, size, x, y, 0.5f, 0.5f);
            tDef[art] = new TDef { rt = im.rectTransform, pos = new Vector2(x, y), size = size, ax = ax, ay = ay, art = art };
            if (!im.sprite) { im.sprite = Circle; im.color = new Color(0.25f, 0.2f, 0.12f, 0.85f); }
            var b = im.gameObject.AddComponent<TouchBtn>();
            // chữ nằm dưới nút, đi theo nút khi người chơi dời / đổi cỡ
            var t = Txt(im.transform, TL(art), 24, Cv.Hex(0xE6E1D3), TextAnchor.UpperCenter, false, "lab", false); t.font = FHead;
            var lr = t.rectTransform; lr.anchorMin = new Vector2(0.5f, 0); lr.anchorMax = new Vector2(0.5f, 0); lr.pivot = new Vector2(0.5f, 1); lr.sizeDelta = new Vector2(220, 32); lr.anchoredPosition = new Vector2(0, 4);
            t.raycastTarget = false; var sh = t.gameObject.AddComponent<Shadow>(); sh.effectColor = new Color(0, 0, 0, 0.9f); sh.effectDistance = new Vector2(2, -2);
            var ol = t.gameObject.AddComponent<Outline>(); ol.effectColor = new Color(0.08f, 0.05f, 0.02f, 0.8f); ol.effectDistance = new Vector2(1.2f, -1.2f);
            tLab[b] = t;
            return b;
        }
        void TSet(TouchBtn b, string art, string lab = null)
        {
            b.SetSprite(TS(art));
            if (tLab.TryGetValue(b, out var t)) { string s = TL(lab ?? art); if (t.text != s) t.text = s; }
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
            var sb = Img(tLayer, new Color(1, 1, 1, 0.82f), UiArt.Get("touch2/stick_base.png") ?? Circle, "stick"); sb.preserveAspect = true;
            tPad.stickBase = sb.rectTransform; At(tPad.stickBase, 0, 0, 270, 270, 0, 0, 0.5f, 0.5f); tPad.stickBase.anchoredPosition = tPad.home = new Vector2(190, 190);
            var kn = Img(sb.transform, Color.white, UiArt.Get("touch2/stick_knob.png") ?? Circle, "knob"); kn.preserveAspect = true;
            tPad.knob = kn.rectTransform; At(tPad.knob, 0.5f, 0.5f, 125, 125, 0, 0, 0.5f, 0.5f); tPad.radius = 104;
            tDef.Clear(); tDef["stick"] = new TDef { rt = tPad.stickBase, pos = tPad.home, size = 270, ax = 0, ay = 0, art = "stick_base" };

            // cụm nút góc phải dưới (toạ độ là tâm nút tính từ góc phải dưới)
            // bản 23: cụm nút nhỏ hơn ~30%, xếp vòng quanh nút chính ở góc phải dưới.
            // bản 24: lệnh bấm của Tấn công, Chạy và Quái ở đây trước nằm sau dấu // nên ba nút này không làm gì
            tAttack = TBtn("attack", 150, -135, 140); tAttack.down = () => { atkRepT = ATK_REP; Controls.Press(Controls.Act.Attack); };
            tJump = TBtn("jump", 104, -300, 90); tJump.down = () => Controls.Press(Controls.Act.Jump);
            tPrim = TBtn("grab", 100, -280, 235);
            // bản 33: đang cầm xác / cánh tay: giữ nút = giơ theo hướng nhìn, chạm nhanh = ném
            // bản 35: đang cầm mà có khỉ trong tầm thì nút này là Tóm (bỏ xác, tóm khỉ)
            tPrim.down = () => { var g = Ui.Me != null ? Ui.Me.R.G : null; var pp = g != null ? g.player : null; if (pp != null && pp.monster && pp.limb != 0 && !g.CubInReach(pp)) Controls.CarryDown(); else Controls.Press(Controls.Act.Primary); };
            tPrim.up = () => { var g = Ui.Me != null ? Ui.Me.R.G : null; var pp = g != null ? g.player : null; Controls.CarryUp(pp != null && pp.monster && pp.limb != 0); };
            tLunge = TBtn("lunge", 96, -120, 300); tLunge.down = () => Controls.Press(Controls.Act.Lunge);
            tDash = TBtn("dash", 96, -120, 300); tDash.down = () => Controls.Press(Controls.Act.Lunge);
            tRoar = TBtn("roar", 92, -470, 90); tRoar.down = () => Controls.Press(Controls.Act.Roar);
            tRelease = TBtn("release", 92, -580, 345); tRelease.down = () => { var pl = R.G?.player; Controls.Press(pl != null && !pl.monster ? Controls.Act.Drop : Controls.Act.Emote); }; // quái: thả khỉ / xác đang cầm; khỉ: bỏ ná xuống
            tSpec = TBtn("spec", 140, -135, 140); tSpec.down = () => Controls.Press(Controls.Act.Attack);
            // bên trái cạnh cần gạt: nhặt / sửa (giữ). Bản 35: bỏ nút Chạy, kéo cần gạt hết cỡ là chạy nhanh
            AddCd(tLunge); AddCd(tDash); AddCd(tRoar);
            tUse = TBtn("use", 96, 360, 95, 0, 0); tUse.down = () => Controls.useHeld = true; tUse.up = () => Controls.useHeld = false;
            // bản 11: vật phẩm đang cầm (đèn pin / bom khói / băng) và ping "Quái ở đây"
            tItem = TBtn("light", 92, -500, 215); tItem.down = () => Controls.Press(Controls.Act.Item);
            tPing = TBtn("ping", 90, -580, -60, 1, 1); tPing.down = () => Controls.Press(Controls.Act.Ping); AddCd(tPing); // bản 23: hàng nút nhỏ góc phải trên
            // bản 15: kỹ năng riêng của mặt quái (đánh hơi / tàng hình / đặt bẫy)
            tSkill = TBtn("skill", 88, -400, 310); tSkill.down = () => Controls.Press(Controls.Act.Skill); AddCd(tSkill);
            { var sim = tSkill.GetComponent<Image>(); var sp0 = TS("skill_sense"); if (sp0) { sim.sprite = sp0; sim.color = Color.white; } }
            // hàng nút nhỏ trên cùng bên phải
            tPause = TBtn("pause", 90, -60, -60, 1, 1); tPause.down = () => R.PauseGame();
            tView = TBtn("view", 90, -164, -60, 1, 1); tView.down = () => Controls.Press(Controls.Act.ToggleView);
            tWave = TBtn("wave", 90, -268, -60, 1, 1); tWave.down = () => Ui.Me?.ToggleEmoWheel(); // bản 33: nút Vẫy tay mở vòng chọn hành động // bản 15: bấm liên tục đổi qua các biểu cảm đã có
            tChat = TBtn("chat", 90, -372, -60, 1, 1); tChat.down = () => { if (R.online) OpenChat(); };
            tVoice = TBtn("voice", 90, -476, -60, 1, 1); tVoice.down = () => Controls.voiceHeld = true; tVoice.up = () => Controls.voiceHeld = false;
            // bản 23: nhãn tuổi trong ván là một mục dời được như các nút (ảnh 18+ của bạn), luôn hiện
            { var asp = UiArt.Get("lobby/m_18.png"); tAge = Img(tLayer, Color.white, asp ?? Round, "t-age"); tAge.preserveAspect = true; tAge.raycastTarget = true; if (!asp) tAge.color = new Color(0.08f, 0.08f, 0.08f, 0.9f);
              var dm = tAge.gameObject.AddComponent<DragMove>(); dm.done = SaveAgePos;
              At(tAge.rectTransform, 1, 1, 46, 46, -30, -146, 0.5f, 0.5f); tDef["age"] = new TDef { rt = tAge.rectTransform, pos = new Vector2(-30, -146), size = 46, ax = 1, ay = 1, art = "age" };
              tAgeT = Txt(tAge.transform, "", 20, Theme.Ink, TextAnchor.MiddleCenter, true, "t", false); Fill(tAgeT.rectTransform); tAgeT.raycastTarget = false; }
            foreach (var b in new[] { tPause, tView, tWave, tChat, tVoice, tPing }) b.look = false;
            ApplyLayout();
        }
        Image tAge; Text tAgeT;
        void SaveAgePos()
        {
            if (!tAge || !tDef.TryGetValue("age", out var t)) return;
            float hk = Mathf.Max(0.1f, Prefs.hud); var off = tAge.rectTransform.anchoredPosition / hk - t.pos;
            var d = ParseLay(Prefs.lay); float k = d.TryGetValue("age", out var o) ? o.z : 100;
            d["age"] = new Vector3(off.x, off.y, k); Prefs.lay = WriteLay(d); R.PushSaveSoon();
        }
        float atkRepT; const float ATK_REP = 0.2f;
        // bản 24: lớp đổi liên tục (HUD, nút cảm ứng) có Canvas riêng: đổi chữ / vòng hồi chiêu chỉ dựng lại lớp đó, không dựng lại cả giao diện
        static void SubCanvas(RectTransform rt)
        {
            if (!rt || rt.GetComponent<Canvas>()) return;
            rt.gameObject.AddComponent<Canvas>(); rt.gameObject.AddComponent<GraphicRaycaster>();
        }
        // nhãn tuổi: ảnh "18+" có sẵn chữ; vùng khác (ví dụ 16+) thì vẽ chữ lên nền tối
        void TickAge() { if (!tAge) return; string l = Net.AgeLabel; bool art = l == "18+" && UiArt.Get("lobby/m_18.png") != null; if (tAge.sprite != (art ? UiArt.Get("lobby/m_18.png") : Round)) { tAge.sprite = art ? UiArt.Get("lobby/m_18.png") : Round; tAge.color = art ? Color.white : new Color(0.08f, 0.08f, 0.08f, 0.9f); } var tt = art ? "" : l; if (tAgeT.text != tt) tAgeT.text = tt; }

        // ---------------- vị trí / cỡ nút do người chơi chỉnh (Prefs.lay = "tên:dx:dy:phần trăm cỡ;")
        public class TDef { public RectTransform rt; public Vector2 pos; public float size, ax, ay; public string art; }
        readonly Dictionary<string, TDef> tDef = new Dictionary<string, TDef>();
        // tên nút hiện trong màn chỉnh (nút chỉ thấy khi trực tuyến vẫn chỉnh được)
        static readonly string[] LayNames = { "stick", "attack", "jump", "grab", "lunge", "roar", "release", "use", "light", "ping", "skill", "pause", "view", "wave", "chat", "voice", "age" };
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
        // dời / đổi cỡ các nút theo Prefs.lay; nút "dash" đi theo "lunge" (cùng chỗ, khác vai)
        public void ApplyLayout()
        {
            if (hcZoom) hcZoom.SetK(Prefs.hud);
            if (!tLayer) return;
            var d = ParseLay(Prefs.lay);
            foreach (var kv in tDef)
            {
                string key = kv.Key == "dash" ? "lunge" : kv.Key == "spec" ? "attack" : kv.Key;
                var v = d.TryGetValue(key, out var o) ? o : new Vector3(0, 0, 100); if (key == "age") v.z = Mathf.Max(80, v.z);
                float hk = Prefs.hud; // bản 23: "Cỡ nút và chữ trong ván" phóng cả cỡ lẫn khoảng cách tới góc
                var t = kv.Value; t.rt.anchoredPosition = (t.pos + new Vector2(v.x, v.y)) * hk; t.rt.sizeDelta = Vector2.one * t.size * v.z / 100f * hk;
                var lab = t.rt.Find("lab"); if (lab) lab.localScale = Vector3.one * Mathf.Clamp(t.size * v.z / 100f * hk / 110f, 0.7f, 1.1f);
                if (kv.Key == "stick") { tPad.home = (t.pos + new Vector2(v.x, v.y)) * hk; tPad.radius = 88 * v.z / 100f * hk; tPad.knob.sizeDelta = Vector2.one * 107 * v.z / 100f * hk; }
            }
        }
        static bool NearPick(Game G, Char p) { foreach (var k in G.pickups) if (k.on && k.kind < PickK.Radio && (k.kind != 0 ? p.item == 0 : p.gun == null) && Near(p, k.p, 1.6f, 1.3f)) return true; foreach (var s in G.tasks) if (!s.done && Near(p, s.p, 1.9f)) return true; return false; }
        // hiện / ẩn từng nút theo vai và tình huống (gọi mỗi khung lúc đang chơi)
        void TickTouch(Game G)
        {
            if (!tLayer) return;
            var p = G.player; if (p == null) return;
            bool alive = p.alive && !p.escaped, mon = p.monster, held = p.grabbedBy != null, hid = alive && p.hideIn >= 0;
            bool hold = mon && p.holding != null;                 // quái đang cầm khỉ sống
            var carry = mon ? G.Carried(p) : null;                // bản 24: quái đang cầm xác / cánh tay
            bool free = alive && !held && !hid && !p.jail && p.turnT <= 0;                   // đi lại bình thường (không bị tóm, không trốn tủ)
            Show(tPad, true);
            Show(tPad.stickBase, free || (alive && p.jail && p.turnT <= 0)); // bản 49: trong lồng vẫn đi lại được
            // nút chính: quái chém / giết khỉ đang cầm / ném xác; khỉ đấm; bị tóm thì nút này thành Giãy; chết thì đổi người xem
            Show(tSpec, !alive);
            Show(tAttack, alive && !hid && !held && !p.jail && p.turnT <= 0);
            // bản 35: giữ nút Tấn công (kể cả vừa giữ vừa kéo xoay màn hình) thì tự đánh liên tục, không phải bấm dồn
            if (tAttack.held && alive && !hid && !held) { atkRepT -= Time.unscaledDeltaTime; if (atkRepT <= 0) { atkRepT = ATK_REP; Controls.Press(Controls.Act.Attack); } }
            if (alive) { if (!mon) TSet(tAttack, p.crate >= 0 ? "attack" : "punch", p.crate >= 0 ? "throw" : null); else TSet(tAttack, "attack"); }
            // nhảy (bị tóm thì khỉ không tự thoát được, chỉ đồng đội cứu, nên ẩn cả nhảy lẫn đấm)
            Show(tJump, free);
            // nút phụ: quái tóm khỉ hoặc nhặt xác; khỉ có ná thì bắn
            Body near = mon && free && !hold && carry == null ? G.BodyInReach(p) : null;
            bool prim = free && ((mon && !hold) || (mon && hold && p.killK == 0 && G.mode != "nhiem") || (!mon && p.gun != null) || (!mon && G.Vuot && p.stones > 0)); // bản 44: Vượt nước: nút Ném sỏi; đang cầm xác mà có khỉ gần: Tóm bỏ xác, tóm khỉ; bản 28: đang cầm khỉ thì nút này đổi 1 tay / 2 tay
            Show(tPrim, prim);
            if (prim) { if (!mon && p.gun == null) TSet(tPrim, "grab", "stone"); else if (!mon) TSet(tPrim, "fire"); else if (hold) TSet(tPrim, p.hand2 ? "hand1" : "hand2"); else if (carry != null && !G.CubInReach(p)) TSet(tPrim, "grab", "throw"); else if (near != null && !G.CubInReach(p)) TSet(tPrim, "grab", near.kind == 0 ? "pickbody" : "pickarm"); else TSet(tPrim, "grab"); }
            // thả: quái buông khỉ / đặt xác xuống; khỉ bỏ ná
            bool rel = free && ((hold && p.killK == 0) || carry != null || (!mon && p.gun != null));
            Show(tRelease, rel);
            if (rel) TSet(tRelease, "release", !mon ? "drop" : carry != null ? "putdown" : "release");
            Show(tLunge, free && mon && !hold); Show(tRoar, free && mon && !p.infected && !hold);
            Show(tDash, free && !mon);
            var sk = Game.SkillOf(p); Show(tSkill, free && mon && sk != null && !hold); if (sk != null) { TSet(tSkill, "skill_" + sk); tSkill.Cd(p.skillCd / Game.SkillCdOf(sk)); }
            if (mon) { tLunge.Cd(p.lungeCd / Game.LungeCd(p)); tRoar.Cd(p.roarCd / Game.RoarCdOf(p)); }
            else tDash.Cd(p.dashCd / Tuning.Dash.cd);
            // nút dùng đổi theo chỗ đứng: nhặt / sửa, trốn vào tủ, ra khỏi tủ, quái mở tủ
            bool useOn = alive && !held && (hid || tUse.held || use26 != null || (mon ? G.NearLocker(p, Tuning.OpenReach, false) >= 0 && !hold : nearUse || (p.ground && G.NearLocker(p, Tuning.LockerReach, false) >= 0)));
            Show(tUse, useOn);
            if (useOn)
            {
                if (hid) TSet(tUse, "hide", "unhide");
                else if (mon) TSet(tUse, "hide", "open");
                else if (use26 == "freecage") TSet(tUse, "use", use26);
                else if (p.ground && G.NearLocker(p, Tuning.LockerReach, false) >= 0 && !NearPick(G, p)) TSet(tUse, "hide");
                else if (use26 != null) TSet(tUse, "use", use26);
                else TSet(tUse, "use");
            }
            bool it = free && !mon && p.item != 0;
            Show(tItem, it); if (it) TSet(tItem, p.item == ItemK.Light ? "light" : p.item == ItemK.Smoke ? "smoke" : "bandage");
            // bản 27: khỉ: báo quái / đánh dấu đồ / kêu cứu (cả khi đang bị tóm); quái: giả giọng khỉ kêu cứu
            Show(tPing, alive && !hid && !(mon && (hold || p.infected)));
            if (!mon) { tPing.Cd(p.pingCd / Tuning.PingCd); TSet(tPing, "ping", held || Game.Weak(p) || p.stunT > 0.3f ? "help" : "ping"); }
            else { tPing.Cd(p.lureCd / Game.LURE_CD); TSet(tPing, "ping", "lure"); }
            Show(tWave, free && !hold && carry == null); Show(tView, alive);
            Show(tChat, R.online); Show(tVoice, R.online && room != null && Net.Adult);
            tVoice.SetOn(tVoice.held);
        }
    }
}
