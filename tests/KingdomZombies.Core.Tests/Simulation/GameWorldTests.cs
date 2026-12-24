using System.Linq;
using KingdomZombies.Core.Camp;
using KingdomZombies.Core.Changes;
using KingdomZombies.Core.Forest;
using KingdomZombies.Core.Geometry;
using KingdomZombies.Core.Inventory;
using KingdomZombies.Core.Items;
using KingdomZombies.Core.Loot;
using KingdomZombies.Core.Players;
using KingdomZombies.Core.Simulation;
using KingdomZombies.Core.Survivors;
using KingdomZombies.Core.Terrain;
using Shouldly;
using Xunit;

namespace KingdomZombies.Core.Tests.Simulation;

public sealed class GameWorldTests
{
    [Fact]
    public void Join_WithAFreeSurvivor_MakesThePlayerThatSurvivorWithAStarterKit()
    {
        GameWorld world = TestWorlds.Empty();
        TestWorlds.AddSurvivor(world, 0f, 8f);

        PlayerSeat seat = world.Join(1, "Ann");

        Survivor body = world.BodyOf(1)!;
        body.Id.ShouldBe(seat.SurvivorId);
        body.PlayerId.ShouldBe(1);
        body.Equipment.In(EquipmentSlot.Sidearm).ShouldNotBeNull();
    }

    [Fact]
    public void Join_WithoutAFreeSurvivor_LeavesThePlayerWaitingUntilOneArrives()
    {
        GameWorld world = TestWorlds.Empty();

        PlayerSeat seat = world.Join(1, "Ann");
        seat.SurvivorId.ShouldBe(0);
        Survivor arrival = TestWorlds.AddSurvivor(world, 0f, 8f);
        world.SeatWaiting();

        seat.SurvivorId.ShouldBe(arrival.Id);
    }

    [Fact]
    public void Bury_SurvivorOfAPlayer_MakesThePlayerAnotherSurvivorAndKeepsThePouch()
    {
        GameWorld world = TestWorlds.Empty();
        TestWorlds.AddSurvivor(world, 0f, 8f);
        world.Join(1, "Ann");
        Survivor first = world.BodyOf(1)!;
        Item pouch = world.Items.Create("pouch_small");
        first.Equipment.TryEquip(pouch, EquipmentSlot.Pouch);
        Survivor other = TestWorlds.AddSurvivor(world, 3f, 8f);

        world.Bury(first);

        world.BodyOf(1).ShouldBe(other);
        other.Equipment.In(EquipmentSlot.Pouch).ShouldBe(pouch);
        world.Survivors.Find(first.Id).ShouldBeNull();
        LootBox bag = world.Loot.Boxes.Single();
        bag.Position.ShouldBe(first.Position);
        bag.Grid.Placements.Select(placement => placement.Item.Template.Id).ShouldContain("p9", System.StringComparer.Ordinal);
    }

    [Fact]
    public void Bury_PlayerWithAPouchAndNoSurvivorLeft_LeavesThePouchWhereTheyFell()
    {
        GameWorld world = TestWorlds.Empty();
        TestWorlds.AddSurvivor(world, 0f, 8f);
        world.Join(1, "Ann");
        Survivor only = world.BodyOf(1)!;
        Item pouch = world.Items.Create("pouch_small");
        only.Equipment.TryEquip(pouch, EquipmentSlot.Pouch);

        world.Bury(only);

        world.Loot.Boxes.SelectMany(box => box.Grid.Placements).Select(placement => placement.Item).ShouldContain(pouch);
    }

    [Fact]
    public void Bury_OneOfTwoSurvivors_CountsTheLossAndKeepsTheCamp()
    {
        GameWorld world = TestWorlds.Empty();
        Survivor first = TestWorlds.AddSurvivor(world, 0f, 8f);
        TestWorlds.AddSurvivor(world, 2f, 8f);

        world.Bury(first);

        world.IsLost.ShouldBeFalse();
        world.Tally.SurvivorsLost.ShouldBe(1);
    }

    [Fact]
    public void Bury_TheLastSurvivor_LosesTheCamp()
    {
        GameWorld world = TestWorlds.Empty();
        Survivor last = TestWorlds.AddSurvivor(world, 0f, 8f);

        world.Bury(last);

        world.Changes.Events.Select(gameEvent => gameEvent.Kind).ShouldContain(GameEventKind.CampLost);
        world.IsLost.ShouldBeTrue();
        world.Tally.SurvivorsLost.ShouldBe(1);
    }

    [Fact]
    public void Leave_PlayerWithASurvivor_LetsTheSurvivorGoOnByItself()
    {
        GameWorld world = TestWorlds.Empty();
        Survivor survivor = TestWorlds.AddSurvivor(world, 0f, 8f);
        world.Join(1, "Ann");

        world.Leave(1);

        survivor.IsNpc.ShouldBeTrue();
        world.Players.ShouldBeEmpty();
    }

    [Fact]
    public void Join_TwoPlayersWithTheSameName_GivesBothAStarterKit()
    {
        GameWorld world = TestWorlds.Empty();
        TestWorlds.AddSurvivor(world, 0f, 8f);
        TestWorlds.AddSurvivor(world, 3f, 8f);

        world.Join(1, "Survivor");
        world.Join(2, "Survivor");

        world.BodyOf(1)!.Equipment.In(EquipmentSlot.Sidearm).ShouldNotBeNull();
        world.BodyOf(2)!.Equipment.In(EquipmentSlot.Sidearm).ShouldNotBeNull();
    }

