using System.Collections.Generic;

namespace KingdomZombies.Core.Camp;

/// <summary>The numbers of a building at one of its three levels.</summary>
public sealed record BuildingLevel
{
    /// <summary>What reaching this level costs, by item id.</summary>
    public required IReadOnlyDictionary<string, int> Cost { get; init; }

    /// <summary>The seconds one builder works to reach this level.</summary>
    public required float BuildSeconds { get; init; }

    public required float Health { get; init; }

    /// <summary>How many survivors can work here, or stand guard on a tower.</summary>
    public int Workers { get; init; }

    public int Beds { get; init; }

    /// <summary>How fast work goes here, as a factor.</summary>
    public float Speed { get; init; } = 1f;

    /// <summary>
    /// The size of the building's own effect: the share of food a kitchen saves, the health per second an infirmary
    /// gives back, the factor on a guard's range, the damage per second of a trap, the days between arrivals at a
    /// radio tower.
    /// </summary>
    public float Effect { get; init; }
}
