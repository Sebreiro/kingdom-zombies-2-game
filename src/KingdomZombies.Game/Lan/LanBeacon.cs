using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Godot;

namespace KingdomZombies.Game.Lan;

/// <summary>Tells the local network once a second that a game is hosted here, so others find it without an address.</summary>
public sealed partial class LanBeacon : Node
{
    public const int Port = 47801;
    public const string Tag = "KZ2";

    private readonly PacketPeerUdp _socket = new();

    // Tells this game from another with the same name, and one game heard at two addresses from two games.
    private readonly uint _gameId = GD.Randi();
    private double _wait;

    // Set in Setup.
    private string _hostName = null!;
    private int _gamePort;
    private Func<int> _players = null!;

    public void Setup(string hostName, int gamePort, Func<int> players)
    {
        _hostName = hostName.Replace('|', ' ');
        _gamePort = gamePort;
        _players = players;
        _socket.SetBroadcastEnabled(true);
    }

    public override void _Process(double delta)
    {
        _wait -= delta;
        if (_wait > 0d)
        {
            return;
        }

        _wait = 1d;
        byte[] packet = Encoding.UTF8.GetBytes(string.Create(CultureInfo.InvariantCulture, $"{Tag}|{_gamePort}|{_players()}|{_gameId}|{_hostName}"));
        foreach (string address in Targets())
        {
            _socket.SetDestAddress(address, Port);
            _socket.PutPacket(packet);
        }
    }

    // The whole network, and the network of every adapter of this machine: a machine with several adapters sends
    // the first only through one of them.
    private static string[] Targets()
    {
        IEnumerable<string> own = IP.GetLocalAddresses()
            .Where(address => address.Contains('.', StringComparison.Ordinal) && !address.StartsWith("127.", StringComparison.Ordinal))
            .Select(address => $"{address[..address.LastIndexOf('.')]}.255");
        return [.. own.Prepend("255.255.255.255").Distinct(StringComparer.Ordinal)];
    }

    public override void _ExitTree()
    {
        _socket.Close();
    }
}
