"""Helpers the model scripts share: low-poly primitives, flat-colour materials and the export to the game.

One unit is one metre. A model stands on the ground at its own origin and faces -Y, which is +Z in Godot.
"""

import math

import bmesh
import bpy
from mathutils import Matrix, Vector

# Set by run_in_blender.py before a model script runs.
REPO = ""

# Where preview() writes its pictures. Set by run_in_blender.py.
PREVIEW_DIR = ""

GAME_MODELS = "src/KingdomZombies.Game/Models"

def reset_scene():
    """Empties the open file: this Blender belongs to the model scripts."""
    for collection in list(bpy.data.collections):
        bpy.data.collections.remove(collection)
    for block in (bpy.data.objects, bpy.data.meshes, bpy.data.armatures, bpy.data.actions, bpy.data.materials):
        for item in list(block):
            block.remove(item)


def material(name, color, roughness=0.9, metallic=0.0, emission=0.0):
    """Returns the flat-colour material of that name, created or set to these values.

    The name is what the game sees, so a script that runs again reuses the material instead of adding `name.001`.
    """
    mat = bpy.data.materials.get(name)
    if mat is None:
        mat = bpy.data.materials.new(name)
    mat.use_nodes = True
    shader = mat.node_tree.nodes.get("Principled BSDF")
    rgba = (color[0], color[1], color[2], 1.0)
    shader.inputs["Base Color"].default_value = rgba
    shader.inputs["Roughness"].default_value = roughness
    shader.inputs["Metallic"].default_value = metallic
    shader.inputs["Emission Color"].default_value = rgba
    shader.inputs["Emission Strength"].default_value = emission
    mat.diffuse_color = rgba
    return mat


def collection(name):
    """Creates an empty collection for one model, replacing an older one of that name."""
    old = bpy.data.collections.get(name)
    if old is not None:
        for obj in list(old.objects):
            bpy.data.objects.remove(obj)
        bpy.data.collections.remove(old)
    created = bpy.data.collections.new(name)
    bpy.context.scene.collection.children.link(created)
    return created


def _object(name, mesh, into, mat):
    obj = bpy.data.objects.new(name, mesh)
    into.objects.link(obj)
    if mat is not None:
        mesh.materials.append(mat)
    return obj


def box(into, name, size, at, mat, rotation=(0.0, 0.0, 0.0), parent=None):
    """Adds a box of the given size, centred at `at`, turned by XYZ angles in degrees."""
    mesh = bpy.data.meshes.new(name)
    bm = bmesh.new()
    bmesh.ops.create_cube(bm, size=1.0)
    bmesh.ops.scale(bm, vec=Vector(size), verts=bm.verts)
    bm.to_mesh(mesh)
    bm.free()
    obj = _object(name, mesh, into, mat)
    obj.location = at
    obj.rotation_euler = [math.radians(angle) for angle in rotation]
    if parent is not None:
        obj.parent = parent
    return obj


def cylinder(into, name, radius, length, at, mat, axis="Z", sides=10, top_radius=None, parent=None,
             rotation=None):
    """Adds a cylinder or a cone along an axis, centred at `at`."""
    mesh = bpy.data.meshes.new(name)
    bm = bmesh.new()
    upper = radius if top_radius is None else top_radius
    bmesh.ops.create_cone(bm, cap_ends=True, segments=sides, radius1=radius, radius2=upper, depth=length)
    bm.to_mesh(mesh)
    bm.free()
    obj = _object(name, mesh, into, mat)
    obj.location = at
    if rotation is not None:
        obj.rotation_euler = [math.radians(angle) for angle in rotation]
    elif axis == "X":
        obj.rotation_euler = (0.0, math.radians(90.0), 0.0)
    elif axis == "Y":
        obj.rotation_euler = (math.radians(90.0), 0.0, 0.0)
    if parent is not None:
        obj.parent = parent
    return obj


def sphere(into, name, radius, at, mat, scale=(1.0, 1.0, 1.0), parent=None):
    """Adds a low-poly ball, centred at `at`."""
    mesh = bpy.data.meshes.new(name)
    bm = bmesh.new()
    bmesh.ops.create_icosphere(bm, subdivisions=2, radius=radius)
    bmesh.ops.scale(bm, vec=Vector(scale), verts=bm.verts)
    bm.to_mesh(mesh)
    bm.free()
    obj = _object(name, mesh, into, mat)
    obj.location = at
    if parent is not None:
        obj.parent = parent
    return obj


def prism(into, name, width, depth, height, at, mat, parent=None, rotation=(0.0, 0.0, 0.0)):
    """Adds a roof shape: a triangle of the given width and height, extruded along Y by `depth`."""
    half_w, half_d = width / 2.0, depth / 2.0
    points = [(-half_w, -half_d, 0.0), (half_w, -half_d, 0.0), (0.0, -half_d, height),
              (-half_w, half_d, 0.0), (half_w, half_d, 0.0), (0.0, half_d, height)]
    faces = [(0, 1, 2), (5, 4, 3), (0, 3, 4, 1), (1, 4, 5, 2), (2, 5, 3, 0)]
    mesh = bpy.data.meshes.new(name)
    mesh.from_pydata(points, [], faces)
    mesh.update()
    obj = _object(name, mesh, into, mat)
    obj.location = at
    obj.rotation_euler = [math.radians(angle) for angle in rotation]
    if parent is not None:
        obj.parent = parent
    return obj


