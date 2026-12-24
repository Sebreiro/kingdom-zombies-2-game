using System;
using System.Collections.Generic;
using KingdomZombies.Core.Changes;
using KingdomZombies.Core.Geometry;
using KingdomZombies.Core.Randomness;
using KingdomZombies.Core.Simulation;
using KingdomZombies.Core.Terrain;

namespace KingdomZombies.Core.Horde;

/// <summary>
/// Sends the night waves. The first night is quiet. From the second night on, a wave comes every night out of one
/// or more directions, larger each night, with harder kinds of zombie among it as the nights go by.
/// </summary>
public sealed class WaveDirector
{
    /// <summary>The first day whose night brings a wave.</summary>
    public const int FirstWaveDay = 2;

    private const int MostZombies = 220;
    private const float SpawnShareOfNight = 0.5f;
    private const float NearestSpawn = 70f;
    private const float FurthestSpawn = 95f;
    private const int GroupSize = 3;

    private readonly Queue<ZombieKind> _waiting = new();
    private readonly List<float> _fronts = [];
    private int _plannedDay;
    private float _untilGroup;
    private float _groupSeconds;

    /// <summary>How many zombies of tonight's wave have yet to arrive.</summary>
    public int Waiting => _waiting.Count;

    /// <summary>Returns how many zombies the wave of a day's night has, for a number of players.</summary>
    public static int SizeOf(int day, int players)
    {
        int wave = day - FirstWaveDay + 1;
        if (wave < 1)
        {
            return 0;
        }

        float size = (8 + (6 * (wave - 1))) * (1f + (0.35f * Math.Max(0, players - 1)));
        return Math.Min(MostZombies, (int)size);
    }

    public void Step(GameWorld world, float seconds)
    {
        if (!world.Clock.IsNight || world.Clock.Day < FirstWaveDay)
        {
            return;
        }

        if (_plannedDay != world.Clock.Day)
        {
            Plan(world);
        }

        _untilGroup -= seconds;
        if (_waiting.Count == 0 || _untilGroup > 0f)
        {
            return;
        }

        _untilGroup = _groupSeconds;
        float front = world.Random.Pick(_fronts);
        for (int index = 0; index < GroupSize && _waiting.Count > 0; index++)
        {
            Spawn(world, _waiting.Dequeue(), front);
        }
    }

    private void Plan(GameWorld world)
    {
        _plannedDay = world.Clock.Day;
        int wave = world.Clock.Day - FirstWaveDay + 1;
        int size = SizeOf(world.Clock.Day, world.Players.Count);
        _waiting.Clear();
        for (int index = 0; index < size; index++)
        {
            _waiting.Enqueue(PickKind(world.Random, wave));
        }

        _fronts.Clear();
        int fronts = Math.Min(4, 1 + (wave / 3));
        for (int index = 0; index < fronts; index++)
        {
            _fronts.Add(world.Random.Range(0f, MathF.Tau));
        }

        float nightSeconds = Daylight.DayClock.DayLength * (1f - Daylight.DayClock.Dusk);
        _groupSeconds = nightSeconds * SpawnShareOfNight / Math.Max(1f, size / (float)GroupSize);
        _untilGroup = 0f;
        world.Changes.Happened(GameEventKind.WaveStarted, world.Camp.Main.Center, value: size);
    }

    private static ZombieKind PickKind(SeededRandom random, int wave)
    {
        int runner = wave < 2 ? 0 : Math.Min(60, 15 + (5 * wave));
        int brute = wave < 4 ? 0 : Math.Min(20, 4 + (2 * (wave - 4)));
        int armored = wave < 5 ? 0 : Math.Min(30, 6 + (3 * (wave - 5)));
        int roll = random.NextInt(100 + runner + brute + armored);
        if (roll < 100)
        {
            return ZombieKind.Walker;
        }

        roll -= 100;
        if (roll < runner)
        {
            return ZombieKind.Runner;
        }

        return roll - runner < brute ? ZombieKind.Brute : ZombieKind.Armored;
    }

    private static void Spawn(GameWorld world, ZombieKind kind, float front)
    {
        for (int attempt = 0; attempt < 12; attempt++)
        {
            float angle = front + world.Random.Range(-0.3f, 0.3f);
            MapPoint position = world.Camp.Main.Center
                + (MapPoint.FromAngle(angle) * world.Random.Range(NearestSpawn, FurthestSpawn));
            if (world.Map.IsOpenTo(GridCell.At(position), Walker.Zombie))
            {
                world.Horde.Spawn(world.Ids, kind, position, isWaveBorn: true);
                return;
            }
        }
    }
}
