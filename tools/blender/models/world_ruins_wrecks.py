"""Road wrecks: a sedan, a pickup and a bus. Each is long along Y with its nose to the front (-Y).

Writes ruins/car_wreck_a, car_wreck_b and bus_wreck. None can be entered.
"""

import importlib

import kz
import kz_world

importlib.reload(kz_world)
from kz_world import Model, chamfer_ring, hexa_sides, split_quad

result = {}
VIEWS = ((24.0, 35.0), (28.0, 215.0))


def wheel(m, x, y, radius, width=0.24, sides=10):
    m.cyl(radius, width, (x, y, radius), "rubber", axis="X", sides=sides)
    m.cyl(radius * 0.55, width + 0.03, (x, y, radius), "rust_dark", axis="X", sides=8)


def bare_hub(m, x, y, height):
    """What is left where a wheel was taken: the brake disc, and a block the axle rests on."""
    m.cyl(0.15, 0.1, (x, y, height), "rust", axis="X", sides=8)
    m.box((0.3, 0.4, height - 0.15), (x * 0.86, y, (height - 0.15) / 2.0), "concrete_dark")


def cabin(m, low, high, z_low, z_high, color, side_split=None):
    """The glazed part of a car: a tapered block with dark window patches on its four sides."""
    m.hexa(low, high, z_low, z_high, color)
    sides = hexa_sides(low, high, z_low, z_high)
    middle = ((low[0] + low[2]) / 2.0, (low[1] + low[3]) / 2.0, (z_low + z_high) / 2.0)
    for name in ("front", "back"):
        m.panel(sides[name], "glass", shrink=0.84, away_from=middle)
    for name in ("left", "right"):
        quads = split_quad(sides[name], side_split) if side_split else [sides[name]]
        for quad in quads:
            m.panel(quad, "glass", shrink=0.8, away_from=middle)


def car_wreck_a():
    """A sedan, 1.9 x 4.3 m: hood up, the right front door open, the left front wheel gone."""
    m = Model("car_wreck_a", "ruins")
    body = [(-2.1, 0.36), (-2.1, 0.7), (-1.95, 0.83), (-0.75, 0.92), (1.35, 0.95), (2.05, 0.9), (2.1, 0.7),
            (2.1, 0.4), (1.7, 0.3), (-1.7, 0.3)]
    m.extrude(body, 1.75, "paint_blue")
    cabin(m, (-0.84, -0.75, 0.84, 1.35), (-0.68, -0.1, 0.68, 0.95), 0.93, 1.42, "paint_blue", side_split=0.5)
    wheel(m, 0.8, -1.35, 0.33)
    wheel(m, 0.8, 1.3, 0.33)
    wheel(m, -0.8, 1.3, 0.33)
    bare_hub(m, -0.82, -1.35, 0.33)
    # The engine bay under the raised, rusted hood.
    m.box((1.5, 1.05, 0.03), (0.0, -1.35, 0.885), "dark", rot=(-4.3, 0.0, 0.0))
    m.box((0.8, 0.55, 0.22), (0.05, -1.35, 0.93), "metal_dark")
    m.box((1.62, 1.2, 0.05), (0.0, -1.136, 1.39), "rust", rot=(-50.0, 0.0, 0.0))
    m.box((0.03, 0.03, 0.62), (0.6, -1.5, 1.16), "metal_dark", rot=(-12.0, 0.0, 0.0))
    # The open door and the dark gap it leaves.
    m.box((0.03, 0.95, 0.5), (0.872, -0.2, 0.63), "dark")
    m.box((0.05, 1.0, 0.55), (1.285, -0.413, 0.63), "paint_blue", rot=(0.0, 0.0, -55.0))
    m.box((0.02, 0.9, 0.4), (1.258, -0.432, 0.63), "paint_cream", rot=(0.0, 0.0, -55.0))
    for y, color in ((-2.12, "metal_dark"), (2.12, "metal_dark")):
        m.box((1.72, 0.12, 0.16), (0.0, y, 0.46), color)
    for x in (-0.6, 0.6):
        m.box((0.32, 0.05, 0.12), (x, -2.1, 0.68), "paint_white")
        m.box((0.3, 0.05, 0.1), (x, 2.1, 0.74), "paint_red")
    # Rust that has eaten through the paint.
    m.box((0.03, 0.75, 0.3), (-0.872, 1.4, 0.62), "rust")
    m.box((0.03, 0.5, 0.22), (0.872, 1.55, 0.55), "rust")
    m.box((1.0, 0.45, 0.03), (-0.25, 1.7, 0.925), "rust", rot=(-4.0, 0.0, 0.0))
    m.box((0.7, 0.5, 0.03), (0.2, 0.45, 1.42), "rust")
    return m.finish(views=VIEWS)


