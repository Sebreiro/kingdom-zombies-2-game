"""What the character and gear scripts share: the skeleton, rigid-skinned bodies, poses, actions and their export.

A character stands on the ground at the origin and faces -Y. Its left side is +X, so the `.L` bones are at +X.

Every bone points straight up with no roll. The rest rotation of a bone is then the identity in the game as
well, and a pose is written in the axes of the character, each bone relative to its parent:

- X: a positive angle bows a torso forward and swings a hanging limb backward;
- Y: a positive angle leans a torso to the left and swings a hanging limb to the right;
- Z: a positive angle turns to the left.
"""

import math
import os

import bmesh
import bpy
from mathutils import Euler, Matrix, Quaternion, Vector

import kz

SIDES = ((".L", 1.0), (".R", -1.0))
MATERIALS = ("skin", "shirt", "pants", "shoes", "hair")
RIG_NAME, BODY_NAME = "character", "character_body"
BONE_LENGTH = 0.08
FPS = 30
# The sole of a foot, measured from the ankle joint.
ANKLE_HEIGHT, TOE_AHEAD, HEEL_BEHIND = 0.09, 0.19, 0.07
# Marks the actions these scripts made, so a run that failed can be cleaned up by the next one.
OWNED = "kz_chr"


def _joints():
    """Bone name -> (parent, where the bone starts). Parents come before their children."""
    joints = {
        "hips": (None, (0.0, 0.0, 0.95)),
        "spine": ("hips", (0.0, 0.0, 1.03)),
        "chest": ("spine", (0.0, 0.0, 1.15)),
        "head": ("chest", (0.0, 0.0, 1.50)),
    }
    for side, sign in SIDES:
        joints["upper_arm" + side] = ("chest", (0.225 * sign, 0.0, 1.41))
        joints["lower_arm" + side] = ("upper_arm" + side, (0.225 * sign, 0.0, 1.13))
        joints["hand" + side] = ("lower_arm" + side, (0.225 * sign, 0.0, 0.87))
        joints["upper_leg" + side] = ("hips", (0.09 * sign, 0.0, 0.92))
        joints["lower_leg" + side] = ("upper_leg" + side, (0.09 * sign, 0.0, 0.50))
        joints["foot" + side] = ("lower_leg" + side, (0.09 * sign, 0.0, ANKLE_HEIGHT))
    return joints


JOINTS = _joints()


def turned(x=0.0, y=0.0, z=0.0):
    """A rotation from angles in degrees: X is applied first, then Y, then Z."""
    return Euler((math.radians(x), math.radians(y), math.radians(z)), "XYZ").to_quaternion()


def smooth(w):
    return w * w * (3.0 - 2.0 * w)


