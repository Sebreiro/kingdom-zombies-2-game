using System;
using System.Collections.Generic;
using System.Linq;
using KingdomZombies.Core.Inventory;
using KingdomZombies.Core.Items;
using KingdomZombies.Core.Weapons;

namespace KingdomZombies.Core.Players;

/// <summary>
/// Finds what a firearm in hand can be reloaded with among everything carried. The host reloads by it, and a
/// player's own game asks it before the hands go for a magazine.
/// </summary>
public static class Reloading
{
    /// <summary>The fullest magazine that fits and holds more than the one in the weapon, with where it lies, or null.</summary>
    public static (ItemGrid Grid, Item Item)? SpareFor(Equipment equipment, Item gun)
    {
        int fitted = WeaponAssembly.MagazineOf(gun)?.Rounds.Count ?? -1;
        IReadOnlyList<string> accepts = gun.Template.Slots.FirstOrDefault(slot => slot.Id == WeaponAssembly.MagazineSlot)?.Accepts ?? [];
        (ItemGrid Grid, Item Item)[] spares = [.. Gear.Stowed(equipment).Where(entry =>
            entry.Item.Template.Magazine is not null && entry.Item.Rounds.Count > fitted
            && entry.Item.Template.Part!.Fittings.Any(accepts.Contains))];
        return spares.Length == 0 ? null : spares.MaxBy(entry => entry.Item.Rounds.Count);
    }

    /// <summary>
    /// Whether a reload would change anything: a fuller magazine is at hand, loose rounds fit into the one in the
    /// weapon, or the chamber is empty over a magazine with rounds.
    /// </summary>
    public static bool IsPossible(Equipment equipment, Item gun)
    {
        if (SpareFor(equipment, gun) is not null)
        {
            return true;
        }

        if (WeaponAssembly.MagazineOf(gun) is not Item { Template.Magazine: MagazineSpec spec } fitted)
        {
            return false;
        }

        return (gun.Chambered is null && !gun.IsJammed && fitted.Rounds.Count > 0)
            || (fitted.Rounds.Count < spec.Capacity
                && Gear.Stowed(equipment).Any(entry => string.Equals(entry.Item.Template.Ammo?.Caliber, spec.Caliber, StringComparison.Ordinal)));
    }
}
