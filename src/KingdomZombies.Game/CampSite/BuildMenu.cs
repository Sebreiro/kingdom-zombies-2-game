using System;
using System.Linq;
using Godot;
using KingdomZombies.Application.Mirror;
using KingdomZombies.Core.Camp;
using KingdomZombies.Game.Hud;
using KingdomZombies.Game.Lan;

namespace KingdomZombies.Game.CampSite;

/// <summary>The list of buildings the camp can put up, with what each costs.</summary>
public sealed partial class BuildMenu : Control
{
    private string _shown = "";

    // Set in _Ready.
    private VBoxContainer _list = null!;

    // Set in Setup.
    private GameLink _link = null!;
    private Action<BuildingKind> _chosen = null!;

    public override void _Ready()
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        Visible = false;
        PanelContainer panel = UiKit.Panel();
        panel.SetAnchorsAndOffsetsPreset(LayoutPreset.Center);
        panel.GrowHorizontal = GrowDirection.Both;
        panel.GrowVertical = GrowDirection.Both;
        AddChild(panel);
        _list = new VBoxContainer();
        panel.AddChild(_list);
    }

    /// <summary>Takes the link and what to call with the building the player chose.</summary>
    public void Setup(GameLink link, Action<BuildingKind> chosen)
    {
        _link = link;
        _chosen = chosen;
    }

    public void Open()
    {
        _shown = "";
        Visible = true;
    }

    public void Close()
    {
        Visible = false;
    }

    public override void _Process(double delta)
    {
        if (!Visible)
        {
            return;
        }

        ClientWorld client = _link.Client;
        BuildOption[] options = [.. client.BuildOptions()];
        string look = string.Join('|', options.Select(option => $"{option.IsUnlocked}{option.IsAffordable}"));
        if (look == _shown)
        {
            return;
        }

        _shown = look;
        foreach (Node old in _list.GetChildren())
        {
            old.QueueFree();
        }

        _list.AddChild(UiKit.Label("Build", 24, UiKit.Accent));
        _list.AddChild(UiKit.Label("Choose a building, then place it: left click puts it down, R turns it, right click ends.", 14));
        foreach (BuildOption option in options)
        {
            _list.AddChild(Row(option));
        }
    }

    private Button Row(BuildOption option)
    {
        BuildingDefinition definition = option.Definition;
        string cost = string.Join(", ", definition.Levels[0].Cost.Select(price => $"{price.Value} {_link.Client.Catalog[price.Key].Name}"));
        string note = option.IsUnlocked ? cost : $"needs camp level {definition.MainLevelNeeded}";
        Button button = UiKit.Button($"{definition.Name}   -   {note}", () => _chosen(definition.Kind));
        button.Alignment = HorizontalAlignment.Left;
        button.Disabled = !option.IsUnlocked || !option.IsAffordable;
        button.CustomMinimumSize = new Vector2(520f, 0f);
        return button;
    }
}
