using KingdomZombies.Core.Inventory;

namespace KingdomZombies.Application.Mirror;

/// <summary>One block of cells on the screen, with the address the host knows it by.</summary>
public sealed record ShownGrid(ItemGrid Grid, StoreAddress Address, bool IsOwn, string Title);
