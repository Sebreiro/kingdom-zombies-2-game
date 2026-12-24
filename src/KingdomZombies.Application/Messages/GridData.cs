using System.Collections.Generic;

namespace KingdomZombies.Application.Messages;

/// <summary>A block of item cells and what lies in it.</summary>
public sealed record GridData(int Width, int Height, IReadOnlyList<PlacedItemData> Items);
