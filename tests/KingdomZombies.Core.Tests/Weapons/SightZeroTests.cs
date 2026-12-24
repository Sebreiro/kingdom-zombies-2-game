using KingdomZombies.Core.Items;
using KingdomZombies.Core.Weapons;
using Shouldly;
using Xunit;

namespace KingdomZombies.Core.Tests.Weapons;

public sealed class SightZeroTests
{
    [Fact]
    public void DefaultOf_APistolAndARifle_IsShortForThePistol()
    {
        SightZero.DefaultOf(WeaponKind.Pistol).ShouldBe(25f);
        SightZero.DefaultOf(WeaponKind.Rifle).ShouldBe(100f);
    }

    [Theory]
    [InlineData(100f, true, 200f)]
    [InlineData(100f, false, 50f)]
    [InlineData(300f, true, 300f)]
    [InlineData(50f, false, 50f)]
    public void Turn_ARifleSight_GoesOneSettingAndStopsAtTheEnds(float from, bool isUp, float expected)
    {
        SightZero.Turn(WeaponKind.Rifle, from, isUp).ShouldBe(expected);
    }

    [Fact]
    public void Turn_FromADistanceTheSightDoesNotHave_GoesToTheNearestSettingThatWay()
    {
        SightZero.Turn(WeaponKind.Pistol, 100f, isUp: false).ShouldBe(50f);
        SightZero.Turn(WeaponKind.Marksman, 25f, isUp: true).ShouldBe(100f);
    }
}
