using System.Collections.Generic;

namespace KingdomZombies.Core.Items.Catalog;

/// <summary>
/// The rounds of each cartridge. Within a cartridge they trade harm to flesh against what they go through: a soft
/// point tears and is stopped by a vest, an armor-piercing round passes the vest and wounds less. The speed and the
/// ballistic coefficient of each are near those of the real cartridge.
/// </summary>
public static class Ammunition
{
    private const string Pistol = "items/ammo_pistol";

    public static IReadOnlyList<ItemTemplate> All { get; } =
    [
        Make.Round("762x39_sp", "7.62x39 soft point", Calibers.Rifle762x39, 68f, 15f, 30f, 715f, 0.26f, 0.25f, 0.016f),
        Make.Round("762x39_fmj", "7.62x39 full jacket", Calibers.Rifle762x39, 58f, 28f, 45f, 715f, 0.275f, 0.15f, 0.016f),
        Make.Round("762x39_tracer", "7.62x39 tracer", Calibers.Rifle762x39, 56f, 27f, 44f, 715f, 0.27f, 0.12f, 0.016f, isTracer: true),
        Make.Round("762x39_ap", "7.62x39 armor piercing", Calibers.Rifle762x39, 50f, 42f, 60f, 730f, 0.28f, 0.05f, 0.016f, recoil: 4f),

        Make.Round("545x39_sp", "5.45x39 soft point", Calibers.Rifle545x39, 62f, 12f, 25f, 880f, 0.3f, 0.35f, 0.01f),
        Make.Round("545x39_fmj", "5.45x39 full jacket", Calibers.Rifle545x39, 48f, 27f, 40f, 890f, 0.33f, 0.25f, 0.01f),
        Make.Round("545x39_tracer", "5.45x39 tracer", Calibers.Rifle545x39, 46f, 26f, 39f, 890f, 0.32f, 0.2f, 0.01f, isTracer: true),
        Make.Round("545x39_ap", "5.45x39 armor piercing", Calibers.Rifle545x39, 42f, 44f, 55f, 905f, 0.34f, 0.1f, 0.01f, recoil: 4f),

        Make.Round("556x45_sp", "5.56x45 soft point", Calibers.Rifle556x45, 64f, 13f, 26f, 920f, 0.24f, 0.4f, 0.012f),
        Make.Round("556x45_fmj", "5.56x45 full jacket", Calibers.Rifle556x45, 50f, 30f, 42f, 940f, 0.3f, 0.3f, 0.012f),
        Make.Round("556x45_tracer", "5.56x45 tracer", Calibers.Rifle556x45, 48f, 29f, 41f, 940f, 0.25f, 0.25f, 0.012f, isTracer: true),
        Make.Round("556x45_ap", "5.56x45 armor piercing", Calibers.Rifle556x45, 43f, 45f, 58f, 960f, 0.28f, 0.12f, 0.012f, recoil: 5f),

        Make.Round("762x51_sp", "7.62x51 soft point", Calibers.Rifle762x51, 95f, 20f, 35f, 810f, 0.34f, 0.3f, 0.024f),
        Make.Round("762x51_fmj", "7.62x51 full jacket", Calibers.Rifle762x51, 78f, 40f, 60f, 830f, 0.4f, 0.15f, 0.024f),
        Make.Round("762x51_ap", "7.62x51 armor piercing", Calibers.Rifle762x51, 68f, 55f, 75f, 850f, 0.41f, 0.08f, 0.024f, recoil: 5f),

        Make.Round("9x19_hp", "9x19 hollow point", Calibers.Pistol9x19, 70f, 5f, 15f, 360f, 0.13f, 0.2f, 0.012f, model: Pistol),
        Make.Round("9x19_fmj", "9x19 full jacket", Calibers.Pistol9x19, 48f, 12f, 25f, 370f, 0.15f, 0.05f, 0.012f, model: Pistol),
        Make.Round("9x19_ap", "9x19 armor piercing", Calibers.Pistol9x19, 38f, 24f, 40f, 420f, 0.11f, 0.02f, 0.012f, recoil: 6f, model: Pistol),
    ];
}
