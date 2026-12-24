using System;
using System.Collections.Generic;
using System.Linq;
using KingdomZombies.Core.Inventory;

namespace KingdomZombies.Core.Items;

/// <summary>
/// One item in the world: a stack of pieces of one template with its own wear, contents and fitted parts. An item
/// keeps its number for as long as it exists, so every machine can name it.
/// </summary>
public sealed class Item
{
    private readonly Dictionary<string, Item> _parts = new(StringComparer.Ordinal);
    private readonly List<ItemTemplate> _rounds = [];

    public Item(int id, ItemTemplate template, int count = 1)
    {
        Id = id;
        Template = template;
        Count = count;
        Durability = template.Armor?.Durability ?? 100f;
        Charges = template.Medical?.Charges ?? 0f;
        Grids = [.. template.Storage.Select(size => new ItemGrid(size.Width, size.Height))];
    }

    public int Id { get; }

    public ItemTemplate Template { get; }

    /// <summary>The number of pieces in this stack.</summary>
    public int Count { get; set; }

    /// <summary>What is left of the armor's durability, or of a weapon's condition in percent.</summary>
    public float Durability { get; set; }

    /// <summary>What is left in a medical item.</summary>
    public float Charges { get; set; }

    /// <summary>The blocks of cells inside this item.</summary>
    public IReadOnlyList<ItemGrid> Grids { get; }

    /// <summary>The parts fitted to this item, by slot.</summary>
    public IReadOnlyDictionary<string, Item> Parts => _parts;

    /// <summary>The rounds in this magazine, in the order they were loaded. The last one is fired first.</summary>
    public IReadOnlyList<ItemTemplate> Rounds => _rounds;

    /// <summary>The round in the chamber of this weapon.</summary>
    public ItemTemplate? Chambered { get; set; }

    /// <summary>Which of the weapon's fire modes is selected.</summary>
    public int FireModeIndex { get; set; }

    public bool IsJammed { get; set; }

    /// <summary>Whether the light or laser on this part is switched on.</summary>
    public bool IsSwitchedOn { get; set; }

    /// <summary>The weight of the stack with everything in it and on it, in kilograms.</summary>
    public float TotalWeight
    {
        get
        {
            float contents = Grids.Sum(grid => grid.Placements.Sum(placement => placement.Item.TotalWeight));
            float parts = _parts.Values.Sum(part => part.TotalWeight);
            float rounds = _rounds.Sum(round => round.Weight) + (Chambered?.Weight ?? 0f);
            return (Template.Weight * Count) + contents + parts + rounds;
        }
    }

    public Item? PartIn(string slotId)
    {
        return _parts.GetValueOrDefault(slotId);
    }

    public void SetPart(string slotId, Item part)
    {
        _parts[slotId] = part;
    }

    public bool RemovePart(string slotId)
    {
        return _parts.Remove(slotId);
    }

    public void PushRound(ItemTemplate round)
    {
        _rounds.Add(round);
    }

    /// <summary>Takes the top round out of the magazine, or returns null when it is empty.</summary>
    public ItemTemplate? PopRound()
    {
        if (_rounds.Count == 0)
        {
            return null;
        }

        ItemTemplate round = _rounds[^1];
        _rounds.RemoveAt(_rounds.Count - 1);
        return round;
    }
}
