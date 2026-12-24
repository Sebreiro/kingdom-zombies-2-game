using System;
using KingdomZombies.Core.Items;

namespace KingdomZombies.Core.Weapons;

/// <summary>
/// How long the hands need for what they do with a weapon. A handy weapon is quicker, a large magazine slower, and
/// an empty chamber adds the time to work the bolt.
/// </summary>
public static class HandlingTimes
{
    private const float PistolReload = 1.7f;
    private const float RifleReload = 2.3f;
    private const float LargeMagazine = 0.6f;
    private const int LargeFrom = 41;
    private const float BoltWork = 0.7f;
    private const float JamWork = 1.3f;
    private const float Draw = 0.8f;

    public static float ReloadSeconds(Item gun)
    {
        float seconds = gun.Template.Weapon?.Kind == WeaponKind.Pistol ? PistolReload : RifleReload;
        if (WeaponAssembly.MagazineOf(gun)?.Template.Magazine?.Capacity >= LargeFrom)
        {
            seconds += LargeMagazine;
        }

        return (seconds + (gun.Chambered is null ? BoltWork : 0f)) * PaceOf(gun);
    }

    public static float ClearJamSeconds(Item gun)
    {
        return JamWork * PaceOf(gun);
    }

    /// <summary>The time to put away what is in the hands and bring up the next item, or bare hands for null.</summary>
    public static float DrawSeconds(Item? next)
    {
        return Draw * (next is null ? 1f : PaceOf(next));
    }

    // The share of the usual time a weapon of these ergonomics needs: about 1 for a plain rifle.
    private static float PaceOf(Item item)
    {
        return item.Template.Weapon is null ? 1f : Math.Clamp(1.25f - (WeaponAssembly.Measure(item).Ergonomics * 0.0045f), 0.8f, 1.15f);
    }
}
