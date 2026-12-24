using System.Collections.Generic;
using System.Linq;
using KingdomZombies.Core.Inventory;
using KingdomZombies.Core.Items;
using KingdomZombies.Core.Loot;
using KingdomZombies.Core.Simulation;
using KingdomZombies.Core.Survivors;

namespace KingdomZombies.Core.Players;

/// <summary>
/// What a player can reach to move items: their own gear always, the stash when they stand at the main building,
/// and the loot box or the survivor they have opened while they stand beside it.
/// </summary>
public sealed class ItemReach
{
    /// <summary>How near the main building a player must be to use the stash.</summary>
    public const float StashDistance = 9f;

    /// <summary>How near a loot box or a survivor a player must be to open it.</summary>
    public const float OpenDistance = 3.5f;

    private readonly GameWorld _world;

    private ItemReach(GameWorld world, Survivor body, Survivor? other, LootBox? box, bool hasStash)
    {
        _world = world;
        Body = body;
        Other = other;
        Box = box;
        HasStash = hasStash;
    }

    public Survivor Body { get; }

    /// <summary>The other survivor whose gear the player manages, or null.</summary>
    public Survivor? Other { get; }

    public LootBox? Box { get; }

    public bool HasStash { get; }

    /// <summary>Works out what a player can reach now. Returns null for a player without a survivor.</summary>
    public static ItemReach? Of(GameWorld world, int playerId)
    {
        if (world.BodyOf(playerId) is not Survivor body || !world.Players.TryGetValue(playerId, out PlayerSeat? seat))
        {
            return null;
        }

        Survivor? other = world.Survivors.Find(seat.OpenSurvivorId);
        LootBox? box = world.Loot.Find(seat.OpenBoxId);
        return new ItemReach(
            world,
            body,
            other is { IsNpc: true } && other.Position.DistanceTo(body.Position) <= OpenDistance ? other : null,
            box is not null && box.Position.DistanceTo(body.Position) <= OpenDistance ? box : null,
            body.Position.DistanceTo(world.Camp.Main.Center) <= StashDistance);
    }

    /// <summary>Lists every block of cells in reach, with the blocks of the containers that lie in them.</summary>
    public IEnumerable<ItemGrid> Grids()
    {
        IEnumerable<ItemGrid> roots = Gear.Grids(Body.Equipment);
        if (Other is not null)
        {
            roots = roots.Concat(Gear.Grids(Other.Equipment));
        }

        if (HasStash)
        {
            roots = roots.Concat(_world.Camp.Stash.Tabs.SelectMany(WithInner));
        }

        return Box is null ? roots : roots.Concat(WithInner(Box.Grid));
    }

    public IEnumerable<Survivor> Bodies()
    {
        yield return Body;
        if (Other is not null)
        {
            yield return Other;
        }
    }

    /// <summary>Finds an item in reach by its number, also when it is fitted to a weapon.</summary>
    public ItemSpot? Find(int itemId)
    {
        foreach (ItemSpot spot in Spots())
        {
            if (spot.Item.Id == itemId)
            {
                return spot;
            }

            if (FindPart(spot.Item, itemId) is ItemSpot part)
            {
                return part;
            }
        }

        return null;
    }

    /// <summary>Returns the block of cells an address names, or null when it is out of reach.</summary>
    public ItemGrid? GridAt(StoreAddress address)
    {
        switch (address.Kind)
        {
            case StoreKind.StashTab when HasStash:
                IReadOnlyList<ItemGrid> tabs = _world.Camp.Stash.Tabs;
                return address.Index >= 0 && address.Index < tabs.Count ? tabs[address.Index] : null;
            case StoreKind.Pockets:
                return Bodies().FirstOrDefault(body => body.Id == address.Owner)?.Equipment.Pockets;
            case StoreKind.LootBox:
                return Box is not null && Box.Id == address.Owner ? Box.Grid : null;
            case StoreKind.ContainerGrid:
                Item? container = Find(address.Owner)?.Item;
                return container is not null && address.Index >= 0 && address.Index < container.Grids.Count
                    ? container.Grids[address.Index]
                    : null;
            default:
                return null;
        }
    }

    /// <summary>Tells everyone who sees them that the stores in reach changed.</summary>
    public void Touch()
    {
        Body.TouchGear();
        Other?.TouchGear();
        if (HasStash)
        {
            _world.Camp.Stash.Touch();
        }

        if (Box is not null)
        {
            _world.Loot.Touch(Box);
        }
    }

    private static IEnumerable<ItemGrid> WithInner(ItemGrid grid)
    {
        yield return grid;
        foreach (GridPlacement placement in grid.Placements)
        {
            foreach (ItemGrid inner in Gear.GridsIn(placement.Item))
            {
                yield return inner;
            }
        }
    }

    private static ItemSpot? FindPart(Item holder, int itemId)
    {
        foreach (KeyValuePair<string, Item> part in holder.Parts)
        {
            if (part.Value.Id == itemId)
            {
                return new ItemSpot(part.Value, holder, part.Key);
            }

            if (FindPart(part.Value, itemId) is ItemSpot deeper)
            {
                return deeper;
            }
        }

        return null;
    }

    // Every item that lies in a cell or sits in a gear slot within reach.
    private IEnumerable<ItemSpot> Spots()
    {
        foreach (Survivor body in Bodies())
        {
            foreach (KeyValuePair<EquipmentSlot, Item> worn in body.Equipment.Slots)
            {
                yield return new ItemSpot(worn.Value, body.Equipment, worn.Key);
            }
        }

        foreach (ItemGrid grid in Grids())
        {
            foreach (GridPlacement placement in grid.Placements)
            {
                yield return new ItemSpot(placement.Item, grid);
            }
        }
    }
}
