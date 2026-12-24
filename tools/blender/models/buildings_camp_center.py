"""The main building: camp_center_1 (campfire), camp_center_2 (command post), camp_center_3 (stronghold).

Footprint 6 x 6 m, front at -Y. In each file the stash crate is the node `stash` and the fire the node `flame`.
"""

import importlib
import math

import kz_buildings

importlib.reload(kz_buildings)
from kz_buildings import build_sheet

result = {}


def stash(m, at, level):
    """The stash crate as its own node, heavier at each level. Its origin is the middle of its foot."""
    x, y, z = at
    with m.node("stash", at):
        if level == 1:
            m.crate(at, (1.2, 0.75, 0.62), "wood_light", "wood_dark")
            for dx in (-0.35, 0.35):
                m.box((0.09, 0.79, 0.64), (x + dx, y, z + 0.32), "wood")
            m.box((1.24, 0.79, 0.05), (x, y + 0.05, z + 0.69), "wood", rot=(9.0, 0.0, 0.0))
        elif level == 2:
            m.crate(at, (1.3, 0.8, 0.72), "wood", "wood_dark")
            for dx in (-0.4, 0.4):
                m.box((0.08, 0.86, 0.76), (x + dx, y, z + 0.38), "iron")
            m.box((0.14, 0.05, 0.16), (x, y - 0.43, z + 0.55), "hazard")
            m.crate((x + 0.3, y, z + 0.74), (0.5, 0.4, 0.3), "wood_light", "wood_dark", turn=8.0)
        else:
            m.box((1.4, 0.85, 0.85), (x, y, z + 0.425), "army")
            m.box((1.46, 0.91, 0.07), (x, y, z + 0.85), "army_dark")
            m.box((1.44, 0.89, 0.07), (x, y, z + 0.06), "army_dark")
            for dx in (-0.45, 0.45):
                m.box((0.09, 0.93, 0.9), (x + dx, y, z + 0.45), "steel")
            m.box((0.16, 0.05, 0.18), (x, y - 0.45, z + 0.62), "hazard")
            m.crate((x - 0.3, y, z + 0.89), (0.6, 0.45, 0.32), "army_dark", "iron", turn=-6.0)


def campfire(m, at, radius):
    m.fire(at, radius, stones=9, flame=False)
    with m.node("flame", (at[0], at[1], at[2] + 0.08)):
        m.flame((at[0], at[1], at[2] + 0.08), radius)


def flag(m, foot, height, pole="wood_dark", radius=0.035, cloth=(0.75, 0.45), way=1.0):
    x, y, z = foot
    m.pole(foot, (x, y, z + height), radius, pole)
    w, h = cloth[0] * way, cloth[1]
    m.hull([(x, y - 0.01, z + height - 0.05), (x, y + 0.01, z + height - 0.05), (x, y - 0.01, z + height - 0.05 - h),
            (x, y + 0.01, z + height - 0.05 - h), (x + w, y - 0.01, z + height - 0.12),
            (x + w, y + 0.01, z + height - 0.12), (x + w * 0.9, y, z + height - h)], "red")


