namespace KingdomZombies.Core.Simulation;

/// <summary>What the camp has been through so far, counted for the end of the game.</summary>
public sealed class CampTally
{
    /// <summary>The zombies that died, whoever killed them.</summary>
    public int ZombiesKilled { get; set; }

    /// <summary>The survivors the camp buried.</summary>
    public int SurvivorsLost { get; set; }
}
