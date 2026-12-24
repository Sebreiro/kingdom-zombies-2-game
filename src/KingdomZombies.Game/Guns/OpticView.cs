using System;
using System.Linq;
using Godot;
using KingdomZombies.Core.Items;
using KingdomZombies.Core.Weapons;
using KingdomZombies.Game.PlayerBody;
using KingdomZombies.Game.Scenery;

namespace KingdomZombies.Game.Guns;

/// <summary>
/// What the player sees through the optic of the firearm in their hands. A sight without magnification has clear glass
/// and a red dot. A scope gives way to its eyepiece with a cross in it while the eye is behind it. The mark stands far
/// ahead of the weapon, so it moves with the barrel when the weapon kicks.
/// </summary>
internal sealed class OpticView
{
    private const string RearLens = "wpn_lens";
    private const string FrontLens = "wpn_lens_red";
    private const float MarkDistance = 8f;
    private const float EyeAtScope = 0.93f;
    private const float EyeAtWindow = 0.6f;

    // The share of the height of the screen that the glass of a scope fills.
    private const float FilledView = 0.85f;

    private static readonly StandardMaterial3D _glass = Flat(new Color(0.65f, 0.78f, 0.9f, 0.06f), priority: 0);
    private static readonly StandardMaterial3D _shade = Flat(new Color(0f, 0f, 0f, 0.72f), priority: 1);
    private static readonly StandardMaterial3D _rim = Flat(new Color(0.02f, 0.02f, 0.025f), priority: 0);
    private static readonly StandardMaterial3D _red = Flat(new Color(1f, 0.12f, 0.08f, 0.95f), priority: 3, isOnTop: true);
    private static readonly StandardMaterial3D _black = Flat(new Color(0f, 0f, 0f, 0.95f), priority: 3, isOnTop: true);

    private readonly MeshInstance3D _optic;
    private readonly MeshInstance3D _mark;
    private readonly MeshInstance3D? _eyepiece;

    private OpticView(Node3D model, MeshInstance3D optic, Aabb lens, float zoom)
    {
        _optic = optic;
        Vector3 center = lens.GetCenter();
        Height = center.Y;
        if (zoom > 1f)
        {
            float radius = lens.Size.X / 2f;
            float spread = FilledView * MathF.Tan(Mathf.DegToRad(PlayerRig.BaseFov / zoom / 2f));
            _eyepiece = Hung(model, new Vector3(center.X, center.Y, lens.Position.Z), Eyepiece(radius));
            _mark = Hung(model, center + new Vector3(0f, 0f, MarkDistance), Cross(spread * MarkDistance));
            EyeDistance = (radius / spread) - lens.Position.Z;
        }
        else
        {
            Clear(optic);
            _mark = Hung(model, center + new Vector3(0f, 0f, MarkDistance), Dot());
        }

        Show(0f);
    }

    /// <summary>The height of the middle of the glass above the root of the model.</summary>
    public float Height { get; }

    /// <summary>How far behind the root of the model the eye has to be to look through a scope, or null for a sight that does not ask.</summary>
    public float? EyeDistance { get; }

    /// <summary>The view through the strongest optic on a firearm, or null when it has only iron sights.</summary>
    public static OpticView? Of(Node3D model, Item gun)
    {
        foreach (Item part in WeaponAssembly.PartsOf(gun).Where(part => part.Template.Part is { IsSight: true }).OrderByDescending(part => part.Template.Part!.Zoom))
        {
            if (ModelLibrary.Find(model, part.Template.Model) is MeshInstance3D optic && LensOf(model, optic) is Aabb lens)
            {
                return new OpticView(model, optic, lens, part.Template.Part!.Zoom);
            }
        }

        return null;
    }

    /// <summary>Shows the optic as it looks with the eye this near to it, from 0 at the hip to 1 behind the glass.</summary>
    public void Show(float eye)
    {
        _mark.Visible = eye > (_eyepiece is null ? EyeAtWindow : EyeAtScope);
        if (_eyepiece is not null)
        {
            _eyepiece.Visible = _mark.Visible;
            _optic.Visible = !_mark.Visible;
        }
    }

