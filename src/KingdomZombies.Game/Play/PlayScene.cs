using Godot;
using KingdomZombies.Application.Commands;
using KingdomZombies.Application.Messages;
using KingdomZombies.Application.Mirror;
using KingdomZombies.Game.Bags;
using KingdomZombies.Game.CampSite;
using KingdomZombies.Game.Crowd;
using KingdomZombies.Game.Guns;
using KingdomZombies.Game.Hud;
using KingdomZombies.Game.Lan;
using KingdomZombies.Game.PlayerBody;
using KingdomZombies.Game.Scenery;
using KingdomZombies.Game.Sound;

namespace KingdomZombies.Game.Play;

/// <summary>The world of one game on this player's screen. It creates the parts and hands each the host's news.</summary>
public sealed partial class PlayScene : Node3D
{
    // Set in _Ready.
    private SkyDome _sky = null!;
    private Terrain _terrain = null!;
    private ForestView _forest = null!;
    private LogViews _logs = null!;
    private BoxViews _boxes = null!;
    private CampView _camp = null!;
    private CrowdView _crowd = null!;
    private PlayerRig _player = null!;
    private PlayerHands _hands = null!;
    private PlayerUse _use = null!;
    private ShotEffects _effects = null!;
    private SoundBank _sounds = null!;
    private HudScreen _hud = null!;
    private CanvasLayer _screens = null!;
    private InventoryScreen _inventory = null!;

    // Set in Setup.
    private GameLink _link = null!;
    private EventShow _events = null!;

    public PlayerRig Player => _player;

    /// <summary>Set for a run without a person: the mouse then stays free.</summary>
    public bool IsUnattended { get; set; }

    public override void _Ready()
    {
        _sky = Add(new SkyDome());
        _terrain = Add(new Terrain());
        _forest = Add(new ForestView());
        _logs = Add(new LogViews());
        _boxes = Add(new BoxViews());
        _camp = Add(new CampView());
        _crowd = Add(new CrowdView());
        _player = Add(new PlayerRig());
        _hands = new PlayerHands();
        _player.Camera.AddChild(_hands);
        _use = Add(new PlayerUse());
        _effects = Add(new ShotEffects());
        _sounds = Add(new SoundBank());
        _hud = Add(new HudScreen());
        _screens = Add(new CanvasLayer { Layer = 2 });
        _inventory = new InventoryScreen();
        _screens.AddChild(_inventory);
    }

    /// <summary>Builds the scene from the world the host sent.</summary>
    public void Setup(GameLink link)
    {
        _link = link;
        ClientWorld client = link.Client;
        _terrain.Setup(client);
        _forest.Setup([.. client.Trees.Values]);
        _camp.Setup(client);
        _crowd.Setup(client, _camp);
        _logs.Setup(PlaceOf);
        _player.Setup(link);
        _hands.Setup(_player, link, _effects, _sounds, _hud.Notice);
        _use.Setup(_player, link, Open);
        _hud.Setup(link, _player, _use);
        _inventory.Setup(link, _sounds);
        _events = new EventShow(client, _sounds, _effects, _hud);
        _events.RememberNames();
        foreach (BuildingData building in client.Buildings.Values)
        {
            _camp.Show(building);
        }

        foreach (LogData log in client.Logs.Values)
        {
            _logs.Show(log);
        }

        foreach (LootBoxData box in client.Boxes.Values)
        {
            _boxes.Show(box);
        }

        _crowd.Show(client.Now);
        _sky.Show(client.DayFraction);
    }

    /// <summary>Shows what a message from the host changed. The mirror has taken the message in already.</summary>
    public void Handle(HostMessage message)
    {
        switch (message)
        {
            case ChangesMessage changes:
                Show(changes);
                break;
            case SnapshotMessage snapshot:
                _crowd.Show(snapshot);
                _sky.Show(_link.Client.DayFraction);
                _events.RememberNames();
                break;
            default:
                break;
        }
    }

    private void Show(ChangesMessage changes)
    {
        foreach (BuildingData building in changes.Buildings)
        {
            _camp.Show(building);
        }

        foreach (int id in changes.RemovedBuildings)
        {
            _camp.Remove(id);
        }

        foreach (TreeData tree in changes.Trees)
        {
            _forest.Show(tree);
        }

        foreach (LogData log in changes.Logs)
        {
            _logs.Show(log);
        }

        foreach (int id in changes.RemovedLogs)
        {
            _logs.Remove(id);
        }

        foreach (LootBoxData box in changes.Boxes)
        {
            _boxes.Show(box);
        }

        foreach (int id in changes.RemovedBoxes)
        {
            _boxes.Remove(id);
        }

        foreach (SurvivorData look in changes.Survivors)
        {
            _crowd.Dress(look);
        }

        foreach (EventData happened in changes.Events)
        {
            _events.Show(happened);
        }
    }

    /// <summary>Opens a screen by its name, as a key would.</summary>
    public void OpenWindow(string name)
    {
        if (name == "inventory")
        {
            _inventory.Open();
        }
    }

    public override void _Process(double delta)
    {
        if (_player.HasBody && Input.IsActionJustPressed("inventory"))
        {
            if (_inventory.Visible)
            {
                _inventory.Close();
            }
            else if (!_player.IsHeld)
            {
                _inventory.Open();
            }
        }
        else if (Input.IsActionJustPressed("pause") && _inventory.Visible)
        {
            _inventory.Close();
        }

        _player.IsHeld = _inventory.Visible;
        if (!IsUnattended)
        {
            Input.MouseMode = _player.IsHeld ? Input.MouseModeEnum.Visible : Input.MouseModeEnum.Captured;
        }
    }

    // Opens what the player used: a loot box, another survivor or a building.
    private void Open(TargetBody target)
    {
        if (target.Kind == TargetKind.LootBox)
        {
            _link.Send(new OpenCommand(target.Id, 0));
            _inventory.Open();
        }
    }

    private Transform3D? PlaceOf(int survivorId)
    {
        return survivorId == _link.Client.Self.SurvivorId ? _player.ModelPlace : _crowd.PlaceOf(survivorId);
    }

    private T Add<T>(T node)
        where T : Node
    {
        AddChild(node);
        return node;
    }
}
