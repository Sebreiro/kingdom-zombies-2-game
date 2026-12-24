using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using KingdomZombies.Core.Items;
using KingdomZombies.Core.Weapons;
using KingdomZombies.Game.Scenery;

namespace KingdomZombies.Game.Guns;

/// <summary>
/// The moving parts of the model of one firearm. The bolt or the slide runs with every shot and stays back over an
/// empty magazine, a hand can draw it back, and the magazine comes out and goes in.
/// </summary>
internal sealed class WeaponMechanism
{
    private const float OpenSeconds = 0.022f;
    private const float CloseSeconds = 0.04f;

    // How far a round stuck in the port keeps the bolt open.
    private const float StuckOpen = 0.45f;

    // Where a magazine is that is all the way out: below the view, at the belt of the player.
    private static readonly Vector3 _atBelt = new(0.12f, -0.44f, -0.2f);

    private readonly MechanismSpec _spec;
    private readonly List<(Node3D Node, Transform3D Home)> _runners;
    private readonly List<(Node3D Node, Transform3D Home)> _handles;
    private readonly Node3D? _magazine;
    private readonly Transform3D _magazineHome = Transform3D.Identity;
    private readonly Vector3 _hinge;
    private float _cycle = OpenSeconds + CloseSeconds;

    public WeaponMechanism(Node3D model, Item gun)
    {
        _spec = MechanismSpec.Of(gun.Template.Weapon!.Family);
        _runners = Find(model, _spec.Runners);
        _handles = Find(model, _spec.Handles);
        if (WeaponAssembly.MagazineOf(gun) is Item magazine && ModelLibrary.Find(model, magazine.Template.Model) is MeshInstance3D mesh)
        {
            _magazine = mesh;
            _magazineHome = mesh.Transform;
            MagazineBounds = mesh.Transform * mesh.GetAabb();
            _hinge = new Vector3(0f, MagazineBounds.End.Y - 0.01f, MagazineBounds.End.Z);
        }
    }

    public MechanismSpec Spec => _spec;

    /// <summary>The bounds of the magazine in the weapon, seen from the root of the model.</summary>
    public Aabb MagazineBounds { get; }

    /// <summary>How far a hand draws the action back, from 0 to 1.</summary>
    public float Drawn { get; set; }

    /// <summary>How far the magazine is out, from 0 in the weapon to 1 at the belt.</summary>
    public float MagazineOut { get; set; }

    /// <summary>Set while a reload still has to let the bolt go, although the host has filled the chamber already.</summary>
    public bool IsKeptOpen { get; set; }

    /// <summary>How the magazine is moved from its place in the weapon.</summary>
    public Transform3D MagazineShift { get; private set; } = Transform3D.Identity;

    /// <summary>The way a case comes out, seen from the root of the model: to the right and up, each a little different.</summary>
    public static Vector3 CaseSpeed()
    {
        return new Vector3((float)GD.RandRange(-2.9d, -2.1d), (float)GD.RandRange(1.1d, 1.9d), (float)GD.RandRange(-0.9d, 0.3d));
    }

    /// <summary>Runs the action once, as a shot does.</summary>
    public void Shoot()
    {
        _cycle = 0f;
    }

    /// <summary>Moves the parts on, with the weapon in the state it is in now.</summary>
    public void Pass(float seconds, Item gun)
    {
        _cycle += seconds;
        float open = Math.Max(Drawn, Running());
        bool isLockedOpen = _spec.LocksOpen && gun.Chambered is null && WeaponAssembly.MagazineOf(gun) is { Rounds.Count: 0 };
        if (IsKeptOpen || (isLockedOpen && _cycle > OpenSeconds))
        {
            open = 1f;
        }

        if (gun.IsJammed)
        {
            open = Math.Max(open, StuckOpen);
        }

        foreach ((Node3D node, Transform3D home) in _runners)
        {
            if (_spec.IsShortening)
            {
                node.Scale = new Vector3(1f, 1f, Mathf.Lerp(1f, 0.04f, open));
            }
            else
            {
                node.Position = home.Origin + new Vector3(0f, 0f, -_spec.Travel * open);
            }
        }

        foreach ((Node3D node, Transform3D home) in _handles)
        {
            node.Position = home.Origin + new Vector3(0f, 0f, -_spec.Travel * Drawn);
        }

        if (_magazine is not null)
        {
            MagazineShift = ShiftAt(MagazineOut);
            _magazine.Transform = MagazineShift * _magazineHome;
        }
    }

    private static List<(Node3D Node, Transform3D Home)> Find(Node3D model, IReadOnlyList<string> names)
    {
        return [.. names.Select(name => ModelLibrary.Find(model, name)).OfType<Node3D>().Select(node => (node, node.Transform))];
    }

    // The bolt is thrown back fast and the spring pushes it home a little slower.
    private float Running()
    {
        return _cycle < OpenSeconds
            ? _cycle / OpenSeconds
            : Math.Clamp(1f - ((_cycle - OpenSeconds) / CloseSeconds), 0f, 1f);
    }

    // First out of its seat, rocked or straight, then away to the belt.
    private Transform3D ShiftAt(float share)
    {
        float loose = Mathf.SmoothStep(0f, 0.3f, share);
        float away = Mathf.SmoothStep(0.18f, 1f, share);
        Basis rock = new(Vector3.Right, _spec.MagazineRock * loose);
        Vector3 place = (_spec.MagazineDrop * 0.07f * loose) + (_atBelt * away);
        Transform3D turned = new(rock * new Basis(Vector3.Forward, 0.5f * away), _hinge + place);
        return turned * new Transform3D(Basis.Identity, -_hinge);
    }
}
