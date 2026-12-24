namespace KingdomZombies.Application.Messages;

/// <summary>What only one player is told: their own body and gear, and the gear of a survivor they have opened.</summary>
public sealed record SelfMessage : HostMessage
{
    /// <summary>The survivor the player is, or zero while they wait for one.</summary>
    public int SurvivorId { get; init; }

    public HealthData Health { get; init; } = new();

    public GearData Gear { get; init; } = new();

    /// <summary>The gear of the survivor the player manages, or null.</summary>
    public GearData? Other { get; init; }

    /// <summary>The loot box the player has open, or zero.</summary>
    public int OpenBoxId { get; init; }

    /// <summary>Whether the player stands near enough to the main building to use the stash.</summary>
    public bool HasStash { get; init; }
}
