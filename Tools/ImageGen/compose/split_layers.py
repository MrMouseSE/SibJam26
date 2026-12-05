"""Split the menu image into base + steam layer + lamp glow layer.

Inputs: the full image and two model-edited crops of it (steam removed, lamp off).
For each layer the edited crop gives a "clean" background C; the layer is the
RGBA that, alpha-blended over C, reproduces the original O exactly:
    a = how far O moved from C toward white/black,  S = C + (O - C) / a.
The lamp light is low-frequency, so its difference is smoothed before use:
the base keeps the original wall texture, only the light is taken out.

Usage: split_layers.py full.jpg steam_clean.jpg lamp_clean.jpg out_dir
"""
import json
import sys
from pathlib import Path

import numpy as np
from PIL import Image
from scipy import ndimage as ndi

STEAM_BOX = (1290, 600, 1790, 1225)   # crop given to the model
STEAM_MASK = (130, 40, 420, 575)      # steam area inside the crop
LAMP_BOX = (0, 0, 880, 1100)
LAMP_SHARP = (140, 0, 420, 305)       # shade + bulb: keep the difference sharp
LAMP_GLOW_CENTER, LAMP_GLOW_RADII = (285, 520), (430, 640)


def load(path, size=None):
    im = Image.open(path).convert("RGB")
    if size:
        im = im.resize(size, Image.LANCZOS)
    return np.asarray(im, dtype=np.float32)


def soft_rect(h, w, box, feather):
    m = np.zeros((h, w), np.float32)
    x0, y0, x1, y1 = box
    m[y0:y1, x0:x1] = 1
    return ndi.gaussian_filter(m, feather / 2)


def layer_from(orig, clean, mask, noise=0.035, lighten_only=False, min_width=0):
    """RGBA layer L with L over clean == orig (inside mask).

    lighten_only: keep only pixels where orig is lighter (steam is white).
    min_width: drop structures thinner than this (redrawn ink lines under the layer).
    """
    d = (orig - clean) * mask[..., None]
    if lighten_only:
        d = np.where(d.mean(axis=2, keepdims=True) > 0, np.maximum(d, 0), 0)
    up = np.where(d > 0, d / np.maximum(255 - clean, 1), 0)
    down = np.where(d < 0, -d / np.maximum(clean, 1), 0)
    a = np.clip(np.maximum(up, down).max(axis=2), 0, 1)
    if min_width:
        a = ndi.grey_opening(a, size=(min_width, min_width))
    a = np.where(a < noise, 0, a)
    a = ndi.gaussian_filter(a, 0.8 if min_width else 0.6)
    color = np.clip(clean + d / np.maximum(a, 1e-3)[..., None], 0, 255)
    color[a <= 0] = 255
    return np.dstack([color, a * 255]).astype(np.uint8)


def steam_layer(orig, clean, mask, color=(250, 244, 238), sigma=2.5, min_area=2000):
    """Soft white steam: smoothed lightening alpha, only large connected blobs.

    Ink lines redrawn by the model under the steam are thin; smoothing turns
    them into an even veil instead of stripes that would wobble when animated.
    """
    col = np.array(color, np.float32)
    d = np.maximum((orig - clean) * mask[..., None], 0).mean(axis=2)
    room = np.maximum((col - clean).mean(axis=2), 1)
    a = np.clip(d / room, 0, 1)
    a = ndi.gaussian_filter(a, sigma)
    # silhouette from the dense core only: ghosts of redrawn lines stay below it
    labels, n = ndi.label(a > 0.3)
    sizes = ndi.sum(np.ones_like(a), labels, index=np.arange(1, n + 1))
    core = np.isin(labels, 1 + np.nonzero(sizes >= min_area)[0])
    core = ndi.binary_fill_holes(ndi.binary_closing(core, iterations=6))
    shape = ndi.gaussian_filter(ndi.binary_dilation(core, iterations=3).astype(np.float32), 5)
    # brightness along the wisp: heavily smoothed original alpha (thin, faint top)
    level = ndi.gaussian_filter(a, 15)
    level = np.clip(level / max(level[core].max(), 1e-3), 0.35, 1)
    a = np.clip(shape * level * 0.9, 0, 1)
    rgb = np.broadcast_to(col, orig.shape)
    return np.dstack([rgb, a * 255]).astype(np.uint8)


