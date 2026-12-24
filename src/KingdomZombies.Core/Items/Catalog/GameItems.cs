using System.Linq;

namespace KingdomZombies.Core.Items.Catalog;

/// <summary>The item catalog of the game: every table of this folder together.</summary>
public static class GameItems
{
    public static ItemCatalog Catalog { get; } = new(
        Supplies.All
            .Concat(Firearms.All)
            .Concat(AkParts.All)
            .Concat(ArParts.All)
            .Concat(RailParts.All)
            .Concat(Ammunition.All)
            .Concat(Protection.All)
            .Concat(Carriers.All));
}
