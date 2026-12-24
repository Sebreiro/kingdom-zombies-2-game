using System.Collections.Generic;
using KingdomZombies.Core.Geometry;

namespace KingdomZombies.Core.Camp;

/// <summary>
/// One building of the camp: where it stands, its level, its health, who works in it and how far its construction
/// or its current round of work has come.
/// </summary>
public sealed class Building
{
    private readonly List<int> _workers = [];

    public Building(int id, BuildingDefinition definition, GridCell origin, int quarterTurns)
    {
        Id = id;
        Definition = definition;
        Origin = origin;
        QuarterTurns = ((quarterTurns % 4) + 4) % 4;
        Level = 1;
        Health = Stats.Health;
    }

    public int Id { get; }

    public BuildingDefinition Definition { get; }

    public BuildingKind Kind => Definition.Kind;

    /// <summary>The cell with the smallest coordinates that the building covers.</summary>
    public GridCell Origin { get; }

    /// <summary>How many quarter turns the building is turned: zero faces +Z, one faces +X.</summary>
    public int QuarterTurns { get; }

    public int Level { get; private set; }

    public float Health { get; set; }

    /// <summary>The seconds of building work still needed before it is finished or its upgrade is done.</summary>
    public float WorkLeft { get; private set; }

    /// <summary>Whether the first construction is finished. A building works from then on, also during an upgrade.</summary>
    public bool IsBuilt { get; private set; }

    public bool IsUpgrading => IsBuilt && WorkLeft > 0f;

    /// <summary>Which recipe of the definition the building makes.</summary>
    public int RecipeIndex { get; set; }

    /// <summary>The seconds of work done on what the building makes by itself.</summary>
    public float Progress { get; set; }

    /// <summary>The survivors assigned to the building, by number.</summary>
    public IReadOnlyList<int> Workers => _workers;

    public BuildingLevel Stats => Definition.Levels[Level - 1];

    public int Width => QuarterTurns % 2 == 0 ? Definition.Width : Definition.Depth;

    public int Depth => QuarterTurns % 2 == 0 ? Definition.Depth : Definition.Width;

    /// <summary>The middle of the building on the map.</summary>
    public MapPoint Center => new(
        (Origin.X + (Width / 2f)) * GridCell.Size,
        (Origin.Z + (Depth / 2f)) * GridCell.Size);

    /// <summary>The recipe the building makes now, or null when it has none it may make at its level.</summary>
    public Recipe? Recipe => RecipeIndex >= 0 && RecipeIndex < Definition.Recipes.Count
        && Definition.Recipes[RecipeIndex].MinimumLevel <= Level
            ? Definition.Recipes[RecipeIndex]
            : null;

    /// <summary>Lists the cells the building covers.</summary>
    public IEnumerable<GridCell> Cells()
    {
        for (int x = 0; x < Width; x++)
        {
            for (int z = 0; z < Depth; z++)
            {
                yield return Origin.Offset(x, z);
            }
        }
    }

    /// <summary>The cell just outside the middle of the building's front, where a worker stands.</summary>
    public GridCell FrontCell()
    {
        return QuarterTurns switch
        {
            0 => Origin.Offset(Width / 2, Depth),
            1 => Origin.Offset(Width, Depth / 2),
            2 => Origin.Offset(Width / 2, -1),
            _ => Origin.Offset(-1, Depth / 2),
        };
    }

    public bool AddWorker(int survivorId)
    {
        if (_workers.Count >= Stats.Workers || _workers.Contains(survivorId))
        {
            return false;
        }

        _workers.Add(survivorId);
        return true;
    }

    public bool RemoveWorker(int survivorId)
    {
        return _workers.Remove(survivorId);
    }

    /// <summary>Starts the first construction, which takes the first level's work.</summary>
    public void BeginConstruction()
    {
        IsBuilt = false;
        WorkLeft = Stats.BuildSeconds;
        Health = Stats.Health * 0.25f;
    }

    /// <summary>Marks the building as finished without any work, as the starting camp is.</summary>
    public void FinishNow()
    {
        IsBuilt = true;
        WorkLeft = 0f;
        Health = Stats.Health;
    }

    public void BeginUpgrade()
    {
        WorkLeft = Definition.Levels[Level].BuildSeconds;
    }

    /// <summary>Adds building work and returns true when that finished the construction or the upgrade.</summary>
    public bool AddWork(float seconds)
    {
        if (WorkLeft <= 0f)
        {
            return false;
        }

        WorkLeft -= seconds;
        if (WorkLeft > 0f)
        {
            return false;
        }

        WorkLeft = 0f;
        if (IsBuilt)
        {
            Level++;
        }

        IsBuilt = true;
        Health = Stats.Health;
        return true;
    }
}
