"""Services: kitchen_1..3 and infirmary_1..3. Footprint 4 x 4 m, door side at -Y."""

import importlib
import math

import kz_buildings

importlib.reload(kz_buildings)
from kz_buildings import build_sheet

result = {}
WOODS = ["wood", "wood", "wood_grey", "wood_light"]
WHITES = ["white", "white", "canvas_white"]


def pot(m, at, radius=0.2):
    x, y, z = at
    m.cyl(radius, radius * 1.3, (x, y, z + radius * 0.65), "iron", sides=8, top=radius * 1.12)
    m.cyl(radius * 1.02, 0.02, (x, y, z + radius * 1.3), "straw", sides=8)


def cook_fire(m, at, radius=0.4):
    """A fire with a pot hung from a bar between two forked posts."""
    x, y, z = at
    m.fire(at, radius, stones=7)
    for side in (-1.0, 1.0):
        m.pole((x + side * 0.72, y, 0.0), (x + side * 0.72, y, 1.3), 0.035, "wood_dark")
    m.pole((x - 0.82, y, 1.25), (x + 0.82, y, 1.25), 0.03, "wood_dark")
    m.pole((x, y, 1.24), (x, y, 0.95), 0.012, "iron", sides=4)
    pot(m, (x, y, 0.68), 0.2)


def hanging_food(m, x0, x1, y, z, count=5):
    """Sausages and onions on strings under a beam."""
    for index in range(count):
        x = x0 + (x1 - x0) * (index + 0.5) / count
        drop = m.rng.uniform(0.12, 0.25)
        m.pole((x, y, z), (x, y, z - drop), 0.008, "rope", sides=4)
        if index % 2 == 0:
            m.cyl(0.035, 0.26, (x, y, z - drop - 0.13), "red", sides=5)
        else:
            m.cyl(0.07, 0.12, (x, y, z - drop - 0.06), "straw", sides=6, top=0.03)


def bench(m, at, length=1.3, along="X"):
    x, y, z = at
    size = (length, 0.25, 0.05) if along == "X" else (0.25, length, 0.05)
    m.box(size, (x, y, z + 0.43), "wood_light")
    for part in (-0.4, 0.4):
        spot = (x + part * length, y, z + 0.2) if along == "X" else (x, y + part * length, z + 0.2)
        m.box((0.08, 0.2, 0.4) if along == "X" else (0.2, 0.08, 0.4), spot, "wood_dark")


def stove(m, at, pipe_top):
    """An iron stove with a glowing door, its pipe going up through the roof to a cap."""
    x, y, z = at
    m.box((0.7, 0.55, 0.75), (x, y, z + 0.375), "iron")
    m.box((0.76, 0.6, 0.05), (x, y, z + 0.77), "rust_dark")
    m.box((0.3, 0.03, 0.18), (x, y - 0.28, z + 0.3), "ember")
    m.cyl(0.08, pipe_top - z - 0.8, (x + 0.2, y + 0.1, (pipe_top + z + 0.8) / 2.0), "sheet_dark", sides=7)
    m.cyl(0.17, 0.12, (x + 0.2, y + 0.1, pipe_top + 0.1), "rust_dark", sides=7, top=0.03)
    pot(m, (x - 0.12, y, z + 0.8), 0.16)


