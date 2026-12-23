using Godot;
using KingdomZombies.Application.Sessions;
using KingdomZombies.Core.Simulation;
using KingdomZombies.Game.Camp;
using KingdomZombies.Game.Zombies;

namespace KingdomZombies.Game;

/// <summary>
/// The root node of the main scene and the composition root: it creates the session, hands it to the nodes that
/// show it and forwards engine time to it.
/// </summary>
public sealed partial class Main : Node
{
    // The engine boot test in tests/KingdomZombies.Game.Tests waits for this line.
    private const string StartedMessage = "KingdomZombies started";

    private readonly GameSession _session = new();

    public override void _Ready()
    {
        // One physics frame is one simulation tick, so the engine runs at the rate the rules are written for.
        Engine.PhysicsTicksPerSecond = SimulationTick.PerSecond;

        GetNode<BarricadeView>("Barricade").Setup(_session);
        GetNode<ZombieView>("Zombie").Setup(_session, GetNode<Camera3D>("Camera"));

        GD.Print(StartedMessage);
    }

    public override void _PhysicsProcess(double delta)
    {
        _session.Step();
    }
}
