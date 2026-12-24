using System;
using System.Collections.Generic;

namespace KingdomZombies.Core.Camp;

/// <summary>Short forms for the costs in the building table.</summary>
internal static class Price
{
    public static IReadOnlyDictionary<string, int> Free { get; } = new Dictionary<string, int>(StringComparer.Ordinal);

    public static IReadOnlyDictionary<string, int> Of(params IReadOnlyList<(string Item, int Count)> entries)
    {
        Dictionary<string, int> cost = new(StringComparer.Ordinal);
        foreach ((string item, int count) in entries)
        {
            cost[item] = count;
        }

        return cost;
    }
}
