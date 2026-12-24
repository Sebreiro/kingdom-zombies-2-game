using KingdomZombies.Core.Ballistics;
using KingdomZombies.Core.Items;
using KingdomZombies.Core.Randomness;
using Shouldly;
using Xunit;

namespace KingdomZombies.Core.Tests.Ballistics;

public sealed class ImpactTests
{
    private static readonly ArmorSpec _armor = TestItems.Catalog[TestItems.Vest].Armor!;
    private static readonly AmmoSpec _round = TestItems.Catalog[TestItems.Round].Ammo!;
    private static readonly AmmoSpec _weakRound = TestItems.Catalog[TestItems.WeakRound].Ammo!;

    [Theory]
    [InlineData(55f, 1f)]
    [InlineData(40f, 0.5f)]
    [InlineData(25f, 0f)]
    public void PenetrationChance_AgainstClassFour_FollowsTheMargin(float penetration, float expected)
    {
        float chance = Impact.PenetrationChance(penetration, Impact.Resistance(_armor, _armor.Durability));

        chance.ShouldBe(expected, 0.001f);
    }

    [Fact]
    public void Resistance_WornArmor_IsLowerThanNew()
    {
        Impact.Resistance(_armor, 10f).ShouldBeLessThan(Impact.Resistance(_armor, _armor.Durability));
    }

    [Fact]
    public void Resolve_NoArmor_DealsTheRoundsDamage()
    {
        ShotOutcome outcome = Impact.Resolve(_round, 0f, 0f, armor: null, 0f, new SeededRandom(1));

        outcome.IsPenetration.ShouldBeTrue();
        outcome.Damage.ShouldBe(_round.Damage);
        outcome.ArmorWear.ShouldBe(0f);
    }

    [Fact]
    public void Resolve_WeakRoundOnArmor_IsStoppedAndBruises()
    {
        ShotOutcome outcome = Impact.Resolve(_weakRound, 0f, 0f, _armor, _armor.Durability, new SeededRandom(1));

        outcome.IsPenetration.ShouldBeFalse();
        outcome.Damage.ShouldBeLessThan(_weakRound.Damage * 0.25f);
        outcome.ArmorWear.ShouldBeGreaterThan(0f);
    }

    [Fact]
    public void ForceAt_FarAway_IsLessThanAtTheMuzzle()
    {
        Impact.ForceAt(400f, 800f).ShouldBeLessThan(Impact.ForceAt(0f, 800f));
    }
}
