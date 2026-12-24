"""Defences on a 2 x 2 m cell: wall_<level>_post and wall_<level>_arm, gate_1..3 and spike_trap_1..3.

A wall post stands at the centre of its cell. An arm reaches from the centre (y = 0) to the front edge
(y = -1), and the game turns one arm toward each neighbouring wall, so an arm looks the same from both sides.
A gate has its posts at x = -0.85 and 0.85 and its leaf is the node `door`, whose origin is the foot of its
hinge edge on the left post. Heights: 2.2 m, 2.8 m and 3.2 m.
"""

import importlib

import kz_buildings

importlib.reload(kz_buildings)
from kz_buildings import build_sheet

result = {}
POST = {"limits": (0.36, 0.36)}
ARM = {"limits": (0.36, 1.0)}
GATE = {"limits": (1.0, 0.5)}


def stake(m, x, y, radius, height, material=None, tip=0.3):
    """An upright log sharpened at the top."""
    material = material or m.rng.choice(["bark", "wood_dark", "bark"])
    m.cyl(radius, height - tip, (x, y, (height - tip) / 2.0), material, sides=7)
    m.cyl(radius, tip, (x, y, height - tip / 2.0), "wood_cut", sides=7, top=radius * 0.12)


def wall_1_post(m):
    stake(m, 0.0, 0.0, 0.17, 2.3)
    for sx, sy, height in ((-1, -1, 2.1), (1, -1, 2.0), (-1, 1, 2.05), (1, 1, 2.15)):
        stake(m, sx * 0.16, sy * 0.16, 0.14, height)
    for height in (0.55, 1.5):
        m.cyl(0.325, 0.07, (0.0, 0.0, height), "rope", sides=8)


def wall_1_arm(m):
    for index, height in enumerate((2.1, 2.2, 2.0, 2.15)):
        stake(m, m.rng.uniform(-0.02, 0.02), -0.125 - index * 0.25, 0.125, height)
    for height in (0.6, 1.55):
        for side in (-1.0, 1.0):
            m.pole((side * 0.16, 0.0, height), (side * 0.16, -1.0, height), 0.06, "wood_dark")
    for y in (-0.25, -0.75):
        m.box((0.47, 0.04, 0.04), (0.0, y, 1.55), "rope")


def wall_2_post(m):
    woods = ["wood", "wood_grey", "wood_light"]
    m.box((0.4, 0.4, 2.75), (0.0, 0.0, 1.375), "wood_dark")
    for a, b in (((-0.27, -0.27), (0.27, -0.27)), ((0.27, -0.27), (0.27, 0.27)), ((0.27, 0.27), (-0.27, 0.27)),
                 ((-0.27, 0.27), (-0.27, -0.27))):
        m.wall(a, b, 0.0, 2.7, woods, "planks", step=0.27, thick=0.07, jitter=0.08)
    m.box((0.68, 0.68, 0.08), (0.0, 0.0, 2.8 - 0.04), "wood_dark")
    for height in (0.5, 2.1):
        m.box((0.66, 0.66, 0.08), (0.0, 0.0, height), "iron")
    m.box((0.4, 0.03, 0.7), (0.0, -0.32, 1.3), "rust")
    m.box((0.03, 0.4, 0.6), (0.32, 0.0, 1.2), "sheet")
    m.box((0.4, 0.03, 0.6), (0.0, 0.32, 1.4), "sheet_dark")
    m.box((0.03, 0.4, 0.7), (-0.32, 0.0, 1.3), "rust_dark")


