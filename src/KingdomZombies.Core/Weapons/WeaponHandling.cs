using System;
using KingdomZombies.Core.Items;
using KingdomZombies.Core.Randomness;

namespace KingdomZombies.Core.Weapons;

/// <summary>
/// What hands do with a firearm and its magazines: load rounds, swap the magazine, chamber, fire, clear a jam. A
/// weapon holds one round in the chamber and feeds the next from the top of the magazine.
/// </summary>
public static class WeaponHandling
{
    // Below this condition a weapon starts to jam, and at zero it jams this often.
    private const float JamBelowCondition = 60f;
    private const float WorstJamChance = 0.12f;
    private const float FullCondition = 100f;

    /// <summary>
    /// Fires the chambered round. On success the round is returned and the next one is fed from the magazine.
    /// </summary>
    public static TriggerResult PullTrigger(Item weapon, SeededRandom random, out ItemTemplate? round)
    {
        round = null;
        WeaponSpec? spec = weapon.Template.Weapon;
        if (spec is null || !WeaponAssembly.Measure(weapon).IsComplete)
        {
            return TriggerResult.Incomplete;
        }

        if (weapon.IsJammed)
        {
            return TriggerResult.Jammed;
        }

        if (weapon.Chambered is null)
        {
            return TriggerResult.Empty;
        }

        if (random.Chance(JamChance(weapon.Durability)))
        {
            weapon.IsJammed = true;
            return TriggerResult.Jammed;
        }

        round = weapon.Chambered;
        weapon.Chambered = WeaponAssembly.MagazineOf(weapon)?.PopRound();
        weapon.Durability = Math.Max(0f, weapon.Durability - (FullCondition / spec.ServiceLife));
        return TriggerResult.Fired;
    }

    /// <summary>The chance that a weapon in this condition jams on a shot.</summary>
    public static float JamChance(float condition)
    {
        return condition >= JamBelowCondition ? 0f : (JamBelowCondition - condition) / JamBelowCondition * WorstJamChance;
    }

    /// <summary>Clears a jam by throwing out the stuck round and feeding the next.</summary>
    public static bool ClearJam(Item weapon)
    {
        if (!weapon.IsJammed)
        {
            return false;
        }

        weapon.IsJammed = false;
        weapon.Chambered = WeaponAssembly.MagazineOf(weapon)?.PopRound();
        return true;
    }

    /// <summary>Feeds a round into an empty chamber, as racking the weapon does.</summary>
    public static bool Chamber(Item weapon)
    {
        if (weapon.Chambered is not null || weapon.IsJammed)
        {
            return false;
        }

        weapon.Chambered = WeaponAssembly.MagazineOf(weapon)?.PopRound();
        return weapon.Chambered is not null;
    }

    /// <summary>
    /// Puts a magazine into the weapon and returns the one that was in it. The chamber is filled when it was empty.
    /// </summary>
    public static bool TrySwapMagazine(Item weapon, Item magazine, out Item? removed)
    {
        removed = WeaponAssembly.MagazineOf(weapon);
        weapon.RemovePart(WeaponAssembly.MagazineSlot);
        if (!WeaponAssembly.Fits(weapon, WeaponAssembly.MagazineSlot, magazine))
        {
            if (removed is not null)
            {
                weapon.SetPart(WeaponAssembly.MagazineSlot, removed);
            }

            removed = null;
            return false;
        }

        weapon.SetPart(WeaponAssembly.MagazineSlot, magazine);
        Chamber(weapon);
        return true;
    }

    /// <summary>Moves rounds from a stack into a magazine until one of them runs out, and returns how many moved.</summary>
    public static int LoadRounds(Item magazine, Item rounds)
    {
        MagazineSpec? spec = magazine.Template.Magazine;
        AmmoSpec? ammo = rounds.Template.Ammo;
        if (spec is null || ammo is null || ammo.Caliber != spec.Caliber)
        {
            return 0;
        }

        int loaded = Math.Min(rounds.Count, spec.Capacity - magazine.Rounds.Count);
        for (int index = 0; index < loaded; index++)
        {
            magazine.PushRound(rounds.Template);
        }

        rounds.Count -= loaded;
        return loaded;
    }

    /// <summary>Selects the next fire mode of the weapon and returns it.</summary>
    public static FireMode CycleFireMode(Item weapon)
    {
        WeaponSpec spec = weapon.Template.Weapon
            ?? throw new ArgumentException($"{weapon.Template.Id} is not a firearm.", nameof(weapon));
        weapon.FireModeIndex = (weapon.FireModeIndex + 1) % spec.FireModes.Count;
        return spec.FireModes[weapon.FireModeIndex];
    }

    public static FireMode FireModeOf(Item weapon)
    {
        WeaponSpec spec = weapon.Template.Weapon
            ?? throw new ArgumentException($"{weapon.Template.Id} is not a firearm.", nameof(weapon));
        return spec.FireModes[weapon.FireModeIndex % spec.FireModes.Count];
    }
}
