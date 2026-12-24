using System.Linq;
using KingdomZombies.Core.Inventory;
using KingdomZombies.Core.Items;
using KingdomZombies.Core.Loot;
using KingdomZombies.Core.Simulation;
using KingdomZombies.Core.Weapons;

namespace KingdomZombies.Core.Players;

/// <summary>
/// Moves items for a player: from cell to cell, into and out of gear slots, onto and off weapons, to the ground.
/// A move that cannot be done leaves everything as it was.
/// </summary>
public static class ItemMover
{
    /// <summary>
    /// Moves an item in reach to a place in reach. In a block of cells, x and y name the top left cell, or x is
    /// negative for the first place with room. An item dropped on a stack of its kind joins the stack.
    /// </summary>
    public static bool Move(GameWorld world, int playerId, int itemId, StoreAddress to, int x, int y, bool isRotated)
    {
        if (ItemReach.Of(world, playerId) is not ItemReach reach || reach.Find(itemId) is not ItemSpot spot)
        {
            return false;
        }

        bool isMoved = to.Kind switch
        {
            StoreKind.EquipmentSlot => Wear(reach, spot, to),
            StoreKind.PartSlot => Fit(reach, spot, to),
            StoreKind.Ground => Drop(world, reach, spot),
            _ => Place(world, reach, spot, to, x, y, isRotated),
        };
        if (isMoved)
        {
            reach.Touch();
        }

        return isMoved;
    }

    /// <summary>Takes a number of items off a stack and puts them in a free place of the same block of cells.</summary>
    public static bool Split(GameWorld world, int playerId, int itemId, int count)
    {
        if (ItemReach.Of(world, playerId) is not ItemReach reach || reach.Find(itemId) is not { Grid: ItemGrid grid } spot
            || count <= 0 || count >= spot.Item.Count)
        {
            return false;
        }

        Item part = world.Items.Split(spot.Item, count);
        if (!PlaceApart(grid, part))
        {
            spot.Item.Count += count;
            return false;
        }

        reach.Touch();
        return true;
    }

    /// <summary>Pushes loose rounds into a magazine, as many as fit.</summary>
    public static bool LoadMagazine(GameWorld world, int playerId, int magazineId, int roundsId)
    {
        if (ItemReach.Of(world, playerId) is not ItemReach reach || reach.Find(magazineId) is not ItemSpot magazine
            || reach.Find(roundsId) is not ItemSpot rounds || WeaponHandling.LoadRounds(magazine.Item, rounds.Item) == 0)
        {
            return false;
        }

        if (rounds.Item.Count <= 0)
        {
            rounds.Remove();
        }

        reach.Touch();
        return true;
    }

    /// <summary>Takes every round out of a magazine and puts the rounds with the player, or on the ground.</summary>
    public static bool UnloadMagazine(GameWorld world, int playerId, int magazineId)
    {
        if (ItemReach.Of(world, playerId) is not ItemReach reach || reach.Find(magazineId) is not ItemSpot magazine
            || magazine.Item.Rounds.Count == 0)
        {
            return false;
        }

        while (magazine.Item.PopRound() is ItemTemplate round)
        {
            Item loose = world.Items.Create(round.Id);
            if (!Gear.TryStow(reach.Body.Equipment, loose))
            {
                LootBox pile = world.Loot.PileAt(reach.Body.Position);
                pile.Grid.TryAdd(loose);
                world.Loot.Touch(pile);
            }
        }

        reach.Touch();
        return true;
    }

    private static bool Place(GameWorld world, ItemReach reach, ItemSpot spot, StoreAddress to, int x, int y, bool isRotated)
    {
        Item item = spot.Item;
        if (to.Kind == StoreKind.StashTab && to.Index < 0 && reach.HasStash)
        {
            spot.Remove();
            world.Camp.Stash.Add(item);
            return true;
        }

        if (reach.GridAt(to) is not ItemGrid grid || Gear.GridsIn(item).Contains(grid))
        {
            return false;
        }

        if (x >= 0 && grid.At(x, y)?.Item is Item target && !ReferenceEquals(target, item))
        {
            return Merge(spot, target);
        }

        int before = item.Count;
        spot.Remove();
        if (x < 0 ? grid.TryAdd(item) : grid.TryPlace(item, x, y, isRotated))
        {
            return true;
        }

        // A stack can top up the stacks that are there and still have pieces left: those stay where they were,
        // and the move counts, so that everyone is told about both ends.
        spot.Restore();
        return item.Count != before;
    }

    private static bool Merge(ItemSpot spot, Item target)
    {
        Item item = spot.Item;
        if (target.Template != item.Template || !item.Template.IsStackable)
        {
            return false;
        }

        int moved = System.Math.Min(item.Count, item.Template.MaxStack - target.Count);
        if (moved <= 0)
        {
            return false;
        }

        target.Count += moved;
        item.Count -= moved;
        if (item.Count == 0)
        {
            spot.Remove();
        }

        return true;
    }

    private static bool Wear(ItemReach reach, ItemSpot spot, StoreAddress to)
    {
        if (reach.Bodies().FirstOrDefault(body => body.Id == to.Owner) is not Survivors.Survivor wearer)
        {
            return false;
        }

        var slot = (EquipmentSlot)to.Index;
        if (wearer.Equipment.In(slot) is not null)
        {
            return false;
        }

        spot.Remove();
        if (wearer.Equipment.TryEquip(spot.Item, slot))
        {
            return true;
        }

        spot.Restore();
        return false;
    }

    private static bool Fit(ItemReach reach, ItemSpot spot, StoreAddress to)
    {
        if (reach.Find(to.Owner)?.Item is not Item parent || ReferenceEquals(parent, spot.Item))
        {
            return false;
        }

        spot.Remove();
        if (!WeaponAssembly.Fits(parent, to.Key, spot.Item))
        {
            spot.Restore();
            return false;
        }

        parent.SetPart(to.Key, spot.Item);
        if (to.Key == WeaponAssembly.MagazineSlot)
        {
            WeaponHandling.Chamber(parent);
        }

        return true;
    }

    private static bool Drop(GameWorld world, ItemReach reach, ItemSpot spot)
    {
        LootBox pile = world.Loot.PileAt(reach.Body.Position);
        int before = spot.Item.Count;
        spot.Remove();
        bool isAllDown = pile.Grid.TryAdd(spot.Item);
        if (!isAllDown)
        {
            spot.Restore();
        }

        world.Loot.Touch(pile);
        return isAllDown || spot.Item.Count != before;
    }

    private static bool PlaceApart(ItemGrid grid, Item item)
    {
        for (int y = 0; y < grid.Height; y++)
        {
            for (int x = 0; x < grid.Width; x++)
            {
                if (grid.TryPlace(item, x, y, isRotated: false))
                {
                    return true;
                }
            }
        }

        return false;
    }
}
