using System;
using System.Collections.Generic;
using KingdomZombies.Core.Geometry;

namespace KingdomZombies.Core.Terrain;

/// <summary>
/// The way to one goal from every cell of the map at once, for a horde. Walking is cheap, and a wall or a building
/// can be passed at a price: the dearer it is to break, the further a zombie will walk around it. A zombie on any
/// cell just asks for the next one.
/// </summary>
public sealed class FlowField
{
    private const float Straight = 1f;
    private const float Diagonal = 1.4142f;

    private static readonly (int X, int Z)[] _steps =
        [(1, 0), (-1, 0), (0, 1), (0, -1), (1, 1), (1, -1), (-1, 1), (-1, -1)];

    private readonly int[] _next;

    private FlowField(int[] next, int mapVersion)
    {
        _next = next;
        MapVersion = mapVersion;
    }

    /// <summary>The version of the map this field was worked out for.</summary>
    public int MapVersion { get; }

    /// <summary>
    /// Works out the field. The price of breaking through a cell comes from the caller, who knows how strong the
    /// thing on it is.
    /// </summary>
    public static FlowField Build(WorldMap map, IEnumerable<GridCell> goals, Func<GridCell, float> breakPrice)
    {
        int count = WorldMap.Size * WorldMap.Size;
        float[] cost = new float[count];
        int[] next = new int[count];
        Array.Fill(cost, float.PositiveInfinity);
        Array.Fill(next, -1);
        PriorityQueue<int, float> open = new();
        foreach (GridCell goal in goals)
        {
            if (WorldMap.Contains(goal))
            {
                cost[WorldMap.IndexOf(goal)] = 0f;
                open.Enqueue(WorldMap.IndexOf(goal), 0f);
            }
        }

        while (open.TryDequeue(out int index, out float reached))
        {
            if (reached > cost[index])
            {
                continue;
            }

            GridCell cell = WorldMap.CellAt(index);
            foreach ((int X, int Z) step in _steps)
            {
                GridCell from = cell.Offset(step.X, step.Z);
                float price = EntryPrice(map, from, cell, step, breakPrice);
                if (float.IsPositiveInfinity(price))
                {
                    continue;
                }

                int fromIndex = WorldMap.IndexOf(from);
                if (reached + price < cost[fromIndex])
                {
                    cost[fromIndex] = reached + price;
                    next[fromIndex] = index;
                    open.Enqueue(fromIndex, reached + price);
                }
            }
        }

        return new FlowField(next, map.Version);
    }

    /// <summary>Returns the cell to go to next from a cell, or null where the goal cannot be reached.</summary>
    public GridCell? NextFrom(GridCell cell)
    {
        if (!WorldMap.Contains(cell))
        {
            return null;
        }

        int next = _next[WorldMap.IndexOf(cell)];
        return next < 0 ? null : WorldMap.CellAt(next);
    }

    // The price of walking from one cell into its neighbour toward the goal: the price of standing on the cell
    // walked from, since the field is worked out backwards from the goal.
    private static float EntryPrice(WorldMap map, GridCell from, GridCell into, (int X, int Z) step, Func<GridCell, float> breakPrice)
    {
        if (!WorldMap.Contains(from))
        {
            return float.PositiveInfinity;
        }

        bool isDiagonal = step.X != 0 && step.Z != 0;
        if (isDiagonal && !(IsClear(map, into.Offset(step.X, 0)) && IsClear(map, into.Offset(0, step.Z))))
        {
            return float.PositiveInfinity;
        }

        float length = isDiagonal ? Diagonal : Straight;
        if (map.IsOpenTo(from, Walker.Zombie))
        {
            return length;
        }

        return map.IsBreakable(from) ? length + breakPrice(from) : float.PositiveInfinity;
    }

    private static bool IsClear(WorldMap map, GridCell cell)
    {
        return map.IsOpenTo(cell, Walker.Zombie);
    }
}
