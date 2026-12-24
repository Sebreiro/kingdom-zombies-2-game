using KingdomZombies.Core.Camp;
using KingdomZombies.Core.Geometry;
using KingdomZombies.Core.Inventory;
using KingdomZombies.Core.Simulation;

namespace KingdomZombies.Core.Survivors;

/// <summary>
/// What a survivor without a workplace does: build what waits to be built, mend what is damaged, and wait at the
/// fire when there is neither.
/// </summary>
internal static class BuildWork
{
    private const float Beat = 0.5f;
    private const float MendPerSecond = 8f;
    private const float FireRadius = 4.5f;

    public static void Step(GameWorld world, Survivor survivor, float seconds)
    {
        if (Hauling.Deliver(world, survivor, seconds))
        {
            return;
        }

        Building? site = NearestNeedingWork(world, survivor.Position, out bool isMending);
        if (site is null)
        {
            WaitAtFire(world, survivor, seconds);
            return;
        }

        MapPoint spot = Travel.Beside(world, site, survivor.Position);
        if (!Travel.Go(world, survivor, spot, 0.7f, Travel.WalkSpeed, seconds))
        {
            return;
        }

        Errand errand = survivor.Errand;
        survivor.Act = SurvivorAct.Work;
        survivor.Holding = EquipmentSlot.Melee;
        survivor.Facing = (site.Center - survivor.Position).Angle;
        errand.Timer += seconds;
        if (errand.Timer < Beat)
        {
            return;
        }

        float power = survivor.Equipment.In(EquipmentSlot.Melee)?.Template.Melee?.BuildPower > 10f ? 1.5f : 1f;
        if (isMending)
        {
            site.Health = System.Math.Min(site.Stats.Health, site.Health + (MendPerSecond * power * errand.Timer));
            world.Camp.Touch(site);
        }
        else
        {
            world.Camp.AddWork(site, errand.Timer * power);
        }

        errand.Timer = 0f;
    }

    private static Building? NearestNeedingWork(GameWorld world, MapPoint from, out bool isMending)
    {
        Building? best = null;
        float bestDistance = float.MaxValue;
        isMending = false;
        foreach (Building building in world.Camp.Buildings)
        {
            bool needsBuilding = building.WorkLeft > 0f;
            bool needsMending = building.IsBuilt && building.Health < building.Stats.Health - 1f;
            float distance = building.Center.DistanceTo(from) + (needsBuilding ? 0f : 1000f);
            if ((needsBuilding || needsMending) && distance < bestDistance)
            {
                best = building;
                bestDistance = distance;
                isMending = !needsBuilding;
            }
        }

        return best;
    }

    private static void WaitAtFire(GameWorld world, Survivor survivor, float seconds)
    {
        MapPoint fire = world.Camp.Main.Center;
        MapPoint spot = world.StashPoint + (MapPoint.FromAngle(survivor.Id * 2.4f) * FireRadius * 0.5f)
            + new MapPoint(0f, FireRadius * 0.5f);
        if (Travel.Go(world, survivor, spot, 0.6f, Travel.WalkSpeed, seconds))
        {
            survivor.Act = SurvivorAct.Idle;
            survivor.Facing = (fire - survivor.Position).Angle;
        }
    }
}
