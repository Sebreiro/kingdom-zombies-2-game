using System.Collections.Generic;
using System.Linq;
using Godot;
using KingdomZombies.Core.Items;
using KingdomZombies.Core.Items.Catalog;
using KingdomZombies.Core.Weapons;
using KingdomZombies.Game.Scenery;

namespace KingdomZombies.Game.Guns;

/// <summary>
/// Builds the model of an item held in the hands. A firearm family is one file with a node per part: the parts that
/// are fitted are shown, the others hidden, and a muzzle device is moved to the muzzle of the barrel that is fitted.
/// </summary>
internal static class WeaponModel
{
    private const string BoltName = "bolt";
    private static HashSet<string>? _partNames;

    public static Node3D Build(Item item)
    {
        if (item.Template.Weapon is not WeaponSpec weapon)
        {
            return ModelLibrary.Create(item.Template.Model);
        }

        Node3D model = ModelLibrary.Create(weapon.Family);
        Item[] parts = [item, .. WeaponAssembly.PartsOf(item)];
        HashSet<string> fitted = [.. parts.Select(part => part.Template.Model)];
        _partNames ??= [.. GameItems.Catalog.All.Where(template => template.Part is not null).Select(template => template.Model)];
        foreach (MeshInstance3D mesh in ModelLibrary.Meshes(model))
        {
            string name = mesh.Name;
            mesh.Visible = name == BoltName ? HasBoltHouse(item) : fitted.Contains(name) || !_partNames.Contains(name);
        }

        foreach (Item holder in parts)
        {
            if (holder.PartIn(SlotIds.Muzzle) is Item device
                && ModelLibrary.Find(model, device.Template.Model) is Node3D deviceNode
                && MuzzleOf(model, holder) is Node3D muzzle
                && deviceNode.GetParent() is Node3D family)
            {
                deviceNode.Position = ModelLibrary.RelativeTo(family, muzzle).Origin;
            }
        }

        return model;
    }

    /// <summary>The far end of the barrel or of the device on it, seen from the root of the model.</summary>
    public static Vector3 MuzzleEnd(Node3D model)
    {
        Aabb bounds = ModelLibrary.BoundsOf(model);
        Node3D? muzzle = model.FindChildren("*_muzzle", recursive: true, owned: false)
            .OfType<Node3D>()
            .FirstOrDefault(node => node.GetParent() is MeshInstance3D { Visible: true });
        float height = muzzle is null ? bounds.GetCenter().Y : ModelLibrary.RelativeTo(model, muzzle).Origin.Y;
        return new Vector3(0f, height, bounds.End.Z);
    }

    /// <summary>The height of the line of sight above the grip: the window of an optic, or the top of the iron sights.</summary>
    public static float SightHeight(Node3D model, Item item)
    {
        Item? optic = WeaponAssembly.PartsOf(item).LastOrDefault(part => part.Template.Part is { IsSight: true });
        if (optic is not null && ModelLibrary.Find(model, optic.Template.Model) is MeshInstance3D glass)
        {
            Aabb window = ModelLibrary.RelativeTo(model, glass) * glass.GetAabb();
            return window.Position.Y + (window.Size.Y * 0.62f);
        }

        return ModelLibrary.BoundsOf(model).End.Y - 0.004f;
    }

    // The bolt of an AR runs in the upper receiver, and without one there is nothing to see it in.
    private static bool HasBoltHouse(Item weapon)
    {
        return weapon.Template.Slots.All(slot => slot.Id != SlotIds.Upper) || weapon.PartIn(SlotIds.Upper) is not null;
    }

    private static Node3D? MuzzleOf(Node3D model, Item holder)
    {
        return ModelLibrary.Find(model, holder.Template.Model + "_muzzle") ?? ModelLibrary.Find(model, "barrel_muzzle");
    }
}
