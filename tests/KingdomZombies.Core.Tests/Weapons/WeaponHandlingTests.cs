using KingdomZombies.Core.Items;
using KingdomZombies.Core.Randomness;
using KingdomZombies.Core.Weapons;
using Shouldly;
using Xunit;

namespace KingdomZombies.Core.Tests.Weapons;

public sealed class WeaponHandlingTests
{
    private readonly ItemFactory _factory = TestItems.Factory();
    private readonly SeededRandom _random = new(3);

    [Fact]
    public void LoadRounds_MoreRoundsThanRoom_FillsTheMagazine()
    {
        Item magazine = _factory.Create(TestItems.Magazine);
        Item rounds = _factory.Create(TestItems.Round, 10);

        int loaded = WeaponHandling.LoadRounds(magazine, rounds);

        loaded.ShouldBe(3);
        rounds.Count.ShouldBe(7);
    }

    [Fact]
    public void PullTrigger_LoadedRifle_FiresTheLastRoundLoadedFirst()
    {
        Item magazine = _factory.Create(TestItems.Magazine);
        WeaponHandling.LoadRounds(magazine, _factory.Create(TestItems.WeakRound, 1));
        WeaponHandling.LoadRounds(magazine, _factory.Create(TestItems.Round, 1));
        Item rifle = LoadedRifle(magazine);

        TriggerResult result = WeaponHandling.PullTrigger(rifle, _random, out ItemTemplate? round);

        result.ShouldBe(TriggerResult.Fired);
        round!.Id.ShouldBe(TestItems.Round);
        rifle.Chambered!.Id.ShouldBe(TestItems.WeakRound);
    }

    [Fact]
    public void PullTrigger_AfterTheLastRound_IsEmpty()
    {
        Item rifle = LoadedRifle(_factory.Build(new ItemBlueprint(TestItems.Magazine) { Rounds = TestItems.Round }));
        for (int shot = 0; shot < 3; shot++)
        {
            WeaponHandling.PullTrigger(rifle, _random, out _).ShouldBe(TriggerResult.Fired);
        }

        WeaponHandling.PullTrigger(rifle, _random, out _).ShouldBe(TriggerResult.Empty);
    }

    [Fact]
    public void PullTrigger_NoMuzzlePart_IsIncomplete()
    {
        Item rifle = _factory.Create(TestItems.Rifle);

        WeaponHandling.PullTrigger(rifle, _random, out _).ShouldBe(TriggerResult.Incomplete);
    }

    [Fact]
    public void PullTrigger_Fired_WearsTheWeapon()
    {
        Item rifle = LoadedRifle(_factory.Build(new ItemBlueprint(TestItems.Magazine) { Rounds = TestItems.Round }));

        WeaponHandling.PullTrigger(rifle, _random, out _);

        rifle.Durability.ShouldBe(99f);
    }

    [Fact]
    public void TrySwapMagazine_FullForEmpty_ReturnsTheOldOneAndChambers()
    {
        Item rifle = LoadedRifle(_factory.Create(TestItems.Magazine));
        Item full = _factory.Build(new ItemBlueprint(TestItems.Magazine) { Rounds = TestItems.Round });

        WeaponHandling.TrySwapMagazine(rifle, full, out Item? removed).ShouldBeTrue();

        removed!.Rounds.ShouldBeEmpty();
        rifle.Chambered.ShouldNotBeNull();
        full.Rounds.Count.ShouldBe(2);
    }

    [Fact]
    public void ClearJam_JammedRifle_FeedsTheNextRound()
    {
        Item rifle = LoadedRifle(_factory.Build(new ItemBlueprint(TestItems.Magazine) { Rounds = TestItems.Round }));
        rifle.IsJammed = true;

        WeaponHandling.ClearJam(rifle).ShouldBeTrue();

        rifle.IsJammed.ShouldBeFalse();
        WeaponAssembly.MagazineOf(rifle)!.Rounds.Count.ShouldBe(1);
    }

    [Theory]
    [InlineData(100f, 0f)]
    [InlineData(60f, 0f)]
    [InlineData(0f, 0.12f)]
    public void JamChance_ByCondition_GrowsBelowSixty(float condition, float expected)
    {
        WeaponHandling.JamChance(condition).ShouldBe(expected, 0.0001f);
    }

    [Fact]
    public void CycleFireMode_PastTheLastMode_ReturnsToTheFirst()
    {
        Item rifle = _factory.Create(TestItems.Rifle);

        WeaponHandling.CycleFireMode(rifle).ShouldBe(FireMode.Automatic);
        WeaponHandling.CycleFireMode(rifle).ShouldBe(FireMode.Semi);
    }

    private Item LoadedRifle(Item magazine)
    {
        Item rifle = _factory.Build(new ItemBlueprint(TestItems.Rifle).With("muzzle", TestItems.Brake));
        WeaponHandling.TrySwapMagazine(rifle, magazine, out _);
        return rifle;
    }
}
