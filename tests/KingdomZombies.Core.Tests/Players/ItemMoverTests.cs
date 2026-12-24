using System.Linq;
using KingdomZombies.Core.Geometry;
using KingdomZombies.Core.Inventory;
using KingdomZombies.Core.Items;
using KingdomZombies.Core.Items.Catalog;
using KingdomZombies.Core.Loot;
using KingdomZombies.Core.Players;
using KingdomZombies.Core.Simulation;
using KingdomZombies.Core.Survivors;
using KingdomZombies.Core.Weapons;
using Shouldly;
using Xunit;

namespace KingdomZombies.Core.Tests.Players;

public sealed class ItemMoverTests
{
    private const int Player = 1;

    [Fact]
    public void Move_FromThePocketsToTheStash_WorksAtTheMainBuilding()
    {
        (GameWorld world, Survivor body) = Start();
        Item bandage = Pocketed(body, ItemIds.Bandage);

        ItemMover.Move(world, Player, bandage.Id, new StoreAddress(StoreKind.StashTab, Index: -1), -1, 0, false).ShouldBeTrue();

        world.Camp.Stash.Count(ItemIds.Bandage).ShouldBe(1);
        body.Equipment.Pockets.Count(ItemIds.Bandage).ShouldBe(1);
    }

    [Fact]
    public void Move_ToTheStashFromFarAway_IsRefused()
    {
        (GameWorld world, Survivor body) = Start(distance: 30f);
        Item bandage = Pocketed(body, ItemIds.Bandage);

        ItemMover.Move(world, Player, bandage.Id, new StoreAddress(StoreKind.StashTab, Index: -1), -1, 0, false).ShouldBeFalse();

        body.Equipment.Pockets.Count(ItemIds.Bandage).ShouldBe(2);
    }

    [Fact]
    public void Move_OntoAStackOfTheSameKind_JoinsTheStack()
    {
        (GameWorld world, Survivor body) = Start();
        world.Store(ItemIds.Scrap, 10);
        Item loose = Emptied(body, world.Items.Create(ItemIds.Scrap, 5));

        ItemMover.Move(world, Player, loose.Id, new StoreAddress(StoreKind.StashTab), 0, 0, false).ShouldBeTrue();

        world.Camp.Stash.Tabs[0].Placements.Single().Item.Count.ShouldBe(15);
        body.Equipment.Pockets.IsEmpty.ShouldBeTrue();
    }

    [Fact]
    public void Move_MagazineOffTheWeaponAndBack_UnfitsAndFitsIt()
    {
        (GameWorld world, Survivor body) = Start();
        Emptied(body, null);
        Item pistol = body.Equipment.In(EquipmentSlot.Sidearm)!;
        Item magazine = WeaponAssembly.MagazineOf(pistol)!;

        ItemMover.Move(world, Player, magazine.Id, new StoreAddress(StoreKind.Pockets, body.Id), -1, 0, false).ShouldBeTrue();
        WeaponAssembly.MagazineOf(pistol).ShouldBeNull();
        ItemMover.Move(world, Player, magazine.Id, new StoreAddress(StoreKind.PartSlot, pistol.Id, Key: SlotIds.Magazine), 0, 0, false).ShouldBeTrue();

        WeaponAssembly.MagazineOf(pistol).ShouldBe(magazine);
        body.Equipment.Pockets.IsEmpty.ShouldBeTrue();
    }

    [Fact]
    public void Move_PartThatDoesNotFit_LeavesItWhereItWas()
    {
        (GameWorld world, Survivor body) = Start();
        Item pistol = body.Equipment.In(EquipmentSlot.Sidearm)!;
        Item bandage = Pocketed(body, ItemIds.Bandage);

        ItemMover.Move(world, Player, bandage.Id, new StoreAddress(StoreKind.PartSlot, pistol.Id, Key: SlotIds.Muzzle), 0, 0, false).ShouldBeFalse();

        body.Equipment.Pockets.Find(bandage).ShouldNotBeNull();
    }

    [Fact]
    public void Move_BackpackIntoItself_IsRefused()
    {
        (GameWorld world, Survivor body) = Start();
        Item pack = world.Items.Create("pack_day");
        body.Equipment.TryEquip(pack, EquipmentSlot.Backpack);

        ItemMover.Move(world, Player, pack.Id, new StoreAddress(StoreKind.ContainerGrid, pack.Id), 0, 0, false).ShouldBeFalse();

        body.Equipment.In(EquipmentSlot.Backpack).ShouldBe(pack);
    }

    [Fact]
    public void Move_HelmetFromTheStashToTheHead_WearsIt()
    {
        (GameWorld world, Survivor body) = Start();
        world.Store("helmet_steel", 1);
        Item helmet = world.Camp.Stash.Tabs[0].Placements.Single().Item;

        ItemMover.Move(world, Player, helmet.Id, new StoreAddress(StoreKind.EquipmentSlot, body.Id, (int)EquipmentSlot.Headwear), 0, 0, false).ShouldBeTrue();

        body.Equipment.In(EquipmentSlot.Headwear).ShouldBe(helmet);
        world.Camp.Stash.Count("helmet_steel").ShouldBe(0);
    }

