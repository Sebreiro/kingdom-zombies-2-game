namespace KingdomZombies.Application.Commands;

/// <summary>Push loose rounds into a magazine.</summary>
public sealed record LoadMagazineCommand(int MagazineId, int RoundsId) : PlayerCommand;
