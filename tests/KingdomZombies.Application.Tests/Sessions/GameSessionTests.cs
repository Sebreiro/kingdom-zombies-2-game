using KingdomZombies.Application.Sessions;
using KingdomZombies.Core.Simulation;
using KingdomZombies.Core.Zombies;
using Shouldly;
using Xunit;

namespace KingdomZombies.Application.Tests.Sessions;

public sealed class GameSessionTests
{
    [Fact]
    public void Step_NewSession_AdvancesTickToOne()
    {
        GameSession session = new();

        session.Step();

        session.Tick.ShouldBe(1);
    }

    [Fact]
    public void ZombieActivity_NewSession_IsIdleWithNoHits()
    {
        GameSession session = new();

        session.ZombieActivity.ShouldBe(ZombieActivity.Idle);
        session.ZombieHits.ShouldBe(0);
    }

    [Fact]
    public void Step_PastTheStandingTimeOfTheZombie_ReportsItWalkingCloser()
    {
        GameSession session = new();
        float distanceAtStart = session.ZombieDistanceToBarricade;

        for (int tick = 0; tick < 3 * SimulationTick.PerSecond; tick++)
        {
            session.Step();
        }

        session.ZombieActivity.ShouldBe(ZombieActivity.Walking);
        session.ZombieDistanceToBarricade.ShouldBeLessThan(distanceAtStart);
    }
}
