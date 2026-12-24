"""The crashed transport helicopter: a hull on its side, the tail boom snapped off behind it.

Writes ruins/heli_crash. It is long along Y with its nose to the front (-Y), and cannot be entered.
"""

import importlib

import kz
import kz_world

importlib.reload(kz_world)
from kz_world import Model, chamfer_ring, hexa_sides

result = {}


def heli_crash():
    m = Model("heli_crash", "ruins")
    rings = [chamfer_ring(-4.6, 0.4, 0.75, 1.3, 0.12), chamfer_ring(-4.0, 0.9, 0.35, 1.95, 0.3),
             chamfer_ring(-3.0, 1.1, 0.2, 2.3, 0.35), chamfer_ring(1.0, 1.1, 0.2, 2.3, 0.35)]
    burnt = [rings[3], chamfer_ring(2.0, 0.8, 0.8, 2.25, 0.3), chamfer_ring(2.7, 0.42, 1.35, 2.15, 0.15)]
    m.loft(rings, "canvas")
    m.loft(burnt, "soot")
    middle = (0.0, -3.5, 1.1)
    # The cockpit glazing: the nose faces that look up and forward, and a window on each side behind them.
    for low, high in ((4, 5), (3, 4), (5, 6)):
        m.panel([rings[0][low], rings[0][high], rings[1][high], rings[1][low]], "glass", shrink=0.86,
                away_from=middle)
    for low, high in ((3, 4), (5, 6), (2, 3), (6, 7)):
        m.panel([rings[1][low], rings[1][high], rings[2][high], rings[2][low]], "glass", shrink=0.72,
                away_from=middle)
    # The cargo door on the right: an open, dark doorway and the leaf pushed back along the hull.
    m.box((0.04, 1.5, 1.5), (1.1, -1.7, 1.2), "dark")
    m.box((0.06, 1.5, 1.5), (1.14, -0.1, 1.2), "canvas_dark")
    for y in (-1.9, -0.7, 0.5):
        m.cyl(0.2, 0.05, (-1.1, y, 1.5), "glass", axis="X", sides=6)
    # The engines on the roof, the mast and what is left of the rotor.
    cowl_low, cowl_high = (-0.62, -2.4, 0.62, 0.5), (-0.42, -2.0, 0.42, 0.2)
    m.hexa(cowl_low, cowl_high, 2.28, 2.86, "canvas_dark")
    m.panel(hexa_sides(cowl_low, cowl_high, 2.28, 2.86)["front"], "dark", shrink=0.7, away_from=(0.0, -1.0, 2.5))
    m.cyl(0.14, 1.5, (0.0, -0.4, 2.52), "soot", axis="X", sides=6)
    m.cyl(0.12, 0.5, (0.0, -1.0, 3.05), "metal_dark", sides=6)
    m.cyl(0.32, 0.14, (0.0, -1.0, 3.3), "metal_dark", sides=8)
    blade = (0.3, 0.05)
    m.box((2.6, *blade), (1.33, -1.48, 2.55), "dark", rot=(0.0, 28.0, -20.0))
    m.box((1.4, *blade), (-0.93, -0.66, 3.44), "dark", rot=(0.0, -8.0, 160.0))
    m.box((1.6, *blade), (-0.375, -2.03, 3.2), "dark", rot=(0.0, 5.0, 250.0))
    m.box((1.6, *blade), (-0.785, -3.156, 2.44), "dark", rot=(0.0, 60.0, 250.0))
    # The left main wheel still hangs on its strut: the right one was torn off.
    m.box((0.6, 0.12, 0.12), (-1.3, 0.3, 0.42), "metal_dark")
    m.cyl(0.28, 0.2, (-1.6, 0.3, 0.32), "rubber", axis="X", sides=10)
    m.box((0.9, 0.7, 0.03), (0.3, -2.4, 2.3), "rust")
    m.box((0.03, 1.2, 0.6), (-1.105, -2.2, 0.8), "soot")
    # Everything so far is the hull: it lies rolled onto its right side with the nose dug in.
    m.move(m.parts, rot=(4.0, 12.0, 0.0), by=(0.0, 0.0, -0.1))

    # The tail boom on the ground behind, with its fin, stabiliser and tail rotor.
    m.lathe([(0.4, 0.0), (0.2, 2.6)], "canvas", sides=6, at=(0.45, 2.95, 0.42), rot=(-93.4, 0.0, -25.0))
    m.box((0.08, 0.75, 1.15), (1.62, 5.2, 0.72), "canvas", rot=(24.0, 0.0, -25.0))
    m.box((1.3, 0.3, 0.05), (1.4, 4.75, 0.42), "canvas", rot=(0.0, 6.0, -25.0))
    for turn in (20.0, 110.0):
        m.box((0.04, 0.9, 0.12), (1.78, 5.42, 1.18), "dark", rot=(turn, 0.0, -25.0))
    m.cyl(0.07, 0.14, (1.76, 5.41, 1.18), "metal_dark", axis="X", sides=6)
    # Torn parts around the hull: a blade, the other wheel, bent panels.
    m.box((2.6, *blade), (-1.75, 1.6, 0.04), "dark", rot=(0.0, 0.0, 84.0))
    m.cyl(0.28, 0.2, (2.0, 1.3, 0.11), "rubber", sides=10, rot=(8.0, 0.0, 0.0))
    m.box((0.9, 0.6, 0.04), (2.0, -3.6, 0.06), "canvas", rot=(0.0, 9.0, 30.0))
    m.box((0.6, 0.4, 0.04), (-1.6, -3.9, 0.08), "canvas_dark", rot=(12.0, 0.0, -20.0))
    m.box((0.5, 0.5, 0.04), (-0.6, 3.4, 0.05), "soot", rot=(0.0, -8.0, 50.0))
    return m.finish(views=((24.0, 35.0), (28.0, 215.0), (30.0, 125.0)))


result["heli_crash"] = heli_crash()
result["suffixed"] = [name for entry in result.values() for name in entry["nodes"] if "." in name]
