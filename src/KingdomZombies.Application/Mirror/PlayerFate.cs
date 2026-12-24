namespace KingdomZombies.Application.Mirror;

/// <summary>Where a player stands in the game: in it, out of it for now, or at its end.</summary>
public enum PlayerFate
{
    /// <summary>The player is a survivor, or has not heard from the host yet.</summary>
    Playing,

    /// <summary>The player joined when every survivor was taken, and waits for one.</summary>
    Waiting,

    /// <summary>The player died and nobody is left to take over, while others still live.</summary>
    Dead,

    /// <summary>The last survivor is dead. The game is over for everyone.</summary>
    CampLost,
}
