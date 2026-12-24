using System;
using System.Collections.Generic;
using KingdomZombies.Core.Geometry;

namespace KingdomZombies.Core.Terrain;

/// <summary>Finds the shortest way for one walker from cell to cell, around everything that blocks it.</summary>
public static class PathFinder
{
    private const float Straight = 1f;
    private const float Diagonal = 1.4142f;

    private static readonly (int X, int Z)[] _steps =
        [(1, 0), (-1, 0), (0, 1), (0, -1), (1, 1), (1, -1), (-1, 1), (-1, -1)];

    /// <summary>
    /// Returns the cells to walk through, ending at the goal and not including the start, or an empty list when
    /// there is no way or it is longer than the search allows.
    /// </summary>
    public static IReadOnlyList<GridCell> Find(WorldMap map, GridCell start, GridCell goal, Walker walker, int searchLimit = 12000)
    {
        if (start == goal || !map.IsOpenTo(goal, walker))
        {
            return [];
        }

        Dictionary<GridCell, GridCell> cameFrom = [];
        Dictionary<GridCell, float> cost = new() { [start] = 0f };
        PriorityQueue<GridCell, float> open = new();
        open.Enqueue(start, 0f);
        while (open.TryDequeue(out GridCell current, out _) && cameFrom.Count < searchLimit)
        {
            if (current == goal)
            {
                return Trace(cameFrom, start, goal);
            }

            foreach ((int X, int Z) step in _steps)
            {
                GridCell next = current.Offset(step.X, step.Z);
                if (!CanStep(map, current, step, walker))
                {
                    continue;
                }

                float nextCost = cost[current] + (step.X != 0 && step.Z != 0 ? Diagonal : Straight);
                if (!cost.TryGetValue(next, out float known) || nextCost < known)
                {
                    cost[next] = nextCost;
                    cameFrom[next] = current;
                    open.Enqueue(next, nextCost + Estimate(next, goal));
                }
            }
        }

        return [];
    }

    /// <summary>Tells whether a walker can take one step. A diagonal step needs both cells beside it open too.</summary>
    public static bool CanStep(WorldMap map, GridCell from, (int X, int Z) step, Walker walker)
    {
        if (!map.IsOpenTo(from.Offset(step.X, step.Z), walker))
        {
            return false;
        }

        return step.X == 0 || step.Z == 0
            || (map.IsOpenTo(from.Offset(step.X, 0), walker) && map.IsOpenTo(from.Offset(0, step.Z), walker));
    }

    private static float Estimate(GridCell from, GridCell to)
    {
        int x = Math.Abs(from.X - to.X);
        int z = Math.Abs(from.Z - to.Z);
        return (Math.Max(x, z) * Straight) + (Math.Min(x, z) * (Diagonal - Straight));
    }

    private static List<GridCell> Trace(Dictionary<GridCell, GridCell> cameFrom, GridCell start, GridCell goal)
    {
        List<GridCell> path = [];
        for (GridCell cell = goal; cell != start; cell = cameFrom[cell])
        {
            path.Add(cell);
        }

        path.Reverse();
        return path;
    }
}
