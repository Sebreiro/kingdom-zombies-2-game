using System;
using System.Globalization;
using System.Linq;
using Godot;
using KingdomZombies.Application.Messages;
using KingdomZombies.Game.Lan;
using KingdomZombies.Game.Play;

namespace KingdomZombies.Game;

/// <summary>
/// The root node of the main scene and the composition root: it creates the link between the players and, once the
/// host has sent the world, the scene that shows it.
/// </summary>
public sealed partial class Main : Node
{
    // The engine boot test in tests/KingdomZombies.Game.Tests waits for this line.
    private const string StartedMessage = "KingdomZombies started";

    private PlayScene? _scene;

    // Set in _Ready.
    private GameLink _link = null!;

    public override void _Ready()
    {
        _link = new GameLink { Name = "Link", Received = OnReceived, Lost = OnLost };
        AddChild(_link);
        GD.Print(StartedMessage);
        string[] arguments = OS.GetCmdlineUserArgs();
        if (arguments.Contains("--host", StringComparer.Ordinal))
        {
            string? port = arguments.FirstOrDefault(argument => argument.StartsWith("--port=", StringComparison.Ordinal));
            Error error = _link.Host("Host", port is null ? GameLink.DefaultPort : int.Parse(port[7..], CultureInfo.InvariantCulture), seed: 1);
            if (error != Error.Ok)
            {
                GD.PushError($"The game cannot be hosted: {error}.");
            }
        }
    }

    private void OnReceived(HostMessage message)
    {
        if (message is WorldMessage)
        {
            _scene?.QueueFree();
            _scene = new PlayScene();
            AddChild(_scene);
            _scene.Setup(_link);
            string[] arguments = OS.GetCmdlineUserArgs();
            if (SmokeRun.IsAsked(arguments))
            {
                SmokeRun smoke = new();
                _scene.AddChild(smoke);
                smoke.Setup(_scene, arguments);
                _scene.IsUnattended = true;
            }

            GD.Print("KingdomZombies world shown");
            return;
        }

        _scene?.Handle(message);
    }

    private void OnLost(string reason)
    {
        GD.Print($"Left the game: {reason}");
        _scene?.QueueFree();
        _scene = null;
        _link.Close();
    }
}
