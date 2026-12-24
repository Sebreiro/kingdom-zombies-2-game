"""Larger ruins: a fuel station, a road checkpoint and a warehouse.

Writes ruins/fuel_station, checkpoint and warehouse.
"""

import importlib
import math
import random

import kz
import kz_world

importlib.reload(kz_world)
from kz_world import Model

result = {}
INSIDE = (62.0, 20.0)
VIEWS = ((26.0, 35.0), (30.0, 215.0))


def barrel(m, x, y, color, tilt=0.0):
    m.cyl(0.29, 0.88, (x, y, 0.47), color, sides=10, rot=(tilt, 0.0, 0.0))
    m.cyl(0.3, 0.05, (x, y, 0.47), "metal_dark", sides=10, rot=(tilt, 0.0, 0.0))


def fuel_station():
    """12 x 8 m: the canopy with two pumps at the front, the shop behind it with its door facing the pumps."""
    m = Model("fuel_station", "ruins")
    m.box((12.0, 8.0, 0.1), (0.0, 0.0, -0.02), "asphalt")
    high = 2.8
    m.walls([
        ((-3.5, 0.7), (3.5, 0.7), [(0.9, 2.2, 0.0, 2.25), (3.1, 6.3, 0.9, 2.3)]),
        ((-3.5, 3.9), (3.5, 3.9), []),
        ((-3.4, 0.8), (-3.4, 3.8), []),
        ((3.4, 0.8), (3.4, 3.8), [(0.9, 2.1, 1.2, 2.1)]),
    ], high, "paint_cream", band="paint_red", band_height=0.6)
    m.box((6.6, 3.0, 0.04), (0.0, 2.3, 0.05), "concrete")
    # The counter and one bare shelf.
    m.box((2.2, 0.5, 1.0), (1.6, 3.3, 0.55), "paint_red")
    m.box((2.3, 0.6, 0.05), (1.6, 3.3, 1.07), "metal_light")
    for z in (0.4, 1.0, 1.6):
        m.box((0.4, 1.8, 0.05), (-3.05, 2.6, z), "metal")
    for y in (1.72, 3.48):
        m.box((0.4, 0.05, 1.7), (-3.05, y, 0.87), "metal_dark")
    m.snapshot("fuel_station_inside", *INSIDE)
    m.box((7.4, 3.8, 0.2), (0.0, 2.3, high + 0.1), "concrete_dark")
    # The canopy on four pillars.
    for x in (-3.9, 3.9):
        for y in (-3.1, -0.3):
            m.box((0.3, 0.3, 4.0), (x, y, 2.0), "paint_white")
    m.box((10.4, 4.3, 0.35), (0.0, -1.7, 4.2), "paint_cream")
    m.box((10.5, 4.4, 0.16), (0.0, -1.7, 4.12), "paint_red")
    # The island with the two pumps, a post at each end.
    m.box((5.8, 1.1, 0.15), (0.0, -1.7, 0.1), "concrete")
    for x, top in ((-1.6, "paint_white"), (1.6, "rust")):
        m.box((0.9, 0.5, 1.2), (x, -1.7, 0.77), "paint_red")
        m.box((0.94, 0.54, 0.4), (x, -1.7, 1.55), top)
        for side in (-1, 1):
            m.box((0.55, 0.03, 0.26), (x, -1.7 + side * 0.27, 1.55), "dark")
        m.box((0.07, 0.14, 0.34), (x + 0.5, -1.7, 1.05), "dark")
        m.box((0.04, 0.04, 0.7), (x + 0.5, -1.7, 0.6), "rubber", rot=(0.0, 12.0, 0.0))
    for x in (-2.75, 2.75):
        m.cyl(0.07, 0.9, (x, -1.7, 0.6), "paint_yellow", sides=6)
    # The price board on its pole: blank panels, no writing.
    m.box((0.25, 0.25, 5.0), (-5.5, -3.5, 2.5), "metal")
    m.box((1.0, 0.3, 1.9), (-5.5, -3.5, 4.4), "paint_white")
    for z in (3.85, 4.4, 4.95):
        m.box((0.8, 0.34, 0.36), (-5.5, -3.5, z), "dark")
    barrel(m, 4.4, 1.3, "rust")
    barrel(m, 5.0, 1.9, "paint_blue")
    m.cyl(0.29, 0.88, (4.9, 0.4, 0.32), "rust_dark", sides=10, axis="X")
    for index in range(3):
        m.cyl(0.33, 0.2, (-4.6 + 0.03 * index, 1.4, 0.13 + 0.2 * index), "rubber", sides=10)
    return m.finish(views=VIEWS)


