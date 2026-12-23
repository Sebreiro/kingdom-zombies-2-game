namespace KingdomZombies.Core.Simulation;

/// <summary>
/// The game world without the engine. It changes only inside <see cref="Step"/>, so the same sequence of calls
/// always produces the same world.
/// </summary>
public sealed class GameSimulation
{
    /// <summary>The number of steps taken since the simulation started.</summary>
    public long Tick { get; private set; }

    /// <summary>Advances the world by one fixed tick.</summary>
    public void Step()
    {
        Tick++;
    }
}
