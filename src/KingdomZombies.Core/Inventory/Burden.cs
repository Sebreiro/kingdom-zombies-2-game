using System;

namespace KingdomZombies.Core.Inventory;

/// <summary>What the weight a survivor wears and carries does to them.</summary>
public static class Burden
{
    /// <summary>The kilograms a survivor carries without feeling them.</summary>
    public const float LightLoad = 18f;

    /// <summary>The kilograms at which a survivor is as slow as weight makes them.</summary>
    public const float HeaviestLoad = 60f;

    private const float SlowestShare = 0.6f;
    private const float MostStaminaCost = 2f;

    /// <summary>Returns the share of their speed a survivor keeps under a weight in kilograms.</summary>
    public static float SpeedFactor(float kilograms)
    {
        return 1f - ((1f - SlowestShare) * Share(kilograms));
    }

    /// <summary>Returns how many times the usual stamina a sprint or a jump costs under a weight in kilograms.</summary>
    public static float StaminaFactor(float kilograms)
    {
        return 1f + ((MostStaminaCost - 1f) * Share(kilograms));
    }

    // Zero up to the light load, one from the heaviest load on.
    private static float Share(float kilograms)
    {
        return Math.Clamp((kilograms - LightLoad) / (HeaviestLoad - LightLoad), 0f, 1f);
    }
}
