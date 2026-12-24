using System;

namespace KingdomZombies.Core.Health;

/// <summary>The energy and water of a survivor a player controls. Both run down, and an empty one costs health.</summary>
public sealed class Needs
{
    public const float Full = 100f;

    // A full store lasts this many seconds of play.
    private const float EnergySeconds = 2400f;
    private const float WaterSeconds = 1800f;
    private const float WitherPerSecond = 0.35f;

    public float Energy { get; private set; } = Full;

    public float Water { get; private set; } = Full;

    /// <summary>Lets time pass and returns the health the body loses to hunger and thirst in that time.</summary>
    public float Pass(float seconds)
    {
        Energy = Math.Max(0f, Energy - (Full / EnergySeconds * seconds));
        Water = Math.Max(0f, Water - (Full / WaterSeconds * seconds));
        float loss = 0f;
        if (Energy <= 0f)
        {
            loss += WitherPerSecond * seconds;
        }

        if (Water <= 0f)
        {
            loss += WitherPerSecond * seconds;
        }

        return loss;
    }

    public void Consume(float energy, float water)
    {
        Energy = Math.Clamp(Energy + energy, 0f, Full);
        Water = Math.Clamp(Water + water, 0f, Full);
    }
}
