using System;
using System.Collections.Generic;
using Godot;
using KingdomZombies.Application.Commands;
using KingdomZombies.Core.Ballistics;
using KingdomZombies.Core.Items;
using KingdomZombies.Core.Weapons;
using KingdomZombies.Game.Guns;
using KingdomZombies.Game.Lan;
using KingdomZombies.Game.Scenery;
using KingdomZombies.Game.Sound;

namespace KingdomZombies.Game.PlayerBody;

/// <summary>
/// The trigger finger and the eye on the sights: decides when the weapon in hand fires, lets the bullet go the way
/// the barrel points, and keeps the distance the sights of each weapon are set to.
/// </summary>
internal sealed class TriggerHand
{
    // How far a shot is traced to tell the others where it was aimed.
    private const float AimReach = 400f;
    private const float StreakLength = 12f;

    private readonly Dictionary<int, float> _zeroes = [];
    private readonly PlayerRig _rig;
    private readonly HeldPose _pose;
    private readonly GameLink _link;
    private readonly ShotEffects _effects;
    private readonly BulletFlights _bullets;
    private readonly SoundBank _sounds;
    private readonly Action<string> _notice;
    private float _cooldown;
    private int _burst;
    private int _shot;

    public TriggerHand(PlayerRig rig, HeldPose pose, GameLink link, ShotEffects effects, BulletFlights bullets, SoundBank sounds, Action<string> notice)
    {
        _rig = rig;
        _pose = pose;
        _link = link;
        _effects = effects;
        _bullets = bullets;
        _sounds = sounds;
        _notice = notice;
    }

    public void Pass(float seconds)
    {
        // A little less than nothing is kept, so that the rate of fire does not depend on the frame rate.
        _cooldown = Math.Max(-seconds, _cooldown - seconds);
    }

    /// <summary>Ends a burst that is under way.</summary>
    public void Rest()
    {
        _burst = 0;
    }

    /// <summary>The distance the sights of a weapon are set to, in metres.</summary>
    public float ZeroOf(Item gun)
    {
        return _zeroes.TryGetValue(gun.Id, out float zero) ? zero : SightZero.DefaultOf(gun.Template.Weapon!.Kind);
    }

    /// <summary>Sets the sights of a weapon one step further or nearer.</summary>
    public void TurnSights(Item gun, bool isUp)
    {
        float zero = SightZero.Turn(gun.Template.Weapon!.Kind, ZeroOf(gun), isUp);
        _zeroes[gun.Id] = zero;
        _notice($"Sights set to {zero:0} m");
        _sounds.Play("click", -8f);
    }

    /// <summary>
    /// Fires when the trigger and the fire mode say so. The second argument is where the muzzle is, for the flash.
    /// Returns true when a round left the barrel.
    /// </summary>
    public bool Pull(Item gun, Vector3 muzzle)
    {
        FireMode mode = WeaponHandling.FireModeOf(gun);
        if (Input.IsActionJustPressed("fire"))
        {
            _burst = mode == FireMode.Burst ? 3 : 1;
        }

        bool wants = mode == FireMode.Automatic ? Input.IsActionPressed("fire") : _burst > 0;
        if (!wants || _cooldown > 0f)
        {
            _cooldown = wants ? _cooldown : Math.Max(0f, _cooldown);
            return false;
        }

        _burst = Math.Max(0, _burst - 1);
        TriggerResult result = _link.Client.PredictTrigger(out AmmoSpec? round);
        if (result != TriggerResult.Fired || round is null)
        {
            _burst = 0;
            _cooldown = 0.3f;
            _sounds.Play("click", -4f);
            _notice(result switch
            {
                TriggerResult.Jammed => "Jammed: press T to clear it",
                TriggerResult.Empty => "Empty: press R to reload",
                _ => "This weapon lacks a part",
            });
            return false;
        }

        _cooldown += 60f / gun.Template.Weapon!.RoundsPerMinute;
        Fire(gun, round, muzzle);
        return true;
    }

    private void Fire(Item gun, AmmoSpec round, Vector3 muzzle)
    {
        WeaponNumbers numbers = WeaponAssembly.Measure(gun);
        WeaponKind kind = gun.Template.Weapon!.Kind;
        Camera3D camera = _rig.Camera;
        float steadiness = _rig.Steadiness;
        float spread = ((Mathf.DegToRad(numbers.SpreadMoa / 60f) * (_rig.IsAiming ? 1f : 3f)) + (_rig.IsAiming ? 0f : 0.012f))
            * (1f + (_rig.GroundSpeed * 0.4f)) * (1f + (round.SpreadPercent / 100f)) / steadiness;
        float speed = BulletFlight.MuzzleSpeed(round, numbers.VelocityPercent);
        float drag = BulletFlight.DragOf(round);

        // The bullet goes where the barrel points, which recoil and breath move about the middle of the view. The
        // barrel lies below the sights and points up a little, so the bullet meets the line of sight at the zero.
        float height = SightZero.HeightOverBarrel(kind);
        float lift = Mathf.Tan(BulletFlight.ZeroAngle(speed, drag, ZeroOf(gun), height));
        (float up, float right) = _pose.Barrel;
        Vector3 way = camera.GlobalBasis * new Vector3((float)GD.Randfn(right, spread), (float)GD.Randfn(up, spread) + lift, -1f).Normalized();
        Vector3 from = camera.GlobalPosition - (camera.GlobalBasis.Y * height);
        Vector3 aimed = AimedAt(camera, from, way);

        // The host must know of the shot before it hears what the bullet hit.
        _shot++;
        _link.Send(new FireCommand(aimed.X, aimed.Z, _shot));
        _bullets.Fire(_shot, from, way * speed, drag, round.IsTracer);
        bool isQuiet = WeaponAssembly.IsQuiet(numbers);
        _pose.Shoot(RecoilKick.Of(gun.Template.Weapon!, numbers, round, steadiness, _rig.IsAiming));
        _effects.Shot(muzzle, muzzle + (way * StreakLength), isQuiet);
        _sounds.Play(isQuiet ? "shot_quiet" : kind == WeaponKind.Pistol ? "shot_pistol" : "shot_rifle", -3f, (float)GD.RandRange(0.95d, 1.05d));
    }

    // Where a straight line from the barrel ends: what the others are told the shot was aimed at.
    private static Vector3 AimedAt(Camera3D camera, Vector3 from, Vector3 way)
    {
        Vector3 end = from + (way * AimReach);
        Godot.Collections.Dictionary hit = camera.GetWorld3D().DirectSpaceState.IntersectRay(
            PhysicsRayQueryParameters3D.Create(from, end, Layers.Solid | Layers.Zombies));
        return hit.Count > 0 ? hit["position"].AsVector3() : end;
    }
}
