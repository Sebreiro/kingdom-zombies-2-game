using System.Linq;
using KingdomZombies.Application.Commands;
using KingdomZombies.Application.Messages;
using KingdomZombies.Application.Sessions;
using KingdomZombies.Core.Camp;
using KingdomZombies.Core.Changes;
using KingdomZombies.Core.Geometry;
using KingdomZombies.Core.Health;
using KingdomZombies.Core.Horde;
using KingdomZombies.Core.Inventory;
using KingdomZombies.Core.Items.Catalog;
using KingdomZombies.Core.Simulation;
using KingdomZombies.Core.Survivors;
using Shouldly;
using Xunit;

namespace KingdomZombies.Application.Tests.Sessions;

public sealed class GameSessionTests
{
    private const int Player = 1;

    [Fact]
    public void Step_NewSession_AdvancesTickToOne()
    {
        GameSession session = new(seed: 1);

        session.Step();

        session.Tick.ShouldBe(1);
    }

    [Fact]
    public void Join_ANewPlayer_GetsTheWholeWorld()
    {
        GameSession session = new(seed: 1);

        WorldMessage world = session.Join(Player, "Ann");

        world.PlayerId.ShouldBe(Player);
        world.Rocks.ShouldNotBeEmpty();
        world.Sites.ShouldNotBeEmpty();
        world.Everything.Buildings.Count(building => building.Kind == BuildingKind.Tent).ShouldBe(3);
        world.Everything.Trees.ShouldNotBeEmpty();
        world.Everything.Survivors.Count.ShouldBe(CampStart.Population);
        world.Everything.Players!.Single().Name.ShouldBe("Ann");
        world.Now.Survivors.Count.ShouldBe(CampStart.Population);
    }

    [Fact]
    public void Step_TwoTicks_SendsEveryoneASnapshotAndThePlayerTheirOwnGear()
    {
        GameSession session = new(seed: 1);
        session.Join(Player, "Ann");

        session.Step();
        session.Step();

        Outgoing[] sent = [.. session.TakeOutgoing()];
        sent.Count(outgoing => outgoing.Message is SnapshotMessage && outgoing.PlayerId == 0 && !outgoing.IsReliable).ShouldBe(1);
        SelfMessage self = sent.Where(outgoing => outgoing.PlayerId == Player).Select(outgoing => outgoing.Message).OfType<SelfMessage>().Single();
        self.SurvivorId.ShouldNotBe(0);
        self.Gear.Pockets.Items.ShouldNotBeEmpty();
        session.TakeOutgoing().ShouldBeEmpty();
    }

    [Fact]
    public void Step_WhenNothingAboutThePlayerChanged_DoesNotRepeatTheirGear()
    {
        GameSession session = new(seed: 1);
        session.Join(Player, "Ann");
        Run(session, 4);
        session.TakeOutgoing();

        Run(session, 4);

        session.TakeOutgoing().Select(outgoing => outgoing.Message).OfType<SelfMessage>().ShouldBeEmpty();
    }

    [Fact]
    public void Apply_PoseCommand_MovesThePlayersSurvivor()
    {
        GameSession session = new(seed: 1);
        session.Join(Player, "Ann");

        session.Apply(Player, new PoseCommand(session.World.BodyOf(Player)!.Id, 210f, 190f, 1f, 0f, SurvivorAct.Run));
        Run(session, 2);

        SnapshotMessage snapshot = session.TakeOutgoing().Select(outgoing => outgoing.Message).OfType<SnapshotMessage>().Last();
        SurvivorState me = snapshot.Survivors.Single(survivor => survivor.Id == session.World.BodyOf(Player)!.Id);
        me.X.ShouldBe(210f);
        me.Act.ShouldBe(SurvivorAct.Run);
    }

    [Fact]
    public void Apply_PoseCommandForABodyThePlayerLeft_DoesNotMoveTheNewBody()
    {
        GameSession session = new(seed: 1);
        session.Join(Player, "Ann");
        Survivor body = session.World.BodyOf(Player)!;
        MapPoint before = body.Position;

        session.Apply(Player, new PoseCommand(body.Id + 100, 210f, 190f, 1f, 0f, SurvivorAct.Run));

        body.Position.ShouldBe(before);
    }

    [Fact]
    public void Apply_UseCommandWithABandageOnABleedingArm_StopsTheBleeding()
    {
        GameSession session = new(seed: 1);
        session.Join(Player, "Ann");
        Survivor body = session.World.BodyOf(Player)!;
        body.Health.Bleed(BodyPart.LeftArm, BleedLevel.Light);
        int bandage = body.Equipment.Pockets.Placements.First(placement => placement.Item.Template.Id == ItemIds.Bandage).Item.Id;

        session.Apply(Player, new UseCommand(bandage, BodyPart.LeftArm));

        body.Health.Bleeding(BodyPart.LeftArm).ShouldBe(BleedLevel.None);
        body.Equipment.Pockets.Placements.Count(placement => placement.Item.Template.Id == ItemIds.Bandage).ShouldBe(1);
    }

