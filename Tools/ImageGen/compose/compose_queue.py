"""Mock-up of the counter scene: a queue of customers behind the barista counter of a level, items on the counter.

usage: compose_queue.py sliced_dir out_dir [cafe ...]
Layers, back to front: level hall (no counter) -> customers (farthest first) -> counter -> items (ITEMS).

One counter for every cafe: cut from the original hall image that still has it, by a hand-traced outline
of its top edge, and tinted toward the room's overall light (a temporary counter: the real counter layer is
still to be drawn). Items use the same SCALE as the customers and the counter's tint.

Scale: every sprite gets the same factor SCALE (sizes from the sheet are kept as drawn); the only change
is perspective. A customer at depth factor s (1 = at the counter, smaller = deeper in the room) is shrunk
by s and moved toward the horizon: y = H + (y_front - H) * s, where y_front is the waist line at the counter.
Customers are waist-up sprites; the counter hides the cut.
"""
import sys, pathlib
import numpy as np
from PIL import Image, ImageDraw, ImageFilter

GF = "Tools/ImageGen/out/game_field/v2_pro/"
LEVELS = "Assets/Content/Textures/Sprites/Levels/"
ITEMS_DIR = "Assets/Content/Textures/Sprites/Items/"

COUNTER = GF + "game_field_v2_hall_20261205_221233_1.jpg"
COUNTER_OUTLINE = [(0, 1200), (975, 1012), (2752, 1012)]
LIGHT_REF = LEVELS + "Level01_FirstCup.jpg"  # the room the counter was drawn in

SCALE = 0.55      # sprite px -> scene px at the counter, the same for every customer
WAIST_Y = 1140    # waist line (sprite bottom) of a customer standing at the counter

# items on the counter: (sprite under ITEMS_DIR, center x, bottom y on screen[, mirrored]), drawn in this order.
# Parts sit on machine landmarks (sprite fractions of CoffeeMachine_Body: lever bracket 0.50/0.22, spout y 0.58,
# steam valve knob 0.95/0.35, free panel for the gauge 0.21/0.36); the machine stands at x 640, bottom 1300.
# Grinder landmarks (Grinder_Body): hopper collar top 0.50/0.03, dial boss 0.50/0.23, button socket 0.78/0.22;
# the grinder stands on the left wing at x 190, bottom 1420.
ITEMS = [
    ("Grinder/Grinder_Hopper_Full.png", 190, 1004),
    ("Grinder/Grinder_Body.png", 190, 1420),
    ("Grinder/Grinder_Dial.png", 190, 1124),
    ("Grinder/Grinder_Button_Up.png", 257, 1097),
    ("Machine/SteamWand.png", 951, 1073, True),
    ("Machine/CoffeeMachine_Body.png", 640, 1300),
    ("Machine/Machine_Lever.png", 690, 764),
    ("Machine/Gauge_Dial.png", 495, 904),
    ("Machine/Gauge_Needle.png", 495, 853),
    ("Machine/Stream_Good.png", 640, 1143),           # from the spouts, behind the handle
    ("Grinder/Portafilter_Locked.png", 640, 1196),
    ("Machine/Steam_Puff_2.png", 1040, 1095),
    ("Machine/Pitcher_Milk.png", 1040, 1300),
    ("Machine/Thermometer_Dial.png", 1095, 1200),
    ("Machine/Thermometer_Needle.png", 1095, 1120),
    ("Machine/KnockBox.png", 440, 1505),
    ("Grinder/TampingMat.png", 700, 1520),
    ("Grinder/Portafilter_Tamped.png", 720, 1480),
    ("Grinder/Tamper.png", 900, 1500),
    # coffee on the back edge of the counter, one per tier (until the shelf is drawn)
    ("Coffee/Jar_Light_Regular.png", 1230, 1075),
    ("Coffee/Jar_Medium_Specialty.png", 1380, 1075),
    ("Coffee/Origin_2.png", 1380, 1010),
    ("Coffee/Jar_Dark_Premium.png", 1530, 1075),
    ("Coffee/FreshnessTag.png", 1610, 1075),
    # milk and the served drinks, right of the steam wand
    ("Serve/Milk_Oat.png", 1190, 1310),
    ("Serve/Cup_Cappuccino_Full.png", 1360, 1300),
    ("Serve/Glass_Latte_Full.png", 1490, 1305),
    ("Serve/Cup_Espresso_Full.png", 1600, 1300),
    ("Serve/Compliment_Cookie.png", 1690, 1300),
]

