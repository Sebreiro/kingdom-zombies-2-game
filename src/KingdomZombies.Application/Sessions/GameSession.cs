using KingdomZombies.Core.Simulation;
using KingdomZombies.Core.Zombies;

namespace KingdomZombies.Application.Sessions;

/// <summary>
/// One play session. The engine layer talks to the game through this class: it forwards time and input here and
/// reads back what to show.
/// </summary>
public sealed class GameSession
{
    private readonly GameSimulation _simulation = new();

    /// <summary>The simulation tick the session has reached.</summary>
    public long Tick => _simulation.Tick;

    /// <summary>What the zombie is doing.</summary>
    public ZombieActivity ZombieActivity => _simulation.Zombie.Activity;

    /// <summary>The distance between the zombie and the barricade, in metres.</summary>
    public float ZombieDistanceToBarricade => _simulation.Zombie.DistanceToBarricade;

    /// <summary>The number of strikes the zombie has landed on the barricade.</summary>
    public int ZombieHits => _simulation.Zombie.Hits;

    /// <summary>Advances the session by one simulation tick.</summary>
    public void Step()
    {
        _simulation.Step();
    }
}
