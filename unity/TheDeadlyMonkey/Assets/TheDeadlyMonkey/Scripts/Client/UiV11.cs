// Bản 11 trên HUD: ô vật phẩm, gợi ý tủ trốn, ping "Quái ở đây" (bản đồ nhỏ + dấu trên màn hình),
// màn trắng loá khi quái bị đèn pin chiếu, lớp phủ "Đang kết nối lại…" khi mất mạng giữa ván.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TDM.Core;
using static TDM.Client.UiKit;
using Char = TDM.Core.Char;

namespace TDM.Client
{
    public partial class Ui
    {
        Chip cItem; Image hWhite; Text hRecon; RectTransform hReconBg;
        public float white; float glareT = -1; Image hStreak;
        public void Glare() { glareT = 0; }
        static Sprite glareSp;
        static Sprite GlareSprite()
        {
            if (glareSp) return glareSp;
            const int n = 128; var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            var px = new Color[n * n];
            for (int y = 0; y < n; y++) for (int x = 0; x < n; x++) { float dx = (x - n / 2f) / (n / 2f), dy = (y - n / 2f) / (n / 2f); float r = Mathf.Sqrt(dx * dx + dy * dy); float a = Mathf.Lerp(1f, 0.55f, Mathf.SmoothStep(0, 1, r)); px[y * n + x] = new Color(1, 1, 1, a); }
            t.SetPixels(px); t.Apply(); glareSp = Sprite.Create(t, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f)); return glareSp;
        }
        class PingMark { public V3 p; public float until; public bool seen; public Text t; public string label; } // bản 27: label = đánh dấu đồ / kêu cứu
        readonly List<PingMark> pings = new List<PingMark>();

        public static string ItemName(int k) => k == ItemK.Light ? L("Đèn pin", "Flashlight") : k == ItemK.Smoke ? L("Bom khói", "Smoke bomb") : k == ItemK.Band ? L("Băng gạc", "Bandage") : "";
        static string ItemIcon(int k) => k == ItemK.Light ? "☀" : k == ItemK.Smoke ? "☁" : k == ItemK.Band ? "✚" : "";

        // gọi cuối BuildHud
        void BuildHud11(RectTransform hc)
        {
            pings.Clear();
            cItem = MkChip("", L("vật phẩm", "item"), Platform.Touch ? null : "Z", 130); cItem.main.font = FSym; // bản 25: ☀ ☁ ✚ chỉ phông DejaVu có
            // bản 19: loá mắt kiểu ánh đèn chiếu thẳng: giữa trắng loá, mép tối dần, vệt sáng ngang, mờ đi êm (không còn tấm trắng phẳng)
            hWhite = Img(hud, new Color(1, 0.98f, 0.92f, 0), GlareSprite(), "white"); Fill(hWhite.rectTransform, -300, -300, -300, -300); hWhite.raycastTarget = false;
            hStreak = Img(hud, new Color(1, 0.97f, 0.88f, 0), FadeC, "streak"); At(hStreak.rectTransform, 0.5f, 0.5f, 2600, 46); hStreak.raycastTarget = false;
            hReconBg = Glass(hc, "recon").rectTransform; At(hReconBg, 0.5f, 0.5f, 620, 90, 0, 40);
            hRecon = Txt(hReconBg, "", 30, Theme.Gold, TextAnchor.MiddleCenter, true, "t", false); Fill(hRecon.rectTransform); hRecon.font = FHead;
            hReconBg.gameObject.SetActive(false);
        }

        public void Ping(V3 p, bool seen, string label = null, int kind = 0)
        {
            if (!tagsRoot) return;
            // bản 27: kind 1 = đồ được đánh dấu (xanh lá), 2 = kêu cứu (vàng)
            var col = kind == 1 ? Cv.Hex(0x7ee08a) : kind == 2 ? Cv.Hex(0xffd23a) : seen ? Theme.Red : Cv.Hex(0xffa040);
            var t = Txt(tagsRoot, "", 22, col, TextAnchor.MiddleCenter, true, "ping", false);
            t.rectTransform.sizeDelta = new Vector2(320, 60); Outline(t, 2); t.font = FHead;
            pings.Add(new PingMark { p = p, until = now + Tuning.PingShow, seen = seen, t = t, label = label });
        }

