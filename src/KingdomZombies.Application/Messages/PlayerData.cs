namespace KingdomZombies.Application.Messages;

/// <summary>One player in the game and the survivor they are.</summary>
public sealed record PlayerData(int Id, string Name, int SurvivorId);
