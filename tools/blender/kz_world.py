"""Helpers the world model scripts share: nature, ruins, containers and items.

Built on kz.py. A Model collects the parts of one file, joins them, exports the file, renders previews and
removes what it made, so that nothing of it stays in the open Blender.
"""

import math
import random

import bmesh
import bpy
from mathutils import Euler, Matrix, Vector

import kz

# Colour name: sRGB hex, then optionally roughness and metallic.
COLORS = {
    "bark": ("4a3a2b",), "bark_warm": ("93582f",), "bark_birch": ("d6d3c8",), "birch_mark": ("2c2b29",),
    "wood_cut": ("d9bb8c",), "wood_cut_dark": ("b28a57",),
    "needle_dark": ("2c4631",), "needle": ("38573a",), "needle_light": ("486a41",),
    "leaf": ("7b9443",), "leaf_light": ("94a653",), "bush": ("4f6b3a",), "bush_dark": ("3c552f",),
    "rock": ("7d7c77",), "rock_dark": ("62615d",), "moss": ("5c6a45",),
    "concrete": ("8e8c86",), "concrete_dark": ("6d6b66",), "asphalt": ("3e3e40",),
    "plaster": ("b9ad8c",), "plaster_white": ("c6c3b8",), "plaster_grey": ("9c9a90",), "brick": ("8a5546",),
    "plank": ("7a6248",), "wood_dark": ("54412f",), "wood_old": ("857a6a",), "log_wall": ("6b5138",),
    "roof_red": ("7a4a3c",), "roof_metal": ("5f6a70",), "roof_dark": ("45423f",),
    "metal": ("6b6e70", 0.6, 0.3), "metal_dark": ("3c3f41", 0.6, 0.3), "metal_light": ("9c9e9d", 0.5, 0.3),
    "rust": ("8a4b2a",), "rust_dark": ("5e3520",),
    "paint_blue": ("5c7482",), "paint_red": ("8f4a3f",), "paint_green": ("4d5a3a",), "paint_yellow": ("b89a45",),
    "paint_white": ("c8c5bc",), "paint_teal": ("4f7f7a",), "paint_cream": ("cbbf9e",), "paint_orange": ("b8652f",),
    "glass": ("222a2e", 0.3), "dark": ("1c1c1d",), "rubber": ("242424",), "soot": ("2a2826",),
    "sandbag": ("9a8a66",), "sandbag_dark": ("847551",),
    "canvas": ("5d6146",), "canvas_tan": ("8d7c58",), "canvas_dark": ("3f4233",), "canvas_grey": ("6c6e6b",),
    "cardboard": ("a5825a",), "cardboard_dark": ("86673f",), "paper": ("d5cfbd",),
    "brass": ("b08d3c", 0.45, 0.4), "copper": ("a8623a", 0.45, 0.4), "lead": ("68686a", 0.5, 0.3),
    "cloth_white": ("d9d5c8",), "cloth_blue": ("56687a",), "cloth_red": ("8a4038",),
    "med_mark": ("2f8f83",), "med_case": ("c0672f",), "med_white": ("dcdad2",),
    "plastic_blue": ("8fb4c9", 0.4), "plastic_white": ("d8d8d2", 0.5), "plastic_black": ("2a2a2b", 0.5),
    "plastic_orange": ("c2702a", 0.5), "cap_blue": ("3f6a94", 0.5),
    "tin": ("a0a3a3", 0.45, 0.35), "label": ("a84f3a",), "foil": ("7b7355", 0.6),
    "veg_green": ("5f8a3a",), "veg_orange": ("c2702a",), "veg_red": ("a33b2e",), "potato": ("9a7a4f",),
    "rope": ("b39b6b",), "powder": ("2b2b2c",), "jar": ("9fb3ad", 0.3), "leather": ("6a4a30",),
    "strap": ("33352c",),
}


def _linear(channel):
    value = channel / 255.0
    return value / 12.92 if value <= 0.04045 else ((value + 0.055) / 1.055) ** 2.4


