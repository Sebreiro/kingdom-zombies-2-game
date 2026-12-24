using System;
using System.Linq;

namespace KingdomZombies.Core.Health;

/// <summary>
/// The health of one survivor, kept per body part, with what ails each part: bleeding and fractures. Losing the head
/// or the thorax is death; another lost part passes later damage on to the rest of the body.
/// </summary>
public sealed class BodyHealth
{
    public const int PartCount = 7;

    private const float LightBleedPerSecond = 0.5f;
    private const float HeavyBleedPerSecond = 1.6f;
    private const float OverflowShare = 0.7f;

    private static readonly float[] _startingHealth = [40f, 90f, 70f, 60f, 60f, 65f, 65f];

    private readonly float[] _current = [.. _startingHealth];
    private readonly float[] _maximum = [.. _startingHealth];
    private readonly BleedLevel[] _bleeding = new BleedLevel[PartCount];
    private readonly bool[] _fractured = new bool[PartCount];

    public bool IsAlive { get; private set; } = true;

    /// <summary>Grows by one with every change, so a screen knows when to read the health again.</summary>
    public int Version { get; private set; }

    /// <summary>The seconds for which pain is dulled.</summary>
    public float PainReliefSeconds { get; private set; }

    public float Total => _current.Sum();

    public float TotalMaximum => _maximum.Sum();

    /// <summary>Whether a fracture or a lost part hurts and no painkiller dulls it.</summary>
    public bool IsInPain => PainReliefSeconds <= 0f
        && Enumerable.Range(0, PartCount).Any(index => _fractured[index] || _current[index] <= 0f);

    /// <summary>The share of walking speed the legs still allow.</summary>
    public float LegFactor => LimbFactor(BodyPart.LeftLeg, BodyPart.RightLeg, 0.3f);

    /// <summary>The share of steadiness the arms still allow.</summary>
    public float ArmFactor => LimbFactor(BodyPart.LeftArm, BodyPart.RightArm, 0.25f);

    public float Current(BodyPart part)
    {
        return _current[(int)part];
    }

    public float Maximum(BodyPart part)
    {
        return _maximum[(int)part];
    }

    public bool IsLost(BodyPart part)
    {
        return _current[(int)part] <= 0f;
    }

    public BleedLevel Bleeding(BodyPart part)
    {
        return _bleeding[(int)part];
    }

    public bool IsFractured(BodyPart part)
    {
        return _fractured[(int)part];
    }

    /// <summary>Takes health from a part. What a lost part can no longer take is spread over the others.</summary>
    public void Damage(BodyPart part, float amount)
    {
        if (!IsAlive || amount <= 0f)
        {
            return;
        }

        Version++;
        int index = (int)part;
        float absorbed = Math.Min(_current[index], amount);
        _current[index] -= absorbed;
        if (_current[index] <= 0f && part is BodyPart.Head or BodyPart.Thorax)
        {
            Die();
            return;
        }

        float overflow = (amount - absorbed) * OverflowShare;
        if (overflow > 0f)
        {
            Spread(overflow);
        }
    }

    /// <summary>Starts a bleeding, or makes a light one heavy.</summary>
    public void Bleed(BodyPart part, BleedLevel level)
    {
        if (level > _bleeding[(int)part])
        {
            _bleeding[(int)part] = level;
            Version++;
        }
    }

    public void Fracture(BodyPart part)
    {
        if (part is BodyPart.Head or BodyPart.Thorax or BodyPart.Stomach || _fractured[(int)part])
        {
            return;
        }

        _fractured[(int)part] = true;
        Version++;
    }

    /// <summary>Lets time pass: bleeding drains health and painkillers wear off.</summary>
    public void Pass(float seconds)
    {
        if (!IsAlive)
        {
            return;
        }

        PainReliefSeconds = Math.Max(0f, PainReliefSeconds - seconds);
        for (int index = 0; index < PartCount && IsAlive; index++)
        {
            float rate = _bleeding[index] switch
            {
                BleedLevel.Light => LightBleedPerSecond,
                BleedLevel.Heavy => HeavyBleedPerSecond,
                _ => 0f,
            };
            if (rate > 0f)
            {
                Drain(index, rate * seconds);
            }
        }
    }

    /// <summary>Gives health back to a part that is not lost, and returns how much it took.</summary>
    public float Heal(BodyPart part, float amount)
    {
        int index = (int)part;
        if (!IsAlive || _current[index] <= 0f)
        {
            return 0f;
        }

        float healed = Math.Clamp(amount, 0f, _maximum[index] - _current[index]);
        _current[index] += healed;
        Version++;
        return healed;
    }

    public void StopBleeding(BodyPart part)
    {
        _bleeding[(int)part] = BleedLevel.None;
        Version++;
    }

    public void Splint(BodyPart part)
    {
        _fractured[(int)part] = false;
        Version++;
    }

    /// <summary>Brings a lost part back with one point of health and a share of its former maximum.</summary>
    public void Restore(BodyPart part, float share)
    {
        int index = (int)part;
        if (!IsAlive || _current[index] > 0f)
        {
            return;
        }

        _maximum[index] = Math.Max(1f, _maximum[index] * share);
        _current[index] = 1f;
        Version++;
    }

    public void RelievePain(float seconds)
    {
        PainReliefSeconds = Math.Max(PainReliefSeconds, seconds);
        Version++;
    }

    /// <summary>Takes health evenly from every part that has some, as hunger and thirst do.</summary>
    public void Wither(float amount)
    {
        if (IsAlive && amount > 0f)
        {
            Version++;
            Spread(amount);
        }
    }

    private void Drain(int index, float amount)
    {
        Version++;
        if (_current[index] > 0f)
        {
            Damage((BodyPart)index, amount);
        }
        else
        {
            Spread(amount);
        }
    }

    private void Spread(float amount)
    {
        int[] alive = [.. Enumerable.Range(0, PartCount).Where(index => _current[index] > 0f)];
        if (alive.Length == 0)
        {
            Die();
            return;
        }

        float share = amount / alive.Length;
        foreach (int index in alive)
        {
            _current[index] = Math.Max(0f, _current[index] - share);
        }

        if (_current[(int)BodyPart.Head] <= 0f || _current[(int)BodyPart.Thorax] <= 0f)
        {
            Die();
        }
    }

    private void Die()
    {
        IsAlive = false;
        Array.Clear(_current);
        Version++;
    }

    private float LimbFactor(BodyPart left, BodyPart right, float lossPerLimb)
    {
        float factor = 1f;
        foreach (BodyPart limb in (BodyPart[])[left, right])
        {
            if (IsLost(limb))
            {
                factor -= lossPerLimb;
            }
            else if (_fractured[(int)limb])
            {
                factor -= lossPerLimb * 0.6f;
            }
        }

        return factor;
    }
}