    [Fact]
    public void SeatWaiting_PlayerWhoNeverHadASurvivor_GetsTheStarterKit()
    {
        GameWorld world = TestWorlds.Empty();
        world.Join(1, "Ann");
        TestWorlds.AddSurvivor(world, 0f, 8f);

        world.SeatWaiting();

        world.BodyOf(1)!.Equipment.In(EquipmentSlot.Sidearm).ShouldNotBeNull();
    }

    [Fact]
    public void SeatWaiting_PlayerWhoDied_GetsNoSecondKit()
    {
        GameWorld world = TestWorlds.Empty();
        TestWorlds.AddSurvivor(world, 0f, 8f);
        TestWorlds.AddSurvivor(world, 3f, 8f);
        world.Join(1, "Ann");
        world.Join(2, "Bob");
        world.Bury(world.BodyOf(1)!);
        Survivor arrival = TestWorlds.AddSurvivor(world, 6f, 8f);

        world.SeatWaiting();

        world.BodyOf(1).ShouldBe(arrival);
        arrival.Equipment.In(EquipmentSlot.Sidearm).ShouldBeNull();
    }

    [Fact]
    public void Join_AgainAsTheSameSurvivor_GivesNoSecondKit()
    {
        GameWorld world = TestWorlds.Empty();
        Survivor only = TestWorlds.AddSurvivor(world, 0f, 8f);
        world.Join(1, "Ann");
        only.Equipment.Unequip(EquipmentSlot.Sidearm);
        world.Leave(1);

        world.Join(2, "Ann");

        world.BodyOf(2).ShouldBe(only);
        only.Equipment.In(EquipmentSlot.Sidearm).ShouldBeNull();
    }

    [Fact]
    public void Leave_PlayerWhoCarriesALog_PutsTheLogDown()
    {
        GameWorld world = TestWorlds.Empty();
        Survivor survivor = TestWorlds.AddSurvivor(world, 0f, 8f);
        world.Join(1, "Ann");
        GridCell cell = GameWorld.MainOrigin.Offset(12, 12);
        WoodTree tree = world.Woods.Plant(cell, cell.Center, 0, 1f)!;
        world.Woods.Strike(tree, tree.Position + new MapPoint(1.5f, 0f), 0.9f, WoodTree.FullWood);
        world.Woods.Pass(Woodland.FallSeconds + 0.1f);
        Log log = world.Woods.Logs.First();
        world.Woods.PickUp(log, survivor.Id).ShouldBeTrue();

        world.Leave(1);

        world.Woods.CarriedBy(survivor.Id).ShouldBeNull();
        log.Position.ShouldBe(survivor.Position);
    }

    [Fact]
    public void Bury_AWorker_MarksTheirBuildingAsChanged()
    {
        GameWorld world = TestWorlds.Empty();
        Survivor worker = TestWorlds.AddSurvivor(world, 0f, 8f);
        TestWorlds.AddSurvivor(world, 3f, 8f);
        Building farm = TestWorlds.AddWorkplace(world, BuildingKind.Farm, 5, 4, worker);
        world.Changes.Clear();

        world.Bury(worker);

        farm.Workers.ShouldBeEmpty();
        world.Changes.Buildings.ShouldContain(farm.Id);
    }

    [Fact]
    public void Join_AsASurvivorWithWork_FreesTheirPlaceInTheBuilding()
    {
        GameWorld world = TestWorlds.Empty();
        Survivor worker = TestWorlds.AddSurvivor(world, 0f, 8f);
        Building farm = TestWorlds.AddWorkplace(world, BuildingKind.Farm, 5, 4, worker);
        world.Changes.Clear();

        world.Join(1, "Ann");

        worker.WorkplaceId.ShouldBe(0);
        farm.Workers.ShouldBeEmpty();
        world.Changes.Buildings.ShouldContain(farm.Id);
    }

    [Fact]
    public void Join_AsAGuardWhoStandsOnATower_StartsOnTheGroundBesideIt()
    {
        GameWorld world = TestWorlds.Empty();
        Survivor guard = TestWorlds.AddSurvivor(world, 0f, 8f);
        Building tower = TestWorlds.AddWorkplace(world, BuildingKind.Watchtower, 6, 5, guard);
        guard.Position = tower.Center;
        guard.IsElevated = true;

        world.Join(1, "Ann");

        guard.IsElevated.ShouldBeFalse();
        world.Map.IsOpenTo(GridCell.At(guard.Position), Walker.Survivor).ShouldBeTrue();
    }

    [Fact]
    public void Bury_PlayerWithAPouchBesideAnOlderBag_MarksTheBagAsChanged()
    {
        GameWorld world = TestWorlds.Empty();
        Survivor only = TestWorlds.AddSurvivor(world, 0f, 8f);
        world.Join(1, "Ann");
        Item pouch = world.Items.Create("pouch_small");
        only.Equipment.TryEquip(pouch, EquipmentSlot.Pouch);
        LootBox older = world.Loot.PileAt(only.Position);
        older.Grid.TryAdd(world.Items.Create("bandage"));
        world.Changes.Clear();

        world.Bury(only);

        LootBox holder = world.Loot.Boxes.Single(box => box.Grid.Placements.Any(placement => placement.Item == pouch));
        world.Changes.LootBoxes.ShouldContain(holder.Id);
    }
}
