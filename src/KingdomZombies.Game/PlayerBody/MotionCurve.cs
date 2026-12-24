using Godot;

namespace KingdomZombies.Game.PlayerBody;

/// <summary>One number of a motion over its time: it eases from key to key, and holds before the first and after the last.</summary>
internal sealed class MotionCurve
{
    private readonly (float Time, float Value)[] _keys;

    public MotionCurve(params (float Time, float Value)[] keys)
    {
        _keys = keys;
    }

    /// <summary>A number that stays at zero.</summary>
    public static MotionCurve Still { get; } = new((0f, 0f));

    public float At(float time)
    {
        if (time <= _keys[0].Time)
        {
            return _keys[0].Value;
        }

        for (int index = 1; index < _keys.Length; index++)
        {
            (float end, float value) = _keys[index];
            if (time < end)
            {
                (float start, float from) = _keys[index - 1];
                return Mathf.Lerp(from, value, Mathf.SmoothStep(0f, 1f, (time - start) / (end - start)));
            }
        }

        return _keys[^1].Value;
    }
}
