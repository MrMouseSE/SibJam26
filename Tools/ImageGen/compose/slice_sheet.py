"""Slice a character sheet on a flat magenta background into trimmed transparent PNGs.

usage: slice_sheet.py sheet.jpg out_dir [--grid 4] [--inset 18] [--prefix Customer] [--peel-white 12] [--names a,b,...]
Cells are numbered row by row from 01. Grid lines drawn by the model are removed by the inset.
"""
import argparse, pathlib
import numpy as np
from PIL import Image
from scipy import ndimage

KEY_LO, KEY_HI = 40, 120  # magenta strength m = min(R, B) - G: below LO opaque, above HI transparent


def key_magenta(rgb):
    a = rgb.astype(np.float32)
    m = np.minimum(a[..., 0], a[..., 2]) - a[..., 1]
    alpha = 1.0 - np.clip((m - KEY_LO) / (KEY_HI - KEY_LO), 0, 1)
    # despill: pull magenta out of semi-transparent edges
    spill = np.clip(np.minimum(a[..., 0], a[..., 2]) - a[..., 1] - 20, 0, None) * (1 - alpha)
    a[..., 0] -= spill
    a[..., 2] -= spill
    # keep only the biggest connected figure (drops stray specks)
    lab, n = ndimage.label(alpha > 0.5)
    if n > 1:
        sizes = ndimage.sum(np.ones_like(lab), lab, range(1, n + 1))
        keep = ndimage.binary_dilation(lab == (np.argmax(sizes) + 1), iterations=4)
        alpha *= keep
    out = np.dstack([np.clip(a, 0, 255), alpha * 255]).astype(np.uint8)
    return out


def peel_white_rim(rgba, steps):
    """Remove a white 'sticker' outline drawn around the figure: peel light, unsaturated pixels that touch
    transparency, one pixel layer per step. The dark ink contour stops it, so whites inside the figure stay."""
    rgb = rgba[..., :3].astype(np.int16)
    light = (rgb.min(2) > 165) & (rgb.max(2) - rgb.min(2) < 80)
    alpha = rgba[..., 3].copy()
    for _ in range(steps):
        clear = ndimage.binary_dilation(alpha < 128)
        rim = clear & light & (alpha >= 128)
        if not rim.any():
            break
        alpha[rim] = 0
    # soften the new edge a little
    soft = ndimage.uniform_filter(alpha.astype(np.float32), 3)
    rgba[..., 3] = np.minimum(alpha, soft).astype(np.uint8)
    return rgba


def main():
    p = argparse.ArgumentParser()
    p.add_argument("sheet")
    p.add_argument("out_dir")
    p.add_argument("--grid", type=int, default=4)
    p.add_argument("--inset", type=int, default=18)
    p.add_argument("--prefix", default="Customer")
    p.add_argument("--names", default="", help="comma-separated suffixes per cell: Customer01_<name>.png")
    p.add_argument("--peel-white", type=int, default=0, help="px of white outline to peel off the figure edge")
    args = p.parse_args()
    img = np.asarray(Image.open(args.sheet).convert("RGB"))
    h, w = img.shape[:2]
    out = pathlib.Path(args.out_dir)
    out.mkdir(parents=True, exist_ok=True)
    for r in range(args.grid):
        for c in range(args.grid):
            y0, y1 = r * h // args.grid + args.inset, (r + 1) * h // args.grid - args.inset
            x0, x1 = c * w // args.grid + args.inset, (c + 1) * w // args.grid - args.inset
            rgba = key_magenta(img[y0:y1, x0:x1])
            if args.peel_white:
                rgba = peel_white_rim(rgba, args.peel_white)
            ys, xs = np.where(rgba[..., 3] > 8)
            rgba = rgba[ys.min():ys.max() + 1, xs.min():xs.max() + 1]
            n = r * args.grid + c + 1
            names = args.names.split(",") if args.names else []
            suffix = f"_{names[n - 1]}" if names else ""
            Image.fromarray(rgba, "RGBA").save(out / f"{args.prefix}{n:02d}{suffix}.png")
            print(n, rgba.shape[1], "x", rgba.shape[0])


if __name__ == "__main__":
    main()
