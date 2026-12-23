using KingdomZombies.Core.Simulation;
using KingdomZombies.Core.Zombies;
using Shouldly;
using Xunit;

namespace KingdomZombies.Core.Tests.Zombies;

public sealed class ZombieTests
{
    private const int StandingTicks = 2 * SimulationTick.PerSecond;
    private const float Tolerance = 0.001f;

    [Fact]
    public void Activity_NewZombie_IsIdle()
    {
        Zombie zombie = new(6.0f);

        zombie.Activity.ShouldBe(ZombieActivity.Idle);
    }

    [Fact]
    public void Step_BeforeTwoSeconds_StandsIdleInPlace()
    {
        Zombie zombie = new(6.0f);

        Step(zombie, StandingTicks - 1);

        zombie.Activity.ShouldBe(ZombieActivity.Idle);
        zombie.DistanceToBarricade.ShouldBe(6.0f);
    }

    [Fact]
    public void Step_AfterTwoSeconds_StartsWalking()
    {
        Zombie zombie = new(6.0f);

        Step(zombie, StandingTicks);

        zombie.Activity.ShouldBe(ZombieActivity.Walking);
    }

    [Fact]
    public void Step_WalkingForOneSecond_ComesThreeQuartersOfAMetreCloser()
    {
        Zombie zombie = new(6.0f);
        Step(zombie, StandingTicks);

        Step(zombie, SimulationTick.PerSecond);

        zombie.DistanceToBarricade.ShouldBe(5.25f, Tolerance);
    }

    [Fact]
    public void Step_ArrivesAtTheBarricade_AttacksFromItsReach()
    {
        Zombie zombie = new(2.0f);

        StepUntilAttacking(zombie);

        zombie.DistanceToBarricade.ShouldBe(Zombie.Reach);
        zombie.Hits.ShouldBe(0);
    }

    [Fact]
    public void Step_Attacking_LandsTheHitInTheMiddleOfEachStrike()
    {
        Zombie zombie = new(2.0f);
        StepUntilAttacking(zombie);

        Step(zombie, (SimulationTick.PerSecond / 2) - 1);
        int hitsBeforeTheMiddle = zombie.Hits;
        Step(zombie, 1);
        int hitsInTheMiddle = zombie.Hits;
        Step(zombie, SimulationTick.PerSecond);

        hitsBeforeTheMiddle.ShouldBe(0);
        hitsInTheMiddle.ShouldBe(1);
        zombie.Hits.ShouldBe(2);
    }

    [Fact]
    public void Step_StartsCloserThanItsReach_AttacksWithoutMovingAway()
    {
        Zombie zombie = new(1.0f);

        Step(zombie, StandingTicks + 1);

        zombie.Activity.ShouldBe(ZombieActivity.Attacking);
        zombie.DistanceToBarricade.ShouldBe(1.0f);
    }

    private static void Step(Zombie zombie, int ticks)
    {
        for (int tick = 0; tick < ticks; tick++)
        {
            zombie.Step();
        }
    }

    private static void StepUntilAttacking(Zombie zombie)
    {
        const int Limit = 100 * SimulationTick.PerSecond;
        for (int tick = 0; tick < Limit && zombie.Activity != ZombieActivity.Attacking; tick++)
        {
            zombie.Step();
        }

        zombie.Activity.ShouldBe(ZombieActivity.Attacking);
    }
}
