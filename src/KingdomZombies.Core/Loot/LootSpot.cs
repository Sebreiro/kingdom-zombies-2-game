namespace KingdomZombies.Core.Loot;

/// <summary>
/// Where a container stands in a ruin: in metres from the middle of the ruin as it is modelled, with +Z toward its
/// front, and the direction the container faces.
/// </summary>
public sealed record LootSpot(string Container, float X, float Z, float Angle = 0f);
