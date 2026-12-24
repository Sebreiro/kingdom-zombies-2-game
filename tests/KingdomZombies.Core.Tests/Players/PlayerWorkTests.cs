using System.Linq;
using KingdomZombies.Core.Camp;
using KingdomZombies.Core.Forest;
using KingdomZombies.Core.Geometry;
using KingdomZombies.Core.Inventory;
using KingdomZombies.Core.Items.Catalog;
using KingdomZombies.Core.Loot;
using KingdomZombies.Core.Players;
using KingdomZombies.Core.Simulation;
using KingdomZombies.Core.Survivors;
using KingdomZombies.Core.Terrain;
using Shouldly;
using Xunit;

namespace KingdomZombies.Core.Tests.Players;

public sealed class PlayerWorkTests
{
    private const int Player = 1;

    [Fact]
    public void SetPose_OutsideTheMap_KeepsThePlayerInside()
    {
        (GameWorld world, Survivor body) = Start();

        PlayerWork.SetPose(world, Player, new MapPoint(-50f, 9000f), 1f, 0.2f, SurvivorAct.Run);

        body.Position.ShouldBe(new MapPoint(1f, WorldMap.Metres - 1f));
        body.Act.ShouldBe(SurvivorAct.Run);
    }

    [Fact]
    public void DropLog_AtTheMainBuilding_TurnsTheLogIntoWood()
    {
        (GameWorld world, Survivor body) = Start();
        GridCell cell = GameWorld.MainOrigin.Offset(12, 0);
        WoodTree tree = world.Woods.Plant(cell, cell.Center, 0, 1f)!;
        world.Woods.Strike(tree, tree.Position + new MapPoint(1.5f, 0f), 1f, WoodTree.FullWood);
        world.Woods.Pass(Woodland.FallSeconds + 0.1f);
        Log log = world.Woods.Logs.First();
        MapPoint camp = body.Position;

        PlayerWork.SetPose(world, Player, log.Position, 0f, 0f, SurvivorAct.Idle);
        PlayerWork.PickUpLog(world, Player, log.Id).ShouldBeTrue();
        PlayerWork.SetPose(world, Player, camp, 0f, 0f, SurvivorAct.Carry);
        PlayerWork.DropLog(world, Player).ShouldBeTrue();

        world.Camp.Stash.Count(ItemIds.Wood).ShouldBe(Woodland.WoodPerLog);
        world.Woods.Logs.Count.ShouldBe(Woodland.LogsPerTree - 1);
    }

    [Fact]
    public void PickUpLog_FromBeyondTheEndOfTheLog_ReachesTheLogNotItsMiddle()
    {
        (GameWorld world, _) = Start();
        GridCell cell = GameWorld.MainOrigin.Offset(12, 0);
        WoodTree tree = world.Woods.Plant(cell, cell.Center, 0, 1f)!;
        world.Woods.Strike(tree, tree.Position + new MapPoint(1.5f, 0f), 1f, WoodTree.FullWood);
        world.Woods.Pass(Woodland.FallSeconds + 0.1f);
        Log log = world.Woods.Logs.First();
        MapPoint beyondTheEnd = log.Position + (MapPoint.FromAngle(log.Angle) * 3.6f);

        PlayerWork.SetPose(world, Player, beyondTheEnd, 0f, 0f, SurvivorAct.Idle);

        PlayerWork.PickUpLog(world, Player, log.Id).ShouldBeTrue();
    }

    [Fact]
    public void PickUpLog_FromTooFar_IsRefused()
    {
        (GameWorld world, _) = Start();
        GridCell cell = GameWorld.MainOrigin.Offset(20, 0);
        WoodTree tree = world.Woods.Plant(cell, cell.Center, 0, 1f)!;
        world.Woods.Strike(tree, tree.Position + new MapPoint(1.5f, 0f), 1f, WoodTree.FullWood);
        world.Woods.Pass(Woodland.FallSeconds + 0.1f);

        PlayerWork.PickUpLog(world, Player, world.Woods.Logs.First().Id).ShouldBeFalse();
    }

