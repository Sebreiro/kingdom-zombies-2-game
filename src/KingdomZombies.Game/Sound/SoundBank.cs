using System;
using System.Collections.Generic;
using Godot;

namespace KingdomZombies.Game.Sound;

/// <summary>Holds the sounds of the game by name and plays them, at a place in the world or in the player's ears.</summary>
public sealed partial class SoundBank : Node
{
    private readonly Dictionary<string, AudioStreamWav> _sounds = new(StringComparer.Ordinal);

    public override void _Ready()
    {
        _sounds["shot_rifle"] = SoundMaker.Burst(0.45f, 11f, 0.75f, 85f, 0.45f);
        _sounds["shot_pistol"] = SoundMaker.Burst(0.28f, 17f, 0.85f, 130f, 0.35f);
        _sounds["shot_quiet"] = SoundMaker.Burst(0.14f, 30f, 0.35f, 200f, 0.2f);
        _sounds["click"] = SoundMaker.Burst(0.04f, 90f, 0.9f, 900f, 0.4f);
        _sounds["chop"] = SoundMaker.Burst(0.18f, 24f, 0.3f, 170f, 0.6f);
        _sounds["knock"] = SoundMaker.Burst(0.12f, 34f, 0.5f, 320f, 0.55f);
        _sounds["hit"] = SoundMaker.Burst(0.16f, 26f, 0.12f, 95f, 0.7f);
        _sounds["crash"] = SoundMaker.Burst(1.5f, 2.6f, 0.2f, 45f, 0.35f);
        _sounds["step"] = SoundMaker.Burst(0.07f, 50f, 0.1f, 70f, 0.5f);
        _sounds["mag_out"] = SoundMaker.Burst(0.11f, 38f, 0.7f, 430f, 0.45f);
        _sounds["mag_in"] = SoundMaker.Burst(0.13f, 34f, 0.75f, 260f, 0.55f);
        _sounds["rack"] = SoundMaker.Burst(0.1f, 40f, 0.9f, 620f, 0.35f);
        _sounds["case"] = SoundMaker.Tone(0.22f, 24f, 0f, 3300f, 4700f);
        _sounds["cloth"] = SoundMaker.Whoosh(0.16f, 0.35f);
        _sounds["swing"] = SoundMaker.Whoosh(0.28f, 0.2f);
        _sounds["groan"] = SoundMaker.Tone(0.9f, 2.2f, 0.06f, 78f, 117f);
        _sounds["hurt"] = SoundMaker.Tone(0.3f, 9f, 0.1f, 210f);
        _sounds["bell"] = SoundMaker.Tone(1.4f, 3f, 0f, 880f, 1318f);
        _sounds["horn"] = SoundMaker.Tone(2.6f, 1.1f, 0.01f, 55f, 82.5f);
        _sounds["done"] = SoundMaker.Tone(0.5f, 6f, 0f, 523f, 784f);
    }

    /// <summary>Plays a sound at a place in the world.</summary>
    public void PlayAt(string name, Vector3 place, float volumeDb = 0f, float pitch = 1f)
    {
        if (!_sounds.TryGetValue(name, out AudioStreamWav? sound))
        {
            return;
        }

        AudioStreamPlayer3D player = new() { Stream = sound, VolumeDb = volumeDb, PitchScale = pitch, UnitSize = 14f, MaxDistance = 320f };
        AddChild(player);
        player.GlobalPosition = place;
        player.Finished += player.QueueFree;
        player.Play();
    }

    /// <summary>Plays a sound in the player's ears, wherever they stand.</summary>
    public void Play(string name, float volumeDb = 0f, float pitch = 1f)
    {
        if (!_sounds.TryGetValue(name, out AudioStreamWav? sound))
        {
            return;
        }

        AudioStreamPlayer player = new() { Stream = sound, VolumeDb = volumeDb, PitchScale = pitch };
        AddChild(player);
        player.Finished += player.QueueFree;
        player.Play();
    }
}