class Shape:
    """Collects low-poly parts into one mesh. A part has one material and, on a character, one bone."""

    def __init__(self):
        self.bm = bmesh.new()
        self.materials = []
        self.groups = {}

    def _take(self, verts, mat, bone):
        if mat not in self.materials:
            self.materials.append(mat)
        slot = self.materials.index(mat)
        for face in {face for vert in verts for face in vert.link_faces}:
            face.material_index = slot
        self.groups.setdefault(bone, []).extend(verts)

    def box(self, mat, size, at, bone=None, rot=(0.0, 0.0, 0.0), top=(1.0, 1.0), shift=(0.0, 0.0)):
        """A box centred at `at`. `top` scales its upper face in X and Y, and `shift` moves that face."""
        verts = bmesh.ops.create_cube(self.bm, size=1.0)["verts"]
        matrix = Matrix.Translation(Vector(at)) @ turned(*rot).to_matrix().to_4x4()
        for vert in verts:
            x, y, z = vert.co.x * size[0], vert.co.y * size[1], vert.co.z * size[2]
            if z > 0.0:
                x, y = x * top[0] + shift[0], y * top[1] + shift[1]
            vert.co = matrix @ Vector((x, y, z))
        self._take(verts, mat, bone)

    def tube(self, mat, start, end, radius, end_radius=None, bone=None, sides=6, turn=0.0):
        """A prism from `start` to `end`, tapered to `end_radius`."""
        first, last = Vector(start), Vector(end)
        axis = last - first
        verts = bmesh.ops.create_cone(self.bm, cap_ends=True, segments=sides, radius1=radius,
                                      radius2=radius if end_radius is None else end_radius,
                                      depth=axis.length)["verts"]
        matrix = (Matrix.Translation((first + last) / 2.0) @ axis.to_track_quat("Z", "Y").to_matrix().to_4x4()
                  @ Matrix.Rotation(math.radians(turn), 4, "Z"))
        bmesh.ops.transform(self.bm, matrix=matrix, verts=verts)
        self._take(verts, mat, bone)

    def ball(self, mat, radius, at, bone=None, scale=(1.0, 1.0, 1.0), detail=1):
        verts = bmesh.ops.create_icosphere(self.bm, subdivisions=detail, radius=radius)["verts"]
        for vert in verts:
            vert.co = Vector(at) + Vector((vert.co.x * scale[0], vert.co.y * scale[1], vert.co.z * scale[2]))
        self._take(verts, mat, bone)

    def drop(self, *names):
        """Removes the parts of the bones whose names start with one of `names`."""
        for bone in [bone for bone in self.groups if bone is not None and bone.startswith(names)]:
            bmesh.ops.delete(self.bm, geom=self.groups.pop(bone), context="VERTS")

    def points(self):
        """Bone -> the corners of its parts, to find the lowest point of a pose."""
        return {bone: [vert.co.copy() for vert in verts] for bone, verts in self.groups.items()}

    def finish(self, into, name, origin=(0.0, 0.0, 0.0), rig=None):
        """Writes the parts as one flat-shaded mesh object with `origin` as its own origin.

        With a rig, every part follows its bone with full weight.
        """
        bm = self.bm
        bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
        bmesh.ops.translate(bm, vec=-Vector(origin), verts=bm.verts)
        bm.verts.index_update()
        groups = {bone: [vert.index for vert in verts] for bone, verts in self.groups.items()}
        mesh = bpy.data.meshes.new(name)
        bm.to_mesh(mesh)
        bm.free()
        for mat in self.materials:
            mesh.materials.append(mat)
        for polygon in mesh.polygons:
            polygon.use_smooth = False
        obj = bpy.data.objects.new(name, mesh)
        into.objects.link(obj)
        if obj.name != name:
            raise RuntimeError(f"an object named {name} is in the file already: this one became {obj.name}")
        obj.location = origin
        if rig is not None:
            for bone, indices in groups.items():
                obj.vertex_groups.new(name=bone).add(indices, 1.0, "REPLACE")
            obj.parent = rig
            obj.modifiers.new("Armature", "ARMATURE").object = rig
        return obj


