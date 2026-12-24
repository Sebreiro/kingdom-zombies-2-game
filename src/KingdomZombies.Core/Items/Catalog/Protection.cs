using System.Collections.Generic;
using KingdomZombies.Core.Health;

namespace KingdomZombies.Core.Items.Catalog;

/// <summary>What stops a round: body armor and headwear, from a padded vest to heavy plates.</summary>
public static class Protection
{
    private static readonly BodyPart[] _torso = [BodyPart.Thorax, BodyPart.Stomach];
    private static readonly BodyPart[] _chest = [BodyPart.Thorax];
    private static readonly BodyPart[] _head = [BodyPart.Head];

    public static IReadOnlyList<ItemTemplate> All { get; } =
    [
        Vest("vest_padded", "Padded vest", "gear/soft_vest", 2, 40f, 2.2f, 0.02f, 1f, 1.1f),
        Vest("vest_soft", "Soft armor vest", "gear/soft_vest", 3, 50f, 3.5f, 0.03f, 2f, 0.8f),
        Vest("vest_plate", "Plate vest", "gear/plate_vest", 4, 65f, 6.5f, 0.06f, 4f, 1.2f),
        Vest("vest_assault", "Assault armor", "gear/plate_vest", 5, 80f, 9f, 0.1f, 7f, 1f),
        Vest("vest_heavy", "Heavy armor", "gear/plate_vest", 6, 85f, 12.5f, 0.15f, 11f, 0.9f),

        new ItemTemplate { Id = "cap", Name = "Field cap", Category = ItemCategory.Headwear, Weight = 0.1f, Model = "gear/cap" },
        Helmet("helmet_steel", "Steel helmet", 2, 30f, 1.3f),
        Helmet("helmet_combat", "Combat helmet", 3, 40f, 1.4f),
        Helmet("helmet_ballistic", "Ballistic helmet", 4, 45f, 1.6f),
    ];

    /// <summary>The body parts a plate carrier covers: the plates sit on the chest only.</summary>
    internal static IReadOnlyList<BodyPart> Chest => _chest;

    private static ItemTemplate Vest(
        string id,
        string name,
        string model,
        int armorClass,
        float durability,
        float weight,
        float speedPenalty,
        float ergonomicsPenalty,
        float wearFactor)
    {
        return new ItemTemplate
        {
            Id = id,
            Name = name,
            Category = ItemCategory.BodyArmor,
            Width = 3,
            Height = 3,
            Weight = weight,
            Model = model,
            Armor = new ArmorSpec
            {
                ArmorClass = armorClass,
                Durability = durability,
                Covers = _torso,
                SpeedPenalty = speedPenalty,
                ErgonomicsPenalty = ergonomicsPenalty,
                WearFactor = wearFactor,
            },
        };
    }

    private static ItemTemplate Helmet(string id, string name, int armorClass, float durability, float weight)
    {
        return new ItemTemplate
        {
            Id = id,
            Name = name,
            Category = ItemCategory.Headwear,
            Width = 2,
            Height = 2,
            Weight = weight,
            Model = "gear/helmet",
            Armor = new ArmorSpec { ArmorClass = armorClass, Durability = durability, Covers = _head, BluntShare = 0.25f },
        };
    }
}
