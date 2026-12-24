namespace KingdomZombies.Application.Commands;

/// <summary>Choose what a building makes.</summary>
public sealed record RecipeCommand(int BuildingId, int RecipeIndex) : PlayerCommand;
