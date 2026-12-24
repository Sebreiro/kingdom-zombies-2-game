using System.Collections.Generic;
using KingdomZombies.Core.Geometry;

namespace KingdomZombies.Core.Horde;

/// <summary>One zombie: where it is, what it is after and how much it can still take.</summary>
public sealed class Zombie
{
    public Zombie(int id, ZombieKind kind, MapPoint position, bool isWaveBorn)
    {
        Id = id;
        Kind = kind;
        Spec = ZombieSpec.Of(kind);
        Position = position;
        Home = position;
        WanderTo = position;
        IsWaveBorn = isWaveBorn;
        Health = Spec.Health;
        ArmorLeft = Spec.Armor?.Durability ?? 0f;
    }

    public int Id { get; }

    public ZombieKind Kind { get; }

    public ZombieSpec Spec { get; }

    public MapPoint Position { get; set; }

    public float Facing { get; set; }

    public float Health { get; set; }

    public float ArmorLeft { get; set; }

    public ZombieAct Act { get; set; }

    /// <summary>Whether it came with a night wave. Such a zombie walks on the camp, and the daylight kills it.</summary>
    public bool IsWaveBorn { get; }

    /// <summary>Where a zombie that lives in a ruin stays near.</summary>
    public MapPoint Home { get; }

    /// <summary>The ruin it lives in, or zero.</summary>
    public int SiteId { get; set; }

    /// <summary>The survivor it is after, or zero.</summary>
    public int TargetId { get; set; }

    /// <summary>Where it last heard a shot, and for how many more seconds it goes there.</summary>
    public MapPoint LureTo { get; set; }

    public float LureSeconds { get; set; }

    public bool IsAlive => Health > 0f;

    internal float AttackCooldown { get; set; }

    internal float ThinkCooldown { get; set; }

    internal MapPoint WanderTo { get; set; }

    internal IReadOnlyList<GridCell> Path { get; set; } = [];

    internal int PathIndex { get; set; }

    internal float PathSeconds { get; set; }
}
