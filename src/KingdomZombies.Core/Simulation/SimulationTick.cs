namespace KingdomZombies.Core.Simulation;

/// <summary>
/// The length of a simulation tick. A rule that is written in seconds becomes a number of ticks through it, and
/// the engine layer runs the simulation at this rate.
/// </summary>
public static class SimulationTick
{
    /// <summary>The number of ticks in one second of game time.</summary>
    public const int PerSecond = 60;
}
