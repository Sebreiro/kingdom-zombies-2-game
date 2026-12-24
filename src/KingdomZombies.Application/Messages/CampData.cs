namespace KingdomZombies.Application.Messages;

/// <summary>The state of the camp as a whole.</summary>
public sealed record CampData(int MainLevel, bool IsAlarmRaised, int Beds, int Population, int WaveWaiting);