    [Fact]
    public void Assign_ToALumberCamp_GivesTheWorkerTheBuildingAndAnAxeFromTheStash()
    {
        (GameWorld world, _) = Start();
        world.Store(ItemIds.Axe, 1);
        Survivor worker = TestWorlds.AddSurvivor(world, 3f, 8f, ItemIds.Knife);
        Building camp = world.Camp.PlaceFinished(BuildingKind.LumberCamp, GameWorld.MainOrigin.Offset(6, 0), 0);

        PlayerWork.Assign(world, Player, worker.Id, camp.Id).ShouldBeTrue();

        worker.WorkplaceId.ShouldBe(camp.Id);
        camp.Workers.ShouldBe([worker.Id]);
        worker.Equipment.In(EquipmentSlot.Melee)!.Template.Id.ShouldBe(ItemIds.Axe);
        world.Camp.Stash.Count(ItemIds.Knife).ShouldBe(1);
    }

    [Fact]
    public void Assign_ToAFullBuilding_IsRefused()
    {
        (GameWorld world, _) = Start();
        Survivor first = TestWorlds.AddSurvivor(world, 3f, 8f);
        Survivor second = TestWorlds.AddSurvivor(world, 5f, 8f);
        Building camp = world.Camp.PlaceFinished(BuildingKind.LumberCamp, GameWorld.MainOrigin.Offset(6, 0), 0);
        PlayerWork.Assign(world, Player, first.Id, camp.Id);

        PlayerWork.Assign(world, Player, second.Id, camp.Id).ShouldBeFalse();

        second.WorkplaceId.ShouldBe(0);
    }

    [Fact]
    public void Assign_ToNoBuilding_FreesTheWorker()
    {
        (GameWorld world, _) = Start();
        Survivor worker = TestWorlds.AddSurvivor(world, 3f, 8f);
        Building camp = world.Camp.PlaceFinished(BuildingKind.LumberCamp, GameWorld.MainOrigin.Offset(6, 0), 0);
        PlayerWork.Assign(world, Player, worker.Id, camp.Id);

        PlayerWork.Assign(world, Player, worker.Id, 0).ShouldBeTrue();

        worker.WorkplaceId.ShouldBe(0);
        camp.Workers.ShouldBeEmpty();
    }

    [Fact]
    public void SetAlarm_AtACampfire_IsRefused()
    {
        (GameWorld world, _) = Start();

        PlayerWork.SetAlarm(world, Player, isRaised: true).ShouldBeFalse();

        world.Camp.IsAlarmRaised.ShouldBeFalse();
    }

    [Fact]
    public void SetRecipe_OfAHigherLevel_IsRefused()
    {
        (GameWorld world, _) = Start();
        Building workshop = world.Camp.PlaceFinished(BuildingKind.Workshop, GameWorld.MainOrigin.Offset(6, 0), 0);

        PlayerWork.SetRecipe(world, Player, workshop.Id, 1).ShouldBeTrue();
        PlayerWork.SetRecipe(world, Player, workshop.Id, 5).ShouldBeFalse();

        workshop.RecipeIndex.ShouldBe(1);
    }

    [Fact]
    public void Open_LootBoxOutOfReach_IsRefused()
    {
        (GameWorld world, Survivor body) = Start();
        LootBox box = world.Loot.Add(Containers.Crate, body.Position + new MapPoint(20f, 0f), 0f, 6, 5);

        PlayerWork.Open(world, Player, box.Id, 0).ShouldBeFalse();

        world.Players[Player].OpenBoxId.ShouldBe(0);
    }

    [Fact]
    public void Assign_AwayFromAWorkshopDuringTheWork_PutsTheInputsBackInTheStash()
    {
        (GameWorld world, _) = Start();
        Survivor worker = TestWorlds.AddSurvivor(world, 3f, 8f);
        Building workshop = world.Camp.PlaceFinished(BuildingKind.Workshop, GameWorld.MainOrigin.Offset(6, 0), 0);
        PlayerWork.Assign(world, Player, worker.Id, workshop.Id);
        world.Store(ItemIds.Scrap, 2);
        world.Store(ItemIds.Wood, 1);
        GameSimulation simulation = new(world);
        for (int tick = 0; tick < 1200 && world.Camp.Stash.Count(ItemIds.Scrap) > 0; tick++)
        {
            simulation.Step();
        }

        world.Camp.Stash.Count(ItemIds.Scrap).ShouldBe(0);

        PlayerWork.Assign(world, Player, worker.Id, 0).ShouldBeTrue();

        world.Camp.Stash.Count(ItemIds.Scrap).ShouldBe(2);
        world.Camp.Stash.Count(ItemIds.Wood).ShouldBe(1);
    }

