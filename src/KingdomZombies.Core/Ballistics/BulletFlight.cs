using System;
using System.Numerics;
using KingdomZombies.Core.Items;

namespace KingdomZombies.Core.Ballistics;

/// <summary>
/// How a bullet flies. Gravity pulls it down, and the air slows it by the square of its speed: a bullet with a
/// higher ballistic coefficient keeps its speed longer. There is no wind.
/// </summary>
public static class BulletFlight
{
    /// <summary>The pull of the ground, in metres per second squared.</summary>
    public const float Gravity = 9.81f;

    // The share of its speed a bullet with a ballistic coefficient of one loses over a metre. With this number a
    // 5.56 mm round keeps about seven tenths of its speed over 300 metres, as a real one does.
    private const float DragScale = 0.00035f;

    // The longest piece of time that is worked out in one go. A rifle bullet moves under four metres in it.
    private const float LongestStep = 1f / 240f;

    /// <summary>The share of its speed the bullet of a round loses over a metre of air.</summary>
    public static float DragOf(AmmoSpec ammo)
    {
        return DragScale / Math.Max(ammo.BallisticCoefficient, 0.01f);
    }

    /// <summary>The speed of a round as it leaves a weapon that changes it by some percent.</summary>
    public static float MuzzleSpeed(AmmoSpec ammo, float velocityPercent)
    {
        return ammo.Velocity * (1f + (velocityPercent / 100f));
    }

    /// <summary>
    /// The number a shot carries for those who watch it: the speed of a tracer round in whole metres per second, or
    /// zero for a round that leaves no light.
    /// </summary>
    public static int TracerSpeed(AmmoSpec ammo, float muzzleSpeed)
    {
        return ammo.IsTracer ? (int)muzzleSpeed : 0;
    }

    /// <summary>Moves a bullet on by some seconds.</summary>
    public static BulletState Step(BulletState state, float drag, float seconds)
    {
        Vector3 position = state.Position;
        Vector3 velocity = state.Velocity;
        float left = seconds;
        while (left > 0f)
        {
            float step = Math.Min(left, LongestStep);
            left -= step;

            // What the air takes over the step is exact for a bullet that only slows down.
            velocity /= 1f + (drag * velocity.Length() * step);
            velocity.Y -= Gravity * step;
            position += velocity * step;
        }

        return new BulletState(position, velocity);
    }

    /// <summary>The speed a bullet still has after a distance of flat flight.</summary>
    public static float SpeedAfter(float muzzleSpeed, float drag, float distance)
    {
        return muzzleSpeed * MathF.Exp(-drag * Math.Max(distance, 0f));
    }

    /// <summary>The seconds a bullet takes to a distance of flat flight.</summary>
    public static float SecondsTo(float muzzleSpeed, float drag, float distance)
    {
        float far = Math.Max(distance, 0f);
        return drag <= 0f ? far / muzzleSpeed : (MathF.Exp(drag * far) - 1f) / (drag * muzzleSpeed);
    }

    /// <summary>How far below the line of the barrel a bullet fired level is after a distance, in metres.</summary>
    public static float DropAt(float muzzleSpeed, float drag, float distance)
    {
        BulletState bullet = new(Vector3.Zero, new Vector3(0f, 0f, muzzleSpeed));
        BulletState before = bullet;
        while (bullet.Position.Z < distance && bullet.Velocity.Z > 1f)
        {
            before = bullet;
            bullet = Step(bullet, drag, LongestStep);
        }

        float flown = bullet.Position.Z - before.Position.Z;
        float share = flown <= 0f ? 0f : Math.Clamp((distance - before.Position.Z) / flown, 0f, 1f);
        return -(before.Position.Y + ((bullet.Position.Y - before.Position.Y) * share));
    }

    /// <summary>
    /// The angle in radians to raise the barrel above the line of the sights, so that the bullet meets that line at
    /// the distance the sights are set to. The barrel lies below the sights by the sight height.
    /// </summary>
    public static float ZeroAngle(float muzzleSpeed, float drag, float zeroDistance, float sightHeight)
    {
        float distance = Math.Max(zeroDistance, 1f);
        return MathF.Atan((DropAt(muzzleSpeed, drag, distance) + sightHeight) / distance);
    }
}
