namespace KingdomZombies.Application.Commands;

/// <summary>Pick up a log, or put down the carried one when the number is zero.</summary>
public sealed record LogCommand(int LogId) : PlayerCommand;
