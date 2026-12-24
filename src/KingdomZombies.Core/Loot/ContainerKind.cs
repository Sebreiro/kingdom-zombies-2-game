using System.Collections.Generic;

namespace KingdomZombies.Core.Loot;

/// <summary>One kind of container: its model, how many cells it has, and what may be found in it.</summary>
public sealed record ContainerKind(
    string Model,
    int Width,
    int Height,
    int MinimumRolls,
    int MaximumRolls,
    IReadOnlyList<LootEntry> Entries);
