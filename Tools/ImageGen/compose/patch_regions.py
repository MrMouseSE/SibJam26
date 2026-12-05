"""Paste regenerated crops back into the full image with a feathered mask.

Usage: patch_regions.py base.jpg out.jpg patches.json
patches.json: [{"file": ..., "box": [x0, y0, x1, y1], "mask": [x0, y0, x1, y1], "feather": 18}]
Each patch: fixed crop file, crop box in the full image, mask rect inside the crop.
The fixed crop is resized to the box, aligned to the original crop by phase
correlation (the model may shift content by a few px), then blended only
inside the feathered mask rect, so everything else stays pixel-identical.
"""
import json
import sys
import numpy as np
from PIL import Image
from scipy import ndimage as ndi


def shift_estimate(a, b):
    """Integer (dy, dx) to apply to b so it matches a."""
    fa, fb = np.fft.fft2(a - a.mean()), np.fft.fft2(b - b.mean())
    r = fa * np.conj(fb)
    corr = np.fft.ifft2(r / (np.abs(r) + 1e-9)).real
    dy, dx = np.unravel_index(corr.argmax(), corr.shape)
    h, w = a.shape
    return (dy - h if dy > h // 2 else dy), (dx - w if dx > w // 2 else dx)


def main(base_path, out_path, patches_file):
    img = np.asarray(Image.open(base_path).convert("RGB"), dtype=np.float32).copy()
    with open(patches_file, encoding="utf-8") as fh:
        patches = json.load(fh)
    for p in patches:
        x0, y0, x1, y1 = p["box"]
        w, h = x1 - x0, y1 - y0
        orig = img[y0:y1, x0:x1]
        fix = np.asarray(Image.open(p["file"]).convert("RGB").resize((w, h), Image.LANCZOS), dtype=np.float32)

        dy, dx = shift_estimate(orig.mean(axis=2), fix.mean(axis=2))
        if abs(dy) <= 12 and abs(dx) <= 12:
            fix = np.roll(fix, (dy, dx), axis=(0, 1))
        print(p["file"], "shift", dy, dx)

        mx0, my0, mx1, my1 = p["mask"]
        f = p.get("feather", 18)
        mask = np.zeros((h, w), np.float32)
        mask[my0:my1, mx0:mx1] = 1
        mask = ndi.gaussian_filter(mask, f / 2)
        img[y0:y1, x0:x1] = orig * (1 - mask[..., None]) + fix * mask[..., None]

    Image.fromarray(np.clip(img, 0, 255).astype(np.uint8)).save(out_path, quality=95)


if __name__ == "__main__":
    main(*sys.argv[1:4])
