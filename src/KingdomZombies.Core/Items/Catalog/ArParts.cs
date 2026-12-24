using System.Collections.Generic;

namespace KingdomZombies.Core.Items.Catalog;

/// <summary>The parts of the AR-15 pattern: uppers, barrels, handguards, stocks, magazines and muzzle devices.</summary>
public static class ArParts
{
    private const string Ar = Make.ArFamily;

    private static readonly PartSlot[] _railSlots =
    [
        Make.Slot(SlotIds.Foregrip, "Foregrip", Fittings.Foregrip),
        Make.Slot(SlotIds.Tactical, "Tactical device", Fittings.Tactical),
        Make.Slot(SlotIds.FrontSight, "Front sight", Fittings.ArFrontSight),
    ];

    private static readonly PartSlot[] _handleUpperSlots =
    [
        Make.Required(SlotIds.Barrel, "Barrel", Fittings.ArBarrel),
        Make.Required(SlotIds.Charging, "Charging handle", Fittings.ArCharging),
    ];

    private static readonly PartSlot[] _flatUpperSlots =
    [
        Make.Required(SlotIds.Barrel, "Barrel", Fittings.ArBarrel),
        Make.Required(SlotIds.Charging, "Charging handle", Fittings.ArCharging),
        Make.Slot(SlotIds.Optic, "Optic", Fittings.RailOptic),
    ];

