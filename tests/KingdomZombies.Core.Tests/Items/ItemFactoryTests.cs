using KingdomZombies.Core.Items;
using Shouldly;
using Xunit;

namespace KingdomZombies.Core.Tests.Items;

public sealed class ItemFactoryTests
{
    private readonly ItemFactory _factory = TestItems.Factory();

    [Fact]
    public void Create_TwoItems_HaveDifferentNumbers()
    {
        Item first = _factory.Create(TestItems.Wood);
        Item second = _factory.Create(TestItems.Wood);

        first.Id.ShouldNotBe(second.Id);
    }

    [Fact]
    public void Build_BackpackWithContents_StoresThemInside()
    {
        ItemBlueprint blueprint = new(TestItems.Backpack)
        {
            Contents = [new ItemBlueprint(TestItems.Wood) { Count = 5 }, new ItemBlueprint(TestItems.Bandage)],
        };

        Item backpack = _factory.Build(blueprint);

        backpack.Grids[0].Placements.Count.ShouldBe(2);
        backpack.Grids[0].Count(TestItems.Wood).ShouldBe(5);
    }

    [Fact]
    public void Build_MagazineWithRounds_IsFull()
    {
        Item magazine = _factory.Build(new ItemBlueprint(TestItems.Magazine) { Rounds = TestItems.Round });

        magazine.Rounds.Count.ShouldBe(3);
    }

    [Fact]
    public void Split_PartOfAStack_LeavesTheRest()
    {
        Item stack = _factory.Create(TestItems.Wood, 30);

        Item part = _factory.Split(stack, 12);

        part.Count.ShouldBe(12);
        stack.Count.ShouldBe(18);
    }
}
