"""Build animation assets for the main menu from the split layers.

Reads out/anim/{base.png, steam.png, lamp_glow.png, layers.json} (split_layers.py)
and a leaf sheet on magenta, writes into the same folder:
  steam_sheet.png        looping steam, warped by a wave travelling upward
  lamp_flicker.json      2-3 flicker patterns = glow alpha over time
  leaves/leaf_N.png      cut-out leaves; leaves/leaf_N_tumble.png tumble sheets
  window_mask.png        where falling leaves are visible (window glass)
  anim.json              manifest: positions, frame sizes, fps, patterns
  preview.mp4            10 s preview of everything together (half resolution)

Usage: build_anim.py anim_dir leaf_sheet.jpg
"""
import json
import math
import random
import sys
from pathlib import Path

import numpy as np
from PIL import Image, ImageDraw
from scipy import ndimage as ndi

STEAM_FRAMES, STEAM_FPS, STEAM_PAD = 48, 16, 32
LEAF_FRAMES, LEAF_FPS, LEAF_CELL = 24, 16, 128
LEAF_SIZE_PX = 44                      # leaf length in full-image pixels (tree leaves are ~30-50)
SHEET_COLS = 8

# window glass in full-image pixels (left frame edge, slanted top, chalkboard cut out)
WINDOW_POLY = [(1912, 205), (2140, 0), (2752, 0), (2752, 1000), (1912, 1000)]
WINDOW_CUTS = [[(1984, 936), (2296, 936), (2296, 1000), (1984, 1000)]]
LEAF_SPAWN = (1980, 470, 2360, 660)   # lower part of the tree crown
LEAF_FADE_Y = (880, 960)              # leaves fade out before the chalkboard top

FLICKER = {
    "interval_seconds": [8, 20],
    "patterns": {
        "blink":    {"weight": 0.5,  "keys": [[0, 1], [0.04, 0.25], [0.10, 1]]},
        "double":   {"weight": 0.35, "keys": [[0, 1], [0.05, 0.3], [0.12, 0.9], [0.20, 0.15], [0.32, 1]]},
        "brownout": {"weight": 0.15, "keys": [[0, 1], [0.3, 0.6], [0.45, 0.75], [0.6, 0.5], [0.8, 0.8],
                                              [1.0, 0.65], [1.3, 1]]},
    },
}


