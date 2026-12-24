using Godot;
using KingdomZombies.Core.Items;
using KingdomZombies.Game.Scenery;

namespace KingdomZombies.Game.Bags;

/// <summary>Shows the model of a weapon as it is built now, slowly turning, in a small world of its own.</summary>
public sealed partial class WeaponPreview : SubViewportContainer
{
    private const float TurnsPerSecond = 0.07f;
    private const float FieldOfView = 26f;
    private const float Margin = 1.12f;

    private Node3D? _model;
    private float _halfWidth = 0.5f;
    private float _halfHeight = 0.2f;

    // Set in _Ready.
    private SubViewport _viewport = null!;
    private Camera3D _camera = null!;
    private Node3D _turntable = null!;

    public override void _Ready()
    {
        Stretch = true;
        MouseFilter = MouseFilterEnum.Ignore;
        _viewport = ItemStage.NewWorld();
        AddChild(_viewport);
        _camera = ItemStage.NewCamera();
        _camera.Fov = FieldOfView;
        _viewport.AddChild(_camera);
        _turntable = new Node3D();
        _viewport.AddChild(_turntable);
    }

    /// <summary>Builds the model of the item anew. The turn it had reached is kept.</summary>
    internal void Show(Item item)
    {
        if (_model is null)
        {
            // The first look is from the side, the muzzle to the right.
            _turntable.Rotation = new Vector3(0f, Mathf.Pi * 0.6f, 0f);
        }
        else
        {
            _turntable.RemoveChild(_model);
            _model.QueueFree();
        }

        _model = ItemStage.Build(item);
        if (_model is null)
        {
            return;
        }

        Aabb bounds = ModelLibrary.BoundsOf(_model);
        _model.Position = -bounds.GetCenter();
        _turntable.AddChild(_model);

        // The model turns about the upright axis, so its longest side must fit at every angle.
        _halfWidth = new Vector2(bounds.Size.X, bounds.Size.Z).Length() / 2f;
        _halfHeight = bounds.Size.Y / 2f;
    }

    public override void _Process(double delta)
    {
        if (_model is null || !IsVisibleInTree())
        {
            return;
        }

        _turntable.RotateY((float)delta * TurnsPerSecond * Mathf.Tau);
        float tan = Mathf.Tan(Mathf.DegToRad(FieldOfView / 2f));
        float aspect = Size.X / Mathf.Max(Size.Y, 1f);
        float distance = (Mathf.Max(_halfHeight / tan, _halfWidth / (tan * aspect)) * Margin) + _halfWidth;
        Vector3 place = new Vector3(0f, 0.22f, 1f).Normalized() * distance;
        _camera.Transform = new Transform3D(Basis.LookingAt(-place, Vector3.Up), place);
    }
}
