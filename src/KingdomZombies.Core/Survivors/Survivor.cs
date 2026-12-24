using KingdomZombies.Core.Geometry;
using KingdomZombies.Core.Health;
using KingdomZombies.Core.Inventory;
using KingdomZombies.Core.Items;

namespace KingdomZombies.Core.Survivors;

/// <summary>
/// One of the people of the camp. A player is one of them at a time; the others work and fight by themselves.
/// Every survivor has the same body and the same slots for gear.
/// </summary>
public sealed class Survivor
{
    public Survivor(int id, string name, int look, MapPoint position)
    {
        Id = id;
        Name = name;
        Look = look;
        Position = position;
    }

    public int Id { get; }

    public string Name { get; }

    /// <summary>A number the game turns into the colours of skin, hair and clothes.</summary>
    public int Look { get; }

    public MapPoint Position { get; set; }

    /// <summary>The direction the survivor faces.</summary>
    public float Facing { get; set; }

    /// <summary>How far up or down a player looks.</summary>
    public float Pitch { get; set; }

    public SurvivorAct Act { get; set; }

    public BodyHealth Health { get; } = new();

    public Needs Needs { get; } = new();

    public Equipment Equipment { get; } = new();

    /// <summary>The player who is this survivor, or zero.</summary>
    public int PlayerId { get; set; }

    /// <summary>The building the survivor works in, or zero.</summary>
    public int WorkplaceId { get; set; }

    /// <summary>The slot whose item is in the survivor's hands.</summary>
    public EquipmentSlot Holding { get; set; } = EquipmentSlot.Melee;

    /// <summary>Whether the survivor stands on a tower, out of a zombie's reach.</summary>
    public bool IsElevated { get; set; }

    /// <summary>Grows whenever the gear changes, so the player who sees it can be told.</summary>
    public int GearVersion { get; private set; }

    public bool IsAlive => Health.IsAlive;

    public bool IsNpc => PlayerId == 0;

    public Item? InHands => Equipment.In(Holding);

    internal Errand Errand { get; } = new();

    public void TouchGear()
    {
        GearVersion++;
    }
}
