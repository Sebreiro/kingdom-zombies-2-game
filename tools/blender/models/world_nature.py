"""Nature models: trees with a separate trunk and crown, the stump, log and chop mark, rocks and a bush.

Writes nature/*.glb. docs/game/models.md names the files and the nodes.
"""

import importlib
import math

import bpy

import kz
import kz_world

importlib.reload(kz_world)
from kz_world import Model

result = {}
SMALL = (480, 360)


def trunk_radius(profile, height):
    """The radius of a lathe profile at a height, between its entries."""
    for low, high in zip(profile, profile[1:]):
        if low[1] <= height <= high[1]:
            share = (height - low[1]) / (high[1] - low[1])
            return low[0] + (high[0] - low[0]) * share
    return profile[-1][0]


def pine_a():
    """A spruce shape, 11 m: four tiers of needles from 2.9 m up."""
    m = Model("pine_a", "nature")
    m.lathe([(0.37, 0.0), (0.29, 0.4), (0.25, 1.3), (0.22, 3.0), (0.17, 6.0), (0.10, 9.0), (0.03, 10.8)], "bark", sides=12)
    m.close("trunk")
    tiers = [(2.9, 2.25, 3.0, "needle_dark", 0.0, (2.0, 0.0)), (4.9, 1.85, 2.8, "needle", 22.0, (0.0, -2.5)),
             (6.8, 1.4, 2.6, "needle", 8.0, (-2.0, 1.5)), (8.6, 0.95, 2.4, "needle_light", 30.0, (1.5, 2.0))]
    for base, radius, height, color, turn, tilt in tiers:
        m.cyl(radius, height, (0.0, 0.0, base + height / 2.0), color, sides=8, top=0.04,
              rot=(tilt[0], tilt[1], turn))
    m.close("crown")
    return m.finish()


def pine_b():
    """A pine shape, 9.5 m: a bare, slightly bent trunk under a flat crown of clumps."""
    m = Model("pine_b", "nature")
    lower = [(0.35, 0.0, 0.0, 0.0), (0.28, 0.45, 0.0, 0.0), (0.25, 1.3, 0.0, 0.0), (0.22, 3.0, 0.04, 0.0),
             (0.20, 4.4, 0.10, 0.03)]
    upper = [(0.20, 4.4, 0.10, 0.03), (0.16, 6.4, 0.14, 0.10), (0.10, 8.0, 0.08, 0.14), (0.04, 9.0, 0.05, 0.12)]
    m.lathe(lower, "bark", sides=12)
    m.lathe(upper, "bark_warm", sides=12)
    m.close("trunk")
    clumps = [((0.1, 0.1, 8.3), 1.9, (1.0, 1.0, 0.5), "needle", 3), ((1.5, -0.3, 6.9), 1.15, (1.0, 0.9, 0.5), "needle_dark", 5),
              ((-1.3, 0.7, 7.3), 1.25, (1.0, 1.0, 0.5), "needle_dark", 7), ((0.0, 0.2, 9.1), 1.1, (1.0, 1.0, 0.55), "needle_light", 9)]
    for at, radius, scale, color, seed in clumps:
        m.blob(radius, at, color, scale=scale, detail=1, jitter=0.12, seed=seed)
    # Branches from the trunk out to the side clumps, and one dead stub lower down.
    m.cyl(0.07, 1.6, (0.85, -0.15, 6.5), "bark_warm", sides=5, top=0.04, rot=(8.0, 62.0, 0.0))
    m.cyl(0.07, 1.5, (-0.6, 0.4, 6.85), "bark_warm", sides=5, top=0.04, rot=(-14.0, -58.0, 0.0))
    m.cyl(0.045, 0.7, (-0.25, -0.2, 5.0), "bark", sides=5, top=0.02, rot=(40.0, -50.0, 0.0))
    m.close("crown")
    return m.finish()


def birch_a():
    """A birch, 8 m: a pale trunk with dark marks under loose clumps of leaves."""
    m = Model("birch_a", "nature")
    profile = [(0.31, 0.0), (0.25, 0.5), (0.24, 1.3), (0.20, 3.5), (0.14, 5.5), (0.07, 7.2), (0.03, 7.8)]
    m.lathe(profile, "bark_birch", sides=12)
    m.lathe([(0.35, 0.0), (0.275, 0.32)], "birch_mark", sides=12)
    marks = [(0.7, 20.0, 0.2), (0.95, 250.0, 0.22), (1.2, 140.0, 0.18), (1.5, 320.0, 0.22), (1.85, 80.0, 0.2),
             (2.2, 200.0, 0.2), (2.6, 300.0, 0.18), (3.0, 40.0, 0.18), (3.4, 160.0, 0.16), (3.9, 270.0, 0.15),
             (4.4, 30.0, 0.14), (5.0, 140.0, 0.12)]
    for height, turn, width in marks:
        radius = trunk_radius(profile, height) * 0.965
        angle = math.radians(turn)
        m.box((0.05, width, 0.075), (radius * math.cos(angle), radius * math.sin(angle), height), "birch_mark",
              rot=(0.0, 0.0, turn))
    m.close("trunk")
    clumps = [((0.2, 0.0, 6.8), 1.2, "leaf", 11), ((-0.9, 0.4, 5.6), 1.0, "leaf_light", 13),
              ((1.0, -0.5, 5.3), 0.95, "leaf", 15), ((0.1, 0.9, 4.5), 0.85, "leaf", 17),
              ((-0.3, -0.8, 4.2), 0.8, "leaf_light", 19), ((0.0, 0.1, 7.6), 0.75, "leaf_light", 21),
              ((0.9, 0.5, 6.1), 0.7, "leaf_light", 23)]
    for at, radius, color, seed in clumps:
        m.blob(radius, at, color, scale=(1.0, 1.0, 0.8), detail=2, jitter=0.16, seed=seed,
               rot=(seed * 7.0, seed * 13.0, seed * 29.0))
    m.cyl(0.05, 1.3, (-0.5, 0.2, 4.9), "bark_birch", sides=5, top=0.03, rot=(-12.0, -50.0, 0.0))
    m.cyl(0.05, 1.3, (0.55, -0.3, 4.6), "bark_birch", sides=5, top=0.03, rot=(16.0, 52.0, 0.0))
    m.close("crown")
    return m.finish()


