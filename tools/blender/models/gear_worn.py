"""Worn gear: gear/<name>.glb for headwear, vests, the chest rig and backpacks.

Each piece is modelled around the survivor standing in the rest pose and is one mesh named like its file. Its
origin is the start of the bone that carries it: `head` (z = 1.50) for headwear, `chest` (z = 1.15) for the rest.
Those bones are not turned in the rest pose, so the game hangs a piece on its bone without turning it.
A backpack and its straps lie outside a vest, so both can be worn together.
"""

import importlib

import kz
import kz_characters as kc

importlib.reload(kc)

PREVIEWS = True
COLOURS = {"olive": (0.27, 0.31, 0.19), "olive_dark": (0.17, 0.20, 0.13), "khaki": (0.44, 0.41, 0.27),
           "tan": (0.56, 0.45, 0.29), "tan_dark": (0.39, 0.31, 0.20), "navy": (0.13, 0.17, 0.26),
           "grey": (0.33, 0.35, 0.37), "strap": (0.13, 0.13, 0.12), "black": (0.06, 0.06, 0.07),
           "cap": (0.47, 0.17, 0.13), "cap_dark": (0.33, 0.11, 0.09)}
M = {}


def helmet(shape):
    """A shell cut high over the brow and low over the ears and the neck, with side rails and a chin strap."""
    shell, dark = M["olive"], M["black"]
    shape.box(shell, (0.232, 0.262, 0.05), (0.0, 0.0, 1.73), top=(0.97, 0.97))
    shape.box(shell, (0.232, 0.165, 0.07), (0.0, 0.0485, 1.67))
    shape.box(shell, (0.225, 0.254, 0.065), (0.0, 0.0, 1.7875), top=(0.72, 0.74))
    shape.box(shell, (0.15, 0.17, 0.014), (0.0, 0.0, 1.826), top=(0.7, 0.7))
    shape.box(dark, (0.05, 0.012, 0.04), (0.0, -0.133, 1.735))
    shape.box(dark, (0.16, 0.032, 0.014), (0.0, -0.068, 1.526))
    for sign in (1.0, -1.0):
        shape.box(dark, (0.012, 0.10, 0.024), (0.12 * sign, 0.03, 1.70))
        shape.tube(dark, (0.108 * sign, 0.0, 1.645), (0.075 * sign, -0.065, 1.532), 0.009, sides=4)


def cap(shape):
    """A cloth cap with a bill to the front."""
    cloth, dark = M["cap"], M["cap_dark"]
    shape.box(cloth, (0.212, 0.23, 0.105), (0.0, -0.002, 1.7475), top=(0.78, 0.80))
    shape.box(dark, (0.17, 0.012, 0.11), (0.0, -0.166, 1.697), rot=(98.0, 0.0, 0.0), top=(0.72, 1.0))
    shape.box(dark, (0.03, 0.03, 0.012), (0.0, -0.002, 1.803))


def wrap(shape, mat, grow=0.0, low=1.07):
    """The cloth of a vest: around the belly and the chest, open at the arms, with straps over the shoulders."""
    shape.box(mat, (0.345 + 2.0 * grow, 0.25 + 2.0 * grow, 1.33 - low), (0.0, 0.0, (low + 1.33) / 2.0),
              top=(1.06, 1.05))
    shape.box(mat, (0.30, 0.264 + 2.0 * grow, 0.125), (0.0, 0.0, 1.3925), top=(0.97, 1.02))
    for sign in (1.0, -1.0):
        shape.box(mat, (0.075, 0.275 + 2.0 * grow, 0.042), (0.105 * sign, 0.0, 1.471))


def soft_vest(shape):
    """A thin vest of soft armour: plain cloth, a closure down the front and a patch on the chest."""
    wrap(shape, M["navy"])
    shape.box(M["strap"], (0.022, 0.008, 0.37), (0.0, -0.133, 1.25))
    shape.box(M["strap"], (0.07, 0.008, 0.04), (0.075, -0.136, 1.385))
    shape.box(M["strap"], (0.33, 0.008, 0.03), (0.0, 0.133, 1.36))


def plate_vest(shape):
    """A heavy vest: the cloth of the soft vest with plates on the chest and the back, shoulder pads and a collar."""
    cloth, plate, dark = M["olive"], M["olive_dark"], M["strap"]
    wrap(shape, cloth, grow=0.004, low=1.04)
    shape.box(plate, (0.25, 0.03, 0.29), (0.0, -0.142, 1.27), top=(0.8, 1.0))
    shape.box(plate, (0.26, 0.03, 0.31), (0.0, 0.142, 1.265), top=(0.85, 1.0))
    shape.box(dark, (0.20, 0.008, 0.035), (0.0, -0.159, 1.36))
    shape.box(cloth, (0.22, 0.03, 0.09), (0.0, -0.128, 1.035), top=(1.1, 1.0))
    shape.tube(cloth, (0.0, 0.0, 1.455), (0.0, 0.0, 1.515), 0.085, 0.078, sides=8)
    for sign in (1.0, -1.0):
        shape.box(plate, (0.095, 0.20, 0.03), (0.11 * sign, 0.0, 1.497), top=(0.9, 0.9))


