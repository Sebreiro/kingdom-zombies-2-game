using System;
using Godot;
using KingdomZombies.Application.Sessions;
using KingdomZombies.Core.Zombies;

namespace KingdomZombies.Game.Zombies;

/// <summary>
/// Shows the zombie of a session. The node stands at the barricade, and the model walks in along the node's -Z
/// axis. The clip comes from what the zombie does. The head turns to a target on top of the clip: Godot works that
/// rotation out every frame, it is not part of any clip.
/// </summary>
public sealed partial class ZombieView : Node3D
{
    private const double ClipBlendSeconds = 0.25;
    private const float HeadTurnRangeDegrees = 160.0f;
    private const float HeadNodRangeDegrees = 60.0f;

    private static readonly StringName _idleClip = "idle";
    private static readonly StringName _walkClip = "walk";
    private static readonly StringName _attackClip = "attack";
    private static readonly StringName _headBone = "Head";

    // Set in _Ready.
    private Node3D _model = null!;
    private AnimationPlayer _clips = null!;
    private LookAtModifier3D _headTurn = null!;

    // Set in Setup.
    private GameSession _session = null!;

    private ZombieActivity? _shownActivity;

    public override void _Ready()
    {
        _model = GetNode<Node3D>("Model");
        _clips = GetNode<AnimationPlayer>("Model/AnimationPlayer");
        _headTurn = new LookAtModifier3D
        {
            Name = "HeadTurn",
            BoneName = _headBone,
            // The model looks along +Z, and so does the rest pose of its head bone.
            ForwardAxis = SkeletonModifier3D.BoneAxis.PlusZ,
            PrimaryRotationAxis = Vector3.Axis.Y,
            UseAngleLimitation = true,
            SymmetryLimitation = true,
            PrimaryLimitAngle = Mathf.DegToRad(HeadTurnRangeDegrees),
            SecondaryLimitAngle = Mathf.DegToRad(HeadNodRangeDegrees),
        };
        GetNode<Skeleton3D>("Model/ZombieRig/Skeleton3D").AddChild(_headTurn);
    }

    /// <summary>Gives the view the session it shows and the node the zombie keeps its eyes on.</summary>
    public void Setup(GameSession session, Node3D lookTarget)
    {
        _session = session;
        _headTurn.TargetNode = _headTurn.GetPathTo(lookTarget);
    }

    public override void _Process(double delta)
    {
        _model.Position = new Vector3(0.0f, 0.0f, -_session.ZombieDistanceToBarricade);

        ZombieActivity activity = _session.ZombieActivity;
        if (activity == _shownActivity)
        {
            return;
        }

        _shownActivity = activity;
        StringName clip = ClipOf(activity);
        _clips.Play(clip, ClipBlendSeconds);

        // The engine test of the zombie waits for these lines.
        GD.Print($"Zombie plays {clip}");
    }

    private static StringName ClipOf(ZombieActivity activity)
    {
        return activity switch
        {
            ZombieActivity.Idle => _idleClip,
            ZombieActivity.Walking => _walkClip,
            ZombieActivity.Attacking => _attackClip,
            _ => throw new ArgumentOutOfRangeException(nameof(activity), activity, "No clip shows this activity."),
        };
    }
}
