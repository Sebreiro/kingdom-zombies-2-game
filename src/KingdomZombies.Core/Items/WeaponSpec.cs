using System.Collections.Generic;

namespace KingdomZombies.Core.Items;

/// <summary>
/// What makes an item a firearm. The numbers are those of the bare receiver; the parts fitted to it change them.
/// </summary>
public sealed record WeaponSpec
{
    public required string Caliber { get; init; }

    public required WeaponKind Kind { get; init; }

    public required IReadOnlyList<FireMode> FireModes { get; init; }

    public required int RoundsPerMinute { get; init; }

    public required float Ergonomics { get; init; }

    public required float RecoilVertical { get; init; }

    public required float RecoilHorizontal { get; init; }

    /// <summary>The share of the recoil aside that always goes to the right, from 0 to 1. The rest goes either way.</summary>
    public float RecoilLean { get; init; }

    /// <summary>The spread of the weapon in minutes of angle: about 3 cm at 100 m for each.</summary>
    public required float AccuracyMoa { get; init; }

    /// <summary>The model file of the family, in which each part is a node.</summary>
    public required string Family { get; init; }

    /// <summary>How many rounds wear the weapon out completely.</summary>
    public float ServiceLife { get; init; } = 8000f;
}
