// Bản 14 trên HUD: chấm tiếng động trên bản đồ nhỏ của quái, gợi ý cửa sập / đu xà / mệt,
// màn tối chập chờn khi ván vào 60 giây cuối (căng thẳng).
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
        Image hDark; class NoiseMark { public V3 p; public float until, r; }
        readonly List<NoiseMark> noises = new List<NoiseMark>();

        void BuildHud14(RectTransform hc)
        {
            noises.Clear();
            hDark = Img(hud, new Color(0.02f, 0, 0, 0), null, "tense"); Fill(hDark.rectTransform); hDark.raycastTarget = false; hDark.transform.SetAsFirstSibling();
        }
        // máy chủ báo: khỉ gây tiếng trong tầm nghe của mình (chỉ quái nhận)
        public void Noise(V3 p, float r) { noises.Add(new NoiseMark { p = p, until = now + 1.6f, r = r }); if (noises.Count > 24) noises.RemoveAt(0); }

        void TickHud14(Game G, Char p, float dt, bool alive)
        {
            for (int i = noises.Count - 1; i >= 0; i--) if (now > noises[i].until) noises.RemoveAt(i);
            if (!hDark) return;
            // 60 giây cuối: tối dần và chập chờn như mất điện từng lúc
            float k = G != null ? G.Tension : 0, a = 0;
            if (k > 0)
            {
                float x = Mathf.Sin(now * 11.3f) + Mathf.Sin(now * 6.1f + 1.3f) + (Mathf.Sin(now * 0.9f) > 0.75f - k * 0.6f ? -2.2f : 0);
                a = k * 0.22f + (x < -0.9f ? 0.45f * k : 0);
            }
            var c = hDark.color; if (Mathf.Abs(c.a - a) > 0.004f) { c.a = a; hDark.color = c; }
        }

        void HudTexts14(Game G, Char p, bool meMon, bool alive, ref string pr, ref bool use)
        {
            if (!alive || p.grabbedBy != null || p.hideIn >= 0) return;
            bool tch = Platform.Touch;
            if (!meMon)
            {
                if (p.swing >= 0) { pr = tch ? L("Đang đu xà · đẩy cần để lấy đà · bấm Nhảy để buông", "Swinging · push the stick to pump · tap Jump to let go") : L("Đang đu xà · W/S lấy đà · Space buông", "Swinging · W/S to pump · Space to let go"); return; }
                if (pr == "")
                {
                    int di = G.NearDoor(p, Tuning.DoorReach);
                    if (di >= 0)
                    {
                        var d = G.world.doors[di];
                        if (d.st == 0) { use = true; pr = tch ? L("Bấm Dùng: đóng sập cửa", "Tap Use: slam the door") : L("E: đóng sập cửa", "E: slam the door shut"); }
                        else if (d.st == 1) { use = true; pr = tch ? L("Bấm Dùng: mở cửa", "Tap Use: open the door") : L("E: mở cửa", "E: open the door"); }
                    }
                }
                if (pr == "" && p.tired) pr = L("Hết sức! Đi chậm lại để hồi", "Out of breath! Slow down to recover");
            }
            else if (pr == "")
            {
                int di = G.NearDoor(p, Tuning.DoorReach + 0.6f);
                if (di >= 0 && G.world.doors[di].st == 1) pr = L("Cửa bị đóng! Đẩy vào hoặc chém để phá", "Door shut! Push into it or slash to break it");
            }
        }

        // chấm tiếng động trên bản đồ nhỏ (vòng tròn lan ra)
        void MapNoises(World w)
        {
            foreach (var n in noises)
            {
                float u = 1 - (n.until - now) / 1.6f;
                MapDot(new Color(1f, 0.85f, 0.3f, 1 - u), MapPos(w, n.p.x, n.p.z), 8 + 18 * u);
            }
        }
    }
}