def body(shape, mats, zombie=False):
    """Adds the parts of a 1.78 m body in its rest pose. `mats` maps the names in MATERIALS to materials."""
    skin, shirt, pants, shoes, hair = (mats[name] for name in MATERIALS)
    shape.box(pants, (0.33, 0.21, 0.17), (0.0, 0.0, 0.945), "hips", top=(0.94, 0.95))
    shape.box(shirt, (0.31, 0.20, 0.16), (0.0, 0.0, 1.10), "spine", top=(1.03, 1.03))
    shape.box(shirt, (0.32, 0.21, 0.32), (0.0, 0.0, 1.31), "chest", top=(1.19, 1.12))
    shape.tube(skin, (0.0, 0.005, 1.45), (0.0, 0.0, 1.56), 0.05, 0.047, "chest")
    if zombie:
        shape.box(skin, (0.165, 0.18, 0.185), (0.0, -0.005, 1.6725), "head", top=(1.09, 1.11))
        shape.box(skin, (0.13, 0.13, 0.07), (0.008, -0.032, 1.55), "head", rot=(14.0, 0.0, 6.0))
        shape.box(hair, (0.19, 0.05, 0.10), (0.0, 0.085, 1.67), "head")
        shape.box(hair, (0.10, 0.12, 0.03), (0.03, 0.035, 1.765), "head", rot=(0.0, 0.0, 20.0))
        shape.box(skin, (0.11, 0.02, 0.075), (-0.05, -0.09, 1.105), "spine", rot=(0.0, 0.0, 0.0))
        for size, at, rot in (((0.08, 0.012, 0.10), (0.07, -0.10, 0.985), (-5.0, 0.0, 8.0)),
                              ((0.06, 0.012, 0.06), (-0.10, -0.10, 1.0), (-4.0, 0.0, -6.0)),
                              ((0.10, 0.012, 0.08), (-0.03, 0.10, 0.99), (5.0, 0.0, 4.0))):
            shape.box(shirt, size, at, "spine", rot=rot)
    else:
        shape.box(skin, (0.155, 0.17, 0.235), (0.0, -0.005, 1.6475), "head", top=(1.16, 1.18))
        shape.box(hair, (0.192, 0.21, 0.08), (0.0, -0.003, 1.74), "head", top=(0.82, 0.84))
        shape.box(hair, (0.19, 0.05, 0.12), (0.0, 0.085, 1.655), "head")
        for sign in (1.0, -1.0):
            shape.box(hair, (0.05, 0.012, 0.016), (0.042 * sign, -0.101, 1.685), "head")
    shape.box(skin, (0.03, 0.03, 0.05), (0.0, -0.105, 1.635), "head")
    for side, sign in SIDES:
        shape.box(skin, (0.02, 0.04, 0.055), (0.092 * sign, 0.0, 1.65), "head")
        x = 0.225 * sign
        bare_arm = zombie and sign < 0.0
        bare_leg = zombie and sign > 0.0
        upper_arm, lower_arm, hand = "upper_arm" + side, "lower_arm" + side, "hand" + side
        shape.ball(shirt, 0.064, (x, 0.0, 1.41), upper_arm)
        if bare_arm:
            shape.tube(shirt, (x, 0.0, 1.41), (x, 0.0, 1.29), 0.055, 0.056, upper_arm)
            shape.tube(skin, (x, 0.0, 1.31), (x, 0.0, 1.14), 0.048, 0.044, upper_arm)
        else:
            shape.tube(shirt, (x, 0.0, 1.41), (x, 0.0, 1.14), 0.056, 0.048, upper_arm)
        shape.ball(skin if bare_arm else shirt, 0.048, (x, 0.0, 1.13), upper_arm)
        shape.tube(skin, (x, 0.0, 1.14), (x, 0.0, 0.875), 0.045, 0.037, lower_arm)
        shape.box(skin, (0.06, 0.09, 0.10), (x, -0.015, 0.822), hand, top=(0.85, 0.8))
        shape.box(skin, (0.03, 0.025, 0.045), (x, -0.068, 0.835), hand)
        x = 0.09 * sign
        upper_leg, lower_leg, foot = "upper_leg" + side, "lower_leg" + side, "foot" + side
        shape.tube(pants, (x, 0.0, 0.93), (x, 0.0, 0.50), 0.085, 0.065, upper_leg)
        shape.ball(pants, 0.064, (x, 0.0, 0.50), upper_leg)
        if bare_leg:
            shape.tube(skin, (x, 0.0, 0.50), (x, 0.0, 0.08), 0.05, 0.04, lower_leg)
            shape.box(skin, (0.09, 0.24, 0.075), (x, -0.05, 0.0375), foot, top=(0.85, 0.6), shift=(0.0, 0.045))
        else:
            shape.tube(pants, (x, 0.0, 0.50), (x, 0.0, 0.10), 0.061, 0.048, lower_leg)
            shape.box(shoes, (0.105, 0.26, 0.085), (x, -0.06, 0.0425), foot, top=(0.9, 0.62), shift=(0.0, 0.045))
            shape.tube(shoes, (x, 0.0, 0.07), (x, 0.0, 0.135), 0.052, 0.05, foot)


