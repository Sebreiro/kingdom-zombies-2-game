using System.Collections.Generic;
using System.Linq;
using KingdomZombies.Core.Items;

namespace KingdomZombies.Core.Inventory;

/// <summary>What one survivor wears and carries: one item in each slot, and four pocket cells.</summary>
public sealed class Equipment
{
    private const int PocketCells = 4;

    private readonly Dictionary<EquipmentSlot, Item> _slots = [];

    /// <summary>The pockets: a row of single cells.</summary>
    public ItemGrid Pockets { get; } = new(PocketCells, 1);

    public IReadOnlyDictionary<EquipmentSlot, Item> Slots => _slots;

    /// <summary>The weight of everything worn and carried, in kilograms.</summary>
    public float TotalWeight => _slots.Values.Sum(item => item.TotalWeight)
        + Pockets.Placements.Sum(placement => placement.Item.TotalWeight);

    /// <summary>Tells whether a slot takes items of a template at all.</summary>
    public static bool Accepts(EquipmentSlot slot, ItemTemplate template)
    {
        return slot switch
        {
            EquipmentSlot.Headwear => template.Category == ItemCategory.Headwear,
            EquipmentSlot.BodyArmor => template.Category == ItemCategory.BodyArmor,
            EquipmentSlot.Rig => template.Category == ItemCategory.Rig,
            EquipmentSlot.Backpack => template.Category == ItemCategory.Backpack,
            EquipmentSlot.Pouch => template.Category == ItemCategory.Pouch,
            EquipmentSlot.FirstWeapon or EquipmentSlot.SecondWeapon =>
                template.Weapon is not null && template.Weapon.Kind != WeaponKind.Pistol,
            EquipmentSlot.Sidearm => template.Weapon?.Kind == WeaponKind.Pistol,
            EquipmentSlot.Melee => template.Category == ItemCategory.Melee,
            _ => false,
        };
    }

    public Item? In(EquipmentSlot slot)
    {
        return _slots.GetValueOrDefault(slot);
    }

    /// <summary>
    /// Tells whether the item can go into the slot now. A rig with armor plates and a separate body armor exclude
    /// each other: only one of them fits on a chest.
    /// </summary>
    public bool CanEquip(Item item, EquipmentSlot slot)
    {
        if (!Accepts(slot, item.Template) || _slots.ContainsKey(slot) || item.Count != 1)
        {
            return false;
        }

        return slot switch
        {
            EquipmentSlot.BodyArmor => In(EquipmentSlot.Rig)?.Template.Armor is null,
            EquipmentSlot.Rig => item.Template.Armor is null || In(EquipmentSlot.BodyArmor) is null,
            _ => true,
        };
    }

    public bool TryEquip(Item item, EquipmentSlot slot)
    {
        if (!CanEquip(item, slot))
        {
            return false;
        }

        _slots[slot] = item;
        return true;
    }

    public Item? Unequip(EquipmentSlot slot)
    {
        return _slots.Remove(slot, out Item? item) ? item : null;
    }

    /// <summary>Lists the items in the slots and the pockets, without what is inside them.</summary>
    public IEnumerable<Item> Carried()
    {
        return _slots.Values.Concat(Pockets.Placements.Select(placement => placement.Item));
    }
}
