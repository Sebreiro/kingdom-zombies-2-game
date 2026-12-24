namespace KingdomZombies.Application.Messages;

/// <summary>One loot box as it is sent, with what is in it.</summary>
public sealed record LootBoxData(int Id, string Kind, float X, float Z, float Angle, GridData Grid);
