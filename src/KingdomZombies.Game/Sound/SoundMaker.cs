using System;
using Godot;

namespace KingdomZombies.Game.Sound;

/// <summary>Makes the sounds of the game from noise and tones, so the game needs no sound files.</summary>
internal static class SoundMaker
{
    public const int Rate = 22050;

    /// <summary>Noise that dies away, with a low thump under it: a shot, a blow, a crash.</summary>
    public static AudioStreamWav Burst(float seconds, float decay, float smoothing, float thumpHertz, float thumpShare)
    {
        RandomNumberGenerator random = new() { Seed = (ulong)(seconds * 1000f) + (ulong)thumpHertz };
        float[] samples = new float[(int)(seconds * Rate)];
        float smooth = 0f;
        for (int index = 0; index < samples.Length; index++)
        {
            float time = index / (float)Rate;
            smooth += ((random.Randf() * 2f) - 1f - smooth) * smoothing;
            float thump = MathF.Sin(MathF.Tau * thumpHertz * time * (1f - (time * 0.8f / seconds)));
            samples[index] = ((smooth * (1f - thumpShare)) + (thump * thumpShare)) * MathF.Exp(-time * decay);
        }

        return ToStream(samples);
    }

    /// <summary>One or more tones together that swell and die away: a bell, a horn, a groan.</summary>
    public static AudioStreamWav Tone(float seconds, float decay, float wobble, params float[] hertz)
    {
        float[] samples = new float[(int)(seconds * Rate)];
        for (int index = 0; index < samples.Length; index++)
        {
            float time = index / (float)Rate;
            float bend = 1f + (wobble * MathF.Sin(MathF.Tau * 5f * time));
            float sum = 0f;
            foreach (float tone in hertz)
            {
                sum += MathF.Sin(MathF.Tau * tone * bend * time) + (0.35f * MathF.Sin(MathF.Tau * tone * 2f * bend * time));
            }

            float attack = MathF.Min(1f, time * 30f);
            samples[index] = sum / hertz.Length * 0.6f * attack * MathF.Exp(-time * decay);
        }

        return ToStream(samples);
    }

    /// <summary>Noise that swells and fades: a swing through the air, a rustle.</summary>
    public static AudioStreamWav Whoosh(float seconds, float smoothing)
    {
        RandomNumberGenerator random = new() { Seed = 77 };
        float[] samples = new float[(int)(seconds * Rate)];
        float smooth = 0f;
        for (int index = 0; index < samples.Length; index++)
        {
            smooth += ((random.Randf() * 2f) - 1f - smooth) * smoothing;
            samples[index] = smooth * MathF.Sin(MathF.PI * index / samples.Length) * 1.6f;
        }

        return ToStream(samples);
    }

    private static AudioStreamWav ToStream(float[] samples)
    {
        byte[] data = new byte[samples.Length * 2];
        for (int index = 0; index < samples.Length; index++)
        {
            short value = (short)(Math.Clamp(samples[index], -1f, 1f) * short.MaxValue);
            data[index * 2] = (byte)(value & 0xff);
            data[(index * 2) + 1] = (byte)((value >> 8) & 0xff);
        }

        return new AudioStreamWav { Format = AudioStreamWav.FormatEnum.Format16Bits, MixRate = Rate, Data = data };
    }
}
