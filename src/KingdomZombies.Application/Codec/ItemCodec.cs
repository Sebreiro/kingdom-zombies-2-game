using System;
using System.Collections.Generic;
using System.Linq;
using KingdomZombies.Application.Messages;
using KingdomZombies.Core.Inventory;
using KingdomZombies.Core.Items;
using KingdomZombies.Core.Survivors;

namespace KingdomZombies.Application.Codec;

/// <summary>
/// Turns items, blocks of cells and gear into what is sent, and back. A player's game rebuilds the same items from
/// it, so the rules for parts, cells and weapons work on a player's screen as they do on the host.
/// </summary>
public static class ItemCodec
{
    public static ItemData ToData(Item item)
    {
        return new ItemData
        {
            Id = item.Id,
            Template = item.Template.Id,
            Count = item.Count,
            Durability = item.Durability,
            Charges = item.Charges,
            Grids = [.. item.Grids.Select(ToData)],
            Parts = item.Parts.ToDictionary(part => part.Key, part => ToData(part.Value), StringComparer.Ordinal),
            Rounds = Runs(item.Rounds),
            Chambered = item.Chambered?.Id,
            FireModeIndex = item.FireModeIndex,
            IsJammed = item.IsJammed,
            IsSwitchedOn = item.IsSwitchedOn,
        };
    }

    public static GridData ToData(ItemGrid grid)
    {
        return new GridData(
            grid.Width,
            grid.Height,
            [.. grid.Placements.Select(placement => new PlacedItemData(ToData(placement.Item), placement.X, placement.Y, placement.IsRotated))]);
    }

    public static GearData ToData(Survivor survivor)
    {
        return new GearData
        {
            SurvivorId = survivor.Id,
            Name = survivor.Name,
            Slots = survivor.Equipment.Slots.ToDictionary(slot => slot.Key, slot => ToData(slot.Value)),
            Pockets = ToData(survivor.Equipment.Pockets),
            Holding = survivor.Holding,
        };
    }

    public static Item ToItem(ItemData data, ItemCatalog catalog)
    {
        Item item = new(data.Id, catalog[data.Template], data.Count)
        {
            Durability = data.Durability,
            Charges = data.Charges,
            Chambered = data.Chambered is null ? null : catalog[data.Chambered],
            FireModeIndex = data.FireModeIndex,
            IsJammed = data.IsJammed,
            IsSwitchedOn = data.IsSwitchedOn,
        };
        foreach (KeyValuePair<string, ItemData> part in data.Parts)
        {
            item.SetPart(part.Key, ToItem(part.Value, catalog));
        }

        foreach (RoundRun run in data.Rounds)
        {
            for (int index = 0; index < run.Count; index++)
            {
                item.PushRound(catalog[run.Template]);
            }
        }

        for (int index = 0; index < Math.Min(item.Grids.Count, data.Grids.Count); index++)
        {
            Fill(item.Grids[index], data.Grids[index], catalog);
        }

        return item;
    }

    public static ItemGrid ToGrid(GridData data, ItemCatalog catalog)
    {
        ItemGrid grid = new(data.Width, data.Height);
        Fill(grid, data, catalog);
        return grid;
    }

    public static Equipment ToEquipment(GearData data, ItemCatalog catalog)
    {
        Equipment equipment = new();
        foreach (KeyValuePair<EquipmentSlot, ItemData> slot in data.Slots)
        {
            equipment.TryEquip(ToItem(slot.Value, catalog), slot.Key);
        }

        Fill(equipment.Pockets, data.Pockets, catalog);
        return equipment;
    }

    private static void Fill(ItemGrid grid, GridData data, ItemCatalog catalog)
    {
        foreach (PlacedItemData placed in data.Items)
        {
            grid.TryPlace(ToItem(placed.Item, catalog), placed.X, placed.Y, placed.IsRotated);
        }
    }

    private static List<RoundRun> Runs(IReadOnlyList<ItemTemplate> rounds)
    {
        List<RoundRun> runs = [];
        foreach (ItemTemplate round in rounds)
        {
            if (runs.Count > 0 && runs[^1].Template == round.Id)
            {
                runs[^1] = runs[^1] with { Count = runs[^1].Count + 1 };
            }
            else
            {
                runs.Add(new RoundRun(round.Id, 1));
            }
        }

        return runs;
    }
}