    // The bounds of the lens on the side of the eye, seen from the root of the model.
    private static Aabb? LensOf(Node3D model, MeshInstance3D optic)
    {
        for (int surface = 0; surface < optic.Mesh.GetSurfaceCount(); surface++)
        {
            if (optic.Mesh.SurfaceGetMaterial(surface)?.ResourceName == RearLens)
            {
                Vector3[] corners = optic.Mesh.SurfaceGetArrays(surface)[(int)Mesh.ArrayType.Vertex].AsVector3Array();
                Aabb bounds = corners.Aggregate(new Aabb(corners[0], Vector3.Zero), (box, corner) => box.Expand(corner));
                return ModelLibrary.RelativeTo(model, optic) * bounds;
            }
        }

        return null;
    }

    private static void Clear(MeshInstance3D optic)
    {
        for (int surface = 0; surface < optic.Mesh.GetSurfaceCount(); surface++)
        {
            if (optic.Mesh.SurfaceGetMaterial(surface)?.ResourceName is RearLens or FrontLens)
            {
                optic.SetSurfaceOverrideMaterial(surface, _glass);
            }
        }
    }

    private static MeshInstance3D Hung(Node3D model, Vector3 place, Mesh mesh)
    {
        MeshInstance3D shown = new() { Mesh = mesh, Position = place, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off };
        model.AddChild(shown);
        return shown;
    }

    // The black rim about the glass, and the dark around it that an eye behind a scope sees.
    private static ArrayMesh Eyepiece(float radius)
    {
        ArrayMesh mesh = new();
        Ring(mesh, _rim, radius, radius * 1.2f);
        Ring(mesh, _shade, radius * 1.2f, radius * 60f);
        return mesh;
    }

    private static ArrayMesh Dot()
    {
        ArrayMesh mesh = new();
        Ring(mesh, _red, 0f, 0.0028f * MarkDistance);
        return mesh;
    }

    // Four lines out to the edge of the glass that leave the middle free, and a dot in it.
    private static ArrayMesh Cross(float radius)
    {
        ArrayMesh mesh = new();
        Ring(mesh, _black, 0f, 0.005f * radius);
        SurfaceTool lines = new();
        lines.Begin(Mesh.PrimitiveType.Triangles);
        foreach (Vector2 way in new[] { Vector2.Up, Vector2.Down, Vector2.Left, Vector2.Right })
        {
            Vector2 side = new Vector2(-way.Y, way.X) * 0.0028f * radius;
            Vector2 near = way * 0.045f * radius;
            Vector2 far = way * 0.95f * radius;
            Quad(lines, near - side, near + side, far + side, far - side);
        }

        lines.SetMaterial(_black);
        return lines.Commit(mesh);
    }

    private static void Ring(ArrayMesh mesh, Material material, float inner, float outer)
    {
        const int Sides = 40;
        SurfaceTool ring = new();
        ring.Begin(Mesh.PrimitiveType.Triangles);
        for (int side = 0; side < Sides; side++)
        {
            var from = Vector2.FromAngle(side * MathF.Tau / Sides);
            var to = Vector2.FromAngle((side + 1) * MathF.Tau / Sides);
            Quad(ring, from * inner, to * inner, to * outer, from * outer);
        }

        ring.SetMaterial(material);
        ring.Commit(mesh);
    }

    private static void Quad(SurfaceTool tool, Vector2 a, Vector2 b, Vector2 c, Vector2 d)
    {
        foreach (Vector2 corner in new[] { a, b, c, a, c, d })
        {
            tool.AddVertex(new Vector3(corner.X, corner.Y, 0f));
        }
    }

    private static StandardMaterial3D Flat(Color color, int priority, bool isOnTop = false)
    {
        return new StandardMaterial3D
        {
            AlbedoColor = color,
            ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
            Transparency = color.A < 1f ? BaseMaterial3D.TransparencyEnum.Alpha : BaseMaterial3D.TransparencyEnum.Disabled,
            CullMode = BaseMaterial3D.CullModeEnum.Disabled,
            DisableFog = true,
            NoDepthTest = isOnTop,
            RenderPriority = priority,
        };
    }
}
