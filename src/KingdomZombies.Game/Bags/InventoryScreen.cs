using System.Globalization;
using Godot;
using KingdomZombies.Application.Commands;
using KingdomZombies.Application.Mirror;
using KingdomZombies.Game.Hud;
using KingdomZombies.Game.Lan;
using KingdomZombies.Game.Sound;

namespace KingdomZombies.Game.Bags;

/// <summary>
/// The screen for the player's gear and whatever store is in reach: the stash, an open loot box, another survivor.
/// It reads the mirror again whenever the host's news replaced what it shows, and it owns the menu of an item, the
/// item the mouse carries and the panel for fitting parts to a weapon.
/// </summary>
public sealed partial class InventoryScreen : Control
{
    /// <summary>The group of everything that draws item tiles, so all of it can be drawn again at once.</summary>
    internal const string TileGroup = "bag_tiles";

    private const string Help =
        "Click: take, put   R or right click with an item: turn   Ctrl+click: send across   Right click: menu   Click outside: drop";

    private int _menuItemId;
    private ScreenDemo? _demo;

    // Set in _Ready.
    private Label _weight = null!;
    private GearSide _own = null!;
    private StoreSide _store = null!;
    private ModPanel _mods = null!;
    private ItemMenu _menu = null!;
    private CarryGhost _ghost = null!;
    private ItemPictures _pictures = null!;

    // Set in Setup.
    private GameLink _link = null!;
    private SoundBank _sounds = null!;
    private BagActions _actions = null!;

