"""Parts the camp building scripts share: a Model that collects primitives, joins them and exports the file.

A script imports this module, reloads it, and calls build_sheet() with one function per model. The function
receives a Model and adds parts to it. Everything is joined into one mesh named like the file; parts added
inside `with model.node("door"):` become a separate object of that name.
"""

import contextlib
import json
import math
import random
import struct

import bmesh
import bpy
from mathutils import Vector

import kz

FOLDER = "buildings"


def _linear(channel):
    value = channel / 255.0
    return value / 12.92 if value <= 0.04045 else ((value + 0.055) / 1.055) ** 2.4


# name: (sRGB colour 0..255, roughness, metallic, emission strength, alpha)
PALETTE = {
    "wood": ((124, 94, 66), 0.9, 0.0, 0.0, 1.0),
    "wood_light": ((158, 128, 92), 0.9, 0.0, 0.0, 1.0),
    "wood_dark": ((84, 64, 48), 0.9, 0.0, 0.0, 1.0),
    "wood_grey": ((126, 116, 102), 0.95, 0.0, 0.0, 1.0),
    "wood_cut": ((198, 166, 118), 0.9, 0.0, 0.0, 1.0),
    "bark": ((76, 60, 46), 1.0, 0.0, 0.0, 1.0),
    "canvas": ((170, 158, 122), 0.95, 0.0, 0.0, 1.0),
    "canvas_green": ((98, 108, 78), 0.95, 0.0, 0.0, 1.0),
    "canvas_white": ((214, 208, 192), 0.95, 0.0, 0.0, 1.0),
    "tarp_blue": ((70, 104, 138), 0.8, 0.0, 0.0, 1.0),
    "rust": ((138, 86, 58), 0.8, 0.3, 0.0, 1.0),
    "rust_dark": ((104, 62, 44), 0.85, 0.3, 0.0, 1.0),
    "sheet": ((140, 146, 148), 0.6, 0.5, 0.0, 1.0),
    "sheet_dark": ((98, 104, 108), 0.65, 0.5, 0.0, 1.0),
    "iron": ((60, 62, 66), 0.6, 0.7, 0.0, 1.0),
    "steel": ((152, 158, 164), 0.45, 0.85, 0.0, 1.0),
    "concrete": ((152, 150, 142), 0.95, 0.0, 0.0, 1.0),
    "concrete_dark": ((112, 110, 104), 0.95, 0.0, 0.0, 1.0),
    "sandbag": ((172, 152, 114), 1.0, 0.0, 0.0, 1.0),
    "sandbag_dark": ((146, 128, 96), 1.0, 0.0, 0.0, 1.0),
    "stone": ((122, 120, 114), 1.0, 0.0, 0.0, 1.0),
    "stone_dark": ((92, 90, 86), 1.0, 0.0, 0.0, 1.0),
    "soil": ((84, 64, 48), 1.0, 0.0, 0.0, 1.0),
    "soil_dark": ((62, 48, 38), 1.0, 0.0, 0.0, 1.0),
    "leaf": ((90, 130, 62), 0.9, 0.0, 0.0, 1.0),
    "leaf_dark": ((62, 98, 50), 0.9, 0.0, 0.0, 1.0),
    "crop_yellow": ((192, 166, 80), 0.9, 0.0, 0.0, 1.0),
    "straw": ((202, 178, 106), 0.95, 0.0, 0.0, 1.0),
    "red": ((160, 46, 40), 0.8, 0.0, 0.0, 1.0),
    "white": ((224, 220, 208), 0.85, 0.0, 0.0, 1.0),
    "army": ((78, 94, 66), 0.8, 0.1, 0.0, 1.0),
    "army_dark": ((56, 68, 50), 0.8, 0.1, 0.0, 1.0),
    "hazard": ((198, 162, 52), 0.8, 0.1, 0.0, 1.0),
    "glass": ((160, 198, 204), 0.2, 0.0, 0.0, 0.45),
    "dark": ((34, 32, 30), 1.0, 0.0, 0.0, 1.0),
    "rubber": ((42, 42, 44), 0.95, 0.0, 0.0, 1.0),
    "rope": ((152, 130, 90), 1.0, 0.0, 0.0, 1.0),
    "water": ((72, 112, 138), 0.3, 0.0, 0.0, 1.0),
    "cloth_blue": ((74, 90, 118), 0.95, 0.0, 0.0, 1.0),
    "flame": ((255, 150, 40), 0.5, 0.0, 4.0, 1.0),
    "ember": ((232, 78, 24), 0.6, 0.0, 2.5, 1.0),
    "lamp": ((255, 238, 176), 0.4, 0.0, 3.0, 1.0),
}

_materials = {}


