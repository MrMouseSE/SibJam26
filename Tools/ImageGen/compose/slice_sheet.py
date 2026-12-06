"""Slice a character sheet on a flat magenta background into trimmed transparent PNGs.

usage: slice_sheet.py sheet.jpg out_dir [--grid 4] [--inset 18] [--prefix Customer] [--peel-white 12] [--names a,b,...]
                      [--plain] [--heights h1,h2,...] [--unmix 8,9,...]
Cells are numbered row by row from 01. Grid lines drawn by the model are removed by the inset.
Items (Docs/Items.md): --plain names files by --names only, --heights scales each cell to its sprite height (px),
--unmix keys translucent white cells (steam, glass) by unmixing them from the background instead of a hard key.
A name "-" skips the cell (taken from another sheet).
"""
import argparse, pathlib
import numpy as np
from PIL import Image
from scipy import ndimage

STEAM_WHITE = (252, 249, 243)  # --unmix cells: translucent warm white
KEY_LO, KEY_HI = 40, 120  # magenta strength m = min(R, B) - G: below LO opaque, above HI transparent


def key_magenta(rgb, largest_only=True):
    a = rgb.astype(np.float32)
    m = np.minimum(a[..., 0], a[..., 2]) - a[..., 1]
    alpha = 1.0 - np.clip((m - KEY_LO) / (KEY_HI - KEY_LO), 0, 1)
    # despill: pull magenta out of semi-transparent edges
    spill = np.clip(np.minimum(a[..., 0], a[..., 2]) - a[..., 1] - 20, 0, None) * (1 - alpha)
    a[..., 0] -= spill
    a[..., 2] -= spill
    # keep only the biggest connected figure (drops stray specks)
    lab, n = ndimage.label(alpha > 0.5)
    if largest_only and n > 1:
        sizes = ndimage.sum(np.ones_like(lab), lab, range(1, n + 1))
        keep = ndimage.binary_dilation(lab == (np.argmax(sizes) + 1), iterations=4)
        alpha *= keep
    out = np.dstack([np.clip(a, 0, 255), alpha * 255]).astype(np.uint8)
    return out


def unmix_white(rgb):
    """Translucent white drawn over the background (steam): color = a * white + (1 - a) * bg.
    Green is where white and magenta differ most, so a comes from it."""
    a = rgb.astype(np.float32)
    border = np.concatenate([a[:4].reshape(-1, 3), a[-4:].reshape(-1, 3), a[:, :4].reshape(-1, 3), a[:, -4:].reshape(-1, 3)])
    bg = np.median(border, 0)
    alpha = np.clip((a[..., 1] - bg[1]) / (255 - bg[1]), 0, 1)
    alpha[alpha < 0.04] = 0
    # unmixing every channel tints the result (green is pushed to 255), so the color is plain warm white
    col = np.broadcast_to(np.array(STEAM_WHITE, np.float32), a.shape)
    unmixed = np.dstack([col, alpha * 255]).astype(np.uint8)
    # ink lines and colored parts are not white-over-magenta: they keep the normal key
    keyed = key_magenta(rgb)
    pale = np.minimum(a[..., 0], a[..., 2]) > 180
    return np.where(pale[..., None], unmixed, keyed)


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
    p.add_argument("--plain", action="store_true", help="file name is the --names entry only")
    p.add_argument("--heights", default="", help="comma-separated sprite height per cell, px (0 = keep)")
    p.add_argument("--unmix", default="", help="comma-separated cell numbers of translucent white objects")
    args = p.parse_args()
    img = np.asarray(Image.open(args.sheet).convert("RGB"))
    h, w = img.shape[:2]
    out = pathlib.Path(args.out_dir)
    out.mkdir(parents=True, exist_ok=True)
    names = args.names.split(",") if args.names else []
    heights = [int(v) for v in args.heights.split(",")] if args.heights else []
    unmix = {int(v) for v in args.unmix.split(",")} if args.unmix else set()
    for r in range(args.grid):
        for c in range(args.grid):
            y0, y1 = r * h // args.grid + args.inset, (r + 1) * h // args.grid - args.inset
            x0, x1 = c * w // args.grid + args.inset, (c + 1) * w // args.grid - args.inset
            n = r * args.grid + c + 1
            if names and names[n - 1] == "-":  # cell not taken from this sheet
                continue
            if n in unmix:
                rgba = unmix_white(img[y0:y1, x0:x1])
            else:
                rgba = key_magenta(img[y0:y1, x0:x1])
                if args.peel_white:
                    rgba = peel_white_rim(rgba, args.peel_white)
            ys, xs = np.where(rgba[..., 3] > 8)
            sprite = Image.fromarray(rgba[ys.min():ys.max() + 1, xs.min():xs.max() + 1], "RGBA")
            if heights and heights[n - 1]:
                h_ = heights[n - 1]
                sprite = sprite.resize((max(1, round(sprite.width * h_ / sprite.height)), h_), Image.LANCZOS)
            if args.plain:
                name = f"{names[n - 1]}.png"
            else:
                name = f"{args.prefix}{n:02d}" + (f"_{names[n - 1]}" if names else "") + ".png"
            sprite.save(out / name)
            print(n, name, sprite.width, "x", sprite.height)


if __name__ == "__main__":
    main()
