using System.Collections.Generic;
using KingdomZombies.Core.Inventory;

namespace KingdomZombies.Application.Messages;

/// <summary>What everyone knows about a survivor and how they look: name, work, what they wear and hold.</summary>
public sealed record SurvivorData
{
    public int Id { get; init; }

    public string Name { get; init; } = "";

    public int Look { get; init; }

    public int PlayerId { get; init; }

    public int WorkplaceId { get; init; }

    /// <summary>The item of each gear slot that is worn, by item id.</summary>
    public IReadOnlyDictionary<EquipmentSlot, string> Worn { get; init; } = new Dictionary<EquipmentSlot, string>();

    /// <summary>The item in the survivor's hands, with its parts, or null.</summary>
    public ItemData? Held { get; init; }
}