def kitchen_1(m):
    cook_fire(m, (0.2, -0.95, 0.0), 0.42)
    # An awning at the back over the table where the food is cut and kept.
    for x in (-1.45, 1.45):
        m.pole((x, 0.05, 0.0), (x, 0.05, 2.1), 0.05, "wood_dark")
        m.pole((x, 1.6, 0.0), (x, 1.6, 1.6), 0.05, "wood_dark")
    m.slab([(-1.6, -0.15, 2.16), (1.6, -0.15, 2.16), (1.6, 1.75, 1.56), (-1.6, 1.75, 1.56)], 0.04, "canvas")
    m.slab([(0.2, 0.3, 2.04), (1.0, 0.3, 2.04), (1.0, 1.1, 1.79), (0.2, 1.1, 1.79)], 0.03, "canvas_green")
    m.table((-0.35, 0.9, 0.0), (1.8, 0.75), 0.85)
    m.crate((-0.95, 0.95, 0.85), (0.45, 0.4, 0.25))
    for dx in (-0.1, 0.03, 0.12):
        m.cyl(0.06, 0.07, (-0.95 + dx, 0.95 + dx * 0.6, 1.1), "leaf", sides=5, top=0.03)
    m.box((0.45, 0.3, 0.03), (-0.3, 0.8, 0.865), "wood")
    m.box((0.2, 0.1, 0.07), (-0.3, 0.8, 0.915), "red")
    pot(m, (0.25, 0.95, 0.85), 0.14)
    m.pole((-1.45, 1.6, 1.4), (1.45, 1.6, 1.4), 0.03, "wood_dark")
    for x in (0.2, 0.55, 0.9):
        m.cyl(0.13, 0.03, (x, 1.56, 1.2), "iron", axis="Y", sides=8)
        m.box((0.03, 0.02, 0.2), (x, 1.56, 1.34), "iron")
    hanging_food(m, -1.3, -0.1, 1.6, 1.4, 4)
    m.barrel((1.15, 0.9, 0.0), 0.27, 0.8, "rust_dark", lid="water")
    m.log((-1.4, -1.5, 0.18), (-1.25, -0.3, 0.18), 0.18)
    m.log_pile((1.35, -1.45, 0.0), length=0.7, radius=0.08, base=3)


def kitchen_2(m):
    # A cook hut: the door on the right, a serving hatch with a counter and a propped shutter on the left.
    x0, x1, y0, y1 = m.shed(3.1, 1.8, 2.3, 1.95, WOODS, "rust", centre=(0.0, 0.7), sides="BLR")
    m.pierced_wall((x0, y0), (x1, y0), 0.0, 2.3, WOODS, "boards", [(0.2, 1.7, 1.0, 1.9), (2.0, 2.9, 0.0, 1.95)],
                   step=0.25)
    m.posts([(x0 + 1.85, y0)], 2.3, 0.12, "wood_dark")
    m.block((x0, y0, 0.0), (x1, y1, 0.04), "wood_dark")
    m.box((1.7, 0.45, 0.06), (x0 + 0.95, y0 - 0.1, 1.03), "wood_light")
    m.slab([(x0 + 0.2, y0 - 0.02, 1.95), (x0 + 1.7, y0 - 0.02, 1.95), (x0 + 1.7, y0 - 0.6, 2.2),
            (x0 + 0.2, y0 - 0.6, 2.2)], 0.04, "wood")
    for x in (x0 + 0.3, x0 + 1.6):
        m.beam((x, y0 - 0.3, 1.06), (x, y0 - 0.55, 2.15), 0.03, "wood_dark")
    m.patches(-1.5, 1.5, -0.1, 1.6, 2.42, 2.05, ["sheet", "rust_dark"], count=3)
    stove(m, (x0 + 0.9, 1.1, 0.04), 2.75)
    pot(m, (x0 + 0.6, y0 - 0.12, 1.06), 0.13)
    for x in (x0 + 1.1, x0 + 1.35):
        m.cyl(0.08, 0.06, (x, y0 - 0.15, 1.09), "white", sides=6, top=0.1)
    hanging_food(m, x0 + 0.35, x0 + 1.55, y0 - 0.5, 2.15, 5)
    # The fire still burns outside, with a bench to eat on.
    cook_fire(m, (-0.55, -1.25, 0.0), 0.36)
    bench(m, (1.2, -1.2, 0.0), 1.0, along="Y")
    m.barrel((1.5, -0.45, 0.0), 0.23, 0.7, "rust_dark", lid="water")


