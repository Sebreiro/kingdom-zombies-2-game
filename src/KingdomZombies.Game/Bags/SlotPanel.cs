using Godot;
using KingdomZombies.Application.Mirror;
using KingdomZombies.Core.Inventory;
using KingdomZombies.Core.Items;
using KingdomZombies.Game.Hud;

namespace KingdomZombies.Game.Bags;

/// <summary>Draws one gear slot of a survivor with the item worn in it and passes on the clicks.</summary>
public sealed partial class SlotPanel : Control
{
    private const float LabelHeight = 15f;
    private const int LabelSize = 11;

    private static readonly Vector2 _size = new(186f, 73f);
    private static readonly Color _emptyColor = new(0.11f, 0.12f, 0.14f, 1f);
    private static readonly Color _lineColor = new(0.25f, 0.27f, 0.3f, 1f);
    private static readonly Color _labelColor = new(0.62f, 0.65f, 0.7f, 1f);

    private EquipmentSlot _slot;
    private int _survivorId;
    private bool _isOwn;
    private bool _isHeld;
    private Equipment _wearer = new();

    // Set in Setup.
    private BagActions _actions = null!;
    private ItemPictures _pictures = null!;

    private Rect2 Box => new(0f, LabelHeight, _size.X, _size.Y - LabelHeight);

    public override void _Ready()
    {
        CustomMinimumSize = _size;
        SizeFlagsHorizontal = SizeFlags.ShrinkBegin;
        SizeFlagsVertical = SizeFlags.ShrinkBegin;
        AddToGroup(InventoryScreen.TileGroup);
    }

    internal void Setup(BagActions actions, ItemPictures pictures, EquipmentSlot slot)
    {
        _actions = actions;
        _pictures = pictures;
        _slot = slot;
    }

    /// <summary>Shows the slot of a survivor as the mirror has it now. The item in the hands is marked.</summary>
    internal void Show(Equipment wearer, int survivorId, bool isOwn, bool isHeld)
    {
        _wearer = wearer;
        _survivorId = survivorId;
        _isOwn = isOwn;
        _isHeld = isHeld;
        QueueRedraw();
    }

    /// <summary>Where the item of this slot is on the screen, or null when the slot does not hold that item.</summary>
    internal Rect2? PlaceOnScreen(int itemId)
    {
        return _wearer.In(_slot)?.Id == itemId ? GetGlobalTransform() * Box : null;
    }

    internal bool IsFor(EquipmentSlot slot, bool isOwn)
    {
        return slot == _slot && isOwn == _isOwn;
    }

    public override void _Draw()
    {
        Font font = ThemeDB.FallbackFont;
        Item? worn = _wearer.In(_slot);
        string held = _isHeld && worn is not null ? "  (in hands)" : "";
        DrawString(font, new Vector2(1f, 11f), NameOf(_slot) + held, HorizontalAlignment.Left, _size.X, LabelSize, _isHeld && worn is not null ? UiKit.Accent : _labelColor);
        DrawRect(Box, _emptyColor);
        DrawRect(Box, _lineColor, filled: false, width: 1f);
        if (worn is not null)
        {
            float alpha = worn.Id == _actions.CarriedId ? 0.3f : 1f;
            ItemTile.Draw(this, Box, worn, isRotated: false, _pictures.Of(worn), alpha);
        }

        if (!_actions.IsCarrying || worn?.Id == _actions.CarriedId)
        {
            return;
        }

        // Every slot that would take the carried item is outlined, and the one under the mouse is filled.
        bool isFree = _actions.CanWear(_wearer, _slot);
        bool isUnderMouse = GetGlobalRect().HasPoint(_actions.Pointer);
        if (isUnderMouse)
        {
            DrawRect(Box.Grow(-1f), new Color(isFree ? UiKit.Good : UiKit.Bad, 0.3f));
        }

        if (isFree || isUnderMouse)
        {
            DrawRect(Box.Grow(-1f), isFree ? UiKit.Good : UiKit.Bad, filled: false, width: 2f);
        }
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

        if (@event is not InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left or MouseButton.Right } button)
        {
            return;
        }

        AcceptEvent();
        Item? worn = _wearer.In(_slot);
        StoreAddress address = new(StoreKind.EquipmentSlot, _survivorId, (int)_slot);
        if (button.ButtonIndex == MouseButton.Left && _actions.IsCarrying)
        {
            _actions.PutInSlot(_survivorId, _slot);
        }
        else if (worn is not null && button.ButtonIndex == MouseButton.Left)
        {
            _actions.Take(new ItemPlace(worn, address, _isOwn), button.CtrlPressed);
        }
        else if (worn is not null)
        {
            _actions.AskMenu(new ItemPlace(worn, address, _isOwn), button.GlobalPosition);
        }
    }

    public override string _GetTooltip(Vector2 atPosition)
    {
        return !_actions.IsCarrying && _wearer.In(_slot) is Item worn ? ItemTip.Of(worn) : "";
    }

    public override void _Notification(int what)
    {
        if (what == NotificationMouseExit)
        {
            QueueRedraw();
        }
    }

    private static string NameOf(EquipmentSlot slot)
    {
        return slot switch
        {
            EquipmentSlot.Headwear => "Headwear",
            EquipmentSlot.BodyArmor => "Body armor",
            EquipmentSlot.Rig => "Rig",
            EquipmentSlot.Backpack => "Backpack",
            EquipmentSlot.Pouch => "Pouch",
            EquipmentSlot.FirstWeapon => "First weapon",
            EquipmentSlot.SecondWeapon => "Second weapon",
            EquipmentSlot.Sidearm => "Sidearm",
            EquipmentSlot.Melee => "Melee",
            _ => slot.ToString(),
        };
    }
}
