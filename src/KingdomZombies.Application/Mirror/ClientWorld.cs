using System.Collections.Generic;
using System.Linq;
using KingdomZombies.Application.Codec;
using KingdomZombies.Application.Messages;
using KingdomZombies.Core.Camp;
using KingdomZombies.Core.Daylight;
using KingdomZombies.Core.Forest;
using KingdomZombies.Core.Geometry;
using KingdomZombies.Core.Inventory;
using KingdomZombies.Core.Items;
using KingdomZombies.Core.Items.Catalog;
using KingdomZombies.Core.Terrain;
using KingdomZombies.Core.Weapons;

namespace KingdomZombies.Application.Mirror;

/// <summary>
/// The world as one player knows it, kept up to date from the host's messages. Screens read it; nothing here
/// changes the game. The player's own gear is rebuilt as real items, so the screens can ask the rules what fits.
/// </summary>
public sealed class ClientWorld
{
    private readonly Dictionary<int, BuildingData> _buildings = [];
    private readonly Dictionary<int, TreeData> _trees = [];
    private readonly Dictionary<int, LogData> _logs = [];
    private readonly Dictionary<int, LootBoxData> _boxes = [];
    private readonly Dictionary<int, SurvivorData> _survivors = [];
    private readonly List<ItemGrid> _stash = [];
    private HashSet<GridCell>? _taken;
    private LootBoxData? _openBoxData;
    private bool _isToldOfSelf;
    private bool _hasLived;
    private ItemGrid? _openBox;

    public ItemCatalog Catalog { get; } = GameItems.Catalog;

    /// <summary>The number the host gave this player, or zero before the world arrived.</summary>
    public int PlayerId { get; private set; }

    public IReadOnlyList<RockData> Rocks { get; private set; } = [];

    public IReadOnlyList<SiteData> Sites { get; private set; } = [];

    public IReadOnlyDictionary<int, BuildingData> Buildings => _buildings;

    public IReadOnlyDictionary<int, TreeData> Trees => _trees;

    public IReadOnlyDictionary<int, LogData> Logs => _logs;

    public IReadOnlyDictionary<int, LootBoxData> Boxes => _boxes;

    public IReadOnlyDictionary<int, SurvivorData> Survivors => _survivors;

    public IReadOnlyList<ItemGrid> Stash => _stash;

    public IReadOnlyList<PlayerData> Players { get; private set; } = [];

    public CampData Camp { get; private set; } = new(1, false, 0, 0, 0);

    public SnapshotMessage Now { get; private set; } = new();

    public SelfMessage Self { get; private set; } = new();

    /// <summary>The player's own gear, as items.</summary>
    public Equipment Gear { get; private set; } = new();

    /// <summary>The gear of the survivor the player manages, as items, or null.</summary>
    public Equipment? OtherGear { get; private set; }

    /// <summary>The item in the player's hands, or null.</summary>
    public Item? Held => Gear.In(Self.Gear.Holding);

    public int Day => 1 + (int)(Now.ClockSeconds / DayClock.DayLength);

    /// <summary>How far the day has gone, from 0 at dawn to 1 at the next dawn.</summary>
    public float DayFraction => Now.ClockSeconds % DayClock.DayLength / DayClock.DayLength;

    public bool IsNight => DayFraction >= DayClock.Dusk;

    /// <summary>The player's own survivor as the last snapshot has it, or null while the player waits for one.</summary>
    public SurvivorState? Me => Now.Survivors.FirstOrDefault(survivor => survivor.Id == Self.SurvivorId);

    /// <summary>The contents of the loot box the player has open, as items, or null.</summary>
    public ItemGrid? OpenBox
    {
        get
        {
            if (!_boxes.TryGetValue(Self.OpenBoxId, out LootBoxData? data))
            {
                return null;
            }

            if (!ReferenceEquals(data, _openBoxData))
            {
                _openBoxData = data;
                _openBox = ItemCodec.ToGrid(data.Grid, Catalog);
            }

            return _openBox;
        }
    }

    /// <summary>Takes in a message from the host.</summary>
    public void Apply(HostMessage message)
    {
        switch (message)
        {
            case WorldMessage world:
                PlayerId = world.PlayerId;
                _isToldOfSelf = false;
                _hasLived = false;
                Rocks = world.Rocks;
                Sites = world.Sites;
                Clear();
                Apply(world.Everything);
                Now = world.Now;
                break;
            case ChangesMessage changes:
                Apply(changes);
                break;
            case SnapshotMessage snapshot:
                Now = snapshot;
                break;
            case SelfMessage self:
                Self = self;
                _isToldOfSelf = true;
                _hasLived |= self.SurvivorId != 0;
                Gear = ItemCodec.ToEquipment(self.Gear, Catalog);
                OtherGear = self.Other is null ? null : ItemCodec.ToEquipment(self.Other, Catalog);
                break;
            default:
                break;
        }
    }

    /// <summary>Counts the items of a kind in the stash.</summary>
    public int StashCount(string templateId)
    {
        return _stash.Sum(tab => tab.Count(templateId));
    }

    public bool CanAfford(IReadOnlyDictionary<string, int> cost)
    {
        return cost.All(price => StashCount(price.Key) >= price.Value);
    }