def camp_center_1(m):
    fire = (0.0, -0.4, 0.0)
    campfire(m, fire, 0.55)
    # A cooking tripod over the fire.
    apex = (0.0, -0.4, 1.8)
    for angle in (90.0, 210.0, 330.0):
        turn = math.radians(angle)
        m.pole((math.cos(turn) * 0.9, -0.4 + math.sin(turn) * 0.9, 0.0), apex, 0.03, "wood_dark")
    m.pole((0.0, -0.4, 1.75), (0.0, -0.4, 1.05), 0.012, "iron", sides=4)
    m.cyl(0.2, 0.24, (0.0, -0.4, 0.93), "iron", sides=8, top=0.23)
    # Log seats around it.
    m.log((-1.75, -1.3, 0.2), (-1.6, 0.4, 0.2), 0.2)
    m.log((1.6, -1.4, 0.2), (1.8, 0.3, 0.2), 0.2)
    m.log((-0.9, -2.25, 0.2), (0.7, -2.4, 0.2), 0.2)
    # A tarp lean-to at the back, over the stash and the supplies.
    for x in (-2.1, 0.0, 2.1):
        m.pole((x, 1.1, 0.0), (x, 1.1, 2.05), 0.05, "wood_dark")
    m.pole((-2.3, 1.1, 2.0), (2.3, 1.1, 2.0), 0.045, "wood_dark")
    m.slab([(-2.4, 0.95, 2.1), (2.4, 0.95, 2.1), (2.4, 2.7, 0.45), (-2.4, 2.7, 0.45)], 0.04, "canvas_green")
    m.slab([(0.6, 1.5, 1.6), (1.5, 1.5, 1.6), (1.5, 2.2, 0.94), (0.6, 2.2, 0.94)], 0.03, "canvas")
    for x in (-2.3, 2.3):
        m.pole((x, 0.95, 2.05), (x + 0.2 * (1 if x > 0 else -1), 0.2, 0.02), 0.012, "rope", sides=4)
    stash(m, (0.95, 1.75, 0.0), 1)
    m.barrel((-1.7, 1.75, 0.0), 0.28, 0.85, "rust_dark", lid="water")
    m.crate((-0.85, 1.85, 0.0), (0.6, 0.5, 0.4))
    m.crate((-0.9, 1.85, 0.4), (0.45, 0.4, 0.3), turn=14.0)
    m.sandbag((-0.2, 1.9, 0.0), 80.0, (0.6, 0.35, 0.2), "canvas")
    m.sandbag((-0.25, 1.95, 0.19), 95.0, (0.6, 0.35, 0.2), "canvas")
    # The camp's rag of a flag, firewood and a chopping stump.
    flag(m, (-2.5, 0.6, 0.0), 3.4)
    m.log_pile((2.25, -2.35, 0.0), length=0.8, radius=0.09, base=3)
    m.cyl(0.26, 0.4, (-2.3, -2.2, 0.2), "bark", sides=8)
    m.cyl(0.24, 0.02, (-2.3, -2.2, 0.41), "wood_cut", sides=8)
    m.beam((-2.3, -2.2, 0.42), (-2.05, -2.2, 1.0), 0.04, "wood")
    m.box((0.16, 0.04, 0.12), (-2.32, -2.2, 0.5), "iron", rot=(0.0, 25.0, 0.0))


