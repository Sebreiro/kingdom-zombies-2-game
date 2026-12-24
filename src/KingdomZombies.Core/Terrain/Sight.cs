using System;
using KingdomZombies.Core.Geometry;

namespace KingdomZombies.Core.Terrain;

/// <summary>Straight lines over the map: whether one can be walked, and whether one can be shot along.</summary>
public static class Sight
{
    private const float Stride = 0.5f;

    /// <summary>Tells whether the walker can go from one point straight to the other.</summary>
    public static bool CanWalk(WorldMap map, MapPoint from, MapPoint to, Walker walker)
    {
        return Along(from, to, cell => map.IsOpenTo(cell, walker));
    }

    /// <summary>
    /// Tells whether a shot from one point reaches the other. Rock, ruins and buildings stop it. A wall does not:
    /// a defender shoots through its gaps.
    /// </summary>
    public static bool CanShoot(WorldMap map, MapPoint from, MapPoint to)
    {
        var first = GridCell.At(from);
        var last = GridCell.At(to);
        return Along(from, to, cell => cell == first || cell == last
            || map.UseAt(cell) is not (CellUse.Rock or CellUse.Ruin or CellUse.Building));
    }

    private static bool Along(MapPoint from, MapPoint to, Func<GridCell, bool> isOpen)
    {
        float distance = from.DistanceTo(to);
        int steps = Math.Max(1, (int)MathF.Ceiling(distance / Stride));
        var previous = GridCell.At(from);
        for (int index = 1; index <= steps; index++)
        {
            var cell = GridCell.At(from + ((to - from) * (index / (float)steps)));
            if (cell != previous && !isOpen(cell))
            {
                return false;
            }

            previous = cell;
        }

        return true;
    }
}
