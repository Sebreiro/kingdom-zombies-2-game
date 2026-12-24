using System.Linq;
using KingdomZombies.Core.Camp;
using KingdomZombies.Core.Items.Catalog;
using KingdomZombies.Core.Loot;
using KingdomZombies.Core.Randomness;
using KingdomZombies.Core.Simulation;

namespace KingdomZombies.Core.Survivors;

/// <summary>
/// A scavenger's day: walk to a ruin that no zombie lives in any more, search it, and carry what turned up to the
/// stash. A ruin gives full loads a number of times and thin ones after that.
/// </summary>
internal static class ScavengeWork
{
    private const float SearchSeconds = 30f;

    private const int Pick = 0;
    private const int Walk = 1;
    private const int Search = 2;

    private static readonly string[] _rounds = ["762x39_fmj", "545x39_fmj", "556x45_fmj", "9x19_fmj"];

    public static void Step(GameWorld world, Survivor survivor, Building post, float seconds)
    {
        Errand errand = survivor.Errand;
        if (Hauling.Deliver(world, survivor, seconds))
        {
            return;
        }

        RuinSite? site = world.Loot.Sites.FirstOrDefault(candidate => candidate.Id == errand.TargetId);
        if (errand.Step == Pick || site is null)
        {
            site = PickSite(world, post);
            if (site is null)
            {
                Travel.Go(world, survivor, post.FrontCell().Center, 0.6f, Travel.WalkSpeed, seconds);
                survivor.Act = SurvivorAct.Idle;
                return;
            }

            errand.TargetId = site.Id;
            errand.Step = Walk;
        }
        else if (errand.Step == Walk)
        {
            if (Travel.Go(world, survivor, site.Entry, 1.5f, Travel.WalkSpeed, seconds))
            {
                errand.Step = Search;
                errand.Timer = 0f;
            }
        }
        else
        {
            survivor.Act = SurvivorAct.Work;
            errand.Timer += seconds * post.Stats.Speed;
            if (errand.Timer >= SearchSeconds)
            {
                Take(world.Random, site, errand);
                errand.Step = Pick;
                errand.Timer = 0f;
            }
        }
    }

    /// <summary>Tells whether zombies still live in a ruin.</summary>
    public static bool IsHaunted(GameWorld world, RuinSite site)
    {
        return world.Horde.All.Any(zombie => zombie.SiteId == site.Id);
    }

    private static RuinSite? PickSite(GameWorld world, Building post)
    {
        return world.Loot.Sites
            .Where(site => !IsHaunted(world, site))
            .OrderBy(site => site.SearchesLeft > 0 ? 0 : 1)
            .ThenBy(site => site.Center.DistanceTo(post.Center))
            .FirstOrDefault();
    }

    private static void Take(SeededRandom random, RuinSite site, Errand errand)
    {
        int share = site.SearchesLeft > 0 ? 1 : 3;
        site.SearchesLeft = System.Math.Max(0, site.SearchesLeft - 1);
        errand.Haul[ItemIds.Scrap] = System.Math.Max(1, random.NextInt(3, 8) / share);
        errand.Haul[ItemIds.Cloth] = System.Math.Max(1, random.NextInt(1, 5) / share);
        if (random.Chance(0.35f / share))
        {
            errand.Haul[ItemIds.Parts] = random.NextInt(1, 3);
        }

        if (random.Chance(0.35f / share))
        {
            errand.Haul[ItemIds.Gunpowder] = random.NextInt(1, 4);
        }

        if (random.Chance(0.2f / share))
        {
            errand.Haul["food_can"] = random.NextInt(1, 3);
        }

        if (random.Chance(0.1f / share))
        {
            errand.Haul[random.Pick(_rounds)] = random.NextInt(8, 21);
        }
    }
}
