using System;
using System.Linq;
using Godot;
using KingdomZombies.Game.Hud;

namespace KingdomZombies.Game.Menu;

/// <summary>The screen behind the Esc key: the keys of the game, the address friends join at, and the way out.</summary>
public sealed partial class PauseMenu : Control
{
    private const string Keys =
        "W A S D  walk          Shift  sprint          Space  jump\n"
        + "C  crouch          X  lie down          Q E  lean\n"
        + "Left mouse  fire or swing          Right mouse  aim\n"
        + "R  reload          B  fire mode          T  clear a jam          L  light\n"
        + "Page Up, Page Down  set the sights further, nearer\n"
        + "1 2 3 4  first weapon, second weapon, sidearm, hand weapon\n"
        + "F  use, search, talk          Tab  gear and stash\n"
        + "N  build          G  put the log down          H  alarm bell";

    // Set in Setup.
    private Action _leave = null!;

    public override void _Ready()
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        Visible = false;
        PanelContainer panel = UiKit.Panel(20);
        panel.SetAnchorsAndOffsetsPreset(LayoutPreset.Center);
        panel.GrowHorizontal = GrowDirection.Both;
        panel.GrowVertical = GrowDirection.Both;
        AddChild(panel);
        VBoxContainer list = new();
        list.AddThemeConstantOverride("separation", 10);
        panel.AddChild(list);
        list.AddChild(UiKit.Label("Paused for you only: the world goes on", 22, UiKit.Accent));
        list.AddChild(UiKit.Label(Keys, 15));
        string[] addresses = [.. IP.GetLocalAddresses().Where(address => address.Contains('.', StringComparison.Ordinal)
            && !address.StartsWith("127.", StringComparison.Ordinal) && !address.StartsWith("169.254.", StringComparison.Ordinal))];
        list.AddChild(UiKit.Label("Friends on your network join at one of these addresses:", 15));
        list.AddChild(UiKit.Label(string.Join("\n", addresses.Take(6)), 15, UiKit.Accent));
        list.AddChild(UiKit.Button("Back to the game", Close));
        list.AddChild(UiKit.Button("Leave the game", () => _leave()));
        list.AddChild(UiKit.Button("Quit", () => GetTree().Quit()));
    }

    /// <summary>Takes what to call when the player leaves the game.</summary>
    public void Setup(Action leave)
    {
        _leave = leave;
    }

    public void Open()
    {
        Visible = true;
    }

    public void Close()
    {
        Visible = false;
    }
}
