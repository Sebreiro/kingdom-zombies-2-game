using Godot;
using KingdomZombies.Core.Items;
using KingdomZombies.Core.Randomness;
using KingdomZombies.Core.Weapons;

namespace KingdomZombies.Game.Guns;

/// <summary>A firearm in the hands of a survivor on the screen. With a shot it jumps in the hands and its bolt runs.</summary>
public sealed partial class HeldWeapon : Node3D
{
    // What others see of a kick does not need the numbers of the weapon.
    private static readonly RecoilKick _kick = new(Climb: 0f, Aside: 0.02f, Lean: 0.3f, Push: 0.03f, Flip: 0.06f, Roll: 0.04f);

    private readonly RecoilMotion _recoil = new(new SeededRandom(GD.Randi()));

    // Set in Setup.
    private Node3D _model = null!;
    private Item _gun = null!;
    private WeaponMechanism _mechanism = null!;
    private Vector3 _muzzle;

    public void Setup(Item gun)
    {
        _gun = gun;
        _model = WeaponModel.Build(gun);
        AddChild(_model);
        _mechanism = new WeaponMechanism(_model, gun);
        _muzzle = WeaponModel.MuzzleEnd(_model);
    }

    /// <summary>Kicks the weapon as a shot does, and returns what there is to see of it.</summary>
    public ShownShot Shoot()
    {
        _recoil.Shoot(_kick);
        _mechanism.Shoot();
        return new ShownShot(
            _model.GlobalTransform * _muzzle,
            _model.GlobalTransform * _mechanism.Spec.Port,
            _model.GlobalBasis * WeaponMechanism.CaseSpeed(),
            _gun.Template.Weapon!.Caliber,
            WeaponAssembly.IsQuiet(WeaponAssembly.Measure(_gun)));
    }

    public override void _Process(double delta)
    {
        float seconds = (float)delta;
        _recoil.Pass(seconds);
        _model.Position = new Vector3(0f, 0f, -_recoil.Push);
        _model.Rotation = new Vector3(-_recoil.Flip, -_recoil.Twist, _recoil.Roll);
        _mechanism.Pass(seconds, _gun);
    }
}
