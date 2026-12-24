using System;
using System.Globalization;
using System.Linq;
using Godot;
using KingdomZombies.Game.PlayerBody;

namespace KingdomZombies.Game.Play;

/// <summary>
/// A run of the game for a check without a person at the keyboard. The arguments after "--" ask for it:
/// "--warp=x,z,turn,tilt" puts the player somewhere, "--open=name" opens a screen, and "--snap=file" saves a picture of the screen after
/// "--snap-after=seconds" and ends the game.
/// </summary>
public sealed partial class SmokeRun : Node
{
    private string? _snapPath;
    private double _snapAfter = 3d;
    private float[]? _warp;
    private bool _hasWarped;

    // Set in Setup.
    private PlayerRig _player = null!;
    private PlayScene _scene = null!;
    private string? _open;

    /// <summary>Whether the arguments ask for such a run.</summary>
    public static bool IsAsked(string[] arguments)
    {
        return arguments.Any(argument => argument.StartsWith("--snap=", StringComparison.Ordinal) || argument.StartsWith("--warp=", StringComparison.Ordinal));
    }

    public void Setup(PlayScene scene, string[] arguments)
    {
        _scene = scene;
        _player = scene.Player;
        foreach (string argument in arguments)
        {
            string value = argument[(argument.IndexOf('=', StringComparison.Ordinal) + 1)..];
            if (argument.StartsWith("--snap=", StringComparison.Ordinal))
            {
                _snapPath = value;
            }
            else if (argument.StartsWith("--snap-after=", StringComparison.Ordinal))
            {
                _snapAfter = double.Parse(value, CultureInfo.InvariantCulture);
            }
            else if (argument.StartsWith("--open=", StringComparison.Ordinal))
            {
                _open = value;
            }
            else if (argument.StartsWith("--warp=", StringComparison.Ordinal))
            {
                _warp = [.. value.Split(',').Select(part => float.Parse(part, CultureInfo.InvariantCulture))];
            }
        }
    }

    public override void _Process(double delta)
    {
        if (_warp is { Length: >= 3 } && !_hasWarped && _player.HasBody)
        {
            _hasWarped = true;
            _player.Warp(_warp[0], _warp[1], Mathf.DegToRad(_warp[2]), Mathf.DegToRad(_warp.Length > 3 ? _warp[3] : 0f));
        }

        _snapAfter -= delta;
        if (_open is not null && _snapAfter <= 2d && _player.HasBody)
        {
            _scene.OpenWindow(_open);
            _open = null;
        }

        if (_snapPath is not null && _snapAfter <= 0d)
        {
            GetViewport().GetTexture().GetImage().SavePng(_snapPath);
            GetTree().Quit();
        }
    }
}
