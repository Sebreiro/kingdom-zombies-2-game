using System.Linq;
using KingdomZombies.Core.Changes;
using KingdomZombies.Core.Daylight;
using KingdomZombies.Core.Horde;
using KingdomZombies.Core.Simulation;
using Shouldly;
using Xunit;

namespace KingdomZombies.Core.Tests.Horde;

public sealed class WaveDirectorTests
{
    [Theory]
    [InlineData(1, 1, 0)]
    [InlineData(2, 1, 8)]
    [InlineData(3, 1, 14)]
    [InlineData(2, 3, 13)]
    public void SizeOf_DayAndPlayers_GrowsWithBoth(int day, int players, int expected)
    {
        WaveDirector.SizeOf(day, players).ShouldBe(expected);
    }

    [Fact]
    public void Step_OnTheFirstNight_SendsNoZombie()
    {
        GameWorld world = TestWorlds.Empty();
        WaveDirector director = new();
        world.Clock.SetFraction(DayClock.Dusk + 0.01f);

        for (int tick = 0; tick < 2000; tick++)
        {
            director.Step(world, GameSimulation.TickSeconds);
        }

        world.Horde.Count.ShouldBe(0);
    }

    [Fact]
    public void Step_OnTheSecondNight_SendsTheWholeWaveInTheFirstHalfOfTheNight()
    {
        GameWorld world = TestWorlds.Empty();
        WaveDirector director = new();
        world.Clock.Pass(DayClock.DayLength, world.Changes);
        world.Clock.SetFraction(DayClock.Dusk + 0.01f);
        world.Changes.Clear();

        for (int tick = 0; tick < 4200; tick++)
        {
            director.Step(world, GameSimulation.TickSeconds);
        }

        world.Horde.Count.ShouldBe(8);
        world.Horde.All.ShouldAllBe(zombie => zombie.IsWaveBorn);
        director.Waiting.ShouldBe(0);
        world.Changes.Events.Single().ShouldBe(new GameEvent(GameEventKind.WaveStarted, world.Camp.Main.Center, Value: 8));
    }
}
