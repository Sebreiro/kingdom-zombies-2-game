using System;
using System.Linq;
using Godot;
using KingdomZombies.Application.Commands;
using KingdomZombies.Application.Messages;
using KingdomZombies.Core.Health;
using KingdomZombies.Core.Inventory;
using KingdomZombies.Core.Items;
using KingdomZombies.Core.Players;
using KingdomZombies.Core.Weapons;
using KingdomZombies.Game.Guns;
using KingdomZombies.Game.Lan;
using KingdomZombies.Game.Scenery;
using KingdomZombies.Game.Sound;

namespace KingdomZombies.Game.PlayerBody;

/// <summary>
/// What the player holds, in front of the eyes: it shows the item, and turns the fire, aim, reload and weapon keys
/// into what the player sees at once and into commands for the host.
/// </summary>
public sealed partial class PlayerHands : Node3D
{
    private const float BulletReach = 400f;
    private static readonly Vector3 _atHip = new(0.17f, -0.17f, -0.36f);
    private static readonly EquipmentSlot[] _slots = [EquipmentSlot.FirstWeapon, EquipmentSlot.SecondWeapon, EquipmentSlot.Sidearm, EquipmentSlot.Melee];
    private static readonly string[] _slotKeys = ["weapon_1", "weapon_2", "weapon_3", "weapon_4"];
    private static readonly MeleeSpec _fists = new() { Damage = 8f, Reach = 1.4f, SwingSeconds = 0.6f, ChopPower = 1f, BuildPower = 1f };

    private Node3D? _model;
    private SelfMessage? _shown;
    private string _look = "none";
    private Vector3 _muzzle;
    private float _sightHeight;
    private float _cooldown;
    private float _busy;
    private float _busyTotal = 1f;
    private float _swing;
    private float _swingTotal = 1f;
    private float _kick;
    private float _aim;
    private float _bob;
    private int _burst;
    private bool _hasLanded = true;
    private Action? _afterBusy;

    // Set in _Ready.
    private Node3D _pivot = null!;
    private SpotLight3D _torch = null!;
    private bool _isPocketTorchOn;
    private float _aimSpeed = 7f;

    // Set in Setup.
    private PlayerRig _rig = null!;
    private GameLink _link = null!;
    private ShotEffects _effects = null!;
    private SoundBank _sounds = null!;
    private Action<string> _notice = null!;

    public override void _Ready()
    {
        _pivot = new Node3D { Position = _atHip, Rotation = new Vector3(0f, Mathf.Pi, 0f) };
        AddChild(_pivot);
        _torch = new SpotLight3D { SpotRange = 45f, SpotAngle = 26f, SpotAttenuation = 0.6f, LightEnergy = 3.5f, Visible = false, ShadowEnabled = true };
        AddChild(_torch);
    }

    /// <summary>Takes the body, the link, the effects, the sounds and the way to tell the player something in a line.</summary>
    public void Setup(PlayerRig rig, GameLink link, ShotEffects effects, SoundBank sounds, Action<string> notice)
    {
        _rig = rig;
        _link = link;
        _effects = effects;
        _sounds = sounds;
        _notice = notice;
    }

    public override void _Process(double delta)
    {
        float seconds = (float)delta;
        ShowHeld();
        ShowTorch();
        _cooldown = Math.Max(0f, _cooldown - seconds);
        if (_busy > 0f)
        {
            _busy -= seconds;
            if (_busy <= 0f)
            {
                _afterBusy?.Invoke();
                _afterBusy = null;
            }
        }

        Item? held = _link.Client.Held;
        bool isGun = held?.Template.Weapon is not null;
        bool isFree = _rig.HasBody && !_rig.IsHeld && !_rig.IsBuilding && _busy <= 0f && !_rig.IsCarrying;
        _rig.IsAiming = isFree && isGun && Input.IsActionPressed("aim") && !_rig.IsSprinting;
        if (!isFree)
        {
            _burst = 0;
        }
        else if (!ReadKeys(isGun) && isGun)
        {
            Shoot(held!);
        }
        else if (!isGun && Input.IsActionJustPressed("fire") && _swing <= 0f)
        {
            _swingTotal = (held?.Template.Melee ?? _fists).SwingSeconds;
            _swing = _swingTotal;
            _hasLanded = false;
            _sounds.Play("swing", -8f);
        }

        SwingOn(seconds, held?.Template.Melee ?? _fists);
        Place(seconds, isGun);
    }

    // The light on the weapon when it is switched on, or else the weaker torch from the pocket.
    private void ShowTorch()
    {
        bool isWeaponLit = _link.Client.Held is Item held
            && WeaponAssembly.PartsOf(held).Any(part => part.IsSwitchedOn && part.Template.Id.Contains("light", StringComparison.Ordinal));
        _torch.Visible = _rig.HasBody && (isWeaponLit || _isPocketTorchOn);
        _torch.SpotRange = isWeaponLit ? 45f : 26f;
        _torch.LightEnergy = isWeaponLit ? 5f : 3.2f;
    }

