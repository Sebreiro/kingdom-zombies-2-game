using System;
using System.Collections.Generic;
using System.Linq;
using KingdomZombies.Core.Changes;
using KingdomZombies.Core.Geometry;
using KingdomZombies.Core.Inventory;
using KingdomZombies.Core.Items;
using KingdomZombies.Core.Terrain;

namespace KingdomZombies.Core.Camp;

/// <summary>
/// The camp: its buildings and its stash. Buildings are placed on free cells and paid for from the stash, no
/// building is above the level of the main building, and a building that loses all its health is gone.
/// </summary>
public sealed class Settlement
{
    private const float RefundShare = 0.5f;

    // How much dearer than a step of walking it is for a zombie to break through, per point of health.
    private const float BreakPricePerHealth = 1f / 15f;

    private readonly Dictionary<int, Building> _buildings = [];
    private readonly WorldMap _map;
    private readonly IdSource _ids;
    private readonly ChangeLog _changes;

    public Settlement(WorldMap map, IdSource ids, ChangeLog changes, GridCell mainOrigin)
    {
        _map = map;
        _ids = ids;
        _changes = changes;
        Main = Add(BuildingKind.CampCenter, mainOrigin, 0);
        Main.FinishNow();
    }

    public Stash Stash { get; } = new();

    public IReadOnlyCollection<Building> Buildings => _buildings.Values;

    public Building Main { get; }

    public int MainLevel => Main.Level;

    /// <summary>Whether the alarm bell rings, which calls every survivor to arms.</summary>
    public bool IsAlarmRaised { get; set; }

    /// <summary>The beds of every finished building.</summary>
    public int Beds => _buildings.Values.Where(building => building.IsBuilt).Sum(building => building.Stats.Beds);

    public Building? Find(int id)
    {
        return _buildings.GetValueOrDefault(id);
    }

    /// <summary>Tells why a building cannot be placed there now, or None.</summary>
    public PlacementProblem Check(BuildingKind kind, GridCell origin, int quarterTurns)
    {
        BuildingDefinition definition = BuildingCatalog.Of(kind);
        if (kind == BuildingKind.CampCenter)
        {
            return PlacementProblem.NotAllowed;
        }

        if (definition.MainLevelNeeded > MainLevel)
        {
            return PlacementProblem.MainLevelTooLow;
        }

        Building plan = new(0, definition, origin, quarterTurns);
        if (plan.Cells().Any(cell => !WorldMap.Contains(cell)))
        {
            return PlacementProblem.OutsideTheMap;
        }

        if (plan.Cells().Any(cell => _map.UseAt(cell) is not (CellUse.Free or CellUse.Stump)))
        {
            return PlacementProblem.GroundTaken;
        }

        return Stash.Holds(definition.Levels[0].Cost) ? PlacementProblem.None : PlacementProblem.CannotAfford;
    }

    /// <summary>Pays for a building and puts its construction site on the map. Returns null when it cannot be placed.</summary>
    public Building? Place(BuildingKind kind, GridCell origin, int quarterTurns)
    {
        if (Check(kind, origin, quarterTurns) != PlacementProblem.None)
        {
            return null;
        }

        Stash.TryPay(BuildingCatalog.Of(kind).Levels[0].Cost);
        Building building = Add(kind, origin, quarterTurns);
        building.BeginConstruction();
        return building;
    }

    /// <summary>Puts a finished building on the map at no cost, as the starting camp is.</summary>
    public Building PlaceFinished(BuildingKind kind, GridCell origin, int quarterTurns)
    {
        Building building = Add(kind, origin, quarterTurns);
        building.FinishNow();
        return building;
    }

    public PlacementProblem CheckUpgrade(Building building)
    {
        if (building.Level >= BuildingDefinition.MaximumLevel)
        {
            return PlacementProblem.AlreadyAtTop;
        }

        if (!building.IsBuilt || building.IsUpgrading)
        {
            return PlacementProblem.StillBuilding;
        }

        if (building.Kind != BuildingKind.CampCenter && building.Level >= MainLevel)
        {
            return PlacementProblem.MainLevelTooLow;
        }

        return Stash.Holds(building.Definition.Levels[building.Level].Cost)
            ? PlacementProblem.None
            : PlacementProblem.CannotAfford;
    }

    public bool Upgrade(Building building)
    {
        if (CheckUpgrade(building) != PlacementProblem.None)
        {
            return false;
        }

        Stash.TryPay(building.Definition.Levels[building.Level].Cost);
        building.BeginUpgrade();
        _changes.Building(building.Id);
        return true;
    }

    /// <summary>Takes a building down and puts half of what its level cost back into the stash.</summary>
    public bool Demolish(Building building, ItemFactory factory)
    {
        if (building.Kind == BuildingKind.CampCenter || !_buildings.ContainsKey(building.Id))
        {
            return false;
        }

        foreach (KeyValuePair<string, int> entry in building.Stats.Cost)
        {
            int refund = (int)(entry.Value * RefundShare);
            if (refund > 0)
            {
                Stash.Add(factory.Create(entry.Key, refund));
            }
        }

        Remove(building);
        return true;
    }

    /// <summary>Adds building work to a site or an upgrade.</summary>
    public void AddWork(Building building, float seconds)
    {
        bool isFinished = building.AddWork(seconds);
        _changes.Building(building.Id);
        if (isFinished)
        {
            _changes.Happened(new GameEvent(GameEventKind.BuildingFinished, building.Center, building.Id, building.Level));
        }
    }

    /// <summary>Takes health from a building. At zero it is gone; the main building keeps its last point.</summary>
    public void Damage(Building building, float amount)
    {
        building.Health = Math.Max(0f, building.Health - amount);
        _changes.Building(building.Id);
        if (building.Health > 0f)
        {
            return;
        }

        if (building.Kind == BuildingKind.CampCenter)
        {
            building.Health = 1f;
            return;
        }

        _changes.Happened(new GameEvent(GameEventKind.BuildingDestroyed, building.Center, building.Id));
        Remove(building);
    }

    /// <summary>The price a zombie pays to break through the cell, for the horde's flow field.</summary>
    public float BreakPrice(GridCell cell)
    {
        Building? building = Find(_map.OwnerAt(cell));
        return building is null ? 0f : building.Health * BreakPricePerHealth;
    }

    public void Touch(Building building)
    {
        _changes.Building(building.Id);
    }

    private Building Add(BuildingKind kind, GridCell origin, int quarterTurns)
    {
        BuildingDefinition definition = BuildingCatalog.Of(kind);
        Building building = new(_ids.Next(), definition, origin, quarterTurns);
        _buildings.Add(building.Id, building);
        foreach (GridCell cell in building.Cells())
        {
            _map.Set(cell, definition.Cells, building.Id);
        }

        _changes.Building(building.Id);
        return building;
    }

    private void Remove(Building building)
    {
        _buildings.Remove(building.Id);
        foreach (GridCell cell in building.Cells())
        {
            _map.Clear(cell);
        }

        _changes.Building(building.Id);
    }
}
