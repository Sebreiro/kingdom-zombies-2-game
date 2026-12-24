using KingdomZombies.Core.Changes;

namespace KingdomZombies.Application.Messages;

/// <summary>Something that happened, as it is sent.</summary>
public sealed record EventData(GameEventKind Kind, float X, float Z, int Subject, int Value, float AimX, float AimZ);
