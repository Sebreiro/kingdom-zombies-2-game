namespace KingdomZombies.Application.Commands;

/// <summary>Take every round out of a magazine.</summary>
public sealed record UnloadMagazineCommand(int MagazineId) : PlayerCommand;
