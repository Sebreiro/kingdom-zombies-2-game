using System.Linq;
using KingdomZombies.Core.Camp;
using KingdomZombies.Core.Loot;
using KingdomZombies.Core.Simulation;
using KingdomZombies.Core.Terrain;
using Shouldly;
using Xunit;

namespace KingdomZombies.Core.Tests.Simulation;

public sealed class WorldGeneratorTests
{
    [Fact]
    public void Generate_StartsWithACampfireThreeTentsAndSixSurvivors()
    {
        GameWorld world = WorldGenerator.Generate(7);

        world.Camp.MainLevel.ShouldBe(1);
        world.Camp.Buildings.Count(building => building.Kind == BuildingKind.Tent).ShouldBe(3);
        world.Survivors.Count.ShouldBe(CampStart.Population);
        world.Camp.Beds.ShouldBe(CampStart.Population);
        world.Clock.IsNight.ShouldBeFalse();
        world.Changes.IsEmpty.ShouldBeTrue();
    }

    [Fact]
    public void Generate_PutsALoadedRifleOfEachFamilyAndRoundsIntoTheStash()
    {
        GameWorld world = WorldGenerator.Generate(7);

        string[] rifles = [.. world.Camp.Stash.Tabs
            .SelectMany(tab => tab.Placements)
            .Where(placement => placement.Item.Template.Weapon is not null && placement.Item.Chambered is not null)
            .Select(placement => placement.Item.Template.Id)];
        rifles.ShouldBe(["akm", "m4"], ignoreOrder: true);
        world.Camp.Stash.Count("762x39_fmj").ShouldBe(60);
        world.Camp.Stash.Count("556x45_fmj").ShouldBe(60);
    }

    [Fact]
    public void Generate_PutsForestRuinsAndFilledContainersOnTheMap()
    {
        GameWorld world = WorldGenerator.Generate(7);

        world.Woods.Trees.Count.ShouldBeInRange(1200, 4500);
        world.Loot.Sites.Count.ShouldBeGreaterThanOrEqualTo(14);
        world.Loot.Sites.Select(site => site.Kind).Distinct(System.StringComparer.Ordinal).Count().ShouldBe(11);
        world.Loot.Boxes.Count.ShouldBeGreaterThan(30);
        world.Loot.Boxes.Count(box => !box.Grid.IsEmpty).ShouldBeGreaterThan(30);
        world.Horde.Count.ShouldBeGreaterThan(15);
        world.Rocks.Count.ShouldBeGreaterThan(80);
    }

    [Fact]
    public void Generate_KeepsTheGroundAroundTheCampClear()
    {
        GameWorld world = WorldGenerator.Generate(7);

        world.Woods.Trees.ShouldAllBe(tree => tree.Position.DistanceTo(world.Camp.Main.Center) >= 20f);
        world.Loot.Sites.ShouldAllBe(site => site.Center.DistanceTo(world.Camp.Main.Center) >= 35f);
        world.Horde.All.ShouldAllBe(zombie => zombie.Position.DistanceTo(world.Camp.Main.Center) >= 30f);
    }

    [Fact]
    public void Generate_TheSameSeed_MakesTheSameWorld()
    {
        GameWorld first = WorldGenerator.Generate(42);
        GameWorld second = WorldGenerator.Generate(42);

        second.Woods.Trees.Select(tree => tree.Position).ShouldBe(first.Woods.Trees.Select(tree => tree.Position));
        second.Loot.Sites.Select(site => (site.Kind, site.Origin)).ShouldBe(first.Loot.Sites.Select(site => (site.Kind, site.Origin)));
        second.Loot.Boxes.Select(BoxContents).ShouldBe(first.Loot.Boxes.Select(BoxContents));
    }

    [Fact]
    public void Generate_EveryRuinCell_IsMarkedOnTheMap()
    {
        GameWorld world = WorldGenerator.Generate(7);
        RuinSite site = world.Loot.Sites[0];

        world.Map.UseAt(site.Origin).ShouldBe(CellUse.Ruin);
        world.Map.UseAt(site.Origin.Offset(site.Width - 1, site.Depth - 1)).ShouldBe(CellUse.Ruin);
        world.Map.OwnerAt(site.Origin).ShouldBe(site.Id);
    }

    private static string BoxContents(LootBox box)
    {
        return box.Kind + ":" + string.Join(',', box.Grid.Placements.Select(placement => $"{placement.Item.Template.Id}x{placement.Item.Count}"));
    }
}
