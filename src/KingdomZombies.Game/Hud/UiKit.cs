using System;
using Godot;

namespace KingdomZombies.Game.Hud;

/// <summary>The look the screens share: dark panels, plain buttons, white text.</summary>
internal static class UiKit
{
    public static readonly Color Back = new(0.07f, 0.08f, 0.09f, 0.93f);
    public static readonly Color Raised = new(0.16f, 0.18f, 0.2f, 1f);
    public static readonly Color Accent = new(0.85f, 0.65f, 0.25f, 1f);
    public static readonly Color Good = new(0.35f, 0.75f, 0.4f, 1f);
    public static readonly Color Bad = new(0.85f, 0.3f, 0.25f, 1f);

    public static StyleBoxFlat Box(Color color, int margin = 10)
    {
        StyleBoxFlat box = new() { BgColor = color };
        box.SetContentMarginAll(margin);
        box.SetCornerRadiusAll(4);
        return box;
    }

    /// <summary>A dark panel that holds one child and lays it out with a margin.</summary>
    public static PanelContainer Panel(int margin = 12)
    {
        PanelContainer panel = new();
        panel.AddThemeStyleboxOverride("panel", Box(Back, margin));
        return panel;
    }

    public static Button Button(string text, Action pressed)
    {
        Button button = new() { Text = text, FocusMode = Control.FocusModeEnum.None };
        button.AddThemeStyleboxOverride("normal", Box(Raised, 8));
        button.AddThemeStyleboxOverride("hover", Box(Raised.Lightened(0.15f), 8));
        button.AddThemeStyleboxOverride("pressed", Box(Accent.Darkened(0.3f), 8));
        button.AddThemeStyleboxOverride("disabled", Box(Raised.Darkened(0.4f), 8));
        button.Pressed += pressed;
        return button;
    }

    public static Label Label(string text, int size = 16, Color? color = null)
    {
        Label label = new() { Text = text };
        label.AddThemeFontSizeOverride("font_size", size);
        if (color is Color tint)
        {
            label.AddThemeColorOverride("font_color", tint);
        }

        return label;
    }
}
