using System.Collections.Generic;
using System.Linq;
using Godot;
using KingdomZombies.Application.Mirror;
using KingdomZombies.Core.Inventory;
using KingdomZombies.Game.Hud;

namespace KingdomZombies.Game.Bags;

/// <summary>
/// Shows what one survivor wears and carries: the nine gear slots, the pockets and the blocks of cells of every
/// container that is worn, each under the name of its container.
/// </summary>
public sealed partial class GearSide : VBoxContainer
{
    private static readonly EquipmentSlot[] _order =
    [
        EquipmentSlot.Headwear, EquipmentSlot.BodyArmor, EquipmentSlot.Rig,
        EquipmentSlot.Backpack, EquipmentSlot.Pouch, EquipmentSlot.Melee,
        EquipmentSlot.FirstWeapon, EquipmentSlot.SecondWeapon, EquipmentSlot.Sidearm,
    ];

    private readonly Dictionary<EquipmentSlot, SlotPanel> _slots = [];
    private readonly List<GridPanel> _grids = [];
    private string _shape = "";

    // Set in _Ready.
    private VBoxContainer _blocks = null!;

    // Set in Setup.
    private BagActions _actions = null!;
    private ItemPictures _pictures = null!;

    public override void _Ready()
    {
        AddThemeConstantOverride("separation", 8);
        GridContainer slots = new() { Columns = 3 };
        slots.AddThemeConstantOverride("h_separation", 6);
        slots.AddThemeConstantOverride("v_separation", 6);
        AddChild(slots);
        foreach (EquipmentSlot slot in _order)
        {
            SlotPanel panel = new();
            _slots[slot] = panel;
            slots.AddChild(panel);
        }

        _blocks = new VBoxContainer();
        _blocks.AddThemeConstantOverride("separation", 4);
        AddChild(_blocks);
    }

    internal void Setup(BagActions actions, ItemPictures pictures)
    {
        _actions = actions;
        _pictures = pictures;
        foreach (KeyValuePair<EquipmentSlot, SlotPanel> slot in _slots)
        {
            slot.Value.Setup(actions, pictures, slot.Key);
        }
    }

    /// <summary>Shows a survivor's gear as the mirror has it now. The slot of the item in the hands is marked.</summary>
    internal void Show(Equipment wearer, int survivorId, bool isOwn, EquipmentSlot? holding)
    {
        foreach (KeyValuePair<EquipmentSlot, SlotPanel> slot in _slots)
        {
            slot.Value.Show(wearer, survivorId, isOwn, slot.Key == holding);
        }

        // The panels are kept while the same containers are worn, so the mouse and the scroll bar stay where they are.
        ShownGrid[] blocks = [.. ReachMap.GridsOf(wearer, survivorId, isOwn)];
        string shape = string.Join('|', blocks.Select(block => $"{block.Address.Owner}:{block.Grid.Width}x{block.Grid.Height}"));
        if (shape != _shape)
        {
            _shape = shape;
            Rebuild(blocks);
            return;
        }

        for (int index = 0; index < blocks.Length; index++)
        {
            _grids[index].Show(blocks[index]);
        }
    }

    // One line per container: its name, then its blocks of cells side by side.
    private void Rebuild(ShownGrid[] blocks)
    {
        foreach (Node old in _blocks.GetChildren())
        {
            _blocks.RemoveChild(old);
            old.QueueFree();
        }

        _grids.Clear();
        foreach (IGrouping<int, ShownGrid> container in blocks.GroupBy(block => block.Address.Owner))
        {
            _blocks.AddChild(UiKit.Label(container.First().Title, 14, new Color(0.62f, 0.65f, 0.7f)));
            HFlowContainer row = new();
            row.AddThemeConstantOverride("h_separation", 8);
            row.AddThemeConstantOverride("v_separation", 8);
            _blocks.AddChild(row);
            foreach (ShownGrid block in container)
            {
                GridPanel panel = new();
                row.AddChild(panel);
                panel.Setup(_actions, _pictures, block);
                _grids.Add(panel);
            }
        }
    }
}
