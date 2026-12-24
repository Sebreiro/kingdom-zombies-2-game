using System.Collections.Generic;
using KingdomZombies.Core.Items;

namespace KingdomZombies.Core.Inventory;

/// <summary>Walks through everything a survivor carries: the pockets, the worn containers and what lies inside them.</summary>
public static class Gear
{
    /// <summary>Lists every grid of cells on a survivor, the pockets first.</summary>
    public static IEnumerable<ItemGrid> Grids(Equipment equipment)
    {
        yield return equipment.Pockets;
        foreach (Item worn in equipment.Slots.Values)
        {
            foreach (ItemGrid grid in GridsIn(worn))
            {
                yield return grid;
            }
        }
    }

    /// <summary>Lists the grids of a container and of every container inside it.</summary>
    public static IEnumerable<ItemGrid> GridsIn(Item container)
    {
        foreach (ItemGrid grid in container.Grids)
        {
            yield return grid;
            foreach (GridPlacement placement in grid.Placements)
            {
                foreach (ItemGrid inner in GridsIn(placement.Item))
                {
                    yield return inner;
                }
            }
        }
    }

    /// <summary>Lists every item that lies in a cell somewhere on a survivor, with the grid it lies in.</summary>
    public static IEnumerable<(ItemGrid Grid, Item Item)> Stowed(Equipment equipment)
    {
        foreach (ItemGrid grid in Grids(equipment))
        {
            foreach (GridPlacement placement in grid.Placements)
            {
                yield return (grid, placement.Item);
            }
        }
    }

    /// <summary>Puts an item into the first grid on a survivor that has room. Returns false when none has.</summary>
    public static bool TryStow(Equipment equipment, Item item)
    {
        foreach (ItemGrid grid in Grids(equipment))
        {
            if (grid.TryAdd(item))
            {
                return true;
            }
        }

        return false;
    }
}
