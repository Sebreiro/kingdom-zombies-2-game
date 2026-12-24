"""Towers on a 2 x 2 m cell: watchtower_1..3 and radio_tower_1..3.

A watchtower has its ladder at the front and an empty `guard_point` in the middle of the platform floor,
at 2.5 m, 4.5 m and 6.5 m.
"""

import importlib
import math

import kz_buildings

importlib.reload(kz_buildings)
from kz_buildings import build_sheet

result = {}
FACES = {"F": ((-1, -1), (1, -1)), "B": ((1, 1), (-1, 1)), "L": ((-1, 1), (-1, -1)), "R": ((1, -1), (1, 1))}


def braces(m, half, z0, z1, material, thick=0.05, sides="LRB"):
    """Crossed braces between the legs, on the given sides, between two heights."""
    for side in sides:
        (ax, ay), (bx, by) = FACES[side]
        m.beam((ax * half, ay * half, z0), (bx * half, by * half, z1), thick, material, width=thick * 1.8)
        m.beam((bx * half, by * half, z0), (ax * half, ay * half, z1), thick, material, width=thick * 1.8)


def ring(m, half, z, material, thick=0.09, sides="FBLR"):
    for side in sides:
        (ax, ay), (bx, by) = FACES[side]
        m.beam((ax * half, ay * half, z), (bx * half, by * half, z), thick, material)


def deck(m, z, size=1.5, thick=0.08):
    """The platform floor, its top at `z`, laid of boards."""
    count = 5
    for index in range(count):
        x = (index - (count - 1) / 2.0) * size / count
        m.box((size / count - 0.012, size, thick), (x, 0.0, z - thick / 2.0),
              "wood_light" if index % 2 == 0 else "wood_grey")


def rails(m, half, z, material, thick=0.05, gap=0.27):
    """A rail around the platform at height `z`, open at the front for the ladder."""
    ring(m, half, z, material, thick, sides="BLR")
    for side in (-1.0, 1.0):
        m.beam((side * half, -half, z), (side * gap, -half, z), thick, material)


def watchtower_1(m):
    half, floor = 0.66, 2.5
    for sx in (-1.0, 1.0):
        for sy in (-1.0, 1.0):
            m.pole((sx * half, sy * half, 0.0), (sx * half, sy * half, floor + 1.05), 0.07, "bark", sides=7)
    braces(m, half, 0.3, 2.25, "wood")
    ring(m, half, floor - 0.13, "wood_dark", 0.1)
    ring(m, half, 1.2, "wood", 0.06, sides="F")
    deck(m, floor)
    rails(m, half, floor + 0.95, "wood_dark", 0.06)
    rails(m, half, floor + 0.5, "wood", 0.045)
    m.ladder((0.0, -0.76, 0.0), (0.0, -0.76, floor + 0.85), 0.42, "wood", 0.045)
    m.box((0.1, 0.1, 0.15), (half, -half - 0.02, floor + 0.75), "lamp")
    m.point("guard_point", (0.0, 0.0, floor))


def watchtower_2(m):
    half, floor = 0.66, 4.5
    scrap = ["wood", "wood_grey", "wood", "rust", "sheet_dark", "wood_light"]
    m.posts([(sx * half, sy * half) for sx in (-1.0, 1.0) for sy in (-1.0, 1.0)], floor + 1.05, 0.13, "wood_dark")
    braces(m, half, 0.3, 2.1, "wood", 0.055)
    braces(m, half, 2.4, 4.25, "wood", 0.055)
    for z in (2.25, floor - 0.13):
        ring(m, half, z, "wood_dark", 0.11)
    deck(m, floor, 1.52)
    # A parapet of boards and scrap sheet, open at the front for the ladder.
    edge = half + 0.07
    m.wall((edge, edge), (-edge, edge), floor, floor + 0.95, scrap, "planks", step=0.25, thick=0.05, jitter=0.04)
    m.wall((-edge, edge), (-edge, -edge), floor, floor + 0.95, scrap, "planks", step=0.25, thick=0.05, jitter=0.04)
    m.wall((edge, -edge), (edge, edge), floor, floor + 0.95, scrap, "planks", step=0.25, thick=0.05, jitter=0.04)
    for side in (-1.0, 1.0):
        m.wall((side * edge, -edge), (side * 0.3, -edge), floor, floor + 0.95, scrap, "planks", step=0.22, thick=0.05,
               jitter=0.04)
    m.box((0.03, 0.5, 0.6), (-half - 0.105, 0.1, floor + 0.45), "sheet")
    m.ladder((0.0, -0.765, 0.0), (0.0, -0.765, floor + 0.85), 0.42, "wood", 0.045)
    m.box((0.1, 0.1, 0.15), (half, -half - 0.03, floor + 1.0), "lamp")
    m.point("guard_point", (0.0, 0.0, floor))


