using System.Collections.Generic;
using System.Linq;
using KingdomZombies.Core.Inventory;
using KingdomZombies.Core.Items;
using KingdomZombies.Core.Items.Catalog;
using KingdomZombies.Core.Simulation;
using KingdomZombies.Core.Weapons;

namespace KingdomZombies.Core.Survivors;

/// <summary>
/// How a survivor without a player keeps a firearm fed: rounds from what they carry, and from the stash once the
/// main building is a command post and they are near it.
/// </summary>
internal static class SurvivorArms
{
    private const float StashRange = 40f;
    private const int ArmedFromMainLevel = 2;

    private static readonly EquipmentSlot[] _gunSlots =
        [EquipmentSlot.FirstWeapon, EquipmentSlot.SecondWeapon, EquipmentSlot.Sidearm];

    private static readonly ILookup<string, ItemTemplate> _roundsByCaliber = GameItems.Catalog.All
        .Where(template => template.Ammo is not null)
        .ToLookup(template => template.Ammo!.Caliber, System.StringComparer.Ordinal);

    /// <summary>Returns the slot of a firearm the survivor can shoot with now or after a reload, or null.</summary>
    public static EquipmentSlot? ReadyGun(GameWorld world, Survivor survivor)
    {
        foreach (EquipmentSlot slot in _gunSlots)
        {
            if (survivor.Equipment.In(slot) is Item { Template.Weapon: not null } gun
                && WeaponAssembly.Measure(gun).IsComplete
                && (gun.Chambered is not null || (WeaponAssembly.MagazineOf(gun)?.Rounds.Count ?? 0) > 0
                    || (WeaponAssembly.MagazineOf(gun) is not null && HasRounds(world, survivor, gun.Template.Weapon.Caliber))))
            {
                return slot;
            }
        }

        return null;
    }

    /// <summary>Fills the magazine of a firearm. Returns false when no round could be found.</summary>
    public static bool Reload(GameWorld world, Survivor survivor, Item gun)
    {
        if (WeaponAssembly.MagazineOf(gun) is not Item magazine)
        {
            return false;
        }

        string caliber = gun.Template.Weapon!.Caliber;
        foreach ((ItemGrid grid, Item item) in Gear.Stowed(survivor.Equipment).ToList())
        {
            if (item.Template.Ammo?.Caliber == caliber && WeaponHandling.LoadRounds(magazine, item) > 0 && item.Count <= 0)
            {
                grid.Remove(item);
            }
        }

        if (CanUseStash(world, survivor))
        {
            foreach (ItemTemplate round in _roundsByCaliber[caliber])
            {
                int room = magazine.Template.Magazine!.Capacity - magazine.Rounds.Count;
                int taken = room > 0 && world.Camp.Stash.Count(round.Id) > 0 ? world.Camp.Stash.Take(round.Id, room) : 0;
                for (int index = 0; index < taken; index++)
                {
                    magazine.PushRound(round);
                }
            }
        }

        WeaponHandling.Chamber(gun);
        survivor.TouchGear();
        return gun.Chambered is not null;
    }

    /// <summary>Tells whether a trip to the stash can give a survivor a firearm: the camp allows it and they have none that fires.</summary>
    public static bool NeedsGun(GameWorld world, Survivor survivor)
    {
        return world.Camp.MainLevel >= ArmedFromMainLevel && ReadyGun(world, survivor) is null;
    }

    /// <summary>Hands an unarmed survivor a firearm from the stash that has rounds, when the camp allows it.</summary>
    public static void ArmFromStash(GameWorld world, Survivor survivor)
    {
        if (!NeedsGun(world, survivor))
        {
            return;
        }

        foreach (ItemGrid tab in world.Camp.Stash.Tabs)
        {
            foreach (Item item in tab.Placements.Select(placement => placement.Item).ToList())
            {
                if (item.Template.Weapon is not WeaponSpec spec || !IsUsable(world, item))
                {
                    continue;
                }

                EquipmentSlot slot = spec.Kind == WeaponKind.Pistol ? EquipmentSlot.Sidearm : EquipmentSlot.FirstWeapon;
                if (survivor.Equipment.In(slot) is null && tab.Remove(item) && survivor.Equipment.TryEquip(item, slot))
                {
                    world.Camp.Stash.Touch();
                    survivor.TouchGear();
                    return;
                }
            }
        }
    }

    private static bool IsUsable(GameWorld world, Item gun)
    {
        return WeaponAssembly.Measure(gun).IsComplete && WeaponAssembly.MagazineOf(gun) is Item magazine
            && (magazine.Rounds.Count > 0 || StashHasRounds(world, gun.Template.Weapon!.Caliber));
    }

    private static bool HasRounds(GameWorld world, Survivor survivor, string caliber)
    {
        return Gear.Stowed(survivor.Equipment).Any(entry => entry.Item.Template.Ammo?.Caliber == caliber)
            || (CanUseStash(world, survivor) && StashHasRounds(world, caliber));
    }

    private static bool StashHasRounds(GameWorld world, string caliber)
    {
        IEnumerable<ItemTemplate> rounds = _roundsByCaliber[caliber];
        return rounds.Any(round => world.Camp.Stash.Count(round.Id) > 0);
    }

    private static bool CanUseStash(GameWorld world, Survivor survivor)
    {
        return world.Camp.MainLevel >= ArmedFromMainLevel
            && survivor.Position.DistanceTo(world.Camp.Main.Center) <= StashRange;
    }
}
