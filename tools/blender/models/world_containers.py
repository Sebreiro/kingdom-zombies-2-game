"""Loot containers: the things a player opens. Each faces the front (-Y) with its latches or door.

Writes containers/*.glb.
"""

import importlib

import kz
import kz_world

importlib.reload(kz_world)
from kz_world import Model

result = {}
SMALL = (480, 360)


def plus_mark(m, x, y, z, size, facing="front"):
    """The medical mark of this game: a plain teal plus on a white square."""
    if facing == "front":
        m.box((size, 0.012, size), (x, y, z), "med_white")
        m.box((size * 0.7, 0.02, size * 0.24), (x, y - 0.002, z), "med_mark")
        m.box((size * 0.24, 0.02, size * 0.7), (x, y - 0.002, z), "med_mark")
    else:
        m.box((size, size, 0.012), (x, y, z), "med_white")
        m.box((size * 0.7, size * 0.24, 0.02), (x, y, z + 0.002), "med_mark")
        m.box((size * 0.24, size * 0.7, 0.02), (x, y, z + 0.002), "med_mark")


def crate_wood():
    """1.0 x 0.6 x 0.5 m: boards in a frame of darker battens."""
    m = Model("crate_wood", "containers")
    m.box((0.96, 0.56, 0.47), (0.0, 0.0, 0.245), "plank")
    for x in (-0.47, 0.47):
        for y in (-0.27, 0.27):
            m.box((0.06, 0.06, 0.5), (x, y, 0.25), "wood_dark")
    for z in (0.04, 0.46):
        for y in (-0.275, 0.275):
            m.box((1.0, 0.05, 0.08), (0.0, y, z), "wood_dark")
        for x in (-0.475, 0.475):
            m.box((0.05, 0.6, 0.08), (x, 0.0, z), "wood_dark")
    for x in (-0.24, 0.0, 0.24):
        m.box((0.2, 0.58, 0.03), (x, 0.0, 0.49), "wood_old")
    m.box((0.05, 0.03, 0.44), (0.1, -0.285, 0.25), "wood_dark", rot=(0.0, 58.0, 0.0))
    return m.finish(size=SMALL)


def weapon_box():
    """1.2 x 0.5 x 0.35 m: a green case with two latches at the front and a rope handle at each end."""
    m = Model("weapon_box", "containers")
    m.box((1.2, 0.5, 0.23), (0.0, 0.0, 0.115), "paint_green")
    m.box((1.2, 0.5, 0.11), (0.0, 0.0, 0.295), "paint_green")
    m.box((1.21, 0.51, 0.015), (0.0, 0.0, 0.236), "dark")
    for x in (-0.38, 0.38):
        m.box((1.0 / 14.0, 0.52, 0.36), (x, 0.0, 0.18), "canvas_dark")
        m.box((0.09, 0.03, 0.12), (x, -0.262, 0.24), "metal_light")
        m.box((0.05, 0.04, 0.04), (x, -0.27, 0.2), "metal_dark")
    for side in (-1, 1):
        m.box((0.03, 0.2, 0.03), (side * 0.63, 0.0, 0.2), "rope")
        for y in (-0.1, 0.1):
            m.box((0.05, 0.04, 0.06), (side * 0.61, y, 0.21), "metal_dark")
    # A pale stripe where a stencil would be: no writing.
    m.box((0.3, 0.012, 0.07), (0.0, -0.252, 0.11), "paint_yellow")
    return m.finish(size=SMALL)


def toolbox():
    """0.5 x 0.25 x 0.25 m: a red steel box with a sloped lid and a carrying handle."""
    m = Model("toolbox", "containers")
    m.box((0.5, 0.25, 0.15), (0.0, 0.0, 0.075), "paint_red")
    m.hexa((-0.25, -0.125, 0.25, 0.125), (-0.24, -0.07, 0.24, 0.07), 0.15, 0.225, "paint_red")
    m.box((0.505, 0.255, 0.012), (0.0, 0.0, 0.15), "dark")
    for x in (-0.15, 0.15):
        m.box((0.05, 0.02, 0.07), (x, -0.13, 0.14), "metal_light")
    for x in (-0.11, 0.11):
        m.box((0.02, 0.03, 0.045), (x, 0.0, 0.235), "metal_dark")
    m.box((0.26, 0.035, 0.022), (0.0, 0.0, 0.252), "metal_dark")
    m.box((0.12, 0.012, 0.05), (0.14, -0.126, 0.06), "rust")
    return m.finish(size=SMALL)


