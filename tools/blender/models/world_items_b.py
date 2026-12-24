"""Item models, second half: food and water, camp resources, the repair kit and the belt pouches.

Writes items/food_can, food_ration, food_fresh, water_bottle, wood_bundle, scrap_pile, cloth_roll, parts_box,
gunpowder_jar, repair_kit, pouch_small, pouch_medium and pouch_large.
"""

import importlib
import math

import kz
import kz_world

importlib.reload(kz_world)
from kz_world import Model

result = {}
SMALL = (480, 360)


def food_can():
    """A tin can with a plain label and a pull tab."""
    m = Model("food_can", "items")
    m.lathe([(0.066, 0.0), (0.066, 0.014), (0.063, 0.016), (0.063, 0.154), (0.066, 0.156), (0.066, 0.17)], "tin",
            sides=10)
    m.lathe([(0.0665, 0.03), (0.0665, 0.14)], "label", sides=10)
    m.lathe([(0.0675, 0.06), (0.0675, 0.11)], "paper", sides=10)
    m.box((0.045, 0.02, 0.006), (0.015, 0.0, 0.173), "metal_dark", rot=(0.0, 0.0, 25.0))
    return m.finish(size=SMALL)


def food_ration():
    """A sealed ration pack: a flat olive pouch with crimped ends and a blank label."""
    m = Model("food_ration", "items")
    m.hexa((-0.13, -0.09, 0.13, 0.09), (-0.11, -0.072, 0.11, 0.072), 0.0, 0.05, "foil")
    for side in (-1, 1):
        m.box((0.03, 0.19, 0.012), (side * 0.14, 0.0, 0.02), "canvas_dark")
    m.box((0.13, 0.08, 0.006), (-0.02, 0.0, 0.051), "paper")
    for y in (-0.018, 0.0, 0.018):
        m.box((0.09, 0.007, 0.008), (-0.03, y, 0.052), "canvas_dark")
    m.box((0.04, 0.04, 0.008), (0.075, 0.0, 0.051), "paint_orange", rot=(0.0, 0.0, 45.0))
    return m.finish(size=SMALL)


def food_fresh():
    """A slatted crate of vegetables."""
    m = Model("food_fresh", "items")
    m.box((0.36, 0.26, 0.02), (0.0, 0.0, 0.01), "plank")
    for z in (0.05, 0.12):
        for y in (-0.125, 0.125):
            m.box((0.36, 0.014, 0.045), (0.0, y, z), "plank")
        for x in (-0.175, 0.175):
            m.box((0.014, 0.26, 0.045), (x, 0.0, z), "plank")
    for x in (-0.168, 0.168):
        for y in (-0.118, 0.118):
            m.box((0.026, 0.026, 0.15), (x, y, 0.075), "wood_dark")
    m.box((0.32, 0.22, 0.06), (0.0, 0.0, 0.05), "potato")
    m.blob(0.075, (-0.08, 0.04, 0.13), "veg_green", detail=1, jitter=0.08, seed=3)
    for x, y, seed in ((0.02, 0.07, 1), (0.09, 0.05, 2), (0.06, -0.01, 4)):
        m.blob(0.04, (x, y, 0.11), "veg_red", detail=1, seed=seed)
    for x, y, seed in ((-0.11, -0.07, 5), (-0.03, -0.075, 6), (0.13, -0.07, 7)):
        m.blob(0.042, (x, y, 0.1), "potato", scale=(1.2, 0.9, 0.8), detail=1, jitter=0.1, seed=seed)
    for y, turn in ((-0.03, 8.0), (-0.07, -6.0)):
        m.cyl(0.022, 0.14, (0.06, y, 0.125), "veg_orange", sides=6, top=0.005, rot=(0.0, 90.0, turn))
        m.box((0.03, 0.02, 0.02), (-0.02, y - 0.01 * math.copysign(1.0, turn), 0.125), "veg_green")
    return m.finish(size=SMALL)


def water_bottle():
    m = Model("water_bottle", "items")
    m.lathe([(0.04, 0.0), (0.047, 0.012), (0.047, 0.15), (0.04, 0.178), (0.02, 0.202), (0.018, 0.216)],
            "plastic_blue", sides=10)
    m.lathe([(0.0485, 0.06), (0.0485, 0.12)], "paper", sides=10)
    m.lathe([(0.0495, 0.08), (0.0495, 0.1)], "cap_blue", sides=10)
    m.cyl(0.023, 0.028, (0.0, 0.0, 0.228), "cap_blue", sides=10)
    return m.finish(size=SMALL)


