using System.Collections.Generic;
using KingdomZombies.Core.Simulation;

namespace KingdomZombies.Core.Survivors;

/// <summary>Carrying what work yielded to the stash.</summary>
internal static class Hauling
{
    private const float StashReach = 2.2f;

    /// <summary>
    /// Walks a survivor with a load to the stash and puts the load in. Returns true while there is a load, so the
    /// caller does nothing else that tick.
    /// </summary>
    public static bool Deliver(GameWorld world, Survivor survivor, float seconds)
    {
        Errand errand = survivor.Errand;
        if (errand.Haul.Count == 0)
        {
            return false;
        }

        bool isThere = Travel.Go(world, survivor, world.StashPoint, StashReach, Travel.WalkSpeed, seconds);
        survivor.Act = SurvivorAct.Carry;
        if (isThere)
        {
            foreach (KeyValuePair<string, int> entry in errand.Haul)
            {
                world.Store(entry.Key, entry.Value);
            }

            errand.Haul.Clear();
        }

        return true;
    }
}
