"""The AK-pattern rifle as interchangeable parts: weapons/ak.glb.

Every part is a node below the root `ak`, placed where it sits when fitted. docs/game/models.md names the nodes.
"""

import importlib

import kz_weapons

importlib.reload(kz_weapons)
from kz_weapons import Kit, mirror

BORE = 0.038        # the bore axis above the origin
GAS = 0.060         # the axis of the gas tube
REAR = 0.045        # the rear face of the receiver, where a stock begins
FRONT = -0.215      # the front face of the receiver, where a handguard begins
TOP = 0.050         # the edge the cover sits on
COVER_TOP = 0.072
RAIL_TOP = COVER_TOP + kz_weapons.RAIL_H
MUZZLE = -0.585     # the muzzle of barrel_415, where the muzzle devices are placed
GAS_BLOCK = -0.385  # the rear face of the gas block of a full-length barrel
GAS_BLOCK_SHORT = -0.315


def receiver(k, m):
    k.side(m.steel, 0.034, [(REAR, 0.012), (REAR, TOP), (FRONT, TOP), (FRONT, 0.0), (0.03, 0.0)])
    # The rear sight block over the chamber: every barrel and handguard meets it.
    k.side(m.steel, 0.03, [(FRONT, 0.044), (FRONT, 0.076), (-0.262, 0.076), (-0.275, 0.068), (-0.275, 0.044)])
    k.b(m.steel, 0.012, -0.033, -0.108, -0.034, -0.031)
    k.b(m.steel, 0.012, -0.102, -0.112, -0.034, 0.0)
    k.b(m.steel, 0.005, -0.058, -0.064, -0.024, 0.0, rot=(-15.0, 0.0, 0.0))
    k.b(m.steel, 0.003, -0.02, -0.15, 0.022, 0.034, x=-0.0185, rot=(4.0, 0.0, 0.0))
    # The ejection port, open behind the bolt.
    k.b(m.dark, 0.002, -0.07, -0.2, 0.0395, 0.0525, x=-0.0168)
    k.b(m.steel, 0.004, -0.045, -0.15, 0.014, 0.03, x=0.019)
    k.part("receiver")


def bolt(k, m):
    """The bolt carrier in the ejection port with its handle. The game draws it back 8 cm."""
    k.b(m.bare, 0.003, -0.105, -0.2, 0.04, 0.052, x=-0.0185)
    k.cx(m.bare, 0.0042, -0.044, -0.019, -0.168, 0.05, sides=6)
    k.part("bolt")


def barrel(k, m, name, muzzle, radius=0.008, gas=GAS_BLOCK, sight=None):
    """A barrel with its gas block and front sight. `sight` is the rear face of the sight base; without it the
    sight stands on the gas block."""
    k.c(m.steel, radius, -0.2, muzzle + 0.014, BORE)
    k.c(m.steel, 0.0065, muzzle + 0.014, muzzle, BORE)
    k.side(m.steel, 0.02, [(gas, 0.028), (gas, 0.07), (gas - 0.02, 0.07), (gas - 0.045, 0.048), (gas - 0.045, 0.028)])
    base = gas - 0.01 if sight is None else sight
    k.b(m.steel, 0.018, base, base - 0.035, 0.027, 0.05)
    for x in (-0.008, 0.008):
        k.side(m.steel, 0.003, [(base - 0.004, 0.05), (base - 0.008, 0.086), (base - 0.02, 0.086),
                                (base - 0.032, 0.05)], x=x)
    k.cz(m.steel, 0.0016, 0.05, 0.0845, 0.0, base - 0.014, sides=6)
    k.point(f"{name}_muzzle", k.part(name), (0.0, muzzle, BORE))


def barrels(k, m):
    barrel(k, m, "barrel_590", -0.76, radius=0.0105, sight=-0.7)
    barrel(k, m, "barrel_415", MUZZLE, sight=-0.525)
    barrel(k, m, "barrel_314", -0.484, sight=-0.43)
    barrel(k, m, "barrel_210", -0.38, gas=GAS_BLOCK_SHORT)


