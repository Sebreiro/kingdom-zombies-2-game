namespace KingdomZombies.Application.Messages;

/// <summary>One player in the game, the survivor they are, and the zombies they killed.</summary>
public sealed record PlayerData(int Id, string Name, int SurvivorId, int Kills = 0);
