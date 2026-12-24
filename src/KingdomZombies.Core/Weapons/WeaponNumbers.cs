namespace KingdomZombies.Core.Weapons;

/// <summary>The numbers of a weapon as it is built now: the receiver's own, changed by every fitted part.</summary>
public sealed record WeaponNumbers
{
    public required float Ergonomics { get; init; }

    public required float RecoilVertical { get; init; }

    public required float RecoilHorizontal { get; init; }

    /// <summary>The spread in minutes of angle.</summary>
    public required float SpreadMoa { get; init; }

    /// <summary>The change of muzzle velocity in percent, from the barrel and the muzzle device.</summary>
    public required float VelocityPercent { get; init; }

    /// <summary>The distance in metres at which a shot is heard.</summary>
    public required float HearingDistance { get; init; }

    /// <summary>The magnification of the best sight on the weapon.</summary>
    public required float Zoom { get; init; }

    /// <summary>Whether every required slot is filled. An incomplete weapon does not fire.</summary>
    public required bool IsComplete { get; init; }

    public required float Weight { get; init; }
}