def mat(name):
    """The flat-colour material of that palette name. In the file it is called `bld_<name>`."""
    found = _materials.get(name)
    if found is None:
        rgb, roughness, metallic, emission, alpha = PALETTE[name]
        colour = tuple(_linear(channel) for channel in rgb)
        found = kz.material("bld_" + name, colour, roughness=roughness, metallic=metallic, emission=emission)
        if alpha < 1.0:
            found.node_tree.nodes["Principled BSDF"].inputs["Alpha"].default_value = alpha
            found.diffuse_color = (colour[0], colour[1], colour[2], alpha)
            if hasattr(found, "surface_render_method"):
                found.surface_render_method = "BLENDED"
        _materials[name] = found
    return found


class Model:
    """One building file: collects parts, then joins and exports them."""

    def __init__(self, name, footprint=4.0, margin=0.2, limits=None, max_height=None):
        self.name = name
        self.footprint = footprint
        half = footprint / 2.0 - margin
        self.limits = limits if limits is not None else (half, half)
        self.max_height = max_height
        self.col = kz.collection("KZ_bld_" + name)
        self.root = kz.empty(self.col, name + "_root")
        self.rng = random.Random(name)
        self._bucket = []
        # Every object the game finds by name, with the name it must have in the file.
        self.named = [(self.root, name + "_root")]
        self.mesh_names = []

    # ---- primitives -------------------------------------------------------------------------------------

    def _keep(self, obj):
        obj.parent = self.root
        self._bucket.append(obj)
        self.mesh_names.append(obj.data.name)
        return obj

    def box(self, size, at, material, rot=(0.0, 0.0, 0.0)):
        """A box centred at `at`, turned by XYZ angles in degrees."""
        return self._keep(kz.box(self.col, "p", size, at, mat(material), rotation=rot))

    def block(self, low, high, material):
        """A box given by two opposite corners."""
        size = tuple(abs(high[i] - low[i]) for i in range(3))
        at = tuple((high[i] + low[i]) / 2.0 for i in range(3))
        return self.box(size, at, material)

    def cyl(self, radius, length, at, material, axis="Z", sides=8, top=None, rot=None):
        return self._keep(kz.cylinder(self.col, "p", radius, length, at, mat(material), axis=axis, sides=sides,
                                      top_radius=top, rotation=rot))

    def ball(self, radius, at, material, scale=(1.0, 1.0, 1.0)):
        return self._keep(kz.sphere(self.col, "p", radius, at, mat(material), scale=scale))

    def prism(self, width, depth, height, at, material, rot=(0.0, 0.0, 0.0)):
        return self._keep(kz.prism(self.col, "p", width, depth, height, at, mat(material), rotation=rot))

    def beam(self, start, end, thick, material, width=None, roll=0.0):
        """A square bar from one point to another."""
        start, end = Vector(start), Vector(end)
        way = end - start
        obj = kz.box(self.col, "p", (width or thick, thick, way.length), (start + end) / 2.0, mat(material))
        turn = way.to_track_quat("Z", "Y").to_matrix().to_4x4()
        if roll:
            from mathutils import Matrix
            turn = turn @ Matrix.Rotation(math.radians(roll), 4, "Z")
        obj.rotation_euler = turn.to_euler()
        return self._keep(obj)

    def pole(self, start, end, radius, material, sides=6, top=None):
        """A round bar from one point to another; `top` is the radius at the end."""
        start, end = Vector(start), Vector(end)
        way = end - start
        obj = kz.cylinder(self.col, "p", radius, way.length, (start + end) / 2.0, mat(material), sides=sides,
                          top_radius=top)
        obj.rotation_euler = way.to_track_quat("Z", "Y").to_euler()
        return self._keep(obj)

    def hull(self, points, material):
        """The convex solid around the points."""
        mesh = bpy.data.meshes.new("p")
        bm = bmesh.new()
        for point in points:
            bm.verts.new(point)
        bmesh.ops.convex_hull(bm, input=bm.verts)
        bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
        bm.to_mesh(mesh)
        bm.free()
        obj = bpy.data.objects.new("p", mesh)
        self.col.objects.link(obj)
        mesh.materials.append(mat(material))
        return self._keep(obj)

    def slab(self, corners, thick, material):
        """A flat panel whose top face has the given corners: a roof sheet or a tarp."""
        points = [tuple(corner) for corner in corners]
        points += [(corner[0], corner[1], corner[2] - thick) for corner in corners]
        return self.hull(points, material)

    def point(self, name, at):
        """An empty the game looks up by name."""
        marker = kz.empty(self.col, name, at=at, parent=self.root)
        self.named.append((marker, name))
        return marker

    @contextlib.contextmanager
    def node(self, name, at=(0.0, 0.0, 0.0)):
        """Parts added inside become one separate object `name` with its origin at `at`."""
        outer, self._bucket = self._bucket, []
        try:
            yield
        finally:
            parts, self._bucket = self._bucket, outer
        self._join(name, at, parts)

    def _join(self, name, at, parts):
        mesh = bpy.data.meshes.new(name)
        self.mesh_names.append(mesh.name)
        target = bpy.data.objects.new(name, mesh)
        self.col.objects.link(target)
        target.location = at
        target.parent = self.root
        if parts:
            kz.join(self.col, name, [target] + parts)
        target.name = name
        self.named.append((target, name))
        return target

    # ---- walls and roofs --------------------------------------------------------------------------------

    def wall(self, start, end, z0, z1, materials, style="planks", step=0.3, thick=0.08, door=None, jitter=0.0,
             gap=0.012, overrun=0.0):
        """A wall between two ground points.

        `style` is planks (upright), boards (lying), logs (lying round timber) or solid. `door` is an opening
        (from, to, height), measured along the wall from `start`.
        """
        if isinstance(materials, str):
            materials = [materials]
        start, end = Vector((start[0], start[1], 0.0)), Vector((end[0], end[1], 0.0))
        length = (end - start).length
        along = (end - start) / length
        turn = math.degrees(math.atan2(along.y, along.x))

        def piece(s0, s1, h0, h1, material):
            if s1 - s0 < 0.02 or h1 - h0 < 0.02:
                return
            mid = start + along * ((s0 + s1) / 2.0)
            if style == "logs":
                radius = (h1 - h0) / 2.0 + gap
                a = start + along * s0 + Vector((0.0, 0.0, (h0 + h1) / 2.0))
                b = start + along * s1 + Vector((0.0, 0.0, (h0 + h1) / 2.0))
                self.pole(a, b, radius, material, sides=6)
            else:
                self.box((s1 - s0, thick, h1 - h0), (mid.x, mid.y, (h0 + h1) / 2.0), material, rot=(0.0, 0.0, turn))

        if style == "solid":
            if door is None:
                piece(0.0, length, z0, z1, materials[0])
            else:
                piece(0.0, door[0], z0, z1, materials[0])
                piece(door[1], length, z0, z1, materials[0])
                piece(door[0], door[1], door[2], z1, materials[0])
        elif style == "planks":
            count = max(1, round(length / step))
            width = length / count
            for index in range(count):
                s0, s1 = index * width, (index + 1) * width
                top = z1 + self.rng.uniform(-jitter, jitter)
                bottom = z0
                material = self.rng.choice(materials)
                if door is not None and s1 > door[0] + 0.02 and s0 < door[1] - 0.02:
                    bottom = door[2]
                piece(s0 + gap / 2.0, s1 - gap / 2.0, bottom, top, material)
        else:
            count = max(1, round((z1 - z0) / step))
            height = (z1 - z0) / count
            for index in range(count):
                h0, h1 = z0 + index * height, z0 + (index + 1) * height
                material = self.rng.choice(materials)
                trim = 0.0 if style == "logs" else gap / 2.0
                if door is not None and h0 < door[2] - 0.02:
                    piece(-overrun, door[0], h0 + trim, h1 - trim, material)
                    piece(door[1], length + overrun, h0 + trim, h1 - trim, material)
                else:
                    piece(-overrun, length + overrun, h0 + trim, h1 - trim, material)

    def pierced_wall(self, start, end, z0, z1, materials, style, openings, **options):
        """A wall with doors and windows: each opening is (from, to, bottom, top), measured along the wall."""
        start, end = Vector((start[0], start[1], 0.0)), Vector((end[0], end[1], 0.0))
        length = (end - start).length
        along = (end - start) / length

        def spot(distance):
            place = start + along * distance
            return (place.x, place.y)

        cursor = 0.0
        for a, b, bottom, top in sorted(openings):
            if a - cursor > 0.02:
                self.wall(spot(cursor), spot(a), z0, z1, materials, style, **options)
            if bottom - z0 > 0.02:
                self.wall(spot(a), spot(b), z0, bottom, materials, style, **options)
            if z1 - top > 0.02:
                self.wall(spot(a), spot(b), top, z1, materials, style, **options)
            cursor = b
        if length - cursor > 0.02:
            self.wall(spot(cursor), spot(length), z0, z1, materials, style, **options)

    def room(self, width, depth, height, materials, style="planks", centre=(0.0, 0.0), z0=0.0, door=1.0,
             door_height=1.95, door_x=0.0, sides="FBLR", back_height=None, **options):
        """Four walls around a rectangle, with a door opening in the front wall. Returns its corners."""
        x0, x1 = centre[0] - width / 2.0, centre[0] + width / 2.0
        y0, y1 = centre[1] - depth / 2.0, centre[1] + depth / 2.0
        back = height if back_height is None else back_height
        if "F" in sides:
            opening = None
            if door:
                opening = (door_x - door / 2.0 - x0, door_x + door / 2.0 - x0, door_height)
            self.wall((x0, y0), (x1, y0), z0, height, materials, style, door=opening, **options)
        if "B" in sides:
            self.wall((x1, y1), (x0, y1), z0, back, materials, style, **options)
        if "L" in sides:
            self.wall((x0, y1), (x0, y0), z0, min(height, back), materials, style, **options)
        if "R" in sides:
            self.wall((x1, y0), (x1, y1), z0, min(height, back), materials, style, **options)
        return x0, x1, y0, y1

    def shed(self, width, depth, front, back, materials, roof="rust", centre=(0.0, 0.0), sides="FBLR",
             style="planks", post="wood_dark", overhang=0.2, front_overhang=0.3, fill="wood_grey", door=1.0,
             door_x=0.0, door_height=1.95, **options):
        """A hut whose one-sided roof slopes to the back: walls, corner posts and the roof. Returns its corners."""
        x0, x1, y0, y1 = self.room(width, depth, front, materials, style, centre=centre, door=door, door_x=door_x,
                                   door_height=door_height, sides=sides, back_height=back, **options)
        self.posts([(x0, y0), (x1, y0)], front + 0.02, 0.13, post)
        self.posts([(x0, y1), (x1, y1)], back + 0.02, 0.13, post)
        self.box((width + 0.13, 0.13, 0.12), (centre[0], y0, front - 0.04), post)
        for side, x in (("L", x0), ("R", x1)):
            if side in sides:
                self.hull([(x - 0.04, y0, back - 0.01), (x + 0.04, y0, back - 0.01), (x - 0.04, y0, front),
                           (x + 0.04, y0, front), (x - 0.04, y1, back - 0.01), (x + 0.04, y1, back - 0.01)], fill)
        slope = (front - back) / depth
        self.shed_roof(x0 - overhang, x1 + overhang, y0 - front_overhang, y1 + overhang,
                       front + 0.08 + slope * front_overhang, back + 0.08 - slope * overhang, roof)
        return x0, x1, y0, y1

    def cladding(self, x0, x1, y0, y1, z0, z1, count, materials=("rust", "sheet", "rust_dark", "sheet_dark"),
                 sides="FFLRB", clear=None):
        """Scrap sheets fixed to the outside of a box of walls. `clear` is (from x, to x, height) of the door."""
        for _ in range(count):
            w, h = self.rng.uniform(0.6, 1.1), self.rng.uniform(0.5, min(1.0, z1 - z0))
            up = self.rng.uniform(z0 + h / 2.0, z1 - h / 2.0)
            material = self.rng.choice(materials)
            side = self.rng.choice(sides)
            if side in "FB":
                x = self.rng.uniform(x0 + w / 2.0, x1 - w / 2.0)
                if (side == "F" and clear is not None and x + w / 2.0 > clear[0] and x - w / 2.0 < clear[1]
                        and up - h / 2.0 < clear[2]):
                    continue
                self.box((w, 0.03, h), (x, y0 - 0.015 if side == "F" else y1 + 0.015, up), material)
            else:
                y = self.rng.uniform(y0 + w / 2.0, y1 - w / 2.0)
                self.box((0.03, w, h), (x0 - 0.015 if side == "L" else x1 + 0.015, y, up), material)

    def posts(self, places, height, thick, material, z0=0.0):
        for x, y in places:
            self.box((thick, thick, height), (x, y, z0 + height / 2.0), material)

    def gable_roof(self, width, depth, rise, z, roof, gable=None, overhang=0.2, thick=0.07, ridge="Y",
                   centre=(0.0, 0.0)):
        """A two-sided roof on a rectangle of width x depth; the ridge runs along `ridge`."""
        cx, cy = centre

        def place(x, y, height):
            return (cx + x, cy + y, height) if ridge == "Y" else (cx + y, cy + x, height)

        span, run = (width, depth) if ridge == "Y" else (depth, width)
        half = span / 2.0
        slope = rise / half
        eave = half + overhang
        low = z + rise - eave * slope
        end = run / 2.0 + overhang
        if gable is not None:
            inset = run / 2.0 - 0.02
            self.hull([place(-half, -inset, z), place(half, -inset, z), place(0.0, -inset, z + rise),
                       place(-half, inset, z), place(half, inset, z), place(0.0, inset, z + rise)], gable)
        for side in (-1.0, 1.0):
            self.slab([place(0.0, -end, z + rise + thick), place(0.0, end, z + rise + thick),
                       place(side * eave, end, low + thick), place(side * eave, -end, low + thick)], thick, roof)
        self.beam(place(0.0, -end - 0.02, z + rise + thick), place(0.0, end + 0.02, z + rise + thick), 0.09, roof)

    def shed_roof(self, x0, x1, y0, y1, front, back, material, thick=0.06):
        """A one-sided roof: `front` and `back` are the heights of its top at y0 and y1."""
        self.slab([(x0, y0, front), (x1, y0, front), (x1, y1, back), (x0, y1, back)], thick, material)

    def patches(self, x0, x1, y0, y1, front, back, materials, count=3, lift=0.012):
        """Scrap sheets lying on a shed roof, to make it look mended."""
        for _ in range(count):
            w, d = self.rng.uniform(0.5, 0.9), self.rng.uniform(0.5, 0.9)
            px = self.rng.uniform(x0, x1 - w)
            py = self.rng.uniform(y0, y1 - d)

            def top(y):
                return front + (back - front) * (y - y0) / (y1 - y0) + lift

            self.slab([(px, py, top(py)), (px + w, py, top(py)), (px + w, py + d, top(py + d)),
                       (px, py + d, top(py + d))], 0.03, self.rng.choice(materials))

    # ---- props ------------------------------------------------------------------------------------------

    def crate(self, at, size=(0.6, 0.45, 0.4), material="wood_light", trim="wood_dark", turn=0.0):
        """A wooden box standing on `at`, with a lid and corner slats."""
        x, y, z = at
        w, d, h = size
        self.box((w, d, h), (x, y, z + h / 2.0), material, rot=(0.0, 0.0, turn))
        self.box((w + 0.04, d + 0.04, 0.04), (x, y, z + h - 0.02), trim, rot=(0.0, 0.0, turn))
        self.box((w + 0.03, d + 0.03, 0.05), (x, y, z + 0.05), trim, rot=(0.0, 0.0, turn))

    def barrel(self, at, radius=0.29, height=0.88, material="rust", rings="iron", lid=None):
        x, y, z = at
        self.cyl(radius, height, (x, y, z + height / 2.0), material, sides=10)
        for part in (0.2, 0.8):
            self.cyl(radius + 0.015, 0.04, (x, y, z + height * part), rings, sides=10)
        if lid is not None:
            self.cyl(radius - 0.03, 0.02, (x, y, z + height + 0.005), lid, sides=10)

    def log(self, start, end, radius=0.14, material="bark"):
        """A felled log with pale cut ends."""
        start, end = Vector(start), Vector(end)
        way = (end - start).normalized()
        self.pole(start, end, radius, material, sides=7)
        self.pole(start - way * 0.01, start + way * 0.02, radius * 0.82, "wood_cut", sides=7)
        self.pole(end - way * 0.02, end + way * 0.01, radius * 0.82, "wood_cut", sides=7)

    def log_pile(self, at, length=1.6, radius=0.13, base=3, along="X"):
        """A pyramid of logs lying on the ground, centred at `at`."""
        x, y, z = at
        for row in range(base):
            for index in range(base - row):
                offset = (index - (base - row - 1) / 2.0) * radius * 2.02
                height = z + radius + row * radius * 1.75
                jitter = self.rng.uniform(-0.06, 0.06)
                if along == "X":
                    self.log((x - length / 2.0 + jitter, y + offset, height),
                             (x + length / 2.0 + jitter, y + offset, height), radius)
                else:
                    self.log((x + offset, y - length / 2.0 + jitter, height),
                             (x + offset, y + length / 2.0 + jitter, height), radius)

    def sandbag(self, at, turn=0.0, size=(0.5, 0.27, 0.15), material=None):
        x, y, z = at
        length, width, height = size
        angle = math.radians(turn)
        cos, sin = math.cos(angle), math.sin(angle)
        points = []
        for level, shrink in ((0.0, 0.07), (height * 0.5, 0.0), (height, 0.07)):
            for sx in (-1.0, 1.0):
                for sy in (-1.0, 1.0):
                    px, py = sx * (length / 2.0 - shrink), sy * (width / 2.0 - shrink)
                    points.append((x + px * cos - py * sin, y + px * sin + py * cos, z + level))
        self.hull(points, material or self.rng.choice(["sandbag", "sandbag", "sandbag_dark"]))

    def sandbags(self, start, end, rows=2, z=0.0, size=(0.5, 0.27, 0.15)):
        """A low wall of sandbags between two points, the rows laid like bricks."""
        start, end = Vector((start[0], start[1], 0.0)), Vector((end[0], end[1], 0.0))
        length = (end - start).length
        along = (end - start) / length
        turn = math.degrees(math.atan2(along.y, along.x))
        count = max(1, round(length / (size[0] - 0.02)))
        pitch = length / count
        for row in range(rows):
            bags = count if row % 2 == 0 else count - 1
            shift = pitch / 2.0 if row % 2 == 0 else pitch
            for index in range(bags):
                spot = start + along * (shift + index * pitch)
                self.sandbag((spot.x, spot.y, z + row * (size[2] - 0.01)), turn, (pitch + 0.02, size[1], size[2]))

    def rock(self, at, size=0.25, material="stone", flat=0.6):
        """A rough stone standing on `at`, about `size` across."""
        x, y, z = at
        half = size / 2.0
        points = []
        for sx in (-1.0, 1.0):
            for sy in (-1.0, 1.0):
                for level in (0.0, 1.0):
                    pull = 0.75 if level else 1.0
                    points.append((x + sx * half * pull * self.rng.uniform(0.7, 1.1),
                                   y + sy * half * pull * self.rng.uniform(0.7, 1.1),
                                   z + level * size * flat * self.rng.uniform(0.8, 1.1)))
        return self.hull(points, material)

    def bucket(self, at, material="sheet_dark", radius=0.13, height=0.26):
        x, y, z = at
        self.cyl(radius * 0.8, height, (x, y, z + height / 2.0), material, sides=8, top=radius)
        self.cyl(radius * 0.85, 0.02, (x, y, z + height - 0.03), "water", sides=8)

    def fire(self, at, radius=0.45, stones=8, flame=True):
        """A ring of stones with crossed logs. The flame is added too unless the caller makes it a node."""
        x, y, z = at
        for index in range(stones):
            angle = math.tau * index / stones
            self.rock((x + math.cos(angle) * radius, y + math.sin(angle) * radius, z), self.rng.uniform(0.2, 0.28),
                      self.rng.choice(["stone", "stone_dark"]))
        self.cyl(radius * 0.8, 0.03, (x, y, z + 0.015), "dark", sides=8)
        for index in range(3):
            angle = math.tau * index / 3.0 + 0.4
            dx, dy = math.cos(angle) * radius * 0.7, math.sin(angle) * radius * 0.7
            self.log((x + dx, y + dy, z + 0.07), (x - dx * 0.5, y - dy * 0.5, z + 0.2), radius * 0.13)
        if flame:
            self.flame((x, y, z + 0.08), radius)

    def flame(self, at, radius=0.45):
        x, y, z = at
        self.cyl(radius * 0.42, radius * 1.5, (x, y, z + radius * 0.75), "flame", sides=6, top=0.0)
        self.cyl(radius * 0.26, radius * 0.9, (x + radius * 0.3, y + radius * 0.1, z + radius * 0.45), "ember",
                 sides=5, top=0.0)
        self.cyl(radius * 0.24, radius * 0.8, (x - radius * 0.25, y - radius * 0.2, z + radius * 0.4), "ember",
                 sides=5, top=0.0)

    def ladder(self, bottom, top, width=0.45, material="wood", thick=0.05, rung=0.3):
        """A ladder between two points; it is as wide as `width` across the way it leans."""
        bottom, top = Vector(bottom), Vector(top)
        way = top - bottom
        flat = Vector((way.x, way.y, 0.0))
        side = Vector((1.0, 0.0, 0.0)) if flat.length < 0.001 else Vector((-flat.y, flat.x, 0.0)).normalized()
        if flat.length < 0.001 and getattr(self, "ladder_side", None) is not None:
            side = Vector(self.ladder_side)
        half = side * (width / 2.0)
        self.beam(bottom - half, top - half, thick, material)
        self.beam(bottom + half, top + half, thick, material)
        count = max(2, int(way.length / rung))
        for index in range(1, count):
            spot = bottom + way * (index / count)
            self.beam(spot - half, spot + half, thick * 0.7, material)

    def fence(self, start, end, height=0.9, material="wood", posts=None, rails=2, thick=0.07):
        start, end = Vector((start[0], start[1], 0.0)), Vector((end[0], end[1], 0.0))
        length = (end - start).length
        count = posts or max(2, round(length / 1.2) + 1)
        for index in range(count):
            spot = start + (end - start) * (index / (count - 1))
            lean = self.rng.uniform(-3.0, 3.0)
            self.box((thick, thick, height), (spot.x, spot.y, height / 2.0), material, rot=(lean, lean, 0.0))
        for index in range(rails):
            level = height * (0.85 - 0.55 * index / max(rails - 1, 1))
            self.beam((start.x, start.y, level), (end.x, end.y, level), thick * 0.6, material, width=thick * 0.9)

    def table(self, at, size=(1.2, 0.6), height=0.8, top="wood_light", legs="wood_dark", thick=0.06):
        x, y, z = at
        w, d = size
        self.box((w, d, thick), (x, y, z + height - thick / 2.0), top)
        for sx in (-1.0, 1.0):
            for sy in (-1.0, 1.0):
                self.box((0.07, 0.07, height - thick), (x + sx * (w / 2.0 - 0.07), y + sy * (d / 2.0 - 0.07),
                                                         z + (height - thick) / 2.0), legs)

    def window(self, at, width=0.6, height=0.5, face="F", frame="wood_dark", pane="dark", bars=0):
        """A window laid onto a wall: `at` is its centre on the wall surface, `face` the side it looks to."""
        x, y, z = at
        out = {"F": (0.0, -1.0), "B": (0.0, 1.0), "L": (-1.0, 0.0), "R": (1.0, 0.0)}[face]
        across = (1.0, 0.0) if face in "FB" else (0.0, 1.0)

        def part(offset, up, w, h, depth, material):
            cx = x + across[0] * offset + out[0] * depth / 2.0
            cy = y + across[1] * offset + out[1] * depth / 2.0
            size = (w, depth, h) if face in "FB" else (depth, w, h)
            self.box(size, (cx, cy, z + up), material)

        part(0.0, 0.0, width, height, 0.03, pane)
        part(0.0, height / 2.0 + 0.03, width + 0.12, 0.06, 0.06, frame)
        part(0.0, -height / 2.0 - 0.03, width + 0.16, 0.06, 0.08, frame)
        part(-width / 2.0 - 0.03, 0.0, 0.06, height, 0.06, frame)
        part(width / 2.0 + 0.03, 0.0, 0.06, height, 0.06, frame)
        for index in range(bars):
            part((index + 1) * width / (bars + 1) - width / 2.0, 0.0, 0.03, height, 0.05, "iron")

    def cross(self, at, size=0.4, face="F", material="red"):
        """A red cross laid onto a wall surface."""
        x, y, z = at
        arm = size / 3.0
        if face in "FB":
            self.box((size, 0.03, arm), (x, y, z), material)
            self.box((arm, 0.03, size), (x, y, z), material)
        else:
            self.box((0.03, size, arm), (x, y, z), material)
            self.box((0.03, arm, size), (x, y, z), material)

    def door_leaf(self, hinge, width, height, angle, material="wood", thick=0.05, trim="wood_dark"):
        """A door that stands open: `hinge` is the foot of its hinge edge, `angle` 0 closes it along +X."""
        turn = math.radians(angle)
        along = Vector((math.cos(turn), math.sin(turn), 0.0))
        mid = Vector(hinge) + along * (width / 2.0)
        self.box((width, thick, height), (mid.x, mid.y, hinge[2] + height / 2.0), material, rot=(0.0, 0.0, angle))
        for part in (0.2, 0.8):
            self.box((width + 0.01, thick + 0.03, 0.08), (mid.x, mid.y, hinge[2] + height * part), trim,
                     rot=(0.0, 0.0, angle))

    def tire(self, at, radius=0.32, width=0.2, axis="Z"):
        self.cyl(radius, width, at, "rubber", axis=axis, sides=10)
        self.cyl(radius * 0.5, width + 0.02, at, "iron", axis=axis, sides=8)

    def stones(self, x0, x1, y0, y1, height, material="stone"):
        """A footing: a low block under a building."""
        self.block((x0, y0, 0.0), (x1, y1, height), material)

    # ---- finishing --------------------------------------------------------------------------------------

    def bounds(self):
        low = Vector((1e9, 1e9, 1e9))
        high = Vector((-1e9, -1e9, -1e9))
        bpy.context.view_layer.update()
        for obj in self.col.objects:
            if obj.type != "MESH":
                continue
            for corner in obj.bound_box:
                spot = obj.matrix_world @ Vector(corner)
                low = Vector(map(min, low, spot))
                high = Vector(map(max, high, spot))
        return low, high

    def _outside(self):
        """Describes the loose parts that leave the footprint, to find them when the check fails."""
        found = []
        bpy.context.view_layer.update()
        for obj in self._bucket:
            spots = [obj.matrix_world @ Vector(corner) for corner in obj.bound_box]
            reach_x = max(abs(spot.x) for spot in spots)
            reach_y = max(abs(spot.y) for spot in spots)
            if reach_x > self.limits[0] + 0.011 or reach_y > self.limits[1] + 0.011:
                at = obj.matrix_world.translation
                found.append(f"part at ({at.x:.2f},{at.y:.2f},{at.z:.2f}) reaches x {reach_x:.2f} y {reach_y:.2f}")
        return found[:4]

    def finish(self):
        """Joins the loose parts into the main mesh, exports the file and returns a one-line report."""
        outside = self._outside()
        self._join(self.name, (0.0, 0.0, 0.0), self._bucket)
        self._bucket = []
        low, high = self.bounds()
        problems = []
        slack = 0.011
        if max(-low.x, high.x) > self.limits[0] + slack or max(-low.y, high.y) > self.limits[1] + slack:
            problems.append("outside footprint")
        if low.z < -0.06:
            problems.append("below ground")
        if self.max_height is not None and high.z > self.max_height + slack:
            problems.append("too high")
        triangles = sum(len(polygon.vertices) - 2 for obj in self.col.objects if obj.type == "MESH"
                        for polygon in obj.data.polygons)
        # Object names are unique in the whole Blender file. When another script has left a `door` behind,
        # ours is `door.001` here, so the names are put right in the written file.
        nodes = {obj.name: name for obj, name in self.named if obj.name != name}
        meshes = {obj.data.name: name for obj, name in self.named if obj.type == "MESH" and obj.data.name != name}
        kz.export(self.col, f"{FOLDER}/{self.name}", self.root)
        written = rename_in_glb(f"{kz.REPO}/{kz.GAME_MODELS}/{FOLDER}/{self.name}.glb", nodes, meshes)
        expected = sorted(name for _, name in self.named)
        if sorted(written) != expected:
            problems.append(f"nodes in the file are {sorted(written)}")
        # The model stays for the preview, so its named nodes give their names back for the next model.
        for obj, name in self.named:
            obj.name = f"{self.name}__{name}"
        extra = [name for name in expected if name not in (self.name, self.name + "_root")]
        report = (f"x {low.x:.2f}..{high.x:.2f} y {low.y:.2f}..{high.y:.2f} z {low.z:.2f}..{high.z:.2f} "
                  f"tris {triangles} nodes {extra}")
        if problems:
            report = "PROBLEM " + ", ".join(problems + outside) + " | " + report
        return report

    def discard(self):
        """Removes the model from Blender again, with the meshes it made."""
        if bpy.data.collections.get(self.col.name) is not None:
            kz.discard(self.col)
        for name in self.mesh_names:
            mesh = bpy.data.meshes.get(name)
            if mesh is not None and mesh.users == 0:
                bpy.data.meshes.remove(mesh)
        self.mesh_names = []


