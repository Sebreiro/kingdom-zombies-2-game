"""Helpers the weapon model scripts share: a kit that builds a file part by part, and the parts every family uses.

A weapon points toward -Y. Its origin is where the web of the hand meets the top rear of the pistol grip, and the
right side of the weapon is -X. Each part is one mesh node below the root, so the game shows a build by showing nodes.
"""

import json
import math
import struct
from types import SimpleNamespace

import bmesh
import bpy

import kz

# A rail rises this far above the surface it lies on.
RAIL_H = 0.008


def materials():
    """The flat colours of the weapons. The names start with `wpn_`: material names are shared by the whole file."""
    m = kz.material
    return SimpleNamespace(
        steel=m("wpn_steel", (0.06, 0.068, 0.082), 0.5, 0.6),
        bare=m("wpn_steel_bare", (0.33, 0.34, 0.35), 0.45, 0.7),
        dark=m("wpn_dark", (0.012, 0.012, 0.014), 0.9),
        anod=m("wpn_anodized", (0.04, 0.042, 0.047), 0.6, 0.4),
        alu=m("wpn_aluminium", (0.22, 0.225, 0.23), 0.55, 0.6),
        black=m("wpn_polymer_black", (0.022, 0.022, 0.025), 0.8),
        tan=m("wpn_polymer_tan", (0.36, 0.25, 0.13), 0.8),
        plum=m("wpn_polymer_plum", (0.11, 0.035, 0.05), 0.7),
        bakelite=m("wpn_bakelite", (0.42, 0.12, 0.03), 0.5),
        wood=m("wpn_wood", (0.30, 0.115, 0.04), 0.8),
        wood_dark=m("wpn_wood_dark", (0.17, 0.065, 0.025), 0.8),
        wood_pale=m("wpn_wood_pale", (0.52, 0.36, 0.18), 0.85),
        lens=m("wpn_lens", (0.10, 0.28, 0.42), 0.1, 0.2),
        lens_red=m("wpn_lens_red", (0.5, 0.08, 0.05), 0.1, 0.2),
        lamp=m("wpn_lamp", (0.95, 0.9, 0.7), 0.3, 0.0, 0.6),
        laser=m("wpn_laser", (0.9, 0.05, 0.05), 0.3, 0.0, 1.5),
    )


def mirror(half):
    """Completes a cross-section of (x, z) points from its left half."""
    return list(half) + [(-x, z) for x, z in reversed(half)]


def scaled(points, factor, centre):
    """Shrinks a cross-section toward a height on the centre line."""
    return [(x * factor, centre + (z - centre) * factor) for x, z in points]


def _drop(collection):
    """Removes a collection of this module with its objects and their meshes."""
    if collection is None:
        return
    meshes = [obj.data for obj in collection.all_objects if obj.type == "MESH"]
    kz.discard(collection)
    for mesh in meshes:
        if mesh.users == 0:
            bpy.data.meshes.remove(mesh)


def _inside_out(mesh):
    """Whether a closed shape has its faces turned inward: the game does not draw the back of a face."""
    volume = 0.0
    for polygon in mesh.polygons:
        corners = [mesh.vertices[index].co for index in polygon.vertices]
        for index in range(1, len(corners) - 1):
            volume += corners[0].dot(corners[index].cross(corners[index + 1]))
    return volume < 0.0


def glb_nodes(path):
    """Reads a written .glb: the name of each node with its place in Blender axes, relative to its parent."""
    with open(path, "rb") as handle:
        data = handle.read()
    length = struct.unpack_from("<I", data, 12)[0]
    nodes = json.loads(data[20:20 + length])["nodes"]
    places = {}
    for node in nodes:
        x, y, z = node.get("translation", (0.0, 0.0, 0.0))
        places[node["name"]] = [round(x, 4), round(-z, 4), round(y, 4)]
    return places


