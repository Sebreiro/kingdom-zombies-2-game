"""Work places: scavenger_post_1..3 and workshop_1..3. Footprint 4 x 4 m, door side at -Y."""

import importlib

import kz_buildings

importlib.reload(kz_buildings)
from kz_buildings import build_sheet

result = {}
WOODS = ["wood", "wood", "wood_grey", "wood_light"]


def backpack(m, at, colour="canvas_green", face=-1.0):
    """A pack hanging or standing with its back at `at`; `face` is the Y side its pockets look to."""
    x, y, z = at
    m.box((0.32, 0.2, 0.42), (x, y + face * 0.1, z + 0.21), colour)
    m.box((0.34, 0.22, 0.1), (x, y + face * 0.1, z + 0.42), "wood_dark")
    m.box((0.22, 0.07, 0.18), (x, y + face * 0.23, z + 0.14), "wood_dark")


def handcart(m, at):
    """A two-wheeled cart with its shafts to the front."""
    x, y, z = at
    m.box((0.8, 1.0, 0.06), (x, y, z + 0.42), "wood")
    for dx in (-0.4, 0.4):
        m.box((0.05, 1.0, 0.25), (x + dx, y, z + 0.55), "wood_grey")
        m.tire((x + dx * 1.3, y + 0.05, z + 0.3), 0.3, 0.1, axis="X")
        m.beam((x + dx * 0.9, y - 0.5, z + 0.45), (x + dx * 0.9, y - 1.0, z + 0.2), 0.05, "wood_dark")
    m.box((0.8, 0.05, 0.25), (x, y + 0.5, z + 0.55), "wood_grey")
    m.crate((x - 0.1, y + 0.15, z + 0.45), (0.45, 0.4, 0.3))
    m.box((0.5, 0.35, 0.04), (x + 0.1, y - 0.25, z + 0.47), "rust", rot=(0.0, 0.0, 20.0))


def scrap_heap(m, at):
    """Tyres, bent sheet and pipe: what the scavengers bring back."""
    x, y, z = at
    m.tire((x, y, z + 0.1), 0.32, 0.2)
    m.tire((x + 0.05, y + 0.04, z + 0.3), 0.32, 0.2)
    m.box((0.7, 0.04, 0.6), (x + 0.5, y + 0.15, z + 0.28), "rust", rot=(-20.0, 0.0, 12.0))
    m.box((0.5, 0.04, 0.5), (x + 0.6, y - 0.1, z + 0.22), "sheet_dark", rot=(-35.0, 0.0, -10.0))
    m.pole((x - 0.3, y - 0.35, z + 0.04), (x + 0.6, y - 0.4, z + 0.04), 0.04, "rust_dark")


def bins(m, x, y, count=3, pitch=0.6):
    """Open boxes of sorted salvage in a row along X."""
    fill = ["rust", "canvas", "sheet_dark", "rubber"]
    for index in range(count):
        cx = x + index * pitch
        m.crate((cx, y, 0.0), (0.5, 0.45, 0.4))
        m.box((0.42, 0.37, 0.06), (cx, y, 0.42), fill[index % len(fill)], rot=(m.rng.uniform(-8.0, 8.0), 0.0, 0.0))


def scavenger_post_1(m):
    # A tarp on poles over the sorting table and the pack rack.
    for x in (-1.45, 1.45):
        m.pole((x, -0.15, 0.0), (x, -0.15, 2.15), 0.05, "wood_dark")
        m.pole((x, 1.6, 0.0), (x, 1.6, 1.55), 0.05, "wood_dark")
    m.slab([(-1.6, -0.35, 2.2), (1.6, -0.35, 2.2), (1.6, 1.75, 1.52), (-1.6, 1.75, 1.52)], 0.04, "canvas")
    m.slab([(-1.0, 0.2, 2.04), (-0.3, 0.2, 2.04), (-0.3, 0.9, 1.81), (-1.0, 0.9, 1.81)], 0.03, "tarp_blue")
    m.pole((-1.45, 1.6, 1.25), (1.45, 1.6, 1.25), 0.035, "wood_dark")
    for x, colour in ((-0.9, "canvas_green"), (-0.3, "cloth_blue"), (0.35, "rust_dark")):
        backpack(m, (x, 1.58, 0.82), colour)
    m.box((1.5, 0.8, 0.07), (-0.4, 0.75, 0.6), "wood_light")
    for x in (-0.95, 0.15):
        m.crate((x, 0.75, 0.0), (0.45, 0.6, 0.55), "wood", "wood_dark")
    m.box((0.3, 0.2, 0.16), (-0.7, 0.7, 0.71), "army")
    m.cyl(0.07, 0.2, (-0.2, 0.8, 0.73), "sheet", sides=6)
    m.barrel((1.1, 1.1, 0.0), 0.27, 0.8, "rust_dark")
    handcart(m, (0.95, -0.75, 0.0))
    scrap_heap(m, (-1.2, -1.2, 0.0))


