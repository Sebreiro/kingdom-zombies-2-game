"""armory_1..3 (4 x 4 m, door side at -Y) and construction_site (a 2 x 2 m scaffold the game scales)."""

import importlib

import kz_buildings

importlib.reload(kz_buildings)
from kz_buildings import build_sheet

result = {}


def rifle(m, foot, top):
    """A long gun leaning from its butt at `foot` to its muzzle at `top`: a wooden stock and an iron barrel."""
    def along(part):
        return tuple(foot[i] + (top[i] - foot[i]) * part for i in range(3))

    m.beam(foot, along(0.45), 0.05, "wood", width=0.07)
    m.beam(along(0.3), top, 0.03, "iron")
    m.beam(along(0.42), along(0.6), 0.045, "iron", width=0.06)


def weapon_rack(m, x, y, width=1.2, guns=4):
    """A rack that stands with its back at `y` and holds long guns leaning to the back."""
    for side in (-0.5, 0.5):
        m.box((0.07, 0.3, 0.1), (x + side * width, y - 0.15, 0.05), "wood_dark")
        m.box((0.07, 0.07, 1.1), (x + side * width, y - 0.04, 0.55), "wood_dark")
    m.box((width, 0.06, 0.08), (x, y - 0.04, 1.02), "wood_dark")
    m.box((width, 0.2, 0.05), (x, y - 0.17, 0.12), "wood")
    for index in range(guns):
        gx = x + (index - (guns - 1) / 2.0) * (width - 0.25) / max(guns - 1, 1)
        rifle(m, (gx, y - 0.2, 0.15), (gx, y - 0.07, 1.28))


def ammo_can(m, at, turn=0.0):
    x, y, z = at
    m.box((0.3, 0.16, 0.2), (x, y, z + 0.1), "army_dark", rot=(0.0, 0.0, turn))
    m.box((0.16, 0.04, 0.03), (x, y, z + 0.215), "iron", rot=(0.0, 0.0, turn))


def army_stack(m, x, y, turn=0.0):
    m.crate((x, y, 0.0), (0.9, 0.5, 0.4), "army", "army_dark", turn=turn)
    m.crate((x + 0.05, y, 0.4), (0.8, 0.45, 0.35), "army", "army_dark", turn=turn + 6.0)
    ammo_can(m, (x - 0.1, y, 0.75), turn + 20.0)


def steel_door(m, x, y, z, width, height):
    """A closed door of green-painted steel in a wall that faces the front."""
    m.box((width, 0.08, height), (x, y, z + height / 2.0), "army")
    for part in (0.2, 0.5, 0.8):
        m.box((width + 0.02, 0.1, 0.08), (x, y, z + height * part), "iron")
    m.box((0.1, 0.07, 0.2), (x + width / 2.0 - 0.14, y - 0.06, z + height * 0.5), "hazard")
    m.box((0.3, 0.02, 0.08), (x, y - 0.05, z + height * 0.68), "dark")


def armory_1(m):
    # A weapon cache under a camouflage tarp, behind a sandbag wall.
    for x in (-1.45, 1.45):
        m.pole((x, 0.0, 0.0), (x, 0.0, 1.95), 0.05, "wood_dark")
        m.pole((x, 1.6, 0.0), (x, 1.6, 1.3), 0.05, "wood_dark")
    m.slab([(-1.6, -0.2, 2.0), (1.6, -0.2, 2.0), (1.6, 1.75, 1.25), (-1.6, 1.75, 1.25)], 0.04, "canvas_green")
    for x, y, w, colour in ((-1.2, 0.1, 0.8, "army_dark"), (0.1, 0.7, 0.9, "canvas"), (0.7, -0.05, 0.6, "army_dark"),
                            (-0.7, 1.0, 0.7, "canvas")):
        def high(spot):
            return 2.0 - (spot + 0.2) * 0.75 / 1.95 + 0.01

        m.slab([(x, y, high(y)), (x + w, y, high(y)), (x + w, y + 0.55, high(y + 0.55)), (x, y + 0.55, high(y + 0.55))],
               0.03, colour)
    army_stack(m, -0.85, 1.1)
    m.crate((-0.9, 0.45, 0.0), (0.6, 0.4, 0.3), "army_dark", "iron")
    weapon_rack(m, 0.75, 1.45, 1.2, 4)
    m.table((0.8, 0.35, 0.0), (0.9, 0.5), 0.75, "wood", "wood_dark")
    ammo_can(m, (0.6, 0.35, 0.75))
    m.box((0.1, 0.1, 0.3), (1.0, 0.4, 0.9), "iron")
    m.beam((1.0, 0.4, 1.0), (1.0, 0.15, 1.15), 0.03, "iron")
    m.sandbags((-1.6, -1.45), (0.2, -1.45), rows=3)
    m.sandbags((-1.62, -1.2), (-1.62, -0.3), rows=3)
    m.sandbags((1.0, -1.45), (1.65, -1.45), rows=3)
    m.box((0.1, 0.1, 0.15), (-1.45, -0.05, 1.7), "lamp")


