using System.Linq;
using KingdomZombies.Core.Camp;
using KingdomZombies.Core.Changes;
using KingdomZombies.Core.Forest;
using KingdomZombies.Core.Geometry;
using KingdomZombies.Core.Health;
using KingdomZombies.Core.Horde;
using KingdomZombies.Core.Inventory;
using KingdomZombies.Core.Items;
using KingdomZombies.Core.Items.Catalog;
using KingdomZombies.Core.Players;
using KingdomZombies.Core.Simulation;
using KingdomZombies.Core.Survivors;
using KingdomZombies.Core.Weapons;
using Shouldly;
using Xunit;

namespace KingdomZombies.Core.Tests.Players;

public sealed class PlayerCombatTests
{
    private const int Player = 1;

    [Fact]
    public void Fire_PistolAtAWalkersHead_SpendsARoundAndKillsIt()
    {
        (GameWorld world, Survivor body) = Start();
        Item pistol = body.Equipment.In(EquipmentSlot.Sidearm)!;
        int before = WeaponAssembly.MagazineOf(pistol)!.Rounds.Count;
        Zombie walker = world.Horde.Spawn(world.Ids, ZombieKind.Walker, body.Position + new MapPoint(0f, 10f), isWaveBorn: false);

        TriggerResult result = PlayerCombat.Fire(world, Player, walker.Position, walker.Id, BodyPart.Head, 10f);

        result.ShouldBe(TriggerResult.Fired);
        WeaponAssembly.MagazineOf(pistol)!.Rounds.Count.ShouldBe(before - 1);
        world.Horde.Count.ShouldBe(0);
        world.Changes.Events.Select(gameEvent => gameEvent.Kind).ShouldBe([GameEventKind.Shot, GameEventKind.ZombieDied], ignoreOrder: true);
    }

    [Fact]
    public void Fire_WithNoFirearmInHand_DoesNothing()
    {
        (GameWorld world, Survivor body) = Start();
        body.Holding = EquipmentSlot.Melee;

        PlayerCombat.Fire(world, Player, body.Position, 0, BodyPart.Thorax, 5f).ShouldBe(TriggerResult.Incomplete);

        world.Changes.Events.ShouldBeEmpty();
    }

    [Fact]
    public void Fire_DrawsTheZombiesThatHearIt()
    {
        (GameWorld world, Survivor body) = Start();
        Zombie near = world.Horde.Spawn(world.Ids, ZombieKind.Walker, body.Position + new MapPoint(50f, 0f), isWaveBorn: false);

        PlayerCombat.Fire(world, Player, body.Position, 0, BodyPart.Thorax, 5f);

        near.LureSeconds.ShouldBeGreaterThan(0f);
        near.LureTo.ShouldBe(body.Position);
    }

    [Fact]
    public void Reload_WithASpareMagazine_FitsTheFullestAndKeepsTheOther()
    {
        (GameWorld world, Survivor body) = Start();
        Item pistol = body.Equipment.In(EquipmentSlot.Sidearm)!;
        Item first = WeaponAssembly.MagazineOf(pistol)!;
        for (int shot = 0; shot < 3; shot++)
        {
            PlayerCombat.Fire(world, Player, body.Position, 0, BodyPart.Thorax, 5f);
        }

        PlayerCombat.Reload(world, Player).ShouldBeTrue();

        WeaponAssembly.MagazineOf(pistol)!.Rounds.Count.ShouldBe(15);
        Gear.Stowed(body.Equipment).Select(entry => entry.Item).ShouldContain(first);
    }

    [Fact]
    public void Swing_AxeAtATree_LeavesACutAndTakesWood()
    {
        (GameWorld world, Survivor body) = Start();
        body.Holding = EquipmentSlot.Melee;
        var cell = GridCell.At(body.Position + new MapPoint(2f, 0f));
        WoodTree tree = world.Woods.Plant(cell, body.Position + new MapPoint(1.6f, 0f), 0, 1f)!;

        PlayerCombat.Swing(world, Player, MeleeTarget.Tree, tree.Id, BodyPart.Thorax, 1.1f);

        tree.Cuts.Single().Height.ShouldBe(1.1f);
        tree.Wood.ShouldBe(WoodTree.FullWood - 12f);
    }

    [Fact]
    public void Swing_AtABuildingSite_AddsBuildingWork()
    {
        (GameWorld world, Survivor body) = Start();
        body.Holding = EquipmentSlot.Melee;
        world.Store(ItemIds.Wood, 4);
        Building wall = world.Camp.Place(BuildingKind.Wall, GridCell.At(body.Position).Offset(1, 0), 0)!;
        float before = wall.WorkLeft;

        PlayerCombat.Swing(world, Player, MeleeTarget.Building, wall.Id, BodyPart.Thorax, 1f);

        wall.WorkLeft.ShouldBe(before - 1f);
    }

    [Fact]
    public void Use_BandageOnABleedingArm_StopsTheBleedingAndUsesItUp()
    {
        (GameWorld world, Survivor body) = Start();
        body.Health.Bleed(BodyPart.LeftArm, BleedLevel.Light);
        Item bandage = body.Equipment.Pockets.Placements.Select(placement => placement.Item).First(item => item.Template.Id == ItemIds.Bandage);

        PlayerCombat.Use(world, Player, bandage.Id, BodyPart.LeftArm).ShouldBeTrue();

        body.Health.Bleeding(BodyPart.LeftArm).ShouldBe(BleedLevel.None);
        body.Equipment.Pockets.Count(ItemIds.Bandage).ShouldBe(1);
    }

    [Fact]
    public void Use_FoodFromTheStash_FeedsThePlayer()
    {
        (GameWorld world, Survivor body) = Start();
        world.Store(ItemIds.Food, 3);
        body.Needs.Pass(900f);
        float before = body.Needs.Energy;
        Item food = world.Camp.Stash.Tabs[0].Placements.Single().Item;

        PlayerCombat.Use(world, Player, food.Id, BodyPart.Thorax).ShouldBeTrue();

        body.Needs.Energy.ShouldBeGreaterThan(before);
        food.Count.ShouldBe(2);
    }

    [Fact]
    public void Handle_CycleFireMode_OnARifleWithTwoModes_Changes()
    {
        (GameWorld world, Survivor body) = Start();
        Item rifle = world.Items.Build(WeaponBuilds.Of("akm"));
        body.Equipment.TryEquip(rifle, EquipmentSlot.FirstWeapon);
        body.Holding = EquipmentSlot.FirstWeapon;
        FireMode before = WeaponHandling.FireModeOf(rifle);

        PlayerCombat.Handle(world, Player, WeaponAction.CycleFireMode).ShouldBeTrue();

        WeaponHandling.FireModeOf(rifle).ShouldNotBe(before);
    }

    private static (GameWorld World, Survivor Body) Start()
    {
        GameWorld world = TestWorlds.Empty();
        TestWorlds.AddSurvivor(world, 0f, 6f);
        world.Join(Player, "Ann");
        world.Changes.Clear();
        return (world, world.BodyOf(Player)!);
    }
}