def scavenger_post_2(m):
    # A plank hut: the door on the left, a counter with an open hatch on the right.
    x0, x1, y0, y1 = m.shed(3.1, 1.8, 2.3, 1.95, WOODS, "rust", centre=(0.0, 0.7), sides="BLR")
    m.wall((x0, y0), (0.0, y0), 0.0, 2.3, WOODS, "planks", door=(0.45, 1.35, 1.95))
    m.wall((0.0, y0), (x1, y0), 0.0, 1.0, WOODS, "boards", step=0.25)
    m.wall((0.0, y0), (x1, y0), 1.95, 2.3, WOODS, "boards", step=0.35)
    m.posts([(0.0, y0)], 2.3, 0.12, "wood_dark")
    m.box((1.75, 0.45, 0.06), ((x1) / 2.0, y0 - 0.1, 1.03), "wood_light")
    m.block((x0, y0, 0.0), (x1, y1, 0.04), "wood_dark")
    m.patches(-1.5, 1.5, -0.1, 1.6, 2.42, 2.05, ["sheet", "rust_dark", "tarp_blue"], count=3)
    m.tire((-0.9, 0.9, 2.33), 0.3, 0.18)
    m.crate((0.9, 1.1, 2.1), (0.5, 0.4, 0.3))
    # Goods on the counter, packs on pegs by the door.
    m.box((0.3, 0.2, 0.18), (0.5, y0 - 0.1, 1.15), "army")
    m.cyl(0.08, 0.22, (1.1, y0 - 0.12, 1.17), "sheet", sides=6)
    backpack(m, (x0 + 0.25, y0 - 0.05, 1.0), "canvas_green")
    m.box((0.5, 0.03, 0.4), (-0.05 - 0.25, y0 - 0.06, 2.0), "sheet_dark")
    bins(m, 0.3, -1.0, 3, 0.58)
    handcart(m, (-1.15, -0.78, 0.0))
    m.tire((1.5, -1.5, 0.1), 0.28, 0.2)
    m.tire((1.48, -1.52, 0.3), 0.28, 0.2)