def sandbags(m, start, end, layers, seed):
    """A wall of stacked sacks between two points, each layer shifted by half a sack."""
    rng = random.Random(seed)
    length = math.hypot(end[0] - start[0], end[1] - start[1])
    unit = ((end[0] - start[0]) / length, (end[1] - start[1]) / length)
    angle = math.degrees(math.atan2(unit[1], unit[0]))
    count = max(1, round(length / 0.58))
    pitch = length / count
    for layer in range(layers):
        shift = pitch / 2.0 if layer % 2 else 0.0
        for index in range(count if layer % 2 == 0 else count - 1):
            along = pitch * (index + 0.5) + shift
            m.blob(1.0, (start[0] + unit[0] * along, start[1] + unit[1] * along, 0.1 + 0.19 * layer),
                   rng.choice(("sandbag", "sandbag", "sandbag_dark")), scale=(0.34, 0.2, 0.13), detail=1,
                   jitter=0.06, seed=rng.randrange(1000), rot=(0.0, 0.0, angle + rng.uniform(-6.0, 6.0)))


def checkpoint():
    """10 x 6 m: a road running front to back between a guard booth on the left and a sandbag post on the right."""
    m = Model("checkpoint", "ruins")
    m.box((4.4, 6.0, 0.08), (0.0, 0.0, -0.02), "asphalt")
    # The booth: its doorway faces the road.
    m.box((2.2, 2.2, 0.1), (-3.7, 0.6, 0.0), "concrete")
    m.walls([
        ((-4.8, -0.4), (-2.6, -0.4), [(0.5, 1.7, 1.0, 1.9)]),
        ((-4.8, 1.6), (-2.6, 1.6), [(0.5, 1.7, 1.0, 1.9)]),
        ((-4.7, -0.3), (-4.7, 1.5), []),
        ((-2.7, -0.3), (-2.7, 1.5), [(0.3, 1.55, 0.0, 2.22)]),
    ], 2.45, "paint_green", band="concrete_dark", band_height=0.3)
    m.snapshot("checkpoint_inside", *INSIDE)
    m.box((2.7, 2.7, 0.12), (-3.7, 0.6, 2.51), "metal_dark", rot=(0.0, 3.0, 0.0))
    # The barrier, lifted: a striped boom on a post, and the rest it drops onto across the road.
    m.box((0.3, 0.3, 1.1), (-2.35, -1.3, 0.55), "paint_white")
    lift = math.radians(62.0)
    for along, length, color, thick in ((1.7, 4.4, "paint_white", 0.1), (0.5, 0.5, "paint_red", 0.115),
                                        (1.9, 0.5, "paint_red", 0.115), (3.3, 0.5, "paint_red", 0.115)):
        m.box((length, thick, thick + 0.02), (-2.35 + along * math.cos(lift), -1.5, 1.05 + along * math.sin(lift)),
              color, rot=(0.0, -62.0, 0.0))
    m.box((0.4, 0.24, 0.3), (-2.35 - 0.4 * math.cos(lift), -1.5, 1.05 - 0.4 * math.sin(lift)), "metal_dark",
          rot=(0.0, -62.0, 0.0))
    m.box((0.14, 0.14, 1.0), (2.35, -1.5, 0.5), "paint_white")
    m.box((0.14, 0.34, 0.1), (2.35, -1.5, 1.03), "metal_dark")
    # Concrete blocks set as a chicane, one shoved aside, and two cubes.
    profile = [(-0.3, 0.0), (0.3, 0.0), (0.3, 0.2), (0.12, 0.45), (0.1, 0.8), (-0.1, 0.8), (-0.12, 0.45),
               (-0.3, 0.2)]
    for x, y, turn in ((-1.1, -2.45, 6.0), (1.15, 1.35, -7.0), (3.6, 2.3, 62.0)):
        m.extrude(profile, 2.0, "concrete", at=(x, y, 0.02), rot=(0.0, 0.0, turn))
    m.box((0.8, 0.8, 0.8), (-0.9, 2.5, 0.42), "concrete_dark", rot=(0.0, 0.0, 12.0))
    m.box((0.8, 0.8, 0.8), (-4.3, 2.5, 0.4), "concrete", rot=(0.0, 0.0, -20.0))
    # The sandbag post, open to the back, under a tarp on four poles; and a low wall in front of the booth.
    sandbags(m, (2.7, -2.6), (5.0, -2.6), 5, 1)
    sandbags(m, (2.85, -2.5), (2.85, -0.3), 5, 2)
    sandbags(m, (4.85, -2.5), (4.85, -0.3), 5, 3)
    sandbags(m, (-5.0, -2.4), (-2.9, -2.4), 4, 4)
    for x in (2.75, 4.95):
        for y in (-2.7, -0.3):
            m.box((0.08, 0.08, 2.3), (x, y, 1.15), "wood_dark")
    m.box((2.6, 2.8, 0.05), (3.85, -1.5, 2.3), "canvas", rot=(5.0, 0.0, 0.0))
    barrel(m, 4.3, 0.6, "rust")
    return m.finish(views=VIEWS)