    // Shows the item in hand when the host's news about the gear changed what it looks like.
    private void ShowHeld()
    {
        SelfMessage self = _link.Client.Self;
        if (ReferenceEquals(self, _shown))
        {
            return;
        }

        _shown = self;
        Item? held = _link.Client.Held;
        string look = held is null ? "none" : string.Join('+', WeaponAssembly.PartsOf(held).Select(part => part.Id).Prepend(held.Id));
        if (look == _look)
        {
            return;
        }

        _look = look;
        _model?.QueueFree();
        _model = null;
        if (held is null)
        {
            return;
        }

        _model = WeaponModel.Build(held);
        _pivot.AddChild(_model);
        bool isGun = held.Template.Weapon is not null;
        _muzzle = isGun ? WeaponModel.MuzzleEnd(_model) : Vector3.Zero;
        _sightHeight = isGun ? WeaponModel.SightHeight(_model, held) : 0f;
        WeaponNumbers? numbers = isGun ? WeaponAssembly.Measure(held) : null;
        _rig.Zoom = numbers?.Zoom ?? 1f;

        // A handy weapon comes up to the eye faster than a clumsy one.
        _aimSpeed = 4f + (Math.Clamp(numbers?.Ergonomics ?? 50f, 0f, 100f) * 0.06f);
    }

    // Returns true when a key was taken that keeps the hands from shooting this frame.
    private bool ReadKeys(bool isGun)
    {
        for (int index = 0; index < _slots.Length; index++)
        {
            if (Input.IsActionJustPressed(_slotKeys[index]) && _link.Client.Self.Gear.Holding != _slots[index])
            {
                _link.Send(new HoldCommand(_slots[index]));
                Busy(0.45f, null);
                return true;
            }
        }

        if (Input.IsActionJustPressed("toggle_light"))
        {
            SwitchLight();
        }

        if (!isGun)
        {
            return false;
        }

        if (Input.IsActionJustPressed("reload"))
        {
            _sounds.Play("reload", -4f);
            Busy(1.7f, () =>
            {
                _link.Send(new ReloadCommand());
                _sounds.Play("reload", -4f, 1.2f);
            });
        }
        else if (Input.IsActionJustPressed("clear_jam"))
        {
            _sounds.Play("reload", -4f, 0.9f);
            Busy(0.9f, () => _link.Send(new WeaponCommand(WeaponAction.ClearJam)));
        }
        else if (Input.IsActionJustPressed("fire_mode"))
        {
            _link.Send(new WeaponCommand(WeaponAction.CycleFireMode));
            _sounds.Play("click", -6f);
        }

        return _busy > 0f;
    }

    // A weapon with a light or a laser switches those; without one the key is the torch in the pocket.
    private void SwitchLight()
    {
        if (_link.Client.Held is Item held && WeaponAssembly.PartsOf(held).Any(part => part.Template.Part?.IsTactical == true))
        {
            _link.Send(new WeaponCommand(WeaponAction.ToggleDevices));
        }
        else
        {
            _isPocketTorchOn = !_isPocketTorchOn;
        }

        _sounds.Play("click", -6f);
    }

    private void Busy(float seconds, Action? after)
    {
        _busy = seconds;
        _busyTotal = seconds;
        _afterBusy = after;
        _burst = 0;
    }

    private void Shoot(Item gun)
    {
        FireMode mode = WeaponHandling.FireModeOf(gun);
        if (Input.IsActionJustPressed("fire"))
        {
            _burst = mode == FireMode.Burst ? 3 : 1;
        }

        bool wants = mode == FireMode.Automatic ? Input.IsActionPressed("fire") : _burst > 0;
        if (!wants || _cooldown > 0f)
        {
            return;
        }

        _burst = Math.Max(0, _burst - 1);
        TriggerResult result = _link.Client.PredictTrigger();
        if (result != TriggerResult.Fired)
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
            return;
        }

