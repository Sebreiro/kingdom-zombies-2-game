namespace KingdomZombies.Core.Ballistics;

/// <summary>What one round did when it reached a body: whether armor stopped it, and the harm on both sides.</summary>
public readonly record struct ShotOutcome(bool IsPenetration, float Damage, float ArmorWear, bool IsFragmented);
