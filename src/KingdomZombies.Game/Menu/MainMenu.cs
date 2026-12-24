using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using KingdomZombies.Game.Hud;
using KingdomZombies.Game.Lan;

namespace KingdomZombies.Game.Menu;

/// <summary>The first screen: host a game, or join one on the local network by picking it from a list or typing its address.</summary>
public sealed partial class MainMenu : Control
{
    private string _shownGames = "none";
    private LanScanner? _scanner;

    // Set in _Ready.
    private LineEdit _name = null!;
    private LineEdit _address = null!;
    private Label _status = null!;
    private VBoxContainer _games = null!;

    // Set in Setup.
    private Action<string> _host = null!;
    private Action<string, int, string> _join = null!;

    public override void _Ready()
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        ColorRect back = new() { Color = new Color(0.05f, 0.07f, 0.06f) };
        back.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        AddChild(back);
        PanelContainer panel = UiKit.Panel(24);
        panel.SetAnchorsAndOffsetsPreset(LayoutPreset.Center);
        panel.GrowHorizontal = GrowDirection.Both;
        panel.GrowVertical = GrowDirection.Both;
        AddChild(panel);
        VBoxContainer list = new() { CustomMinimumSize = new Vector2(480f, 0f) };
        list.AddThemeConstantOverride("separation", 10);
        panel.AddChild(list);
        list.AddChild(UiKit.Label("KingdomZombies 2", 40, UiKit.Accent));
        list.AddChild(UiKit.Label("Hold the camp. Every night from the second, they come.", 16));
        list.AddChild(UiKit.Label("Your name"));
        _name = new LineEdit { Text = "Survivor", MaxLength = 24 };
        list.AddChild(_name);
        list.AddChild(UiKit.Button("Host a game", () => _host(PlayerName())));
        list.AddChild(UiKit.Label("Games on the local network", 18));
        _games = new VBoxContainer();
        list.AddChild(_games);
        list.AddChild(UiKit.Label("Or type the address of the host"));
        _address = new LineEdit { PlaceholderText = "192.168.0.10" };
        list.AddChild(_address);
        list.AddChild(UiKit.Button("Join at this address", () => _join(_address.Text.Trim(), GameLink.DefaultPort, PlayerName())));
        _status = UiKit.Label("", 16, UiKit.Bad);
        list.AddChild(_status);
        list.AddChild(UiKit.Button("Quit", () => GetTree().Quit()));
        Open("");
    }

    /// <summary>Takes what to call to host a game under a name, and to join one at an address and port under a name.</summary>
    public void Setup(Action<string> host, Action<string, int, string> join)
    {
        _host = host;
        _join = join;
    }

    /// <summary>Shows the menu with a line about why the player is back here, and listens for games again.</summary>
    public void Open(string status)
    {
        Visible = true;
        _status.Text = status;
        _shownGames = "none";

        // A run without a screen is a check: it must not take the port a real game on this machine listens on.
        if (_scanner is null && DisplayServer.GetName() != "headless")
        {
            _scanner = new LanScanner();
            AddChild(_scanner);
        }
    }

    /// <summary>Hides the menu and lets go of the port it listens on, so another game on this machine can listen.</summary>
    public void Close()
    {
        Visible = false;
        _scanner?.QueueFree();
        _scanner = null;
    }

    /// <summary>Shows a line about what went wrong or what is going on.</summary>
    public void Say(string status)
    {
        _status.Text = status;
    }

    public override void _Process(double delta)
    {
        IReadOnlyList<LanGame> found = _scanner?.Games ?? [];
        string look = string.Join('|', found.Select(game => $"{game.Address}:{game.Port}:{game.Players}:{game.HostName}"));
        if (!Visible || look == _shownGames)
        {
            return;
        }

        _shownGames = look;
        foreach (Node old in _games.GetChildren())
        {
            old.QueueFree();
        }

        foreach (LanGame game in found)
        {
            _games.AddChild(UiKit.Button($"{game.HostName}  -  {game.Players} playing  -  {game.Address}", () => _join(game.Address, game.Port, PlayerName())));
        }

        if (found.Count == 0)
        {
            _games.AddChild(UiKit.Label("None found yet.", 14));
        }
    }

    private string PlayerName()
    {
        string name = _name.Text.Trim();
        return name.Length == 0 ? "Survivor" : name;
    }
}