def empty(into, name, at=(0.0, 0.0, 0.0), parent=None):
    """Adds an empty: the root of a model, or a named point the game reads."""
    obj = bpy.data.objects.new(name, None)
    obj.empty_display_size = 0.2
    obj.location = at
    into.objects.link(obj)
    if parent is not None:
        obj.parent = parent
    return obj


def join(into, name, parts):
    """Joins objects that share a parent into one mesh, keeping their materials."""
    bpy.context.view_layer.update()
    target = parts[0]
    with bpy.context.temp_override(active_object=target, selected_editable_objects=parts,
                                   selected_objects=parts, object=target):
        bpy.ops.object.join()
    target.name = name
    return target


def apply_flat_shading(into):
    for obj in into.objects:
        if obj.type == "MESH":
            for polygon in obj.data.polygons:
                polygon.use_smooth = False


def export(into, path, root=None, animations=False):
    """Writes the collection as a .glb below the game's Models folder, with `root` as the origin of the file."""
    target = f"{REPO}/{GAME_MODELS}/{path}.glb"
    import os
    os.makedirs(os.path.dirname(target), exist_ok=True)
    apply_flat_shading(into)
    bpy.context.view_layer.update()
    options = dict(
        filepath=target,
        export_format="GLB",
        collection=into.name,
        export_apply=not animations,
        export_yup=True,
        export_animations=animations,
        export_materials="EXPORT",
    )
    if root is not None:
        options["collection_center_mode"] = "OBJECT_POSITION"
        options["collection_center_object"] = root.name
    bpy.ops.export_scene.gltf(**options)
    return f"{GAME_MODELS}/{path}.glb"


def translate(x=0.0, y=0.0, z=0.0):
    return Matrix.Translation(Vector((x, y, z)))


def preview(into, name, distance_factor=1.6, elevation=28.0, azimuth=35.0, size=(720, 540)):
    """Renders the collection alone into PREVIEW_DIR/<name>.png, seen from the front right, to check a model."""
    import os
    os.makedirs(PREVIEW_DIR, exist_ok=True)
    png_path = f"{PREVIEW_DIR}/{name}.png"
    scene = bpy.data.scenes.new("kz_preview")
    scene.collection.children.link(into)
    low = Vector((1e9, 1e9, 1e9))
    high = Vector((-1e9, -1e9, -1e9))
    bpy.context.view_layer.update()
    for obj in into.all_objects:
        if obj.type != "MESH":
            continue
        for corner in obj.bound_box:
            point = obj.matrix_world @ Vector(corner)
            low = Vector(map(min, low, point))
            high = Vector(map(max, high, point))
    centre = (low + high) / 2.0
    radius = max((high - low).length / 2.0, 0.05)
    camera_data = bpy.data.cameras.new("kz_preview_camera")
    camera = bpy.data.objects.new("kz_preview_camera", camera_data)
    scene.collection.objects.link(camera)
    pitch, turn = math.radians(elevation), math.radians(azimuth)
    # The model faces -Y, so the camera stands on the -Y side.
    offset = Vector((math.sin(turn) * math.cos(pitch), -math.cos(turn) * math.cos(pitch), math.sin(pitch)))
    camera.location = centre + offset * radius * distance_factor * 2.2
    camera.rotation_euler = (centre - camera.location).to_track_quat("-Z", "Y").to_euler()
    camera_data.clip_start = 0.01
    camera_data.clip_end = 2000.0
    scene.camera = camera
    sun_data = bpy.data.lights.new("kz_preview_sun", "SUN")
    sun_data.energy = 2.5
    sun = bpy.data.objects.new("kz_preview_sun", sun_data)
    sun.rotation_euler = (math.radians(50.0), 0.0, math.radians(30.0))
    scene.collection.objects.link(sun)
    world = bpy.data.worlds.new("kz_preview_world")
    world.use_nodes = True
    world.node_tree.nodes["Background"].inputs[0].default_value = (0.55, 0.62, 0.7, 1.0)
    world.node_tree.nodes["Background"].inputs[1].default_value = 0.6
    scene.world = world
    scene.view_settings.view_transform = "Standard"
    scene.render.engine = "BLENDER_EEVEE"
    scene.render.resolution_x, scene.render.resolution_y = size
    scene.render.filepath = png_path
    scene.render.image_settings.file_format = "PNG"
    bpy.ops.render.render(write_still=True, scene=scene.name)
    scene.collection.children.unlink(into)
    for block, item in ((bpy.data.objects, camera), (bpy.data.objects, sun), (bpy.data.cameras, camera_data),
                        (bpy.data.lights, sun_data), (bpy.data.worlds, world), (bpy.data.scenes, scene)):
        block.remove(item)
    return png_path


def discard(into):
    """Removes a collection and its objects once the model is exported.

    Object names are unique in a Blender file, so an object left behind would turn the next `door` into `door.001`.
    """
    for obj in list(into.all_objects):
        bpy.data.objects.remove(obj)
    bpy.data.collections.remove(into)
