using System;
using System.Collections.Generic;
using Godot;
using KingdomZombies.Core.Items;
using KingdomZombies.Game.Scenery;

namespace KingdomZombies.Game.Bags;

/// <summary>
/// Makes a small picture of an item from its model and keeps it. The pictures are made one at a time while the
/// screen is open: an item is drawn without one until its turn has come.
/// </summary>
public sealed partial class ItemPictures : Node
{
    private const int PixelsPerCell = 96;
    private const int FramesToWait = 2;
    private const float Margin = 1.12f;

    private readonly Dictionary<string, Texture2D?> _pictures = new(StringComparer.Ordinal);
    private readonly Queue<Item> _waiting = new();
    private Node3D? _model;
    private string _look = "";
    private int _framesLeft;
    private bool _canRender;

    // Set in _Ready.
    private SubViewport _viewport = null!;
    private Camera3D _camera = null!;

    // Set in Setup.
    private Action _changed = null!;

    public override void _Ready()
    {
        // A run without a screen renders nothing, and asking it for a picture is an error line.
        _canRender = DisplayServer.GetName() != "headless";
        _viewport = ItemStage.NewWorld();
        _viewport.RenderTargetUpdateMode = SubViewport.UpdateMode.Disabled;
        AddChild(_viewport);
        _camera = ItemStage.NewCamera();
        _camera.Projection = Camera3D.ProjectionType.Orthogonal;
        _viewport.AddChild(_camera);
    }

    /// <summary>Takes what to call when a new picture is ready, so the screen draws its tiles again.</summary>
    public void Setup(Action changed)
    {
        _changed = changed;
    }

    /// <summary>The picture of an item, or null while there is none yet or when the item has no model.</summary>
    internal Texture2D? Of(Item item)
    {
        if (item.Template.Model.Length == 0 || !_canRender)
        {
            return null;
        }

        string look = ItemStage.LookOf(item);
        if (!_pictures.TryGetValue(look, out Texture2D? picture))
        {
            _pictures[look] = null;
            _waiting.Enqueue(item);
        }

        return picture;
    }

    public override void _Process(double delta)
    {
        if (_model is not null)
        {
            _framesLeft--;
            if (_framesLeft <= 0)
            {
                Keep(_model);
                _model = null;
            }

            return;
        }

        while (_model is null && _waiting.TryDequeue(out Item? item))
        {
            Start(item);
        }
    }

    // Puts the model of an item before the camera and asks for one frame of it.
    private void Start(Item item)
    {
        if (ItemStage.Build(item) is not Node3D model)
        {
            return;
        }

        ItemTemplate template = item.Template;
        _model = model;
        _look = ItemStage.LookOf(item);
        _viewport.AddChild(model);
        _viewport.Size = new Vector2I(template.Width, template.Height) * PixelsPerCell;
        Frame(ModelLibrary.BoundsOf(model), template.Part is not null || template.Weapon is not null, (float)template.Width / template.Height);
        _viewport.RenderTargetUpdateMode = SubViewport.UpdateMode.Once;
        _framesLeft = FramesToWait;
    }

    // A firearm and its parts are seen from the side, the muzzle to the right. Everything else is seen from above its front.
    private void Frame(Aabb bounds, bool isFromTheSide, float aspect)
    {
        Vector3 toCamera = isFromTheSide ? Vector3.Left : new Vector3(-0.45f, 0.5f, 0.75f).Normalized();
        var basis = Basis.LookingAt(-toCamera, Vector3.Up);
        Vector3 center = bounds.GetCenter();
        float halfWidth = 0f;
        float halfHeight = 0f;
        for (int corner = 0; corner < 8; corner++)
        {
            Vector3 offset = bounds.GetEndpoint(corner) - center;
            halfWidth = Mathf.Max(halfWidth, Mathf.Abs(offset.Dot(basis.X)));
            halfHeight = Mathf.Max(halfHeight, Mathf.Abs(offset.Dot(basis.Y)));
        }

        float reach = bounds.Size.Length();
        _camera.Size = Mathf.Max(halfHeight * 2f, halfWidth * 2f / aspect) * Margin;
        _camera.Far = (reach * 2f) + 1f;
        _camera.Transform = new Transform3D(basis, center + (toCamera * (reach + 0.5f)));
    }

    // Copies the frame out of the viewport.
    private void Keep(Node3D model)
    {
        Image? image = _viewport.GetTexture().GetImage();
        if (image is not null && !image.IsEmpty())
        {
            _pictures[_look] = ImageTexture.CreateFromImage(image);
            _changed();
        }

        _viewport.RemoveChild(model);
        model.QueueFree();
    }
}
