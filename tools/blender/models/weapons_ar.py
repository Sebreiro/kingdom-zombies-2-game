"""The AR-15-pattern rifle as interchangeable parts: weapons/ar.glb.

Every part is a node below the root `ar`, placed where it sits when fitted. docs/game/models.md names the nodes.
"""

import importlib

import kz_weapons

importlib.reload(kz_weapons)
from kz_weapons import Kit, mirror, scaled

BORE = 0.05         # the bore axis above the origin, which is also the axis of the buffer tube
SEAM = 0.031        # where the upper lies on the lower
REAR = 0.016        # the rear face of the upper
FRONT = -0.176      # the front face of the upper, where a barrel and a handguard begin
BODY_TOP = 0.066
RAIL_TOP = 0.081
SIGHT_LINE = 0.113   # the iron sights: the hole of the rear sight and the tip of the front post
RING = 0.034        # the rear face of the ring that holds the buffer tube, where a stock begins
MUZZLE = FRONT + 0.018 - 0.368   # the muzzle of barrel_368, where the muzzle devices are placed
GUARD = FRONT - 0.014            # where a handguard begins behind its barrel nut
GAS_RIFLE, GAS_MID, GAS_CARBINE = -0.507, -0.43, -0.367

BODY = mirror([(-0.0125, SEAM), (-0.0165, 0.04), (-0.0165, 0.058), (-0.011, BODY_TOP)])
TRIANGLE = mirror([(-0.024, 0.022), (-0.031, 0.034), (-0.012, 0.079)])
QUAD = mirror([(-0.015, 0.027), (-0.022, 0.034), (-0.022, 0.066), (-0.015, 0.073)])
OCTAGON = mirror([(-0.008, 0.031), (-0.019, 0.042), (-0.019, 0.058), (-0.008, 0.069)])


def lower(k, m):
    k.side(m.anod, 0.024, [(RING, SEAM), (-0.18, SEAM), (-0.18, 0.014), (-0.17, -0.036), (-0.098, -0.03),
                           (-0.094, -0.002), (0.004, -0.002), (0.02, 0.012), (RING, 0.016)])
    k.side(m.anod, 0.028, [(-0.176, 0.026), (-0.17, -0.036), (-0.098, -0.03), (-0.096, 0.026)])
    k.b(m.anod, 0.024, REAR, RING, SEAM, BORE)
    k.c(m.anod, 0.0165, REAR, RING, BORE, sides=10)
    k.c(m.anod, 0.0145, RING, 0.215, BORE, sides=10)
    k.c(m.steel, 0.018, RING, RING + 0.008, BORE, sides=10)
    k.b(m.anod, 0.012, -0.034, -0.098, -0.034, -0.031)
    k.b(m.steel, 0.005, -0.058, -0.064, -0.024, -0.002, rot=(-12.0, 0.0, 0.0))
    k.b(m.steel, 0.003, -0.102, -0.116, 0.004, 0.014, x=-0.0145)
    k.b(m.steel, 0.003, -0.086, -0.096, 0.014, 0.03, x=0.0135)
    k.b(m.steel, 0.003, -0.008, -0.03, 0.013, 0.018, x=0.0135)
    k.part("lower")


def upper_body(k, m, assist):
    k.sect(m.anod, BODY, REAR, FRONT)
    k.c(m.anod, 0.0155, FRONT, FRONT - 0.012, BORE, sides=10)
    # The ejection port, with its dust cover hanging open below it.
    k.b(m.dark, 0.002, -0.075, -0.15, 0.04, 0.055, x=-0.0163)
    k.b(m.steel, 0.002, -0.077, -0.148, 0.025, 0.0395, x=-0.0185, rot=(0.0, 12.0, 0.0))
    if assist:
        k.c(m.anod, 0.006, 0.012, -0.024, 0.054, x=-0.021, sides=6)
        k.side(m.anod, 0.007, [(-0.058, 0.042), (-0.058, 0.058), (-0.074, 0.05)], x=-0.019)


def peep(k, mat, y, z):
    """A rear aperture: a small frame round a hole at the height z."""
    for x in (-0.004, 0.004):
        k.b(mat, 0.003, y + 0.002, y - 0.002, z - 0.006, z + 0.0055, x=x)
    k.b(mat, 0.011, y + 0.002, y - 0.002, z + 0.0025, z + 0.0055)
    k.b(mat, 0.011, y + 0.002, y - 0.002, z - 0.006, z - 0.0025)