LOWER_WOOD = mirror([(-0.019, 0.046), (-0.022, 0.028), (-0.018, 0.008), (-0.008, 0.003)])
LOWER_SLAB = mirror([(-0.02, 0.046), (-0.021, 0.02), (-0.014, 0.004)])
LOWER_RAIL = mirror([(-0.02, 0.046), (-0.02, 0.012), (-0.012, 0.006)])
UPPER_ROUND = mirror([(-0.018, 0.046), (-0.018, 0.062), (-0.01, 0.072)])
UPPER_RAIL = mirror([(-0.016, 0.046), (-0.016, 0.066), (-0.01, COVER_TOP)])


def handguard(k, m, name, style, end, gas):
    """A lower handguard from the receiver to `end`, with the gas tube and its cover up to the gas block."""
    k.c(m.steel, 0.0085, -0.27, gas - 0.005, GAS)
    if style == "rail":
        k.sect(m.anod, LOWER_RAIL, FRONT, end - 0.012)
        k.sect(m.anod, UPPER_RAIL, -0.278, gas)
        k.rail(m.anod, -0.278, gas, COVER_TOP)
        k.rail(m.anod, FRONT - 0.008, end - 0.01, 0.006, face="bottom")
        k.rail(m.anod, FRONT - 0.008, end - 0.01, 0.028, x=0.02, face="left")
        k.rail(m.anod, FRONT - 0.008, end - 0.01, 0.028, x=-0.02, face="right")
        return k.part(name)
    mat = m.wood if style == "wood" else m.black
    k.sect(mat, LOWER_WOOD if style == "wood" else LOWER_SLAB, FRONT, end)
    k.sect(mat, UPPER_ROUND, -0.285, gas + 0.01)
    k.b(m.steel, 0.04, end + 0.002, end - 0.008, 0.006, 0.05)
    k.b(m.steel, 0.034, -0.275, -0.285, 0.046, 0.071)
    k.b(m.steel, 0.034, gas + 0.01, gas, 0.046, 0.071)
    if style == "polymer":
        for z in (0.012, 0.021, 0.03):
            for x in (-0.0215, 0.0215):
                k.b(mat, 0.003, FRONT - 0.02, end + 0.015, z - 0.002, z + 0.002, x=x)
    return k.part(name)


def handguards(k, m):
    handguard(k, m, "handguard_wood", "wood", -0.36, GAS_BLOCK)
    handguard(k, m, "handguard_polymer", "polymer", -0.36, GAS_BLOCK)
    handguard(k, m, "handguard_rail", "rail", -0.36, GAS_BLOCK)
    handguard(k, m, "handguard_short_wood", "wood", -0.305, GAS_BLOCK_SHORT)
    handguard(k, m, "handguard_short_rail", "rail", -0.3, GAS_BLOCK_SHORT)


DOME = mirror([(-0.017, TOP), (-0.017, 0.063), (-0.01, COVER_TOP)])
RIB = mirror([(-0.018, TOP), (-0.018, 0.0635), (-0.0105, COVER_TOP + 0.001)])


def covers(k, m):
    k.sect(m.steel, DOME, REAR - 0.003, FRONT)
    for y in (-0.005, -0.055, -0.105, -0.155):
        k.sect(m.steel, RIB, y, y - 0.014)
    k.b(m.steel, 0.008, REAR + 0.003, REAR - 0.003, 0.054, 0.062)
    k.part("cover_standard")
    k.sect(m.steel, DOME, REAR - 0.003, FRONT)
    k.rail(m.steel, 0.036, -0.212, COVER_TOP)
    k.b(m.steel, 0.008, REAR + 0.003, REAR - 0.003, 0.054, 0.062)
    k.part("cover_rail")


