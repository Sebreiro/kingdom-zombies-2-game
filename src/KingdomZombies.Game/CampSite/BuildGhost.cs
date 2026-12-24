using Godot;
using KingdomZombies.Application.Commands;
using KingdomZombies.Core.Camp;
using KingdomZombies.Core.Geometry;
using KingdomZombies.Game.Lan;
using KingdomZombies.Game.PlayerBody;
using KingdomZombies.Game.Scenery;

namespace KingdomZombies.Game.CampSite;

/// <summary>
/// The see-through building the player moves over the ground to choose where it goes. Green where it can stand,
/// red where it cannot, as far as this player knows.
/// </summary>
public sealed partial class BuildGhost : Node3D
{
    private const float Reach = 16f;
    private static readonly StandardMaterial3D _good = Tint(new Color(0.3f, 0.9f, 0.4f, 0.45f));
    private static readonly StandardMaterial3D _bad = Tint(new Color(0.95f, 0.25f, 0.2f, 0.45f));

    private Node3D? _model;
    private BuildingKind _kind;
    private int _turns;

    // Set in Setup.
    private GameLink _link = null!;
    private PlayerRig _rig = null!;

    /// <summary>Whether the player is placing a building now.</summary>
    public bool IsActive => _model is not null;

    /// <summary>Why the building cannot go where the ghost stands, or None.</summary>
    public PlacementProblem Problem { get; private set; }

    public void Setup(GameLink link, PlayerRig rig)
    {
        _link = link;
        _rig = rig;
    }

    public void Begin(BuildingKind kind)
    {
        Stop();
        _kind = kind;
        string name = kind == BuildingKind.Wall ? "buildings/wall_1_post" : $"buildings/{BuildingCatalog.Of(kind).Model}_1";
        _model = ModelLibrary.Create(name);
        AddChild(_model);
    }

    public void Stop()
    {
        _model?.QueueFree();
        _model = null;
    }

    public override void _Process(double delta)
    {
        if (_model is null)
        {
            return;
        }

        if (Input.IsActionJustPressed("aim") || !_rig.HasBody)
        {
            Stop();
            return;
        }

        if (Input.IsActionJustPressed("reload"))
        {
            _turns = (_turns + 1) % 4;
        }

        BuildingDefinition definition = BuildingCatalog.Of(_kind);
        var pointed = GridCell.At(MapSpace.ToMap(PointedGround()));
        bool isTurned = _turns % 2 == 1;
        int width = isTurned ? definition.Depth : definition.Width;
        int depth = isTurned ? definition.Width : definition.Depth;
        GridCell origin = new(pointed.X - ((width - 1) / 2), pointed.Z - ((depth - 1) / 2));
        Building plan = new(0, definition, origin, _turns);
        _model.Position = MapSpace.ToScene(plan.Center, 0.03f);
        _model.Rotation = new Vector3(0f, _kind == BuildingKind.Wall ? 0f : _turns * Mathf.Pi / 2f, 0f);
        Problem = _link.Client.CheckPlace(_kind, origin, _turns);
        foreach (MeshInstance3D mesh in ModelLibrary.Meshes(_model))
        {
            mesh.MaterialOverride = Problem == PlacementProblem.None ? _good : _bad;
        }

        if (Input.IsActionJustPressed("fire") && !_rig.IsHeld && Problem == PlacementProblem.None)
        {
            _link.Send(new PlaceCommand(_kind, origin.X, origin.Z, _turns));
        }
    }

    private static StandardMaterial3D Tint(Color color)
    {
        return new StandardMaterial3D
        {
            AlbedoColor = color,
            ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
            Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
        };
    }

    // Where the player's eyes meet the ground, no further away than the reach.
    private Vector3 PointedGround()
    {
        Camera3D camera = _rig.Camera;
        Vector3 from = camera.GlobalPosition;
        Vector3 way = -camera.GlobalBasis.Z;
        float distance = way.Y < -0.05f ? Mathf.Min(Reach, -from.Y / way.Y) : Reach;
        Vector3 flat = new Vector3(way.X, 0f, way.Z).Normalized();
        Vector3 point = from + (way * distance);
        return way.Y < -0.05f ? point : from + (flat * Reach);
    }
}
