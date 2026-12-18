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
        public float white;
        class PingMark { public V3 p; public float until; public bool seen; public Text t; }
        readonly List<PingMark> pings = new List<PingMark>();

        public static string ItemName(int k) => k == ItemK.Light ? L("Đèn pin", "Flashlight") : k == ItemK.Smoke ? L("Bom khói", "Smoke bomb") : k == ItemK.Band ? L("Băng gạc", "Bandage") : "";
        static string ItemIcon(int k) => k == ItemK.Light ? "☀" : k == ItemK.Smoke ? "☁" : k == ItemK.Band ? "✚" : "";

        // gọi cuối BuildHud
        void BuildHud11(RectTransform hc)
        {
            pings.Clear();
            cItem = MkChip("", L("vật phẩm", "item"), Platform.Touch ? null : "Z", 130);
            hWhite = Img(hud, new Color(1, 1, 0.94f, 0), null, "white"); Fill(hWhite.rectTransform); hWhite.raycastTarget = false;
            hReconBg = Glass(hc, "recon").rectTransform; At(hReconBg, 0.5f, 0.5f, 620, 90, 0, 40);
            hRecon = Txt(hReconBg, "", 30, Theme.Gold, TextAnchor.MiddleCenter, true, "t", false); Fill(hRecon.rectTransform); hRecon.font = FHead;
            hReconBg.gameObject.SetActive(false);
        }

        public void Ping(V3 p, bool seen)
        {
            if (!tagsRoot) return;
            var t = Txt(tagsRoot, "", 22, seen ? Theme.Red : Cv.Hex(0xffa040), TextAnchor.MiddleCenter, true, "ping", false);
            t.rectTransform.sizeDelta = new Vector2(220, 60); Outline(t, 2); t.font = FHead;
            pings.Add(new PingMark { p = p, until = now + Tuning.PingShow, seen = seen, t = t });
        }

        void TickHud11(Game G, CamRig cam, Char p, float dt, bool alive, bool meMon, bool tc)
        {
            white = Mathf.Max(0, white - dt * 0.9f);
            if (hWhite) { var c = hWhite.color; float a = Mathf.Clamp01(white); if (Mathf.Abs(c.a - a) > 0.004f) { c.a = a; hWhite.color = c; } }
            if (cItem != null) Show(cItem.r, alive && !meMon && p.item != 0 && !tc);
            // dấu ping trên màn hình: chữ nổi đúng chỗ, kèm số mét; ngoài màn hình thì dính vào mép
            for (int i = pings.Count - 1; i >= 0; i--)
            {
                var k = pings[i];
                if (now > k.until || !k.t) { if (k.t) Object.Destroy(k.t.gameObject); pings.RemoveAt(i); continue; }
                var cm = cam.cam; var wp = Cv.P(k.p.x, k.p.y + 2.2f, k.p.z); var sp = cm.WorldToScreenPoint(wp);
                bool behind = sp.z < 0; if (behind) { sp.x = Screen.width - sp.x; sp.y = 0; }
                sp.x = Mathf.Clamp(sp.x, 60, Screen.width - 60); sp.y = Mathf.Clamp(sp.y, 60, Screen.height - 80);
                var rt = (RectTransform)tagsRoot; RectTransformUtility.ScreenPointToLocalPointInRectangle(rt, sp, null, out var lp);
                k.t.rectTransform.anchorMin = k.t.rectTransform.anchorMax = new Vector2(0.5f, 0.5f); k.t.rectTransform.anchoredPosition = lp;
                float d = Vector3.Distance(cm.transform.position, wp), left = k.until - now;
                k.t.text = (k.seen ? "⚠ " : "? ") + L("Quái", "Monster") + " " + Mathf.RoundToInt(d) + " m";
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
                if (pr == "" && p.item == 0) foreach (var k in G.pickups) if (k.on && k.kind != 0 && Near(p, k.p, 1.5f, 1.3f)) { if (Prefs.Lv < Tuning.UnlockItems) { pr = L("Vật phẩm mở từ cấp " + Tuning.UnlockItems, "Items unlock at level " + Tuning.UnlockItems); break; } use = true; pr = (tch ? L("Giữ nút Nhặt: ", "Hold Pick up: ") : L("Giữ E để nhặt: ", "Hold E to pick up: ")) + ItemName(k.kind); break; }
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
