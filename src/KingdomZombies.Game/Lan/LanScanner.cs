using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Godot;

namespace KingdomZombies.Game.Lan;

/// <summary>Listens for the games hosted on the local network.</summary>
public sealed partial class LanScanner : Node
{
    private const double ForgetSeconds = 3.5d;

    private readonly PacketPeerUdp _socket = new();
    private readonly Dictionary<string, (LanGame Game, double Age)> _found = new(StringComparer.Ordinal);
    private bool _isListening;

    /// <summary>The games heard in the last seconds.</summary>
    public IReadOnlyList<LanGame> Games => [.. _found.Values.Select(entry => entry.Game)];

    public override void _Ready()
    {
        _isListening = _socket.Bind(LanBeacon.Port, "0.0.0.0") == Error.Ok;
    }

    public override void _Process(double delta)
    {
        foreach (string key in _found.Keys.ToList())
        {
            (LanGame game, double age) = _found[key];
            if (age + delta > ForgetSeconds)
            {
                _found.Remove(key);
            }
            else
            {
                _found[key] = (game, age + delta);
            }
        }

        while (_isListening && _socket.GetAvailablePacketCount() > 0)
        {
            string[] fields = Encoding.UTF8.GetString(_socket.GetPacket()).Split('|', 5);
            string address = _socket.GetPacketIP();
            if (fields.Length == 5 && fields[0] == LanBeacon.Tag
                && int.TryParse(fields[1], NumberStyles.None, CultureInfo.InvariantCulture, out int port)
                && int.TryParse(fields[2], NumberStyles.None, CultureInfo.InvariantCulture, out int players))
            {
                // A host with several adapters is heard at several addresses: the list shows the first. The game's
                // own number is the key, so two hosts with the same name are two lines.
                string key = fields[3];
                if (!_found.TryGetValue(key, out (LanGame Game, double Age) known) || known.Game.Address == address)
                {
                    _found[key] = (new LanGame(fields[4], address, port, players), 0d);
                }
            }
        }
    }

    public override void _ExitTree()
    {
        _socket.Close();
    }
}
