// Bản 28: ảnh đại diện. Máy chủ đã giữ ảnh (POST / DELETE /avatar, GET /avatar/<id>) từ bản 10; bản 28 thêm phần trên máy:
// chụp chân dung nhân vật từ đúng mô hình lông / da quái trong game, gửi lên làm ảnh đại diện, và tải ảnh về để hiện ở sảnh, hồ sơ.
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using TDM.Core;
using Char = TDM.Core.Char;
using V3 = TDM.Core.V3;

namespace TDM.Client
{
    public class Avatars : MonoBehaviour
    {
        static Avatars inst;
        static Avatars I { get { if (!inst) { var g = new GameObject("avatars"); DontDestroyOnLoad(g); inst = g.AddComponent<Avatars>(); } return inst; } }
        static readonly Dictionary<string, Texture2D> net = new Dictionary<string, Texture2D>(), shots = new Dictionary<string, Texture2D>();
        static readonly Dictionary<string, List<Action<Texture2D>>> waiting = new Dictionary<string, List<Action<Texture2D>>>();
        public static World world; // để đặt chân nhân vật lúc chụp (có thể null)

        // ---------------- ảnh của một tài khoản (ver = 0: chưa có ảnh → null)
        public static void Get(long id, int ver, Action<Texture2D> cb)
        {
            if (ver <= 0 || id <= 0 || Net.Http == null) { cb(null); return; }
            string key = id + ":" + ver;
            if (net.TryGetValue(key, out var t)) { cb(t); return; }
            if (waiting.TryGetValue(key, out var l)) { l.Add(cb); return; }
            waiting[key] = new List<Action<Texture2D>> { cb };
            I.StartCoroutine(I.Load(Net.Http + "/avatar/" + id + "?v=" + ver, key));
        }
        IEnumerator Load(string url, string key)
        {
            Texture2D tex = null;
            using (var r = UnityWebRequestTexture.GetTexture(url))
            {
                r.timeout = 15; yield return r.SendWebRequest();
                if (r.result == UnityWebRequest.Result.Success) { tex = DownloadHandlerTexture.GetContent(r); if (tex) { tex.wrapMode = TextureWrapMode.Clamp; tex.name = "av" + key; } }
            }
            if (tex) { if (net.Count > 64) { foreach (var v in net.Values) if (v) Destroy(v); net.Clear(); } net[key] = tex; }
            if (waiting.TryGetValue(key, out var l)) { waiting.Remove(key); foreach (var cb in l) { try { cb(tex); } catch (Exception e) { Debug.LogException(e); } } }
        }