def stocks(k, m):
    k.side(m.wood, 0.036, [(REAR, 0.048), (0.275, 0.03), (0.275, -0.085), (0.262, -0.087), (REAR, 0.006)])
    k.b(m.steel, 0.038, 0.275, 0.279, -0.088, 0.031)
    k.part("stock_wood")
    k.b(m.steel, 0.034, REAR, REAR + 0.014, 0.006, 0.05)
    k.side(m.black, 0.034, [(REAR + 0.012, 0.049), (0.283, 0.038), (0.283, -0.078), (0.27, -0.08),
                            (REAR + 0.012, 0.008)])
    for x in (-0.0172, 0.0172):
        k.b(m.dark, 0.002, 0.1, 0.25, -0.006, 0.01, x=x, rot=(-9.0, 0.0, 0.0))
    k.b(m.dark, 0.036, 0.283, 0.288, -0.08, 0.039)
    k.part("stock_polymer")
    k.b(m.steel, 0.034, REAR, REAR + 0.016, 0.006, 0.05)
    k.side(m.steel, 0.012, [(0.058, 0.048), (0.27, 0.04), (0.27, 0.03), (0.058, 0.038)])
    k.side(m.steel, 0.012, [(0.058, 0.018), (0.058, 0.008), (0.262, -0.078), (0.27, -0.07)])
    k.b(m.steel, 0.028, 0.268, 0.275, -0.082, 0.042)
    k.part("stock_skeleton")
    k.b(m.anod, 0.034, REAR, REAR + 0.02, 0.004, 0.05)
    k.c(m.anod, 0.0135, REAR + 0.015, 0.245, BORE, sides=10)
    k.c(m.steel, 0.017, REAR + 0.02, REAR + 0.03, BORE)
    k.side(m.black, 0.036, [(0.12, 0.056), (0.268, 0.056), (0.274, 0.048), (0.274, -0.062), (0.262, -0.066),
                            (0.236, -0.03), (0.205, 0.012), (0.12, 0.018)])
    k.part("stock_tube")


def grips(k, m):
    k.side(m.bakelite, 0.028, [(-0.04, 0.0), (0.0, 0.0), (0.04, -0.09), (0.036, -0.097), (0.004, -0.097),
                               (-0.04, -0.014)])
    k.part("grip_bakelite")
    k.side(m.black, 0.03, [(-0.04, 0.0), (0.0, 0.0), (0.042, -0.092), (0.037, -0.101), (0.0, -0.101),
                           (-0.04, -0.014)])
    for x in (-0.0155, 0.0155):
        k.side(m.black, 0.002, [(-0.022, -0.02), (0.002, -0.02), (0.03, -0.084), (0.006, -0.084)], x=x)
    k.part("grip_polymer")
    k.side(m.tan, 0.032, [(-0.04, 0.0), (0.014, 0.0), (0.016, -0.008), (0.008, -0.02), (0.032, -0.1),
                          (-0.008, -0.106), (-0.014, -0.066), (-0.022, -0.042), (-0.04, -0.016)])
    k.part("grip_ergo")


def magazines(k, m):
    k.arc(m.steel, 0.026, -0.184, 0.066, 0.2, -4.0, 52.0)
    k.arc(m.steel, 0.029, -0.157, 0.012, 0.2, 2.0, 50.0)
    k.arc(m.steel, 0.029, -0.186, 0.07, 0.2, 52.0, 53.5, steps=1)
    k.part("mag_762_30")
    k.side(m.steel, 0.026, [(-0.118, 0.012), (-0.184, 0.012), (-0.2, -0.07), (-0.125, -0.07)])
    k.cx(m.steel, 0.078, -0.036, 0.036, -0.165, -0.125, sides=14)
    k.cx(m.steel, 0.022, -0.04, 0.04, -0.165, -0.125)
    k.b(m.steel, 0.006, -0.158, -0.172, -0.2, -0.05, x=0.038)
    k.part("mag_762_drum")
    for name, mat, bend in (("mag_545_30", m.plum, 27.0), ("mag_545_45", m.black, 38.0)):
        k.arc(mat, 0.026, -0.181, 0.062, 0.4, -2.0, bend)
        k.arc(mat, 0.029, -0.156, 0.012, 0.4, 1.0, bend - 1.0)
        k.arc(mat, 0.029, -0.183, 0.066, 0.4, bend, bend + 0.8, steps=1)
        k.part(name)
    k.arc(m.black, 0.026, -0.181, 0.062, 0.55, -1.5, 20.0)
    for angle in (4.0, 8.0, 12.0, 16.0):
        k.arc(m.black, 0.029, -0.179, 0.058, 0.55, angle, angle + 1.2, steps=1)
    k.arc(m.black, 0.03, -0.184, 0.068, 0.55, 20.0, 20.8, steps=1)
    k.part("mag_556_30")


