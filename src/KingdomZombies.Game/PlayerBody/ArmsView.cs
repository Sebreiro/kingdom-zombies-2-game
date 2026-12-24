using System;
using Godot;
using KingdomZombies.Core.Items;
using KingdomZombies.Game.Guns;
using KingdomZombies.Game.Scenery;

namespace KingdomZombies.Game.PlayerBody;

/// <summary>
/// The arms of the player in front of the eyes. The hands are where the weapon is held and worked, and the arms
/// reach from the shoulders to them.
/// </summary>
public sealed partial class ArmsView : Node3D
{
    private const float UpperLength = 0.31f;
    private const float LowerLength = 0.3f;

    // How long a sleeve is in the model.
    private const float SleeveLength = 0.3f;

    // The axe and the bat are long enough for two hands.
    private const int TwoHandedHeight = 3;

    private static readonly Vector3 _rightShoulder = new(0.2f, -0.3f, 0.14f);
    private static readonly Vector3 _leftShoulder = new(-0.2f, -0.3f, 0.1f);

    // The grip of a hand weapon is upright and goes through the middle of the fist.
    private static readonly Transform3D _onHandle = new(new Basis(Vector3.Right, -WeaponHolds.GripRake), new Vector3(0f, 0.046f, 0.004f));
    private static readonly Transform3D _onHandleEnd = new(new Basis(Vector3.Right, -WeaponHolds.GripRake), new Vector3(0f, -0.055f, 0.004f));

    // Set in _Ready.
    private Node3D _model = null!;
    private Node3D _rightFist = null!;
    private Node3D _leftFist = null!;
    private Node3D _leftCradle = null!;
    private Node3D _rightLower = null!;
    private Node3D _rightUpper = null!;
    private Node3D _leftLower = null!;
    private Node3D _leftUpper = null!;

    public override void _Ready()
    {
        _model = ModelLibrary.Create("characters/arms");
        AddChild(_model);
        _rightFist = Part("right_fist");
        _leftFist = Part("left_fist");
        _leftCradle = Part("left_cradle");
        _rightLower = Part("forearm");
        _rightUpper = Part("upper_arm");
        _leftLower = (Node3D)_rightLower.Duplicate();
        _leftUpper = (Node3D)_rightUpper.Duplicate();
        _rightLower.GetParent().AddChild(_leftLower);
        _rightUpper.GetParent().AddChild(_leftUpper);
    }

    /// <summary>Gives the sleeves the colour of the shirt of the survivor the player is.</summary>
    public void Dress(Color shirt)
    {
        ModelLibrary.Tint(_model, "shirt", shirt);
    }

    /// <summary>
    /// Puts the hands on what is held at a place seen from the eyes. The holds are those of a firearm; without them
    /// a hand weapon is held by its handle, and without an item the fists are up.
    /// </summary>
    internal void Reach(Transform3D held, Item? item, WeaponHolds? holds, HandWork work)
    {
        bool isTwoHanded = holds is not null || item is null || item.Template.Height >= TwoHandedHeight;
        _leftLower.Visible = isTwoHanded;
        _leftUpper.Visible = isTwoHanded;
        bool isCradled = false;
        Transform3D right = held * (holds is null ? _onHandle : Transform3D.Identity);
        Transform3D left = held * _onHandleEnd;
        if (holds is not null)
        {
            (HandPlace from, HandPlace to, float way) = work.Hand();
            left = held * holds.At(from).InterpolateWith(holds.At(to), way);
            isCradled = holds.IsCradled && (way < 0.5f ? from : to) == HandPlace.Support;
        }
        else if (item is null)
        {
            left = new Transform3D(right.Basis, new Vector3(-right.Origin.X, right.Origin.Y, right.Origin.Z + 0.03f));
        }

        _leftFist.Visible = isTwoHanded && !isCradled;
        _leftCradle.Visible = isTwoHanded && isCradled;
        Node3D leftHand = isCradled ? _leftCradle : _leftFist;
        _rightFist.Transform = right;
        leftHand.Transform = left;
        Bend(_rightUpper, _rightLower, _rightShoulder, WristOf(_rightFist), new Vector3(0.6f, -1f, 0.1f));
        Bend(_leftUpper, _leftLower, _leftShoulder, WristOf(leftHand), new Vector3(-0.6f, -1f, 0.1f));
    }

    private static Vector3 WristOf(Node3D hand)
    {
        return hand.Transform * hand.GetNode<Node3D>(hand.Name + "_wrist").Position;
    }

    // Lays the two halves of an arm from the shoulder to the wrist, with the elbow out to a side.
    private static void Bend(Node3D upper, Node3D lower, Vector3 shoulder, Vector3 wrist, Vector3 elbowSide)
    {
        Vector3 way = wrist - shoulder;
        float distance = Math.Max(0.05f, way.Length());

        // An arm that is too short leans forward with the body instead of tearing.
        float stretch = Math.Max(1f, distance / ((UpperLength + LowerLength) * 0.985f));
        float first = UpperLength * stretch;
        float second = LowerLength * stretch;
        Vector3 along = way / distance;
        float foot = ((distance * distance) + (first * first) - (second * second)) / (2f * distance);
        float height = MathF.Sqrt(Math.Max(0f, (first * first) - (foot * foot)));
        Vector3 aside = (elbowSide - (along * elbowSide.Dot(along))).Normalized();
        Vector3 elbow = shoulder + (along * foot) + (aside * height);
        Lay(lower, wrist, elbow);
        Lay(upper, elbow, shoulder);
    }

    private static void Lay(Node3D sleeve, Vector3 from, Vector3 to)
    {
        Vector3 way = to - from;
        Vector3 up = Math.Abs(way.Normalized().Y) > 0.98f ? Vector3.Back : Vector3.Up;
        sleeve.Transform = new Transform3D(Basis.LookingAt(way, up) * Basis.FromScale(new Vector3(1f, 1f, way.Length() / SleeveLength)), from);
    }

    private Node3D Part(string name)
    {
        return ModelLibrary.Find(_model, name) ?? throw new InvalidOperationException($"The arms have no part named {name}.");
    }
}
