using KingdomZombies.Core.Geometry;
using KingdomZombies.Core.Inventory;

namespace KingdomZombies.Core.Loot;

/// <summary>Something on the map that holds items: a crate in a ruin, a bag someone dropped, what a dead survivor carried.</summary>
public sealed class LootBox
{
    public LootBox(int id, string kind, MapPoint position, float angle, ItemGrid grid, bool isTemporary)
    {
        Id = id;
        Kind = kind;
        Position = position;
        Angle = angle;
        Grid = grid;
        IsTemporary = isTemporary;
    }

    public int Id { get; }

    /// <summary>The name of the container model.</summary>
    public string Kind { get; }

    public MapPoint Position { get; }

    public float Angle { get; }

    public ItemGrid Grid { get; }

    /// <summary>Whether the box goes away once it is empty, as a dropped bag does.</summary>
    public bool IsTemporary { get; }
}
