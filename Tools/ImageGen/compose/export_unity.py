"""Export the menu backdrop animation assets into the Unity project as single PNGs.

Sheets from build_anim.py are cut into separate frames (one Sprite per file,
no sprite slicing needed). Also writes backdrop_layout.json next to them with
the layer rectangles in image pixels, read by the editor setup script.

Usage: export_unity.py anim_dir unity_target_dir
"""
import json
import shutil
import sys
from pathlib import Path

from PIL import Image


def cut(sheet_path, info, out_dir, prefix):
    sheet = Image.open(sheet_path)
    w, h = info["frame_w"], info["frame_h"]
    for i in range(info["frames"]):
        x, y = (i % info["cols"]) * w, (i // info["cols"]) * h
        sheet.crop((x, y, x + w, y + h)).save(out_dir / f"{prefix}_{i:02d}.png")


def main(anim_dir, target):
    src, dst = Path(anim_dir), Path(target)
    anim = json.loads((src / "anim.json").read_text(encoding="utf-8"))
    layers = json.loads((src / "layers.json").read_text(encoding="utf-8"))["layers"]
    flicker = json.loads((src / "lamp_flicker.json").read_text(encoding="utf-8"))
    (dst / "Steam").mkdir(parents=True, exist_ok=True)
    (dst / "Leaves").mkdir(parents=True, exist_ok=True)

    shutil.copyfile(src / "base.png", dst / "MenuBackdropBase.png")
    shutil.copyfile(src / "lamp_glow.png", dst / "MenuLampGlow.png")
    st = anim["steam"]
    cut(src / st["file"], st, dst / "Steam", "MenuSteam")
    for n, leaf in enumerate(anim["leaves"]["items"]):
        cut(src / leaf["tumble"]["file"], leaf["tumble"], dst / "Leaves", f"MenuLeaf{n}")

    layout = {
        "image_size": anim["image_size"],
        "lamp_glow": {k: layers["lamp_glow"][k] for k in ("x", "y", "w", "h")},
        "steam": {"x": st["x"], "y": st["y"], "w": st["frame_w"], "h": st["frame_h"],
                  "frames": st["frames"], "fps": st["fps"]},
        "leaves": {"count": len(anim["leaves"]["items"]), "frames": anim["leaves"]["items"][0]["tumble"]["frames"],
                   "cell_px": anim["leaves"]["items"][0]["tumble"]["frame_w"], "fps": anim["leaves"]["fps"],
                   "size_in_image_px": anim["leaves"]["size_in_image_px"],
                   "spawn_rect": anim["leaves"]["spawn_rect"], "fade_y": anim["leaves"]["fade_y"]},
        "flicker": flicker,
    }
    (dst / "backdrop_layout.json").write_text(json.dumps(layout, indent=2), encoding="utf-8")
    print("exported to", dst)


if __name__ == "__main__":
    main(*sys.argv[1:3])
