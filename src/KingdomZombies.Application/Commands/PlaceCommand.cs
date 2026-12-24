using KingdomZombies.Core.Camp;

namespace KingdomZombies.Application.Commands;

/// <summary>Put a new building on the grid.</summary>
public sealed record PlaceCommand(BuildingKind Kind, int X, int Z, int QuarterTurns) : PlayerCommand;
