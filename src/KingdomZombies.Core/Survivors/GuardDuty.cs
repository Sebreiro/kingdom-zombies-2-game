using KingdomZombies.Core.Camp;
using KingdomZombies.Core.Geometry;
using KingdomZombies.Core.Simulation;
using KingdomZombies.Core.Terrain;

namespace KingdomZombies.Core.Survivors;

/// <summary>Standing somewhere on purpose: a guard on a tower, a cook at the kitchen, a defender near the fire.</summary>
internal static class GuardDuty
{
    private const float StashReach = 2.5f;
    private const float PostRadius = 7f;

    /// <summary>Walks a guard to their tower and puts them on it.</summary>
    public static void Stand(GameWorld world, Survivor survivor, Building tower, float seconds)
    {
        if (survivor.IsElevated)
        {
            survivor.Act = SurvivorAct.Idle;
        }
        else if (Travel.Go(world, survivor, Travel.Beside(world, tower, survivor.Position), 0.7f, Travel.WalkSpeed, seconds))
        {
            survivor.Position = tower.Center;
            survivor.IsElevated = true;
            survivor.Act = SurvivorAct.Idle;
        }
    }

    /// <summary>Keeps a worker at the door of a building that only needs someone there.</summary>
    public static void Tend(GameWorld world, Survivor survivor, Building building, float seconds)
    {
        if (Travel.Go(world, survivor, building.FrontCell().Center, 0.6f, Travel.WalkSpeed, seconds))
        {
            survivor.Act = SurvivorAct.Work;
            survivor.Facing = (building.Center - survivor.Position).Angle;
        }
    }

    /// <summary>Sends a survivor to the stash for a weapon. Returns true once they have been there.</summary>
    public static bool Arm(GameWorld world, Survivor survivor, float seconds)
    {
        Errand errand = survivor.Errand;
        if (errand.HasArmed)
        {
            return true;
        }

        if (Travel.Go(world, survivor, world.StashPoint, StashReach, Travel.RunSpeed, seconds))
        {
            SurvivorArms.ArmFromStash(world, survivor);
            errand.HasArmed = true;
        }

        return false;
    }

    /// <summary>
    /// Sends a survivor who is called to arms to the stash for a weapon, then to a place around the main building,
    /// each survivor to their own.
    /// </summary>
    public static void Defend(GameWorld world, Survivor survivor, float seconds)
    {
        Errand errand = survivor.Errand;
        if (!Arm(world, survivor, seconds))
        {
            return;
        }

        MapPoint post = PostOf(world, survivor);
        if (Travel.Go(world, survivor, post, 0.6f, Travel.RunSpeed, seconds))
        {
            survivor.Act = errand.GunSlot is null ? SurvivorAct.Idle : SurvivorAct.Aim;
            survivor.Facing = (post - world.Camp.Main.Center).Angle;
        }
    }

    private static MapPoint PostOf(GameWorld world, Survivor survivor)
    {
        MapPoint center = world.Camp.Main.Center;
        for (int attempt = 0; attempt < 8; attempt++)
        {
            MapPoint post = center + (MapPoint.FromAngle((survivor.Id * 2.4f) + (attempt * 0.8f)) * PostRadius);
            if (world.Map.IsOpenTo(GridCell.At(post), Walker.Survivor))
            {
                return post;
            }
        }

        return world.StashPoint;
    }
}
