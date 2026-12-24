namespace KingdomZombies.Core.Inventory;

/// <summary>Names one place an item can be put. What the owner, the index and the key mean depends on the kind.</summary>
public readonly record struct StoreAddress(StoreKind Kind, int Owner = 0, int Index = 0, string Key = "");
