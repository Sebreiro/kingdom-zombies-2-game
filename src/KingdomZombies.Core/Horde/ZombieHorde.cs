using System;
using System.Collections.Generic;
using System.Linq;
using KingdomZombies.Core.Ballistics;
using KingdomZombies.Core.Changes;
using KingdomZombies.Core.Geometry;
using KingdomZombies.Core.Health;
using KingdomZombies.Core.Items;
using KingdomZombies.Core.Simulation;
using KingdomZombies.Core.Terrain;

namespace KingdomZombies.Core.Horde;

/// <summary>Every zombie of the world: the ones a night wave brought and the ones that live in the ruins.</summary>
public sealed class ZombieHorde
{
    private const float LureSeconds = 15f;
    private const float FieldSeconds = 1f;
    private const float DaylightShare = 0.05f;
    private const float TrapWear = 3f;
    private const float BodyRadius = 0.7f;

    private readonly Dictionary<int, Zombie> _zombies = [];
    private readonly Dictionary<int, List<Zombie>> _byCell = [];
    private readonly List<Zombie> _stepping = [];
    private FlowField? _field;
    private float _fieldAge;

    public IReadOnlyCollection<Zombie> All => _zombies.Values;

    public int Count => _zombies.Count;

    public Zombie Spawn(IdSource ids, ZombieKind kind, MapPoint position, bool isWaveBorn)
    {
        Zombie zombie = new(ids.Next(), kind, position, isWaveBorn);
        _zombies.Add(zombie.Id, zombie);
        return zombie;
    }

    public Zombie? Find(int id)
    {
        return _zombies.GetValueOrDefault(id);
    }

    /// <summary>Returns the nearest zombie within a distance of a point, or null.</summary>
    public Zombie? Nearest(MapPoint point, float radius)
    {
        Zombie? best = null;
        float bestDistance = radius;
        foreach (Zombie zombie in _zombies.Values)
        {
            float distance = zombie.Position.DistanceTo(point);
            if (distance <= bestDistance)
            {
                best = zombie;
                bestDistance = distance;
            }
        }

        return best;
    }

    /// <summary>Draws every zombie that can hear a noise toward it.</summary>
    public void Hear(MapPoint position, float radius)
    {
        foreach (Zombie zombie in _zombies.Values)
        {
            if (zombie.Position.DistanceTo(position) <= radius)
            {
                zombie.LureTo = position;
                zombie.LureSeconds = LureSeconds;
            }
        }
    }

    /// <summary>Lands a round on a zombie at the speed it still has, and returns what it did.</summary>
    public ShotOutcome Shoot(GameWorld world, Zombie zombie, AmmoSpec ammo, float speed, BodyPart part)
    {
        ArmorSpec? armor = zombie.Spec.Armor is { } worn && worn.Covers.Contains(part) ? worn : null;
        ShotOutcome outcome = Impact.Resolve(ammo, speed, armor, zombie.ArmorLeft, world.Random);
        if (armor is not null)
        {
            zombie.ArmorLeft = Math.Max(0f, zombie.ArmorLeft - outcome.ArmorWear);
        }

        Wound(world, zombie, outcome.Damage, part);
        return outcome;
    }

    /// <summary>Takes health from a zombie for a hit on a body part. A zombie without health is gone.</summary>
    public void Wound(GameWorld world, Zombie zombie, float damage, BodyPart part = BodyPart.Thorax)
    {
        float factor = part switch
        {
            BodyPart.Head => zombie.Spec.HeadFactor,
            BodyPart.Thorax => 1f,
            BodyPart.Stomach => 0.85f,
            _ => 0.5f,
        };
        zombie.Health -= damage * factor;
        if (zombie.Health <= 0f && _zombies.Remove(zombie.Id))
        {
            world.Tally.ZombiesKilled++;
            world.Changes.Happened(GameEventKind.ZombieDied, zombie.Position, zombie.Id, (int)zombie.Kind);
        }
    }

    public void Step(GameWorld world, float seconds)
    {
        if (_zombies.Count == 0)
        {
            return;
        }

        RefreshField(world, seconds);
        _stepping.Clear();
        _stepping.AddRange(_zombies.Values);
        foreach (Zombie zombie in _stepping)
        {
            if (zombie.IsAlive)
            {
                ZombieMind.Step(world, zombie, _field, seconds);
                Suffer(world, zombie, seconds);
            }
        }

        Separate();
    }

    private void RefreshField(GameWorld world, float seconds)
    {
        _fieldAge += seconds;
        bool isStale = _field is null || (_field.MapVersion != world.Map.Version && _fieldAge >= FieldSeconds);
        if (isStale && _zombies.Values.Any(zombie => zombie.IsWaveBorn))
        {
            _field = FlowField.Build(world.Map, world.Camp.Main.Cells(), world.Camp.BreakPrice);
            _fieldAge = 0f;
        }
    }

    // Daylight kills a zombie of the night, and a trap hurts whatever stands on it.
    private void Suffer(GameWorld world, Zombie zombie, float seconds)
    {
        if (zombie.IsWaveBorn && !world.Clock.IsNight)
        {
            Wound(world, zombie, zombie.Spec.Health * DaylightShare * seconds);
        }

        var cell = GridCell.At(zombie.Position);
        if (world.Map.UseAt(cell) == CellUse.Trap && world.Camp.Find(world.Map.OwnerAt(cell)) is { IsBuilt: true } trap)
        {
            Wound(world, zombie, trap.Stats.Effect * seconds);
            world.Camp.Damage(trap, TrapWear * seconds);
        }
    }

    // Pushes zombies that stand in each other apart, so a horde spreads along a wall.
    private void Separate()
    {
        foreach (List<Zombie> bucket in _byCell.Values)
        {
            bucket.Clear();
        }

        foreach (Zombie zombie in _zombies.Values)
        {
            int key = WorldMap.IndexOf(GridCell.At(zombie.Position));
            if (!_byCell.TryGetValue(key, out List<Zombie>? bucket))
            {
                bucket = [];
                _byCell.Add(key, bucket);
            }

            bucket.Add(zombie);
        }

        foreach (List<Zombie> bucket in _byCell.Values)
        {
            for (int first = 0; first < bucket.Count; first++)
            {
                for (int second = first + 1; second < bucket.Count; second++)
                {
                    PushApart(bucket[first], bucket[second]);
                }
            }
        }
    }

    private static void PushApart(Zombie first, Zombie second)
    {
        MapPoint between = second.Position - first.Position;
        float distance = between.Length;
        if (distance >= BodyRadius)
        {
            return;
        }

        MapPoint direction = distance < 0.01f
            ? MapPoint.FromAngle(first.Id * 2.4f)
            : between.Normalized();
        MapPoint push = direction * ((BodyRadius - distance) / 2f);
        first.Position -= push;
        second.Position += push;
    }
}
