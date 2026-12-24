using KingdomZombies.Core.Forest;
using KingdomZombies.Core.Geometry;
using KingdomZombies.Core.Simulation;
using Shouldly;
using Xunit;

namespace KingdomZombies.Core.Tests.Forest;

public sealed class TrunksTests
{
    private static readonly GridCell _cell = GameWorld.MainOrigin.Offset(12, 12);

    [Fact]
    public void HasReached_WalkerInATreeCellWhoseTrunkStandsInTheMiddle_IsTrue()
    {
        GameWorld world = TestWorlds.Empty();
        world.Woods.Plant(_cell, _cell.Center, 0, 1f);

        Trunks.HasReached(world.Map, _cell.Center + new MapPoint(0f, -0.8f), _cell, 0.5f).ShouldBeTrue();
    }

    [Fact]
    public void HasReached_WalkerInAnOpenCellAwayFromItsMiddle_IsFalse()
    {
        GameWorld world = TestWorlds.Empty();

        Trunks.HasReached(world.Map, _cell.Center + new MapPoint(0f, -0.8f), _cell, 0.5f).ShouldBeFalse();
    }

    [Fact]
    public void HasReached_WalkerNearTheMiddleOfAnOpenCell_IsTrue()
    {
        GameWorld world = TestWorlds.Empty();

        Trunks.HasReached(world.Map, _cell.Center + new MapPoint(0.2f, -0.2f), _cell, 0.5f).ShouldBeTrue();
    }

    [Fact]
    public void HasReached_WalkerInTheCellBesideATree_IsFalse()
    {
        GameWorld world = TestWorlds.Empty();
        world.Woods.Plant(_cell, _cell.Center, 0, 1f);

        Trunks.HasReached(world.Map, _cell.Center + new MapPoint(0f, -1.3f), _cell, 0.5f).ShouldBeFalse();
    }
}
