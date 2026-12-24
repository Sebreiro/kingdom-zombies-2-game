using System;
using System.Collections.Generic;
using System.Linq;
using KingdomZombies.Application.Messages;
using KingdomZombies.Application.Mirror;
using KingdomZombies.Core.Inventory;
using KingdomZombies.Core.Items;

namespace KingdomZombies.Game.Bags;

/// <summary>
/// Everything the inventory screen shows at one moment: the player's gear and the one store in reach, with the
/// address of every place. The mirror replaces its items with every news from the host, so a map is read once and
/// thrown away when <see cref="IsCurrent"/> turns false.
/// </summary>
internal sealed class ReachMap
{
    private readonly SelfMessage _self;
    private readonly ItemGrid? _box;
    private readonly ItemGrid[] _tabs;

    public ReachMap(ClientWorld client)
    {
        _self = client.Self;
        _box = client.OpenBox;
        _tabs = [.. client.Stash];
        Own = client.Gear;
        Other = client.OtherGear;
        Kind = Other is not null ? ReachKind.Survivor
            : _box is not null ? ReachKind.LootBox
            : _self.HasStash ? ReachKind.Stash
            : ReachKind.Nothing;
        OwnGrids = [.. GridsOf(Own, OwnId, isOwn: true)];
        StoreGrids = [.. GridsOfStore()];
    }

    public Equipment Own { get; }

    /// <summary>The gear of the survivor the player manages, or null.</summary>
    public Equipment? Other { get; }

    public ReachKind Kind { get; }

    public int OwnId => _self.SurvivorId;

    public int OtherId => _self.Other?.SurvivorId ?? 0;

    public string OtherName => _self.Other?.Name ?? "";

    /// <summary>Whether the host lets the player use the stash now, also while the screen shows another store.</summary>
    public bool HasStash => _self.HasStash;

    public EquipmentSlot Holding => _self.Gear.Holding;

    public HealthData Health => _self.Health;

    /// <summary>The pockets and the blocks of every container the player wears.</summary>
    public IReadOnlyList<ShownGrid> OwnGrids { get; }

    /// <summary>The blocks of the store in reach. For the stash that is every tab, in order.</summary>
    public IReadOnlyList<ShownGrid> StoreGrids { get; }

    /// <summary>Tells whether a block of cells has room for some of the item. Only a hint: the host decides.</summary>
    public static bool HasRoom(ItemGrid grid, Item item)
    {
        if (Gear.GridsIn(item).Contains(grid))
        {
            return false;
        }

        ItemTemplate template = item.Template;
        if (template.IsStackable && grid.Placements.Any(placement => !ReferenceEquals(placement.Item, item)
            && placement.Item.Template == template && placement.Item.Count < template.MaxStack))
        {
            return true;
        }

        bool canTurn = template.Width != template.Height;
        for (int y = 0; y < grid.Height; y++)
        {
            for (int x = 0; x < grid.Width; x++)
            {
                if (grid.CanPlace(item, x, y, isRotated: false) || (canTurn && grid.CanPlace(item, x, y, isRotated: true)))
                {
                    return true;
                }
            }
        }

        return false;
    }

    /// <summary>Tells whether the mirror still holds the objects this map was read from.</summary>
    public bool IsCurrent(ClientWorld client)
    {
        return ReferenceEquals(client.Self, _self) && ReferenceEquals(client.OpenBox, _box)
            && client.Stash.Count == _tabs.Length && client.Stash.SequenceEqual(_tabs);
    }

    /// <summary>Lists the pockets of a survivor and the blocks of every container they wear.</summary>
    public static IEnumerable<ShownGrid> GridsOf(Equipment equipment, int survivorId, bool isOwn)
    {
        yield return new ShownGrid(equipment.Pockets, new StoreAddress(StoreKind.Pockets, survivorId), isOwn, "Pockets");
        foreach (EquipmentSlot slot in Enum.GetValues<EquipmentSlot>())
        {
            if (equipment.In(slot) is not Item worn)
            {
                continue;
            }

            for (int index = 0; index < worn.Grids.Count; index++)
            {
                StoreAddress address = new(StoreKind.ContainerGrid, worn.Id, index);
                yield return new ShownGrid(worn.Grids[index], address, isOwn, worn.Template.Name);
            }
        }
    }

