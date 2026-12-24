using Godot;
using KingdomZombies.Game.Sound;

namespace KingdomZombies.Game.Guns;

/// <summary>What a shot or a blow leaves to see for a moment: the flash, the smoke, the streak of the bullet, the empty case, the puff where it lands.</summary>
public sealed partial class ShotEffects : Node3D
{
    private const float LongestStreak = 12f;
    private const float FlashSeconds = 0.035f;

    private static readonly StandardMaterial3D _streak = Glow(new Color(1f, 0.85f, 0.45f, 0.8f));
    private static readonly StandardMaterial3D _dust = Glow(new Color(0.55f, 0.5f, 0.42f, 0.7f));
    private static readonly StandardMaterial3D _blood = Glow(new Color(0.45f, 0.02f, 0.02f, 0.9f));
    private static readonly StandardMaterial3D _chips = Glow(new Color(0.85f, 0.72f, 0.5f, 0.9f));
    private static readonly StandardMaterial3D _smoke = Glow(new Color(0.7f, 0.7f, 0.68f, 0.08f));
    private static readonly StandardMaterial3D _flame = Glow(new Color(1f, 0.72f, 0.3f, 0.75f));
    private static readonly StandardMaterial3D _core = Glow(new Color(1f, 0.95f, 0.75f, 0.95f));

    // Set in _Ready.
    private SpentCases _cases = null!;

    public override void _Ready()
    {
        _cases = new SpentCases();
        AddChild(_cases);
    }

    public void Setup(SoundBank sounds)
    {
        _cases.Setup(sounds);
    }

    /// <summary>Throws an empty case out of the port of a weapon.</summary>
    public void Eject(Vector3 port, Vector3 velocity, string caliber)
    {
        _cases.Eject(port, velocity, caliber);
    }

    /// <summary>
    /// Shows a shot at the muzzle: the flash and the smoke, and a short streak the way the bullet left. A suppressor
    /// leaves only the smoke. The bullet itself is not seen, unless it is a tracer in <see cref="BulletFlights"/>.
    /// </summary>
    public void Shot(Vector3 muzzle, Vector3 toward, bool isQuiet)
    {
        Vector3 end = muzzle + (toward - muzzle).LimitLength(LongestStreak);
        float length = muzzle.DistanceTo(end);
        if (length > 0.5f)
        {
            MeshInstance3D streak = new() { Mesh = new BoxMesh { Size = new Vector3(0.012f, 0.012f, length) }, MaterialOverride = _streak };
            AddChild(streak);
            streak.LookAtFromPosition(muzzle.Lerp(end, 0.5f), end, Mathf.Abs((end - muzzle).Normalized().Y) > 0.98f ? Vector3.Right : Vector3.Up);
            Fade(streak, 0.07f);
        }

        Vector3 way = (toward - muzzle).Normalized();
        Puff(muzzle + (way * 0.12f), _smoke, 0.06f);
        if (isQuiet)
        {
            return;
        }

        OmniLight3D flash = new() { LightColor = new Color(1f, 0.75f, 0.4f), LightEnergy = 3f, OmniRange = 7f };
        AddChild(flash);
        flash.GlobalPosition = muzzle;
        Fade(flash, 0.05f);
        float size = (float)GD.RandRange(0.75d, 1.25d);
        Flame(muzzle, way, 0.035f * size, 0.2f * size, _flame);
        Flame(muzzle, way, 0.02f * size, 0.1f * size, _core);
    }

    public void Dust(Vector3 place)
    {
        Puff(place, _dust, 0.14f);
    }

    public void Blood(Vector3 place)
    {
        Puff(place, _blood, 0.16f);
    }

    public void Chips(Vector3 place)
    {
        Puff(place, _chips, 0.12f);
    }

    private static StandardMaterial3D Glow(Color color)
    {
        return new StandardMaterial3D
        {
            AlbedoColor = color,
            ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
            Transparency = BaseMaterial3D.TransparencyEnum.Alpha,
        };
    }

    // A tongue of fire out of the muzzle, for two or three frames.
    private void Flame(Vector3 muzzle, Vector3 way, float radius, float length, StandardMaterial3D material)
    {
        MeshInstance3D flame = new()
        {
            Mesh = new CylinderMesh { TopRadius = 0f, BottomRadius = radius, Height = length, RadialSegments = 5, Rings = 1 },
            MaterialOverride = material,
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
        };
        AddChild(flame);

        // The cone stands along Y, and Y is laid along the way of the bullet.
        Vector3 side = way.Cross(Mathf.Abs(way.Y) > 0.98f ? Vector3.Right : Vector3.Up).Normalized();
        Basis basis = new(side, way, side.Cross(way));
        flame.GlobalTransform = new Transform3D(basis * new Basis(Vector3.Up, (float)GD.RandRange(0d, 6d)), muzzle + (way * length * 0.5f));
        Fade(flame, FlashSeconds);
    }

    private void Puff(Vector3 place, StandardMaterial3D material, float size)
    {
        MeshInstance3D puff = new() { Mesh = new SphereMesh { Radius = size / 2f, Height = size, RadialSegments = 6, Rings = 3 }, MaterialOverride = material };
        AddChild(puff);
        puff.GlobalPosition = place;
        puff.CreateTween().TweenProperty(puff, "scale", Vector3.One * 2.6f, 0.22f);
        Fade(puff, 0.22f);
    }

    private void Fade(Node node, float seconds)
    {
        GetTree().CreateTimer(seconds).Timeout += node.QueueFree;
    }
}