def handle(k, m, base, top, knob, wheel):
    """A carry handle with its rear sight, standing on the height `base` with its bar at `top`."""
    k.side(m.anod, 0.018, [(0.012, base), (0.012, top + 0.004), (-0.026, top + 0.004), (-0.032, top),
                           (-0.118, top - 0.004), (-0.152, base), (-0.13, base), (-0.108, top - 0.016),
                           (-0.034, top - 0.012), (-0.024, base)])
    for x in (-0.0105, 0.0105):
        k.b(m.anod, 0.004, 0.01, -0.022, top, top + 0.014, x=x)
    peep(k, m.steel, -0.006, top + 0.008)
    k.cx(m.steel, knob, -0.0125 - knob * 1.4, -0.0125, -0.006, top + 0.007)
    if wheel:
        k.cz(m.steel, 0.0125, top - 0.006, top + 0.001, 0.0, -0.006, sides=10)


def uppers(k, m):
    upper_body(k, m, False)
    handle(k, m, BODY_TOP, SIGHT_LINE - 0.008, 0.005, False)
    k.part("upper_a1")
    upper_body(k, m, True)
    handle(k, m, BODY_TOP, SIGHT_LINE - 0.008, 0.009, True)
    k.part("upper_a2")
    upper_body(k, m, True)
    k.b(m.anod, 0.02, 0.01, FRONT, BODY_TOP - 0.002, 0.0735)
    k.rail(m.anod, 0.01, FRONT, 0.073)
    k.part("upper_flat")


def bolt(k, m):
    """The bolt carrier in the ejection port. Its origin is the rear edge of the port: the game shortens it to there
    as it goes back into the receiver."""
    k.b(m.bare, 0.003, -0.075, -0.149, 0.041, 0.054, x=-0.0166)
    k.part("bolt", (0.0, -0.075, 0.0475))


def barrel(k, m, name, length, gas):
    muzzle = round(FRONT + 0.018 - length, 4)
    k.c(m.steel, 0.009, FRONT + 0.006, muzzle + 0.016, BORE)
    k.c(m.steel, 0.0065, muzzle + 0.016, muzzle, BORE)
    k.c(m.steel, 0.0125, gas + 0.014, gas - 0.014, BORE)
    k.c(m.bare, 0.0025, FRONT + 0.006, gas, BORE + 0.0135, sides=6)
    k.point(f"{name}_muzzle", k.part(name), (0.0, muzzle, BORE))


def barrels(k, m):
    barrel(k, m, "barrel_508", 0.508, GAS_RIFLE)
    barrel(k, m, "barrel_406", 0.406, GAS_MID)
    barrel(k, m, "barrel_368", 0.368, GAS_CARBINE)
    barrel(k, m, "barrel_262", 0.262, GAS_CARBINE)


def front_sight(k, m, y):
    """The triangular front sight tower, clamped round the barrel from y forward: it covers the gas block."""
    k.side(m.steel, 0.012, [(y, 0.038), (y, 0.062), (y - 0.022, 0.102), (y - 0.042, 0.102), (y - 0.046, 0.062),
                            (y - 0.046, 0.038), (y - 0.035, 0.038), (y - 0.035, 0.066), (y - 0.03, 0.09),
                            (y - 0.024, 0.09), (y - 0.013, 0.066), (y - 0.013, 0.038)])
    k.c(m.steel, 0.0135, y, y - 0.046, BORE)
    for x in (-0.007, 0.007):
        k.b(m.steel, 0.003, y - 0.024, y - 0.04, 0.102, 0.117, x=x)
    k.cz(m.steel, 0.0016, 0.102, SIGHT_LINE, 0.0, y - 0.032, sides=6)
    k.b(m.steel, 0.008, y - 0.03, y - 0.046, 0.028, 0.04)


def classic_guard(k, m, name, end, r0=None, r1=None, ribs=0):
    """A two-piece polymer handguard between the slip ring and the front sight tower: round, or triangular."""
    start = FRONT - 0.02
    k.c(m.steel, 0.02, FRONT - 0.004, start, BORE, sides=10, r1=0.027)
    if r0 is None:
        k.sect(m.black, TRIANGLE, start, end, front=scaled(TRIANGLE, 0.8, BORE))
    else:
        k.c(m.black, r0, start, end, BORE, sides=12, r1=r1)
    for index in range(ribs):
        t = (index + 0.7) / (ribs + 0.4)
        y = start + (end - start) * t
        k.c(m.black, r0 + (r1 - r0) * t + 0.0015, y + 0.004, y - 0.004, BORE, sides=12)
    k.c(m.steel, 0.021, end, end - 0.004, BORE, sides=10)
    front_sight(k, m, end - 0.004)
    return k.part(name)


