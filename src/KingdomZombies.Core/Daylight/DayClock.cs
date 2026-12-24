using System;
using KingdomZombies.Core.Changes;
using KingdomZombies.Core.Geometry;

namespace KingdomZombies.Core.Daylight;

/// <summary>
/// The time of the world. A day runs from dawn to dawn: two thirds of it are light and the last third is the night.
/// The first day is day one, and the night that ends day one is night one.
/// </summary>
public sealed class DayClock
{
    /// <summary>The length of a day and its night in seconds.</summary>
    public const float DayLength = 1200f;

    /// <summary>The share of the day at which the night starts.</summary>
    public const float Dusk = 2f / 3f;

    private const float DawnHour = 5f;

    /// <summary>The seconds since the first dawn.</summary>
    public float Seconds { get; private set; }

    public int Day => 1 + (int)(Seconds / DayLength);

    /// <summary>How far the day has come, from zero at dawn to one at the next dawn.</summary>
    public float Fraction => Seconds % DayLength / DayLength;

    public bool IsNight => Fraction >= Dusk;

    /// <summary>How far the night has come, from zero to one, or zero by day.</summary>
    public float NightFraction => IsNight ? (Fraction - Dusk) / (1f - Dusk) : 0f;

    /// <summary>The hour of the day on a clock, where dawn is at five and dusk at twenty-one.</summary>
    public float Hour => (DawnHour + (Fraction * 24f)) % 24f;

    /// <summary>Moves the time on and says so when the night or a new day starts.</summary>
    public void Pass(float seconds, ChangeLog changes)
    {
        bool wasNight = IsNight;
        int day = Day;
        Seconds += seconds;
        if (Day != day)
        {
            changes.Happened(GameEventKind.DayStarted, default(MapPoint), value: Day);
        }
        else if (IsNight && !wasNight)
        {
            changes.Happened(GameEventKind.NightStarted, default(MapPoint), value: Day);
        }
    }

    /// <summary>Jumps to a share of the current day, for a test or a new game that starts in the morning.</summary>
    public void SetFraction(float fraction)
    {
        Seconds = ((Day - 1) * DayLength) + (Math.Clamp(fraction, 0f, 0.999f) * DayLength);
    }
}
