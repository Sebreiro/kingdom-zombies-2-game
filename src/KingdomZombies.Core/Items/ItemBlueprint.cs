using System;
using System.Collections.Generic;

namespace KingdomZombies.Core.Items;

/// <summary>
/// A recipe for a ready-made item: a template with the parts fitted to it, the rounds in it and what lies inside.
/// A rifle variant is a blueprint, and so is a crate's worth of loot.
/// </summary>
public sealed record ItemBlueprint(string TemplateId)
{
    public int Count { get; init; } = 1;

    /// <summary>The parts by slot, each a blueprint of its own.</summary>
    public IReadOnlyDictionary<string, ItemBlueprint> Parts { get; init; } =
        new Dictionary<string, ItemBlueprint>(StringComparer.Ordinal);

    /// <summary>The ammunition a magazine is filled with, or that a weapon has chambered.</summary>
    public string? Rounds { get; init; }

    /// <summary>What lies inside the item's cells.</summary>
    public IReadOnlyList<ItemBlueprint> Contents { get; init; } = [];

    /// <summary>Returns this blueprint with one more part.</summary>
    public ItemBlueprint With(string slotId, ItemBlueprint part)
    {
        Dictionary<string, ItemBlueprint> parts = new(Parts, StringComparer.Ordinal) { [slotId] = part };
        return this with { Parts = parts };
    }

    /// <summary>Returns this blueprint with one more part that has no parts of its own.</summary>
    public ItemBlueprint With(string slotId, string templateId)
    {
        return With(slotId, new ItemBlueprint(templateId));
    }
}
