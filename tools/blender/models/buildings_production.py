"""Production: lumber_camp_1..3 (4 x 4 m, door side at -Y) and water_collector_1..3 (2 x 2 m)."""

import importlib
import math

import kz_buildings

importlib.reload(kz_buildings)
from kz_buildings import build_sheet

result = {}


def chopping_block(m, at, axe=True):
    """A stump to split wood on, with the axe left in it and a few split pieces beside it."""
    x, y, z = at
    m.cyl(0.3, 0.45, (x, y, z + 0.225), "bark", sides=8)
    m.cyl(0.28, 0.02, (x, y, z + 0.455), "wood_cut", sides=8)
    if axe:
        m.beam((x + 0.02, y, z + 0.5), (x + 0.42, y - 0.05, z + 1.05), 0.04, "wood_light")
        m.box((0.2, 0.04, 0.13), (x - 0.02, y, z + 0.52), "iron", rot=(0.0, 35.0, 0.0))
    for dx, dy, turn in ((0.5, -0.35, 20.0), (-0.45, -0.3, -50.0), (0.55, 0.3, 80.0)):
        m.box((0.4, 0.12, 0.1), (x + dx, y + dy, z + 0.05), "wood_cut", rot=(0.0, 0.0, turn))


def sawbuck(m, at, length=1.2):
    """Two crossed trestles with a log lying in them, along X."""
    x, y, z = at
    for dx in (-length / 2.0 + 0.15, length / 2.0 - 0.15):
        m.beam((x + dx, y - 0.32, z), (x + dx, y + 0.22, z + 0.85), 0.06, "wood")
        m.beam((x + dx, y + 0.32, z), (x + dx, y - 0.22, z + 0.85), 0.06, "wood")
    m.beam((x - length / 2.0 + 0.15, y, z + 0.3), (x + length / 2.0 - 0.15, y, z + 0.3), 0.05, "wood")
    m.log((x - length / 2.0 - 0.15, y, z + 0.68), (x + length / 2.0 + 0.15, y, z + 0.68), 0.12)


def lumber_camp_1(m):
    # A lean-to of poles and rough boards over the wood pile.
    for x in (-1.5, 1.5):
        m.pole((x, 0.35, 0.0), (x, 0.35, 2.0), 0.06, "bark")
        m.pole((x, 1.65, 0.0), (x, 1.65, 1.25), 0.06, "bark")
        m.pole((x, 0.2, 2.02), (x, 1.75, 1.14), 0.05, "bark")
    m.pole((-1.7, 0.35, 1.95), (1.7, 0.35, 1.95), 0.05, "bark")
    m.pole((-1.7, 1.65, 1.2), (1.7, 1.65, 1.2), 0.05, "bark")
    count = 9
    for index in range(count):
        x0 = -1.72 + index * 3.44 / count
        m.slab([(x0 + 0.02, 0.1, 2.14), (x0 + 3.44 / count - 0.02, 0.1, 2.14),
                (x0 + 3.44 / count - 0.02, 1.78, 1.2), (x0 + 0.02, 1.78, 1.2)], 0.04,
               m.rng.choice(["wood_grey", "wood", "wood_dark"]))
    m.log_pile((0.0, 1.05, 0.0), length=2.4, radius=0.15, base=3)
    chopping_block(m, (-0.8, -0.9, 0.0))
    # Felled logs waiting in front.
    m.log((0.3, -1.5, 0.15), (1.7, -1.1, 0.15), 0.15)
    m.log((0.5, -0.75, 0.15), (1.75, -0.45, 0.15), 0.15)
    m.log((0.55, -1.1, 0.41), (1.7, -0.8, 0.41), 0.13)


def lumber_camp_2(m):
    woods = ["wood", "wood", "wood_grey", "wood_light"]
    # A three-sided tool shed at the back, open to the front.
    x0, x1, y0, y1 = m.room(3.3, 1.7, 2.25, woods, "planks", centre=(0.0, 0.85), sides="BLR", back_height=1.9)
    m.posts([(x0, y0), (x1, y0), (0.0, y0)], 2.28, 0.13, "wood_dark")
    m.posts([(x0, y1), (x1, y1)], 1.92, 0.13, "wood_dark")
    m.box((3.45, 0.13, 0.13), (0.0, y0, 2.25), "wood_dark")
    for x in (x0, x1):
        m.hull([(x - 0.04, y0, 1.88), (x + 0.04, y0, 1.88), (x - 0.04, y0, 2.25), (x + 0.04, y0, 2.25),
                (x - 0.04, y1, 1.88), (x + 0.04, y1, 1.88)], "wood_grey")
    m.shed_roof(-1.78, 1.78, -0.25, 1.78, 2.42, 1.93, "rust")
    m.patches(-1.6, 1.6, -0.1, 1.6, 2.4, 1.95, ["sheet", "rust_dark"], count=3)
    m.block((x0, y0, 0.0), (x1, y1, 0.04), "soil_dark")
    # Tools on the back wall, and stacked wood inside.
    m.box((0.9, 0.02, 0.16), (-0.8, y1 - 0.07, 1.4), "steel")
    m.box((0.18, 0.05, 0.14), (-1.3, y1 - 0.08, 1.4), "wood_light")
    m.beam((0.1, y1 - 0.09, 0.9), (0.25, y1 - 0.09, 1.7), 0.04, "wood_light")
    m.box((0.2, 0.04, 0.13), (0.27, y1 - 0.09, 1.66), "iron")
    m.log_pile((0.75, 1.0, 0.04), length=1.3, radius=0.13, base=4, along="Y")
    m.log_pile((-0.95, 1.0, 0.04), length=1.3, radius=0.11, base=3, along="Y")
    # Outside: the sawbuck, the chopping block and logs to be cut.
    sawbuck(m, (0.85, -0.75, 0.0))
    chopping_block(m, (-0.95, -0.85, 0.0))
    m.log((-1.7, -1.6, 0.14), (0.2, -1.62, 0.14), 0.14)


