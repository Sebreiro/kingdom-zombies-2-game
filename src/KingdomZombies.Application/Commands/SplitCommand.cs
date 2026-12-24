namespace KingdomZombies.Application.Commands;

/// <summary>Take a number of items off a stack.</summary>
public sealed record SplitCommand(int ItemId, int Count) : PlayerCommand;
