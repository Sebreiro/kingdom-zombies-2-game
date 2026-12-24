using KingdomZombies.Core.Health;
using KingdomZombies.Core.Items;
using Shouldly;
using Xunit;

namespace KingdomZombies.Core.Tests.Health;

public sealed class TreatmentTests
{
    private readonly ItemFactory _factory = TestItems.Factory();

    [Fact]
    public void Apply_BandageOnLightBleeding_StopsItAndIsUsedUp()
    {
        BodyHealth health = new();
        health.Bleed(BodyPart.LeftArm, BleedLevel.Light);
        Item bandage = _factory.Create(TestItems.Bandage);

        Treatment.Apply(health, bandage, BodyPart.LeftArm).ShouldBeTrue();

        health.Bleeding(BodyPart.LeftArm).ShouldBe(BleedLevel.None);
        bandage.Charges.ShouldBe(0f);
    }

    [Fact]
    public void Apply_BandageOnHeavyBleeding_DoesNothing()
    {
        BodyHealth health = new();
        health.Bleed(BodyPart.LeftArm, BleedLevel.Heavy);
        Item bandage = _factory.Create(TestItems.Bandage);

        Treatment.Apply(health, bandage, BodyPart.LeftArm).ShouldBeFalse();

        health.Bleeding(BodyPart.LeftArm).ShouldBe(BleedLevel.Heavy);
    }

    [Fact]
    public void Apply_KitOnWoundedPart_HealsUpToItsUseAndPaysInCharges()
    {
        BodyHealth health = new();
        health.Damage(BodyPart.Thorax, 60f);
        Item kit = _factory.Create(TestItems.Kit);

        Treatment.Apply(health, kit, BodyPart.Thorax).ShouldBeTrue();

        health.Current(BodyPart.Thorax).ShouldBe(health.Maximum(BodyPart.Thorax) - 20f);
        kit.Charges.ShouldBe(60f);
    }

    [Fact]
    public void MostUrgent_OneBleedingPart_PicksIt()
    {
        BodyHealth health = new();
        health.Damage(BodyPart.Thorax, 50f);
        health.Bleed(BodyPart.RightLeg, BleedLevel.Light);

        BodyPart part = Treatment.MostUrgent(health, TestItems.Catalog[TestItems.Kit].Medical!);

        part.ShouldBe(BodyPart.RightLeg);
    }
}