    /// <summary>Lists what the build menu offers.</summary>
    public IReadOnlyList<BuildOption> BuildOptions()
    {
        return [.. BuildingCatalog.All
            .Where(definition => definition.Kind != BuildingKind.CampCenter)
            .Select(definition => new BuildOption(
                definition,
                definition.MainLevelNeeded <= Camp.MainLevel,
                CanAfford(definition.Levels[0].Cost)))];
    }

    /// <summary>Tells why a building cannot be placed there, as far as this player knows. The host has the last word.</summary>
    public PlacementProblem CheckPlace(BuildingKind kind, GridCell origin, int quarterTurns)
    {
        BuildingDefinition definition = BuildingCatalog.Of(kind);
        if (definition.MainLevelNeeded > Camp.MainLevel)
        {
            return PlacementProblem.MainLevelTooLow;
        }

        Building plan = new(0, definition, origin, quarterTurns);
        if (plan.Cells().Any(cell => !WorldMap.Contains(cell)))
        {
            return PlacementProblem.OutsideTheMap;
        }

        _taken ??= TakenCells();
        if (plan.Cells().Any(_taken.Contains))
        {
            return PlacementProblem.GroundTaken;
        }

        return CanAfford(definition.Levels[0].Cost) ? PlacementProblem.None : PlacementProblem.CannotAfford;
    }

    /// <summary>
    /// Where the player stands in the game. A screen shows the end of the game, or tells a player without a
    /// survivor why they wait.
    /// </summary>
    public PlayerFate Fate => Camp.IsLost ? PlayerFate.CampLost
        : Self.SurvivorId != 0 || !_isToldOfSelf ? PlayerFate.Playing
        : _hasLived ? PlayerFate.Dead
        : PlayerFate.Waiting;

    /// <summary>
    /// Spends the chambered round of the weapon in hand on the player's own copy, so the screen can show the shot
    /// before the host answers, and says which round left the barrel. The host's next message about the gear
    /// replaces the copy.
    /// </summary>
    public TriggerResult PredictTrigger(out AmmoSpec? round)
    {
        round = null;
        if (Held is not Item { Template.Weapon: not null } gun || !WeaponAssembly.Measure(gun).IsComplete)
        {
            return TriggerResult.Incomplete;
        }

        if (gun.IsJammed)
        {
            return TriggerResult.Jammed;
        }

        if (gun.Chambered is null)
        {
            return TriggerResult.Empty;
        }

        round = gun.Chambered.Ammo;
        gun.Chambered = null;
        WeaponHandling.Chamber(gun);
        return round is null ? TriggerResult.Empty : TriggerResult.Fired;
    }

    private void Clear()
    {
        _buildings.Clear();
        _trees.Clear();
        _logs.Clear();
        _boxes.Clear();
        _survivors.Clear();
        _stash.Clear();
    }

    private void Apply(ChangesMessage changes)
    {
        Merge(_buildings, changes.Buildings, changes.RemovedBuildings, building => building.Id);
        Merge(_trees, changes.Trees, changes.RemovedTrees, tree => tree.Id);
        Merge(_logs, changes.Logs, changes.RemovedLogs, log => log.Id);
        Merge(_boxes, changes.Boxes, changes.RemovedBoxes, box => box.Id);
        Merge(_survivors, changes.Survivors, changes.RemovedSurvivors, survivor => survivor.Id);
        foreach (StashTabData tab in changes.StashTabs)
        {
            while (_stash.Count <= tab.Index)
            {
                _stash.Add(new ItemGrid(Core.Inventory.Stash.TabWidth, Core.Inventory.Stash.TabHeight));
            }

            _stash[tab.Index] = ItemCodec.ToGrid(tab.Grid, Catalog);
        }

        Players = changes.Players ?? Players;
        Camp = changes.Camp ?? Camp;
        if (changes.Buildings.Count + changes.RemovedBuildings.Count + changes.Trees.Count + changes.RemovedTrees.Count > 0)
        {
            _taken = null;
        }
    }

    private static void Merge<T>(Dictionary<int, T> known, IReadOnlyList<T> changed, IReadOnlyList<int> removed, System.Func<T, int> idOf)
    {
        foreach (T item in changed)
        {
            known[idOf(item)] = item;
        }

        foreach (int id in removed)
        {
            known.Remove(id);
        }
    }

    // The cells nothing can be built on: rocks, ruins, buildings and standing trees.
    private HashSet<GridCell> TakenCells()
    {
        HashSet<GridCell> taken = [.. Rocks.Select(rock => GridCell.At(new MapPoint(rock.X, rock.Z)))];
        foreach (SiteData site in Sites)
        {
            for (int x = 0; x < site.Width; x++)
            {
                for (int z = 0; z < site.Depth; z++)
                {
                    taken.Add(new GridCell(site.X + x, site.Z + z));
                }
            }
        }

        foreach (BuildingData building in _buildings.Values)
        {
            Building plan = new(0, BuildingCatalog.Of(building.Kind), new GridCell(building.X, building.Z), building.QuarterTurns);
            taken.UnionWith(plan.Cells());
        }

        taken.UnionWith(_trees.Values
            .Where(tree => tree.Stage != TreeStage.Stump)
            .Select(tree => GridCell.At(new MapPoint(tree.X, tree.Z))));
        return taken;
    }
}
