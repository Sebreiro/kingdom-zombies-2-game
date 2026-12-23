using System;
using KingdomZombies.Core.Simulation;

namespace KingdomZombies.Core.Zombies;

/// <summary>
/// One zombie on its way to the barricade. It stands for a moment where it appeared, walks straight to the
/// barricade and strikes it for as long as it stands in front of it.
/// </summary>
public sealed class Zombie
{
    /// <summary>The distance from the barricade at which a zombie stops and strikes, in metres.</summary>
    public const float Reach = 1.3f;

    private const int StandingTicks = 2 * SimulationTick.PerSecond;
    private const int StrikeTicks = SimulationTick.PerSecond;
    private const int HitTickOfStrike = StrikeTicks / 2;
    private const float MetresPerTick = 0.75f / SimulationTick.PerSecond;

    private int _ticksInActivity;

    /// <summary>Creates a zombie that stands the given number of metres away from the barricade.</summary>
    public Zombie(float distanceToBarricade)
    {
        DistanceToBarricade = distanceToBarricade;
    }

    /// <summary>The distance left to the barricade, in metres.</summary>
    public float DistanceToBarricade { get; private set; }

    /// <summary>What the zombie is doing.</summary>
    public ZombieActivity Activity { get; private set; } = ZombieActivity.Idle;

    /// <summary>The number of strikes that have landed on the barricade.</summary>
    public int Hits { get; private set; }

    /// <summary>Advances the zombie by one simulation tick.</summary>
    public void Step()
    {
        _ticksInActivity++;
        switch (Activity)
        {
            case ZombieActivity.Idle:
                Stand();
                break;
            case ZombieActivity.Walking:
                Walk();
                break;
            case ZombieActivity.Attacking:
                Strike();
                break;
            default:
                throw new InvalidOperationException($"No rule for the activity {Activity}.");
        }
    }

    private void Stand()
    {
        if (_ticksInActivity >= StandingTicks)
        {
            Begin(ZombieActivity.Walking);
        }
    }

    private void Walk()
    {
        float next = DistanceToBarricade - MetresPerTick;
        if (next > Reach)
        {
            DistanceToBarricade = next;
            return;
        }

        // A zombie that is already closer than its reach stays where it is.
        DistanceToBarricade = MathF.Min(DistanceToBarricade, Reach);
        Begin(ZombieActivity.Attacking);
    }

    private void Strike()
    {
        if (_ticksInActivity == HitTickOfStrike)
        {
            Hits++;
        }

        if (_ticksInActivity >= StrikeTicks)
        {
            _ticksInActivity = 0;
        }
    }

    private void Begin(ZombieActivity activity)
    {
        Activity = activity;
        _ticksInActivity = 0;
    }
}
