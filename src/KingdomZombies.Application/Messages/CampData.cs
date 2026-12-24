namespace KingdomZombies.Application.Messages;

/// <summary>
/// The state of the camp as a whole, with what it has been through: the zombies killed, the survivors buried, and
/// whether the last one is dead.
/// </summary>
public sealed record CampData(
    int MainLevel,
    bool IsAlarmRaised,
    int Beds,
    int Population,
    int WaveWaiting,
    bool IsLost = false,
    int ZombiesKilled = 0,
    int SurvivorsLost = 0);