def camp_center_2(m):
    x0, x1, y0, y1, eave = -2.55, 2.55, -0.2, 2.5, 2.3
    woods = ["wood", "wood_grey", "wood_light"]
    m.block((x0, y0, 0.0), (x1, y1, 0.07), "wood_dark")
    # Timber frame: boards to hip height, canvas above, a wide opening in the middle of the front.
    for a, b in (((x0, y0), (-1.1, y0)), ((1.1, y0), (x1, y0)), ((x1, y0), (x1, y1)), ((x1, y1), (x0, y1)),
                 ((x0, y1), (x0, y0))):
        m.wall(a, b, 0.05, 1.0, woods, "boards", step=0.24, thick=0.08)
        mid = ((a[0] + b[0]) / 2.0, (a[1] + b[1]) / 2.0)
        size = (abs(b[0] - a[0]) + 0.02, 0.04, eave - 1.0) if a[1] == b[1] else (0.04, abs(b[1] - a[1]), eave - 1.0)
        m.box(size, (mid[0], mid[1], (eave + 1.0) / 2.0), "canvas")
    m.posts([(x0, y0), (-1.1, y0), (1.1, y0), (x1, y0), (x0, y1), (0.0, y1), (x1, y1), (x0, 1.15), (x1, 1.15)],
            eave, 0.15, "wood_dark")
    for y in (y0, y1):
        m.box((x1 - x0 + 0.15, 0.15, 0.13), (0.0, y, eave), "wood_dark")
    m.gable_roof(x1 - x0, y1 - y0, 0.95, eave, "canvas", gable="canvas", overhang=0.16, ridge="X",
                 centre=(0.0, (y0 + y1) / 2.0))
    m.slab([(-1.9, 0.25, 2.94), (-0.9, 0.25, 2.94), (-0.9, 1.0, 3.21), (-1.9, 1.0, 3.21)], 0.03, "canvas_green")
    m.slab([(0.7, -0.2, 2.77), (1.5, -0.2, 2.77), (1.5, 0.5, 3.03), (0.7, 0.5, 3.03)], 0.03, "canvas_green")
    # An awning over the opening.
    m.slab([(-1.35, y0 - 0.1, 2.3), (1.35, y0 - 0.1, 2.3), (1.35, -1.35, 2.02), (-1.35, -1.35, 2.02)], 0.04,
           "canvas_green")
    for x in (-1.28, 1.28):
        m.pole((x, -1.28, 0.0), (x, -1.28, 2.0), 0.045, "wood_dark")
    # Inside: the map table, a radio set on a shelf and a lamp.
    m.table((0.0, 0.9, 0.07), (1.5, 0.9), 0.85)
    m.box((1.2, 0.7, 0.015), (0.0, 0.9, 0.93), "canvas_white", rot=(0.0, 0.0, 4.0))
    for x, y in ((-0.3, 1.0), (0.2, 0.75), (0.35, 1.1)):
        m.box((0.06, 0.06, 0.07), (x, y, 0.965), "red")
    m.table((-1.85, 1.9, 0.07), (0.9, 0.5), 0.8, "wood", "wood_dark")
    m.box((0.5, 0.3, 0.3), (-1.85, 1.9, 1.02), "army")
    m.box((0.3, 0.02, 0.12), (-1.85, 1.74, 1.05), "iron")
    m.box((0.12, 0.12, 0.18), (0.0, 0.9, 2.1), "lamp")
    m.pole((0.0, 0.9, 2.2), (0.0, 0.9, 2.9), 0.01, "iron", sides=4)
    # The antenna mast by the left corner, with the flag below the aerials.
    mast = (x0 - 0.12, y0 - 0.12)
    m.pole((mast[0], mast[1], 0.0), (mast[0], mast[1], 6.2), 0.05, "sheet_dark", top=0.03)
    for height, reach in ((5.9, 0.5), (5.5, 0.4), (5.1, 0.3)):
        m.pole((mast[0], mast[1] - reach, height), (mast[0], mast[1] + reach, height), 0.015, "iron", sides=4)
    for end in ((x0 + 1.6, y1 - 1.3, 3.2), (mast[0] + 0.1, -2.6, 0.0)):
        m.pole((mast[0], mast[1], 4.8), end, 0.01, "iron", sides=4)
    m.hull([(mast[0], mast[1] - 0.01, 4.6), (mast[0], mast[1] + 0.01, 4.6), (mast[0], mast[1], 4.15),
            (mast[0] + 0.7, mast[1] - 0.01, 4.5), (mast[0] + 0.7, mast[1] + 0.01, 4.5), (mast[0] + 0.6, mast[1], 4.2)],
           "red")
    # The alarm bell on its own frame.
    for x in (1.95, 2.65):
        m.box((0.11, 0.11, 2.2), (x, -2.1, 1.1), "wood_dark")
    m.box((0.95, 0.13, 0.12), (2.3, -2.1, 2.2), "wood_dark")
    m.cyl(0.2, 0.3, (2.3, -2.1, 1.85), "hazard", sides=8, top=0.08)
    m.cyl(0.03, 0.14, (2.3, -2.1, 2.07), "iron", sides=5)
    m.pole((2.3, -2.1, 1.72), (2.3, -2.1, 1.2), 0.012, "rope", sides=4)
    stash(m, (1.85, -0.72, 0.0), 2)
    # The fire stays in front, with its seats.
    campfire(m, (-0.5, -1.95, 0.0), 0.5)
    m.log((-1.9, -2.3, 0.18), (-1.6, -1.0, 0.18), 0.18)
    m.log((0.45, -2.5, 0.18), (1.2, -1.5, 0.18), 0.18)
    m.barrel((-2.2, -0.6, 0.0), 0.27, 0.85, "rust_dark", lid="water")


