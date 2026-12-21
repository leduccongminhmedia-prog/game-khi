# Bản 46: map Mất Điện: đầu cột lan can sắt (Rail_iron) ở ban công nhô lên giữa thanh tay vịn sơn vàng (Rail_paint),
# mặt bên cột gần trùng mặt bên tay vịn (cách 0-1 cm) nên nhìn xa bị nhấp nháy đốm đen. Hạ đầu cột xuống ngay dưới đáy tay vịn.
# Chạy: python3 sua_lan_can_blackout.py <map-blackout.glb>   (sửa tại chỗ, chạy lại lần nữa không đổi gì)
import json, struct, sys
import numpy as np

path = sys.argv[1]
b = bytearray(open(path, 'rb').read())
L = struct.unpack('<I', b[12:16])[0]; j = json.loads(b[20:20 + L]); bin0 = 20 + L + 8

def view(acc_i):
    a = j['accessors'][acc_i]; bv = j['bufferViews'][a['bufferView']]
    assert a['componentType'] == 5126 and a['type'] == 'VEC3' and bv.get('byteStride', 12) == 12
    off = bin0 + bv.get('byteOffset', 0) + a.get('byteOffset', 0)
    return np.frombuffer(b, dtype=np.float32, count=a['count'] * 3, offset=off).reshape(-1, 3), off

def mesh_of(name):
    for n in j['nodes']:
        if n.get('name') == name:
            assert 'rotation' not in n and 'scale' not in n and 'translation' not in n and 'matrix' not in n
            return j['meshes'][n['mesh']]

# các đoạn tay vịn ngang của ban công (Rail_paint: mỗi đoạn là một hộp 24 đỉnh), lấy hộp bao của từng đoạn có độ cao 6,98..7,10
boxes = []
for p in mesh_of('Rail_paint')['primitives']:
    v, _ = view(p['attributes']['POSITION']); assert len(v) % 24 == 0
    for i in range(0, len(v), 24):
        lo, hi = v[i:i + 24].min(0), v[i:i + 24].max(0)
        if lo[1] > 6.9 and hi[1] < 7.2: boxes.append((lo, hi))
ybot = min(lo[1] for lo, hi in boxes); newy = ybot + 0.005
n = 0
for p in mesh_of('Rail_iron')['primitives']:
    v, off = view(p['attributes']['POSITION'])
    w = v.copy()
    sel = (w[:, 1] > newy + 0.001) & (w[:, 1] < 7.10)
    for k in np.where(sel)[0]:
        x, z = w[k, 0], w[k, 2]
        # chỉ đỉnh cột nằm trong hộp tay vịn (nới 6 cm)
        if not any(lo[0] - 0.06 <= x <= hi[0] + 0.06 and lo[2] - 0.06 <= z <= hi[2] + 0.06 for lo, hi in boxes): continue
        w[k, 1] = newy; n += 1
    b[off:off + w.nbytes] = w.astype(np.float32).tobytes()
open(path, 'wb').write(b)
print('hạ', n, 'đỉnh cột xuống y =', round(newy, 3))
