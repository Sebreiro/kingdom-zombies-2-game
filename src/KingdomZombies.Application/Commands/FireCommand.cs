using KingdomZombies.Core.Health;

namespace KingdomZombies.Application.Commands;

/// <summary>The player pulled the trigger. Says where the shot went and which zombie it hit, if any.</summary>
public sealed record FireCommand(float AimX, float AimZ, int ZombieId, BodyPart Part, float Distance) : PlayerCommand;
