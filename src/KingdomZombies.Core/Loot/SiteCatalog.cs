using System.Collections.Generic;
using KingdomZombies.Core.Horde;
using static KingdomZombies.Core.Loot.Containers;

namespace KingdomZombies.Core.Loot;

/// <summary>The ruins of the map. The places of the containers follow the rooms of each ruin model.</summary>
public static class SiteCatalog
{
    private const float Half = 1.5708f;

    private static readonly SiteDefinition _houseA = new()
    {
        Kind = "house_a",
        Width = 5,
        Depth = 4,
        Searches = 8,
        MaximumZombies = 3,
        Spots = [new(Cabinet, -3.4f, -2.4f), new(Crate, 3f, 2.2f, Half), new(Duffle, 2.6f, -1.6f)],
    };

    private static readonly SiteDefinition _houseB = new()
    {
        Kind = "house_b",
        Width = 6,
        Depth = 5,
        Searches = 10,
        MinimumZombies = 2,
        MaximumZombies = 4,
        Spots = [new(Cabinet, -4.3f, -3.2f), new(Crate, -4.2f, 3f), new(Safe, 4.2f, 3.2f, -Half), new(Toolbox, 3f, 0.8f)],
    };

    private static readonly SiteDefinition _clinic = new()
    {
        Kind = "clinic",
        Width = 5,
        Depth = 4,
        Searches = 8,
        MinimumZombies = 2,
        MaximumZombies = 5,
        Nearest = 80f,
        Spots = [new(MedBag, 3.2f, -2.2f), new(MedBag, 3.2f, 1.8f), new(Cabinet, -3.3f, -2.2f), new(MedBag, -0.6f, -2.2f)],
    };

    private static readonly SiteDefinition _cabin = new()
    {
        Kind = "hunter_cabin",
        Width = 3,
        Depth = 3,
        Searches = 5,
        MaximumZombies = 2,
        Nearest = 45f,
        Furthest = 120f,
        Spots = [new(WeaponBox, -1.5f, -1.3f), new(Crate, 1.6f, 1.2f)],
    };

    private static readonly SiteDefinition _fuelStation = new()
    {
        Kind = "fuel_station",
        Width = 6,
        Depth = 5,
        Searches = 10,
        MinimumZombies = 2,
        MaximumZombies = 5,
        Nearest = 80f,
        Spots = [new(Toolbox, 2.6f, -1.6f), new(Crate, 0.5f, -1.5f), new(Duffle, 4.8f, 2f)],
    };

    private static readonly SiteDefinition _checkpoint = new()
    {
        Kind = "checkpoint",
        Width = 6,
        Depth = 4,
        Searches = 8,
        MinimumZombies = 3,
        MaximumZombies = 6,
        Nearest = 100f,
        Guardian = ZombieKind.Armored,
        Spots = [new(WeaponBox, 3.8f, 1.5f), new(Crate, 3.6f, -1.8f), new(Duffle, -3.7f, -0.9f), new(MedBag, -3.6f, -2.4f)],
    };

    private static readonly SiteDefinition _warehouse = new()
    {
        Kind = "warehouse",
        Width = 8,
        Depth = 6,
        Searches = 16,
        MinimumZombies = 4,
        MaximumZombies = 8,
        Nearest = 110f,
        Furthest = 185f,
        Guardian = ZombieKind.Brute,
        Spots =
        [
            new(Crate, 4f, -3.8f), new(Crate, 5.8f, -0.5f), new(Toolbox, -3f, -3.9f), new(WeaponBox, 2f, 3.8f),
            new(Crate, -2.5f, 3.5f), new(Safe, 6.2f, 4f, -Half),
        ],
    };

    private static readonly SiteDefinition _heliCrash = new()
    {
        Kind = "heli_crash",
        Width = 3,
        Depth = 6,
        Searches = 6,
        MinimumZombies = 3,
        MaximumZombies = 6,
        Nearest = 110f,
        Furthest = 185f,
        Guardian = ZombieKind.Armored,
        Spots = [new(WeaponBox, 3.4f, -1f, Half), new(WeaponBox, -3.2f, 2.5f, Half), new(MedBag, 3f, 3.5f), new(Duffle, -3.4f, -3f)],
    };

    private static readonly SiteDefinition _carA = new()
    {
        Kind = "car_wreck_a",
        Width = 2,
        Depth = 3,
        Searches = 3,
        MinimumZombies = 0,
        MaximumZombies = 2,
        Nearest = 40f,
        Furthest = 140f,
        Spots = [new(Duffle, 1.9f, -0.5f)],
    };

    private static readonly SiteDefinition _carB = new()
    {
        Kind = "car_wreck_b",
        Width = 2,
        Depth = 3,
        Searches = 3,
        MinimumZombies = 0,
        MaximumZombies = 2,
        Nearest = 40f,
        Furthest = 140f,
        Spots = [new(Toolbox, -1.9f, 1f)],
    };

    private static readonly SiteDefinition _bus = new()
    {
        Kind = "bus_wreck",
        Width = 2,
        Depth = 6,
        Searches = 5,
        MinimumZombies = 2,
        MaximumZombies = 5,
        Nearest = 70f,
        Spots = [new(Duffle, 2.2f, -2f), new(Duffle, 2.2f, 2.5f), new(MedBag, -2.2f, 0f)],
    };

    /// <summary>Every ruin a map gets, some kinds more than once.</summary>
    public static IReadOnlyList<SiteDefinition> Layout { get; } =
    [
        _warehouse, _heliCrash, _checkpoint, _fuelStation, _clinic, _houseB, _houseA, _bus, _cabin,
        _houseA, _houseB, _cabin, _carA, _carB, _carA, _carB, _heliCrash, _carA,
    ];
}