def car_wreck_b():
    """A pickup, 1.9 x 4.5 m: the left door open, the tailgate down, the right rear wheel gone."""
    m = Model("car_wreck_b", "ruins")
    body = [(-2.1, 0.5), (-2.1, 0.9), (-1.92, 1.02), (-0.85, 1.06), (0.45, 1.06), (0.45, 0.7), (2.0, 0.7),
            (2.0, 0.52), (1.7, 0.44), (-1.7, 0.44)]
    m.extrude(body, 1.8, "paint_red")
    cabin(m, (-0.88, -0.85, 0.88, 0.45), (-0.75, -0.35, 0.75, 0.4), 1.05, 1.64, "paint_red")
    # The load bed: two sides, the tailgate lying open, a crate and a drum left in it.
    for x in (-0.865, 0.865):
        m.box((0.07, 1.6, 0.4), (x, 1.22, 0.88), "paint_red")
    m.box((1.7, 0.42, 0.05), (0.0, 2.2, 0.69), "rust")
    m.box((0.6, 0.5, 0.35), (-0.4, 0.85, 0.875), "plank", rot=(0.0, 0.0, 12.0))
    m.cyl(0.2, 0.5, (0.35, 1.3, 0.9), "rust_dark", axis="Y", sides=8)
    wheel(m, 0.82, -1.35, 0.38, width=0.26)
    wheel(m, -0.82, -1.35, 0.38, width=0.26)
    wheel(m, -0.82, 1.25, 0.38, width=0.26)
    bare_hub(m, 0.84, 1.25, 0.38)
    # The open door on the left, and the gap behind it.
    m.box((0.03, 1.0, 0.56), (-0.897, -0.25, 0.77), "dark")
    m.box((0.05, 1.05, 0.6), (-1.33, -0.474, 0.77), "paint_red", rot=(0.0, 0.0, 55.0))
    m.box((0.02, 0.95, 0.45), (-1.303, -0.493, 0.77), "paint_cream", rot=(0.0, 0.0, 55.0))
    m.box((1.84, 0.14, 0.2), (0.0, -2.12, 0.6), "metal_dark")
    m.box((1.2, 0.05, 0.22), (0.0, -2.1, 0.82), "dark")
    for x in (-0.7, 0.7):
        m.box((0.3, 0.05, 0.16), (x, -2.1, 0.86), "paint_white")
    m.box((1.4, 0.9, 0.03), (0.1, -1.4, 1.045), "rust", rot=(-2.5, 0.0, 0.0))
    m.box((0.03, 0.6, 0.3), (0.897, -1.5, 0.75), "rust")
    m.box((0.03, 0.8, 0.25), (0.905, 1.3, 0.85), "rust")
    m.box((0.8, 0.5, 0.03), (-0.2, 0.0, 1.64), "rust")
    return m.finish(views=VIEWS)


def bus_wreck():
    """A bus, 2.6 x 10 m: the front door on the right side stands open, most windows are out."""
    m = Model("bus_wreck", "ruins")
    m.loft([chamfer_ring(-5.0, 1.15, 0.6, 2.9, 0.22), chamfer_ring(-4.7, 1.25, 0.45, 3.0, 0.25),
            chamfer_ring(4.8, 1.25, 0.45, 3.0, 0.25), chamfer_ring(5.0, 1.18, 0.55, 2.95, 0.22)], "paint_cream")
    for side in (-1, 1):
        m.box((0.02, 9.4, 0.85), (side * 1.252, 0.05, 1.0), "paint_teal")
    # Window bands: the door takes the place of the first window on the right.
    for index in range(7):
        y = -3.7 + 1.2 * index
        color = "rust" if index == 4 else "glass"
        m.box((0.03, 1.0, 0.8), (-1.25, y, 2.05), color)
        if index > 0:
            m.box((0.03, 1.0, 0.8), (1.25, y, 2.05), "glass" if index != 2 else "plank")
    m.box((0.05, 0.95, 2.0), (1.25, -3.75, 1.5), "dark")
    m.box((0.55, 0.05, 1.95), (1.5, -4.24, 1.5), "paint_teal", rot=(0.0, 0.0, -12.0))
    m.box((1.95, 0.04, 1.0), (0.0, -4.99, 2.0), "glass")
    m.box((1.5, 0.05, 0.25), (0.0, -4.99, 2.72), "dark")
    m.box((1.7, 0.04, 0.75), (0.0, 4.99, 2.1), "glass")
    for y, x_span in ((-5.03, 2.3), (5.02, 2.3)):
        m.box((x_span, 0.14, 0.25), (0.0, y, 0.68), "metal_dark")
    for x in (-0.8, 0.8):
        m.box((0.35, 0.04, 0.18), (x, -5.0, 1.05), "paint_white")
        m.box((0.3, 0.04, 0.2), (x, 5.0, 1.1), "paint_red")
    for y in (-3.2, 3.1):
        for side in (-1, 1):
            m.cyl(0.62, 0.3, (side * 1.115, y, 0.52), "dark", axis="X", sides=12)
            m.cyl(0.5, 0.3, (side * 1.14, y, 0.5), "rubber", axis="X", sides=12)
            m.cyl(0.27, 0.32, (side * 1.14, y, 0.5), "rust_dark", axis="X", sides=8)
    # Rust on the roof and the flanks.
    m.box((1.4, 2.2, 0.03), (0.2, -1.0, 3.0), "rust")
    m.box((1.0, 1.4, 0.03), (-0.3, 3.0, 3.0), "rust_dark")
    m.box((0.03, 1.6, 0.5), (-1.255, 2.4, 1.1), "rust")
    m.box((0.03, 1.1, 0.4), (1.255, 0.6, 0.95), "rust")
    return m.finish(views=VIEWS)


for build in (car_wreck_a, car_wreck_b, bus_wreck):
    result[build.__name__] = build()
result["suffixed"] = [name for entry in result.values() for name in entry["nodes"] if "." in name]
