using KingdomZombies.Core.Health;
using KingdomZombies.Core.Players;

namespace KingdomZombies.Application.Commands;

/// <summary>The player swung the hand weapon. Says what it landed on, and at which height on a trunk.</summary>
public sealed record SwingCommand(MeleeTarget Target, int TargetId, BodyPart Part, float Height) : PlayerCommand;
