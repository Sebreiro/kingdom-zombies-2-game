using System;

namespace KingdomZombies.Core.Weapons;

/// <summary>
/// Something held that is knocked aside and drawn back: it runs out, returns, and swings a little past its rest. The
/// motion is worked out exactly, so it is the same at every frame rate.
/// </summary>
public sealed class DampedSpring
{
    private readonly float _stiffness;
    private readonly float _damping;
    private readonly float _swing;
    private readonly float _speedPerReach;
    private float _speed;

    /// <summary>
    /// Makes a spring at rest. The stiffness is how fast it answers, in radians a second; the damping is below 1,
    /// and the smaller it is the more the spring swings.
    /// </summary>
    public DampedSpring(float stiffness, float damping)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(stiffness);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(damping);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(damping, 1f);
        _stiffness = stiffness;
        _damping = damping * stiffness;
        _swing = stiffness * MathF.Sqrt(1f - (damping * damping));

        // The speed that carries a spring at rest one unit out before it turns.
        float turnsAfter = MathF.Atan2(_swing, _damping) / _swing;
        _speedPerReach = stiffness * MathF.Exp(_damping * turnsAfter);
    }

    /// <summary>How far from its rest the spring is now.</summary>
    public float Reach { get; private set; }

    /// <summary>Knocks the spring, so that from rest it runs out as far as this before it turns back.</summary>
    public void Kick(float reach)
    {
        _speed += reach * _speedPerReach;
    }

    public void Pass(float seconds)
    {
        float fade = MathF.Exp(-_damping * seconds);
        (float sine, float cosine) = MathF.SinCos(_swing * seconds);
        float reach = fade * ((Reach * cosine) + ((_speed + (_damping * Reach)) / _swing * sine));
        _speed = fade * ((_speed * cosine) - (((_damping * _speed) + (_stiffness * _stiffness * Reach)) / _swing * sine));
        Reach = reach;
    }

    /// <summary>Puts the spring at rest at once.</summary>
    public void Stop()
    {
        Reach = 0f;
        _speed = 0f;
    }
}
