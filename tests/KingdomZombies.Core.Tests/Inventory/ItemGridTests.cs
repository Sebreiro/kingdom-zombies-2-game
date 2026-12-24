using KingdomZombies.Core.Inventory;
using KingdomZombies.Core.Items;
using Shouldly;
using Xunit;

namespace KingdomZombies.Core.Tests.Inventory;

public sealed class ItemGridTests
{
    private readonly ItemFactory _factory = TestItems.Factory();

    [Fact]
    public void TryPlace_CellsTaken_Refuses()
    {
        ItemGrid grid = new(5, 3);
        grid.TryPlace(_factory.Create(TestItems.Rifle), 0, 0, isRotated: false).ShouldBeTrue();

        bool placed = grid.TryPlace(_factory.Create(TestItems.Magazine), 3, 0, isRotated: false);

        placed.ShouldBeFalse();
    }

    [Fact]
    public void TryPlace_OutsideTheBlock_Refuses()
    {
        ItemGrid grid = new(3, 3);

        grid.TryPlace(_factory.Create(TestItems.Rifle), 0, 0, isRotated: false).ShouldBeFalse();
    }

    [Fact]
    public void TryAdd_OnlyFitsTurned_PlacesItTurned()
    {
        ItemGrid grid = new(2, 4);
        Item rifle = _factory.Create(TestItems.Rifle);

        grid.TryAdd(rifle).ShouldBeTrue();

        grid.Find(rifle)!.IsRotated.ShouldBeTrue();
    }

    [Fact]
    public void TryAdd_SameTemplateWithRoom_TopsUpTheStack()
    {
        ItemGrid grid = new(2, 2);
        Item first = _factory.Create(TestItems.Wood, 30);
        grid.TryAdd(first);

        grid.TryAdd(_factory.Create(TestItems.Wood, 30)).ShouldBeTrue();

        first.Count.ShouldBe(50);
        grid.Count(TestItems.Wood).ShouldBe(60);
        grid.Placements.Count.ShouldBe(2);
    }

    [Fact]
    public void TryAdd_BlockFull_LeavesPiecesInTheItem()
    {
        ItemGrid grid = new(1, 1);
        grid.TryAdd(_factory.Create(TestItems.Wood, 40));
        Item more = _factory.Create(TestItems.Wood, 30);

        grid.TryAdd(more).ShouldBeFalse();

        more.Count.ShouldBe(20);
    }

    [Fact]
    public void Take_MoreThanOneStack_EmptiesStacksInOrder()
    {
        ItemGrid grid = new(3, 1);
        grid.TryAdd(_factory.Create(TestItems.Wood, 50));
        grid.TryAdd(_factory.Create(TestItems.Wood, 20));

        int taken = grid.Take(TestItems.Wood, 60);

        taken.ShouldBe(60);
        grid.Count(TestItems.Wood).ShouldBe(10);
        grid.Placements.Count.ShouldBe(1);
    }
}
