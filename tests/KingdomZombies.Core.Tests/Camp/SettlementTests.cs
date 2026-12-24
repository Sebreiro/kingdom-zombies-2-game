using KingdomZombies.Core.Camp;
using KingdomZombies.Core.Geometry;
using KingdomZombies.Core.Items.Catalog;
using KingdomZombies.Core.Simulation;
using KingdomZombies.Core.Terrain;
using Shouldly;
using Xunit;

namespace KingdomZombies.Core.Tests.Camp;

public sealed class SettlementTests
{
    private static readonly GridCell _spot = GameWorld.MainOrigin.Offset(6, 0);

    [Fact]
    public void Place_WithTheCostInTheStash_PaysAndPutsASiteOnTheMap()
    {
        GameWorld world = TestWorlds.Empty();
        world.Store(ItemIds.Wood, 20);
        world.Store(ItemIds.Cloth, 6);

        Building? tent = world.Camp.Place(BuildingKind.Tent, _spot, 0);

        tent.ShouldNotBeNull();
        tent.IsBuilt.ShouldBeFalse();
        world.Camp.Stash.Count(ItemIds.Wood).ShouldBe(10);
        world.Camp.Stash.Count(ItemIds.Cloth).ShouldBe(0);
        world.Map.UseAt(_spot.Offset(1, 1)).ShouldBe(CellUse.Building);
        world.Camp.Beds.ShouldBe(0);
    }

    [Fact]
    public void Check_WithoutTheCost_SaysCannotAfford()
    {
        GameWorld world = TestWorlds.Empty();

        world.Camp.Check(BuildingKind.Tent, _spot, 0).ShouldBe(PlacementProblem.CannotAfford);
    }

    [Fact]
    public void Check_KindOfAHigherMainLevel_SaysMainLevelTooLow()
    {
        GameWorld world = TestWorlds.Empty();
        world.Store(ItemIds.Wood, 100);
        world.Store(ItemIds.Scrap, 100);

        world.Camp.Check(BuildingKind.Workshop, _spot, 0).ShouldBe(PlacementProblem.MainLevelTooLow);
    }

    [Fact]
    public void Check_OnTheMainBuilding_SaysGroundTaken()
    {
        GameWorld world = TestWorlds.Empty();
        world.Store(ItemIds.Wood, 100);

        world.Camp.Check(BuildingKind.Wall, GameWorld.MainOrigin, 0).ShouldBe(PlacementProblem.GroundTaken);
    }

    [Fact]
    public void AddWork_ForTheWholeBuildTime_FinishesTheBuilding()
    {
        GameWorld world = TestWorlds.Empty();
        world.Store(ItemIds.Wood, 20);
        world.Store(ItemIds.Cloth, 6);
        Building tent = world.Camp.Place(BuildingKind.Tent, _spot, 0)!;

        world.Camp.AddWork(tent, tent.Stats.BuildSeconds);

        tent.IsBuilt.ShouldBeTrue();
        tent.Health.ShouldBe(tent.Stats.Health);
        world.Camp.Beds.ShouldBe(2);
    }

    [Fact]
    public void CheckUpgrade_BuildingAtTheMainLevel_SaysMainLevelTooLow()
    {
        GameWorld world = TestWorlds.Empty();
        world.Store(ItemIds.Wood, 200);
        world.Store(ItemIds.Scrap, 200);
        Building tent = world.Camp.PlaceFinished(BuildingKind.Tent, _spot, 0);

        world.Camp.CheckUpgrade(tent).ShouldBe(PlacementProblem.MainLevelTooLow);
    }

    [Fact]
    public void Upgrade_OfTheMainBuilding_RaisesItsLevelWhenTheWorkIsDone()
    {
        GameWorld world = TestWorlds.Empty();
        world.Store(ItemIds.Wood, 60);
        world.Store(ItemIds.Scrap, 20);
        world.Store(ItemIds.Cloth, 10);

        world.Camp.Upgrade(world.Camp.Main).ShouldBeTrue();
        world.Camp.AddWork(world.Camp.Main, 90f);

        world.Camp.MainLevel.ShouldBe(2);
        world.Camp.Check(BuildingKind.Workshop, _spot, 0).ShouldBe(PlacementProblem.CannotAfford);
    }

    [Fact]
    public void Damage_ToNothing_RemovesTheBuildingAndFreesItsCells()
    {
        GameWorld world = TestWorlds.Empty();
        Building wall = world.Camp.PlaceFinished(BuildingKind.Wall, _spot, 0);

        world.Camp.Damage(wall, 10_000f);

        world.Camp.Find(wall.Id).ShouldBeNull();
        world.Map.UseAt(_spot).ShouldBe(CellUse.Free);
    }

    [Fact]
    public void Damage_ToTheMainBuilding_NeverRemovesIt()
    {
        GameWorld world = TestWorlds.Empty();

        world.Camp.Damage(world.Camp.Main, 100_000f);

        world.Camp.Find(world.Camp.Main.Id).ShouldNotBeNull();
    }

    [Fact]
    public void Demolish_ReturnsHalfOfTheCost()
    {
        GameWorld world = TestWorlds.Empty();
        Building tent = world.Camp.PlaceFinished(BuildingKind.Tent, _spot, 0);

        world.Camp.Demolish(tent, world.Items).ShouldBeTrue();

        world.Camp.Stash.Count(ItemIds.Wood).ShouldBe(5);
        world.Camp.Stash.Count(ItemIds.Cloth).ShouldBe(3);
    }
}
