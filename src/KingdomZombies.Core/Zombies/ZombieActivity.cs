namespace KingdomZombies.Core.Zombies;

/// <summary>What a zombie is doing. The engine layer picks the animation of the zombie from it.</summary>
public enum ZombieActivity
{
    /// <summary>Standing where it appeared.</summary>
    Idle,

    /// <summary>Walking to the barricade.</summary>
    Walking,

    /// <summary>Standing in front of the barricade and striking it.</summary>
    Attacking,
}
