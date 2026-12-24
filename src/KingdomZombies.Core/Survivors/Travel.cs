using System.Collections.Generic;
using KingdomZombies.Core.Camp;
using KingdomZombies.Core.Forest;
using KingdomZombies.Core.Geometry;
using KingdomZombies.Core.Simulation;
using KingdomZombies.Core.Terrain;

namespace KingdomZombies.Core.Survivors;

/// <summary>How a survivor without a player gets from place to place.</summary>
internal static class Travel
{
    public const float WalkSpeed = 3.2f;
    public const float RunSpeed = 5.2f;
    public const float CarrySpeed = 2.2f;

    /// <summary>Moves a survivor toward a point for one tick. Returns true once they are within the given distance.</summary>
    public static bool Go(GameWorld world, Survivor survivor, MapPoint target, float near, float speed, float seconds)
    {
        // A point inside a trunk cannot be stood on: the nearest point beside the trunk stands in for it.
        target = Trunks.Around(world.Map, world.Woods, target);
        if (survivor.Position.DistanceTo(target) <= near)
        {
            return true;
        }

        survivor.IsElevated = false;
        MapPoint toward = NextPoint(world, survivor, target);
        MapPoint moved = survivor.Position.MovedToward(toward, speed * survivor.Health.LegFactor * seconds);
        survivor.Facing = (toward - survivor.Position).Angle;
        survivor.Position = Trunks.Around(world.Map, world.Woods, moved);
        survivor.Act = speed > WalkSpeed ? SurvivorAct.Run : SurvivorAct.Walk;
        return survivor.Position.DistanceTo(target) <= near;
    }

    /// <summary>Returns the middle of the open cell beside a building that is nearest to a point.</summary>
    public static MapPoint Beside(GameWorld world, Building building, MapPoint from)
    {
        MapPoint best = building.FrontCell().Center;
        float bestDistance = float.MaxValue;
        for (int x = -1; x <= building.Width; x++)
        {
            for (int z = -1; z <= building.Depth; z++)
            {
                bool isEdge = x == -1 || z == -1 || x == building.Width || z == building.Depth;
                GridCell cell = building.Origin.Offset(x, z);
                float distance = cell.Center.DistanceTo(from);
                if (isEdge && distance < bestDistance && world.Map.IsOpenTo(cell, Walker.Survivor))
                {
                    best = cell.Center;
                    bestDistance = distance;
                }
            }
        }

        return best;
    }

    /// <summary>Returns the open cell nearest to a cell, or the cell itself when it is open or nothing near it is.</summary>
    public static GridCell OpenNear(WorldMap map, GridCell goal, GridCell from)
    {
        if (map.IsOpenTo(goal, Walker.Survivor))
        {
            return goal;
        }

        for (int ring = 1; ring <= 4; ring++)
        {
            GridCell? best = null;
            for (int x = -ring; x <= ring; x++)
            {
                for (int z = -ring; z <= ring; z++)
                {
                    GridCell cell = goal.Offset(x, z);
                    if (map.IsOpenTo(cell, Walker.Survivor) && (best is null || cell.StepsTo(from) < best.Value.StepsTo(from)))
                    {
                        best = cell;
                    }
                }
            }

            if (best is not null)
            {
                return best.Value;
            }
        }

        return goal;
    }

    // The next point to walk to: the target itself when the way is clear, else the next cell of a path around.
    private static MapPoint NextPoint(GameWorld world, Survivor survivor, MapPoint target)
    {
        if (Sight.CanWalk(world.Map, survivor.Position, target, Walker.Survivor))
        {
            return target;
        }

        Errand errand = survivor.Errand;
        var here = GridCell.At(survivor.Position);
        var goal = GridCell.At(target);
        if (errand.PathGoal != goal || errand.PathVersion != world.Map.Version)
        {
            errand.Path = PathFinder.Find(world.Map, here, OpenNear(world.Map, goal, here), Walker.Survivor);
            errand.PathIndex = 0;
            errand.PathGoal = goal;
            errand.PathVersion = world.Map.Version;
        }

        IReadOnlyList<GridCell> path = errand.Path;
        while (errand.PathIndex < path.Count && Trunks.HasReached(world.Map, survivor.Position, path[errand.PathIndex], 0.5f))
        {
            errand.PathIndex++;
        }

        return errand.PathIndex < path.Count ? path[errand.PathIndex].Center : target;
    }
}
