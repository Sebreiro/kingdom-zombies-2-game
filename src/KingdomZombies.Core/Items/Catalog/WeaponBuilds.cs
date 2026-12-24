using System;
using System.Collections.Generic;

namespace KingdomZombies.Core.Items.Catalog;

/// <summary>
/// The parts each firearm variant comes with, as a blueprint. A variant found in a crate or handed to a survivor is
/// built from this, with a full magazine.
/// </summary>
public static class WeaponBuilds
{
    private const string Sp762 = "762x39_fmj";
    private const string Sp545 = "545x39_fmj";
    private const string Sp556 = "556x45_fmj";

    private static readonly Dictionary<string, ItemBlueprint> _builds = new(StringComparer.Ordinal)
    {
        ["akm"] = Ak("akm", "415", "handguard_wood", "muzzle_slant", "cover_standard", "stock_wood", "grip_bakelite", "ak_mag_762_30", Sp762),
        ["akms"] = Ak("akms", "415", "handguard_wood", "muzzle_slant", "cover_standard", "stock_skeleton", "grip_bakelite", "ak_mag_762_30", Sp762),
        ["ak103"] = Ak("ak103", "415", "handguard_polymer", "muzzle_brake", "cover_standard", "stock_polymer", "grip_polymer", "ak_mag_762_30", Sp762),
        ["ak104"] = Ak("ak104", "314", "handguard_polymer", "muzzle_booster", "cover_standard", "stock_polymer", "grip_polymer", "ak_mag_762_30", Sp762),
        ["rpk"] = Ak("rpk", "590", "handguard_wood", "muzzle_flash_hider", "cover_standard", "stock_wood", "grip_bakelite", "ak_mag_762_drum", Sp762),
        ["ak74"] = Ak("ak74", "415", "handguard_wood", "muzzle_brake", "cover_standard", "stock_wood", "grip_bakelite", "ak_mag_545_30", Sp545),
        ["aks74"] = Ak("aks74", "415", "handguard_wood", "muzzle_brake", "cover_standard", "stock_skeleton", "grip_bakelite", "ak_mag_545_30", Sp545),
        ["ak74m"] = Ak("ak74m", "415", "handguard_polymer", "muzzle_brake", "cover_standard", "stock_polymer", "grip_polymer", "ak_mag_545_30", Sp545),
        ["aks74u"] = Ak("aks74u", "210", "handguard_short_wood", "muzzle_booster", "cover_standard", "stock_skeleton", "grip_bakelite", "ak_mag_545_30", Sp545),
        ["ak105"] = Ak("ak105", "314", "handguard_polymer", "muzzle_booster", "cover_standard", "stock_polymer", "grip_polymer", "ak_mag_545_30", Sp545),
        ["rpk74"] = Ak("rpk74", "590", "handguard_wood", "muzzle_flash_hider", "cover_standard", "stock_wood", "grip_bakelite", "ak_mag_545_45", Sp545),
        ["ak12"] = Ak("ak12", "415", "handguard_rail", "muzzle_brake", "cover_rail", "stock_tube", "grip_ergo", "ak_mag_545_30", Sp545),
        ["ak101"] = Ak("ak101", "415", "handguard_polymer", "muzzle_brake", "cover_standard", "stock_polymer", "grip_polymer", "ak_mag_556_30", Sp556),
        ["ak102"] = Ak("ak102", "314", "handguard_polymer", "muzzle_booster", "cover_standard", "stock_polymer", "grip_polymer", "ak_mag_556_30", Sp556),

        ["m16a1"] = Ar("m16a1", "upper_a1", "508", "handguard_a1", "muzzle_prong", "stock_a1", "grip_a1", "ar_mag_20", Sp556),
        ["m16a2"] = Ar("m16a2", "upper_a2", "508", "handguard_a2", "muzzle_birdcage", "stock_a2", "grip_a2", "ar_mag_30", Sp556),
        ["m16a4"] = Ar("m16a4", "upper_flat", "508", "handguard_quad_rifle", "muzzle_birdcage", "stock_a2", "grip_a2", "ar_mag_30", Sp556, "ar_carry_handle"),
        ["m4"] = Ar("m4", "upper_flat", "368", "handguard_carbine", "muzzle_birdcage", "stock_collapsible", "grip_a2", "ar_mag_30", Sp556, "ar_carry_handle"),
        ["m4a1"] = Ar("m4a1", "upper_flat", "368", "handguard_quad_carbine", "muzzle_birdcage", "stock_crane", "grip_a2", "ar_mag_30", Sp556, "ar_sight_rear_flip"),
        ["m4cqb"] = Ar("m4cqb", "upper_flat", "262", "handguard_cqb", "muzzle_birdcage", "stock_crane", "grip_ergo", "ar_mag_30_polymer", Sp556, "sight_reflex"),
        ["m110"] = Ar("m110", "upper_flat", "508", "handguard_quad_rifle", "muzzle_brake", "stock_a2", "grip_ergo", "ar_mag_762_20", "762x51_fmj", "scope_lpvo"),

        ["p9"] = new ItemBlueprint("p9") { Rounds = "9x19_fmj" }
            .With(SlotIds.Magazine, new ItemBlueprint("p9_mag_15") { Rounds = "9x19_fmj" }),
    };

    /// <summary>The ids of every firearm that has a build.</summary>
    public static IReadOnlyCollection<string> Ids => _builds.Keys;

    /// <summary>Returns the blueprint of a firearm as it comes, loaded.</summary>
    public static ItemBlueprint Of(string weaponId)
    {
        return _builds[weaponId];
    }

    private static ItemBlueprint Ak(
        string receiver,
        string barrel,
        string handguard,
        string muzzle,
        string cover,
        string stock,
        string grip,
        string magazine,
        string rounds)
    {
        ItemBlueprint fitted = new ItemBlueprint("ak_barrel_" + barrel)
            .With(SlotIds.Handguard, "ak_" + handguard)
            .With(SlotIds.Muzzle, "ak_" + muzzle);
        return new ItemBlueprint(receiver) { Rounds = rounds }
            .With(SlotIds.Barrel, fitted)
            .With(SlotIds.Cover, "ak_" + cover)
            .With(SlotIds.Stock, "ak_" + stock)
            .With(SlotIds.Grip, "ak_" + grip)
            .With(SlotIds.RearSight, "ak_sight_rear_leaf")
            .With(SlotIds.Magazine, new ItemBlueprint(magazine) { Rounds = rounds });
    }

    private static ItemBlueprint Ar(
        string receiver,
        string upper,
        string barrel,
        string handguard,
        string muzzle,
        string stock,
        string grip,
        string magazine,
        string rounds,
        string? optic = null)
    {
        ItemBlueprint fittedBarrel = new ItemBlueprint("ar_barrel_" + barrel)
            .With(SlotIds.Handguard, "ar_" + handguard)
            .With(SlotIds.Muzzle, "ar_" + muzzle);
        ItemBlueprint fittedUpper = new ItemBlueprint("ar_" + upper)
            .With(SlotIds.Barrel, fittedBarrel)
            .With(SlotIds.Charging, "ar_charging_handle");
        if (optic is not null)
        {
            fittedUpper = fittedUpper.With(SlotIds.Optic, optic);
        }

        return new ItemBlueprint(receiver) { Rounds = rounds }
            .With(SlotIds.Upper, fittedUpper)
            .With(SlotIds.Stock, "ar_" + stock)
            .With(SlotIds.Grip, "ar_" + grip)
            .With(SlotIds.Magazine, new ItemBlueprint(magazine) { Rounds = rounds });
    }
}