def quad_guard(k, m, name, end):
    k.c(m.anod, 0.0195, FRONT - 0.004, GUARD - 0.002, BORE, sides=10)
    k.sect(m.anod, QUAD, GUARD, end)
    k.rail(m.anod, GUARD, end, 0.073)
    k.rail(m.anod, GUARD - 0.01, end, 0.027, face="bottom")
    k.rail(m.anod, GUARD - 0.01, end, BORE, x=0.022, face="left")
    k.rail(m.anod, GUARD - 0.01, end, BORE, x=-0.022, face="right")
    return k.part(name)


def handguards(k, m):
    classic_guard(k, m, "handguard_a1", -0.48)
    classic_guard(k, m, "handguard_a2", -0.48, 0.0275, 0.024, 9)
    classic_guard(k, m, "handguard_carbine", -0.34, 0.029, 0.027, 5)
    quad_guard(k, m, "handguard_quad_rifle", -0.49)
    quad_guard(k, m, "handguard_quad_carbine", -0.352)
    quad_guard(k, m, "handguard_cqb", -0.335)
    k.c(m.anod, 0.0195, FRONT - 0.004, GUARD - 0.002, BORE, sides=10)
    k.sect(m.anod, OCTAGON, GUARD, -0.455)
    k.b(m.anod, 0.016, GUARD, -0.455, 0.067, 0.0735)
    k.rail(m.anod, GUARD, -0.455, 0.073)
    k.rail(m.anod, -0.235, -0.31, 0.031, face="bottom")
    for y in (-0.205, -0.33, -0.395):
        for x in (-0.0192, 0.0192):
            k.b(m.dark, 0.001, y, y - 0.04, 0.046, 0.054, x=x)
    k.part("handguard_slim")


def stocks(k, m):
    for name, rear in (("stock_a1", 0.274), ("stock_a2", 0.29)):
        k.side(m.black, 0.04, [(RING + 0.004, 0.07), (rear, 0.07), (rear, -0.062), (rear - 0.012, -0.064),
                               (RING + 0.004, 0.026)])
        k.b(m.dark, 0.042, rear, rear + 0.005, -0.065, 0.071)
        k.part(name)
    k.side(m.black, 0.036, [(0.105, 0.07), (0.264, 0.07), (0.272, 0.062), (0.272, -0.052), (0.26, -0.058),
                            (0.232, -0.02), (0.2, 0.024), (0.105, 0.03)])
    k.b(m.black, 0.012, 0.15, 0.195, 0.02, 0.03)
    k.part("stock_collapsible")
    k.side(m.tan, 0.032, [(0.1, 0.072), (0.268, 0.072), (0.275, 0.064), (0.275, -0.05), (0.262, -0.056),
                          (0.238, -0.02), (0.21, 0.022), (0.1, 0.028)])
    for x in (-0.022, 0.022):
        k.c(m.tan, 0.0125, 0.1, 0.262, 0.046, x=x)
    k.b(m.dark, 0.05, 0.275, 0.28, -0.052, 0.066)
    k.part("stock_crane")


def grips(k, m):
    k.side(m.black, 0.026, [(-0.036, -0.002), (0.004, -0.002), (0.012, 0.006), (0.014, -0.004), (0.042, -0.086),
                            (0.006, -0.096), (-0.036, -0.022)])
    k.part("grip_a1")
    k.side(m.black, 0.028, [(-0.036, -0.002), (0.004, -0.002), (0.012, 0.006), (0.014, -0.004), (0.042, -0.086),
                            (0.006, -0.096), (-0.015, -0.058), (-0.027, -0.053), (-0.023, -0.044),
                            (-0.036, -0.022)])
    for x in (-0.0145, 0.0145):
        k.side(m.dark, 0.002, [(-0.012, -0.03), (0.016, -0.026), (0.034, -0.08), (0.008, -0.086)], x=x)
    k.part("grip_a2")
    k.side(m.tan, 0.03, [(-0.036, -0.002), (0.004, -0.002), (0.018, 0.012), (0.022, 0.004), (0.016, -0.014),
                         (0.038, -0.092), (0.0, -0.102), (-0.02, -0.05), (-0.036, -0.024)])
    k.part("grip_ergo")


