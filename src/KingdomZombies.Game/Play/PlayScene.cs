using System;
using System.Linq;
using Godot;
using KingdomZombies.Application.Commands;
using KingdomZombies.Application.Messages;
using KingdomZombies.Application.Mirror;
using KingdomZombies.Core.Camp;
using KingdomZombies.Game.Bags;
using KingdomZombies.Game.CampSite;
using KingdomZombies.Game.Crowd;
using KingdomZombies.Game.Guns;
using KingdomZombies.Game.Hud;
using KingdomZombies.Game.Lan;
using KingdomZombies.Game.Menu;
using KingdomZombies.Game.PlayerBody;
using KingdomZombies.Game.Scenery;
using KingdomZombies.Game.Sound;

namespace KingdomZombies.Game.Play;

/// <summary>The world of one game on this player's screen. It creates the parts and hands each the host's news.</summary>
public sealed partial class PlayScene : Node3D
{
    private (Control Window, Action Close)[] _windows = [];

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
    private BulletFlights _bullets = null!;
    private SoundBank _sounds = null!;
    private BuildGhost _ghost = null!;
    private HudScreen _hud = null!;
    private InventoryScreen _inventory = null!;
    private BuildMenu _buildMenu = null!;
    private BuildingPanel _buildingPanel = null!;
    private SurvivorPanel _survivorPanel = null!;
    private PauseMenu _pause = null!;
    private GameOverScreen _gameOver = null!;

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
        _bullets = Add(new BulletFlights());
        _sounds = Add(new SoundBank());
        _ghost = Add(new BuildGhost());
        _hud = Add(new HudScreen());
        CanvasLayer screens = Add(new CanvasLayer { Layer = 2 });
        _inventory = AddTo(screens, new InventoryScreen());
        _buildMenu = AddTo(screens, new BuildMenu());
        _buildingPanel = AddTo(screens, new BuildingPanel());
        _survivorPanel = AddTo(screens, new SurvivorPanel());
        _pause = AddTo(screens, new PauseMenu());
        _gameOver = AddTo(screens, new GameOverScreen());
        _windows = [(_inventory, _inventory.Close), (_buildMenu, _buildMenu.Close), (_buildingPanel, _buildingPanel.Close), (_survivorPanel, _survivorPanel.Close), (_pause, _pause.Close)];
    }

    /// <summary>Builds the scene from the world the host sent. The second argument is what to call when the player leaves.</summary>
    public void Setup(GameLink link, Action leave)
    {
        _link = link;
        ClientWorld client = link.Client;
        _terrain.Setup(client);
        _forest.Setup([.. client.Trees.Values]);
        _camp.Setup(client);
        _crowd.Setup(client, _camp);
        _logs.Setup(PlaceOf);
        _player.Setup(link, _camp);
        _effects.Setup(_sounds);
        _bullets.Setup(link, _effects);
        _hands.Setup(_player, link, _effects, _bullets, _sounds, _hud.Notice);
        _use.Setup(_player, link, Open);
        _ghost.Setup(link, _player);
        _hud.Setup(link, _player, _use, _hands);
        _inventory.Setup(link, _sounds);
        _buildMenu.Setup(link, Build);
        _buildingPanel.Setup(link, Climb);
        _survivorPanel.Setup(link, ManageGear);
        _pause.Setup(leave);
        _gameOver.Setup(link, leave);
        _events = new EventShow(client, _sounds, _effects, _bullets, _hud, _crowd);
        _events.RememberNames();
        Show(client.Buildings.Values.ToArray(), client.Logs.Values.ToArray(), client.Boxes.Values.ToArray());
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

    /// <summary>Opens a screen by its name, as a key would.</summary>
    public void OpenWindow(string name)
    {
        if (name == "inventory")
        {
            _inventory.Open();
        }
        else if (name == "build")
        {
            _buildMenu.Open();
        }
        else if (name == "pause")
        {
            _pause.Open();
        }
        else if (name == "building")
        {
            _buildingPanel.Open(_link.Client.Buildings.Values.First(building => building.Kind == BuildingKind.CampCenter).Id);
        }
        else if (name == "survivor")
        {
            _survivorPanel.Open(_link.Client.Survivors.Values.First(survivor => survivor.PlayerId == 0).Id);
        }
        else if (name == "ghost")
        {
            _ghost.Begin(BuildingKind.LumberCamp);
        }
    }

    public override void _Process(double delta)
    {
        bool isAnyOpen = _windows.Any(entry => entry.Window.Visible);
        if (Input.IsActionJustPressed("pause"))
        {
            if (isAnyOpen)
            {
                CloseAll();
            }
            else if (_ghost.IsActive)
            {
                _ghost.Stop();
            }
            else
            {
                _pause.Open();
            }
        }
        else if (_player.HasBody && Input.IsActionJustPressed("inventory"))
        {
            Toggle(_inventory, _inventory.Open);
        }
        else if (_player.HasBody && Input.IsActionJustPressed("build_menu"))
        {
            _ghost.Stop();
            Toggle(_buildMenu, _buildMenu.Open);
        }

        bool isOut = _link.Client.Fate != PlayerFate.Playing;
        if (isOut)
        {
            StepOut();
        }

        _player.IsHeld = isOut || _windows.Any(entry => entry.Window.Visible);
        _player.IsBuilding = _ghost.IsActive;
        if (_ghost.IsActive)
        {
            _hud.Notice(ProblemText(_ghost.Problem));
        }

        if (!IsUnattended)
        {
            Input.MouseMode = _player.IsHeld ? Input.MouseModeEnum.Visible : Input.MouseModeEnum.Captured;
        }
    }

    private static string ProblemText(PlacementProblem problem)
    {
        return problem switch
        {
            PlacementProblem.None => "Left click builds here.  R turns.  Right click ends.",
            PlacementProblem.GroundTaken => "Something is in the way here",
            PlacementProblem.OutsideTheMap => "This is outside the map",
            PlacementProblem.CannotAfford => "The stash does not hold what this costs",
            PlacementProblem.MainLevelTooLow => "The camp center has to be upgraded first",
            _ => "This cannot be built here",
        };
    }

    private static T AddTo<T>(Node parent, T node)
        where T : Node
    {
        parent.AddChild(node);
        return node;
    }

    private void Show(ChangesMessage changes)
    {
        Show(changes.Buildings, changes.Logs, changes.Boxes);
        foreach (int id in changes.RemovedBuildings)
        {
            _camp.Remove(id);
        }

        foreach (TreeData tree in changes.Trees)
        {
            _forest.Show(tree);
        }

        foreach (int id in changes.RemovedLogs)
        {
            _logs.Remove(id);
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

    private void Show(System.Collections.Generic.IReadOnlyList<BuildingData> buildings, System.Collections.Generic.IReadOnlyList<LogData> logs, System.Collections.Generic.IReadOnlyList<LootBoxData> boxes)
    {
        foreach (BuildingData building in buildings)
        {
            _camp.Show(building);
        }

        foreach (LogData log in logs)
        {
            _logs.Show(log);
        }

        foreach (LootBoxData box in boxes)
        {
            _boxes.Show(box);
        }
    }

    // Closes whatever is open, and opens the window when it was not the one open.
    private void Toggle(Control window, Action open)
    {
        bool wasOpen = window.Visible;
        CloseAll();
        if (!wasOpen)
        {
            open();
        }
    }

    private void CloseAll()
    {
        foreach ((Control window, Action close) in _windows)
        {
            if (window.Visible)
            {
                close();
            }
        }
    }

    // A player without a survivor to be has no use for the screens of the gear and the camp.
    private void StepOut()
    {
        _ghost.Stop();
        foreach ((Control window, Action close) in _windows)
        {
            if (window.Visible && window != _pause)
            {
                close();
            }
        }
    }

    // Opens what the player used: a loot box, another survivor or a building.
    private void Open(TargetBody target)
    {
        CloseAll();
        switch (target.Kind)
        {
            case TargetKind.LootBox:
                _link.Send(new OpenCommand(target.Id, 0));
                _inventory.Open();
                break;
            case TargetKind.Survivor when _link.Client.Survivors.TryGetValue(target.Id, out SurvivorData? survivor) && survivor.PlayerId == 0:
                _survivorPanel.Open(target.Id);
                break;
            case TargetKind.Building:
                _buildingPanel.Open(target.Id);
                break;
            default:
                break;
        }
    }

    private void Build(BuildingKind kind)
    {
        CloseAll();
        _ghost.Begin(kind);
    }

    private void ManageGear(int survivorId)
    {
        _link.Send(new OpenCommand(0, survivorId));
        _inventory.Open();
    }

    // Puts the player on the platform of a tower, or back on the ground beside it when they stand on it.
    private void Climb(int buildingId)
    {
        if (!_link.Client.Buildings.TryGetValue(buildingId, out BuildingData? tower))
        {
            return;
        }

        Vector3 foot = MapSpace.CenterOf(tower.X, tower.Z, 1, 1);
        float height = _camp.GuardHeightAt(foot);
        bool isUp = _player.GlobalPosition.Y > height * 0.5f;
        _player.GlobalPosition = isUp ? foot + new Vector3(0f, 0.1f, 2.2f) : foot + new Vector3(0f, height + 0.2f, 0f);
        _player.Velocity = Vector3.Zero;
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
