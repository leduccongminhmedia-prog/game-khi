// Bản đồ nhỏ hình vuông ở góc trái trên: vẽ một lần từ các hộp va chạm của map (sàn tối, tường sáng),
// xoay theo hướng máy quay, người chơi luôn ở giữa và mũi tên chỉ lên trên.
// Chấm: cửa thoát (xanh khi mở), trạm điện chưa sửa (vàng), quái (đỏ), đồng đội khỉ (trắng).
// Quái chỉ thấy khỉ trên bản đồ lúc chuông reo, giống như nhìn xuyên tường.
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
        const float MAP = 230;      // cạnh khung bản đồ (đơn vị giao diện)
        const float MAP_PPM = 3;    // điểm ảnh trên một mét của ảnh bản đồ
        const float MAP_UPM = 2.9f; // đơn vị giao diện trên một mét lúc hiện (khung 230 thấy khoảng 40 m quanh mình)
        RectTransform mapRot, mapImgRt, mapDots; RawImage mapImg; Image mapMe;
        static Texture2D mapTex; static World mapFor;
        readonly List<Image> mapPool = new List<Image>();
        float mapT;

        void BuildMinimap(RectTransform parent)
        {
            var frame = Glass(parent, "minimap"); At(frame.rectTransform, 0, 1, MAP, MAP, 18, -18); if (Platform.Touch) frame.transform.localScale = new Vector3(0.78f, 0.78f, 1); // bản 23: điện thoại bản đồ nhỏ hơn ~25%
            var mask = Img(frame.transform, Color.white, Round, "mask"); Fill(mask.rectTransform, 5, 5, 5, 5);
            mask.gameObject.AddComponent<Mask>().showMaskGraphic = false;
            mapRot = New("rot", mask.transform); At(mapRot, 0.5f, 0.5f, 0, 0, 0, 0, 0.5f, 0.5f);
            var mi = New("map", mapRot); mapImgRt = mi; mi.anchorMin = mi.anchorMax = new Vector2(0.5f, 0.5f); mi.pivot = Vector2.zero;
            mapImg = mi.gameObject.AddComponent<RawImage>(); mapImg.raycastTarget = false;
            mapDots = New("dots", mi); mapDots.anchorMin = mapDots.anchorMax = mapDots.pivot = Vector2.zero; mapDots.anchoredPosition = Vector2.zero;
            mapPool.Clear();
            // mình: mũi tên ở giữa, luôn chỉ lên (bản đồ xoay quanh)
            mapMe = Img(mask.transform, Theme.Gold, MapArrow(), "me"); At(mapMe.rectTransform, 0.5f, 0.5f, 22, 26, 0, 0, 0.5f, 0.5f);
            var o = mapMe.gameObject.AddComponent<Outline>(); o.effectColor = new Color(0, 0, 0, 0.8f);
            // khung sắt có đinh tán đè lên mép bản đồ
            var fr = UiArt.Get("hud/map_frame.png");
            if (fr) { frame.color = new Color(0.05f, 0.045f, 0.04f, 0.85f); frame.sprite = Round; frame.type = Image.Type.Sliced; var fi = Img(frame.transform, Color.white, fr, "frame"); fi.type = Image.Type.Sliced; fi.pixelsPerUnitMultiplier = 2f; fi.raycastTarget = false; Fill(fi.rectTransform, -6, -6, -6, -6); }
        }

        static Sprite mapArrow;
        static Sprite MapArrow()
        {
            if (mapArrow) return mapArrow;
            int w = 22, h = 26; var t = new Texture2D(w, h, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var px = new Color[w * h];
            for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
                {
                    // tam giác nhọn lên trên (hàng 0 là đáy ảnh), khuyết chữ V ở đáy
                    float fx = Mathf.Abs(x + 0.5f - w / 2f) / (w / 2f), ty = (y + 0.5f) / h;
                    bool inT = fx < 1 - ty;
                    bool notch = ty < 0.3f && fx < (0.3f - ty) * 1.6f;
                    px[y * w + x] = inT && !notch ? Color.white : new Color(1, 1, 1, 0);
                }
            t.SetPixels(px); t.Apply();
            return mapArrow = Sprite.Create(t, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100);
        }

        // ảnh bản đồ từ các hộp va chạm (làm một lần cho mỗi map)
        static Texture2D MapTexture(World w)
        {
            if (mapTex && mapFor == w) return mapTex;
            if (mapTex) Object.Destroy(mapTex);
            var pl = w.play; float W = pl.max.x - pl.min.x, D = pl.max.z - pl.min.z;
            int tw = Mathf.Clamp(Mathf.CeilToInt(W * MAP_PPM), 8, 2048), th = Mathf.Clamp(Mathf.CeilToInt(D * MAP_PPM), 8, 2048);
            var px = new Color32[tw * th];
            var floor = new Color32(40, 37, 22, 225); var wall = new Color32(222, 206, 150, 255); var prop = new Color32(120, 110, 78, 240);
            for (int i = 0; i < px.Length; i++) px[i] = floor;
            float area = W * D;
            // vẽ vật thấp trước, tường sau để tường luôn nằm trên
            for (int pass = 0; pass < 2; pass++)
                foreach (var b in w.boxes)
                {
                    var s = b.max - b.min;
                    if (s.x * s.z > area * 0.3f) continue;          // tấm sàn / trần lớn
                    if (b.max.y <= 0.05f || b.min.y > 2.5f) continue; // sàn mỏng, đà trên cao
                    bool isWall = s.y >= 1.5f && b.max.y >= 1.5f;
                    if (isWall != (pass == 1)) continue;
                    var c = isWall ? wall : prop;
                    // ảnh: cột u theo trục x của Unity (= -x lõi), hàng v theo z
                    int u0 = Mathf.FloorToInt((pl.max.x - b.max.x) * MAP_PPM), u1 = Mathf.CeilToInt((pl.max.x - b.min.x) * MAP_PPM);
                    int v0 = Mathf.FloorToInt((b.min.z - pl.min.z) * MAP_PPM), v1 = Mathf.CeilToInt((b.max.z - pl.min.z) * MAP_PPM);
                    u0 = Mathf.Max(0, u0); v0 = Mathf.Max(0, v0); u1 = Mathf.Min(tw, Mathf.Max(u1, u0 + 1)); v1 = Mathf.Min(th, Mathf.Max(v1, v0 + 1));
                    for (int v = v0; v < v1; v++) for (int u = u0; u < u1; u++) px[v * tw + u] = c;
                }
            mapTex = new Texture2D(tw, th, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, name = "minimap" };
            mapTex.SetPixels32(px); mapTex.Apply(false, true); mapFor = w;
            return mapTex;
        }
        static Vector2 MapPos(World w, float x, float z) => new Vector2((w.play.max.x - x) * MAP_UPM, (z - w.play.min.z) * MAP_UPM);

        int mapN;
        void MapDot(Color c, Vector2 at, float size)
        {
            Image d;
            if (mapN < mapPool.Count) d = mapPool[mapN];
            else { d = Img(mapDots, c, Circle, "d"); d.rectTransform.anchorMin = d.rectTransform.anchorMax = Vector2.zero; var ol = d.gameObject.AddComponent<Outline>(); ol.effectColor = new Color(0, 0, 0, 0.75f); mapPool.Add(d); }
            mapN++;
            if (!d.gameObject.activeSelf) d.gameObject.SetActive(true);
            d.color = c; d.rectTransform.sizeDelta = new Vector2(size, size); d.rectTransform.anchoredPosition = at;
            d.rectTransform.localRotation = Quaternion.identity;
        }

        // khỉ nhìn thấy quái: online thì máy chủ đã giấu quái sau tường; offline thì xét đường nhìn, nhớ 0,75 giây
        readonly Dictionary<int, float> mapSeen = new Dictionary<int, float>();
        bool SeesFoe(Game G, Char me, Char c)
        {
            if (c.netHide) return false;
            if (R != null && R.online) return true;
            if (me.grabbedBy == c || G.Sees(me, c)) { mapSeen[c.id] = G.t; return true; }
            return mapSeen.TryGetValue(c.id, out var t) && G.t - t < 0.75f;
        }
        void TickMinimap(Game G, CamRig cam, float dt)
        {
            if (!mapRot) return;
            var w = G.world; var p = cam.ViewChar(G, false); if (p == null) return;
            var tex = MapTexture(w);
            if (mapImg.texture != tex) { mapImg.texture = tex; mapImgRt.sizeDelta = new Vector2((w.play.max.x - w.play.min.x) * MAP_UPM, (w.play.max.z - w.play.min.z) * MAP_UPM); }
            // bản đồ xoay theo máy quay, dời để mình ở giữa
            mapRot.localRotation = Quaternion.Euler(0, 0, -cam.yaw * Mathf.Rad2Deg);
            mapImgRt.anchoredPosition = -MapPos(w, p.pos.x, p.pos.z);
            // chấm: 15 lần mỗi giây là đủ
            mapT -= dt; if (mapT > 0) return; mapT = 1 / 15f;
            mapN = 0;
            var me = G.player;
            if (G.mode == "thoat" || (G.mode == "song" && !G.exitsOpen)) foreach (var s in G.tasks) if (!s.done) MapDot(G.mode == "song" ? Cv.Hex(0x58c8ff) : Theme.Gold, MapPos(w, s.p.x, s.p.z), 12);
            // chìa khoá: hiện khi cổng đã có điện (nằm đất hoặc trên tay ai đó)
            if (G.mode == "thoat" && G.powered && !G.exitsOpen)
            {
                var kp = G.keyBy != null ? G.keyBy.pos : G.keyP;
                if (G.keyOn || G.keyBy != null) MapDot(Cv.Hex(0xffe14a), MapPos(w, kp.x, kp.z), 18);
            }
            // bản 49: quà (chỉ khỉ thấy), cây thông, lồng (cam khi có bạn bị nhốt)
            if (G.rules49)
            {
                if (G.mode == "song" && !G.exitsOpen)
                {
                    if (me == null || !me.monster) foreach (var g in G.gifts) if (g.st == 0) MapDot(Cv.Hex(0xff6fae), MapPos(w, g.p.x, g.p.z), 11);
                    MapDot(Cv.Hex(0x3fd06a), MapPos(w, G.treeP.x, G.treeP.z), 17);
                }
                if (G.hasCage) { bool busy = G.InCage() > 0; MapDot(busy ? Cv.Hex(0xffa040) : new Color(0.55f, 0.58f, 0.62f, 0.9f), MapPos(w, G.cageP.x, G.cageP.z), busy ? 17 : 11); }
            }
            var ex = w.markers.exit;
            for (int i = 0; i < ex.Count; i++)
            {
                bool open = G.exitsOpen && (G.openIdx.Count == 0 || G.openIdx.Contains(i));
                bool target = me != null && me.monster && !me.infected && G.mode == "song" && i == G.door;
                MapDot(target ? Theme.Red : open ? Theme.Green : new Color(0.6f, 0.6f, 0.6f, 0.9f), MapPos(w, ex[i].p.x, ex[i].p.z), open || target ? 16 : 11);
            }
            bool reveal = G.revealT > 0;
            foreach (var c in G.chars)
            {
                if (c == p || !c.alive || c.escaped) continue;
                if (c.hideIn >= 0 && me != null && me.monster) continue; // khỉ trong tủ không hiện cho quái
                Color col; float sz = 12;
                if (c.monster && me != null && !me.monster && me.alive && !SeesFoe(G, me, c)) continue; // khỉ chỉ thấy quái trên bản đồ khi nhìn thấy nó thật
                if (c.monster) { if (me != null && me.monster && c.infected == me.infected && c != me) col = new Color(1, 0.6f, 0.5f); else col = c.infected ? Cv.Hex(0x8fd05a) : Theme.Red; sz = c.infected ? 12 : 15; }
                else if (me == null || !me.monster || !me.alive) col = Theme.Ink;
                else if (reveal) col = Cv.Hex(0xffa040);
                else continue; // quái không thấy khỉ trên bản đồ trừ lúc chuông reo
                MapDot(col, MapPos(w, c.pos.x, c.pos.z), sz);
            }
            MapPings(w); MapNoises(w);
            for (int i = mapN; i < mapPool.Count; i++) if (mapPool[i].gameObject.activeSelf) mapPool[i].gameObject.SetActive(false);
            mapMe.color = p.monster ? Theme.Red : Theme.Gold;
        }
    }
}