def kitchen_3(m):
    # A mess hall of boards under a gable roof, with a stone chimney, a serving window and a covered table.
    x0, x1, y0, y1, eave = -1.45, 1.6, -0.5, 1.63, 2.3
    woods = ["wood", "wood_light", "wood"]
    m.stones(x0 - 0.08, x1 + 0.08, y0 - 0.08, y1 + 0.08, 0.12, "stone_dark")
    m.pierced_wall((x0, y0), (x1, y0), 0.1, eave, woods, "boards", [(0.25, 1.45, 1.05, 1.95), (1.75, 2.65, 0.1, 2.05)],
                   step=0.24, thick=0.1)
    for a, b in (((x1, y0), (x1, y1)), ((x1, y1), (x0, y1)), ((x0, y1), (x0, y0))):
        m.wall(a, b, 0.1, eave, woods, "boards", step=0.24, thick=0.1)
    m.posts([(x0, y0), (x1, y0), (x0, y1), (x1, y1), (x0 + 1.6, y0)], eave, 0.15, "wood_dark")
    mid = (x0 + x1) / 2.0
    m.gable_roof(x1 - x0, y1 - y0, 0.85, eave, "sheet_dark", gable="wood", overhang=0.13, ridge="X",
                 centre=(mid, (y0 + y1) / 2.0))
    m.block((x0 + 0.05, y0 + 0.05, 0.1), (x1 - 0.05, y1 - 0.05, 0.14), "wood_dark")
    m.box((1.3, 0.4, 0.06), (x0 + 0.85, y0 - 0.1, 1.08), "wood_light")
    stove(m, (x0 + 0.85, 0.9, 0.14), 1.6)
    pot(m, (x0 + 0.5, y0 - 0.12, 1.11), 0.13)
    for x in (x0 + 0.95, x0 + 1.2):
        m.cyl(0.08, 0.06, (x, y0 - 0.14, 1.14), "white", sides=6, top=0.1)
    for x in (x0 + 1.75, x0 + 2.65):
        m.box((0.09, 0.14, 2.0), (x, y0, 1.1), "wood_light")
    m.box((1.0, 0.14, 0.1), (x0 + 2.2, y0, 2.1), "wood_light")
    # The chimney on the left wall.
    m.block((x0 - 0.3, 0.45, 0.0), (x0 + 0.02, 1.15, 2.3), "stone")
    m.block((x0 - 0.26, 0.55, 2.3), (x0 + 0.14, 1.05, 3.5), "stone")
    m.block((x0 - 0.3, 0.5, 3.5), (x0 + 0.18, 1.1, 3.6), "stone_dark")
    # A canvas awning over the front, the table and benches under it, food hung to dry.
    m.slab([(x0, y0 - 0.05, 2.28), (x1 - 0.1, y0 - 0.05, 2.28), (x1 - 0.1, -1.75, 1.98), (x0, -1.75, 1.98)], 0.04,
           "canvas")
    for x in (x0 + 0.08, x1 - 0.18):
        m.pole((x, -1.68, 0.0), (x, -1.68, 1.96), 0.05, "wood_dark")
    m.pole((x0 + 0.08, -1.68, 1.9), (x1 - 0.18, -1.68, 1.9), 0.035, "wood_dark")
    hanging_food(m, x0 + 0.3, x0 + 1.5, -1.68, 1.88, 6)
    m.table((x0 + 0.85, -1.15, 0.0), (1.2, 0.5), 0.75)
    bench(m, (x0 + 0.85, -1.58, 0.0), 1.2)
    # A stone oven to the right of the door.
    m.block((1.05, -1.5, 0.0), (1.7, -0.8, 0.8), "stone")
    m.hull([(1.05, -1.5, 0.8), (1.7, -1.5, 0.8), (1.05, -0.8, 0.8), (1.7, -0.8, 0.8), (1.2, -1.35, 1.1),
            (1.55, -1.35, 1.1), (1.2, -0.95, 1.1), (1.55, -0.95, 1.1)], "stone_dark")
    m.box((0.03, 0.34, 0.26), (1.04, -1.15, 0.5), "ember")
    m.cyl(0.07, 0.5, (1.4, -1.0, 1.3), "sheet_dark", sides=6)
    m.barrel((0.75, -0.75, 0.0), 0.2, 0.6, "rust_dark", lid="water")


