using Godot;
using KingdomZombies.Application.Mirror;
using KingdomZombies.Core.Inventory;
using KingdomZombies.Core.Items;
using KingdomZombies.Game.Hud;

namespace KingdomZombies.Game.Bags;

/// <summary>
/// Draws one block of cells with the items in it and passes on the clicks. While the mouse carries an item, the
/// cells the item would cover are marked green where it seems to fit and red where it does not.
/// </summary>
public sealed partial class GridPanel : Control
{
    private static readonly Color _cellColor = new(0.11f, 0.12f, 0.14f, 1f);
    private static readonly Color _lineColor = new(0.25f, 0.27f, 0.3f, 1f);

    // Set in Setup.
    private BagActions _actions = null!;
    private ItemPictures _pictures = null!;
    private ShownGrid _shown = null!;

    public override void _Ready()
    {
        SizeFlagsHorizontal = SizeFlags.ShrinkBegin;
        SizeFlagsVertical = SizeFlags.ShrinkBegin;
        AddToGroup(InventoryScreen.TileGroup);
    }

    internal void Setup(BagActions actions, ItemPictures pictures, ShownGrid shown)
    {
        _actions = actions;
        _pictures = pictures;
        Show(shown);
    }

    /// <summary>Shows another block of cells, or the same block as the mirror has it now.</summary>
    internal void Show(ShownGrid shown)
    {
        _shown = shown;
        CustomMinimumSize = new Vector2(shown.Grid.Width, shown.Grid.Height) * ItemTile.Cell;
        QueueRedraw();
    }

    /// <summary>Where an item of this block is on the screen, or null when the item does not lie here.</summary>
    internal Rect2? PlaceOnScreen(int itemId)
    {
        foreach (GridPlacement placement in _shown.Grid.Placements)
        {
            if (placement.Item.Id == itemId)
            {
                return GetGlobalTransform() * RectOf(placement);
            }
        }

        return null;
    }

    internal bool Shows(ShownGrid shown)
    {
        return ReferenceEquals(shown.Grid, _shown.Grid);
    }

    public override void _Draw()
    {
        ItemGrid grid = _shown.Grid;
        Vector2 size = new Vector2(grid.Width, grid.Height) * ItemTile.Cell;
        DrawRect(new Rect2(Vector2.Zero, size), _cellColor);
        for (int x = 0; x <= grid.Width; x++)
        {
            DrawLine(new Vector2(x * ItemTile.Cell, 0f), new Vector2(x * ItemTile.Cell, size.Y), _lineColor);
        }

        for (int y = 0; y <= grid.Height; y++)
        {
            DrawLine(new Vector2(0f, y * ItemTile.Cell), new Vector2(size.X, y * ItemTile.Cell), _lineColor);
        }

        foreach (GridPlacement placement in grid.Placements)
        {
            Item item = placement.Item;
            float alpha = item.Id == _actions.CarriedId ? 0.3f : 1f;
            ItemTile.Draw(this, RectOf(placement), item, placement.IsRotated, _pictures.Of(item), alpha);
        }

        DrawTarget();
    }

    public override void _GuiInput(InputEvent @event)
    {
        if (@event is InputEventMouseMotion)
        {
            if (_actions.IsCarrying)
            {
                QueueRedraw();
            }

            return;
        }

        if (@event is not InputEventMouseButton { Pressed: true } button)
        {
            return;
        }

        if (button.ButtonIndex == MouseButton.Left)
        {
            AcceptEvent();
            OnClick(button.Position, button.CtrlPressed);
        }
        else if (button.ButtonIndex == MouseButton.Right)
        {
            AcceptEvent();
            if (PlaceAt(button.Position) is ItemPlace place)
            {
                _actions.AskMenu(place, button.GlobalPosition);
            }
        }
    }

    public override string _GetTooltip(Vector2 atPosition)
    {
        return !_actions.IsCarrying && PlaceAt(atPosition) is ItemPlace place ? ItemTip.Of(place.Item) : "";
    }

    public override void _Notification(int what)
    {
        if (what == NotificationMouseExit)
        {
            QueueRedraw();
        }
    }

    private static Rect2 RectOf(GridPlacement placement)
    {
        return new Rect2(new Vector2(placement.X, placement.Y) * ItemTile.Cell, new Vector2(placement.Width, placement.Height) * ItemTile.Cell);
    }

    private void OnClick(Vector2 at, bool isQuick)
    {
        if (_actions.Carried?.Item is Item carried)
        {
            Vector2I cell = TargetCell(carried, at);
            _actions.PutInCells(_shown, cell.X, cell.Y);
        }
        else if (PlaceAt(at) is ItemPlace place)
        {
            _actions.Take(place, isQuick);
        }
    }

    private ItemPlace? PlaceAt(Vector2 at)
    {
        var cell = (Vector2I)(at / ItemTile.Cell).Floor();
        return _shown.Grid.At(cell.X, cell.Y) is GridPlacement placement
            ? new ItemPlace(placement.Item, _shown.Address, _shown.IsOwn, _shown.Grid, placement.X, placement.Y, placement.IsRotated)
            : null;
    }

    // The carried item hangs with its middle on the mouse. Its top left cell is the one nearest to its top left corner,
    // kept inside the block where the item is small enough for that.
    private Vector2I TargetCell(Item carried, Vector2 mouse)
    {
        Vector2 size = ItemTile.SizeOf(carried, _actions.IsRotated);
        var cell = (Vector2I)((mouse - (size / 2f)) / ItemTile.Cell).Round();
        var cells = (Vector2I)(size / ItemTile.Cell).Round();
        Vector2I last = new(Mathf.Max(_shown.Grid.Width - cells.X, 0), Mathf.Max(_shown.Grid.Height - cells.Y, 0));
        return cell.Clamp(Vector2I.Zero, last);
    }

    private void DrawTarget()
    {
        Vector2 mouse = GetGlobalTransform().AffineInverse() * _actions.Pointer;
        if (_actions.Carried?.Item is not Item carried || !new Rect2(Vector2.Zero, Size).HasPoint(mouse))
        {
            return;
        }

        Vector2I cell = TargetCell(carried, mouse);
        Color color = _actions.CanPut(_shown, cell.X, cell.Y) ? UiKit.Good : UiKit.Bad;
        Rect2 target = new Rect2((Vector2)cell * ItemTile.Cell, ItemTile.SizeOf(carried, _actions.IsRotated)).Grow(-1f);
        DrawRect(target, new Color(color, 0.3f));
        DrawRect(target, color, filled: false, width: 2f);
    }
}
