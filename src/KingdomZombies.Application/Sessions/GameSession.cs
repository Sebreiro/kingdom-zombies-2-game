using KingdomZombies.Core.Simulation;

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

    /// <summary>Advances the session by one simulation tick.</summary>
    public void Step()
    {
        _simulation.Step();
    }
}
