using System;
using System.Collections.Generic;
using System.Linq;
using KingdomZombies.Core.Items;

namespace KingdomZombies.Core.Weapons;

/// <summary>
/// A weapon is a tree: the receiver has slots, parts go into them, and a part can have slots of its own. This class
/// answers what fits where and what the whole tree adds up to.
/// </summary>
public static class WeaponAssembly
{
    public const string MagazineSlot = "magazine";

    /// <summary>The distance at which an unsuppressed shot is heard.</summary>
    public const float BaseHearingDistance = 160f;

    /// <summary>Lists the weapon's parts at every depth, without the weapon itself.</summary>
    public static IEnumerable<Item> PartsOf(Item item)
    {
        foreach (Item part in item.Parts.Values)
        {
            yield return part;
            foreach (Item nested in PartsOf(part))
            {
                yield return nested;
            }
        }
    }

    /// <summary>Tells whether the part can go into the slot of the parent now.</summary>
    public static bool Fits(Item parent, string slotId, Item part)
    {
        PartSlot? slot = parent.Template.Slots.FirstOrDefault(candidate => candidate.Id == slotId);
        if (slot is null || parent.Parts.ContainsKey(slotId) || part.Count != 1 || ReferenceEquals(parent, part))
        {
            return false;
        }

        IReadOnlyList<string>? fittings = part.Template.Part?.Fittings;
        return fittings is not null && fittings.Any(slot.Accepts.Contains) && !PartsOf(part).Contains(parent);
    }

    /// <summary>Lists every slot of the weapon and its parts with the item that holds the slot.</summary>
    public static IEnumerable<(Item Holder, PartSlot Slot)> SlotsOf(Item item)
    {
        foreach (PartSlot slot in item.Template.Slots)
        {
            yield return (item, slot);
            Item? part = item.PartIn(slot.Id);
            if (part is null)
            {
                continue;
            }

            foreach ((Item Holder, PartSlot Slot) nested in SlotsOf(part))
            {
                yield return nested;
            }
        }
    }

    public static Item? MagazineOf(Item weapon)
    {
        return weapon.PartIn(MagazineSlot);
    }

    /// <summary>Whether a suppressor takes the flash and most of the noise of a shot.</summary>
    public static bool IsQuiet(WeaponNumbers numbers)
    {
        return numbers.HearingDistance < BaseHearingDistance * 0.5f;
    }

    /// <summary>Adds up the weapon as it is built. Throws for an item that is no firearm.</summary>
    public static WeaponNumbers Measure(Item weapon)
    {
        WeaponSpec spec = weapon.Template.Weapon
            ?? throw new ArgumentException($"{weapon.Template.Id} is not a firearm.", nameof(weapon));
        List<PartSpec> parts = [.. PartsOf(weapon).Select(part => part.Template.Part).OfType<PartSpec>()];
        float recoil = 1f + (parts.Sum(part => part.RecoilPercent) / 100f);
        float spread = 1f + (parts.Sum(part => part.SpreadPercent) / 100f);
        float loudness = 1f + (parts.Sum(part => part.LoudnessPercent) / 100f);
        return new WeaponNumbers
        {
            Ergonomics = Math.Clamp(spec.Ergonomics + parts.Sum(part => part.Ergonomics), 1f, 100f),
            RecoilVertical = spec.RecoilVertical * Math.Max(recoil, 0.3f),
            RecoilHorizontal = spec.RecoilHorizontal * Math.Max(recoil, 0.3f),
            SpreadMoa = spec.AccuracyMoa * Math.Max(spread, 0.3f),
            VelocityPercent = parts.Sum(part => part.VelocityPercent),
            HearingDistance = BaseHearingDistance * Math.Clamp(loudness, 0.1f, 1.5f),
            Zoom = parts.Where(part => part.IsSight).Select(part => part.Zoom).DefaultIfEmpty(1f).Max(),
            IsComplete = SlotsOf(weapon).All(entry => !entry.Slot.IsRequired || entry.Holder.PartIn(entry.Slot.Id) is not null),
            Weight = weapon.TotalWeight,
        };
    }
}