        void TickHud11(Game G, CamRig cam, Char p, float dt, bool alive, bool meMon, bool tc)
        {
            white = Mathf.Max(0, white - dt * 0.9f);
            float ga = 0, gs = 1;
            if (glareT >= 0)
            {
                glareT += dt; float t = glareT;
                ga = t < 0.07f ? t / 0.07f : t < 0.3f ? 1 : 1 - Mathf.SmoothStep(0, 1, (t - 0.3f) / 1.3f);
                gs = 1.25f - 0.25f * Mathf.Clamp01(t / 1.6f); if (t > 1.6f) glareT = -1;
            }
            float a0 = Mathf.Max(Mathf.Clamp01(white), ga * 0.97f);
            if (hWhite) { var c = hWhite.color; if (Mathf.Abs(c.a - a0) > 0.004f) { c.a = a0; hWhite.color = c; } hWhite.rectTransform.localScale = new Vector3(gs, gs, 1); }
            if (hStreak) { var c = hStreak.color; float a1 = ga * 0.8f; if (Mathf.Abs(c.a - a1) > 0.004f) { c.a = a1; hStreak.color = c; } hStreak.rectTransform.localScale = new Vector3(0.6f + 0.6f * ga, 0.6f + 0.8f * ga, 1); }
            if (cItem != null) Show(cItem.r, alive && !meMon && p.item != 0 && !tc);
            // dấu ping trên màn hình: chữ nổi đúng chỗ, kèm số mét; ngoài màn hình thì dính vào mép
            for (int i = pings.Count - 1; i >= 0; i--)
            {
                var k = pings[i];
                if (now > k.until || !k.t) { if (k.t) Object.Destroy(k.t.gameObject); pings.RemoveAt(i); continue; }
                var cm = cam.cam; var wp = Cv.P(k.p.x, k.p.y + 2.2f, k.p.z); var sp = cm.WorldToScreenPoint(wp);
                bool behind = sp.z < 0; if (behind) { sp.x = Screen.width - sp.x; sp.y = Screen.height * 0.4f; }
                // bản 42: không xuống sát đáy (đè lên ô kỹ năng / nút Đấm), sau lưng thì nằm ngang giữa mép trái / phải
                sp.x = Mathf.Clamp(sp.x, Screen.width * 0.08f, Screen.width * 0.92f); sp.y = Mathf.Clamp(sp.y, Screen.height * (Platform.Touch ? 0.52f : 0.26f), Screen.height - 80); // điện thoại: nửa dưới là nút bấm
                var rt = (RectTransform)tagsRoot; RectTransformUtility.ScreenPointToLocalPointInRectangle(rt, sp, null, out var lp);
                k.t.rectTransform.anchorMin = k.t.rectTransform.anchorMax = new Vector2(0.5f, 0.5f); k.t.rectTransform.anchoredPosition = lp;
                float d = Vector3.Distance(cm.transform.position, wp), left = k.until - now;
                k.t.text = k.label != null ? k.label + " " + Mathf.RoundToInt(d) + " m" : (k.seen ? "! " : "? ") + L("Quái", "Monster") + " " + Mathf.RoundToInt(d) + " m";
                var col = k.t.color; col.a = Mathf.Clamp01(left / 1.2f) * (0.75f + 0.25f * Mathf.Sin(now * 9)); k.t.color = col;
            }
            // mất mạng giữa ván online: máy tự nối lại, ván vẫn chạy trên máy chủ (bot giữ chỗ)
            bool lost = R != null && R.online && !Net.ready;
            if (hReconBg && hReconBg.gameObject.activeSelf != lost) hReconBg.gameObject.SetActive(lost);
            if (lost) hRecon.text = L("Đang kết nối lại", "Reconnecting") + new string('.', 1 + (int)(now * 2) % 3);
        }

        void HudTexts11(Game G, Char p, bool meMon, bool alive, ref string pr, ref bool use)
        {
            if (cItem != null && p.item != 0) { Set(cItem.main, ItemIcon(p.item)); Set(cItem.sub, ItemName(p.item).ToLowerInvariant()); }
            if (!alive || p.grabbedBy != null) return;
            bool tch = Platform.Touch;
            if (!meMon)
            {
                if (p.hideIn >= 0)
                {
                    int s = Mathf.Max(0, Mathf.CeilToInt(Tuning.HideMax - p.hideT));
                    pr = (tch ? L("Đang trốn trong tủ · Bấm Ra ngoài · ", "Hiding in a locker · Tap Get out · ") : L("Đang trốn trong tủ · E để ra · ", "Hiding in a locker · E to get out · ")) + L("tự ra sau ", "out in ") + s + " s";
                    use = true; return;
                }
                if (pr == "" && p.item == 0) foreach (var k in G.pickups) if (k.on && k.kind != 0 && k.kind < PickK.Radio && Near(p, k.p, 1.5f, 1.3f)) { if (Prefs.Lv < Tuning.UnlockItems) { pr = L("Vật phẩm mở từ cấp " + Tuning.UnlockItems, "Items unlock at level " + Tuning.UnlockItems); break; } use = true; pr = (tch ? L("Giữ nút Nhặt: ", "Hold Pick up: ") : L("Giữ E để nhặt: ", "Hold E to pick up: ")) + ItemName(k.kind); break; }
                if (pr == "" && p.ground && G.NearLocker(p, Tuning.LockerReach, false) >= 0) { use = true; pr = tch ? L("Bấm Trốn để chui vào tủ", "Tap Hide to get in the locker") : L("E: chui vào tủ trốn", "E: hide in the locker"); }
            }
            else if (pr == "" && G.mode != "nhiem" && p.holding == null && G.NearLocker(p, Tuning.OpenReach, false) >= 0)
            { use = true; pr = tch ? L("Bấm Mở tủ xem có khỉ không", "Tap Open to check the locker") : L("E: mở tủ xem có khỉ không", "E: open the locker"); }
            if (meMon && p.blindT > 0) pr = L("BỊ LOÁ MẮT!", "BLINDED!");
        }

        // chấm ping trên bản đồ nhỏ (gọi trong TickMinimap, trước khi ẩn chấm thừa)
        void MapPings(World w)
        {
            foreach (var k in pings) if (now <= k.until) MapDot(k.seen ? Theme.Red : Cv.Hex(0xffa040), MapPos(w, k.p.x, k.p.z), 14 + 6 * Mathf.Abs(Mathf.Sin(now * 6)));
        }
    }
}
