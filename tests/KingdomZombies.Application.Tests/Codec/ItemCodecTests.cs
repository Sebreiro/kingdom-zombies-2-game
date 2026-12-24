using System.Linq;
using KingdomZombies.Application.Codec;
using KingdomZombies.Application.Messages;
using KingdomZombies.Core.Inventory;
using KingdomZombies.Core.Items;
using KingdomZombies.Core.Items.Catalog;
using KingdomZombies.Core.Weapons;
using Shouldly;
using Xunit;

namespace KingdomZombies.Application.Tests.Codec;

public sealed class ItemCodecTests
{
    private readonly ItemFactory _factory = new(GameItems.Catalog, new IdSource());

    [Fact]
    public void ToItem_ALoadedRifle_KeepsItsPartsRoundsAndNumbers()
    {
        Item rifle = _factory.Build(WeaponBuilds.Of("ak74m"));
        rifle.Durability = 61f;
        rifle.IsJammed = true;

        var copy = ItemCodec.ToItem(ItemCodec.ToData(rifle), GameItems.Catalog);

        copy.Id.ShouldBe(rifle.Id);
        copy.Durability.ShouldBe(61f);
        copy.IsJammed.ShouldBeTrue();
        copy.Chambered.ShouldBe(rifle.Chambered);
        WeaponAssembly.PartsOf(copy).Select(part => part.Template.Id).ShouldBe(WeaponAssembly.PartsOf(rifle).Select(part => part.Template.Id));
        WeaponAssembly.MagazineOf(copy)!.Rounds.ShouldBe(WeaponAssembly.MagazineOf(rifle)!.Rounds);
        WeaponAssembly.Measure(copy).ShouldBe(WeaponAssembly.Measure(rifle));
    }

    [Fact]
    public void ToData_AMagazineOfOneKindOfRound_WritesOneRun()
    {
        Item rifle = _factory.Build(WeaponBuilds.Of("akm"));

        ItemData magazine = ItemCodec.ToData(WeaponAssembly.MagazineOf(rifle)!);

        magazine.Rounds.Count.ShouldBe(1);
        magazine.Rounds[0].Count.ShouldBe(30);
    }

    [Fact]
    public void ToGrid_ABackpackWithThingsInside_KeepsThemInPlace()
    {
        ItemGrid grid = new(10, 12);
        Item pack = _factory.Create("pack_day");
        pack.Grids[0].TryPlace(_factory.Create(ItemIds.Bandage, 2), 1, 1, false);
        grid.TryPlace(pack, 2, 3, false);

        ItemGrid copy = ItemCodec.ToGrid(ItemCodec.ToData(grid), GameItems.Catalog);

        GridPlacement placed = copy.Placements.Single();
        (placed.X, placed.Y).ShouldBe((2, 3));
        placed.Item.Grids[0].At(1, 1)!.Item.Count.ShouldBe(2);
    }
}
