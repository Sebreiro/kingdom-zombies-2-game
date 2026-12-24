using System;
using System.Globalization;
using System.Text;
using Godot;

namespace KingdomZombies.Game.Lan;

/// <summary>Tells the local network once a second that a game is hosted here, so others find it without an address.</summary>
public sealed partial class LanBeacon : Node
{
    public const int Port = 47801;
    public const string Tag = "KZ2";

    private readonly PacketPeerUdp _socket = new();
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
        _socket.SetDestAddress("255.255.255.255", Port);
    }

    public override void _Process(double delta)
    {
        _wait -= delta;
        if (_wait > 0d)
        {
            return;
        }

        _wait = 1d;
        string text = string.Create(CultureInfo.InvariantCulture, $"{Tag}|{_gamePort}|{_players()}|{_hostName}");
        _socket.PutPacket(Encoding.UTF8.GetBytes(text));
    }

    public override void _ExitTree()
    {
        _socket.Close();
    }
}
