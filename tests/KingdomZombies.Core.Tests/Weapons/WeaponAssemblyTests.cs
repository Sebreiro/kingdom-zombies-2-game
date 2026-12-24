using KingdomZombies.Core.Items;
using KingdomZombies.Core.Weapons;
using Shouldly;
using Xunit;

namespace KingdomZombies.Core.Tests.Weapons;

public sealed class WeaponAssemblyTests
{
    private readonly ItemFactory _factory = TestItems.Factory();

    [Fact]
    public void Fits_PartWithTheSlotsFitting_Fits()
    {
        Item rifle = _factory.Create(TestItems.Rifle);

        WeaponAssembly.Fits(rifle, "muzzle", _factory.Create(TestItems.Brake)).ShouldBeTrue();
        WeaponAssembly.Fits(rifle, "muzzle", _factory.Create(TestItems.Magazine)).ShouldBeFalse();
    }

    [Fact]
    public void Fits_SlotTaken_DoesNotFit()
    {
        Item rifle = _factory.Create(TestItems.Rifle);
        rifle.SetPart("muzzle", _factory.Create(TestItems.Brake));

        WeaponAssembly.Fits(rifle, "muzzle", _factory.Create(TestItems.Brake)).ShouldBeFalse();
    }

    [Fact]
    public void Measure_RequiredSlotEmpty_IsIncomplete()
    {
        Item rifle = _factory.Create(TestItems.Rifle);

        WeaponAssembly.Measure(rifle).IsComplete.ShouldBeFalse();
    }

    [Fact]
    public void Measure_WithBrake_ChangesTheNumbers()
    {
        Item rifle = _factory.Build(new ItemBlueprint(TestItems.Rifle).With("muzzle", TestItems.Brake));

        WeaponNumbers numbers = WeaponAssembly.Measure(rifle);

        numbers.IsComplete.ShouldBeTrue();
        numbers.RecoilVertical.ShouldBe(90f, 0.001f);
        numbers.Ergonomics.ShouldBe(48f);
        numbers.HearingDistance.ShouldBe(WeaponAssembly.BaseHearingDistance * 1.2f, 0.001f);
        numbers.Weight.ShouldBe(3.1f, 0.001f);
    }
}
