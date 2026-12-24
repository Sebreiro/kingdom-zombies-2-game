using System.Collections.Generic;
using KingdomZombies.Core.Horde;

namespace KingdomZombies.Core.Loot;

/// <summary>One kind of ruin: its model, the cells it covers, how far from the camp it lies and what is in it.</summary>
public sealed record SiteDefinition
{
    public required string Kind { get; init; }

    /// <summary>The cells the ruin covers from left to right and from front to back, before it is turned.</summary>
    public required int Width { get; init; }

    public required int Depth { get; init; }

    /// <summary>The nearest and the furthest it lies from the camp, in metres.</summary>
    public float Nearest { get; init; } = 50f;

    public float Furthest { get; init; } = 170f;

    /// <summary>How many full loads a scavenger finds here.</summary>
    public int Searches { get; init; } = 8;

    public int MinimumZombies { get; init; } = 1;

    public int MaximumZombies { get; init; } = 3;

    /// <summary>A harder kind of zombie that lives here beside the walkers, if any.</summary>
    public ZombieKind? Guardian { get; init; }

    public required IReadOnlyList<LootSpot> Spots { get; init; }
}