    [Fact]
    public void Move_ToTheGround_LeavesABagAtThePlayersFeet()
    {
        (GameWorld world, Survivor body) = Start();
        Item bandage = Pocketed(body, ItemIds.Bandage);

        ItemMover.Move(world, Player, bandage.Id, new StoreAddress(StoreKind.Ground), 0, 0, false).ShouldBeTrue();

        world.Loot.Boxes.Single().Position.ShouldBe(body.Position);
        world.Loot.Boxes.Single().Grid.Find(bandage).ShouldNotBeNull();
    }

    [Fact]
    public void Move_ToASurvivorThePlayerOpened_GivesThemTheItem()
    {
        (GameWorld world, Survivor body) = Start();
        Survivor other = world.Survivors.Add(body.Position + new MapPoint(2f, 0f));
        Item bandage = Pocketed(body, ItemIds.Bandage);
        PlayerWork.Open(world, Player, 0, other.Id).ShouldBeTrue();

        ItemMover.Move(world, Player, bandage.Id, new StoreAddress(StoreKind.Pockets, other.Id), -1, 0, false).ShouldBeTrue();

        other.Equipment.Pockets.Find(bandage).ShouldNotBeNull();
    }

    [Fact]
    public void Split_PartOfAStack_MakesASecondStack()
    {
        (GameWorld world, _) = Start();
        world.Store(ItemIds.Scrap, 10);
        Item stack = world.Camp.Stash.Tabs[0].Placements.Single().Item;

        ItemMover.Split(world, Player, stack.Id, 4).ShouldBeTrue();

        world.Camp.Stash.Tabs[0].Placements.Select(placement => placement.Item.Count).Order().ShouldBe([4, 6]);
    }

    [Fact]
    public void LoadMagazine_WithLooseRounds_FillsItAndKeepsTheRest()
    {
        (GameWorld world, _) = Start();
        world.Store("p9_mag_15", 1);
        world.Store("9x19_fmj", 20);
        Item magazine = InStash(world, "p9_mag_15");
        Item rounds = InStash(world, "9x19_fmj");

        ItemMover.LoadMagazine(world, Player, magazine.Id, rounds.Id).ShouldBeTrue();

        magazine.Rounds.Count.ShouldBe(15);
        rounds.Count.ShouldBe(5);
    }

    [Fact]
    public void UnloadMagazine_PutsTheRoundsWithThePlayer()
    {
        (GameWorld world, Survivor body) = Start();
        Item magazine = Pocketed(body, "p9_mag_15");

        ItemMover.UnloadMagazine(world, Player, magazine.Id).ShouldBeTrue();

        magazine.Rounds.ShouldBeEmpty();
        Gear.Stowed(body.Equipment).Where(entry => entry.Item.Template.Id == "9x19_fmj").Sum(entry => entry.Item.Count).ShouldBe(15);
    }

    [Fact]
    public void Move_AStackThatOnlyPartlyFits_SaysThatSomethingMoved()
    {
        (GameWorld world, Survivor body) = Start();
        int most = world.Items.Catalog[ItemIds.Scrap].MaxStack;
        LootBox box = world.Loot.Add(Containers.Toolbox, body.Position, 0f, 1, 1);
        box.Grid.TryAdd(world.Items.Create(ItemIds.Scrap, most - 10)).ShouldBeTrue();
        PlayerWork.Open(world, Player, box.Id, 0);
        world.Store(ItemIds.Scrap, 30);
        Item loose = InStash(world, ItemIds.Scrap);
        world.Changes.Clear();

        ItemMover.Move(world, Player, loose.Id, new StoreAddress(StoreKind.LootBox, box.Id), -1, 0, false).ShouldBeTrue();

        box.Grid.Count(ItemIds.Scrap).ShouldBe(most);
        world.Camp.Stash.Count(ItemIds.Scrap).ShouldBe(20);
        world.Changes.LootBoxes.ShouldContain(box.Id);
    }

    private static (GameWorld World, Survivor Body) Start(float distance = 6f)
    {
        GameWorld world = TestWorlds.Empty();
        TestWorlds.AddSurvivor(world, 0f, distance);
        world.Join(Player, "Ann");
        return (world, world.BodyOf(Player)!);
    }

    private static Item Pocketed(Survivor body, string templateId)
    {
        return body.Equipment.Pockets.Placements.Select(placement => placement.Item).First(item => item.Template.Id == templateId);
    }

    private static Item InStash(GameWorld world, string templateId)
    {
        return world.Camp.Stash.Tabs.SelectMany(tab => tab.Placements).Select(placement => placement.Item)
            .First(item => item.Template.Id == templateId);
    }

    // Empties the pockets and puts one item into them, if any.
    private static Item Emptied(Survivor body, Item? item)
    {
        foreach (Item pocketed in body.Equipment.Pockets.Placements.Select(placement => placement.Item).ToList())
        {
            body.Equipment.Pockets.Remove(pocketed);
        }

        if (item is not null)
        {
            body.Equipment.Pockets.TryAdd(item);
        }

        return item ?? body.Equipment.In(EquipmentSlot.Sidearm)!;
    }
}
