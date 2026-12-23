using Godot;
using KingdomZombies.Application.Sessions;

namespace KingdomZombies.Game;

/// <summary>
/// The root node of the main scene and the composition root: it creates the session and forwards engine time to it.
/// </summary>
public sealed partial class Main : Node
{
    // The engine boot test in tests/KingdomZombies.Game.Tests waits for this line.
    private const string StartedMessage = "KingdomZombies started";

    private readonly GameSession _session = new();

    public override void _Ready()
    {
        GD.Print(StartedMessage);
    }

    public override void _PhysicsProcess(double delta)
    {
        _session.Step();
    }
}
