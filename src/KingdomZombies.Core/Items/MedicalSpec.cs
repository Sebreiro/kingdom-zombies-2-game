namespace KingdomZombies.Core.Items;

/// <summary>What makes an item medicine. An item has charges, and each treatment uses some of them.</summary>
public sealed record MedicalSpec
{
    public required float UseSeconds { get; init; }

    /// <summary>The charges of a new item: health points for a kit, uses for a bandage.</summary>
    public required float Charges { get; init; }

    /// <summary>The most health one use restores. Each point costs one charge.</summary>
    public float HealPerUse { get; init; }

    /// <summary>The charges it costs to stop a light bleeding, or zero when the item cannot.</summary>
    public float LightBleedCost { get; init; }

    public float HeavyBleedCost { get; init; }

    public float FractureCost { get; init; }

    /// <summary>The seconds without pain one use gives, at the cost of one charge.</summary>
    public float PainReliefSeconds { get; init; }

    /// <summary>The share of its full health a lost body part gets back, or zero when the item cannot restore one.</summary>
    public float RestoreShare { get; init; }
}