def mat(name):
    """Returns the flat-colour material of a COLORS entry, named `wld_<name>`."""
    entry = COLORS[name]
    code = entry[0]
    color = tuple(_linear(int(code[index:index + 2], 16)) for index in (0, 2, 4))
    roughness = entry[1] if len(entry) > 1 else 0.9
    metallic = entry[2] if len(entry) > 2 else 0.0
    return kz.material("wld_" + name, color, roughness=roughness, metallic=metallic)


class Model:
    """The parts of one model file. Parts are joined by close() or finish()."""

    def __init__(self, name, folder):
        self.name, self.folder = name, folder
        self.col = kz.collection("KZ_wld_" + name)
        self.root = kz.empty(self.col, name + "_root")
        self.parts = []
        self.meshes = []

    # --- primitives -------------------------------------------------------------------------------------

    def _add(self, obj):
        obj.parent = self.root
        self.parts.append(obj)
        self.meshes.append(obj.data)
        return obj

    def box(self, size, at, color, rot=(0.0, 0.0, 0.0)):
        return self._add(kz.box(self.col, "wld_part", size, at, mat(color), rotation=rot))

    def cyl(self, radius, length, at, color, axis="Z", sides=8, top=None, rot=None):
        return self._add(kz.cylinder(self.col, "wld_part", radius, length, at, mat(color), axis=axis, sides=sides,
                                     top_radius=top, rotation=rot))

    def prism(self, width, depth, height, at, color, rot=(0.0, 0.0, 0.0)):
        return self._add(kz.prism(self.col, "wld_part", width, depth, height, at, mat(color), rotation=rot))

    def mesh(self, points, faces, color, at=(0.0, 0.0, 0.0), rot=(0.0, 0.0, 0.0), closed=True):
        """Adds a mesh from points and faces. A closed mesh gets its faces turned outward."""
        data = bpy.data.meshes.new("wld_part")
        data.from_pydata([tuple(point) for point in points], [], [tuple(face) for face in faces])
        data.update()
        if closed:
            bm = bmesh.new()
            bm.from_mesh(data)
            bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
            bm.to_mesh(data)
            bm.free()
        data.materials.append(mat(color))
        obj = bpy.data.objects.new("wld_part", data)
        self.col.objects.link(obj)
        obj.location = at
        obj.rotation_euler = [math.radians(angle) for angle in rot]
        return self._add(obj)

    def blob(self, radius, at, color, scale=(1.0, 1.0, 1.0), detail=1, jitter=0.0, seed=0, floor=None,
             rot=(0.0, 0.0, 0.0)):
        """Adds a low-poly ball, optionally lumpy (jitter) and cut flat below `floor` (local height)."""
        data = bpy.data.meshes.new("wld_part")
        bm = bmesh.new()
        bmesh.ops.create_icosphere(bm, subdivisions=detail, radius=radius)
        rng = random.Random(seed)
        for vert in bm.verts:
            if jitter:
                vert.co *= 1.0 + rng.uniform(-jitter, jitter)
            vert.co = Vector((vert.co.x * scale[0], vert.co.y * scale[1], vert.co.z * scale[2]))
            if floor is not None and vert.co.z < floor:
                vert.co.z = floor
        bm.to_mesh(data)
        bm.free()
        data.materials.append(mat(color))
        obj = bpy.data.objects.new("wld_part", data)
        self.col.objects.link(obj)
        obj.location = at
        obj.rotation_euler = [math.radians(angle) for angle in rot]
        return self._add(obj)

    def lathe(self, profile, color, sides=8, at=(0.0, 0.0, 0.0), rot=(0.0, 0.0, 0.0), turn=0.0):
        """Spins a profile around Z: entries are (radius, height) or (radius, height, shift_x, shift_y)."""
        points, faces = [], []
        for entry in profile:
            radius, height = entry[0], entry[1]
            shift_x = entry[2] if len(entry) > 2 else 0.0
            shift_y = entry[3] if len(entry) > 3 else 0.0
            for index in range(sides):
                angle = math.radians(turn) + 2.0 * math.pi * index / sides
                points.append((shift_x + radius * math.cos(angle), shift_y + radius * math.sin(angle), height))
        for ring in range(len(profile) - 1):
            for index in range(sides):
                low, low_next = ring * sides + index, ring * sides + (index + 1) % sides
                faces.append((low, low_next, low_next + sides, low + sides))
        faces.append(tuple(reversed(range(sides))))
        last = (len(profile) - 1) * sides
        faces.append(tuple(range(last, last + sides)))
        return self.mesh(points, faces, color, at, rot)

    def loft(self, rings, color, at=(0.0, 0.0, 0.0), rot=(0.0, 0.0, 0.0)):
        """Skins a row of rings, each a list of the same number of points, and caps both ends."""
        count = len(rings[0])
        points = [point for ring in rings for point in ring]
        faces = [tuple(range(count)), tuple(reversed(range((len(rings) - 1) * count, len(rings) * count)))]
        for ring in range(len(rings) - 1):
            for index in range(count):
                low, low_next = ring * count + index, ring * count + (index + 1) % count
                faces.append((low, low + count, low_next + count, low_next))
        return self.mesh(points, faces, color, at, rot)

    def extrude(self, profile, width, color, at=(0.0, 0.0, 0.0), rot=(0.0, 0.0, 0.0)):
        """Extrudes a side profile of (y, z) points along X, centred on `at`."""
        half = width / 2.0
        return self.loft([[(half, y, z) for y, z in profile], [(-half, y, z) for y, z in profile]], color, at, rot)

    def hexa(self, low, high, z_low, z_high, color, at=(0.0, 0.0, 0.0), rot=(0.0, 0.0, 0.0)):
        """Adds a tapered block: `low` and `high` are (x0, y0, x1, y1) rectangles at two heights."""
        points = hexa_points(low, high, z_low, z_high)
        faces = [(3, 2, 1, 0), (4, 5, 6, 7), (0, 1, 5, 4), (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7)]
        return self.mesh(points, faces, color, at, rot)

    def panel(self, corners, color, shrink=0.85, lift=0.012, away_from=(0.0, 0.0, 0.0)):
        """Adds a flat patch over a face: its corners pulled toward the middle and lifted off the surface."""
        corners = [Vector(corner) for corner in corners]
        middle = sum(corners, Vector()) / len(corners)
        normal = (corners[1] - corners[0]).cross(corners[-1] - corners[0]).normalized()
        if normal.dot(middle - Vector(away_from)) < 0.0:
            corners.reverse()
            normal = -normal
        front = [middle + (corner - middle) * shrink + normal * lift for corner in corners]
        back = [point - normal * (lift + 0.01) for point in front]
        count = len(front)
        faces = [tuple(range(count)), tuple(reversed(range(count, 2 * count)))]
        for index in range(count):
            following = (index + 1) % count
            faces.append((index, count + index, count + following, following))
        return self.mesh(front + back, faces, color)

    def wall(self, start, end, height, color, thickness=0.2, base=0.0, openings=()):
        """Adds a wall between two (x, y) points, with openings (from, to, bottom, top) measured along it."""
        length = math.hypot(end[0] - start[0], end[1] - start[1])
        unit = ((end[0] - start[0]) / length, (end[1] - start[1]) / length)
        angle = math.degrees(math.atan2(unit[1], unit[0]))

        def piece(along_low, along_high, z_low, z_high):
            if along_high - along_low < 1e-4 or z_high - z_low < 1e-4:
                return
            middle = (along_low + along_high) / 2.0
            self.box((along_high - along_low, thickness, z_high - z_low),
                     (start[0] + unit[0] * middle, start[1] + unit[1] * middle, base + (z_low + z_high) / 2.0),
                     color, rot=(0.0, 0.0, angle))

        cursor = 0.0
        for along_low, along_high, z_low, z_high in sorted(openings):
            piece(cursor, along_low, 0.0, height)
            piece(along_low, along_high, 0.0, min(z_low, height))
            piece(along_low, along_high, z_high, height)
            cursor = along_high
        piece(cursor, length, 0.0, height)

    def walls(self, specs, height, color, thickness=0.2, band=None, band_height=0.45):
        """Adds walls from (start, end, openings) entries, with an optional thicker band of another colour low down.

        The band leaves the doorways free: the openings that start at the floor.
        """
        for start, end, openings in specs:
            self.wall(start, end, height, color, thickness, openings=openings)
            if band is not None:
                doors = [(low, high, 0.0, band_height) for low, high, bottom, _ in openings if bottom <= 0.0]
                lows = [(low, high, 0.0, band_height) for low, high, bottom, _ in openings
                        if 0.0 < bottom < band_height]
                self.wall(start, end, band_height, band, thickness + 0.06, openings=doors + lows)

    def gable_roof(self, span, length, wall_top, rise, color, ridge="X", overhang=0.3, thickness=0.12, along=None,
                   sides=(-1, 1)):
        """Adds the slabs of a pitched roof around the origin.

        `span` is wall to wall across the ridge and `length` along it. `along` limits a slab to a (from, to)
        part of the length, and `sides` picks the slab below (-1) or above (1) the ridge on the other axis.
        """
        half = span / 2.0
        angle = math.atan(rise / half)
        run = half + overhang + 0.04
        low, high = along if along is not None else (-length / 2.0 - overhang, length / 2.0 + overhang)
        for side in sides:
            across = side * (half + overhang - run / 2.0)
            height = wall_top + (half - abs(across)) * rise / half
            across += side * math.sin(angle) * thickness / 2.0
            height += math.cos(angle) * thickness / 2.0
            if ridge == "X":
                self.box((high - low, run / math.cos(angle), thickness), ((low + high) / 2.0, across, height),
                         color, rot=(-side * math.degrees(angle), 0.0, 0.0))
            else:
                self.box((run / math.cos(angle), high - low, thickness), (across, (low + high) / 2.0, height),
                         color, rot=(0.0, side * math.degrees(angle), 0.0))

    def move(self, parts, rot=(0.0, 0.0, 0.0), by=(0.0, 0.0, 0.0)):
        """Turns parts around the origin by XYZ angles in degrees, then shifts them: a hull lying on its side."""
        turn = Euler([math.radians(angle) for angle in rot]).to_matrix().to_4x4()
        matrix = Matrix.Translation(Vector(by)) @ turn
        for part in parts:
            part.matrix_basis = matrix @ part.matrix_basis

    # --- finishing --------------------------------------------------------------------------------------

    def close(self, name):
        """Joins the parts added so far into one object of that name, with its transform applied."""
        parts, self.parts = self.parts, []
        obj = kz.join(self.col, name, parts) if len(parts) > 1 else parts[0]
        obj.name = name
        bpy.context.view_layer.update()
        obj.data.transform(obj.matrix_local)
        obj.matrix_local = Matrix.Identity(4)
        obj.data.name = name
        return obj

    def snapshot(self, name, elevation=28.0, azimuth=35.0, distance=1.6, size=(720, 540)):
        """Renders what exists so far, for a look inside before the roof goes on."""
        kz.preview(self.col, name, distance_factor=distance, elevation=elevation, azimuth=azimuth, size=size)

    def finish(self, views=((28.0, 35.0),), distance=1.6, size=(720, 540)):
        """Joins what is left, exports, renders the views, removes the model and reports what was written."""
        if self.parts:
            self.close(self.name)
        names = sorted(obj.name for obj in self.col.objects)
        low, high = Vector((1e9, 1e9, 1e9)), Vector((-1e9, -1e9, -1e9))
        bpy.context.view_layer.update()
        triangles = 0
        for obj in self.col.objects:
            if obj.type != "MESH":
                continue
            triangles += sum(len(polygon.vertices) - 2 for polygon in obj.data.polygons)
            for vert in obj.data.vertices:
                point = obj.matrix_world @ vert.co
                low = Vector(map(min, low, point))
                high = Vector(map(max, high, point))
        kz.export(self.col, f"{self.folder}/{self.name}", self.root)
        for index, (elevation, azimuth) in enumerate(views):
            suffix = "" if index == 0 else f"_{index + 1}"
            kz.preview(self.col, self.name + suffix, distance_factor=distance, elevation=elevation,
                       azimuth=azimuth, size=size)
        self.meshes.extend(obj.data for obj in self.col.objects if obj.type == "MESH")
        kz.discard(self.col)
        for data in self.meshes:
            try:
                if data.users == 0:
                    bpy.data.meshes.remove(data)
            except ReferenceError:
                pass
        return {"nodes": names, "size": [round(high[axis] - low[axis], 2) for axis in range(3)],
                "low": [round(value, 2) for value in low], "tris": triangles}