class Kit:
    """Builds one weapon file. Primitives pile up until part() joins them into one named mesh node."""

    def __init__(self, file_name, root_name=None):
        name = f"KZ_wpn_{file_name}"
        _drop(bpy.data.collections.get(name))
        self.collection = kz.collection(name)
        self.root = kz.empty(self.collection, root_name) if root_name else None
        self.pending = []
        # Names Blender had to change because another object already had them.
        self.clashes = [] if self.root is None or self.root.name == root_name else [self.root.name]
        # Parts that hold a shape whose faces point inward.
        self.inside_out = []

    def _add(self, obj):
        obj.parent = self.root
        self.pending.append(obj)
        return obj

    def b(self, mat, w, y0, y1, z0, z1, x=0.0, rot=(0.0, 0.0, 0.0)):
        """A box `w` wide, centred on x, from y0 to y1 and from z0 to z1, turned about its centre by degrees."""
        size = (w, abs(y1 - y0), abs(z1 - z0))
        at = (x, (y0 + y1) / 2.0, (z0 + z1) / 2.0)
        return self._add(kz.box(self.collection, "wpn_tmp", size, at, mat, rot))

    def c(self, mat, r, y0, y1, z, x=0.0, sides=8, r1=None):
        """A cylinder along Y from y0, where its radius is r, to y1, where it is r1."""
        r1 = r if r1 is None else r1
        rear, front = (r, r1) if y0 > y1 else (r1, r)
        at = (x, (y0 + y1) / 2.0, z)
        return self._add(kz.cylinder(self.collection, "wpn_tmp", rear, abs(y1 - y0), at, mat, "Y", sides, front))

    def tube(self, mat, r, bore, y0, y1, z, x=0.0, sides=12):
        """An open pipe along Y from y0 to y1, `r` thick outside and `bore` inside."""
        turns = [2.0 * math.pi * i / sides for i in range(sides)]
        rings = [[(x + size * math.cos(a), y, z + size * math.sin(a)) for a in turns]
                 for size, y in ((r, y0), (r, y1), (bore, y1), (bore, y0))]
        faces = [(ring * sides + i, ring * sides + (i + 1) % sides, (ring + 1) % 4 * sides + (i + 1) % sides,
                  (ring + 1) % 4 * sides + i) for ring in range(4) for i in range(sides)]
        return self._add(self._mesh(sum(rings, []), faces, mat))

    def cx(self, mat, r, x0, x1, y, z, sides=8, r1=None):
        """A cylinder along X from x0, where its radius is r, to x1, where it is r1."""
        r1 = r if r1 is None else r1
        low, high = (r, r1) if x0 < x1 else (r1, r)
        at = ((x0 + x1) / 2.0, y, z)
        return self._add(kz.cylinder(self.collection, "wpn_tmp", low, abs(x1 - x0), at, mat, "X", sides, high))

    def cz(self, mat, r, z0, z1, x, y, sides=8, r1=None, rot=None):
        """A cylinder along Z from z0, where its radius is r, to z1, where it is r1; `rot` turns it instead."""
        r1 = r if r1 is None else r1
        low, high = (r, r1) if z0 < z1 else (r1, r)
        at = (x, y, (z0 + z1) / 2.0)
        return self._add(kz.cylinder(self.collection, "wpn_tmp", low, abs(z1 - z0), at, mat, "Z", sides, high,
                                     rotation=rot))

    def radial(self, mat, w, t, y0, y1, r, angle, z, x=0.0):
        """A bar along Y on a circle about the axis at (x, z): `r` out at `angle` degrees, 90 being the top."""
        turn = math.radians(angle)
        at_x, at_z = x + r * math.cos(turn), z + r * math.sin(turn)
        return self.b(mat, w, y0, y1, at_z - t / 2.0, at_z + t / 2.0, x=at_x, rot=(0.0, 90.0 - angle, 0.0))

    def side(self, mat, w, points, x=0.0):
        """A side view: a polygon of (y, z) points, made `w` thick and centred on x."""
        near = [(x - w / 2.0, y, z) for y, z in points]
        far = [(x + w / 2.0, y, z) for y, z in points]
        return self._add(self._solid(near, far, mat))

    def sect(self, mat, points, y0, y1, front=None):
        """A cross-section: a polygon of (x, z) points drawn from y0 to y1, where a taper ends in `front`."""
        rear = [(x, y0, z) for x, z in points]
        ahead = [(x, y1, z) for x, z in (front or points)]
        return self._add(self._solid(rear, ahead, mat))

    def _solid(self, ring_a, ring_b, mat):
        count = len(ring_a)
        faces = [tuple(range(count)), tuple(range(count, 2 * count))]
        faces += [(i, (i + 1) % count, count + (i + 1) % count, count + i) for i in range(count)]
        return self._mesh(ring_a + ring_b, faces, mat)

    def _mesh(self, points, faces, mat):
        mesh = bpy.data.meshes.new("wpn_tmp")
        mesh.from_pydata(points, [], faces)
        bm = bmesh.new()
        bm.from_mesh(mesh)
        # A cap may be concave, and a tapered wall is not flat: triangles keep both true.
        bmesh.ops.triangulate(bm, faces=bm.faces[:])
        bmesh.ops.recalc_face_normals(bm, faces=bm.faces[:])
        bm.to_mesh(mesh)
        bm.free()
        mesh.materials.append(mat)
        obj = bpy.data.objects.new("wpn_tmp", mesh)
        self.collection.objects.link(obj)
        return obj

    def arc(self, mat, w, y_front, depth, radius, a0, a1, zc=0.0, steps=5):
        """A bar that bends toward the muzzle as it hangs down, as a magazine does.

        `y_front` is its front face at height zc, `radius` the bend of its middle line, and a0 to a1 the angles in
        degrees it covers, counted downward from zc.
        """
        yc = y_front + depth / 2.0 - radius
        inner, outer = radius - depth / 2.0, radius + depth / 2.0
        angles = [math.radians(a0 + (a1 - a0) * i / steps) for i in range(steps + 1)]
        points = [(yc + inner * math.cos(a), zc - inner * math.sin(a)) for a in angles]
        points += [(yc + outer * math.cos(a), zc - outer * math.sin(a)) for a in reversed(angles)]
        return self.side(mat, w, points)

    def rail(self, mat, y0, y1, z, x=0.0, face="top", pitch=0.012):
        """A rail with cross slots. On top or below, `z` is the surface it lies on and `x` its centre line;
        on the left (+X) or right, `x` is the surface and `z` its centre line."""
        sign = -1.0 if face in ("bottom", "right") else 1.0
        flat = face in ("top", "bottom")
        surface = z if flat else x

        def slab(width, low, high, ya, yb):
            a, b = surface + sign * low, surface + sign * high
            if flat:
                self.b(mat, width, ya, yb, a, b, x=x)
            else:
                self.b(mat, abs(b - a), ya, yb, z - width / 2.0, z + width / 2.0, x=(a + b) / 2.0)

        slab(0.016, 0.0, 0.0045, y0, y1)
        count = max(1, round(abs(y1 - y0) / pitch))
        step, front = abs(y1 - y0) / count, min(y0, y1)
        for index in range(count):
            slab(0.021, 0.004, RAIL_H, front + step * (index + 0.2), front + step * (index + 0.8))

    def part(self, name, origin=(0.0, 0.0, 0.0)):
        """Joins the primitives made since the last part into one mesh node of that name, with its origin there."""
        anchor = bpy.data.objects.new(name, bpy.data.meshes.new(name))
        self.collection.objects.link(anchor)
        anchor.location = origin
        anchor.parent = self.root
        if anchor.name != name:
            self.clashes.append(anchor.name)
        spent = [obj.data for obj in self.pending]
        if any(_inside_out(mesh) for mesh in spent):
            self.inside_out.append(name)
        kz.join(self.collection, anchor.name, [anchor] + self.pending)
        for mesh in spent:
            if mesh.users == 0:
                bpy.data.meshes.remove(mesh)
        self.pending = []
        return anchor

    def point(self, name, parent, at):
        """Adds a named point the game reads, such as a muzzle, as a child of a part."""
        local = [a - b for a, b in zip(at, parent.location)]
        created = kz.empty(self.collection, name, local, parent)
        if created.name != name:
            self.clashes.append(created.name)
        return created

    def export(self, path):
        """Writes the file and reports what it holds: its nodes, their places, the size and the name clashes."""
        root = self.root or next(obj for obj in self.collection.objects if obj.type == "MESH")
        kz.export(self.collection, path, root)
        places = glb_nodes(f"{kz.REPO}/{kz.GAME_MODELS}/{path}.glb")
        meshes = [obj for obj in self.collection.objects if obj.type == "MESH"]
        triangles = sum(len(polygon.vertices) - 2 for obj in meshes for polygon in obj.data.polygons)
        return {
            "file": f"{path}.glb",
            "nodes": sorted(places),
            "moved": {name: place for name, place in places.items() if any(place)},
            "triangles": triangles,
            "clashes": self.clashes,
            "inside_out": self.inside_out,
        }

    def _fitted(self, shown):
        """Moves the muzzle device of a build to the muzzle of its barrel, as the game does; returns the way back."""
        objects = self.collection.objects
        missing = sorted(set(shown) - {obj.name for obj in objects})
        if missing:
            raise ValueError(f"no such part: {missing}")
        muzzles = [objects[f"{part}_muzzle"] for part in shown if f"{part}_muzzle" in objects]
        back = {}
        for part in shown:
            if part.startswith("muzzle_") and muzzles:
                back[part] = tuple(objects[part].location)
                objects[part].location = [a + b for a, b in zip(muzzles[0].parent.location, muzzles[0].location)]
        bpy.context.view_layer.update()
        return back

    def _restore(self, back):
        for part, place in back.items():
            self.collection.objects[part].location = place
        bpy.context.view_layer.update()

    def extent(self, shown, axis=1):
        """The length of a build, the named parts together, in metres: along Y, or along another axis."""
        back = self._fitted(shown)
        along = [(obj.matrix_world @ vertex.co)[axis] for obj in self.collection.objects
                 if obj.type == "MESH" and obj.name in shown for vertex in obj.data.vertices]
        self._restore(back)
        return round(max(along) - min(along), 3)

    def preview(self, name, shown=None, **options):
        """Renders a build, the named parts alone, or every part, into the preview folder."""
        back = self._fitted(shown or ())
        view = bpy.data.collections.new("KZ_wpn_view")
        for obj in self.collection.objects:
            if obj.type == "MESH" and (shown is None or obj.name in shown):
                view.objects.link(obj)
        try:
            return kz.preview(view, name, **options)
        finally:
            bpy.data.collections.remove(view)
            self._restore(back)

    def discard(self):
        _drop(self.collection)


