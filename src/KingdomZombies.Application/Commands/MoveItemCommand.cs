using KingdomZombies.Core.Inventory;

namespace KingdomZombies.Application.Commands;

/// <summary>Move an item to a place. The fields of the place are those of a store address in Core.</summary>
public sealed record MoveItemCommand(int ItemId, StoreKind Kind, int Owner, int Index, string Key, int X, int Y, bool IsRotated)
    : PlayerCommand;
