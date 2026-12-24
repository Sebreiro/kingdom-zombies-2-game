using System.Collections.Generic;
using KingdomZombies.Core.Forest;
using KingdomZombies.Core.Simulation;

namespace KingdomZombies.Core.Survivors;

/// <summary>
/// Ends what a survivor is in the middle of, so that nothing is lost and nothing stays stuck to them: when a player
/// takes them over or leaves them, when they get other work, when their building is gone.
/// </summary>
internal static class Duty
{
    /// <summary>Ends the errand for good: the goods on the way to the stash are stored too.</summary>
    public static void End(GameWorld world, Survivor survivor)
    {
        Errand errand = survivor.Errand;
        foreach (KeyValuePair<string, int> goods in errand.Haul)
        {
            world.Store(goods.Key, goods.Value);
        }

        Pause(world, survivor);
        errand.Restart();
    }

    /// <summary>
    /// Stops the step the survivor is at. What they took for a recipe goes back to the stash and a log is put down;
    /// goods on the way to the stash stay with them and are delivered later.
    /// </summary>
    public static void Pause(GameWorld world, Survivor survivor)
    {
        Errand errand = survivor.Errand;
        StationWork.GiveBack(world, errand);
        PutDownLog(world, survivor);
        errand.Step = 0;
        errand.TargetId = 0;
        errand.Timer = 0f;
    }

    public static void PutDownLog(GameWorld world, Survivor survivor)
    {
        if (world.Woods.CarriedBy(survivor.Id) is Log log)
        {
            world.Woods.Drop(log, survivor.Position, survivor.Facing);
        }
    }
}