def reflex(k, m, name, y, z):
    """A small tube red dot, centred at y on a rail whose top is at z."""
    c = z + 0.03
    k.b(m.black, 0.026, y + 0.02, y - 0.02, z - 0.004, z + 0.0155)
    k.tube(m.black, 0.0165, 0.0142, y + 0.032, y - 0.032, c)
    k.c(m.lens, 0.0143, y + 0.030, y + 0.029, c, sides=12)
    k.c(m.lens_red, 0.0143, y - 0.029, y - 0.030, c, sides=12)
    k.cz(m.black, 0.007, c + 0.014, c + 0.022, 0.0, y - 0.005)
    k.cx(m.black, 0.008, -0.026, -0.014, y - 0.005, c)
    return k.part(name)


def holo(k, m, name, y, z):
    """A boxy holographic sight: a low housing with a window in a hood."""
    k.b(m.black, 0.03, y + 0.045, y - 0.045, z - 0.004, z + 0.018)
    k.b(m.black, 0.03, y + 0.045, y + 0.012, z + 0.018, z + 0.03)
    for x in (-0.0165, 0.0165):
        k.b(m.black, 0.003, y + 0.012, y - 0.04, z + 0.018, z + 0.056, x=x)
    k.b(m.black, 0.036, y + 0.012, y - 0.04, z + 0.054, z + 0.058)
    k.b(m.lens, 0.03, y - 0.016, y - 0.018, z + 0.018, z + 0.054)
    return k.part(name)