def wall_2_arm(m):
    woods = ["wood", "wood_grey", "wood_light", "wood"]
    for height in (0.5, 1.3, 2.1):
        m.box((0.14, 1.0, 0.14), (0.0, -0.5, height), "wood_dark")
    for side in (-1.0, 1.0):
        m.wall((side * 0.11, 0.0), (side * 0.11, -1.0), 0.0, 2.72, woods, "planks", step=0.25, thick=0.08, jitter=0.08)
    plates = (("rust", 0.5, 1.0), ("sheet", 0.55, 0.8), ("rust_dark", 0.45, 0.6), ("sheet_dark", 0.5, 0.9))
    for side, low in ((-1.0, 0.25), (1.0, 0.45)):
        for index in range(2):
            material, width, height = plates[(index + (0 if side < 0 else 2)) % 4]
            m.box((0.03, width, height), (side * 0.165, -0.27 - index * 0.46, low + height / 2.0 + index * 0.75),
                  material)
    for y in (-0.2, -0.8):
        m.box((0.42, 0.05, 0.08), (0.0, y, 2.45), "iron")
    m.pole((0.0, 0.0, 2.77), (0.0, -1.0, 2.77), 0.012, "iron", sides=4)
    for y in (-0.15, -0.4, -0.65, -0.9):
        m.box((0.1, 0.012, 0.012), (0.0, y, 2.77), "iron", rot=(0.0, 0.0, 40.0))


def wall_3_post(m):
    m.box((0.68, 0.68, 0.3), (0.0, 0.0, 0.15), "concrete_dark")
    m.box((0.56, 0.56, 2.8), (0.0, 0.0, 1.7), "concrete")
    m.box((0.66, 0.66, 0.1), (0.0, 0.0, 3.15), "steel")
    for sx in (-1.0, 1.0):
        for sy in (-1.0, 1.0):
            m.box((0.07, 0.07, 2.6), (sx * 0.27, sy * 0.27, 1.75), "iron")
    for height in (1.0, 2.4):
        m.box((0.6, 0.6, 0.1), (0.0, 0.0, height), "iron")


def wall_3_arm(m):
    m.box((0.56, 1.0, 0.3), (0.0, -0.5, 0.15), "concrete_dark")
    m.box((0.38, 1.0, 2.6), (0.0, -0.5, 1.6), "concrete")
    m.box((0.46, 1.0, 0.1), (0.0, -0.5, 2.95), "steel")
    for side in (-1.0, 1.0):
        m.box((0.03, 0.8, 1.1), (side * 0.2, -0.5, 1.15), "sheet_dark")
        m.box((0.05, 0.9, 0.08), (side * 0.2, -0.5, 1.75), "iron")
        m.box((0.05, 0.9, 0.08), (side * 0.2, -0.5, 0.55), "iron")
        m.box((0.02, 1.0, 0.03), (side * 0.19, -0.5, 2.5), "concrete_dark")
    for y in (-0.1, -0.3, -0.5, -0.7, -0.9):
        m.cyl(0.045, 0.2, (0.0, y, 3.1), "steel", sides=5, top=0.0)
        for side in (-1.0, 1.0):
            m.cyl(0.03, 0.16, (side * 0.15, y, 3.06), "steel", sides=4, top=0.0, rot=(0.0, side * 35.0, 0.0))


def gate_1(m):
    for side in (-1.0, 1.0):
        stake(m, side * 0.85, 0.0, 0.14, 2.45)
        m.cyl(0.16, 0.06, (side * 0.85, 0.0, 2.0), "rope", sides=7)
    m.pole((-1.0, 0.0, 2.12), (1.0, 0.0, 2.12), 0.08, "wood_dark")
    with m.node("door", (-0.69, 0.0, 0.0)):
        for index in range(6):
            x = -0.575 + index * 0.23
            stake(m, x, 0.0, 0.11, m.rng.uniform(1.85, 2.0), tip=0.22)
        for height in (0.45, 1.5):
            m.box((1.38, 0.06, 0.1), (0.0, -0.11, height), "wood_light")
            m.box((1.38, 0.06, 0.1), (0.0, 0.11, height), "wood_light")
        m.beam((-0.6, -0.11, 0.5), (0.6, -0.11, 1.45), 0.05, "wood_light", width=0.1)
        m.box((0.06, 0.1, 0.25), (0.55, -0.16, 1.0), "rope")


