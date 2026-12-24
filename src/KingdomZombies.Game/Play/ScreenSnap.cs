using Godot;

namespace KingdomZombies.Game.Play;

/// <summary>Saves a picture of the screen after a while and ends the game. For checks without a person at the keyboard.</summary>
public sealed partial class ScreenSnap : Node
{
    private string _path = "";

    /// <summary>The seconds until the picture is taken.</summary>
    public double SecondsLeft { get; private set; } = 3d;

    public void Setup(string path, double seconds)
    {
        _path = path;
        SecondsLeft = seconds;
    }

    public override void _Process(double delta)
    {
        SecondsLeft -= delta;
        if (SecondsLeft <= 0d)
        {
            GetViewport().GetTexture().GetImage().SavePng(_path);
            GetTree().Quit();
        }
    }
}
