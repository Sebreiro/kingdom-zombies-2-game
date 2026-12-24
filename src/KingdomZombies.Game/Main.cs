using System;
using System.Globalization;
using System.Linq;
using Godot;
using KingdomZombies.Application.Messages;
using KingdomZombies.Game.Lan;
using KingdomZombies.Game.Menu;
using KingdomZombies.Game.Play;

namespace KingdomZombies.Game;

/// <summary>
/// The root node of the main scene and the composition root: it shows the menu, creates the link between the
/// players and, once the host has sent the world, the scene that shows it.
/// </summary>
public sealed partial class Main : Node
{
    // The engine boot test in tests/KingdomZombies.Game.Tests waits for this line.
    private const string StartedMessage = "KingdomZombies started";

    private PlayScene? _scene;
    private LanBeacon? _beacon;

    // Set in _Ready.
    private GameLink _link = null!;
    private MainMenu _menu = null!;

    public override void _Ready()
    {
        _link = new GameLink { Name = "Link", Received = OnReceived, Lost = OnLost };
        AddChild(_link);
        _menu = new MainMenu();
        AddChild(_menu);
        _menu.Setup(name => Host(name, GameLink.DefaultPort, GD.Randi()), Join);
        GD.Print(StartedMessage);
        string[] arguments = OS.GetCmdlineUserArgs();
        if (arguments.Contains("--menu", StringComparer.Ordinal) && SmokeRun.ValueOf(arguments, "--snap=") is string path)
        {
            ScreenSnap snap = new();
            AddChild(snap);
            snap.Setup(path, double.Parse(SmokeRun.ValueOf(arguments, "--snap-after=") ?? "3", CultureInfo.InvariantCulture));
        }

        if (arguments.Contains("--host", StringComparer.Ordinal))
        {
            string? port = arguments.FirstOrDefault(argument => argument.StartsWith("--port=", StringComparison.Ordinal));
            float skip = float.Parse(SmokeRun.ValueOf(arguments, "--skip=") ?? "0", CultureInfo.InvariantCulture);
            Host("Host", port is null ? GameLink.DefaultPort : int.Parse(port[7..], CultureInfo.InvariantCulture), seed: 1, skip);
        }
        else if (arguments.FirstOrDefault(argument => argument.StartsWith("--join=", StringComparison.Ordinal)) is string join)
        {
            Join(join[7..], GameLink.DefaultPort, "Guest");
        }
    }

    private void Host(string playerName, int port, ulong seed, float skipSeconds = 0f)
    {
        Error error = _link.Host(playerName, port, seed, skipSeconds);
        if (error != Error.Ok)
        {
            _menu.Say($"The game cannot be hosted on port {port}: {error}. Is another game running?");
            return;
        }

        _beacon = new LanBeacon();
        AddChild(_beacon);
        _beacon.Setup(playerName, port, () => _link.PlayerCount);
    }

    private void Join(string address, int port, string playerName)
    {
        if (address.Length == 0)
        {
            _menu.Say("Type the address of the host first.");
            return;
        }

        Error error = _link.Join(address, port, playerName);
        _menu.Say(error == Error.Ok ? $"Joining {address}..." : $"Cannot join {address}: {error}.");
    }

    private void OnReceived(HostMessage message)
    {
        if (message is not WorldMessage)
        {
            _scene?.Handle(message);
            return;
        }

        _scene?.QueueFree();
        _scene = new PlayScene();
        AddChild(_scene);
        _scene.Setup(_link, () => Leave(""));
        _menu.Close();
        GD.Print("KingdomZombies world shown");
        string[] arguments = OS.GetCmdlineUserArgs();
        if (SmokeRun.IsAsked(arguments))
        {
            SmokeRun smoke = new();
            _scene.AddChild(smoke);
            smoke.Setup(_scene, _link, arguments);
            _scene.IsUnattended = true;
        }
    }

    private void OnLost(string reason)
    {
        Leave(reason);
    }

    // Ends the game on this machine and goes back to the menu.
    private void Leave(string reason)
    {
        _scene?.QueueFree();
        _scene = null;
        _beacon?.QueueFree();
        _beacon = null;
        _link.Close();
        _menu.Open(reason);
        Input.MouseMode = Input.MouseModeEnum.Visible;
    }
}
