using System;
using System.Collections.Generic;
using Godot;
using KingdomZombies.Application.Messages;

namespace KingdomZombies.Game.Scenery;

/// <summary>Draws the logs: on the ground where they lie, or on the shoulder of whoever carries them.</summary>
public sealed partial class LogViews : Node3D
{
    private static readonly Vector3 _onShoulder = new(-0.3f, 1.42f, 0.15f);

    private readonly Dictionary<int, Node3D> _nodes = [];
    private readonly Dictionary<int, int> _carriers = [];

    // Set in Setup.
    private Func<int, Transform3D?> _placeOfSurvivor = null!;

    /// <summary>Takes the way to ask where a survivor stands, feet on the ground and facing +Z.</summary>
    public void Setup(Func<int, Transform3D?> placeOfSurvivor)
    {
        _placeOfSurvivor = placeOfSurvivor;
    }

    public void Show(LogData log)
    {
        if (!_nodes.TryGetValue(log.Id, out Node3D? node))
        {
            node = ModelLibrary.Create("nature/log");
            AddChild(node);
            Colliders.AddBox(node, TargetKind.Log, log.Id, Layers.Usable, new Aabb(-0.25f, 0f, -1f, 0.5f, 0.5f, 2f));
            _nodes[log.Id] = node;
        }

        _carriers.Remove(log.Id);
        if (log.CarrierId != 0)
        {
            _carriers[log.Id] = log.CarrierId;
        }
        else
        {
            node.Transform = new Transform3D(Basis.FromEuler(new Vector3(0f, log.Angle, 0f)), MapSpace.ToScene(log.X, log.Z));
        }
    }

    public void Remove(int id)
    {
        if (_nodes.Remove(id, out Node3D? node))
        {
            node.QueueFree();
        }

        _carriers.Remove(id);
    }

    public override void _Process(double delta)
    {
        foreach (KeyValuePair<int, int> carried in _carriers)
        {
            if (_placeOfSurvivor(carried.Value) is Transform3D carrier)
            {
                _nodes[carried.Key].Transform = carrier * new Transform3D(Basis.Identity, _onShoulder);
            }
        }
    }
}
