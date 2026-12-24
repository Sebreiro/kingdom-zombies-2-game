using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using KingdomZombies.Application.Codec;
using KingdomZombies.Application.Commands;
using KingdomZombies.Application.Messages;
using KingdomZombies.Application.Mirror;
using KingdomZombies.Core.Camp;
using KingdomZombies.Game.Hud;
using KingdomZombies.Game.Lan;

namespace KingdomZombies.Game.CampSite;

/// <summary>The screen of one building: its state, its workers, what it makes, and the upgrade and demolish buttons.</summary>
public sealed partial class BuildingPanel : Control
{
    private int _buildingId;
    private string _shown = "";

    // Set in _Ready.
    private VBoxContainer _list = null!;

    // Set in Setup.
    private GameLink _link = null!;
    private Action<int> _climb = null!;

    public override void _Ready()
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        Visible = false;
        PanelContainer panel = UiKit.Panel();
        panel.SetAnchorsAndOffsetsPreset(LayoutPreset.Center);
        panel.GrowHorizontal = GrowDirection.Both;
        panel.GrowVertical = GrowDirection.Both;
        AddChild(panel);
        _list = new VBoxContainer { CustomMinimumSize = new Vector2(460f, 0f) };
        panel.AddChild(_list);
    }

    /// <summary>Takes the link and what to call when the player climbs the tower with a given number.</summary>
    public void Setup(GameLink link, Action<int> climb)
    {
        _link = link;
        _climb = climb;
    }

    public void Open(int buildingId)
    {
        _buildingId = buildingId;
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
        if (!client.Buildings.TryGetValue(_buildingId, out BuildingData? building))
        {
            Close();
            return;
        }

        BuildingDefinition definition = BuildingCatalog.Of(building.Kind);
        BuildingLevel? next = building.Level < BuildingDefinition.MaximumLevel ? definition.Levels[building.Level] : null;
        int[] idle = [.. client.Survivors.Values.Where(survivor => survivor.PlayerId == 0 && survivor.WorkplaceId == 0).Select(survivor => survivor.Id)];
        string look = MessageCodec.ToText(building with { Health = MathF.Round(building.Health), WorkLeft = MathF.Ceiling(building.WorkLeft) })
            + (next is not null && client.CanAfford(next.Cost)) + string.Join(',', idle);
        if (look == _shown)
        {
            return;
        }

        _shown = look;
        foreach (Node old in _list.GetChildren())
        {
            old.QueueFree();
        }

        BuildingLevel stats = definition.Levels[building.Level - 1];
        _list.AddChild(UiKit.Label($"{definition.Name}, level {building.Level}", 24, UiKit.Accent));
        string state = !building.IsBuilt ? $"Being built: {building.WorkLeft:0} s of work left. Workers without a job build it; a hammer helps."
            : building.WorkLeft > 0f ? $"Being upgraded: {building.WorkLeft:0} s of work left"
            : $"Health {building.Health:0} of {stats.Health:0}";
        _list.AddChild(UiKit.Label(state));
        if (building.IsBuilt)
        {
            AddWork(client, building, definition, stats, idle);
            AddButtons(client, building, definition, next);
        }

        _list.AddChild(UiKit.Button("Close", Close));
    }

    private void AddWork(ClientWorld client, BuildingData building, BuildingDefinition definition, BuildingLevel stats, int[] idle)
    {
        if (stats.Workers > 0)
        {
            _list.AddChild(UiKit.Label($"Workers {building.Workers.Count} of {stats.Workers}", 18));
            foreach (int worker in building.Workers)
            {
                string name = client.Survivors.TryGetValue(worker, out SurvivorData? look) ? look.Name : "Worker";
                _list.AddChild(UiKit.Button($"{name}  -  send away", () => _link.Send(new AssignCommand(worker, 0))));
            }

            foreach (int survivor in building.Workers.Count < stats.Workers ? idle : [])
            {
                _list.AddChild(UiKit.Button($"Give the work to {client.Survivors[survivor].Name}", () => _link.Send(new AssignCommand(survivor, building.Id))));
            }
        }

        for (int index = 0; index < definition.Recipes.Count; index++)
        {
            Recipe recipe = definition.Recipes[index];
            int choice = index;
            string mark = index == building.RecipeIndex ? "> " : "";
            Button button = UiKit.Button($"{mark}{recipe.Name}:  {Amounts(client, recipe.Inputs)}  ->  {Amounts(client, recipe.Outputs)}", () => _link.Send(new RecipeCommand(building.Id, choice)));
            button.Disabled = recipe.MinimumLevel > building.Level;
            button.Alignment = HorizontalAlignment.Left;
            _list.AddChild(button);
        }
    }

    private void AddButtons(ClientWorld client, BuildingData building, BuildingDefinition definition, BuildingLevel? next)
    {
        if (next is not null && building.WorkLeft <= 0f)
        {
            Button upgrade = UiKit.Button($"Upgrade to level {building.Level + 1}:  {Amounts(client, next.Cost)}", () => _link.Send(new UpgradeCommand(building.Id)));
            upgrade.Disabled = !client.CanAfford(next.Cost);
            _list.AddChild(upgrade);
        }

        if (building.Kind == BuildingKind.Watchtower)
        {
            _list.AddChild(UiKit.Button("Climb up or down", () =>
            {
                _climb(building.Id);
                Close();
            }));
        }

        if (building.Kind == BuildingKind.CampCenter)
        {
            _list.AddChild(UiKit.Label("The stash is here: press Tab while you stand at the camp center.", 14));
        }
        else
        {
            _list.AddChild(UiKit.Button($"Demolish {definition.Name} (half the cost comes back)", () =>
            {
                _link.Send(new DemolishCommand(building.Id));
                Close();
            }));
        }
    }

    private static string Amounts(ClientWorld client, IReadOnlyDictionary<string, int> amounts)
    {
        return amounts.Count == 0 ? "nothing" : string.Join(", ", amounts.Select(amount => $"{amount.Value} {client.Catalog[amount.Key].Name}"));
    }
}
