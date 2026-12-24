using System.Collections.Generic;
using KingdomZombies.Core.Health;
using KingdomZombies.Core.Items;

namespace KingdomZombies.Core.Horde;

/// <summary>The numbers of one kind of zombie.</summary>
public sealed record ZombieSpec
{
    private static readonly Dictionary<ZombieKind, ZombieSpec> _specs = new()
    {
        [ZombieKind.Walker] = new ZombieSpec { Health = 100f, Speed = 1.6f, Damage = 14f, AttackSeconds = 1.2f, StructureDamage = 12f, Scale = 1f },
        [ZombieKind.Runner] = new ZombieSpec { Health = 70f, Speed = 4.4f, Damage = 11f, AttackSeconds = 0.8f, StructureDamage = 8f, Scale = 0.95f },
        [ZombieKind.Brute] = new ZombieSpec { Health = 420f, Speed = 1.4f, Damage = 32f, AttackSeconds = 1.6f, StructureDamage = 55f, HeadFactor = 2.5f, Scale = 1.3f },
        [ZombieKind.Armored] = new ZombieSpec
        {
            Health = 160f,
            Speed = 1.5f,
            Damage = 18f,
            AttackSeconds = 1.2f,
            StructureDamage = 18f,
            Scale = 1.05f,
            Armor = new ArmorSpec { ArmorClass = 4, Durability = 70f, Covers = [BodyPart.Thorax, BodyPart.Stomach] },
        },
    };

    public required float Health { get; init; }

    /// <summary>Metres a second.</summary>
    public required float Speed { get; init; }

    /// <summary>The harm of one blow to a survivor.</summary>
    public required float Damage { get; init; }

    public required float AttackSeconds { get; init; }

    /// <summary>The harm of one blow to a wall or a building.</summary>
    public required float StructureDamage { get; init; }

    public float Reach { get; init; } = 1.5f;

    /// <summary>How many times worse a hit to the head is.</summary>
    public float HeadFactor { get; init; } = 5f;

    /// <summary>How large the model is drawn.</summary>
    public float Scale { get; init; } = 1f;

    public ArmorSpec? Armor { get; init; }

    public static ZombieSpec Of(ZombieKind kind)
    {
        return _specs[kind];
    }
}
