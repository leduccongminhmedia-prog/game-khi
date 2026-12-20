# Đọc GLB tối thiểu (numpy): node, ma trận thế giới, đỉnh của từng primitive
import json, struct, numpy as np
CT = {5120: np.int8, 5121: np.uint8, 5122: np.int16, 5123: np.uint16, 5125: np.uint32, 5126: np.float32}
NC = {'SCALAR': 1, 'VEC2': 2, 'VEC3': 3, 'VEC4': 4, 'MAT4': 16}

def quat_mat(q):
    x, y, z, w = q
    return np.array([[1-2*(y*y+z*z), 2*(x*y-z*w), 2*(x*z+y*w)], [2*(x*y+z*w), 1-2*(x*x+z*z), 2*(y*z-x*w)], [2*(x*z-y*w), 2*(y*z+x*w), 1-2*(x*x+y*y)]])

def local(nd):
    if 'matrix' in nd: return np.array(nd['matrix'], dtype=float).reshape(4, 4).T
    M = np.eye(4); R = quat_mat(nd.get('rotation', [0, 0, 0, 1])); S = np.diag(nd.get('scale', [1, 1, 1]))
    M[:3, :3] = R @ S; M[:3, 3] = nd.get('translation', [0, 0, 0]); return M

class Glb:
    def __init__(self, path):
        b = open(path, 'rb').read(); n = struct.unpack('<I', b[12:16])[0]
        self.j = json.loads(b[20:20 + n]); o = 20 + n; bl = struct.unpack('<I', b[o:o + 4])[0]; self.bin = b[o + 8:o + 8 + bl]
        j = self.j; self.world = {}
        def walk(i, P):
            W = P @ local(j['nodes'][i]); self.world[i] = W
            for c in j['nodes'][i].get('children', []): walk(c, W)
        for r in j['scenes'][j.get('scene', 0)]['nodes']: walk(r, np.eye(4))
    def acc(self, i):
        a = self.j['accessors'][i]; bv = self.j['bufferViews'][a['bufferView']]; dt = CT[a['componentType']]; nc = NC[a['type']]
        off = bv.get('byteOffset', 0) + a.get('byteOffset', 0); st = bv.get('byteStride', 0); cnt = a['count']; isz = np.dtype(dt).itemsize
        if st and st != nc * isz:
            raw = np.frombuffer(self.bin, np.uint8, count=st * (cnt - 1) + nc * isz, offset=off)
            arr = np.lib.stride_tricks.as_strided(raw, (cnt, nc * isz), (st, 1)).copy().view(dt).reshape(cnt, nc)
        else: arr = np.frombuffer(self.bin, dt, count=cnt * nc, offset=off).reshape(cnt, nc)
        return arr.astype(np.float32)
    def positions(self, skip=lambda name: False):
        """mọi đỉnh (toạ độ thế giới glTF) của các node có mesh"""
        out = []
        for i, nd in enumerate(self.j['nodes']):
            if 'mesh' not in nd or i not in self.world or skip(nd.get('name', '')): continue
            W = self.world[i]
            for p in self.j['meshes'][nd['mesh']]['primitives']:
                P = self.acc(p['attributes']['POSITION']); out.append(P @ W[:3, :3].T + W[:3, 3])
        return np.concatenate(out) if out else np.zeros((0, 3), np.float32)
