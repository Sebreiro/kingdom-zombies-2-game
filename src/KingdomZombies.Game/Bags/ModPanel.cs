using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Godot;
using KingdomZombies.Core.Inventory;
using KingdomZombies.Core.Items;
using KingdomZombies.Core.Weapons;
using KingdomZombies.Game.Hud;

namespace KingdomZombies.Game.Bags;

/// <summary>
/// The panel for fitting parts to one weapon: a turning model of the weapon as it is built now, its numbers, every
/// slot on it and on its parts, and for the chosen slot the parts in reach that fit.
/// </summary>
public sealed partial class ModPanel : VBoxContainer
{
    private static readonly Color _dim = new(0.62f, 0.65f, 0.7f, 1f);

    private int _weaponId;
    private int _holderId;
    private string _slotId = "";
    private string _look = "";
    private string _shown = "";

    // Set in _Ready.
    private Label _name = null!;
    private Label _numbers = null!;
    private WeaponPreview _preview = null!;
    private VBoxContainer _slots = null!;
    private VBoxContainer _parts = null!;

    // Set in Setup.
    private BagActions _actions = null!;
    private Action _back = null!;

    /// <summary>The weapon the panel is open for, or zero.</summary>
    public int WeaponId => _weaponId;

    public override void _Ready()
    {
        AddThemeConstantOverride("separation", 8);
        Visible = false;
        HBoxContainer top = new();
        top.AddThemeConstantOverride("separation", 12);
        AddChild(top);
        top.AddChild(UiKit.Button("Back", () => _back()));
        _name = UiKit.Label("", 20);
        top.AddChild(_name);
        _preview = new WeaponPreview { CustomMinimumSize = new Vector2(560f, 210f) };
        AddChild(_preview);
        _numbers = UiKit.Label("", 15);
        AddChild(_numbers);
        HBoxContainer lists = new() { SizeFlagsVertical = SizeFlags.ExpandFill };
        lists.AddThemeConstantOverride("separation", 12);
        AddChild(lists);
        _slots = AddList(lists, "Slots", 320f);
        _parts = AddList(lists, "Parts in reach", 228f);
    }

    /// <summary>Takes the actions and what to call when the player leaves the panel.</summary>
    internal void Setup(BagActions actions, Action back)
    {
        _actions = actions;
        _back = back;
    }

    /// <summary>Opens the panel for an item with part slots.</summary>
    internal void Open(int weaponId)
    {
        _weaponId = weaponId;
        _holderId = 0;
        _slotId = "";
        _look = "";
        _shown = "";
        Visible = true;
        Refresh();
    }

    internal void Close()
    {
        _weaponId = 0;
        Visible = false;
    }

    /// <summary>Chooses a slot of the weapon by its place in the list, as a click on it does.</summary>
    internal void Choose(int row)
    {
        if (_actions.Map.Find(_weaponId)?.Item is Item weapon && WeaponAssembly.SlotsOf(weapon).ElementAtOrDefault(row) is (Item holder, PartSlot slot))
        {
            Choose(holder.Id, slot.Id);
        }
    }

    /// <summary>
    /// Reads the weapon from the mirror again, by its number. The model is built anew when the parts on the weapon
    /// changed, and the lists when what they say changed.
    /// </summary>
    internal void Refresh()
    {
        if (_weaponId == 0)
        {
            return;
        }

        if (_actions.Map.Find(_weaponId)?.Item is not Item weapon)
        {
            _back();
            return;
        }

        _name.Text = weapon.Template.Name;
        _numbers.Text = NumbersOf(weapon);
        string look = string.Join('+', WeaponAssembly.PartsOf(weapon).Select(part => part.Id).Prepend(weapon.Id));
        if (look != _look)
        {
            _look = look;
            _preview.Show(weapon);
        }

        List<(Item Holder, PartSlot Slot)> slots = [.. WeaponAssembly.SlotsOf(weapon)];
        (Item Holder, PartSlot Slot)? chosen = slots.Where(entry => entry.Holder.Id == _holderId && entry.Slot.Id == _slotId)
            .Select(entry => ((Item Holder, PartSlot Slot)?)entry)
            .FirstOrDefault();
        List<Item> fitting = chosen is null ? [] : [.. FittingParts(weapon, chosen.Value.Holder, chosen.Value.Slot)];

        // The buttons are kept while they would say the same, so news from the host does not eat a click.
        string shown = $"{look}|{_holderId}|{_slotId}|{string.Join(',', fitting.Select(part => part.Id))}|{_actions.Map.HasStash}";
        if (shown == _shown)
        {
            return;
        }

        _shown = shown;
        ShowSlots(slots);
        ShowParts(chosen, fitting);
    }

