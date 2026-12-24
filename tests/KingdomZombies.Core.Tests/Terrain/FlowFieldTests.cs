using KingdomZombies.Core.Geometry;
using KingdomZombies.Core.Terrain;
using Shouldly;
using Xunit;

namespace KingdomZombies.Core.Tests.Terrain;

public sealed class FlowFieldTests
{
    private static readonly GridCell _goal = new(50, 50);

    [Fact]
    public void NextFrom_OpenGround_StepsTowardTheGoal()
    {
        var field = FlowField.Build(new WorldMap(), [_goal], _ => 10f);

        field.NextFrom(new GridCell(40, 50)).ShouldBe(new GridCell(41, 50));
        field.NextFrom(new GridCell(40, 40)).ShouldBe(new GridCell(41, 41));
    }

    [Fact]
    public void NextFrom_GoalRingedByWalls_LeadsThroughAWall()
    {
        WorldMap map = Ringed(gapAt: null);

        var field = FlowField.Build(map, [_goal], _ => 10f);

        field.NextFrom(new GridCell(46, 50)).ShouldBe(new GridCell(47, 50));
        map.UseAt(new GridCell(47, 50)).ShouldBe(CellUse.Wall);
    }

    [Fact]
    public void NextFrom_RingWithAGap_WalksToTheGapWhenWallsAreDear()
    {
        WorldMap map = Ringed(gapAt: new GridCell(50, 47));

        var field = FlowField.Build(map, [_goal], _ => 100f);

        field.NextFrom(new GridCell(46, 50)).ShouldNotBe(new GridCell(47, 50));
    }

    [Fact]
    public void NextFrom_BehindRockAllAround_HasNoWay()
    {
        WorldMap map = new();
        for (int x = 9; x <= 11; x++)
        {
            for (int z = 9; z <= 11; z++)
            {
                if (x != 10 || z != 10)
                {
                    map.Set(new GridCell(x, z), CellUse.Rock);
                }
            }
        }

        var field = FlowField.Build(map, [_goal], _ => 10f);

        field.NextFrom(new GridCell(10, 10)).ShouldBeNull();
    }

    private static WorldMap Ringed(GridCell? gapAt)
    {
        WorldMap map = new();
        for (int x = 47; x <= 53; x++)
        {
            for (int z = 47; z <= 53; z++)
            {
                GridCell cell = new(x, z);
                bool isEdge = x is 47 or 53 || z is 47 or 53;
                if (isEdge && cell != gapAt)
                {
                    map.Set(cell, CellUse.Wall);
                }
            }
        }

        return map;
    }
}
