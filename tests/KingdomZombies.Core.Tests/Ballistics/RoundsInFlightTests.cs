using KingdomZombies.Core.Ballistics;
using KingdomZombies.Core.Items;
using Shouldly;
using Xunit;

namespace KingdomZombies.Core.Tests.Ballistics;

public sealed class RoundsInFlightTests
{
    private static readonly AmmoSpec _round = TestItems.Catalog[TestItems.Round].Ammo!;

    [Fact]
    public void Take_ARoundThatWasFired_GivesItOnce()
    {
        RoundsInFlight flights = new();
        flights.Add(shot: 4, _round, muzzleSpeed: 790f, now: 10f);

        FiredRound? first = flights.Take(4, now: 10.2f);
        FiredRound? second = flights.Take(4, now: 10.3f);

        first.ShouldNotBeNull();
        first.Value.Ammo.ShouldBe(_round);
        first.Value.MuzzleSpeed.ShouldBe(790f);
        second.ShouldBeNull();
    }

    [Fact]
    public void Take_AShotNobodyFired_GivesNothing()
    {
        RoundsInFlight flights = new();
        flights.Add(shot: 1, _round, muzzleSpeed: 790f, now: 0f);

        flights.Take(2, now: 0.1f).ShouldBeNull();
    }

    [Fact]
    public void Take_AfterTheLongestFlight_GivesNothing()
    {
        RoundsInFlight flights = new();
        flights.Add(shot: 1, _round, muzzleSpeed: 790f, now: 5f);

        flights.Take(1, now: 5f + RoundsInFlight.LongestSeconds + 0.1f).ShouldBeNull();
    }

    [Fact]
    public void Add_ManyRoundsThatNeverLand_KeepsOnlyTheOnesStillFlying()
    {
        RoundsInFlight flights = new();
        for (int shot = 1; shot <= 500; shot++)
        {
            flights.Add(shot, _round, muzzleSpeed: 790f, now: shot * 0.1f);
        }

        flights.Count.ShouldBeLessThanOrEqualTo((int)(RoundsInFlight.LongestSeconds / 0.1f) + 1);
        flights.Take(500, now: 50f).ShouldNotBeNull();
    }
}
