using KingdomZombies.Core.Health;

namespace KingdomZombies.Application.Commands;

/// <summary>Use a dressing, a kit, food or drink, on a body part where that matters.</summary>
public sealed record UseCommand(int ItemId, BodyPart Part) : PlayerCommand;
