using System.Collections.Generic;

namespace KingdomZombies.Core.Items.Catalog;

/// <summary>What the camp gathers and what a survivor uses up: resources, medicine, food, drink and hand weapons.</summary>
public static class Supplies
{
    public static IReadOnlyList<ItemTemplate> All { get; } =
    [
        Make.Resource(ItemIds.Wood, "Wood", "items/wood_bundle", 50, 0.6f),
        Make.Resource(ItemIds.Scrap, "Scrap", "items/scrap_pile", 50, 0.4f),
        Make.Resource(ItemIds.Cloth, "Cloth", "items/cloth_roll", 50, 0.1f),
        Make.Resource(ItemIds.Parts, "Parts", "items/parts_box", 30, 0.3f),
        Make.Resource(ItemIds.Gunpowder, "Gunpowder", "items/gunpowder_jar", 30, 0.1f),
        Provision(ItemIds.Food, "Food", "items/food_fresh", 40, 0.3f, energy: 12f, water: 2f, useSeconds: 3f),
        Provision(ItemIds.Water, "Water", "items/water_bottle", 10, 0.5f, energy: 0f, water: 45f, useSeconds: 3f),
        Provision("food_can", "Canned food", "items/food_can", 4, 0.4f, energy: 35f, water: 3f, useSeconds: 5f),
        Provision("food_ration", "Field ration", "items/food_ration", 2, 0.5f, energy: 60f, water: 5f, useSeconds: 7f),

        Medicine(ItemIds.Bandage, "Bandage", "items/bandage", new MedicalSpec { UseSeconds = 3f, Charges = 1f, LightBleedCost = 1f }),
        Medicine("tourniquet", "Pressure dressing", "items/tourniquet", new MedicalSpec { UseSeconds = 4f, Charges = 2f, LightBleedCost = 1f, HeavyBleedCost = 1f }),
        Medicine(ItemIds.Splint, "Splint", "items/splint", new MedicalSpec { UseSeconds = 5f, Charges = 1f, FractureCost = 1f }),
        Medicine(ItemIds.SmallKit, "First-aid kit", "items/medkit_small", new MedicalSpec { UseSeconds = 4f, Charges = 150f, HealPerUse = 50f, LightBleedCost = 15f }),
        Medicine(ItemIds.LargeKit, "Trauma kit", "items/medkit_large", new MedicalSpec { UseSeconds = 5f, Charges = 400f, HealPerUse = 70f, LightBleedCost = 15f, HeavyBleedCost = 60f }, width: 2),
        Medicine("surgical_kit", "Surgical kit", "items/surgical_kit", new MedicalSpec { UseSeconds = 12f, Charges = 3f, RestoreShare = 0.55f }, width: 2),
        Medicine(ItemIds.Painkillers, "Painkillers", "items/painkillers", new MedicalSpec { UseSeconds = 2f, Charges = 4f, PainReliefSeconds = 180f }),

        Hand(ItemIds.Axe, "Felling axe", "weapons/axe", 3, 1.6f, new MeleeSpec { Damage = 55f, Reach = 1.9f, SwingSeconds = 0.9f, ChopPower = 12f, BuildPower = 4f }),
        Hand(ItemIds.Knife, "Knife", "weapons/knife", 2, 0.3f, new MeleeSpec { Damage = 35f, Reach = 1.4f, SwingSeconds = 0.5f, ChopPower = 1f }),
        Hand(ItemIds.Hammer, "Hammer", "weapons/hammer", 2, 0.7f, new MeleeSpec { Damage = 30f, Reach = 1.5f, SwingSeconds = 0.7f, ChopPower = 1f, BuildPower = 12f }),
        Hand(ItemIds.Bat, "Nailed bat", "weapons/bat", 3, 1.1f, new MeleeSpec { Damage = 48f, Reach = 1.9f, SwingSeconds = 0.8f, ChopPower = 2f }),
    ];

    private static ItemTemplate Provision(
        string id,
        string name,
        string model,
        int maxStack,
        float weight,
        float energy,
        float water,
        float useSeconds)
    {
        return new ItemTemplate
        {
            Id = id,
            Name = name,
            Category = id is ItemIds.Food or ItemIds.Water ? ItemCategory.Resource : ItemCategory.Provision,
            MaxStack = maxStack,
            Weight = weight,
            Model = model,
            Provision = new ProvisionSpec(energy, water, useSeconds),
        };
    }

    private static ItemTemplate Medicine(string id, string name, string model, MedicalSpec spec, int width = 1)
    {
        return new ItemTemplate
        {
            Id = id,
            Name = name,
            Category = ItemCategory.Medical,
            Width = width,
            Weight = 0.1f * width,
            Model = model,
            Medical = spec,
        };
    }

    private static ItemTemplate Hand(string id, string name, string model, int height, float weight, MeleeSpec spec)
    {
        return new ItemTemplate
        {
            Id = id,
            Name = name,
            Category = ItemCategory.Melee,
            Height = height,
            Weight = weight,
            Model = model,
            Melee = spec,
        };
    }
}