def bbox(alpha, pad=4):
    ys, xs = np.nonzero(alpha > 0)
    return (int(max(xs.min() - pad, 0)), int(max(ys.min() - pad, 0)),
            int(min(xs.max() + pad + 1, alpha.shape[1])), int(min(ys.max() + pad + 1, alpha.shape[0])))


def main(full_path, steam_clean_path, lamp_clean_path, out_dir):
    out = Path(out_dir)
    out.mkdir(parents=True, exist_ok=True)
    full = load(full_path)
    base = full.copy()
    meta = {"image_size": [full.shape[1], full.shape[0]], "layers": {}}

    # --- steam: model removed it; take the clean crop inside the steam mask
    x0, y0, x1, y1 = STEAM_BOX
    o = full[y0:y1, x0:x1]
    c = load(steam_clean_path, (x1 - x0, y1 - y0))
    m = soft_rect(y1 - y0, x1 - x0, STEAM_MASK, 16)
    clean = o * (1 - m[..., None]) + c * m[..., None]
    steam = steam_layer(o, clean, m)
    base[y0:y1, x0:x1] = clean
    bx0, by0, bx1, by1 = bbox(steam[..., 3])
    Image.fromarray(steam[by0:by1, bx0:bx1]).save(out / "steam.png")
    meta["layers"]["steam"] = {"file": "steam.png", "x": x0 + bx0, "y": y0 + by0,
                               "w": bx1 - bx0, "h": by1 - by0}

    # --- lamp: smooth difference = light; sharp near shade and bulb
    x0, y0, x1, y1 = LAMP_BOX
    o = full[y0:y1, x0:x1]
    c = load(lamp_clean_path, (x1 - x0, y1 - y0))
    d = o - c
    d_smooth = np.stack([ndi.gaussian_filter(d[..., k], 12) for k in range(3)], axis=2)
    sharp = soft_rect(y1 - y0, x1 - x0, LAMP_SHARP, 14)
    d_light = d_smooth * (1 - sharp[..., None]) + d * sharp[..., None]
    yy, xx = np.mgrid[0:y1 - y0, 0:x1 - x0]
    (cx, cy), (rx, ry) = LAMP_GLOW_CENTER, LAMP_GLOW_RADII
    r = np.sqrt(((xx - cx) / rx) ** 2 + ((yy - cy) / ry) ** 2)
    region = np.clip((1.0 - r) / 0.25, 0, 1)            # soft ellipse
    region = np.maximum(region, sharp)
    d_light *= region[..., None]
    lamp_clean = np.clip(o - d_light, 0, 255)
    glow = layer_from(o, lamp_clean, np.ones(region.shape, np.float32), noise=0.01)
    base[y0:y1, x0:x1] = lamp_clean
    bx0, by0, bx1, by1 = bbox(glow[..., 3])
    Image.fromarray(glow[by0:by1, bx0:bx1]).save(out / "lamp_glow.png")
    meta["layers"]["lamp_glow"] = {"file": "lamp_glow.png", "x": x0 + bx0, "y": y0 + by0,
                                   "w": bx1 - bx0, "h": by1 - by0}

    base_u8 = np.clip(base, 0, 255).astype(np.uint8)
    Image.fromarray(base_u8).save(out / "base.png")
    Image.fromarray(base_u8).save(out / "base.jpg", quality=95)

    # --- check: base + layers must give back the original
    comp = base_u8.astype(np.float32)
    for info in meta["layers"].values():
        lay = np.asarray(Image.open(out / info["file"]), dtype=np.float32)
        a = lay[..., 3:] / 255
        sl = comp[info["y"]:info["y"] + info["h"], info["x"]:info["x"] + info["w"]]
        sl[:] = sl * (1 - a) + lay[..., :3] * a
    err = np.abs(comp - full)
    meta["recompose_error"] = {"mean": round(float(err.mean()), 3), "p99": round(float(np.percentile(err, 99)), 2),
                               "max": round(float(err.max()), 1)}
    (out / "layers.json").write_text(json.dumps(meta, indent=2), encoding="utf-8")
    print(json.dumps(meta, indent=2))


if __name__ == "__main__":
    main(*sys.argv[1:5])
