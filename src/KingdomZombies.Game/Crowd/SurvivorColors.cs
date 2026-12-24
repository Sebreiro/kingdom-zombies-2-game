using Godot;

namespace KingdomZombies.Game.Crowd;

/// <summary>The colours that tell the survivors apart, from the number of the look the host gave each.</summary>
internal static class SurvivorColors
{
    private static readonly Color[] _shirts = [new(0.36f, 0.42f, 0.3f), new(0.5f, 0.3f, 0.25f), new(0.25f, 0.33f, 0.45f), new(0.55f, 0.5f, 0.38f), new(0.3f, 0.3f, 0.32f), new(0.45f, 0.38f, 0.5f)];
    private static readonly Color[] _hairs = [new(0.12f, 0.09f, 0.07f), new(0.45f, 0.3f, 0.15f), new(0.75f, 0.65f, 0.4f), new(0.3f, 0.3f, 0.3f)];

    public static Color Shirt(int look)
    {
        return _shirts[look % _shirts.Length];
    }

    public static Color Hair(int look)
    {
        return _hairs[look / _shirts.Length % _hairs.Length];
    }
}
