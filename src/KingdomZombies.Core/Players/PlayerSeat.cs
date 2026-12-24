using KingdomZombies.Core.Ballistics;

namespace KingdomZombies.Core.Players;

/// <summary>One player in the game and the survivor they are now. Without a living survivor to be, they wait.</summary>
public sealed class PlayerSeat
{
    public PlayerSeat(int id, string name)
    {
        Id = id;
        Name = name;
    }

    public int Id { get; }

    public string Name { get; }

    /// <summary>The survivor the player is, or zero while they wait for one.</summary>
    public int SurvivorId { get; set; }

    /// <summary>The loot box, the survivor or the stash the player has open, for the items they may reach.</summary>
    public int OpenBoxId { get; set; }

    public int OpenSurvivorId { get; set; }

    /// <summary>The zombies the player killed, with a round or a blow.</summary>
    public int Kills { get; set; }

    /// <summary>Whether the player has had the starter kit. It is given once, with their first survivor.</summary>
    public bool HasKit { get; set; }

    /// <summary>The rounds the player has fired that have not landed yet.</summary>
    public RoundsInFlight Flights { get; } = new();
}
