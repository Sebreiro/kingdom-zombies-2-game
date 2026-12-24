using System;
using System.Numerics;
using KingdomZombies.Core.Ballistics;
using KingdomZombies.Core.Items;
using KingdomZombies.Core.Items.Catalog;
using Shouldly;
using Xunit;

namespace KingdomZombies.Core.Tests.Ballistics;

public sealed class BulletFlightTests
{
    private const float SightHeight = 0.06f;

    private static readonly AmmoSpec _rifleRound = GameItems.Catalog["556x45_fmj"].Ammo!;
    private static readonly AmmoSpec _pistolRound = GameItems.Catalog["9x19_fmj"].Ammo!;

    [Fact]
    public void Step_WithoutDrag_FallsAsAnyFreeBodyDoes()
    {
        BulletState fired = new(Vector3.Zero, new Vector3(800f, 0f, 0f));

        BulletState later = BulletFlight.Step(fired, drag: 0f, seconds: 0.5f);

        later.Position.X.ShouldBe(400f, 0.01f);
        later.Position.Y.ShouldBe(-0.5f * BulletFlight.Gravity * 0.25f, 0.02f);
        later.Velocity.Y.ShouldBe(-BulletFlight.Gravity * 0.5f, 0.01f);
    }

    [Fact]
    public void Step_ThroughTheAir_SlowsAsSpeedAfterSays()
    {
        float drag = BulletFlight.DragOf(_rifleRound);
        BulletState bullet = new(Vector3.Zero, new Vector3(0f, 0f, _rifleRound.Velocity));

        while (bullet.Position.Z < 300f)
        {
            bullet = BulletFlight.Step(bullet, drag, 1f / 60f);
        }

        float expected = BulletFlight.SpeedAfter(_rifleRound.Velocity, drag, bullet.Position.Z);
        bullet.Velocity.Length().ShouldBe(expected, expected * 0.01f);
    }

    [Fact]
    public void SpeedAfter_ThreeHundredMetres_KeepsWhatARealRifleRoundKeeps()
    {
        float speed = BulletFlight.SpeedAfter(_rifleRound.Velocity, BulletFlight.DragOf(_rifleRound), 300f);

        speed.ShouldBeInRange(600f, 720f);
    }

    [Fact]
    public void SpeedAfter_APistolRound_LosesItsSpeedSoonerThanARifleRound()
    {
        float pistolShare = BulletFlight.SpeedAfter(1f, BulletFlight.DragOf(_pistolRound), 100f);
        float rifleShare = BulletFlight.SpeedAfter(1f, BulletFlight.DragOf(_rifleRound), 100f);

        pistolShare.ShouldBeLessThan(rifleShare);
    }

    [Fact]
    public void MuzzleSpeed_FromALongerBarrel_IsHigher()
    {
        BulletFlight.MuzzleSpeed(_rifleRound, 5f).ShouldBe(_rifleRound.Velocity * 1.05f, 0.01f);
        BulletFlight.MuzzleSpeed(_rifleRound, -10f).ShouldBe(_rifleRound.Velocity * 0.9f, 0.01f);
    }

    [Fact]
    public void SecondsTo_ADistance_IsLongerThanAtTheMuzzleSpeedAllTheWay()
    {
        float seconds = BulletFlight.SecondsTo(_rifleRound.Velocity, BulletFlight.DragOf(_rifleRound), 300f);

        seconds.ShouldBeInRange(300f / _rifleRound.Velocity, 0.45f);
    }

    [Fact]
    public void DropAt_AHundredMetres_IsAFewCentimetresForARifleAndFarMoreForAPistol()
    {
        float rifle = BulletFlight.DropAt(_rifleRound.Velocity, BulletFlight.DragOf(_rifleRound), 100f);
        float pistol = BulletFlight.DropAt(_pistolRound.Velocity, BulletFlight.DragOf(_pistolRound), 100f);

        rifle.ShouldBeInRange(0.05f, 0.08f);
        pistol.ShouldBeInRange(0.35f, 0.6f);
    }

    [Theory]
    [InlineData(50f)]
    [InlineData(100f)]
    [InlineData(300f)]
    public void ZeroAngle_FiredAtThatAngle_MeetsTheSightLineAtTheZero(float zero)
    {
        float drag = BulletFlight.DragOf(_rifleRound);
        float angle = BulletFlight.ZeroAngle(_rifleRound.Velocity, drag, zero, SightHeight);
        BulletState bullet = new(
            new Vector3(0f, -SightHeight, 0f), new Vector3(0f, MathF.Sin(angle), MathF.Cos(angle)) * _rifleRound.Velocity);
        BulletState before = bullet;

        while (bullet.Position.Z < zero)
        {
            before = bullet;
            bullet = BulletFlight.Step(bullet, drag, 1f / 240f);
        }

        float share = (zero - before.Position.Z) / (bullet.Position.Z - before.Position.Z);
        float height = before.Position.Y + ((bullet.Position.Y - before.Position.Y) * share);
        height.ShouldBe(0f, 0.01f);
    }

    [Fact]
    public void ZeroAngle_ForAFartherZero_PointsTheBarrelHigher()
    {
        float drag = BulletFlight.DragOf(_rifleRound);

        float near = BulletFlight.ZeroAngle(_rifleRound.Velocity, drag, 100f, SightHeight);
        float far = BulletFlight.ZeroAngle(_rifleRound.Velocity, drag, 300f, SightHeight);

        far.ShouldBeGreaterThan(near);
        near.ShouldBeGreaterThan(0f);
    }
}
