using System;
using System.Linq;
using KingdomZombies.Core.Health;
using KingdomZombies.Core.Inventory;
using KingdomZombies.Core.Items;
using KingdomZombies.Core.Simulation;

namespace KingdomZombies.Core.Survivors;

/// <summary>
/// How a survivor without a player looks after their wounds: with a dressing or a kit they carry, or with one from
/// the stash when they are near the camp.
/// </summary>
internal static class SurvivorCare
{
    private const float Beat = 1.5f;
    private const float CampRange = 40f;
    private const float HealBelowShare = 0.6f;

    public static void Step(GameWorld world, Survivor survivor)
    {
        Errand errand = survivor.Errand;
        if (errand.CareCooldown > 0f)
        {
            return;
        }

        errand.CareCooldown = Beat;
        BodyHealth health = survivor.Health;
        foreach ((ItemGrid grid, Item item) in Gear.Stowed(survivor.Equipment).ToList())
        {
            if (TryUse(health, item))
            {
                Discard(grid, item);
                survivor.TouchGear();
                return;
            }
        }

        if (survivor.Position.DistanceTo(world.Camp.Main.Center) > CampRange)
        {
            return;
        }

        foreach (ItemGrid tab in world.Camp.Stash.Tabs)
        {
            foreach (Item item in tab.Placements.Select(placement => placement.Item).ToList())
            {
                if (TryUse(health, item))
                {
                    Discard(tab, item);
                    world.Camp.Stash.Touch();
                    return;
                }
            }
        }
    }

    private static bool TryUse(BodyHealth health, Item item)
    {
        return item.Template.Medical is MedicalSpec spec && Helps(health, spec)
            && Treatment.Apply(health, item, Treatment.MostUrgent(health, spec));
    }

    private static void Discard(ItemGrid grid, Item item)
    {
        if (item.Charges <= 0f)
        {
            grid.Remove(item);
        }
    }

    private static bool Helps(BodyHealth health, MedicalSpec spec)
    {
        bool isLow = health.Total < health.TotalMaximum * HealBelowShare;
        foreach (BodyPart part in Enum.GetValues<BodyPart>())
        {
            BleedLevel bleed = health.Bleeding(part);
            if ((bleed == BleedLevel.Light && spec.LightBleedCost > 0f)
                || (bleed == BleedLevel.Heavy && spec.HeavyBleedCost > 0f)
                || (health.IsFractured(part) && spec.FractureCost > 0f))
            {
                return true;
            }
        }

        return isLow && spec.HealPerUse > 0f;
    }
}
