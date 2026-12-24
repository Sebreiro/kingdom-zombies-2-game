namespace KingdomZombies.Application.Messages;

/// <summary>A run of the same round in a magazine, counted from the bottom up.</summary>
public sealed record RoundRun(string Template, int Count);
