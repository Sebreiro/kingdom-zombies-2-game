using System.Collections.Generic;
using KingdomZombies.Core.Geometry;
using KingdomZombies.Core.Terrain;
using Shouldly;
using Xunit;

namespace KingdomZombies.Core.Tests.Terrain;

public sealed class PathFinderTests
{
    [Fact]
    public void Find_OpenGround_GoesStraight()
    {
        WorldMap map = new();

        IReadOnlyList<GridCell> path = PathFinder.Find(map, new GridCell(10, 10), new GridCell(14, 10), Walker.Survivor);

        path.Count.ShouldBe(4);
        path[^1].ShouldBe(new GridCell(14, 10));
    }

    [Fact]
    public void Find_WallInTheWay_GoesAround()
    {
        WorldMap map = new();
        for (int z = 5; z <= 15; z++)
        {
            map.Set(new GridCell(12, z), CellUse.Wall);
        }

        IReadOnlyList<GridCell> path = PathFinder.Find(map, new GridCell(10, 10), new GridCell(14, 10), Walker.Survivor);

        path.ShouldNotBeEmpty();
        path.ShouldAllBe(cell => map.UseAt(cell) == CellUse.Free);
        path.Count.ShouldBeGreaterThan(4);
    }

    [Fact]
    public void Find_GateInTheWall_LetsASurvivorThroughButNoZombie()
    {
        WorldMap map = new();
        for (int z = 0; z < WorldMap.Size; z++)
        {
            map.Set(new GridCell(12, z), z == 10 ? CellUse.Gate : CellUse.Wall);
        }

        PathFinder.Find(map, new GridCell(10, 10), new GridCell(14, 10), Walker.Survivor).Count.ShouldBe(4);
        PathFinder.Find(map, new GridCell(10, 10), new GridCell(14, 10), Walker.Zombie).ShouldBeEmpty();
    }

    [Fact]
    public void Find_DiagonalBetweenTwoWalls_IsNotTaken()
    {
        WorldMap map = new();
        map.Set(new GridCell(11, 10), CellUse.Wall);
        map.Set(new GridCell(10, 11), CellUse.Wall);

        IReadOnlyList<GridCell> path = PathFinder.Find(map, new GridCell(10, 10), new GridCell(11, 11), Walker.Survivor);

        path.Count.ShouldBeGreaterThan(1);
    }
}
