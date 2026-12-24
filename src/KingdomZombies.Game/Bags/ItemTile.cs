using Godot;
using KingdomZombies.Core.Items;
using KingdomZombies.Core.Weapons;
using KingdomZombies.Game.Hud;

namespace KingdomZombies.Game.Bags;

/// <summary>
/// Draws an item as a tile over the cells it covers: a tint for its kind, its picture, its name, how many there are
/// and a bar for what is left of it.
/// </summary>
internal static class ItemTile
{
    /// <summary>The side of one cell on the screen.</summary>
    public const float Cell = 44f;

    private const int NameSize = 10;
    private const int NumberSize = 12;
    private const int MostNameLines = 2;
    private const float BarHeight = 3f;
    private const float FullCondition = 100f;

    /// <summary>The colour that tells the kinds of item apart.</summary>
    public static Color Tint(ItemCategory category)
    {
        return category switch
        {
            ItemCategory.Weapon => new Color(0.4f, 0.21f, 0.17f),
            ItemCategory.WeaponPart => new Color(0.35f, 0.27f, 0.19f),
            ItemCategory.Magazine => new Color(0.29f, 0.3f, 0.36f),
            ItemCategory.Ammunition => new Color(0.42f, 0.36f, 0.13f),
            ItemCategory.BodyArmor or ItemCategory.Headwear => new Color(0.19f, 0.29f, 0.42f),
            ItemCategory.Rig or ItemCategory.Backpack or ItemCategory.Pouch => new Color(0.2f, 0.33f, 0.23f),
            ItemCategory.Medical => new Color(0.47f, 0.17f, 0.22f),
            ItemCategory.Provision => new Color(0.2f, 0.37f, 0.38f),
            ItemCategory.Melee => new Color(0.34f, 0.28f, 0.36f),
            _ => new Color(0.29f, 0.29f, 0.27f),
        };
    }

    /// <summary>The size on the screen of an item that lies over cells.</summary>
    public static Vector2 SizeOf(Item item, bool isRotated)
    {
        Vector2 size = new(item.Template.Width, item.Template.Height);
        return (isRotated ? new Vector2(size.Y, size.X) : size) * Cell;
    }

    public static void Draw(CanvasItem canvas, Rect2 place, Item item, bool isRotated, Texture2D? picture, float alpha = 1f)
    {
        Rect2 tile = place.Grow(-1f);
        Color tint = Tint(item.Template.Category);
        canvas.DrawRect(tile, new Color(tint, 0.92f * alpha));
        if (picture is not null)
        {
            DrawPicture(canvas, tile, picture, isRotated, alpha);
        }

        canvas.DrawRect(tile, new Color(tint.Lightened(0.3f), alpha), filled: false, width: 1f);
        Font font = ThemeDB.FallbackFont;
        DrawName(canvas, font, tile, item.Template.Name, alpha);
        if (NumberOf(item) is string number)
        {
            // The number sits in the bottom right corner on a dark patch, so it reads on any picture.
            Vector2 size = font.GetStringSize(number, HorizontalAlignment.Left, -1f, NumberSize);
            Rect2 patch = new(tile.End.X - size.X - 5f, tile.End.Y - size.Y - BarHeight - 2f, size.X + 4f, size.Y);
            Vector2 at = patch.Position + new Vector2(2f, font.GetAscent(NumberSize));
            canvas.DrawRect(patch, new Color(0f, 0f, 0f, 0.6f * alpha));
            canvas.DrawString(font, at, number, HorizontalAlignment.Left, -1f, NumberSize, new Color(1f, 0.93f, 0.7f, alpha));
        }

        if (LeftOf(item) is float left)
        {
            Rect2 bar = new(tile.Position.X + 2f, tile.End.Y - BarHeight - 1f, tile.Size.X - 4f, BarHeight);
            canvas.DrawRect(bar, new Color(0f, 0f, 0f, 0.6f * alpha));
            Color fill = UiKit.Bad.Lerp(UiKit.Good, left);
            canvas.DrawRect(new Rect2(bar.Position, bar.Size.X * left, bar.Size.Y), new Color(fill, alpha));
        }
    }

