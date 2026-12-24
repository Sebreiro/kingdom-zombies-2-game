namespace KingdomZombies.Application.Commands;

/// <summary>Ring the alarm bell or stop it.</summary>
public sealed record AlarmCommand(bool IsRaised) : PlayerCommand;
