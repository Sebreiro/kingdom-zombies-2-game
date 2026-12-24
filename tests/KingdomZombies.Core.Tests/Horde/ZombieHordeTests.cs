using System.Linq;
using KingdomZombies.Core.Camp;
using KingdomZombies.Core.Changes;
using KingdomZombies.Core.Daylight;
using KingdomZombies.Core.Geometry;
using KingdomZombies.Core.Health;
using KingdomZombies.Core.Horde;
using KingdomZombies.Core.Items;
using KingdomZombies.Core.Items.Catalog;
using KingdomZombies.Core.Simulation;
using KingdomZombies.Core.Survivors;
using Shouldly;
using Xunit;

namespace KingdomZombies.Core.Tests.Horde;

public sealed class ZombieHordeTests
{
    private static readonly AmmoSpec _pistolRound = GameItems.Catalog["9x19_fmj"].Ammo!;

    [Fact]
    public void Shoot_WalkerInTheHead_KillsIt()
    {
        GameWorld world = TestWorlds.Empty();
        Zombie walker = world.Horde.Spawn(world.Ids, ZombieKind.Walker, new MapPoint(100f, 100f), isWaveBorn: false);

        world.Horde.Shoot(world, walker, _pistolRound, _pistolRound.Velocity, BodyPart.Head);

        world.Horde.Find(walker.Id).ShouldBeNull();
        world.Changes.Events.Single().Kind.ShouldBe(GameEventKind.ZombieDied);
    }

    [Fact]
    public void Wound_UntilAZombieIsGone_CountsItOnce()
    {
        GameWorld world = TestWorlds.Empty();
        Zombie walker = world.Horde.Spawn(world.Ids, ZombieKind.Walker, new MapPoint(100f, 100f), isWaveBorn: false);

        world.Horde.Wound(world, walker, 10000f);
        world.Horde.Wound(world, walker, 10000f);

        world.Tally.ZombiesKilled.ShouldBe(1);
    }

    [Fact]
    public void Shoot_WalkerInTheLeg_LeavesItAlive()
    {
        GameWorld world = TestWorlds.Empty();
        Zombie walker = world.Horde.Spawn(world.Ids, ZombieKind.Walker, new MapPoint(100f, 100f), isWaveBorn: false);

        world.Horde.Shoot(world, walker, _pistolRound, _pistolRound.Velocity, BodyPart.LeftLeg);

        walker.IsAlive.ShouldBeTrue();
        walker.Health.ShouldBeLessThan(walker.Spec.Health);
    }

    [Fact]
    public void Step_ZombieThatSeesASurvivor_WalksUpAndMaulsThem()
    {
        GameWorld world = TestWorlds.Empty();
        Survivor survivor = TestWorlds.AddSurvivor(world, 20f, 20f);
        survivor.PlayerId = 9;
        world.Horde.Spawn(world.Ids, ZombieKind.Walker, survivor.Position + new MapPoint(8f, 0f), isWaveBorn: false);
        float before = survivor.Health.Total;

        for (int tick = 0; tick < 200; tick++)
        {
            world.Horde.Step(world, GameSimulation.TickSeconds);
        }

        survivor.Health.Total.ShouldBeLessThan(before);
        world.Changes.Events.Select(gameEvent => gameEvent.Kind).ShouldContain(GameEventKind.SurvivorHurt);
    }

    [Fact]
    public void Step_WaveZombieAtNight_BreaksTheWallBetweenItAndTheCamp()
    {
        GameWorld world = TestWorlds.Empty();
        world.Clock.SetFraction(DayClock.Dusk + 0.01f);
        GridCell start = GameWorld.MainOrigin.Offset(1, 12);
        for (int x = -15; x <= 15; x++)
        {
            for (int z = -6; z <= 8; z++)
            {
                bool isRing = x is -15 or 15 || z is -6 or 8;
                if (isRing)
                {
                    world.Camp.PlaceFinished(BuildingKind.Wall, GameWorld.MainOrigin.Offset(x, z), 0);
                }
            }
        }

        int walls = world.Camp.Buildings.Count;
        world.Horde.Spawn(world.Ids, ZombieKind.Brute, start.Center, isWaveBorn: true);

        for (int tick = 0; tick < 1200; tick++)
        {
            world.Horde.Step(world, GameSimulation.TickSeconds);
        }

        world.Camp.Buildings.Count.ShouldBeLessThan(walls);
        world.Changes.Events.Select(gameEvent => gameEvent.Kind).ShouldContain(GameEventKind.BuildingDestroyed);
    }