def wood_bundle():
    """Five split logs tied with two cords."""
    m = Model("wood_bundle", "items")
    for x, z in ((-0.097, 0.05), (0.0, 0.05), (0.097, 0.05), (-0.049, 0.134), (0.049, 0.134)):
        m.cyl(0.052, 0.36, (x, 0.0, z), "bark", axis="Y", sides=6)
        m.cyl(0.043, 0.366, (x, 0.0, z), "wood_cut", axis="Y", sides=6)
    for y in (-0.1, 0.1):
        m.box((0.12, 0.02, 0.01), (0.0, y, 0.186), "rope")
        for side in (-1, 1):
            m.box((0.17, 0.02, 0.01), (side * 0.108, y, 0.118), "rope", rot=(0.0, side * 62.0, 0.0))
    m.blob(0.018, (0.0, -0.1, 0.195), "rope", detail=1)
    return m.finish(size=SMALL)


def scrap_pile():
    """Bent metal: plates, a pipe, an angle and a cog."""
    m = Model("scrap_pile", "items")
    m.box((0.24, 0.17, 0.012), (0.0, 0.01, 0.03), "rust", rot=(9.0, -7.0, 20.0))
    m.box((0.18, 0.11, 0.01), (0.07, -0.05, 0.075), "metal", rot=(-24.0, 12.0, -40.0))
    m.cyl(0.022, 0.32, (-0.04, 0.05, 0.075), "metal_dark", sides=6, rot=(82.0, 0.0, 62.0))
    m.box((0.16, 0.035, 0.008), (-0.09, -0.07, 0.03), "rust_dark", rot=(0.0, -18.0, -25.0))
    m.box((0.035, 0.008, 0.12), (-0.155, -0.035, 0.08), "rust_dark", rot=(14.0, -18.0, -25.0))
    m.cyl(0.055, 0.018, (0.1, 0.07, 0.07), "rust_dark", sides=8, rot=(65.0, 0.0, 30.0))
    m.cyl(0.02, 0.022, (0.1, 0.07, 0.07), "dark", sides=6, rot=(65.0, 0.0, 30.0))
    m.box((0.1, 0.07, 0.01), (-0.03, -0.11, 0.012), "metal_light", rot=(0.0, 5.0, 70.0))
    return m.finish(size=SMALL)


def cloth_roll():
    """A bolt of cloth with a length pulled off it."""
    m = Model("cloth_roll", "items")
    m.cyl(0.075, 0.3, (0.0, 0.04, 0.075), "cloth_blue", axis="X", sides=10)
    m.cyl(0.06, 0.306, (0.0, 0.04, 0.075), "canvas_dark", axis="X", sides=10)
    m.cyl(0.02, 0.32, (0.0, 0.04, 0.075), "cardboard", axis="X", sides=6)
    m.box((0.3, 0.2, 0.008), (0.0, -0.06, 0.004), "cloth_blue")
    m.box((0.3, 0.06, 0.008), (0.0, -0.18, 0.011), "cloth_blue", rot=(14.0, 0.0, 0.0))
    return m.finish(size=SMALL)


def parts_box():
    """An open tray of machine parts: two cogs, bolts and nuts."""
    m = Model("parts_box", "items")
    m.box((0.3, 0.22, 0.015), (0.0, 0.0, 0.0075), "paint_blue")
    for y in (-0.105, 0.105):
        m.box((0.3, 0.012, 0.085), (0.0, y, 0.0425), "paint_blue")
    for x in (-0.145, 0.145):
        m.box((0.012, 0.22, 0.085), (x, 0.0, 0.0425), "paint_blue")
    m.box((0.28, 0.2, 0.04), (0.0, 0.0, 0.035), "metal_dark")

    def cog(x, y, z, radius, color, lean):
        m.cyl(radius * 0.8, 0.02, (x, y, z), color, sides=8, rot=lean)
        for turn in (0.0, 45.0, 90.0, 135.0):
            m.box((radius * 2.1, radius * 0.36, 0.02), (x, y, z), color, rot=(lean[0], lean[1], lean[2] + turn))
        m.cyl(radius * 0.3, 0.024, (x, y, z), "dark", sides=6, rot=lean)

    cog(-0.07, 0.02, 0.075, 0.055, "metal_light", (14.0, 6.0, 0.0))
    cog(0.065, -0.03, 0.07, 0.04, "brass", (-10.0, 8.0, 20.0))
    for x, y, turn in ((0.07, 0.06, 20.0), (0.0, -0.07, -40.0), (-0.09, -0.065, 80.0)):
        m.cyl(0.009, 0.07, (x, y, 0.065), "metal_light", sides=6, rot=(90.0, 0.0, turn))
        angle = math.radians(turn)
        m.cyl(0.018, 0.014, (x + 0.038 * math.sin(angle), y - 0.038 * math.cos(angle), 0.065), "metal_light",
              sides=6, rot=(90.0, 0.0, turn))
    for x, y in ((0.11, 0.01), (0.02, 0.07)):
        m.cyl(0.017, 0.012, (x, y, 0.062), "rust", sides=6)
    return m.finish(size=SMALL)


