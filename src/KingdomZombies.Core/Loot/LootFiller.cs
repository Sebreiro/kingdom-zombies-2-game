using System;
using System.Linq;
using KingdomZombies.Core.Items;
using KingdomZombies.Core.Items.Catalog;
using KingdomZombies.Core.Randomness;
using KingdomZombies.Core.Weapons;

namespace KingdomZombies.Core.Loot;

/// <summary>Fills a container with what its kind may hold.</summary>
public static class LootFiller
{
    public static void Fill(LootBox box, ItemFactory factory, SeededRandom random)
    {
        ContainerKind kind = Containers.Of(box.Kind);
        int total = kind.Entries.Sum(entry => entry.Weight);
        int rolls = random.NextInt(kind.MinimumRolls, kind.MaximumRolls + 1);
        for (int roll = 0; roll < rolls; roll++)
        {
            LootEntry entry = Pick(kind, random.NextInt(total));
            Put(box, factory, random, entry);
        }
    }

    /// <summary>Makes one item as it is found: a firearm comes with its parts and a magazine that is partly full.</summary>
    public static Item Found(ItemFactory factory, SeededRandom random, string itemId, int count)
    {
        if (!WeaponBuilds.Ids.Contains(itemId, StringComparer.Ordinal))
        {
            return factory.Create(itemId, count);
        }

        Item weapon = factory.Build(WeaponBuilds.Of(itemId));
        weapon.Durability *= random.Range(0.55f, 1f);
        if (WeaponAssembly.MagazineOf(weapon) is Item magazine)
        {
            int spent = random.NextInt(magazine.Rounds.Count + 1);
            for (int index = 0; index < spent; index++)
            {
                magazine.PopRound();
            }
        }

        return weapon;
    }

    private static LootEntry Pick(ContainerKind kind, int roll)
    {
        foreach (LootEntry entry in kind.Entries)
        {
            if (roll < entry.Weight)
            {
                return entry;
            }

            roll -= entry.Weight;
        }

        return kind.Entries[0];
    }

    private static void Put(LootBox box, ItemFactory factory, SeededRandom random, LootEntry entry)
    {
        int count = random.NextInt(entry.Minimum, entry.Maximum + 1);
        int most = factory.Catalog[entry.ItemId].MaxStack;
        while (count > 0)
        {
            int part = Math.Min(most, count);
            box.Grid.TryAdd(Found(factory, random, entry.ItemId, part));
            count -= part;
        }
    }
}
