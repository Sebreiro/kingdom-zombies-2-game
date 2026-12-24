using System;
using System.Collections.Generic;

namespace KingdomZombies.Application.Messages;

/// <summary>One item as it is sent: what it is, its state, the parts fitted to it and what lies inside it.</summary>
public sealed record ItemData
{
    public int Id { get; init; }

    public string Template { get; init; } = "";

    public int Count { get; init; } = 1;

    public float Durability { get; init; }

    public float Charges { get; init; }

    public IReadOnlyList<GridData> Grids { get; init; } = [];

    public IReadOnlyDictionary<string, ItemData> Parts { get; init; } = new Dictionary<string, ItemData>(StringComparer.Ordinal);

    public IReadOnlyList<RoundRun> Rounds { get; init; } = [];

    public string? Chambered { get; init; }

    public int FireModeIndex { get; init; }

    public bool IsJammed { get; init; }

    public bool IsSwitchedOn { get; init; }
}