    [Fact]
    public void Step_WaveZombieInDaylight_Dies()
    {
        GameWorld world = TestWorlds.Empty();
        world.Horde.Spawn(world.Ids, ZombieKind.Walker, new MapPoint(100f, 100f), isWaveBorn: true);

        for (int tick = 0; tick < 500; tick++)
        {
            world.Horde.Step(world, GameSimulation.TickSeconds);
        }

        world.Horde.Count.ShouldBe(0);
    }

    [Fact]
    public void Step_ZombieOnASpikeTrap_IsHurtAndWearsTheTrap()
    {
        GameWorld world = TestWorlds.Empty();
        GridCell cell = GameWorld.MainOrigin.Offset(10, 10);
        Building trap = world.Camp.PlaceFinished(BuildingKind.SpikeTrap, cell, 0);
        Zombie walker = world.Horde.Spawn(world.Ids, ZombieKind.Walker, cell.Center, isWaveBorn: false);

        world.Horde.Step(world, 1f);

        walker.Health.ShouldBeLessThan(walker.Spec.Health);
        trap.Health.ShouldBeLessThan(trap.Stats.Health);
    }

    [Fact]
    public void Hear_ZombieInEarshot_TurnsTowardTheNoise()
    {
        GameWorld world = TestWorlds.Empty();
        Zombie near = world.Horde.Spawn(world.Ids, ZombieKind.Walker, new MapPoint(100f, 100f), isWaveBorn: false);
        Zombie far = world.Horde.Spawn(world.Ids, ZombieKind.Walker, new MapPoint(300f, 300f), isWaveBorn: false);

        world.Horde.Hear(new MapPoint(120f, 100f), 50f);
        for (int tick = 0; tick < 100; tick++)
        {
            world.Horde.Step(world, GameSimulation.TickSeconds);
        }

        near.Position.X.ShouldBeGreaterThan(104f);
        far.LureSeconds.ShouldBeLessThanOrEqualTo(0f);
    }

    [Fact]
    public void Step_WaveZombieBurnedByDaylight_IsNotCountedAsKilled()
    {
        GameWorld world = TestWorlds.Empty();
        world.Horde.Spawn(world.Ids, ZombieKind.Walker, new MapPoint(100f, 100f), isWaveBorn: true);

        for (int tick = 0; tick < 500; tick++)
        {
            world.Horde.Step(world, GameSimulation.TickSeconds);
        }

        world.Horde.Count.ShouldBe(0);
        world.Tally.ZombiesKilled.ShouldBe(0);
    }

    [Fact]
    public void Step_ZombieKilledByASpikeTrap_IsCountedAsKilled()
    {
        GameWorld world = TestWorlds.Empty();
        GridCell cell = GameWorld.MainOrigin.Offset(10, 10);
        world.Camp.PlaceFinished(BuildingKind.SpikeTrap, cell, 0);
        Zombie walker = world.Horde.Spawn(world.Ids, ZombieKind.Walker, cell.Center, isWaveBorn: false);
        walker.Health = 1f;

        world.Horde.Step(world, 1f);

        world.Tally.ZombiesKilled.ShouldBe(1);
    }

    [Fact]
    public void Step_ZombiesCrowdedAtAWall_AreNotPushedIntoIt()
    {
        GameWorld world = TestWorlds.Empty();
        GridCell wall = GameWorld.MainOrigin.Offset(10, 10);
        world.Camp.PlaceFinished(BuildingKind.Wall, wall, 0);
        float edge = wall.X * GridCell.Size;
        float z = wall.Center.Z;
        Zombie back = world.Horde.Spawn(world.Ids, ZombieKind.Walker, new MapPoint(edge - 0.3f, z), isWaveBorn: false);
        Zombie front = world.Horde.Spawn(world.Ids, ZombieKind.Walker, new MapPoint(edge - 0.05f, z), isWaveBorn: false);

        world.Horde.Step(world, 0f);

        GridCell.At(front.Position).ShouldNotBe(wall);
        back.Position.X.ShouldBeLessThan(edge - 0.3f);
    }
}
