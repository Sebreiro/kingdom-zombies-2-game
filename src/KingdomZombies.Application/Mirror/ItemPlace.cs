using KingdomZombies.Core.Inventory;
using KingdomZombies.Core.Items;

namespace KingdomZombies.Application.Mirror;

/// <summary>
/// Where an item in reach is now: in a block of cells, in a gear slot or fitted to a weapon. The address says which,
/// and the cell and the turn count only for a block of cells.
/// </summary>
public sealed record ItemPlace(
    Item Item,
    StoreAddress Address,
    bool IsOwn,
    ItemGrid? Grid = null,
    int X = 0,
    int Y = 0,
    bool IsRotated = false);
