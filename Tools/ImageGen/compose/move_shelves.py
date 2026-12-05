"""Move the shelves from variant A onto the final image, mirrored, next to the window.

Transfer = dst + alpha * (src - src_wall), where src_wall is the source wall
estimated with objects masked out. Shelves and their shadows take on the
destination wall lighting; plain wall areas stay as they were in dst.
"""
import sys
import numpy as np
from PIL import Image
from scipy import ndimage as ndi

src_path, dst_path, out_path = sys.argv[1:4]
src = np.asarray(Image.open(src_path).convert("RGB"), dtype=np.float32)
dst = np.asarray(Image.open(dst_path).convert("RGB"), dtype=np.float32).copy()

# source shelf block (x 0..511, y 276..747) with context for wall estimation
SX0, SX1, SY0, SY1 = 0, 512, 276, 748
CX0, CX1, CY0, CY1 = 0, 620, 230, 800
ctx = src[CY0:CY1, CX0:CX1]
lum = ctx.mean(axis=2)

med = ndi.median_filter(lum, size=61)
wall = np.abs(lum - med) < 10
for _ in range(2):
    m = ndi.binary_erosion(wall, iterations=3).astype(np.float32)
    w = ndi.gaussian_filter(m, 30) + 1e-4
    bg = np.stack([ndi.gaussian_filter(ctx[..., c] * m, 30) / w for c in range(3)], axis=2)
    wall = np.abs(lum - bg.mean(axis=2)) < 8

res = (ctx - bg)[SY0 - CY0:SY1 - CY0, SX0 - CX0:SX1 - CX0]
H, W = res.shape[:2]

# alpha: feathered on top/bottom/left(after mirror), lamp from the source excluded
alpha = np.ones((H, W), np.float32)
yy, xx = np.mgrid[0:H, 0:W]
lamp = (xx >= 140) & (yy + SY0 <= 298)
alpha[lamp] = 0
F = 14
ramp = lambda d: np.clip(d / F, 0, 1)
alpha *= ramp(yy) * ramp(H - 1 - yy)
alpha *= ramp(W - 1 - xx)  # source right side -> left side after mirroring
alpha = ndi.gaussian_filter(alpha, 2)

res = res[:, ::-1]
alpha = alpha[:, ::-1]

# placement: mirrored block's right edge on the wall corner, shifted up
DX1 = 1790
DX0 = DX1 - W
DY0 = SY0 - 100
gy, gx = np.mgrid[DY0:DY0 + H, DX0:DX1]
corner = 1779 + (gy - 150) * 7.0 / 450.0  # slanted corner line
alpha *= (gx < corner - 1)

region = dst[DY0:DY0 + H, DX0:DX1]
dst[DY0:DY0 + H, DX0:DX1] = np.clip(region + alpha[..., None] * res, 0, 255)

Image.fromarray(dst.astype(np.uint8)).save(out_path, quality=95)
Image.fromarray(dst.astype(np.uint8)).crop((1150, 100, 1900, 800)).save(out_path.rsplit(".", 1)[0] + "_crop.png")
print("placed at", DX0, DY0, DX1, DY0 + H)
