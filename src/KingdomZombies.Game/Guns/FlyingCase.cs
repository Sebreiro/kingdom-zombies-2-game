using Godot;

namespace KingdomZombies.Game.Guns;

/// <summary>One empty case on its way to the ground, or on it.</summary>
internal sealed class FlyingCase
{
    public FlyingCase(MeshInstance3D node, float floor)
    {
        Node = node;
        Floor = floor;
    }

    public MeshInstance3D Node { get; }

    /// <summary>The height at which the case lies on what is below it.</summary>
    public float Floor { get; }

    public Vector3 Velocity { get; set; }

    public Vector3 Spin { get; set; }

    public float Age { get; set; }

    public bool HasLanded { get; set; }

    public bool IsResting { get; set; }
}