def save_sheet(frames, path, cols=SHEET_COLS):
    w, h = frames[0].size
    rows = math.ceil(len(frames) / cols)
    sheet = Image.new("RGBA", (w * cols, h * rows), (0, 0, 0, 0))
    for i, f in enumerate(frames):
        sheet.paste(f, ((i % cols) * w, (i // cols) * h))
    sheet.save(path)
    return {"file": path.name, "frame_w": w, "frame_h": h, "cols": cols, "rows": rows, "frames": len(frames)}


# ---------------------------------------------------------------- steam
def steam_frames(steam):
    rgba = np.asarray(steam, dtype=np.float32)
    h, w = rgba.shape[:2]
    pad = np.zeros((h, w + 2 * STEAM_PAD, 4), np.float32)
    pad[:, STEAM_PAD:STEAM_PAD + w] = rgba
    color = rgba[..., :3][rgba[..., 3] > 0].mean(axis=0)
    alpha = pad[..., 3]
    yy, xx = np.mgrid[0:h, 0:pad.shape[1]].astype(np.float32)
    height = (h - 1 - yy) / (h - 1)                       # 0 at the mug, 1 at the top
    amp = 16 * height ** 1.3
    frames = []
    for i in range(STEAM_FRAMES):
        t = i / STEAM_FRAMES
        dx = amp * np.sin(2 * np.pi * (1.1 * height - t)) \
            + 0.4 * amp * np.sin(2 * np.pi * (2.3 * height - 2 * t) + 1.3)
        a = ndi.map_coordinates(alpha, [yy, xx - dx], order=1, mode="constant")
        a *= 0.82 + 0.18 * np.sin(2 * np.pi * (1.6 * height - t))   # bands rising up
        out = np.dstack([np.broadcast_to(color, a.shape + (3,)), np.clip(a, 0, 255)])
        frames.append(Image.fromarray(out.astype(np.uint8), "RGBA"))
    return frames


# ---------------------------------------------------------------- leaves
def cut_leaves(sheet_path):
    rgb = np.asarray(Image.open(sheet_path).convert("RGB"), dtype=np.float32)
    magenta = np.minimum(rgb[..., 0], rgb[..., 2]) - rgb[..., 1]
    alpha = 1 - np.clip((magenta - 60) / 100, 0, 1)
    key = np.array([255, 0, 255], np.float32)
    a3 = np.maximum(alpha, 1e-3)[..., None]
    color = np.clip((rgb - (1 - alpha[..., None]) * key) / a3, 0, 255)   # despill
    labels, n = ndi.label(alpha > 0.5)
    leaves = []
    for sl in ndi.find_objects(labels):
        ys, xs = sl
        if (ys.stop - ys.start) * (xs.stop - xs.start) < 20000:
            continue
        y0, y1 = max(ys.start - 6, 0), ys.stop + 6
        x0, x1 = max(xs.start - 6, 0), xs.stop + 6
        a = alpha[y0:y1, x0:x1]
        leaves.append((x0, y0, Image.fromarray(np.dstack([color[y0:y1, x0:x1], a * 255]).astype(np.uint8), "RGBA")))
    leaves.sort(key=lambda t: (round(t[1] / 400), t[0]))                  # grid order
    return [im for _, _, im in leaves]


def fit(im, size):
    s = size / max(im.size)
    return im.resize((max(1, round(im.width * s)), max(1, round(im.height * s))), Image.LANCZOS)


def tumble_frames(leaf):
    """Leaf turning and flipping over: rotation + horizontal squash, back side darker."""
    leaf = fit(leaf, int(LEAF_CELL * 0.68))
    frames = []
    for i in range(LEAF_FRAMES):
        t = i / LEAF_FRAMES
        sx = math.cos(2 * math.pi * t)
        im = leaf
        if sx < 0:
            px = np.asarray(im, dtype=np.float32)
            px[..., :3] *= 0.8
            im = Image.fromarray(px.astype(np.uint8), "RGBA").transpose(Image.FLIP_LEFT_RIGHT)
        w = max(2, round(im.width * max(abs(sx), 0.12)))
        im = im.resize((w, im.height), Image.LANCZOS)
        im = im.rotate(360 * t + 15 * math.sin(4 * math.pi * t), resample=Image.BICUBIC, expand=True)
        cell = Image.new("RGBA", (LEAF_CELL, LEAF_CELL), (0, 0, 0, 0))
        cell.alpha_composite(im, ((LEAF_CELL - im.width) // 2, (LEAF_CELL - im.height) // 2))
        frames.append(cell)
    return frames


# ---------------------------------------------------------------- window mask
def window_mask(size):
    m = Image.new("L", size, 0)
    d = ImageDraw.Draw(m)
    d.polygon(WINDOW_POLY, fill=255)
    for cut in WINDOW_CUTS:
        d.polygon(cut, fill=0)
    return m


# ---------------------------------------------------------------- preview
def flicker_value(pattern, t):
    keys = FLICKER["patterns"][pattern]["keys"]
    if t >= keys[-1][0]:
        return 1.0
    for (t0, v0), (t1, v1) in zip(keys, keys[1:]):
        if t0 <= t <= t1:
            return v0 + (v1 - v0) * (t - t0) / (t1 - t0)
    return 1.0


def render_preview(d, meta, steam_fr, leaf_tumbles, mask, seconds=10, fps=24, scale=0.5):
    import imageio.v2 as imageio
    base = Image.open(d / "base.png").convert("RGBA")
    W, H = round(base.width * scale), round(base.height * scale)
    base = base.resize((W, H), Image.LANCZOS)
    glow_info = meta["layers"]["lamp_glow"]
    glow = Image.open(d / glow_info["file"]).convert("RGBA")
    glow = glow.resize((round(glow.width * scale), round(glow.height * scale)), Image.LANCZOS)
    glow_a = np.asarray(glow, dtype=np.float32)
    st = meta["layers"]["steam"]
    steam_s = [f.resize((round(f.width * scale), round(f.height * scale)), Image.LANCZOS) for f in steam_fr]
    steam_pos = (round((st["x"] - STEAM_PAD) * scale), round(st["y"] * scale))
    mask_s = np.asarray(mask.resize((W, H), Image.BILINEAR), dtype=np.float32) / 255
    leaf_px = LEAF_SIZE_PX * scale / (LEAF_CELL * 0.68)
    tumbles = [[f.resize((max(1, round(LEAF_CELL * leaf_px)),) * 2, Image.LANCZOS) for f in fr] for fr in leaf_tumbles]

    rng = random.Random(7)
    flicks = [(2.5, "blink"), (6.5, "double")]
    leaves, next_leaf = [], 0.6
    writer = imageio.get_writer(d / "preview.mp4", fps=fps, codec="libx264", quality=8, macro_block_size=8)
    for i in range(seconds * fps):
        t = i / fps
        frame = base.copy()
        k = 1.0
        for start, name in flicks:
            if t >= start:
                k = min(k, flicker_value(name, t - start))
        g = glow_a.copy()
        g[..., 3] *= k
        frame.alpha_composite(Image.fromarray(g.astype(np.uint8), "RGBA"), (round(glow_info["x"] * scale), round(glow_info["y"] * scale)))
        frame.alpha_composite(steam_s[int(t * STEAM_FPS) % STEAM_FRAMES], steam_pos)

        if t >= next_leaf:
            x0, y0, x1, y1 = LEAF_SPAWN
            leaves.append(dict(t0=t, x=rng.uniform(x0, x1), y=rng.uniform(y0, y1), kind=rng.randrange(len(tumbles)),
                               vy=rng.uniform(55, 85), drift=rng.uniform(-25, 25), amp=rng.uniform(25, 55),
                               w=rng.uniform(1.4, 2.4), ph=rng.uniform(0, 6.28), fps=rng.uniform(12, 18)))
            next_leaf = t + rng.uniform(1.5, 3.5)       # preview only; in game: rare, random
        layer = Image.new("RGBA", (W, H), (0, 0, 0, 0))
        alive = []
        for L in leaves:
            lt = t - L["t0"]
            y = L["y"] + L["vy"] * lt
            x = L["x"] + L["drift"] * lt + L["amp"] * math.sin(L["w"] * lt + L["ph"])
            if y > LEAF_FADE_Y[1]:
                continue
            alive.append(L)
            fade = min(1, lt / 0.4) * (1 - np.clip((y - LEAF_FADE_Y[0]) / (LEAF_FADE_Y[1] - LEAF_FADE_Y[0]), 0, 1))
            sprite = tumbles[L["kind"]][int(lt * L["fps"]) % LEAF_FRAMES]
            if fade < 1:
                px = np.asarray(sprite, dtype=np.float32)
                px[..., 3] *= fade
                sprite = Image.fromarray(px.astype(np.uint8), "RGBA")
            layer.alpha_composite(sprite, (round(x * scale - sprite.width / 2), round(y * scale - sprite.height / 2)))
        leaves = alive
        la = np.asarray(layer, dtype=np.float32)
        la[..., 3] *= mask_s
        frame.alpha_composite(Image.fromarray(la.astype(np.uint8), "RGBA"))
        writer.append_data(np.asarray(frame.convert("RGB")))
    writer.close()


def main(anim_dir, leaf_sheet):
    d = Path(anim_dir)
    meta = json.loads((d / "layers.json").read_text(encoding="utf-8"))
    manifest = {"image_size": meta["image_size"], "base": "base.png"}

    st = meta["layers"]["steam"]
    sfr = steam_frames(Image.open(d / st["file"]).convert("RGBA"))
    manifest["steam"] = {**save_sheet(sfr, d / "steam_sheet.png"), "fps": STEAM_FPS, "loop": True,
                         "x": st["x"] - STEAM_PAD, "y": st["y"]}

    g = meta["layers"]["lamp_glow"]
    (d / "lamp_flicker.json").write_text(json.dumps(FLICKER, indent=2), encoding="utf-8")
    manifest["lamp_glow"] = {"file": g["file"], "x": g["x"], "y": g["y"], "flicker": "lamp_flicker.json",
                             "note": "glow alpha = 1 by default; multiply by a pattern's keys when it plays"}

    (d / "leaves").mkdir(exist_ok=True)
    leaves = cut_leaves(leaf_sheet)
    tumbles, leaf_meta = [], []
    for i, leaf in enumerate(leaves):
        fit(leaf, 160).save(d / "leaves" / f"leaf_{i}.png")
        fr = tumble_frames(leaf)
        tumbles.append(fr)
        info = save_sheet(fr, d / "leaves" / f"leaf_{i}_tumble.png")
        leaf_meta.append({"sprite": f"leaves/leaf_{i}.png", "tumble": {**info, "file": f"leaves/{info['file']}"}})
    manifest["leaves"] = {"items": leaf_meta, "fps": LEAF_FPS, "spawn_rect": LEAF_SPAWN, "fade_y": LEAF_FADE_Y,
                          "size_in_image_px": LEAF_SIZE_PX, "mask": "window_mask.png"}

    mask = window_mask(tuple(meta["image_size"]))
    mask.save(d / "window_mask.png")

    (d / "anim.json").write_text(json.dumps(manifest, indent=2), encoding="utf-8")
    print("leaves cut:", len(leaves))
    render_preview(d, meta, sfr, tumbles, mask)
    print("preview written")


if __name__ == "__main__":
    main(*sys.argv[1:3])