        // ---------------- chân dung nhân vật: khỉ con (lông, mũ, khăn) hoặc quái (da, vũ khí), chụp một lần rồi giữ lại
        public static string ShotKey(bool monster, string id, bool hat = false, bool scarf = false, string weap = null, string acc = null) => (monster ? "m:" + id + ":" + (weap ?? "") : "c:" + id + ":" + (hat ? 1 : 0) + (scarf ? 1 : 0) + ":" + (acc ?? "none"));
        public static Texture2D Shot(bool monster, string id, bool hat = false, bool scarf = false, string weap = null, int size = 256, string acc = null, int emote = -1)
        {
            string key = ShotKey(monster, id, hat, scarf, weap, acc) + ":" + size + (emote >= 0 ? ":e" + emote : "");
            if (shots.TryGetValue(key, out var have) && have) return have;
            var c = new Char { id = -9000, monster = monster, ground = true, r = monster ? 0.48f : 0.38f, h = monster ? 1.35f : 0.45f, isPlayer = false, name = "portrait" };
            if (monster) { c.skin = id; c.weap = weap ?? "saw"; } else { c.fur = id; c.hat = hat; c.scarf = scarf; c.acc = acc ?? "none"; }
            if (emote >= 0) { c.emoteT = 2; c.emoteId = emote; } // bản 46: ảnh demo biểu cảm (cả người, đang làm động tác)
            var at = new V3(0, -400, 0); c.pos = c.prev = at; c.yaw = c.pyaw = 0;
            CharView v = null; RenderTexture rt = null; GameObject cg = null; Texture2D tex = null;
            var lampId = Shader.PropertyToID("_TDM_Lamp"); var lampOld = Shader.GetGlobalVector(lampId);
            try
            {
                v = CharView.Make(c); if (v == null || !v.root) return null;
                var ctx = new DrawCtx { dt = 0.1f, time = 1, al = 1, fogFar = 1e9f, camPos = Cv.P(at) + new Vector3(0, 1, 3), player = c, world = null, G = null, camYaw = 0, camPitch = 0 };
                var all = new Dictionary<int, CharView>();
                for (int i = 0; i < 6; i++) { ctx.time = (emote >= 0 ? 1.25f : 1) + i * 0.1f; v.Draw(ctx, all); }
                // khung đầu và vai: khỉ con cao khoảng 2 m, quái 3,35 m
                float H = v.rig != null ? v.rig.H : monster ? 3.35f : 1.8f, dist = monster ? 2.9f * H / 3.35f : 1.75f * H / 2.0f; // bản 34: khung theo cỡ thật của bộ lông
                var head = Cv.P(at) + new Vector3(0, H * (monster ? 0.74f : 0.7f), 0);
                if (emote >= 0) { head = Cv.P(at) + new Vector3(0, H * 0.56f, 0); dist = 2.35f * H; } // cả người, chừa chỗ cho tay giơ cao
                cg = new GameObject("portraitCam"); var cam = cg.AddComponent<Camera>();
                cam.enabled = false; cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = monster ? Cv.Hex(0x2a1414) : Cv.Hex(0x2a2414);
                cam.fieldOfView = 30; cam.nearClipPlane = 0.05f; cam.farClipPlane = 12; cam.allowHDR = false; cam.allowMSAA = true;
                var dir = Cv.P(new V3(0, 0, 1)); // nhân vật quay mặt theo hướng yaw 0
                cam.transform.position = head + dir * dist + new Vector3(0, H * 0.06f, 0); cam.transform.LookAt(head);
                Shader.SetGlobalVector(lampId, new Vector4(cam.transform.position.x, cam.transform.position.y + 0.6f, cam.transform.position.z, 1.25f));
                rt = RenderTexture.GetTemporary(size, size, 24, RenderTextureFormat.ARGB32); rt.antiAliasing = 1;
                cam.targetTexture = rt; cam.Render();
                var was = RenderTexture.active; RenderTexture.active = rt;
                tex = new Texture2D(size, size, TextureFormat.RGB24, false) { name = "shot", wrapMode = TextureWrapMode.Clamp };
                tex.ReadPixels(new Rect(0, 0, size, size), 0, 0); tex.Apply(false, false);
                RenderTexture.active = was; cam.targetTexture = null;
            }
            catch (Exception e) { Debug.LogException(e); tex = null; }
            finally
            {
                Shader.SetGlobalVector(lampId, lampOld);
                if (rt) RenderTexture.ReleaseTemporary(rt); if (cg) Destroy(cg); v?.Destroy();
            }
            // bản 33: giữ nhiều ảnh hơn (tủ đồ có hơn 100 ô); xoá hết cache cũ làm ô tủ đồ thành ô đen
            if (tex) { if (shots.Count > 220) { foreach (var t in shots.Values) if (t) Destroy(t); shots.Clear(); } shots[key] = tex; }
            return tex;
        }

