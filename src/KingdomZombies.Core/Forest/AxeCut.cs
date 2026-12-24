namespace KingdomZombies.Core.Forest;

/// <summary>
/// The mark one axe blow leaves on a trunk: the side it landed on, as the direction from the trunk to the one who
/// struck, and its height above the ground in metres.
/// </summary>
public readonly record struct AxeCut(float Angle, float Height);
