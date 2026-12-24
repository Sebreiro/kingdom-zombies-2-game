using System;
using Godot;

namespace KingdomZombies.Game.Scenery;

/// <summary>Gives the things in the scene their colliders.</summary>
internal static class Colliders
{
    /// <summary>Adds a collider that follows the meshes of a model exactly, so a player can walk through its doors.</summary>
    public static TargetBody AddExact(Node3D model, TargetKind kind, int id, Func<MeshInstance3D, bool>? isSolid = null)
    {
        TargetBody body = new() { Kind = kind, Id = id, CollisionLayer = Layers.Solid, CollisionMask = 0 };
        model.AddChild(body);
        foreach (MeshInstance3D mesh in ModelLibrary.Meshes(model))
        {
            if (mesh.Mesh is not null && (isSolid is null || isSolid(mesh)))
            {
                body.AddChild(new CollisionShape3D { Shape = ModelLibrary.ShapeOf(mesh.Mesh), Transform = ModelLibrary.RelativeTo(model, mesh) });
            }
        }

        return body;
    }

    public static TargetBody AddBox(Node3D parent, TargetKind kind, int id, uint layer, Aabb bounds)
    {
        TargetBody body = new() { Kind = kind, Id = id, CollisionLayer = layer, CollisionMask = 0 };
        parent.AddChild(body);
        body.AddChild(new CollisionShape3D { Shape = new BoxShape3D { Size = bounds.Size }, Position = bounds.GetCenter() });
        return body;
    }

    public static TargetBody AddCapsule(Node3D parent, TargetKind kind, int id, uint layer, float radius, float height)
    {
        TargetBody body = new() { Kind = kind, Id = id, CollisionLayer = layer, CollisionMask = 0 };
        parent.AddChild(body);
        body.AddChild(new CollisionShape3D { Shape = new CapsuleShape3D { Radius = radius, Height = height }, Position = new Vector3(0f, height / 2f, 0f) });
        return body;
    }
}
