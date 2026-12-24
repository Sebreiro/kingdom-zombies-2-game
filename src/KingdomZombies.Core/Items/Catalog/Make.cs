using System.Collections.Generic;

namespace KingdomZombies.Core.Items.Catalog;

/// <summary>Short forms for the rows of the catalogs, so a table of parts reads as a table.</summary>
internal static class Make
{
    public const string AkFamily = "weapons/ak";
    public const string ArFamily = "weapons/ar";
    public const string PistolFamily = "weapons/pistol";

    /// <summary>A weapon part. A zoom above zero makes it a sight.</summary>
    public static ItemTemplate Part(
        string id,
        string name,
        string family,
        string model,
        int width,
        float weight,
        string fitting,
        float ergonomics = 0f,
        float recoil = 0f,
        float spread = 0f,
        float velocity = 0f,
        float loudness = 0f,
        float zoom = 0f,
        bool isTactical = false,
        IReadOnlyList<PartSlot>? slots = null)
    {
        return new ItemTemplate
        {
            Id = id,
            Name = name,
            Category = ItemCategory.WeaponPart,
            Width = width,
            Weight = weight,
            Model = model,
            Slots = slots ?? [],
            Part = new PartSpec
            {
                Fittings = [fitting],
                Family = family,
                Ergonomics = ergonomics,
                RecoilPercent = recoil,
                SpreadPercent = spread,
                VelocityPercent = velocity,
                LoudnessPercent = loudness,
                Zoom = zoom > 0f ? zoom : 1f,
                IsSight = zoom > 0f,
                IsTactical = isTactical,
            },
        };
    }

    public static ItemTemplate Magazine(
        string id,
        string name,
        string family,
        string model,
        string fitting,
        string caliber,
        int capacity,
        float weight,
        float ergonomics = 0f,
        int width = 1,
        int height = 2)
    {
        return new ItemTemplate
        {
            Id = id,
            Name = name,
            Category = ItemCategory.Magazine,
            Width = width,
            Height = height,
            Weight = weight,
            Model = model,
            Part = new PartSpec { Fittings = [fitting], Family = family, Ergonomics = ergonomics },
            Magazine = new MagazineSpec(caliber, capacity),
        };
    }

    public static ItemTemplate Round(
        string id,
        string name,
        string caliber,
        float damage,
        float penetration,
        float armorDamage,
        float velocity,
        float ballistic,
        float fragment,
        float weight,
        float recoil = 0f,
        bool isTracer = false,
        string model = "items/ammo_rifle")
    {
        return new ItemTemplate
        {
            Id = id,
            Name = name,
            Category = ItemCategory.Ammunition,
            MaxStack = 60,
            Weight = weight,
            Model = model,
            Ammo = new AmmoSpec
            {
                Caliber = caliber,
                Damage = damage,
                Penetration = penetration,
                ArmorDamage = armorDamage,
                Velocity = velocity,
                BallisticCoefficient = ballistic,
                FragmentChance = fragment,
                RecoilPercent = recoil,
                IsTracer = isTracer,
                HeavyBleedChance = damage > 60f ? 0.2f : 0.1f,
            },
        };
    }

    public static ItemTemplate Resource(string id, string name, string model, int maxStack, float weight)
    {
        return new ItemTemplate
        {
            Id = id,
            Name = name,
            Category = ItemCategory.Resource,
            MaxStack = maxStack,
            Weight = weight,
            Model = model,
        };
    }

    public static PartSlot Slot(string id, string name, params IReadOnlyList<string> accepts)
    {
        return new PartSlot(id, name, isRequired: false, accepts);
    }

    public static PartSlot Required(string id, string name, params IReadOnlyList<string> accepts)
    {
        return new PartSlot(id, name, isRequired: true, accepts);
    }
}