def plate_carrier(shape):
    """Two plate bags held by shoulder straps and a band around the belly, with pouches on the front."""
    cloth, pouch, dark = M["tan"], M["tan_dark"], M["black"]
    for y in (-0.135, 0.135):
        shape.box(cloth, (0.275, 0.04, 0.30), (0.0, y, 1.27), top=(0.78, 1.0))
    shape.box(cloth, (0.362, 0.25, 0.10), (0.0, 0.0, 1.17))
    for sign in (1.0, -1.0):
        shape.box(cloth, (0.06, 0.29, 0.042), (0.10 * sign, 0.0, 1.471))
    for x in (-0.088, 0.0, 0.088):
        shape.box(pouch, (0.074, 0.04, 0.13), (x, -0.172, 1.195))
        shape.box(dark, (0.05, 0.022, 0.035), (x, -0.172, 1.272))
    shape.box(pouch, (0.17, 0.028, 0.085), (0.0, -0.166, 1.36))
    shape.box(pouch, (0.09, 0.02, 0.03), (0.0, 0.147, 1.42))


def chest_rig(shape):
    """A harness of straps that carries four magazine pouches across the front. It has no plates."""
    cloth, pouch, dark = M["khaki"], M["olive_dark"], M["black"]
    shape.box(cloth, (0.31, 0.022, 0.15), (0.0, -0.119, 1.20))
    shape.box(cloth, (0.345, 0.245, 0.045), (0.0, 0.0, 1.165))
    shape.box(cloth, (0.24, 0.016, 0.04), (0.0, 0.125, 1.37))
    for sign in (1.0, -1.0):
        shape.box(cloth, (0.04, 0.016, 0.215), (0.10 * sign, -0.123, 1.3775), rot=(2.5, 0.0, 0.0))
        shape.box(cloth, (0.04, 0.275, 0.016), (0.10 * sign, 0.0, 1.479))
        shape.box(cloth, (0.04, 0.016, 0.33), (0.10 * sign, 0.123, 1.32), rot=(-2.5, 0.0, 0.0))
    for x in (-0.111, -0.037, 0.037, 0.111):
        shape.box(pouch, (0.066, 0.042, 0.135), (x, -0.151, 1.195))
        shape.box(cloth, (0.068, 0.046, 0.04), (x, -0.151, 1.262), top=(0.95, 0.9))
        shape.box(dark, (0.02, 0.006, 0.02), (x, -0.176, 1.245))


def carry_straps(shape, mat, bottom, wide=0.05):
    """The straps of a backpack: over the shoulders, down the chest and under the arms back to the pack."""
    for sign in (1.0, -1.0):
        x = 0.115 * sign
        shape.box(mat, (wide, 0.30, 0.03), (x, 0.0, 1.485))
        shape.box(mat, (wide, 0.03, 0.23), (x, -0.134, 1.37), rot=(2.5, 0.0, 0.0))
        shape.tube(mat, (x, -0.135, 1.265), (0.188 * sign, -0.02, (1.265 + bottom) / 2.0), 0.013, sides=4)
        shape.tube(mat, (0.188 * sign, -0.02, (1.265 + bottom) / 2.0), (0.15 * sign, 0.15, bottom), 0.013, sides=4)


def backpack_small(shape):
    """A day pack: one bag with a pocket."""
    cloth, dark = M["grey"], M["black"]
    shape.box(cloth, (0.26, 0.11, 0.33), (0.0, 0.195, 1.285), top=(0.88, 0.8))
    shape.box(dark, (0.20, 0.03, 0.26), (0.0, 0.128, 1.28))
    shape.box(cloth, (0.18, 0.035, 0.15), (0.0, 0.262, 1.22), top=(0.92, 0.8))
    shape.box(dark, (0.15, 0.008, 0.012), (0.0, 0.2445, 1.36))
    shape.box(dark, (0.06, 0.02, 0.025), (0.0, 0.17, 1.46))
    carry_straps(shape, dark, bottom=1.16)


