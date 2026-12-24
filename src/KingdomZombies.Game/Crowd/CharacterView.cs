using System.Collections.Generic;
using System.Linq;
using Godot;
using KingdomZombies.Game.Scenery;

namespace KingdomZombies.Game.Crowd;

/// <summary>
/// One survivor or zombie on the screen. It glides from where it was last shown to where the host says it is,
/// plays the animation it is told to, and carries what is attached to its bones.
/// </summary>
public sealed partial class CharacterView : Node3D
{
    private const float BlendSeconds = 0.18f;
    private const float CorpseSeconds = 6f;

    private readonly Dictionary<string, BoneAttachment3D> _bones = [];
    private readonly Dictionary<string, Node3D> _attached = [];
    private Vector3 _from;
    private Vector3 _to;
    private float _fromFacing;
    private float _toFacing;
    private float _sinceMove;
    private float _moveSeconds = 0.1f;
    private bool _isPlaced;

    // Set in Setup.
    private Node3D _model = null!;
    private AnimationPlayer _animations = null!;
    private Skeleton3D _skeleton = null!;

    /// <summary>The speed over the ground between the last two places it was shown at, in metres a second.</summary>
    public float Speed { get; private set; }

    public bool IsDead { get; private set; }

    public void Setup(string model, float scale)
    {
        _model = ModelLibrary.Create(model);
        _model.Scale = Vector3.One * scale;
        AddChild(_model);
        _animations = _model.FindChildren("*", "AnimationPlayer", recursive: true, owned: false).OfType<AnimationPlayer>().First();
        _skeleton = _model.FindChildren("*", "Skeleton3D", recursive: true, owned: false).OfType<Skeleton3D>().First();
        Animate("idle", 1f);
    }

    /// <summary>Sets where the character is now. It glides there over the time since it was last told.</summary>
    public void MoveTo(Vector3 place, float facing)
    {
        if (!_isPlaced)
        {
            _isPlaced = true;
            Position = place;
            Rotation = new Vector3(0f, facing, 0f);
            _to = place;
        }

        float elapsed = Mathf.Clamp(_sinceMove, 0.05f, 0.5f);
        Speed = new Vector2(place.X - _to.X, place.Z - _to.Z).Length() / elapsed;
        _from = Position;
        _fromFacing = Rotation.Y;
        _to = place;
        _toFacing = facing;
        _moveSeconds = elapsed;
        _sinceMove = 0f;
    }

    /// <summary>Plays an animation by the first part of its name, at a share of its normal speed.</summary>
    public void Animate(string name, float speed)
    {
        if (IsDead)
        {
            return;
        }

        string? animation = _animations.GetAnimationList().FirstOrDefault(known => known.StartsWith(name, System.StringComparison.Ordinal));
        if (animation is null)
        {
            return;
        }

        if (_animations.CurrentAnimation != animation || !_animations.IsPlaying())
        {
            _animations.Play(animation, BlendSeconds);
        }

        _animations.SpeedScale = speed;
    }

    /// <summary>Leans or lays the body down: 0 stands, 1 crouches, 2 lies.</summary>
    public void SetPosture(int posture)
    {
        _model.Position = new Vector3(0f, posture == 1 ? -0.45f : 0f, 0f);
        _model.Rotation = new Vector3(posture == 2 ? Mathf.DegToRad(82f) : 0f, 0f, 0f);
    }

    /// <summary>Puts a model on a bone under a name, in place of what was there under that name. Null takes it off.</summary>
    public void Attach(string key, string bone, Node3D? model, Vector3 offset)
    {
        if (_attached.Remove(key, out Node3D? old))
        {
            old.QueueFree();
        }

        if (model is null)
        {
            return;
        }

        if (!_bones.TryGetValue(bone, out BoneAttachment3D? attachment))
        {
            attachment = new BoneAttachment3D { BoneName = bone };
            _skeleton.AddChild(attachment);
            _bones[bone] = attachment;
        }

        model.Position = offset;
        attachment.AddChild(model);
        _attached[key] = model;
    }

    /// <summary>Gives the surfaces with a named material a colour of their own.</summary>
    public void Tint(string material, Color color)
    {
        foreach (MeshInstance3D mesh in ModelLibrary.Meshes(_model))
        {
            for (int surface = 0; surface < (mesh.Mesh?.GetSurfaceCount() ?? 0); surface++)
            {
                if (mesh.Mesh!.SurfaceGetMaterial(surface) is StandardMaterial3D original && original.ResourceName == material)
                {
                    var tinted = (StandardMaterial3D)original.Duplicate();
                    tinted.AlbedoColor = color;
                    mesh.SetSurfaceOverrideMaterial(surface, tinted);
                }
            }
        }
    }

    /// <summary>Plays the death and takes the body away a little later.</summary>
    public void Die()
    {
        Animate("die", 1f);
        IsDead = true;
        foreach (TargetBody body in GetChildren().OfType<TargetBody>())
        {
            body.QueueFree();
        }

        GetTree().CreateTimer(CorpseSeconds).Timeout += QueueFree;
    }

    public override void _Process(double delta)
    {
        _sinceMove += (float)delta;
        if (IsDead)
        {
            return;
        }

        float share = Mathf.Clamp(_sinceMove / _moveSeconds, 0f, 1f);
        Position = _from.Lerp(_to, share);
        Rotation = new Vector3(0f, Mathf.LerpAngle(_fromFacing, _toFacing, share), 0f);
    }
}
