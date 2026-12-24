using KingdomZombies.Core.Health;
using Shouldly;
using Xunit;

namespace KingdomZombies.Core.Tests.Health;

public sealed class BodyHealthTests
{
    [Fact]
    public void Damage_HeadLosesAllHealth_Dies()
    {
        BodyHealth health = new();

        health.Damage(BodyPart.Head, 1000f);

        health.IsAlive.ShouldBeFalse();
    }

    [Fact]
    public void Damage_ArmLosesAllHealth_SpreadsTheRestAndLives()
    {
        BodyHealth health = new();
        float thorax = health.Current(BodyPart.Thorax);

        health.Damage(BodyPart.LeftArm, health.Current(BodyPart.LeftArm) + 60f);

        health.IsAlive.ShouldBeTrue();
        health.IsLost(BodyPart.LeftArm).ShouldBeTrue();
        health.Current(BodyPart.Thorax).ShouldBe(thorax - 7f, 0.01f);
    }

    [Fact]
    public void Pass_HeavyBleeding_DrainsThePart()
    {
        BodyHealth health = new();
        float before = health.Current(BodyPart.Stomach);
        health.Bleed(BodyPart.Stomach, BleedLevel.Heavy);

        health.Pass(10f);

        health.Current(BodyPart.Stomach).ShouldBe(before - 16f, 0.01f);
    }

    [Fact]
    public void Bleed_LightAfterHeavy_StaysHeavy()
    {
        BodyHealth health = new();
        health.Bleed(BodyPart.LeftLeg, BleedLevel.Heavy);

        health.Bleed(BodyPart.LeftLeg, BleedLevel.Light);

        health.Bleeding(BodyPart.LeftLeg).ShouldBe(BleedLevel.Heavy);
    }

    [Fact]
    public void Heal_LostPart_HealsNothing()
    {
        BodyHealth health = new();
        health.Damage(BodyPart.RightLeg, health.Current(BodyPart.RightLeg));

        float healed = health.Heal(BodyPart.RightLeg, 20f);

        healed.ShouldBe(0f);
    }

    [Fact]
    public void Restore_LostPart_ComesBackWithLowerMaximum()
    {
        BodyHealth health = new();
        float maximum = health.Maximum(BodyPart.RightLeg);
        health.Damage(BodyPart.RightLeg, maximum);

        health.Restore(BodyPart.RightLeg, 0.5f);

        health.Current(BodyPart.RightLeg).ShouldBe(1f);
        health.Maximum(BodyPart.RightLeg).ShouldBe(maximum / 2f);
    }

    [Fact]
    public void LegFactor_FracturedLeg_SlowsWalking()
    {
        BodyHealth health = new();

        health.Fracture(BodyPart.LeftLeg);

        health.LegFactor.ShouldBeLessThan(1f);
        health.IsInPain.ShouldBeTrue();
    }

    [Fact]
    public void RelievePain_WithAFracture_EndsThePainForAWhile()
    {
        BodyHealth health = new();
        health.Fracture(BodyPart.LeftArm);

        health.RelievePain(30f);

        health.IsInPain.ShouldBeFalse();
        health.Pass(31f);
        health.IsInPain.ShouldBeTrue();
    }
}
