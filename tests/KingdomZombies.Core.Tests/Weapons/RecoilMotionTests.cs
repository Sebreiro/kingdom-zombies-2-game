using System;
using KingdomZombies.Core.Randomness;
using KingdomZombies.Core.Weapons;
using Shouldly;
using Xunit;

namespace KingdomZombies.Core.Tests.Weapons;

public sealed class RecoilMotionTests
{
    private const float Frame = 1f / 60f;
    private static readonly RecoilKick _kick = new(Climb: 0.02f, Aside: 0.01f, Lean: 0.5f, Push: 0.03f, Flip: 0.03f, Roll: 0.02f);

    [Fact]
    public void Pass_AfterOneShot_ClimbsAndThenSettlesPartOfTheWay()
    {
        RecoilMotion motion = new(new SeededRandom(1));
        motion.Shoot(_kick);

        float top = Run(motion, 0.12f);
        float rest = top + Run(motion, 2f);

        top.ShouldBe(_kick.Climb, 0.003f);
        rest.ShouldBeGreaterThan(0f);
        rest.ShouldBeLessThan(top * 0.6f);
    }

    [Theory]
    [InlineData(1f / 30f)]
    [InlineData(1f / 240f)]
    public void Pass_AtAnotherFrameRate_EndsAtTheSamePlace(float frame)
    {
        RecoilMotion usual = new(new SeededRandom(1));
        RecoilMotion other = new(new SeededRandom(1));
        usual.Shoot(_kick);
        other.Shoot(_kick);

        Run(other, 3f, frame).ShouldBe(Run(usual, 3f), 0.0005f);
    }

    [Fact]
    public void Shoot_LongBurst_TheHandsHoldTheLaterShotsBetter()
    {
        RecoilMotion motion = new(new SeededRandom(1));

        float early = Burst(motion, 3);
        Burst(motion, 7);
        float late = Burst(motion, 3);

        early.ShouldBeGreaterThan(0f);
        late.ShouldBeGreaterThan(0f);
        late.ShouldBeLessThan(early * 0.75f);
    }

    [Fact]
    public void Shoot_AfterAPause_KicksAsTheFirstShotDid()
    {
        RecoilMotion motion = new(new SeededRandom(1));
        Burst(motion, 12);
        Run(motion, 1f);

        motion.Streak.ShouldBe(0);
        motion.Shoot(_kick);
        motion.Streak.ShouldBe(1);
    }

    [Fact]
    public void Shoot_WeaponThatLeans_DriftsToItsSide()
    {
        RecoilMotion motion = new(new SeededRandom(5));
        float right = 0f;
        for (int shot = 0; shot < 200; shot++)
        {
            motion.Shoot(_kick);
            right += motion.Pass(0.1f).Right;
        }

        right.ShouldBeGreaterThan(200 * _kick.Aside * 0.2f);
    }

    [Fact]
    public void Pull_AgainstTheClimb_IsNotTakenBackASecondTime()
    {
        RecoilMotion motion = new(new SeededRandom(1));
        motion.Shoot(_kick);
        float top = Run(motion, 0.1f);

        // The player brings the sights down to where they were: the view must then stay there.
        motion.Pull(-top, 0f);
        float after = Run(motion, 2f);

        after.ShouldBe(0f, 0.001f);
    }

    [Fact]
    public void Pass_AfterAShot_TheWeaponMovesInTheHandsAndReturns()
    {
        RecoilMotion motion = new(new SeededRandom(1));
        motion.Shoot(_kick);

        float back = 0f;
        float flip = 0f;
        for (float time = 0f; time < 1f; time += Frame)
        {
            motion.Pass(Frame);
            back = Math.Max(back, motion.Push);
            flip = Math.Max(flip, motion.Flip);
        }

        back.ShouldBe(_kick.Push, _kick.Push * 0.15f);
        flip.ShouldBe(_kick.Flip, _kick.Flip * 0.15f);
        motion.Push.ShouldBe(0f, 0.0005f);
        motion.Flip.ShouldBe(0f, 0.0005f);
    }

    [Fact]
    public void Calm_AfterAShot_EverythingIsAtRest()
    {
        RecoilMotion motion = new(new SeededRandom(1));
        motion.Shoot(_kick);
        motion.Pass(Frame);

        motion.Calm();

        motion.Pass(Frame).Up.ShouldBe(0f);
        motion.Push.ShouldBe(0f);
        motion.Streak.ShouldBe(0);
    }

    // Lets time pass and returns how far the view went up in it.
    private static float Run(RecoilMotion motion, float seconds, float frame = Frame)
    {
        float up = 0f;
        int frames = (int)MathF.Round(seconds / frame);
        for (int index = 0; index < frames; index++)
        {
            up += motion.Pass(frame).Up;
        }

        return up;
    }

    // Fires shots at 600 a minute and returns how far the view went up.
    private static float Burst(RecoilMotion motion, int shots)
    {
        float up = 0f;
        for (int shot = 0; shot < shots; shot++)
        {
            motion.Shoot(_kick);
            up += Run(motion, 0.1f);
        }

        return up;
    }
}