def muzzles(k, m):
    y, at = MUZZLE, (0.0, MUZZLE, BORE)
    k.c(m.steel, 0.0105, y, y - 0.016, BORE)
    k.side(m.steel, 0.015, [(y - 0.015, BORE - 0.0105), (y - 0.03, BORE - 0.0105), (y - 0.015, BORE + 0.005)])
    k.part("muzzle_slant", at)
    k.c(m.steel, 0.0105, y, y - 0.024, BORE)
    k.c(m.steel, 0.0135, y - 0.024, y - 0.05, BORE, sides=10)
    k.b(m.steel, 0.022, y - 0.05, y - 0.08, BORE - 0.012, BORE + 0.012)
    k.b(m.dark, 0.0236, y - 0.056, y - 0.075, BORE - 0.007, BORE + 0.007)
    k.b(m.dark, 0.006, y - 0.03, y - 0.042, BORE + 0.01, BORE + 0.0136)
    k.c(m.steel, 0.011, y - 0.08, y - 0.084, BORE)
    k.part("muzzle_brake", at)
    k.c(m.steel, 0.0125, y, y - 0.042, BORE, sides=10)
    k.c(m.steel, 0.011, y - 0.042, y - 0.07, BORE, sides=10, r1=0.017)
    k.c(m.dark, 0.014, y - 0.0695, y - 0.0706, BORE, sides=10)
    k.part("muzzle_booster", at)
    k.c(m.steel, 0.0105, y, y - 0.05, BORE)
    for angle in (0.0, 90.0, 180.0, 270.0):
        k.radial(m.dark, 0.004, 0.003, y - 0.018, y - 0.044, 0.0093, angle, BORE)
    k.part("muzzle_flash_hider", at)
    kz_weapons.suppressor(k, m, "muzzle_suppressor", at, 0.02, 0.19)


def sights(k, m):
    k.side(m.steel, 0.012, [(-0.268, 0.071), (-0.268, 0.076), (-0.224, 0.082), (-0.224, 0.076)])
    k.b(m.steel, 0.018, -0.218, -0.224, 0.076, 0.082)
    for x in (-0.006, 0.006):
        k.b(m.steel, 0.006, -0.218, -0.224, 0.082, 0.0865, x=x)
    k.b(m.steel, 0.02, -0.238, -0.246, 0.074, 0.083)
    k.part("sight_rear_leaf")
    kz_weapons.reflex(k, m, "sight_reflex", -0.1, RAIL_TOP)
    kz_weapons.holo(k, m, "sight_holo", -0.09, RAIL_TOP)
    kz_weapons.prism_scope(k, m, "scope_prism", -0.08, RAIL_TOP)
    kz_weapons.lpvo(k, m, "scope_lpvo", -0.085, RAIL_TOP)
    # A scope on a mount that clamps to the rail on the left of the receiver and reaches over the cover.
    centre = 0.118
    k.b(m.steel, 0.006, -0.05, -0.15, 0.012, 0.032, x=0.024)
    for y in (-0.066, -0.122):
        k.b(m.steel, 0.006, y, y - 0.012, 0.03, 0.1, x=0.027)
    k.b(m.steel, 0.034, -0.06, -0.14, 0.097, 0.105, x=0.013)
    k.c(m.steel, 0.0135, -0.01, -0.19, centre, sides=10)
    k.c(m.black, 0.018, 0.04, -0.012, centre, sides=10)
    k.c(m.steel, 0.0135, -0.19, -0.205, centre, sides=10, r1=0.019)
    k.c(m.steel, 0.019, -0.205, -0.245, centre, sides=10)
    k.c(m.lens, 0.015, 0.0406, 0.039, centre, sides=10)
    k.c(m.lens_red, 0.016, -0.244, -0.2456, centre, sides=10)
    k.cz(m.steel, 0.01, centre + 0.012, centre + 0.028, 0.0, -0.1)
    k.cx(m.steel, 0.01, -0.03, -0.012, -0.1, centre)
    k.part("scope_side")


