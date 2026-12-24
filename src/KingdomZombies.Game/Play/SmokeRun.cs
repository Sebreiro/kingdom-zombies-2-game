using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Godot;
using KingdomZombies.Application.Mirror;
using KingdomZombies.Core.Forest;
using KingdomZombies.Core.Geometry;
using KingdomZombies.Core.Inventory;
using KingdomZombies.Core.Items;
using KingdomZombies.Core.Items.Catalog;
using KingdomZombies.Core.Simulation;
using KingdomZombies.Core.Survivors;
using KingdomZombies.Core.Weapons;
using KingdomZombies.Game.Lan;
using KingdomZombies.Game.PlayerBody;
using KingdomZombies.Game.Scenery;

namespace KingdomZombies.Game.Play;

/// <summary>
/// A run of the game for a check without a person at the keyboard. The arguments after "--" ask for it:
/// "--warp=x,z,turn,tilt" puts the player somewhere, "--visit=ruin", "zombie", "tree" or "box" puts them in front
/// of one, tilted by "--tilt=degrees", "--press=action@seconds+held,..." presses keys, "--open=name" opens a
/// screen two seconds before the end, "--weapon=akm" puts that firearm into the hands, and words after a comma jam it or fit a part, "--lose=camp" or "--lose=body" ends the game after "--lose-after=seconds",
/// and "--snap=file" saves a picture of the screen after "--snap-after=seconds" and ends the run.
/// </summary>
public sealed partial class SmokeRun : Node
{
    private readonly List<(string Action, double From, double Until)> _presses = [];
    private double _time;
    private double _secondsLeft = double.MaxValue;
    private float[]? _warp;
    private string? _open;
    private string? _visit;
    private string? _lose;
    private string? _weapon;
    private double _loseAt;
    private string[] _arguments = [];

    // Set in Setup.
    private PlayerRig _player = null!;
    private PlayScene _scene = null!;
    private GameLink _link = null!;

    /// <summary>Whether the arguments ask for such a run.</summary>
    public static bool IsAsked(string[] arguments)
    {
        return arguments.Any(argument => argument.StartsWith("--snap=", StringComparison.Ordinal) || argument.StartsWith("--warp=", StringComparison.Ordinal));
    }

    public void Setup(PlayScene scene, GameLink link, string[] arguments)
    {
        _scene = scene;
        _link = link;
        _player = scene.Player;
        _arguments = arguments;

        // A key pressed here must be seen as just pressed by the scripts that run in the same frame.
        ProcessPriority = -100;
        _visit = RunOptions.ValueOf(arguments, "--visit=");
        _open = RunOptions.ValueOf(arguments, "--open=");
        _lose = RunOptions.ValueOf(arguments, "--lose=");
        _weapon = RunOptions.ValueOf(arguments, "--weapon=");
        _loseAt = double.Parse(RunOptions.ValueOf(arguments, "--lose-after=") ?? "2", CultureInfo.InvariantCulture);
        if (RunOptions.ValueOf(arguments, "--warp=") is string warp)
        {
            _warp = [.. warp.Split(',').Select(part => float.Parse(part, CultureInfo.InvariantCulture))];
        }

        foreach (string press in RunOptions.ValueOf(arguments, "--press=")?.Split(',') ?? [])
        {
            string[] parts = press.Split('@', '+');
            double from = double.Parse(parts[1], CultureInfo.InvariantCulture);
            double held = parts.Length > 2 ? double.Parse(parts[2], CultureInfo.InvariantCulture) : 0.1d;
            _presses.Add((parts[0], from, from + held));
        }

        if (RunOptions.ValueOf(arguments, "--snap=") is string path)
        {
            _secondsLeft = double.Parse(RunOptions.ValueOf(arguments, "--snap-after=") ?? "3", CultureInfo.InvariantCulture);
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

        if (_weapon is not null)
        {
            Arm(_weapon);
            _weapon = null;
        }

        Press(_time, _time + delta);
        _time += delta;
        if (_lose is not null && _time >= _loseAt)
        {
            Lose(_lose == "camp");
            _lose = null;
        }

        _secondsLeft -= delta;
        if (_open is not null && _secondsLeft <= 2d)
        {
            _scene.OpenWindow(_open);
            _open = null;
        }
    }

    // Hands the player a loaded firearm and two more magazines for it. The words after its name are "jammed" or the
    // ids of parts to fit. Only the host can.
    private void Arm(string weapon)
    {
        if (_link.HostedWorld is not GameWorld world || world.Survivors.Find(_link.Client.Self.SurvivorId) is not Survivor body)
        {
            GD.Print("Only the host can hand out a weapon for a check.");
            return;
        }

        string[] words = weapon.Split(',');
        ItemBlueprint build = WeaponBuilds.Of(words[0]);
        Item gun = world.Items.Build(build);
        foreach (string word in words.Skip(1))
        {
            if (word == "jammed")
            {
                gun.IsJammed = true;
                continue;
            }

            Item part = world.Items.Create(word);
            (Item holder, PartSlot place) = WeaponAssembly.SlotsOf(gun).First(entry => WeaponAssembly.Fits(entry.Holder, entry.Slot.Id, part));
            holder.SetPart(place.Id, part);
        }

        EquipmentSlot slot = gun.Template.Weapon!.Kind == WeaponKind.Pistol ? EquipmentSlot.Sidearm : EquipmentSlot.FirstWeapon;
        body.Equipment.Unequip(slot);
        body.Equipment.TryEquip(gun, slot);
        body.Equipment.Unequip(EquipmentSlot.Rig);
        body.Equipment.TryEquip(world.Items.Create("rig_chest"), EquipmentSlot.Rig);
        for (int spare = 0; spare < 2 && WeaponAssembly.MagazineOf(world.Items.Build(build)) is Item magazine; spare++)
        {
            Gear.TryStow(body.Equipment, magazine);
        }

        body.Holding = slot;
        body.TouchGear();
        GD.Print($"The check hands out {weapon}.");
    }

    // Ends the game for a check. Every survivor without a player is buried, and then the player's own body, or
    // with "camp" the body of every player.
    private void Lose(bool isWholeCamp)
    {
        if (_link.HostedWorld is not GameWorld world)
        {
            GD.Print("Only the host can end the game for a check.");
            return;
        }

        int own = _link.Client.Self.SurvivorId;
        foreach (Survivor survivor in world.Survivors.All.Where(survivor => survivor.IsNpc).ToList())
        {
            world.Bury(survivor);
        }

        foreach (Survivor survivor in world.Survivors.All.Where(survivor => isWholeCamp || survivor.Id == own).ToList())
        {
            world.Bury(survivor);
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
        float tilt = RunOptions.ValueOf(_arguments, "--tilt=") is string degrees
            ? Mathf.DegToRad(float.Parse(degrees, CultureInfo.InvariantCulture))
            : what is "box" ? -0.6f : -0.05f;
        _player.Warp(place.X, place.Z, 0f, tilt);
        return true;
    }
}
