using System.Collections.Generic;

namespace KingdomZombies.Application.Messages;

/// <summary>Everything that moves, at one tick: the time, the survivors and the zombies.</summary>
public sealed record SnapshotMessage : HostMessage
{
    public long Tick { get; init; }

    /// <summary>The seconds since the first dawn.</summary>
    public float ClockSeconds { get; init; }

    public IReadOnlyList<SurvivorState> Survivors { get; init; } = [];

    public IReadOnlyList<ZombieState> Zombies { get; init; } = [];
}