def accessories(k, m):
    kz_weapons.foregrip_vertical(k, m, "foregrip_vertical", -0.28, 0.006)
    kz_weapons.foregrip_angled(k, m, "foregrip_angled", -0.262, 0.006)
    kz_weapons.light(k, m, "tactical_light", -0.268, 0.028, 0.021, side=-1.0)
    kz_weapons.laser(k, m, "tactical_laser", -0.268, 0.028, 0.021, side=1.0)


BUILDS = {
    "ak_wood": ["receiver", "bolt", "barrel_415", "handguard_wood", "cover_standard", "stock_wood", "grip_bakelite",
                "mag_762_30", "muzzle_slant", "sight_rear_leaf"],
    "ak_short": ["receiver", "bolt", "barrel_210", "handguard_short_wood", "cover_standard", "stock_skeleton",
                 "grip_polymer", "mag_545_30", "sight_rear_leaf"],
    "ak_rail": ["receiver", "bolt", "barrel_415", "handguard_rail", "cover_rail", "stock_tube", "grip_ergo", "mag_556_30",
                "muzzle_suppressor", "scope_lpvo", "foregrip_vertical", "tactical_light", "tactical_laser"],
    "ak_long": ["receiver", "bolt", "barrel_590", "handguard_polymer", "cover_standard", "stock_polymer", "grip_polymer",
                "mag_762_drum", "muzzle_brake", "sight_rear_leaf", "scope_side"],
    "ak_carbine": ["receiver", "bolt", "barrel_314", "handguard_polymer", "cover_rail", "stock_polymer", "grip_polymer",
                   "mag_545_45", "muzzle_booster", "sight_rear_leaf", "sight_holo", "foregrip_angled"],
}

CLOSE_UPS = ["muzzle_slant", "muzzle_brake", "muzzle_booster", "muzzle_flash_hider", "sight_reflex", "sight_holo",
             "scope_prism", "sight_rear_leaf", "handguard_short_rail", "grip_ergo", "mag_762_30"]

kit = Kit("ak", "ak")
try:
    colours = kz_weapons.materials()
    for build in (receiver, bolt, barrels, handguards, covers, stocks, grips, magazines, muzzles, sights, accessories):
        build(kit, colours)
    result = kit.export("weapons/ak")
    result["lengths"] = {name: kit.extent(parts) for name, parts in BUILDS.items()}
    for name, parts in BUILDS.items():
        kit.preview(name, parts, azimuth=90.0, elevation=6.0, distance_factor=1.3, size=(1500, 620))
    kit.preview("ak_rail_right", BUILDS["ak_rail"], azimuth=-55.0, elevation=20.0, distance_factor=1.3,
                size=(1500, 700))
    kit.preview("ak_wood_front", BUILDS["ak_wood"], azimuth=35.0, elevation=25.0, distance_factor=1.3,
                size=(1500, 700))
    for part in CLOSE_UPS:
        kit.preview(f"ak_part_{part}", [part], azimuth=120.0, elevation=20.0, size=(480, 360))
finally:
    kit.discard()
