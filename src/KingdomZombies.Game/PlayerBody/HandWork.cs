using System;
using Godot;
using KingdomZombies.Game.Guns;
using KingdomZombies.Game.Sound;

namespace KingdomZombies.Game.PlayerBody;

/// <summary>What the hands are doing now: it runs one <see cref="HandMotion"/> to its end, with its sounds and its message to the host.</summary>
internal sealed class HandWork
{
    private readonly SoundBank _sounds;
    private float _seconds = 1f;
    private float _share = 1f;
    private Action? _act;

    public HandWork(SoundBank sounds)
    {
        _sounds = sounds;
    }

    /// <summary>The motion under way, or the last one when the hands are free.</summary>
    public HandMotion Motion { get; private set; } = new();

    /// <summary>How far the motion has come, from 0 to 1.</summary>
    public float Share => _share;

    public bool IsBusy => _share < 1f;

    /// <summary>
    /// Starts a motion that takes a number of seconds in all. The act is what the hands tell the host in the middle
    /// of it. A motion can be entered later than at its start.
    /// </summary>
    public void Start(HandMotion motion, float seconds, Action? act, float from = 0f)
    {
        Motion = motion;
        _seconds = seconds;
        _share = from;
        _act = act;
    }

    /// <summary>Drops the motion. What was not told to the host by then never is.</summary>
    public void Stop()
    {
        _share = 1f;
        _act = null;
    }

    /// <summary>Goes on with the motion. Returns true in the moment in which it throws out a round.</summary>
    public bool Pass(float seconds)
    {
        if (!IsBusy)
        {
            return false;
        }

        float before = _share;
        _share = Math.Min(1f, _share + (seconds / _seconds));
        foreach ((float time, string name, float pitch) in Motion.Sounds)
        {
            if (time >= before && time < _share)
            {
                _sounds.Play(name, -5f, pitch * (float)GD.RandRange(0.96d, 1.04d));
            }
        }

        if (_share >= Motion.ActsAt && _act is not null)
        {
            _act();
            _act = null;
        }

        return Motion.EjectsAt >= before && Motion.EjectsAt < _share;
    }

    /// <summary>Where the left hand is between: the place it left, the place it goes to and how far it is on the way.</summary>
    public (HandPlace From, HandPlace To, float Way) Hand()
    {
        (float Time, HandPlace Place)[] keys = Motion.Hand;
        if (!IsBusy || _share <= keys[0].Time)
        {
            return (HandPlace.Support, HandPlace.Support, 1f);
        }

        for (int index = 1; index < keys.Length; index++)
        {
            if (_share < keys[index].Time)
            {
                float way = (_share - keys[index - 1].Time) / (keys[index].Time - keys[index - 1].Time);
                return (keys[index - 1].Place, keys[index].Place, Mathf.SmoothStep(0f, 1f, way));
            }
        }

        return (keys[^1].Place, keys[^1].Place, 1f);
    }
}