def build_rig(into, name=RIG_NAME):
    """Adds the armature. Bones can only be made in edit mode, which needs a 3D view to work in."""
    data = bpy.data.armatures.new(name)
    rig = bpy.data.objects.new(name, data)
    into.objects.link(rig)
    if rig.name != name:
        raise RuntimeError(f"an object named {name} is in the file already: this one became {rig.name}")
    window = bpy.context.window_manager.windows[0]
    area = next(area for area in window.screen.areas if area.type == "VIEW_3D")
    region = next(region for region in area.regions if region.type == "WINDOW")
    layer = window.view_layer
    before = layer.objects.active
    layer.objects.active = rig
    try:
        with bpy.context.temp_override(window=window, area=area, region=region, active_object=rig, object=rig,
                                       selected_objects=[rig], selected_editable_objects=[rig]):
            bpy.ops.object.mode_set(mode="EDIT")
            for bone_name, (parent, head) in JOINTS.items():
                bone = data.edit_bones.new(bone_name)
                bone.head = head
                bone.tail = (head[0], head[1], head[2] + BONE_LENGTH)
                bone.roll = 0.0
                if parent is not None:
                    bone.parent = data.edit_bones[parent]
            bpy.ops.object.mode_set(mode="OBJECT")
    finally:
        layer.objects.active = before
    for bone in rig.pose.bones:
        bone.rotation_mode = "QUATERNION"
    return rig


class Pose:
    """One pose: a rotation for each bone, relative to its parent, and how far the hips are from their rest place."""

    def __init__(self):
        self.turn = {name: Quaternion() for name in JOINTS}
        self.offset = Vector()

    def set(self, bone, x=0.0, y=0.0, z=0.0):
        self.turn[bone] = turned(x, y, z)
        return self

    def world(self, bone):
        """The rotation of the bone with those of its parents: what turns its part from the rest pose."""
        parent = JOINTS[bone][0]
        return self.turn[bone] if parent is None else self.world(parent) @ self.turn[bone]

    def joint(self, bone):
        """Where the bone starts in this pose."""
        parent, head = JOINTS[bone]
        if parent is None:
            return Vector(head) + self.offset
        return self.joint(parent) + self.world(parent) @ (Vector(head) - Vector(JOINTS[parent][1]))

    def face(self, bone, rotation):
        """Gives the bone this rotation in the axes of the character, whatever its parents do."""
        self.turn[bone] = self.world(JOINTS[bone][0]).inverted() @ rotation

    def point(self, bone, child, direction):
        """Turns the bone so that the joint of `child` lies in `direction` from its own."""
        rest = (Vector(JOINTS[child][1]) - Vector(JOINTS[bone][1])).normalized()
        wanted = self.world(JOINTS[bone][0]).inverted() @ Vector(direction).normalized()
        self.turn[bone] = rest.rotation_difference(wanted)

    def reach(self, limb, side, target, pole):
        """Bends an arm or a leg so that its wrist or ankle is at `target`. The elbow or knee leans toward `pole`."""
        upper, lower = f"upper_{limb}{side}", f"lower_{limb}{side}"
        end = ("hand" if limb == "arm" else "foot") + side
        start = self.joint(upper)
        first = (Vector(JOINTS[lower][1]) - Vector(JOINTS[upper][1])).length
        second = (Vector(JOINTS[end][1]) - Vector(JOINTS[lower][1])).length
        line = Vector(target) - start
        distance = min(max(line.length, abs(first - second) + 1e-4), first + second - 1e-4)
        line.normalize()
        along = (first * first - second * second + distance * distance) / (2.0 * distance)
        aside = Vector(pole) - line * line.dot(Vector(pole))
        middle = start + line * along + aside.normalized() * math.sqrt(max(first * first - along * along, 0.0))
        self.point(upper, lower, middle - start)
        self.point(lower, end, start + line * distance - middle)

    def plant(self, side, at, yaw=0.0, pitch=0.0):
        """Stands a foot with its ankle at `at`; `yaw` turns the toes outward, `pitch` lowers them."""
        sign = 1.0 if side == ".L" else -1.0
        self.reach("leg", side, at, (0.2 * sign, -1.0, 0.0))
        self.face("foot" + side, turned(pitch, 0.0, yaw * sign))

    def step(self, side, cycle, front, back, duty=0.6, lift=0.10, strike=-15.0, push=35.0, width=0.085, yaw=5.0):
        """Places one foot of a walk or a run. `cycle` runs from 0 to 1 and is 0 when the heel lands.

        The foot lands `front` metres ahead and stays down for `duty` of the cycle, moving back at a steady speed
        to `back` metres behind. It is then carried forward, `lift` metres high. It lands with its toes raised
        by `strike` degrees and leaves with its heel raised by `push` degrees.
        """
        sign = 1.0 if side == ".L" else -1.0
        cycle %= 1.0
        if cycle < duty:
            done = cycle / duty
            y = -front + (front + back) * done
            pitch = strike * max(0.0, 1.0 - done / 0.15) + push * max(0.0, (done - 0.6) / 0.4) ** 1.5
            rise = 0.0
        else:
            done = (cycle - duty) / (1.0 - duty)
            y = back - (front + back) * smooth(done)
            pitch = push + (strike - push) * smooth(done)
            rise = lift * math.sin(math.pi * done)
        angle = math.radians(pitch)
        sole = TOE_AHEAD * math.sin(angle) if pitch > 0.0 else -HEEL_BEHIND * math.sin(angle)
        self.plant(side, (width * sign, y, ANKLE_HEIGHT * math.cos(angle) + sole + rise), yaw, pitch)

    def lowest(self, points):
        """The height of the lowest corner of the body in this pose."""
        low = 1e9
        for bone, group in points.items():
            turn, joint, rest = self.world(bone), self.joint(bone), Vector(JOINTS[bone][1])
            low = min(low, min((joint + turn @ (point - rest)).z for point in group))
        return low

    def settle(self, points, onto_ground=True):
        """Lifts the pose out of the ground, and with `onto_ground` also lowers it onto the ground."""
        low = self.lowest(points)
        if onto_ground or low < 0.0:
            self.offset.z -= low
        return self


