using System.Collections.Generic;

namespace KingdomZombies.Application.Messages;

/// <summary>The whole world, sent once to a player who joins.</summary>
public sealed record WorldMessage : HostMessage
{
    public int PlayerId { get; init; }

    public IReadOnlyList<RockData> Rocks { get; init; } = [];

    public IReadOnlyList<SiteData> Sites { get; init; } = [];

    /// <summary>Everything that can change later, as it is now.</summary>
    public ChangesMessage Everything { get; init; } = new();

    public SnapshotMessage Now { get; init; } = new();
}
