using System.Collections.Generic;

namespace KingdomZombies.Core.Camp;

/// <summary>What a building makes in one round of work: what goes in, what comes out, and how long it takes.</summary>
public sealed record Recipe(
    string Name,
    IReadOnlyDictionary<string, int> Inputs,
    IReadOnlyDictionary<string, int> Outputs,
    float WorkSeconds,
    int MinimumLevel = 1);
