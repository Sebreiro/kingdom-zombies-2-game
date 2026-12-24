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
using KingdomZombies.Game.Crowd;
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
    private const float LeverSeconds = 0.35f;
    private static readonly EquipmentSlot[] _slots = [EquipmentSlot.FirstWeapon, EquipmentSlot.SecondWeapon, EquipmentSlot.Sidearm, EquipmentSlot.Melee];
    private static readonly string[] _slotKeys = ["weapon_1", "weapon_2", "weapon_3", "weapon_4"];
    private static readonly MeleeSpec _fists = new() { Damage = 8f, Reach = 1.4f, SwingSeconds = 0.6f, ChopPower = 1f, BuildPower = 1f };

    private Node3D? _model;
    private SelfMessage? _shown;
    private string _look = "none";
    private WeaponMechanism? _mechanism;
    private WeaponHolds? _holds;
    private OpticView? _optic;
    private int _heldId;
    private int _shirt = -1;
    private Vector3 _muzzle;
    private float _swing;
    private float _swingTotal = 1f;
    private bool _hasLanded = true;

    // Set in _Ready.
    private Node3D _pivot = null!;
    private ArmsView _arms = null!;
    private SpotLight3D _torch = null!;
    private bool _isPocketTorchOn;

    // Set in Setup.
    private PlayerRig _rig = null!;
    private GameLink _link = null!;
    private ShotEffects _effects = null!;
    private SoundBank _sounds = null!;
    private Action<string> _notice = null!;
    private HandWork _work = null!;
    private HeldPose _pose = null!;
    private TriggerHand _trigger = null!;

    public override void _Ready()
    {
        _pivot = new Node3D();
        AddChild(_pivot);
        _arms = new ArmsView();
        AddChild(_arms);
        _torch = new SpotLight3D { SpotRange = 45f, SpotAngle = 26f, SpotAttenuation = 0.6f, LightEnergy = 3.5f, Visible = false, ShadowEnabled = true };
        AddChild(_torch);
    }

    /// <summary>The distance the sights of the firearm in hand are set to, or null with anything else in hand.</summary>
    public float? Zero => _link.Client.Held is Item { Template.Weapon: not null } gun ? _trigger.ZeroOf(gun) : null;

    /// <summary>
    /// Takes the body, the link, the effects, the bullets in the air, the sounds and the way to tell the player
    /// something in a line.
    /// </summary>
    public void Setup(PlayerRig rig, GameLink link, ShotEffects effects, BulletFlights bullets, SoundBank sounds, Action<string> notice)
    {
        _rig = rig;
        _link = link;
        _effects = effects;
        _sounds = sounds;
        _notice = notice;
        _work = new HandWork(sounds);
        _pose = new HeldPose(rig, _work);
        _trigger = new TriggerHand(rig, _pose, link, effects, bullets, sounds, notice);
    }

    public override void _Process(double delta)
    {
        float seconds = (float)delta;
        ShowHeld();
        ShowTorch();
        _trigger.Pass(seconds);
        if (_work.Pass(seconds) && _link.Client.Held is Item stuck)
        {
            Eject(stuck, 0.6f);
        }

        Item? held = _link.Client.Held;
        bool isGun = held?.Template.Weapon is not null;
        bool isFree = _rig.HasBody && !_rig.IsHeld && !_rig.IsBuilding && !_work.IsBusy && !_rig.IsCarrying;
        _rig.IsAiming = isFree && isGun && Input.IsActionPressed("aim") && !_rig.IsSprinting;
        if (!isFree)
        {
            _trigger.Rest();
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
        Hold(seconds, held, isGun);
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
        _mechanism = null;
        _holds = null;
        _optic = null;
        if (_heldId != (held?.Id ?? 0))
        {
            Take(held);
        }

        if (held is null)
        {
            _rig.Zoom = 1f;
            return;
        }

        _model = WeaponModel.Build(held);
        _pivot.AddChild(_model);
        if (held.Template.Weapon is null)
        {
            _rig.Zoom = 1f;
            return;
        }

        _mechanism = new WeaponMechanism(_model, held);
        _holds = new WeaponHolds(_model, held, _mechanism);
        _muzzle = WeaponModel.MuzzleEnd(_model);
        _optic = OpticView.Of(_model, held);
        _pose.SightHeight = _optic?.Height ?? WeaponModel.SightHeight(_model, held);
        _pose.EyeDistance = _optic?.EyeDistance ?? HeldPose.UsualEyeDistance;
        WeaponNumbers numbers = WeaponAssembly.Measure(held);
        _rig.Zoom = numbers.Zoom;

        // A handy weapon comes up to the eye faster than a clumsy one.
        _pose.AimSpeed = 2.5f + (Math.Clamp(numbers.Ergonomics, 0f, 100f) * 0.04f);
    }

    // Another item is in the hands: it comes up from below, unless the hands are on the way to it already.
    private void Take(Item? held)
    {
        _heldId = held?.Id ?? 0;
        _pose.Calm();
        if (!ReferenceEquals(_work.Motion, HandMotions.Swap) || !_work.IsBusy)
        {
            _work.Start(HandMotions.Swap, HandlingTimes.DrawSeconds(held), null, HandMotions.RisesFrom);
        }
    }

    // Returns true when a key was taken that keeps the hands from shooting this frame.
    private bool ReadKeys(bool isGun)
    {
        for (int index = 0; index < _slots.Length; index++)
        {
            if (Input.IsActionJustPressed(_slotKeys[index]) && _link.Client.Self.Gear.Holding != _slots[index])
            {
                EquipmentSlot slot = _slots[index];
                Work(HandMotions.Swap, HandlingTimes.DrawSeconds(_link.Client.Gear.In(slot)), new HoldCommand(slot));
                return true;
            }
        }

        if (Input.IsActionJustPressed("toggle_light"))
        {
            SwitchLight();
        }

        if (isGun && _link.Client.Held is Item gun)
        {
            ReadGunKeys(gun, gun.Template.Weapon!);
        }

        return _work.IsBusy;
    }

    private void ReadGunKeys(Item gun, WeaponSpec weapon)
    {
        if (Input.IsActionJustPressed("reload"))
        {
            if (Reloading.IsPossible(_link.Client.Gear, gun))
            {
                Work(HandMotions.Reload(weapon, gun.Chambered is null), HandlingTimes.ReloadSeconds(gun), new ReloadCommand());
            }
            else
            {
                _notice("Nothing to reload with");
            }
        }
        else if (Input.IsActionJustPressed("clear_jam") && gun.IsJammed)
        {
            Work(HandMotions.ClearJam(weapon), HandlingTimes.ClearJamSeconds(gun), new WeaponCommand(WeaponAction.ClearJam));
        }
        else if (Input.IsActionJustPressed("fire_mode") && weapon.FireModes.Count > 1)
        {
            Work(HandMotions.Lever, LeverSeconds, new WeaponCommand(WeaponAction.CycleFireMode));
        }
        else if (Input.IsActionJustPressed("zero_up") || Input.IsActionJustPressed("zero_down"))
        {
            _trigger.TurnSights(gun, Input.IsActionJustPressed("zero_up"));
        }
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

    private void Work(HandMotion motion, float seconds, PlayerCommand command)
    {
        _work.Start(motion, seconds, () => _link.Send(command));
        _trigger.Rest();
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
            PhysicsRayQueryParameters3D.Create(from, from - (camera.GlobalBasis.Z * (melee.Reach + 0.7f)), Layers.Solid | Layers.Zombies | Layers.Low));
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

    private void Shoot(Item gun)
    {
        if (_trigger.Pull(gun, _model is null ? _rig.Camera.GlobalPosition : _model.GlobalTransform * _muzzle))
        {
            _mechanism?.Shoot();
            Eject(gun, 1f);
        }
    }

    // Throws a case out of the port with a share of the usual force.
    private void Eject(Item gun, float force)
    {
        if (_model is null || _mechanism is null || gun.Template.Weapon is not WeaponSpec weapon)
        {
            return;
        }

        Vector3 speed = (_model.GlobalBasis * WeaponMechanism.CaseSpeed() * force) + _rig.Velocity;
        _effects.Eject(_model.GlobalTransform * _mechanism.Spec.Port, speed, weapon.Caliber);
    }

    // The sleeves are those of the survivor the player is now.
    private void Dress()
    {
        if (_link.Client.Survivors.TryGetValue(_link.Client.Self.SurvivorId, out SurvivorData? own) && own.Look != _shirt)
        {
            _shirt = own.Look;
            _arms.Dress(SurvivorColors.Shirt(own.Look));
        }
    }

    // Puts the item where the hands hold it now, with its moving parts and the arms that hold it.
    private void Hold(float seconds, Item? held, bool isGun)
    {
        float arc = _swing > 0f ? HandMotions.Swing.At(1f - (_swing / _swingTotal)) : 0f;
        _pivot.Transform = _pose.Pass(seconds, isGun, arc);
        _optic?.Show(_pose.Eye);
        if (_mechanism is not null && held is not null)
        {
            HandMotion motion = _work.Motion;
            float share = _work.Share;
            _mechanism.Drawn = _work.IsBusy ? motion.Bolt.At(share) : 0f;
            _mechanism.MagazineOut = _work.IsBusy ? motion.Magazine.At(share) : 0f;
            _mechanism.IsKeptOpen = _work.IsBusy && share < motion.OpenUntil;
            _mechanism.Pass(seconds, held);
        }

        bool isShown = _rig.HasBody && !_rig.IsCarrying;
        _pivot.Visible = isShown;
        _arms.Visible = isShown;
        if (isShown)
        {
            Dress();
            _arms.Reach(_pivot.Transform, held, _holds, _work);
        }
    }
}