def prism_scope(k, m, name, y, z):
    """A compact fixed 4x scope on its own base."""
    c = z + 0.037
    k.b(m.black, 0.026, y + 0.04, y - 0.04, z - 0.004, z + 0.024)
    k.c(m.black, 0.015, y + 0.07, y + 0.01, c, sides=10)
    k.c(m.black, 0.015, y + 0.01, y - 0.04, c, sides=10, r1=0.02)
    k.c(m.black, 0.02, y - 0.04, y - 0.075, c, sides=10)
    k.c(m.lens, 0.012, y + 0.0706, y + 0.069, c, sides=10)
    k.c(m.lens_red, 0.017, y - 0.074, y - 0.0756, c, sides=10)
    k.b(m.black, 0.012, y + 0.012, y - 0.012, c + 0.012, c + 0.023)
    return k.part(name)


def lpvo(k, m, name, y, z):
    """A long variable scope in a mount with two rings."""
    c = z + 0.04
    k.c(m.black, 0.015, y + 0.07, y - 0.075, c, sides=10)
    k.c(m.black, 0.021, y + 0.14, y + 0.085, c, sides=10)
    k.c(m.black, 0.021, y + 0.085, y + 0.07, c, sides=10, r1=0.015)
    k.c(m.black, 0.015, y - 0.075, y - 0.095, c, sides=10, r1=0.022)
    k.c(m.black, 0.022, y - 0.095, y - 0.13, c, sides=10)
    k.c(m.lens, 0.018, y + 0.1406, y + 0.139, c, sides=10)
    k.c(m.lens_red, 0.019, y - 0.129, y - 0.1306, c, sides=10)
    k.b(m.black, 0.03, y + 0.012, y - 0.012, c - 0.015, c + 0.015)
    k.cz(m.black, 0.011, c + 0.014, c + 0.03, 0.0, y)
    k.cx(m.black, 0.011, -0.032, -0.014, y, c)
    k.b(m.black, 0.026, y + 0.058, y - 0.058, z - 0.004, z + 0.012)
    for ring in (y + 0.044, y - 0.044):
        k.b(m.black, 0.038, ring + 0.008, ring - 0.008, z + 0.01, c + 0.019)
    return k.part(name)