def medbag():
    """0.45 x 0.3 x 0.3 m: a soft orange bag with the plus mark on its front."""
    m = Model("medbag", "containers")
    m.hexa((-0.225, -0.15, 0.225, 0.15), (-0.2, -0.11, 0.2, 0.11), 0.0, 0.27, "med_case")
    m.box((0.38, 0.05, 0.02), (0.0, 0.0, 0.275), "dark")
    for x in (-0.12, 0.12):
        m.box((0.03, 0.035, 0.07), (x, 0.0, 0.29), "strap")
    m.box((0.27, 0.035, 0.025), (0.0, 0.0, 0.325), "strap")
    for side in (-1, 1):
        m.box((0.03, 0.16, 0.14), (side * 0.218, 0.0, 0.11), "cloth_red", rot=(0.0, side * 5.3, 0.0))
    plus_mark(m, 0.0, -0.136, 0.14, 0.15)
    return m.finish(size=SMALL)


def duffle_bag():
    """0.7 x 0.35 x 0.3 m: an olive bag lying on its side, two straps around it and a pair of handles."""
    m = Model("duffle_bag", "containers")
    body = m.cyl(0.16, 0.66, (0.0, 0.0, 0.15), "canvas", axis="X", sides=8)
    body.scale = (0.94, 1.08, 1.0)
    for side in (-1, 1):
        cap = m.cyl(0.13, 0.04, (side * 0.33, 0.0, 0.15), "canvas_dark", axis="X", sides=8)
        cap.scale = (0.94, 1.08, 1.0)
        band = m.cyl(0.165, 0.05, (side * 0.17, 0.0, 0.15), "strap", axis="X", sides=8)
        band.scale = (0.94, 1.08, 1.0)
        m.box((0.03, 0.03, 0.06), (side * 0.17, 0.0, 0.33), "strap")
    m.box((0.37, 0.03, 0.02), (0.0, 0.0, 0.36), "strap")
    m.box((0.5, 0.02, 0.012), (0.0, -0.06, 0.298), "dark", rot=(22.0, 0.0, 0.0))
    return m.finish(size=SMALL)


def cabinet():
    """0.5 x 0.6 x 1.3 m: a steel filing cabinet of four drawers, the second one pulled out a little."""
    m = Model("cabinet", "containers")
    m.box((0.5, 0.57, 1.3), (0.0, 0.015, 0.65), "canvas_grey")
    for index in range(4):
        z = 0.18 + 0.31 * index
        out = 0.09 if index == 2 else 0.0
        m.box((0.44, 0.03 + out, 0.27), (0.0, -0.285 - out / 2.0, z), "metal_light")
        m.box((0.2, 0.025, 0.03), (0.0, -0.31 - out, z + 0.06), "metal_dark")
        m.box((0.1, 0.01, 0.05), (0.0, -0.302 - out, z - 0.05), "paper")
    m.box((0.2, 0.012, 0.3), (-0.251, 0.1, 0.4), "rust", rot=(0.0, 0.0, 90.0))
    return m.finish(size=SMALL)


def safe():
    """0.5 x 0.5 x 0.6 m: a dark steel safe, the door with a dial and a lever at the front."""
    m = Model("safe", "containers")
    m.box((0.5, 0.46, 0.56), (0.0, 0.02, 0.32), "metal_dark")
    for x in (-0.19, 0.19):
        for y in (-0.14, 0.18):
            m.box((0.08, 0.08, 0.04), (x, y, 0.02), "dark")
    m.box((0.42, 0.04, 0.48), (0.0, -0.23, 0.32), "metal")
    m.cyl(0.07, 0.035, (-0.04, -0.262, 0.4), "metal_light", axis="Y", sides=10)
    m.cyl(0.03, 0.05, (-0.04, -0.27, 0.4), "dark", axis="Y", sides=8)
    m.box((0.14, 0.03, 0.035), (0.03, -0.262, 0.24), "metal_light", rot=(0.0, 25.0, 0.0))
    for z in (0.17, 0.47):
        m.box((0.035, 0.05, 0.09), (0.215, -0.24, z), "dark")
    return m.finish(size=SMALL)


def ground_bag():
    """A small tied sack, about 0.35 m wide: what dropped items lie in."""
    m = Model("ground_bag", "containers")
    m.blob(0.18, (0.0, 0.0, 0.14), "canvas_tan", scale=(1.0, 0.92, 0.9), detail=2, jitter=0.1, seed=6,
           floor=-0.14)
    m.cyl(0.05, 0.07, (0.01, 0.0, 0.305), "canvas_tan", sides=7, top=0.035)
    m.cyl(0.045, 0.025, (0.01, 0.0, 0.3), "rope", sides=7)
    m.cyl(0.035, 0.07, (0.01, 0.0, 0.355), "canvas_tan", sides=7, top=0.075)
    return m.finish(size=SMALL)


builds = (crate_wood, weapon_box, toolbox, medbag, duffle_bag, cabinet, safe, ground_bag)
for build in builds:
    result[build.__name__] = build()
kz_world.sheet([build.__name__ for build in builds], "sheet_containers", 4)
result["suffixed"] = [name for entry in result.values() for name in entry["nodes"] if "." in name]