def gate_2(m):
    woods = ["wood", "wood_grey", "wood_light"]
    for side in (-1.0, 1.0):
        m.box((0.3, 0.34, 2.9), (side * 0.85, 0.0, 1.45), "wood_dark")
        m.box((0.32, 0.03, 0.9), (side * 0.85, -0.18, 1.0), "rust")
        m.box((0.32, 0.03, 0.7), (side * 0.85, 0.18, 1.3), "sheet")
        for height in (0.4, 2.3):
            m.box((0.32, 0.38, 0.08), (side * 0.85, 0.0, height), "iron")
    m.box((2.0, 0.3, 0.26), (0.0, 0.0, 2.67), "wood_dark")
    m.box((1.5, 0.36, 0.05), (0.0, 0.0, 2.825), "sheet_dark")
    with m.node("door", (-0.69, 0.0, 0.0)):
        m.wall((-0.69, 0.0), (0.69, 0.0), 0.06, 2.48, woods, "planks", step=0.23, thick=0.09, jitter=0.03)
        for height in (0.45, 1.3, 2.15):
            m.box((1.38, 0.15, 0.1), (0.0, 0.0, height), "iron")
        m.box((0.75, 0.03, 0.7), (-0.25, -0.06, 0.9), "rust")
        m.box((0.6, 0.03, 0.55), (0.3, -0.06, 1.75), "sheet")
        m.box((0.7, 0.03, 0.6), (0.2, 0.06, 0.9), "sheet_dark")
        m.box((0.6, 0.03, 0.5), (-0.3, 0.06, 1.75), "rust_dark")
        m.box((0.08, 0.2, 0.3), (0.55, 0.0, 1.05), "iron")


def gate_3(m):
    for side in (-1.0, 1.0):
        m.box((0.34, 0.6, 0.3), (side * 0.83, 0.0, 0.15), "concrete_dark")
        m.box((0.3, 0.5, 2.85), (side * 0.85, 0.0, 1.725), "concrete")
        m.box((0.32, 0.54, 0.08), (side * 0.84, 0.0, 3.16), "steel")
        for sy in (-1.0, 1.0):
            m.box((0.06, 0.06, 2.6), (side * 0.72, sy * 0.24, 1.7), "iron")
    m.box((2.0, 0.34, 0.3), (0.0, 0.0, 2.95), "steel")
    for index in range(7):
        for sy in (-1.0, 1.0):
            m.box((0.2, 0.02, 0.2), (-0.6 + index * 0.2, sy * 0.175, 2.95), "hazard" if index % 2 == 0 else "dark")
    m.box((0.14, 0.14, 0.14), (0.0, 0.0, 3.17), "ember")
    with m.node("door", (-0.69, 0.0, 0.0)):
        m.box((1.38, 0.08, 2.7), (0.0, 0.0, 1.41), "sheet_dark")
        for x in (-0.65, 0.65):
            m.box((0.08, 0.14, 2.7), (x, 0.0, 1.41), "iron")
        for height in (0.1, 0.9, 1.9, 2.72):
            m.box((1.38, 0.14, 0.09), (0.0, 0.0, height), "iron")
        for sy in (-1.0, 1.0):
            m.box((0.4, 0.02, 0.1), (0.0, sy * 0.045, 1.6), "dark")
            for index in range(5):
                m.box((0.22, 0.02, 0.22), (-0.44 + index * 0.22, sy * 0.045, 0.5),
                      "hazard" if index % 2 == 0 else "dark")
        m.box((0.08, 0.22, 0.35), (0.52, 0.0, 1.2), "steel")


def frise(m, beam, spike, spikes, reach=0.5, height=0.74, radius=0.045, tip=None):
    """A beam along X with sharpened bars driven through it to both sides: a cheval de frise."""
    m.pole((-0.76, 0.0, 0.37), (0.76, 0.0, 0.37), 0.075, beam, sides=7)
    for index in range(spikes):
        x = -0.62 + index * 1.24 / (spikes - 1)
        side = 1.0 if index % 2 == 0 else -1.0
        foot, top = (x, side * reach, 0.0), (x, -side * reach * 0.95, height)
        mid = tuple(foot[i] + (top[i] - foot[i]) * 0.72 for i in range(3))
        m.pole(foot, mid, radius, spike, sides=5)
        m.pole(mid, top, radius, tip or spike, sides=5, top=0.004)


