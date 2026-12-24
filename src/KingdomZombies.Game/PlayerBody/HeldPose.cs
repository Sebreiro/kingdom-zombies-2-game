using System;
using Godot;
using KingdomZombies.Core.Randomness;
using KingdomZombies.Core.Weapons;

namespace KingdomZombies.Game.PlayerBody;

/// <summary>
/// Where the hands hold what is in them: at the hip, at the eye or across the chest in a run. On top of that come
/// the breath, the steps, the lag of a weapon that follows a quick turn, the recoil and what the hands do with it.
/// </summary>
internal sealed class HeldPose
{
    /// <summary>How far behind the grip the eye is over iron sights, in metres.</summary>
    public const float UsualEyeDistance = 0.25f;

    private const float Breath = 0.0017f;
    private const float LongestLag = 0.09f;

    private static readonly Vector3 _atHip = new(0.15f, -0.17f, -0.34f);
    private static readonly Vector3 _inRun = new(-0.05f, -0.06f, 0.06f);

    private readonly PlayerRig _rig;
    private readonly HandWork _work;
    private readonly RecoilMotion _recoil = new(new SeededRandom(GD.Randi()));
    private float _aim;
    private float _run;
    private float _steps;
    private float _breath;
    private float _lagUp;
    private float _lagRight;

    public HeldPose(PlayerRig rig, HandWork work)
    {
        _rig = rig;
        _work = work;
    }

    /// <summary>How fast the weapon in hand comes up to the eye, in ways a second.</summary>
    public float AimSpeed { get; set; } = 7f;

    /// <summary>The height of the line of sight over the grip of the weapon in hand.</summary>
    public float SightHeight { get; set; }

    /// <summary>How far behind the grip the eye is when aiming: a scope wants it at one distance from its glass.</summary>
    public float EyeDistance { get; set; } = UsualEyeDistance;

    /// <summary>How near the eye is to the sights, from 0 at the hip to 1 behind them.</summary>
    public float Eye { get; private set; }

    /// <summary>How far the barrel points above and to the right of the view, in radians: a bullet goes that way.</summary>
    public (float Up, float Right) Barrel { get; private set; }

    /// <summary>Throws the weapon and the view as a shot does.</summary>
    public void Shoot(RecoilKick kick)
    {
        _recoil.Shoot(kick);
    }

    /// <summary>Ends the recoil of the weapon that was in the hands.</summary>
    public void Calm()
    {
        _recoil.Calm();
    }

    /// <summary>Lets time pass, turns the view as the recoil says, and returns the place of the item seen from the eyes.</summary>
    public Transform3D Pass(float seconds, bool isGun, float swing)
    {
        (float ownUp, float ownRight) = _rig.TakeOwnTurn();
        _recoil.Pull(ownUp, ownRight);
        (float up, float right) = _recoil.Pass(seconds);
        _rig.Turn(up, right, _recoil.Roll * 0.35f);

        _aim = Mathf.MoveToward(_aim, _rig.IsAiming ? 1f : 0f, seconds * AimSpeed);
        _run = Mathf.MoveToward(_run, _rig.IsSprinting && !_work.IsBusy ? 1f : 0f, seconds * 5f);
        _steps += seconds * _rig.GroundSpeed * 2.4f;
        _breath += seconds;
        float follow = MathF.Exp(-11f * seconds);
        float weight = Mathf.Lerp(0.3f, 0.06f, _aim);
        _lagUp = Mathf.Clamp((_lagUp - (ownUp * weight)) * follow, -LongestLag, LongestLag);
        _lagRight = Mathf.Clamp((_lagRight - (ownRight * weight)) * follow, -LongestLag, LongestLag);

        float eye = Mathf.SmoothStep(0f, 1f, isGun ? _aim : 0f);
        Eye = eye;
        (float swayUp, float swayRight) = Sway(eye);
        Barrel = (_recoil.Flip + _lagUp + swayUp, _recoil.Twist + _lagRight + swayRight);
        return Placed(eye, isGun, swing);
    }

    // The breath moves the muzzle in a slow figure, more for tired and hurt arms and on the move.
    private (float Up, float Right) Sway(float eye)
    {
        float tired = 1f + (1.4f * (1f - (_rig.Stamina / PlayerRig.MostStamina)));
        float size = Breath * tired * (1f + (_rig.GroundSpeed * 0.7f)) * Mathf.Lerp(1.8f, 1f, eye) / _rig.Steadiness;
        return (size * MathF.Sin(_breath * 1.7f), size * 0.8f * MathF.Sin((_breath * 0.95f) + 0.6f));
    }

    private Transform3D Placed(float eye, bool isGun, float swing)
    {
        HandMotion motion = _work.Motion;
        float share = _work.IsBusy ? _work.Share : 1f;
        float run = Mathf.SmoothStep(0f, 1f, _run);
        float loose = 1f - (eye * 0.9f);
        Vector3 steps = new Vector3(Mathf.Sin(_steps) * 0.008f, -Mathf.Abs(Mathf.Cos(_steps)) * 0.007f, 0f) * loose * Math.Min(1f, _rig.GroundSpeed) * (1f + run);
        Vector3 place = _atHip.Lerp(new Vector3(0f, -SightHeight, -EyeDistance), eye)
            + steps
            + (_inRun * run)
            + new Vector3(motion.Right.At(share), motion.Up.At(share), _recoil.Push + motion.Back.At(share))
            + (new Vector3(-0.1f, 0.04f, -0.22f) * swing);
        float up = Barrel.Up + Mathf.DegToRad(motion.Pitch.At(share)) - (swing * 1.05f) - (isGun ? run * 0.35f : 0.62f);
        float right = Barrel.Right + Mathf.DegToRad(motion.Yaw.At(share)) - (isGun ? run * 0.75f : 0f);
        float roll = Mathf.DegToRad(motion.Roll.At(share)) - (_recoil.Roll * 1f) + (Mathf.Sin(_steps) * 0.012f * loose) + (swing * 0.35f);
        return new Transform3D(Basis.FromEuler(new Vector3(up, -right, roll)) * new Basis(Vector3.Up, Mathf.Pi), place);
    }
}
