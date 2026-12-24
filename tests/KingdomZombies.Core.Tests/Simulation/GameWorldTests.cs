using System.Linq;
using KingdomZombies.Core.Changes;
using KingdomZombies.Core.Inventory;
using KingdomZombies.Core.Items;
using KingdomZombies.Core.Loot;
using KingdomZombies.Core.Players;
using KingdomZombies.Core.Simulation;
using KingdomZombies.Core.Survivors;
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
}
