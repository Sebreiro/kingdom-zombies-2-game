using System;
using System.Collections.Generic;
using System.Linq;
using KingdomZombies.Core.Inventory;
using KingdomZombies.Core.Items;
using KingdomZombies.Core.Items.Catalog;

namespace KingdomZombies.Core.Simulation;

/// <summary>
/// What lies in the stash when a game starts: some of every item there is, sorted into tabs by what it is for.
/// </summary>
public static class CampStock
{
    /// <summary>The fewest pieces of any item. A round of ammunition comes as this many full stacks.</summary>
    public const int LeastOfEach = 5;

    // What the first days use up comes in greater numbers.
    private static readonly Dictionary<string, int> _more = new(StringComparer.Ordinal)
    {
        [ItemIds.Wood] = 40,
        [ItemIds.Scrap] = 20,
        [ItemIds.Cloth] = 20,
        [ItemIds.Food] = 40,
        [ItemIds.Water] = 14,
    };

    // Every group starts a tab of its own.
    private static readonly ItemCategory[][] _groups =
    [
        [ItemCategory.Resource, ItemCategory.Provision, ItemCategory.Medical, ItemCategory.Melee],
        [ItemCategory.Weapon],
        [ItemCategory.Ammunition, ItemCategory.Magazine],
        [ItemCategory.WeaponPart],
        [ItemCategory.BodyArmor, ItemCategory.Headwear, ItemCategory.Rig, ItemCategory.Pouch, ItemCategory.Backpack],
    ];

    /// <summary>Fills the empty stash of a new camp.</summary>
    public static void Fill(GameWorld world)
    {
        Stash stash = world.Camp.Stash;
        foreach (ItemCategory[] group in _groups)
        {
            if (stash.Tabs[^1].Placements.Count > 0)
            {
                stash.AddTab();
            }

            foreach (ItemTemplate template in group.SelectMany(category => Of(world, category)))
            {
                foreach (Item item in Pieces(world, template))
                {
                    Put(stash, item);
                }
            }
        }
    }

    private static IEnumerable<ItemTemplate> Of(GameWorld world, ItemCategory category)
    {
        return world.Items.Catalog.All.Where(template => template.Category == category);
    }

    // A firearm comes complete and loaded, everything else as it is.
    private static IEnumerable<Item> Pieces(GameWorld world, ItemTemplate template)
    {
        if (template.Weapon is not null)
        {
            return Enumerable.Range(0, LeastOfEach).Select(_ => world.Items.Build(WeaponBuilds.Of(template.Id)));
        }

        int count = template.Ammo is null ? _more.GetValueOrDefault(template.Id, LeastOfEach) : LeastOfEach * template.MaxStack;
        return Enumerable.Range(0, (count + template.MaxStack - 1) / template.MaxStack)
            .Select(stack => world.Items.Create(template.Id, Math.Min(template.MaxStack, count - (stack * template.MaxStack))));
    }

    // Only the last tab is looked at, so that a small part does not end up between the rifles.
    private static void Put(Stash stash, Item item)
    {
        if (!stash.Tabs[^1].TryAdd(item))
        {
            stash.AddTab();
            stash.Tabs[^1].TryAdd(item);
        }

        stash.Touch();
    }
}
