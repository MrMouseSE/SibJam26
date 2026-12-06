"""Clean a generated background normal map into a usable texture.

usage: bg_normals.py generated.jpg out.png [--size 2752x1536] [--blur 1.5] [--strength 1.0]
The model draws the normal map (prompts/bg_normal_map.md, the level art as --ref, pixel-aligned) as a JPEG with
noise and vectors that are not unit length. Here: resize to the level size, blur a little, scale the tilt
(x, y) by --strength, renormalize, save as PNG. OpenGL convention (green = up), like the customer normals.
"""
import argparse
import numpy as np
from PIL import Image
from scipy import ndimage


def clean(img, size, blur, strength):
    a = np.asarray(img.convert("RGB").resize(size, Image.LANCZOS), np.float32) / 255 * 2 - 1
    if blur:
        a = np.dstack([ndimage.gaussian_filter(a[..., c], blur) for c in range(3)])
    a[..., :2] *= strength
    a[..., 2] = np.clip(a[..., 2], 0.05, None)  # nothing faces away from the viewer
    a /= np.linalg.norm(a, axis=2, keepdims=True)
    return Image.fromarray(((a * 0.5 + 0.5) * 255).round().astype(np.uint8), "RGB")


def main():
    p = argparse.ArgumentParser()
    p.add_argument("src")
    p.add_argument("out")
    p.add_argument("--size", default="2752x1536")
    p.add_argument("--blur", type=float, default=1.5)
    p.add_argument("--strength", type=float, default=1.0)
    args = p.parse_args()
    size = tuple(int(v) for v in args.size.split("x"))
    clean(Image.open(args.src), size, args.blur, args.strength).save(args.out)


if __name__ == "__main__":
    main()
