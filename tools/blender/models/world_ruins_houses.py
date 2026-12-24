"""Ruins a player walks into: two houses, a clinic and a log cabin.

Writes ruins/house_a, house_b, clinic and hunter_cabin. Walls are 0.2 m thick, a doorway is at least
1.3 m wide and 2.25 m high, and the floor lies 3 cm above the ground.
"""

import importlib

import kz
import kz_world

importlib.reload(kz_world)
from kz_world import Model

result = {}
INSIDE = (62.0, 20.0)
VIEWS = ((26.0, 35.0), (30.0, 215.0))


def floor(m, width, depth, color):
    m.box((width, depth, 0.13), (0.0, 0.0, -0.035), color)


def step(m, x, y, color="concrete"):
    """A slab in front of a doorway, level with the floor."""
    m.box((1.9, 0.7, 0.13), (x, y, -0.035), color)


def house_a():
    """8 x 6 m: a main room and a small room in the back right corner. The door is in the front wall."""
    m = Model("house_a", "ruins")
    high = 2.6
    floor(m, 8.0, 6.0, "plank")
    m.walls([
        ((-4.0, -2.9), (4.0, -2.9), [(2.1, 3.4, 0.0, 2.25), (5.5, 6.9, 0.9, 2.1)]),
        ((-4.0, 2.9), (4.0, 2.9), [(1.5, 2.9, 0.9, 2.1), (6.0, 7.2, 0.9, 2.1)]),
        ((-3.9, -2.8), (-3.9, 2.8), [(2.1, 3.5, 0.9, 2.1)]),
        ((3.9, -2.8), (3.9, 2.8), [(0.8, 2.0, 0.9, 2.1)]),
        ((1.3, 0.2), (1.3, 2.8), [(0.7, 2.0, 0.0, 2.25)]),
        ((1.2, 0.3), (3.8, 0.3), []),
    ], high, "plaster", band="plaster_grey")
    step(m, -1.25, -3.35)
    # The door hangs open against the outside wall, and boards close one window.
    m.box((1.25, 0.06, 2.15), (-2.504, -3.162, 1.1), "wood_dark", rot=(0.0, 0.0, 15.0))
    m.box((1.7, 0.04, 0.16), (2.2, -3.03, 1.25), "wood_old", rot=(0.0, 4.0, 0.0))
    m.box((1.7, 0.04, 0.16), (2.2, -3.03, 1.75), "wood_old", rot=(0.0, -5.0, 0.0))
    for x in (-2.6, -0.7, 1.3, 3.0):
        m.box((0.12, 5.6, 0.12), (x, 0.0, high - 0.06), "wood_dark")
    m.snapshot("house_a_inside", *INSIDE)
    for side in (-1, 1):
        m.prism(6.0, 0.2, 1.55, (side * 3.9, 0.0, high), "plaster", rot=(0.0, 0.0, 90.0))
    m.gable_roof(6.0, 8.0, high, 1.55, "roof_red", ridge="X")
    m.box((0.6, 0.6, 1.5), (-2.6, 0.9, 4.1), "brick")
    m.box((0.7, 0.7, 0.1), (-2.6, 0.9, 4.88), "concrete_dark")
    # Rubble at the right corner.
    m.box((0.9, 0.12, 0.05), (4.5, -2.3, 0.03), "wood_old", rot=(0.0, 0.0, 30.0))
    m.box((0.4, 0.3, 0.2), (4.4, -1.5, 0.1), "plaster_grey", rot=(0.0, 0.0, 20.0))
    return m.finish(views=VIEWS)