def curved(k, mat, w, bend):
    """A magazine that is straight in the well and bends below it."""
    k.b(mat, w, -0.102, -0.164, -0.07, 0.02)
    k.arc(mat, w, -0.164, 0.062, 0.3, 0.0, bend, zc=-0.07)
    k.arc(mat, w + 0.003, -0.166, 0.066, 0.3, bend, bend + 1.2, zc=-0.07, steps=1)


def magazines(k, m):
    k.side(m.alu, 0.022, [(-0.102, 0.02), (-0.163, 0.02), (-0.167, -0.112), (-0.106, -0.112)])
    k.side(m.alu, 0.025, [(-0.104, -0.112), (-0.169, -0.112), (-0.169, -0.117), (-0.104, -0.117)])
    for y in (-0.12, -0.146):
        k.b(m.alu, 0.024, y, y - 0.006, -0.105, -0.04)
    k.part("mag_20")
    curved(k, m.alu, 0.022, 19.0)
    for y in (-0.118, -0.144):
        k.b(m.alu, 0.024, y, y - 0.006, -0.07, -0.038)
    k.part("mag_30")
    curved(k, m.black, 0.024, 19.5)
    for angle in (5.0, 9.0, 13.0, 17.0):
        k.arc(m.black, 0.027, -0.162, 0.058, 0.3, angle, angle + 1.4, zc=-0.07, steps=1)
    k.part("mag_30_polymer")
    k.b(m.black, 0.022, -0.102, -0.164, -0.08, 0.02)
    k.cx(m.black, 0.062, -0.034, 0.034, -0.133, -0.125, sides=14)
    k.cx(m.black, 0.02, -0.038, 0.038, -0.133, -0.125)
    k.part("mag_drum")


def muzzles(k, m):
    y, at = MUZZLE, (0.0, MUZZLE, BORE)
    k.c(m.steel, 0.0095, y, y - 0.014, BORE)
    for angle in (90.0, 210.0, 330.0):
        k.radial(m.steel, 0.006, 0.004, y - 0.012, y - 0.045, 0.0072, angle, BORE)
    k.part("muzzle_prong", at)
    k.c(m.steel, 0.0105, y, y - 0.034, BORE)
    k.c(m.steel, 0.0105, y - 0.034, y - 0.04, BORE, r1=0.008)
    for angle in (0.0, 45.0, 90.0, 135.0, 180.0):
        k.radial(m.dark, 0.003, 0.003, y - 0.012, y - 0.032, 0.0095, angle, BORE)
    k.part("muzzle_birdcage", at)
    k.c(m.steel, 0.0105, y, y - 0.014, BORE)
    k.b(m.steel, 0.024, y - 0.014, y - 0.056, BORE - 0.01, BORE + 0.01)
    for port in (y - 0.022, y - 0.04):
        k.b(m.dark, 0.0256, port, port - 0.01, BORE - 0.006, BORE + 0.006)
    k.part("muzzle_brake", at)
    kz_weapons.suppressor(k, m, "muzzle_suppressor", at, 0.019, 0.17)


def sights(k, m):
    handle(k, m, RAIL_TOP, SIGHT_LINE - 0.005, 0.009, True)
    k.b(m.anod, 0.028, 0.012, -0.152, RAIL_TOP - 0.005, RAIL_TOP + 0.004)
    for y in (-0.02, -0.12):
        k.cx(m.steel, 0.006, 0.013, 0.021, y, RAIL_TOP)
    k.part("carry_handle")
    k.b(m.steel, 0.026, 0.006, -0.03, RAIL_TOP - 0.004, RAIL_TOP + 0.008)
    k.b(m.steel, 0.012, -0.004, -0.01, RAIL_TOP + 0.008, SIGHT_LINE - 0.006)
    peep(k, m.steel, -0.007, SIGHT_LINE)
    k.part("sight_rear_flip")
    k.b(m.steel, 0.026, -0.41, -0.442, RAIL_TOP - 0.004, RAIL_TOP + 0.008)
    for x in (-0.007, 0.007):
        k.b(m.steel, 0.003, -0.418, -0.434, RAIL_TOP + 0.008, SIGHT_LINE + 0.003, x=x)
    k.cz(m.steel, 0.0016, RAIL_TOP + 0.008, SIGHT_LINE, 0.0, -0.426, sides=6)
    k.part("sight_front_flip")
    kz_weapons.reflex(k, m, "sight_reflex", -0.13, RAIL_TOP)
    kz_weapons.holo(k, m, "sight_holo", -0.1, RAIL_TOP)
    kz_weapons.prism_scope(k, m, "scope_prism", -0.075, RAIL_TOP)
    kz_weapons.lpvo(k, m, "scope_lpvo", -0.08, RAIL_TOP)
    for name, reach in (("charging_handle", 0.0), ("charging_handle_extended", 0.008)):
        k.b(m.steel, 0.012, 0.03, -0.02, 0.0665, 0.0735)
        k.b(m.steel, 0.04, 0.03, 0.019, 0.064, 0.075)
        k.b(m.steel, 0.006 + reach, 0.032 + reach, 0.012, 0.063, 0.076, x=0.021 + reach / 2.0)
        k.part(name)


