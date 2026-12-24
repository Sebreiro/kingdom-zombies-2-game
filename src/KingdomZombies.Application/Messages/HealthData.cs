using System.Collections.Generic;

namespace KingdomZombies.Application.Messages;

/// <summary>The body of a survivor: each list has one entry per body part, in the order of the body parts.</summary>
public sealed record HealthData
{
    public IReadOnlyList<float> Current { get; init; } = [];

    public IReadOnlyList<float> Maximum { get; init; } = [];

    /// <summary>The bleeding of each part: 0 none, 1 light, 2 heavy.</summary>
    public IReadOnlyList<int> Bleeding { get; init; } = [];

    public IReadOnlyList<bool> Fractured { get; init; } = [];

    public float Energy { get; init; }

    public float Water { get; init; }

    public bool IsInPain { get; init; }
}
