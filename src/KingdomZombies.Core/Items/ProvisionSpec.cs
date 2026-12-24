namespace KingdomZombies.Core.Items;

/// <summary>What makes an item food or drink.</summary>
public sealed record ProvisionSpec(float Energy, float Water, float UseSeconds);
