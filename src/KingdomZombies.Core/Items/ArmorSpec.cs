using System.Collections.Generic;
using KingdomZombies.Core.Health;

namespace KingdomZombies.Core.Items;

/// <summary>What makes an item armor: how much it stops, where, and for how long.</summary>
public sealed record ArmorSpec
{
    /// <summary>The protection class, 1 to 6. A round needs about ten points of penetration per class.</summary>
    public required int ArmorClass { get; init; }

    public required float Durability { get; init; }

    public required IReadOnlyList<BodyPart> Covers { get; init; }

    /// <summary>How fast a hit wears the armor: 1 for steel, less for tougher materials, more for ceramics.</summary>
    public float WearFactor { get; init; } = 1f;

    /// <summary>The share of a stopped round's damage that still reaches the body as a bruise.</summary>
    public float BluntShare { get; init; } = 0.2f;

    /// <summary>How much slower the wearer moves, as a share.</summary>
    public float SpeedPenalty { get; init; }

    /// <summary>The ergonomics the wearer's weapon loses.</summary>
    public float ErgonomicsPenalty { get; init; }
}
