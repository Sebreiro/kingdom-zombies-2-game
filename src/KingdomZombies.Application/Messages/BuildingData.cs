using System.Collections.Generic;
using KingdomZombies.Core.Camp;

namespace KingdomZombies.Application.Messages;

/// <summary>One building as it is sent.</summary>
public sealed record BuildingData
{
    public int Id { get; init; }

    public BuildingKind Kind { get; init; }

    public int X { get; init; }

    public int Z { get; init; }

    public int QuarterTurns { get; init; }

    public int Level { get; init; }

    public float Health { get; init; }

    public float WorkLeft { get; init; }

    public bool IsBuilt { get; init; }

    public int RecipeIndex { get; init; }

    public IReadOnlyList<int> Workers { get; init; } = [];
}
