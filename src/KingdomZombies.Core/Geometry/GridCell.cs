using System;

namespace KingdomZombies.Core.Geometry;

/// <summary>One square of the map grid. Buildings stand on cells, and paths run from cell to cell.</summary>
public readonly record struct GridCell(int X, int Z)
{
    /// <summary>The side of a cell in metres.</summary>
    public const float Size = 2f;

    /// <summary>The middle of the cell on the map.</summary>
    public MapPoint Center => new((X + 0.5f) * Size, (Z + 0.5f) * Size);

    /// <summary>Returns the cell a point of the map lies in.</summary>
    public static GridCell At(MapPoint point)
    {
        return new GridCell((int)MathF.Floor(point.X / Size), (int)MathF.Floor(point.Z / Size));
    }

    public GridCell Offset(int x, int z)
    {
        return new GridCell(X + x, Z + z);
    }

    /// <summary>Returns the number of steps between two cells when a diagonal step counts as one.</summary>
    public int StepsTo(GridCell other)
    {
        return Math.Max(Math.Abs(X - other.X), Math.Abs(Z - other.Z));
    }
}
