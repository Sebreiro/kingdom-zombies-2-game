"""Farm: farm_1 (small fenced plot), farm_2 (rows with a scarecrow), farm_3 (greenhouse and rows). 6 x 6 m."""

import importlib

import kz_buildings

importlib.reload(kz_buildings)
from kz_buildings import build_sheet

result = {}


def bed(m, x, y0, y1, width=0.5, height=0.15):
    """A ridge of earth running front to back."""
    half, top = width / 2.0, width / 4.0
    m.hull([(x - half, y0, 0.0), (x + half, y0, 0.0), (x - top, y0 + 0.08, height), (x + top, y0 + 0.08, height),
            (x - half, y1, 0.0), (x + half, y1, 0.0), (x - top, y1 - 0.08, height), (x + top, y1 - 0.08, height)],
           "soil")


def sprout(m, x, y, z):
    m.cyl(0.07, m.rng.uniform(0.16, 0.26), (x, y, z + 0.1), m.rng.choice(["leaf", "leaf_dark"]), sides=5, top=0.0)


def cabbage(m, x, y, z):
    size = m.rng.uniform(0.85, 1.15)
    m.cyl(0.17 * size, 0.14 * size, (x, y, z + 0.06 * size), "leaf_dark", sides=6, top=0.1 * size)
    m.cyl(0.1 * size, 0.1 * size, (x, y, z + 0.16 * size), "leaf", sides=6, top=0.05 * size)


def corn(m, x, y, z):
    tall = m.rng.uniform(1.0, 1.35)
    m.pole((x, y, z), (x, y, z + tall), 0.025, "leaf_dark", sides=4)
    for part, turn in ((0.35, 20.0), (0.55, 140.0), (0.75, 260.0)):
        m.box((0.4, 0.07, 0.02), (x, y, z + tall * part), "leaf", rot=(0.0, 28.0, turn + m.rng.uniform(-30.0, 30.0)))
    m.cyl(0.035, 0.16, (x + 0.05, y, z + tall * 0.6), "crop_yellow", sides=5)
    m.cyl(0.03, 0.14, (x, y, z + tall + 0.05), "crop_yellow", sides=4, top=0.0)


def bush(m, x, y, z):
    m.cyl(0.19, 0.5, (x, y, z + 0.25), "leaf", sides=6, top=0.1)
    m.pole((x, y, z), (x, y, z + 0.75), 0.015, "wood_light", sides=4)
    for dx, dy, up in ((0.13, 0.05, 0.3), (-0.1, -0.1, 0.2), (0.0, 0.14, 0.42)):
        m.box((0.07, 0.07, 0.07), (x + dx, y + dy, z + up), "red")


def row(m, x, y0, y1, plant, pitch=0.5):
    bed(m, x, y0, y1)
    y = y0 + 0.25
    while y < y1 - 0.15:
        plant(m, x + m.rng.uniform(-0.03, 0.03), y, 0.13)
        y += pitch


def fence_ring(m, x0, x1, y0, y1, gap=(-0.7, 0.7), height=0.95, material="wood", rails=2):
    """A fence around a rectangle, open across `gap` at the front."""
    m.fence((x0, y0), (gap[0], y0), height, material, rails=rails)
    m.fence((gap[1], y0), (x1, y0), height, material, rails=rails)
    m.fence((x1, y0), (x1, y1), height, material, rails=rails)
    m.fence((x1, y1), (x0, y1), height, material, rails=rails)
    m.fence((x0, y1), (x0, y0), height, material, rails=rails)


def spade(m, x, y, lean=8.0):
    m.box((0.035, 0.035, 1.1), (x, y, 0.7), "wood_light", rot=(lean, 0.0, 0.0))
    m.box((0.18, 0.02, 0.26), (x, y + 0.02, 0.14), "iron", rot=(lean, 0.0, 0.0))