def lumber_camp_3(m):
    # The sawmill: a roof on heavy posts over the saw bench, boarded at the back.
    x0, x1, y0, y1, eave = -1.6, 1.6, -0.55, 1.6, 2.4
    m.block((x0, y0, 0.0), (x1, y1, 0.06), "wood_dark")
    m.posts([(x0, y0), (x1, y0), (x0, y1), (x1, y1), (0.0, y1)], eave, 0.16, "wood_dark")
    m.wall((x1, y1), (x0, y1), 0.05, eave, ["wood", "wood_grey", "wood_light"], "boards", step=0.26, thick=0.07)
    m.wall((x0, y1), (x0, 0.5), 0.05, eave, ["wood", "wood_grey"], "boards", step=0.26, thick=0.07)
    for y in (y0, y1):
        m.box((x1 - x0 + 0.16, 0.14, 0.14), (0.0, y, eave), "wood_dark")
    m.gable_roof(x1 - x0, y1 - y0, 0.8, eave + 0.05, "sheet_dark", gable=None, overhang=0.17, ridge="X",
                 centre=(0.0, (y0 + y1) / 2.0))
    for x in (x0, x1):
        m.beam((x, y0, eave + 0.05), (x, (y0 + y1) / 2.0, eave + 0.85), 0.1, "wood_dark")
        m.beam((x, y1, eave + 0.05), (x, (y0 + y1) / 2.0, eave + 0.85), 0.1, "wood_dark")
    m.slab([(0.3, 0.55, 3.22), (1.2, 0.55, 3.22), (1.2, 1.25, 2.83), (0.3, 1.25, 2.83)], 0.03, "rust")
    # The bench with its blade, a log on the carriage and the engine that drives it.
    m.box((2.6, 0.7, 0.1), (0.0, 0.45, 0.8), "wood_light")
    for x in (-1.15, 0.0, 1.15):
        for y in (0.17, 0.73):
            m.box((0.1, 0.1, 0.75), (x, y, 0.4), "wood_dark")
    m.cyl(0.42, 0.025, (0.25, 0.45, 0.9), "steel", axis="Y", sides=12)
    m.cyl(0.08, 0.06, (0.25, 0.45, 0.9), "iron", axis="Y", sides=6)
    m.log((-1.25, 0.3, 0.99), (-0.2, 0.3, 0.99), 0.14)
    m.box((0.7, 0.5, 0.55), (0.95, 1.2, 0.34), "army")
    m.box((0.5, 0.3, 0.2), (0.95, 1.2, 0.7), "iron")
    m.cyl(0.05, 0.9, (1.2, 1.3, 1.2), "rust_dark", sides=6)
    m.cyl(0.16, 0.08, (0.6, 1.2, 0.45), "iron", axis="Y", sides=8)
    m.beam((0.45, 0.47, 0.82), (0.6, 1.16, 0.5), 0.03, "rubber", width=0.08)
    # Sawn planks stacked in front, logs waiting to the left, the block for firewood.
    for layer in range(4):
        for index in range(3):
            m.box((1.5, 0.2, 0.06), (0.95 + m.rng.uniform(-0.04, 0.04), -1.2 + (index - 1) * 0.23, 0.1 + layer * 0.09),
                  m.rng.choice(["wood_cut", "wood_light"]))
    for y in (-1.45, -0.95):
        m.box((0.08, 0.08, 0.06), (0.5, y, 0.03), "wood_dark")
        m.box((0.08, 0.08, 0.06), (1.4, y, 0.03), "wood_dark")
    m.log_pile((-1.1, -0.85, 0.0), length=1.2, radius=0.14, base=3, along="X")
    chopping_block(m, (-0.1, -1.3, 0.0))


def tarp_funnel(m, reach, high, low, centre=(0.0, 0.0), material="tarp_blue"):
    """Four sheets from the corners of a square down to its middle: a tarp that gathers the rain."""
    cx, cy = centre
    corners = [(cx - reach, cy - reach), (cx + reach, cy - reach), (cx + reach, cy + reach), (cx - reach, cy + reach)]
    for index in range(4):
        a, b = corners[index], corners[(index + 1) % 4]
        m.slab([(a[0], a[1], high), (b[0], b[1], high), (cx, cy, low)], 0.03, material)


