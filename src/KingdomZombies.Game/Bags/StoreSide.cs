using System.Collections.Generic;
using System.Linq;
using Godot;
using KingdomZombies.Application.Mirror;
using KingdomZombies.Core.Inventory;
using KingdomZombies.Core.Items;
using KingdomZombies.Game.Hud;

namespace KingdomZombies.Game.Bags;

/// <summary>
/// Shows the one store in reach besides the player's own gear: the gear of the survivor the player manages, else
/// the open loot box, else the stash with its tabs, else a line that says nothing is in reach.
/// </summary>
public sealed partial class StoreSide : VBoxContainer
{
    private const string NothingHint = "Nothing in reach. The stash is at the camp center.";

    private readonly List<Button> _tabButtons = [];
    private string _shape = "";
    private GearSide? _gear;
    private GridPanel? _grid;

    // Set in _Ready.
    private Label _title = null!;
    private HFlowContainer _tabs = null!;
    private VBoxContainer _body = null!;

    // Set in Setup.
    private BagActions _actions = null!;
    private ItemPictures _pictures = null!;

    public override void _Ready()
    {
        AddThemeConstantOverride("separation", 8);
        _title = UiKit.Label("", 20);
        AddChild(_title);
        _tabs = new HFlowContainer();
        AddChild(_tabs);
        ScrollContainer scroll = new()
        {
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
            SizeFlagsVertical = SizeFlags.ExpandFill,
        };
        AddChild(scroll);
        _body = new VBoxContainer();
        scroll.AddChild(_body);
    }

    internal void Setup(BagActions actions, ItemPictures pictures)
    {
        _actions = actions;
        _pictures = pictures;
    }

    /// <summary>Shows the store as the mirror has it now.</summary>
    internal void Show(ReachMap map)
    {
        // The panels are kept while the same store is in reach, so the mouse and the scroll bar stay where they are.
        string shape = $"{map.Kind}:{map.OtherId}:{map.StoreGrids.Count}:{(map.StoreGrids.Count > 0 ? map.StoreGrids[0].Address.Owner : 0)}";
        if (shape != _shape)
        {
            _shape = shape;
            Rebuild(map);
        }

        switch (map.Kind)
        {
            case ReachKind.Survivor when map.Other is not null:
                _gear?.Show(map.Other, map.OtherId, isOwn: false, holding: null);
                break;
            case ReachKind.LootBox:
                _grid?.Show(map.StoreGrids[0]);
                break;
            case ReachKind.Stash:
                ShowTab(_actions.ShownTab);
                break;
            default:
                break;
        }
    }

    private void Rebuild(ReachMap map)
    {
        foreach (Node old in _body.GetChildren())
        {
            _body.RemoveChild(old);
            old.QueueFree();
        }

        _gear = null;
        _grid = null;
        _tabs.Visible = map.Kind == ReachKind.Stash;
        switch (map.Kind)
        {
            case ReachKind.Survivor:
                _title.Text = map.OtherName.Length > 0 ? map.OtherName : "Survivor";
                _gear = new GearSide();
                _body.AddChild(_gear);
                _gear.Setup(_actions, _pictures);
                break;
            case ReachKind.LootBox:
                _title.Text = "Loot";
                _grid = AddGrid(map.StoreGrids[0]);
                break;
            case ReachKind.Stash:
                _actions.ShownTab = Mathf.Clamp(_actions.ShownTab, 0, map.StoreGrids.Count - 1);
                _grid = AddGrid(map.StoreGrids[_actions.ShownTab]);
                RebuildTabs(map.StoreGrids.Count);
                break;
            default:
                _title.Text = "In reach";
                _body.AddChild(UiKit.Label(NothingHint, 16, new Color(0.62f, 0.65f, 0.7f)));
                break;
        }
    }

    // A stash with many tabs is easier to search when the title says what most of the shown one is.
    private static string TitleOf(ItemGrid tab)
    {
        ItemCategory? most = tab.Placements.GroupBy(placement => placement.Item.Template.Category)
            .OrderByDescending(group => group.Count())
            .FirstOrDefault()?.Key;
        string kind = most switch
        {
            null => "empty tab",
            ItemCategory.Resource or ItemCategory.Provision or ItemCategory.Medical or ItemCategory.Melee => "supplies and tools",
            ItemCategory.Weapon => "firearms",
            ItemCategory.WeaponPart => "weapon parts",
            ItemCategory.Magazine or ItemCategory.Ammunition => "ammunition and magazines",
            ItemCategory.BodyArmor or ItemCategory.Headwear => "armor",
            _ => "rigs, pouches and backpacks",
        };
        return $"Camp stash: {kind}";
    }

    private GridPanel AddGrid(ShownGrid shown)
    {
        GridPanel panel = new();
        _body.AddChild(panel);
        panel.Setup(_actions, _pictures, shown);
        return panel;
    }

    private void RebuildTabs(int count)
    {
        foreach (Button old in _tabButtons)
        {
            _tabs.RemoveChild(old);
            old.QueueFree();
        }

        _tabButtons.Clear();
        for (int index = 0; index < count; index++)
        {
            int tab = index;
            Button button = UiKit.Button($"{index + 1}", () => ShowTab(tab));
            button.CustomMinimumSize = new Vector2(40f, 0f);
            _tabs.AddChild(button);
            _tabButtons.Add(button);
        }
    }

    private void ShowTab(int tab)
    {
        if (tab < 0 || tab >= _actions.Map.StoreGrids.Count || _actions.Map.Kind != ReachKind.Stash)
        {
            return;
        }

        _actions.ShownTab = tab;
        ShownGrid shown = _actions.Map.StoreGrids[tab];
        _grid?.Show(shown);
        _title.Text = TitleOf(shown.Grid);
        for (int index = 0; index < _tabButtons.Count; index++)
        {
            _tabButtons[index].AddThemeColorOverride("font_color", index == tab ? UiKit.Accent : Colors.White);
        }
    }
}
