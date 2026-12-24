using System.Collections.Generic;
using Godot;
using KingdomZombies.Application.Messages;
using KingdomZombies.Application.Mirror;
using KingdomZombies.Core.Camp;
using KingdomZombies.Core.Changes;
using KingdomZombies.Game.Crowd;
using KingdomZombies.Game.Guns;
using KingdomZombies.Game.Hud;
using KingdomZombies.Game.Scenery;
using KingdomZombies.Game.Sound;

namespace KingdomZombies.Game.Play;

/// <summary>Lets the player hear, see and read what happened in the world.</summary>
internal sealed class EventShow
{
    private readonly Dictionary<int, string> _names = [];
    private readonly ClientWorld _client;
    private readonly SoundBank _sounds;
    private readonly ShotEffects _effects;
    private readonly BulletFlights _bullets;
    private readonly HudScreen _hud;
    private readonly CrowdView _crowd;

    public EventShow(ClientWorld client, SoundBank sounds, ShotEffects effects, BulletFlights bullets, HudScreen hud, CrowdView crowd)
    {
        _crowd = crowd;
        _bullets = bullets;
        _client = client;
        _sounds = sounds;
        _effects = effects;
        _hud = hud;
    }

    /// <summary>Remembers the names of the survivors, so the news can still name one who is gone.</summary>
    public void RememberNames()
    {
        foreach (SurvivorData survivor in _client.Survivors.Values)
        {
            _names[survivor.Id] = survivor.Name;
        }
    }

    public void Show(EventData happened)
    {
        Vector3 place = MapSpace.ToScene(happened.X, happened.Z, 1.2f);
        bool isOwn = happened.Subject == _client.Self.SurvivorId;
        switch (happened.Kind)
        {
            case GameEventKind.Shot when !isOwn:
                _sounds.PlayAt("shot_rifle", place, 4f, (float)GD.RandRange(0.92d, 1.05d));
                ShowShot(happened.Subject, place + new Vector3(0f, 0.2f, 0f), MapSpace.ToScene(happened.AimX, happened.AimZ, 1.1f), happened.Value);
                break;
            case GameEventKind.MeleeSwing when !isOwn:
                _sounds.PlayAt("swing", place, -6f);
                break;
            case GameEventKind.ZombieAttack:
                _sounds.PlayAt("groan", place, 2f, (float)GD.RandRange(0.8d, 1.2d));
                break;
            case GameEventKind.ZombieDied:
                _sounds.PlayAt("groan", place, -2f, 0.6f);
                break;
            case GameEventKind.SurvivorHurt when isOwn:
                _hud.Flash();
                _sounds.Play("hurt");
                break;
            case GameEventKind.SurvivorHurt:
                _sounds.PlayAt("hurt", place);
                break;
            case GameEventKind.TreeStruck:
                _sounds.PlayAt("chop", place, 2f, (float)GD.RandRange(0.9d, 1.1d));
                break;
            case GameEventKind.TreeFell:
                _sounds.PlayAt("crash", place, 6f);
                break;
            case GameEventKind.BuildingDamaged:
                _sounds.PlayAt("knock", place, 2f, 0.7f);
                break;
            default:
                Announce(happened, place);
                break;
        }
    }

    private void Announce(EventData happened, Vector3 place)
    {
        string name = _names.GetValueOrDefault(happened.Subject, "A survivor");
        switch (happened.Kind)
        {
            case GameEventKind.SurvivorDied:
                _hud.Tell($"{name} died");
                break;
            case GameEventKind.SurvivorArrived:
                _hud.Tell("A survivor reached the camp");
                _sounds.Play("done", -6f);
                break;
            case GameEventKind.PlayerTookOver:
                _hud.Tell($"A player is now {name}");
                break;
            case GameEventKind.BuildingFinished:
                _hud.Tell($"{BuildingName(happened.Subject)} is finished");
                _sounds.PlayAt("done", place);
                break;
            case GameEventKind.BuildingDestroyed:
                _hud.Tell("A building was destroyed");
                _sounds.PlayAt("crash", place, 4f, 1.3f);
                break;
            case GameEventKind.DayStarted:
                _hud.Tell($"Day {happened.Value} begins");
                break;
            case GameEventKind.NightStarted:
                _hud.Tell("Night falls");
                break;
            case GameEventKind.WaveStarted:
                _hud.Notice($"Zombies are coming: {happened.Value}");
                _hud.Tell($"A wave of {happened.Value} zombies is coming");
                _sounds.Play("horn");
                break;
            case GameEventKind.AlarmRaised:
                _hud.Tell("The alarm bell rings");
                _sounds.Play("bell");
                break;
            case GameEventKind.AlarmStopped:
                _hud.Tell("The alarm is over");
                break;
            case GameEventKind.FoodRanOut:
                _hud.Tell("The camp has run out of food or water");
                break;
            case GameEventKind.CampLost:
                _hud.Notice("The camp is lost");
                break;
            default:
                break;
        }
    }

    // The flash and the case of a shot, from the weapon when the shooter is on the screen and near where they stand
    // when not, and the flight of the bullet when it is a tracer: its speed is the number of the shot.
    private void ShowShot(int shooter, Vector3 near, Vector3 aimed, int tracerSpeed)
    {
        ShownShot? shot = _crowd.Shoot(shooter);
        Vector3 muzzle = shot?.Muzzle ?? near;
        _effects.Shot(muzzle, aimed, shot?.IsQuiet ?? false);
        if (shot is ShownShot seen)
        {
            _effects.Eject(seen.Port, seen.CaseVelocity, seen.Caliber);
        }

        if (tracerSpeed > 0)
        {
            _bullets.Show(muzzle, aimed, tracerSpeed);
        }
    }

    private string BuildingName(int id)
    {
        return _client.Buildings.TryGetValue(id, out BuildingData? building) ? BuildingCatalog.Of(building.Kind).Name : "A building";
    }
}