def foregrip_vertical(k, m, name, y, z):
    """A vertical grip under a handguard whose underside is at z."""
    k.b(m.black, 0.028, y + 0.018, y - 0.018, z - 0.012, z + 0.001)
    k.cz(m.black, 0.0135, z - 0.012, z - 0.09, 0.0, y, r1=0.015)
    k.cz(m.black, 0.0165, z - 0.09, z - 0.098, 0.0, y)
    return k.part(name)


def foregrip_angled(k, m, name, y, z):
    """A low angled grip: a wedge whose face slopes down toward the shooter."""
    k.side(m.black, 0.03, [(y + 0.04, z + 0.001), (y - 0.05, z + 0.001), (y - 0.05, z - 0.012), (y - 0.03, z - 0.016),
                           (y + 0.018, z - 0.046), (y + 0.036, z - 0.046), (y + 0.04, z - 0.03)])
    return k.part(name)


def light(k, m, name, y, z, x0, side=-1.0):
    """A flashlight beside a handguard whose surface is x0 from the centre line; -1 is the right side."""
    x = side * (x0 + 0.02)
    k.b(m.black, 0.016, y + 0.016, y - 0.016, z - 0.009, z + 0.009, x=side * (x0 + 0.004))
    k.c(m.black, 0.0115, y + 0.045, y - 0.025, z, x=x)
    k.c(m.black, 0.0115, y - 0.025, y - 0.035, z, x=x, r1=0.015)
    k.c(m.black, 0.015, y - 0.035, y - 0.055, z, x=x)
    k.c(m.lamp, 0.0125, y - 0.0545, y - 0.0558, z, x=x)
    k.c(m.black, 0.008, y + 0.053, y + 0.045, z, x=x)
    return k.part(name)


def laser(k, m, name, y, z, x0, side=1.0):
    """A boxy aiming laser beside a handguard whose surface is x0 from the centre line; 1 is the left side."""
    x = side * (x0 + 0.014)
    k.b(m.black, 0.01, y + 0.02, y - 0.02, z - 0.008, z + 0.008, x=side * (x0 + 0.001))
    k.b(m.tan, 0.022, y + 0.035, y - 0.035, z - 0.015, z + 0.015, x=x)
    k.c(m.laser, 0.004, y - 0.0345, y - 0.036, z + 0.006, x=x - 0.004)
    k.c(m.dark, 0.005, y - 0.0345, y - 0.036, z - 0.005, x=x + 0.004)
    k.cz(m.black, 0.004, z + 0.015, z + 0.019, x, y + 0.015, sides=6)
    return k.part(name)


def suppressor(k, m, name, at, radius=0.019, length=0.17):
    """A suppressor with its rear face at `at`, which becomes the origin of its node."""
    x, y, z = at
    k.c(m.steel, radius * 0.7, y, y - 0.02, z, x=x)
    k.c(m.black, radius, y - 0.012, y - length + 0.006, z, x=x, sides=10)
    k.c(m.black, radius, y - length + 0.006, y - length, z, x=x, sides=10, r1=radius * 0.75)
    k.c(m.dark, 0.005, y - length + 0.0005, y - length - 0.0006, z, x=x)
    return k.part(name, at)
