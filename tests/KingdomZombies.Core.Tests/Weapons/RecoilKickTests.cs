using KingdomZombies.Core.Items;
using KingdomZombies.Core.Items.Catalog;
using KingdomZombies.Core.Weapons;
using Shouldly;
using Xunit;

namespace KingdomZombies.Core.Tests.Weapons;

public sealed class RecoilKickTests
{
    private readonly ItemFactory _factory = new(GameItems.Catalog, new IdSource());

    [Fact]
    public void Of_RealRifles_TheLargerCartridgeKicksHarder()
    {
        float marksman = KickOf("m110").Climb;
        float large = KickOf("akm").Climb;
        float small = KickOf("ak74").Climb;

        marksman.ShouldBeGreaterThan(large);
        large.ShouldBeGreaterThan(small);
        small.ShouldBeGreaterThan(0f);
    }

    [Fact]
    public void Of_Pistol_FlipsInTheHandsMoreThanARifle()
    {
        RecoilKick pistol = KickOf("p9");
        RecoilKick rifle = KickOf("akm");

        pistol.Flip.ShouldBeGreaterThan(rifle.Flip);
        rifle.Push.ShouldBeGreaterThan(pistol.Push);
    }

    [Fact]
    public void Of_AkPattern_PullsToTheRightMoreThanTheArPattern()
    {
        KickOf("akm").Lean.ShouldBeGreaterThan(KickOf("m4").Lean);
    }

    [Fact]
    public void Of_AimedOrSteady_KicksLess()
    {
        float loose = KickOf("akm").Climb;

        KickOf("akm", isAimed: true).Climb.ShouldBeLessThan(loose);
        KickOf("akm", steadiness: 1.7f).Climb.ShouldBe(loose / 1.7f, 0.0001f);
    }

    [Fact]
    public void Of_HeavierWeapon_KicksLess()
    {
        Item gun = _factory.Build(WeaponBuilds.Of("akm"));
        WeaponNumbers numbers = WeaponAssembly.Measure(gun);
        AmmoSpec round = GameItems.Catalog["762x39_fmj"].Ammo!;

        var light = RecoilKick.Of(gun.Template.Weapon!, numbers, round, 1f, isAimed: false);
        var heavy = RecoilKick.Of(gun.Template.Weapon!, numbers with { Weight = numbers.Weight * 1.4f }, round, 1f, isAimed: false);

        heavy.Climb.ShouldBeLessThan(light.Climb);
        heavy.Push.ShouldBeLessThan(light.Push);
    }

    [Fact]
    public void Of_HotterRound_KicksHarder()
    {
        KickOf("akm", round: "762x39_ap").Climb.ShouldBeGreaterThan(KickOf("akm").Climb);
    }

    private RecoilKick KickOf(string weapon, float steadiness = 1f, bool isAimed = false, string? round = null)
    {
        Item gun = _factory.Build(WeaponBuilds.Of(weapon));
        AmmoSpec ammo = round is null ? gun.Chambered!.Ammo! : GameItems.Catalog[round].Ammo!;
        return RecoilKick.Of(gun.Template.Weapon!, WeaponAssembly.Measure(gun), ammo, steadiness, isAimed);
    }
}
