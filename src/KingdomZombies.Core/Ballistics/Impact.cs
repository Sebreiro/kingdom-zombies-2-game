using System;
using KingdomZombies.Core.Items;
using KingdomZombies.Core.Randomness;

namespace KingdomZombies.Core.Ballistics;

/// <summary>
/// Works out what a round does where it lands. It does harm by its energy, which goes with the square of the speed
/// it still has, and it gets through armor by that speed. Armor stops it when its penetration is well below the
/// armor's class, and worn armor stops less.
/// </summary>
public static class Impact
{
    private const float PointsPerClass = 10f;

    // A round with this much more or less penetration than the armor resists always or never goes through.
    private const float CertainMargin = 10f;
    private const float FragmentBonus = 1.5f;
    private const float WearScale = 0.35f;

    /// <summary>What the armor resists now, in penetration points.</summary>
    public static float Resistance(ArmorSpec armor, float durability)
    {
        float condition = Math.Clamp(durability / armor.Durability, 0f, 1f);
        return armor.ArmorClass * PointsPerClass * (0.4f + (0.6f * condition));
    }

    /// <summary>The chance that a round with this penetration goes through that resistance.</summary>
    public static float PenetrationChance(float penetration, float resistance)
    {
        return Math.Clamp(0.5f + ((penetration - resistance) / (2f * CertainMargin)), 0f, 1f);
    }

    /// <summary>
    /// Resolves a hit on a body part with no armor, or with the armor that covers it, by a round that arrives at a
    /// speed in metres per second. The numbers of a round are those at the speed it leaves a full-length barrel.
    /// </summary>
    public static ShotOutcome Resolve(AmmoSpec ammo, float speed, ArmorSpec? armor, float armorDurability, SeededRandom random)
    {
        float share = Math.Max(speed, 0f) / Math.Max(ammo.Velocity, 1f);
        float damage = ammo.Damage * share * share;
        float penetration = ammo.Penetration * share;
        if (armor is null || armorDurability <= 0f)
        {
            return Flesh(ammo, damage, armorWear: 0f, random);
        }

        float resistance = Resistance(armor, armorDurability);
        float wear = penetration * (ammo.ArmorDamage / 100f) * armor.WearFactor * WearScale;
        if (random.Chance(PenetrationChance(penetration, resistance)))
        {
            float slowed = damage * (1f - (0.25f * Math.Clamp(resistance / Math.Max(penetration, 1f), 0f, 1f)));
            return Flesh(ammo, slowed, wear * 0.6f, random);
        }

        float bruise = damage * armor.BluntShare * Math.Clamp(penetration / resistance, 0.2f, 1f);
        return new ShotOutcome(IsPenetration: false, bruise, wear, IsFragmented: false);
    }

    private static ShotOutcome Flesh(AmmoSpec ammo, float damage, float armorWear, SeededRandom random)
    {
        bool isFragmented = random.Chance(ammo.FragmentChance);
        return new ShotOutcome(IsPenetration: true, isFragmented ? damage * FragmentBonus : damage, armorWear, isFragmented);
    }
}
