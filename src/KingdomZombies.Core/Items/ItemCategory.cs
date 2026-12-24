namespace KingdomZombies.Core.Items;

/// <summary>What kind of thing an item is. It decides which slot takes the item and how a screen groups it.</summary>
public enum ItemCategory
{
    Resource,
    Weapon,
    WeaponPart,
    Magazine,
    Ammunition,
    BodyArmor,
    Headwear,
    Rig,
    Backpack,
    Pouch,
    Medical,
    Provision,
    Melee,
}
