using KingdomZombies.Core.Survivors;

namespace KingdomZombies.Application.Commands;

/// <summary>
/// Where the player is, which way they look and what they do. It names the body the player believes they are in:
/// the host ignores the command when they are in another by then, so a new body is not dragged to where the old one died.
/// It also says whether the player stands up on a tower, which the host believes only where a tower stands.
/// </summary>
public sealed record PoseCommand(
    int SurvivorId, float X, float Z, float Facing, float Pitch, SurvivorAct Act, bool IsElevated = false) : PlayerCommand;
