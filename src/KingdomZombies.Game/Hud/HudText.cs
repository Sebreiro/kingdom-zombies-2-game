using Godot;

namespace KingdomZombies.Game.Hud;

/// <summary>Makes the labels of the screens: white text with a dark outline, readable over the world.</summary>
internal static class HudText
{
    public static Label Make(int size, Control.LayoutPreset corner, Vector2 offset, HorizontalAlignment alignment = HorizontalAlignment.Left)
    {
        Label label = new() { HorizontalAlignment = alignment, MouseFilter = Control.MouseFilterEnum.Ignore };
        label.AddThemeFontSizeOverride("font_size", size);
        label.AddThemeColorOverride("font_outline_color", new Color(0f, 0f, 0f, 0.85f));
        label.AddThemeConstantOverride("outline_size", 5);
        label.SetAnchorsAndOffsetsPreset(corner);
        label.GrowHorizontal = alignment switch
        {
            HorizontalAlignment.Center => Control.GrowDirection.Both,
            HorizontalAlignment.Right => Control.GrowDirection.Begin,
            _ => Control.GrowDirection.End,
        };
        label.GrowVertical = corner is Control.LayoutPreset.BottomLeft or Control.LayoutPreset.BottomRight or Control.LayoutPreset.CenterBottom
            ? Control.GrowDirection.Begin
            : Control.GrowDirection.End;
        label.Position += offset;
        return label;
    }
}
