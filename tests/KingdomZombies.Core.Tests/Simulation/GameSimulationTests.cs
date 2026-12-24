using System.Linq;
using KingdomZombies.Core.Camp;
using KingdomZombies.Core.Changes;
using KingdomZombies.Core.Daylight;
using KingdomZombies.Core.Items.Catalog;
using KingdomZombies.Core.Simulation;
using KingdomZombies.Core.Survivors;
using Shouldly;
using Xunit;

namespace KingdomZombies.Core.Tests.Simulation;

public sealed class GameSimulationTests
{
    [Fact]
    public void Step_Once_AdvancesTheTickAndTheClock()
    {
        GameSimulation simulation = new(TestWorlds.Empty());

        simulation.Step();

        simulation.Tick.ShouldBe(1);
        simulation.World.Clock.Seconds.ShouldBe(GameSimulation.TickSeconds);
    }

    [Fact]
    public void Step_AfterTheCampIsLost_StopsTheClockAndLetsNobodyArrive()
    {
        GameWorld world = TestWorlds.Empty();
        GameSimulation simulation = new(world);
        world.Bury(TestWorlds.AddSurvivor(world, 0f, 8f));
        float lostAt = world.Clock.Seconds;

        TestWorlds.Run(simulation, DayClock.DayLength * 3f);

        world.Clock.Seconds.ShouldBe(lostAt);
        world.Survivors.Count.ShouldBe(0);
        simulation.Tick.ShouldBeGreaterThan(0);
    }

    [Fact]
    public void Step_ThroughTheFirstDayAndNight_KeepsTheCampAliveAndFed()
    {
        GameSimulation simulation = new(WorldGenerator.Generate(3));
        GameWorld world = simulation.World;

        TestWorlds.Run(simulation, DayClock.DayLength);

        world.Clock.Day.ShouldBe(2);
        world.Survivors.Count.ShouldBe(CampStart.Population);
        world.Camp.Stash.Count(ItemIds.Food).ShouldBe(40 - (CampStart.Population * CampLife.FoodPerDay));
        world.Camp.Stash.Count(ItemIds.Water).ShouldBe(14 - (CampStart.Population * CampLife.WaterPerDay));
    }

    [Fact]
    public void Step_OnTheSecondNight_BringsAWaveThatTheDaylightEnds()
    {
        GameSimulation simulation = new(TestWorlds.Empty());
        GameWorld world = simulation.World;
        world.Clock.Pass(DayClock.DayLength, world.Changes);
        world.Clock.SetFraction(DayClock.Dusk - 0.001f);

        TestWorlds.Run(simulation, 150f);
        int atNight = world.Horde.Count;
        TestWorlds.Run(simulation, DayClock.DayLength * (1f - DayClock.Dusk));

        atNight.ShouldBeGreaterThan(0);
        world.Horde.Count.ShouldBe(0);
        world.Clock.Day.ShouldBe(3);
    }

    [Fact]
    public void Step_AtDawnWithoutFood_HurtsTheSurvivorsAndSaysSo()
    {
        GameSimulation simulation = new(TestWorlds.Empty());
        GameWorld world = simulation.World;
        Survivor survivor = TestWorlds.AddSurvivor(world, 0f, 8f);
        world.Clock.SetFraction(0.999f);

        TestWorlds.Run(simulation, 5f);

        survivor.Health.Total.ShouldBeLessThan(survivor.Health.TotalMaximum);
        world.Changes.Events.Select(gameEvent => gameEvent.Kind).ShouldContain(GameEventKind.FoodRanOut);
    }

    [Fact]
    public void Step_AtDawnWithOnlyPlayersInTheCamp_DoesNotCallTheCampHungry()
    {
        GameSimulation simulation = new(TestWorlds.Empty());
        GameWorld world = simulation.World;
        TestWorlds.AddSurvivor(world, 0f, 8f);
        world.Join(1, "Ann");
        world.Clock.SetFraction(0.999f);

        TestWorlds.Run(simulation, 5f);

        world.Changes.Events.Select(gameEvent => gameEvent.Kind).ShouldNotContain(GameEventKind.FoodRanOut);
    }

    [Fact]
    public void Step_WithAWaterCollector_FillsBottlesByItself()
    {
        GameSimulation simulation = new(TestWorlds.Empty());
        GameWorld world = simulation.World;
        world.Camp.PlaceFinished(BuildingKind.WaterCollector, GameWorld.MainOrigin.Offset(6, 0), 0);

        TestWorlds.Run(simulation, 125f);

        world.Camp.Stash.Count(ItemIds.Water).ShouldBe(1);
    }
}
