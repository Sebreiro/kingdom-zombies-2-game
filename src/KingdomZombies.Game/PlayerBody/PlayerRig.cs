using System.Linq;
using Godot;
using KingdomZombies.Application.Commands;
using KingdomZombies.Application.Messages;
using KingdomZombies.Application.Mirror;
using KingdomZombies.Core.Inventory;
using KingdomZombies.Core.Simulation;
using KingdomZombies.Core.Survivors;
using KingdomZombies.Core.Terrain;
using KingdomZombies.Game.CampSite;
using KingdomZombies.Game.Lan;
using KingdomZombies.Game.Scenery;

namespace KingdomZombies.Game.PlayerBody;

/// <summary>
/// The player's own body: it walks, runs, crouches, lies down and leans as the player asks, and tells the host
/// where it is. The host decides everything else about the survivor the player is.
/// </summary>
public sealed partial class PlayerRig : CharacterBody3D
{
    public const float MostStamina = 100f;

    /// <summary>The height of the view in degrees, without magnification.</summary>
    public const float BaseFov = 74f;

    private const float LookSpeed = 0.0022f;
    private const float SteepestLook = 1.45f;
    private const float Gravity = 14f;
    private const float JumpSpeed = 4.4f;
    private const float JumpCost = 12f;
    private const float SprintCost = 11f;
    private const float StaminaGain = 9f;
    private const float LeanReach = 0.34f;
    private const float WatchDistance = 30f;
    private const float WatchHeight = 15f;
    private const float WatchTurn = 0.07f;

    private static readonly float[] _eyeHeights = [1.62f, 1.05f, 0.36f];
    private static readonly float[] _bodyHeights = [1.8f, 1.2f, 0.6f];
    private static readonly float[] _speeds = [3.3f, 1.7f, 0.8f];

    private float _yaw;
    private float _pitch;
    private float _lean;
    private float _poseWait;
    private float _watch;
    private float _kickRoll;
    private float _ownUp;
    private float _ownRight;
    private int _bodyId;

    // Set in _Ready.
    private Node3D _head = null!;
    private Camera3D _camera = null!;
    private CapsuleShape3D _capsule = null!;
    private CollisionShape3D _shape = null!;

    // Set in Setup.
    private GameLink _link = null!;
    private CampView _camp = null!;

    public Camera3D Camera => _camera;

    public Stance Stance { get; private set; }

    public float Stamina { get; private set; } = MostStamina;

    public bool IsSprinting { get; private set; }

    /// <summary>Set while a screen is open: the body then stands still and does not turn.</summary>
    public bool IsHeld { get; set; }

    /// <summary>Set while the player places a building: the hands then leave the fire key alone.</summary>
    public bool IsBuilding { get; set; }

    /// <summary>Set by the hands: aiming slows the walk and narrows the view.</summary>
    public bool IsAiming { get; set; }

    /// <summary>Set by the hands while a swing is in the air.</summary>
    public bool IsSwinging { get; set; }

    /// <summary>How much the sight magnifies while aiming.</summary>
    public float Zoom { get; set; } = 1f;

    /// <summary>The speed over the ground, in metres a second.</summary>
    public float GroundSpeed => new Vector2(Velocity.X, Velocity.Z).Length();

    /// <summary>How steady the arms hold a weapon: 1 standing with sound arms, more in a lower stance, less when hurt.</summary>
    public float Steadiness => _link.Client.Self.Health.ArmFactor * (Stance switch { Stance.Prone => 1.8f, Stance.Crouching => 1.35f, _ => 1f });

    /// <summary>Whether the player is a survivor now, or waits for one.</summary>
    public bool HasBody => _bodyId != 0;

    public bool IsCarrying => _link.Client.Logs.Values.Any(log => log.CarrierId == _bodyId);

    /// <summary>Where the body stands, feet on the ground and facing +Z as the models do.</summary>
    public Transform3D ModelPlace => new(Basis.FromEuler(new Vector3(0f, _yaw + Mathf.Pi, 0f)), GlobalPosition);

    public override void _Ready()
    {
        CollisionLayer = Layers.Player;
        CollisionMask = Layers.Solid;
        FloorMaxAngle = Mathf.DegToRad(50f);
        _capsule = new CapsuleShape3D { Radius = 0.3f, Height = _bodyHeights[0] };
        _shape = new CollisionShape3D { Shape = _capsule, Position = new Vector3(0f, _bodyHeights[0] / 2f, 0f) };
        AddChild(_shape);
        _head = new Node3D { Position = new Vector3(0f, _eyeHeights[0], 0f) };
        AddChild(_head);
        _camera = new Camera3D { Fov = BaseFov, Near = 0.03f, Far = 600f, Current = true };
        _head.AddChild(_camera);
    }

