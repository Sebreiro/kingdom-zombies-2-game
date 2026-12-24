using KingdomZombies.Core.Inventory;
using KingdomZombies.Core.Items;
using KingdomZombies.Core.Items.Catalog;
using KingdomZombies.Core.Players;
using KingdomZombies.Core.Weapons;
using Shouldly;
using Xunit;

namespace KingdomZombies.Core.Tests.Players;

public sealed class ReloadingTests
{
    private readonly ItemFactory _factory = new(GameItems.Catalog, new IdSource());
    private readonly Equipment _equipment = new();
    private readonly Item _gun;

    public ReloadingTests()
    {
        _gun = _factory.Build(WeaponBuilds.Of("p9"));
        _equipment.TryEquip(_gun, EquipmentSlot.Sidearm);
    }

    [Fact]
    public void IsPossible_FullWeaponAndNothingCarried_IsNot()
    {
        Reloading.IsPossible(_equipment, _gun).ShouldBeFalse();
        Reloading.SpareFor(_equipment, _gun).ShouldBeNull();
    }

    [Fact]
    public void SpareFor_TwoSpares_IsTheFullerOne()
    {
        Empty(_gun, 5);
        Item half = Magazine(7);
        Item full = Magazine(15);
        _equipment.Pockets.TryAdd(half);
        _equipment.Pockets.TryAdd(full);

        Reloading.SpareFor(_equipment, _gun)!.Value.Item.ShouldBeSameAs(full);
        Reloading.IsPossible(_equipment, _gun).ShouldBeTrue();
    }

    [Fact]
    public void IsPossible_SpareWithFewerRounds_IsNot()
    {
        _equipment.Pockets.TryAdd(Magazine(3));

        Reloading.IsPossible(_equipment, _gun).ShouldBeFalse();
    }

    [Fact]
    public void IsPossible_LooseRoundsAndRoomInTheMagazine_Is()
    {
        _equipment.Pockets.TryAdd(_factory.Create("9x19_fmj", 20));
        Reloading.IsPossible(_equipment, _gun).ShouldBeFalse();

        Empty(_gun, 1);

        Reloading.IsPossible(_equipment, _gun).ShouldBeTrue();
    }

    [Fact]
    public void IsPossible_RoundsOfAnotherCartridge_IsNot()
    {
        Empty(_gun, 5);
        _equipment.Pockets.TryAdd(_factory.Create("762x39_fmj", 20));

        Reloading.IsPossible(_equipment, _gun).ShouldBeFalse();
    }

    [Fact]
    public void IsPossible_EmptyChamberOverALoadedMagazine_Is()
    {
        _gun.Chambered = null;

        Reloading.IsPossible(_equipment, _gun).ShouldBeTrue();
    }

    private static void Empty(Item gun, int rounds)
    {
        for (int index = 0; index < rounds; index++)
        {
            WeaponAssembly.MagazineOf(gun)!.PopRound();
        }
    }

    private Item Magazine(int rounds)
    {
        Item magazine = _factory.Create("p9_mag_15");
        for (int index = 0; index < rounds; index++)
        {
            magazine.PushRound(GameItems.Catalog["9x19_fmj"]);
        }

        return magazine;
    }
}
