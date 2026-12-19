// Bản 27: nhịp tim và rung theo khoảng cách tới quái, hướng tiếng bước chân quái, hiệu ứng cõng bạn / bò trần / giả giọng / sổ tay.
using TDM.Core;
using UnityEngine;
using V3 = TDM.Core.V3;
using Char = TDM.Core.Char;

namespace TDM.Client
{
    public partial class GameRunner
    {
        public static string offChal = ""; // bảng chơi thử offline: luật thử thách tuần ("" = ván thường)
        float heartT;
        // khỉ còn sống: quái càng gần tim đập càng nhanh, điện thoại rung mạnh dần (quái trong 24 m)
        void TickFear(float dt)
        {
            var P = G?.player;
            if (G == null || demo || replaying || state != St.Play || P == null || P.monster || !P.alive || P.escaped) { heartT = 0; return; }
            float d = 1e9f;
            foreach (var h in G.chars) if (h.alive && h.monster && !h.netHide) d = Mathf.Min(d, V3.Dist(h.pos, P.pos));
            if (P.grabbedBy != null) d = 0;
            if (d > 24) { heartT = 0; return; }
            float k = Mathf.Clamp01(1 - (d - 4) / 20); // 0 ở 24 m, 1 khi sát 4 m
            float period = Mathf.Lerp(1.1f, 0.38f, k);
            heartT -= dt; if (heartT > 0) return; heartT = period;
            if (AudioMgr.I) AudioMgr.I.Play("heart", null, 0.25f + 0.6f * k);
            if (Prefs.vib && d < 14) Platform.Buzz(Mathf.RoundToInt(Mathf.Lerp(25, 70, k)), Mathf.RoundToInt(Mathf.Lerp(50, 255, k)));
        }
        bool One27(Ev e, Char P)
        {
            switch (e.type)
            {
                case "sfx": if (e.n == "mstep" && e.p.HasValue && P != null && !P.monster && P.alive) ui.StepDir(e.p.Value, cam); return false;
                case "piggy": { var c = Ch(e.id); if (c != null) Sfx.Play(e.s == 1 ? "pick" : "thud", c.pos); return true; }
                case "radio": return true;
                case "lore": ui.GotLore(e.s); return true;
                case "lure": return true;
                case "ceil": { var c = Ch(e.id); if (c != null && e.s == 1) props?.Puff(new V3(c.pos.x, c.pos.y + 3, c.pos.z), 0xb8ad8a, 0.6f, 0.4f, 0.5f, 0.5f, -0.3f); return true; }
                case "ceilgrab": if (e.p.HasValue) { props?.Puff(e.p.Value, 0x777777, 0.8f, 0.4f, 0.5f, 0.6f, 0.3f); if (P != null && V3.Dist(P.pos, e.p.Value) < 8) cam.shake = Mathf.Max(cam.shake, 0.4f); } return true;
            }
            return false;
        }
        // bản 27: đầu ván thử thách tuần, nhắc luật một lần
        void ChalToast()
        {
            var k = G?.challenge; if (string.IsNullOrEmpty(k)) return;
            ui.Toast(UiKit.L("Thử thách tuần: ", "Weekly challenge: ") + Game.ChallengeName(k, I18n.En) + " · " + Game.ChallengeDesc(k, I18n.En));
        }
    }
}
