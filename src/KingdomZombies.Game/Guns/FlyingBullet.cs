using Godot;
using KingdomZombies.Core.Ballistics;

namespace KingdomZombies.Game.Guns;

/// <summary>One bullet in the air on this machine.</summary>
internal sealed class FlyingBullet
{
    /// <summary>The number the player gave the shot, or zero for a bullet of somebody else that is only shown.</summary>
    public required int Shot { get; init; }

    /// <summary>The share of its speed the bullet loses over a metre.</summary>
    public required float Drag { get; init; }

    /// <summary>The glowing streak of a tracer round, or null for a round that leaves no light.</summary>
    public required MeshInstance3D? Streak { get; init; }

    /// <summary>The metres after which a bullet that is only shown ends.</summary>
    public float Reach { get; init; } = float.MaxValue;

    public required BulletState State { get; set; }

    /// <summary>The metres flown so far.</summary>
    public float Flown { get; set; }

    public float Seconds { get; set; }
}