    [Fact]
    public void Assign_AWorkerOnTheWayToTheStashWithGoods_StoresThem()
    {
        (GameWorld world, _) = Start();
        Survivor worker = TestWorlds.AddSurvivor(world, 3f, 8f);
        Building farm = world.Camp.PlaceFinished(BuildingKind.Farm, GameWorld.MainOrigin.Offset(6, 0), 0);
        PlayerWork.Assign(world, Player, worker.Id, farm.Id);
        GameSimulation simulation = new(world);
        for (int tick = 0; tick < 4000 && worker.Act != SurvivorAct.Carry; tick++)
        {
            simulation.Step();
        }

        worker.Act.ShouldBe(SurvivorAct.Carry);
        world.Camp.Stash.Count(ItemIds.Food).ShouldBe(0);

        PlayerWork.Assign(world, Player, worker.Id, 0).ShouldBeTrue();

        world.Camp.Stash.Count(ItemIds.Food).ShouldBe(2);
    }

    [Fact]
    public void Assign_ALumberjackWhoCarriesALog_PutsTheLogDown()
    {
        (GameWorld world, _) = Start();
        Survivor worker = TestWorlds.AddSurvivor(world, 3f, 8f);
        GridCell cell = GameWorld.MainOrigin.Offset(12, 12);
        WoodTree tree = world.Woods.Plant(cell, cell.Center, 0, 1f)!;
        world.Woods.Strike(tree, tree.Position + new MapPoint(1.5f, 0f), 0.9f, WoodTree.FullWood);
        world.Woods.Pass(Woodland.FallSeconds + 0.1f);
        Log log = world.Woods.Logs.First();
        world.Woods.PickUp(log, worker.Id).ShouldBeTrue();

        PlayerWork.Assign(world, Player, worker.Id, 0).ShouldBeTrue();

        world.Woods.CarriedBy(worker.Id).ShouldBeNull();
    }

    [Fact]
    public void SetPose_UpOnAFinishedWatchtower_PutsThePlayersSurvivorUp()
    {
        (GameWorld world, Survivor body) = Start();
        Building tower = world.Camp.PlaceFinished(BuildingKind.Watchtower, GameWorld.MainOrigin.Offset(6, 5), 0);

        PlayerWork.SetPose(world, Player, tower.Center, 0f, 0f, SurvivorAct.Idle, isElevated: true);

        body.IsElevated.ShouldBeTrue();
    }

    [Fact]
    public void SetPose_UpWhereNoTowerStands_KeepsThePlayersSurvivorOnTheGround()
    {
        (GameWorld world, Survivor body) = Start();

        PlayerWork.SetPose(world, Player, body.Position, 0f, 0f, SurvivorAct.Idle, isElevated: true);

        body.IsElevated.ShouldBeFalse();
    }

    [Fact]
    public void SetPose_DownFromATower_TakesThePlayersSurvivorDown()
    {
        (GameWorld world, Survivor body) = Start();
        Building tower = world.Camp.PlaceFinished(BuildingKind.Watchtower, GameWorld.MainOrigin.Offset(6, 5), 0);
        PlayerWork.SetPose(world, Player, tower.Center, 0f, 0f, SurvivorAct.Idle, isElevated: true);

        PlayerWork.SetPose(world, Player, tower.Center, 0f, 0f, SurvivorAct.Idle, isElevated: false);

        body.IsElevated.ShouldBeFalse();
    }

    private static (GameWorld World, Survivor Body) Start()
    {
        GameWorld world = TestWorlds.Empty();
        TestWorlds.AddSurvivor(world, 0f, 6f);
        world.Join(Player, "Ann");
        world.Changes.Clear();
        return (world, world.BodyOf(Player)!);
    }
}
