using KingdomZombies.Core.Items;
using KingdomZombies.Game.Guns;

namespace KingdomZombies.Game.PlayerBody;

/// <summary>The motions of the hands: reloading, working the bolt, clearing a jam, changing weapons.</summary>
internal static class HandMotions
{
    // A reload with an empty chamber is done with the magazine at this share of its time and then works the bolt.
    private const float MagazineShare = 0.7f;

    /// <summary>Puts away what is in the hands and brings up what the host then gives.</summary>
    public static HandMotion Swap { get; } = new()
    {
        Up = new MotionCurve((0f, 0f), (0.32f, -0.36f), (0.5f, -0.36f), (0.92f, 0.008f), (1f, 0f)),
        Back = new MotionCurve((0f, 0f), (0.32f, 0.1f), (0.5f, 0.1f), (0.9f, 0f)),
        Pitch = new MotionCurve((0f, 0f), (0.32f, -38f), (0.5f, 28f), (0.88f, -2.5f), (1f, 0f)),
        Roll = new MotionCurve((0f, 0f), (0.32f, 16f), (0.5f, -14f), (0.9f, 0f)),
        Sounds = [(0.04f, "cloth", 1f), (0.62f, "cloth", 1.2f), (0.86f, "click", 0.7f)],
        ActsAt = 0.28f,
    };

    /// <summary>The share of <see cref="Swap"/> from which the new item comes up.</summary>
    public static float RisesFrom => 0.5f;

    /// <summary>The arc of a hand weapon in a swing: back for a moment, forward with force, and up again. The blow lands at 1.</summary>
    public static MotionCurve Swing { get; } = new((0f, 0f), (0.3f, -0.45f), (0.54f, 1f), (0.64f, 1f), (1f, 0f));

    /// <summary>A thumb on the lever: the weapon leans over for a moment.</summary>
    public static HandMotion Lever { get; } = new()
    {
        Roll = new MotionCurve((0f, 0f), (0.4f, 9f), (0.6f, 9f), (1f, 0f)),
        Pitch = new MotionCurve((0f, 0f), (0.4f, 2.5f), (1f, 0f)),
        Up = new MotionCurve((0f, 0f), (0.4f, 0.008f), (1f, 0f)),
        Sounds = [(0.45f, "click", 0.85f)],
        ActsAt = 0.45f,
    };

    public static HandMotion Reload(WeaponSpec weapon, bool isChamberEmpty)
    {
        return isChamberEmpty ? ReloadEmpty(weapon) : Swapped(1f) with { Hand = MagazineHand(1f, HandPlace.Support) };
    }

    /// <summary>The bolt is torn back twice with the weapon leaned over, and the stuck round falls out.</summary>
    public static HandMotion ClearJam(WeaponSpec weapon)
    {
        bool isPistol = weapon.Kind == WeaponKind.Pistol;
        return new HandMotion
        {
            Up = new MotionCurve((0f, 0f), (0.2f, 0.03f), (0.85f, 0.03f), (1f, 0f)),
            Back = new MotionCurve((0f, 0f), (0.24f, 0.02f), (0.4f, 0.06f), (0.5f, 0.03f), (0.66f, 0.065f), (0.76f, 0.02f), (1f, 0f)),
            Roll = new MotionCurve((0f, 0f), (0.2f, isPistol ? 18f : 28f), (0.8f, isPistol ? 18f : 28f), (1f, 0f)),
            Pitch = new MotionCurve((0f, 0f), (0.2f, 9f), (0.4f, 12f), (0.5f, 7f), (0.66f, 12f), (0.78f, 7f), (1f, 0f)),
            Bolt = new MotionCurve((0.26f, 0f), (0.4f, 1f), (0.44f, 1f), (0.48f, 0f), (0.54f, 0f), (0.66f, 1f), (0.7f, 1f), (0.74f, 0f)),
            Hand = [(0f, HandPlace.Support), (0.24f, HandPlace.Handle), (0.78f, HandPlace.Handle), (1f, HandPlace.Support)],
            Sounds = [(0.36f, "rack", 0.9f), (0.47f, "rack", 1.15f), (0.62f, "rack", 0.92f), (0.73f, "rack", 1.2f)],
            ActsAt = 0.4f,
            EjectsAt = 0.38f,
        };
    }

