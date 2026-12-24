"""The arms and hands a player sees of themself: characters/arms.glb.

Every part is a node below the root `arms` with its own origin, and the game puts each where the weapon needs it. A
hand is modelled round the thing it holds: a fist round a grip whose top rear is the origin, a cradle under a
handguard whose underside is the origin. A sleeve runs from its origin to the back, and the game stretches it to the
next joint. The materials `skin` and `shirt` are those of the characters, so the game tints them alike.
"""

import importlib

import kz
import kz_weapons

importlib.reload(kz_weapons)
from kz_weapons import Kit

SLEEVE = 0.3    # how long a sleeve is before the game stretches it

GLOVE = kz.material("glove", (0.045, 0.047, 0.04), 0.9)
KNUCKLE = kz.material("glove_pad", (0.09, 0.085, 0.07), 0.85)
SKIN = kz.material("skin", (0.78, 0.58, 0.45), 0.8)
SHIRT = kz.material("shirt", (0.38, 0.45, 0.36), 0.95)


def finger(k, side, y, z, tip=SKIN):
    """One finger round the front of a grip: along the palm's side, across the front and back on the other side."""
    k.b(GLOVE, 0.019, y + 0.034, y - 0.008, z - 0.0095, z + 0.0095, x=side * 0.027)
    k.b(GLOVE, 0.054, y + 0.008, y - 0.0105, z - 0.0095, z + 0.0095, x=side * 0.004)
    k.b(tip, 0.017, y + 0.026, y - 0.006, z - 0.0085, z + 0.0085, x=-side * 0.0255)


def fist(k, name, side, trigger):
    """A hand round a raked grip. `side` is where the palm lies: -1 for the right hand. A trigger finger points ahead."""
    k.side(GLOVE, 0.021, [(0.026, 0.004), (0.05, -0.008), (0.082, -0.08), (0.05, -0.1), (0.0, -0.09), (-0.03, -0.022),
                          (-0.02, -0.003)], x=side * 0.028)
    k.side(KNUCKLE, 0.006, [(0.0, -0.028), (0.02, -0.022), (0.042, -0.076), (0.02, -0.084)], x=side * 0.0395)
    # The web and the heel of the hand behind the grip.
    k.side(GLOVE, 0.044, [(0.008, 0.007), (0.036, 0.0), (0.078, -0.082), (0.048, -0.092)], x=side * 0.008)
    for step in range(3):
        finger(k, side, -0.038 + 0.0115 * step, -0.034 - 0.0215 * step)
    if trigger:
        k.b(GLOVE, 0.017, 0.0, -0.042, -0.021, -0.004, x=side * 0.0235, rot=(0.0, 0.0, side * 4.0))
        k.b(SKIN, 0.015, -0.04, -0.064, -0.02, -0.006, x=side * 0.018, rot=(0.0, 0.0, side * 14.0))
    else:
        finger(k, side, -0.046, -0.0125)
    k.b(GLOVE, 0.018, 0.026, -0.016, -0.014, 0.005, x=-side * 0.0245, rot=(8.0, 0.0, 0.0))
    k.b(SKIN, 0.016, -0.014, -0.04, -0.017, 0.0, x=-side * 0.0235, rot=(8.0, 0.0, 0.0))
    k.b(GLOVE, 0.05, 0.056, 0.108, -0.092, -0.044, x=side * 0.016, rot=(28.0, 0.0, 0.0))
    k.point(f"{name}_wrist", k.part(name), (side * 0.016, 0.1, -0.078))


def cradle(k):
    """The left hand under a handguard: the fingers up its right side, the thumb up its left."""
    k.b(GLOVE, 0.07, 0.044, -0.046, -0.026, -0.001)
    k.b(KNUCKLE, 0.05, 0.03, -0.034, -0.03, -0.024)
    for index in range(4):
        y = -0.034 + 0.0225 * index
        k.b(GLOVE, 0.018, y + 0.01, y - 0.01, -0.022, 0.02, x=-0.036, rot=(0.0, 6.0, 0.0))
        k.b(SKIN, 0.0155, y + 0.009, y - 0.009, 0.017, 0.04, x=-0.033, rot=(0.0, 14.0, 0.0))
    k.b(GLOVE, 0.019, 0.006, -0.026, -0.018, 0.018, x=0.037, rot=(0.0, -6.0, 0.0))
    k.b(SKIN, 0.017, -0.004, -0.026, 0.014, 0.036, x=0.035, rot=(-10.0, -10.0, 0.0))
    k.b(GLOVE, 0.058, 0.036, 0.092, -0.044, -0.01, x=0.006, rot=(14.0, 0.0, 0.0))
    k.point("left_cradle_wrist", k.part("left_cradle"), (0.008, 0.09, -0.036))


def sleeves(k):
    k.c(GLOVE, 0.031, -0.01, 0.022, 0.0, sides=10)
    k.c(SHIRT, 0.036, 0.016, 0.03, 0.0, sides=10)
    k.c(SHIRT, 0.034, 0.03, SLEEVE, 0.0, sides=10, r1=0.05)
    k.part("forearm")
    k.c(SHIRT, 0.052, -0.02, SLEEVE, 0.0, sides=10, r1=0.066)
    k.part("upper_arm")


kit = Kit("arms", "arms")
try:
    fist(kit, "right_fist", -1.0, True)
    fist(kit, "left_fist", 1.0, False)
    cradle(kit)
    sleeves(kit)
    result = kit.export("characters/arms")
    for name in ("right_fist", "left_fist", "left_cradle"):
        kit.preview(f"arms_{name}_left", [name], azimuth=60.0, elevation=20.0, size=(600, 500))
        kit.preview(f"arms_{name}_right", [name], azimuth=-120.0, elevation=25.0, size=(600, 500))
finally:
    kit.discard()
