using KingdomZombies.Core.Inventory;
using KingdomZombies.Core.Items;

namespace KingdomZombies.Core.Players;

/// <summary>
/// Where an item was found: in a block of cells, in a gear slot or fitted to another item. The item can be taken
/// out of that place and put back exactly as it was.
/// </summary>
public sealed class ItemSpot
{
    private readonly GridPlacement? _placement;

    public ItemSpot(Item item, ItemGrid grid)
    {
        Item = item;
        Grid = grid;
        _placement = grid.Find(item);
    }

    public ItemSpot(Item item, Equipment body, EquipmentSlot slot)
    {
        Item = item;
        Body = body;
        Slot = slot;
    }

    public ItemSpot(Item item, Item parent, string slotId)
    {
        Item = item;
        Parent = parent;
        SlotId = slotId;
    }

    public Item Item { get; }

    public ItemGrid? Grid { get; }

    public Equipment? Body { get; }

    public EquipmentSlot Slot { get; }

    public Item? Parent { get; }

    public string SlotId { get; } = "";

    public void Remove()
    {
        Grid?.Remove(Item);
        Body?.Unequip(Slot);
        Parent?.RemovePart(SlotId);
    }

    /// <summary>Puts the item back where it was taken from.</summary>
    public void Restore()
    {
        if (Item.Count <= 0)
        {
            return;
        }

        if (Grid is not null && _placement is not null && !Grid.TryPlace(Item, _placement.X, _placement.Y, _placement.IsRotated))
        {
            Grid.TryAdd(Item);
        }

        Body?.TryEquip(Item, Slot);
        Parent?.SetPart(SlotId, Item);
    }
}
