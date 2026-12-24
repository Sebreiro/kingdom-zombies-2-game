"""The survivor: characters/survivor.glb, a body of rigid parts on the shared skeleton, with its animations.

docs/game/models.md names the bones, the materials and the animations. kz_characters.py says how a pose is written.
A tool or a weapon is held by `hand.R`: it points to the front of that bone, which is -Y here.
"""

import importlib
import math

from mathutils import Vector

import kz
import kz_characters as kc

importlib.reload(kc)
Pose, SIDES, ANKLE = kc.Pose, kc.SIDES, kc.ANKLE_HEIGHT
blend, smooth, timeline, turned = kc.blend, kc.smooth, kc.timeline, kc.turned

PREVIEWS = True
TAU = 2.0 * math.pi


def relaxed():
    pose = Pose()
    for side, sign in SIDES:
        pose.set("upper_arm" + side, x=3.0, y=-5.0 * sign)
        pose.set("lower_arm" + side, x=-12.0)
    return pose


def idle(t):
    """Stands and breathes."""
    breath = math.sin(TAU * t)
    pose = relaxed()
    pose.set("spine", x=1.0 - breath)
    pose.set("chest", x=-1.5 * breath)
    pose.set("head", x=0.5 + 2.0 * breath)
    for side, sign in SIDES:
        pose.set("upper_arm" + side, x=3.0 + 1.5 * breath, y=-(5.0 + 1.5 * breath) * sign)
    return pose


def walk(t, front=0.36, back=0.39, drop=0.05, bob=0.02, arms=22.0, lean=3.0):
    """Walks in place: the thighs swing about 30 degrees to the front and 20 to the back.

    The left heel lands at t = 0. The feet do not slide at (front + back) / 0.6 metres a cycle, 1.25 m here.
    """
    beat = math.cos(TAU * t)
    pose = Pose()
    pose.offset = Vector((0.015 * math.sin(TAU * (t - 0.05)), 0.0, -drop - bob * math.cos(2.0 * TAU * (t - 0.05))))
    pose.set("hips", x=2.0, z=-5.0 * beat)
    pose.set("spine", x=lean, z=4.0 * beat)
    pose.set("chest", x=2.0, z=5.0 * beat)
    pose.set("head", z=-4.0 * beat)
    for side, sign in SIDES:
        swing = arms * beat * sign
        pose.set("upper_arm" + side, x=2.0 + swing, y=-4.0 * sign)
        pose.set("lower_arm" + side, x=-18.0 + 0.6 * min(swing, 0.0))
    pose.step(".L", t, front, back, lift=0.045, push=12.0)
    pose.step(".R", t + 0.5, front, back, lift=0.045, push=12.0)
    return pose


def run(t):
    """Runs in place: both feet are in the air between two steps."""
    beat = math.cos(TAU * t)
    pose = Pose()
    pose.offset = Vector((0.0, -0.02, -0.05 - 0.025 * math.cos(2.0 * TAU * (t - 0.175))))
    pose.set("hips", x=8.0, z=-8.0 * beat)
    pose.set("spine", x=6.0, z=6.0 * beat)
    pose.set("chest", x=4.0, z=10.0 * beat)
    pose.face("head", turned(6.0, 0.0, 0.0))
    for side, sign in SIDES:
        swing = 42.0 * beat * sign
        pose.set("upper_arm" + side, x=swing, y=-6.0 * sign)
        pose.set("lower_arm" + side, x=-88.0 + 0.2 * swing)
    for side, cycle in ((".L", t), (".R", t + 0.5)):
        pose.step(side, cycle, 0.25, 0.45, duty=0.35, lift=0.20, strike=-5.0, push=50.0, width=0.07, yaw=2.0)
    return pose


def aim(t):
    """Stands with a rifle at the right shoulder. The rifle points to the front: `hand.R` is not turned."""
    breath = math.sin(TAU * t)
    pose = Pose()
    pose.offset = Vector((0.0, 0.0, -0.04))
    pose.set("hips", x=4.0, z=-12.0)
    pose.set("spine", x=6.0 + 0.4 * breath, z=-6.0)
    pose.set("chest", x=6.0 + 0.4 * breath, z=-8.0)
    pose.face("head", turned(13.0, -14.0, 0.0))
    pose.plant(".L", (0.10, -0.15, ANKLE))
    pose.plant(".R", (-0.13, 0.15, ANKLE), yaw=35.0)
    grip = Vector((-0.08, -0.25, 1.49 + 0.003 * breath))
    pose.reach("arm", ".R", grip, (-1.0, 0.4, -0.7))
    pose.face("hand.R", turned())
    pose.reach("arm", ".L", grip + Vector((0.02, -0.27, -0.05)), (0.5, 0.0, -1.0))
    return pose


