using System;
using KingdomZombies.Core.Geometry;
using Shouldly;
using Xunit;

namespace KingdomZombies.Core.Tests.Geometry;

public sealed class MapPointTests
{
    [Fact]
    public void MovedToward_StepShorterThanDistance_AdvancesByStep()
    {
        MapPoint start = new(0f, 0f);

        MapPoint moved = start.MovedToward(new MapPoint(10f, 0f), 4f);

        moved.ShouldBe(new MapPoint(4f, 0f));
    }

    [Fact]
    public void MovedToward_StepLongerThanDistance_StopsAtTarget()
    {
        MapPoint target = new(1f, 1f);

        MapPoint moved = new MapPoint(0f, 0f).MovedToward(target, 5f);

        moved.ShouldBe(target);
    }

    [Fact]
    public void FromAngle_QuarterTurn_PointsAlongX()
    {
        var direction = MapPoint.FromAngle(MathF.PI / 2f);

        direction.X.ShouldBe(1f, 0.0001f);
        direction.Z.ShouldBe(0f, 0.0001f);
        direction.Angle.ShouldBe(MathF.PI / 2f, 0.0001f);
    }
}
