using System;
using System.Collections.Generic;

namespace KingdomZombies.Core.Randomness;

/// <summary>
/// The only source of chance in the rules. The same seed gives the same numbers on every machine, so a world can be
/// made again from its seed and a test can rely on an outcome.
/// </summary>
public sealed class SeededRandom
{
    private ulong _state;

    public SeededRandom(ulong seed)
    {
        _state = seed;
    }

    /// <summary>Returns 64 random bits (the SplitMix64 sequence).</summary>
    public ulong NextBits()
    {
        _state += 0x9E3779B97F4A7C15UL;
        ulong mixed = _state;
        mixed = (mixed ^ (mixed >> 30)) * 0xBF58476D1CE4E5B9UL;
        mixed = (mixed ^ (mixed >> 27)) * 0x94D049BB133111EBUL;
        return mixed ^ (mixed >> 31);
    }

    /// <summary>Returns a number from 0 up to, but not including, 1.</summary>
    public float NextFloat()
    {
        return (NextBits() >> 40) * (1f / (1 << 24));
    }

    /// <summary>Returns a whole number from 0 up to, but not including, the limit.</summary>
    public int NextInt(int limit)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(limit);
        return (int)(NextBits() % (ulong)limit);
    }

    /// <summary>Returns a whole number from the minimum up to, but not including, the limit.</summary>
    public int NextInt(int minimum, int limit)
    {
        return minimum + NextInt(limit - minimum);
    }

    public float Range(float minimum, float maximum)
    {
        return minimum + ((maximum - minimum) * NextFloat());
    }

    public bool Chance(float probability)
    {
        return NextFloat() < probability;
    }

    public T Pick<T>(IReadOnlyList<T> choices)
    {
        return choices[NextInt(choices.Count)];
    }

    /// <summary>Returns a new source whose numbers do not depend on how many this one gives out later.</summary>
    public SeededRandom Fork()
    {
        return new SeededRandom(NextBits());
    }
}
