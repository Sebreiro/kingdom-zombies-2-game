using Godot;
using KingdomZombies.Application.Commands;
using KingdomZombies.Game.Hud;
using KingdomZombies.Game.Lan;
using KingdomZombies.Game.Sound;

namespace KingdomZombies.Game.Bags;

/// <summary>
/// The screen for the player's gear and whatever store is in reach: the stash, an open loot box, another survivor.
/// </summary>
public sealed partial class InventoryScreen : Control
{
    // Set in Setup.
    private GameLink _link = null!;
    private SoundBank _sounds = null!;

    public override void _Ready()
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        Visible = false;
        PanelContainer panel = UiKit.Panel();
        panel.SetAnchorsAndOffsetsPreset(LayoutPreset.Center);
        panel.AddChild(UiKit.Label("Inventory", 24));
        AddChild(panel);
    }

    public void Setup(GameLink link, SoundBank sounds)
    {
        _link = link;
        _sounds = sounds;
    }

    /// <summary>Shows the screen with the player's gear and what is in reach now.</summary>
    public void Open()
    {
        Visible = true;
        _sounds.Play("click", -10f);
    }

    /// <summary>Hides the screen and lets go of the loot box or the survivor that was open.</summary>
    public void Close()
    {
        if (Visible)
        {
            Visible = false;
            _link.Send(new OpenCommand(0, 0));
        }
    }
}
