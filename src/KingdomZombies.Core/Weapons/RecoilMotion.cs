using System;
using KingdomZombies.Core.Randomness;

namespace KingdomZombies.Core.Weapons;

/// <summary>
/// What a run of shots does to the view and to the weapon in the hands. The view climbs with every shot and drifts
/// aside. After the first shots the hands hold the weapon better, and when the shooting stops the view sinks a part
/// of the way back. The weapon itself jumps back and up in the hands and returns between two shots.
/// </summary>
public sealed class RecoilMotion
{
    // The view takes a kick up within a few hundredths of a second.
    private const float RiseRate = 32f;

    // When the shooting has stopped this long, the arms sink back at this rate, by this share of the climb.
    private const float SettleAfter = 0.12f;
    private const float SettleRate = 7f;
    private const float SettleShare = 0.65f;

    // A pause this long ends a run of shots.
    private const float StreakPause = 0.3f;

    // The shots before the hands get hold of the weapon, what each later shot loses, and the least that is left.
    private const int LooseShots = 3;
    private const float GripPerShot = 0.08f;
    private const float LeastClimb = 0.5f;

    private readonly SeededRandom _random;
    private readonly DampedSpring _push = new(26f, 0.72f);
    private readonly DampedSpring _flip = new(30f, 0.7f);
    private readonly DampedSpring _twist = new(30f, 0.7f);
    private readonly DampedSpring _roll = new(18f, 0.5f);
    private float _comingUp;
    private float _comingRight;
    private float _owedUp;
    private float _owedRight;
    private float _sinceShot;
    private float _wander;

    public RecoilMotion(SeededRandom random)
    {
        _random = random;
    }

    /// <summary>How many shots the run that is under way has.</summary>
    public int Streak { get; private set; }

    /// <summary>How far back the weapon is in the hands now, in metres.</summary>
    public float Push => _push.Reach;

    /// <summary>How far the muzzle points above the view now, in radians.</summary>
    public float Flip => _flip.Reach;

    /// <summary>How far the muzzle points to the right of the view now, in radians.</summary>
    public float Twist => _twist.Reach;

    /// <summary>How far the weapon is turned about its barrel now, in radians.</summary>
    public float Roll => _roll.Reach;

    public void Shoot(RecoilKick kick)
    {
        float hold = Math.Clamp(1f - ((Streak - LooseShots + 1) * GripPerShot), LeastClimb, 1f);
        float spread = Math.Min(1f, 0.5f + (Streak * 0.1f));

        // The way aside wanders from shot to shot instead of jumping, as it does in the hands.
        _wander = Math.Clamp((_wander * 0.6f) + _random.Range(-0.7f, 0.7f), -1f, 1f);
        float aside = kick.Lean + ((1f - kick.Lean) * _wander);
        Streak++;
        _sinceShot = 0f;
        _comingUp += kick.Climb * hold * _random.Range(0.92f, 1.08f);
        _comingRight += kick.Aside * aside * spread;
        _push.Kick(kick.Push * _random.Range(0.92f, 1.08f));
        _flip.Kick(kick.Flip * _random.Range(0.9f, 1.1f));
        _twist.Kick(kick.Aside * aside);
        _roll.Kick(kick.Roll * aside);
    }

    /// <summary>Lets time pass and returns how far the view turns up and to the right in it.</summary>
    public (float Up, float Right) Pass(float seconds)
    {
        _push.Pass(seconds);
        _flip.Pass(seconds);
        _twist.Pass(seconds);
        _roll.Pass(seconds);

        float rise = 1f - MathF.Exp(-RiseRate * seconds);
        float up = _comingUp * rise;
        float right = _comingRight * rise;
        _comingUp -= up;
        _comingRight -= right;
        _owedUp += up * SettleShare;
        _owedRight += right * SettleShare;

        float settling = Math.Clamp(_sinceShot + seconds - SettleAfter, 0f, seconds);
        _sinceShot += seconds;
        if (_sinceShot >= StreakPause)
        {
            Streak = 0;
        }

        float settle = 1f - MathF.Exp(-SettleRate * settling);
        float down = _owedUp * settle;
        float left = _owedRight * settle;
        _owedUp -= down;
        _owedRight -= left;
        return (up - down, right - left);
    }

    /// <summary>
    /// Counts what the player turns the view by themself. What they pull against the climb is not sunk back again.
    /// </summary>
    public void Pull(float up, float right)
    {
        _owedUp = Against(_owedUp, up);
        _owedRight = Against(_owedRight, right);
    }

    /// <summary>Ends all motion at once, as a new weapon or a new body does.</summary>
    public void Calm()
    {
        _push.Stop();
        _flip.Stop();
        _twist.Stop();
        _roll.Stop();
        _comingUp = 0f;
        _comingRight = 0f;
        _owedUp = 0f;
        _owedRight = 0f;
        _wander = 0f;
        Streak = 0;
    }

    private static float Against(float owed, float pull)
    {
        if (owed * pull >= 0f)
        {
            return owed;
        }

        return owed > 0f ? Math.Max(0f, owed + pull) : Math.Min(0f, owed + pull);
    }
}
