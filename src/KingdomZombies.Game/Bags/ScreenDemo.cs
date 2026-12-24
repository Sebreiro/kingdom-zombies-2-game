using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Godot;
using KingdomZombies.Application.Commands;
using KingdomZombies.Application.Messages;
using KingdomZombies.Application.Mirror;
using KingdomZombies.Core.Inventory;
using KingdomZombies.Game.Lan;

namespace KingdomZombies.Game.Bags;

/// <summary>
/// Plays the mouse on the inventory screen for a check without a person at the keyboard. The argument
/// "--inventory-demo=" after "--" lists the steps, with commas between them. The demo opens the screen itself, a
/// moment after the player has a body, and then takes the steps one by one:
/// "take=bandage", "ctrl=bandage" and "menu=bandage" click the first item of that kind with the left button, with Ctrl
/// held and with the right button ("own.bandage" and "store.bandage" name the side); "cell=store.0.3.4" and
/// "hover=store.0.3.4" click and point at cell 3, 4 of the first block of that side; "slot=own.Backpack" clicks a gear
/// slot; "pick=Drop" clicks the button with that text; "turn" presses R, "out" clicks beside the panels, "back"
/// presses Esc, "wait" lets the host answer before the next step, and "box" and "survivor" open the nearest loot box
/// and the nearest other survivor.
/// </summary>
public sealed partial class ScreenDemo : Node
{
    private const string Argument = "--inventory-demo=";
    private const double StartSeconds = 2d;
    private const double StepSeconds = 0.15;
    private const double WaitSeconds = 0.6;

    private readonly Queue<string> _steps = new();
    private readonly Queue<InputEvent> _events = new();
    private double _wait = StartSeconds;
    private bool _hasStarted;

    // Set in Setup.
    private InventoryScreen _screen = null!;
    private BagActions _actions = null!;
    private GameLink _link = null!;
    private string _script = null!;

    /// <summary>The steps the arguments of the game ask for, or null when they ask for none.</summary>
    public static string? Asked()
    {
        return OS.GetCmdlineUserArgs().FirstOrDefault(argument => argument.StartsWith(Argument, StringComparison.Ordinal))?[Argument.Length..];
    }

    internal void Setup(InventoryScreen screen, BagActions actions, GameLink link, string script)
    {
        _screen = screen;
        _actions = actions;
        _link = link;
        _script = script;
    }

    public override void _Process(double delta)
    {
        if (!_hasStarted)
        {
            // The player first stands in the world for a moment, so the host knows what is in reach there.
            _wait -= _link.Client.Me is null ? 0d : delta;
            if (_wait <= 0d)
            {
                _hasStarted = true;
                _screen.Open();
                foreach (string asked in _script.Split(',', StringSplitOptions.RemoveEmptyEntries))
                {
                    _steps.Enqueue(asked);
                }
            }

            return;
        }

        // One event a frame, as a hand would send them.
        if (_events.TryDequeue(out InputEvent? next))
        {
            Input.ParseInputEvent(next);
            return;
        }

        _wait -= delta;
        if (_wait <= 0d && _steps.TryDequeue(out string? step))
        {
            _wait = StepSeconds;
            Do(step);
            if (_steps.Count == 0)
            {
                GD.Print("The inventory demo took its last step.");
            }
        }
    }

    private void Do(string step)
    {
        string[] words = step.Split('=', 2);
        string what = words.Length > 1 ? words[1] : "";
        switch (words[0])
        {
            case "take":
                Click(step, TileOf(what), MouseButton.Left);
                break;
            case "ctrl":
                Click(step, TileOf(what), MouseButton.Left, isCtrl: true);
                break;
            case "menu":
                Click(step, TileOf(what), MouseButton.Right);
                break;
            case "cell":
                Click(step, CellOf(what), MouseButton.Left);
                break;
            case "hover":
                Click(step, CellOf(what), MouseButton.None);
                break;
            case "slot":
                Click(step, SlotOf(what), MouseButton.Left);
                break;
            case "pick":
                Click(step, ButtonWith(what), MouseButton.Left);
                break;
            case "out":
                Click(step, new Vector2(6f, 300f), MouseButton.Left);
                break;
            case "wait":
                _wait = WaitSeconds;
                break;
            default:
                Press(step);
                break;
        }
    }

    private void Press(string step)
    {
        if (step == "turn")
        {
            _events.Enqueue(new InputEventKey { PhysicalKeycode = Key.R, Pressed = true });
            _events.Enqueue(new InputEventKey { PhysicalKeycode = Key.R, Pressed = false });
        }
        else if (step == "back")
        {
            _events.Enqueue(new InputEventAction { Action = "pause", Pressed = true });
            _events.Enqueue(new InputEventAction { Action = "pause", Pressed = false });
        }
        else if (step is "box" or "survivor")
        {
            OpenNearest(isBox: step == "box");
        }
        else
        {
            GD.Print($"The inventory demo does not know the step '{step}'.");
        }
    }

