using System.Collections.Generic;
using KingdomZombies.Core.Camp;
using KingdomZombies.Core.Geometry;
using KingdomZombies.Core.Simulation;

namespace KingdomZombies.Core.Survivors;

/// <summary>
/// Work done at a building: a farmer's harvest and a craftsman's recipe. The worker fetches what the recipe needs
/// from the stash, works at the building and carries the result back.
/// </summary>
internal static class StationWork
{
    private const float StashReach = 2.2f;

    private const int Fetch = 0;
    private const int Return = 1;
    private const int Work = 2;

    public static void Step(GameWorld world, Survivor survivor, Building building, float seconds)
    {
        Errand errand = survivor.Errand;
        if (Hauling.Deliver(world, survivor, seconds))
        {
            return;
        }

        MapPoint door = building.FrontCell().Center;
        switch (errand.Step)
        {
            case Fetch:
                FetchInputs(world, survivor, building, door, seconds);
                break;
            case Return:
                if (Travel.Go(world, survivor, door, 0.6f, Travel.WalkSpeed, seconds))
                {
                    errand.Step = Work;
                    errand.Timer = 0f;
                }

                break;
            default:
                DoWork(world, survivor, building, seconds);
                break;
        }
    }

    /// <summary>
    /// Puts what a worker took for a recipe and has not used up back in the stash. Whatever stops the work calls
    /// this, so a recipe that is started again is not paid twice.
    /// </summary>
    public static void GiveBack(GameWorld world, Errand errand)
    {
        foreach (KeyValuePair<string, int> input in errand.Paid)
        {
            world.Store(input.Key, input.Value);
        }

        errand.Paid.Clear();
    }

    private static void FetchInputs(GameWorld world, Survivor survivor, Building building, MapPoint door, float seconds)
    {
        Errand errand = survivor.Errand;
        Recipe? recipe = building.Recipe;
        if (recipe is null || !world.Camp.Stash.Holds(recipe.Inputs))
        {
            Travel.Go(world, survivor, door, 0.6f, Travel.WalkSpeed, seconds);
            survivor.Act = SurvivorAct.Idle;
            return;
        }

        if (recipe.Inputs.Count == 0)
        {
            errand.TargetId = building.RecipeIndex;
            errand.Step = Return;
        }
        else if (Travel.Go(world, survivor, world.StashPoint, StashReach, Travel.WalkSpeed, seconds)
            && world.Camp.Stash.TryPay(recipe.Inputs))
        {
            foreach (KeyValuePair<string, int> input in recipe.Inputs)
            {
                errand.Paid[input.Key] = input.Value;
            }

            errand.TargetId = building.RecipeIndex;
            errand.Step = Return;
        }
    }

    private static void DoWork(GameWorld world, Survivor survivor, Building building, float seconds)
    {
        Errand errand = survivor.Errand;
        if (errand.TargetId < 0 || errand.TargetId >= building.Definition.Recipes.Count)
        {
            GiveBack(world, errand);
            errand.Restart();
            return;
        }

        Recipe recipe = building.Definition.Recipes[errand.TargetId];
        survivor.Act = SurvivorAct.Work;
        survivor.Facing = (building.Center - survivor.Position).Angle;
        errand.Timer += seconds * building.Stats.Speed;
        if (errand.Timer < recipe.WorkSeconds)
        {
            return;
        }

        errand.Paid.Clear();
        foreach (KeyValuePair<string, int> output in recipe.Outputs)
        {
            errand.Haul[output.Key] = output.Value;
        }

        errand.Step = Fetch;
        errand.Timer = 0f;
    }
}
