using System.Linq;
using KingdomZombies.Core.Items;
using KingdomZombies.Core.Items.Catalog;
using KingdomZombies.Core.Simulation;
using KingdomZombies.Core.Weapons;
using Shouldly;
using Xunit;

namespace KingdomZombies.Core.Tests.Simulation;

public sealed class CampStockTests
{
    [Fact]
    public void Fill_ANewCamp_HoldsAtLeastFiveOfEveryItemThereIs()
    {
        GameWorld world = WorldGenerator.Generate(7);

        GameItems.Catalog.All.Where(template => world.Camp.Stash.Count(template.Id) < 5).Select(template => template.Id).ShouldBeEmpty();
    }

    [Fact]
    public void Fill_Ammunition_ComesInFiveFullStacksOfEachRound()
    {
        GameWorld world = WorldGenerator.Generate(7);

        GameItems.Catalog.All.Where(template => template.Ammo is not null)
            .ShouldAllBe(round => world.Camp.Stash.Count(round.Id) == CampStock.LeastOfEach * round.MaxStack);
    }

    [Fact]
    public void Fill_Firearms_AreCompleteAndLoaded()
    {
        GameWorld world = WorldGenerator.Generate(7);

        Item[] firearms = [.. Stored(world).Where(item => item.Template.Weapon is not null)];
        firearms.Length.ShouldBe(CampStock.LeastOfEach * WeaponBuilds.Ids.Count);
        firearms.ShouldAllBe(gun => gun.Chambered != null && WeaponAssembly.Measure(gun).IsComplete);
    }

    [Fact]
    public void Fill_Items_KeepsWeaponsAndSuppliesInTabsOfTheirOwn()
    {
        GameWorld world = WorldGenerator.Generate(7);

        world.Camp.Stash.Tabs[0].Count(ItemIds.Wood).ShouldBeGreaterThan(0);
        world.Camp.Stash.Tabs
            .Where(tab => tab.Placements.Any(placement => placement.Item.Template.Weapon is not null))
            .ShouldAllBe(tab => tab.Placements.All(placement => placement.Item.Template.Weapon != null));
    }

    private static Item[] Stored(GameWorld world)
    {
        return [.. world.Camp.Stash.Tabs.SelectMany(tab => tab.Placements).Select(placement => placement.Item)];
    }
}
