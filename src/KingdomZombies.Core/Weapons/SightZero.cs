using System.Collections.Generic;
using System.Linq;
using KingdomZombies.Core.Items;

namespace KingdomZombies.Core.Weapons;

/// <summary>
/// The distances the sights of a weapon can be set to. At that distance the bullet meets the point of aim: nearer
/// it passes a little above or below it, and further away it falls below.
/// </summary>
public static class SightZero
{
    private static readonly float[] _pistol = [25f, 50f];
    private static readonly float[] _long = [50f, 100f, 200f, 300f];
    private static readonly float[] _marksman = [100f, 200f, 300f, 400f];

    /// <summary>The settings of the sights of a kind of weapon, in metres, nearest first.</summary>
    public static IReadOnlyList<float> StepsOf(WeaponKind kind)
    {
        return kind switch
        {
            WeaponKind.Pistol => _pistol,
            WeaponKind.Marksman => _marksman,
            _ => _long,
        };
    }

    /// <summary>The setting a weapon of a kind has before anyone turns its sights.</summary>
    public static float DefaultOf(WeaponKind kind)
    {
        return kind == WeaponKind.Pistol ? 25f : 100f;
    }

    /// <summary>How far the barrel of a kind of weapon lies below its sights, in metres.</summary>
    public static float HeightOverBarrel(WeaponKind kind)
    {
        return kind == WeaponKind.Pistol ? 0.02f : 0.06f;
    }

    /// <summary>The next setting up or down from a distance. At the last setting it stays there.</summary>
    public static float Turn(WeaponKind kind, float current, bool isUp)
    {
        IReadOnlyList<float> steps = StepsOf(kind);
        return isUp
            ? steps.Where(step => step > current).DefaultIfEmpty(steps[^1]).First()
            : steps.Where(step => step < current).DefaultIfEmpty(steps[0]).Last();
    }
}