    /// <summary>The largest rectangle with the proportions of a picture that fits in a box, in the middle of it.</summary>
    public static Rect2 FitIn(Rect2 box, Vector2 picture)
    {
        float scale = Mathf.Min(box.Size.X / picture.X, box.Size.Y / picture.Y);
        Vector2 size = picture * scale;
        return new Rect2(box.GetCenter() - (size / 2f), size);
    }

    // The count of a stack, or the rounds in a magazine or in the magazine of a weapon.
    private static string? NumberOf(Item item)
    {
        Item? magazine = item.Template.Magazine is not null ? item : null;
        if (item.Template.Weapon is not null)
        {
            magazine = WeaponAssembly.MagazineOf(item);
        }

        if (magazine?.Template.Magazine is MagazineSpec spec)
        {
            return $"{magazine.Rounds.Count}/{spec.Capacity}";
        }

        return item.Count > 1 ? $"{item.Count}" : null;
    }

    // The share that is left of an armor, a weapon's condition or a medical item, or null for an item that does not wear.
    private static float? LeftOf(Item item)
    {
        ItemTemplate template = item.Template;
        float? share = template switch
        {
            { Armor: ArmorSpec armor } => item.Durability / armor.Durability,
            { Weapon: not null } => item.Durability / FullCondition,
            { Medical: MedicalSpec medical } => item.Charges / medical.Charges,
            _ => null,
        };
        return share is float value ? Mathf.Clamp(value, 0f, 1f) : null;
    }

    private static void DrawPicture(CanvasItem canvas, Rect2 tile, Texture2D picture, bool isRotated, float alpha)
    {
        Color shade = new(1f, 1f, 1f, alpha);
        if (!isRotated)
        {
            canvas.DrawTextureRect(picture, FitIn(tile, picture.GetSize()), tile: false, shade);
            return;
        }

        // An item that is turned a quarter shows its picture turned with it.
        Rect2 turned = new(-tile.Size.Y / 2f, -tile.Size.X / 2f, tile.Size.Y, tile.Size.X);
        canvas.DrawSetTransform(tile.GetCenter(), Mathf.Pi / 2f);
        canvas.DrawTextureRect(picture, FitIn(turned, picture.GetSize()), tile: false, shade);
        canvas.DrawSetTransform(Vector2.Zero);
    }

    // The name takes two lines when it has to: whole words while they fit, and a word that is too long is cut short.
    private static void DrawName(CanvasItem canvas, Font font, Rect2 tile, string name, float alpha)
    {
        float width = tile.Size.X - 3f;
        Vector2 at = tile.Position + new Vector2(2f, 1f + font.GetAscent(NameSize));
        string line = "";
        int lines = 0;
        foreach (string word in name.Split(' '))
        {
            string longer = line.Length == 0 ? word : $"{line} {word}";
            if (WidthOf(font, longer) <= width)
            {
                line = longer;
                continue;
            }

            if (line.Length > 0)
            {
                DrawLine(canvas, font, at, line, alpha);
                at.Y += font.GetHeight(NameSize) - 2f;
                lines++;
            }

            line = Cut(font, word, width);
            if (lines == MostNameLines)
            {
                return;
            }
        }

        DrawLine(canvas, font, at, line, alpha);
    }

    private static void DrawLine(CanvasItem canvas, Font font, Vector2 at, string line, float alpha)
    {
        canvas.DrawString(font, at + Vector2.One, line, HorizontalAlignment.Left, -1f, NameSize, new Color(0f, 0f, 0f, alpha));
        canvas.DrawString(font, at, line, HorizontalAlignment.Left, -1f, NameSize, new Color(1f, 1f, 1f, alpha));
    }

    private static string Cut(Font font, string word, float width)
    {
        while (word.Length > 1 && WidthOf(font, word) > width)
        {
            word = word[..^1];
        }

        return word;
    }

    private static float WidthOf(Font font, string text)
    {
        return font.GetStringSize(text, HorizontalAlignment.Left, -1f, NameSize).X;
    }
}
