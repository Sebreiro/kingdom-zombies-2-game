using System.Numerics;

namespace KingdomZombies.Core.Ballistics;

/// <summary>
/// A bullet at one moment of its flight: where it is, in metres with Y up and X and Z as on the map, and how fast it
/// moves, in metres per second.
/// </summary>
public readonly record struct BulletState(Vector3 Position, Vector3 Velocity);
