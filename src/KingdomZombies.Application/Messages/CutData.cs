namespace KingdomZombies.Application.Messages;

/// <summary>An axe cut on a trunk: the side it is on and its height.</summary>
public sealed record CutData(float Angle, float Height);
