using System.Collections.Generic;
using Godot;
using KingdomZombies.Game.Hud;

namespace KingdomZombies.Game.Bags;

/// <summary>The small menu that opens at the mouse with what can be done with one item.</summary>
public sealed partial class ItemMenu : PanelContainer
{
    private Vector2 _at;

    // Set in _Ready.
    private VBoxContainer _lines = null!;

    public override void _Ready()
    {
        AddThemeStyleboxOverride("panel", UiKit.Box(UiKit.Back.Lightened(0.06f), 6));
        Visible = false;
        _lines = new VBoxContainer();
        _lines.AddThemeConstantOverride("separation", 2);
        AddChild(_lines);
    }

    /// <summary>Opens the menu with its top left corner at a place on the screen, moved to stay on the screen.</summary>
    internal void Open(string title, IReadOnlyList<MenuChoice> choices, Vector2 at)
    {
        _at = at;
        Fill(title, choices);
        Visible = true;
    }

    /// <summary>Tells whether a place on the screen is on the open menu.</summary>
    internal bool Covers(Vector2 at)
    {
        return Visible && GetGlobalRect().HasPoint(at);
    }

    private void Fill(string title, IReadOnlyList<MenuChoice> choices)
    {
        foreach (Node old in _lines.GetChildren())
        {
            _lines.RemoveChild(old);
            old.QueueFree();
        }

        _lines.AddChild(UiKit.Label(title, 13, UiKit.Accent));
        foreach (MenuChoice choice in choices)
        {
            Button button = UiKit.Button(choice.Text, () => Choose(choice));
            button.Alignment = HorizontalAlignment.Left;
            button.AddThemeFontSizeOverride("font_size", 14);
            button.AddThemeStyleboxOverride("normal", UiKit.Box(UiKit.Raised, 5));
            button.AddThemeStyleboxOverride("hover", UiKit.Box(UiKit.Raised.Lightened(0.15f), 5));
            _lines.AddChild(button);
        }

        Vector2 size = GetCombinedMinimumSize();
        Vector2 room = GetParentAreaSize() - size;
        Position = new Vector2(Mathf.Clamp(_at.X, 0f, Mathf.Max(room.X, 0f)), Mathf.Clamp(_at.Y, 0f, Mathf.Max(room.Y, 0f)));
        Size = size;
    }

    private void Choose(MenuChoice choice)
    {
        if (choice.More is not null)
        {
            Fill(choice.Text, choice.More);
            return;
        }

        Visible = false;
        choice.Run?.Invoke();
    }
}