def watchtower_3(m):
    half, floor, eave = 0.64, 6.5, 8.55
    legs = [(sx * half, sy * half) for sx in (-1.0, 1.0) for sy in (-1.0, 1.0)]
    m.posts(legs, eave, 0.15, "wood_dark")
    for x, y in legs:
        m.box((0.28, 0.28, 0.2), (x, y, 0.1), "concrete")
        for z in (1.2, 3.4, 5.4):
            m.box((0.19, 0.19, 0.1), (x, y, z), "iron")
    for z0, z1 in ((0.35, 2.2), (2.5, 4.2), (4.5, 6.2)):
        braces(m, half, z0, z1, "wood", 0.06)
    for z in (2.35, 4.35, floor - 0.14):
        ring(m, half, z, "wood_dark", 0.12)
    deck(m, floor, 1.54)
    # Sandbags for a parapet, a roof of sheet, a floodlight under it.
    edge = 0.6
    m.sandbags((edge, edge), (-edge, edge), rows=4, z=floor)
    m.sandbags((-edge, edge - 0.25), (-edge, -edge), rows=4, z=floor)
    m.sandbags((edge, -edge), (edge, edge - 0.25), rows=4, z=floor)
    for side in (-1.0, 1.0):
        m.sandbags((side * 0.72, -edge - 0.02), (side * 0.3, -edge - 0.02), rows=3, z=floor, size=(0.42, 0.27, 0.15))
    ring(m, half, eave - 0.06, "wood_dark", 0.11)
    m.hull([(sx * 0.79, sy * 0.79, z) for sx in (-1.0, 1.0) for sy in (-1.0, 1.0) for z in (eave, eave + 0.05)]
           + [(0.0, 0.0, eave + 0.5)], "sheet_dark")
    m.slab([(0.1, -0.6, eave + 0.2), (0.6, -0.72, eave + 0.1), (0.2, -0.2, eave + 0.4)], 0.02, "rust")
    m.box((0.26, 0.18, 0.2), (0.4, -half - 0.03, eave - 0.3), "iron", rot=(-25.0, 0.0, 0.0))
    m.box((0.2, 0.03, 0.15), (0.4, -half - 0.12, eave - 0.34), "lamp", rot=(-25.0, 0.0, 0.0))
    m.ladder((0.0, -0.765, 0.0), (0.0, -0.765, floor + 0.85), 0.42, "sheet_dark", 0.045)
    m.point("guard_point", (0.0, 0.0, floor))


def guys(m, height, reach=0.74, turn=90.0, anchor="wood"):
    """Three guy wires from the mast at `height` to pegs in the ground."""
    for index in range(3):
        angle = math.radians(turn + index * 120.0)
        x, y = math.cos(angle) * reach, math.sin(angle) * reach
        m.pole((0.0, 0.0, height), (x, y, 0.05), 0.01, "iron", sides=4)
        if anchor == "wood":
            m.pole((x, y, 0.0), (x * 1.04, y * 1.04, 0.16), 0.025, "wood", sides=5)
        else:
            m.box((0.14, 0.14, 0.12), (x * 0.98, y * 0.98, 0.06), "concrete")


