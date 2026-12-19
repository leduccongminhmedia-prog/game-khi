# Bản 31: sinh Core/CatalogPhuKien.cs (danh mục phụ kiện và ná) từ danh sách trong build_acc.py.
# Chạy: python3 gen_catalog.py <thư mục Core>
import sys, os
sys.argv_saved = sys.argv; here = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, here)
from build_acc import ACC, SLING
core = sys.argv[1]
COL = {'top': 0xd08040, 'face': 0x4060a0, 'faceB': 0x80c0e0, 'neck': 0xc03030, 'neckF': 0xc03030, 'back': 0x6a8a3a, 'backH': 0x8a5a2b}
L = ['// Tự sinh bởi Tools/phu_kien/gen_catalog.py (bản 31). Không sửa tay: sửa danh sách trong build_acc.py rồi chạy lại.',
     '// Phụ kiện chỉ đeo trên khỉ con. "none" = không đeo, "base" = ná gỗ mặc định (lưới vẽ bằng mã).',
     'namespace TDM.Core', '{', '    public static partial class Catalog', '    {', '        public static Item[] Acc =', '        {',
     '            new Item { id = "none", name = "Không đeo", nameEn = "Nothing", c = 0x808080 },']
def esc(s): return s.replace('\\', '\\\\').replace('"', '\\"')
for it in ACC:
    aid, slot, vi, en, price = it[0], it[3], it[6], it[7], it[8]
    L.append('            new Item { id = "%s", name = "%s", nameEn = "%s", c = 0x%06x, price = %d },' % (aid, esc(vi), esc(en), COL[slot], price))
L += ['        };', '        public static Item[] Sling =', '        {', '            new Item { id = "base", name = "Ná gỗ thường", nameEn = "Plain slingshot", c = 0x8a5a2b },']
for s in SLING:
    L.append('            new Item { id = "%s", name = "%s", nameEn = "%s", c = 0x8a5a2b, price = %d },' % (s[0], esc(s[3]), esc(s[4]), s[5]))
L += ['        };', '    }', '}', '']
open(os.path.join(core, 'CatalogPhuKien.cs'), 'w').write('\n'.join(L))
print(len(ACC), 'phụ kiện,', len(SLING), 'ná')
