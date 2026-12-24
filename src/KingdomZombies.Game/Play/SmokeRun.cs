using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Godot;
using KingdomZombies.Application.Mirror;
using KingdomZombies.Core.Forest;
using KingdomZombies.Core.Geometry;
using KingdomZombies.Game.Lan;
using KingdomZombies.Game.PlayerBody;
using KingdomZombies.Game.Scenery;

namespace KingdomZombies.Game.Play;

/// <summary>
/// A run of the game for a check without a person at the keyboard. The arguments after "--" ask for it:
/// "--warp=x,z,turn,tilt" puts the player somewhere, "--visit=ruin", "zombie", "tree" or "box" puts them in front
/// of one, "--press=action@seconds+held,..." presses keys, "--open=name" opens a screen two seconds before the end,
/// and "--snap=file" saves a picture of the screen after "--snap-after=seconds" and ends the game.
/// </summary>
public sealed partial class SmokeRun : Node
{
    private readonly List<(string Action, double From, double Until)> _presses = [];
    private double _time;
    private double _secondsLeft = double.MaxValue;
    private float[]? _warp;
    private string? _open;
    private string? _visit;

    // Set in Setup.
    private PlayerRig _player = null!;
    private PlayScene _scene = null!;
    private GameLink _link = null!;

    /// <summary>Whether the arguments ask for such a run.</summary>
    public static bool IsAsked(string[] arguments)
    {
        return arguments.Any(argument => argument.StartsWith("--snap=", StringComparison.Ordinal) || argument.StartsWith("--warp=", StringComparison.Ordinal));
    }

    /// <summary>The value of the argument that starts with a name such as "--snap=", or null.</summary>
    public static string? ValueOf(string[] arguments, string name)
    {
        return arguments.FirstOrDefault(argument => argument.StartsWith(name, StringComparison.Ordinal))?[name.Length..];
    }

    public void Setup(PlayScene scene, GameLink link, string[] arguments)
    {
        _scene = scene;
        _link = link;
        _player = scene.Player;

        // A key pressed here must be seen as just pressed by the scripts that run in the same frame.
        ProcessPriority = -100;
        _visit = ValueOf(arguments, "--visit=");
        _open = ValueOf(arguments, "--open=");
        if (ValueOf(arguments, "--warp=") is string warp)
        {
            _warp = [.. warp.Split(',').Select(part => float.Parse(part, CultureInfo.InvariantCulture))];
        }

        foreach (string press in ValueOf(arguments, "--press=")?.Split(',') ?? [])
        {
            string[] parts = press.Split('@', '+');
            double from = double.Parse(parts[1], CultureInfo.InvariantCulture);
            double held = parts.Length > 2 ? double.Parse(parts[2], CultureInfo.InvariantCulture) : 0.1d;
            _presses.Add((parts[0], from, from + held));
        }

        if (ValueOf(arguments, "--snap=") is string path)
        {
            _secondsLeft = double.Parse(ValueOf(arguments, "--snap-after=") ?? "3", CultureInfo.InvariantCulture);
            ScreenSnap snap = new();
            AddChild(snap);
            snap.Setup(path, _secondsLeft);
        }
    }

    public override void _Process(double delta)
    {
        if (!_player.HasBody)
        {
            return;
        }

        if (_warp is { Length: >= 3 })
        {
            _player.Warp(_warp[0], _warp[1], Mathf.DegToRad(_warp[2]), Mathf.DegToRad(_warp.Length > 3 ? _warp[3] : 0f));
            _warp = null;
        }

        if (_visit is not null && Visit(_visit))
        {
            _visit = null;
        }

        Press(_time, _time + delta);
        _time += delta;
        _secondsLeft -= delta;
        if (_open is not null && _secondsLeft <= 2d)
        {
            _scene.OpenWindow(_open);
            _open = null;
        }
    }

    // Presses the keys whose time has come and lets go of the ones whose time is over.
    private void Press(double from, double until)
    {
        foreach ((string action, double start, double end) in _presses)
        {
            if (start >= from && start < until)
            {
                Input.ActionPress(action);
            }
            else if (end >= from && end < until)
            {
                Input.ActionRelease(action);
            }
        }
    }

    // Puts the player in front of the nearest thing of a kind, looking at it. False while there is none yet.
    private bool Visit(string what)
    {
        ClientWorld client = _link.Client;
        Vector3 me = _player.GlobalPosition;
        Vector3[] places = what switch
        {
            "ruin" => [.. client.Sites.Select(site => MapSpace.CenterOf(site.X, site.Z, site.Width, site.Depth) + new Vector3(0f, 0f, 14f))],
            "zombie" => [.. client.Now.Zombies.Select(zombie => MapSpace.ToScene(zombie.X, zombie.Z + 5f, 0f))],
            "tree" => [.. client.Trees.Values.Where(tree => tree.Stage == TreeStage.Standing).Select(tree => MapSpace.ToScene(tree.X, tree.Z + 1.5f, 0f))],
            "box" => [.. client.Boxes.Values.Select(box => MapSpace.ToScene(box.X, box.Z + 1.6f, 0f))],
            _ => [],
        };
        if (places.Length == 0)
        {
            return false;
        }

        MapPoint place = MapSpace.ToMap(places.MinBy(point => point.DistanceSquaredTo(me)));
        _player.Warp(place.X, place.Z, 0f, what is "box" ? -0.6f : -0.05f);
        return true;
    }
}