def dipole(m, z, reach, axis="X", radius=0.015):
    a, b = ((-reach, 0.0, z), (reach, 0.0, z)) if axis == "X" else ((0.0, -reach, z), (0.0, reach, z))
    m.pole(a, b, radius, "iron", sides=4)
    m.box((0.08, 0.08, 0.06), (0.0, 0.0, z), "iron")


def radio_set(m, at):
    x, y, z = at
    m.box((0.42, 0.26, 0.26), (x, y, z + 0.13), "army")
    m.box((0.34, 0.02, 0.16), (x, y - 0.135, z + 0.14), "dark")
    for dx in (-0.1, 0.0, 0.1):
        m.box((0.04, 0.03, 0.04), (x + dx, y - 0.15, z + 0.1), "sheet")
    m.box((0.05, 0.03, 0.03), (x + 0.1, y - 0.15, z + 0.19), "ember")


def radio_tower_1(m):
    # A wooden mast with a wire aerial, and the set on a crate at its foot.
    m.pole((0.0, 0.0, 0.0), (0.0, 0.0, 5.0), 0.075, "wood_dark", sides=7, top=0.04)
    dipole(m, 4.8, 0.5, "X")
    dipole(m, 4.4, 0.4, "Y")
    for side in (-1.0, 1.0):
        m.pole((side * 0.5, 0.0, 4.8), (0.0, 0.0, 3.9), 0.008, "iron", sides=4)
    guys(m, 3.6)
    m.crate((0.0, -0.42, 0.0), (0.6, 0.4, 0.4))
    radio_set(m, (0.0, -0.42, 0.4))
    m.box((0.26, 0.18, 0.2), (-0.42, -0.05, 0.1), "dark")
    for dx in (-0.07, 0.07):
        m.box((0.03, 0.03, 0.04), (-0.42 + dx, -0.05, 0.22), "sheet")
    m.pole((0.1, -0.3, 0.6), (0.03, -0.06, 1.6), 0.01, "dark", sides=4)
    m.pole((0.03, -0.06, 1.6), (0.0, -0.05, 3.9), 0.01, "dark", sides=4)


def radio_tower_2(m):
    # A steel pipe mast in three lengths with folded aerials, a cabinet and a solar panel.
    m.box((0.5, 0.5, 0.2), (0.0, 0.0, 0.1), "concrete")
    for low, high, radius in ((0.2, 3.0, 0.07), (3.0, 6.0, 0.055), (6.0, 7.7, 0.04)):
        m.pole((0.0, 0.0, low), (0.0, 0.0, high), radius, "sheet_dark", sides=7)
        m.cyl(radius + 0.03, 0.1, (0.0, 0.0, low + 0.05), "iron", sides=7)
    m.pole((0.0, 0.0, 7.7), (0.0, 0.0, 8.5), 0.012, "iron", sides=4)
    for z, reach in ((7.5, 0.55), (6.9, 0.45), (6.3, 0.55)):
        dipole(m, z, reach, "X")
        dipole(m, z - 0.12, reach, "X", 0.01)
        for side in (-1.0, 1.0):
            m.pole((side * reach, 0.0, z), (side * reach, 0.0, z - 0.12), 0.01, "iron", sides=4)
    guys(m, 5.6, anchor="concrete")
    guys(m, 3.1, anchor="none", turn=90.0)
    m.box((0.5, 0.34, 0.9), (0.0, -0.5, 0.45), "sheet")
    m.box((0.56, 0.4, 0.05), (0.0, -0.5, 0.92), "sheet_dark")
    m.box((0.42, 0.02, 0.7), (0.0, -0.675, 0.45), "sheet_dark")
    m.box((0.05, 0.03, 0.05), (0.14, -0.69, 0.7), "ember")
    m.pole((0.0, -0.4, 0.9), (0.0, -0.06, 1.5), 0.015, "dark", sides=4)
    m.beam((0.0, 0.0, 2.6), (0.0, -0.35, 2.6), 0.04, "iron")
    m.box((0.8, 0.5, 0.03), (0.0, -0.42, 2.66), "cloth_blue", rot=(40.0, 0.0, 0.0))
    m.box((0.84, 0.54, 0.02), (0.0, -0.41, 2.645), "steel", rot=(40.0, 0.0, 0.0))


