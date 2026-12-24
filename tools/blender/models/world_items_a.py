"""Item models, first half: ammunition and medical supplies. Chunky, so each reads in an inventory cell.

Writes items/ammo_rifle, ammo_pistol, ammo_box, bandage, tourniquet, splint, medkit_small, medkit_large,
surgical_kit and painkillers.
"""

import importlib
import math

import kz
import kz_world

importlib.reload(kz_world)
from kz_world import Model

result = {}
SMALL = (480, 360)


def plus_mark(m, x, y, z, size, facing="top"):
    """The medical mark of this game: a plain teal plus on a white square."""
    if facing == "front":
        m.box((size, 0.008, size), (x, y, z), "med_white")
        m.box((size * 0.7, 0.014, size * 0.24), (x, y - 0.002, z), "med_mark")
        m.box((size * 0.24, 0.014, size * 0.7), (x, y - 0.002, z), "med_mark")
    else:
        m.box((size, size, 0.008), (x, y, z), "med_white")
        m.box((size * 0.7, size * 0.24, 0.014), (x, y, z + 0.002), "med_mark")
        m.box((size * 0.24, size * 0.7, 0.014), (x, y, z + 0.002), "med_mark")


def cartridge(m, at, rot, pistol=False, scale=1.5):
    """One round: a brass case and its bullet, standing on `at` before it is turned."""
    if pistol:
        case = [(0.02, 0.0), (0.02, 0.05)]
        bullet = [(0.0185, 0.05), (0.016, 0.066), (0.008, 0.078)]
    else:
        case = [(0.02, 0.0), (0.02, 0.085), (0.0135, 0.1), (0.0135, 0.112)]
        bullet = [(0.0125, 0.112), (0.011, 0.13), (0.004, 0.155)]
    for profile, color in ((case, "brass"), (bullet, "lead" if pistol else "copper")):
        m.lathe([(radius * scale, height * scale) for radius, height in profile], color, sides=8, at=at, rot=rot)


def ammo_rifle():
    m = Model("ammo_rifle", "items")
    cartridge(m, (-0.03, 0.12, 0.03), (90.0, 0.0, 10.0))
    cartridge(m, (0.05, 0.11, 0.03), (90.0, 0.0, -6.0))
    cartridge(m, (0.14, 0.08, 0.03), (90.0, 0.0, -24.0))
    cartridge(m, (-0.12, 0.02, 0.0), (0.0, 0.0, 0.0))
    return m.finish(size=SMALL)


def ammo_pistol():
    m = Model("ammo_pistol", "items")
    cartridge(m, (-0.09, 0.04, 0.0), (0.0, 0.0, 0.0), pistol=True, scale=1.6)
    cartridge(m, (-0.015, 0.07, 0.0), (0.0, 0.0, 20.0), pistol=True, scale=1.6)
    cartridge(m, (0.1, 0.07, 0.032), (90.0, 0.0, -20.0), pistol=True, scale=1.6)
    cartridge(m, (-0.07, -0.05, 0.032), (90.0, 0.0, 78.0), pistol=True, scale=1.6)
    return m.finish(size=SMALL)


def ammo_box():
    """A cardboard box of rounds, its flap open on two rows of case heads."""
    m = Model("ammo_box", "items")
    m.box((0.24, 0.15, 0.1), (0.0, 0.0, 0.05), "cardboard")
    m.box((0.245, 0.155, 0.03), (0.0, 0.0, 0.035), "paint_green")
    m.box((0.12, 0.01, 0.045), (0.0, -0.076, 0.065), "paper")
    m.box((0.22, 0.13, 0.006), (0.0, 0.0, 0.1), "dark")
    for row in (-0.03, 0.03):
        for index in range(6):
            m.cyl(0.014, 0.012, (-0.085 + 0.034 * index, row, 0.105), "brass", sides=6)
    m.box((0.24, 0.15, 0.008), (0.0, 0.1, 0.165), "cardboard_dark", rot=(-112.0, 0.0, 0.0))
    return m.finish(size=SMALL)


def bandage():
    """A roll of gauze with its end pulled out."""
    m = Model("bandage", "items")
    m.cyl(0.075, 0.14, (0.0, 0.03, 0.075), "cloth_white", axis="X", sides=10)
    m.cyl(0.058, 0.146, (0.0, 0.03, 0.075), "paper", axis="X", sides=10)
    m.cyl(0.022, 0.15, (0.0, 0.03, 0.075), "cardboard_dark", axis="X", sides=6)
    m.box((0.14, 0.2, 0.008), (0.0, -0.08, 0.004), "cloth_white")
    m.box((0.14, 0.07, 0.008), (0.0, -0.2, 0.012), "cloth_white", rot=(14.0, 0.0, 0.0))
    return m.finish(size=SMALL)


