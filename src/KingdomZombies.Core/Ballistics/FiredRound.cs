using KingdomZombies.Core.Items;

namespace KingdomZombies.Core.Ballistics;

/// <summary>A round a player fired that has not landed yet: what it is, how fast it left, and when on the clock.</summary>
public readonly record struct FiredRound(AmmoSpec Ammo, float MuzzleSpeed, float FiredAt);
