using Godot;

namespace KingdomZombies.Game.Scenery;

/// <summary>A collider that knows which thing of the game it stands for.</summary>
public sealed partial class TargetBody : StaticBody3D
{
    public TargetKind Kind { get; set; }

    /// <summary>The number of the thing in the game world, or zero.</summary>
    public int Id { get; set; }
}