    public static IReadOnlyList<ItemTemplate> All { get; } =
    [
        Make.Part("ar_upper_a1", "AR upper with fixed handle, early", Ar, "upper_a1", 3, 0.5f, Fittings.ArUpper, zoom: 1f, slots: _handleUpperSlots),
        Make.Part("ar_upper_a2", "AR upper with fixed handle", Ar, "upper_a2", 3, 0.55f, Fittings.ArUpper, spread: -3f, zoom: 1f, slots: _handleUpperSlots),
        Make.Part("ar_upper_flat", "AR flat-top upper", Ar, "upper_flat", 3, 0.45f, Fittings.ArUpper, ergonomics: 2f, slots: _flatUpperSlots),

        Make.Part("ar_barrel_508", "AR rifle barrel, 508 mm", Ar, "barrel_508", 4, 1.0f, Fittings.ArBarrel, ergonomics: -4f, recoil: -4f, spread: -10f, velocity: 5f, slots: BarrelSlots(Fittings.ArHandguardRifle)),
        Make.Part("ar_barrel_406", "AR barrel, 406 mm", Ar, "barrel_406", 3, 0.85f, Fittings.ArBarrel, slots: BarrelSlots(Fittings.ArHandguardCarbine)),
        Make.Part("ar_barrel_368", "AR carbine barrel, 368 mm", Ar, "barrel_368", 3, 0.8f, Fittings.ArBarrel, ergonomics: 3f, recoil: 3f, spread: 6f, velocity: -5f, slots: BarrelSlots(Fittings.ArHandguardCarbine)),
        Make.Part("ar_barrel_262", "AR short barrel, 262 mm", Ar, "barrel_262", 2, 0.6f, Fittings.ArBarrel, ergonomics: 8f, recoil: 10f, spread: 22f, velocity: -18f, loudness: 10f, slots: BarrelSlots(Fittings.ArHandguardShort)),

        Make.Part("ar_handguard_a1", "AR triangular handguard", Ar, "handguard_a1", 3, 0.35f, Fittings.ArHandguardRifle, ergonomics: 3f, recoil: -2f),
        Make.Part("ar_handguard_a2", "AR round handguard", Ar, "handguard_a2", 3, 0.4f, Fittings.ArHandguardRifle, ergonomics: 5f, recoil: -3f),
        Make.Part("ar_handguard_quad_rifle", "AR long quad rail", Ar, "handguard_quad_rifle", 3, 0.6f, Fittings.ArHandguardRifle, ergonomics: 3f, recoil: -5f, slots: _railSlots),
        Make.Part("ar_handguard_carbine", "AR carbine handguard", Ar, "handguard_carbine", 2, 0.3f, Fittings.ArHandguardCarbine, ergonomics: 5f, recoil: -2f),
        Make.Part("ar_handguard_quad_carbine", "AR carbine quad rail", Ar, "handguard_quad_carbine", 2, 0.45f, Fittings.ArHandguardCarbine, ergonomics: 4f, recoil: -4f, slots: _railSlots),
        Make.Part("ar_handguard_slim", "AR slim free-float handguard", Ar, "handguard_slim", 2, 0.3f, Fittings.ArHandguardCarbine, ergonomics: 9f, recoil: -4f, spread: -5f, slots: _railSlots),
        Make.Part("ar_handguard_cqb", "AR short rail", Ar, "handguard_cqb", 2, 0.3f, Fittings.ArHandguardShort, ergonomics: 6f, recoil: -3f, slots: _railSlots),

        Make.Part("ar_stock_a1", "AR fixed stock, early", Ar, "stock_a1", 2, 0.4f, Fittings.ArStock, ergonomics: 4f, recoil: -22f),
        Make.Part("ar_stock_a2", "AR fixed stock", Ar, "stock_a2", 2, 0.45f, Fittings.ArStock, ergonomics: 5f, recoil: -25f),
        Make.Part("ar_stock_collapsible", "AR adjustable stock", Ar, "stock_collapsible", 2, 0.25f, Fittings.ArStock, ergonomics: 9f, recoil: -20f),
        Make.Part("ar_stock_crane", "AR wide adjustable stock", Ar, "stock_crane", 2, 0.35f, Fittings.ArStock, ergonomics: 8f, recoil: -24f),

        Make.Part("ar_grip_a1", "AR grip, early", Ar, "grip_a1", 1, 0.06f, Fittings.ArGrip, ergonomics: 4f),
        Make.Part("ar_grip_a2", "AR grip", Ar, "grip_a2", 1, 0.07f, Fittings.ArGrip, ergonomics: 6f),
        Make.Part("ar_grip_ergo", "AR moulded grip", Ar, "grip_ergo", 1, 0.08f, Fittings.ArGrip, ergonomics: 10f),

        Make.Magazine("ar_mag_20", "AR magazine, 20 rounds", Ar, "mag_20", Fittings.ArMagazine556, Calibers.Rifle556x45, 20, 0.09f, ergonomics: 2f, height: 1),
        Make.Magazine("ar_mag_30", "AR aluminium magazine, 30 rounds", Ar, "mag_30", Fittings.ArMagazine556, Calibers.Rifle556x45, 30, 0.11f),
        Make.Magazine("ar_mag_30_polymer", "AR polymer magazine, 30 rounds", Ar, "mag_30_polymer", Fittings.ArMagazine556, Calibers.Rifle556x45, 30, 0.13f, ergonomics: 1f),
        Make.Magazine("ar_mag_drum", "AR drum, 60 rounds", Ar, "mag_drum", Fittings.ArMagazine556, Calibers.Rifle556x45, 60, 0.6f, ergonomics: -10f, width: 2),
        Make.Magazine("ar_mag_762_20", "Battle rifle magazine, 20 rounds of 7.62", Ar, "mag_20", Fittings.ArMagazine762, Calibers.Rifle762x51, 20, 0.2f),

        Make.Part("ar_muzzle_prong", "AR three-prong flash hider", Ar, "muzzle_prong", 1, 0.05f, Fittings.ArMuzzle, recoil: -2f, loudness: -5f),
        Make.Part("ar_muzzle_birdcage", "AR closed flash hider", Ar, "muzzle_birdcage", 1, 0.06f, Fittings.ArMuzzle, recoil: -4f),
        Make.Part("ar_muzzle_brake", "AR muzzle brake", Ar, "muzzle_brake", 1, 0.1f, Fittings.ArMuzzle, ergonomics: -1f, recoil: -10f, loudness: 12f),
        Make.Part("ar_muzzle_suppressor", "AR suppressor", Ar, "muzzle_suppressor", 2, 0.5f, Fittings.ArMuzzle, ergonomics: -9f, recoil: -7f, velocity: 1f, loudness: -70f),

        Make.Part("ar_carry_handle", "AR detachable carry handle", Ar, "carry_handle", 2, 0.25f, Fittings.RailOptic, ergonomics: -2f, zoom: 1f),
        Make.Part("ar_sight_rear_flip", "Folding rear sight", Ar, "sight_rear_flip", 1, 0.05f, Fittings.RailOptic, zoom: 1f),
        Make.Part("ar_sight_front_flip", "Folding front sight", Ar, "sight_front_flip", 1, 0.05f, Fittings.ArFrontSight, spread: -2f),
        Make.Part("ar_charging_handle", "AR charging handle", Ar, "charging_handle", 1, 0.04f, Fittings.ArCharging),
        Make.Part("ar_charging_handle_extended", "AR extended charging handle", Ar, "charging_handle_extended", 1, 0.05f, Fittings.ArCharging, ergonomics: 3f),
    ];

    private static PartSlot[] BarrelSlots(string handguard)
    {
        return
        [
            Make.Required(SlotIds.Handguard, "Handguard", handguard),
            Make.Slot(SlotIds.Muzzle, "Muzzle", Fittings.ArMuzzle),
        ];
    }
}
