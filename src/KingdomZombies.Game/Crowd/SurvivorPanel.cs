using System;
using System.Linq;
using Godot;
using KingdomZombies.Application.Commands;
using KingdomZombies.Application.Messages;
using KingdomZombies.Application.Mirror;
using KingdomZombies.Core.Camp;
using KingdomZombies.Game.Hud;
using KingdomZombies.Game.Lan;

namespace KingdomZombies.Game.Crowd;

/// <summary>The screen of one survivor of the camp: who they are, where they work, and the buttons to change that.</summary>
public sealed partial class SurvivorPanel : Control
{
    private int _survivorId;
    private string _shown = "";

    // Set in _Ready.
    private VBoxContainer _list = null!;

    // Set in Setup.
    private GameLink _link = null!;
    private Action<int> _manageGear = null!;

    public override void _Ready()
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        Visible = false;
        PanelContainer panel = UiKit.Panel();
        panel.SetAnchorsAndOffsetsPreset(LayoutPreset.Center);
        panel.GrowHorizontal = GrowDirection.Both;
        panel.GrowVertical = GrowDirection.Both;
        AddChild(panel);
        _list = new VBoxContainer { CustomMinimumSize = new Vector2(420f, 0f) };
        panel.AddChild(_list);
    }

    /// <summary>Takes the link and what to call when the player wants to manage the gear of the survivor with a number.</summary>
    public void Setup(GameLink link, Action<int> manageGear)
    {
        _link = link;
        _manageGear = manageGear;
    }

    public void Open(int survivorId)
    {
        _survivorId = survivorId;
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
        if (!client.Survivors.TryGetValue(_survivorId, out SurvivorData? survivor) || survivor.PlayerId != 0)
        {
            Close();
            return;
        }

        BuildingData[] open = [.. client.Buildings.Values.Where(building => building.IsBuilt && building.Id != survivor.WorkplaceId
            && building.Workers.Count < BuildingCatalog.Of(building.Kind).Levels[building.Level - 1].Workers)];
        string look = $"{survivor.WorkplaceId}|{string.Join(',', open.Select(building => building.Id))}";
        if (look == _shown)
        {
            return;
        }

        _shown = look;
        foreach (Node old in _list.GetChildren())
        {
            old.QueueFree();
        }

        string work = client.Buildings.TryGetValue(survivor.WorkplaceId, out BuildingData? workplace)
            ? $"Works at: {BuildingCatalog.Of(workplace.Kind).Name}"
            : "Has no work: builds, mends and waits at the fire";
        _list.AddChild(UiKit.Label(survivor.Name, 24, UiKit.Accent));
        _list.AddChild(UiKit.Label(work));
        _list.AddChild(UiKit.Button("Manage their gear", () =>
        {
            Close();
            _manageGear(survivor.Id);
        }));
        foreach (BuildingData building in open)
        {
            BuildingDefinition definition = BuildingCatalog.Of(building.Kind);
            _list.AddChild(UiKit.Button(
                $"Work at: {definition.Name} ({building.Workers.Count} of {definition.Levels[building.Level - 1].Workers})",
                () => _link.Send(new AssignCommand(survivor.Id, building.Id))));
        }

        if (survivor.WorkplaceId != 0)
        {
            _list.AddChild(UiKit.Button("Take them off their work", () => _link.Send(new AssignCommand(survivor.Id, 0))));
        }

        _list.AddChild(UiKit.Button("Close", Close));
    }
}
