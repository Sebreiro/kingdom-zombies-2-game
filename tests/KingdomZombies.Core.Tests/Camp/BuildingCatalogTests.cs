using System.Collections.Generic;
using System.Linq;
using KingdomZombies.Core.Camp;
using KingdomZombies.Core.Items.Catalog;
using Shouldly;
using Xunit;

namespace KingdomZombies.Core.Tests.Camp;

public sealed class BuildingCatalogTests
{
    [Fact]
    public void All_EveryKind_HasThreeLevels()
    {
        BuildingCatalog.All.Count.ShouldBe(System.Enum.GetValues<BuildingKind>().Length);
        BuildingCatalog.All.ShouldAllBe(definition => definition.Levels.Count == BuildingDefinition.MaximumLevel);
    }

    [Fact]
    public void All_EveryCostAndRecipe_NamesItemsOfTheCatalog()
    {
        IEnumerable<string> ids = BuildingCatalog.All.SelectMany(definition =>
            definition.Levels.SelectMany(level => level.Cost.Keys)
                .Concat(definition.Recipes.SelectMany(recipe => recipe.Inputs.Keys.Concat(recipe.Outputs.Keys))));

        ids.Where(id => !GameItems.Catalog.Contains(id)).ShouldBeEmpty();
    }

    [Fact]
    public void All_EveryLevel_IsStrongerThanTheOneBelow()
    {
        IEnumerable<string> weaker =
            from definition in BuildingCatalog.All
            from level in Enumerable.Range(1, 2)
            where definition.Levels[level].Health <= definition.Levels[level - 1].Health
            select definition.Name;

        weaker.ShouldBeEmpty();
    }
}
