using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using KingdomZombies.Core.Items;
using KingdomZombies.Core.Weapons;
using KingdomZombies.Game.Guns;
using KingdomZombies.Game.Scenery;

namespace KingdomZombies.Game.Bags;

/// <summary>Builds the model of an item for the screens, and the small empty world it is shown in.</summary>
internal static class ItemStage
{
    /// <summary>
    /// Builds the model of an item, or returns null for an item that has none. A weapon part is a node of its
    /// family's file: the part and what is fitted to it are shown, the rest of the family is hidden.
    /// </summary>
    public static Node3D? Build(Item item)
    {
        ItemTemplate template = item.Template;
        if (template.Model.Length == 0)
        {
            return null;
        }

        if (template.Weapon is not null)
        {
            return WeaponModel.Build(item);
        }

        if (template.Part is { Family.Length: > 0 } part)
        {
            return BuildPart(item, part.Family);
        }

        return ResourceLoader.Exists($"res://Models/{template.Model}.glb") ? ModelLibrary.Create(template.Model) : null;
    }

    /// <summary>A name that two items share when they look the same: the kind of the item and of every part on it.</summary>
    public static string LookOf(Item item)
    {
        if (item.Parts.Count == 0)
        {
            return item.Template.Id;
        }

        IEnumerable<string> parts = WeaponAssembly.PartsOf(item).Select(part => part.Template.Id).Order(StringComparer.Ordinal);
        return string.Join('+', parts.Prepend(item.Template.Id));
    }

    /// <summary>Makes a viewport with a world of its own that holds nothing but even light, on a clear background.</summary>
    public static SubViewport NewWorld()
    {
        SubViewport viewport = new() { OwnWorld3D = true, TransparentBg = true, Msaa3D = Viewport.Msaa.Msaa4X };
        Godot.Environment light = new()
        {
            AmbientLightSource = Godot.Environment.AmbientSource.Color,
            AmbientLightColor = Colors.White,
            AmbientLightEnergy = 0.75f,
        };
        viewport.AddChild(new WorldEnvironment { Environment = light });
        return viewport;
    }

    /// <summary>Makes a camera with a lamp that shines from over its left shoulder.</summary>
    public static Camera3D NewCamera()
    {
        Camera3D camera = new();
        camera.AddChild(new DirectionalLight3D { RotationDegrees = new Vector3(-32f, 28f, 0f), LightEnergy = 1.3f });
        return camera;
    }

    private static Node3D? BuildPart(Item item, string family)
    {
        Node3D model = ModelLibrary.Create(family);
        HashSet<string> shown = [item.Template.Model, .. WeaponAssembly.PartsOf(item).Select(part => part.Template.Model)];
        bool hasAny = false;
        foreach (MeshInstance3D mesh in ModelLibrary.Meshes(model))
        {
            string name = mesh.Name;
            mesh.Visible = shown.Contains(name);
            hasAny |= mesh.Visible;
        }

        if (hasAny)
        {
            return model;
        }

        model.Free();
        return null;
    }
}