        _cooldown = 60f / gun.Template.Weapon!.RoundsPerMinute;
        Fire(gun, WeaponAssembly.Measure(gun));
    }

    private void Fire(Item gun, WeaponNumbers numbers)
    {
        Camera3D camera = _rig.Camera;
        float steadiness = _link.Client.Self.Health.ArmFactor * (_rig.Stance == Stance.Standing ? 1f : 1.35f);
        float spread = ((Mathf.DegToRad(numbers.SpreadMoa / 60f) * (_rig.IsAiming ? 1f : 3f)) + (_rig.IsAiming ? 0f : 0.012f))
            * (1f + (_rig.GroundSpeed * 0.4f)) / steadiness;
        Vector3 aim = camera.GlobalBasis * new Vector3((float)GD.Randfn(0d, spread), (float)GD.Randfn(0d, spread), -1f).Normalized();
        Vector3 from = camera.GlobalPosition;
        Vector3 end = from + (aim * BulletReach);
        Godot.Collections.Dictionary hit = camera.GetWorld3D().DirectSpaceState.IntersectRay(
            PhysicsRayQueryParameters3D.Create(from, end, Layers.Solid | Layers.Zombies));
        int zombieId = 0;
        BodyPart part = BodyPart.Thorax;
        if (hit.Count > 0)
        {
            end = hit["position"].AsVector3();
            if (hit["collider"].AsGodotObject() is TargetBody { Kind: TargetKind.Zombie } zombie)
            {
                zombieId = zombie.Id;
                part = HitZones.PartAt(zombie, end);
                _effects.Blood(end);
            }
            else
            {
                _effects.Dust(end);
            }
        }

        _link.Send(new FireCommand(end.X, end.Z, zombieId, part, from.DistanceTo(end)));
        float hold = (_rig.IsAiming ? 0.75f : 1f) / steadiness;
        _rig.Kick(numbers.RecoilVertical * 0.00016f * hold, (float)GD.RandRange(-1d, 1d) * numbers.RecoilHorizontal * 0.0001f * hold);
        _kick = 1f;
        _effects.Shot(_model is null ? from : _model.GlobalTransform * _muzzle, end);
        bool isQuiet = numbers.HearingDistance < WeaponAssembly.BaseHearingDistance * 0.5f;
        _sounds.Play(isQuiet ? "shot_quiet" : gun.Template.Weapon!.Kind == WeaponKind.Pistol ? "shot_pistol" : "shot_rifle", -3f, (float)GD.RandRange(0.95d, 1.05d));
    }

    // Moves a swing on, and lands it when the hand weapon is at the far end of its arc.
    private void SwingOn(float seconds, MeleeSpec melee)
    {
        _rig.IsSwinging = _swing > 0f;
        if (_swing <= 0f)
        {
            return;
        }

        _swing -= seconds;
        if (_hasLanded || _swing > _swingTotal * 0.45f)
        {
            return;
        }

        _hasLanded = true;
        Camera3D camera = _rig.Camera;
        Vector3 from = camera.GlobalPosition;
        Godot.Collections.Dictionary hit = camera.GetWorld3D().DirectSpaceState.IntersectRay(
            PhysicsRayQueryParameters3D.Create(from, from - (camera.GlobalBasis.Z * (melee.Reach + 0.7f)), Layers.Solid | Layers.Zombies));
        TargetBody? target = hit.Count > 0 ? hit["collider"].AsGodotObject() as TargetBody : null;
        Vector3 place = hit.Count > 0 ? hit["position"].AsVector3() : from;
        switch (target?.Kind)
        {
            case TargetKind.Zombie:
                _link.Send(new SwingCommand(MeleeTarget.Zombie, target.Id, HitZones.PartAt(target, place), 0f));
                _effects.Blood(place);
                _sounds.Play("hit", -2f);
                break;
            case TargetKind.Tree:
                _link.Send(new SwingCommand(MeleeTarget.Tree, target.Id, BodyPart.Thorax, place.Y));
                _effects.Chips(place);
                break;
            case TargetKind.Building:
                _link.Send(new SwingCommand(MeleeTarget.Building, target.Id, BodyPart.Thorax, place.Y));
                _sounds.Play("knock", -3f);
                break;
            default:
                _link.Send(new SwingCommand(MeleeTarget.Nothing, 0, BodyPart.Thorax, 0f));
                break;
        }
    }

    // Puts the item where the hands hold it now: at the hip, at the eye, dipped while busy, in the arc of a swing.
    private void Place(float seconds, bool isGun)
    {
        _aim = Mathf.MoveToward(_aim, _rig.IsAiming ? 1f : 0f, seconds * _aimSpeed);
        _kick = Mathf.MoveToward(_kick, 0f, seconds * 7f);
        _bob += seconds * _rig.GroundSpeed * 2.4f;
        Vector3 sway = new Vector3(Mathf.Sin(_bob) * 0.007f, Mathf.Abs(Mathf.Cos(_bob)) * 0.006f, 0f) * (1f - _aim);
        Vector3 atEye = new(0f, -_sightHeight, -0.26f);
        Vector3 place = _atHip.Lerp(atEye, isGun ? _aim : 0f) + sway + new Vector3(0f, 0f, _kick * 0.045f);
        float dip = _busy > 0f ? Mathf.Sin(Mathf.Pi * (1f - (_busy / _busyTotal))) : 0f;
        float arc = _swing > 0f ? Mathf.Sin(Mathf.Pi * (1f - (_swing / _swingTotal))) : 0f;
        place += new Vector3(0f, -0.22f * dip, 0f) + new Vector3(-0.1f, 0.04f, -0.22f) * arc;
        _pivot.Position = place;
        float tilt = (_kick * 0.05f) - (dip * 0.5f) - (arc * 1.25f) + (isGun ? 0f : -0.3f) + (_rig.IsCarrying ? -1.3f : 0f);
        _pivot.Rotation = new Vector3(-tilt, Mathf.Pi, arc * 0.35f);
        _pivot.Visible = !_rig.IsCarrying;
    }
}
