"""Cut objects drawn on a flat magenta background into trimmed transparent PNGs.

usage: cutout.py src.jpg out.png [src2.jpg out2.png ...] [--height 1280 | --scale 0.3] [--shared-box] [--peel-white 0]
                 [--keep-all]
For large single items (coffee machine, grinder): the same keying as slice_sheet.py, then the result is scaled to
--height px or by --scale (sprite px; the scene draws items at SCALE 0.55 like the customers, see Docs/Items.md).

--shared-box: the inputs are pixel-aligned states of one object (edits of the same image, e.g. a portafilter empty /
with coffee / tamped). All are cropped to the union of their bounding boxes, so in the game the states swap in place
with the same pivot; --height then means the height of that shared box.

--keep-all: keep every piece, not only the biggest one (an object made of separate parts, e.g. a stamp mark: a ring
and a cup inside it).
"""
import argparse, pathlib, sys
import numpy as np
from PIL import Image
sys.dont_write_bytecode = True  # no __pycache__ in the repo
sys.path.insert(0, str(pathlib.Path(__file__).parent))  # run with python -I, which drops the script dir
from slice_sheet import key_magenta, peel_white_rim


def bbox(rgba):
    ys, xs = np.where(rgba[..., 3] > 8)
    return xs.min(), ys.min(), xs.max() + 1, ys.max() + 1


def main():
    p = argparse.ArgumentParser()
    p.add_argument("pairs", nargs="+", help="src out [src out ...]")
    p.add_argument("--height", type=int, default=0, help="scale the trimmed object (or shared box) to this height, px")
    p.add_argument("--scale", type=float, default=0, help="scale factor instead of --height")
    p.add_argument("--shared-box", action="store_true", help="crop all inputs to their common bounding box")
    p.add_argument("--peel-white", type=int, default=0)
    p.add_argument("--keep-all", action="store_true", help="keep every separate piece, not only the biggest")
    args = p.parse_args()
    assert len(args.pairs) % 2 == 0, "src/out pairs expected"
    pairs = list(zip(args.pairs[::2], args.pairs[1::2]))
    keyed = []
    for src, _ in pairs:
        rgba = key_magenta(np.asarray(Image.open(src).convert("RGB")), largest_only=not args.keep_all)
        if args.peel_white:
            rgba = peel_white_rim(rgba, args.peel_white)
        keyed.append(rgba)
    if args.shared_box:
        boxes = np.array([bbox(k) for k in keyed])
        shared = (boxes[:, 0].min(), boxes[:, 1].min(), boxes[:, 2].max(), boxes[:, 3].max())
    for (src, out), rgba in zip(pairs, keyed):
        x0, y0, x1, y1 = shared if args.shared_box else bbox(rgba)
        img = Image.fromarray(rgba[y0:y1, x0:x1], "RGBA")
        if args.height:
            img = img.resize((round(img.width * args.height / img.height), args.height), Image.LANCZOS)
        elif args.scale:
            img = img.resize((round(img.width * args.scale), round(img.height * args.scale)), Image.LANCZOS)
        img.save(out)
        print(out, img.width, "x", img.height)


if __name__ == "__main__":
    main()
