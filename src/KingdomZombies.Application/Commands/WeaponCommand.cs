using KingdomZombies.Core.Players;

namespace KingdomZombies.Application.Commands;

/// <summary>Do something to the weapon in hand that needs no target.</summary>
public sealed record WeaponCommand(WeaponAction Action) : PlayerCommand;
