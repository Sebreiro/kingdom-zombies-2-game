namespace KingdomZombies.Core.Items;

/// <summary>What makes an item a hand weapon or a tool.</summary>
public sealed record MeleeSpec
{
    public required float Damage { get; init; }

    public required float Reach { get; init; }

    public required float SwingSeconds { get; init; }

    /// <summary>The wood one blow cuts from a tree. Zero for a weapon that is no axe.</summary>
    public float ChopPower { get; init; }

    /// <summary>The building work one blow does. Zero for a weapon that is no hammer.</summary>
    public float BuildPower { get; init; }
}