def blend(first, second, weight):
    """The pose between two poses: `weight` 0 is the first, 1 the second."""
    pose = Pose()
    for name in JOINTS:
        pose.turn[name] = first.turn[name].slerp(second.turn[name], weight)
    pose.offset = first.offset.lerp(second.offset, weight)
    return pose


def timeline(keys, t):
    """The pose at time `t` from keys of (time, pose, easing of the way to this key), in the order of time."""
    for (start, first, _), (end, second, ease) in zip(keys, keys[1:]):
        if t <= end:
            return blend(first, second, ease((t - start) / (end - start)))
    return keys[-1][1]


def apply(rig, pose, last=None):
    """Poses the rig. `last` keeps the signs of the quaternions steady from one frame to the next."""
    for bone in rig.pose.bones:
        rest = rig.data.bones[bone.name].matrix_local.to_quaternion()
        turn = rest.inverted() @ pose.turn[bone.name] @ rest
        if last is not None:
            if bone.name in last and last[bone.name].dot(turn) < 0.0:
                turn.negate()
            last[bone.name] = turn.copy()
        bone.rotation_quaternion = turn
    rig.pose.bones["hips"].location = rig.data.bones["hips"].matrix_local.to_3x3().inverted() @ pose.offset


def bake(rig, name, seconds, pose_at):
    """Keys `pose_at(t)`, t from 0 to 1, on every frame of a new action and stashes it on its own NLA track."""
    action = bpy.data.actions.new(name)
    action[OWNED] = True
    if action.name != name:
        raise RuntimeError(f"an action named {name} is in the file already: this one became {action.name}")
    animation = rig.animation_data or rig.animation_data_create()
    animation.action = action
    frames = round(seconds * FPS)
    last = {}
    for frame in range(frames + 1):
        loops_back = frame == frames and name.endswith("-loop")
        apply(rig, pose_at(0.0 if loops_back else frame / frames), last)
        for bone in rig.pose.bones:
            bone.keyframe_insert("rotation_quaternion", frame=frame)
        rig.pose.bones["hips"].keyframe_insert("location", frame=frame)
    slot = animation.action_slot
    animation.action = None
    track = animation.nla_tracks.new()
    track.name = name
    strip = track.strips.new(name, 0, action)
    if strip.action_slot is None and slot is not None:
        strip.action_slot = slot
    apply(rig, Pose())
    return action


