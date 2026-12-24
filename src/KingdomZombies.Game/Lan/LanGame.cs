namespace KingdomZombies.Game.Lan;

/// <summary>A game found on the local network.</summary>
public sealed record LanGame(string HostName, string Address, int Port, int Players);