    private static HandMotion ReloadEmpty(WeaponSpec weapon)
    {
        HandMotion magazine = Swapped(MagazineShare);
        if (MechanismSpec.Of(weapon.Family).LocksOpen)
        {
            // The bolt is held back and only has to be let go: by the lever on a rifle, by the slide on a pistol.
            HandPlace release = weapon.Kind == WeaponKind.Pistol ? HandPlace.Handle : HandPlace.Catch;
            return magazine with
            {
                Hand = [.. MagazineHand(MagazineShare, release), (0.86f, release), (1f, HandPlace.Support)],
                Sounds = [.. magazine.Sounds, (0.83f, "rack", 1.2f)],
                OpenUntil = 0.83f,
                Back = new MotionCurve((0f, 0f), (0.1f, 0.03f), (0.82f, 0.03f), (0.85f, 0.012f), (1f, 0f)),
            };
        }

        return magazine with
        {
            Hand = [.. MagazineHand(MagazineShare, HandPlace.Handle), (0.92f, HandPlace.Handle), (1f, HandPlace.Support)],
            Bolt = new MotionCurve((0.76f, 0f), (0.85f, 1f), (0.88f, 1f), (0.905f, 0f)),
            Sounds = [.. magazine.Sounds, (0.82f, "rack", 0.9f), (0.9f, "rack", 1.15f)],
            Back = new MotionCurve((0f, 0f), (0.1f, 0.03f), (0.76f, 0.03f), (0.85f, 0.065f), (0.9f, 0.02f), (1f, 0f)),
        };
    }

    // The magazine out to the belt and the new one in, within the first share of the time.
    private static HandMotion Swapped(float share)
    {
        return new HandMotion
        {
            Right = new MotionCurve((0f, 0f), (0.14f * share, -0.07f), (0.86f * share, -0.06f), (1f, 0f)),
            Up = new MotionCurve((0f, 0f), (0.14f * share, 0.085f), (0.2f * share, 0.07f), (0.74f * share, 0.08f), (0.8f * share, 0.1f), (0.9f * share, 0.07f), (1f, 0f)),
            Back = new MotionCurve((0f, 0f), (0.14f * share, 0.03f), (0.86f * share, 0.03f), (1f, 0f)),
            Pitch = new MotionCurve((0f, 0f), (0.14f * share, 17f), (0.5f * share, 14f), (0.76f * share, 15f), (0.81f * share, 20f), (0.9f * share, 12f), (1f, 0f)),
            Yaw = new MotionCurve((0f, 0f), (0.16f * share, 12f), (0.84f * share, 10f), (1f, 0f)),
            Roll = new MotionCurve((0f, 0f), (0.16f * share, -30f), (0.46f * share, -24f), (0.78f * share, -29f), (1f, 0f)),
            Magazine = new MotionCurve((0.17f * share, 0f), (0.24f * share, 0.2f), (0.42f * share, 1f), (0.5f * share, 1f), (0.7f * share, 0.22f), (0.79f * share, 0f)),
            Sounds = [(0.16f * share, "mag_out", 1f), (0.46f * share, "cloth", 0.9f), (0.77f * share, "mag_in", 1f)],
            ActsAt = 0.45f * share,
        };
    }

    private static (float Time, HandPlace Place)[] MagazineHand(float share, HandPlace next)
    {
        return [(0.02f, HandPlace.Support), (0.15f * share, HandPlace.Magazine), (0.83f * share, HandPlace.Magazine), (1.07f * share, next)];
    }
}