    [Fact]
    public void Apply_FireCommand_TellsEveryoneAboutTheShot()
    {
        GameSession session = new(seed: 1);
        session.Join(Player, "Ann");
        Run(session, 1);
        session.TakeOutgoing();

        session.Apply(Player, new FireCommand(200f, 210f, 1));
        Run(session, 1);

        ChangesMessage changes = session.TakeOutgoing().Select(outgoing => outgoing.Message).OfType<ChangesMessage>().First();
        changes.Events.ShouldContain(gameEvent => gameEvent.Kind == GameEventKind.Shot && gameEvent.AimZ == 210f);
    }

    [Fact]
    public void Apply_HitCommandForAShotThatWasFired_WoundsTheZombieOnce()
    {
        GameSession session = new(seed: 1);
        session.Join(Player, "Ann");
        Survivor body = session.World.BodyOf(Player)!;
        Zombie walker = session.World.Horde.Spawn(
            session.World.Ids, ZombieKind.Walker, body.Position + new MapPoint(0f, 30f), isWaveBorn: false);
        session.Apply(Player, new HoldCommand(EquipmentSlot.Sidearm));
        session.Apply(Player, new FireCommand(walker.Position.X, walker.Position.Z, 1));

        session.Apply(Player, new HitCommand(1, walker.Id, BodyPart.LeftLeg, 30f));
        float afterTheFirst = walker.Health;
        session.Apply(Player, new HitCommand(1, walker.Id, BodyPart.LeftLeg, 30f));

        afterTheFirst.ShouldBeLessThan(walker.Spec.Health);
        walker.Health.ShouldBe(afterTheFirst);
    }

    [Fact]
    public void Step_AfterTheStashChanged_SendsOnlyTheChangedTab()
    {
        GameSession session = new(seed: 1);
        session.Join(Player, "Ann");
        Run(session, 10);
        session.TakeOutgoing();

        session.World.Store(ItemIds.Scrap, 5);
        Run(session, 10);

        StashTabData[] tabs = [.. session.TakeOutgoing().Select(outgoing => outgoing.Message).OfType<ChangesMessage>().SelectMany(changes => changes.StashTabs)];
        tabs.Length.ShouldBe(1);
    }

    [Fact]
    public void Leave_APlayer_GivesTheirSurvivorBackToTheCamp()
    {
        GameSession session = new(seed: 1);
        session.Join(Player, "Ann");

        session.Leave(Player);

        session.World.Survivors.All.ShouldAllBe(survivor => survivor.IsNpc);
    }

    [Fact]
    public void Apply_PoseCommandUpOnAWatchtower_ShowsEveryoneTheSurvivorUp()
    {
        GameSession session = new(seed: 1);
        session.Join(Player, "Ann");
        Survivor body = session.World.BodyOf(Player)!;
        Building tower = session.World.Camp.PlaceFinished(BuildingKind.Watchtower, GameWorld.MainOrigin.Offset(6, 6), 0);

        session.Apply(Player, new PoseCommand(body.Id, tower.Center.X, tower.Center.Z, 0f, 0f, SurvivorAct.Idle, IsElevated: true));
        Run(session, 2);

        SnapshotMessage snapshot = session.TakeOutgoing().Select(outgoing => outgoing.Message).OfType<SnapshotMessage>().Last();
        snapshot.Survivors.Single(survivor => survivor.Id == body.Id).IsElevated.ShouldBeTrue();
    }

    [Fact]
    public void Join_BetweenAStashChangeAndItsUndo_SendsTheTabAgain()
    {
        GameSession session = new(seed: 1);
        session.Join(Player, "Ann");
        Run(session, 10);
        session.TakeOutgoing();
        Stash stash = session.World.Camp.Stash;
        GridPlacement taken = stash.Tabs[0].Placements[0];
        stash.Tabs[0].Remove(taken.Item);
        stash.Touch();

        session.Join(2, "Bob");
        stash.Tabs[0].TryPlace(taken.Item, taken.X, taken.Y, taken.IsRotated).ShouldBeTrue();
        stash.Touch();
        Run(session, 10);

        StashTabData[] tabs = [.. session.TakeOutgoing().Select(outgoing => outgoing.Message).OfType<ChangesMessage>().SelectMany(changes => changes.StashTabs)];
        tabs.Select(tab => tab.Index).ShouldContain(0);
    }

    private static void Run(GameSession session, int ticks)
    {
        for (int tick = 0; tick < ticks; tick++)
        {
            session.Step();
        }
    }
}