CAFES = {
    # horizon: eye-level line read from the room's vanishing lines
    # queue: (customer number, center x on screen, depth factor s) — first in line first
    "01_FirstCup": dict(
        back=LEVELS + "Level01_FirstCup.jpg", horizon=540,
        queue=[(1, 1200, 1.00), (5, 1500, 0.93), (7, 1770, 0.87), (9, 2010, 0.83), (15, 2260, 0.77)],
    ),
    "02_TurquoisePharmacy": dict(
        back=LEVELS + "Level02_TurquoisePharmacy.jpg", horizon=550,
        queue=[(3, 1180, 1.00), (6, 1480, 0.92), (8, 1750, 0.88), (11, 2000, 0.81), (13, 2240, 0.78)],
    ),
    "03_BlueRecord": dict(
        back=LEVELS + "Level03_BlueRecord.jpg", horizon=560,
        queue=[(2, 1120, 1.00), (4, 1430, 0.93), (10, 1700, 0.86), (12, 1960, 0.83), (14, 2230, 0.77)],
    ),
    "04_Orangery": dict(
        back=LEVELS + "Level04_Orangery.jpg", horizon=560,
        queue=[(16, 1260, 1.00), (1, 1560, 0.91), (9, 1810, 0.87), (6, 2060, 0.80), (7, 2290, 0.76)],
    ),
}


def light_gain(back, strength):
    """Per-channel gain that moves something drawn in LIGHT_REF's light into this room's light."""
    ref = np.asarray(Image.open(LIGHT_REF).convert("RGB"), np.float32).reshape(-1, 3).mean(0)
    cur = np.asarray(back.convert("RGB"), np.float32).reshape(-1, 3).mean(0)
    return (cur / ref) ** strength


def tint(img, gain):
    a = np.asarray(img, np.float32).copy()
    a[..., :3] = np.clip(a[..., :3] * gain, 0, 255)
    return Image.fromarray(a.astype(np.uint8), "RGBA")


def counter_layer(size):
    img = Image.open(COUNTER).convert("RGBA").resize(size)
    w, h = size
    mask = Image.new("L", size, 0)
    ImageDraw.Draw(mask).polygon(COUNTER_OUTLINE + [(w, h), (0, h)], fill=255)
    img.putalpha(mask.filter(ImageFilter.GaussianBlur(1.2)))
    return img, np.asarray(mask) > 127


def placement(sliced, n, cx, s, horizon):
    """Where customer n stands at depth s: (sprite path, scaled size, top-left, waist y). Same SCALE for all."""
    path = next(pathlib.Path(sliced).glob(f"Customer{n:02d}*.png"))
    w, h = Image.open(path).size
    size = (round(w * SCALE * s), round(h * SCALE * s))
    bottom = round(horizon + (WAIST_Y - horizon) * s)
    return path, size, (cx - size[0] // 2, bottom - size[1]), bottom


def main():
    sliced, out = pathlib.Path(sys.argv[1]), pathlib.Path(sys.argv[2])
    names = sys.argv[3:] or list(CAFES)
    out.mkdir(parents=True, exist_ok=True)
    for name in names:
        cfg = CAFES[name]
        scene = Image.open(cfg["back"]).convert("RGBA")
        counter, covered = counter_layer(scene.size)
        counter = tint(counter, light_gain(scene, 0.8))
        people_gain = light_gain(scene, 0.5)
        horizon = cfg["horizon"]
        hidden = np.zeros(scene.size[::-1], bool)  # opaque pixels of people already drawn in front
        layers = []
        for n, cx, s in sorted(cfg["queue"], key=lambda q: -q[2]):  # nearest first, to know who hides whom
            path, size, (x0, y0), bottom = placement(sliced, n, cx, s, horizon)
            sprite = tint(Image.open(path).resize(size, Image.LANCZOS), people_gain)
            # the waist cut (bottom row) is hidden by the counter or by people standing in front
            row = np.asarray(sprite)[-1, :, 3] > 128
            xs = np.clip(np.arange(sprite.width)[row] + x0, 0, scene.width - 1)
            y = min(bottom - 1, scene.height - 1)
            visible = int((~covered[y, xs] & ~hidden[y, xs]).sum())
            print(f"{name} customer {n:02d}: s {s:.2f}, x {x0}..{x0 + sprite.width}, waist y {bottom}, visible cut px {visible}")
            alpha = np.asarray(sprite)[..., 3] > 128
            ys_, xs_ = np.nonzero(alpha)
            ok = (xs_ + x0 >= 0) & (xs_ + x0 < scene.width) & (ys_ + y0 >= 0)
            hidden[ys_[ok] + y0, xs_[ok] + x0] = True
            layers.append((sprite, (x0, y0)))
        for sprite, pos in reversed(layers):  # draw farthest first
            scene.alpha_composite(sprite, pos)
        scene.alpha_composite(counter)
        gain = light_gain(scene, 0.8)
        for path, cx, bottom, *mirrored in ITEMS:
            item = Image.open(ITEMS_DIR + path).convert("RGBA")
            if mirrored and mirrored[0]:
                item = item.transpose(Image.FLIP_LEFT_RIGHT)
            item = tint(item.resize((round(item.width * SCALE), round(item.height * SCALE)), Image.LANCZOS), gain)
            scene.alpha_composite(item, (cx - item.width // 2, bottom - item.height))
        scene.convert("RGB").save(out / f"queue_{name}.jpg", quality=92)


if __name__ == "__main__":
    main()