def carry(t):
    """Walks with a log on the right shoulder: the right hand lies on the log, the body leans away from it."""
    beat = math.cos(TAU * t)
    pose = walk(t, front=0.28, back=0.28, drop=0.07, bob=0.018, arms=14.0, lean=7.0)
    pose.set("spine", x=7.0, y=3.0, z=3.0 * beat)
    pose.set("chest", x=2.0, y=2.0, z=3.0 * beat)
    pose.face("head", turned(4.0, 9.0, 6.0))
    pose.set("upper_arm.L", x=2.0 + 14.0 * beat, y=-13.0)
    chest = pose.joint("chest")
    pose.reach("arm", ".R", chest + pose.world("chest") @ Vector((-0.36, -0.25, 0.545)), (-1.0, -0.3, -0.5))
    pose.face("hand.R", pose.world("chest") @ turned(-20.0, -35.0, 0.0))
    return pose


def hold(pose, grip, pitch, both):
    """Puts the right hand at `grip` with the tool pitched down by `pitch`; the left hand holds the handle behind it."""
    tool = turned(pitch, 0.0, 0.0)
    pose.reach("arm", ".R", grip, (-1.0, 0.3, -0.5))
    pose.face("hand.R", tool)
    if both:
        pose.reach("arm", ".L", Vector(grip) + tool @ Vector((0.04, 0.12, 0.0)), (1.0, 0.2, -0.6))
        pose.face("hand.L", tool)


def arc(start, over, end, w):
    """A point on the curve from `start` to `end` that bends toward `over`."""
    first, second = Vector(start).lerp(Vector(over), w), Vector(over).lerp(Vector(end), w)
    return first.lerp(second, w)


def work(t):
    """Swings a tool with both hands, from above the right shoulder down to the front. It hits at t = 0.5."""
    if t < 0.30:
        down = 0.75 * (1.0 - smooth(t / 0.30))
    elif t < 0.36:
        down = 0.0
    elif t < 0.50:
        down = ((t - 0.36) / 0.14) ** 2
    elif t < 0.62:
        down = 1.0
    else:
        down = 1.0 - 0.25 * smooth((t - 0.62) / 0.38)
    pose = Pose()
    pose.offset = Vector((0.0, -0.02 - 0.04 * down, -0.03 - 0.05 * down))
    pose.set("hips", x=2.0 + 6.0 * down, z=-8.0 + 8.0 * down)
    pose.set("spine", x=-6.0 + 20.0 * down, z=-6.0 + 10.0 * down)
    pose.set("chest", x=-2.0 + 12.0 * down, z=-8.0 + 14.0 * down)
    pose.face("head", turned(4.0 + 16.0 * down, 0.0, 0.0))
    pose.plant(".L", (0.13, -0.14, ANKLE), yaw=5.0)
    pose.plant(".R", (-0.14, 0.12, ANKLE), yaw=25.0)
    hold(pose, arc((-0.25, 0.02, 1.64), (-0.16, -0.48, 1.66), (-0.03, -0.42, 1.04), down), -110.0 + 135.0 * down, True)
    return pose


def melee(t):
    """One strike from above with the right hand. It hits at t = 0.6."""
    down = 0.0 if t < 0.4 else min(((t - 0.4) / 0.2) ** 2, 1.0)
    pose = Pose()
    pose.offset = Vector((0.0, -0.05 * down, -0.02 - 0.05 * down))
    pose.set("hips", x=8.0 * down, z=-10.0 + 16.0 * down)
    pose.set("spine", x=-8.0 + 22.0 * down, z=-8.0 + 14.0 * down)
    pose.set("chest", x=-4.0 + 12.0 * down, z=-10.0 + 20.0 * down)
    pose.face("head", turned(4.0 + 10.0 * down, 0.0, 0.0))
    pose.set("upper_arm.L", x=-35.0 + 60.0 * down, y=-12.0)
    pose.set("lower_arm.L", x=-40.0)
    for side, sign in SIDES:
        pose.plant(side, (0.09 * sign, 0.0, ANKLE), yaw=5.0)
    hold(pose, arc((-0.27, 0.06, 1.70), (-0.24, -0.45, 1.82), (-0.10, -0.66, 1.12), down), -120.0 + 150.0 * down, False)
    weight = smooth(min(t / 0.35, 1.0)) if t < 0.7 else 1.0 - smooth((t - 0.7) / 0.3)
    pose = blend(idle(0.0), pose, weight)
    for side, sign in SIDES:
        pose.plant(side, (0.09 * sign, 0.0, ANKLE), yaw=5.0 * weight)
    return pose


