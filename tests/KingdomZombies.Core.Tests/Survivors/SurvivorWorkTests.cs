using KingdomZombies.Core.Camp;
using KingdomZombies.Core.Forest;
using KingdomZombies.Core.Geometry;
using KingdomZombies.Core.Inventory;
using KingdomZombies.Core.Items.Catalog;
using KingdomZombies.Core.Simulation;
using KingdomZombies.Core.Survivors;
using Shouldly;
using Xunit;

namespace KingdomZombies.Core.Tests.Survivors;

public sealed class SurvivorWorkTests
{
    [Fact]
    public void Step_Lumberjack_FellsTheTreeAndCarriesItsThreeLogsToTheStash()
    {
        GameWorld world = TestWorlds.Empty();
        Survivor jack = TestWorlds.AddSurvivor(world, 0f, 8f, ItemIds.Axe);
        Building camp = TestWorlds.AddWorkplace(world, BuildingKind.LumberCamp, 5, 4, jack);
        GridCell cell = GameWorld.MainOrigin.Offset(10, 6);
        WoodTree tree = world.Woods.Plant(cell, cell.Center, 0, 1f)!;
        GameSimulation simulation = new(world);

        TestWorlds.Run(simulation, 120f);

        tree.Stage.ShouldBe(TreeStage.Stump);
        world.Woods.Logs.ShouldBeEmpty();
        world.Camp.Stash.Count(ItemIds.Wood).ShouldBe(Woodland.LogsPerTree * Woodland.WoodPerLog);
        camp.Workers.ShouldContain(jack.Id);
    }

    [Fact]
    public void Step_Farmer_BringsFoodToTheStash()
    {
        GameWorld world = TestWorlds.Empty();
        Survivor farmer = TestWorlds.AddSurvivor(world, 0f, 8f);
        TestWorlds.AddWorkplace(world, BuildingKind.Farm, 5, 4, farmer);
        GameSimulation simulation = new(world);

        TestWorlds.Run(simulation, 150f);

        world.Camp.Stash.Count(ItemIds.Food).ShouldBeGreaterThanOrEqualTo(2);
    }

    [Fact]
    public void Step_Craftsman_TurnsTheInputsOfTheRecipeIntoItsOutput()
    {
        GameWorld world = TestWorlds.Empty();
        world.Store(ItemIds.Scrap, 2);
        world.Store(ItemIds.Wood, 1);
        Survivor smith = TestWorlds.AddSurvivor(world, 0f, 8f);
        TestWorlds.AddWorkplace(world, BuildingKind.Workshop, 5, 4, smith);
        GameSimulation simulation = new(world);

        TestWorlds.Run(simulation, 90f);

        world.Camp.Stash.Count(ItemIds.Parts).ShouldBe(1);
        world.Camp.Stash.Count(ItemIds.Scrap).ShouldBe(0);
    }

    [Fact]
    public void Step_SurvivorWithoutAWorkplace_BuildsWhatWaitsToBeBuilt()
    {
        GameWorld world = TestWorlds.Empty();
        world.Store(ItemIds.Wood, 20);
        world.Store(ItemIds.Cloth, 6);
        TestWorlds.AddSurvivor(world, 0f, 8f);
        Building tent = world.Camp.Place(BuildingKind.Tent, GameWorld.MainOrigin.Offset(6, 0), 0)!;
        GameSimulation simulation = new(world);

        TestWorlds.Run(simulation, tent.Stats.BuildSeconds + 20f);

        tent.IsBuilt.ShouldBeTrue();
    }

    [Fact]
    public void Step_Guard_ClimbsTheTower()
    {
        GameWorld world = TestWorlds.Empty();
        Survivor guard = TestWorlds.AddSurvivor(world, 0f, 8f);
        Building tower = TestWorlds.AddWorkplace(world, BuildingKind.Watchtower, 6, 5, guard);
        GameSimulation simulation = new(world);

        TestWorlds.Run(simulation, 20f);

        guard.IsElevated.ShouldBeTrue();
        guard.Position.ShouldBe(tower.Center);
    }

