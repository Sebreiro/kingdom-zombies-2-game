using System.Collections.Generic;

namespace KingdomZombies.Core.Items;

/// <summary>
/// The fixed description of one kind of item: its name, its size in cells, its weight and what it can do. Every
/// item in the world points to one template, and the templates never change during a game.
/// </summary>
public sealed class ItemTemplate
{
    public required string Id { get; init; }

    public required string Name { get; init; }

    public required ItemCategory Category { get; init; }

    public int Width { get; init; } = 1;

    public int Height { get; init; } = 1;

    /// <summary>The weight of one piece in kilograms.</summary>
    public float Weight { get; init; }

    /// <summary>How many pieces share one cell block. One for an item that does not stack.</summary>
    public int MaxStack { get; init; } = 1;

    /// <summary>The name of the model that shows the item: a file, or for a weapon part a node of its family.</summary>
    public string Model { get; init; } = "";

    /// <summary>The blocks of cells inside the item, for a rig, a backpack or a pouch.</summary>
    public IReadOnlyList<GridSize> Storage { get; init; } = [];

    /// <summary>The places where parts are fitted, for a weapon or a part.</summary>
    public IReadOnlyList<PartSlot> Slots { get; init; } = [];

    public ArmorSpec? Armor { get; init; }

    public WeaponSpec? Weapon { get; init; }

    public PartSpec? Part { get; init; }

    public MagazineSpec? Magazine { get; init; }

    public AmmoSpec? Ammo { get; init; }

    public MedicalSpec? Medical { get; init; }

    public ProvisionSpec? Provision { get; init; }

    public MeleeSpec? Melee { get; init; }

    public bool IsStackable => MaxStack > 1;
}
