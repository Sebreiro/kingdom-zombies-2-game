using System.Collections.Generic;
using Godot;
using KingdomZombies.Application.Messages;

namespace KingdomZombies.Game.Scenery;

/// <summary>Draws the loot boxes and the bags the dead leave behind.</summary>
public sealed partial class BoxViews : Node3D
{
    private readonly Dictionary<int, Node3D> _nodes = [];

    public void Show(LootBoxData box)
    {
        if (_nodes.ContainsKey(box.Id))
        {
            return;
        }

        Node3D node = ModelLibrary.Create($"containers/{box.Kind}");
        node.Position = MapSpace.ToScene(box.X, box.Z, 0.04f);
        node.Rotation = new Vector3(0f, box.Angle, 0f);
        AddChild(node);
        Colliders.AddBox(node, TargetKind.LootBox, box.Id, Layers.Usable, ModelLibrary.BoundsOf(node).Grow(0.08f));
        _nodes[box.Id] = node;
    }

    public void Remove(int id)
    {
        if (_nodes.Remove(id, out Node3D? node))
        {
            node.QueueFree();
        }
    }
}
