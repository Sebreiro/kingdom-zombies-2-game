using System;
using System.Collections.Generic;

namespace KingdomZombies.Core.Items;

/// <summary>Every item template of the game, found by its id.</summary>
public sealed class ItemCatalog
{
    private readonly Dictionary<string, ItemTemplate> _templates = new(StringComparer.Ordinal);

    public ItemCatalog(IEnumerable<ItemTemplate> templates)
    {
        foreach (ItemTemplate template in templates)
        {
            if (!_templates.TryAdd(template.Id, template))
            {
                throw new ArgumentException($"Two item templates have the id {template.Id}.", nameof(templates));
            }
        }
    }

    public IReadOnlyCollection<ItemTemplate> All => _templates.Values;

    public ItemTemplate this[string id] => _templates.TryGetValue(id, out ItemTemplate? template)
        ? template
        : throw new KeyNotFoundException($"No item template has the id {id}.");

    public bool Contains(string id)
    {
        return _templates.ContainsKey(id);
    }
}
