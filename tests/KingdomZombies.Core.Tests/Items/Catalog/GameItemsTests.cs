using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using KingdomZombies.Core.Items.Catalog;
using Shouldly;
using Xunit;

namespace KingdomZombies.Core.Tests.Items.Catalog;

public sealed class GameItemsTests
{
    [Fact]
    public void Catalog_EverySlot_HasAtLeastOnePartThatFits()
    {
        HashSet<string> fittings = [.. GameItems.Catalog.All
            .Where(template => template.Part is not null)
            .SelectMany(template => template.Part!.Fittings)];

        IEnumerable<string> empty =
            from template in GameItems.Catalog.All
            from slot in template.Slots
            where !slot.Accepts.Any(fittings.Contains)
            select $"{template.Id}.{slot.Id}";

        empty.ShouldBeEmpty();
    }

    [Fact]
    public void Catalog_EveryNamedItemId_Exists()
    {
        IEnumerable<string> missing = typeof(ItemIds)
            .GetFields(BindingFlags.Public | BindingFlags.Static)
            .Select(field => (string)field.GetRawConstantValue()!)
            .Where(id => !GameItems.Catalog.Contains(id));

        missing.ShouldBeEmpty();
    }

    [Fact]
    public void Catalog_EveryMagazine_HasRoundsOfItsCartridge()
    {
        HashSet<string> calibers = [.. GameItems.Catalog.All
            .Where(template => template.Ammo is not null)
            .Select(template => template.Ammo!.Caliber)];

        IEnumerable<string> orphans = GameItems.Catalog.All
            .Where(template => template.Magazine is not null && !calibers.Contains(template.Magazine.Caliber))
            .Select(template => template.Id);

        orphans.ShouldBeEmpty();
    }

    [Fact]
    public void Catalog_EveryItem_FitsInAStashTab()
    {
        IEnumerable<string> oversized = GameItems.Catalog.All
            .Where(template => template.Width > 10 || template.Height > 10 || template.Width < 1 || template.Height < 1)
            .Select(template => template.Id);

        oversized.ShouldBeEmpty();
    }
}
