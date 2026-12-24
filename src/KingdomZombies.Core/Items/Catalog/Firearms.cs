using System.Collections.Generic;

namespace KingdomZombies.Core.Items.Catalog;

/// <summary>
/// The receivers of the firearms. A variant of a family is its own receiver: it sets the cartridge, the fire modes
/// and the numbers the parts then change. <see cref="WeaponBuilds"/> says which parts each variant comes with.
/// </summary>
public static class Firearms
{
    public static IReadOnlyList<ItemTemplate> All { get; } =
    [
        Ak("akm", "AKM", Calibers.Rifle762x39, Fittings.AkMagazine762, WeaponKind.Rifle, 600, 42f, 150f, 62f, 3.5f),
        Ak("akms", "AKMS", Calibers.Rifle762x39, Fittings.AkMagazine762, WeaponKind.Rifle, 600, 43f, 152f, 63f, 3.6f),
        Ak("ak103", "AK-103", Calibers.Rifle762x39, Fittings.AkMagazine762, WeaponKind.Rifle, 600, 45f, 145f, 60f, 3.3f),
        Ak("ak104", "AK-104", Calibers.Rifle762x39, Fittings.AkMagazine762, WeaponKind.Carbine, 600, 47f, 148f, 62f, 3.5f),
        Ak("rpk", "RPK", Calibers.Rifle762x39, Fittings.AkMagazine762, WeaponKind.MachineGun, 600, 34f, 138f, 55f, 2.8f),
        Ak("ak74", "AK-74", Calibers.Rifle545x39, Fittings.AkMagazine545, WeaponKind.Rifle, 650, 44f, 108f, 46f, 3.0f),
        Ak("aks74", "AKS-74", Calibers.Rifle545x39, Fittings.AkMagazine545, WeaponKind.Rifle, 650, 45f, 110f, 47f, 3.1f),
        Ak("ak74m", "AK-74M", Calibers.Rifle545x39, Fittings.AkMagazine545, WeaponKind.Rifle, 650, 47f, 105f, 45f, 2.9f),
        Ak("aks74u", "AKS-74U", Calibers.Rifle545x39, Fittings.AkMagazine545, WeaponKind.Carbine, 700, 52f, 112f, 50f, 3.4f),
        Ak("ak105", "AK-105", Calibers.Rifle545x39, Fittings.AkMagazine545, WeaponKind.Carbine, 650, 49f, 107f, 46f, 3.0f),
        Ak("rpk74", "RPK-74", Calibers.Rifle545x39, Fittings.AkMagazine545, WeaponKind.MachineGun, 650, 36f, 100f, 42f, 2.5f),
        Ak("ak12", "AK-12", Calibers.Rifle545x39, Fittings.AkMagazine545, WeaponKind.Rifle, 700, 50f, 100f, 43f, 2.7f, FireMode.Semi, FireMode.Burst, FireMode.Automatic),
        Ak("ak101", "AK-101", Calibers.Rifle556x45, Fittings.AkMagazine556, WeaponKind.Rifle, 650, 46f, 104f, 45f, 2.9f),
        Ak("ak102", "AK-102", Calibers.Rifle556x45, Fittings.AkMagazine556, WeaponKind.Carbine, 650, 48f, 106f, 46f, 3.0f),

        Ar("m16a1", "M16A1", Calibers.Rifle556x45, Fittings.ArMagazine556, WeaponKind.Rifle, 800, 46f, 98f, 40f, 2.2f, FireMode.Semi, FireMode.Automatic),
        Ar("m16a2", "M16A2", Calibers.Rifle556x45, Fittings.ArMagazine556, WeaponKind.Rifle, 800, 47f, 96f, 39f, 2.0f, FireMode.Semi, FireMode.Burst),
        Ar("m16a4", "M16A4", Calibers.Rifle556x45, Fittings.ArMagazine556, WeaponKind.Rifle, 800, 48f, 95f, 39f, 1.9f, FireMode.Semi, FireMode.Burst),
        Ar("m4", "M4", Calibers.Rifle556x45, Fittings.ArMagazine556, WeaponKind.Carbine, 850, 52f, 99f, 41f, 2.1f, FireMode.Semi, FireMode.Burst),
        Ar("m4a1", "M4A1", Calibers.Rifle556x45, Fittings.ArMagazine556, WeaponKind.Carbine, 850, 53f, 98f, 41f, 2.0f, FireMode.Semi, FireMode.Automatic),
        Ar("m4cqb", "M4 CQB", Calibers.Rifle556x45, Fittings.ArMagazine556, WeaponKind.Carbine, 850, 55f, 101f, 43f, 2.3f, FireMode.Semi, FireMode.Automatic),
        Ar("m110", "M110", Calibers.Rifle762x51, Fittings.ArMagazine762, WeaponKind.Marksman, 500, 38f, 225f, 82f, 1.2f, FireMode.Semi),

        new ItemTemplate
        {
            Id = "p9",
            Name = "P9 service pistol",
            Category = ItemCategory.Weapon,
            Width = 2,
            Weight = 0.75f,
            Model = "frame",
            Slots =
            [
                Make.Required(SlotIds.Magazine, "Magazine", Fittings.PistolMagazine),
                Make.Slot(SlotIds.Muzzle, "Muzzle", Fittings.PistolMuzzle),
                Make.Slot(SlotIds.Tactical, "Tactical device", Fittings.PistolTactical),
            ],
            Weapon = new WeaponSpec
            {
                Caliber = Calibers.Pistol9x19,
                Kind = WeaponKind.Pistol,
                FireModes = [FireMode.Semi],
                RoundsPerMinute = 450,
                Ergonomics = 78f,
                RecoilVertical = 85f,
                RecoilHorizontal = 45f,
                RecoilLean = 0.15f,
                AccuracyMoa = 9f,
                Family = Make.PistolFamily,
                ServiceLife = 12000f,
            },
        },
        Make.Magazine("p9_mag_15", "P9 magazine, 15 rounds", Make.PistolFamily, "mag_15", Fittings.PistolMagazine, Calibers.Pistol9x19, 15, 0.1f, height: 1),
        Make.Magazine("p9_mag_20", "P9 extended magazine, 20 rounds", Make.PistolFamily, "mag_20", Fittings.PistolMagazine, Calibers.Pistol9x19, 20, 0.13f, ergonomics: -3f, height: 1),
        Make.Part("p9_suppressor", "P9 suppressor", Make.PistolFamily, "muzzle_suppressor", 1, 0.2f, Fittings.PistolMuzzle, ergonomics: -8f, recoil: -8f, loudness: -75f),
        Make.Part("p9_light", "P9 light", Make.PistolFamily, "tactical_light", 1, 0.08f, Fittings.PistolTactical, ergonomics: -1f, isTactical: true),
    ];

