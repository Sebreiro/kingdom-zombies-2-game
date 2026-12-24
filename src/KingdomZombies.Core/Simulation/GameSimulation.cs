using System.Collections.Generic;
using KingdomZombies.Core.Horde;
using KingdomZombies.Core.Survivors;

namespace KingdomZombies.Core.Simulation;

/// <summary>
/// Moves a world through time. The world changes only inside <see cref="Step"/> and through what the players do, so
/// the same seed and the same sequence of calls always produce the same world.
/// </summary>
public sealed class GameSimulation
{
    /// <summary>The length of one tick in seconds.</summary>
    public const float TickSeconds = 0.05f;

    private readonly CampLife _campLife = new();
    private readonly List<Survivor> _stepping = [];

    public GameSimulation(GameWorld world)
    {
        World = world;
    }

    public GameWorld World { get; }

    public WaveDirector Waves { get; } = new();

    /// <summary>The number of steps taken since the simulation started.</summary>
    public long Tick { get; private set; }

    /// <summary>
    /// Advances the world by one fixed tick. In a lost camp only the zombies still move: the clock stands, and nobody
    /// new arrives.
    /// </summary>
    public void Step()
    {
        Tick++;
        if (World.IsLost)
        {
            World.Horde.Step(World, TickSeconds);
            return;
        }

        World.Clock.Pass(TickSeconds, World.Changes);
        _campLife.Step(World, TickSeconds);
        World.Woods.Pass(TickSeconds);
        Waves.Step(World, TickSeconds);
        _stepping.Clear();
        _stepping.AddRange(World.Survivors.All);
        foreach (Survivor survivor in _stepping)
        {
            if (survivor.IsNpc && survivor.IsAlive)
            {
                SurvivorMind.Step(World, survivor, TickSeconds);
            }
        }

        World.Horde.Step(World, TickSeconds);
        World.SeatWaiting();
    }
}
