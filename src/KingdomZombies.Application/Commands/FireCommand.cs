namespace KingdomZombies.Application.Commands;

/// <summary>
/// The player pulled the trigger. Says where the shot was aimed, for the others to see, and the number the player
/// gives this shot. The bullet is in the air from now on: a <see cref="HitCommand"/> with the same number says what
/// it hit.
/// </summary>
public sealed record FireCommand(float AimX, float AimZ, int Shot) : PlayerCommand;
