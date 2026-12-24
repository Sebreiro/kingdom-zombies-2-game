using System.Collections.Generic;
using KingdomZombies.Core.Inventory;

namespace KingdomZombies.Application.Messages;

/// <summary>Everything a survivor wears and carries.</summary>
public sealed record GearData
{
    public int SurvivorId { get; init; }

    public string Name { get; init; } = "";

    public IReadOnlyDictionary<EquipmentSlot, ItemData> Slots { get; init; } = new Dictionary<EquipmentSlot, ItemData>();

    public GridData Pockets { get; init; } = new(0, 0, []);

    public EquipmentSlot Holding { get; init; }
}
