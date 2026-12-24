using System;
using System.Collections.Generic;
using Godot;

namespace KingdomZombies.Game.Scenery;

/// <summary>Loads the models of the game by their path below the Models folder, and keeps what it loaded.</summary>
internal static class ModelLibrary
{
    private static readonly Dictionary<string, PackedScene?> _scenes = new(StringComparer.Ordinal);
    private static readonly Dictionary<Mesh, Shape3D> _shapes = [];

    /// <summary>Makes a new copy of a model. A model that does not exist comes back as a grey box.</summary>
    public static Node3D Create(string name)
    {
        if (!_scenes.TryGetValue(name, out PackedScene? scene))
        {
            string path = $"res://Models/{name}.glb";
            scene = ResourceLoader.Exists(path) ? GD.Load<PackedScene>(path) : null;
            _scenes[name] = scene;
        }

        return scene?.Instantiate<Node3D>() ?? new MeshInstance3D { Mesh = new BoxMesh { Size = new Vector3(0.4f, 0.4f, 0.4f) } };
    }

    public static IEnumerable<MeshInstance3D> Meshes(Node root)
    {
        if (root is MeshInstance3D own)
        {
            yield return own;
        }

        foreach (Node child in root.GetChildren())
        {
            foreach (MeshInstance3D mesh in Meshes(child))
            {
                yield return mesh;
            }
        }
    }

    public static Node3D? Find(Node root, string name)
    {
        return root.FindChild(name, recursive: true, owned: false) as Node3D;
    }

    /// <summary>Gives the surfaces with a named material a colour of their own.</summary>
    public static void Tint(Node root, string material, Color color)
    {
        foreach (MeshInstance3D mesh in Meshes(root))
        {
            for (int surface = 0; surface < (mesh.Mesh?.GetSurfaceCount() ?? 0); surface++)
            {
                if (mesh.Mesh!.SurfaceGetMaterial(surface) is StandardMaterial3D original && original.ResourceName == material)
                {
                    var tinted = (StandardMaterial3D)original.Duplicate();
                    tinted.AlbedoColor = color;
                    mesh.SetSurfaceOverrideMaterial(surface, tinted);
                }
            }
        }
    }

    /// <summary>The mesh of a named part of a model.</summary>
    public static Mesh? MeshOf(string model, string part)
    {
        Node3D scene = Create(model);
        Mesh? mesh = (Find(scene, part) as MeshInstance3D)?.Mesh;
        scene.Free();
        return mesh;
    }

    /// <summary>Where a node of a model is, seen from the root of the model.</summary>
    public static Transform3D RelativeTo(Node3D root, Node3D node)
    {
        Transform3D transform = Transform3D.Identity;
        for (Node? step = node; step is not null && step != root; step = step.GetParent())
        {
            if (step is Node3D spatial)
            {
                transform = spatial.Transform * transform;
            }
        }

        return transform;
    }

    /// <summary>The bounds of everything visible in a model, seen from its root.</summary>
    public static Aabb BoundsOf(Node3D root)
    {
        Aabb? bounds = null;
        foreach (MeshInstance3D mesh in Meshes(root))
        {
            if (mesh.Visible)
            {
                Aabb part = RelativeTo(root, mesh) * mesh.GetAabb();
                bounds = bounds?.Merge(part) ?? part;
            }
        }

        return bounds ?? new Aabb(Vector3.Zero, Vector3.One * 0.1f);
    }

    /// <summary>The collision shape that follows a mesh exactly. One shape serves every copy of the mesh.</summary>
    public static Shape3D ShapeOf(Mesh mesh)
    {
        if (!_shapes.TryGetValue(mesh, out Shape3D? shape))
        {
            shape = mesh.CreateTrimeshShape();
            _shapes[mesh] = shape;
        }

        return shape;
    }
}