def export(into, path, root):
    """Writes an animated character as a .glb in the game's Models folder: one animation per stashed action."""
    target = f"{kz.REPO}/{kz.GAME_MODELS}/{path}.glb"
    os.makedirs(os.path.dirname(target), exist_ok=True)
    kz.apply_flat_shading(into)
    render = bpy.context.scene.render
    before = (render.fps, render.fps_base)
    render.fps, render.fps_base = FPS, 1.0
    try:
        bpy.context.view_layer.update()
        bpy.ops.export_scene.gltf(
            filepath=target, export_format="GLB", collection=into.name, export_yup=True, export_apply=False,
            collection_center_mode="OBJECT_POSITION", collection_center_object=root.name,
            export_materials="EXPORT", export_animations=True, export_animation_mode="ACTIONS",
            export_nla_strips=True, export_frame_range=False, export_force_sampling=True,
            export_anim_slide_to_zero=True, export_reset_pose_bones=True, export_rest_position_armature=True)
    finally:
        render.fps, render.fps_base = before
    return f"{kz.GAME_MODELS}/{path}.glb"


def begin(name):
    """Makes the collection of one model, after removing what an earlier run that failed left behind."""
    old = bpy.data.collections.get(name)
    if old is not None:
        end(old)
    for action in [action for action in bpy.data.actions if action.get(OWNED)]:
        bpy.data.actions.remove(action)
    return kz.collection(name)


def end(into):
    """Removes a collection with its objects, their meshes and armatures, and the actions these scripts made."""
    for obj in list(into.all_objects):
        data = obj.data
        bpy.data.objects.remove(obj)
        if isinstance(data, bpy.types.Mesh) and data.users == 0:
            bpy.data.meshes.remove(data)
        elif isinstance(data, bpy.types.Armature) and data.users == 0:
            bpy.data.armatures.remove(data)
    bpy.data.collections.remove(into)
    for action in [action for action in bpy.data.actions if action.get(OWNED)]:
        bpy.data.actions.remove(action)


def make(name, colours, animations, shots=(), props=None, zombie=False, probe=("walk-loop", 0.3)):
    """Builds one character, renders its previews, exports characters/<name>.glb and removes it from the file.

    `colours` maps the names in MATERIALS to colours. `animations(points)` returns name -> (seconds, pose at t
    from 0 to 1). A shot is (picture, animation or None for the rest pose, t, azimuth of the camera), and
    `props(into, animation, pose)` returns objects that only the pictures show, such as a rifle.
    """
    into = begin("KZ_chr_" + name)
    try:
        shape = Shape()
        body(shape, {key: kz.material(key, colours[key]) for key in MATERIALS}, zombie)
        points = shape.points()
        rig = build_rig(into)
        shape.finish(into, BODY_NAME, rig=rig)
        clips = animations(points)
        for picture, animation, t, azimuth in shots:
            pose = Pose() if animation is None else clips[animation][1](t)
            apply(rig, pose)
            extras = props(into, animation, pose) if props is not None and animation is not None else []
            kz.preview(into, f"{name}_{picture}", azimuth=azimuth, elevation=12.0, distance_factor=1.3,
                       size=(520, 520))
            for extra in extras:
                mesh = extra.data
                bpy.data.objects.remove(extra)
                bpy.data.meshes.remove(mesh)
        apply(rig, Pose())
        for clip, (seconds, pose_at) in clips.items():
            bake(rig, clip, seconds, pose_at)
        path = export(into, "characters/" + name, rig)
        probed = clips[probe[0]][1](probe[1])
        return {"file": path, "bones": [bone.name for bone in rig.data.bones],
                "probe": {bone: [round(value, 4) for value in probed.joint(bone)] for bone in ("foot.L", "hand.R")},
                "lowest": {clip: round(min(pose_at(i / 20.0).lowest(points) for i in range(21)), 4)
                           for clip, (_, pose_at) in clips.items()}}
    finally:
        end(into)