def cot(m, at, length=1.8, width=0.65, cloth="canvas_white"):
    """A camp bed along X, standing on `at`."""
    x, y, z = at
    for side in (-1.0, 1.0):
        m.pole((x - length / 2.0, y + side * width / 2.0, z + 0.35), (x + length / 2.0, y + side * width / 2.0, z + 0.35),
               0.025, "wood_dark")
        for part in (-0.35, 0.35):
            m.beam((x + part * length - 0.12, y + side * width / 2.0, z), (x + part * length + 0.12, y - side * width / 2.0,
                                                                         z + 0.35), 0.03, "wood_dark")
    m.box((length - 0.1, width, 0.03), (x, y, z + 0.36), cloth)
    m.box((0.3, width - 0.15, 0.08), (x - length / 2.0 + 0.25, y, z + 0.41), "white")
    m.box((0.8, width + 0.02, 0.04), (x + length / 2.0 - 0.5, y, z + 0.39), "red")


def stretcher(m, foot, top, width=0.5):
    """A stretcher leaning from the ground point `foot` up to `top`; it is `width` wide along X."""
    for side in (-0.5, 0.5):
        m.pole((foot[0] + side * width, foot[1], foot[2]), (top[0] + side * width, top[1], top[2]), 0.022, "wood_dark")
    span = [(foot[0] + s * width, foot[1] + (top[1] - foot[1]) * part, foot[2] + (top[2] - foot[2]) * part)
            for part in (0.12, 0.88) for s in (-0.5, 0.5)]
    m.hull(span + [(p[0], p[1] - 0.02, p[2] - 0.01) for p in span], "canvas_green")


def medic_crate(m, at, size=(0.55, 0.42, 0.38)):
    m.crate(at, size, "white", "wood_dark")
    m.cross((at[0], at[1] - size[1] / 2.0 - 0.012, at[2] + size[2] * 0.5), 0.22, "F")


def infirmary_1(m):
    # A wall tent of white canvas: low sides, a ridge, the entrance on the right of the front.
    x0, x1, y0, y1, side, ridge = -1.4, 1.4, -0.55, 1.7, 0.85, 2.05
    m.box((2.7, 2.2, 0.03), (0.0, (y0 + y1) / 2.0, 0.015), "canvas_green")
    m.hull([(x, y, z) for y in (y0, y1) for x, z in ((x0, 0.02), (x1, 0.02), (x0, side), (x1, side), (0.0, ridge))],
           "canvas_white")
    m.block((0.15, y0 - 0.012, 0.03), (1.05, y0 + 0.05, 1.5), "dark")
    m.hull([(0.15, y0 - 0.02, 0.03), (-0.1, y0 - 0.02, 0.03), (0.15, y0 - 0.02, 1.5), (0.0, y0 - 0.07, 0.03),
            (0.12, y0 - 0.05, 1.4)], "canvas")
    slope = math.degrees(math.atan2(ridge - side, x1))
    lift = (math.sin(math.radians(slope)) * 0.02, math.cos(math.radians(slope)) * 0.02)
    centre = (x1 / 2.0 + lift[0], 0.55, (ridge + side) / 2.0 + lift[1])
    m.box((0.95, 0.95, 0.02), centre, "white", rot=(0.0, slope, 0.0))
    m.box((0.7, 0.22, 0.04), centre, "red", rot=(0.0, slope, 0.0))
    m.box((0.22, 0.7, 0.04), centre, "red", rot=(0.0, slope, 0.0))
    m.box((0.5, 0.03, 0.5), (-0.6, y0 - 0.02, 1.2), "white")
    m.cross((-0.6, y0 - 0.04, 1.2), 0.36, "F")
    m.pole((0.0, y0 - 0.2, ridge + 0.03), (0.0, y1 + 0.05, ridge + 0.03), 0.03, "wood_dark")
    m.pole((0.0, y0 - 0.15, 0.0), (0.0, y0 - 0.15, ridge + 0.06), 0.03, "wood_dark")
    for sx in (-1.0, 1.0):
        for y in (-0.2, 1.3):
            m.pole((sx * 1.4, y, side), (sx * 1.72, y, 0.02), 0.012, "rope", sides=4)
            m.pole((sx * 1.72, y, 0.0), (sx * 1.75, y, 0.15), 0.025, "wood", sides=5)
    cot(m, (-0.8, -1.3, 0.0), 1.8)
    medic_crate(m, (1.35, -1.25, 0.0))
    m.bucket((0.85, -1.5, 0.0), "white")


