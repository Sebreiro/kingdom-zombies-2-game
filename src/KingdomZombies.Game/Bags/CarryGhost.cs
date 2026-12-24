using Godot;
using KingdomZombies.Core.Items;

namespace KingdomZombies.Game.Bags;

/// <summary>Draws the item the mouse carries, over everything else on the screen, with its middle on the mouse.</summary>
public sealed partial class CarryGhost : Control
{
    // Set in Setup.
    private BagActions _actions = null!;
    private ItemPictures _pictures = null!;

    public override void _Ready()
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        MouseFilter = MouseFilterEnum.Ignore;
        AddToGroup(InventoryScreen.TileGroup);
    }

    internal void Setup(BagActions actions, ItemPictures pictures)
    {
        _actions = actions;
        _pictures = pictures;
    }

    public override void _Draw()
    {
        if (_actions.Carried?.Item is not Item item)
        {
            return;
        }

        Vector2 size = ItemTile.SizeOf(item, _actions.IsRotated);
        Rect2 place = new((GetGlobalTransform().AffineInverse() * _actions.Pointer) - (size / 2f), size);
        ItemTile.Draw(this, place, item, _actions.IsRotated, _pictures.Of(item), 0.6f);
    }
}
