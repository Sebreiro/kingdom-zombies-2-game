using System.Collections.Generic;
using KingdomZombies.Core.Inventory;

namespace KingdomZombies.Core.Items;

/// <summary>Makes the items of one world and gives each its number.</summary>
public sealed class ItemFactory
{
    private readonly IdSource _ids;

    public ItemFactory(ItemCatalog catalog, IdSource ids)
    {
        Catalog = catalog;
        _ids = ids;
    }

    public ItemCatalog Catalog { get; }

    public Item Create(string templateId, int count = 1)
    {
        return new Item(_ids.Next(), Catalog[templateId], count);
    }

    /// <summary>Builds an item with its parts, rounds and contents. What does not fit in the cells is left out.</summary>
    public Item Build(ItemBlueprint blueprint)
    {
        Item item = Create(blueprint.TemplateId, blueprint.Count);
        foreach (KeyValuePair<string, ItemBlueprint> part in blueprint.Parts)
        {
            item.SetPart(part.Key, Build(part.Value));
        }

        if (blueprint.Rounds is not null)
        {
            Fill(item, Catalog[blueprint.Rounds]);
        }

        foreach (ItemBlueprint content in blueprint.Contents)
        {
            Store(item, Build(content));
        }

        return item;
    }

    /// <summary>Splits a stack: returns a new item with the given number of pieces taken from it.</summary>
    public Item Split(Item stack, int count)
    {
        stack.Count -= count;
        return new Item(_ids.Next(), stack.Template, count);
    }

    private static void Fill(Item item, ItemTemplate round)
    {
        if (item.Template.Magazine is not null)
        {
            for (int index = 0; index < item.Template.Magazine.Capacity; index++)
            {
                item.PushRound(round);
            }
        }
        else if (item.Template.Weapon is not null)
        {
            item.Chambered = round;
        }
    }

    private static void Store(Item holder, Item content)
    {
        foreach (ItemGrid grid in holder.Grids)
        {
            if (grid.TryAdd(content))
            {
                return;
            }
        }
    }
}