def rename_in_glb(path, nodes, meshes):
    """Renames nodes and meshes in a written .glb file and returns the node names it then holds."""
    with open(path, "rb") as handle:
        data = handle.read()
    magic, version, _ = struct.unpack_from("<4sII", data, 0)
    length, kind = struct.unpack_from("<I4s", data, 12)
    document = json.loads(data[20:20 + length].decode("utf-8"))
    rest = data[20 + length:]
    changed = False
    for group, names in (("nodes", nodes), ("meshes", meshes)):
        for item in document.get(group, []):
            if item.get("name") in names:
                item["name"] = names[item["name"]]
                changed = True
    if changed:
        body = json.dumps(document, separators=(",", ":")).encode("utf-8")
        body += b" " * (-len(body) % 4)
        head = struct.pack("<4sII", magic, version, 20 + len(body) + len(rest))
        with open(path, "wb") as handle:
            handle.write(head + struct.pack("<I4s", len(body), kind) + body + rest)
    return [item.get("name", "") for item in document.get("nodes", [])]


def build_sheet(result, sheet, entries, spacing=None, views=(25.0,), elevation=24.0, zoom=1.3, size=(1600, 640),
                preview=True):
    """Builds and exports each (name, footprint, function, options) entry, then renders them side by side.

    The picture goes to PREVIEW_DIR/<sheet>.png, and one more per extra view angle. Everything made here is
    removed again before returning, also when a function fails.
    """
    models = []
    board = None
    try:
        for entry in entries:
            name, footprint, make = entry[0], entry[1], entry[2]
            options = entry[3] if len(entry) > 3 else {}
            model = Model(name, footprint, **options)
            models.append(model)
            make(model)
            result[name] = model.finish()
        if preview:
            board = kz.collection("KZ_bld_sheet_" + sheet)
            gap = spacing or max(model.footprint for model in models) + 1.0
            for index, model in enumerate(models):
                model.root.location.x = (index - (len(models) - 1) / 2.0) * gap
                board.children.link(model.col)
            for number, angle in enumerate(views):
                kz.preview(board, sheet if number == 0 else f"{sheet}_{number}", distance_factor=zoom,
                           elevation=elevation, azimuth=angle, size=size)
    finally:
        if board is not None:
            for child in list(board.children):
                board.children.unlink(child)
            kz.discard(board)
        for model in models:
            model.discard()