def armory_2(m):
    # An arms shed: plated timber, a steel door, a barred window, a rack under the lean-to.
    x0, x1, y0, y1 = m.shed(3.1, 1.8, 2.35, 2.0, "wood", "sheet_dark", centre=(0.0, 0.7), style="solid", thick=0.11,
                            door=0.9, door_x=-0.75, door_height=2.0, fill="wood", front_overhang=0.2)
    m.cladding(x0 - 0.055, x1 + 0.055, y0 - 0.055, y1 + 0.055, 0.1, 2.0, 12,
               materials=("rust", "sheet", "army_dark", "sheet_dark"), clear=(-1.3, -0.2, 2.2))
    steel_door(m, -0.75, y0, 0.0, 0.9, 2.0)
    for x in (-1.24, -0.26):
        m.box((0.08, 0.15, 2.05), (x, y0, 1.025), "iron")
    m.box((1.06, 0.15, 0.1), (-0.75, y0, 2.05), "iron")
    m.window((0.75, y0 - 0.06, 1.45), 0.6, 0.45, "F", frame="iron", bars=4)
    m.slab([(0.0, y0 - 0.1, 2.15), (1.7, y0 - 0.1, 2.15), (1.7, -1.3, 1.9), (0.0, -1.3, 1.9)], 0.04, "rust")
    for x in (0.08, 1.62):
        m.box((0.08, 0.08, 1.9), (x, -1.22, 0.95), "wood_dark")
    weapon_rack(m, 0.85, y0 - 0.08, 1.2, 4)
    army_stack(m, 0.85, -1.2)
    m.sandbags((-1.7, -1.45), (-0.2, -1.45), rows=3)
    m.sandbags((-1.62, -1.2), (-1.62, -0.4), rows=3)
    m.box((0.12, 0.1, 0.15), (-0.75, y0 - 0.1, 2.25), "lamp")
    m.patches(-1.5, 1.5, 0.0, 1.6, 2.4, 2.1, ["rust", "sheet"], count=2)


def armory_3(m):
    # A concrete blockhouse: a steel door under a hazard-striped lintel, slits, sandbags on the roof.
    x0, x1, y0, y1, top = -1.6, 1.6, -0.5, 1.62, 2.4
    m.block((x0 - 0.12, y0 - 0.12, 0.0), (x1 + 0.12, y1 + 0.1, 0.25), "concrete_dark")
    m.pierced_wall((x0, y0), (x1, y0), 0.2, top, "concrete", "solid", [(1.1, 2.1, 0.2, 2.2)], thick=0.26)
    for a, b in (((x1, y0), (x1, y1)), ((x1, y1), (x0, y1)), ((x0, y1), (x0, y0))):
        m.wall(a, b, 0.2, top, "concrete", "solid", thick=0.26)
    m.block((x0 - 0.18, y0 - 0.2, top), (x1 + 0.18, y1 + 0.16, top + 0.24), "concrete_dark")
    steel_door(m, 0.0, y0 - 0.02, 0.2, 1.0, 2.0)
    for index in range(6):
        m.box((0.2, 0.05, 0.16), (-0.5 + index * 0.2, y0 - 0.14, 2.3), "hazard" if index % 2 == 0 else "dark")
    for x in (-0.56, 0.56):
        m.box((0.1, 0.3, 2.05), (x, y0 - 0.02, 1.2), "iron")
    for x in (-1.1, 1.1):
        m.box((0.6, 0.04, 0.18), (x, y0 - 0.125, 1.6), "dark")
        m.box((0.7, 0.07, 0.06), (x, y0 - 0.13, 1.74), "steel")
        m.box((0.7, 0.07, 0.06), (x, y0 - 0.13, 1.46), "steel")
    for y in (0.2, 1.0):
        m.box((0.04, 0.5, 0.18), (x1 + 0.125, y, 1.6), "dark")
        m.box((0.04, 0.5, 0.18), (x0 - 0.125, y, 1.6), "dark")
    # Buttresses at the corners and a steel band under the roof.
    for x in (x0, x1):
        side = 1.0 if x > 0 else -1.0
        m.hull([(x, y0 - 0.13, 0.25), (x + side * 0.14, y0 - 0.13, 0.25), (x, y0 - 0.13, 1.4),
                (x, y0 + 0.3, 0.25), (x + side * 0.14, y0 + 0.3, 0.25), (x, y0 + 0.3, 1.4)], "concrete_dark")
    m.box((x1 - x0 + 0.3, 0.03, 0.12), (0.0, y0 - 0.14, 2.3 - 0.2), "steel")
    # The roof: sandbags along the front and sides, vents, a floodlight.
    m.sandbags((x0 - 0.05, y0 - 0.02), (x1 + 0.05, y0 - 0.02), rows=2, z=top + 0.24)
    for x in (x0, x1):
        m.sandbags((x, y0 + 0.25), (x, y0 + 1.3), rows=2, z=top + 0.24)
    for x, y in ((-0.7, 1.1), (0.6, 0.9)):
        m.cyl(0.09, 0.5, (x, y, top + 0.49), "sheet_dark", sides=7)
        m.cyl(0.16, 0.1, (x, y, top + 0.78), "rust_dark", sides=7, top=0.04)
    m.box((0.08, 0.08, 0.6), (1.3, 0.3, top + 0.54), "iron")
    m.box((0.3, 0.2, 0.24), (1.3, 0.2, top + 0.9), "iron", rot=(-20.0, 0.0, 0.0))
    m.box((0.24, 0.03, 0.18), (1.3, 0.1, top + 0.87), "lamp", rot=(-20.0, 0.0, 0.0))
    # The approach: sandbag walls, crates of arms and ammunition.
    for side in (-1.0, 1.0):
        m.sandbags((side * 1.72, -1.5), (side * 0.75, -1.5), rows=4)
    army_stack(m, -1.15, -0.95)
    m.crate((1.2, -0.95, 0.0), (0.7, 0.5, 0.4), "army_dark", "iron")
    ammo_can(m, (1.1, -0.95, 0.4), 15.0)
    ammo_can(m, (1.4, -0.9, 0.4), -30.0)


