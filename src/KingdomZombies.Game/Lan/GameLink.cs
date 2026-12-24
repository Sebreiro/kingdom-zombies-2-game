using System;
using System.Collections.Generic;
using Godot;
using KingdomZombies.Application.Codec;
using KingdomZombies.Application.Commands;
using KingdomZombies.Application.Messages;
using KingdomZombies.Application.Mirror;
using KingdomZombies.Application.Sessions;
using KingdomZombies.Core.Simulation;

namespace KingdomZombies.Game.Lan;

/// <summary>
/// The connection between the players of one game. On the host it owns the session, steps it and sends what it
/// lists; on every machine it keeps the player's mirror of the world up to date and carries the player's commands.
/// The host's own screen is fed the same messages as everyone else's.
/// </summary>
public sealed partial class GameLink : Node
{
    public const int DefaultPort = 47800;
    private const int HostId = 1;
    private const int MostPlayers = 8;
    private const int MostStepsAFrame = 4;

    // A message longer than this does not fit one packet, so it is sent the way that puts the pieces together again.
    private const int MostLooseBytes = 1300;

    private readonly HashSet<int> _joined = [];
    private GameSession? _session;
    private string _playerName = "";
    private double _owed;
    private bool _isGuest;

    /// <summary>The world as this player knows it.</summary>
    public ClientWorld Client { get; private set; } = new();

    public bool IsHost => _session is not null;

    /// <summary>
    /// The world this machine hosts, or null on the machine of a guest. Only a check without a person reaches into
    /// it: the game itself reads the mirror and sends commands.
    /// </summary>
    public GameWorld? HostedWorld => _session?.World;

    /// <summary>The players in the game, the host included. Only the host counts them.</summary>
    public int PlayerCount => _joined.Count + 1;

    /// <summary>Called after a message from the host was taken into the mirror.</summary>
    public Action<HostMessage>? Received { get; set; }

    /// <summary>Called when the connection to the host is lost or cannot be made.</summary>
    public Action<string>? Lost { get; set; }

    /// <summary>Starts a game on this machine and joins it.</summary>
    public Error Host(string playerName, int port, ulong seed, float skipSeconds = 0f)
    {
        ENetMultiplayerPeer peer = new();
        Error error = peer.CreateServer(port, MostPlayers);
        if (error != Error.Ok)
        {
            return error;
        }

        Multiplayer.MultiplayerPeer = peer;
        Multiplayer.PeerDisconnected += OnPeerLeft;
        _session = new GameSession(seed);
        for (float skipped = 0f; skipped < skipSeconds; skipped += GameSimulation.TickSeconds)
        {
            _session.Step();
        }

        _session.TakeOutgoing();
        Deliver(_session.Join(HostId, playerName));
        return Error.Ok;
    }

    /// <summary>Joins the game hosted at an address.</summary>
    public Error Join(string address, int port, string playerName)
    {
        ENetMultiplayerPeer peer = new();
        Error error = peer.CreateClient(address, port);
        if (error != Error.Ok)
        {
            return error;
        }

        _playerName = playerName;
        _isGuest = true;
        Multiplayer.MultiplayerPeer = peer;
        Multiplayer.ConnectedToServer += OnConnected;
        Multiplayer.ConnectionFailed += OnConnectionFailed;
        Multiplayer.ServerDisconnected += OnServerGone;
        return Error.Ok;
    }

    /// <summary>Asks the host to do something for this player.</summary>
    public void Send(PlayerCommand command, bool isReliable = true)
    {
        if (_session is not null)
        {
            _session.Apply(HostId, command);
        }
        else if (Multiplayer.MultiplayerPeer?.GetConnectionStatus() == MultiplayerPeer.ConnectionStatus.Connected)
        {
            RpcId(HostId, isReliable ? MethodName.TakeCommand : MethodName.TakeLooseCommand, MessageCodec.Encode(command));
        }
    }

