using KingdomZombies.Core.Survivors;

namespace KingdomZombies.Application.Commands;

/// <summary>Where the player is, which way they look and what they do.</summary>
public sealed record PoseCommand(float X, float Z, float Facing, float Pitch, SurvivorAct Act) : PlayerCommand;
