"""A full-size 9 mm service pistol as parts: weapons/pistol.glb.

Every part is a node below the root `pistol`, placed where it sits when fitted. docs/game/models.md names the nodes.
"""

import importlib

import kz_weapons

importlib.reload(kz_weapons)
from kz_weapons import Kit, mirror

BORE = 0.027        # the bore axis above the origin
FRAME_TOP = 0.012   # where the slide rides on the frame
SLIDE_TOP = 0.041
SLIDE_REAR, SLIDE_FRONT = 0.028, -0.168
MUZZLE = -0.172

SLIDE = mirror([(-0.013, FRAME_TOP), (-0.013, 0.034), (-0.009, SLIDE_TOP)])


def frame(k, m):
    # The dust cover, the tang over the web of the hand and the raked grip, in one outline.
    k.side(m.black, 0.028, [(0.021, 0.004), (0.021, FRAME_TOP), (-0.164, FRAME_TOP), (-0.164, -0.006),
                            (-0.052, -0.006), (-0.02, -0.105), (0.036, -0.099), (0.004, -0.006)])
    for x in (-0.0145, 0.0145):
        k.side(m.dark, 0.002, [(-0.04, -0.022), (-0.004, -0.018), (0.026, -0.092), (-0.014, -0.097)], x=x)
    k.b(m.black, 0.012, -0.036, -0.108, -0.045, -0.041)
    k.b(m.black, 0.012, -0.1, -0.108, -0.045, -0.006)
    k.b(m.steel, 0.005, -0.07, -0.076, -0.03, -0.006, rot=(-10.0, 0.0, 0.0))
    k.rail(m.black, -0.114, -0.16, -0.006, face="bottom", pitch=0.0115)
    k.b(m.steel, 0.003, -0.02, -0.062, 0.0, 0.006, x=0.0145)
    k.cx(m.steel, 0.004, 0.013, 0.0165, -0.04, -0.014, sides=6)
    k.part("frame")


def slide(k, m):
    k.sect(m.steel, SLIDE, SLIDE_REAR, SLIDE_FRONT)
    for y in (0.02, 0.013, 0.006, -0.001):
        for x in (-0.0132, 0.0132):
            k.b(m.dark, 0.001, y, y - 0.003, 0.016, 0.033, x=x)
    k.part("slide")


def barrel(k, m):
    k.c(m.steel, 0.0068, -0.03, MUZZLE, BORE)
    k.c(m.bare, 0.0045, MUZZLE + 0.001, MUZZLE - 0.0004, BORE)
    # The chamber hood shows where the slide is cut open for the spent case.
    k.b(m.bare, 0.0145, -0.052, -0.09, 0.03, SLIDE_TOP + 0.0006, x=-0.0064)
    k.point("barrel_muzzle", k.part("barrel"), (0.0, MUZZLE, BORE))


def magazines(k, m):
    k.side(m.steel, 0.02, [(-0.044, 0.004), (-0.012, 0.006), (0.022, -0.1), (-0.012, -0.104)])
    k.side(m.black, 0.03, [(-0.024, -0.105), (0.038, -0.098), (0.039, -0.105), (-0.023, -0.112)])
    k.part("mag_15")
    k.side(m.steel, 0.02, [(-0.044, 0.004), (-0.012, 0.006), (0.031, -0.128), (-0.003, -0.132)])
    k.side(m.black, 0.029, [(-0.021, -0.105), (0.037, -0.099), (0.045, -0.124), (-0.013, -0.13)])
    k.side(m.black, 0.031, [(-0.015, -0.13), (0.047, -0.123), (0.048, -0.13), (-0.014, -0.137)])
    k.part("mag_20")


def fittings(k, m):
    k.b(m.steel, 0.004, -0.152, -0.162, SLIDE_TOP, SLIDE_TOP + 0.005)
    k.b(m.steel, 0.02, 0.022, 0.012, SLIDE_TOP - 0.001, SLIDE_TOP + 0.002)
    for x in (-0.0065, 0.0065):
        k.b(m.steel, 0.006, 0.022, 0.012, SLIDE_TOP, SLIDE_TOP + 0.0055, x=x)
    k.part("sight_iron")
    kz_weapons.suppressor(k, m, "muzzle_suppressor", (0.0, MUZZLE, BORE), 0.016, 0.14)
    k.b(m.black, 0.026, -0.112, -0.16, -0.034, -0.008)
    k.b(m.black, 0.03, -0.106, -0.114, -0.03, -0.014)
    k.c(m.black, 0.0125, -0.14, -0.172, -0.021, sides=10)
    k.c(m.lamp, 0.0105, -0.1715, -0.1728, -0.021, sides=10)
    k.part("tactical_light")


BASE = ["frame", "slide", "barrel", "sight_iron"]
BUILDS = {
    "pistol_plain": BASE + ["mag_15"],
    "pistol_full": BASE + ["mag_20", "muzzle_suppressor", "tactical_light"],
}

kit = Kit("pistol", "pistol")
try:
    colours = kz_weapons.materials()
    for build in (frame, slide, barrel, magazines, fittings):
        build(kit, colours)
    result = kit.export("weapons/pistol")
    result["lengths"] = {name: kit.extent(parts) for name, parts in BUILDS.items()}
    for name, parts in BUILDS.items():
        kit.preview(name, parts, azimuth=90.0, elevation=6.0, distance_factor=1.3, size=(1200, 700))
    kit.preview("pistol_right", BUILDS["pistol_full"], azimuth=-50.0, elevation=25.0, distance_factor=1.3,
                size=(1200, 700))
    kit.preview("pistol_rear", BUILDS["pistol_plain"], azimuth=140.0, elevation=30.0, distance_factor=1.3,
                size=(1200, 700))
finally:
    kit.discard()
