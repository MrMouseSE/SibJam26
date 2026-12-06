"""Every item on its place on the counter (Items/Large/Counter.png), at the item scale: the reference layout.

usage: compose_counter.py [out.jpg]   (default Tools/ImageGen/out/items/scene/counter_check.jpg, 30% size)
The counter is drawn alone with a place for each station; the landmarks below are read from it, in counter sprite px
(origin top left). put(name, x, y) puts a sprite by its bottom center unless px / py say otherwise (fractions, py from
the bottom). Machine and grinder parts keep their offsets from compose_queue.py divided by its SCALE 0.55. The order
rail is a sliced sprite (border 190 px): its middle stretches between the two brass posts.
"""
import sys
from PIL import Image, ImageOps
I = "Assets/Content/Textures/Sprites/Items/"
c = Image.open(I + "Large/Counter.png").convert("RGBA")
can = Image.new("RGBA", c.size, (95, 92, 88, 255))
can.alpha_composite(c)


def put(name, x, y, px=0.5, py=0.0, mirror=False):
    im = Image.open(I + name + ".png").convert("RGBA")
    if mirror:
        im = ImageOps.mirror(im)
    can.alpha_composite(im, (round(x - im.width * px), round(y - im.height * (1 - py))))


def rail(x0, x1, y, border=190):
    im = Image.open(I + "Large/OrderRail.png").convert("RGBA")
    w = x1 - x0
    mid = im.crop((border, 0, im.width - border, im.height)).resize((w - 2 * border, im.height))
    out = Image.new("RGBA", (w, im.height))
    out.paste(im.crop((0, 0, border, im.height)), (0, 0))
    out.paste(mid, (border, 0))
    out.paste(im.crop((im.width - border, 0, im.width, im.height)), (w - border, 0))
    can.alpha_composite(out, (x0, y - im.height // 2))


# cubbies under the back ledge: floor y 975, inner height ~385, ten centers
for name, x in [("Extras/Shaker_Cinnamon", 767), ("Extras/Shaker_Cocoa", 1257), ("Extras/Shaker_Nutmeg", 1750),
                ("Extras/SugarBowl", 2240), ("Extras/Honey_Jar", 2707), ("Extras/Prep_Ground_Fresh", 3167),
                ("Coffee/Jar_Light_Regular", 3627), ("Coffee/Jar_Medium_Specialty", 4093),
                ("Coffee/Jar_Dark_Premium", 4573), ("Paper/CashBox", 5050)]:
    put(name, x, 975)
rail(600, 5250, 130)                      # brass posts at x 745 and 5100
put("Paper/Ticket_Clip", 2000, 175, py=1.0)
put("Paper/Ticket_Blank", 2000, 260, py=1.0)
# grinder plate center x 565, knock box hole x 1100 (both y ~1300); grinder on its plate (parts: center x, bottom y, offsets from compose_queue.py / 0.55)
gx, gb = 565, 1345
put("Grinder/Grinder_Hopper_Full", gx, gb - 756)
put("Grinder/Grinder_Body", gx, gb)
put("Grinder/Grinder_Dial", gx, gb - 538)
put("Grinder/Grinder_Button_Up", gx + 122, gb - 587)
put("Machine/KnockBox", 1100, 1385)
# machine behind the drain grate (grate x 1310..3020, y ~1470)
mx, mb = 2160, 1475
put("Machine/SteamWand", mx + 565, mb - 413, mirror=True)
put("Machine/CoffeeMachine_Body", mx, mb)
put("Machine/Machine_Lever", mx + 91, mb - 975)
put("Machine/Gauge_Dial", mx - 264, mb - 720)
put("Machine/Gauge_Needle", mx - 264, mb - 813)
put("Grinder/Portafilter_Locked", mx, mb - 189)
# tamping recess x 3110..3980 y 1250..1650; pitcher rinser x 4210 y 1300; serving area x 4420..5620 y 1050..1500
put("Grinder/TampingMat", 3540, 1590)
put("Grinder/Portafilter_Tamped", 3560, 1545)
put("Grinder/Tamper", 3880, 1580)
put("Machine/Pitcher_Milk", 4210, 1345)
put("Serve/Cup_Cappuccino_Full", 4720, 1360)
put("Serve/Glass_Latte_Full", 5020, 1340)
put("Serve/Cup_Espresso_Full", 5330, 1360)
# fridge in its bay: x 1330..2620, floor y 3100; the closed body is the left 61% of its shared box
put("Large/Fridge_Closed", 1456 + 1703 / 2, 3100)
out = sys.argv[1] if len(sys.argv) > 1 else "Tools/ImageGen/out/items/scene/counter_check.jpg"
can.convert("RGB").resize((c.width * 3 // 10, c.height * 3 // 10)).save(out)
print(out)
