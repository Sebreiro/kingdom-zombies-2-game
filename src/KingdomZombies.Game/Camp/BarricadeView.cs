using Godot;
using KingdomZombies.Application.Sessions;

namespace KingdomZombies.Game.Camp;

/// <summary>
/// Shows the barricade of a session. A strike that lands on its -Z side rocks the model away and lets it swing
/// back to rest. The motion is worked out every frame from the time since the strike; no clip holds it.
/// </summary>
public sealed partial class BarricadeView : Node3D
{
    private const double RockSeconds = 0.9;
    private const float SwingsPerSecond = 4.0f;
    private const float RockDegrees = 7.0f;
    private const float ShoveMetres = 0.05f;

    // Set in _Ready.
    private Node3D _model = null!;

    // Set in Setup.
    private GameSession _session = null!;

    private int _shownHits;
    private double _secondsSinceHit = RockSeconds;

    public override void _Ready()
    {
        _model = GetNode<Node3D>("Model");
    }

    /// <summary>Gives the view the session it shows.</summary>
    public void Setup(GameSession session)
    {
        _session = session;
    }

    public override void _Process(double delta)
    {
        if (_session.ZombieHits != _shownHits)
        {
            _shownHits = _session.ZombieHits;
            _secondsSinceHit = 0.0;

            // The engine test of the zombie waits for this line.
            GD.Print($"Barricade rocks after hit {_shownHits}");
        }
        else if (_secondsSinceHit < RockSeconds)
        {
            _secondsSinceHit = Mathf.Min(RockSeconds, _secondsSinceHit + delta);
        }
        else
        {
            return;
        }

        float swing = SwingAt((float)_secondsSinceHit);
        _model.Rotation = new Vector3(Mathf.DegToRad(RockDegrees) * swing, 0.0f, 0.0f);
        _model.Position = new Vector3(0.0f, 0.0f, ShoveMetres * swing);
    }

    /// <summary>A swing between -1 and 1 that starts away from the strike and dies out when the rocking ends.</summary>
    private static float SwingAt(float seconds)
    {
        float left = 1.0f - (seconds / (float)RockSeconds);
        return left * left * Mathf.Sin(Mathf.Tau * SwingsPerSecond * seconds);
    }
}
