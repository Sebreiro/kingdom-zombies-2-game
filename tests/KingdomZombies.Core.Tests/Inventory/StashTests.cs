using System;
using System.Collections.Generic;
using KingdomZombies.Core.Inventory;
using KingdomZombies.Core.Items;
using Shouldly;
using Xunit;

namespace KingdomZombies.Core.Tests.Inventory;

public sealed class StashTests
{
    private readonly ItemFactory _factory = TestItems.Factory();

    [Fact]
    public void Add_TabsFull_OpensANewTab()
    {
        Stash stash = new();
        int rifles = Stash.TabWidth * Stash.TabHeight / 8;

        for (int index = 0; index <= rifles; index++)
        {
            stash.Add(_factory.Create(TestItems.Rifle));
        }

        stash.Tabs.Count.ShouldBe(2);
        stash.Count(TestItems.Rifle).ShouldBe(rifles + 1);
    }

    [Fact]
    public void TryPay_EnoughInTheStash_TakesTheCost()
    {
        Stash stash = new();
        stash.Add(_factory.Create(TestItems.Wood, 40));
        Dictionary<string, int> cost = new(StringComparer.Ordinal) { [TestItems.Wood] = 15 };

        stash.TryPay(cost).ShouldBeTrue();

        stash.Count(TestItems.Wood).ShouldBe(25);
    }

    [Fact]
    public void TryPay_NotEnough_TakesNothing()
    {
        Stash stash = new();
        stash.Add(_factory.Create(TestItems.Wood, 10));
        Dictionary<string, int> cost = new(StringComparer.Ordinal) { [TestItems.Wood] = 15 };

        stash.TryPay(cost).ShouldBeFalse();

        stash.Count(TestItems.Wood).ShouldBe(10);
    }
}