    [Fact]
    public void Step_GuardWithoutAGunWhenTheAlarmRings_FetchesOneFromTheStashFirst()
    {
        GameWorld world = TestWorlds.Empty();
        world.Store(ItemIds.Wood, 60);
        world.Store(ItemIds.Scrap, 20);
        world.Store(ItemIds.Cloth, 10);
        world.Camp.Upgrade(world.Camp.Main);
        world.Camp.AddWork(world.Camp.Main, 90f);
        world.Camp.Stash.Add(world.Items.Build(WeaponBuilds.Of("akm")));
        Survivor guard = TestWorlds.AddSurvivor(world, 0f, 8f);
        TestWorlds.AddWorkplace(world, BuildingKind.Watchtower, 6, 5, guard);
        world.Camp.IsAlarmRaised = true;
        GameSimulation simulation = new(world);

        TestWorlds.Run(simulation, 40f);

        guard.Equipment.In(EquipmentSlot.FirstWeapon).ShouldNotBeNull();
        guard.IsElevated.ShouldBeTrue();
    }

    [Fact]
    public void Step_CraftsmanCalledToArmsDuringTheWork_PutsTheInputsBackInTheStash()
    {
        GameWorld world = TestWorlds.Empty();
        world.Store(ItemIds.Scrap, 2);
        world.Store(ItemIds.Wood, 1);
        Survivor smith = TestWorlds.AddSurvivor(world, 0f, 8f);
        TestWorlds.AddWorkplace(world, BuildingKind.Workshop, 5, 4, smith);
        GameSimulation simulation = new(world);
        for (int tick = 0; tick < 1200 && world.Camp.Stash.Count(ItemIds.Scrap) > 0; tick++)
        {
            simulation.Step();
        }

        world.Camp.Stash.Count(ItemIds.Scrap).ShouldBe(0);
        world.Camp.IsAlarmRaised = true;
        simulation.Step();

        world.Camp.Stash.Count(ItemIds.Scrap).ShouldBe(2);
        world.Camp.Stash.Count(ItemIds.Wood).ShouldBe(1);
        world.Camp.IsAlarmRaised = false;
        TestWorlds.Run(simulation, 90f);
        world.Camp.Stash.Count(ItemIds.Parts).ShouldBe(1);
    }

    [Fact]
    public void Step_BuilderWhosePathCrossesATreeInTheMiddleOfItsCell_GetsPastTheTree()
    {
        GameWorld world = TestWorlds.Empty();
        TestWorlds.AddSurvivor(world, 0f, 8f);
        GridCell gap = GameWorld.MainOrigin.Offset(1, 8);
        for (int x = -12; x <= 14; x++)
        {
            // Two walls with gaps that are not in line: from the first gap the tent cannot be walked to straight.
            if (x != 1)
            {
                world.Camp.PlaceFinished(BuildingKind.Wall, GameWorld.MainOrigin.Offset(x, 8), 0);
            }

            if (x != 6)
            {
                world.Camp.PlaceFinished(BuildingKind.Wall, GameWorld.MainOrigin.Offset(x, 10), 0);
            }
        }

        world.Woods.Plant(gap, gap.Center + new MapPoint(0.05f, 0f), 0, 1f);
        world.Store(ItemIds.Wood, 10);
        world.Store(ItemIds.Cloth, 6);
        Building tent = world.Camp.Place(BuildingKind.Tent, GameWorld.MainOrigin.Offset(6, 13), 0)!;
        GameSimulation simulation = new(world);

        TestWorlds.Run(simulation, 60f);

        tent.WorkLeft.ShouldBeLessThan(tent.Stats.BuildSeconds);
    }

    [Fact]
    public void Step_CraftsmanWhoseWorkshopIsTornDown_DoesNotBuildWithTheTimeSpentThere()
    {
        GameWorld world = TestWorlds.Empty();
        world.Store(ItemIds.Scrap, 2);
        world.Store(ItemIds.Wood, 1);
        Survivor smith = TestWorlds.AddSurvivor(world, 0f, 8f);
        Building workshop = TestWorlds.AddWorkplace(world, BuildingKind.Workshop, 5, 4, smith);
        GameSimulation simulation = new(world);
        for (int tick = 0; tick < 1200 && world.Camp.Stash.Count(ItemIds.Scrap) > 0; tick++)
        {
            simulation.Step();
        }

        TestWorlds.Run(simulation, 22f);
        world.Camp.Demolish(workshop, world.Items).ShouldBeTrue();
        world.Store(ItemIds.Wood, 10);
        world.Store(ItemIds.Cloth, 6);
        Building tent = world.Camp.Place(BuildingKind.Tent, GameWorld.MainOrigin.Offset(5, 4), 0)!;
        float whole = tent.WorkLeft;
        for (int tick = 0; tick < 1200 && tent.WorkLeft >= whole; tick++)
        {
            simulation.Step();
        }

        tent.WorkLeft.ShouldBeLessThan(whole);
        tent.WorkLeft.ShouldBeGreaterThan(whole - 2f);
    }
}