def scavenger_post_3(m):
    # A depot clad in sheet metal, with a roller shutter, a store on the roof and a hoist.
    x0, x1, y0, y1, top = -1.65, 1.65, -0.45, 1.7, 2.6
    m.block((x0 - 0.1, y0 - 0.1, 0.0), (x1 + 0.1, y1 + 0.08, 0.12), "concrete")
    shutter = (0.35, 2.15, 2.15)
    m.wall((x0, y0), (x1, y0), 0.1, top, "wood", "solid", thick=0.12, door=shutter)
    for a, b in (((x1, y0), (x1, y1)), ((x1, y1), (x0, y1)), ((x0, y1), (x0, y0))):
        m.wall(a, b, 0.1, top, "wood", "solid", thick=0.12)
    m.posts([(x0, y0), (x1, y0), (x0, y1), (x1, y1)], top, 0.17, "wood_dark")
    m.cladding(x0 - 0.06, x1 + 0.06, y0 - 0.06, y1 + 0.06, 0.2, top - 0.1, 16,
               clear=(x0 + shutter[0], x0 + shutter[1], shutter[2]))
    m.box((1.9, 0.14, 0.12), (x0 + 1.25, y0, 2.2), "iron")
    m.box((1.8, 0.06, 0.6), (x0 + 1.25, y0 + 0.03, 1.87), "sheet")
    for z in (1.65, 1.8, 1.95, 2.1):
        m.box((1.8, 0.075, 0.03), (x0 + 1.25, y0 + 0.03, z), "sheet_dark")
    m.block((x0 + 0.4, y0 - 0.6, 0.0), (x0 + 2.1, y0 - 0.05, 0.07), "concrete_dark")
    m.window((1.15, y0 - 0.06, 1.6), 0.55, 0.45, "F", frame="iron", bars=3)
    # The roof store behind a rail.
    m.block((x0 - 0.12, y0 - 0.12, top), (x1 + 0.12, y1 + 0.1, top + 0.1), "wood_dark")
    for a, b in (((x0, y0), (x1, y0)), ((x1, y0), (x1, y1)), ((x1, y1), (x0, y1)), ((x0, y1), (x0, y0))):
        m.fence((a[0], a[1]), (b[0], b[1]), 0.55, "wood_dark", posts=4, rails=2, thick=0.06)
    for part in m._bucket[-24:]:
        part.location.z += top + 0.1
    m.tire((-1.1, 1.1, top + 0.2), 0.3, 0.2)
    m.tire((-1.08, 1.12, top + 0.4), 0.3, 0.2)
    m.crate((0.2, 1.1, top + 0.1), (0.7, 0.5, 0.4), "army", "army_dark")
    m.hull([(0.8, 0.1, top + 0.1), (1.5, 0.1, top + 0.1), (0.8, 0.9, top + 0.1), (1.5, 0.9, top + 0.1),
            (0.95, 0.3, top + 0.55), (1.35, 0.3, top + 0.5), (1.0, 0.7, top + 0.5), (1.3, 0.75, top + 0.45)], "tarp_blue")
    for x in (-0.5, -0.25):
        m.box((0.18, 0.3, 0.38), (x, 0.3, top + 0.29), "red")
    m.beam((x0 + 1.25, y0 + 0.3, top + 0.75), (x0 + 1.25, y0 - 0.75, top + 0.75), 0.1, "iron")
    m.box((0.1, 0.1, 0.7), (x0 + 1.25, y0 + 0.25, top + 0.4), "iron")
    m.pole((x0 + 1.25, y0 - 0.65, top + 0.7), (x0 + 1.25, y0 - 0.65, top + 0.1), 0.012, "iron", sides=4)
    m.box((0.08, 0.08, 0.14), (x0 + 1.25, y0 - 0.65, top + 0.05), "hazard")
    m.ladder_side = (0.0, 1.0, 0.0)
    m.ladder((x1 + 0.12, 1.0, 0.0), (x1 + 0.12, 1.0, top + 0.6), 0.4, "sheet_dark", 0.04)
    # The yard: crates, sorted bins, tyres and the cart.
    m.crate((1.25, -1.0, 0.0), (0.7, 0.55, 0.5), "army", "army_dark")
    m.crate((1.3, -1.0, 0.5), (0.5, 0.4, 0.35), "wood_light", "wood_dark", turn=10.0)
    bins(m, -1.4, -1.5, 2, 0.58)
    m.tire((1.45, -1.48, 0.1), 0.28, 0.2)
    m.box((0.12, 0.12, 0.16), (x1 - 0.1, y0 - 0.12, 2.3), "lamp")


def anvil(m, at):
    x, y, z = at
    m.cyl(0.25, 0.45, (x, y, z + 0.225), "bark", sides=8)
    m.cyl(0.23, 0.02, (x, y, z + 0.455), "wood_cut", sides=8)
    m.box((0.28, 0.16, 0.06), (x, y, z + 0.49), "iron")
    m.box((0.16, 0.11, 0.1), (x, y, z + 0.57), "iron")
    m.box((0.36, 0.16, 0.1), (x, y, z + 0.67), "iron")
    m.cyl(0.07, 0.24, (x + 0.29, y, z + 0.68), "iron", axis="X", sides=6, top=0.01)


def tool_board(m, x, y, z, width=1.6):
    """A board on the wall with tools hung on it, facing the front."""
    m.box((width, 0.04, 0.7), (x, y, z), "wood_light")
    m.box((0.5, 0.02, 0.1), (x - width * 0.25, y - 0.03, z + 0.15), "steel")
    m.box((0.12, 0.03, 0.12), (x - width * 0.25 - 0.3, y - 0.03, z + 0.15), "wood_dark")
    m.box((0.05, 0.03, 0.4), (x + 0.1, y - 0.03, z), "wood_dark")
    m.box((0.18, 0.05, 0.1), (x + 0.1, y - 0.03, z + 0.2), "iron")
    m.box((0.04, 0.03, 0.45), (x + width * 0.3, y - 0.03, z), "iron")
    m.box((0.14, 0.03, 0.08), (x + width * 0.3, y - 0.03, z + 0.24), "iron")
    m.box((0.3, 0.02, 0.05), (x - width * 0.2, y - 0.03, z - 0.2), "iron")


def workbench(m, at, width=1.8):
    x, y, z = at
    m.table(at, (width, 0.7), 0.88, "wood_light", "wood_dark", thick=0.08)
    m.box((width - 0.2, 0.5, 0.04), (x, y, z + 0.25), "wood")
    m.box((0.16, 0.2, 0.14), (x + width / 2.0 - 0.25, y - 0.2, z + 0.95), "iron")
    m.box((0.06, 0.28, 0.05), (x + width / 2.0 - 0.25, y - 0.28, z + 1.02), "steel")
    m.box((0.3, 0.2, 0.12), (x - width / 2.0 + 0.3, y, z + 0.94), "red")
    m.box((0.3, 0.06, 0.06), (x - 0.1, y - 0.1, z + 0.91), "wood_dark", rot=(0.0, 0.0, 25.0))
    m.box((0.1, 0.05, 0.07), (x - 0.22, y - 0.16, z + 0.92), "iron", rot=(0.0, 0.0, 25.0))