def backpack_medium(shape):
    """A field pack: a bag under a lid, pockets at the back and the sides, and a hip belt."""
    cloth, dark, strap = M["olive"], M["olive_dark"], M["strap"]
    shape.box(cloth, (0.30, 0.16, 0.44), (0.0, 0.22, 1.27), top=(0.9, 0.88))
    shape.box(strap, (0.22, 0.03, 0.34), (0.0, 0.128, 1.27))
    shape.box(dark, (0.29, 0.165, 0.065), (0.0, 0.222, 1.515), top=(0.85, 0.8))
    shape.box(dark, (0.21, 0.045, 0.20), (0.0, 0.318, 1.20), top=(0.92, 0.75))
    for z in (1.33, 1.42):
        shape.box(strap, (0.305, 0.01, 0.018), (0.0, 0.295, z))
    for sign in (1.0, -1.0):
        shape.box(dark, (0.045, 0.11, 0.17), (0.168 * sign, 0.225, 1.155), top=(0.9, 0.9))
    carry_straps(shape, strap, bottom=1.10)
    shape.box(strap, (0.35, 0.262, 0.045), (0.0, 0.004, 1.085))
    shape.box(M["black"], (0.045, 0.012, 0.035), (0.0, -0.13, 1.085))


def backpack_large(shape):
    """An expedition pack: a tall bag with a lid and a bedroll on top, pockets, a bottle, a chest strap and a hip belt."""
    cloth, dark, strap = M["tan"], M["tan_dark"], M["strap"]
    shape.box(cloth, (0.34, 0.21, 0.56), (0.0, 0.245, 1.30), top=(0.92, 0.9))
    shape.box(strap, (0.24, 0.03, 0.44), (0.0, 0.128, 1.30))
    shape.box(dark, (0.33, 0.215, 0.085), (0.0, 0.247, 1.61), top=(0.86, 0.82))
    shape.tube(M["olive_dark"], (-0.20, 0.25, 1.715), (0.20, 0.25, 1.715), 0.066, sides=8)
    for x in (-0.11, 0.11):
        shape.box(strap, (0.022, 0.142, 0.142), (x, 0.25, 1.715))
    shape.box(dark, (0.25, 0.055, 0.27), (0.0, 0.372, 1.20), top=(0.92, 0.75))
    shape.box(dark, (0.21, 0.035, 0.13), (0.0, 0.357, 1.45), top=(0.92, 0.8))
    for sign in (1.0, -1.0):
        shape.box(dark, (0.05, 0.13, 0.24), (0.19 * sign, 0.25, 1.17), top=(0.9, 0.9))
    shape.tube(M["grey"], (0.192, 0.25, 1.28), (0.192, 0.25, 1.40), 0.032, sides=8)
    shape.tube(M["black"], (0.192, 0.25, 1.40), (0.192, 0.25, 1.425), 0.018, sides=8)
    carry_straps(shape, strap, bottom=1.08, wide=0.06)
    shape.box(strap, (0.20, 0.014, 0.022), (0.0, -0.147, 1.365))
    shape.box(strap, (0.355, 0.268, 0.06), (0.0, 0.004, 1.08))
    shape.box(M["black"], (0.05, 0.012, 0.04), (0.0, -0.132, 1.08))


def make(name, bone, build, views):
    """Exports one piece with the start of `bone` as its origin, then renders it on the survivor."""
    into = kc.begin("KZ_chr_gear_" + name)
    try:
        shape = kc.Shape()
        build(shape)
        piece = shape.finish(into, name, origin=kc.JOINTS[bone][1])
        path = kz.export(into, "gear/" + name, root=piece)
        low = [min(corner[axis] for corner in piece.bound_box) for axis in range(3)]
        high = [max(corner[axis] for corner in piece.bound_box) for axis in range(3)]
        if PREVIEWS:
            wearer = kc.Shape()
            kc.body(wearer, {key: kz.material(key, colour) for key, colour in SURVIVOR.items()})
            wearer.drop("upper_leg", "lower_leg", "foot")
            wearer.finish(into, "chr_preview_wearer")
            for view, azimuth in views:
                kz.preview(into, f"gear_{name}_{view}", azimuth=azimuth, elevation=14.0, distance_factor=1.15,
                           size=(520, 520))
        return {"file": path, "from": [round(v, 3) for v in low], "to": [round(v, 3) for v in high]}
    finally:
        kc.end(into)


SURVIVOR = {"skin": (0.78, 0.58, 0.45), "shirt": (0.38, 0.45, 0.36), "pants": (0.30, 0.32, 0.40),
            "shoes": (0.20, 0.15, 0.11), "hair": (0.22, 0.15, 0.09)}
FRONT, BACK = (("front", 35.0), ("side", 100.0)), (("back", 145.0), ("front", 35.0))
PIECES = [("helmet", "head", helmet, FRONT), ("cap", "head", cap, FRONT), ("soft_vest", "chest", soft_vest, FRONT),
          ("plate_vest", "chest", plate_vest, FRONT), ("plate_carrier", "chest", plate_carrier, FRONT),
          ("chest_rig", "chest", chest_rig, (("front", 35.0), ("back", 145.0))),
          ("backpack_small", "chest", backpack_small, BACK), ("backpack_medium", "chest", backpack_medium, BACK),
          ("backpack_large", "chest", backpack_large, BACK)]

M.update({key: kz.material("gear_" + key, colour) for key, colour in COLOURS.items()})
result = {name: make(name, bone, build, views) for name, bone, build, views in PIECES}