        // ---------------- bản 33: ảnh riêng của một món đồ (phụ kiện, ná): dựng mô hình món đó một mình, nhìn chéo từ trước, khung vừa món
        static readonly Dictionary<string, Texture2D> items = new Dictionary<string, Texture2D>();
        public static Texture2D ItemShot(string model, int size = 160)
        {
            string key = model + ":" + size;
            if (items.TryGetValue(key, out var have) && have) return have;
            GameObject go = null, cg = null; RenderTexture rt = null; Texture2D tex = null;
            var lampId = Shader.PropertyToID("_TDM_Lamp"); var lampOld = Shader.GetGlobalVector(lampId);
            try
            {
                go = GlbProp.Raw(model, null); if (!go) return null;
                var at = new Vector3(0, -420, 0); go.transform.position = at;
                var rs = go.GetComponentsInChildren<Renderer>(); if (rs.Length == 0) return null;
                var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds);
                float rad = Mathf.Max(0.05f, b.extents.magnitude);
                cg = new GameObject("itemCam"); var cam = cg.AddComponent<Camera>();
                cam.enabled = false; cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = Cv.Hex(0x2a2414);
                cam.fieldOfView = 30; cam.allowHDR = false; cam.allowMSAA = true;
                float dist = rad / Mathf.Sin(15 * Mathf.Deg2Rad) * 1.02f;
                var dir = new Vector3(0.45f, 0.35f, 1f).normalized; // nhìn từ trước, hơi chếch phải và từ trên
                cam.nearClipPlane = Mathf.Max(0.01f, dist - rad * 2); cam.farClipPlane = dist + rad * 2;
                cam.transform.position = b.center + dir * dist; cam.transform.LookAt(b.center);
                Shader.SetGlobalVector(lampId, new Vector4(cam.transform.position.x, cam.transform.position.y + rad, cam.transform.position.z, 1.25f));
                rt = RenderTexture.GetTemporary(size, size, 24, RenderTextureFormat.ARGB32); rt.antiAliasing = 1;
                cam.targetTexture = rt; cam.Render();
                var was = RenderTexture.active; RenderTexture.active = rt;
                tex = new Texture2D(size, size, TextureFormat.RGB24, false) { name = "item", wrapMode = TextureWrapMode.Clamp };
                tex.ReadPixels(new Rect(0, 0, size, size), 0, 0); tex.Apply(false, false);
                RenderTexture.active = was; cam.targetTexture = null;
            }
            catch (Exception e) { Debug.LogException(e); tex = null; }
            finally
            {
                Shader.SetGlobalVector(lampId, lampOld);
                if (rt) RenderTexture.ReleaseTemporary(rt); if (cg) Destroy(cg); if (go) Destroy(go);
            }
            if (tex) items[key] = tex;
            return tex;
        }

        // ---------------- gửi / bỏ ảnh đại diện (máy chủ nhận PNG / JPEG tối đa 256 KB)
        public static void Upload(Texture2D tex, Action<int> ok, Action<string> err)
        {
            if (tex == null || Net.Http == null || Net.token == null) { err?.Invoke(UiKit.L("Chưa kết nối máy chủ.", "Not connected to the server.")); return; }
            var bytes = tex.EncodeToJPG(88);
            I.StartCoroutine(I.Send("POST", bytes, ok, err));
        }
        public static void Remove(Action ok, Action<string> err) { if (Net.Http == null || Net.token == null) { err?.Invoke(UiKit.L("Chưa kết nối máy chủ.", "Not connected to the server.")); return; } I.StartCoroutine(I.Send("DELETE", null, v => ok?.Invoke(), err)); }
        IEnumerator Send(string method, byte[] body, Action<int> ok, Action<string> err)
        {
            using (var r = new UnityWebRequest(Net.Http + "/avatar", method) { downloadHandler = new DownloadHandlerBuffer(), timeout = 20 })
            {
                if (body != null) { r.uploadHandler = new UploadHandlerRaw(body); r.SetRequestHeader("Content-Type", "image/jpeg"); }
                r.SetRequestHeader("Authorization", "Bearer " + Net.token);
                yield return r.SendWebRequest();
                long code = r.responseCode;
                if (r.result == UnityWebRequest.Result.Success && code == 200)
                {
                    int ver = 0; if (Json.TryParse(r.downloadHandler.text, out var o) && o is JObj j) ver = Json.I(j.GetValueOrDefault("av"));
                    ok?.Invoke(ver);
                }
                else err?.Invoke(code == 429 ? UiKit.L("Bạn đổi ảnh nhanh quá, thử lại sau ít phút.", "Too many changes, try again in a few minutes.")
                    : code == 413 ? UiKit.L("Ảnh quá lớn.", "The picture is too big.") : code == 401 ? UiKit.L("Phiên đăng nhập đã hết, hãy đăng nhập lại.", "Your session expired, please log in again.")
                    : UiKit.L("Không gửi được ảnh, thử lại sau.", "Couldn't send the picture, try again later."));
            }
        }
    }
}