def forge(m, at, pipe_top, hood=True):
    """A stone hearth with glowing coals, and a sheet pipe up through the roof."""
    x, y, z = at
    m.block((x - 0.4, y - 0.35, z), (x + 0.4, y + 0.35, z + 0.75), "stone_dark")
    m.block((x - 0.44, y - 0.39, z + 0.75), (x + 0.44, y + 0.39, z + 0.85), "stone")
    m.box((0.5, 0.45, 0.06), (x, y, z + 0.87), "ember")
    if hood:
        m.cyl(0.42, 0.45, (x, y, z + 1.75), "sheet_dark", sides=6, top=0.11)
    m.cyl(0.1, pipe_top - (z + 1.9), (x, y, (pipe_top + z + 1.9) / 2.0), "sheet_dark", sides=7)
    m.cyl(0.2, 0.12, (x, y, pipe_top + 0.1), "rust_dark", sides=7, top=0.03)


def workshop_1(m):
    # A workbench and a tool board under a tarp; the anvil stands in the open.
    for x in (-1.5, 1.5):
        m.pole((x, -0.3, 0.0), (x, -0.3, 2.2), 0.05, "wood_dark")
        m.pole((x, 1.6, 0.0), (x, 1.6, 1.75), 0.05, "wood_dark")
    m.slab([(-1.65, -0.5, 2.25), (1.65, -0.5, 2.25), (1.65, 1.75, 1.72), (-1.65, 1.75, 1.72)], 0.04, "tarp_blue")
    m.slab([(0.3, 0.3, 2.07), (1.1, 0.3, 2.07), (1.1, 1.0, 1.9), (0.3, 1.0, 1.9)], 0.03, "canvas")
    for x in (-0.9, 0.9):
        m.box((0.08, 0.08, 1.75), (x, 1.5, 0.875), "wood_dark")
    tool_board(m, 0.0, 1.45, 1.35, 1.9)
    workbench(m, (0.0, 0.8, 0.0))
    anvil(m, (-0.9, -1.0, 0.0))
    m.beam((-1.05, -0.95, 0.75), (-1.4, -0.9, 0.9), 0.04, "wood_light")
    scrap = [((0.6, -1.3, 0.05), (0.9, 0.06, 0.1), 15.0, "rust"), ((0.75, -1.1, 0.15), (0.8, 0.5, 0.04), -8.0, "sheet_dark"),
             ((1.0, -0.8, 0.06), (1.0, 0.12, 0.08), 70.0, "wood_light"), ((1.2, -1.3, 0.2), (0.3, 0.3, 0.3), 30.0, "rust_dark")]
    for at, size, turn, material in scrap:
        m.box(size, at, material, rot=(0.0, 0.0, turn))
    m.tire((1.35, -0.2, 0.1), 0.3, 0.2)