def die_keys(points):
    """Falls backward: the knees give way, the body sits down and ends flat on its back."""
    buckle = Pose()
    buckle.offset = Vector((0.0, 0.06, -0.20))
    buckle.set("hips", x=-10.0).set("spine", x=-8.0).set("chest", x=-6.0).set("head", x=-18.0)
    seat = Pose()
    seat.offset = Vector((0.02, 0.36, -0.60))
    seat.set("hips", x=-48.0).set("spine", x=-4.0).set("chest", x=2.0).set("head", x=-10.0)
    for side, sign in SIDES:
        buckle.set("upper_arm" + side, x=-30.0, y=-35.0 * sign).set("lower_arm" + side, x=-35.0)
        buckle.plant(side, (0.09 * sign, 0.0, ANKLE), yaw=5.0)
        seat.set("upper_arm" + side, x=-20.0, y=-50.0 * sign).set("lower_arm" + side, x=-20.0)
        seat.plant(side, (0.10 * sign, -0.10, 0.11), yaw=10.0, pitch=-12.0)
    flat = Pose()
    flat.offset = Vector((0.03, 0.62, -0.83))
    flat.set("hips", x=-90.0, z=8.0).set("spine", y=5.0).set("head", x=-4.0, z=35.0)
    flat.set("upper_arm.L", x=6.0, y=-70.0).set("lower_arm.L", y=-50.0)
    flat.set("upper_arm.R", x=6.0, y=45.0).set("lower_arm.R", y=-30.0)
    flat.set("upper_leg.L", x=4.0, y=-12.0).set("foot.L", x=25.0, z=25.0)
    flat.set("upper_leg.R", x=-21.0, y=18.0).set("lower_leg.R", x=50.0).set("foot.R", x=10.0, z=-15.0)
    flat.settle(points)
    return [(0.0, idle(0.0), None), (0.28, buckle, lambda w: w * w), (0.60, seat, lambda w: w),
            (0.84, flat, lambda w: 1.0 - (1.0 - w) ** 2), (1.0, flat, smooth)]


def animations(points):
    """Name -> (seconds, pose at t from 0 to 1)."""
    keys = die_keys(points)

    def die(t):
        return timeline(keys, t).settle(points, onto_ground=False)

    return {"idle-loop": (2.0, idle), "walk-loop": (1.0, walk), "run-loop": (0.7, run), "aim-loop": (2.0, aim),
            "carry-loop": (1.0, carry), "work-loop": (1.0, work), "melee": (0.6, melee), "die": (1.0, die)}


def props(into, animation, pose):
    """What the survivor holds in a preview picture: a bar for the rifle, the log or the tool."""
    dark = kz.material("chr_preview_prop", (0.12, 0.12, 0.13))
    if animation == "aim-loop":
        return [kz.box(into, "chr_prop_rifle", (0.045, 0.80, 0.06), (-0.08, -0.35, 1.52), dark)]
    if animation == "carry-loop":
        centre = pose.joint("chest") + pose.world("chest") @ Vector((-0.25, -0.1, 0.47))
        return [kz.cylinder(into, "chr_prop_log", 0.14, 2.0, centre, dark, axis="Y")]
    if animation in ("work-loop", "melee"):
        hand = pose.world("hand.R")
        tool = kz.box(into, "chr_prop_tool", (0.03, 0.70, 0.03), pose.joint("hand.R") + hand @ Vector((0.0, -0.22, -0.045)),
                      dark)
        tool.rotation_euler = hand.to_euler()
        return [tool]
    return []


SHOTS = [("rest", None, 0.0, 35.0), ("rest_side", None, 0.0, 90.0), ("rest_back", None, 0.0, 180.0),
         ("idle", "idle-loop", 0.25, 35.0), ("walk_000", "walk-loop", 0.0, 90.0), ("walk_025", "walk-loop", 0.25, 90.0),
         ("walk_045", "walk-loop", 0.45, 90.0), ("walk_front", "walk-loop", 0.1, 20.0),
         ("run_000", "run-loop", 0.0, 90.0), ("run_020", "run-loop", 0.2, 90.0), ("run_040", "run-loop", 0.4, 90.0),
         ("aim", "aim-loop", 0.0, 35.0), ("aim_side", "aim-loop", 0.0, 90.0), ("aim_right", "aim-loop", 0.0, -60.0),
         ("carry", "carry-loop", 0.1, 35.0), ("carry_right", "carry-loop", 0.6, -70.0),
         ("work_up", "work-loop", 0.33, 60.0), ("work_mid", "work-loop", 0.44, 60.0),
         ("work_hit", "work-loop", 0.5, 60.0), ("melee_up", "melee", 0.4, 60.0), ("melee_hit", "melee", 0.6, 60.0),
         ("die_030", "die", 0.3, 90.0), ("die_060", "die", 0.6, 90.0), ("die_end", "die", 1.0, 60.0)]

result = kc.make(
    "survivor",
    {"skin": (0.78, 0.58, 0.45), "shirt": (0.38, 0.45, 0.36), "pants": (0.30, 0.32, 0.40),
     "shoes": (0.20, 0.15, 0.11), "hair": (0.22, 0.15, 0.09)},
    animations, SHOTS if PREVIEWS else (), props)
