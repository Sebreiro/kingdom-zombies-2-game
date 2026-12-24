using System;
using System.Linq;
using Godot;
using KingdomZombies.Core.Items;
using KingdomZombies.Core.Weapons;
using KingdomZombies.Game.Scenery;

namespace KingdomZombies.Game.Guns;

/// <summary>
/// Knows where on one firearm the left hand goes: below the handguard that is fitted, on the foregrip, on the
/// magazine, on the action. Places are seen from the root of the model.
/// </summary>
internal sealed class WeaponHolds
{
    // The grip a fist is modelled round leans back this far; an upright grip needs the fist turned forward.
    public const float GripRake = 0.42f;

    // How far ahead an arm reaches along a handguard.
    private const float LongestReach = 0.32f;

    private readonly WeaponMechanism _mechanism;
    private readonly Transform3D _support;
    private readonly Transform3D _magazine;

    public WeaponHolds(Node3D model, Item gun, WeaponMechanism mechanism)
    {
        _mechanism = mechanism;
        (_support, IsCradled) = SupportOn(model, gun);
        Aabb bounds = mechanism.MagazineBounds;
        bool isPistol = gun.Template.Weapon!.Kind == WeaponKind.Pistol;

        // A pistol shows only the foot of its magazine; that of a rifle is taken in the middle.
        float height = isPistol ? bounds.Position.Y + 0.035f : bounds.Position.Y + (bounds.Size.Y * 0.6f);
        float ahead = isPistol ? bounds.Position.Z + 0.02f : bounds.GetCenter().Z - 0.012f;
        _magazine = new Transform3D(new Basis(Vector3.Right, isPistol ? 0f : -GripRake - 0.12f), new Vector3(0f, height, ahead));
    }

    /// <summary>Whether the support hand lies open under the weapon instead of closed round a grip.</summary>
    public bool IsCradled { get; }

    /// <summary>Where the left hand is at a place, with the parts of the weapon where they are now.</summary>
    public Transform3D At(HandPlace place)
    {
        MechanismSpec spec = _mechanism.Spec;
        return place switch
        {
            HandPlace.Magazine => _mechanism.MagazineShift * _magazine,
            HandPlace.Handle => new Transform3D(
                Basis.FromEuler(spec.HandleTurn),
                spec.HandleHold + new Vector3(0f, 0f, -spec.Travel * Math.Max(_mechanism.Drawn, _mechanism.IsKeptOpen ? 0.6f : 0f))),
            HandPlace.Catch => new Transform3D(Basis.FromEuler(new Vector3(-0.3f, 0f, 0f)), spec.CatchHold),
            _ => _support,
        };
    }

    private static (Transform3D Place, bool IsCradled) SupportOn(Node3D model, Item gun)
    {
        if (gun.Template.Weapon!.Kind == WeaponKind.Pistol)
        {
            return (new Transform3D(new Basis(Vector3.Up, -0.18f), new Vector3(0.012f, -0.012f, 0.014f)), false);
        }

        if (BoundsOf(model, gun, "foregrip_vertical") is Aabb upright)
        {
            return (new Transform3D(new Basis(Vector3.Right, -GripRake), new Vector3(0f, upright.End.Y - 0.014f, upright.GetCenter().Z - 0.004f)), false);
        }

        if (BoundsOf(model, gun, "foregrip") is Aabb angled)
        {
            return (new Transform3D(Basis.Identity, new Vector3(0f, angled.Position.Y + 0.012f, angled.GetCenter().Z)), true);
        }

        return BoundsOf(model, gun, "handguard") is Aabb guard
            ? (new Transform3D(Basis.Identity, new Vector3(0f, guard.Position.Y + 0.003f, Math.Min(guard.GetCenter().Z + 0.01f, LongestReach))), true)
            : (new Transform3D(Basis.Identity, new Vector3(0f, 0.02f, 0.24f)), true);
    }

    private static Aabb? BoundsOf(Node3D model, Item gun, string partName)
    {
        Item? part = WeaponAssembly.PartsOf(gun).FirstOrDefault(part => part.Template.Model.StartsWith(partName, StringComparison.Ordinal));
        return part is not null && ModelLibrary.Find(model, part.Template.Model) is MeshInstance3D mesh
            ? ModelLibrary.RelativeTo(model, mesh) * mesh.GetAabb()
            : null;
    }
}
