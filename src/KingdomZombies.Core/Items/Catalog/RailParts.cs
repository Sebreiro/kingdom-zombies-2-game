using System.Collections.Generic;

namespace KingdomZombies.Core.Items.Catalog;

/// <summary>The parts that clamp to a rail on any weapon: optics, foregrips, lights and lasers.</summary>
public static class RailParts
{
    private const string Ak = Make.AkFamily;

    public static IReadOnlyList<ItemTemplate> All { get; } =
    [
        Make.Part("sight_reflex", "Reflex sight", Ak, "sight_reflex", 1, 0.1f, Fittings.RailOptic, ergonomics: -1f, spread: -3f, zoom: 1f),
        Make.Part("sight_holo", "Holographic sight", Ak, "sight_holo", 1, 0.3f, Fittings.RailOptic, ergonomics: -2f, spread: -4f, zoom: 1f),
        Make.Part("scope_prism", "Prism scope, 4x", Ak, "scope_prism", 2, 0.45f, Fittings.RailOptic, ergonomics: -4f, zoom: 4f),
        Make.Part("scope_lpvo", "Variable scope, 6x", Ak, "scope_lpvo", 2, 0.7f, Fittings.RailOptic, ergonomics: -7f, zoom: 6f),
        Make.Part("foregrip_vertical", "Vertical foregrip", Ak, "foregrip_vertical", 1, 0.1f, Fittings.Foregrip, ergonomics: 5f, recoil: -4f),
        Make.Part("foregrip_angled", "Angled foregrip", Ak, "foregrip_angled", 1, 0.08f, Fittings.Foregrip, ergonomics: 8f, recoil: -2f),
        Make.Part("tactical_light", "Weapon light", Ak, "tactical_light", 1, 0.12f, Fittings.Tactical, ergonomics: -1f, isTactical: true),
        Make.Part("tactical_laser", "Aiming laser", Ak, "tactical_laser", 1, 0.1f, Fittings.Tactical, ergonomics: -1f, spread: -5f, isTactical: true),
    ];
}
