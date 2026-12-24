using System.Linq;
using KingdomZombies.Application.Codec;
using KingdomZombies.Application.Commands;
using KingdomZombies.Application.Mirror;
using KingdomZombies.Application.Sessions;
using KingdomZombies.Core.Geometry;
using KingdomZombies.Core.Health;
using KingdomZombies.Core.Horde;
using KingdomZombies.Core.Inventory;
using KingdomZombies.Core.Survivors;
using Shouldly;
using Xunit;

namespace KingdomZombies.Application.Tests.Mirror;

public sealed class PlayerFateTests
{
    private const int Ann = 1;
    private const int Bob = 2;

    [Fact]
    public void Fate_BeforeTheHostSaidAnything_IsPlaying()
    {
        new ClientWorld().Fate.ShouldBe(PlayerFate.Playing);
    }

    [Fact]
    public void Fate_WithASurvivorToBe_IsPlaying()
    {
        GameSession session = new(seed: 5);
        ClientWorld client = Join(session, Ann, "Ann");

        client.Fate.ShouldBe(PlayerFate.Playing);
    }

    [Fact]
    public void Fate_AfterDyingWhileAnotherPlayerLives_IsDead()
    {
        GameSession session = new(seed: 5);
        ClientWorld ann = Join(session, Ann, "Ann");
        Join(session, Bob, "Bob");
        BuryEveryoneBut(session, Ann, Bob);

        session.World.Bury(session.World.BodyOf(Ann)!);
        Pump(session, ann, Ann, 2);

        ann.Fate.ShouldBe(PlayerFate.Dead);
        ann.Camp.IsLost.ShouldBeFalse();
    }

    [Fact]
    public void Fate_WhenTheLastSurvivorDies_IsCampLostWithTheTally()
    {
        GameSession session = new(seed: 5);
        ClientWorld ann = Join(session, Ann, "Ann");
        BuryEveryoneBut(session, Ann);
        int buried = session.World.Tally.SurvivorsLost;

        session.World.Bury(session.World.BodyOf(Ann)!);
        Pump(session, ann, Ann, 2);

        ann.Fate.ShouldBe(PlayerFate.CampLost);
        ann.Camp.SurvivorsLost.ShouldBe(buried + 1);
    }

    [Fact]
    public void Fate_OfAPlayerWhoJoinsWhenNoSurvivorIsFree_IsWaiting()
    {
        GameSession session = new(seed: 5);
        Join(session, Ann, "Ann");
        BuryEveryoneBut(session, Ann);

        ClientWorld bob = Join(session, Bob, "Bob");

        bob.Fate.ShouldBe(PlayerFate.Waiting);
    }

    [Fact]
    public void Apply_AKillByThePlayer_ShowsInTheCampAndBesideThePlayersName()
    {
        GameSession session = new(seed: 5);
        ClientWorld ann = Join(session, Ann, "Ann");
        Survivor body = session.World.BodyOf(Ann)!;
        Zombie walker = session.World.Horde.Spawn(
            session.World.Ids, ZombieKind.Walker, body.Position + new MapPoint(0f, 20f), isWaveBorn: false);
        session.Apply(Ann, new HoldCommand(EquipmentSlot.Sidearm));
        session.Apply(Ann, new FireCommand(walker.Position.X, walker.Position.Z, 1));

        session.Apply(Ann, new HitCommand(1, walker.Id, BodyPart.Head, 20f));
        Pump(session, ann, Ann, 2);

        ann.Camp.ZombiesKilled.ShouldBe(1);
        ann.Players.Single(player => player.Id == Ann).Kills.ShouldBe(1);
    }

    private static ClientWorld Join(GameSession session, int player, string name)
    {
        ClientWorld client = new();
        client.Apply(MessageCodec.DecodeHost(MessageCodec.Encode(session.Join(player, name))));
        Pump(session, client, player, 2);
        return client;
    }

    private static void BuryEveryoneBut(GameSession session, params int[] players)
    {
        int[] kept = [.. players.Select(player => session.World.BodyOf(player)!.Id)];
        foreach (Survivor survivor in session.World.Survivors.All.Where(survivor => !kept.Contains(survivor.Id)).ToList())
        {
            session.World.Bury(survivor);
        }
    }

    // Steps the host and hands one player what is meant for them, through the bytes as the network would.
    private static void Pump(GameSession session, ClientWorld client, int player, int ticks)
    {
        for (int tick = 0; tick < ticks; tick++)
        {
            session.Step();
            foreach (Outgoing outgoing in session.TakeOutgoing().Where(outgoing => outgoing.PlayerId == 0 || outgoing.PlayerId == player))
            {
                client.Apply(MessageCodec.DecodeHost(MessageCodec.Encode(outgoing.Message)));
            }
        }
    }
}