    /// <summary>Lists every item on the screen that lies in a cell or sits in a gear slot.</summary>
    public IEnumerable<ItemPlace> Items()
    {
        IEnumerable<ItemPlace> worn = Worn(Own, OwnId, isOwn: true);
        if (Other is not null)
        {
            worn = worn.Concat(Worn(Other, OtherId, isOwn: false));
        }

        foreach (ItemPlace place in worn)
        {
            yield return place;
        }

        foreach (ShownGrid shown in OwnGrids.Concat(StoreGrids))
        {
            foreach (GridPlacement placement in shown.Grid.Placements)
            {
                yield return new ItemPlace(
                    placement.Item, shown.Address, shown.IsOwn, shown.Grid, placement.X, placement.Y, placement.IsRotated);
            }
        }
    }

    /// <summary>Finds an item on the screen by its number, also when it is fitted to a weapon.</summary>
    public ItemPlace? Find(int itemId)
    {
        if (itemId == 0)
        {
            return null;
        }

        foreach (ItemPlace place in Items())
        {
            if (place.Item.Id == itemId)
            {
                return place;
            }

            if (FindPart(place.Item, itemId, place.IsOwn) is ItemPlace part)
            {
                return part;
            }
        }

        return null;
    }

    /// <summary>
    /// Picks the place on one side that seems to have room for the item: a block of cells first, an empty gear slot
    /// after that. Returns null when the side has none.
    /// </summary>
    public StoreAddress? RoomFor(Item item, bool isOwnSide, int stashTab = -1)
    {
        IReadOnlyList<ShownGrid> grids = isOwnSide ? OwnGrids : StoreGrids;
        if (!isOwnSide && Kind == ReachKind.Stash)
        {
            // A full tab is no reason to stop: the stash opens a new tab when none has room.
            bool fitsShownTab = stashTab >= 0 && stashTab < grids.Count && HasRoom(grids[stashTab].Grid, item);
            return fitsShownTab ? grids[stashTab].Address : new StoreAddress(StoreKind.StashTab, 0, -1);
        }

        if (grids.FirstOrDefault(shown => HasRoom(shown.Grid, item)) is ShownGrid free)
        {
            return free.Address;
        }

        Equipment? wearer = isOwnSide ? Own : Other;
        if (wearer is null)
        {
            return null;
        }

        foreach (EquipmentSlot slot in Enum.GetValues<EquipmentSlot>())
        {
            if (wearer.CanEquip(item, slot))
            {
                return new StoreAddress(StoreKind.EquipmentSlot, isOwnSide ? OwnId : OtherId, (int)slot);
            }
        }

        return null;
    }

    private static IEnumerable<ItemPlace> Worn(Equipment equipment, int survivorId, bool isOwn)
    {
        foreach (KeyValuePair<EquipmentSlot, Item> worn in equipment.Slots)
        {
            yield return new ItemPlace(worn.Value, new StoreAddress(StoreKind.EquipmentSlot, survivorId, (int)worn.Key), isOwn);
        }
    }

    private static ItemPlace? FindPart(Item holder, int itemId, bool isOwn)
    {
        foreach (KeyValuePair<string, Item> part in holder.Parts)
        {
            if (part.Value.Id == itemId)
            {
                return new ItemPlace(part.Value, new StoreAddress(StoreKind.PartSlot, holder.Id, 0, part.Key), isOwn);
            }

            if (FindPart(part.Value, itemId, isOwn) is ItemPlace deeper)
            {
                return deeper;
            }
        }

        return null;
    }

    private IEnumerable<ShownGrid> GridsOfStore()
    {
        switch (Kind)
        {
            case ReachKind.Survivor when Other is not null:
                return GridsOf(Other, OtherId, isOwn: false);
            case ReachKind.LootBox when _box is not null:
                return [new ShownGrid(_box, new StoreAddress(StoreKind.LootBox, _self.OpenBoxId), IsOwn: false, "Loot")];
            case ReachKind.Stash:
                return _tabs.Select((tab, index) => new ShownGrid(
                    tab, new StoreAddress(StoreKind.StashTab, 0, index), IsOwn: false, $"{index + 1}"));
            default:
                return [];
        }
    }
}
