using System.Collections.Generic;
using KingdomZombies.Core.Terrain;

namespace KingdomZombies.Core.Camp;

/// <summary>The fixed description of one kind of building: its size, what unlocks it and its three levels.</summary>
public sealed record BuildingDefinition
{
    public const int MaximumLevel = 3;

    public required BuildingKind Kind { get; init; }

    public required string Name { get; init; }

    /// <summary>The name of the model files, before the level: <c>tent</c> for <c>buildings/tent_1.glb</c>.</summary>
    public required string Model { get; init; }

    /// <summary>The cells the building covers from left to right, seen from its front.</summary>
    public required int Width { get; init; }

    /// <summary>The cells it covers from front to back.</summary>
    public required int Depth { get; init; }

    /// <summary>The level the main building must have before this kind can be built.</summary>
    public int MainLevelNeeded { get; init; } = 1;

    public WorkStyle Work { get; init; } = WorkStyle.None;

    /// <summary>What the map shows on the building's cells.</summary>
    public CellUse Cells { get; init; } = CellUse.Building;

    public required IReadOnlyList<BuildingLevel> Levels { get; init; }

    public IReadOnlyList<Recipe> Recipes { get; init; } = [];
}