def gunpowder_jar():
    """A glass jar, dark powder up to its shoulder, under a tin lid."""
    m = Model("gunpowder_jar", "items")
    m.lathe([(0.05, 0.0), (0.055, 0.008), (0.055, 0.1)], "powder", sides=10)
    m.lathe([(0.055, 0.1), (0.055, 0.135), (0.045, 0.152), (0.045, 0.158)], "jar", sides=10)
    m.lathe([(0.05, 0.158), (0.05, 0.185)], "tin", sides=10)
    m.box((0.06, 0.012, 0.05), (0.0, -0.053, 0.055), "paper")
    m.box((0.025, 0.014, 0.025), (0.0, -0.054, 0.055), "paint_orange", rot=(0.0, 45.0, 0.0))
    return m.finish(size=SMALL)


def repair_kit():
    """A flat blue case with a spanner, a screwdriver and a roll of tape on its lid."""
    m = Model("repair_kit", "items")
    m.box((0.3, 0.19, 0.075), (0.0, 0.0, 0.0375), "paint_blue")
    m.box((0.305, 0.195, 0.008), (0.0, 0.0, 0.05), "dark")
    for x in (-0.09, 0.09):
        m.box((0.04, 0.012, 0.04), (x, -0.098, 0.05), "metal_light")
    # The spanner: a shaft with a forked head.
    m.box((0.17, 0.022, 0.01), (-0.035, 0.035, 0.08), "metal_light", rot=(0.0, 0.0, 16.0))
    for dy in (-0.017, 0.017):
        m.box((0.04, 0.014, 0.01), (0.06 - dy * 0.28, 0.062 + dy, 0.08), "metal_light", rot=(0.0, 0.0, 16.0))
    m.cyl(0.015, 0.085, (-0.07, -0.045, 0.09), "paint_orange", axis="X", sides=6)
    m.cyl(0.006, 0.1, (0.022, -0.045, 0.09), "metal_light", axis="X", sides=6)
    m.cyl(0.04, 0.03, (0.105, -0.01, 0.09), "canvas_grey", sides=10)
    m.cyl(0.022, 0.032, (0.105, -0.01, 0.09), "dark", sides=8)
    return m.finish(size=SMALL)


def pouch(name, width, depth, height, flaps):
    """A belt case: a body under a darker flap that closes at the front, two loops for the belt at the back."""
    m = Model(name, "items")
    half_w, half_d = width / 2.0, depth / 2.0
    m.hexa((-half_w, -half_d, half_w, half_d), (-half_w * 0.95, -half_d * 0.88, half_w * 0.95, half_d * 0.88), 0.0,
           height, "canvas")
    m.box((width * 1.03, depth * 1.06, height * 0.07), (0.0, 0.0, height), "canvas_dark")
    m.box((width * 1.03, 0.012, height * 0.42), (0.0, -half_d - 0.004, height * 0.8), "canvas_dark")
    for index in range(flaps):
        x = (index - (flaps - 1) / 2.0) * width / flaps
        m.box((width * 0.16 / flaps + 0.012, 0.012, height * 0.4), (x, -half_d - 0.012, height * 0.62), "strap")
        m.box((width * 0.16 / flaps + 0.022, 0.016, 0.026), (x, -half_d - 0.016, height * 0.45), "metal_dark")
    for side in (-1, 1):
        m.box((width * 0.16, 0.012, height * 0.75), (side * width * 0.24, half_d + 0.004, height * 0.55), "strap")
    if flaps > 1:
        for side in (-1, 1):
            m.box((0.012, depth * 0.7, height * 0.5), (side * (half_w + 0.004), 0.0, height * 0.3), "canvas_dark")
    return m.finish(size=SMALL)


def pouch_small():
    return pouch("pouch_small", 0.11, 0.06, 0.14, 1)


def pouch_medium():
    return pouch("pouch_medium", 0.2, 0.09, 0.19, 1)


def pouch_large():
    return pouch("pouch_large", 0.3, 0.12, 0.24, 2)


builds = (food_can, food_ration, food_fresh, water_bottle, wood_bundle, scrap_pile, cloth_roll, parts_box,
          gunpowder_jar, repair_kit, pouch_small, pouch_medium, pouch_large)
for build in builds:
    result[build.__name__] = build()
kz_world.sheet([build.__name__ for build in builds], "sheet_items_b", 4)
result["suffixed"] = [name for entry in result.values() for name in entry["nodes"] if "." in name]
