using System;
using System.Collections.Generic;
using System.Linq;
using KingdomZombies.Core.Items;

namespace KingdomZombies.Core.Inventory;

/// <summary>
/// A block of cells that holds items: a tab of the stash, a backpack, a pocket of a rig, a crate. An item covers a
/// rectangle of cells, and no two items share a cell.
/// </summary>
public sealed class ItemGrid
{
    private readonly List<GridPlacement> _placements = [];

    public ItemGrid(int width, int height)
    {
        Width = width;
        Height = height;
    }

    public int Width { get; }

    public int Height { get; }

    public IReadOnlyList<GridPlacement> Placements => _placements;

    public bool IsEmpty => _placements.Count == 0;

    public GridPlacement? Find(Item item)
    {
        return _placements.Find(placement => ReferenceEquals(placement.Item, item));
    }

    public GridPlacement? At(int x, int y)
    {
        return _placements.Find(placement => placement.Covers(x, y));
    }

    /// <summary>Tells whether the item fits at the cell, not counting the cells it covers now.</summary>
    public bool CanPlace(Item item, int x, int y, bool isRotated)
    {
        int width = isRotated ? item.Template.Height : item.Template.Width;
        int height = isRotated ? item.Template.Width : item.Template.Height;
        if (x < 0 || y < 0 || x + width > Width || y + height > Height)
        {
            return false;
        }

        return !_placements.Exists(
            placement => !ReferenceEquals(placement.Item, item) && placement.Overlaps(x, y, width, height));
    }

    /// <summary>Puts the item at the cell, moving it there when it already lies in this block.</summary>
    public bool TryPlace(Item item, int x, int y, bool isRotated)
    {
        if (!CanPlace(item, x, y, isRotated))
        {
            return false;
        }

        Remove(item);
        _placements.Add(new GridPlacement(item, x, y, isRotated));
        return true;
    }

    /// <summary>
    /// Stores the item wherever there is room. Pieces first top up stacks of the same template; what is left takes
    /// the first free cells, turned if that is the only way. Returns false when pieces are left over in the item.
    /// </summary>
    public bool TryAdd(Item item)
    {
        TopUpStacks(item);
        if (item.Count == 0)
        {
            return true;
        }

        foreach (bool isRotated in Turns(item))
        {
            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    if (TryPlace(item, x, y, isRotated))
                    {
                        return true;
                    }
                }
            }
        }

        return false;
    }

    public bool Remove(Item item)
    {
        return _placements.RemoveAll(placement => ReferenceEquals(placement.Item, item)) > 0;
    }

    /// <summary>Counts the pieces of one template in this block.</summary>
    public int Count(string templateId)
    {
        return _placements.Where(placement => placement.Item.Template.Id == templateId).Sum(placement => placement.Item.Count);
    }

    /// <summary>Takes up to the given number of pieces of one template and returns how many it took.</summary>
    public int Take(string templateId, int count)
    {
        int taken = 0;
        foreach (GridPlacement placement in _placements.Where(placement => placement.Item.Template.Id == templateId).ToList())
        {
            int share = Math.Min(count - taken, placement.Item.Count);
            placement.Item.Count -= share;
            taken += share;
            if (placement.Item.Count == 0)
            {
                _placements.Remove(placement);
            }

            if (taken == count)
            {
                break;
            }
        }

        return taken;
    }

    private static bool[] Turns(Item item)
    {
        return item.Template.Width == item.Template.Height ? [false] : [false, true];
    }

    private void TopUpStacks(Item item)
    {
        if (!item.Template.IsStackable)
        {
            return;
        }

        foreach (GridPlacement placement in _placements)
        {
            Item stack = placement.Item;
            if (ReferenceEquals(stack, item) || stack.Template != item.Template)
            {
                continue;
            }

            int moved = Math.Min(item.Count, item.Template.MaxStack - stack.Count);
            stack.Count += moved;
            item.Count -= moved;
            if (item.Count == 0)
            {
                return;
            }
        }
    }
}
