using Godot;

namespace KingdomZombies.Game.Guns;

/// <summary>What a shot or a blow leaves to see for a moment: the flash, the streak of the bullet, the puff where it lands.</summary>
public sealed partial class ShotEffects : Node3D
{
    private const float LongestStreak = 12f;

    private static readonly StandardMaterial3D _streak = Glow(new Color(1f, 0.85f, 0.45f, 0.8f));
    private static readonly StandardMaterial3D _dust = Glow(new Color(0.55f, 0.5f, 0.42f, 0.7f));
    private static readonly StandardMaterial3D _blood = Glow(new Color(0.45f, 0.02f, 0.02f, 0.9f));
    private static readonly StandardMaterial3D _chips = Glow(new Color(0.85f, 0.72f, 0.5f, 0.9f));

    /// <summary>
    /// Shows a shot at the muzzle: the flash, and a short streak the way the bullet left. The bullet itself is
    /// not seen, unless it is a tracer in <see cref="BulletFlights"/>.
    /// </summary>
    public void Shot(Vector3 muzzle, Vector3 toward)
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

        OmniLight3D flash = new() { LightColor = new Color(1f, 0.75f, 0.4f), LightEnergy = 3f, OmniRange = 7f };
        AddChild(flash);
        flash.GlobalPosition = muzzle;
        Fade(flash, 0.05f);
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
