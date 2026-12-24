using System.Collections.Generic;
using System.Linq;
using KingdomZombies.Core.Items;

namespace KingdomZombies.Core.Inventory;

/// <summary>
/// The store of the camp in the main building: tabs of cells, with a new tab whenever the others are full. Everything
/// the camp owns lies here as items, and buildings are paid for out of it.
/// </summary>
public sealed class Stash
{
    public const int TabWidth = 10;
    public const int TabHeight = 12;

    private readonly List<ItemGrid> _tabs = [new ItemGrid(TabWidth, TabHeight)];

    public IReadOnlyList<ItemGrid> Tabs => _tabs;

    /// <summary>Grows by one with every change, so a screen knows when to read the stash again.</summary>
    public int Version { get; private set; }

    /// <summary>Stores an item in the first tab with room, and opens a new tab when none has.</summary>
    public void Add(Item item)
    {
        Version++;
        if (_tabs.Exists(tab => tab.TryAdd(item)))
        {
            return;
        }

        ItemGrid tab = new(TabWidth, TabHeight);
        _tabs.Add(tab);
        tab.TryAdd(item);
    }

    /// <summary>Opens an empty tab at the end and returns its number.</summary>
    public int AddTab()
    {
        Version++;
        _tabs.Add(new ItemGrid(TabWidth, TabHeight));
        return _tabs.Count - 1;
    }

    public int Count(string templateId)
    {
        return _tabs.Sum(tab => tab.Count(templateId));
    }

    public bool Holds(IReadOnlyDictionary<string, int> cost)
    {
        return cost.All(entry => Count(entry.Key) >= entry.Value);
    }

    /// <summary>Takes the pieces out of the stash, or takes nothing and returns false when some are missing.</summary>
    public bool TryPay(IReadOnlyDictionary<string, int> cost)
    {
        if (!Holds(cost))
        {
            return false;
        }

        foreach (KeyValuePair<string, int> entry in cost)
        {
            Take(entry.Key, entry.Value);
        }

        return true;
    }

    /// <summary>Takes up to the given number of pieces of one template and returns how many it took.</summary>
    public int Take(string templateId, int count)
    {
        Version++;
        int taken = 0;
        foreach (ItemGrid tab in _tabs)
        {
            taken += tab.Take(templateId, count - taken);
            if (taken == count)
            {
                break;
            }
        }

        return taken;
    }

    /// <summary>Tells the stash that something moved an item in one of its tabs directly.</summary>
    public void Touch()
    {
        Version++;
    }
}