    // Opens the loot box or the other survivor nearest to the player, as the use key does for the one the player looks at.
    private void OpenNearest(bool isBox)
    {
        ClientWorld client = _link.Client;
        if (client.Me is not SurvivorState me)
        {
            return;
        }

        Vector2 here = new(me.X, me.Z);
        IEnumerable<(int Id, Vector2 Place)> candidates = isBox
            ? client.Boxes.Values.Select(box => (box.Id, new Vector2(box.X, box.Z)))
            : client.Now.Survivors.Where(other => other.Id != me.Id).Select(other => (other.Id, new Vector2(other.X, other.Z)));
        (int id, Vector2 place) = candidates.OrderBy(candidate => candidate.Place.DistanceTo(here)).FirstOrDefault();
        GD.Print($"The inventory demo opens {(isBox ? "box" : "survivor")} {id} at {place}, {place.DistanceTo(here):0.0} m away.");
        _link.Send(isBox ? new OpenCommand(id, 0) : new OpenCommand(0, id));
    }

    // Moves the mouse to a place on the screen and presses and lets go of a button there.
    private void Click(string step, Vector2? at, MouseButton button, bool isCtrl = false)
    {
        if (at is not Vector2 place)
        {
            GD.Print($"The inventory demo found nothing for the step '{step}'.");
            return;
        }

        Vector2 window = _screen.GetViewport().GetFinalTransform() * place;
        _events.Enqueue(new InputEventMouseMotion { Position = window, GlobalPosition = window });
        if (button != MouseButton.None)
        {
            _events.Enqueue(new InputEventMouseButton { Position = window, GlobalPosition = window, ButtonIndex = button, Pressed = true, CtrlPressed = isCtrl });
            _events.Enqueue(new InputEventMouseButton { Position = window, GlobalPosition = window, ButtonIndex = button, Pressed = false, CtrlPressed = isCtrl });
        }
    }

    private IEnumerable<T> Panels<T>()
        where T : Control
    {
        return GetTree().GetNodesInGroup(InventoryScreen.TileGroup).OfType<T>().Where(panel => panel.IsVisibleInTree());
    }

    // "own.bandage", "store.bandage" or "bandage": the middle of the first tile of an item of that kind.
    private Vector2? TileOf(string what)
    {
        string[] words = what.Split('.', 2);
        string kind = words[^1];
        ItemPlace? place = _actions.Map.Items().FirstOrDefault(
            candidate => candidate.Item.Template.Id == kind && (words.Length == 1 || candidate.IsOwn == (words[0] == "own")));
        if (place is null)
        {
            return null;
        }

        int id = place.Item.Id;
        Rect2? tile = Panels<GridPanel>().Select(panel => panel.PlaceOnScreen(id)).FirstOrDefault(found => found is not null)
            ?? Panels<SlotPanel>().Select(panel => panel.PlaceOnScreen(id)).FirstOrDefault(found => found is not null);
        return tile?.GetCenter();
    }

    // "store.0.3.4": the place for the mouse that puts the carried item with its top left corner on cell 3, 4 of the first block.
    private Vector2? CellOf(string what)
    {
        string[] words = what.Split('.');
        if (words.Length != 4)
        {
            return null;
        }

        IReadOnlyList<ShownGrid> blocks = words[0] == "own" ? _actions.Map.OwnGrids : _actions.Map.StoreGrids;
        int index = int.Parse(words[1], CultureInfo.InvariantCulture);
        Vector2 cell = new(int.Parse(words[2], CultureInfo.InvariantCulture), int.Parse(words[3], CultureInfo.InvariantCulture));
        if (index >= blocks.Count || Panels<GridPanel>().FirstOrDefault(panel => panel.Shows(blocks[index])) is not GridPanel shown)
        {
            return null;
        }

        Vector2 size = _actions.Carried is ItemPlace carried ? ItemTile.SizeOf(carried.Item, _actions.IsRotated) : Vector2.One * ItemTile.Cell;
        return shown.GetGlobalTransform() * ((cell * ItemTile.Cell) + (size / 2f));
    }

    // "own.Backpack": the middle of that gear slot.
    private Vector2? SlotOf(string what)
    {
        string[] words = what.Split('.', 2);
        return words.Length == 2 && Enum.TryParse(words[1], out EquipmentSlot slot)
            ? Panels<SlotPanel>().FirstOrDefault(panel => panel.IsFor(slot, words[0] == "own"))?.GetGlobalRect().GetCenter()
            : null;
    }

    // The middle of the button that says exactly this, or else of the first one that has it in its text.
    private Vector2? ButtonWith(string text)
    {
        List<Button> buttons = [.. _screen.FindChildren("*", "Button", recursive: true, owned: false).OfType<Button>()
            .Where(button => button.IsVisibleInTree() && !button.Disabled)];
        Button? found = buttons.Find(button => button.Text == text)
            ?? buttons.Find(button => button.Text.Contains(text, StringComparison.Ordinal));
        return found?.GetGlobalRect().GetCenter();
    }
}
