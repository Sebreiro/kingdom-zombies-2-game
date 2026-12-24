namespace KingdomZombies.Application.Messages;

/// <summary>An item and the cell its top left corner lies in.</summary>
public sealed record PlacedItemData(ItemData Item, int X, int Y, bool IsRotated);