    public override void _Ready()
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        Visible = false;
        ColorRect dim = new() { Color = new Color(0f, 0f, 0f, 0.62f), MouseFilter = MouseFilterEnum.Ignore };
        dim.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        AddChild(dim);
        _pictures = new ItemPictures();
        AddChild(_pictures);
        MarginContainer frame = new();
        frame.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        frame.AddThemeConstantOverride("margin_left", 24);
        frame.AddThemeConstantOverride("margin_right", 24);
        frame.AddThemeConstantOverride("margin_top", 20);
        frame.AddThemeConstantOverride("margin_bottom", 44);
        AddChild(frame);
        HBoxContainer sides = new() { Alignment = BoxContainer.AlignmentMode.Center };
        sides.AddThemeConstantOverride("separation", 40);
        frame.AddChild(sides);
        sides.AddChild(OwnPanel());
        sides.AddChild(StorePanel());
        Label help = UiKit.Label(Help, 14, new Color(0.7f, 0.72f, 0.76f));
        help.SetAnchorsAndOffsetsPreset(LayoutPreset.CenterBottom);
        help.GrowHorizontal = GrowDirection.Both;
        help.Position += new Vector2(0f, -14f);
        AddChild(help);
        _menu = new ItemMenu();
        AddChild(_menu);
        _ghost = new CarryGhost();
        AddChild(_ghost);
    }

    public void Setup(GameLink link, SoundBank sounds)
    {
        _link = link;
        _sounds = sounds;
        _actions = new BagActions(link, sounds) { Changed = RedrawTiles, MenuAsked = OpenMenu, ModifyAsked = OpenMods };
        _pictures.Setup(RedrawTiles);
        _own.Setup(_actions, _pictures);
        _store.Setup(_actions, _pictures);
        _mods.Setup(_actions, CloseMods);
        _ghost.Setup(_actions, _pictures);
        if (ScreenDemo.Asked() is string script)
        {
            _demo = new ScreenDemo();
            AddChild(_demo);
            _demo.Setup(this, _actions, link, script);
        }
    }

    /// <summary>Shows the screen with the player's gear and what is in reach now.</summary>
    public void Open()
    {
        _actions.Cancel();
        _menu.Visible = false;
        CloseMods();
        _actions.Pointer = GetViewport().GetMousePosition();
        Refresh();
        Visible = true;
        _sounds.Play("click", -10f);
    }

    /// <summary>Hides the screen and lets go of the loot box or the survivor that was open.</summary>
    public void Close()
    {
        if (!Visible)
        {
            return;
        }

        // The scene closes the screen on Esc. With a menu open, an item in the hand or the parts panel open, Esc
        // only takes that one step back.
        if (Input.IsActionJustPressed("pause") && StepBack())
        {
            return;
        }

        _actions.Cancel();
        _menu.Visible = false;
        Visible = false;
        _link.Send(new OpenCommand(0, 0));
    }

    public override void _Process(double delta)
    {
        if (!Visible)
        {
            return;
        }

        if (!_actions.Map.IsCurrent(_link.Client))
        {
            Refresh();
        }

        if (_actions.IsCarrying)
        {
            _ghost.QueueRedraw();
        }
    }

    public override void _Input(InputEvent @event)
    {
        if (!Visible)
        {
            return;
        }

        // The place of the mouse is taken from its events, so every panel sees the same place in the same frame.
        if (@event is InputEventMouse mouse)
        {
            _actions.Pointer = mouse.Position;
        }

        bool isTurn = @event is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Right }
            or InputEventKey { Pressed: true, Echo: false, PhysicalKeycode: Key.R };
        if (@event is InputEventMouseButton { Pressed: true } button && _menu.Visible && !_menu.Covers(button.Position))
        {
            // A click beside the open menu closes it. A left click does nothing else, so no item is taken by accident;
            // a right click goes on to open the menu of the item under it.
            _menu.Visible = false;
            if (button.ButtonIndex == MouseButton.Left)
            {
                GetViewport().SetInputAsHandled();
            }
        }
        else if (isTurn && _actions.IsCarrying)
        {
            _actions.Rotate();
            GetViewport().SetInputAsHandled();
        }
    }

    public override void _GuiInput(InputEvent @event)
    {
        // Only a click that no panel took comes here: with an item in the hand it drops the item on the ground.
        if (@event is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left } && _actions.IsCarrying)
        {
            AcceptEvent();
            _actions.PutOnGround();
        }
    }

    private PanelContainer OwnPanel()
    {
        PanelContainer panel = UiKit.Panel();
        VBoxContainer column = new();
        column.AddThemeConstantOverride("separation", 8);
        panel.AddChild(column);
        HBoxContainer top = new();
        column.AddChild(top);
        Label title = UiKit.Label("Your gear", 20);
        title.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        top.AddChild(title);
        _weight = UiKit.Label("", 16, UiKit.Accent);
        top.AddChild(_weight);
        ScrollContainer scroll = new()
        {
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
            SizeFlagsVertical = SizeFlags.ExpandFill,
        };
        column.AddChild(scroll);
        _own = new GearSide();
        scroll.AddChild(_own);
        return panel;
    }

    // The right side holds the store in reach, and in its place the parts panel while that is open.
    private PanelContainer StorePanel()
    {
        PanelContainer panel = UiKit.Panel();
        panel.CustomMinimumSize = new Vector2(610f, 0f);
        _store = new StoreSide();
        panel.AddChild(_store);
        _mods = new ModPanel();
        panel.AddChild(_mods);
        return panel;
    }

    // Reads the mirror again and shows what it holds now.
    private void Refresh()
    {
        ReachMap map = new(_link.Client);
        _actions.Refresh(map);
        _own.Show(map.Own, map.OwnId, isOwn: true, map.Holding);
        _store.Show(map);
        _mods.Refresh();
        _weight.Text = string.Create(CultureInfo.InvariantCulture, $"Carried {map.Own.TotalWeight:0.0} kg");
        if (_menu.Visible && map.Find(_menuItemId) is null)
        {
            _menu.Visible = false;
        }

        _ghost.QueueRedraw();
    }

    private bool StepBack()
    {
        if (_menu.Visible)
        {
            _menu.Visible = false;
        }
        else if (_actions.IsCarrying)
        {
            _actions.Cancel();
        }
        else if (_mods.Visible)
        {
            CloseMods();
        }
        else
        {
            return false;
        }

        return true;
    }

    private void OpenMenu(ItemPlace place, Vector2 at)
    {
        _menuItemId = place.Item.Id;
        _menu.Open(place.Item.Template.Name, MenuChoices.For(place, _actions), at);
    }

    private void OpenMods(int itemId)
    {
        _store.Visible = false;
        _mods.Open(itemId);
    }

    private void CloseMods()
    {
        _mods.Close();
        _store.Visible = true;
    }

    private void RedrawTiles()
    {
        GetTree().CallGroup(TileGroup, CanvasItem.MethodName.QueueRedraw);
    }
}
