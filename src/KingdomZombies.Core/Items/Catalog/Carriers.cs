using System.Collections.Generic;

namespace KingdomZombies.Core.Items.Catalog;

/// <summary>What holds other items on the body: rigs, plate carriers, backpacks and pouches.</summary>
public static class Carriers
{
    private static readonly GridSize _magazinePocket = new(1, 2);
    private static readonly GridSize _smallPocket = new(1, 1);
    private static readonly GridSize _utilityPocket = new(2, 2);

    public static IReadOnlyList<ItemTemplate> All { get; } =
    [
        Rig("rig_belt", "Belt rig", 2, 2, 0.5f, [_magazinePocket, _magazinePocket, _smallPocket, _smallPocket]),
        Rig("rig_chest", "Chest rig", 3, 2, 0.9f, [_magazinePocket, _magazinePocket, _magazinePocket, _magazinePocket, _smallPocket, _smallPocket]),
        Rig("rig_assault", "Assault rig", 3, 3, 1.4f, [_magazinePocket, _magazinePocket, _magazinePocket, _magazinePocket, _magazinePocket, _magazinePocket, _utilityPocket, _utilityPocket]),
        Carrier("carrier_light", "Light plate carrier", 3, 45f, 4.5f, 0.03f, [_magazinePocket, _magazinePocket, _magazinePocket, _smallPocket, _smallPocket]),
        Carrier("carrier_plate", "Plate carrier", 4, 60f, 7f, 0.06f, [_magazinePocket, _magazinePocket, _magazinePocket, _magazinePocket, _smallPocket, _smallPocket]),
        Carrier("carrier_heavy", "Heavy plate carrier", 5, 75f, 10f, 0.1f, [_magazinePocket, _magazinePocket, _magazinePocket, _magazinePocket, _utilityPocket]),

        Pack("pack_sling", "Sling bag", "gear/backpack_small", 3, 3, 0.4f, new GridSize(3, 4)),
        Pack("pack_day", "Day pack", "gear/backpack_small", 4, 4, 0.8f, new GridSize(4, 5)),
        Pack("pack_field", "Field pack", "gear/backpack_medium", 4, 5, 1.5f, new GridSize(5, 6)),
        Pack("pack_expedition", "Expedition pack", "gear/backpack_large", 5, 6, 2.6f, new GridSize(6, 7)),

        Pouch("pouch_small", "Small pouch", "items/pouch_small", 2, 2),
        Pouch("pouch_medium", "Medium pouch", "items/pouch_medium", 3, 2),
        Pouch("pouch_large", "Large pouch", "items/pouch_large", 3, 3),
    ];

    private static ItemTemplate Rig(string id, string name, int width, int height, float weight, GridSize[] pockets)
    {
        return new ItemTemplate
        {
            Id = id,
            Name = name,
            Category = ItemCategory.Rig,
            Width = width,
            Height = height,
            Weight = weight,
            Model = "gear/chest_rig",
            Storage = pockets,
        };
    }

    private static ItemTemplate Carrier(
        string id,
        string name,
        int armorClass,
        float durability,
        float weight,
        float speedPenalty,
        GridSize[] pockets)
    {
        return new ItemTemplate
        {
            Id = id,
            Name = name,
            Category = ItemCategory.Rig,
            Width = 3,
            Height = 3,
            Weight = weight,
            Model = "gear/plate_carrier",
            Storage = pockets,
            Armor = new ArmorSpec
            {
                ArmorClass = armorClass,
                Durability = durability,
                Covers = Protection.Chest,
                SpeedPenalty = speedPenalty,
                ErgonomicsPenalty = armorClass * 1.5f,
            },
        };
    }

    private static ItemTemplate Pack(string id, string name, string model, int width, int height, float weight, GridSize cells)
    {
        return new ItemTemplate
        {
            Id = id,
            Name = name,
            Category = ItemCategory.Backpack,
            Width = width,
            Height = height,
            Weight = weight,
            Model = model,
            Storage = [cells],
        };
    }

    private static ItemTemplate Pouch(string id, string name, string model, int cellsWide, int cellsHigh)
    {
        return new ItemTemplate
        {
            Id = id,
            Name = name,
            Category = ItemCategory.Pouch,
            Width = 2,
            Height = 2,
            Weight = 0.3f,
            Model = model,
            Storage = [new GridSize(cellsWide, cellsHigh)],
        };
    }
}