def spike_trap_1(m):
    frise(m, "bark", "wood", 7, tip="wood_cut")
    for x, y in ((-0.6, -0.62), (0.1, -0.64), (0.62, -0.6), (-0.3, 0.64), (0.45, 0.62)):
        m.pole((x, y, 0.0), (x * 1.08, y * 1.14, 0.42), 0.04, "wood", sides=5)
        m.pole((x * 1.08, y * 1.14, 0.42), (x * 1.1, y * 1.17, 0.52), 0.04, "wood_cut", sides=5, top=0.004)


def spike_trap_2(m):
    frise(m, "bark", "wood", 9, tip="wood_cut")
    for x in (-0.7, 0.7):
        for y in (-0.6, 0.6):
            m.pole((x, y, 0.0), (x, y, 0.62), 0.045, "wood_dark", sides=5)
    # Barbed wire strung between the corner pegs and across the points.
    wires = [((-0.7, -0.6, 0.55), (0.7, -0.6, 0.55)), ((-0.7, 0.6, 0.55), (0.7, 0.6, 0.55)),
             ((-0.7, -0.6, 0.3), (0.7, -0.6, 0.3)), ((-0.7, 0.6, 0.3), (0.7, 0.6, 0.3)),
             ((-0.7, -0.6, 0.55), (-0.7, 0.6, 0.55)), ((0.7, -0.6, 0.55), (0.7, 0.6, 0.55)),
             ((-0.7, -0.6, 0.55), (0.7, 0.6, 0.3)), ((0.7, -0.6, 0.55), (-0.7, 0.6, 0.3))]
    for a, b in wires:
        m.pole(a, b, 0.01, "iron", sides=4)
        for part in (0.2, 0.4, 0.6, 0.8):
            spot = tuple(a[i] + (b[i] - a[i]) * part for i in range(3))
            m.box((0.07, 0.012, 0.012), spot, "iron", rot=(0.0, 45.0, 45.0))


def spike_trap_3(m):
    m.box((1.56, 1.56, 0.05), (0.0, 0.0, 0.025), "iron")
    for index in range(6):
        for y in (-0.74, 0.74):
            m.box((0.26, 0.08, 0.06), (-0.65 + index * 0.26, y, 0.035), "hazard" if index % 2 == 0 else "dark")
    frise(m, "iron", "steel", 9, radius=0.035)
    for x in (-0.6, -0.2, 0.2, 0.6):
        for y in (-0.55, -0.28, 0.28, 0.55):
            m.cyl(0.05, m.rng.uniform(0.28, 0.4), (x + m.rng.uniform(-0.04, 0.04), y, 0.2), "steel", sides=5, top=0.0)
    for x in (-0.76, 0.76):
        m.box((0.06, 0.3, 0.42), (x, 0.0, 0.21), "iron")


build_sheet(result, "wall", [("wall_1_post", 2.0, wall_1_post, POST), ("wall_1_arm", 2.0, wall_1_arm, ARM),
                             ("wall_2_post", 2.0, wall_2_post, POST), ("wall_2_arm", 2.0, wall_2_arm, ARM),
                             ("wall_3_post", 2.0, wall_3_post, POST), ("wall_3_arm", 2.0, wall_3_arm, ARM)],
            spacing=1.6, views=(35.0,), zoom=1.25, size=(1500, 760))
build_sheet(result, "gate", [("gate_1", 2.0, gate_1, GATE), ("gate_2", 2.0, gate_2, GATE), ("gate_3", 2.0, gate_3, GATE)],
            spacing=2.6, views=(25.0,), zoom=1.3, size=(1500, 760))
build_sheet(result, "spike_trap", [("spike_trap_1", 2.0, spike_trap_1, {"max_height": 0.8}),
                                   ("spike_trap_2", 2.0, spike_trap_2, {"max_height": 0.8}),
                                   ("spike_trap_3", 2.0, spike_trap_3, {"max_height": 0.8})],
            spacing=2.4, views=(25.0,), zoom=1.2, elevation=30.0, size=(1500, 560))
