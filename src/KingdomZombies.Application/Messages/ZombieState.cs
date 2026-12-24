using KingdomZombies.Core.Horde;

namespace KingdomZombies.Application.Messages;

/// <summary>Where a zombie is and what it does, sent many times a second.</summary>
public sealed record ZombieState(int Id, ZombieKind Kind, float X, float Z, float Facing, ZombieAct Act, float Health);
