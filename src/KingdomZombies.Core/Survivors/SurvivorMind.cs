using System.Linq;
using KingdomZombies.Core.Camp;
using KingdomZombies.Core.Forest;
using KingdomZombies.Core.Simulation;

namespace KingdomZombies.Core.Survivors;

/// <summary>
/// What a survivor without a player does in a tick. A zombie in reach comes first. At night and when the alarm
/// rings they defend the camp. Otherwise they do the work of their building, or build when they have none.
/// </summary>
public static class SurvivorMind
{
    public static void Step(GameWorld world, Survivor survivor, float seconds)
    {
        Errand errand = survivor.Errand;
        errand.ThinkCooldown -= seconds;
        errand.FireCooldown -= seconds;
        errand.CareCooldown -= seconds;
        SurvivorCare.Step(world, survivor);
        Building? workplace = WorkplaceOf(world, survivor);
        bool isGuard = workplace?.Definition.Work == WorkStyle.Guard;
        bool isCalled = world.Clock.IsNight || world.Camp.IsAlarmRaised;
        if (isCalled != errand.WasCalledToArms)
        {
            errand.WasCalledToArms = isCalled;
            errand.HasArmed = false;
            Interrupt(world, survivor);
        }

        if (!isGuard)
        {
            survivor.IsElevated = false;
        }

        if (SurvivorFight.Engage(world, survivor, workplace, seconds))
        {
            return;
        }

        if (isGuard && isCalled && !errand.HasArmed && SurvivorArms.NeedsGun(world, survivor))
        {
            // A guard without a gun that fires is of no use on a tower: they fetch one first.
            if (survivor.IsElevated)
            {
                survivor.IsElevated = false;
                survivor.Position = Travel.Beside(world, workplace!, survivor.Position);
            }

            GuardDuty.Arm(world, survivor, seconds);
        }
        else if (isGuard)
        {
            GuardDuty.Stand(world, survivor, workplace!, seconds);
        }
        else if (isCalled)
        {
            GuardDuty.Defend(world, survivor, seconds);
        }
        else
        {
            Work(world, survivor, workplace, seconds);
        }
    }

    private static void Work(GameWorld world, Survivor survivor, Building? workplace, float seconds)
    {
        switch (workplace?.Definition.Work)
        {
            case WorkStyle.Lumber:
                LumberWork.Step(world, survivor, workplace, seconds);
                break;
            case WorkStyle.Field or WorkStyle.Craft:
                StationWork.Step(world, survivor, workplace, seconds);
                break;
            case WorkStyle.Scavenge:
                ScavengeWork.Step(world, survivor, workplace, seconds);
                break;
            case WorkStyle.Tend:
                GuardDuty.Tend(world, survivor, workplace, seconds);
                break;
            default:
                BuildWork.Step(world, survivor, seconds);
                break;
        }
    }

    // The building a survivor works in, when it still stands, is finished and still lists them.
    private static Building? WorkplaceOf(GameWorld world, Survivor survivor)
    {
        if (survivor.WorkplaceId == 0)
        {
            return null;
        }

        Building? building = world.Camp.Find(survivor.WorkplaceId);
        if (building is null || !building.Workers.Contains(survivor.Id))
        {
            StationWork.GiveBack(world, survivor.Errand);
            survivor.WorkplaceId = 0;
            return null;
        }

        return building.IsBuilt ? building : null;
    }

    private static void Interrupt(GameWorld world, Survivor survivor)
    {
        if (world.Woods.CarriedBy(survivor.Id) is Log log)
        {
            world.Woods.Drop(log, survivor.Position, survivor.Facing);
        }

        StationWork.GiveBack(world, survivor.Errand);
        survivor.Errand.Step = 0;
        survivor.Errand.TargetId = 0;
        survivor.Errand.Timer = 0f;
    }
}
