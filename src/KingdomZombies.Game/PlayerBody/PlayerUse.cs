using System;
using Godot;
using KingdomZombies.Application.Commands;
using KingdomZombies.Application.Messages;
using KingdomZombies.Application.Mirror;
using KingdomZombies.Core.Camp;
using KingdomZombies.Game.Lan;
using KingdomZombies.Game.Scenery;

namespace KingdomZombies.Game.PlayerBody;

/// <summary>Finds what the player looks at within arm's reach, says what the use key would do, and does it.</summary>
public sealed partial class PlayerUse : Node
{
    public const float Reach = 3.4f;

    // Set in Setup.
    private PlayerRig _rig = null!;
    private GameLink _link = null!;
    private Action<TargetBody> _opened = null!;

    /// <summary>The thing the player looks at, or null.</summary>
    public TargetBody? Focus { get; private set; }

    /// <summary>What the screen should say about the thing in focus, or nothing.</summary>
    public string Prompt { get; private set; } = "";

    /// <summary>Takes the body, the link, and what to call when the player uses a thing that opens a screen.</summary>
    public void Setup(PlayerRig rig, GameLink link, Action<TargetBody> opened)
    {
        _rig = rig;
        _link = link;
        _opened = opened;
    }

    public override void _PhysicsProcess(double delta)
    {
        Focus = null;
        Prompt = "";
        if (!_rig.HasBody)
        {
            return;
        }

        Camera3D camera = _rig.Camera;
        Vector3 from = camera.GlobalPosition;
        var query = PhysicsRayQueryParameters3D.Create(
            from, from - (camera.GlobalBasis.Z * Reach), Layers.Solid | Layers.Zombies | Layers.Usable);
        Godot.Collections.Dictionary hit = camera.GetWorld3D().DirectSpaceState.IntersectRay(query);
        Focus = hit.Count > 0 ? hit["collider"].AsGodotObject() as TargetBody : null;
        Prompt = Describe();
        if (_rig.IsHeld)
        {
            return;
        }

        if (Input.IsActionJustPressed("drop_log") && _rig.IsCarrying)
        {
            _link.Send(new LogCommand(0));
        }
        else if (Input.IsActionJustPressed("alarm"))
        {
            _link.Send(new AlarmCommand(!_link.Client.Camp.IsAlarmRaised));
        }
        else if (Input.IsActionJustPressed("use") && Focus is not null)
        {
            Use(Focus);
        }
    }

    private void Use(TargetBody focus)
    {
        if (focus.Kind == TargetKind.Log)
        {
            if (!_rig.IsCarrying)
            {
                _link.Send(new LogCommand(focus.Id));
            }
        }
        else if (focus.Kind is TargetKind.LootBox or TargetKind.Survivor or TargetKind.Building)
        {
            _opened(focus);
        }
    }

    private string Describe()
    {
        ClientWorld client = _link.Client;
        if (_rig.IsCarrying)
        {
            return "[G] Put the log down - at the camp center it becomes wood";
        }

        return Focus switch
        {
            { Kind: TargetKind.Log } => "[F] Carry the log",
            { Kind: TargetKind.LootBox } => "[F] Search",
            { Kind: TargetKind.Tree } => "Tree - strike it with an axe",
            { Kind: TargetKind.Survivor } survivor when client.Survivors.TryGetValue(survivor.Id, out SurvivorData? look)
                => look.PlayerId == 0 ? $"[F] {look.Name}" : look.Name,
            { Kind: TargetKind.Building } building when client.Buildings.TryGetValue(building.Id, out BuildingData? data)
                => $"[F] {BuildingCatalog.Of(data.Kind).Name}" + (data.IsBuilt ? "" : " - being built, strike it with a hammer"),
            _ => "",
        };
    }
}