def infirmary_2(m):
    # A whitewashed plank hut with the cross on its gable.
    x0, x1, y0, y1, eave = -1.5, 1.5, -0.8, 1.55, 2.1
    m.room(x1 - x0, y1 - y0, eave, WHITES, "planks", centre=(0.0, (y0 + y1) / 2.0), door=0.9, door_x=0.0,
           door_height=1.95)
    m.block((x0, y0, 0.0), (x1, y1, 0.05), "wood_dark")
    m.posts([(x0, y0), (x1, y0), (x0, y1), (x1, y1)], eave, 0.14, "wood_dark")
    for a, b in (((x0, y0), (-0.45, y0)), ((0.45, y0), (x1, y0)), ((x1, y0), (x1, y1)), ((x1, y1), (x0, y1)),
                 ((x0, y1), (x0, y0))):
        m.wall(a, b, 0.0, 0.4, ["wood", "wood_grey"], "boards", step=0.2, thick=0.11)
    m.gable_roof(x1 - x0 + 0.1, y1 - y0, 0.85, eave, "sheet", gable="canvas_white", overhang=0.14,
                 centre=(0.0, (y0 + y1) / 2.0))
    m.slab([(0.3, -0.1, eave + 0.74), (0.95, -0.1, eave + 0.36), (0.95, 0.7, eave + 0.36), (0.3, 0.7, eave + 0.74)],
           0.02, "rust")
    m.box((0.62, 0.03, 0.62), (0.0, y0 - 0.025, eave + 0.33), "white")
    m.cross((0.0, y0 - 0.045, eave + 0.33), 0.45, "F")
    for x in (-0.45, 0.45):
        m.box((0.09, 0.13, 1.98), (x, y0, 0.99), "wood_dark")
    m.box((1.0, 0.13, 0.1), (0.0, y0, 1.98), "wood_dark")
    m.box((0.4, 0.03, 1.85), (-0.22, y0 - 0.02, 1.0), "canvas_white", rot=(0.0, 0.0, -5.0))
    m.window((x1 + 0.04, 0.3, 1.3), 0.6, 0.5, "R")
    m.window((x0 - 0.04, 0.3, 1.3), 0.6, 0.5, "L")
    m.window((1.0, y0 - 0.04, 1.3), 0.5, 0.5, "F")
    # A bench for the waiting, a stretcher against the wall, clean water and supplies.
    bench(m, (1.0, y0 - 0.3, 0.0), 0.9)
    stretcher(m, (-1.05, y0 - 0.7, 0.0), (-1.05, y0 - 0.08, 1.75))
    medic_crate(m, (-1.3, -1.55, 0.0), (0.5, 0.4, 0.35))
    m.barrel((1.5, -1.5, 0.0), 0.22, 0.7, "tarp_blue", lid="water")


