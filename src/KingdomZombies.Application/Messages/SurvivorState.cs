using KingdomZombies.Core.Survivors;

namespace KingdomZombies.Application.Messages;

/// <summary>Where a survivor is and what they do, sent many times a second.</summary>
public sealed record SurvivorState(int Id, float X, float Z, float Facing, float Pitch, SurvivorAct Act, float Health, bool IsElevated);