def stump():
    m = Model("stump", "nature")
    m.lathe([(0.43, 0.0), (0.34, 0.12), (0.30, 0.3), (0.29, 0.5)], "bark", sides=9)
    m.cyl(0.265, 0.02, (0.0, 0.0, 0.5), "wood_cut", sides=9)
    m.cyl(0.11, 0.02, (0.02, 0.01, 0.503), "wood_cut_dark", sides=7)
    # The splinter left where the trunk tore off.
    m.box((0.22, 0.035, 0.11), (0.0, 0.2, 0.55), "wood_cut", rot=(8.0, 0.0, 4.0))
    return m.finish(size=SMALL)


def log():
    m = Model("log", "nature")
    m.cyl(0.15, 2.0, (0.0, 0.0, 0.15), "bark", axis="Y", sides=8)
    m.cyl(0.128, 2.012, (0.0, 0.0, 0.15), "wood_cut", axis="Y", sides=8)
    m.cyl(0.06, 2.02, (0.0, 0.0, 0.15), "wood_cut_dark", axis="Y", sides=6)
    m.cyl(0.04, 0.12, (0.05, 0.45, 0.31), "bark", sides=5, rot=(-20.0, 18.0, 0.0))
    return m.finish(size=SMALL)


def chop_mark():
    """A notch seen from outside: a pale slanted cut above a darker ledge, sunk into the trunk behind."""
    m = Model("chop_mark", "nature")

    def rings(profile):
        # Toward its ends the notch gets lower and falls back, the way a trunk curves away.
        return [[(x, y + back, z * squeeze - 0.01) for y, z in profile]
                for x, back, squeeze in ((0.1, 0.021, 0.35), (0.06, 0.007, 0.9), (0.0, 0.0, 1.0),
                                         (-0.06, 0.007, 0.9), (-0.1, 0.021, 0.35))]

    m.loft(rings([(-0.014, 0.07), (-0.004, -0.005), (0.08, 0.0)]), "wood_cut_dark")
    m.loft(rings([(-0.004, -0.005), (-0.014, -0.05), (0.08, 0.0)]), "wood_cut")
    # Shown on a trunk, to see how it sits: the trunk is removed again before the export.
    probe = m.cyl(0.25, 1.2, (0.0, 0.25, 0.0), "bark", sides=12)
    m.snapshot("chop_mark_on_trunk", size=SMALL, distance=0.6, elevation=15.0, azimuth=25.0)
    m.parts.remove(probe)
    bpy.data.objects.remove(probe)
    return m.finish(size=SMALL)


def rock_a():
    """A wide boulder with a smaller stone against it."""
    m = Model("rock_a", "nature")
    m.blob(0.95, (0.0, 0.0, 0.5), "rock", scale=(1.0, 0.8, 0.72), detail=2, jitter=0.13, seed=4, floor=-0.56)
    m.blob(0.5, (0.75, -0.45, 0.2), "rock_dark", scale=(1.0, 0.9, 0.7), detail=1, jitter=0.12, seed=8,
           floor=-0.26)
    m.blob(0.4, (-0.2, 0.1, 1.08), "moss", scale=(1.0, 0.8, 0.22), detail=1, jitter=0.1, seed=2)
    return m.finish(size=SMALL)


def rock_b():
    """An upright stone, about 1.5 m tall."""
    m = Model("rock_b", "nature")
    m.blob(0.62, (0.0, 0.0, 0.68), "rock_dark", scale=(0.95, 1.1, 1.3), detail=2, jitter=0.14, seed=21,
           floor=-0.74, rot=(0.0, 8.0, 0.0))
    m.blob(0.36, (-0.55, 0.35, 0.16), "rock", scale=(1.1, 0.9, 0.7), detail=1, jitter=0.12, seed=5, floor=-0.2)
    return m.finish(size=SMALL)


def bush_a():
    m = Model("bush_a", "nature")
    clumps = [((0.0, 0.0, 0.45), 0.52, "bush", 1), ((0.42, 0.15, 0.36), 0.42, "bush_dark", 2),
              ((-0.4, 0.1, 0.38), 0.44, "bush_dark", 3), ((0.05, -0.36, 0.3), 0.36, "bush", 4),
              ((0.0, 0.2, 0.78), 0.34, "bush", 5)]
    for at, radius, color, seed in clumps:
        m.blob(radius, at, color, scale=(1.0, 1.0, 0.85), detail=1, jitter=0.14, seed=seed, floor=-at[2])
    return m.finish(size=SMALL)


for build in (pine_a, pine_b, birch_a, stump, log, chop_mark, rock_a, rock_b, bush_a):
    result[build.__name__] = build()

kz_world.sheet(["stump", "log", "chop_mark", "chop_mark_on_trunk", "rock_a", "rock_b", "bush_a"], "sheet_nature", 4)
result["suffixed"] = [name for entry in result.values() for name in entry["nodes"] if "." in name]
