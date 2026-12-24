using KingdomZombies.Core.Inventory;
using KingdomZombies.Core.Items;
using Shouldly;
using Xunit;

namespace KingdomZombies.Core.Tests.Inventory;

public sealed class EquipmentTests
{
    private readonly ItemFactory _factory = TestItems.Factory();

    [Fact]
    public void TryEquip_RifleInSidearmSlot_Refuses()
    {
        Equipment equipment = new();

        equipment.TryEquip(_factory.Create(TestItems.Rifle), EquipmentSlot.Sidearm).ShouldBeFalse();
        equipment.TryEquip(_factory.Create(TestItems.Pistol), EquipmentSlot.Sidearm).ShouldBeTrue();
    }

    [Fact]
    public void TryEquip_BodyArmorOverPlateRig_Refuses()
    {
        Equipment equipment = new();
        equipment.TryEquip(_factory.Create(TestItems.PlateRig), EquipmentSlot.Rig).ShouldBeTrue();

        equipment.TryEquip(_factory.Create(TestItems.Vest), EquipmentSlot.BodyArmor).ShouldBeFalse();
    }

    [Fact]
    public void TryEquip_BodyArmorWithPlainRig_Accepts()
    {
        Equipment equipment = new();
        equipment.TryEquip(_factory.Create(TestItems.PlainRig), EquipmentSlot.Rig).ShouldBeTrue();

        equipment.TryEquip(_factory.Create(TestItems.Vest), EquipmentSlot.BodyArmor).ShouldBeTrue();
    }

    [Fact]
    public void TotalWeight_BackpackWithContents_CountsWhatIsInside()
    {
        Equipment equipment = new();
        Item backpack = _factory.Create(TestItems.Backpack);
        backpack.Grids[0].TryAdd(_factory.Create(TestItems.Wood, 10));
        equipment.TryEquip(backpack, EquipmentSlot.Backpack);

        equipment.TotalWeight.ShouldBe(11f);
    }
}
