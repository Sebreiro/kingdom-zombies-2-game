namespace KingdomZombies.Core.Inventory;

/// <summary>The kinds of place an item can be put.</summary>
public enum StoreKind
{
    /// <summary>A tab of the stash. The index is the tab, or -1 for any tab with room.</summary>
    StashTab,

    /// <summary>The pockets of a survivor. The owner is the survivor.</summary>
    Pockets,

    /// <summary>A block of cells inside a rig, a backpack or a pouch. The owner is that item and the index its block.</summary>
    ContainerGrid,

    /// <summary>A loot box. The owner is the box.</summary>
    LootBox,

    /// <summary>A gear slot of a survivor. The owner is the survivor and the index the slot.</summary>
    EquipmentSlot,

    /// <summary>A part slot of a weapon or of one of its parts. The owner is that item and the key the slot.</summary>
    PartSlot,

    /// <summary>The ground at the player's feet.</summary>
    Ground,
}
