using System;
using System.Collections.Generic;
using System.Linq;

namespace KingdomZombies.Core.Loot;

/// <summary>The containers of the ruins and what each kind may hold.</summary>
public static class Containers
{
    public const string Crate = "crate_wood";
    public const string WeaponBox = "weapon_box";
    public const string Toolbox = "toolbox";
    public const string MedBag = "medbag";
    public const string Duffle = "duffle_bag";
    public const string Cabinet = "cabinet";
    public const string Safe = "safe";

    private static readonly Dictionary<string, ContainerKind> _kinds = new ContainerKind[]
    {
        new(Crate, 6, 5, 2, 4,
        [
            new("scrap", 30, 6, 15), new("cloth", 25, 3, 8), new("wood", 15, 5, 12), new("parts", 12, 1, 4),
            new("food_can", 15, 1, 3), new("water", 10, 1, 3), new("gunpowder", 8, 1, 4),
        ]),
        new(Toolbox, 4, 4, 2, 3,
        [
            new("parts", 30, 2, 6), new("scrap", 25, 4, 10), new("hammer", 10), new("axe", 8), new("knife", 8),
            new("gunpowder", 10, 2, 5), new("tactical_light", 3), new("foregrip_vertical", 3),
        ]),
        new(MedBag, 4, 4, 2, 4,
        [
            new("bandage", 35, 1, 2), new("tourniquet", 15), new("splint", 12), new("medkit_small", 15),
            new("medkit_large", 5), new("painkillers", 15), new("surgical_kit", 3),
        ]),
        new(Duffle, 5, 5, 2, 4,
        [
            new("cloth", 20, 2, 6), new("food_can", 20, 1, 2), new("food_ration", 10), new("water", 15, 1, 2),
            new("9x19_fmj", 12, 10, 30), new("rig_belt", 4), new("rig_chest", 4), new("pack_sling", 4),
            new("pack_day", 3), new("cap", 5), new("vest_padded", 4), new("pouch_small", 3), new("p9_mag_15", 4),
            new("knife", 5), new("bat", 4),
        ]),
        new(Cabinet, 4, 6, 1, 3,
        [
            new("food_can", 25, 1, 3), new("cloth", 20, 2, 5), new("painkillers", 10), new("bandage", 12),
            new("9x19_hp", 8, 6, 18), new("water", 15, 1, 2), new("scrap", 10, 2, 6), new("pouch_small", 2),
        ]),
        new(Safe, 4, 4, 2, 3,
        [
            new("p9", 25), new("9x19_ap", 20, 10, 25), new("parts", 15, 3, 8), new("gunpowder", 15, 4, 10),
            new("sight_reflex", 5), new("p9_suppressor", 5), new("pouch_medium", 5), new("medkit_large", 5),
            new("vest_soft", 5),
        ]),
        new(WeaponBox, 8, 5, 3, 5,
        [
            new("akm", 7), new("akms", 4), new("ak74", 7), new("aks74u", 6), new("ak103", 3), new("ak74m", 3),
            new("m16a1", 5), new("m16a2", 4), new("m4", 5), new("m4a1", 3), new("rpk", 2), new("ak12", 1),
            new("m110", 1), new("ak101", 2), new("ak105", 2),
            new("762x39_fmj", 18, 20, 60), new("545x39_fmj", 18, 20, 60), new("556x45_fmj", 18, 20, 60),
            new("762x51_fmj", 4, 10, 30), new("762x39_ap", 5, 10, 30), new("545x39_ap", 5, 10, 30),
            new("556x45_ap", 5, 10, 30), new("ak_mag_762_30", 10), new("ak_mag_545_30", 10), new("ar_mag_30", 10),
            new("ak_mag_762_drum", 2), new("ar_mag_drum", 2), new("ak_muzzle_suppressor", 2),
            new("ar_muzzle_suppressor", 2), new("ak_handguard_rail", 3), new("ar_handguard_quad_carbine", 3),
            new("ak_cover_rail", 3), new("ak_stock_tube", 3), new("ar_stock_crane", 3), new("sight_holo", 3),
            new("scope_prism", 2), new("scope_lpvo", 1), new("foregrip_angled", 3), new("tactical_laser", 3),
            new("helmet_steel", 4), new("helmet_combat", 2), new("vest_plate", 3), new("carrier_light", 3),
            new("rig_assault", 3), new("pack_field", 2), new("pouch_large", 1),
        ]),
    }.ToDictionary(kind => kind.Model, StringComparer.Ordinal);

    public static IReadOnlyCollection<ContainerKind> All => _kinds.Values;

    public static ContainerKind Of(string model)
    {
        return _kinds[model];
    }
}
