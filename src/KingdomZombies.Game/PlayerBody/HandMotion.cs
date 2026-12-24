using KingdomZombies.Game.Guns;

namespace KingdomZombies.Game.PlayerBody;

/// <summary>
/// One thing the hands do with a weapon, as curves over its time from 0 to 1: how the weapon is moved and turned,
/// where the left hand is, and what it does to the magazine and the bolt. Distances are in metres, turns in degrees.
/// </summary>
internal sealed record HandMotion
{
    /// <summary>How far the weapon goes to the right of where it is held.</summary>
    public MotionCurve Right { get; init; } = MotionCurve.Still;

    public MotionCurve Up { get; init; } = MotionCurve.Still;

    public MotionCurve Back { get; init; } = MotionCurve.Still;

    /// <summary>How far the muzzle goes up.</summary>
    public MotionCurve Pitch { get; init; } = MotionCurve.Still;

    /// <summary>How far the muzzle goes to the right.</summary>
    public MotionCurve Yaw { get; init; } = MotionCurve.Still;

    /// <summary>How far the top of the weapon leans to the left.</summary>
    public MotionCurve Roll { get; init; } = MotionCurve.Still;

    /// <summary>How far the magazine is out, from 0 in the weapon to 1 at the belt.</summary>
    public MotionCurve Magazine { get; init; } = MotionCurve.Still;

    /// <summary>How far the bolt is drawn back by hand, from 0 to 1.</summary>
    public MotionCurve Bolt { get; init; } = MotionCurve.Still;

    /// <summary>Where the left hand arrives at which time. Between two times it is on its way.</summary>
    public (float Time, HandPlace Place)[] Hand { get; init; } = [(0f, HandPlace.Support)];

    public (float Time, string Name, float Pitch)[] Sounds { get; init; } = [];

    /// <summary>When the host is told, so that its answer is on the screen at the right moment.</summary>
    public float ActsAt { get; init; } = 1f;

    /// <summary>Until when a bolt that was held open at the start stays open.</summary>
    public float OpenUntil { get; init; }

    /// <summary>When a round or a case is thrown out by hand. Above 1 for never.</summary>
    public float EjectsAt { get; init; } = 2f;
}
