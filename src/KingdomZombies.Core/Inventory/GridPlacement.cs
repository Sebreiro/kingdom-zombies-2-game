using KingdomZombies.Core.Items;

namespace KingdomZombies.Core.Inventory;

/// <summary>Where an item lies in a block of cells: its top left cell and whether it is turned a quarter.</summary>
public sealed record GridPlacement(Item Item, int X, int Y, bool IsRotated)
{
    public int Width => IsRotated ? Item.Template.Height : Item.Template.Width;

    public int Height => IsRotated ? Item.Template.Width : Item.Template.Height;

    public bool Covers(int x, int y)
    {
        return x >= X && x < X + Width && y >= Y && y < Y + Height;
    }

    public bool Overlaps(int x, int y, int width, int height)
    {
        return x < X + Width && x + width > X && y < Y + Height && y + height > Y;
    }
}