def accessories(k, m):
    kz_weapons.foregrip_vertical(k, m, "foregrip_vertical", -0.27, 0.027)
    kz_weapons.foregrip_angled(k, m, "foregrip_angled", -0.262, 0.027)
    kz_weapons.light(k, m, "tactical_light", -0.275, BORE, 0.022, side=-1.0)
    kz_weapons.laser(k, m, "tactical_laser", -0.275, BORE, 0.022, side=1.0)


BASE = ["lower", "bolt", "charging_handle"]
BUILDS = {
    "ar_a1": BASE + ["upper_a1", "barrel_508", "handguard_a1", "stock_a1", "grip_a1", "mag_20", "muzzle_prong"],
    "ar_a2": BASE + ["upper_a2", "barrel_508", "handguard_a2", "stock_a2", "grip_a2", "mag_30", "muzzle_birdcage"],
    "ar_carbine": BASE + ["upper_flat", "barrel_368", "handguard_carbine", "stock_collapsible", "grip_a2", "mag_30",
                          "muzzle_birdcage", "carry_handle"],
    "ar_quad": ["lower", "bolt", "charging_handle_extended", "upper_flat", "barrel_368", "handguard_quad_carbine",
                "stock_crane", "grip_ergo", "mag_30_polymer", "muzzle_suppressor", "sight_holo", "sight_rear_flip",
                "foregrip_vertical", "tactical_light", "tactical_laser"],
    "ar_slim": BASE + ["upper_flat", "barrel_406", "handguard_slim", "stock_collapsible", "grip_ergo",
                       "mag_30_polymer", "muzzle_brake", "scope_lpvo", "sight_front_flip", "foregrip_angled"],
    "ar_cqb": BASE + ["upper_flat", "barrel_262", "handguard_cqb", "stock_collapsible", "grip_a2", "mag_drum",
                      "muzzle_prong", "sight_reflex", "tactical_light"],
    "ar_long": BASE + ["upper_flat", "barrel_508", "handguard_quad_rifle", "stock_a2", "grip_a2", "mag_20",
                       "muzzle_brake", "scope_prism", "sight_front_flip", "sight_rear_flip"],
}

CLOSE_UPS = ["muzzle_prong", "muzzle_birdcage", "muzzle_brake", "sight_rear_flip", "sight_front_flip", "carry_handle",
             "charging_handle_extended", "upper_a2", "upper_flat", "lower", "stock_crane", "handguard_a1"]

kit = Kit("ar", "ar")
try:
    colours = kz_weapons.materials()
    for build in (lower, uppers, bolt, barrels, handguards, stocks, grips, magazines, muzzles, sights, accessories):
        build(kit, colours)
    result = kit.export("weapons/ar")
    result["lengths"] = {name: kit.extent(parts) for name, parts in BUILDS.items()}
    for name, parts in BUILDS.items():
        kit.preview(name, parts, azimuth=90.0, elevation=6.0, distance_factor=1.3, size=(1500, 620))
    kit.preview("ar_quad_right", BUILDS["ar_quad"], azimuth=-55.0, elevation=20.0, distance_factor=1.3,
                size=(1500, 700))
    kit.preview("ar_a2_front", BUILDS["ar_a2"], azimuth=35.0, elevation=25.0, distance_factor=1.3, size=(1500, 700))
    for part in CLOSE_UPS:
        kit.preview(f"ar_part_{part}", [part], azimuth=120.0, elevation=20.0, size=(480, 360))
finally:
    kit.discard()
