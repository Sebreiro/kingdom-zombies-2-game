using System.Collections.Generic;
using System.Linq;
using KingdomZombies.Core.Items;
using KingdomZombies.Core.Items.Catalog;
using KingdomZombies.Core.Randomness;
using KingdomZombies.Core.Weapons;
using Shouldly;
using Xunit;

namespace KingdomZombies.Core.Tests.Items.Catalog;

public sealed class WeaponBuildsTests
{
    public static TheoryData<string> WeaponIds => [.. WeaponBuilds.Ids];

    [Theory]
    [MemberData(nameof(WeaponIds))]
    public void Of_EveryVariant_BuildsACompleteLoadedWeapon(string weaponId)
    {
        Item weapon = new ItemFactory(GameItems.Catalog, new IdSource()).Build(WeaponBuilds.Of(weaponId));

        WeaponAssembly.Measure(weapon).IsComplete.ShouldBeTrue();
        WeaponHandling.PullTrigger(weapon, new SeededRandom(1), out ItemTemplate? round).ShouldBe(TriggerResult.Fired);
        round!.Ammo!.Caliber.ShouldBe(weapon.Template.Weapon!.Caliber);
        weapon.Chambered.ShouldNotBeNull();
    }

    [Theory]
    [MemberData(nameof(WeaponIds))]
    public void Of_EveryVariant_UsesOnlyPartsThatFitTheirSlots(string weaponId)
    {
        Item weapon = new ItemFactory(GameItems.Catalog, new IdSource()).Build(WeaponBuilds.Of(weaponId));

        IEnumerable<string> misfits =
            from entry in WeaponAssembly.SlotsOf(weapon)
            let part = entry.Holder.PartIn(entry.Slot.Id)
            where part is not null && !part.Template.Part!.Fittings.Any(entry.Slot.Accepts.Contains)
            select $"{part.Template.Id} in {entry.Holder.Template.Id}.{entry.Slot.Id}";
        IEnumerable<string> unknownSlots =
            from item in WeaponAssembly.PartsOf(weapon).Prepend(weapon)
            from slotId in item.Parts.Keys
            where item.Template.Slots.All(slot => slot.Id != slotId)
            select $"{item.Template.Id} has no slot {slotId}";

        misfits.Concat(unknownSlots).ShouldBeEmpty();
    }

    [Fact]
    public void Of_AnAkAndAnAr_HaveMagazinesOfTheirOwnCartridge()
    {
        ItemFactory factory = new(GameItems.Catalog, new IdSource());

        Item akm = factory.Build(WeaponBuilds.Of("akm"));
        Item m4 = factory.Build(WeaponBuilds.Of("m4a1"));

        WeaponAssembly.Fits(akm, SlotIds.Magazine, factory.Create("ar_mag_30")).ShouldBeFalse();
        WeaponAssembly.MagazineOf(m4)!.Rounds.Count.ShouldBe(30);
    }
}
