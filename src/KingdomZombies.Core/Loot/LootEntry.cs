namespace KingdomZombies.Core.Loot;

/// <summary>One thing a container may hold: which item, how likely against the others, and how many of it.</summary>
public sealed record LootEntry(string ItemId, int Weight, int Minimum = 1, int Maximum = 1);