def infirmary_3(m):
    # A field clinic: white walls in a timber frame on a concrete footing, a porch, a sign on the roof.
    x0, x1, y0, y1, eave = -1.55, 1.55, -0.65, 1.62, 2.4
    m.block((x0 - 0.1, y0 - 0.1, 0.0), (x1 + 0.1, y1 + 0.08, 0.15), "concrete")
    m.pierced_wall((x0, y0), (x1, y0), 0.15, eave, "white", "solid", [(1.05, 2.05, 0.15, 2.2)], thick=0.12)
    for a, b in (((x1, y0), (x1, y1)), ((x1, y1), (x0, y1)), ((x0, y1), (x0, y0))):
        m.wall(a, b, 0.15, eave, "white", "solid", thick=0.12)
    m.posts([(x0, y0), (x1, y0), (x0, y1), (x1, y1), (-0.5, y0), (0.5, y0)], eave - 0.15, 0.16, "wood_dark", z0=0.15)
    for y in (y0, y1):
        m.box((x1 - x0 + 0.16, 0.16, 0.14), (0.0, y, eave - 0.05), "wood_dark")
        m.box((x1 - x0 + 0.1, 0.14, 0.3), (0.0, y, 0.32), "sheet_dark")
    for x in (x0, x1):
        m.box((0.16, y1 - y0, 0.14), (x, (y0 + y1) / 2.0, eave - 0.05), "wood_dark")
        m.box((0.14, y1 - y0, 0.3), (x, (y0 + y1) / 2.0, 0.32), "sheet_dark")
    m.gable_roof(x1 - x0, y1 - y0, 0.8, eave, "sheet_dark", gable="white", overhang=0.13, ridge="X",
                 centre=(0.0, (y0 + y1) / 2.0))
    m.block((x0 + 0.1, y0 + 0.1, 0.15), (x1 - 0.1, y1 - 0.1, 0.19), "concrete_dark")
    # The sign on the roof, the porch with its lamp and ramp.
    for x in (-0.45, 0.45):
        m.box((0.07, 0.07, 1.3), (x, y0 + 0.35, eave + 0.9), "wood_dark")
    m.box((1.1, 0.05, 0.9), (0.0, y0 + 0.3, eave + 1.15), "white")
    m.cross((0.0, y0 + 0.265, eave + 1.15), 0.66, "F")
    m.slab([(-0.75, y0 - 0.05, 2.5), (0.75, y0 - 0.05, 2.5), (0.75, -1.45, 2.3), (-0.75, -1.45, 2.3)], 0.05, "sheet")
    for x in (-0.68, 0.68):
        m.box((0.09, 0.09, 2.27), (x, -1.38, 1.135), "wood_dark")
    m.hull([(-0.6, y0 - 0.05, 0.15), (0.6, y0 - 0.05, 0.15), (-0.6, y0 - 0.05, 0.0), (0.6, y0 - 0.05, 0.0),
            (-0.6, -1.75, 0.0), (0.6, -1.75, 0.0)], "concrete_dark")
    m.box((0.14, 0.1, 0.16), (0.0, y0 - 0.1, 2.3), "lamp")
    for x in (-1.05, 1.05):
        m.window((x, y0 - 0.06, 1.45), 0.55, 0.6, "F", frame="wood_dark", pane="glass")
    m.window((x1 + 0.06, 0.5, 1.45), 0.7, 0.6, "R", frame="wood_dark", pane="glass")
    m.window((x0 - 0.06, 0.5, 1.45), 0.7, 0.6, "L", frame="wood_dark", pane="glass")
    # Oxygen bottles, a stretcher, supplies and the flag.
    for x in (1.2, 1.45):
        m.cyl(0.09, 1.0, (x, y0 - 0.2, 0.5), "sheet", sides=7)
        m.cyl(0.035, 0.12, (x, y0 - 0.2, 1.05), "iron", sides=5)
    stretcher(m, (-1.2, y0 - 0.7, 0.0), (-1.2, y0 - 0.1, 1.75))
    medic_crate(m, (1.35, -1.4, 0.0))
    m.pole((-1.6, -1.65, 0.0), (-1.6, -1.65, 3.9), 0.035, "sheet_dark")
    m.box((0.7, 0.02, 0.5), (-1.24, -1.65, 3.6), "white")
    m.box((0.3, 0.03, 0.1), (-1.24, -1.65, 3.6), "red")
    m.box((0.1, 0.03, 0.3), (-1.24, -1.65, 3.6), "red")


build_sheet(result, "kitchen", [("kitchen_1", 4.0, kitchen_1), ("kitchen_2", 4.0, kitchen_2),
                                ("kitchen_3", 4.0, kitchen_3)], views=(25.0, 205.0), zoom=1.45)
build_sheet(result, "infirmary", [("infirmary_1", 4.0, infirmary_1), ("infirmary_2", 4.0, infirmary_2),
                                  ("infirmary_3", 4.0, infirmary_3)], views=(25.0, 205.0), zoom=1.45)
