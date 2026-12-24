namespace KingdomZombies.Application.Commands;

/// <summary>Give a survivor a building to work in, or none when the building number is zero.</summary>
public sealed record AssignCommand(int SurvivorId, int BuildingId) : PlayerCommand;