def hexa_points(low, high, z_low, z_high):
    """The eight corners of a tapered block: four at z_low, four at z_high, each counter-clockwise from above."""
    return [(low[0], low[1], z_low), (low[2], low[1], z_low), (low[2], low[3], z_low), (low[0], low[3], z_low),
            (high[0], high[1], z_high), (high[2], high[1], z_high), (high[2], high[3], z_high),
            (high[0], high[3], z_high)]


def hexa_sides(low, high, z_low, z_high):
    """The corner lists of the faces of a tapered block: front (-Y), right (+X), back (+Y), left (-X), top."""
    p = hexa_points(low, high, z_low, z_high)
    return {"front": [p[0], p[1], p[5], p[4]], "right": [p[1], p[2], p[6], p[5]],
            "back": [p[2], p[3], p[7], p[6]], "left": [p[3], p[0], p[4], p[7]], "top": [p[4], p[5], p[6], p[7]]}


def split_quad(corners, share):
    """Cuts a quad (two low corners, then two high ones) in two at a share of its length."""
    a, b, c, d = [Vector(corner) for corner in corners]
    low, high = a.lerp(b, share), d.lerp(c, share)
    return [a, low, high, d], [low, b, c, high]


def chamfer_ring(y, half, low, high, chamfer, x=0.0):
    """The cross-section of a hull at `y`: a box of that half width from `low` to `high` with cut corners."""
    return [(x - half + chamfer, y, low), (x + half - chamfer, y, low), (x + half, y, low + chamfer),
            (x + half, y, high - chamfer), (x + half - chamfer, y, high), (x - half + chamfer, y, high),
            (x - half, y, high - chamfer), (x - half, y, low + chamfer)]


def sheet(names, out, columns=4):
    """Tiles preview pictures into PREVIEW_DIR/<out>.png, row by row from the top left."""
    import numpy

    tiles = []
    for name in names:
        image = bpy.data.images.load(f"{kz.PREVIEW_DIR}/{name}.png")
        width, height = image.size
        pixels = numpy.empty(width * height * 4, dtype=numpy.float32)
        image.pixels.foreach_get(pixels)
        tiles.append(pixels.reshape(height, width, 4))
        bpy.data.images.remove(image)
    height, width = tiles[0].shape[0], tiles[0].shape[1]
    rows = (len(tiles) + columns - 1) // columns
    canvas = numpy.ones((rows * height, columns * width, 4), dtype=numpy.float32)
    for index, tile in enumerate(tiles):
        row, column = index // columns, index % columns
        top = (rows - 1 - row) * height
        canvas[top:top + height, column * width:(column + 1) * width] = tile
    image = bpy.data.images.new("kz_world_sheet", columns * width, rows * height, alpha=True)
    image.pixels.foreach_set(canvas.ravel())
    image.filepath_raw = f"{kz.PREVIEW_DIR}/{out}.png"
    image.file_format = "PNG"
    image.save()
    bpy.data.images.remove(image)
