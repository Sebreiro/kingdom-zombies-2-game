"""The zombie: characters/zombie.glb, the shared skeleton with a torn body and a posture of its own.

The rest pose is the upright one of the skeleton, so that both characters share their bones. The slouch is in
every animation: the back is bent, the head hangs to one side and the arms reach a little to the front.
kz_characters.py says how a pose is written.
"""

import importlib
import math

from mathutils import Vector

import kz_characters as kc

importlib.reload(kc)
Pose, SIDES, ANKLE = kc.Pose, kc.SIDES, kc.ANKLE_HEIGHT
smooth, timeline = kc.smooth, kc.timeline

PREVIEWS = True
TAU = 2.0 * math.pi
# Where the feet stand when the zombie does not walk: (side, ankle, how far the toes turn outward).
STANCE = ((".L", (0.10, -0.03, ANKLE), -8.0), (".R", (-0.11, 0.05, ANKLE), 14.0))


def stand(pose):
    for side, ankle, yaw in STANCE:
        pose.plant(side, ankle, yaw=yaw)
    return pose


def slouch():
    """The posture the animations start from, without the legs."""
    pose = Pose()
    pose.offset = Vector((0.0, 0.03, -0.04))
    pose.set("hips", x=4.0).set("spine", x=14.0, y=-3.0).set("chest", x=12.0, z=4.0)
    pose.set("head", x=-8.0, y=10.0, z=-6.0)
    pose.set("upper_arm.L", x=-50.0, y=-6.0).set("lower_arm.L", x=-26.0).set("hand.L", x=22.0)
    pose.set("upper_arm.R", x=-40.0, y=8.0).set("lower_arm.R", x=-16.0).set("hand.R", x=26.0)
    return pose


def idle(t):
    """Stands and sways: the weight goes from one foot to the other, and the head and the arms follow late."""
    sway, late = math.sin(TAU * t), math.sin(TAU * t - 1.2)
    pose = slouch()
    pose.offset = Vector((0.025 * sway, 0.03, -0.04))
    pose.set("hips", x=4.0, y=2.0 * sway)
    pose.set("spine", x=14.0 + 1.5 * late, y=-3.0 + 2.5 * late)
    pose.set("chest", x=12.0, z=4.0 + 3.0 * late)
    pose.set("head", x=-8.0 + 2.5 * math.sin(2.0 * TAU * t + 0.5), y=10.0 + 5.0 * late, z=-6.0)
    pose.set("upper_arm.L", x=-50.0 + 4.0 * late, y=-6.0 - 2.0 * late)
    pose.set("upper_arm.R", x=-40.0 - 5.0 * late, y=8.0 - 2.0 * late)
    return stand(pose)


def reach_out(pose, side, upper, lower, droop):
    """Stretches an arm to the front: the directions of the upper and the lower arm, and how far the hand hangs."""
    pose.point("upper_arm" + side, "lower_arm" + side, upper)
    pose.point("lower_arm" + side, "hand" + side, lower)
    pose.set("hand" + side, x=droop)


def walk(t):
    """Shambles in place with the arms to the front. The left foot steps, the right one is dragged behind.

    The left heel lands at t = 0. The feet do not slide at 0.87 m a cycle.
    """
    beat, lurch = math.cos(TAU * t), math.sin(TAU * (t - 0.05))
    pose = Pose()
    pose.offset = Vector((0.03 * lurch, 0.02, -0.06 - 0.02 * math.cos(2.0 * TAU * (t - 0.05))))
    pose.set("hips", x=5.0, y=3.0 * lurch, z=-6.0 * beat)
    pose.set("spine", x=15.0, y=4.0 * lurch, z=4.0 * beat)
    pose.set("chest", x=12.0, z=6.0 * beat)
    pose.set("head", x=-10.0 + 3.0 * math.cos(2.0 * TAU * t), y=10.0 - 5.0 * lurch, z=-6.0)
    bob = 0.08 * math.sin(2.0 * TAU * t)
    reach_out(pose, ".L", (0.05, -1.0, -0.22 + bob), (-0.05, -1.0, -0.40 + bob), 30.0)
    reach_out(pose, ".R", (-0.12, -1.0, -0.55 - bob), (0.0, -1.0, -0.60 - bob), 35.0)
    pose.step(".L", t, 0.32, 0.22, duty=0.62, lift=0.07, strike=-8.0, push=25.0, width=0.10, yaw=-6.0)
    pose.step(".R", t + 0.5, 0.14, 0.47, duty=0.70, lift=0.025, strike=4.0, push=40.0, width=0.11, yaw=14.0)
    return pose


def run(t):
    """Runs in place, bent far forward, the arms grabbing in turn. The feet do not slide at 1.65 m a cycle."""
    beat = math.cos(TAU * t)
    pose = Pose()
    pose.offset = Vector((0.0, 0.0, -0.06 - 0.025 * math.cos(2.0 * TAU * (t - 0.2))))
    pose.set("hips", x=12.0, z=-8.0 * beat)
    pose.set("spine", x=18.0, y=-3.0, z=6.0 * beat)
    pose.set("chest", x=14.0, z=10.0 * beat)
    pose.set("head", x=-24.0, y=9.0, z=-5.0)
    reach_out(pose, ".L", (0.12, -1.0, 0.05 - 0.30 * beat), (0.0, -1.0, -0.15 - 0.30 * beat), 25.0)
    reach_out(pose, ".R", (-0.14, -1.0, 0.0 + 0.30 * beat), (0.0, -1.0, -0.20 + 0.30 * beat), 30.0)
    for side, cycle, yaw in ((".L", t, -4.0), (".R", t + 0.5, 12.0)):
        pose.step(side, cycle, 0.24, 0.42, duty=0.4, lift=0.16, strike=-5.0, push=45.0, width=0.09, yaw=yaw)
    return pose