def warehouse():
    """14 x 10 m: one hall. The sliding door is in the front wall, a small door in the back wall."""
    m = Model("warehouse", "ruins")
    high, rise = 5.0, 1.8
    m.box((14.0, 10.0, 0.13), (0.0, 0.0, -0.035), "concrete")
    m.walls([
        ((-7.0, -4.9), (7.0, -4.9), [(5.0, 9.0, 0.0, 3.6)]),
        ((-7.0, 4.9), (7.0, 4.9), [(11.5, 12.8, 0.0, 2.25)]),
        ((-6.9, -4.8), (-6.9, 4.8), [(1.0, 3.6, 3.4, 4.3), (6.0, 8.6, 3.4, 4.3)]),
        ((6.9, -4.8), (6.9, 4.8), [(1.0, 3.6, 3.4, 4.3), (6.0, 8.6, 3.4, 4.3)]),
    ], high, "paint_blue", band="concrete_dark", band_height=1.0)
    # One leaf of the sliding door, pushed aside on its rail.
    m.box((8.6, 0.1, 0.14), (0.5, -5.07, 3.78), "metal_dark")
    m.box((2.4, 0.08, 3.7), (3.0, -5.08, 1.88), "rust")
    for x in (2.2, 3.0, 3.8):
        m.box((0.08, 0.1, 3.7), (x, -5.09, 1.88), "rust_dark")
    # Racks along the left wall, a few boxes left on them.
    for y in (-3.1, 0.0, 3.1):
        for dx in (-0.36, 0.36):
            for dy in (-1.3, 1.3):
                m.box((0.08, 0.08, 3.0), (-6.25 + dx, y + dy, 1.53), "paint_orange")
        for z in (0.5, 1.5, 2.5):
            m.box((0.8, 2.7, 0.06), (-6.25, y, z + 0.03), "wood_old")
    for y, z, size in ((-3.6, 0.56, (0.6, 0.7, 0.5)), (0.5, 1.56, (0.6, 0.8, 0.45)), (2.6, 2.56, (0.55, 0.6, 0.4)),
                       (3.6, 0.56, (0.6, 0.7, 0.6))):
        m.box(size, (-6.25, y, z + size[2] / 2.0), "cardboard")
    # Two crates on a pallet in the back right corner.
    m.box((1.2, 1.0, 0.14), (5.6, 3.2, 0.1), "wood_old")
    m.box((1.0, 0.9, 0.8), (5.6, 3.2, 0.57), "plank")
    m.box((0.7, 0.6, 0.5), (5.5, 3.2, 1.22), "plank", rot=(0.0, 0.0, 18.0))
    for y in (-2.5, 0.0, 2.5):
        m.box((13.6, 0.15, 0.2), (0.0, y, high - 0.1), "metal_dark")
    m.snapshot("warehouse_inside", *INSIDE)
    for y in (-4.9, 4.9):
        m.prism(14.0, 0.2, rise, (0.0, y, high), "paint_blue")
    m.gable_roof(14.0, 10.0, high, rise, "roof_metal", ridge="Y", overhang=0.25)
    return m.finish(views=VIEWS)


for build in (fuel_station, checkpoint, warehouse):
    result[build.__name__] = build()
result["suffixed"] = [name for entry in result.values() for name in entry["nodes"] if "." in name]
