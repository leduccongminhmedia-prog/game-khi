// Tự sinh bởi Tools/phu_kien/build_acc.py (bản 31). Không sửa tay: chạy lại công cụ.
// FIT: số đo bộ lông khỉ con ở tư thế nghỉ (đơn vị mô hình): hx, hw, htop, hbot, hcz, hfront, hd, bback, chest, bw, bh, bfront.
// ACC: chỗ đeo (0 đầu, 1 mặt (gốc ở mặt trước món), 2 cổ, 3 lưng, 4 mặt (gốc ở mặt sau món), 5 trước ngực, 6 lưng theo chiều cao), k (cỡ so với đầu / thân), a (lún xuống / lệch dọc), byH (cỡ theo chiều cao thân).
using System.Collections.Generic;
namespace TDM.Client
{
    public static class AccFit
    {
        public static readonly Dictionary<string, float[]> FIT = new Dictionary<string, float[]>
        {
            ["cocoa"] = new[] { -0.0002f, 0.5781f, 1.1673f, 0.6525f, 0.1453f, 0.3743f, 0.4579f, -0.1522f, 0.5670f, 0.3458f, 0.4276f, 0.1239f },
            ["black"] = new[] { -0.0002f, 0.5781f, 1.1673f, 0.6525f, 0.1453f, 0.3743f, 0.4579f, -0.1522f, 0.5670f, 0.3458f, 0.4276f, 0.1239f },
            ["honey"] = new[] { -0.0002f, 0.5781f, 1.1673f, 0.6525f, 0.1453f, 0.3743f, 0.4579f, -0.1522f, 0.5670f, 0.3458f, 0.4276f, 0.1239f },
            ["ivory"] = new[] { -0.0002f, 0.5781f, 1.1673f, 0.6525f, 0.1453f, 0.3743f, 0.4579f, -0.1522f, 0.5670f, 0.3458f, 0.4276f, 0.1239f },
            ["lagoon"] = new[] { -0.0002f, 0.5781f, 1.1673f, 0.6525f, 0.1453f, 0.3743f, 0.4579f, -0.1522f, 0.5670f, 0.3458f, 0.4276f, 0.1239f },
            ["lost"] = new[] { -0.0041f, 0.5006f, 1.1500f, 0.7026f, 0.0836f, 0.2955f, 0.4238f, -0.2648f, 0.4512f, 0.5307f, 0.6812f, 0.1996f },
            ["deadape"] = new[] { -0.0000f, 0.5234f, 1.1500f, 0.8411f, 0.0545f, 0.2476f, 0.3860f, -0.2737f, 0.5160f, 0.5360f, 0.7979f, 0.2897f },
            ["gtag"] = new[] { -0.0047f, 0.6234f, 1.1500f, 0.7672f, 0.0842f, 0.2794f, 0.3905f, -0.2238f, 0.6263f, 0.4818f, 0.9031f, 0.3241f },
            ["gtag_lava"] = new[] { -0.0047f, 0.6234f, 1.1500f, 0.7672f, 0.0842f, 0.2794f, 0.3905f, -0.2238f, 0.6263f, 0.4818f, 0.9031f, 0.3241f },
            ["gtag_sky"] = new[] { -0.0047f, 0.6234f, 1.1500f, 0.7672f, 0.0842f, 0.2794f, 0.3905f, -0.2238f, 0.6263f, 0.4818f, 0.9031f, 0.3241f },
        };
        public static readonly Dictionary<string, (int slot, float k, float a, bool byH)> ACC = new Dictionary<string, (int, float, float, bool)>
        {
            ["cap_red"] = (0, 1.080f, 0.200f, false),
            ["beanie"] = (0, 1.050f, 0.320f, false),
            ["chef"] = (0, 0.950f, 0.150f, false),
            ["cowboy"] = (0, 1.550f, 0.140f, false),
            ["party"] = (0, 0.720f, 0.040f, false),
            ["propeller"] = (0, 1.080f, 0.200f, false),
            ["tophat"] = (0, 1.200f, 0.100f, false),
            ["viking"] = (0, 1.200f, 0.300f, false),
            ["fedora"] = (0, 1.350f, 0.300f, false),
            ["wizard"] = (0, 1.500f, 0.120f, false),
            ["crown"] = (0, 0.780f, 0.040f, false),
            ["bunny"] = (0, 0.950f, 0.060f, false),
            ["nonla"] = (0, 1.700f, 0.080f, false),
            ["coconut"] = (0, 1.050f, 0.200f, false),
            ["horns"] = (0, 1.000f, 0.350f, false),
            ["sunhat"] = (0, 1.550f, 0.130f, false),
            ["pineapple"] = (0, 0.680f, 0.050f, false),
            ["banana"] = (0, 0.850f, 0.050f, false),
            ["flowers"] = (0, 1.000f, 0.100f, false),
            ["ushanka"] = (0, 1.120f, 0.380f, false),
            ["catears"] = (0, 1.000f, 0.100f, false),
            ["witch"] = (0, 1.450f, 0.100f, false),
            ["trucker"] = (0, 1.080f, 0.200f, false),
            ["helm"] = (0, 1.120f, 0.920f, false),
            ["wig_red"] = (0, 1.200f, 0.880f, false),
            ["wig_black"] = (0, 1.200f, 0.880f, false),
            ["shades"] = (1, 1.000f, 0.000f, false),
            ["skullmask"] = (1, 1.050f, -0.050f, false),
            ["goggles"] = (1, 1.050f, 0.000f, false),
            ["sunglasses"] = (1, 1.000f, 0.000f, false),
            ["pacifier"] = (4, 0.320f, -0.300f, false),
            ["bowtie"] = (5, 0.500f, 0.000f, false),
            ["necktie"] = (5, 0.450f, 0.000f, false),
            ["chain"] = (2, 0.900f, 0.000f, false),
            ["scarf"] = (2, 1.000f, 0.000f, false),
            ["bandana"] = (2, 0.950f, 0.000f, false),
            ["cape"] = (2, 1.100f, 0.000f, false),
            ["backpack"] = (3, 0.750f, 0.500f, false),
            ["jetpack"] = (3, 0.850f, 0.500f, false),
            ["angel"] = (3, 3.000f, 0.030f, false),
            ["bat"] = (3, 2.800f, 0.030f, false),
            ["dragon"] = (3, 2.800f, 0.030f, false),
            ["turtle"] = (3, 1.500f, 0.350f, false),
            ["guitar"] = (6, 1.000f, 0.000f, false),
            ["acoustic"] = (6, 1.000f, 0.000f, false),
        };
    }
}
