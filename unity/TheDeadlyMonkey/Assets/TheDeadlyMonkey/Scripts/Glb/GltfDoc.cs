// Đọc tệp .glb (glTF 2.0 nhị phân): JSON + khối nhị phân, giải nén thuộc tính đỉnh ra mảng số.
// Hỗ trợ KHR_mesh_quantization (byte/short có hoặc không chuẩn hoá) và dữ liệu xen kẽ (byteStride).
// Không phụ thuộc UnityEngine, nên kiểm thử được bằng dotnet.
using System;
using System.Collections.Generic;
using System.Text;

namespace TDM.Glb
{
    public class GltfDoc
    {
        public Dictionary<string, object> json;
        public byte[] bin;
        public List<object> nodes, meshes, accessors, views, materials, textures, images, skins, scenes, samplers;

        public static GltfDoc Load(byte[] data)
        {
            if (data.Length < 20 || BitConverter.ToUInt32(data, 0) != 0x46546C67) throw new Exception("không phải tệp glb");
            int off = 12; string js = null; byte[] bin = null;
            while (off + 8 <= data.Length)
            {
                int len = BitConverter.ToInt32(data, off); uint type = BitConverter.ToUInt32(data, off + 4); off += 8;
                if (type == 0x4E4F534A) js = Encoding.UTF8.GetString(data, off, len);
                else if (type == 0x004E4942) { bin = new byte[len]; Buffer.BlockCopy(data, off, bin, 0, len); }
                off += (len + 3) & ~3;
            }
            var d = new GltfDoc { json = MiniJson.Parse(js) as Dictionary<string, object>, bin = bin ?? new byte[0] };
            d.nodes = J.A(d.json, "nodes") ?? new List<object>(); d.meshes = J.A(d.json, "meshes") ?? new List<object>();
            d.accessors = J.A(d.json, "accessors") ?? new List<object>(); d.views = J.A(d.json, "bufferViews") ?? new List<object>();
            d.materials = J.A(d.json, "materials") ?? new List<object>(); d.textures = J.A(d.json, "textures") ?? new List<object>();
            d.images = J.A(d.json, "images") ?? new List<object>(); d.skins = J.A(d.json, "skins") ?? new List<object>();
            d.scenes = J.A(d.json, "scenes") ?? new List<object>(); d.samplers = J.A(d.json, "samplers") ?? new List<object>();
            return d;
        }

        public static int Comps(string type) => type switch { "SCALAR" => 1, "VEC2" => 2, "VEC3" => 3, "VEC4" => 4, "MAT2" => 4, "MAT3" => 9, "MAT4" => 16, _ => 1 };
        static int CSize(int ct) => ct == 5120 || ct == 5121 ? 1 : ct == 5122 || ct == 5123 ? 2 : 4;

        // đọc accessor ra mảng float (đã chuẩn hoá nếu normalized), số thành phần trả qua comps
        public float[] Floats(int ai, out int comps)
        {
            var a = accessors[ai]; comps = Comps(J.S(a, "type")); int n = J.I(a, "count", 0), ct = J.I(a, "componentType", 5126);
            bool norm = J.B(a, "normalized");
            var r = new float[n * comps];
            int vi = J.I(a, "bufferView", -1);
            if (vi >= 0)
            {
                var v = views[vi]; int baseOff = J.I(v, "byteOffset", 0) + J.I(a, "byteOffset", 0), cs = CSize(ct);
                int stride = J.I(v, "byteStride", 0); if (stride <= 0) stride = cs * comps;
                for (int i = 0; i < n; i++)
                {
                    int o = baseOff + i * stride;
                    for (int c = 0; c < comps; c++) r[i * comps + c] = Read(o + c * cs, ct, norm);
                }
            }
            var sp = J.O(a, "sparse");
            if (sp != null)
            {
                int cnt = J.I(sp, "count", 0); var ix = J.O(sp, "indices"); var vv = J.O(sp, "values");
                int ict = J.I(ix, "componentType", 5125), ioff = J.I(views[J.I(ix, "bufferView")], "byteOffset", 0) + J.I(ix, "byteOffset", 0);
                int voff = J.I(views[J.I(vv, "bufferView")], "byteOffset", 0) + J.I(vv, "byteOffset", 0), cs = CSize(ct);
                for (int k = 0; k < cnt; k++)
                {
                    int t = (int)Read(ioff + k * CSize(ict), ict, false);
                    for (int c = 0; c < comps; c++) r[t * comps + c] = Read(voff + (k * comps + c) * cs, ct, norm);
                }
            }
            return r;
        }
        public int[] Ints(int ai)
        {
            var a = accessors[ai]; int comps = Comps(J.S(a, "type")), n = J.I(a, "count", 0), ct = J.I(a, "componentType", 5125);
            var r = new int[n * comps]; int vi = J.I(a, "bufferView", -1); if (vi < 0) return r;
            var v = views[vi]; int baseOff = J.I(v, "byteOffset", 0) + J.I(a, "byteOffset", 0), cs = CSize(ct);
            int stride = J.I(v, "byteStride", 0); if (stride <= 0) stride = cs * comps;
            for (int i = 0; i < n; i++) for (int c = 0; c < comps; c++)
                {
                    int o = baseOff + i * stride + c * cs;
                    r[i * comps + c] = ct switch { 5120 => (sbyte)bin[o], 5121 => bin[o], 5122 => BitConverter.ToInt16(bin, o), 5123 => BitConverter.ToUInt16(bin, o), _ => (int)BitConverter.ToUInt32(bin, o) };
                }
            return r;
        }
        float Read(int o, int ct, bool norm)
        {
            switch (ct)
            {
                case 5120: { float x = (sbyte)bin[o]; return norm ? Math.Max(x / 127f, -1f) : x; }
                case 5121: { float x = bin[o]; return norm ? x / 255f : x; }
                case 5122: { float x = BitConverter.ToInt16(bin, o); return norm ? Math.Max(x / 32767f, -1f) : x; }
                case 5123: { float x = BitConverter.ToUInt16(bin, o); return norm ? x / 65535f : x; }
                case 5125: return BitConverter.ToUInt32(bin, o);
                default: return BitConverter.ToSingle(bin, o);
            }
        }
        public byte[] ImageBytes(int ii)
        {
            var im = images[ii]; int vi = J.I(im, "bufferView", -1); if (vi < 0) return null;
            var v = views[vi]; int o = J.I(v, "byteOffset", 0), len = J.I(v, "byteLength", 0);
            var r = new byte[len]; Buffer.BlockCopy(bin, o, r, 0, len); return r;
        }
        public string ImageUri(int ii) => J.S(images[ii], "uri");
        public int RootScene => Math.Max(0, J.I(json, "scene", 0));
    }
}
