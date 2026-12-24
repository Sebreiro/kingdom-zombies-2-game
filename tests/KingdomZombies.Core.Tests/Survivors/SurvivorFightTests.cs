using KingdomZombies.Core.Geometry;
using KingdomZombies.Core.Horde;
using KingdomZombies.Core.Inventory;
using KingdomZombies.Core.Items;
using KingdomZombies.Core.Items.Catalog;
using KingdomZombies.Core.Simulation;
using KingdomZombies.Core.Survivors;
using KingdomZombies.Core.Weapons;
using Shouldly;
using Xunit;

namespace KingdomZombies.Core.Tests.Survivors;

public sealed class SurvivorFightTests
{
    [Fact]
    public void Step_ArmedSurvivorWhoSeesAZombie_ShootsItDead()
    {
        GameWorld world = TestWorlds.Empty();
        Survivor shooter = TestWorlds.AddSurvivor(world, 0f, 10f);
        Item rifle = world.Items.Build(WeaponBuilds.Of("akm"));
        shooter.Equipment.TryEquip(rifle, EquipmentSlot.FirstWeapon);
        world.Horde.Spawn(world.Ids, ZombieKind.Walker, shooter.Position + new MapPoint(0f, 30f), isWaveBorn: false);
        GameSimulation simulation = new(world);

        TestWorlds.Run(simulation, 25f);

        world.Horde.Count.ShouldBe(0);
        WeaponAssembly.MagazineOf(rifle)!.Rounds.Count.ShouldBeLessThan(30);
        shooter.Health.Total.ShouldBe(shooter.Health.TotalMaximum);
    }

    [Fact]
    public void Step_SurvivorWithAKnife_FightsTheZombieThatComesClose()
    {
        GameWorld world = TestWorlds.Empty();
        Survivor fighter = TestWorlds.AddSurvivor(world, 0f, 10f, ItemIds.Knife);
        world.Horde.Spawn(world.Ids, ZombieKind.Walker, fighter.Position + new MapPoint(0f, 6f), isWaveBorn: false);
        GameSimulation simulation = new(world);

        TestWorlds.Run(simulation, 30f);

        world.Horde.Count.ShouldBe(0);
        fighter.IsAlive.ShouldBeTrue();
    }

    [Fact]
    public void Step_EmptyRifleNearTheStashOfACommandPost_IsReloadedFromTheStash()
    {
        GameWorld world = TestWorlds.Empty();
        world.Store(ItemIds.Wood, 60);
        world.Store(ItemIds.Scrap, 20);
        world.Store(ItemIds.Cloth, 10);
        world.Camp.Upgrade(world.Camp.Main);
        world.Camp.AddWork(world.Camp.Main, 90f);
        world.Store("762x39_fmj", 40);
        Survivor shooter = TestWorlds.AddSurvivor(world, 0f, 10f);
        ItemBlueprint empty = new ItemBlueprint("akm")
            .With(SlotIds.Barrel, new ItemBlueprint("ak_barrel_415").With(SlotIds.Handguard, "ak_handguard_wood"))
            .With(SlotIds.Cover, "ak_cover_standard")
            .With(SlotIds.Grip, "ak_grip_bakelite")
            .With(SlotIds.Magazine, "ak_mag_762_30");
        Item rifle = world.Items.Build(empty);
        shooter.Equipment.TryEquip(rifle, EquipmentSlot.FirstWeapon);
        world.Horde.Spawn(world.Ids, ZombieKind.Brute, shooter.Position + new MapPoint(0f, 40f), isWaveBorn: false);
        GameSimulation simulation = new(world);

        TestWorlds.Run(simulation, 8f);

        world.Camp.Stash.Count("762x39_fmj").ShouldBeLessThan(40);
        (WeaponAssembly.MagazineOf(rifle)!.Rounds.Count + (rifle.Chambered is null ? 0 : 1)).ShouldBeGreaterThan(0);
    }

    [Fact]
    public void Step_SurvivorWhoseGunLacksItsMagazine_FightsWithTheKnife()
    {
        GameWorld world = TestWorlds.Empty();
        Survivor fighter = TestWorlds.AddSurvivor(world, 0f, 10f, ItemIds.Knife);
        Item pistol = world.Items.Build(WeaponBuilds.Of("p9"));
        pistol.Chambered = GameItems.Catalog["9x19_fmj"];
        pistol.RemovePart(SlotIds.Magazine).ShouldBeTrue();
        fighter.Equipment.TryEquip(pistol, EquipmentSlot.Sidearm);
        world.Horde.Spawn(world.Ids, ZombieKind.Walker, fighter.Position + new MapPoint(0f, 6f), isWaveBorn: false);
        GameSimulation simulation = new(world);

        TestWorlds.Run(simulation, 30f);

        world.Horde.Count.ShouldBe(0);
        fighter.IsAlive.ShouldBeTrue();
    }
}
