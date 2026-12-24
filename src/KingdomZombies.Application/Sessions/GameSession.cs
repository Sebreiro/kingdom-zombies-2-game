using System;
using System.Collections.Generic;
using System.Linq;
using KingdomZombies.Application.Codec;
using KingdomZombies.Application.Commands;
using KingdomZombies.Application.Messages;
using KingdomZombies.Core.Players;
using KingdomZombies.Core.Simulation;
using KingdomZombies.Core.Survivors;

namespace KingdomZombies.Application.Sessions;

/// <summary>
/// One game as the host runs it. Players join and leave, their commands change the world, and each step moves the
/// world on by one tick and lists what has to be sent to whom. The engine layer only carries the bytes.
/// </summary>
public sealed class GameSession
{
    /// <summary>The ticks between two messages about what moves.</summary>
    public const int SnapshotTicks = 2;

    private const int StashTicks = 10;

    private readonly ChangeCollector _collector = new();
    private readonly List<Outgoing> _outgoing = [];
    private readonly Dictionary<int, string> _selfSent = [];

    public GameSession(ulong seed)
        : this(WorldGenerator.Generate(seed))
    {
    }

    public GameSession(GameWorld world)
    {
        Simulation = new GameSimulation(world);
    }

    public GameSimulation Simulation { get; }

    public GameWorld World => Simulation.World;

    /// <summary>The simulation tick the session has reached.</summary>
    public long Tick => Simulation.Tick;

    /// <summary>Lets a player into the game and returns the whole world for them.</summary>
    public WorldMessage Join(int playerId, string name)
    {
        World.Join(playerId, name);
        _selfSent.Remove(playerId);
        _collector.SendStashAgain();
        return new WorldMessage
        {
            PlayerId = playerId,
            Rocks = [.. World.Rocks.Select(WorldCodec.ToData)],
            Sites = [.. World.Loot.Sites.Select(WorldCodec.ToData)],
            Everything = ChangeCollector.Everything(Simulation),
            Now = Snapshot(),
        };
    }

    public void Leave(int playerId)
    {
        World.Leave(playerId);
        _selfSent.Remove(playerId);
    }

    /// <summary>Does what a player asked for, when the rules allow it.</summary>
    public void Apply(int playerId, PlayerCommand command)
    {
        CommandRouter.Apply(World, playerId, command);
    }

    /// <summary>Advances the session by one simulation tick and lists the messages that tick calls for.</summary>
    public void Step()
    {
        Simulation.Step();
        ChangesMessage changes = _collector.Collect(Simulation, Tick % StashTicks == 0);
        if (!changes.IsEmpty)
        {
            _outgoing.Add(new Outgoing(0, IsReliable: true, changes));
        }

        if (Tick % SnapshotTicks == 0)
        {
            _outgoing.Add(new Outgoing(0, IsReliable: false, Snapshot()));
            foreach (PlayerSeat seat in World.Players.Values)
            {
                TellSelf(seat);
            }
        }
    }

    /// <summary>Returns the messages listed since the last call, oldest first.</summary>
    public IReadOnlyList<Outgoing> TakeOutgoing()
    {
        Outgoing[] taken = [.. _outgoing];
        _outgoing.Clear();
        return taken;
    }

    private SnapshotMessage Snapshot()
    {
        return new SnapshotMessage
        {
            Tick = Tick,
            ClockSeconds = World.Clock.Seconds,
            Survivors = [.. World.Survivors.All.Select(WorldCodec.ToState)],
            Zombies = [.. World.Horde.All.Select(WorldCodec.ToState)],
        };
    }

    // Sends a player their own body and gear when any of it changed since it was last sent.
    private void TellSelf(PlayerSeat seat)
    {
        Survivor? body = World.Survivors.Find(seat.SurvivorId);
        var reach = ItemReach.Of(World, seat.Id);
        string key = body is null
            ? "waiting"
            : FormattableString.Invariant(
                $"{body.Id}|{body.GearVersion}|{body.Health.Version}|{(int)body.Needs.Energy}|{(int)body.Needs.Water}|{reach?.Box?.Id}|{reach?.Other?.Id}|{reach?.Other?.GearVersion}|{reach?.HasStash}");
        if (_selfSent.TryGetValue(seat.Id, out string? sent) && sent == key)
        {
            return;
        }

        _selfSent[seat.Id] = key;
        SelfMessage message = body is null
            ? new SelfMessage()
            : new SelfMessage
            {
                SurvivorId = body.Id,
                Health = WorldCodec.ToData(body.Health, body.Needs),
                Gear = ItemCodec.ToData(body),
                Other = reach?.Other is Survivor other ? ItemCodec.ToData(other) : null,
                OpenBoxId = reach?.Box?.Id ?? 0,
                HasStash = reach?.HasStash ?? false,
            };
        _outgoing.Add(new Outgoing(seat.Id, IsReliable: true, message));
    }
}
