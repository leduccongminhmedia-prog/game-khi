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
        public static GltfModel userMonkey, userMonster;
        public static readonly List<string> note = new List<string>();
        public static bool ready;

        public static string BuiltIn => Path.Combine(Application.streamingAssetsPath, "models");
        public static string UserDir => Path.Combine(Path.GetDirectoryName(Application.dataPath) ?? ".", "models");

        public static ModelGfx Gfx(GltfModel m)
        {
            if (m == null) return null;
            if (!gfx.TryGetValue(m, out var g)) { g = new ModelGfx(m); gfx[m] = g; }
            return g;
        }
        public static Dictionary<GltfModel, ModelGfx> WeaponGfx()
        {
            var d = new Dictionary<GltfModel, ModelGfx>();
            foreach (var kv in M) if (kv.Key.StartsWith("weap-")) d[kv.Value] = Gfx(kv.Value);
            return d;
        }
        public static GltfModel Get(string n) => M.TryGetValue(n, out var m) ? m : null;

        // bản 36: mô hình map (map-<id>.glb, 18–39 MB) nạp lúc vào map, chỉ giữ map đang dùng cho đỡ tốn bộ nhớ điện thoại
        static string mapId; static GltfModel mapM; static ModelGfx mapG;
        public static (GltfModel m, ModelGfx g) Map(string id)
        {
            if (id == mapId && mapG != null && mapM != null) return (mapM, mapG);
            if (mapG != null) { foreach (var t in mapG.tex) if (t) UnityEngine.Object.Destroy(t); foreach (var me in mapG.meshes) if (me) UnityEngine.Object.Destroy(me); }
            mapId = id; mapM = null; mapG = null;
            var m = Parse(ReadNow(Path.Combine(BuiltIn, "map-" + id + ".glb")), "map-" + id);
            if (m != null) { mapM = m; mapG = new ModelGfx(m, false) { unlitMap = true }; }
            Resources.UnloadUnusedAssets();
            return (mapM, mapG);
        }
        // dựng xong lưới map thì bỏ dữ liệu đỉnh gốc (giữ ảnh vân và vật liệu đang dùng)
        public static void DropMapModel() { mapM = null; System.GC.Collect(); }
        // đọc ngay (Android: StreamingAssets nằm trong apk nên phải qua UnityWebRequest, chờ tại chỗ)
        static byte[] ReadNow(string path)
        {
            if (!path.Contains("://")) { try { return File.Exists(path) ? File.ReadAllBytes(path) : null; } catch (Exception e) { Debug.LogWarning("Không đọc được " + path + ": " + e.Message); return null; } }
            using (var r = UnityWebRequest.Get(path))
            {
                var op = r.SendWebRequest(); while (!op.isDone) System.Threading.Thread.Sleep(2);
                return r.result == UnityWebRequest.Result.Success ? r.downloadHandler.data : null;
            }
        }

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
            list.Add("monster-" + Game.VuotSkin1); // bản 43: quái riêng của Vượt nước (không bán trong cửa hàng)
            var wl = new HashSet<string> { "talons" }; foreach (var w in Catalog.Weap) if (w.parts != null) foreach (var pt in w.parts) wl.Add(pt); // bản 36: mọi vũ khí trong danh mục
            foreach (var w in wl) list.Add("weap-" + w);
            list.AddRange(GlbProp.Names);
            foreach (var a in Catalog.Acc) if (a.id != "none") list.Add("acc-" + a.id); // bản 31: phụ kiện và ná
            foreach (var a in Catalog.Sling) if (a.id != "base") list.Add("sling-" + a.id); // bản 14: đồ vật từ Sketchfab (đèn pin, bom khói, tủ, cầu dao, thùng, cửa, đèn trần, chìa khoá, ná)
            // bản 43: đọc + phân tích GLB song song trên luồng nền (GltfModel không dùng UnityEngine), luồng chính chỉ chờ và báo tiến độ
            int total = list.Count + 2, done = 0;
            var parsed = new GltfModel[list.Count]; var paths = new List<string>(); string dir = BuiltIn; foreach (var n in list) paths.Add(Path.Combine(dir, n + ".glb"));
            var names = list.ToArray();
            var bulk = new BulkRead(paths, (i, b) => { parsed[i] = Parse(b, names[i]); });
            for (int i = 0; i < names.Length; i++)
            {
                while (!bulk.Ready(i)) { bulk.Pump(); prog?.Invoke(bulk.Count * 0.999f / total); yield return null; }
                bulk.data[i] = null; var n = names[i]; var m = parsed[i]; parsed[i] = null;
                if (m != null && (n.StartsWith("weap-") || n.StartsWith("prop-") || n.StartsWith("acc-") || n.StartsWith("sling-") || Rigged.IsRig(m))) M[n] = m;
                ++done;
            }
            prog?.Invoke(done / (float)total);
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
