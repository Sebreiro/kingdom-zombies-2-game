using System.Linq;
using KingdomZombies.Core.Changes;
using KingdomZombies.Core.Daylight;
using Shouldly;
using Xunit;

namespace KingdomZombies.Core.Tests.Daylight;

public sealed class DayClockTests
{
    [Fact]
    public void Pass_ToTwoThirdsOfTheDay_StartsTheNight()
    {
        DayClock clock = new();
        ChangeLog changes = new();

        clock.Pass((DayClock.DayLength * DayClock.Dusk) + 1f, changes);

        clock.IsNight.ShouldBeTrue();
        clock.Day.ShouldBe(1);
        changes.Events.Single().Kind.ShouldBe(GameEventKind.NightStarted);
    }

    [Fact]
    public void Pass_OverTheEndOfTheNight_StartsTheNextDay()
    {
        DayClock clock = new();
        ChangeLog changes = new();
        clock.SetFraction(0.99f);

        clock.Pass(DayClock.DayLength * 0.02f, changes);

        clock.Day.ShouldBe(2);
        clock.IsNight.ShouldBeFalse();
        changes.Events.Single().ShouldBe(new GameEvent(GameEventKind.DayStarted, default, Value: 2));
    }

    [Fact]
    public void Hour_AtDawnAndAtDusk_IsFiveAndTwentyOne()
    {
        DayClock clock = new();

        clock.Hour.ShouldBe(5f, 0.01f);
        clock.SetFraction(DayClock.Dusk);

        clock.Hour.ShouldBe(21f, 0.01f);
    }
}