    /// <summary>Gives the body the link and the camp, which knows where the platform of a tower is.</summary>
    public void Setup(GameLink link, CampView camp)
    {
        _link = link;
        _camp = camp;
    }

    /// <summary>Puts the body at a place on the map, looking a given way.</summary>
    public void Warp(float x, float z, float turn, float tilt)
    {
        GlobalPosition = MapSpace.ToScene(x, z, 0.05f);
        Velocity = Vector3.Zero;
        _yaw = turn;
        _pitch = tilt;
    }

    /// <summary>Turns the view up and to the right, as recoil does, and leans the head by an angle until the next call.</summary>
    public void Turn(float up, float right, float roll)
    {
        _pitch = Mathf.Clamp(_pitch + up, -SteepestLook, SteepestLook);
        _yaw -= right;
        _kickRoll = roll;
    }

    /// <summary>Returns how far the player turned the view up and to the right by themself since the last call.</summary>
    public (float Up, float Right) TakeOwnTurn()
    {
        (float up, float right) = (_ownUp, _ownRight);
        _ownUp = 0f;
        _ownRight = 0f;
        return (up, right);
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event is InputEventMouseMotion motion && !IsHeld && Input.MouseMode == Input.MouseModeEnum.Captured)
        {
            float speed = LookSpeed / (IsAiming ? Zoom : 1f);
            float pitch = Mathf.Clamp(_pitch - (motion.Relative.Y * speed), -SteepestLook, SteepestLook);
            _ownUp += pitch - _pitch;
            _ownRight += motion.Relative.X * speed;
            _yaw -= motion.Relative.X * speed;
            _pitch = pitch;
        }
    }

    public override void _Process(double delta)
    {
        // The body walks in steps of the physics, and the view turns with every frame.
        if (HasBody)
        {
            Look();
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        float seconds = (float)delta;
        TakeBody();
        if (!HasBody)
        {
            Watch(seconds);
            return;
        }

        if (!IsHeld)
        {
            ReadStance();
        }

        Walk(seconds);
        Pose(seconds);
        _poseWait -= seconds;
        if (_poseWait <= 0f)
        {
            _poseWait = GameSimulation.TickSeconds;
            _link.Send(new PoseCommand(_bodyId, GlobalPosition.X, GlobalPosition.Z, _yaw + Mathf.Pi, _pitch, Act(), IsOnPlatform()), isReliable: false);
        }
    }

    // Moves the body to the survivor the host gave the player, when that is a new one.
    private void TakeBody()
    {
        ClientWorld client = _link.Client;
        if (client.Self.SurvivorId == _bodyId || (client.Self.SurvivorId != 0 && client.Me is null))
        {
            return;
        }

        _bodyId = client.Self.SurvivorId;
        if (client.Me is SurvivorState me)
        {
            GlobalPosition = MapSpace.ToScene(me.X, me.Z, 0.05f);
            _yaw = me.Facing - Mathf.Pi;
            _pitch = 0f;
            _lean = 0f;
            Velocity = Vector3.Zero;
            Stance = Stance.Standing;
            Stamina = MostStamina;
        }
    }

    // Without a survivor to be, the view circles slowly above the camp.
    private void Watch(float seconds)
    {
        _watch += seconds * WatchTurn;
        Vector3 middle = MapSpace.ToScene(GameWorld.MainOrigin.Center);
        GlobalPosition = middle + new Vector3(Mathf.Sin(_watch) * WatchDistance, WatchHeight, Mathf.Cos(_watch) * WatchDistance);
        Velocity = Vector3.Zero;
        _yaw = _watch;
        _pitch = -Mathf.Atan2(WatchHeight, WatchDistance);
        Rotation = new Vector3(0f, _yaw, 0f);

        // What the body did last is over: no lean, no sight held to the eye.
        _lean = 0f;
        _head.Position = new Vector3(0f, _eyeHeights[0], 0f);
        _head.Rotation = new Vector3(_pitch, 0f, 0f);
        _camera.Fov = BaseFov;
    }

    private void ReadStance()
    {
        if (Input.IsActionJustPressed("crouch"))
        {
            Stance = Stance == Stance.Crouching ? Stance.Standing : Stance.Crouching;
        }

        if (Input.IsActionJustPressed("prone"))
        {
            Stance = Stance == Stance.Prone ? Stance.Standing : Stance.Prone;
        }
    }

    private void Walk(float seconds)
    {
        Vector2 input = IsHeld ? Vector2.Zero : Input.GetVector("move_left", "move_right", "move_forward", "move_back");
        bool isCarrying = IsCarrying;
        IsSprinting = !IsHeld && Input.IsActionPressed("sprint") && input.Y < -0.1f && Stance == Stance.Standing
            && Stamina > 1f && !IsAiming && !isCarrying;
        HealthData health = _link.Client.Self.Health;
        float weight = _link.Client.Gear.TotalWeight;
        float speed = _speeds[(int)Stance] * health.LegFactor * Burden.SpeedFactor(weight)
            * (IsSprinting ? 1.7f : 1f) * (IsAiming ? 0.6f : 1f) * (isCarrying ? 0.68f : 1f);
        Vector3 wish = new Basis(Vector3.Up, _yaw) * new Vector3(input.X, 0f, input.Y) * speed;
        Vector3 velocity = Velocity;
        velocity.X = Mathf.MoveToward(velocity.X, wish.X, seconds * 30f);
        velocity.Z = Mathf.MoveToward(velocity.Z, wish.Z, seconds * 30f);
        velocity.Y -= Gravity * seconds;
        if (IsOnFloor() && !IsHeld && Input.IsActionJustPressed("jump") && Stance == Stance.Standing && Stamina > JumpCost)
        {
            velocity.Y = JumpSpeed;
            Stamina -= JumpCost * Burden.StaminaFactor(weight);
        }

        Velocity = velocity;
        MoveAndSlide();
        Stamina = Mathf.Clamp(Stamina + ((IsSprinting ? -SprintCost * Burden.StaminaFactor(weight) : StaminaGain) * seconds), 0f, MostStamina);
        float edge = WorldMap.Metres - 1f;
        GlobalPosition = new Vector3(Mathf.Clamp(GlobalPosition.X, 1f, edge), Mathf.Max(GlobalPosition.Y, 0f), Mathf.Clamp(GlobalPosition.Z, 1f, edge));
    }

    // Brings the body, the eyes and the view to what the stance, the lean and the aim ask for.
    private void Pose(float seconds)
    {
        float lean = IsHeld ? 0f : Input.GetAxis("lean_left", "lean_right");
        _lean = Mathf.MoveToward(_lean, lean, seconds * 5f);
        float height = Mathf.MoveToward(_capsule.Height, _bodyHeights[(int)Stance], seconds * 4f);
        _capsule.Height = height;
        _shape.Position = new Vector3(0f, height / 2f, 0f);
        float eyes = Mathf.MoveToward(_head.Position.Y, _eyeHeights[(int)Stance], seconds * 4f);
        _head.Position = new Vector3(_lean * LeanReach, eyes, 0f);
        Look();
        float fov = IsAiming ? BaseFov / (Zoom > 1f ? Zoom : 1.25f) : BaseFov + (IsSprinting ? 5f : 0f);
        _camera.Fov = Mathf.Lerp(_camera.Fov, fov, Mathf.Min(1f, seconds * 12f));
    }

    private void Look()
    {
        Rotation = new Vector3(0f, _yaw, 0f);
        _head.Rotation = new Vector3(_pitch, 0f, (-_lean * 0.2f) + _kickRoll);
    }

    // Whether the body stands up on the platform of a tower. The host is told, so that zombies leave it alone.
    private bool IsOnPlatform()
    {
        float height = _camp.GuardHeightAt(GlobalPosition);
        return height > 0f && GlobalPosition.Y > height * 0.5f;
    }

    private SurvivorAct Act()
    {
        return this switch
        {
            { Stance: Stance.Prone } => SurvivorAct.Prone,
            { IsCarrying: true } => SurvivorAct.Carry,
            { IsSwinging: true } => SurvivorAct.Melee,
            { IsAiming: true } => SurvivorAct.Aim,
            { Stance: Stance.Crouching } => SurvivorAct.Crouch,
            { GroundSpeed: > 4.2f } => SurvivorAct.Run,
            { GroundSpeed: > 0.4f } => SurvivorAct.Walk,
            _ => SurvivorAct.Idle,
        };
    }
}
