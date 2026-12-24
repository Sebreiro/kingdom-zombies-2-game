namespace KingdomZombies.Application.Commands;

/// <summary>Upgrade a building to its next level.</summary>
public sealed record UpgradeCommand(int BuildingId) : PlayerCommand;