def water_collector_1(m):
    m.barrel((0.0, 0.0, 0.0), 0.31, 0.9, "rust", lid="water")
    for sx in (-1.0, 1.0):
        for sy in (-1.0, 1.0):
            m.pole((sx * 0.72, sy * 0.72, 0.0), (sx * 0.7, sy * 0.7, 1.95), 0.035, "wood_dark")
    tarp_funnel(m, 0.72, 1.88, 1.15)
    m.pole((0.0, 0.0, 1.15), (0.0, 0.0, 0.95), 0.03, "tarp_blue", sides=5)
    m.bucket((0.5, -0.55, 0.0))
    m.rock((-0.5, -0.5, 0.0), 0.22)


def water_collector_2(m):
    # A tank on a timber stand under a sheet-metal catch funnel.
    for x in (-0.55, 0.55):
        m.box((0.14, 1.3, 0.14), (x, 0.0, 0.33), "wood_dark")
        for y in (-0.55, 0.55):
            m.box((0.14, 0.14, 0.28), (x, y, 0.14), "wood_dark")
    m.box((1.3, 1.3, 0.06), (0.0, 0.0, 0.43), "wood")
    m.cyl(0.6, 1.2, (0.0, 0.0, 1.06), "tarp_blue", sides=12)
    for height in (0.7, 1.4):
        m.cyl(0.615, 0.05, (0.0, 0.0, height), "iron", sides=12)
    m.cyl(0.25, 0.5, (0.0, 0.0, 1.9), "sheet", sides=10, top=0.78)
    m.cyl(0.78, 0.03, (0.0, 0.0, 2.15), "sheet_dark", sides=10)
    m.cyl(0.72, 0.02, (0.0, 0.0, 2.17), "water", sides=10)
    # The tap and a bucket under it.
    m.pole((0.0, -0.58, 0.62), (0.0, -0.76, 0.62), 0.03, "iron")
    m.pole((0.0, -0.74, 0.64), (0.0, -0.74, 0.5), 0.025, "iron")
    m.bucket((0.0, -0.66, 0.0), radius=0.12, height=0.24)


def water_collector_3(m):
    # A small water tower: braced legs, a banded tank and the catch funnel on top.
    legs = [(sx * 0.62, sy * 0.62) for sx in (-1.0, 1.0) for sy in (-1.0, 1.0)]
    m.posts(legs, 2.3, 0.12, "wood_dark")
    for x, y in legs:
        m.box((0.2, 0.2, 0.12), (x, y, 0.06), "concrete")
    for a, b in ((legs[0], legs[1]), (legs[2], legs[3]), (legs[0], legs[2]), (legs[1], legs[3])):
        m.beam((a[0], a[1], 0.35), (b[0], b[1], 1.95), 0.05, "wood", width=0.09)
        m.beam((a[0], a[1], 1.15), (b[0], b[1], 1.15), 0.05, "wood", width=0.09)
    m.box((1.5, 1.5, 0.1), (0.0, 0.0, 2.33), "wood_dark")
    m.cyl(0.7, 1.4, (0.0, 0.0, 3.08), "tarp_blue", sides=12)
    for height in (2.6, 3.1, 3.6):
        m.cyl(0.715, 0.06, (0.0, 0.0, height), "iron", sides=12)
    m.cyl(0.3, 0.45, (0.0, 0.0, 4.0), "sheet", sides=10, top=0.78)
    m.cyl(0.78, 0.03, (0.0, 0.0, 4.23), "sheet_dark", sides=10)
    m.cyl(0.72, 0.02, (0.0, 0.0, 4.25), "water", sides=10)
    # The pipe down to a tap over a trough, and a ladder up the side.
    m.pole((0.0, -0.45, 2.3), (0.0, -0.45, 0.75), 0.035, "iron")
    m.pole((0.0, -0.45, 0.75), (0.0, -0.72, 0.75), 0.035, "iron")
    m.pole((0.0, -0.7, 0.77), (0.0, -0.7, 0.6), 0.03, "iron")
    m.box((0.6, 0.28, 0.22), (0.0, -0.64, 0.11), "sheet_dark")
    m.box((0.54, 0.22, 0.02), (0.0, -0.64, 0.215), "water")
    m.ladder_side = (0.0, 1.0, 0.0)
    m.ladder((0.76, 0.0, 0.0), (0.76, 0.0, 2.9), 0.36, "wood", 0.04)


build_sheet(result, "lumber_camp", [("lumber_camp_1", 4.0, lumber_camp_1), ("lumber_camp_2", 4.0, lumber_camp_2),
                                    ("lumber_camp_3", 4.0, lumber_camp_3)], views=(25.0, 205.0), zoom=1.4)
build_sheet(result, "water_collector", [("water_collector_1", 2.0, water_collector_1),
                                        ("water_collector_2", 2.0, water_collector_2),
                                        ("water_collector_3", 2.0, water_collector_3)], zoom=1.5, size=(1400, 800))