    private static VBoxContainer AddList(HBoxContainer row, string title, float width)
    {
        VBoxContainer column = new() { CustomMinimumSize = new Vector2(width, 0f), SizeFlagsHorizontal = SizeFlags.ExpandFill };
        row.AddChild(column);
        column.AddChild(UiKit.Label(title, 14, _dim));
        ScrollContainer scroll = new()
        {
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
            SizeFlagsVertical = SizeFlags.ExpandFill,
        };
        column.AddChild(scroll);
        VBoxContainer list = new() { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        list.AddThemeConstantOverride("separation", 3);
        scroll.AddChild(list);
        return list;
    }

    private static string NumbersOf(Item item)
    {
        if (item.Template.Weapon is null)
        {
            return string.Create(CultureInfo.InvariantCulture, $"A part. Its numbers count on the weapon it is fitted to.\nWeight {item.TotalWeight:0.00} kg");
        }

        WeaponNumbers numbers = WeaponAssembly.Measure(item);
        string complete = numbers.IsComplete ? "Complete" : "INCOMPLETE: a required part is missing";
        return string.Create(
            CultureInfo.InvariantCulture,
            $"Ergonomics {numbers.Ergonomics:0}    Recoil up {numbers.RecoilVertical:0}  side {numbers.RecoilHorizontal:0}    Spread {numbers.SpreadMoa:0.0} MOA\nVelocity {numbers.VelocityPercent:+0;-0;0}%    Weight {numbers.Weight:0.00} kg    {complete}");
    }

    private static bool Takes(PartSlot slot, Item part)
    {
        return part.Template.Part is PartSpec spec && spec.Fittings.Any(slot.Accepts.Contains);
    }

    private static void Clear(VBoxContainer list)
    {
        foreach (Node old in list.GetChildren())
        {
            list.RemoveChild(old);
            old.QueueFree();
        }
    }

    private static Button Line(string text, Action pressed, Color? color = null)
    {
        Button button = UiKit.Button(text, pressed);
        button.Alignment = HorizontalAlignment.Left;
        button.TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis;
        button.AddThemeFontSizeOverride("font_size", 14);
        button.AddThemeStyleboxOverride("normal", UiKit.Box(UiKit.Raised, 5));
        button.AddThemeStyleboxOverride("hover", UiKit.Box(UiKit.Raised.Lightened(0.15f), 5));
        if (color is Color tint)
        {
            button.AddThemeColorOverride("font_color", tint);
            button.AddThemeColorOverride("font_hover_color", tint);
        }

        return button;
    }

    // The parts in reach that the slot takes. A slot that is full is checked by its fittings: the part that is in it
    // comes off first.
    private IEnumerable<Item> FittingParts(Item weapon, Item holder, PartSlot slot)
    {
        bool isFull = holder.PartIn(slot.Id) is not null;
        return _actions.Map.Items()
            .Select(place => place.Item)
            .Where(part => !ReferenceEquals(part, weapon) && part.Count == 1 && part.Template.Part is not null)
            .Where(part => isFull
                ? Takes(slot, part) && !WeaponAssembly.PartsOf(part).Contains(holder)
                : WeaponAssembly.Fits(holder, slot.Id, part));
    }

    // One line per slot, moved to the right by how deep in the weapon its holder sits.
    private void ShowSlots(List<(Item Holder, PartSlot Slot)> slots)
    {
        Clear(_slots);
        Dictionary<int, int> depths = new() { [_weaponId] = 0 };
        foreach ((Item holder, PartSlot slot) in slots)
        {
            int depth = depths.GetValueOrDefault(holder.Id);
            Item? fitted = holder.PartIn(slot.Id);
            if (fitted is not null)
            {
                depths[fitted.Id] = depth + 1;
            }

            bool isChosen = holder.Id == _holderId && slot.Id == _slotId;
            bool isMissing = fitted is null && slot.IsRequired;
            string required = slot.IsRequired ? " (required)" : "";
            string text = $"{new string(' ', depth * 5)}{slot.Name}{required}: {fitted?.Template.Name ?? "empty"}";
            int holderId = holder.Id;
            string slotId = slot.Id;
            _slots.AddChild(Line(text, () => Choose(holderId, slotId), isChosen ? UiKit.Accent : isMissing ? UiKit.Bad : null));
        }
    }

    private void ShowParts((Item Holder, PartSlot Slot)? chosen, List<Item> fitting)
    {
        Clear(_parts);
        if (chosen is not (Item holder, PartSlot slot))
        {
            _parts.AddChild(UiKit.Label("Choose a slot.", 14, _dim));
            return;
        }

        _parts.AddChild(UiKit.Label(slot.Name, 14, UiKit.Accent));
        Item? fitted = holder.PartIn(slot.Id);
        StoreAddress? home = fitted is null ? null : _actions.HomeFor(fitted);
        if (fitted is not null)
        {
            int fittedId = fitted.Id;
            Button remove = Line($"Remove {fitted.Template.Name}", () => Remove(fittedId, home));
            remove.Disabled = home is null;
            remove.TooltipText = home is null ? "There is no room for the part." : "";
            _parts.AddChild(remove);
        }

        foreach (Item part in fitting)
        {
            int partId = part.Id;
            int holderId = holder.Id;
            string slotId = slot.Id;
            Button fit = Line(fitted is null ? part.Template.Name : $"Swap for {part.Template.Name}", () =>
            {
                Remove(fitted?.Id ?? 0, home);
                _actions.Fit(partId, holderId, slotId);
            });
            fit.Disabled = fitted is not null && home is null;
            _parts.AddChild(fit);
        }

        if (fitting.Count == 0)
        {
            _parts.AddChild(UiKit.Label("Nothing in reach fits.", 14, _dim));
        }
    }

    private void Remove(int partId, StoreAddress? home)
    {
        if (partId != 0 && home is StoreAddress to)
        {
            _actions.Move(partId, to);
        }
    }

    private void Choose(int holderId, string slotId)
    {
        _holderId = holderId;
        _slotId = slotId;
        Refresh();
    }
}