def scarecrow(m, x, y):
    m.pole((x, y, 0.0), (x, y, 1.95), 0.04, "wood_dark")
    m.pole((x - 0.75, y, 1.5), (x + 0.75, y, 1.5), 0.035, "wood_dark")
    m.box((0.5, 0.22, 0.65), (x, y, 1.3), "cloth_blue")
    for side in (-1.0, 1.0):
        m.box((0.45, 0.16, 0.16), (x + side * 0.45, y, 1.5), "cloth_blue")
        m.cyl(0.07, 0.2, (x + side * 0.76, y, 1.5), "straw", axis="X", sides=5, top=0.02 if side > 0 else None)
    m.box((0.4, 0.2, 0.3), (x, y, 0.9), "rust_dark")
    m.cyl(0.17, 0.3, (x, y, 1.8), "straw", sides=7, top=0.14)
    m.cyl(0.3, 0.03, (x, y, 1.95), "wood_dark", sides=8)
    m.cyl(0.16, 0.2, (x, y, 2.05), "wood_dark", sides=8, top=0.1)
    for dx in (-0.06, 0.06):
        m.box((0.035, 0.02, 0.035), (x + dx, y - 0.165, 1.82), "dark")


def farm_1(m):
    m.block((-2.1, -1.5, 0.0), (2.1, 1.9, 0.04), "soil_dark")
    for index, x in enumerate((-1.5, -0.5, 0.5, 1.5)):
        row(m, x, -1.35, 1.75, cabbage if index == 1 else sprout, pitch=0.42)
    fence_ring(m, -2.5, 2.5, -2.0, 2.4, gap=(-0.7, 0.7), height=0.85, material="wood_grey")
    spade(m, 1.1, -1.75)
    m.bucket((-1.2, -1.75, 0.0))
    m.crate((2.0, -2.35, 0.0), (0.5, 0.4, 0.3))
    for dx in (-0.12, 0.05, 0.14):
        m.cyl(0.07, 0.06, (2.0 + dx, -2.35 + dx * 0.5, 0.33), "leaf", sides=5, top=0.03)


def farm_2(m):
    m.block((-2.45, -2.05, 0.0), (2.45, 2.35, 0.04), "soil_dark")
    plants = (cabbage, corn, cabbage, corn, corn, cabbage)
    for index, x in enumerate((-2.0, -1.2, -0.4, 0.4, 1.2, 2.0)):
        row(m, x, -1.9, 2.2, plants[index], pitch=0.45 if plants[index] is cabbage else 0.5)
    scarecrow(m, 0.0, 0.3)
    fence_ring(m, -2.68, 2.68, -2.35, 2.62, gap=(-0.7, 0.7), height=1.0, material="wood", rails=3)
    for x in (-0.7, 0.7):
        m.box((0.12, 0.12, 1.3), (x, -2.35, 0.65), "wood_dark")
    spade(m, 1.05, -2.2)
    m.bucket((-1.1, -2.6, 0.0))
    m.barrel((2.35, -2.55, 0.0), 0.22, 0.7, "rust_dark", lid="water")


