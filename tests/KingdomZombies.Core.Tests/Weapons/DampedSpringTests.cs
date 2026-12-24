using System;
using KingdomZombies.Core.Weapons;
using Shouldly;
using Xunit;

namespace KingdomZombies.Core.Tests.Weapons;

public sealed class DampedSpringTests
{
    [Fact]
    public void Kick_ThenPass_GoesAsFarAsItWasKickedAndComesBack()
    {
        DampedSpring spring = new(24f, 0.6f);
        spring.Kick(0.05f);

        float furthest = 0f;
        for (int step = 0; step < 1000; step++)
        {
            spring.Pass(0.001f);
            furthest = Math.Max(furthest, spring.Reach);
        }

        furthest.ShouldBe(0.05f, 0.0005f);
        spring.Reach.ShouldBe(0f, 0.0005f);
    }

    [Fact]
    public void Pass_ManySmallSteps_EndsWhereOneStepEnds()
    {
        DampedSpring smooth = new(24f, 0.6f);
        DampedSpring rough = new(24f, 0.6f);
        smooth.Kick(1f);
        rough.Kick(1f);

        for (int step = 0; step < 50; step++)
        {
            smooth.Pass(0.001f);
        }

        rough.Pass(0.05f);

        smooth.Reach.ShouldBe(rough.Reach, 0.001f);
    }

    [Fact]
    public void Stop_WhileMoving_IsAtRest()
    {
        DampedSpring spring = new(24f, 0.6f);
        spring.Kick(1f);
        spring.Pass(0.01f);

        spring.Stop();
        spring.Pass(0.01f);

        spring.Reach.ShouldBe(0f);
    }
}