    private static ItemTemplate Ak(
        string id,
        string name,
        string caliber,
        string magazine,
        WeaponKind kind,
        int roundsPerMinute,
        float ergonomics,
        float recoilVertical,
        float recoilHorizontal,
        float accuracy,
        params IReadOnlyList<FireMode> modes)
    {
        return new ItemTemplate
        {
            Id = id,
            Name = name,
            Category = ItemCategory.Weapon,
            Width = kind == WeaponKind.MachineGun ? 6 : kind == WeaponKind.Carbine ? 4 : 5,
            Height = 2,
            Weight = 1.5f,
            Model = "receiver",
            Slots =
            [
                Make.Required(SlotIds.Barrel, "Barrel", Fittings.AkBarrel),
                Make.Required(SlotIds.Cover, "Receiver cover", Fittings.AkCover),
                Make.Required(SlotIds.Grip, "Pistol grip", Fittings.AkGrip),
                Make.Slot(SlotIds.Stock, "Stock", Fittings.AkStock),
                Make.Slot(SlotIds.Magazine, "Magazine", magazine),
                Make.Slot(SlotIds.RearSight, "Rear sight", Fittings.AkRearSight),
                Make.Slot(SlotIds.SideOptic, "Side rail", Fittings.AkSideOptic),
            ],
            Weapon = new WeaponSpec
            {
                Caliber = caliber,
                Kind = kind,
                FireModes = modes.Count > 0 ? modes : [FireMode.Semi, FireMode.Automatic],
                RoundsPerMinute = roundsPerMinute,
                Ergonomics = ergonomics,
                RecoilVertical = recoilVertical,
                RecoilHorizontal = recoilHorizontal,
                RecoilLean = 0.5f,
                AccuracyMoa = accuracy,
                Family = Make.AkFamily,
                ServiceLife = 10000f,
            },
        };
    }

    private static ItemTemplate Ar(
        string id,
        string name,
        string caliber,
        string magazine,
        WeaponKind kind,
        int roundsPerMinute,
        float ergonomics,
        float recoilVertical,
        float recoilHorizontal,
        float accuracy,
        params IReadOnlyList<FireMode> modes)
    {
        return new ItemTemplate
        {
            Id = id,
            Name = name,
            Category = ItemCategory.Weapon,
            Width = kind == WeaponKind.Carbine ? 4 : 5,
            Height = 2,
            Weight = 0.9f,
            Model = "lower",
            Slots =
            [
                Make.Required(SlotIds.Upper, "Upper receiver", Fittings.ArUpper),
                Make.Required(SlotIds.Grip, "Pistol grip", Fittings.ArGrip),
                Make.Slot(SlotIds.Stock, "Stock", Fittings.ArStock),
                Make.Slot(SlotIds.Magazine, "Magazine", magazine),
            ],
            Weapon = new WeaponSpec
            {
                Caliber = caliber,
                Kind = kind,
                FireModes = modes,
                RoundsPerMinute = roundsPerMinute,
                Ergonomics = ergonomics,
                RecoilVertical = recoilVertical,
                RecoilHorizontal = recoilHorizontal,
                RecoilLean = 0.2f,
                AccuracyMoa = accuracy,
                Family = Make.ArFamily,
                ServiceLife = 7000f,
            },
        };
    }
}