def cladding(m, x0, x1, y0, y1, z0, z1, count, materials=("rust", "sheet", "rust_dark", "sheet_dark")):
    """Scrap sheets screwed onto the outside of the walls of a box."""
    for _ in range(count):
        w, h = m.rng.uniform(0.7, 1.2), m.rng.uniform(0.6, min(1.1, z1 - z0))
        up = m.rng.uniform(z0 + h / 2.0, z1 - h / 2.0)
        material = m.rng.choice(materials)
        side = m.rng.choice("FFLRB")
        if side in "FB":
            x = m.rng.uniform(x0 + w / 2.0, x1 - w / 2.0)
            if side == "F" and abs(x) < 0.7 + w / 2.0 and up - h / 2.0 < 2.4:
                continue
            m.box((w, 0.035, h), (x, y0 - 0.02 if side == "F" else y1 + 0.02, up), material)
        else:
            y = m.rng.uniform(y0 + w / 2.0, y1 - w / 2.0)
            m.box((0.035, w, h), (x0 - 0.02 if side == "L" else x1 + 0.02, y, up), material)


def camp_center_3(m):
    m.block((-2.5, -0.55, 0.0), (2.5, 2.75, 0.2), "concrete")
    # Ground storey of heavy timber with a steel door.
    x0, x1, y0, y1 = -2.28, 2.28, -0.4, 2.6
    for a, b, door in (((x0, y0), (x1, y0), (x1 - 0.65, x1 + 0.65, 2.35)), ((x1, y0), (x1, y1), None),
                       ((x1, y1), (x0, y1), None), ((x0, y1), (x0, y0), None)):
        m.wall(a, b, 0.2, 2.8, "wood", "solid", thick=0.16, door=door)
    m.posts([(x0, y0), (x1, y0), (x0, y1), (x1, y1), (-0.75, y0), (0.75, y0)], 2.6, 0.22, "wood_dark", z0=0.2)
    m.box((1.7, 0.24, 0.2), (0.0, y0, 2.45), "wood_dark")
    m.box((1.2, 0.07, 2.12), (0.0, y0 + 0.02, 1.27), "sheet_dark")
    for z in (0.6, 1.3, 2.0):
        m.box((1.22, 0.09, 0.1), (0.0, y0 + 0.02, z), "iron")
    m.box((0.1, 0.06, 0.2), (0.42, y0 - 0.04, 1.3), "hazard")
    cladding(m, x0 - 0.08, x1 + 0.08, y0 - 0.08, y1 + 0.08, 0.25, 2.7, 12)
    # The upper storey juts out, with firing slits.
    u0, u1, v0, v1 = -2.45, 2.45, -0.58, 2.72
    m.block((u0 - 0.05, v0 - 0.05, 2.8), (u1 + 0.05, v1 + 0.03, 2.98), "wood_dark")
    m.block((u0, v0, 2.98), (u1, v1, 5.0), "wood")
    m.posts([(u0, v0), (u1, v0), (u0, v1 - 0.03), (u1, v1 - 0.03), (0.0, v0)], 2.05, 0.2, "wood_dark", z0=2.98)
    cladding(m, u0, u1, v0, v1, 3.0, 4.95, 10)
    for x in (-1.5, -0.6, 0.6, 1.5):
        m.box((0.55, 0.05, 0.16), (x, v0 - 0.03, 4.15), "dark")
        m.box((0.67, 0.07, 0.05), (x, v0 - 0.03, 4.03), "iron")
    for y in (0.3, 1.8):
        for x in (u0 - 0.03, u1 + 0.03):
            m.box((0.05, 0.55, 0.16), (x, y, 4.15), "dark")
    # The roof is the lookout: a deck with a parapet, sandbags to the front and a canopy over the back.
    m.block((u0 - 0.1, v0 - 0.1, 5.0), (u1 + 0.1, v1 + 0.05, 5.14), "wood_dark")
    for a, b in (((u0, v0), (u0, v1)), ((u0, v1), (u1, v1)), ((u1, v1), (u1, v0))):
        m.wall(a, b, 5.14, 5.75, ["wood", "wood_grey", "rust", "sheet_dark"], "planks", step=0.42, thick=0.07,
               jitter=0.04)
    m.sandbags((u0 + 0.05, v0 + 0.1), (u1 - 0.05, v0 + 0.1), rows=3, z=5.14)
    canopy = [(u0 + 0.1, 0.9), (u1 - 0.1, 0.9), (u0 + 0.1, v1 - 0.1), (u1 - 0.1, v1 - 0.1)]
    m.posts(canopy, 2.1, 0.12, "wood_dark", z0=5.14)
    m.shed_roof(u0 - 0.1, u1 + 0.1, 0.65, v1 + 0.05, 7.42, 7.18, "sheet_dark", thick=0.07)
    m.slab([(-1.2, 1.0, 7.4), (-0.2, 1.0, 7.4), (-0.2, 1.9, 7.28), (-1.2, 1.9, 7.28)], 0.03, "rust")
    flag(m, (u1 - 0.15, v0 + 0.5, 5.14), 3.3, "sheet_dark", 0.04, (0.9, 0.55), way=-1.0)
    m.pole((u0 + 0.2, v1 - 0.2, 7.2), (u0 + 0.2, v1 - 0.2, 9.0), 0.03, "iron", top=0.012)
    for height in (8.3, 8.7):
        m.pole((u0 - 0.1, v1 - 0.2, height), (u0 + 0.5, v1 - 0.2, height), 0.012, "iron", sides=4)
    # Floodlights on the corners, a ladder up the right wall, an awning over the door.
    for x in (u0 + 0.1, u1 - 0.1):
        m.box((0.3, 0.2, 0.24), (x, v0 - 0.12, 4.85), "iron", rot=(-25.0, 0.0, 0.0))
        m.box((0.24, 0.03, 0.18), (x, v0 - 0.22, 4.8), "lamp", rot=(-25.0, 0.0, 0.0))
    for y in (0.6, 2.2):
        m.box((0.2, 0.3, 0.24), (u1 + 0.12, y, 4.85), "iron", rot=(0.0, 25.0, 0.0))
        m.box((0.03, 0.24, 0.18), (u1 + 0.22, y, 4.8), "lamp", rot=(0.0, 25.0, 0.0))
        m.box((0.2, 0.3, 0.24), (u0 - 0.12, y, 4.85), "iron", rot=(0.0, -25.0, 0.0))
        m.box((0.03, 0.24, 0.18), (u0 - 0.22, y, 4.8), "lamp", rot=(0.0, -25.0, 0.0))
    m.ladder_side = (0.0, 1.0, 0.0)
    m.ladder((u1 + 0.2, 1.2, 0.0), (u1 + 0.2, 1.2, 5.9), 0.45, "sheet_dark", 0.045)
    m.slab([(-1.0, y0 - 0.05, 2.75), (1.0, y0 - 0.05, 2.75), (1.0, -1.3, 2.5), (-1.0, -1.3, 2.5)], 0.05, "rust")
    for x in (-0.95, 0.95):
        m.beam((x, y0 - 0.1, 2.0), (x, -1.25, 2.45), 0.06, "wood_dark")
    # The yard: sandbag walls either side of the way in, the fire and the stash.
    for side in (-1.0, 1.0):
        m.sandbags((side * 2.7, -2.5), (side * 0.9, -2.5), rows=4)
        m.sandbags((side * 2.62, -2.2), (side * 2.62, -0.9), rows=3)
    campfire(m, (-1.55, -1.45, 0.0), 0.42)
    stash(m, (1.5, -1.05, 0.0), 3)


build_sheet(result, "camp_center", [("camp_center_1", 6.0, camp_center_1), ("camp_center_2", 6.0, camp_center_2),
                                    ("camp_center_3", 6.0, camp_center_3)], views=(25.0, 205.0), zoom=1.8, size=(1600, 800))