    /// <summary>Leaves the game. On the host this ends it for everyone.</summary>
    public void Close()
    {
        if (_session is not null)
        {
            Multiplayer.PeerDisconnected -= OnPeerLeft;
        }

        if (_isGuest)
        {
            _isGuest = false;
            Multiplayer.ConnectedToServer -= OnConnected;
            Multiplayer.ConnectionFailed -= OnConnectionFailed;
            Multiplayer.ServerDisconnected -= OnServerGone;
        }

        Multiplayer.MultiplayerPeer?.Close();
        Multiplayer.MultiplayerPeer = null;
        _session = null;
        _joined.Clear();
        Client = new ClientWorld();
    }

    public override void _PhysicsProcess(double delta)
    {
        if (_session is null)
        {
            return;
        }

        _owed += delta;
        int steps = 0;
        while (_owed >= GameSimulation.TickSeconds && steps < MostStepsAFrame)
        {
            _session.Step();
            _owed -= GameSimulation.TickSeconds;
            steps++;
        }

        // A machine that cannot keep up lets the world run slower instead of falling further behind.
        _owed = Math.Min(_owed, GameSimulation.TickSeconds);
        foreach (Outgoing outgoing in _session.TakeOutgoing())
        {
            Route(outgoing);
        }
    }

    public override void _ExitTree()
    {
        Close();
    }

    private void Route(Outgoing outgoing)
    {
        bool isForAll = outgoing.PlayerId == 0;
        if (isForAll || outgoing.PlayerId == HostId)
        {
            Deliver(outgoing.Message);
        }

        if (_joined.Count == 0 || outgoing.PlayerId == HostId)
        {
            return;
        }

        byte[] bytes = MessageCodec.Encode(outgoing.Message);
        StringName method = outgoing.IsReliable || bytes.Length > MostLooseBytes ? MethodName.TakeMessage : MethodName.TakeLooseMessage;
        foreach (int peer in _joined)
        {
            if (isForAll || peer == outgoing.PlayerId)
            {
                RpcId(peer, method, bytes);
            }
        }
    }

    private void Deliver(HostMessage message)
    {
        Client.Apply(message);
        Received?.Invoke(message);
    }

    private void OnConnected()
    {
        RpcId(HostId, MethodName.Hello, _playerName);
    }

    private void OnConnectionFailed()
    {
        Lost?.Invoke("The host did not answer.");
    }

    private void OnServerGone()
    {
        Lost?.Invoke("The host ended the game.");
    }

    private void OnPeerLeft(long peer)
    {
        if (_joined.Remove((int)peer))
        {
            _session?.Leave((int)peer);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void Hello(string playerName)
    {
        int peer = Multiplayer.GetRemoteSenderId();
        if (_session is null || !_joined.Add(peer))
        {
            return;
        }

        string name = playerName.Length > 24 ? playerName[..24] : playerName;
        RpcId(peer, MethodName.TakeMessage, MessageCodec.Encode(_session.Join(peer, name)));
    }

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void TakeCommand(byte[] bytes)
    {
        ApplyCommand(bytes);
    }

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.UnreliableOrdered)]
    private void TakeLooseCommand(byte[] bytes)
    {
        ApplyCommand(bytes);
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void TakeMessage(byte[] bytes)
    {
        Deliver(MessageCodec.DecodeHost(bytes));
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.UnreliableOrdered)]
    private void TakeLooseMessage(byte[] bytes)
    {
        Deliver(MessageCodec.DecodeHost(bytes));
    }

    private void ApplyCommand(byte[] bytes)
    {
        int peer = Multiplayer.GetRemoteSenderId();
        if (_session is null || !_joined.Contains(peer))
        {
            return;
        }

        try
        {
            _session.Apply(peer, MessageCodec.DecodeCommand(bytes));
        }
        catch (Exception exception) when (exception is System.Text.Json.JsonException or System.IO.InvalidDataException)
        {
            GD.PushWarning($"Player {peer} sent a command that cannot be read: {exception.Message}");
        }
    }
}
