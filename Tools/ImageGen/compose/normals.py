"""Normal maps for hand-painted sprites on transparency, so they react to 2D lights.

usage: normals.py in_dir out_dir [--suffix _Normal] [--strength 1.0]
For every *.png in in_dir writes <name><suffix>.png: tangent-space normal map, OpenGL convention (green = up),
the format Unity expects for a Normal map texture / the _NormalMap secondary sprite texture.

A flat painting has no depth, so the height is built from the shape, in three layers:
  body   - the whole silhouette inflated like a pillow: big soft volume, lights wrap around the figure;
  parts  - every region enclosed by ink lines inflated on its own: face, hands, sleeves, collar read as
           separate rounded shapes, ink lines become creases;
  detail - a little of the brush texture (darker = deeper), so washes catch the light.
"""
import argparse, pathlib
import numpy as np
from PIL import Image
from scipy import ndimage

BODY_R, PARTS_R = 0.15, 0.02     # bevel radius as a share of sprite height
BODY_W, PARTS_W, DETAIL_W = 1.0, 0.22, 2.0  # soft painterly volume; raise PARTS/DETAIL for a relief look


def dome(mask, radius):
    """Height of a quarter-circle bevel: 0 at the edge of the mask, `radius` deeper than `radius` px inside.
    The bottom row is the waist cut (the body goes on below the image), so the mask is extended downward."""
    pad = int(radius) + 1
    ext = np.vstack([mask, np.repeat(mask[-1:], pad, axis=0)])
    d = ndimage.distance_transform_edt(ext)[:-pad]
    x = np.clip(d / radius, 0, 1)
    return np.sqrt(1 - (1 - x) ** 2) * radius


def height_map(rgba):
    a = rgba[..., 3].astype(np.float32) / 255
    solid = a > 0.5
    h = rgba.shape[0]
    lum = (rgba[..., :3].astype(np.float32) * [0.3, 0.59, 0.11]).sum(2)
    # ink lines: noticeably darker than their surroundings
    lines = (lum < ndimage.gaussian_filter(lum, 6) - 18) & solid
    lines = ndimage.binary_dilation(lines, iterations=1)
    body = ndimage.gaussian_filter(dome(solid, BODY_R * h), 4)
    parts = ndimage.gaussian_filter(dome(solid & ~lines, PARTS_R * h), 3)
    detail = (ndimage.gaussian_filter(lum, 2) - ndimage.gaussian_filter(lum, 8)) / 255
    return (BODY_W * body + PARTS_W * parts + DETAIL_W * detail) * a


def normal_map(rgba, strength=1.0):
    """RGBA uint8 sprite -> RGB uint8 normal map (flat (128,128,255) where transparent)."""
    hm = height_map(rgba)
    gy, gx = np.gradient(hm)  # gy: along rows (down)
    n = np.dstack([-gx * strength, gy * strength, np.ones_like(hm)])  # y flipped: green = up
    n /= np.linalg.norm(n, axis=2, keepdims=True)
    out = ((n * 0.5 + 0.5) * 255).round().astype(np.uint8)
    out[rgba[..., 3] < 8] = (128, 128, 255)
    return out


def main():
    p = argparse.ArgumentParser()
    p.add_argument("in_dir")
    p.add_argument("out_dir")
    p.add_argument("--suffix", default="_Normal")
    p.add_argument("--strength", type=float, default=1.0)
    args = p.parse_args()
    out = pathlib.Path(args.out_dir)
    out.mkdir(parents=True, exist_ok=True)
    for f in sorted(pathlib.Path(args.in_dir).glob("*.png")):
        if f.stem.endswith(args.suffix):
            continue
        rgba = np.asarray(Image.open(f).convert("RGBA"))
        Image.fromarray(normal_map(rgba, args.strength), "RGB").save(out / f"{f.stem}{args.suffix}.png")
        print(f.name)


if __name__ == "__main__":
    main()