def workshop_2(m):
    # An open-fronted shed: the bench and tool board inside, the forge to the right with its pipe.
    x0, x1, y0, y1 = m.shed(3.1, 1.8, 2.35, 1.95, WOODS, "rust", centre=(0.0, 0.7), sides="BLR")
    m.posts([(0.35, y0)], 2.3, 0.12, "wood_dark")
    m.block((x0, y0, 0.0), (x1, y1, 0.04), "wood_dark")
    m.patches(-1.5, 0.4, -0.1, 1.6, 2.47, 2.05, ["sheet", "rust_dark"], count=3)
    tool_board(m, -0.65, y1 - 0.07, 1.4, 1.6)
    workbench(m, (-0.65, 1.17, 0.04), 1.7)
    forge(m, (1.05, 1.15, 0.04), 2.9)
    anvil(m, (0.9, -0.75, 0.0))
    m.barrel((1.5, -0.1, 0.0), 0.24, 0.7, "rust_dark", lid="water")
    # A grindstone on a trestle, and timber to work.
    for x in (-1.35, -0.85):
        m.beam((x, -1.2, 0.0), (x, -0.95, 0.7), 0.06, "wood")
        m.beam((x, -0.7, 0.0), (x, -0.95, 0.7), 0.06, "wood")
    m.cyl(0.3, 0.1, (-1.1, -0.95, 0.72), "stone", axis="X", sides=10)
    m.pole((-1.45, -0.95, 0.72), (-0.75, -0.95, 0.72), 0.025, "iron")
    for index in range(4):
        m.box((0.16, 1.4, 0.05), (-0.3 + index * 0.18, -1.45 + (index % 2) * 0.05, 0.03 + (index // 2) * 0.05),
              "wood_light", rot=(0.0, 0.0, 88.0))


def workshop_3(m):
    # A closed workshop with double doors, a brick chimney for the forge, a hoist and a generator.
    x0, x1, y0, y1, eave = -1.3, 1.6, -0.6, 1.68, 2.5
    m.block((x0 - 0.1, y0 - 0.1, 0.0), (x1 + 0.1, y1 + 0.06, 0.12), "concrete")
    door = (0.6, 2.2, 2.15)
    m.wall((x0, y0), (x1, y0), 0.1, eave, "wood", "solid", thick=0.12, door=door)
    for a, b in (((x1, y0), (x1, y1)), ((x1, y1), (x0, y1)), ((x0, y1), (x0, y0))):
        m.wall(a, b, 0.1, eave, "wood", "solid", thick=0.12)
    m.posts([(x0, y0), (x1, y0), (x0, y1), (x1, y1)], eave, 0.17, "wood_dark")
    m.cladding(x0 - 0.06, x1 + 0.06, y0 - 0.06, y1 + 0.06, 0.2, eave - 0.1, 14, clear=(x0 + 0.5, x0 + 2.3, 2.3))
    mid = (x0 + x1) / 2.0
    m.gable_roof(x1 - x0 + 0.1, y1 - y0, 0.8, eave, "sheet_dark", gable="wood", overhang=0.12, ridge="X",
                 centre=(mid, (y0 + y1) / 2.0))
    m.box((1.8, 0.16, 0.14), (x0 + 1.4, y0, 2.22), "iron")
    for hinge, angle in ((x0 + 0.62, -100.0), (x0 + 2.18, -80.0)):
        m.door_leaf((hinge, y0 - 0.07, 0.12), 0.78, 2.0, angle, "wood_light", trim="iron")
    m.block((x0 + 0.15, y0 + 0.1, 0.1), (x1 - 0.15, y1 - 0.1, 0.14), "concrete_dark")
    forge(m, (x0 + 1.5, 1.2, 0.12), 2.0, hood=False)
    m.box((0.5, 0.3, 0.9), (x0 + 0.75, 1.4, 0.6), "wood_light")
    m.block((x1 - 0.1, 0.75, 0.0), (x1 + 0.14, 1.45, 4.2), "rust_dark")
    m.block((x1 - 0.14, 0.7, 4.2), (x1 + 0.15, 1.5, 4.32), "stone_dark")
    m.box((0.12, 0.12, 0.16), (x0 + 1.4, y0 - 0.1, 2.42), "lamp")
    # The hoist beam out of the gable, with chain and hook.
    m.beam((mid, (y0 + y1) / 2.0, eave + 0.5), (mid, -1.6, eave + 0.5), 0.11, "iron")
    m.pole((mid, -1.5, eave + 0.45), (mid, -1.5, 1.7), 0.012, "iron", sides=4)
    m.box((0.1, 0.06, 0.16), (mid, -1.5, 1.62), "hazard")
    # Outside left: the generator and gas bottles. In front: the anvil.
    m.box((0.4, 0.9, 0.6), (-1.56, 0.6, 0.35), "army")
    m.box((0.36, 0.5, 0.15), (-1.56, 0.6, 0.72), "iron")
    m.cyl(0.035, 0.8, (-1.62, 1.0, 1.0), "rust_dark", sides=5)
    for y, colour in ((-0.25, "red"), (-0.55, "sheet")):
        m.cyl(0.11, 1.0, (-1.6, y, 0.5), colour, sides=7)
        m.cyl(0.04, 0.12, (-1.6, y, 1.05), "iron", sides=5)
    anvil(m, (1.2, -1.3, 0.0))
    m.crate((-0.9, -1.35, 0.0), (0.6, 0.45, 0.4))


build_sheet(result, "scavenger_post", [("scavenger_post_1", 4.0, scavenger_post_1),
                                       ("scavenger_post_2", 4.0, scavenger_post_2),
                                       ("scavenger_post_3", 4.0, scavenger_post_3)], views=(25.0, 205.0), zoom=1.45)
build_sheet(result, "workshop", [("workshop_1", 4.0, workshop_1), ("workshop_2", 4.0, workshop_2),
                                 ("workshop_3", 4.0, workshop_3)], views=(25.0, 205.0), zoom=1.45)