def construction_site(m):
    # A timber scaffold with a working deck half way up, a ladder, a tarp and a pile of boards.
    corners = [(sx * 0.72, sy * 0.72) for sx in (-1.0, 1.0) for sy in (-1.0, 1.0)]
    m.posts(corners, 2.0, 0.08, "wood")
    for height in (1.0, 1.92):
        for sign in (-1.0, 1.0):
            m.box((1.52, 0.05, 0.09), (0.0, sign * 0.72, height), "wood_light")
            m.box((0.05, 1.52, 0.09), (sign * 0.72, 0.0, height - 0.09), "wood_light")
    m.beam((-0.72, 0.76, 0.1), (0.72, 0.76, 0.95), 0.04, "wood_dark", width=0.08)
    m.beam((0.76, -0.72, 0.1), (0.76, 0.72, 0.95), 0.04, "wood_dark", width=0.08)
    m.beam((-0.76, 0.72, 1.05), (-0.76, -0.72, 1.85), 0.04, "wood_dark", width=0.08)
    for index, x in enumerate((-0.45, -0.15, 0.15, 0.5)):
        m.box((0.27, 1.56, 0.04), (x, m.rng.uniform(-0.03, 0.03), 1.065), "wood_grey" if index % 2 else "wood_light")
    m.ladder((-0.3, -0.78, 0.0), (-0.3, -0.5, 1.9), 0.36, "wood_dark", 0.04)
    m.slab([(-0.05, -0.78, 1.99), (0.78, -0.78, 1.99), (0.78, 0.3, 1.99), (-0.05, 0.3, 1.99)], 0.03, "tarp_blue")
    m.slab([(0.78, -0.78, 1.99), (0.795, -0.78, 1.99), (0.795, 0.3, 1.35), (0.78, 0.3, 1.99), (0.795, -0.78, 1.5)], 0.02,
           "tarp_blue")
    for index in range(4):
        m.box((0.16, 1.2, 0.04), (0.25 + (index % 2) * 0.17, 0.05 + index * 0.02, 0.02 + (index // 2) * 0.045),
              "wood_light", rot=(0.0, 0.0, m.rng.uniform(-4.0, 4.0)))
    m.bucket((-0.35, 0.3, 0.0), "sheet_dark")
    m.box((0.3, 0.06, 0.05), (0.1, -0.3, 1.11), "wood_dark", rot=(0.0, 0.0, 30.0))
    m.box((0.1, 0.05, 0.08), (0.0, -0.36, 1.12), "iron", rot=(0.0, 0.0, 30.0))


build_sheet(result, "armory", [("armory_1", 4.0, armory_1), ("armory_2", 4.0, armory_2), ("armory_3", 4.0, armory_3)],
            views=(25.0, 205.0), zoom=1.45)
build_sheet(result, "construction_site", [("construction_site", 2.0, construction_site)], views=(25.0,), zoom=1.3,
            size=(800, 640))
