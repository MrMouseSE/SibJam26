"""Cut one object drawn on a flat magenta background into a trimmed transparent PNG.

usage: cutout.py src.jpg out.png [--height 1280] [--peel-white 0]
For large single items (coffee machine, fridge, shelf): the same keying as slice_sheet.py, then the result is
scaled to --height px (sprite px; the scene draws items at SCALE 0.55 like the customers, see Docs/Items.md).
"""
import argparse, pathlib, sys
import numpy as np
from PIL import Image
sys.dont_write_bytecode = True  # no __pycache__ in the repo
sys.path.insert(0, str(pathlib.Path(__file__).parent))  # run with python -I, which drops the script dir
from slice_sheet import key_magenta, peel_white_rim


def main():
    p = argparse.ArgumentParser()
    p.add_argument("src")
    p.add_argument("out")
    p.add_argument("--height", type=int, default=0, help="scale the trimmed object to this height, px")
    p.add_argument("--peel-white", type=int, default=0)
    args = p.parse_args()
    rgba = key_magenta(np.asarray(Image.open(args.src).convert("RGB")))
    if args.peel_white:
        rgba = peel_white_rim(rgba, args.peel_white)
    ys, xs = np.where(rgba[..., 3] > 8)
    img = Image.fromarray(rgba[ys.min():ys.max() + 1, xs.min():xs.max() + 1], "RGBA")
    if args.height:
        img = img.resize((round(img.width * args.height / img.height), args.height), Image.LANCZOS)
    img.save(args.out)
    print(args.out, img.width, "x", img.height)


if __name__ == "__main__":
    main()
