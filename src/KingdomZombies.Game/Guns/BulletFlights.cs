using System.Collections.Generic;
using Godot;
using KingdomZombies.Application.Commands;
using KingdomZombies.Core.Ballistics;
using KingdomZombies.Game.Lan;
using KingdomZombies.Game.Scenery;

namespace KingdomZombies.Game.Guns;

/// <summary>
/// The bullets in the air on this machine. A bullet of the player flies as the rules say, lands on the first thing
/// in its way and tells the host when that is a zombie. A tracer of somebody else is only shown.
/// </summary>
public sealed partial class BulletFlights : Node3D
{
    // Shorter than the host keeps a fired round, so a late hit is never one the host has forgotten.
    private const float LongestSeconds = RoundsInFlight.LongestSeconds - 1f;
    private const float SlowestSpeed = 30f;
    private const float FirstStep = 1f / 60f;
    private const float StreakSeconds = 0.012f;
    private const float LongestStreak = 12f;

    // The streak starts this far from the eye, so it does not flash across the sights.
    private const float HiddenNear = 2.5f;

    private static readonly StandardMaterial3D _glow = new()
    {
        AlbedoColor = new Color(1f, 0.35f, 0.15f),
        ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
    };

    private readonly List<FlyingBullet> _bullets = [];

    // Set in Setup.
    private GameLink _link = null!;
    private ShotEffects _effects = null!;

    /// <summary>Takes the link to the host and the effects that show where a bullet lands.</summary>
    public void Setup(GameLink link, ShotEffects effects)
    {
        _link = link;
        _effects = effects;
    }

    /// <summary>Lets go of a bullet of the player, under the number the host knows the shot by.</summary>
    public void Fire(int shot, Vector3 from, Vector3 velocity, float drag, bool isTracer)
    {
        FlyingBullet bullet = new()
        {
            Shot = shot,
            Drag = drag,
            Streak = isTracer ? NewStreak() : null,
            State = new BulletState(ToRules(from), ToRules(velocity)),
        };

        // The first stretch is flown at once, so a shot at arm's length lands in the frame of the trigger.
        Keep(bullet, Advance(bullet, FirstStep));
    }

    /// <summary>Shows the tracer of a shot somebody else fired, on its way to where it was aimed. It hits nothing.</summary>
    public void Show(Vector3 from, Vector3 to, float speed)
    {
        Vector3 way = to - from;
        float reach = way.Length();
        if (reach < HiddenNear || speed <= SlowestSpeed)
        {
            return;
        }

        _bullets.Add(new FlyingBullet
        {
            Shot = 0,
            Drag = 0f,
            Reach = reach,
            Streak = NewStreak(),
            State = new BulletState(ToRules(from), ToRules(way / reach * speed)),
        });
    }

    public override void _PhysicsProcess(double delta)
    {
        for (int index = _bullets.Count - 1; index >= 0; index--)
        {
            FlyingBullet bullet = _bullets[index];
            if (!Advance(bullet, (float)delta))
            {
                _bullets.RemoveAt(index);
                bullet.Streak?.QueueFree();
            }
        }
    }

    private static System.Numerics.Vector3 ToRules(Vector3 value)
    {
        return new System.Numerics.Vector3(value.X, value.Y, value.Z);
    }

    private static Vector3 ToScene(System.Numerics.Vector3 value)
    {
        return new Vector3(value.X, value.Y, value.Z);
    }

    private void Keep(FlyingBullet bullet, bool isFlying)
    {
        if (isFlying)
        {
            _bullets.Add(bullet);
        }
        else
        {
            bullet.Streak?.QueueFree();
        }
    }

    private MeshInstance3D NewStreak()
    {
        MeshInstance3D streak = new()
        {
            Mesh = new BoxMesh { Size = new Vector3(0.025f, 0.025f, 1f) },
            MaterialOverride = _glow,
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
            Visible = false,
        };
        AddChild(streak);
        return streak;
    }

    // Moves a bullet on by some seconds. Returns false when its flight is over.
    private bool Advance(FlyingBullet bullet, float seconds)
    {
        BulletState next = BulletFlight.Step(bullet.State, bullet.Drag, seconds);
        Vector3 from = ToScene(bullet.State.Position);
        Vector3 to = ToScene(next.Position);
        if (bullet.Shot != 0 && Strike(bullet, from, to))
        {
            return false;
        }

        bullet.Flown += from.DistanceTo(to);
        bullet.Seconds += seconds;
        bullet.State = next;
        float speed = next.Velocity.Length();
        Place(bullet, from, to, speed);
        return bullet.Seconds < LongestSeconds && bullet.Flown < bullet.Reach && to.Y > -0.5f && speed > SlowestSpeed;
    }

    // Lands the bullet on the first thing between two places. Returns false when nothing is in the way.
    private bool Strike(FlyingBullet bullet, Vector3 from, Vector3 to)
    {
        Godot.Collections.Dictionary hit = GetWorld3D().DirectSpaceState.IntersectRay(
            PhysicsRayQueryParameters3D.Create(from, to, Layers.Solid | Layers.Zombies));
        if (hit.Count == 0)
        {
            return false;
        }

        Vector3 place = hit["position"].AsVector3();
        if (hit["collider"].AsGodotObject() is TargetBody { Kind: TargetKind.Zombie } zombie)
        {
            float flown = bullet.Flown + from.DistanceTo(place);
            _link.Send(new HitCommand(bullet.Shot, zombie.Id, HitZones.PartAt(zombie, place), flown));
            _effects.Blood(place);
        }
        else
        {
            _effects.Dust(place);
        }

        return true;
    }

    // Lays the streak of a tracer behind the bullet, as long as the eye would smear it.
    private static void Place(FlyingBullet bullet, Vector3 from, Vector3 to, float speed)
    {
        if (bullet.Streak is not MeshInstance3D streak)
        {
            return;
        }

        float length = Mathf.Min(Mathf.Clamp(speed * StreakSeconds, 1f, LongestStreak), bullet.Flown - HiddenNear);
        Vector3 way = to - from;
        streak.Visible = length > 0.2f && way.LengthSquared() > 0.0001f;
        if (!streak.Visible)
        {
            return;
        }

        Vector3 along = way.Normalized();
        streak.Scale = new Vector3(1f, 1f, length);
        streak.LookAtFromPosition(to - (along * (length / 2f)), to, Mathf.Abs(along.Y) > 0.98f ? Vector3.Right : Vector3.Up);
    }
}
