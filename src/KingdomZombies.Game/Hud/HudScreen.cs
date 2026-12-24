using System;
using System.Collections.Generic;
using System.Globalization;
using Godot;
using KingdomZombies.Application.Messages;
using KingdomZombies.Application.Mirror;
using KingdomZombies.Core.Items;
using KingdomZombies.Core.Items.Catalog;
using KingdomZombies.Core.Weapons;
using KingdomZombies.Game.Lan;
using KingdomZombies.Game.PlayerBody;

namespace KingdomZombies.Game.Hud;

/// <summary>What is always on the screen while playing: the time, the stock of the camp, the body, the weapon and the news.</summary>
public sealed partial class HudScreen : CanvasLayer
{
    private const float NoticeSeconds = 2.5f;
    private const float LineSeconds = 9f;
    private const int MostLines = 6;

    private readonly List<(string Text, float Left)> _lines = [];
    private float _noticeLeft;
    private float _hurt;

    // Set in _Ready.
    private Label _clock = null!;
    private Label _stock = null!;
    private Label _weapon = null!;
    private Label _prompt = null!;
    private Label _notice = null!;
    private Label _feed = null!;
    private Label _needs = null!;
    private HealthPanel _health = null!;
    private ProgressBar _stamina = null!;
    private ColorRect _dot = null!;
    private ColorRect _pain = null!;

    // Set in Setup.
    private GameLink _link = null!;
    private PlayerRig _rig = null!;
    private PlayerUse _use = null!;
    private PlayerHands _hands = null!;

    public override void _Ready()
    {
        _pain = new ColorRect { Color = new Color(0.7f, 0f, 0f, 0f), MouseFilter = Control.MouseFilterEnum.Ignore };
        _pain.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        AddChild(_pain);
        _clock = Add(HudText.Make(22, Control.LayoutPreset.CenterTop, new Vector2(0f, 10f), HorizontalAlignment.Center));
        _stock = Add(HudText.Make(17, Control.LayoutPreset.TopLeft, new Vector2(14f, 10f)));
        _feed = Add(HudText.Make(17, Control.LayoutPreset.TopLeft, new Vector2(14f, 70f)));
        _weapon = Add(HudText.Make(22, Control.LayoutPreset.BottomRight, new Vector2(-16f, -14f), HorizontalAlignment.Right));
        _prompt = Add(HudText.Make(20, Control.LayoutPreset.Center, new Vector2(0f, 90f), HorizontalAlignment.Center));
        _notice = Add(HudText.Make(24, Control.LayoutPreset.Center, new Vector2(0f, -140f), HorizontalAlignment.Center));
        _needs = Add(HudText.Make(16, Control.LayoutPreset.BottomLeft, new Vector2(140f, -14f)));
        _health = new HealthPanel();
        _health.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.BottomLeft);
        _health.Position = new Vector2(14f, -190f);
        AddChild(_health);
        _stamina = new ProgressBar { MaxValue = PlayerRig.MostStamina, ShowPercentage = false, CustomMinimumSize = new Vector2(260f, 8f), MouseFilter = Control.MouseFilterEnum.Ignore };
        _stamina.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.CenterBottom);
        _stamina.Position = new Vector2(-130f, -22f);
        AddChild(_stamina);
        _dot = new ColorRect { Color = new Color(1f, 1f, 1f, 0.8f), Size = new Vector2(4f, 4f), MouseFilter = Control.MouseFilterEnum.Ignore };
        _dot.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.Center);
        _dot.Position = new Vector2(-2f, -2f);
        AddChild(_dot);
    }

    public void Setup(GameLink link, PlayerRig rig, PlayerUse use, PlayerHands hands)
    {
        _link = link;
        _rig = rig;
        _use = use;
        _hands = hands;
    }

    /// <summary>Tells the player something in the middle of the screen for a moment.</summary>
    public void Notice(string text)
    {
        _notice.Text = text;
        _noticeLeft = NoticeSeconds;
    }

    /// <summary>Adds a line to the news at the side of the screen.</summary>
    public void Tell(string line)
    {
        _lines.Add((line, LineSeconds));
        if (_lines.Count > MostLines)
        {
            _lines.RemoveAt(0);
        }
    }

    /// <summary>Flashes the screen red, as when the player is hurt.</summary>
    public void Flash()
    {
        _hurt = 0.45f;
    }

    public override void _Process(double delta)
    {
        float seconds = (float)delta;
        ClientWorld client = _link.Client;
        float hour = (5f + (client.DayFraction * 24f)) % 24f;
        string wave = client.Camp.WaveWaiting > 0 ? "\nZOMBIES ARE COMING" : client.Camp.IsAlarmRaised ? "\nALARM" : "";
        _clock.Text = string.Create(CultureInfo.InvariantCulture, $"Day {client.Day}   {(int)hour:00}:{(int)(hour % 1f * 60f):00}   {(client.IsNight ? "Night" : "Day")}{wave}");
        _stock.Text = $"Wood {client.StashCount(ItemIds.Wood)}   Scrap {client.StashCount(ItemIds.Scrap)}   Cloth {client.StashCount(ItemIds.Cloth)}   Parts {client.StashCount(ItemIds.Parts)}   Food {client.StashCount(ItemIds.Food)}   Water {client.StashCount(ItemIds.Water)}\n"
            + $"Survivors {client.Camp.Population} of {client.Camp.Beds} beds   Camp level {client.Camp.MainLevel}";
        _prompt.Text = _rig.HasBody ? _use.Prompt : "";
        _weapon.Text = WeaponLine(client.Held, _hands.Zero);
        HealthData health = client.Self.Health;
        _health.Show(health);
        _needs.Text = $"Energy {health.Energy:0}   Water {health.Water:0}" + (health.IsInPain ? "   IN PAIN" : "");
        _stamina.Value = _rig.Stamina;
        _dot.Visible = !_rig.IsAiming && _rig.HasBody;
        _noticeLeft -= seconds;
        _notice.Visible = _noticeLeft > 0f;
        _hurt = Math.Max(0f, _hurt - seconds);

        // A hit flashes red; pain that no painkiller dulls keeps a red pulse on the view.
        float ache = health.IsInPain ? 0.1f + (0.05f * MathF.Sin(Time.GetTicksMsec() * 0.004f)) : 0f;
        _pain.Color = new Color(0.7f, 0f, 0f, Math.Max(_hurt * 0.6f, ache));
        for (int index = _lines.Count - 1; index >= 0; index--)
        {
            _lines[index] = (_lines[index].Text, _lines[index].Left - seconds);
            if (_lines[index].Left <= 0f)
            {
                _lines.RemoveAt(index);
            }
        }

        _feed.Text = string.Join('\n', _lines.ConvertAll(line => line.Text));
    }

    private static string WeaponLine(Item? held, float? zero)
    {
        if (held is null)
        {
            return "Bare hands";
        }

        if (held.Template.Weapon is null)
        {
            return held.Template.Name;
        }

        Item? magazine = WeaponAssembly.MagazineOf(held);
        string rounds = magazine is null ? "no magazine" : $"{magazine.Rounds.Count} / {magazine.Template.Magazine?.Capacity}";
        string state = held.IsJammed ? "JAMMED" : held.Chambered is null ? "chamber empty" : held.Chambered.Name;
        return $"{held.Template.Name}   {WeaponHandling.FireModeOf(held)}\n{rounds}   {state}\nSights {zero ?? 0f:0} m   Condition {held.Durability:0}%";
    }

    private T Add<T>(T control)
        where T : Control
    {
        AddChild(control);
        return control;
    }
}
