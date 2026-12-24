using KingdomZombies.Core.Health;
using KingdomZombies.Core.Items;

namespace KingdomZombies.Core.Tests;

/// <summary>A small catalog of made-up items, so a test of a rule does not depend on the balance of the real ones.</summary>
internal static class TestItems
{
    public const string Wood = "wood";
    public const string Rifle = "rifle";
    public const string Magazine = "magazine";
    public const string Round = "round";
    public const string WeakRound = "weak-round";
    public const string Brake = "brake";
    public const string Vest = "vest";
    public const string PlateRig = "plate-rig";
    public const string PlainRig = "plain-rig";
    public const string Backpack = "backpack";
    public const string Bandage = "bandage";
    public const string Kit = "kit";
    public const string Pistol = "pistol";

    public static ItemCatalog Catalog { get; } = new(
    [
        new ItemTemplate { Id = Wood, Name = "Wood", Category = ItemCategory.Resource, MaxStack = 50, Weight = 1f },
        new ItemTemplate
        {
            Id = Rifle,
            Name = "Rifle",
            Category = ItemCategory.Weapon,
            Width = 4,
            Height = 2,
            Weight = 3f,
            Slots =
            [
                new PartSlot("magazine", "Magazine", isRequired: false, "mag"),
                new PartSlot("muzzle", "Muzzle", isRequired: true, "muzzle"),
            ],
            Weapon = new WeaponSpec
            {
                Caliber = "test",
                Kind = WeaponKind.Rifle,
                FireModes = [FireMode.Semi, FireMode.Automatic],
                RoundsPerMinute = 600,
                Ergonomics = 50f,
                RecoilVertical = 100f,
                RecoilHorizontal = 200f,
                AccuracyMoa = 2f,
                Family = "test",
                ServiceLife = 100f,
            },
        },
        new ItemTemplate
        {
            Id = Pistol,
            Name = "Pistol",
            Category = ItemCategory.Weapon,
            Width = 2,
            Weapon = new WeaponSpec
            {
                Caliber = "test",
                Kind = WeaponKind.Pistol,
                FireModes = [FireMode.Semi],
                RoundsPerMinute = 400,
                Ergonomics = 80f,
                RecoilVertical = 200f,
                RecoilHorizontal = 200f,
                AccuracyMoa = 8f,
                Family = "test",
            },
        },
        new ItemTemplate
        {
            Id = Magazine,
            Name = "Magazine",
            Category = ItemCategory.Magazine,
            Height = 2,
            Weight = 0.2f,
            Part = new PartSpec { Fittings = ["mag"] },
            Magazine = new MagazineSpec("test", 3),
        },
        new ItemTemplate
        {
            Id = Brake,
            Name = "Brake",
            Category = ItemCategory.WeaponPart,
            Weight = 0.1f,
            Part = new PartSpec { Fittings = ["muzzle"], RecoilPercent = -10f, Ergonomics = -2f, LoudnessPercent = 20f },
        },
        Ammo(Round, penetration: 40f),
        Ammo(WeakRound, penetration: 10f),
        new ItemTemplate
        {
            Id = Vest,
            Name = "Vest",
            Category = ItemCategory.BodyArmor,
            Width = 3,
            Height = 3,
            Armor = new ArmorSpec { ArmorClass = 4, Durability = 50f, Covers = [BodyPart.Thorax, BodyPart.Stomach] },
        },
        new ItemTemplate
        {
            Id = PlateRig,
            Name = "Plate rig",
            Category = ItemCategory.Rig,
            Width = 3,
            Height = 3,
            Storage = [new GridSize(1, 2), new GridSize(1, 2)],
            Armor = new ArmorSpec { ArmorClass = 4, Durability = 50f, Covers = [BodyPart.Thorax] },
        },
        new ItemTemplate
        {
            Id = PlainRig,
            Name = "Plain rig",
            Category = ItemCategory.Rig,
            Width = 3,
            Height = 2,
            Storage = [new GridSize(1, 2), new GridSize(2, 2)],
        },
        new ItemTemplate
        {
            Id = Backpack,
            Name = "Backpack",
            Category = ItemCategory.Backpack,
            Width = 4,
            Height = 4,
            Weight = 1f,
            Storage = [new GridSize(4, 5)],
        },
        new ItemTemplate
        {
            Id = Bandage,
            Name = "Bandage",
            Category = ItemCategory.Medical,
            Medical = new MedicalSpec { UseSeconds = 2f, Charges = 1f, LightBleedCost = 1f },
        },
        new ItemTemplate
        {
            Id = Kit,
            Name = "Kit",
            Category = ItemCategory.Medical,
            Medical = new MedicalSpec
            {
                UseSeconds = 3f,
                Charges = 100f,
                HealPerUse = 40f,
                LightBleedCost = 10f,
                HeavyBleedCost = 30f,
            },
        },
    ]);

    public static ItemFactory Factory()
    {
        return new ItemFactory(Catalog, new IdSource());
    }

    private static ItemTemplate Ammo(string id, float penetration)
    {
        return new ItemTemplate
        {
            Id = id,
            Name = id,
            Category = ItemCategory.Ammunition,
            MaxStack = 60,
            Weight = 0.01f,
            Ammo = new AmmoSpec
            {
                Caliber = "test",
                Damage = 50f,
                Penetration = penetration,
                ArmorDamage = 50f,
                Velocity = 800f,
                BallisticCoefficient = 0.3f,
                LightBleedChance = 0f,
                HeavyBleedChance = 0f,
            },
        };
    }
}
