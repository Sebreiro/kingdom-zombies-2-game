using KingdomZombies.Core.Geometry;

namespace KingdomZombies.Core.Terrain;

/// <summary>A rock on the map: where it lies, which model it is, how large and how it is turned.</summary>
public readonly record struct RockSpot(MapPoint Position, int Variant, float Scale, float Angle);
