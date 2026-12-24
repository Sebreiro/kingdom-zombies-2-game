"""Housing: tent_1 (ridge tent), tent_2 (plank shack), tent_3 (log cabin). Footprint 4 x 4 m, door at -Y."""

import importlib

import kz_buildings

importlib.reload(kz_buildings)
from kz_buildings import build_sheet

result = {}


def bedroll(m, at, colour="cloth_blue", length=0.6, axis="X"):
    m.cyl(0.11, length, at, colour, axis=axis, sides=8)
    for part in (-0.3, 0.3):
        offset = part * length
        spot = (at[0] + offset, at[1], at[2]) if axis == "X" else (at[0], at[1] + offset, at[2])
        m.cyl(0.115, 0.03, spot, "rope", axis=axis, sides=8)


def tent_1(m):
    front, back, top = -1.25, 1.45, 1.6
    m.box((2.5, 2.9, 0.03), (0.0, 0.1, 0.015), "canvas_green")
    m.prism(2.6, back - front, top, (0.0, (front + back) / 2.0, 0.02), "canvas")
    # The entrance: a dark opening with the two flaps tied back.
    m.hull([(-0.55, front - 0.012, 0.03), (0.55, front - 0.012, 0.03), (0.0, front - 0.012, 1.3),
            (-0.55, front + 0.05, 0.03), (0.55, front + 0.05, 0.03), (0.0, front + 0.05, 1.3)], "dark")
    for side in (-1.0, 1.0):
        m.hull([(side * 0.55, front - 0.02, 0.03), (side * 0.95, front - 0.02, 0.03), (side * 0.12, front - 0.02, 1.2),
                (side * 0.62, front - 0.09, 0.03), (side * 0.9, front - 0.09, 0.03), (side * 0.2, front - 0.06, 1.1)],
               "canvas_green")
    # A patch on the cloth and a ridge pole on two uprights.
    m.slab([(0.35, -0.3, 1.19), (0.35, 0.3, 1.19), (0.85, 0.3, 0.575), (0.85, -0.3, 0.575)], 0.03, "canvas_green")
    m.pole((0.0, front - 0.25, top + 0.03), (0.0, back + 0.25, top + 0.03), 0.035, "wood_dark")
    for y in (front - 0.18, back + 0.18):
        m.pole((0.0, y, 0.0), (0.0, y, top + 0.08), 0.035, "wood_dark")
    for y, peg_y in ((front - 0.18, -1.74), (back + 0.18, 1.76)):
        for side in (-1.0, 1.0):
            m.pole((0.0, y, top), (side * 1.0, peg_y, 0.02), 0.012, "rope", sides=4)
            m.pole((side * 1.0, peg_y, 0.0), (side * 1.03, peg_y, 0.16), 0.025, "wood", sides=5)
    for side in (-1.0, 1.0):
        for y in (-0.7, 0.9):
            m.pole((side * 1.3, y, 0.03), (side * 1.62, y, 0.02), 0.012, "rope", sides=4)
            m.pole((side * 1.62, y, 0.0), (side * 1.66, y, 0.15), 0.025, "wood", sides=5)
    bedroll(m, (-1.2, -1.55, 0.11), length=0.6)
    m.crate((1.15, -1.5, 0.0), (0.5, 0.4, 0.35))
    m.cyl(0.11, 0.2, (1.1, -1.5, 0.45), "iron", sides=8)


def tent_2(m):
    woods = ["wood", "wood", "wood_grey", "wood_light"]
    x0, x1, y0, y1 = m.room(3.0, 2.8, 2.2, woods, "planks", centre=(0.0, 0.1), door=0.9, door_x=-0.15,
                            door_height=1.9, back_height=1.85)
    m.block((x0, y0, 0.0), (x1, y1, 0.05), "wood_dark")
    m.posts([(x0, y0), (x1, y0)], 2.22, 0.13, "wood_dark")
    m.posts([(x0, y1), (x1, y1)], 1.87, 0.13, "wood_dark")
    # The side walls end level, so a wedge of planks fills up to the sloping roof.
    for x in (x0, x1):
        m.hull([(x - 0.04, y0, 1.84), (x + 0.04, y0, 1.84), (x - 0.04, y0, 2.2), (x + 0.04, y0, 2.2),
                (x - 0.04, y1, 1.84), (x + 0.04, y1, 1.84)], "wood_grey")
    # Door frame and a canvas curtain pulled to one side.
    for x in (-0.6, 0.3):
        m.box((0.09, 0.12, 1.95), (x, y0, 0.975), "wood_dark")
    m.box((1.0, 0.12, 0.1), (-0.15, y0, 1.95), "wood_dark")
    m.box((0.42, 0.03, 1.8), (0.06, y0 - 0.02, 0.98), "canvas", rot=(0.0, 0.0, 6.0))
    m.box((0.95, 0.4, 0.09), (-0.15, y0 - 0.26, 0.045), "wood_light")
    # Roof of rusty sheet, mended with scrap, on three rafters.
    m.shed_roof(-1.72, 1.72, -1.68, 1.76, 2.36, 1.92, "rust")
    m.patches(-1.6, 1.6, -1.5, 1.6, 2.335, 1.925, ["sheet", "rust_dark", "tarp_blue"], count=4)
    for x in (-1.2, 0.0, 1.2):
        m.beam((x, -1.62, 2.25), (x, 1.7, 1.83), 0.08, "wood_dark")
    for x, y in ((-0.9, -0.6), (0.7, 0.9)):
        m.ball(0.11, (x, y, 2.36 - 0.128 * (y + 1.68) + 0.04), "stone", scale=(1.2, 1.0, 0.6))
    m.window((x1 + 0.04, 0.2, 1.3), 0.6, 0.5, "R")
    m.box((0.5, 0.03, 0.55), (0.95, y0 - 0.045, 1.25), "sheet_dark")
    m.barrel((1.2, -1.52, 0.0), 0.25, 0.8, "rust_dark", lid="water")
    bedroll(m, (-1.3, -1.57, 0.11), "canvas_green", 0.55)


