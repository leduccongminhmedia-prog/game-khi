# vẽ thử (phép chiếu vuông góc, có ảnh màu) để xem tư thế mà không cần Unity
import numpy as np
from PIL import Image
def ortho(parts, axes, flip, size=360, span=None, ctr=None):
    allv = np.vstack([p[0] for p in parts]); a, b, c = axes
    mn = allv.min(0); mx = allv.max(0)
    if span is None: span = max(mx[a] - mn[a], mx[b] - mn[b]) * 1.05
    if ctr is None: ctr = (mn + mx) / 2
    zb = np.full((size, size), -np.inf); cb = np.full((size, size, 3), 40, np.uint8)
    for v, F, uv, tex, fac in parts:
        X = (v[:, a] - ctr[a]) / span * size * flip[0] + size / 2; Y = size / 2 - (v[:, b] - ctr[b]) / span * size; Z = v[:, c] * flip[1]
        T = F.reshape(-1, 3)
        for tri in T:
            sx, sy, z = X[tri], Y[tri], Z[tri]
            x0, x1 = int(max(0, sx.min())), int(min(size - 1, sx.max())); y0, y1 = int(max(0, sy.min())), int(min(size - 1, sy.max()))
            if x0 > x1 or y0 > y1: continue
            Xg, Yg = np.meshgrid(np.arange(x0, x1 + 1) + .5, np.arange(y0, y1 + 1) + .5)
            den = (sy[1] - sy[2]) * (sx[0] - sx[2]) + (sx[2] - sx[1]) * (sy[0] - sy[2])
            if abs(den) < 1e-9: continue
            l1 = ((sy[1] - sy[2]) * (Xg - sx[2]) + (sx[2] - sx[1]) * (Yg - sy[2])) / den; l2 = ((sy[2] - sy[0]) * (Xg - sx[2]) + (sx[0] - sx[2]) * (Yg - sy[2])) / den; l3 = 1 - l1 - l2
            m = (l1 >= 0) & (l2 >= 0) & (l3 >= 0); zz = l1 * z[0] + l2 * z[1] + l3 * z[2]; sub = zb[y0:y1 + 1, x0:x1 + 1]; m &= zz > sub
            if not m.any(): continue
            sub[m] = zz[m]
            if tex is not None:
                t = uv[tri]; uu = l1 * t[0, 0] + l2 * t[1, 0] + l3 * t[2, 0]; vv = l1 * t[0, 1] + l2 * t[1, 1] + l3 * t[2, 1]; th, tw = tex.shape[:2]
                col = tex[np.clip((vv % 1) * th, 0, th - 1).astype(int), np.clip((uu % 1) * tw, 0, tw - 1).astype(int)] * (np.array(fac[:3]))
            else: col = np.tile(np.array(fac[:3]) * 255, (Xg.shape[0], Xg.shape[1], 1))
            cb[y0:y1 + 1, x0:x1 + 1][m] = np.clip(col[m], 0, 255).astype(np.uint8)
    return Image.fromarray(cb)
def sheet(parts, out, size=360, extra=None):
    W = Image.new('RGB', (size * 3, size))
    W.paste(ortho(parts, (0, 1, 2), (1, 1), size), (0, 0)); W.paste(ortho(parts, (2, 1, 0), (-1, 1), size), (size, 0)); W.paste(ortho(parts, (0, 2, 1), (1, -1), size), (size * 2, 0))
    if out: W.save(out)
    return W
