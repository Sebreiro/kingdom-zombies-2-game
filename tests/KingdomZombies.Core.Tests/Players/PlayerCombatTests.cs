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
    public void Fire_Pistol_SpendsARoundAndTellsOfTheShotBeforeAnythingIsHit()
    {
        (GameWorld world, Survivor body) = Start();
        Item pistol = body.Equipment.In(EquipmentSlot.Sidearm)!;
        int before = WeaponAssembly.MagazineOf(pistol)!.Rounds.Count;
        Zombie walker = world.Horde.Spawn(world.Ids, ZombieKind.Walker, body.Position + new MapPoint(0f, 10f), isWaveBorn: false);

        TriggerResult result = PlayerCombat.Fire(world, Player, walker.Position, shot: 1);

        result.ShouldBe(TriggerResult.Fired);
        WeaponAssembly.MagazineOf(pistol)!.Rounds.Count.ShouldBe(before - 1);
        walker.Health.ShouldBe(walker.Spec.Health);
        world.Changes.Events.Select(gameEvent => gameEvent.Kind).ShouldBe([GameEventKind.Shot]);
    }

    [Fact]
    public void Fire_ATracerRound_TellsItsSpeedSoTheOthersSeeItFly()
    {
        (GameWorld world, Survivor body) = Start();
        Item pistol = body.Equipment.In(EquipmentSlot.Sidearm)!;
        PlayerCombat.Fire(world, Player, body.Position, shot: 1);
        pistol.Chambered = GameItems.Catalog["762x39_tracer"];

        PlayerCombat.Fire(world, Player, body.Position, shot: 2);

        GameEvent[] shots = [.. world.Changes.Events.Where(gameEvent => gameEvent.Kind == GameEventKind.Shot)];
        shots[0].Value.ShouldBe(0);
        shots[1].Value.ShouldBeInRange(400, 800);
    }

    [Fact]
    public void Land_AFiredRoundOnAWalkersHead_KillsIt()
    {
        (GameWorld world, Survivor body) = Start();
        Zombie walker = world.Horde.Spawn(world.Ids, ZombieKind.Walker, body.Position + new MapPoint(0f, 10f), isWaveBorn: false);
        PlayerCombat.Fire(world, Player, walker.Position, shot: 1);

        bool hasLanded = PlayerCombat.Land(world, Player, shot: 1, walker.Id, BodyPart.Head, distance: 10f);

        hasLanded.ShouldBeTrue();
        world.Horde.Count.ShouldBe(0);
        world.Changes.Events.Select(gameEvent => gameEvent.Kind).ShouldBe([GameEventKind.Shot, GameEventKind.ZombieDied], ignoreOrder: true);
    }

    [Fact]
    public void Land_ARoundThatKills_CountsTheZombieForThePlayer()
    {
        (GameWorld world, Survivor body) = Start();
        Zombie walker = world.Horde.Spawn(world.Ids, ZombieKind.Walker, body.Position + new MapPoint(0f, 10f), isWaveBorn: false);
        Zombie other = world.Horde.Spawn(world.Ids, ZombieKind.Walker, body.Position + new MapPoint(0f, 12f), isWaveBorn: false);
        PlayerCombat.Fire(world, Player, walker.Position, shot: 1);
        PlayerCombat.Fire(world, Player, other.Position, shot: 2);

        PlayerCombat.Land(world, Player, shot: 1, walker.Id, BodyPart.Head, distance: 10f);
        PlayerCombat.Land(world, Player, shot: 2, other.Id, BodyPart.LeftLeg, distance: 12f);

        world.Players[Player].Kills.ShouldBe(1);
    }

    [Fact]
    public void Swing_ThatKillsAZombie_CountsItForThePlayer()
    {
        (GameWorld world, Survivor body) = Start();
        body.Holding = EquipmentSlot.Melee;
        Zombie walker = world.Horde.Spawn(world.Ids, ZombieKind.Walker, body.Position + new MapPoint(0f, 1f), isWaveBorn: false);
        walker.Health = 1f;

        PlayerCombat.Swing(world, Player, MeleeTarget.Zombie, walker.Id, BodyPart.Head, 0f);

        world.Players[Player].Kills.ShouldBe(1);
    }

    [Fact]
    public void Land_ARoundNobodyFired_DoesNothing()
    {
        (GameWorld world, Survivor body) = Start();
        Zombie walker = world.Horde.Spawn(world.Ids, ZombieKind.Walker, body.Position + new MapPoint(0f, 10f), isWaveBorn: false);

        PlayerCombat.Land(world, Player, shot: 7, walker.Id, BodyPart.Head, distance: 10f).ShouldBeFalse();

        walker.Health.ShouldBe(walker.Spec.Health);
    }

    [Fact]
    public void Land_TheSameRoundTwice_HitsOnce()
    {
        (GameWorld world, Survivor body) = Start();
        Zombie walker = world.Horde.Spawn(world.Ids, ZombieKind.Walker, body.Position + new MapPoint(0f, 10f), isWaveBorn: false);
        PlayerCombat.Fire(world, Player, walker.Position, shot: 1);
        PlayerCombat.Land(world, Player, shot: 1, walker.Id, BodyPart.LeftLeg, distance: 10f);
        float after = walker.Health;

        PlayerCombat.Land(world, Player, shot: 1, walker.Id, BodyPart.LeftLeg, distance: 10f).ShouldBeFalse();

        walker.Health.ShouldBe(after);
    }

    [Fact]
    public void Land_FarAway_HurtsLessThanUpClose()
    {
        (GameWorld world, Survivor body) = Start();
        Zombie near = world.Horde.Spawn(world.Ids, ZombieKind.Walker, body.Position + new MapPoint(0f, 5f), isWaveBorn: false);
        Zombie far = world.Horde.Spawn(world.Ids, ZombieKind.Walker, body.Position + new MapPoint(0f, 150f), isWaveBorn: false);
        PlayerCombat.Fire(world, Player, near.Position, shot: 1);
        PlayerCombat.Fire(world, Player, far.Position, shot: 2);

        PlayerCombat.Land(world, Player, shot: 1, near.Id, BodyPart.LeftLeg, distance: 5f);
        PlayerCombat.Land(world, Player, shot: 2, far.Id, BodyPart.LeftLeg, distance: 150f);

        near.Health.ShouldBeLessThan(far.Health);
        far.Health.ShouldBeLessThan(far.Spec.Health);
    }

    [Fact]
    public void Fire_WithNoFirearmInHand_DoesNothing()
    {
        (GameWorld world, Survivor body) = Start();
        body.Holding = EquipmentSlot.Melee;

        PlayerCombat.Fire(world, Player, body.Position, shot: 1).ShouldBe(TriggerResult.Incomplete);

        world.Changes.Events.ShouldBeEmpty();
    }

    [Fact]
    public void Fire_DrawsTheZombiesThatHearIt()
    {
        (GameWorld world, Survivor body) = Start();
        Zombie near = world.Horde.Spawn(world.Ids, ZombieKind.Walker, body.Position + new MapPoint(50f, 0f), isWaveBorn: false);

        PlayerCombat.Fire(world, Player, body.Position, shot: 1);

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
            PlayerCombat.Fire(world, Player, body.Position, shot);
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