def tent_3(m):
    logs = ["bark", "wood_dark"]
    x0, x1, y0, y1 = -1.55, 1.55, -1.3, 1.5
    base, step, rows = 0.16, 0.22, 10
    top = base + step * rows
    m.stones(x0 - 0.12, x1 + 0.12, y0 - 0.12, y1 + 0.12, base)
    m.block((x0, y0, base), (x1, y1, base + 0.04), "wood_dark")
    door = (0.6, 1.5, base + 1.9)
    m.wall((x0, y0), (x1, y0), base, top, logs, "logs", step=step, door=door, overrun=0.16)
    m.wall((x1, y1), (x0, y1), base, top, logs, "logs", step=step, overrun=0.16)
    for x in (x0, x1):
        m.wall((x, y0), (x, y1), base + step / 2.0, top - step / 2.0, logs, "logs", step=step, overrun=0.16)
    m.gable_roof(x1 - x0 + 0.1, y1 - y0, 0.95, top - 0.05, "sheet_dark", gable="wood", overhang=0.16,
                 centre=(0.0, (y0 + y1) / 2.0))
    m.slab([(-0.05, -0.2, top + 0.95), (-0.05, 0.5, top + 0.95), (-0.75, 0.5, top + 0.55),
            (-0.75, -0.2, top + 0.55)], 0.03, "rust")
    # Door: a frame, a leaf standing open and a stone step.
    for x in (x0 + door[0], x0 + door[1]):
        m.box((0.1, 0.26, 1.95), (x, y0, base + 0.975), "wood_light")
    m.box((1.1, 0.26, 0.1), (x0 + (door[0] + door[1]) / 2.0, y0, base + 1.95), "wood_light")
    m.door_leaf((x0 + door[0] + 0.06, y0 + 0.13, base + 0.04), 0.8, 1.84, 72.0, "wood_light")
    m.block((x0 + door[0] - 0.1, y0 - 0.42, 0.0), (x0 + door[1] + 0.1, y0 - 0.1, 0.09), "stone_dark")
    # Windows with shutters, a stone chimney and a lamp by the door.
    m.window((0.75, y0 - 0.1, 1.4), 0.6, 0.55, "F", frame="wood_light")
    for x in (0.32, 1.18):
        m.box((0.2, 0.04, 0.6), (x, y0 - 0.13, 1.4), "wood")
    m.window((x0 - 0.1, 0.1, 1.4), 0.6, 0.55, "L", frame="wood_light")
    m.block((x1 - 0.02, 0.3, 0.0), (x1 + 0.23, 0.9, 2.2), "stone")
    m.block((x1 - 0.2, 0.38, 2.2), (x1 + 0.2, 0.82, 3.45), "stone")
    m.block((x1 - 0.24, 0.34, 3.45), (x1 + 0.24, 0.86, 3.55), "stone_dark")
    m.box((0.1, 0.1, 0.16), (x0 + door[1] + 0.2, y0 - 0.17, 1.95), "lamp")
    m.box((0.14, 0.14, 0.04), (x0 + door[1] + 0.2, y0 - 0.17, 2.05), "iron")
    m.log_pile((-1.05, -1.6, 0.0), length=0.9, radius=0.09, base=2)


build_sheet(result, "tent", [("tent_1", 4.0, tent_1), ("tent_2", 4.0, tent_2), ("tent_3", 4.0, tent_3)],
            views=(25.0, 205.0))
