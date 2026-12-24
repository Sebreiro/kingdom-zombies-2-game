using KingdomZombies.Core.Camp;

namespace KingdomZombies.Application.Mirror;

/// <summary>One line of the build menu: a building, whether the camp may build it yet and whether the stash pays for it.</summary>
public sealed record BuildOption(BuildingDefinition Definition, bool IsUnlocked, bool IsAffordable);
