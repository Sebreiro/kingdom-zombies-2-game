using System;
using System.Linq;
using KingdomZombies.Application.Messages;
using KingdomZombies.Core.Camp;
using KingdomZombies.Core.Changes;
using KingdomZombies.Core.Forest;
using KingdomZombies.Core.Health;
using KingdomZombies.Core.Horde;
using KingdomZombies.Core.Loot;
using KingdomZombies.Core.Simulation;
using KingdomZombies.Core.Survivors;
using KingdomZombies.Core.Terrain;

namespace KingdomZombies.Application.Codec;

/// <summary>Turns the things of the world into what is sent about them.</summary>
public static class WorldCodec
{
    private static readonly BodyPart[] _parts = Enum.GetValues<BodyPart>();

    public static BuildingData ToData(Building building)
    {
        return new BuildingData
        {
            Id = building.Id,
            Kind = building.Kind,
            X = building.Origin.X,
            Z = building.Origin.Z,
            QuarterTurns = building.QuarterTurns,
            Level = building.Level,
            Health = Round(building.Health),
            WorkLeft = Round(building.WorkLeft),
            IsBuilt = building.IsBuilt,
            RecipeIndex = building.RecipeIndex,
            Workers = [.. building.Workers],
        };
    }

    public static TreeData ToData(WoodTree tree)
    {
        return new TreeData
        {
            Id = tree.Id,
            X = Round(tree.Position.X),
            Z = Round(tree.Position.Z),
            Variant = tree.Variant,
            Scale = Round(tree.Scale),
            Stage = tree.Stage,
            FallAngle = Round(tree.FallAngle),
            Cuts = [.. tree.Cuts.Select(cut => new CutData(Round(cut.Angle), Round(cut.Height)))],
        };
    }

    public static LogData ToData(Log log)
    {
        return new LogData(log.Id, Round(log.Position.X), Round(log.Position.Z), Round(log.Angle), log.CarrierId);
    }

    public static LootBoxData ToData(LootBox box)
    {
        return new LootBoxData(box.Id, box.Kind, Round(box.Position.X), Round(box.Position.Z), Round(box.Angle), ItemCodec.ToData(box.Grid));
    }

    public static SiteData ToData(RuinSite site)
    {
        return new SiteData(site.Id, site.Kind, site.Origin.X, site.Origin.Z, site.Width, site.Depth, site.QuarterTurns);
    }

    public static RockData ToData(RockSpot rock)
    {
        return new RockData(rock.Position.X, rock.Position.Z, rock.Variant, Round(rock.Scale), Round(rock.Angle));
    }

    public static EventData ToData(GameEvent gameEvent)
    {
        return new EventData(
            gameEvent.Kind,
            Round(gameEvent.Position.X),
            Round(gameEvent.Position.Z),
            gameEvent.Subject,
            gameEvent.Value,
            Round(gameEvent.Aim.X),
            Round(gameEvent.Aim.Z));
    }

    /// <summary>What everyone is told about how a survivor looks.</summary>
    public static SurvivorData ToLook(Survivor survivor)
    {
        return new SurvivorData
        {
            Id = survivor.Id,
            Name = survivor.Name,
            Look = survivor.Look,
            PlayerId = survivor.PlayerId,
            WorkplaceId = survivor.WorkplaceId,
            Worn = survivor.Equipment.Slots.ToDictionary(slot => slot.Key, slot => slot.Value.Template.Id),
            Held = survivor.InHands is null ? null : ItemCodec.ToData(survivor.InHands),
        };
    }

    public static SurvivorState ToState(Survivor survivor)
    {
        return new SurvivorState(
            survivor.Id,
            Round(survivor.Position.X),
            Round(survivor.Position.Z),
            Round(survivor.Facing),
            Round(survivor.Pitch),
            survivor.Act,
            Round(survivor.Health.Total / survivor.Health.TotalMaximum),
            survivor.IsElevated);
    }

    public static ZombieState ToState(Zombie zombie)
    {
        return new ZombieState(
            zombie.Id,
            zombie.Kind,
            Round(zombie.Position.X),
            Round(zombie.Position.Z),
            Round(zombie.Facing),
            zombie.Act,
            Round(Math.Max(0f, zombie.Health / zombie.Spec.Health)));
    }

    public static HealthData ToData(BodyHealth health, Needs needs)
    {
        return new HealthData
        {
            Current = [.. _parts.Select(part => Round(health.Current(part)))],
            Maximum = [.. _parts.Select(health.Maximum)],
            Bleeding = [.. _parts.Select(part => (int)health.Bleeding(part))],
            Fractured = [.. _parts.Select(health.IsFractured)],
            Energy = MathF.Floor(needs.Energy),
            Water = MathF.Floor(needs.Water),
            IsInPain = health.IsInPain,
            LegFactor = health.LegFactor,
            ArmFactor = health.ArmFactor,
        };
    }

    public static CampData ToCamp(GameSimulation simulation)
    {
        GameWorld world = simulation.World;
        return new CampData(
            world.Camp.MainLevel,
            world.Camp.IsAlarmRaised,
            world.Camp.Beds,
            world.Survivors.Count,
            simulation.Waves.Waiting,
            world.IsLost,
            world.Tally.ZombiesKilled,
            world.Tally.SurvivorsLost);
    }

    private static float Round(float value)
    {
        return MathF.Round(value * 100f) / 100f;
    }
}