def tourniquet():
    """A strap closed into a loop, with the rod that tightens it and a buckle."""
    m = Model("tourniquet", "items")
    count, wide, deep = 10, 0.13, 0.095
    points = [(wide * math.cos(2.0 * math.pi * index / count), deep * math.sin(2.0 * math.pi * index / count))
              for index in range(count)]
    for index, (x, y) in enumerate(points):
        next_x, next_y = points[(index + 1) % count]
        length = math.hypot(next_x - x, next_y - y)
        m.box((length * 1.12, 0.014, 0.05), ((x + next_x) / 2.0, (y + next_y) / 2.0, 0.025), "strap",
              rot=(0.0, 0.0, math.degrees(math.atan2(next_y - y, next_x - x))))
    m.box((0.11, 0.03, 0.06), (0.0, -0.098, 0.03), "plastic_black")
    m.cyl(0.013, 0.15, (0.0, -0.118, 0.04), "paint_orange", axis="X", sides=6)
    m.box((0.05, 0.03, 0.065), (0.085, -0.075, 0.032), "metal_light", rot=(0.0, 0.0, 38.0))
    m.box((0.12, 0.012, 0.045), (0.17, -0.04, 0.024), "strap", rot=(0.0, 0.0, 30.0))
    return m.finish(size=SMALL)


def splint():
    """A padded strip bent up at both ends, two straps around it."""
    m = Model("splint", "items")
    m.box((0.2, 0.1, 0.02), (0.0, 0.0, 0.012), "plastic_orange")
    for side in (-1, 1):
        m.box((0.11, 0.1, 0.02), (side * 0.15, 0.0, 0.03), "plastic_orange", rot=(0.0, -side * 20.0, 0.0))
        m.box((0.035, 0.106, 0.028), (side * 0.065, 0.0, 0.013), "cloth_white")
    m.box((0.18, 0.06, 0.006), (0.0, 0.0, 0.024), "cap_blue")
    return m.finish(size=SMALL)


def medkit_small():
    """A soft orange pouch with the plus mark on its lid."""
    m = Model("medkit_small", "items")
    m.hexa((-0.12, -0.085, 0.12, 0.085), (-0.108, -0.073, 0.108, 0.073), 0.0, 0.09, "med_case")
    m.box((0.236, 0.166, 0.01), (0.0, 0.0, 0.055), "dark")
    m.box((0.03, 0.012, 0.03), (0.07, -0.088, 0.05), "metal_light")
    plus_mark(m, 0.0, 0.0, 0.091, 0.1)
    return m.finish(size=SMALL)


def medkit_large():
    """A white hard case with teal latches, a handle at the front and the plus mark on its lid."""
    m = Model("medkit_large", "items")
    m.box((0.36, 0.24, 0.09), (0.0, 0.0, 0.045), "med_white")
    m.box((0.36, 0.24, 0.05), (0.0, 0.0, 0.12), "med_white")
    m.box((0.365, 0.245, 0.008), (0.0, 0.0, 0.093), "dark")
    for x in (-0.12, 0.12):
        m.box((0.045, 0.014, 0.05), (x, -0.124, 0.095), "med_mark")
    m.box((0.13, 0.03, 0.022), (0.0, -0.137, 0.06), "plastic_black")
    for x in (-0.167, 0.167):
        for y in (-0.107, 0.107):
            m.box((0.03, 0.03, 0.15), (x, y, 0.075), "med_mark")
    plus_mark(m, 0.0, 0.0, 0.146, 0.14)
    return m.finish(size=SMALL)


def surgical_kit():
    """A cloth roll opened flat: instruments in a row of pockets, the rest still rolled."""
    m = Model("surgical_kit", "items")
    m.box((0.34, 0.22, 0.008), (-0.02, 0.0, 0.004), "cloth_blue")
    tools = ((-0.15, 0.17, 0.014), (-0.1, 0.15, 0.01), (-0.05, 0.18, 0.012), (0.0, 0.14, 0.02), (0.05, 0.16, 0.01))
    for x, length, width in tools:
        m.box((width, length, 0.008), (x, -0.09 + length / 2.0, 0.012), "metal_light")
    m.box((0.035, 0.03, 0.008), (0.0, 0.065, 0.012), "metal_light")
    m.box((0.3, 0.075, 0.012), (-0.04, -0.065, 0.014), "canvas_dark")
    m.cyl(0.03, 0.22, (0.16, 0.0, 0.03), "cloth_blue", axis="Y", sides=8)
    m.cyl(0.032, 0.02, (0.16, 0.0, 0.03), "strap", axis="Y", sides=8)
    return m.finish(size=SMALL)


def painkillers():
    """An amber pill bottle with a white cap and a blank label, two pills beside it."""
    m = Model("painkillers", "items")
    m.lathe([(0.046, 0.0), (0.05, 0.008), (0.05, 0.105), (0.04, 0.122), (0.03, 0.128)], "plastic_orange", sides=10)
    m.lathe([(0.0525, 0.03), (0.0525, 0.086)], "paper", sides=10)
    m.cyl(0.038, 0.036, (0.0, 0.0, 0.144), "plastic_white", sides=10)
    m.box((0.036, 0.015, 0.014), (0.085, -0.03, 0.007), "plastic_white", rot=(0.0, 0.0, 30.0))
    m.box((0.036, 0.015, 0.014), (0.07, -0.075, 0.007), "plastic_white", rot=(0.0, 0.0, -50.0))
    return m.finish(size=SMALL)


builds = (ammo_rifle, ammo_pistol, ammo_box, bandage, tourniquet, splint, medkit_small, medkit_large, surgical_kit,
          painkillers)
for build in builds:
    result[build.__name__] = build()
kz_world.sheet([build.__name__ for build in builds], "sheet_items_a", 4)
result["suffixed"] = [name for entry in result.values() for name in entry["nodes"] if "." in name]