def house_b():
    """10 x 8 m: a large room on the left, two rooms on the right. The roof over the back right room has fallen."""
    m = Model("house_b", "ruins")
    high, rise = 2.7, 1.9
    floor(m, 10.0, 8.0, "wood_old")
    m.walls([
        ((-5.0, -3.9), (5.0, -3.9), [(0.6, 1.8, 0.9, 2.1), (2.6, 3.9, 0.0, 2.25), (7.2, 8.8, 0.9, 2.1)]),
        # The back wall is broken down to the floor behind the back right room.
        ((-5.0, 3.9), (5.0, 3.9), [(1.4, 3.0, 0.9, 2.1), (6.9, 7.6, 1.6, 9.0), (7.6, 9.1, 0.0, 9.0),
                                    (9.1, 10.0, 0.9, 9.0)]),
        ((-4.9, -3.8), (-4.9, 3.8), [(1.6, 2.8, 0.9, 2.1), (4.8, 6.0, 0.9, 2.1)]),
        ((4.9, -3.8), (4.9, 3.8), [(1.2, 2.4, 0.9, 2.1), (5.6, 6.4, 1.9, 9.0), (6.4, 7.6, 1.2, 9.0)]),
        ((1.0, -3.8), (1.0, 3.8), [(1.2, 2.5, 0.0, 2.25), (5.1, 6.4, 0.0, 2.25)]),
        ((1.1, 0.0), (4.8, 0.0), []),
    ], high, "brick", band="concrete_dark")
    step(m, -1.75, -4.35)
    for x in (-3.6, -1.9):
        m.box((0.14, 7.6, 0.14), (x, 0.0, high - 0.07), "wood_dark")
    # What fell into the back right room.
    m.box((2.3, 1.7, 0.12), (3.3, 1.6, 0.45), "roof_dark", rot=(-24.0, 6.0, 12.0))
    m.box((0.12, 2.6, 0.14), (2.0, 2.3, 0.75), "wood_dark", rot=(-30.0, 0.0, -20.0))
    m.box((0.5, 0.4, 0.25), (4.1, 3.2, 0.12), "brick", rot=(0.0, 0.0, 25.0))
    m.box((0.6, 0.35, 0.2), (3.0, 4.3, 0.1), "brick", rot=(0.0, 0.0, -15.0))
    m.box((0.35, 0.3, 0.18), (4.6, 4.4, 0.09), "concrete_dark", rot=(0.0, 0.0, 40.0))
    m.snapshot("house_b_inside", *INSIDE)
    m.prism(8.0, 0.2, rise, (-4.9, 0.0, high), "brick", rot=(0.0, 0.0, 90.0))
    # The right gable stands only over the front half.
    ridge = high + rise
    m.loft([[(x, -4.0, high), (x, 0.6, high), (x, 0.6, ridge - 0.6 * rise / 4.0), (x, 0.0, ridge)]
            for x in (5.0, 4.8)], "brick")
    m.gable_roof(8.0, 10.0, high, rise, "roof_dark", ridge="X", sides=(-1,))
    m.gable_roof(8.0, 10.0, high, rise, "roof_dark", ridge="X", sides=(1,), along=(-5.3, 1.1))
    m.box((10.4, 0.14, 0.16), (0.0, 0.0, ridge - 0.02), "wood_dark")
    # Bare rafters where the slab is gone, one of them snapped.
    for x, share in ((2.0, 1.0), (3.2, 0.55), (4.4, 1.0)):
        length = 4.75 * share
        middle = length / 2.0 * 0.903
        m.box((0.1, length, 0.14), (x, middle, ridge - 0.04 - middle * rise / 4.0), "wood_dark",
              rot=(-25.4, 0.0, 0.0))
    return m.finish(views=VIEWS)


