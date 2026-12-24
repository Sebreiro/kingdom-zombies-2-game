using System;
using System.Collections.Generic;
using System.Linq;
using KingdomZombies.Core.Camp;
using KingdomZombies.Core.Changes;
using KingdomZombies.Core.Geometry;
using KingdomZombies.Core.Health;
using KingdomZombies.Core.Inventory;
using KingdomZombies.Core.Items.Catalog;
using KingdomZombies.Core.Survivors;

namespace KingdomZombies.Core.Simulation;

/// <summary>
/// The slow life of the camp: the meal at dawn, new survivors who arrive, what buildings yield by themselves, the
/// infirmary that heals, and the wounds and needs that wear a survivor down.
/// </summary>
public sealed class CampLife
{
    public const int FoodPerDay = 2;
    public const int WaterPerDay = 1;

    /// <summary>The days between arrivals in a camp without a radio tower.</summary>
    public const int ArrivalDays = 4;

    private const float HungerHarm = 30f;
    private const float CampRange = 40f;
    private const float ArrivalDistance = 35f;

    private int _day = 1;
    private int _daysSinceArrival;
    private float _beat;

    public void Step(GameWorld world, float seconds)
    {
        if (world.Clock.Day != _day)
        {
            _day = world.Clock.Day;
            Dawn(world);
        }

        Produce(world, seconds);
        _beat += seconds;
        if (_beat >= 1f)
        {
            Heal(world, _beat);
            _beat = 0f;
        }

        Age(world, seconds);
    }

    private void Dawn(GameWorld world)
    {
        Survivor[] mouths = [.. world.Survivors.All.Where(survivor => survivor.IsNpc)];
        float saved = Best(world, BuildingKind.Kitchen, needsWorker: true);
        int food = (int)MathF.Ceiling(mouths.Length * FoodPerDay * (1f - saved));
        int water = mouths.Length * WaterPerDay;
        int served = world.Camp.Stash.Take(ItemIds.Food, food) + world.Camp.Stash.Take(ItemIds.Water, water);

        // A camp of players only has nobody to feed: players eat what they carry.
        float missing = food + water == 0 ? 0f : 1f - (served / (float)(food + water));
        if (missing > 0.01f)
        {
            world.Changes.Happened(GameEventKind.FoodRanOut, world.Camp.Main.Center);
            foreach (Survivor survivor in mouths)
            {
                survivor.Health.Wither(HungerHarm * missing);
                if (!survivor.IsAlive)
                {
                    world.Bury(survivor);
                }
            }
        }

        _daysSinceArrival++;
        float radio = Best(world, BuildingKind.RadioTower, needsWorker: false);
        int interval = radio > 0f ? (int)radio : ArrivalDays;
        if (_daysSinceArrival >= interval && missing <= 0.01f && world.Survivors.Count < world.Camp.Beds)
        {
            _daysSinceArrival = 0;
            Arrive(world);
        }
    }

    private static void Arrive(GameWorld world)
    {
        MapPoint from = world.Camp.Main.Center
            + (MapPoint.FromAngle(world.Random.Range(0f, MathF.Tau)) * ArrivalDistance);
        Survivor survivor = world.Survivors.Add(from);
        survivor.Equipment.TryEquip(world.Items.Create(ItemIds.Knife), EquipmentSlot.Melee);
        world.Changes.Happened(GameEventKind.SurvivorArrived, from, survivor.Id);
    }

    // The largest effect among the finished buildings of a kind, or zero.
    private static float Best(GameWorld world, BuildingKind kind, bool needsWorker)
    {
        float best = 0f;
        foreach (Building building in world.Camp.Buildings)
        {
            if (building.Kind == kind && building.IsBuilt && (!needsWorker || building.Workers.Count > 0))
            {
                best = kind == BuildingKind.RadioTower && best > 0f
                    ? Math.Min(best, building.Stats.Effect)
                    : Math.Max(best, building.Stats.Effect);
            }
        }

        return best;
    }

    private static void Produce(GameWorld world, float seconds)
    {
        foreach (Building building in world.Camp.Buildings)
        {
            if (!building.IsBuilt || building.Definition.Work != WorkStyle.None || building.Recipe is not Recipe recipe)
            {
                continue;
            }

            building.Progress += seconds * building.Stats.Speed;
            if (building.Progress >= recipe.WorkSeconds)
            {
                building.Progress = 0f;
                foreach (KeyValuePair<string, int> output in recipe.Outputs)
                {
                    world.Store(output.Key, output.Value);
                }
            }
        }
    }

    private static void Heal(GameWorld world, float seconds)
    {
        float rate = Best(world, BuildingKind.Infirmary, needsWorker: true);
        if (rate <= 0f)
        {
            return;
        }

        foreach (Survivor survivor in world.Survivors.All)
        {
            BodyHealth health = survivor.Health;
            if (!survivor.IsAlive || health.Total >= health.TotalMaximum || survivor.Position.DistanceTo(world.Camp.Main.Center) > CampRange)
            {
                continue;
            }

            BodyPart worst = Enum.GetValues<BodyPart>()
                .Where(part => !health.IsLost(part))
                .MinBy(part => health.Current(part) / health.Maximum(part));
            health.Heal(worst, rate * seconds);
        }
    }

    private static void Age(GameWorld world, float seconds)
    {
        foreach (Survivor survivor in world.Survivors.All.ToList())
        {
            survivor.Health.Pass(seconds);
            if (!survivor.IsNpc)
            {
                float loss = survivor.Needs.Pass(seconds);
                if (loss > 0f)
                {
                    survivor.Health.Wither(loss);
                }
            }

            if (!survivor.IsAlive)
            {
                world.Bury(survivor);
            }
        }
    }
}
