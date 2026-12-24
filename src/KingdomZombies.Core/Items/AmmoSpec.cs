namespace KingdomZombies.Core.Items;

/// <summary>What makes an item a round of ammunition.</summary>
public sealed record AmmoSpec
{
    public required string Caliber { get; init; }

    /// <summary>The health a hit takes from unprotected flesh.</summary>
    public required float Damage { get; init; }

    /// <summary>What the round goes through: about ten points per armor class.</summary>
    public required float Penetration { get; init; }

    /// <summary>The durability a hit takes from armor, in percent of the round's penetration.</summary>
    public required float ArmorDamage { get; init; }

    /// <summary>The speed at the muzzle of a full-length barrel, in metres per second.</summary>
    public required float Velocity { get; init; }

    /// <summary>
    /// How well the bullet keeps its speed in the air, as the ballistic coefficient shooters use (G1). A long, heavy
    /// rifle bullet is near 0.4 and a pistol bullet near 0.15.
    /// </summary>
    public required float BallisticCoefficient { get; init; }

    /// <summary>The chance that the round breaks up in flesh and does half as much damage again.</summary>
    public float FragmentChance { get; init; }

    public float LightBleedChance { get; init; } = 0.25f;

    public float HeavyBleedChance { get; init; } = 0.1f;

    public float RecoilPercent { get; init; }

    public float SpreadPercent { get; init; }

    public bool IsTracer { get; init; }
}
