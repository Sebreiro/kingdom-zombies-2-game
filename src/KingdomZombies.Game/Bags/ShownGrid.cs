using KingdomZombies.Core.Inventory;

namespace KingdomZombies.Game.Bags;

/// <summary>One block of cells on the screen, with the address the host knows it by.</summary>
internal sealed record ShownGrid(ItemGrid Grid, StoreAddress Address, bool IsOwn, string Title);
