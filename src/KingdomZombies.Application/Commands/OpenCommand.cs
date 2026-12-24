namespace KingdomZombies.Application.Commands;

/// <summary>Open a loot box or another survivor's gear. Two zeros close what is open.</summary>
public sealed record OpenCommand(int BoxId, int SurvivorId) : PlayerCommand;