def radio_tower_3(m):
    # A lattice tower in red and white bands, with dishes, a top mast and a beacon.
    base, top, foot, head = 0.66, 0.17, 0.1, 10.1

    def half(z):
        return base + (top - base) * (z - foot) / (head - foot)

    corners = [(sx, sy) for sx in (-1.0, 1.0) for sy in (-1.0, 1.0)]
    for sx, sy in corners:
        m.box((0.26, 0.26, 0.2), (sx * base, sy * base, 0.1), "concrete")
    tiers = [foot + index * 2.0 for index in range(6)]
    for index in range(5):
        low, high = tiers[index], tiers[index + 1]
        paint = "red" if index % 2 == 0 else "white"
        for sx, sy in corners:
            m.beam((sx * half(low), sy * half(low), low), (sx * half(high), sy * half(high), high), 0.07, paint)
        ring(m, half(high), high, "sheet_dark", 0.05)
        for number, side in enumerate("FRBL"):
            (ax, ay), (bx, by) = FACES[side]
            if (index + number) % 2:
                ax, ay, bx, by = bx, by, ax, ay
            m.beam((ax * half(low), ay * half(low), low), (bx * half(high), by * half(high), high), 0.04, "sheet_dark")
    m.box((0.5, 0.5, 0.06), (0.0, 0.0, head + 0.03), "sheet_dark")
    m.pole((0.0, 0.0, head), (0.0, 0.0, 11.7), 0.04, "sheet_dark", sides=6, top=0.02)
    dipole(m, 11.3, 0.4, "X")
    dipole(m, 10.9, 0.5, "Y")
    m.box((0.12, 0.12, 0.12), (0.0, 0.0, 11.76), "ember")
    # The dishes.
    front = -half(7.2) - 0.16
    m.cyl(0.1, 0.2, (0.0, front, 7.2), "white", sides=10, top=0.45, rot=(78.0, 0.0, 0.0))
    m.pole((0.0, front - 0.05, 7.22), (0.0, front - 0.26, 7.27), 0.015, "iron", sides=4)
    m.box((0.07, 0.07, 0.07), (0.0, front - 0.26, 7.27), "iron")
    m.beam((0.0, -half(7.2), 7.2), (0.0, front + 0.08, 7.2), 0.05, "iron")
    side = half(8.7) + 0.16
    m.cyl(0.07, 0.14, (side, 0.0, 8.7), "white", sides=8, top=0.3, rot=(0.0, 82.0, 0.0))
    m.beam((half(8.7), 0.0, 8.7), (side - 0.05, 0.0, 8.7), 0.04, "iron")
    # At the foot: the equipment cabinet and a generator.
    m.box((0.5, 0.38, 1.0), (0.18, 0.2, 0.5), "sheet")
    m.box((0.56, 0.44, 0.05), (0.18, 0.2, 1.02), "sheet_dark")
    m.box((0.4, 0.02, 0.8), (0.18, 0.0, 0.5), "sheet_dark")
    m.box((0.05, 0.03, 0.05), (0.3, -0.015, 0.8), "ember")
    m.box((0.4, 0.55, 0.4), (-0.32, -0.15, 0.2), "army")
    m.box((0.3, 0.3, 0.12), (-0.32, -0.15, 0.46), "iron")
    m.cyl(0.03, 0.45, (-0.42, 0.05, 0.62), "rust_dark", sides=5)
    m.pole((0.18, 0.2, 1.0), (0.3, 0.3, 4.1), 0.012, "dark", sides=4)


build_sheet(result, "watchtower", [("watchtower_1", 2.0, watchtower_1), ("watchtower_2", 2.0, watchtower_2),
                                   ("watchtower_3", 2.0, watchtower_3)], spacing=2.6, zoom=1.25, size=(1200, 1000))
build_sheet(result, "radio_tower", [("radio_tower_1", 2.0, radio_tower_1), ("radio_tower_2", 2.0, radio_tower_2),
                                    ("radio_tower_3", 2.0, radio_tower_3)], spacing=2.6, zoom=1.2, size=(1100, 1100))
