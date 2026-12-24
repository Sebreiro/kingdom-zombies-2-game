using KingdomZombies.Core.Items;
using KingdomZombies.Core.Items.Catalog;
using KingdomZombies.Core.Weapons;
using Shouldly;
using Xunit;

namespace KingdomZombies.Core.Tests.Weapons;

public sealed class HandlingTimesTests
{
    private readonly ItemFactory _factory = new(GameItems.Catalog, new IdSource());

    [Fact]
    public void ReloadSeconds_EmptyChamber_TakesLonger()
    {
        Item gun = Gun("akm");
        float quick = HandlingTimes.ReloadSeconds(gun);
        gun.Chambered = null;

        HandlingTimes.ReloadSeconds(gun).ShouldBeGreaterThan(quick);
    }

    [Fact]
    public void ReloadSeconds_PistolDrumAndRifle_TheHeavierMagazineTakesLonger()
    {
        float pistol = HandlingTimes.ReloadSeconds(Gun("p9"));
        float rifle = HandlingTimes.ReloadSeconds(Gun("akm"));
        float drum = HandlingTimes.ReloadSeconds(Gun("rpk"));

        rifle.ShouldBeGreaterThan(pistol);
        drum.ShouldBeGreaterThan(rifle);
    }

    [Fact]
    public void DrawSeconds_HandierWeapon_ComesUpFaster()
    {
        HandlingTimes.DrawSeconds(Gun("m4cqb")).ShouldBeLessThan(HandlingTimes.DrawSeconds(Gun("rpk")));
    }

    [Fact]
    public void DrawSeconds_NothingOrAHandWeapon_IsShort()
    {
        HandlingTimes.DrawSeconds(null).ShouldBeInRange(0.3f, 1f);
        HandlingTimes.DrawSeconds(_factory.Create(ItemIds.Axe)).ShouldBeInRange(0.3f, 1f);
    }

    private Item Gun(string id)
    {
        return _factory.Build(WeaponBuilds.Of(id));
    }
}
