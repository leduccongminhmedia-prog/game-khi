// Nạp model lúc chạy: model đóng gói trong game (StreamingAssets/models) và model của bạn
// (thư mục "models" cạnh file .exe: monkey.glb thay khỉ con, monster.glb thay Quái Khỉ, cần có xương cùng tên).
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;
using TDM.Core;
using TDM.Glb;
using TDM.Rig;

namespace TDM.Client
{
    public static class ModelLib
    {
        public static readonly Dictionary<string, GltfModel> M = new Dictionary<string, GltfModel>();
        static readonly Dictionary<GltfModel, ModelGfx> gfx = new Dictionary<GltfModel, ModelGfx>();
        public static GltfModel userMonkey, userMonster, level0, level1; // bản 31: level1 = map Kho Chứa
        public static Texture2D l0Paper; public static bool newPaper; const bool USE_PAPER2 = false;
        public static readonly List<string> note = new List<string>();
        public static bool ready;

        public static string BuiltIn => Path.Combine(Application.streamingAssetsPath, "models");
        public static string UserDir => Path.Combine(Path.GetDirectoryName(Application.dataPath) ?? ".", "models");

        public static ModelGfx Gfx(GltfModel m)
        {
            if (m == null) return null;
            if (!gfx.TryGetValue(m, out var g)) { g = new ModelGfx(m); if (m == level0) g.unlitMap = true; gfx[m] = g; }
            return g;
        }
        public static Dictionary<GltfModel, ModelGfx> WeaponGfx()
        {
            var d = new Dictionary<GltfModel, ModelGfx>();
            foreach (var w in new[] { "weap-saw", "weap-cleaver", "weap-talons" }) if (M.TryGetValue(w, out var m)) d[m] = Gfx(m);
            return d;
        }
        public static GltfModel Get(string n) => M.TryGetValue(n, out var m) ? m : null;

        public static IEnumerator Read(string path, Action<byte[]> done)
        {
            if (path.Contains("://"))
            {
                using (var r = UnityWebRequest.Get(path))
                {
                    yield return r.SendWebRequest();
                    done(r.result == UnityWebRequest.Result.Success ? r.downloadHandler.data : null);
                }
            }
            else
            {
                byte[] b = null;
                try { if (File.Exists(path)) b = File.ReadAllBytes(path); } catch (Exception e) { Debug.LogWarning("Không đọc được " + path + ": " + e.Message); }
                done(b);
            }
        }
        static GltfModel Parse(byte[] b, string name)
        {
            if (b == null) return null;
            try { return GltfModel.Load(b, name); } catch (Exception e) { Debug.LogWarning("Model hỏng " + name + ": " + e.Message); return null; }
        }

        // nạp tất cả (gọi một lần lúc mở game); prog: 0..1
        public static IEnumerator LoadAll(Action<float> prog)
        {
            var list = new List<string>();
            foreach (var f in Catalog.Fur) list.Add("cub-" + f.id);
            foreach (var k in Catalog.Skin) list.Add("monster-" + k.id);
            foreach (var w in new[] { "saw", "talons", "cleaver" }) list.Add("weap-" + w);
            list.AddRange(GlbProp.Names);
            foreach (var a in Catalog.Acc) if (a.id != "none") list.Add("acc-" + a.id); // bản 31: phụ kiện và ná
            foreach (var a in Catalog.Sling) if (a.id != "base") list.Add("sling-" + a.id); // bản 14: đồ vật từ Sketchfab (đèn pin, bom khói, tủ, cầu dao, thùng, cửa, đèn trần, chìa khoá, ná)
            int total = list.Count + 5, done = 0;
            foreach (var n in list)
            {
                byte[] b = null; yield return Read(Path.Combine(BuiltIn, n + ".glb"), x => b = x);
                var m = Parse(b, n); if (m != null && (n.StartsWith("weap-") || n.StartsWith("prop-") || n.StartsWith("acc-") || n.StartsWith("sling-") || Rigged.IsRig(m))) M[n] = m;
                prog?.Invoke(++done / (float)total); yield return null;
            }
            { byte[] b = null; yield return Read(Path.Combine(BuiltIn, "level0.glb"), x => b = x); level0 = Parse(b, "level0"); prog?.Invoke(++done / (float)total); yield return null; }
            { byte[] b = null; yield return Read(Path.Combine(BuiltIn, "level1.glb"), x => b = x); level1 = Parse(b, "level1"); prog?.Invoke(++done / (float)total); yield return null; }
            {
                // bản 18: Tầng 0 trở lại như bản cũ (giấy dán tường gốc của map). Giấy mới bản 14 (l0-wallpaper2.jpg) làm tường
                // trông phẳng lì, lỗi; muốn thử lại thì đặt USE_PAPER2 = true.
                byte[] b = null;
                if (USE_PAPER2) { yield return Read(Path.Combine(BuiltIn, "l0-wallpaper2.jpg"), x => b = x); if (b != null) newPaper = true; }
                if (b == null) yield return Read(Path.Combine(BuiltIn, "l0-wallpaper.jpg"), x => b = x);
                if (b != null) { var t = new Texture2D(2, 2, TextureFormat.RGBA32, true); if (t.LoadImage(b)) { t.wrapMode = TextureWrapMode.Repeat; t.anisoLevel = 4; t.name = "l0-wallpaper"; l0Paper = t; } }
                prog?.Invoke(++done / (float)total);
            }
            // model của bạn: chỉ dùng khi có đủ xương (ArmL, ForearmL, PalmL, ArmR, Spine, Head)
            foreach (var (file, isMonster) in new[] { ("monkey.glb", false), ("monster.glb", true) })
            {
                byte[] b = null; yield return Read(Path.Combine(UserDir, file), x => b = x);
                var m = Parse(b, file);
                if (m != null)
                {
                    if (Rigged.IsRig(m)) { if (isMonster) { userMonster = m; note.Add("quái"); } else { userMonkey = m; note.Add("khỉ"); } }
                    else Debug.LogWarning(file + " chưa có xương ArmL/ForearmL/PalmL/ArmR/Spine/Head nên game dùng model có sẵn.");
                }
                prog?.Invoke(++done / (float)total);
            }
            ready = true;
        }
    }
}