def clinic():
    """8 x 6 m: a waiting room at the front left, a room behind it and a ward on the right. Flat roof."""
    m = Model("clinic", "ruins")
    high = 2.9
    floor(m, 8.0, 6.0, "concrete")
    specs = [
        ((-4.0, -2.9), (4.0, -2.9), [(0.6, 1.4, 0.9, 2.2), (2.2, 3.8, 0.0, 2.3), (5.2, 7.0, 0.9, 2.2)]),
        ((-4.0, 2.9), (4.0, 2.9), [(1.0, 2.4, 0.9, 2.2), (5.8, 7.0, 0.9, 2.2)]),
        ((-3.9, -2.8), (-3.9, 2.8), [(0.9, 2.1, 0.9, 2.2)]),
        ((3.9, -2.8), (3.9, 2.8), [(1.0, 2.2, 0.9, 2.2), (3.6, 4.8, 0.9, 2.2)]),
        ((1.1, -2.8), (1.1, 2.8), [(0.6, 1.9, 0.0, 2.25)]),
        ((-3.8, 0.5), (1.0, 0.5), [(2.3, 3.6, 0.0, 2.25)]),
    ]
    m.walls(specs, high, "plaster_white", band="paint_teal", band_height=0.8)
    step(m, -1.0, -3.35)
    # The reception desk along the left wall.
    m.box((0.6, 2.0, 1.0), (-3.4, -1.3, 0.53), "paint_cream")
    m.box((0.7, 2.1, 0.06), (-3.4, -1.3, 1.06), "wood_dark")
    m.snapshot("clinic_inside", *INSIDE)
    m.box((8.4, 6.4, 0.22), (0.0, 0.0, high + 0.11), "concrete_dark")
    m.box((8.0, 6.0, 0.3), (0.0, 0.0, high + 0.3), "plaster_grey")
    m.box((1.2, 0.9, 0.5), (2.2, 1.0, high + 0.7), "metal")
    # The canopy over the door and the sign above it: a plain teal plus on a white board.
    m.box((2.6, 1.0, 0.1), (-1.0, -3.5, 2.45), "paint_teal")
    m.box((0.9, 0.06, 0.9), (1.9, -3.03, 2.55), "med_white")
    m.box((0.6, 0.08, 0.2), (1.9, -3.05, 2.55), "med_mark")
    m.box((0.2, 0.08, 0.6), (1.9, -3.05, 2.55), "med_mark")
    m.box((0.5, 0.35, 0.3), (-3.3, -3.3, 0.15), "plaster_grey", rot=(0.0, 0.0, 15.0))
    return m.finish(views=VIEWS)


def hunter_cabin():
    """5 x 4 m: one room of stacked logs, the door in the middle of the front wall, a window on the left."""
    m = Model("hunter_cabin", "ruins")
    radius, spacing, layers = 0.135, 0.25, 10
    floor(m, 4.9, 3.9, "plank")

    def log_x(low, high, y, z):
        m.cyl(radius, high - low, ((low + high) / 2.0, y, z), "log_wall", axis="X")

    def log_y(low, high, x, z):
        m.cyl(radius, high - low, (x, (low + high) / 2.0, z), "log_wall", axis="Y")

    for layer in range(layers):
        z = radius + spacing * layer
        if layer < layers - 1:
            log_x(-2.7, -0.65, -1.87, z)
            log_x(0.65, 2.7, -1.87, z)
        else:
            log_x(-2.7, 2.7, -1.87, z)
        log_x(-2.7, 2.7, 1.87, z)
        z += spacing / 2.0
        log_y(-2.2, 2.2, 2.37, z)
        if 3 <= layer <= 5:
            log_y(-2.2, -0.5, -2.37, z)
            log_y(0.5, 2.2, -2.37, z)
        else:
            log_y(-2.2, 2.2, -2.37, z)
    for x in (-2.37, 2.37):
        m.box((0.24, 4.0, 0.27), (x, 0.0, 0.125), "wood_dark")
    # The frames of the door and the window.
    for x in (-0.7, 0.7):
        m.box((0.1, 0.3, 2.25), (x, -1.87, 1.125), "wood_dark")
    m.box((1.5, 0.3, 0.1), (0.0, -1.87, 2.3), "wood_dark")
    for y in (-0.52, 0.52):
        m.box((0.3, 0.08, 0.8), (-2.37, y, 1.38), "wood_dark")
    step(m, 0.0, -2.3, "wood_old")
    # The hearth in the back right corner, its chimney going through the roof.
    m.box((0.9, 0.6, 1.2), (1.75, 1.4, 0.6), "rock")
    m.box((0.5, 0.2, 0.5), (1.75, 1.12, 0.35), "soot")
    m.snapshot("hunter_cabin_inside", *INSIDE)
    m.box((0.55, 0.5, 3.1), (1.75, 1.42, 2.7), "rock")
    for y in (-1.87, 1.87):
        m.prism(5.0, 0.2, 1.5, (0.0, y, 2.5), "wood_dark")
    m.gable_roof(5.0, 4.0, 2.5, 1.5, "wood_old", ridge="Y", overhang=0.35)
    return m.finish(views=VIEWS)


for build in (house_a, house_b, clinic, hunter_cabin):
    result[build.__name__] = build()
result["suffixed"] = [name for entry in result.values() for name in entry["nodes"] if "." in name]
