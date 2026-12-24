using System.Collections.Generic;
using System.Linq;
using KingdomZombies.Core.Terrain;
using static KingdomZombies.Core.Items.Catalog.ItemIds;

namespace KingdomZombies.Core.Camp;

/// <summary>Every kind of building with its three levels: what each costs, how strong it is and what it does.</summary>
public static class BuildingCatalog
{
    private static readonly Dictionary<BuildingKind, BuildingDefinition> _definitions = new BuildingDefinition[]
    {
        new()
        {
            Kind = BuildingKind.CampCenter, Name = "Camp center", Model = "camp_center", Width = 3, Depth = 3,
            Work = WorkStyle.Guard,
            Levels =
            [
                Level(Price.Free, 0f, 800f),
                Level(Price.Of((Wood, 60), (Scrap, 20), (Cloth, 10)), 90f, 1500f),
                Level(Price.Of((Wood, 150), (Scrap, 80), (Parts, 40)), 180f, 3000f, workers: 2, effect: 1.5f),
            ],
        },
        new()
        {
            Kind = BuildingKind.Tent, Name = "Tent", Model = "tent", Width = 2, Depth = 2,
            Levels =
            [
                Level(Price.Of((Wood, 10), (Cloth, 6)), 40f, 150f, beds: 2),
                Level(Price.Of((Wood, 30), (Scrap, 4)), 60f, 300f, beds: 3),
                Level(Price.Of((Wood, 60), (Scrap, 15), (Parts, 5)), 90f, 600f, beds: 4),
            ],
        },
        new()
        {
            Kind = BuildingKind.LumberCamp, Name = "Lumber camp", Model = "lumber_camp", Width = 2, Depth = 2,
            Work = WorkStyle.Lumber,
            Levels =
            [
                Level(Price.Of((Wood, 15)), 40f, 200f, workers: 1),
                Level(Price.Of((Wood, 40), (Scrap, 10)), 70f, 400f, workers: 2, speed: 1.3f),
                Level(Price.Of((Wood, 80), (Scrap, 30), (Parts, 10)), 110f, 800f, workers: 3, speed: 1.6f),
            ],
        },
        new()
        {
            Kind = BuildingKind.Farm, Name = "Farm", Model = "farm", Width = 3, Depth = 3, Work = WorkStyle.Field,
            Levels =
            [
                Level(Price.Of((Wood, 20)), 50f, 150f, workers: 1),
                Level(Price.Of((Wood, 45), (Scrap, 10)), 80f, 300f, workers: 2, speed: 1.25f),
                Level(Price.Of((Wood, 90), (Scrap, 30), (Parts, 10)), 120f, 600f, workers: 3, speed: 1.5f),
            ],
            Recipes = [new Recipe("Harvest", Price.Free, Price.Of((Food, 2)), 60f)],
        },
        new()
        {
            Kind = BuildingKind.WaterCollector, Name = "Water collector", Model = "water_collector", Width = 1, Depth = 1,
            Levels =
            [
                Level(Price.Of((Wood, 8), (Cloth, 4)), 20f, 80f),
                Level(Price.Of((Wood, 20), (Scrap, 10)), 35f, 160f, speed: 1.6f),
                Level(Price.Of((Wood, 40), (Scrap, 25), (Parts, 5)), 50f, 320f, speed: 2.4f),
            ],
            Recipes = [new Recipe("Collect water", Price.Free, Price.Of((Water, 1)), 120f)],
        },
        new()
        {
            Kind = BuildingKind.ScavengerPost, Name = "Scavenger post", Model = "scavenger_post", Width = 2, Depth = 2,
            MainLevelNeeded = 2, Work = WorkStyle.Scavenge,
            Levels =
            [
                Level(Price.Of((Wood, 20), (Cloth, 5)), 50f, 200f, workers: 1),
                Level(Price.Of((Wood, 45), (Scrap, 15)), 80f, 400f, workers: 2, speed: 1.25f),
                Level(Price.Of((Wood, 90), (Scrap, 40), (Parts, 10)), 120f, 800f, workers: 3, speed: 1.5f),
            ],
        },
        new()
        {
            Kind = BuildingKind.Workshop, Name = "Workshop", Model = "workshop", Width = 2, Depth = 2,
            MainLevelNeeded = 2, Work = WorkStyle.Craft,
            Levels =
            [
                Level(Price.Of((Wood, 30), (Scrap, 10)), 60f, 250f, workers: 1),
                Level(Price.Of((Wood, 60), (Scrap, 30)), 90f, 500f, workers: 2, speed: 1.25f),
                Level(Price.Of((Wood, 100), (Scrap, 60), (Parts, 15)), 130f, 1000f, workers: 2, speed: 1.6f),
            ],
            Recipes =
            [
                new Recipe("Parts", Price.Of((Scrap, 2), (Wood, 1)), Price.Of((Parts, 1)), 30f),
                new Recipe("Felling axe", Price.Of((Wood, 2), (Scrap, 3)), Price.Of((Axe, 1)), 40f),
                new Recipe("Hammer", Price.Of((Wood, 1), (Scrap, 2)), Price.Of((Hammer, 1)), 30f),
                new Recipe("Padded vest", Price.Of((Cloth, 8)), Price.Of(("vest_padded", 1)), 60f, 2),
                new Recipe("Chest rig", Price.Of((Cloth, 6), (Scrap, 1)), Price.Of(("rig_chest", 1)), 60f, 2),
                new Recipe("Plate vest", Price.Of((Cloth, 6), (Scrap, 10), (Parts, 4)), Price.Of(("vest_plate", 1)), 120f, 3),
            ],
        },
        new()
        {
            Kind = BuildingKind.Kitchen, Name = "Kitchen", Model = "kitchen", Width = 2, Depth = 2,
            MainLevelNeeded = 2, Work = WorkStyle.Tend,
            Levels =
            [
                Level(Price.Of((Wood, 25), (Scrap, 5)), 60f, 200f, workers: 1, effect: 0.2f),
                Level(Price.Of((Wood, 50), (Scrap, 20)), 90f, 400f, workers: 1, effect: 0.35f),
                Level(Price.Of((Wood, 90), (Scrap, 40), (Parts, 10)), 120f, 800f, workers: 1, effect: 0.5f),
            ],
        },
        new()
        {
            Kind = BuildingKind.Infirmary, Name = "Infirmary", Model = "infirmary", Width = 2, Depth = 2,
            MainLevelNeeded = 2, Work = WorkStyle.Craft,
            Levels =
            [
                Level(Price.Of((Wood, 25), (Cloth, 10)), 60f, 200f, workers: 1, effect: 0.5f),
                Level(Price.Of((Wood, 50), (Cloth, 25), (Scrap, 10)), 90f, 400f, workers: 1, speed: 1.25f, effect: 1f),
                Level(Price.Of((Wood, 90), (Cloth, 40), (Parts, 10)), 120f, 800f, workers: 2, speed: 1.5f, effect: 2f),
            ],
            Recipes =
            [
                new Recipe("Bandage", Price.Of((Cloth, 1)), Price.Of((Bandage, 1)), 20f),
                new Recipe("Splint", Price.Of((Wood, 1), (Cloth, 1)), Price.Of((Splint, 1)), 25f, 2),
                new Recipe("First-aid kit", Price.Of((Cloth, 3), (Parts, 1)), Price.Of((SmallKit, 1)), 45f, 2),
                new Recipe("Trauma kit", Price.Of((Cloth, 6), (Parts, 2)), Price.Of((LargeKit, 1)), 80f, 3),
            ],
        },
        new()
        {
            Kind = BuildingKind.Armory, Name = "Armory", Model = "armory", Width = 2, Depth = 2,
            MainLevelNeeded = 3, Work = WorkStyle.Craft,
            Levels =
            [
                Level(Price.Of((Wood, 60), (Scrap, 40), (Parts, 10)), 90f, 400f, workers: 1),
                Level(Price.Of((Wood, 100), (Scrap, 80), (Parts, 25)), 130f, 800f, workers: 1, speed: 1.3f),
                Level(Price.Of((Wood, 150), (Scrap, 120), (Parts, 50)), 180f, 1600f, workers: 2, speed: 1.6f),
            ],
            Recipes =
            [
                new Recipe("7.62x39 full jacket", Price.Of((Scrap, 3), (Gunpowder, 2)), Price.Of(("762x39_fmj", 30)), 40f),
                new Recipe("5.45x39 full jacket", Price.Of((Scrap, 3), (Gunpowder, 2)), Price.Of(("545x39_fmj", 30)), 40f),
                new Recipe("5.56x45 full jacket", Price.Of((Scrap, 3), (Gunpowder, 2)), Price.Of(("556x45_fmj", 30)), 40f),
                new Recipe("9x19 full jacket", Price.Of((Scrap, 2), (Gunpowder, 1)), Price.Of(("9x19_fmj", 30)), 30f),
                new Recipe("7.62x39 armor piercing", Price.Of((Scrap, 5), (Gunpowder, 3), (Parts, 1)), Price.Of(("762x39_ap", 30)), 60f, 2),
                new Recipe("5.45x39 armor piercing", Price.Of((Scrap, 5), (Gunpowder, 3), (Parts, 1)), Price.Of(("545x39_ap", 30)), 60f, 2),
                new Recipe("5.56x45 armor piercing", Price.Of((Scrap, 5), (Gunpowder, 3), (Parts, 1)), Price.Of(("556x45_ap", 30)), 60f, 2),
                new Recipe("7.62x51 full jacket", Price.Of((Scrap, 4), (Gunpowder, 3)), Price.Of(("762x51_fmj", 20)), 50f, 3),
            ],
        },
        new()
        {
            Kind = BuildingKind.Watchtower, Name = "Watchtower", Model = "watchtower", Width = 1, Depth = 1,
            MainLevelNeeded = 2, Work = WorkStyle.Guard,
            Levels =
            [
                Level(Price.Of((Wood, 25)), 40f, 250f, workers: 1, effect: 1.25f),
                Level(Price.Of((Wood, 50), (Scrap, 15)), 60f, 500f, workers: 1, effect: 1.5f),
                Level(Price.Of((Wood, 80), (Scrap, 40), (Parts, 10)), 90f, 1000f, workers: 2, effect: 1.75f),
            ],
        },
        new()
        {
            Kind = BuildingKind.RadioTower, Name = "Radio tower", Model = "radio_tower", Width = 1, Depth = 1,
            MainLevelNeeded = 2,
            Levels =
            [
                Level(Price.Of((Wood, 20), (Scrap, 20)), 60f, 150f, effect: 3f),
                Level(Price.Of((Wood, 40), (Scrap, 40), (Parts, 5)), 90f, 300f, effect: 2f),
                Level(Price.Of((Wood, 60), (Scrap, 60), (Parts, 20)), 120f, 600f, effect: 1f),
            ],
        },
        new()
        {
            Kind = BuildingKind.Wall, Name = "Wall", Model = "wall", Width = 1, Depth = 1, Cells = CellUse.Wall,
            Levels =
            [
                Level(Price.Of((Wood, 4)), 8f, 250f),
                Level(Price.Of((Wood, 6), (Scrap, 3)), 14f, 600f),
                Level(Price.Of((Scrap, 8), (Parts, 3)), 20f, 1400f),
            ],
        },
        new()
        {
            Kind = BuildingKind.Gate, Name = "Gate", Model = "gate", Width = 1, Depth = 1, Cells = CellUse.Gate,
            Levels =
            [
                Level(Price.Of((Wood, 8)), 12f, 300f),
                Level(Price.Of((Wood, 10), (Scrap, 6)), 18f, 700f),
                Level(Price.Of((Scrap, 12), (Parts, 5)), 26f, 1600f),
            ],
        },
        new()
        {
            Kind = BuildingKind.SpikeTrap, Name = "Spike trap", Model = "spike_trap", Width = 1, Depth = 1,
            Cells = CellUse.Trap,
            Levels =
            [
                Level(Price.Of((Wood, 5)), 8f, 60f, effect: 15f),
                Level(Price.Of((Wood, 6), (Scrap, 4)), 12f, 120f, effect: 30f),
                Level(Price.Of((Scrap, 10), (Parts, 2)), 16f, 240f, effect: 50f),
            ],
        },
    }.ToDictionary(definition => definition.Kind);

    public static IReadOnlyCollection<BuildingDefinition> All => _definitions.Values;

    public static BuildingDefinition Of(BuildingKind kind)
    {
        return _definitions[kind];
    }

    private static BuildingLevel Level(
        IReadOnlyDictionary<string, int> cost,
        float buildSeconds,
        float health,
        int workers = 0,
        int beds = 0,
        float speed = 1f,
        float effect = 0f)
    {
        return new BuildingLevel
        {
            Cost = cost,
            BuildSeconds = buildSeconds,
            Health = health,
            Workers = workers,
            Beds = beds,
            Speed = speed,
            Effect = effect,
        };
    }
}
