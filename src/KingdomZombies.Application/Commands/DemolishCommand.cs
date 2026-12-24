namespace KingdomZombies.Application.Commands;

/// <summary>Take a building down.</summary>
public sealed record DemolishCommand(int BuildingId) : PlayerCommand;
