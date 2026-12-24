using System.Collections.Generic;

namespace KingdomZombies.Core.Items.Catalog;

/// <summary>The parts of the AK pattern: barrels, furniture, covers, magazines, muzzle devices and its own sights.</summary>
public static class AkParts
{
    private const string Ak = Make.AkFamily;

    private static readonly PartSlot[] _longBarrelSlots =
    [
        Make.Required(SlotIds.Handguard, "Handguard", Fittings.AkHandguard),
        Make.Slot(SlotIds.Muzzle, "Muzzle", Fittings.AkMuzzle),
    ];

    private static readonly PartSlot[] _shortBarrelSlots =
    [
        Make.Required(SlotIds.Handguard, "Handguard", Fittings.AkHandguardShort),
        Make.Slot(SlotIds.Muzzle, "Muzzle", Fittings.AkMuzzle),
    ];

    private static readonly PartSlot[] _railSlots =
    [
        Make.Slot(SlotIds.Foregrip, "Foregrip", Fittings.Foregrip),
        Make.Slot(SlotIds.Tactical, "Tactical device", Fittings.Tactical),
    ];

    public static IReadOnlyList<ItemTemplate> All { get; } =
    [
        Make.Part("ak_barrel_590", "AK heavy barrel, 590 mm", Ak, "barrel_590", 4, 1.6f, Fittings.AkBarrel, ergonomics: -8f, recoil: -6f, spread: -15f, velocity: 6f, slots: _longBarrelSlots),
        Make.Part("ak_barrel_415", "AK barrel, 415 mm", Ak, "barrel_415", 3, 1.0f, Fittings.AkBarrel, slots: _longBarrelSlots),
        Make.Part("ak_barrel_314", "AK carbine barrel, 314 mm", Ak, "barrel_314", 3, 0.85f, Fittings.AkBarrel, ergonomics: 4f, recoil: 5f, spread: 10f, velocity: -9f, slots: _longBarrelSlots),
        Make.Part("ak_barrel_210", "AK short barrel, 210 mm", Ak, "barrel_210", 2, 0.6f, Fittings.AkBarrel, ergonomics: 9f, recoil: 12f, spread: 30f, velocity: -22f, loudness: 10f, slots: _shortBarrelSlots),

        Make.Part("ak_handguard_wood", "AK wooden handguard", Ak, "handguard_wood", 2, 0.35f, Fittings.AkHandguard, ergonomics: 4f, recoil: -2f),
        Make.Part("ak_handguard_polymer", "AK polymer handguard", Ak, "handguard_polymer", 2, 0.25f, Fittings.AkHandguard, ergonomics: 7f, recoil: -3f),
        Make.Part("ak_handguard_rail", "AK railed handguard", Ak, "handguard_rail", 2, 0.4f, Fittings.AkHandguard, ergonomics: 5f, recoil: -5f, slots: _railSlots),
        Make.Part("ak_handguard_short_wood", "AK short wooden handguard", Ak, "handguard_short_wood", 2, 0.25f, Fittings.AkHandguardShort, ergonomics: 5f, recoil: -1f),
        Make.Part("ak_handguard_short_rail", "AK short railed handguard", Ak, "handguard_short_rail", 2, 0.3f, Fittings.AkHandguardShort, ergonomics: 6f, recoil: -3f, slots: _railSlots),

        Make.Part("ak_cover_standard", "AK receiver cover", Ak, "cover_standard", 2, 0.15f, Fittings.AkCover),
        Make.Part("ak_cover_rail", "AK receiver cover with rail", Ak, "cover_rail", 2, 0.25f, Fittings.AkCover, ergonomics: -1f, slots: [Make.Slot(SlotIds.Optic, "Optic", Fittings.RailOptic)]),

        Make.Part("ak_stock_wood", "AK wooden stock", Ak, "stock_wood", 2, 0.7f, Fittings.AkStock, ergonomics: 6f, recoil: -22f),
        Make.Part("ak_stock_polymer", "AK polymer stock", Ak, "stock_polymer", 2, 0.45f, Fittings.AkStock, ergonomics: 9f, recoil: -25f),
        Make.Part("ak_stock_skeleton", "AK folding steel stock", Ak, "stock_skeleton", 2, 0.5f, Fittings.AkStock, ergonomics: 5f, recoil: -18f),
        Make.Part("ak_stock_tube", "AK adapter with adjustable stock", Ak, "stock_tube", 2, 0.55f, Fittings.AkStock, ergonomics: 11f, recoil: -27f),

        Make.Part("ak_grip_bakelite", "AK bakelite grip", Ak, "grip_bakelite", 1, 0.1f, Fittings.AkGrip, ergonomics: 4f),
        Make.Part("ak_grip_polymer", "AK polymer grip", Ak, "grip_polymer", 1, 0.08f, Fittings.AkGrip, ergonomics: 6f),
        Make.Part("ak_grip_ergo", "AK moulded grip", Ak, "grip_ergo", 1, 0.09f, Fittings.AkGrip, ergonomics: 10f),

        Make.Magazine("ak_mag_762_30", "AK steel magazine, 30 rounds of 7.62", Ak, "mag_762_30", Fittings.AkMagazine762, Calibers.Rifle762x39, 30, 0.33f),
        Make.Magazine("ak_mag_762_drum", "AK drum, 75 rounds of 7.62", Ak, "mag_762_drum", Fittings.AkMagazine762, Calibers.Rifle762x39, 75, 0.9f, ergonomics: -12f, width: 2),
        Make.Magazine("ak_mag_545_30", "AK polymer magazine, 30 rounds of 5.45", Ak, "mag_545_30", Fittings.AkMagazine545, Calibers.Rifle545x39, 30, 0.23f),
        Make.Magazine("ak_mag_545_45", "AK long magazine, 45 rounds of 5.45", Ak, "mag_545_45", Fittings.AkMagazine545, Calibers.Rifle545x39, 45, 0.3f, ergonomics: -4f, height: 3),
        Make.Magazine("ak_mag_556_30", "AK magazine, 30 rounds of 5.56", Ak, "mag_556_30", Fittings.AkMagazine556, Calibers.Rifle556x45, 30, 0.22f),

        Make.Part("ak_muzzle_slant", "AK slant compensator", Ak, "muzzle_slant", 1, 0.03f, Fittings.AkMuzzle, recoil: -3f),
        Make.Part("ak_muzzle_brake", "AK two-chamber brake", Ak, "muzzle_brake", 1, 0.1f, Fittings.AkMuzzle, ergonomics: -1f, recoil: -9f, loudness: 10f),
        Make.Part("ak_muzzle_booster", "AK muzzle booster", Ak, "muzzle_booster", 1, 0.08f, Fittings.AkMuzzle, recoil: -4f),
        Make.Part("ak_muzzle_flash_hider", "AK flash hider", Ak, "muzzle_flash_hider", 1, 0.06f, Fittings.AkMuzzle, recoil: -2f, loudness: -5f),
        Make.Part("ak_muzzle_suppressor", "AK suppressor", Ak, "muzzle_suppressor", 2, 0.45f, Fittings.AkMuzzle, ergonomics: -9f, recoil: -6f, velocity: 1f, loudness: -70f),

        Make.Part("ak_sight_rear_leaf", "AK rear leaf sight", Ak, "sight_rear_leaf", 1, 0.03f, Fittings.AkRearSight, zoom: 1f),
        Make.Part("ak_scope_side", "Side-rail scope, 4x", Ak, "scope_side", 2, 0.6f, Fittings.AkSideOptic, ergonomics: -5f, zoom: 4f),
    ];
}
