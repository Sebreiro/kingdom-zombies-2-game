using KingdomZombies.Core.Geometry;
using Shouldly;
using Xunit;

namespace KingdomZombies.Core.Tests.Geometry;

public sealed class GridCellTests
{
    [Fact]
    public void At_PointInsideACell_ReturnsThatCell()
    {
        var cell = GridCell.At(new MapPoint(5.9f, 0.1f));

        cell.ShouldBe(new GridCell(2, 0));
    }

    [Fact]
    public void Center_OfACell_IsItsMiddleInMetres()
    {
        MapPoint center = new GridCell(2, 3).Center;

        center.ShouldBe(new MapPoint(5f, 7f));
    }

    [Fact]
    public void StepsTo_DiagonalNeighbour_IsOne()
    {
        new GridCell(4, 4).StepsTo(new GridCell(5, 3)).ShouldBe(1);
    }
}
