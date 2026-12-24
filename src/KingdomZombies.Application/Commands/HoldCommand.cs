using KingdomZombies.Core.Inventory;

namespace KingdomZombies.Application.Commands;

/// <summary>Take the item of a gear slot into the hands.</summary>
public sealed record HoldCommand(EquipmentSlot Slot) : PlayerCommand;
