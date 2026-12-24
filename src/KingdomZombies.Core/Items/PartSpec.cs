using System.Collections.Generic;

namespace KingdomZombies.Core.Items;

/// <summary>What makes an item a weapon part: where it fits and how it changes the weapon's numbers.</summary>
public sealed record PartSpec
{
    /// <summary>The fittings of this part. It goes into a slot that accepts one of them.</summary>
    public required IReadOnlyList<string> Fittings { get; init; }

    public float Ergonomics { get; init; }

    /// <summary>The change of recoil in percent: a negative number tames the weapon.</summary>
    public float RecoilPercent { get; init; }

    /// <summary>The change of spread in percent: a negative number tightens the group.</summary>
    public float SpreadPercent { get; init; }

    /// <summary>The change of muzzle velocity in percent.</summary>
    public float VelocityPercent { get; init; }

    /// <summary>The change in percent of the distance at which a shot is heard.</summary>
    public float LoudnessPercent { get; init; }

    /// <summary>The magnification of a sight. One for iron sights and dots.</summary>
    public float Zoom { get; init; } = 1f;

    /// <summary>Whether the part is a sight a shooter can aim through.</summary>
    public bool IsSight { get; init; }

    /// <summary>Whether the part shines a light or a laser that can be switched.</summary>
    public bool IsTactical { get; init; }

    /// <summary>The model file in which this part is a node, for showing the part on its own.</summary>
    public string Family { get; init; } = "";
}
