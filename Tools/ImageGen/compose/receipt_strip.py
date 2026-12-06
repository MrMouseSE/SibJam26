"""Receipt strip sprites with one width: top, a vertically tileable middle, bottom.

usage: receipt_strip.py top.png bottom.png out_dir [--width 200] [--tile 100] [--band 0.35] [--fade 0.4]
top.png / bottom.png: the receipt top (curl) and bottom (torn edge) already cut to transparency (slice_sheet.py).
Each is scaled so the paper strip is --width px wide (measured at 70% of its height, below the curl). The middle is
not drawn by the model (it adds a torn edge to every piece): it is cut from the plain paper of the bottom piece,
starting at --band of its height, --tile px tall, and its two ends are cross-faded over --fade of the tile so it
repeats without a seam: the first rows blend into the rows that would follow the last one. Every piece is padded so
the strip sits in the middle of the sprite: with a center pivot the pieces stack (the curl sticks out of the top).
The paper tone of the top and bottom pieces differs from the middle, so the last tile height of the top piece fades
into the rows before the middle (its end, the middle repeats) and the first tile height of the bottom piece fades
out of the middle's start: the joins are seamless too.
"""
import argparse, pathlib, sys
import numpy as np
from PIL import Image
sys.dont_write_bytecode = True


def strip_span(img):
    rgba = np.asarray(img)
    xs = np.where(rgba[int(rgba.shape[0] * 0.7), :, 3] > 128)[0]
    return xs.min(), xs.max() + 1


def scaled(img, width):
    x0, x1 = strip_span(img)
    k = width / (x1 - x0)
    return img.resize((round(img.width * k), round(img.height * k)), Image.LANCZOS)


def centered(img):
    x0, x1 = strip_span(img)
    c = (x0 + x1) / 2
    w = round(2 * max(c, img.width - c))
    out = Image.new("RGBA", (w, img.height))
    out.paste(img, (round(w / 2 - c), 0))
    return out


def blended(img, tile, at_end):
    """Fade one tile height at the end (top piece) or the start (bottom piece) of img into the middle tile."""
    a = np.asarray(img).astype(np.float32).copy()
    h = tile.shape[0]
    x = round((a.shape[1] - tile.shape[1]) / 2)
    ramp = np.linspace(0, 1, h)[:, None, None]
    if at_end:
        zone, w = slice(a.shape[0] - h, a.shape[0]), ramp            # toward the join: all middle
    else:
        zone, w = slice(0, h), ramp[::-1]
    part = a[zone, x:x + tile.shape[1]]
    a[zone, x:x + tile.shape[1]] = part * (1 - w) + tile[:, :part.shape[1]] * w
    return Image.fromarray(np.clip(a, 0, 255).astype(np.uint8), "RGBA")


def main():
    p = argparse.ArgumentParser()
    p.add_argument("top")
    p.add_argument("bottom")
    p.add_argument("out_dir")
    p.add_argument("--width", type=int, default=200)
    p.add_argument("--tile", type=int, default=100)
    p.add_argument("--band", type=float, default=0.35)
    p.add_argument("--fade", type=float, default=0.4)
    args = p.parse_args()
    out = pathlib.Path(args.out_dir)
    top = scaled(Image.open(args.top).convert("RGBA"), args.width)
    bottom = scaled(Image.open(args.bottom).convert("RGBA"), args.width)
    b = np.asarray(bottom).astype(np.float32)
    fade = round(args.tile * args.fade)
    y0 = round(b.shape[0] * args.band)
    band = b[y0:y0 + args.tile + fade]
    tile = band[:args.tile].copy()
    t = np.linspace(0, 1, fade)[:, None, None]
    tile[:fade] = band[args.tile:args.tile + fade] * (1 - t) + band[:fade] * t
    middle = Image.fromarray(np.clip(tile, 0, 255).astype(np.uint8), "RGBA")
    top, bottom = centered(top), centered(bottom)
    top = blended(top, tile, at_end=True)
    bottom = blended(bottom, tile, at_end=False)
    for name, img in (("Receipt_Top", top), ("Receipt_Middle", middle), ("Receipt_Bottom", bottom)):
        img.save(out / f"{name}.png")
        print(name, img.width, "x", img.height)


if __name__ == "__main__":
    main()