def attack_keys():
    """Both arms are thrown up and swipe down to the front while the body lunges. They hit at t = 0.6."""
    wind = Pose()
    wind.offset = Vector((0.0, 0.06, -0.03))
    wind.set("hips", x=2.0).set("spine", x=2.0).set("chest", x=-2.0).set("head", x=-4.0, y=6.0)
    hit = Pose()
    hit.offset = Vector((0.0, -0.10, -0.09))
    hit.set("hips", x=10.0).set("spine", x=26.0).set("chest", x=18.0).set("head", x=-22.0, y=8.0)
    for side, sign in SIDES:
        reach_out(wind, side, (0.30 * sign, -0.30, 1.0), (0.05 * sign, 0.25, 1.0), -20.0)
        reach_out(hit, side, (0.10 * sign, -1.0, -0.35), (-0.10 * sign, -1.0, -0.60), 30.0)
    return [(0.0, idle(0.0), None), (0.40, wind, smooth), (0.60, hit, lambda w: w * w), (0.72, hit, smooth),
            (1.0, idle(0.0), smooth)]


def die_keys(points):
    """Falls forward: staggers, drops on its knees and ends flat on its face."""
    stagger = Pose()
    stagger.offset = Vector((0.0, -0.05, -0.16))
    stagger.set("hips", x=14.0).set("spine", x=20.0).set("chest", x=14.0).set("head", x=12.0, y=12.0)
    kneel = Pose()
    kneel.offset = Vector((0.0, -0.22, -0.45))
    kneel.set("hips", x=38.0).set("spine", x=18.0).set("chest", x=10.0).set("head", x=16.0, y=10.0)
    for side, sign in SIDES:
        stagger.set("upper_arm" + side, x=-30.0, y=-10.0 * sign).set("lower_arm" + side, x=-20.0)
        kneel.set("upper_arm" + side, x=-75.0, y=-12.0 * sign).set("lower_arm" + side, x=-25.0)
        kneel.set("upper_leg" + side, x=-53.0, y=-6.0 * sign).set("lower_leg" + side, x=95.0)
        kneel.set("foot" + side, x=70.0)
    stand(stagger)
    kneel.settle(points)
    flat = Pose()
    flat.offset = Vector((-0.03, -0.62, -0.83))
    flat.set("hips", x=90.0, z=-6.0).set("spine", y=-4.0).set("head", x=-12.0, z=-50.0)
    flat.set("upper_arm.L", x=-8.0, y=-115.0).set("lower_arm.L", y=55.0)
    flat.set("upper_arm.R", x=-6.0, y=35.0).set("lower_arm.R", y=25.0)
    flat.set("upper_leg.L", x=-3.0, y=-10.0).set("foot.L", x=75.0, z=10.0)
    flat.set("upper_leg.R", x=-3.0, y=22.0).set("lower_leg.R", y=-35.0).set("foot.R", x=70.0, z=-25.0)
    flat.settle(points)
    return [(0.0, idle(0.0), None), (0.25, stagger, lambda w: w * w), (0.55, kneel, lambda w: w),
            (0.85, flat, lambda w: 1.0 - (1.0 - w) ** 2), (1.0, flat, smooth)]


def animations(points):
    """Name -> (seconds, pose at t from 0 to 1)."""
    swipe, fall = attack_keys(), die_keys(points)

    def attack(t):
        return stand(timeline(swipe, t))

    def die(t):
        return timeline(fall, t).settle(points, onto_ground=False)

    return {"idle-loop": (2.0, idle), "walk-loop": (1.2, walk), "run-loop": (0.7, run), "attack": (0.7, attack),
            "die": (1.0, die)}


SHOTS = [("rest", None, 0.0, 35.0), ("rest_back", None, 0.0, 150.0), ("idle", "idle-loop", 0.25, 35.0),
         ("idle_side", "idle-loop", 0.25, 90.0), ("walk_000", "walk-loop", 0.0, 90.0),
         ("walk_030", "walk-loop", 0.3, 90.0), ("walk_060", "walk-loop", 0.6, 90.0), ("walk_085", "walk-loop", 0.85, 90.0),
         ("walk_front", "walk-loop", 0.1, 25.0), ("run_000", "run-loop", 0.0, 90.0), ("run_025", "run-loop", 0.25, 90.0),
         ("attack_up", "attack", 0.4, 60.0), ("attack_hit", "attack", 0.6, 60.0), ("die_025", "die", 0.25, 90.0),
         ("die_055", "die", 0.55, 90.0), ("die_end", "die", 1.0, 60.0)]

result = kc.make(
    "zombie",
    {"skin": (0.42, 0.50, 0.38), "shirt": (0.27, 0.22, 0.19), "pants": (0.16, 0.18, 0.22),
     "shoes": (0.09, 0.08, 0.07), "hair": (0.12, 0.10, 0.08)},
    animations, SHOTS if PREVIEWS else (), zombie=True)
