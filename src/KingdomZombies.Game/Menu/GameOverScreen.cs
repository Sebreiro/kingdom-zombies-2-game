using System;
using System.Linq;
using Godot;
using KingdomZombies.Application.Mirror;
using KingdomZombies.Game.Hud;
using KingdomZombies.Game.Lan;

namespace KingdomZombies.Game.Menu;

/// <summary>
/// What a player sees when they are out of the game. While others still live it is a few lines at the top, over a
/// view of the camp: no survivor is left to be. When the last survivor is dead it is the end of the game, with what
/// the camp went through and the way out.
/// </summary>
public sealed partial class GameOverScreen : Control
{
    // Set in _Ready.
    private ColorRect _shade = null!;
    private PanelContainer _waiting = null!;
    private Label _waitingTitle = null!;
    private Label _waitingText = null!;
    private PanelContainer _end = null!;
    private Label _tally = null!;
    private Label _players = null!;

    // Set in Setup.
    private GameLink _link = null!;
    private Action _leave = null!;

    public override void _Ready()
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        MouseFilter = MouseFilterEnum.Ignore;
        Visible = false;
        _shade = new ColorRect { Color = new Color(0.2f, 0f, 0f, 0.6f), MouseFilter = MouseFilterEnum.Ignore };
        _shade.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        AddChild(_shade);
        BuildWaiting();
        BuildEnd();
    }

    /// <summary>Takes the link to the host and what to call when the player leaves the game.</summary>
    public void Setup(GameLink link, Action leave)
    {
        _link = link;
        _leave = leave;
    }

    public override void _Process(double delta)
    {
        ClientWorld client = _link.Client;
        PlayerFate fate = client.Fate;
        Visible = fate != PlayerFate.Playing;
        if (!Visible)
        {
            return;
        }

        bool isEnd = fate == PlayerFate.CampLost;
        _shade.Visible = isEnd;
        _end.Visible = isEnd;
        _waiting.Visible = !isEnd;
        if (isEnd)
        {
            _tally.Text = TallyOf(client);
            _players.Text = string.Join("\n", client.Players.OrderByDescending(player => player.Kills)
                .Select(player => $"{player.Name}:  {player.Kills} {(player.Kills == 1 ? "zombie" : "zombies")}"));
        }
        else
        {
            _waitingTitle.Text = fate == PlayerFate.Dead ? "YOU ARE DEAD" : "NO SURVIVOR IS FREE";
            _waitingText.Text = (fate == PlayerFate.Dead
                ? "Nobody is left for you to take over."
                : "Every survivor of this camp is played by someone.")
                + "\nYou are in the game again when a new survivor reaches the camp.";
        }
    }

    private static string TallyOf(ClientWorld client)
    {
        int nights = client.Day - 1;
        return $"The last survivor fell on day {client.Day}, {(client.IsNight ? "in the night" : "by daylight")}.\n"
            + $"Nights lived through: {nights}\n"
            + $"Zombies killed: {client.Camp.ZombiesKilled}\n"
            + $"Survivors buried: {client.Camp.SurvivorsLost}";
    }

    private static VBoxContainer ListIn(PanelContainer panel)
    {
        VBoxContainer list = new();
        list.AddThemeConstantOverride("separation", 10);
        panel.AddChild(list);
        return list;
    }

    private void BuildWaiting()
    {
        _waiting = UiKit.Panel(16);
        _waiting.SetAnchorsAndOffsetsPreset(LayoutPreset.CenterTop);
        _waiting.GrowHorizontal = GrowDirection.Both;
        _waiting.Position += new Vector2(0f, 70f);
        AddChild(_waiting);
        VBoxContainer list = ListIn(_waiting);
        _waitingTitle = UiKit.Label("", 26, UiKit.Bad);
        _waitingTitle.HorizontalAlignment = HorizontalAlignment.Center;
        _waitingText = UiKit.Label("", 16);
        _waitingText.HorizontalAlignment = HorizontalAlignment.Center;
        list.AddChild(_waitingTitle);
        list.AddChild(_waitingText);
        list.AddChild(UiKit.Button("Leave the game", () => _leave()));
    }

    private void BuildEnd()
    {
        _end = UiKit.Panel(28);
        _end.SetAnchorsAndOffsetsPreset(LayoutPreset.Center);
        _end.GrowHorizontal = GrowDirection.Both;
        _end.GrowVertical = GrowDirection.Both;
        AddChild(_end);
        VBoxContainer list = ListIn(_end);
        Label title = UiKit.Label("THE CAMP IS LOST", 44, UiKit.Bad);
        title.HorizontalAlignment = HorizontalAlignment.Center;
        _tally = UiKit.Label("", 18);
        _players = UiKit.Label("", 16, UiKit.Accent);
        list.AddChild(title);
        list.AddChild(_tally);
        list.AddChild(_players);
        list.AddChild(UiKit.Button("Back to the menu", () => _leave()));
        list.AddChild(UiKit.Button("Quit", () => GetTree().Quit()));
    }
}
