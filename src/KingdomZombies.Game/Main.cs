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
    // The engine tests in tests/KingdomZombies.Game.Tests wait for these lines.
    private const string StartedMessage = "KingdomZombies started";
    private const string WorldShownMessage = "KingdomZombies world shown";

    private PlayScene? _scene;
    private LanBeacon? _beacon;
    private bool _hasHadGuest;

    // Set in _Ready.
    private GameLink _link = null!;
    private MainMenu _menu = null!;
    private RunOptions _options = null!;

    public override void _Ready()
    {
        _options = RunOptions.From(OS.GetCmdlineUserArgs());
        _link = new GameLink { Name = "Link", Received = OnReceived, Lost = Leave };
        AddChild(_link);
        _menu = new MainMenu();
        AddChild(_menu);
        _menu.Setup(name => Host(name, GameLink.DefaultPort, GD.Randi(), skipSeconds: 0f), Join);
        GD.Print(StartedMessage);
        if (_options.ShowsMenu && _options.SnapPath is string path)
        {
            ScreenSnap snap = new();
            AddChild(snap);
            snap.Setup(path, _options.SnapSeconds);
        }

        if (_options.IsHost)
        {
            Host("Host", _options.Port, seed: 1, _options.SkipSeconds);
        }
        else if (_options.JoinAddress is string address)
        {
            Join(address, _options.Port, "Guest");
        }
    }

    public override void _Process(double delta)
    {
        // A check that hosts for another process ends once that guest has come and gone.
        _hasHadGuest |= _link.PlayerCount > 1;
        if (_options.EndsWhenLeft && _hasHadGuest && _link.PlayerCount <= 1)
        {
            GetTree().Quit();
        }
    }

    private void Host(string playerName, int port, ulong seed, float skipSeconds)
    {
        Error error = _link.Host(playerName, port, seed, skipSeconds);
        if (error != Error.Ok)
        {
            _menu.Say($"The game cannot be hosted on port {port}: {error}. Is another game running?");
            return;
        }

        // A run without a screen is a check: it does not announce itself to the network.
        if (DisplayServer.GetName() != "headless")
        {
            _beacon = new LanBeacon();
            AddChild(_beacon);
            _beacon.Setup(playerName, port, () => _link.PlayerCount);
        }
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

        Retire(_scene);
        _scene = new PlayScene();
        AddChild(_scene);
        _scene.Setup(_link, () => Leave(""));
        _menu.Close();
        GD.Print(WorldShownMessage);
        string[] arguments = OS.GetCmdlineUserArgs();
        if (SmokeRun.IsAsked(arguments))
        {
            SmokeRun smoke = new();
            _scene.AddChild(smoke);
            smoke.Setup(_scene, _link, arguments);
            _scene.IsUnattended = true;
        }

        if (_options.EndsOnWorld)
        {
            GetTree().CreateTimer(0.5d).Timeout += () => GetTree().Quit();
        }
    }

    // Takes a scene out of the game. It is freed at the end of the frame, and until then it must not run: its own
    // frame would capture the mouse again after the menu freed it.
    private static void Retire(PlayScene? scene)
    {
        if (scene is not null)
        {
            scene.ProcessMode = ProcessModeEnum.Disabled;
            scene.QueueFree();
        }
    }

    // Ends the game on this machine and goes back to the menu, with a line about why.
    private void Leave(string reason)
    {
        Retire(_scene);
        _scene = null;
        _beacon?.QueueFree();
        _beacon = null;
        _link.Close();
        _menu.Open(reason);
        Input.MouseMode = Input.MouseModeEnum.Visible;
    }
}
