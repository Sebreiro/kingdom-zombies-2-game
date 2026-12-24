"""The hand weapons, each one mesh in its own file: weapons/axe.glb, knife.glb, hammer.glb and bat.glb.

A hand weapon is held by the handle at the origin. The handle runs along Z, the striking part is up and its edge
or face points toward -Y.
"""

import importlib

import kz_weapons

importlib.reload(kz_weapons)
from kz_weapons import Kit


def axe(k, m):
    """A felling axe, 0.8 m: held 0.15 m above the end of the handle."""
    k.side(m.wood_pale, 0.024, [(-0.016, -0.15), (0.02, -0.15), (0.016, -0.1), (0.014, 0.55), (0.014, 0.64),
                                (-0.014, 0.64), (-0.014, 0.55), (-0.013, -0.1)])
    k.b(m.steel, 0.03, 0.028, -0.03, 0.55, 0.63)
    k.sect(m.steel, [(-0.014, 0.553), (-0.014, 0.627), (0.014, 0.627), (0.014, 0.553)], -0.03, -0.105,
           front=[(-0.004, 0.524), (-0.004, 0.652), (0.004, 0.652), (0.004, 0.524)])
    k.sect(m.bare, [(-0.004, 0.524), (-0.004, 0.652), (0.004, 0.652), (0.004, 0.524)], -0.105, -0.125,
           front=[(-0.0004, 0.52), (-0.0004, 0.655), (0.0004, 0.655), (0.0004, 0.52)])


def knife(k, m):
    """A fighting knife, 0.3 m, with its edge to the front."""
    k.side(m.black, 0.02, [(-0.014, -0.054), (0.012, -0.054), (0.014, -0.04), (0.012, 0.05), (-0.012, 0.05),
                           (-0.016, 0.0)])
    k.b(m.steel, 0.022, 0.014, -0.016, -0.06, -0.054)
    k.b(m.steel, 0.024, 0.018, -0.026, 0.05, 0.057)
    k.side(m.bare, 0.004, [(0.012, 0.057), (0.012, 0.17), (0.003, 0.24), (-0.01, 0.2), (-0.015, 0.15),
                           (-0.015, 0.057)])


def hammer(k, m):
    """A claw hammer, 0.35 m: the face to the front, the claw to the back."""
    k.b(m.wood_pale, 0.016, 0.01, -0.01, 0.0, 0.246)
    k.side(m.black, 0.024, [(-0.014, -0.1), (0.016, -0.1), (0.014, 0.02), (-0.013, 0.02)])
    k.b(m.steel, 0.024, 0.016, -0.016, 0.2, 0.25)
    k.c(m.steel, 0.011, -0.016, -0.04, 0.228)
    k.c(m.steel, 0.015, -0.04, -0.052, 0.228)
    k.c(m.bare, 0.012, -0.0515, -0.0526, 0.228)
    for x in (-0.0075, 0.0075):
        k.side(m.steel, 0.007, [(0.016, 0.25), (0.05, 0.244), (0.078, 0.214), (0.074, 0.208), (0.048, 0.23),
                                (0.016, 0.224)], x=x)


def bat(k, m):
    """A wooden bat, 0.85 m, with nails driven through the thick end."""
    k.cz(m.wood_pale, 0.02, -0.1, -0.085, 0.0, 0.0)
    k.cz(m.wood_pale, 0.013, -0.085, 0.25, 0.0, 0.0, r1=0.016)
    k.cz(m.wood_pale, 0.016, 0.25, 0.5, 0.0, 0.0, r1=0.031)
    k.cz(m.wood_pale, 0.031, 0.5, 0.735, 0.0, 0.0, r1=0.033)
    k.cz(m.wood_pale, 0.033, 0.735, 0.75, 0.0, 0.0, r1=0.024)
    k.cz(m.black, 0.0152, -0.084, 0.12, 0.0, 0.0)
    for height, turn in ((0.55, 20.0), (0.59, 110.0), (0.625, 65.0), (0.66, 155.0), (0.695, 200.0), (0.715, 290.0)):
        k.cz(m.bare, 0.003, height - 0.06, height + 0.06, 0.0, 0.0, sides=5, r1=0.0006, rot=(0.0, 90.0, turn))


result = {}
for name, shape in (("axe", axe), ("knife", knife), ("hammer", hammer), ("bat", bat)):
    kit = Kit(name)
    try:
        shape(kit, kz_weapons.materials())
        kit.part(name)
        report = kit.export(f"weapons/{name}")
        report["height"] = kit.extent([name], axis=2)
        result[name] = {key: value for key, value in report.items() if value}
        kit.preview(name, azimuth=90.0, elevation=6.0, distance_factor=1.3, size=(700, 900))
        kit.preview(f"{name}_turned", azimuth=40.0, elevation=20.0, distance_factor=1.3, size=(700, 900))
    finally:
        kit.discard()
