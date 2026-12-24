namespace KingdomZombies.Game.Scenery;

/// <summary>The collision layers of the game.</summary>
internal static class Layers
{
    /// <summary>What stops a walking player and a bullet: the ground, rocks, trunks, ruins and buildings.</summary>
    public const uint Solid = 1;

    /// <summary>Zombies: a bullet and a swing land on them, a player walks through.</summary>
    public const uint Zombies = 2;

    /// <summary>Things a player can use but not bump into: logs, loot boxes and other survivors.</summary>
    public const uint Usable = 4;

    public const uint Player = 8;

    /// <summary>What lies low on the ground: a swing lands on it, a walker and a bullet pass over. A spike trap.</summary>
    public const uint Low = 16;
}
