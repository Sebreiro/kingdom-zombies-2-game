using KingdomZombies.Core.Health;

namespace KingdomZombies.Application.Commands;

/// <summary>The bullet of a shot reached a zombie: which shot, which zombie, where on it, and how far it flew.</summary>
public sealed record HitCommand(int Shot, int ZombieId, BodyPart Part, float Distance) : PlayerCommand;
