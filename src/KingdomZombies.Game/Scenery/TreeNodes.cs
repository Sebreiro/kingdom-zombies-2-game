using System.Collections.Generic;
using Godot;

namespace KingdomZombies.Game.Scenery;

/// <summary>The nodes of one tree: where it stands, its place in the batch of its kind, and what was added for its state.</summary>
internal sealed class TreeNodes
{
    private readonly List<Node> _extras = [];

    public TreeNodes(Node3D holder, int kind, int index)
    {
        Holder = holder;
        Kind = kind;
        Index = index;
    }

    public Node3D Holder { get; }

    public int Kind { get; }

    public int Index { get; }

    public void Add(Node extra)
    {
        Holder.AddChild(extra);
        _extras.Add(extra);
    }

    public void Clear()
    {
        foreach (Node extra in _extras)
        {
            extra.QueueFree();
        }

        _extras.Clear();
    }
}