def greenhouse(m, x0, x1, y0, y1, eave=1.75, rise=0.65):
    """A frame of pale timber on a plank footing, glazed on every side, the door at the front."""
    frame, mid = "white", (x0 + x1) / 2.0
    m.block((x0 + 0.05, y0 + 0.05, 0.0), (x1 - 0.05, y1 - 0.05, 0.05), "soil_dark")
    door = (mid - 0.45 - x0, mid + 0.45 - x0, 1.75)
    m.wall((x0, y0), (x1, y0), 0.0, 0.45, ["wood", "wood_grey"], "boards", step=0.22, thick=0.08, door=door)
    for a, b in (((x1, y0), (x1, y1)), ((x1, y1), (x0, y1)), ((x0, y1), (x0, y0))):
        m.wall(a, b, 0.0, 0.45, ["wood", "wood_grey"], "boards", step=0.22, thick=0.08)
    ribs = [y0 + (y1 - y0) * index / 4.0 for index in range(5)]
    for y in ribs:
        for x in (x0, x1):
            m.box((0.08, 0.08, eave), (x, y, eave / 2.0), frame)
            m.beam((x, y, eave), (mid, y, eave + rise), 0.07, frame)
    for x in (mid - 0.45, mid + 0.45):
        m.box((0.08, 0.08, eave), (x, y0, eave / 2.0), frame)
    for x in (x0, x1):
        m.box((0.08, y1 - y0, 0.08), (x, (y0 + y1) / 2.0, eave), frame)
    m.box((0.08, y1 - y0 + 0.1, 0.08), (mid, (y0 + y1) / 2.0, eave + rise), frame)
    m.box((x1 - x0, 0.08, 0.08), (mid, y0, eave), frame)
    m.box((x1 - x0, 0.08, 0.08), (mid, y1, eave), frame)
    # The glass: side panes, the gables and the two roof sheets.
    for x in (x0, x1):
        m.box((0.02, y1 - y0 - 0.08, eave - 0.45), (x, (y0 + y1) / 2.0, (eave + 0.45) / 2.0), "glass")
    m.box((x1 - x0 - 0.08, 0.02, eave - 0.45), (mid, y1, (eave + 0.45) / 2.0), "glass")
    for a, b in ((x0, mid - 0.45), (mid + 0.45, x1)):
        m.box((b - a - 0.08, 0.02, eave - 0.45), ((a + b) / 2.0, y0, (eave + 0.45) / 2.0), "glass")
    for y in (y0, y1):
        m.hull([(x0 + 0.04, y - 0.01, eave + 0.04), (x1 - 0.04, y - 0.01, eave + 0.04), (mid, y - 0.01, eave + rise),
                (x0 + 0.04, y + 0.01, eave + 0.04), (x1 - 0.04, y + 0.01, eave + 0.04), (mid, y + 0.01, eave + rise)],
               "glass")
    for side in (x0, x1):
        m.slab([(mid, y0, eave + rise + 0.03), (mid, y1, eave + rise + 0.03), (side, y1, eave + 0.03),
                (side, y0, eave + 0.03)], 0.02, "glass")
    # Planters inside.
    for x in (x0 + 0.5, x1 - 0.5):
        m.block((x - 0.3, y0 + 0.3, 0.05), (x + 0.3, y1 - 0.3, 0.4), "wood")
        m.block((x - 0.26, y0 + 0.34, 0.4), (x + 0.26, y1 - 0.34, 0.43), "soil")
        y = y0 + 0.6
        while y < y1 - 0.4:
            bush(m, x, y, 0.42)
            y += 0.62


def farm_3(m):
    greenhouse(m, -2.7, -0.4, -2.1, 2.5)
    m.block((0.0, -2.05, 0.0), (2.45, 1.3, 0.04), "soil_dark")
    for index, x in enumerate((0.4, 1.2, 2.0)):
        row(m, x, -1.9, 1.15, corn if index != 1 else cabbage, pitch=0.48)
    scarecrow(m, 0.8, -0.2)
    # A water tank on a stand at the back, with a pipe that runs along the rows.
    for x in (0.75, 1.75):
        for y in (1.75, 2.45):
            m.box((0.11, 0.11, 0.8), (x, y, 0.4), "wood_dark")
    m.box((1.2, 0.9, 0.08), (1.25, 2.1, 0.84), "wood")
    m.cyl(0.42, 0.95, (1.25, 2.1, 1.355), "tarp_blue", sides=10)
    for height in (1.1, 1.6):
        m.cyl(0.435, 0.05, (1.25, 2.1, height), "iron", sides=10)
    m.pole((1.25, 1.7, 0.95), (1.25, 1.45, 0.3), 0.03, "iron")
    m.pole((0.2, 1.42, 0.3), (2.3, 1.42, 0.3), 0.03, "iron")
    for x in (0.8, 1.6):
        m.pole((x, 1.42, 0.3), (x, -1.9, 0.22), 0.02, "iron", sides=4)
    m.fence((0.1, -2.4), (2.7, -2.4), 1.0, "wood", rails=3)
    m.fence((2.7, -2.4), (2.7, 2.65), 1.0, "wood", rails=3)
    m.fence((2.7, 2.65), (-0.2, 2.65), 1.0, "wood", rails=3)
    spade(m, 0.0, -2.3)
    m.crate((2.3, -2.05, 0.0), (0.5, 0.4, 0.3))
    for dx in (-0.12, 0.05, 0.14):
        m.box((0.08, 0.08, 0.08), (2.3 + dx, -2.05 + dx * 0.4, 0.33), "red")


build_sheet(result, "farm", [("farm_1", 6.0, farm_1), ("farm_2", 6.0, farm_2), ("farm_3", 6.0, farm_3)],
            views=(25.0,), zoom=1.3, elevation=32.0, size=(1600, 720))
