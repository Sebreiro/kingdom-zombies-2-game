using System.Linq;
using KingdomZombies.Core.Camp;
using KingdomZombies.Core.Forest;
using KingdomZombies.Core.Geometry;
using KingdomZombies.Core.Inventory;
using KingdomZombies.Core.Items.Catalog;
using KingdomZombies.Core.Simulation;

namespace KingdomZombies.Core.Survivors;

/// <summary>
/// A lumberjack's day: walk to the nearest tree around the lumber camp, chop until it falls, then carry its logs to
/// the stash one at a time.
/// </summary>
internal static class LumberWork
{
    private const float Radius = 70f;
    private const float SwingSeconds = 1.1f;
    private const float BareHandsPower = 4f;
    private const float LogSearch = 14f;
    private const float StashReach = 2.4f;

    private const int Find = 0;
    private const int Approach = 1;
    private const int Chop = 2;
    private const int Collect = 3;

    public static void Step(GameWorld world, Survivor survivor, Building camp, float seconds)
    {
        Errand errand = survivor.Errand;
        if (world.Woods.CarriedBy(survivor.Id) is Log carried)
        {
            Carry(world, survivor, carried, seconds);
            return;
        }

        WoodTree? tree = world.Woods.FindTree(errand.TargetId);
        switch (errand.Step)
        {
            case Find:
                FindWork(world, survivor, camp, seconds);
                break;
            case Approach when tree is { Stage: TreeStage.Standing }:
                if (Travel.Go(world, survivor, tree.Position, 1.6f, Travel.WalkSpeed, seconds))
                {
                    errand.Step = Chop;
                    errand.Timer = 0f;
                }

                break;
            case Chop when tree is { Stage: TreeStage.Standing }:
                Swing(world, survivor, camp, tree, seconds);
                break;
            case Collect:
                Gather(world, survivor, tree, seconds);
                break;
            default:
                errand.Spot = tree?.Position ?? survivor.Position;
                errand.Step = tree is null ? Find : Collect;
                break;
        }
    }

    private static void FindWork(GameWorld world, Survivor survivor, Building camp, float seconds)
    {
        Errand errand = survivor.Errand;
        Log? loose = NearestLog(world, camp.Center, Radius);
        if (loose is not null)
        {
            errand.Spot = loose.Position;
            errand.TargetId = 0;
            errand.Step = Collect;
            return;
        }

        WoodTree? best = null;
        float bestDistance = Radius;
        foreach (WoodTree tree in world.Woods.Trees)
        {
            float distance = tree.Position.DistanceTo(camp.Center);
            if (tree.Stage == TreeStage.Standing && distance < bestDistance && !IsClaimed(world, survivor, tree.Id))
            {
                best = tree;
                bestDistance = distance;
            }
        }

        if (best is null)
        {
            Travel.Go(world, survivor, camp.FrontCell().Center, 0.6f, Travel.WalkSpeed, seconds);
            survivor.Act = SurvivorAct.Idle;
            return;
        }

        errand.TargetId = best.Id;
        errand.Step = Approach;
    }

    private static bool IsClaimed(GameWorld world, Survivor survivor, int treeId)
    {
        return world.Survivors.All.Any(other => other.Id != survivor.Id && other.IsNpc && other.Errand.TargetId == treeId);
    }

    private static void Swing(GameWorld world, Survivor survivor, Building camp, WoodTree tree, float seconds)
    {
        Errand errand = survivor.Errand;
        survivor.Act = SurvivorAct.Chop;
        survivor.Holding = EquipmentSlot.Melee;
        survivor.Facing = (tree.Position - survivor.Position).Angle;
        errand.Timer += seconds * camp.Stats.Speed;
        if (errand.Timer < SwingSeconds)
        {
            return;
        }

        errand.Timer = 0f;
        float power = survivor.Equipment.In(EquipmentSlot.Melee)?.Template.Melee?.ChopPower ?? BareHandsPower;
        world.Woods.Strike(tree, survivor.Position, world.Random.Range(0.5f, 1.2f), System.Math.Max(BareHandsPower, power));
    }

    private static void Gather(GameWorld world, Survivor survivor, WoodTree? tree, float seconds)
    {
        Errand errand = survivor.Errand;
        if (tree is { Stage: TreeStage.Falling })
        {
            survivor.Act = SurvivorAct.Idle;
            return;
        }

        Log? log = NearestLog(world, errand.Spot, LogSearch);
        if (log is null)
        {
            errand.Restart();
        }
        else if (Travel.Go(world, survivor, log.Position, 1.2f, Travel.WalkSpeed, seconds))
        {
            world.Woods.PickUp(log, survivor.Id);
        }
    }

    private static void Carry(GameWorld world, Survivor survivor, Log log, float seconds)
    {
        bool isThere = Travel.Go(world, survivor, world.StashPoint, StashReach, Travel.CarrySpeed, seconds);
        survivor.Act = SurvivorAct.Carry;
        if (isThere)
        {
            world.Woods.Remove(log);
            world.Store(ItemIds.Wood, Woodland.WoodPerLog);
        }
    }

    private static Log? NearestLog(GameWorld world, MapPoint point, float radius)
    {
        Log? best = null;
        float bestDistance = radius;
        foreach (Log log in world.Woods.Logs)
        {
            float distance = log.Position.DistanceTo(point);
            if (log.CarrierId == 0 && distance <= bestDistance)
            {
                best = log;
                bestDistance = distance;
            }
        }

        return best;
    }
}
